/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 * 
 *   http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace ZUGFeRD.PDF
{
    internal class InvoiceDescriptorPdfSaver
    {
        private const int MaxLoggedFonts = 20;

        internal static async Task SaveAsync(Stream targetStream, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, Stream pdfSourceStream, InvoiceDescriptor descriptor)
        {
            if (pdfSourceStream == null)
            {
                throw new ArgumentNullException(nameof(pdfSourceStream));
            }

            if (descriptor == null)
            {
                throw new ArgumentNullException(nameof(descriptor));
            }

            if (version == ZUGFeRDVersion.Version252)
            {
                throw new UnsupportedException("PDF output for ZUGFeRD 2.5.2 requires the opt-in SaveToPdfA3Async preservation API and an independent PDF/A verifier.");
            }

            string invoiceFilename = _DetermineFilenameBasedOnVersionAndProfile(version, profile);

            MemoryStream xmlSourceStream = new MemoryStream();
            descriptor.Save(xmlSourceStream, version, profile, format);
            xmlSourceStream.Seek(0, SeekOrigin.Begin);

            byte[] outputDocumentBytes;

            try
            {
                outputDocumentBytes = _CreateFacturXBytes(pdfSourceStream, xmlSourceStream, version, profile, invoiceFilename);
            }
            catch (Exception ex)
            {
                throw new SaveFailedException(ex);
            }

            try
            {
                await targetStream
                    .WriteAsync(outputDocumentBytes, 0, outputDocumentBytes.Length)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new SaveFailedException(ex);
            }
        } // !SaveAsync()


        internal static async Task SaveAsync(string targetPath, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, string pdfSourcePath, InvoiceDescriptor descriptor)
        {
            if (!File.Exists(pdfSourcePath))
            {
                throw new FileNotFoundException("File not found", pdfSourcePath);
            }

            if (descriptor == null)
            {
                throw new ArgumentNullException(nameof(descriptor));
            }

            using (MemoryStream targetStream = new MemoryStream())
            {
                using (FileStream pdfSourceStream = File.OpenRead(pdfSourcePath))
                {
                    await SaveAsync(targetStream, version, profile, format, pdfSourceStream, descriptor);
                }

                // the source is closed first, so the target may be the source file itself (written in place like IInvoiceDescriptorWriter.Save)
                using (FileStream fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write))
                {
                    targetStream.WriteTo(fs);
                }
            }
        } // !SaveAsync()


        private static byte[] _CreateFacturXBytes(Stream pdfStream, MemoryStream xmlStream, ZUGFeRDVersion version, Profile profile, string invoiceFilename, string documentTitle = null, string documentDescription = null)
        {
            if (pdfStream == null)
            {
                throw new ArgumentNullException(nameof(pdfStream));
            }

            if (xmlStream == null)
            {
                throw new ArgumentNullException(nameof(xmlStream));
            }

            PdfDocument inputDocument;
            try
            {
                inputDocument = PdfReader.Open(pdfStream, PdfDocumentOpenMode.Import);
            }
            catch (Exception ex)
            {
                throw new SaveFailedException(ex);
            }

            string safeDocumentTitle = "Invoice";
            if (!String.IsNullOrWhiteSpace(documentTitle))
            {
                safeDocumentTitle = documentTitle;
            }

            string safeDocumentDescription = "Invoice";
            if (!String.IsNullOrWhiteSpace(documentDescription))
            {
                safeDocumentDescription = documentDescription;
            }


            PdfDocument outputDocument = new PdfDocument();

            try
            {
                outputDocument.Options.ManualXmpGeneration = true;
            }
            catch (MissingMethodException ex)
            {
                throw new SaveFailedException("Please reference PDFsharp-extended. This fork of PDFsharp is required for PDF/A generation", ex);
            }

            for (int i = 0; i < inputDocument.PageCount; i++)
            {
                outputDocument.AddPage(inputDocument.Pages[i]);
            }

            IReadOnlyList<string> missingFonts = FontEmbedder.EmbedMissingFonts(outputDocument, FontInfoProvider.GetInstalledFonts);
            if (missingFonts.Count > 0)
            {
                Trace.TraceWarning("The PDF is not PDF/A conformant, fonts could not be embedded: " + string.Join("; ", missingFonts.Take(MaxLoggedFonts)) +
                    (missingFonts.Count > MaxLoggedFonts ? $"; and {missingFonts.Count - MaxLoggedFonts} more" : ""));
            }

            string xmlChecksum = string.Empty;
            byte[] xmlFileBytes = null;
            using (var md5 = MD5.Create())
            {                
                xmlStream.Seek(0, SeekOrigin.Begin);
                xmlFileBytes = new byte[xmlStream.Length];
                xmlStream.Read(xmlFileBytes, 0, (int)xmlStream.Length);

                xmlStream.Seek(0, SeekOrigin.Begin);
                var hashBytes = md5.ComputeHash(xmlStream);
                xmlChecksum = BitConverter.ToString(hashBytes).Replace("-", "").ToUpperInvariant();
            }

            var xmlFileEncodedBytes = PdfSharp.Pdf.Filters.Filtering.FlateDecode.Encode(xmlFileBytes);

            PdfDictionary xmlParamsDict = new PdfDictionary();
            xmlParamsDict.Elements.Add("/CheckSum", new PdfLiteral($"<{xmlChecksum}>"));
            xmlParamsDict.Elements.Add("/ModDate", new PdfString(_FormatPdfDateTime(DateTime.UtcNow)));
            xmlParamsDict.Elements.Add("/Size", new PdfInteger(xmlFileBytes.Length));



            PdfDictionary fStreamDict = new PdfDictionary();
            fStreamDict.CreateStream(xmlFileEncodedBytes);
            fStreamDict.Elements.Add("/Filter", new PdfName("/FlateDecode"));
            fStreamDict.Elements.Add("/Type", new PdfName("/EmbeddedFile"));
            fStreamDict.Elements.Add("/Params", xmlParamsDict);
            fStreamDict.Elements.Add("/Subtype", new PdfName("/text/xml"));
            outputDocument.Internals.AddObject(fStreamDict);


            string relationship;
            switch (profile)
            {
                case Profile.Minimum:
                case Profile.BasicWL:
                    relationship = "Data";
                    break;
                default:
                    relationship = "Alternative";
                    break;
            };

            PdfDictionary af0Dict = new PdfDictionary();
            af0Dict.Elements.Add("/AFRelationship", new PdfName($"/{relationship}"));
            af0Dict.Elements.Add("/Desc", new PdfString("Factur-X XML file"));
            af0Dict.Elements.Add("/Type", new PdfName("/Filespec"));
            af0Dict.Elements.Add("/F", new PdfString(invoiceFilename));
            PdfDictionary af1Dict = new PdfDictionary();
            af1Dict.Elements.Add("/F", fStreamDict.Reference);
            af1Dict.Elements.Add("/UF", fStreamDict.Reference);

            af0Dict.Elements.Add("/EF", af1Dict);
            af0Dict.Elements.Add("/UF", new PdfString(invoiceFilename));
            outputDocument.Internals.AddObject(af0Dict);

            var afPdfArray = new PdfArray();
            afPdfArray.Elements.Add(af0Dict.Reference);
            outputDocument.Internals.AddObject(afPdfArray);
            outputDocument.Internals.Catalog.Elements.Add("/AF", afPdfArray.Reference);


            var dateTimeNow = DateTime.UtcNow;
            var conformanceLevelName = profile.GetXMPName();

            string xmpVersion;            
            switch (version)
            {
                case ZUGFeRDVersion.Version1:
                    xmpVersion = "1.0";
                    break;
                case ZUGFeRDVersion.Version20:
                    xmpVersion = "2p0";
                    break;
                case ZUGFeRDVersion.Version23:
                    xmpVersion = (profile == Profile.XRechnung) ? "3.0" : "1.0"; // ZUGFeRD 2.3 = Factur-X 1.0
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(version), "Unknown version");
            }

            var metadataResource = "";
            switch (version)
            {
                case ZUGFeRDVersion.Version1: metadataResource = "ZUGFeRD.PDF.Resources.PdfMetadataTemplate-1.0.xml"; break;
                case ZUGFeRDVersion.Version20: metadataResource = "ZUGFeRD.PDF.Resources.PdfMetadataTemplate-2.0.xml"; break;
                case ZUGFeRDVersion.Version23: metadataResource = "ZUGFeRD.PDF.Resources.PdfMetadataTemplate-2.3.xml"; break;
            }

            string pdfMetadataTemplate = System.Text.Encoding.Default.GetString(_LoadEmbeddedResource(metadataResource));
            var xmpmeta = pdfMetadataTemplate
                .Replace("{{InvoiceFilename}}", invoiceFilename)
                .Replace("{{CreationDate}}", _FormatXMPDateTime(dateTimeNow))
                .Replace("{{ModificationDate}}", _FormatXMPDateTime(dateTimeNow))
                .Replace("{{DocumentTitle}}", safeDocumentTitle)
                .Replace("{{Version}}", xmpVersion)
                .Replace("{{DocumentDescription}}", safeDocumentDescription)
                .Replace("{{ConformanceLevel}}", conformanceLevelName);

            var metadataBytes = System.Text.Encoding.UTF8.GetBytes(xmpmeta);
            if (metadataBytes[metadataBytes.Length - 1] == 0x0A) // remove trailing EOL
            {
                var trimmedMetadataBytes = new byte[metadataBytes.Length - 1];
                Array.Copy(metadataBytes, trimmedMetadataBytes, trimmedMetadataBytes.Length); // remove eol marker
                metadataBytes = trimmedMetadataBytes;
            }
            

            //            var metadataEncodedBytes = PdfSharp.Pdf.Filters.Filtering.FlateDecode.Encode(metadataBytes);

            PdfDictionary metadataDictionary = new PdfDictionary();

            metadataDictionary.CreateStream(missingFonts.Count == 0 ? metadataBytes : _RemovePdfAIdentification(metadataBytes));
        //    metadataDictionary.Elements.Add("/Filter", new PdfName("/FlateDecode"));
            metadataDictionary.Elements.Add("/Subtype", new PdfName("/XML"));
            metadataDictionary.Elements.Add("/Type", new PdfName("/Metadata"));

            outputDocument.Internals.AddObject(metadataDictionary);
            outputDocument.Internals.Catalog.Elements.Add("/Metadata", metadataDictionary.Reference);

            var namesPdfArray = new PdfArray();
            namesPdfArray.Elements.Add(new PdfString(invoiceFilename));
            namesPdfArray.Elements.Add(af0Dict.Reference);
            PdfDictionary embeddedFilesDict = new PdfDictionary();
            embeddedFilesDict.Elements.Add("/Names", namesPdfArray);
            PdfDictionary namesDict = new PdfDictionary();
            namesDict.Elements.Add("/EmbeddedFiles", embeddedFilesDict);
            outputDocument.Internals.Catalog.Elements.Add("/Names", namesDict);

            // MarkInfo
            PdfDictionary markInfoDict = new PdfDictionary();
            markInfoDict.Elements.Add("/Marked", new PdfBoolean(true));
            outputDocument.Internals.Catalog.Elements.Add("/MarkInfo", markInfoDict);

            // StructureRoot
            PdfDictionary structTreeRoot = new PdfDictionary();
            structTreeRoot.Elements["/Type"] = new PdfName("/StructTreeRoot");            
            PdfDictionary structElement = new PdfDictionary();
            structElement.Elements["/Type"] = new PdfName("/StructElem");
            structElement.Elements["/S"] = new PdfName("/Document");
            structElement.Elements["/P"] = structTreeRoot;
            outputDocument.Internals.Catalog.Elements.Add("/StructTreeRoot", structTreeRoot);

            // Profile
            PdfDictionary rgbProfileDict = new PdfDictionary();
            rgbProfileDict.CreateStream(_LoadEmbeddedResource("ZUGFeRD.PDF.Resources.sRGB-IEC61966-2.1.icc"));
            rgbProfileDict.Elements.Add("/N", new PdfInteger(3));
            outputDocument.Internals.AddObject(rgbProfileDict);

            PdfDictionary outputIntent0Dict = new PdfDictionary();
            outputIntent0Dict.Elements.Add("/DestOutputProfile", rgbProfileDict.Reference);
            outputIntent0Dict.Elements.Add("/OutputConditionIdentifier", new PdfString("sRGB IEC61966-2.1"));
            outputIntent0Dict.Elements.Add("/S", new PdfName("/GTS_PDFA1"));
            outputIntent0Dict.Elements.Add("/Type", new PdfName("/OutputIntent"));
            outputDocument.Internals.AddObject(outputIntent0Dict);

            var outputIntentsArray = new PdfArray();
            outputIntentsArray.Elements.Add(outputIntent0Dict.Reference);
            outputDocument.Internals.Catalog.Elements.Add("/OutputIntents", outputIntentsArray);
            outputDocument.Info.Creator = "S2 Industries";

            MemoryStream memoryStream = new MemoryStream();
            try
            {
                outputDocument.Save(memoryStream);
            }
            catch (Exception ex)
            {
                throw new SaveFailedException(ex);
            }
            memoryStream.Seek(0, SeekOrigin.Begin);
            return memoryStream.ToArray();
        } // !_CreateFacturXBytes()


        /// <summary>
        /// Removes the PDF/A identification from the XMP metadata, so a file with missing fonts does not claim conformance.
        /// </summary>
        private static byte[] _RemovePdfAIdentification(byte[] metadata)
        {
            return Encoding.UTF8.GetBytes(Regex.Replace(Encoding.UTF8.GetString(metadata),
                "<rdf:Description xmlns:pdfaid=.*?</rdf:Description>", "", RegexOptions.Singleline, TimeSpan.FromSeconds(1)));
        } // !_RemovePdfAIdentification()


        private static string _DetermineFilenameBasedOnVersionAndProfile(ZUGFeRDVersion version, Profile profile)
        {
            if (version == ZUGFeRDVersion.Version1)
            {
                return "ZUGFeRD-invoice.xml";
            }
            else if (version == ZUGFeRDVersion.Version20)
            {
                return "zugferd-invoice.xml";
            }
            else
            {
                if ((profile == Profile.XRechnung1) || (profile == Profile.XRechnung))
                {
                    return "xrechnung.xml";
                }
            }

            return "factur-x.xml";
        } // !_DetermineFilenameBasedOnVersionAndProfile()


        private static string _FormatPdfDateTime(DateTime dateTime)
        {
            // Get the offset for the current time zone
            TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(dateTime);

            // Format the offset as "+HH'mm'" or "-HH'mm'"
            string offsetString = $"{(offset >= TimeSpan.Zero ? "+" : "-")}{offset.Hours:00}'{offset.Minutes:00}'";

            // Format the datetime according to the PDF specification
            return $"D:{dateTime:yyyyMMddHHmmss}{offsetString}";
        } // !_FormatPdfDateTime()


        private static string _FormatXMPDateTime(DateTime dateTime)
        {
            DateTime utcTime = dateTime.ToUniversalTime();
            return $"{utcTime:yyyy-MM-ddTHH:mm}Z";
        } // !_FormatXMPDateTime()


        private static byte[] _LoadEmbeddedResource(string path)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream(path))
            {
                if (stream == null)
                {
                    return null;
                }

                using (var memoryStream = new MemoryStream())
                {
                    stream.CopyTo(memoryStream);
                    return memoryStream.ToArray();
                }
            }
        } // !_LoadEmbeddedResource()
    }
}
