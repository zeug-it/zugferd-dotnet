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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace ZUGFeRD.PDF
{
    internal static class PdfA3InvoiceSaver
    {
        private const string FacturXNamespace = "urn:factur-x:pdfa:CrossIndustryDocument:invoice:1p0#";
        private static readonly XNamespace Rdf = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";
        private static readonly XNamespace PdfAid = "http://www.aiim.org/pdfa/ns/id/";
        private static readonly XNamespace Schema = "http://www.aiim.org/pdfa/ns/schema#";

        internal static async Task SaveAsync(Stream targetPdfStream, ZUGFeRDVersion version, Profile profile,
            ZUGFeRDFormats format, Stream pdfSourceStream, InvoiceDescriptor descriptor, IPdfA3Verifier verifier,
            CancellationToken cancellationToken)
        {
            if (targetPdfStream == null) throw new ArgumentNullException(nameof(targetPdfStream));
            if (pdfSourceStream == null) throw new ArgumentNullException(nameof(pdfSourceStream));
            if (descriptor == null) throw new ArgumentNullException(nameof(descriptor));
            if (verifier == null) throw new ArgumentNullException(nameof(verifier));
            if (ReferenceEquals(targetPdfStream, pdfSourceStream))
                throw new ArgumentException("Source and destination must be distinct streams.", nameof(pdfSourceStream));
            if (!targetPdfStream.CanWrite) throw new ArgumentException("The destination must be writable.", nameof(targetPdfStream));
            if (version != ZUGFeRDVersion.Version252 || format != ZUGFeRDFormats.CII ||
                !new[] { Profile.Minimum, Profile.BasicWL, Profile.Basic, Profile.Comfort, Profile.Extended, Profile.XRechnung }.Contains(profile))
                throw new UnsupportedException("PDF/A preservation supports only Version252 CII Factur-X profiles and current XRechnung.");

            cancellationToken.ThrowIfCancellationRequested();
            byte[] input = PdfInputGuard.ReadChecked(pdfSourceStream);
            await RequireConformanceAsync(input, verifier, "source", cancellationToken).ConfigureAwait(false);
            byte[] output;
            using (var source = new MemoryStream(input, false))
            using (var document = PdfReader.Open(source, PdfDocumentOpenMode.Modify))
            using (var xml = new MemoryStream())
            using (var staged = new MemoryStream())
            {
                document.Options.ManualXmpGeneration = true;
                RejectUnsupportedStructure(document);
                string filename = profile == Profile.XRechnung ? "xrechnung.xml" : "factur-x.xml";
                descriptor.Save(xml, version, profile, format);
                var specification = CreateInvoiceAttachment(document, xml.ToArray(), filename, profile);
                ReplaceAttachment(document, specification, filename);
                UpdateMetadata(document, filename, profile);
                document.Save(staged);
                output = staged.ToArray();
            }
            await RequireConformanceAsync(output, verifier, "output", cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            // Commit begins only after both validations. Like ordinary Stream.WriteAsync, an I/O failure
            // during this final write is not transactional; the caller owns the destination stream.
            if (targetPdfStream.CanSeek) targetPdfStream.Position = 0;
            await targetPdfStream.WriteAsync(output, 0, output.Length, CancellationToken.None).ConfigureAwait(false);
            if (targetPdfStream.CanSeek) targetPdfStream.SetLength(output.Length);
        }

        private static async Task RequireConformanceAsync(byte[] bytes, IPdfA3Verifier verifier, string stage, CancellationToken token)
        {
            using (var stream = new MemoryStream(bytes, false))
            {
                if (!await verifier.IsPdfA3BAsync(stream, token).ConfigureAwait(false))
                    throw new InvalidDataException("The " + stage + " PDF did not pass independent PDF/A-3b validation.");
            }
        }

        private static void RejectUnsupportedStructure(PdfDocument document)
        {
            var catalog = document.Internals.Catalog;
            if (catalog.Elements.ContainsKey("/AcroForm") || catalog.Elements.ContainsKey("/Perms"))
                throw new NotSupportedException("Forms and signed documents are not supported by PDF/A preservation.");
            foreach (var item in document.Internals.GetAllObjects())
            {
                var dictionary = item as PdfDictionary;
                if (dictionary == null || dictionary == catalog) continue;
                if (dictionary.Elements.ContainsKey("/AF") || dictionary.Elements.GetName("/Subtype") == "/FileAttachment")
                    throw new NotSupportedException("Associated files outside the document catalog and attachment annotations are not supported.");
            }
        }

        private static PdfDictionary CreateInvoiceAttachment(PdfDocument document, byte[] xml, string filename, Profile profile)
        {
            var parameters = new PdfDictionary();
            // ISO 32000-1 Table 46 defines CheckSum as MD5, not a security primitive.
            using (var md5 = MD5.Create())
                parameters.Elements["/CheckSum"] = new PdfLiteral("<" + BitConverter.ToString(md5.ComputeHash(xml)).Replace("-", "") + ">");
            parameters.Elements["/Size"] = new PdfInteger(xml.Length);
            parameters.Elements["/ModDate"] = new PdfString("D:" + DateTime.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + "Z");
            var embedded = new PdfDictionary(document);
            embedded.CreateStream(xml);
            embedded.Elements["/Type"] = new PdfName("/EmbeddedFile");
            embedded.Elements["/Subtype"] = new PdfName("/text/xml");
            embedded.Elements["/Params"] = parameters;
            document.Internals.AddObject(embedded);
            var ef = new PdfDictionary();
            ef.Elements["/F"] = embedded.Reference;
            ef.Elements["/UF"] = embedded.Reference;
            var file = new PdfDictionary(document);
            file.Elements["/Type"] = new PdfName("/Filespec");
            file.Elements["/F"] = new PdfString(filename);
            file.Elements["/UF"] = new PdfString(filename);
            file.Elements["/Desc"] = new PdfString("Invoice XML");
            file.Elements["/AFRelationship"] = new PdfName(profile == Profile.Minimum || profile == Profile.BasicWL ? "/Data" : "/Alternative");
            file.Elements["/EF"] = ef;
            document.Internals.AddObject(file);
            return file;
        }

        private static bool IsInvoiceName(string name)
        {
            return string.Equals(name, "factur-x.xml", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "xrechnung.xml", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "zugferd-invoice.xml", StringComparison.OrdinalIgnoreCase);
        }

        private static PdfDictionary Dictionary(PdfItem item)
        {
            return (item is PdfReference reference ? reference.Value : item) as PdfDictionary
                ?? throw new NotSupportedException("An embedded file must have a file specification dictionary.");
        }

        private static void ReplaceAttachment(PdfDocument document, PdfDictionary invoice, string filename)
        {
            var catalog = document.Internals.Catalog;
            var names = catalog.Elements.GetDictionary("/Names") ?? new PdfDictionary();
            var embedded = names.Elements.GetDictionary("/EmbeddedFiles") ?? new PdfDictionary();
            if (embedded.Elements.ContainsKey("/Kids"))
                throw new NotSupportedException("Only flat EmbeddedFiles name trees are supported.");
            var entries = embedded.Elements.GetArray("/Names") ?? new PdfArray();
            if (entries.Elements.Count % 2 != 0) throw new NotSupportedException("Malformed EmbeddedFiles name tree.");
            var preserved = new SortedDictionary<string, PdfItem>(StringComparer.Ordinal);
            PdfDictionary previousInvoice = null;
            for (int i = 0; i < entries.Elements.Count; i += 2)
            {
                string key = entries.Elements.GetString(i);
                var file = Dictionary(entries.Elements[i + 1]);
                if (string.IsNullOrEmpty(key) || key != file.Elements.GetString("/F") ||
                    (file.Elements.ContainsKey("/UF") && key != file.Elements.GetString("/UF")))
                    throw new NotSupportedException("Ambiguous embedded file name.");
                if (IsInvoiceName(key))
                {
                    if (previousInvoice != null) throw new NotSupportedException("Multiple invoice attachments are not supported.");
                    previousInvoice = file;
                }
                else preserved.Add(key, entries.Elements[i + 1]);
            }
            var associated = catalog.Elements.GetArray("/AF") ?? new PdfArray();
            var newAssociated = new PdfArray();
            int invoiceAssociations = 0;
            foreach (var item in associated.Elements)
            {
                var file = Dictionary(item);
                if (IsInvoiceName(file.Elements.GetString("/F")))
                {
                    if (previousInvoice == null || !string.Equals(file.ToString(), previousInvoice.ToString(), StringComparison.Ordinal))
                        throw new NotSupportedException("Ambiguous invoice association.");
                    invoiceAssociations++;
                }
                else newAssociated.Elements.Add(item);
            }
            if (previousInvoice != null && invoiceAssociations == 0)
                throw new NotSupportedException("The previous invoice must be associated with the whole document.");
            if (previousInvoice != null)
            {
                var oldEf = previousInvoice.Elements.GetDictionary("/EF");
                var oldStreams = oldEf == null ? new int[0] : oldEf.Elements.Values.OfType<PdfReference>().Select(r => r.ObjectNumber).ToArray();
                foreach (var support in preserved.Values.Concat(newAssociated.Elements.Cast<PdfItem>()).Select(Dictionary))
                {
                    var supportEf = support.Elements.GetDictionary("/EF");
                    if (supportEf != null && supportEf.Elements.Values.OfType<PdfReference>().Any(r => oldStreams.Contains(r.ObjectNumber)))
                        throw new NotSupportedException("Invoice streams shared with another attachment are not supported.");
                }
            }
            preserved.Add(filename, invoice.Reference);
            var newEntries = new PdfArray();
            foreach (var pair in preserved)
            {
                newEntries.Elements.Add(new PdfString(pair.Key));
                newEntries.Elements.Add(pair.Value);
            }
            embedded.Elements["/Names"] = newEntries;
            embedded.Elements.Remove("/Limits");
            names.Elements["/EmbeddedFiles"] = embedded;
            catalog.Elements["/Names"] = names;
            newAssociated.Elements.Add(invoice.Reference);
            catalog.Elements["/AF"] = newAssociated;
            if (previousInvoice != null)
            {
                // The old invoice must not remain as an unreferenced embedded file in the serialized PDF.
                var oldEf = previousInvoice.Elements.GetDictionary("/EF");
                if (oldEf != null)
                {
                    foreach (var value in oldEf.Elements.Values.OfType<PdfReference>().Distinct().ToArray())
                        document.Internals.RemoveObject(value.Value);
                }
                if (previousInvoice.Reference != null) document.Internals.RemoveObject(previousInvoice);
            }
        }

        private static void UpdateMetadata(PdfDocument document, string filename, Profile profile)
        {
            var metadata = document.Internals.Catalog.Elements.GetDictionary("/Metadata");
            if (metadata == null || metadata.Stream == null) throw new NotSupportedException("Source XMP metadata is required.");
            XDocument xmp;
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = InvoicePdfProcessor.MaxEmbeddedXmlSize };
            using (var input = new MemoryStream(metadata.Stream.UnfilteredValue, false))
            using (var reader = XmlReader.Create(input, settings)) xmp = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
            var namespaces = xmp.Descendants().Select(e => e.Name.NamespaceName)
                .Concat(xmp.Descendants().Attributes().Select(a => a.Name.NamespaceName));
            if (namespaces.Any(ns => ns.IndexOf("pdfua", StringComparison.OrdinalIgnoreCase) >= 0))
                throw new NotSupportedException("Additional PDF/UA conformance claims are not supported.");
            if (namespaces.Any(ns => ns.StartsWith("urn:zugferd:", StringComparison.Ordinal) || ns.StartsWith("urn:ferd:", StringComparison.Ordinal)))
                throw new NotSupportedException("Legacy ZUGFeRD XMP schemas are not supported for preservation.");
            var rdf = xmp.Descendants(Rdf + "RDF").Single();
            XNamespace fx = FacturXNamespace;
            var invoiceNames = xmp.Descendants(fx + "DocumentFileName").Select(e => e.Value)
                .Concat(xmp.Descendants().Attributes(fx + "DocumentFileName").Select(a => a.Value)).Distinct().ToArray();
            if (invoiceNames.Length > 1 || invoiceNames.Any(name => !IsInvoiceName(name)))
                throw new NotSupportedException("The metadata invoice filename is ambiguous or unsupported.");
            // Old invoice properties and their schema are replaced; unrelated XMP and extension schemas remain.
            foreach (var element in xmp.Descendants().Where(e => e.Name.Namespace == fx).ToArray()) element.Remove();
            foreach (var attribute in xmp.Descendants().Attributes().Where(a => a.Name.Namespace == fx).ToArray()) attribute.Remove();
            foreach (var schema in xmp.Descendants(Schema + "namespaceURI").Where(e => e.Value == FacturXNamespace).ToArray())
                schema.Parent.Remove();
            if (xmp.Descendants(Schema + "namespaceURI").Any(e => e.Value.Contains("urn:zugferd:") || e.Value.Contains("urn:ferd:")))
                throw new NotSupportedException("Legacy ZUGFeRD XMP schemas are not supported for preservation.");
            foreach (var element in xmp.Descendants(PdfAid + "conformance")) element.Value = "B";
            foreach (var attribute in xmp.Descendants().Attributes(PdfAid + "conformance")) attribute.Value = "B";
            var extensionTemplate = typeof(InvoicePdfProcessor).Assembly.GetManifestResourceStream("ZUGFeRD.PDF.Resources.PdfMetadataTemplate-2.3.xml");
            using (extensionTemplate)
            {
                var template = XDocument.Load(extensionTemplate);
                XNamespace extension = "http://www.aiim.org/pdfa/ns/extension/";
                var schemaEntry = template.Descendants(Schema + "namespaceURI").Single().Parent;
                var bag = xmp.Descendants(extension + "schemas").Elements(Rdf + "Bag").FirstOrDefault();
                if (bag == null)
                    rdf.Add(new XElement(template.Descendants(extension + "schemas").Single().Parent));
                else bag.Add(new XElement(schemaEntry));
            }
            rdf.Add(new XElement(Rdf + "Description", new XAttribute(XNamespace.Xmlns + "fx", fx), new XAttribute(Rdf + "about", ""),
                new XElement(fx + "DocumentType", "INVOICE"), new XElement(fx + "DocumentFileName", filename),
                new XElement(fx + "Version", profile == Profile.XRechnung ? "3.0" : "1.0"),
                new XElement(fx + "ConformanceLevel", profile == Profile.BasicWL ? "BASIC WL" : profile == Profile.Comfort ? "EN 16931" : profile.ToString().ToUpperInvariant())));
            metadata.Stream.Value = Encoding.UTF8.GetBytes(xmp.ToString(SaveOptions.DisableFormatting));
            metadata.Elements.Remove("/Filter");
            metadata.Elements.Remove("/DecodeParms");
        }
    }
}
