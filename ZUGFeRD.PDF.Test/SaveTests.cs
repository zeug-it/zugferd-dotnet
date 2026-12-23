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
using System.Formats.Asn1;
using System.Reflection.Metadata;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Structure;
using PdfSharp.Quality;
using ZUGFeRD;
using ZUGFeRD.PDF;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ZUGFeRD.PDF.Test
{
    [TestClass]
    public sealed class SaveTests : TestBase
    {
        private static void _AssertEmbeddedInvoice(InvoiceDescriptor expected, Profile expectedProfile, InvoiceDescriptor embedded)
        {
            Assert.AreEqual(expectedProfile, embedded.Profile);
            Assert.AreEqual(expected.InvoiceNo, embedded.InvoiceNo);
            Assert.AreEqual(expected.GrandTotalAmount, embedded.GrandTotalAmount);
            Assert.HasCount(expected.TradeLineItems.Count, embedded.TradeLineItems);
        } // !_AssertEmbeddedInvoice()


        [TestMethod]
        public async Task Unsupported252PdfPreservesDestination()
        {
            var invoice = new InvoiceProvider().CreateInvoice();
            using var source = new MemoryStream();
            using var target = new MemoryStream(new byte[] { 1, 2, 3 });
            var error = await Assert.ThrowsExactlyAsync<UnsupportedException>(() =>
                InvoicePdfProcessor.SaveToPdfAsync(target, ZUGFeRDVersion.Version252, Profile.Comfort,
                    ZUGFeRDFormats.CII, source, invoice));
            StringAssert.Contains(error.Message, "2.5.2");
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, target.ToArray());
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "original");
                await Assert.ThrowsExactlyAsync<UnsupportedException>(() =>
                    InvoicePdfProcessor.SaveToPdfAsync(path, ZUGFeRDVersion.Version252, Profile.Comfort,
                        ZUGFeRDFormats.CII, _makeSurePathIsCrossPlatformCompatible(@"..\..\..\dummy.pdf"), invoice));
                Assert.AreEqual("original", File.ReadAllText(path));
            }
            finally { File.Delete(path); }
        }

        [TestMethod]
        [DataRow(true, "pdfSourceStream")]
        [DataRow(false, "descriptor")]
        public async Task StreamSaveNamesNullArgument(bool missingSource, string expectedParameter)
        {
            using var source = new MemoryStream();
            using var target = new MemoryStream();
            var exception = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() =>
                InvoicePdfProcessor.SaveToPdfAsync(target, ZUGFeRDVersion.Version23, Profile.Comfort,
                    ZUGFeRDFormats.CII, missingSource ? null! : source, null!));

            Assert.AreEqual(expectedParameter, exception.ParamName);
        }


        [TestMethod]
        public async Task FileSaveNamesNullDescriptor()
        {
            string source = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\dummy.pdf");
            var exception = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() =>
                InvoicePdfProcessor.SaveToPdfAsync("unused.pdf", ZUGFeRDVersion.Version23, Profile.Comfort,
                    ZUGFeRDFormats.CII, source, null!));

            Assert.AreEqual("descriptor", exception.ParamName);
        }


        [TestMethod]
        [DataRow(Profile.XRechnung)]
        [DataRow(Profile.Comfort)]
        public async Task UblIsRejectedAndPreservesDestination(Profile profile)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            string source = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\dummy.pdf");
            string targetPath = Path.GetTempFileName();
            try
            {
                File.WriteAllText(targetPath, "original");
                using var target = new MemoryStream();
                var errors = new[]
                {
                    await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
                        InvoicePdfProcessor.SaveToPdfAsync(targetPath, ZUGFeRDVersion.Version23, profile, ZUGFeRDFormats.UBL, source, invoice)),
                    Assert.ThrowsExactly<ArgumentException>(() =>
                        InvoicePdfProcessor.SaveToPdf(target, ZUGFeRDVersion.Version23, profile, ZUGFeRDFormats.UBL, new MemoryStream(File.ReadAllBytes(source)), invoice)),
                };

                foreach (ArgumentException error in errors)
                {
                    Assert.AreEqual("format", error.ParamName);
                }
                Assert.AreEqual("original", File.ReadAllText(targetPath));
                Assert.AreEqual(0, target.Length);
            }
            finally
            {
                File.Delete(targetPath);
            }
        } // !UblIsRejectedAndPreservesDestination()


        [TestMethod]
        public void EmbeddedResourceNamesMatchRootNamespace()
        {
            // InvoiceDescriptorPdfSaver loads these by exact name; a RootNamespace change would yield a null stream
            string[] expected =
            {
                "ZUGFeRD.PDF.Resources.PdfMetadataTemplate-1.0.xml",
                "ZUGFeRD.PDF.Resources.PdfMetadataTemplate-2.0.xml",
                "ZUGFeRD.PDF.Resources.PdfMetadataTemplate-2.3.xml",
                "ZUGFeRD.PDF.Resources.sRGB-IEC61966-2.1.icc",
            };
            CollectionAssert.AreEquivalent(expected, typeof(InvoicePdfProcessor).Assembly.GetManifestResourceNames());
        } // !EmbeddedResourceNamesMatchRootNamespace()


        [TestMethod]
        public async Task BasicSaveExampleFile()
        {
            string sourcePath = @"..\..\..\dummy.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);

            string targetPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
                await InvoicePdfProcessor.SaveToPdfAsync(targetPath, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourcePath, descriptor);

                _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetPath));
            }
            finally
            {
                File.Delete(targetPath);
            }
        } // !BasicSaveExampleFile()


        [TestMethod]
        public async Task BasicSaveFileAndEmbedFonts()
        {
            string sourcePath = @"..\..\..\not-embedded.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);

            string targetPath = @"output-embedded.pdf";
            targetPath = _makeSurePathIsCrossPlatformCompatible(targetPath);

            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            await InvoicePdfProcessor.SaveToPdfAsync(targetPath, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourcePath, descriptor);

            // very basic test
            string result = System.IO.File.ReadAllText(targetPath);
            Assert.IsTrue(result.Contains("/FontFile") || result.Contains("/FontFile2") || result.Contains("/FontFile3"));

            // load fonts using PDFsharp
            // every font should have its font file embedded
            Dictionary<string, int> fontAppeareanceCount = new Dictionary<string, int>();
            Dictionary<string, bool> fontFileOccurs = new Dictionary<string, bool>();
            PdfDocument document = PdfReader.Open(targetPath);
            Assert.IsTrue(document.Pages.Count > 0);

            var resources = document.Pages[0].Elements.GetDictionary("/Resources");
            Assert.IsNotNull(resources);

            var fonts = resources.Elements.GetDictionary("/Font");
            Assert.IsNotNull(fonts);

            foreach (var value in fonts.Elements.Values)
            {
                var reference = (PdfReference)value;
                var font = document.Internals.GetObject(new PdfObjectID(reference.ObjectNumber)) as PdfDictionary;


                var fontDescriptor = font.Elements.GetDictionary("/FontDescriptor");
                Assert.IsNotNull(fontDescriptor);

                string fontName = fontDescriptor.Elements.GetString("/FontName");
                fontName = fontName.Substring(1);
                if (fontName.Contains("+"))
                {
                    fontName = fontName.Substring(fontName.IndexOf("+") + 1);
                }

                if (!fontAppeareanceCount.ContainsKey(fontName))
                {
                    fontAppeareanceCount.Add(fontName, 1);
                    fontFileOccurs.Add(fontName, false);
                }
                else
                {
                    fontAppeareanceCount[fontName]++;
                }

                if (fontDescriptor.Elements.ContainsKey("/FontFile2"))
                {
                    PdfReference fontFileRef = fontDescriptor.Elements["/FontFile2"] as PdfReference;
                    Assert.IsNotNull(fontFileRef);

                    int fontObjectNumber = fontFileRef.ObjectNumber;
                    PdfObject fontFileObj = document.Internals.GetObject(new PdfObjectID(fontObjectNumber));

                    Assert.IsInstanceOfType(fontFileObj, typeof(PdfDictionary));
                    fontFileOccurs[fontName] = true;                        
                }
            }

            Assert.AreEqual(fontFileOccurs.Count, fontAppeareanceCount.Count);
            Assert.IsTrue(fontFileOccurs.Values.All(x => x));
            Assert.IsTrue(fontAppeareanceCount.Values.All(x => x >= 1));
            _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetPath));
        } // !BasicSaveFileAndEmbedFonts()


        [TestMethod]
        public async Task VeraPdfLikeFontEmbeddingTest()
        {
            // --- Arrange ---
            string sourcePath = @"..\..\..\not-embedded.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);

            string targetPath = @"output-embedded.pdf";
            targetPath = _makeSurePathIsCrossPlatformCompatible(targetPath);

            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();

            // --- Act ---
            await InvoicePdfProcessor.SaveToPdfAsync(
                targetPath,
                ZUGFeRDVersion.Version23,
                Profile.Comfort,
                ZUGFeRDFormats.CII,
                sourcePath,
                descriptor
            );

            Assert.IsTrue(File.Exists(targetPath), "Output PDF was not created.");

            // --- Assert: open pdf and analyse ---
            PdfDocument document = PdfReader.Open(targetPath);
            Assert.IsTrue(document.Pages.Count > 0);

            HashSet<string> usedFonts = new HashSet<string>();
            Dictionary<string, bool> embeddedStatus = new Dictionary<string, bool>();

            foreach (var page in document.Pages.Cast<PdfPage>())
            {
                var resources = page.Elements.GetDictionary("/Resources");
                if (resources == null) continue;

                var fonts = resources.Elements.GetDictionary("/Font");
                if (fonts == null) continue;

                foreach (var entry in fonts.Elements)
                {
                    var reference = entry.Value as PdfReference;
                    if (reference == null) continue;

                    var fontDict = document.Internals.GetObject(reference.ObjectID) as PdfDictionary;
                    if (fontDict == null) continue;

                    var fontDescriptor = fontDict.Elements.GetDictionary("/FontDescriptor");
                    Assert.IsNotNull(fontDescriptor, $"FontDescriptor missing for {entry.Key}.");

                    string fontName = fontDescriptor.Elements.GetString("/FontName")?.TrimStart('/');
                    usedFonts.Add(fontName);

                    bool embedded =
                        fontDescriptor.Elements.ContainsKey("/FontFile") ||
                        fontDescriptor.Elements.ContainsKey("/FontFile2") ||
                        fontDescriptor.Elements.ContainsKey("/FontFile3");

                    embeddedStatus[fontName] = embedded;
                }
            }

            // not embedded fonts
            var notEmbedded = embeddedStatus.Where(x => !x.Value).Select(x => x.Key).ToList();

            Assert.IsFalse(
                notEmbedded.Any(),
                "These fonts that are not embedded in PDF: " + string.Join(", ", notEmbedded));
            _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetPath));
        } // !VeraPdfLikeFontEmbeddingTest()


        [TestMethod]
        public async Task BasicSaveExampleAsStream()
        {
            string sourcePath = @"..\..\..\dummy.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);                        

            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();

            using var targetStream = new MemoryStream();
            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            {                
                await InvoicePdfProcessor.SaveToPdfAsync(targetStream, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourceStream, descriptor);
            }

            targetStream.Position = 0;
            _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetStream));
        } // !BasicSaveExampleAsStream()


        [TestMethod]
        public async Task SaveToSourcePathConvertsTheFileInPlace()
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".pdf");
            File.Copy(_makeSurePathIsCrossPlatformCompatible(@"..\..\..\dummy.pdf"), path);
            try
            {
                InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();

                // failed on Windows with a sharing violation while the source was still open
                await InvoicePdfProcessor.SaveToPdfAsync(path, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, path, descriptor);

                _AssertEmbeddedInvoice(descriptor, Profile.Comfort, InvoicePdfProcessor.LoadFromPdf(path));
            }
            finally
            {
                File.Delete(path);
            }
        } // !SaveToSourcePathConvertsTheFileInPlace()


        [TestMethod]
        public async Task BasicSaveFromNonExistingPdfFile()
        {
            string sourcePath = @"doesnotexist.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);

            string targetPath = @"output.pdf";            
            targetPath = _makeSurePathIsCrossPlatformCompatible(targetPath);

            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            await Assert.ThrowsExactlyAsync<FileNotFoundException>(() => InvoicePdfProcessor.SaveToPdfAsync(targetPath, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourcePath, descriptor));
        } // !BasicSaveFromNonExistingPdfFile()


        [TestMethod]
        public async Task TestFileWithOwnerPasswordIsSavedUnencrypted()
        {
            // the source has an owner password only, so it opens without one; PDF/A forbids encrypting the output
            string sourcePath = @"..\..\..\PDFWithPassword.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);

            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            MemoryStream targetStream = new MemoryStream();
            using (FileStream sourceStream = File.OpenRead(sourcePath))
            {
                await InvoicePdfProcessor.SaveToPdfAsync(targetStream, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourceStream, descriptor);
            }

            Assert.IsFalse(System.Text.Encoding.ASCII.GetString(targetStream.ToArray()).Contains("/Encrypt"));

            targetStream.Position = 0;
            _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetStream));
        } // !TestFileWithOwnerPasswordIsSavedUnencrypted()


        [TestMethod]
        public async Task TestFileWithUserPasswordIsRejected()
        {
            using MemoryStream sourceStream = _CreatePdfWithUserPassword();

            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            var ex = await Assert.ThrowsExactlyAsync<SaveFailedException>(() => InvoicePdfProcessor.SaveToPdfAsync(new MemoryStream(), ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourceStream, descriptor));
            StringAssert.Contains(ex.GetBaseException().Message, "password");
        } // !TestFileWithUserPasswordIsRejected()


        [TestMethod]
        public async Task TestSaveFilenameVersion1()
        {
            string sourcePath = @"..\..\..\dummy.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);
            
            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            MemoryStream targetStream = new MemoryStream();
            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            {
                await InvoicePdfProcessor.SaveToPdfAsync(targetStream, ZUGFeRDVersion.Version1, Profile.Comfort, ZUGFeRDFormats.CII, sourceStream, descriptor);
            }            

            string pdfRawString = System.Text.Encoding.UTF8.GetString(targetStream.ToArray());

            string designatedFilename = "ZUGFeRD-invoice.xml";
            Assert.IsTrue(pdfRawString.Contains($"/F({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"/UF({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"<zf:DocumentFileName>{designatedFilename}</zf:DocumentFileName>"));
            Assert.IsTrue(pdfRawString.Contains($"<zf:Version>1.0</zf:Version>"));

            targetStream.Position = 0;
            _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetStream));
        } // !TestSaveFilenameVersion1()


        [TestMethod]
        public async Task TestSaveFilenameVersion20()
        {
            string sourcePath = @"..\..\..\dummy.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);
            
            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            MemoryStream targetStream = new MemoryStream();
            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            {
                await InvoicePdfProcessor.SaveToPdfAsync(targetStream, ZUGFeRDVersion.Version20, Profile.Comfort, ZUGFeRDFormats.CII, sourceStream, descriptor);
            }            

            string pdfRawString = System.Text.Encoding.UTF8.GetString(targetStream.ToArray());

            string designatedFilename = "zugferd-invoice.xml";
            Assert.IsTrue(pdfRawString.Contains($"/F({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"/UF({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"<zf:DocumentFileName>{designatedFilename}</zf:DocumentFileName>"));
            Assert.IsTrue(pdfRawString.Contains($"<zf:Version>2p0</zf:Version>"));

            targetStream.Position = 0;
            _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetStream));
        } // !TestSaveFilenameVersion20()


        [TestMethod]
        public async Task TestSaveFilenameVersion23()
        {
            string sourcePath = @"..\..\..\dummy.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);
            
            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            MemoryStream targetStream = new MemoryStream();
            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            {
                await InvoicePdfProcessor.SaveToPdfAsync(targetStream, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, sourceStream, descriptor);
            }            

            string pdfRawString = System.Text.Encoding.UTF8.GetString(targetStream.ToArray());

            string designatedFilename = "factur-x.xml";
            Assert.IsTrue(pdfRawString.Contains($"/F({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"/UF({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"<fx:DocumentFileName>{designatedFilename}</fx:DocumentFileName>"));
            Assert.IsTrue(pdfRawString.Contains($"<fx:Version>1.0</fx:Version>"));

            targetStream.Position = 0;
            _AssertEmbeddedInvoice(descriptor, Profile.Comfort, await InvoicePdfProcessor.LoadFromPdfAsync(targetStream));
        } // !TestSaveFilenameVersion23()


        [TestMethod]
        public async Task TestSaveFilenameVersion23XRechnung()
        {
            string sourcePath = @"..\..\..\dummy.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);
            
            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            MemoryStream targetStream = new MemoryStream();
            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            {
                await InvoicePdfProcessor.SaveToPdfAsync(targetStream, ZUGFeRDVersion.Version23, Profile.XRechnung, ZUGFeRDFormats.CII, sourceStream, descriptor);
            }            

            string pdfRawString = System.Text.Encoding.UTF8.GetString(targetStream.ToArray());

            string designatedFilename = "xrechnung.xml";
            Assert.IsTrue(pdfRawString.Contains($"/F({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"/UF({designatedFilename})"));
            Assert.IsTrue(pdfRawString.Contains($"<fx:DocumentFileName>{designatedFilename}</fx:DocumentFileName>"));
            Assert.IsTrue(pdfRawString.Contains($"<fx:Version>3.0</fx:Version>"));

            targetStream.Position = 0;
            _AssertEmbeddedInvoice(descriptor, Profile.XRechnung, await InvoicePdfProcessor.LoadFromPdfAsync(targetStream));
        } // !TestSaveFilenameVersion23XRechnung()


        [TestMethod]
        public async Task TestWithoutBasefont()
        {
            string sourcePath = @"..\..\..\PDF-without-basefont.pdf";
            sourcePath = _makeSurePathIsCrossPlatformCompatible(sourcePath);
            
            InvoiceDescriptor descriptor = new InvoiceProvider().CreateInvoice();
            using var targetStream = new MemoryStream();
            using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
            {
                await InvoicePdfProcessor.SaveToPdfAsync(targetStream, ZUGFeRDVersion.Version23, Profile.Extended, ZUGFeRDFormats.CII, sourceStream, descriptor);
            }

            targetStream.Position = 0;
            using var saved = PdfReader.Open(targetStream, PdfDocumentOpenMode.Import);
            using var source = PdfReader.Open(sourcePath, PdfDocumentOpenMode.Import);
            Assert.AreEqual(source.PageCount, saved.PageCount);
            // On page two, /F5 is a Type 3 font without BaseFont; /g4C is one of its glyphs.
            static byte[] ReadGlyph(PdfPage page)
            {
                var font = page.Resources.Elements.GetDictionary("/Font")?.Elements.GetDictionary("/F5");
                Assert.IsNotNull(font);
                Assert.AreEqual("/Type3", font.Elements.GetName("/Subtype"));
                var glyph = font.Elements.GetDictionary("/CharProcs")?.Elements.GetDictionary("/g4C");
                Assert.IsNotNull(glyph);
                return glyph.Stream.UnfilteredValue;
            }
            CollectionAssert.AreEqual(ReadGlyph(source.Pages[1]), ReadGlyph(saved.Pages[1]));

            targetStream.Position = 0;
            _AssertEmbeddedInvoice(descriptor, Profile.Extended, await InvoicePdfProcessor.LoadFromPdfAsync(targetStream));
        } // !TestWithoutBasefont()


        private async Task<MemoryStream> _SaveDummyAsync(ZUGFeRDVersion version, Profile profile, string? title = null, string? description = null)
        {
            var target = new MemoryStream();
            using var source = File.OpenRead(_makeSurePathIsCrossPlatformCompatible(@"..\..\..\dummy.pdf"));
            await InvoicePdfProcessor.SaveToPdfAsync(target, version, profile, ZUGFeRDFormats.CII, source, new InvoiceProvider().CreateInvoice(), title!, description!);
            target.Position = 0;
            return target;
        } // !_SaveDummyAsync()


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version1, Profile.Basic, "1.0", "BASIC", "ZUGFeRD XML file")]
        [DataRow(ZUGFeRDVersion.Version1, Profile.Comfort, "1.0", "COMFORT", "ZUGFeRD XML file")]
        [DataRow(ZUGFeRDVersion.Version1, Profile.Extended, "1.0", "EXTENDED", "ZUGFeRD XML file")]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Minimum, "2p0", "MINIMUM", "ZUGFeRD XML file")]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Basic, "2p0", "BASIC", "ZUGFeRD XML file")]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Comfort, "2p0", "EN 16931", "ZUGFeRD XML file")]
        [DataRow(ZUGFeRDVersion.Version20, Profile.Extended, "2p0", "EXTENDED", "ZUGFeRD XML file")]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Minimum, "1.0", "MINIMUM", "Factur-X XML file")]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Basic, "1.0", "BASIC", "Factur-X XML file")]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Comfort, "1.0", "EN 16931", "Factur-X XML file")]
        [DataRow(ZUGFeRDVersion.Version23, Profile.Extended, "1.0", "EXTENDED", "Factur-X XML file")]
        [DataRow(ZUGFeRDVersion.Version23, Profile.XRechnung1, "1p2", "XRECHNUNG", "XRechnung XML file")]
        [DataRow(ZUGFeRDVersion.Version23, Profile.XRechnung, "3.0", "XRECHNUNG", "XRechnung XML file")]
        public async Task MetadataDescribesTheEmbeddedInvoice(ZUGFeRDVersion version, Profile profile, string xmpVersion, string conformanceLevel, string description)
        {
            using var target = await _SaveDummyAsync(version, profile);
            using (var document = PdfReader.Open(target, PdfDocumentOpenMode.Import))
            {
                var catalog = document.Internals.Catalog;
                var xmp = System.Xml.Linq.XDocument.Parse(System.Text.Encoding.UTF8.GetString(catalog.Elements.GetDictionary("/Metadata")!.Stream.UnfilteredValue));
                string Value(string localName) => xmp.Descendants().Single(element => element.Name.LocalName == localName).Value;

                Assert.AreEqual("xmpmeta", xmp.Root!.Name.LocalName);
                Assert.AreEqual("B", Value("conformance"));
                Assert.AreEqual(xmpVersion, Value("Version"));
                Assert.AreEqual(conformanceLevel, Value("ConformanceLevel"));
                // the properties must be written in the namespace the extension schema declares
                Assert.AreEqual(Value("namespaceURI"), xmp.Descendants().Single(element => element.Name.LocalName == "ConformanceLevel").Name.NamespaceName);

                Assert.AreEqual(document.Info.Creator, Value("CreatorTool"));
                Assert.AreEqual(document.Info.Producer, Value("Producer"));
                Assert.IsFalse(xmp.ToString().Contains("s2", StringComparison.OrdinalIgnoreCase));
                Assert.IsFalse(catalog.Elements.ContainsKey("/StructTreeRoot"));
                Assert.IsFalse(catalog.Elements.ContainsKey("/MarkInfo"));

                var file = (PdfDictionary)((PdfReference)catalog.Elements.GetArray("/AF")!.Elements[0]).Value;
                Assert.AreEqual(description, file.Elements.GetString("/Desc"));
            }

            string? verapdf = Environment.GetEnvironmentVariable("VERAPDF_EXECUTABLE");
            if (!string.IsNullOrEmpty(verapdf))
            {
                target.Position = 0;
                Assert.IsTrue(await new VeraPdfA3Verifier(verapdf).IsPdfA3BAsync(target, CancellationToken.None));
            }
        } // !MetadataDescribesTheEmbeddedInvoice()


        [TestMethod]
        public async Task CustomTitleAndDescriptionAreEscapedInTheMetadata()
        {
            using var target = await _SaveDummyAsync(ZUGFeRDVersion.Version23, Profile.Comfort, "Müller & Söhne <1>", "R&D");
            using var document = PdfReader.Open(target, PdfDocumentOpenMode.Import);
            string xmp = System.Text.Encoding.UTF8.GetString(document.Internals.Catalog.Elements.GetDictionary("/Metadata")!.Stream.UnfilteredValue);
            StringAssert.Contains(xmp, "<rdf:li xml:lang=\"x-default\">Müller &amp; Söhne &lt;1&gt;</rdf:li>");
            StringAssert.Contains(xmp, "<rdf:li xml:lang=\"x-default\">R&amp;D</rdf:li>");
        } // !CustomTitleAndDescriptionAreEscapedInTheMetadata()


        [TestMethod]
        public async Task TimestampsAreUtcAndDoNotDependOnTheCulture()
        {
            var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
            DateTime before = DateTime.UtcNow;
            try
            {
                System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("ar-SA"); // Hijri calendar
                using var target = await _SaveDummyAsync(ZUGFeRDVersion.Version23, Profile.Comfort);
                using var document = PdfReader.Open(target, PdfDocumentOpenMode.Import);
                var catalog = document.Internals.Catalog;
                var file = (PdfDictionary)((PdfReference)catalog.Elements.GetArray("/AF")!.Elements[0]).Value;
                string modDate = file.Elements.GetDictionary("/EF")!.Elements.GetDictionary("/F")!.Elements.GetDictionary("/Params")!.Elements.GetString("/ModDate");
                var written = DateTime.ParseExact(modDate, "'D:'yyyyMMddHHmmss'Z'", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal);
                Assert.IsTrue(written >= before.AddSeconds(-1) && written <= DateTime.UtcNow, modDate);
                string xmp = System.Text.Encoding.UTF8.GetString(catalog.Elements.GetDictionary("/Metadata")!.Stream.UnfilteredValue);
                StringAssert.Contains(xmp, "<xmp:CreateDate>" + before.Year);
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentCulture = originalCulture;
            }
        } // !TimestampsAreUtcAndDoNotDependOnTheCulture()
    }
}
