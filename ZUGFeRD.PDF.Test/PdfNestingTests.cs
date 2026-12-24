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
using PdfSharp.Pdf;
using PdfSharp.Pdf.Filters;

namespace ZUGFeRD.PDF.Test;

/// <summary>
/// A stack overflow in PDFsharp cannot be caught, so the files here are only one level over the limit: without
/// the check PDFsharp opens them and the test fails instead of ending the test process.
/// </summary>
[TestClass]
public class PdfNestingTests
{
    private const int TooDeep = PdfInputGuard.MaxNestingDepth + 1;
    private const string XRefStream = "9 0 obj <</W [1 2 1]>> stream\n";


    [TestMethod]
    public async Task SaveRejectsDeepNestingBeforePdfSharpOpensThePdf()
    {
        using var target = new MemoryStream();

        // the page dictionary is the first level
        var error = await Assert.ThrowsExactlyAsync<SaveFailedException>(() => _SaveAsync(_CreatePdf(_Nest(TooDeep - 1)), target));

        Assert.IsInstanceOfType<InvalidDataException>(error.InnerException);
        StringAssert.Contains(error.InnerException!.Message, "deeper than 256 levels");
        Assert.AreEqual(0, target.Length);
    }


    [TestMethod]
    public void LoadRejectsDeepNestingBeforePdfSharpOpensThePdf()
    {
        var error = Assert.ThrowsExactly<InvalidDataException>(() => InvoicePdfProcessor.LoadFromPdf(_CreatePdf(_Nest(TooDeep - 1))));

        StringAssert.Contains(error.Message, "deeper than 256 levels");
    }


    [TestMethod]
    public async Task NestingUpToTheLimitIsAccepted()
    {
        using var target = new MemoryStream();

        await _SaveAsync(_CreatePdf(_Nest(TooDeep - 2)), target);
        target.Position = 0;

        Assert.AreEqual("471102", InvoicePdfProcessor.LoadFromPdf(target).InvoiceNo);
    }


    [TestMethod]
    [DataRow("[", "]")]
    [DataRow("<</A", ">>")]
    [DataRow("[(])", "]")] // brackets that PDFsharp does not see
    [DataRow("[(\\)])", "]")]
    [DataRow("[(()])", "]")]
    [DataRow("[%]\n", "]")]
    [DataRow("[%]\r", "]")]
    [DataRow("[/#]]", "]")]
    [DataRow("[<a\n>]>", "]")]
    [DataRow("[5 0 Rnull", "]")]
    public void CountsTheLevelsThatPdfSharpSees(string open, string close)
    {
        string Nest(int depth) => string.Concat(Enumerable.Repeat(open, depth)) + " 1 " + string.Concat(Enumerable.Repeat(close, depth));

        _AssertRejected("5 0 obj " + Nest(TooDeep));
        _AssertRejected("trailer" + Nest(TooDeep));
        _Check("5 0 obj " + Nest(TooDeep - 1) + " endobj 6 0 obj " + Nest(TooDeep - 1));
    }


    [TestMethod]
    [DataRow("")]
    [DataRow("/Filter/FlateDecode")]
    [DataRow("/Filter[/Fl /Fl#61teDecode]/DecodeParms null")]
    public void ChecksObjectStreams(string filter)
    {
        // PDFsharp finds the object by its offset, so it may start inside a string
        string ObjectStream(int depth)
        {
            byte[] data = Encoding.Latin1.GetBytes("5 1 (" + _Nest(depth));
            for (int i = filter.Split("/Fl").Length - 1; i > 0; i--)
            {
                data = Filtering.FlateDecode.Encode(data);
            }
            return $"4 0 obj <</N 1/First 4{filter}>> stream\r\n{Encoding.Latin1.GetString(data)}\nendstream ";
        }

        _AssertRejected(ObjectStream(TooDeep) + XRefStream);
        _Check(ObjectStream(TooDeep - 1) + XRefStream);
        _Check(ObjectStream(TooDeep)); // nothing can refer to the object stream
    }


    [TestMethod]
    public void AnEncryptEntryDoesNotDisableTheCheckOfObjectStreams()
    {
        string deep = $"4 0 obj <</N 1/First 4>> stream\n5 0 {_Nest(TooDeep)}\nendstream ";

        // in an ordinary object the entry means nothing
        _AssertRejected("7 0 obj <</Encrypt 8 0 R>> endobj " + deep + XRefStream);
        // otherwise the object stream may be encrypted and cannot be checked
        foreach (string encrypted in new[] { "trailer <</Encrypt 8 0 R>> " + deep + XRefStream, deep + XRefStream.Replace("/W", "/Encrypt 8 0 R/W") })
        {
            var error = Assert.ThrowsExactly<NotSupportedException>(() => _Check(encrypted));
            Assert.AreEqual("Encrypted PDFs with object streams are not supported.", error.Message);
        }
        _Check("trailer <</Encrypt 8 0 R>> " + XRefStream); // no object stream
    }


    [TestMethod]
    [DataRow("/Filter/LZWDecode")]
    [DataRow("/Filter[/AHx/FlateDecode]")]
    [DataRow("/Filter 7 0 R")]
    [DataRow("/Filter/FlateDecode/DecodeParms<</Predictor 12>>")]
    [DataRow("/First 7 0 R")]
    public void RejectsObjectStreamsThatCannotBeChecked(string entries)
    {
        Assert.ThrowsExactly<NotSupportedException>(() => _Check($"4 0 obj <</N 1{entries}>> stream\n5 0 []\nendstream {XRefStream}"));
    }


    [TestMethod]
    [DataRow("obj(")] // every object extends to the end of the file
    [DataRow("obj[")]
    [DataRow("obj[(")]
    [DataRow("obj<</A 1>>%")]
    [DataRow("obj<</A 1>>a")]
    public void OverlappingObjectsDoNotTakeQuadraticTime(string part)
    {
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            _Check(string.Concat(Enumerable.Repeat(part, 500_000)));
        }
        catch (InvalidDataException)
        {
        }

        Assert.IsTrue(elapsed.Elapsed < TimeSpan.FromSeconds(5), elapsed.Elapsed.ToString());
    }


    [TestMethod]
    public void TheDecodedSizeOfObjectStreamsIsLimited()
    {
        long limit = InvoicePdfProcessor.MaxDecodedPdfSize;
        try
        {
            InvoicePdfProcessor.MaxDecodedPdfSize = 1_000_000;
            string data = Encoding.Latin1.GetString(Filtering.FlateDecode.Encode(new byte[1_000_001]));

            var error = Assert.ThrowsExactly<InvalidDataException>(() => _Check($"4 0 obj <</N 1/Filter/FlateDecode>> stream\n{data}\nendstream {XRefStream}"));

            StringAssert.Contains(error.Message, "maximum decoded size");
        }
        finally
        {
            InvoicePdfProcessor.MaxDecodedPdfSize = limit;
        }
    }


    private static void _AssertRejected(string pdf)
    {
        StringAssert.Contains(Assert.ThrowsExactly<InvalidDataException>(() => _Check(pdf)).Message, "deeper than 256 levels");
    }


    private static void _Check(string pdf)
    {
        PdfInputGuard.CheckNesting(Encoding.Latin1.GetBytes(pdf));
    }


    private static string _Nest(int depth)
    {
        return new string('[', depth) + new string(']', depth);
    }


    private static MemoryStream _CreatePdf(string pageEntry)
    {
        using var document = new PdfDocument();
        document.AddPage().Elements["/Nested"] = new PdfLiteral(pageEntry);
        var stream = new MemoryStream();
        document.Save(stream, false);
        return stream;
    }


    private static Task _SaveAsync(Stream source, Stream target)
    {
        return InvoicePdfProcessor.SaveToPdfAsync(target, ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, source, new InvoiceProvider().CreateInvoice());
    }
}
