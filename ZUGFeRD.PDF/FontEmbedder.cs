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
using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace ZUGFeRD.PDF
{
    /// <summary>
    /// Embeds installed fonts for the fonts of a PDF that carry no font program.
    /// </summary>
    internal static class FontEmbedder
    {
        private const int SymbolicFlag = 4;
        private const int MaxNameLength = 127; // limit of PDF 1.7 for names
        private const int MaxReasonLength = 300;

        // Fonts with the same metrics, so replacing one by another keeps the layout.
        private static readonly string[][] _metricCompatibleFamilies =
        {
            new[] { "helvetica", "arial", "liberationsans" },
            new[] { "times", "timesnewroman", "liberationserif" },
            new[] { "courier", "couriernew", "liberationmono" }
        };

        private static readonly string _winAnsiCharacters = CodePagesEncodingProvider.Instance.GetEncoding(1252)
            .GetString(Enumerable.Range(32, 224).Select(code => (byte)code).ToArray());


        /// <summary>
        /// Embeds the missing fonts and returns one message for each font that could not be embedded.
        /// </summary>
        /// <param name="document"></param>
        /// <param name="getInstalledFonts">Called only when a font is missing, because the first call scans the font directories</param>
        /// <remarks>shortcut: fonts listed in the resources but never used for text count as missing; parse the content streams if that matters.</remarks>
        internal static IReadOnlyList<string> EmbedMissingFonts(PdfDocument document, Func<IEnumerable<InstalledFont>> getInstalledFonts)
        {
            var failures = new SortedSet<string>(StringComparer.Ordinal);
            var embeddedFonts = new Dictionary<string, PdfDictionary>(StringComparer.Ordinal);
            var embeddedFiles = new Dictionary<string, PdfReference>(StringComparer.Ordinal);

            foreach (PdfDictionary font in _FindFonts(document).ToList())
            {
                string subtype = font.Elements.GetName("/Subtype");
                PdfDictionary descriptor = font.Elements.GetDictionary("/FontDescriptor");
                if (subtype == "/Type0" || subtype == "/Type3" || _HasFontProgram(descriptor))
                {
                    continue; // the program of a Type0 font belongs to its descendant font, Type3 glyphs are part of the PDF
                }

                string baseFont = font.Elements.GetString("/BaseFont").TrimStart('/').Split('+').Last();
                try
                {
                    _Embed(document, font, subtype, descriptor, baseFont, getInstalledFonts, embeddedFonts, embeddedFiles);
                }
                catch (Exception ex)
                {
                    failures.Add($"'{_ToLogText(baseFont, MaxNameLength)}' ({_ToLogText(subtype.TrimStart('/'), MaxNameLength)}): {_ToLogText(ex.Message, MaxReasonLength)}");
                }
            }

            return failures.ToList();
        } // !EmbedMissingFonts()


        private static void _Embed(PdfDocument document, PdfDictionary font, string subtype, PdfDictionary descriptor, string baseFont, Func<IEnumerable<InstalledFont>> getInstalledFonts, Dictionary<string, PdfDictionary> embeddedFonts, Dictionary<string, PdfReference> embeddedFiles)
        {
            if (subtype.StartsWith("/CIDFont", StringComparison.Ordinal))
            {
                // the text consists of glyph numbers of the original font file; an installed version may number them differently
                throw new NotSupportedException("composite fonts cannot be replaced by an installed font.");
            }

            bool isSymbolic = descriptor != null && (descriptor.Elements.GetInteger("/Flags") & SymbolicFlag) != 0;
            bool isWinAnsi = !isSymbolic && _IsWinAnsiEncoded(font);
            if (!isWinAnsi && (subtype != "/TrueType" || descriptor == null))
            {
                throw new NotSupportedException("only WinAnsiEncoding without differences is supported for this font type.");
            }

            InstalledFont installedFont = _FindInstalledFont(getInstalledFonts(), baseFont);
            if (installedFont == null)
            {
                throw new FileNotFoundException("no matching font is installed.");
            }
            if (!installedFont.IsEmbeddable)
            {
                throw new NotSupportedException($"'{Path.GetFileName(installedFont.FilePath)}' forbids embedding (OS/2 fsType).");
            }

            if (isWinAnsi && embeddedFonts.TryGetValue(installedFont.FilePath, out PdfDictionary embeddedFont))
            {
                _CopyFont(embeddedFont, font);
                return;
            }

            if (!isWinAnsi && embeddedFiles.TryGetValue(installedFont.FilePath, out PdfReference embeddedFile))
            {
                descriptor.Elements["/FontFile2"] = embeddedFile;
                return;
            }

            byte[] fontFile = _ReadFontFile(installedFont.FilePath);
            if (fontFile[0] == 'O') // OTTO
            {
                throw new NotSupportedException($"'{Path.GetFileName(installedFont.FilePath)}' has CFF outlines, which are not supported.");
            }

            if (isWinAnsi)
            {
                _ReplaceByWinAnsiFont(document, font, fontFile, installedFont.IsSubsettable);
                embeddedFonts.Add(installedFont.FilePath, font);
            }
            else
            {
                // the used characters are unknown without evaluating the encoding, so the whole file is embedded
                PdfReference program = _AddFontProgram(document, fontFile);
                embeddedFiles.Add(installedFont.FilePath, program);
                descriptor.Elements["/FontFile2"] = program;
            }
        } // !_Embed()


        private static byte[] _ReadFontFile(string path)
        {
            try
            {
                return File.ReadAllBytes(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // the original message contains the full path
                throw new IOException($"'{Path.GetFileName(path)}' could not be read ({ex.GetType().Name}).", ex);
            }
        } // !_ReadFontFile()


        /// <summary>
        /// Font names come from the PDF: without line breaks and other control characters they cannot forge log entries.
        /// </summary>
        private static string _ToLogText(string value, int maxLength)
        {
            string text = string.Concat(value.Take(maxLength).Select(c => char.IsControl(c) || c == '\u2028' || c == '\u2029' ? '?' : c));
            return value.Length > maxLength ? text + "..." : text;
        } // !_ToLogText()


        /// <summary>
        /// PDFsharp creates a matching set of font program, widths and descriptor when it draws text. All WinAnsi
        /// characters are drawn on a scratch page and the resulting font takes the place of the original one.
        /// </summary>
        private static void _ReplaceByWinAnsiFont(PdfDocument document, PdfDictionary font, byte[] fontFile, bool subset)
        {
            using (var scratchStream = new MemoryStream())
            {
                using (var scratch = new PdfDocument())
                {
                    var xFont = new XFont(new XGlyphTypeface(XFontSource.GetOrCreateFrom(fontFile)), 10,
                        new XPdfFontOptions(PdfFontEncoding.WinAnsi, PdfFontEmbedding.TryComputeSubset));
                    using (XGraphics graphics = XGraphics.FromPdfPage(scratch.AddPage()))
                    {
                        graphics.DrawString(_winAnsiCharacters, xFont, XBrushes.Black, 0, 0);
                    }
                    scratch.Save(scratchStream, false);
                }

                scratchStream.Position = 0;
                using (PdfDocument scratch = PdfReader.Open(scratchStream, PdfDocumentOpenMode.Import))
                {
                    PdfDictionary drawnFont = _FindFonts(scratch).Single();
                    PdfDictionary drawnDescriptor = drawnFont.Elements.GetDictionary("/FontDescriptor");
                    byte[] program = subset ? drawnDescriptor.Elements.GetDictionary("/FontFile2").Stream.UnfilteredValue : fontFile;

                    var descriptor = new PdfDictionary(document);
                    foreach (var element in drawnDescriptor.Elements.Where(element => element.Key != "/FontFile2"))
                    {
                        descriptor.Elements[element.Key] = element.Value.Clone();
                    }
                    descriptor.Elements.SetInteger("/Descent", -Math.Abs(descriptor.Elements.GetInteger("/Descent"))); // PDFsharp omits the sign
                    descriptor.Elements["/FontFile2"] = _AddFontProgram(document, program);
                    document.Internals.AddObject(descriptor);

                    drawnFont.Elements["/Widths"] = drawnFont.Elements.GetArray("/Widths").Clone();
                    drawnFont.Elements["/FontDescriptor"] = descriptor.Reference;
                    _CopyFont(drawnFont, font);
                }
            }
        } // !_ReplaceByWinAnsiFont()


        private static void _CopyFont(PdfDictionary source, PdfDictionary target)
        {
            foreach (string key in new[] { "/Subtype", "/BaseFont", "/Encoding", "/FirstChar", "/LastChar", "/Widths" })
            {
                target.Elements[key] = source.Elements[key].Clone();
            }
            target.Elements["/FontDescriptor"] = source.Elements["/FontDescriptor"];
        } // !_CopyFont()


        private static PdfReference _AddFontProgram(PdfDocument document, byte[] program)
        {
            var stream = new PdfDictionary(document);
            stream.CreateStream(PdfSharp.Pdf.Filters.Filtering.FlateDecode.Encode(program));
            stream.Elements.Add("/Filter", new PdfName("/FlateDecode"));
            stream.Elements.Add("/Length1", new PdfInteger(program.Length));
            document.Internals.AddObject(stream);
            return stream.Reference;
        } // !_AddFontProgram()


        private static bool _HasFontProgram(PdfDictionary descriptor)
        {
            return descriptor != null &&
                (descriptor.Elements.ContainsKey("/FontFile") ||
                 descriptor.Elements.ContainsKey("/FontFile2") ||
                 descriptor.Elements.ContainsKey("/FontFile3"));
        } // !_HasFontProgram()


        private static bool _IsWinAnsiEncoded(PdfDictionary font)
        {
            PdfItem encoding = font.Elements["/Encoding"];
            if (encoding is PdfReference reference)
            {
                encoding = reference.Value;
            }

            if (encoding is PdfDictionary dictionary)
            {
                return dictionary.Elements.GetName("/BaseEncoding") == "/WinAnsiEncoding" && !dictionary.Elements.ContainsKey("/Differences");
            }

            return (encoding as PdfName)?.Value == "/WinAnsiEncoding";
        } // !_IsWinAnsiEncoded()


        /// <summary>
        /// Finds all font dictionaries, wherever they are used: pages, form XObjects, patterns, annotations.
        /// </summary>
        private static IEnumerable<PdfDictionary> _FindFonts(PdfDocument document)
        {
            return _FindDictionaries(document).Where(dictionary => dictionary.Elements.GetName("/Type") == "/Font");
        } // !_FindFonts()


        private static IEnumerable<PdfDictionary> _FindDictionaries(PdfDocument document)
        {
            // direct objects are only reachable through the indirect object that contains them
            var items = new Stack<PdfItem>(document.Internals.GetAllObjects());
            while (items.Count > 0)
            {
                PdfItem item = items.Pop();
                if (item is PdfArray array)
                {
                    foreach (PdfItem element in array.Elements.Where(element => !(element is PdfReference)))
                    {
                        items.Push(element);
                    }
                }
                else if (item is PdfDictionary dictionary)
                {
                    yield return dictionary;

                    foreach (PdfItem element in dictionary.Elements.Values.Where(element => !(element is PdfReference)))
                    {
                        items.Push(element);
                    }
                }
            }
        } // !_FindDictionaries()


        private static InstalledFont _FindInstalledFont(IEnumerable<InstalledFont> installedFonts, string baseFont)
        {
            // PDFsharp cannot read font collections
            List<InstalledFont> fontFiles = installedFonts.Where(font => !font.IsCollection).ToList();
            return GetCandidateNames(baseFont)
                .Select(name => fontFiles.FirstOrDefault(font => _Normalize(font.FamilyName) == name || _Normalize(font.FamilyName) == name + "regular"))
                .FirstOrDefault(font => font != null);
        } // !_FindInstalledFont()


        /// <summary>
        /// Returns the normalized full font names for a PostScript name, best match first. The style is part of every
        /// name, so a bold font is never replaced by the regular one.
        /// </summary>
        internal static IEnumerable<string> GetCandidateNames(string baseFont)
        {
            yield return _Normalize(baseFont); // e.g. "Verdana-Bold", "Arial,Bold"

            string[] parts = baseFont.Split(new[] { ',', '-' }, 2);
            string family = _Normalize(_TrimEnd(_TrimEnd(parts[0], "MT"), "PS")); // e.g. "TimesNewRomanPSMT"
            string style = parts.Length < 2 ? "" : _Normalize(_TrimEnd(parts[1], "MT")).Replace("oblique", "italic");
            if (style == "roman" || style == "regular" || style == "normal")
            {
                style = "";
            }
            yield return family + style;

            foreach (string alias in _metricCompatibleFamilies.FirstOrDefault(families => families.Contains(family)) ?? new string[0])
            {
                yield return alias + style;
            }
        } // !GetCandidateNames()


        private static string _TrimEnd(string value, string suffix)
        {
            return value.EndsWith(suffix, StringComparison.Ordinal) ? value.Substring(0, value.Length - suffix.Length) : value;
        } // !_TrimEnd()


        private static string _Normalize(string fontName)
        {
            return string.Concat(fontName.Where(char.IsLetterOrDigit)).ToLowerInvariant();
        } // !_Normalize()
    }
}
