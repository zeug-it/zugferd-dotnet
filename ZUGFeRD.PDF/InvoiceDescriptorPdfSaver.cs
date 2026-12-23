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
using System.Threading.Tasks;
using System.Xml.Linq;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace ZUGFeRD.PDF
{
    internal class InvoiceDescriptorPdfSaver
    {
        private const string ProductName = "zugferd-dotnet";

        // PDFsharp keeps only an Info /Producer that starts with its own title, so XMP and Info both name PDFsharp
        private static readonly string _producer = PdfSharp.PdfSharpProductVersionInformation.Producer;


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
            af0Dict.Elements.Add("/Desc", new PdfString(_DetermineAttachmentDescription(version, profile)));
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
            // ZUGFeRD 1.0 names the level COMFORT; EN 16931 was introduced with 2.0
            var conformanceLevelName = (version == ZUGFeRDVersion.Version1 && profile == Profile.Comfort) ? "COMFORT" : profile.GetXMPName();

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
                    switch (profile)
                    {
                        case Profile.XRechnung: xmpVersion = "3.0"; break;
                        case Profile.XRechnung1: xmpVersion = "1p2"; break; // ZUGFeRD 2.1.1 technical supplement "Reference Profiles", table 2
                        default: xmpVersion = "1.0"; break; // ZUGFeRD 2.3 = Factur-X 1.0
                    }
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

            string pdfMetadataTemplate = Encoding.UTF8.GetString(_LoadEmbeddedResource(metadataResource)).Replace("\r\n", "\n").TrimEnd('\n');
            var xmpmeta = pdfMetadataTemplate
                .Replace("{{InvoiceFilename}}", invoiceFilename)
                .Replace("{{CreationDate}}", _FormatXMPDateTime(dateTimeNow))
                .Replace("{{ModificationDate}}", _FormatXMPDateTime(dateTimeNow))
                .Replace("{{Version}}", xmpVersion)
                .Replace("{{ConformanceLevel}}", conformanceLevelName)
                .Replace("{{ProductName}}", ProductName)
                .Replace("{{Producer}}", _EscapeXml(_producer))
                .Replace("{{DocumentTitle}}", _EscapeXml(safeDocumentTitle))
                .Replace("{{DocumentDescription}}", _EscapeXml(safeDocumentDescription));

            var metadataBytes = Encoding.UTF8.GetBytes(xmpmeta);

            //            var metadataEncodedBytes = PdfSharp.Pdf.Filters.Filtering.FlateDecode.Encode(metadataBytes);

            PdfDictionary metadataDictionary = new PdfDictionary();

            metadataDictionary.CreateStream(metadataBytes);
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
            outputDocument.Info.Creator = ProductName;
            outputDocument.Info.Elements.SetString("/Producer", _producer);

            _EmbedFonts(outputDocument);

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


        private static void _EmbedFonts(PdfDocument pdfDocument)
        {
            IEnumerable<InstalledFont> installedFonts = null;

            var postScriptToTrueTypeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Arial-BoldMT", "Arial Bold" },
                { "ArialMT", "Arial" },
                { "Times-Roman", "Times New Roman" },
                { "Courier-Bold", "Courier New" }
            };

            HashSet<int> processedDescriptors = new HashSet<int>();

            for (int pageIndex = 0; pageIndex < pdfDocument.PageCount; pageIndex++)
            {
                PdfPage page = pdfDocument.Pages[pageIndex];
                PdfDictionary resources = page.Resources;
                if (resources == null || !resources.Elements.ContainsKey("/Font"))
                {
                    continue;
                }

                PdfDictionary fonts = resources.Elements.GetDictionary("/Font");
                foreach (var fontKey in fonts.Elements.Keys)
                {
                    PdfDictionary font = fonts.Elements.GetDictionary(fontKey);
                    if (font == null)
                    {
                        continue;
                    }

                    PdfDictionary fontDescriptor = font.Elements.GetDictionary("/FontDescriptor");
                    if (fontDescriptor == null)
                    {
                        continue;
                    }

                    // skip if font data is already embedded
                    if (fontDescriptor.Elements.ContainsKey("/FontFile") ||
                        fontDescriptor.Elements.ContainsKey("/FontFile2") ||
                        fontDescriptor.Elements.ContainsKey("/FontFile3"))
                    {
                        continue;
                    }

                    // avoid processing the same descriptor referenced from multiple pages
                    if (fontDescriptor.Reference != null &&
                        !processedDescriptors.Add(fontDescriptor.Reference.ObjectNumber))
                    {
                        continue;
                    }

                    string baseFont = font.Elements.GetString("/BaseFont");
                    if (String.IsNullOrWhiteSpace(baseFont))
                    {
                        continue;
                    }

                    baseFont = baseFont.Split('+').Last();
                    string fontFamily = baseFont.Split(new[] { ',', '-' }, StringSplitOptions.RemoveEmptyEntries)
                        .FirstOrDefault()?.TrimStart('/');
                    if (String.IsNullOrWhiteSpace(fontFamily))
                    {
                        continue;
                    }

                    if (installedFonts == null)
                    {
                        // The existing embedder requires a standalone font file.
                        installedFonts = FontInfoProvider.GetInstalledFonts().Where(candidate => !candidate.IsCollection);
                    }

                    if (!installedFonts.Any(f => f.FamilyName.Equals(fontFamily, StringComparison.OrdinalIgnoreCase)) &&
                        postScriptToTrueTypeMap.TryGetValue(fontFamily, out string mapped))
                    {
                        fontFamily = mapped;
                    }

                    InstalledFont match = _FindInstalledFont(installedFonts, baseFont, fontFamily);
                    if (match == null || !File.Exists(match.FilePath))
                    {
                        Debug.WriteLine("Could not find installed font file for '" + baseFont + "' (family: '" + fontFamily + "').");
                        continue;
                    }

                    if (!match.IsEmbeddable)
                    {
                        Debug.WriteLine("Font '" + match.FamilyName + "' from '" + match.FilePath + "' forbids embedding (OS/2 fsType); not embedded.");
                        continue;
                    }

                    try
                    {
                        byte[] fontFileBytes = File.ReadAllBytes(match.FilePath);
                        byte[] compressedBytes = PdfSharp.Pdf.Filters.Filtering.FlateDecode.Encode(fontFileBytes);

                        PdfDictionary fontFileStream = new PdfDictionary();
                        fontFileStream.CreateStream(compressedBytes);
                        fontFileStream.Elements.Add("/Filter", new PdfName("/FlateDecode"));
                        fontFileStream.Elements.Add("/Length1", new PdfInteger(fontFileBytes.Length));
                        pdfDocument.Internals.AddObject(fontFileStream);

                        fontDescriptor.Elements["/FontFile2"] = fontFileStream.Reference;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Could not embed font '" + fontFamily + "' from '" + match.FilePath + "'. Exception: " + ex);
                    }
                }
            }
        }


        /// <summary>
        /// Finds the best matching installed font by trying the full font name first,
        /// then falling back to the base family name.
        /// </summary>
        private static InstalledFont _FindInstalledFont(IEnumerable<InstalledFont> installedFonts, string baseFont, string fontFamily)
        {
            // try full name (e.g. "Arial Bold" from "Arial,Bold")
            string fullFontName = baseFont.TrimStart('/').Replace(',', ' ').Replace('-', ' ');
            InstalledFont match = installedFonts.FirstOrDefault(f =>
                f.FamilyName.Equals(fullFontName, StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                match = installedFonts.FirstOrDefault(f =>
                    f.FamilyName.Equals(fontFamily, StringComparison.OrdinalIgnoreCase));
            }

            return match;
        }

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


        private static string _DetermineAttachmentDescription(ZUGFeRDVersion version, Profile profile)
        {
            if ((version == ZUGFeRDVersion.Version1) || (version == ZUGFeRDVersion.Version20))
            {
                return "ZUGFeRD XML file";
            }

            return ((profile == Profile.XRechnung1) || (profile == Profile.XRechnung)) ? "XRechnung XML file" : "Factur-X XML file";
        } // !_DetermineAttachmentDescription()


        private static string _EscapeXml(string value)
        {
            // unlike SecurityElement.Escape this rejects characters that XML cannot represent
            return new XText(value).ToString();
        } // !_EscapeXml()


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
