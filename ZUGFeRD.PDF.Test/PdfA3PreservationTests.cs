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
using System.Text;
using System.Globalization;
using System.Xml.Linq;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using ZUGFeRD.PDF;

namespace ZUGFeRD.PDF.Test;

[TestClass]
public sealed class PdfA3PreservationTests
{
    internal static string Fixture => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
        "../../../../documentation/zugferd252de/Beispiele/2. BASIC/B01_Einfach/B01_01_Einfach_fx.pdf"));

    [TestMethod]
    public async Task RejectedSourceDoesNotTouchDestination()
    {
        using var source = File.OpenRead(Fixture);
        using var target = new MemoryStream(new byte[] { 1, 2, 3 });
        var verifier = new ProbeVerifier(false);
        await Assert.ThrowsExactlyAsync<InvalidDataException>(() => InvoicePdfProcessor.SaveToPdfA3Async(
            target, ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII, source,
            new InvoiceProvider().CreateInvoice(), verifier));
        CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, target.ToArray());
        Assert.AreEqual(1, verifier.Calls);
    }

    [TestMethod]
    [DataRow(Profile.Minimum, "factur-x.xml", "Data")]
    [DataRow(Profile.BasicWL, "factur-x.xml", "Data")]
    [DataRow(Profile.Basic, "factur-x.xml", "Alternative")]
    [DataRow(Profile.Comfort, "factur-x.xml", "Alternative")]
    [DataRow(Profile.Extended, "factur-x.xml", "Alternative")]
    [DataRow(Profile.XRechnung, "xrechnung.xml", "Alternative")]
    public async Task ReplacesOfficialInvoiceAndVerifiesOutputBeforeWriting(Profile profile, string filename, string relationship)
    {
        using var source = File.OpenRead(Fixture);
        using var target = new MemoryStream();
        var verifier = new ProbeVerifier(true);
        var invoice = new InvoiceProvider().CreateInvoice();
        await InvoicePdfProcessor.SaveToPdfA3Async(target, ZUGFeRDVersion.Version252, profile,
            ZUGFeRDFormats.CII, source, invoice, verifier);
        Assert.AreEqual(2, verifier.Calls);
        using var expected = new MemoryStream();
        invoice.Save(expected, ZUGFeRDVersion.Version252, profile, ZUGFeRDFormats.CII);
        target.Position = 0;
        using var pdf = PdfReader.Open(target, PdfDocumentOpenMode.Import);
        var catalog = pdf.Internals.Catalog;
        var files = catalog.Elements.GetDictionary("/Names")!.Elements.GetDictionary("/EmbeddedFiles")!.Elements.GetArray("/Names")!;
        Assert.AreEqual(2, files.Elements.Count);
        Assert.AreEqual(filename, files.Elements.GetString(0));
        var specification = (PdfSharp.Pdf.PdfDictionary)((PdfSharp.Pdf.Advanced.PdfReference)files.Elements[1]).Value;
        var embedded = specification.Elements.GetDictionary("/EF")!.Elements.GetDictionary("/F")!;
        CollectionAssert.AreEqual(expected.ToArray(), embedded.Stream.UnfilteredValue);
        Assert.AreEqual("/" + relationship, specification.Elements.GetName("/AFRelationship"));
        Assert.AreEqual("/text/xml", embedded.Elements.GetName("/Subtype"));
        string xmp = Encoding.UTF8.GetString(catalog.Elements.GetDictionary("/Metadata")!.Stream.UnfilteredValue);
        StringAssert.Contains(xmp, "<fx:Version>" + (profile == Profile.XRechnung ? "3.0" : "1.0") + "</fx:Version>");
    }

    [TestMethod]
    public async Task RejectedOutputPreservesPositionAndBytes()
    {
        using var source = File.OpenRead(Fixture);
        using var target = new MemoryStream(new byte[] { 1, 2, 3 });
        target.Position = 2;
        await Assert.ThrowsExactlyAsync<InvalidDataException>(() => InvoicePdfProcessor.SaveToPdfA3Async(
            target, ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII, source,
            new InvoiceProvider().CreateInvoice(), new SequenceVerifier()));
        Assert.AreEqual(2L, target.Position);
        CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, target.ToArray());
    }

    [TestMethod]
    public async Task RejectsDeepNestingBeforeVerifierAndPdfSharp()
    {
        int depth = PdfInputGuard.MaxNestingDepth; // the catalog is one more level
        using var source = ModifyFixture(document => document.Internals.Catalog.Elements["/Nested"] =
            new PdfLiteral(new string('[', depth) + new string(']', depth)));
        using var target = new MemoryStream();
        var verifier = new ProbeVerifier(true);

        var error = await Assert.ThrowsExactlyAsync<InvalidDataException>(() => InvoicePdfProcessor.SaveToPdfA3Async(
            target, ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII, source,
            new InvoiceProvider().CreateInvoice(), verifier));

        StringAssert.Contains(error.Message, "deeper than 256 levels");
        Assert.AreEqual(0, verifier.Calls);
        Assert.AreEqual(0L, target.Length);
    }

    [TestMethod]
    public async Task SuccessfulExportReplacesEntireSeekableDestination()
    {
        using var source = File.OpenRead(Fixture);
        using var target = new MemoryStream();
        target.SetLength(200000);
        target.Position = 123;
        await InvoicePdfProcessor.SaveToPdfA3Async(target, ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII,
            source, new InvoiceProvider().CreateInvoice(), new ProbeVerifier(true));
        Assert.IsTrue(target.Length < 200000);
        StringAssert.StartsWith(Encoding.ASCII.GetString(target.ToArray()), "%PDF-");
    }

    [TestMethod]
    public async Task TurkishCultureUsesInvariantProfile()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            using var source = File.OpenRead(Fixture);
            using var target = new MemoryStream();
            await InvoicePdfProcessor.SaveToPdfA3Async(target, ZUGFeRDVersion.Version252, Profile.Minimum,
                ZUGFeRDFormats.CII, source, new InvoiceProvider().CreateInvoice(), new ProbeVerifier(true));
            target.Position = 0;
            using var pdf = PdfReader.Open(target, PdfDocumentOpenMode.Import);
            StringAssert.Contains(Encoding.UTF8.GetString(pdf.Internals.Catalog.Elements.GetDictionary("/Metadata")!.Stream.UnfilteredValue),
                "<fx:ConformanceLevel>MINIMUM</fx:ConformanceLevel>");
        }
        finally { CultureInfo.CurrentCulture = culture; }
    }

    [TestMethod]
    public async Task PreservesSupportAttachmentPagesBookmarksAndUnrelatedMetadata()
    {
        using var source = ModifyFixture(document =>
        {
            AddSupport(document, false);
            document.Outlines.Add("Invoice bookmark", document.Pages[0], true);
            AddCustomMetadata(document);
        });
        using var target = new MemoryStream();
        await InvoicePdfProcessor.SaveToPdfA3Async(target, ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII,
            source, new InvoiceProvider().CreateInvoice(), new ProbeVerifier(true));
        source.Position = 0;
        target.Position = 0;
        using var before = PdfReader.Open(source, PdfDocumentOpenMode.Import);
        using var after = PdfReader.Open(target, PdfDocumentOpenMode.Import);
        Assert.AreEqual(before.PageCount, after.PageCount);
        Assert.AreEqual(before.Pages[0].Contents.ToString(), after.Pages[0].Contents.ToString());
        Assert.AreEqual("Invoice bookmark", after.Outlines[0].Title);
        var files = after.Internals.Catalog.Elements.GetDictionary("/Names")!.Elements.GetDictionary("/EmbeddedFiles")!.Elements.GetArray("/Names")!;
        Assert.AreEqual(4, files.Elements.Count);
        var support = (PdfDictionary)((PdfReference)files.Elements[3]).Value;
        CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("supporting information"), support.Elements.GetDictionary("/EF")!.Elements.GetDictionary("/F")!.Stream.UnfilteredValue);
        StringAssert.Contains(Encoding.UTF8.GetString(after.Internals.Catalog.Elements.GetDictionary("/Metadata")!.Stream.UnfilteredValue), "Preserved rights");
        StringAssert.Contains(Encoding.UTF8.GetString(after.Internals.Catalog.Elements.GetDictionary("/Metadata")!.Stream.UnfilteredValue), "urn:example:support#");
        Assert.IsNotNull(after.Internals.Catalog.Elements.GetArray("/OutputIntents"));
    }

    [TestMethod]
    [DataRow("shared-stream", "shared")]
    [DataRow("shared-af-only", "shared")]
    [DataRow("complex-tree", "flat")]
    [DataRow("pdfua", "conformance")]
    [DataRow("unknown-invoice", "metadata invoice")]
    public async Task UnsupportedSourcePreservesDestination(string kind, string reason)
    {
        using var source = ModifyFixture(document =>
        {
            var catalog = document.Internals.Catalog;
            if (kind == "shared-stream" || kind == "shared-af-only") AddSupport(document, true);
            if (kind == "shared-af-only")
            {
                var entries = catalog.Elements.GetDictionary("/Names")!.Elements.GetDictionary("/EmbeddedFiles")!.Elements.GetArray("/Names")!;
                entries.Elements.RemoveAt(3);
                entries.Elements.RemoveAt(2);
            }
            if (kind == "complex-tree") catalog.Elements.GetDictionary("/Names")!.Elements.GetDictionary("/EmbeddedFiles")!.Elements["/Kids"] = new PdfArray();
            if (kind == "pdfua" || kind == "unknown-invoice")
            {
                var metadata = catalog.Elements.GetDictionary("/Metadata")!;
                string xml = Encoding.UTF8.GetString(metadata.Stream.UnfilteredValue);
                if (kind == "pdfua") xml = xml.Replace("</rdf:RDF>", "<rdf:Description xmlns:pdfuaid='http://www.aiim.org/pdfua/ns/id/' pdfuaid:part='1'/></rdf:RDF>");
                else xml = xml.Replace("</rdf:RDF>", "<rdf:Description xmlns:fx='urn:factur-x:pdfa:CrossIndustryDocument:invoice:1p0#' fx:DocumentFileName='unknown-invoice.xml'/></rdf:RDF>");
                metadata.Stream.Value = Encoding.UTF8.GetBytes(xml);
                metadata.Elements.Remove("/Filter");
            }
        });
        using var target = new MemoryStream();
        target.Write(new byte[] { 7, 8 });
        var error = await Assert.ThrowsExactlyAsync<NotSupportedException>(() => InvoicePdfProcessor.SaveToPdfA3Async(target,
            ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII, source,
            new InvoiceProvider().CreateInvoice(), new ProbeVerifier(true)));
        StringAssert.Contains(error.Message, reason);
        CollectionAssert.AreEqual(new byte[] { 7, 8 }, target.ToArray());
    }

    internal static void AddCustomMetadata(PdfDocument document)
    {
        var metadata = document.Internals.Catalog.Elements.GetDictionary("/Metadata")!;
        var xmp = XDocument.Parse(Encoding.UTF8.GetString(metadata.Stream.UnfilteredValue));
        XNamespace rdf = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";
        XNamespace dc = "http://purl.org/dc/elements/1.1/";
        XNamespace schema = "http://www.aiim.org/pdfa/ns/schema#";
        using var resource = typeof(InvoicePdfProcessor).Assembly.GetManifestResourceStream("ZUGFeRD.PDF.Resources.PdfMetadataTemplate-2.3.xml")!;
        var template = XDocument.Load(resource);
        var entry = template.Descendants(schema + "namespaceURI").Single().Parent!;
        entry.Element(schema + "namespaceURI")!.Value = "urn:example:support#";
        entry.Element(schema + "prefix")!.Value = "support";
        entry.Element(schema + "schema")!.Value = "Support metadata";
        XNamespace extension = "http://www.aiim.org/pdfa/ns/extension/";
        xmp.Descendants(rdf + "RDF").Single().Add(new XElement(template.Descendants(extension + "schemas").Single().Parent!));
        xmp.Descendants(rdf + "RDF").Single().Add(new XElement(rdf + "Description", new XAttribute(rdf + "about", ""),
            new XElement(dc + "rights", new XElement(rdf + "Alt", new XElement(rdf + "li", new XAttribute(XNamespace.Xml + "lang", "x-default"), "Preserved rights"))), new XElement(XName.Get("Version", "urn:example:support#"), "preserved")));
        metadata.Stream.Value = Encoding.UTF8.GetBytes(xmp.ToString());
        metadata.Elements.Remove("/Filter");
    }

    internal static MemoryStream ModifyFixture(Action<PdfDocument> change)
    {
        using var input = File.OpenRead(Fixture);
        using var document = PdfReader.Open(input, PdfDocumentOpenMode.Modify);
        document.Options.ManualXmpGeneration = true;
        change(document);
        var output = new MemoryStream();
        document.Save(output, false);
        output.Position = 0;
        return output;
    }

    internal static void AddSupport(PdfDocument document, bool shareInvoiceStream)
    {
        var catalog = document.Internals.Catalog;
        var files = catalog.Elements.GetDictionary("/Names")!.Elements.GetDictionary("/EmbeddedFiles")!.Elements.GetArray("/Names")!;
        var invoice = files.Elements[1] is PdfReference r ? (PdfDictionary)r.Value : (PdfDictionary)files.Elements[1];
        PdfDictionary data;
        if (shareInvoiceStream) data = invoice.Elements.GetDictionary("/EF")!.Elements.GetDictionary("/F")!;
        else
        {
            data = new PdfDictionary(document);
            data.CreateStream(Encoding.UTF8.GetBytes("supporting information"));
            data.Elements["/Type"] = new PdfName("/EmbeddedFile");
            data.Elements["/Subtype"] = new PdfName("/text/plain");
            var parameters = new PdfDictionary();
            parameters.Elements["/ModDate"] = new PdfString("D:20261208000000Z");
            data.Elements["/Params"] = parameters;
            document.Internals.AddObject(data);
        }
        var support = new PdfDictionary(document);
        support.Elements["/Type"] = new PdfName("/Filespec");
        support.Elements["/F"] = new PdfString("support.txt");
        support.Elements["/UF"] = new PdfString("support.txt");
        support.Elements["/AFRelationship"] = new PdfName("/Supplement");
        var ef = new PdfDictionary();
        ef.Elements["/F"] = data.Reference!;
        support.Elements["/EF"] = ef;
        document.Internals.AddObject(support);
        files.Elements.Add(new PdfString("support.txt"));
        files.Elements.Add(support.Reference!);
        catalog.Elements.GetArray("/AF")!.Elements.Add(support.Reference!);
    }

    [TestMethod]
    [DataRow(ZUGFeRDVersion.Version23, Profile.Basic, ZUGFeRDFormats.CII)]
    [DataRow(ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.UBL)]
    [DataRow(ZUGFeRDVersion.Version252, Profile.XRechnung1, ZUGFeRDFormats.CII)]
    [DataRow(ZUGFeRDVersion.Version252, Profile.EReporting, ZUGFeRDFormats.CII)]
    public async Task UnsupportedPackagingFailsBeforeValidation(ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format)
    {
        using var source = new MemoryStream();
        using var target = new MemoryStream(new byte[] { 4, 5 });
        var verifier = new ProbeVerifier(true);
        await Assert.ThrowsExactlyAsync<UnsupportedException>(() => InvoicePdfProcessor.SaveToPdfA3Async(target,
            version, profile, format, source, new InvoiceProvider().CreateInvoice(), verifier));
        Assert.AreEqual(0, verifier.Calls);
        CollectionAssert.AreEqual(new byte[] { 4, 5 }, target.ToArray());
    }

    [TestMethod]
    public async Task SameSourceAndDestinationIsRejectedWithoutMovingStream()
    {
        using var shared = new MemoryStream(File.ReadAllBytes(Fixture));
        shared.Position = 7;
        byte[] before = shared.ToArray();
        var error = await Assert.ThrowsExactlyAsync<ArgumentException>(() => InvoicePdfProcessor.SaveToPdfA3Async(shared,
            ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII, shared,
            new InvoiceProvider().CreateInvoice(), new ProbeVerifier(false)));
        Assert.AreEqual("pdfSourceStream", error.ParamName);
        Assert.AreEqual(7L, shared.Position);
        CollectionAssert.AreEqual(before, shared.ToArray());
    }

    private sealed class SequenceVerifier : IPdfA3Verifier
    {
        private int calls;
        public Task<bool> IsPdfA3BAsync(Stream pdf, CancellationToken cancellationToken) => Task.FromResult(++calls == 1);
    }

    internal sealed class ProbeVerifier(bool result) : IPdfA3Verifier
    {
        internal int Calls { get; private set; }
        public Task<bool> IsPdfA3BAsync(Stream pdf, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(result);
        }
    }
}
