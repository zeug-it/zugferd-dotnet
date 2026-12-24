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
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using PdfSharp.Diagnostics;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using ZUGFeRD;
using static PdfSharp.Pdf.PdfDictionary;

namespace ZUGFeRD.PDF
{
    /// <summary>
    /// Reads invoices from PDF files and embeds invoices in PDF files.
    /// </summary>
    /// <remarks>
    /// All methods parse PDFs in the calling process with PDFsharp. A crafted PDF can end the process with a stack
    /// overflow, which cannot be caught, hang, or use excessive memory and CPU time. The checks before parsing
    /// (nesting depth, <see cref="MaxPdfSize"/>, <see cref="MaxDecodedPdfSize"/>) catch only known cases.
    /// Process PDFs from untrusted sources in a separate process with memory and time limits.
    /// Details and known problems: docs/getting-started.md, section "PDFs from untrusted sources".
    /// </remarks>
    public class InvoicePdfProcessor
    {
        /// <summary>
        /// Maximum decoded size in bytes (20 MiB) of the invoice XML embedded in a PDF.
        /// Loading stops as soon as the decoded XML exceeds this size and throws an
        /// <see cref="EmbeddedXmlTooLargeException"/>, which protects against decompression bombs.
        /// </summary>
        public const int MaxEmbeddedXmlSize = 20 * 1024 * 1024;


        /// <summary>
        /// Maximum size in bytes of a PDF passed to the LoadFromPdf methods or SaveToPdfA3Async (default 100 MiB).
        /// Larger input throws an <see cref="InvalidDataException"/> before it is parsed. The SaveToPdf methods do not apply this limit.
        /// </summary>
        public static long MaxPdfSize { get; set; } = 100L * 1024 * 1024;


        /// <summary>
        /// Maximum total decoded size in bytes of all FlateDecode streams in a PDF passed to the LoadFromPdf
        /// methods or SaveToPdfA3Async (default 100 MiB). PDFsharp decodes object streams completely while opening a document, so
        /// these methods check this limit on the raw bytes first and throw an <see cref="InvalidDataException"/>
        /// when it is exceeded; they also reject encrypted PDFs and LZWDecode, ASCIIHexDecode and
        /// ASCII85Decode filters with a <see cref="NotSupportedException"/>, because those streams cannot be checked.
        /// The SaveToPdf methods apply this limit only to object streams.
        /// This value does not limit the peak memory: the objects that PDFsharp builds from the decoded data need
        /// much more, up to about 110 times the decoded size measured with many small objects. Cross-reference
        /// streams with an invalid zlib header are not counted. Process untrusted PDFs in a separate process with a memory limit.
        /// </summary>
        public static long MaxDecodedPdfSize { get; set; } = 100L * 1024 * 1024;


        /// <summary>Embeds Version252 CII in an independently verified PDF/A-3 source without converting pages or fonts.</summary>
        /// <remarks>
        /// Source and destination must be distinct streams.
        /// The verifier must independently check the complete PDF/A-3b requirements. Source and staged output
        /// are verified before writing. Rejection, validation errors and cancellation before the final write leave
        /// the destination unchanged. Success replaces the entire contents of a seekable destination; a nonseekable
        /// destination must be empty. Final destination I/O errors are not transactional. Only flat EmbeddedFiles
        /// name trees and unambiguous known invoice attachments are supported; forms, signatures, PDF/UA claims,
        /// legacy ZUGFeRD XMP schemas and files associated outside the catalog are rejected.
        /// PDF/A validation does not validate the invoice XML or its agreement with the visible invoice.
        /// The source is parsed in the calling process, and the cancellation token does not interrupt the parser; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.
        /// </remarks>
        public static Task SaveToPdfA3Async(Stream targetPdfStream, ZUGFeRDVersion version, Profile profile,
            ZUGFeRDFormats format, Stream pdfSourceStream, InvoiceDescriptor descriptor, IPdfA3Verifier verifier,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            return PdfA3InvoiceSaver.SaveAsync(targetPdfStream, version, profile, format, pdfSourceStream, descriptor, verifier, cancellationToken);
        }


        /// <summary>
        /// Loads the invoice from the XML embedded in the PDF. Returns null if the associated files contain no invoice XML with a known name.
        /// </summary>
        /// <remarks>The PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="InvalidDataException">The PDF exceeds a size limit, nests arrays and dictionaries deeper than 256 levels or is damaged</exception>
        /// <exception cref="NotSupportedException">The PDF is encrypted or uses a filter that cannot be checked</exception>
        public static async Task<InvoiceDescriptor> LoadFromPdfAsync(Stream pdfStream)
        {
            return await InvoiceDescriptorPdfLoader.LoadAsync(pdfStream);
        } // !LoadFromPdfAsync()


        /// <summary>
        /// Loads the invoice from the XML embedded in the PDF. Returns null if the associated files contain no invoice XML with a known name.
        /// </summary>
        /// <remarks>The PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="InvalidDataException">The PDF exceeds a size limit, nests arrays and dictionaries deeper than 256 levels or is damaged</exception>
        /// <exception cref="NotSupportedException">The PDF is encrypted or uses a filter that cannot be checked</exception>
        public static InvoiceDescriptor LoadFromPdf(Stream pdfStream)
        {
            return InvoiceDescriptorPdfLoader.LoadAsync(pdfStream)
                .GetAwaiter()
                .GetResult();
        } // !LoadFromPdf()


        /// <summary>
        /// Loads the invoice from the XML embedded in the PDF. Returns null if the associated files contain no invoice XML with a known name.
        /// </summary>
        /// <remarks>The PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="InvalidDataException">The PDF exceeds a size limit, nests arrays and dictionaries deeper than 256 levels or is damaged</exception>
        /// <exception cref="NotSupportedException">The PDF is encrypted or uses a filter that cannot be checked</exception>
        public static async Task<InvoiceDescriptor> LoadFromPdfAsync(string pdfPath)
        {
            return await InvoiceDescriptorPdfLoader.LoadAsync(pdfPath);
        } // !LoadFromPdfAsync()


        /// <summary>
        /// Loads the invoice from the XML embedded in the PDF. Returns null if the associated files contain no invoice XML with a known name.
        /// </summary>
        /// <remarks>The PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="InvalidDataException">The PDF exceeds a size limit, nests arrays and dictionaries deeper than 256 levels or is damaged</exception>
        /// <exception cref="NotSupportedException">The PDF is encrypted or uses a filter that cannot be checked</exception>
        public static InvoiceDescriptor LoadFromPdf(string pdfPath)
        {
            return InvoiceDescriptorPdfLoader.LoadAsync(pdfPath)
                .GetAwaiter()
                .GetResult();
        } // !LoadFromPdf()


        /// <summary>
        /// Embeds the invoice as CII XML into the source PDF and writes the result to the target stream.
        /// </summary>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static async Task SaveToPdfAsync(Stream targetPdfStream, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, Stream pdfSourceStream, InvoiceDescriptor descriptor)
        {
            await InvoiceDescriptorPdfSaver.SaveAsync(targetPdfStream, version, profile, format, pdfSourceStream, descriptor);
        } // !SaveToPdfAsync()


        /// <summary>
        /// Embeds the invoice as CII XML into the source PDF and writes the result to the target stream.
        /// </summary>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static void SaveToPdf(Stream targetPdfStream, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, Stream pdfSourceStream, InvoiceDescriptor descriptor)
        {
            InvoiceDescriptorPdfSaver.SaveAsync(targetPdfStream, version, profile, format, pdfSourceStream, descriptor)
                .GetAwaiter()
                .GetResult();
        } // !SaveToPdf()


        /// <summary>
        /// Saves the invoice to a file.
        ///
        /// The invoice PDF is saved to the targetPath. The ZUGFeRD/ Factur-X or XRechnung invoice is embedded into the source PDF file.
        /// The output is never encrypted (PDF/A forbids it); source PDFs that need a password to open, and encrypted ones with object streams, throw a <see cref="SaveFailedException"/>.
        /// </summary>
        /// <param name="targetPdfPath"></param>
        /// <param name="version"></param>
        /// <param name="profile"></param>
        /// <param name="format"></param>
        /// <param name="pdfSourcePath"></param>
        /// <param name="descriptor"></param>
        /// <returns></returns>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static async Task SaveToPdfAsync(string targetPdfPath, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, string pdfSourcePath, InvoiceDescriptor descriptor)
        {
            await InvoiceDescriptorPdfSaver.SaveAsync(targetPdfPath, version, profile, format, pdfSourcePath, descriptor);
        } // !SaveToPdfAsync()


        /// <summary>
        /// Saves the invoice to a file.
        ///
        /// The invoice PDF is saved to the targetPath. The ZUGFeRD/ Factur-X or XRechnung invoice is embedded into the source PDF file.
        /// The output is never encrypted (PDF/A forbids it); source PDFs that need a password to open, and encrypted ones with object streams, throw a <see cref="SaveFailedException"/>.
        /// </summary>
        /// <param name="targetPdfPath"></param>
        /// <param name="version"></param>
        /// <param name="profile"></param>
        /// <param name="format"></param>
        /// <param name="pdfSourcePath"></param>
        /// <param name="descriptor"></param>
        /// <returns></returns>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static void SaveToPdf(string targetPdfPath, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, string pdfSourcePath, InvoiceDescriptor descriptor)
        {
            InvoiceDescriptorPdfSaver.SaveAsync(targetPdfPath, version, profile, format, pdfSourcePath, descriptor)
                .GetAwaiter()
                .GetResult();
        } // !SaveToPdf()


        /// <summary>
        /// Same as <see cref="SaveToPdfAsync(Stream, ZUGFeRDVersion, Profile, ZUGFeRDFormats, Stream, InvoiceDescriptor)"/>, with a document title and description for the PDF metadata.
        /// </summary>
        /// <param name="targetPdfStream"></param>
        /// <param name="version"></param>
        /// <param name="profile"></param>
        /// <param name="format"></param>
        /// <param name="pdfSourceStream"></param>
        /// <param name="descriptor"></param>
        /// <param name="documentTitle">Title (XMP dc:title); null or blank writes "Invoice"</param>
        /// <param name="documentDescription">Description (XMP dc:description); null or blank writes "Invoice"</param>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static async Task SaveToPdfAsync(Stream targetPdfStream, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, Stream pdfSourceStream, InvoiceDescriptor descriptor, string documentTitle, string documentDescription)
        {
            await InvoiceDescriptorPdfSaver.SaveAsync(targetPdfStream, version, profile, format, pdfSourceStream, descriptor, documentTitle, documentDescription);
        } // !SaveToPdfAsync()


        /// <summary>
        /// Same as <see cref="SaveToPdf(Stream, ZUGFeRDVersion, Profile, ZUGFeRDFormats, Stream, InvoiceDescriptor)"/>, with a document title and description for the PDF metadata.
        /// </summary>
        /// <param name="targetPdfStream"></param>
        /// <param name="version"></param>
        /// <param name="profile"></param>
        /// <param name="format"></param>
        /// <param name="pdfSourceStream"></param>
        /// <param name="descriptor"></param>
        /// <param name="documentTitle">Title (XMP dc:title); null or blank writes "Invoice"</param>
        /// <param name="documentDescription">Description (XMP dc:description); null or blank writes "Invoice"</param>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static void SaveToPdf(Stream targetPdfStream, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, Stream pdfSourceStream, InvoiceDescriptor descriptor, string documentTitle, string documentDescription)
        {
            InvoiceDescriptorPdfSaver.SaveAsync(targetPdfStream, version, profile, format, pdfSourceStream, descriptor, documentTitle, documentDescription)
                .GetAwaiter()
                .GetResult();
        } // !SaveToPdf()


        /// <summary>
        /// Same as <see cref="SaveToPdfAsync(string, ZUGFeRDVersion, Profile, ZUGFeRDFormats, string, InvoiceDescriptor)"/>, with a document title and description for the PDF metadata.
        /// </summary>
        /// <param name="targetPdfPath"></param>
        /// <param name="version"></param>
        /// <param name="profile"></param>
        /// <param name="format"></param>
        /// <param name="pdfSourcePath"></param>
        /// <param name="descriptor"></param>
        /// <param name="documentTitle">Title (XMP dc:title); null or blank writes "Invoice"</param>
        /// <param name="documentDescription">Description (XMP dc:description); null or blank writes "Invoice"</param>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static async Task SaveToPdfAsync(string targetPdfPath, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, string pdfSourcePath, InvoiceDescriptor descriptor, string documentTitle, string documentDescription)
        {
            await InvoiceDescriptorPdfSaver.SaveAsync(targetPdfPath, version, profile, format, pdfSourcePath, descriptor, documentTitle, documentDescription);
        } // !SaveToPdfAsync()


        /// <summary>
        /// Same as <see cref="SaveToPdf(string, ZUGFeRDVersion, Profile, ZUGFeRDFormats, string, InvoiceDescriptor)"/>, with a document title and description for the PDF metadata.
        /// </summary>
        /// <param name="targetPdfPath"></param>
        /// <param name="version"></param>
        /// <param name="profile"></param>
        /// <param name="format"></param>
        /// <param name="pdfSourcePath"></param>
        /// <param name="descriptor"></param>
        /// <param name="documentTitle">Title (XMP dc:title); null or blank writes "Invoice"</param>
        /// <param name="documentDescription">Description (XMP dc:description); null or blank writes "Invoice"</param>
        /// <remarks>The source PDF is parsed in the calling process; for untrusted PDFs see the remarks of <see cref="InvoicePdfProcessor"/>.</remarks>
        /// <exception cref="ArgumentException"><paramref name="format"/> is UBL; only CII can be embedded</exception>
        /// <exception cref="SaveFailedException">The source PDF cannot be read, is encrypted and has object streams, nests arrays and dictionaries deeper than 256 levels, or a font used in it cannot be embedded; the message names the font and the reason</exception>
        public static void SaveToPdf(string targetPdfPath, ZUGFeRDVersion version, Profile profile, ZUGFeRDFormats format, string pdfSourcePath, InvoiceDescriptor descriptor, string documentTitle, string documentDescription)
        {
            InvoiceDescriptorPdfSaver.SaveAsync(targetPdfPath, version, profile, format, pdfSourcePath, descriptor, documentTitle, documentDescription)
                .GetAwaiter()
                .GetResult();
        } // !SaveToPdf()
    }
}
