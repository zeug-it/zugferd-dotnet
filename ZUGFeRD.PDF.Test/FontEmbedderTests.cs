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
using System.Diagnostics;
using System.Text;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace ZUGFeRD.PDF.Test;

/// <summary>
/// Needs Arial, Times New Roman and Courier New, or the metric-compatible Liberation fonts (Debian/Ubuntu: fonts-liberation).
/// </summary>
[TestClass]
public class FontEmbedderTests
{
    [TestMethod]
    [DataRow("Type1", "Helvetica", false, "Arial", "LiberationSans")] // standard 14 font
    [DataRow("Type1", "Helvetica-BoldOblique", false, "Arial Bold Italic", "LiberationSans-BoldItalic")]
    [DataRow("Type1", "Arial-BoldMT", true, "Arial Bold", "LiberationSans-Bold")]
    [DataRow("TrueType", "Times-Roman", true, "Times New Roman", "LiberationSerif")]
    [DataRow("TrueType", "Arial,Bold", true, "Arial Bold", "LiberationSans-Bold")]
    [DataRow("TrueType", "ABCDEF+CourierNewPS-ItalicMT", true, "Courier New Italic", "LiberationMono-Italic")]
    public async Task EmbedsTheMatchingStyleAsSubset(string subtype, string baseFont, bool hasDescriptor, string microsoftFont, string liberationFont)
    {
        byte[] output = await _SaveAsync(_CreatePdf(subtype, baseFont, hasDescriptor));

        using var document = PdfReader.Open(new MemoryStream(output), PdfDocumentOpenMode.Import);
        PdfDictionary font = _GetFont(document.Pages[0].Resources);
        PdfDictionary program = font.Elements.GetDictionary("/FontDescriptor")!.Elements.GetDictionary("/FontFile2")!;
        InstalledFont installed = FontInfoProvider.GetInstalledFonts().First(candidate => !candidate.IsCollection &&
            (candidate.FamilyName == microsoftFont || Path.GetFileNameWithoutExtension(candidate.FilePath).StartsWith(liberationFont + "-Regular") || Path.GetFileNameWithoutExtension(candidate.FilePath) == liberationFont));
        // the bold and italic files differ from the regular one in their widths or in the head table
        Assert.AreEqual(_ReadMacStyle(File.ReadAllBytes(installed.FilePath)), _ReadMacStyle(program.Stream.UnfilteredValue));
        Assert.IsTrue(program.Stream.UnfilteredValue.Length < new FileInfo(installed.FilePath).Length / 2, "The font is not a subset.");

        StringAssert.Contains(Encoding.Latin1.GetString(output), "<pdfaid:part>3</pdfaid:part>");
        await _AssertPdfA3Async(output);
    }


    [TestMethod]
    public async Task EmbedsAFontUsedOnlyInsideAFormXObject()
    {
        byte[] output = await _SaveAsync(_CreatePdf("Type1", "Helvetica", hasDescriptor: false, insideForm: true));

        using var document = PdfReader.Open(new MemoryStream(output), PdfDocumentOpenMode.Import);
        PdfDictionary form = document.Pages[0].Resources.Elements.GetDictionary("/XObject")!.Elements.GetDictionary("/X0")!;
        Assert.IsTrue(_GetFont(form.Elements.GetDictionary("/Resources")!).Elements.GetDictionary("/FontDescriptor")!.Elements.ContainsKey("/FontFile2"));
        await _AssertPdfA3Async(output);
    }


    [TestMethod]
    [DataRow("Type0", "ArialMT")] // glyph numbers of an unknown font version
    [DataRow("Type1", "ZapfDingbats")]
    [DataRow("TrueType", "NoSuchFont-Bold")]
    public async Task ThrowsForAUsedFontThatCannotBeEmbedded(string subtype, string baseFont)
    {
        using var target = new MemoryStream();

        var error = await Assert.ThrowsExactlyAsync<SaveFailedException>(() => _SaveAsync(_CreatePdf(subtype, baseFont, hasDescriptor: true), target));

        StringAssert.Contains(error.Message, $"'{baseFont}'");
        Assert.IsNull(error.InnerException); // not wrapped in a second SaveFailedException
        Assert.AreEqual(0, target.Length);
    }


    [TestMethod]
    [DataRow("/Type", null)]
    [DataRow("/Type", "/Foo")]
    [DataRow("/FontFile2", "null")]
    [DataRow("/FontFile2", "99 0 R")] // object does not exist
    [DataRow("/FontFile2", "<< >>")] // no stream
    public async Task ThrowsForAFontThatOnlyLooksEmbedded(string key, string? value)
    {
        foreach (string subtype in new[] { "TrueType", "Type0" })
        {
            using var target = new MemoryStream();
            MemoryStream source = _SetEntry(_CreatePdf(subtype, "NoSuchFont", hasDescriptor: true), key, value);

            var error = await Assert.ThrowsExactlyAsync<SaveFailedException>(() => _SaveAsync(source, target), subtype);

            StringAssert.Contains(error.Message, "'NoSuchFont'");
            Assert.AreEqual(0, target.Length);
        }
    }


    [TestMethod]
    [DataRow("/Type", null)]
    [DataRow("/FontFile2", "null")]
    [DataRow("/FontFile2", "99 0 R")]
    [DataRow("/FontFile", "null")]
    public async Task EmbedsAFontThatOnlyLooksEmbedded(string key, string? value)
    {
        foreach (string encoding in new[] { "WinAnsiEncoding", "MacRomanEncoding" })
        {
            byte[] output = await _SaveAsync(_SetEntry(_CreatePdf("TrueType", "ArialMT", hasDescriptor: true, encoding: encoding), key, value));

            using var document = PdfReader.Open(new MemoryStream(output), PdfDocumentOpenMode.Import);
            PdfDictionary font = _GetFont(document.Pages[0].Resources);
            Assert.AreEqual("/Font", font.Elements.GetName("/Type"));
            Assert.IsGreaterThan(0, font.Elements.GetDictionary("/FontDescriptor")!.Elements.GetDictionary("/FontFile2")!.Stream.Length);
            if (encoding == "WinAnsiEncoding") // the other font keeps its entries, and the test PDF has no /Widths
            {
                await _AssertPdfA3Async(output);
            }
        }
    }


    [TestMethod]
    [DataRow("null")]
    [DataRow("[ ]")]
    public async Task ThrowsForACompositeFontWithoutDescendant(string descendants)
    {
        MemoryStream source = _SetEntry(_CreatePdf("Type0", "ArialMT", hasDescriptor: true), "/DescendantFonts", descendants);

        var error = await Assert.ThrowsExactlyAsync<SaveFailedException>(() => _SaveAsync(source));

        StringAssert.Contains(error.Message, "'ArialMT' (Type0)");
    }


    [TestMethod]
    public void ReportsAMissingFontOnAMachineWithoutFonts()
    {
        using var document = PdfReader.Open(_CreatePdf("Type1", "Helvetica", hasDescriptor: false), PdfDocumentOpenMode.Modify);

        string failure = FontEmbedder.EmbedMissingFonts(document, () => Array.Empty<InstalledFont>()).Single();

        Assert.AreEqual("'Helvetica' (Type1): no matching font is installed.", failure);
    }


    [TestMethod]
    [DataRow("Type0", "ArialMT")]
    [DataRow("TrueType", "NoSuchFont-Bold")]
    public async Task IgnoresAnUnusedFontThatCannotBeEmbedded(string subtype, string baseFont)
    {
        byte[] output = await _SaveAsync(_CreatePdf(subtype, baseFont, hasDescriptor: true, content: "0 0 10 10 re f"));

        StringAssert.Contains(Encoding.Latin1.GetString(output), "<pdfaid:part>3</pdfaid:part>");
        await _AssertPdfA3Async(output);
    }


    [TestMethod]
    [DataRow("BT /F#30 12 Tf (Rechnung) Tj ET", null)] // escaped name
    [DataRow("0 0 10 10 re f", "/RunLengthDecode")] // unreadable, so the font may be used
    public void ReportsAFontThatMayBeUsed(string content, string? filter)
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "NoSuchFont", hasDescriptor: true, content: content, filter: filter), PdfDocumentOpenMode.Modify);

        Assert.HasCount(1, FontEmbedder.EmbedMissingFonts(document, () => Array.Empty<InstalledFont>()));
    }


    [TestMethod]
    public void TheScanForUsedFontsIsLimited()
    {
        PdfDocument Open(string content) => PdfReader.Open(_CreatePdf("TrueType", "NoSuchFont", hasDescriptor: true, content: content), PdfDocumentOpenMode.Modify);
        using var manyNames = Open(string.Concat(Enumerable.Range(0, 100_000).Select(i => $"/N{i} gs\n")));
        using var tooLarge = Open(new string(' ', 20 * 1024 * 1024 + 1));

        Assert.HasCount(1, FontEmbedder.FindUnusedFonts(manyNames, TimeSpan.FromMinutes(1)));
        // beyond a limit no font counts as unused
        Assert.IsEmpty(FontEmbedder.FindUnusedFonts(manyNames, TimeSpan.Zero));
        Assert.IsEmpty(FontEmbedder.FindUnusedFonts(tooLarge, TimeSpan.FromMinutes(1)));
        Assert.HasCount(1, FontEmbedder.EmbedMissingFonts(tooLarge, () => Array.Empty<InstalledFont>()));
    }


    [TestMethod]
    public void FontsSharingOneDescendantArrayAreScannedOnce()
    {
        const int count = 20_000;
        using var document = PdfReader.Open(_CreatePdf("TrueType", "NoSuchFont", hasDescriptor: true, content: "0 0 10 10 re f"), PdfDocumentOpenMode.Modify);
        PdfReference AddFont()
        {
            var font = new PdfDictionary(document);
            font.Elements.SetName("/Type", "/Font");
            document.Internals.AddObject(font);
            return font.Reference!;
        }
        var descendants = new PdfArray(document, Enumerable.Range(0, count).Select(_ => (PdfItem)AddFont()).ToArray());
        document.Internals.AddObject(descendants);
        var fonts = Enumerable.Range(0, count).Select(_ => AddFont()).ToArray();
        foreach (PdfReference font in fonts)
        {
            ((PdfDictionary)font.Value).Elements["/DescendantFonts"] = descendants.Reference!;
        }
        var state = new PdfDictionary(document);
        state.Elements["/Font"] = new PdfArray(document, fonts);
        document.Internals.AddObject(state);

        // only the font of the page is unused; 400 million steps would exceed the time limit and return no font
        Assert.HasCount(1, FontEmbedder.FindUnusedFonts(document, TimeSpan.FromSeconds(2)));
    }


    [TestMethod]
    [DataRow("/Contents")]
    [DataRow("/Pattern")]
    [DataRow("shared dictionary")] // one dictionary as /XObject and /Pattern
    public void TextInAStreamThatPretendsToBeAnImageCountsAsUse(string usage)
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "NoSuchFont", hasDescriptor: true, content: "0 0 10 10 re f"), PdfDocumentOpenMode.Modify);
        PdfDictionary stream = _AddStream(document, "BT /F0 12 Tf (Rechnung) Tj ET");
        stream.Elements.SetName("/Subtype", "/Image");
        PdfDictionary resources = document.Pages[0].Resources;
        _AddResource(document, resources, "/XObject", stream); // the same stream may be listed as image, too
        if (usage == "/Contents")
        {
            document.Pages[0].Elements["/Contents"] = stream.Reference!;
        }
        else if (usage == "/Pattern")
        {
            _AddResource(document, resources, "/Pattern", stream);
        }
        else
        {
            PdfDictionary shared = resources.Elements.GetDictionary("/XObject")!;
            document.Internals.AddObject(shared);
            resources.Elements["/XObject"] = shared.Reference!;
            resources.Elements["/Pattern"] = shared.Reference!;
        }

        Assert.IsEmpty(FontEmbedder.FindUnusedFonts(document, TimeSpan.FromMinutes(1)));
    }


    [TestMethod]
    public void ImagesAndFontProgramsAreNotScanned()
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "NoSuchFont", hasDescriptor: true, content: "0 0 10 10 re f"), PdfDocumentOpenMode.Modify);
        string tooLarge = new string(' ', 20 * 1024 * 1024 + 1);
        PdfDictionary image = _AddStream(document, tooLarge);
        image.Elements.SetName("/Subtype", "/Image");
        PdfDictionary mask = _AddStream(document, tooLarge);
        mask.Elements.SetName("/Subtype", "/Image");
        image.Elements["/SMask"] = mask.Reference!;
        _AddResource(document, document.Pages[0].Resources, "/XObject", image);
        var descriptor = new PdfDictionary(document);
        descriptor.Elements.SetName("/Type", "/FontDescriptor");
        descriptor.Elements["/FontFile2"] = _AddStream(document, tooLarge).Reference!;
        document.Internals.AddObject(descriptor);

        Assert.HasCount(1, FontEmbedder.FindUnusedFonts(document, TimeSpan.FromMinutes(1)));
    }


    [TestMethod]
    public void ADescendantFontThatIsNotInAnArrayCountsAsUsed()
    {
        using var document = PdfReader.Open(_CreatePdf("Type0", "ArialMT", hasDescriptor: true), PdfDocumentOpenMode.Modify);
        PdfDictionary font = _GetFont(document.Pages[0].Resources);
        font.Elements["/DescendantFonts"] = font.Elements.GetArray("/DescendantFonts")!.Elements[0];

        Assert.HasCount(1, FontEmbedder.EmbedMissingFonts(document, () => Array.Empty<InstalledFont>()));
    }


    [TestMethod]
    public void TheTimeLimitAppliesToStreamsWithoutNames()
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "NoSuchFont", hasDescriptor: true, content: "0 0 10 10 re f"), PdfDocumentOpenMode.Modify);
        int checks = 0;

        FontEmbedder.FindUsedNames(document, new HashSet<string> { "/F0" }, new HashSet<PdfItem>(), () => checks++);
        int checksBefore = checks;
        for (int i = 0; i < 100; i++)
        {
            _AddStream(document, "");
        }
        checks = 0;
        FontEmbedder.FindUsedNames(document, new HashSet<string> { "/F0" }, new HashSet<PdfItem>(), () => checks++);

        Assert.IsGreaterThanOrEqualTo(checksBefore + 100, checks);
    }


    [TestMethod]
    public void FontNamesOverTheLimitAreRejectedWithoutProcessingThem()
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "Placeholder", hasDescriptor: true), PdfDocumentOpenMode.Modify);
        var name = new PdfNameObject(document, "/" + new string('N', 5_000_000));
        document.Internals.AddObject(name);
        PdfDictionary fonts = document.Pages[0].Resources.Elements.GetDictionary("/Font")!;
        for (int i = 0; i < 100; i++)
        {
            var font = new PdfDictionary(document);
            font.Elements.SetName("/Type", "/Font");
            font.Elements.SetName("/Subtype", "/Type1");
            font.Elements.SetName("/Encoding", "/WinAnsiEncoding");
            font.Elements["/BaseFont"] = name.Reference!;
            document.Internals.AddObject(font);
            fonts.Elements["/F0" + (i == 0 ? "" : "x" + i)] = font.Reference!;
        }

        var elapsed = Stopwatch.StartNew();
        string failure = FontEmbedder.EmbedMissingFonts(document, () => new[] { new InstalledFont("Arial", "Arial.ttf", isCollection: false, isEmbeddable: true, isSubsettable: true) }).Single();

        StringAssert.Contains(failure, "exceeds 127 characters");
        Assert.IsTrue(elapsed.Elapsed < TimeSpan.FromSeconds(5), elapsed.Elapsed.ToString()); // 21 s when every font processes the whole name
    }


    [TestMethod]
    public void ReportsAFontSelectedByTheGraphicsState()
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "NoSuchFont", hasDescriptor: true, content: "/G0 gs BT (Rechnung) Tj ET"), PdfDocumentOpenMode.Modify);
        var state = new PdfDictionary(document);
        state.Elements["/Font"] = new PdfArray(document, _GetFont(document.Pages[0].Resources).Reference!, new PdfInteger(12));
        var states = new PdfDictionary(document);
        states.Elements["/G0"] = state;
        document.Pages[0].Resources.Elements["/ExtGState"] = states;

        Assert.HasCount(1, FontEmbedder.EmbedMissingFonts(document, () => Array.Empty<InstalledFont>()));
    }


    [TestMethod]
    public void OtherEncodingsAndFontsThatForbidSubsettingGetTheWholeFile()
    {
        InstalledFont arial = _FindArial();
        long fileSize = new FileInfo(arial.FilePath).Length;
        foreach (var (encoding, isSubsettable) in new[] { ("MacRomanEncoding", true), ("WinAnsiEncoding", false) })
        {
            using var document = PdfReader.Open(_CreatePdf("TrueType", "ArialMT", hasDescriptor: true, encoding: encoding), PdfDocumentOpenMode.Modify);
            var installed = new InstalledFont("Arial", arial.FilePath, isCollection: false, isEmbeddable: true, isSubsettable: isSubsettable);

            Assert.IsEmpty(FontEmbedder.EmbedMissingFonts(document, () => new[] { installed }));

            PdfDictionary font = _GetFont(document.Pages[0].Resources);
            Assert.AreEqual("/" + encoding, font.Elements.GetName("/Encoding"));
            Assert.AreEqual(fileSize, font.Elements.GetDictionary("/FontDescriptor")!.Elements.GetDictionary("/FontFile2")!.Stream.UnfilteredValue.Length);
        }
    }


    [TestMethod]
    public void FontsFromTheSameFileShareOneFontProgram()
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "ArialMT", hasDescriptor: true, encoding: "MacRomanEncoding"), PdfDocumentOpenMode.Modify);
        PdfDictionary fonts = document.Pages[0].Resources.Elements.GetDictionary("/Font")!;
        for (int i = 1; i <= 3; i++)
        {
            var font = new PdfDictionary(document);
            foreach (string key in new[] { "/Type", "/Subtype", "/BaseFont", "/Encoding" })
            {
                font.Elements[key] = _GetFont(document.Pages[0].Resources).Elements[key]!.Clone();
            }
            var descriptor = new PdfDictionary(document);
            descriptor.Elements.SetName("/Type", "/FontDescriptor");
            descriptor.Elements.SetInteger("/Flags", 32);
            document.Internals.AddObject(descriptor);
            font.Elements["/FontDescriptor"] = descriptor.Reference!;
            document.Internals.AddObject(font);
            fonts.Elements["/F" + i] = font.Reference!;
        }

        Assert.IsEmpty(FontEmbedder.EmbedMissingFonts(document, FontInfoProvider.GetInstalledFonts));

        var programs = Enumerable.Range(0, 4)
            .Select(i => (PdfReference)fonts.Elements.GetDictionary("/F" + i)!.Elements.GetDictionary("/FontDescriptor")!.Elements["/FontFile2"]!);
        Assert.AreEqual(1, programs.Select(program => program.ObjectNumber).Distinct().Count());
        Assert.AreEqual(1, document.Internals.GetAllObjects().OfType<PdfDictionary>().Count(item => item.Elements.ContainsKey("/Length1")));
    }


    [TestMethod]
    public void ReportedFontNamesCannotForgeLogEntries()
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "Placeholder", hasDescriptor: true), PdfDocumentOpenMode.Modify);
        _GetFont(document.Pages[0].Resources).Elements["/BaseFont"] = new PdfName("/Evil\r\nERROR forged\u2028\u202E\u200B\uDB40\uDC41" + new string('x', 500));

        string failure = FontEmbedder.EmbedMissingFonts(document, () => Array.Empty<InstalledFont>()).Single();

        StringAssert.StartsWith(failure, "'Evil??ERROR forged?????xxx");
        Assert.IsTrue(failure.Length < 200, failure);
    }


    [TestMethod]
    public void RestrictedFontsAreReportedAndNotEmbedded()
    {
        using var document = PdfReader.Open(_CreatePdf("TrueType", "ArialMT", hasDescriptor: true), PdfDocumentOpenMode.Modify);
        var restricted = new InstalledFont("Arial", _FindArial().FilePath, isCollection: false, isEmbeddable: false, isSubsettable: true);

        string failure = FontEmbedder.EmbedMissingFonts(document, () => new[] { restricted }).Single();

        StringAssert.Contains(failure, "'ArialMT'");
        StringAssert.Contains(failure, "fsType");
        Assert.IsFalse(failure.Contains(Path.GetDirectoryName(restricted.FilePath)!), failure);
        Assert.IsFalse(_GetFont(document.Pages[0].Resources).Elements.GetDictionary("/FontDescriptor")!.Elements.ContainsKey("/FontFile2"));
    }


    [TestMethod]
    public async Task InstalledFontsAreNotRequestedWhenEveryFontIsEmbedded()
    {
        byte[] embedded = await _SaveAsync(_CreatePdf("Type1", "Helvetica", hasDescriptor: false));
        using var document = PdfReader.Open(new MemoryStream(embedded), PdfDocumentOpenMode.Modify);

        Assert.IsEmpty(FontEmbedder.EmbedMissingFonts(document, () => throw new InvalidOperationException("scanned")));
    }


    [TestMethod]
    [DataRow("ArialMT", "arial")]
    [DataRow("Arial-BoldMT", "arialbold")]
    [DataRow("TimesNewRomanPS-BoldItalicMT", "timesnewromanbolditalic")]
    [DataRow("Helvetica-Oblique", "arialitalic")]
    [DataRow("Times-Roman", "timesnewroman")]
    [DataRow("Courier-Bold", "couriernewbold")]
    [DataRow("TrebuchetMS-Bold", "trebuchetmsbold")]
    public void CandidateNamesKeepTheStyle(string baseFont, string expected)
    {
        CollectionAssert.Contains(FontEmbedder.GetCandidateNames(baseFont).ToList(), expected);
    }


    /// <summary>
    /// Changes an entry of the fonts, or of the font descriptors for /FontFile and /FontFile2. Without a value the entry is removed.
    /// </summary>
    private static MemoryStream _SetEntry(MemoryStream source, string key, string? value)
    {
        using var document = PdfReader.Open(source, PdfDocumentOpenMode.Modify);
        string type = key.StartsWith("/FontFile") ? "/FontDescriptor" : "/Font";
        foreach (PdfDictionary dictionary in document.Internals.GetAllObjects().OfType<PdfDictionary>().Where(item => item.Elements.GetName("/Type") == type))
        {
            if (value == null)
            {
                dictionary.Elements.Remove(key);
            }
            else if (key != "/DescendantFonts" || dictionary.Elements.ContainsKey(key))
            {
                dictionary.Elements[key] = new PdfLiteral(value);
            }
        }

        var stream = new MemoryStream();
        document.Save(stream, false);
        stream.Position = 0;
        return stream;
    }


    private static PdfDictionary _AddStream(PdfDocument document, string content)
    {
        var stream = new PdfDictionary(document);
        stream.CreateStream(Encoding.ASCII.GetBytes(content));
        document.Internals.AddObject(stream);
        return stream;
    }


    private static void _AddResource(PdfDocument document, PdfDictionary resources, string category, PdfDictionary resource)
    {
        var entries = new PdfDictionary(document);
        entries.Elements["/R0"] = resource.Reference!;
        resources.Elements[category] = entries;
    }


    private static InstalledFont _FindArial()
    {
        return FontInfoProvider.GetInstalledFonts().First(font => !font.IsCollection && font.FamilyName is ("Arial" or "Liberation Sans"));
    }


    private static async Task<byte[]> _SaveAsync(Stream source)
    {
        using var target = new MemoryStream();
        await _SaveAsync(source, target);
        return target.ToArray();
    }


    private static Task _SaveAsync(Stream source, Stream target)
    {
        return InvoicePdfProcessor.SaveToPdfAsync(target, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, source, new InvoiceProvider().CreateInvoice());
    }


    private static async Task _AssertPdfA3Async(byte[] pdf)
    {
        string? executable = Environment.GetEnvironmentVariable("VERAPDF_EXECUTABLE");
        if (!string.IsNullOrEmpty(executable))
        {
            Assert.IsTrue(await new VeraPdfA3Verifier(executable).IsPdfA3BAsync(new MemoryStream(pdf), CancellationToken.None));
        }
    }


    private static PdfDictionary _GetFont(PdfDictionary resources)
    {
        return resources.Elements.GetDictionary("/Font")!.Elements.GetDictionary("/F0")!;
    }


    private static int _ReadMacStyle(byte[] font)
    {
        int tableCount = (font[4] << 8) | font[5];
        int record = Enumerable.Range(0, tableCount).Select(i => 12 + 16 * i).Single(i => Encoding.ASCII.GetString(font, i, 4) == "head");
        int offset = (font[record + 8] << 24) | (font[record + 9] << 16) | (font[record + 10] << 8) | font[record + 11];
        return (font[offset + 44] << 8) | font[offset + 45];
    }


    /// <summary>
    /// One page with the text "Rechnung" in a font that is not embedded.
    /// </summary>
    private static MemoryStream _CreatePdf(string subtype, string baseFont, bool hasDescriptor, bool insideForm = false, string encoding = "WinAnsiEncoding", string content = "BT /F0 12 Tf 50 700 Td (Rechnung) Tj ET", string? filter = null)
    {
        using var document = new PdfDocument();
        PdfPage page = document.AddPage();
        PdfDictionary Add(PdfDictionary dictionary)
        {
            document.Internals.AddObject(dictionary);
            return dictionary;
        }

        PdfDictionary font = Add(new PdfDictionary(document));
        font.Elements.SetName("/Type", "/Font");
        font.Elements.SetName("/Subtype", "/" + subtype);
        font.Elements.SetName("/BaseFont", "/" + baseFont);
        PdfDictionary describedFont = font;
        if (subtype == "Type0")
        {
            font.Elements.SetName("/Encoding", "/Identity-H");
            describedFont = Add(new PdfDictionary(document));
            describedFont.Elements.SetName("/Type", "/Font");
            describedFont.Elements.SetName("/Subtype", "/CIDFontType2");
            describedFont.Elements.SetName("/BaseFont", "/" + baseFont);
            font.Elements["/DescendantFonts"] = new PdfArray(document, describedFont.Reference!);
        }
        else if (baseFont != "ZapfDingbats")
        {
            font.Elements.SetName("/Encoding", "/" + encoding);
        }
        if (hasDescriptor)
        {
            PdfDictionary descriptor = Add(new PdfDictionary(document));
            descriptor.Elements.SetName("/Type", "/FontDescriptor");
            descriptor.Elements.SetName("/FontName", "/" + baseFont);
            descriptor.Elements.SetInteger("/Flags", 32);
            describedFont.Elements["/FontDescriptor"] = descriptor.Reference!;
        }

        var fonts = new PdfDictionary(document);
        fonts.Elements["/F0"] = font.Reference!;
        byte[] text = Encoding.ASCII.GetBytes(content);
        if (insideForm)
        {
            PdfDictionary form = Add(new PdfDictionary(document));
            form.CreateStream(text);
            form.Elements.SetName("/Type", "/XObject");
            form.Elements.SetName("/Subtype", "/Form");
            form.Elements["/BBox"] = new PdfLiteral("[0 0 600 850]");
            var formResources = new PdfDictionary(document);
            formResources.Elements["/Font"] = fonts;
            form.Elements["/Resources"] = formResources;
            var forms = new PdfDictionary(document);
            forms.Elements["/X0"] = form.Reference!;
            page.Resources.Elements["/XObject"] = forms;
            text = Encoding.ASCII.GetBytes("/X0 Do");
        }
        else
        {
            page.Resources.Elements["/Font"] = fonts;
        }
        PdfDictionary pageContent = page.Contents.AppendContent();
        pageContent.CreateStream(text);
        if (filter != null)
        {
            pageContent.Elements.SetName("/Filter", filter);
        }

        var stream = new MemoryStream();
        document.Save(stream, false);
        stream.Position = 0;
        return stream;
    }
}
