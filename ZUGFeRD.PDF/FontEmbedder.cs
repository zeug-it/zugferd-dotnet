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
using System.Globalization;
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
        private const int MaxScannedContentSize = 20 * 1024 * 1024; // decoded, all streams together
        private static readonly TimeSpan _maxScanTime = TimeSpan.FromSeconds(2);

        // surrogates are included because format characters exist outside the basic plane, too
        private static readonly UnicodeCategory[] _unsafeCategories =
        {
            UnicodeCategory.Control, UnicodeCategory.Format, UnicodeCategory.LineSeparator, UnicodeCategory.ParagraphSeparator, UnicodeCategory.Surrogate
        };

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
        /// <remarks>
        /// Fonts that no content stream selects are not reported: PDF/A requires only fonts used for rendering to be embedded (ISO 19005-3, 6.2.11.4.1).
        /// </remarks>
        internal static IReadOnlyList<string> EmbedMissingFonts(PdfDocument document, Func<IEnumerable<InstalledFont>> getInstalledFonts)
        {
            var failures = new SortedSet<string>(StringComparer.Ordinal);
            var embeddedFonts = new Dictionary<string, PdfDictionary>(StringComparer.Ordinal);
            var embeddedFiles = new Dictionary<string, PdfReference>(StringComparer.Ordinal);
            var unusedFonts = new Lazy<HashSet<PdfDictionary>>(() => FindUnusedFonts(document, _maxScanTime));

            foreach (PdfDictionary font in _FindFonts(document).ToList())
            {
                string subtype = font.Elements.GetName("/Subtype");
                PdfDictionary descriptor = _Resolve(font.Elements["/FontDescriptor"]) as PdfDictionary;
                font.Elements.SetName("/Type", "/Font"); // PDF/A requires the entry (ISO 19005-3, 6.2.11.2)
                if (subtype == "/Type3" || _HasFontProgram(descriptor) || (subtype == "/Type0" && _HasCidFont(font)))
                {
                    continue; // the program of a Type0 font belongs to its descendant font, Type3 glyphs are part of the PDF
                }

                string baseFont = font.Elements.GetString("/BaseFont");
                bool isNameTooLong = baseFont.Length > MaxNameLength + 1; // with slash
                if (isNameTooLong)
                {
                    // many fonts may share one name of several megabytes
                    baseFont = baseFont.Substring(0, MaxNameLength + 2);
                }
                baseFont = baseFont.TrimStart('/').Split('+').Last();

                try
                {
                    if (isNameTooLong)
                    {
                        throw new NotSupportedException($"the font name exceeds {MaxNameLength} characters."); // a shortened name could match a wrong font
                    }
                    _Embed(document, font, subtype, descriptor, baseFont, getInstalledFonts, embeddedFonts, embeddedFiles);
                }
                catch (Exception ex)
                {
                    if (!unusedFonts.Value.Contains(font))
                    {
                        failures.Add($"'{_ToLogText(baseFont, MaxNameLength)}' ({_ToLogText(subtype, MaxNameLength).TrimStart('/')}): {_ToLogText(ex.Message, MaxReasonLength)}");
                    }
                }
            }

            return failures.ToList();
        } // !EmbedMissingFonts()


        private static void _Embed(PdfDocument document, PdfDictionary font, string subtype, PdfDictionary descriptor, string baseFont, Func<IEnumerable<InstalledFont>> getInstalledFonts, Dictionary<string, PdfDictionary> embeddedFonts, Dictionary<string, PdfReference> embeddedFiles)
        {
            if (subtype == "/Type0" || subtype.StartsWith("/CIDFont", StringComparison.Ordinal))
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
        /// Font names come from the PDF: without line breaks, other control
        /// characters and invisible format characters (e.g. bidirectional overrides) they cannot forge log entries.
        /// </summary>
        private static string _ToLogText(string value, int maxLength)
        {
            string text = string.Concat(value.Take(maxLength).Select(c => _unsafeCategories.Contains(CharUnicodeInfo.GetUnicodeCategory(c)) ? '?' : c));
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
            // the entry may be null or refer to an object that does not exist
            return descriptor != null && new[] { "/FontFile", "/FontFile2", "/FontFile3" }
                .Any(key => (_Resolve(descriptor.Elements[key]) as PdfDictionary)?.Stream?.Length > 0);
        } // !_HasFontProgram()


        private static bool _HasCidFont(PdfDictionary font)
        {
            PdfItem descendants = _Resolve(font.Elements["/DescendantFonts"]);
            var descendant = (descendants is PdfArray array ? _Resolve(array.Elements.FirstOrDefault()) : descendants) as PdfDictionary; // the array has one element
            return descendant != null && descendant.Elements.GetName("/Subtype").StartsWith("/CIDFont", StringComparison.Ordinal);
        } // !_HasCidFont()


        private static void _AddDescendantFonts(HashSet<PdfDictionary> fonts, Action checkTime)
        {
            var visited = new HashSet<PdfItem>(); // the PDF may share one array many times
            foreach (PdfDictionary font in fonts.ToList())
            {
                checkTime();
                PdfItem descendants = _Resolve(font.Elements["/DescendantFonts"]);
                if (descendants is PdfArray array && visited.Add(array))
                {
                    fonts.UnionWith(array.Elements.Select(_Resolve).OfType<PdfDictionary>());
                }
                else if (descendants is PdfDictionary descendant) // invalid, but viewers and validators accept it
                {
                    fonts.Add(descendant);
                }
            }
        } // !_AddDescendantFonts()


        private static bool _IsWinAnsiEncoded(PdfDictionary font)
        {
            PdfItem encoding = _Resolve(font.Elements["/Encoding"]);
            if (encoding is PdfDictionary dictionary)
            {
                return dictionary.Elements.GetName("/BaseEncoding") == "/WinAnsiEncoding" && !dictionary.Elements.ContainsKey("/Differences");
            }

            return (encoding as PdfName)?.Value == "/WinAnsiEncoding";
        } // !_IsWinAnsiEncoded()


        /// <summary>
        /// Finds the fonts that no content stream can select, neither by resource name nor by graphics state.
        /// If a stream cannot be read or the scan reaches its size or time limit, any font may be used and the result is empty.
        /// </summary>
        /// <remarks>shortcut: resource names are compared across the whole document and invisible text counts as use, so some unused fonts are missed; parse each content stream with its own resources if that matters.</remarks>
        internal static HashSet<PdfDictionary> FindUnusedFonts(PdfDocument document, TimeSpan maxScanTime)
        {
            var elapsed = Stopwatch.StartNew();
            Action checkTime = () =>
            {
                if (elapsed.Elapsed > maxScanTime)
                {
                    throw new TimeoutException("The scan for used fonts takes too long.");
                }
            };

            try
            {
                var unusedFonts = new HashSet<PdfDictionary>(_FindFonts(document));
                unusedFonts.ExceptWith(_FindUsedFonts(document, checkTime));
                return unusedFonts;
            }
            catch (Exception)
            {
                return new HashSet<PdfDictionary>();
            }
        } // !FindUnusedFonts()


        private static HashSet<PdfDictionary> _FindUsedFonts(PdfDocument document, Action checkTime)
        {
            var fonts = new List<KeyValuePair<string, PdfDictionary>>();
            foreach (KeyValuePair<string, PdfDictionary> font in _FindReferencedFonts(document))
            {
                checkTime();
                fonts.Add(font);
            }

            HashSet<string> usedNames = FindUsedNames(document, new HashSet<string>(fonts.Select(font => font.Key).Where(name => name != null), StringComparer.Ordinal), _FindStreamsWithoutText(document, checkTime), checkTime);
            // names with escapes or non-ASCII characters may be decoded differently here and in the content
            var usedFonts = new HashSet<PdfDictionary>(fonts
                .Where(font => font.Key == null || usedNames.Contains(font.Key) || font.Key.Any(c => c > 126 || c == '#'))
                .Select(font => font.Value));
            _AddDescendantFonts(usedFonts, checkTime);
            return usedFonts;
        } // !_FindUsedFonts()


        /// <summary>
        /// Returns those of the given names that occur in a stream of the document, except in the skipped streams.
        /// </summary>
        internal static HashSet<string> FindUsedNames(PdfDocument document, HashSet<string> names, HashSet<PdfItem> skippedStreams, Action checkTime)
        {
            var usedNames = new HashSet<string>(StringComparer.Ordinal);
            int maxLength = names.Select(name => name.Length).DefaultIfEmpty().Max();
            int remaining = MaxScannedContentSize;
            foreach (PdfDictionary dictionary in _FindDictionaries(document).Where(item => item.Stream != null && !skippedStreams.Contains(item)))
            {
                checkTime();
                byte[] content = InvoiceDescriptorPdfLoader.DecodeBounded(dictionary, remaining);
                remaining -= content.Length;
                for (int i = 0; i < content.Length; i++)
                {
                    if (content[i] != '/')
                    {
                        continue;
                    }

                    checkTime();
                    string name = "/" + PdfInputGuard.ReadName(content, i + 1, maxLength);
                    if (names.Contains(name))
                    {
                        usedNames.Add(name);
                    }
                }
            }
            return usedNames;
        } // !FindUsedNames()


        /// <summary>
        /// Finds the streams that are referenced only as image, image mask or font program. The /Subtype alone proves
        /// nothing: viewers ignore it in page contents and patterns.
        /// </summary>
        private static HashSet<PdfItem> _FindStreamsWithoutText(PdfDocument document, Action checkTime)
        {
            var xObjectResources = new HashSet<PdfItem>(_FindDictionaries(document).Select(dictionary => _Resolve(dictionary.Elements["/XObject"])).OfType<PdfDictionary>());
            // the same object may serve as pattern or glyph dictionary, whose streams contain text
            xObjectResources.ExceptWith(_FindDictionaries(document).SelectMany(dictionary => new[] { _Resolve(dictionary.Elements["/Pattern"]), _Resolve(dictionary.Elements["/CharProcs"]) }));
            var withoutText = new HashSet<PdfItem>();
            var others = new HashSet<PdfItem>();
            foreach (PdfItem item in _FindContainers(document))
            {
                checkTime();
                if (item is PdfArray array)
                {
                    others.UnionWith(array.Elements.OfType<PdfReference>().Select(_Resolve));
                }
                else if (item is PdfDictionary dictionary)
                {
                    bool isFontDescriptor = dictionary.Elements.GetName("/Type") == "/FontDescriptor";
                    bool isImage = _IsImage(dictionary);
                    bool isXObjectResource = xObjectResources.Contains(dictionary);
                    foreach (var element in dictionary.Elements.Where(element => element.Value is PdfReference))
                    {
                        PdfItem target = _Resolve(element.Value);
                        bool isFontProgram = isFontDescriptor && (element.Key == "/FontFile" || element.Key == "/FontFile2" || element.Key == "/FontFile3");
                        bool isUsedAsImage = _IsImage(target) && (isXObjectResource || (isImage && (element.Key == "/SMask" || element.Key == "/Mask")));
                        (isFontProgram || isUsedAsImage ? withoutText : others).Add(target);
                    }
                }
            }
            withoutText.ExceptWith(others);
            return withoutText;
        } // !_FindStreamsWithoutText()


        private static bool _IsImage(PdfItem item)
        {
            return item is PdfDictionary dictionary && dictionary.Elements.GetName("/Subtype") == "/Image";
        } // !_IsImage()


        private static PdfItem _Resolve(PdfItem item)
        {
            return item is PdfReference reference ? reference.Value : item;
        } // !_Resolve()


        /// <summary>
        /// Finds all font dictionaries, wherever they are used: pages, form XObjects, patterns, annotations.
        /// Viewers do not need the /Type entry, so everything that is referenced as a font counts, too.
        /// </summary>
        private static IEnumerable<PdfDictionary> _FindFonts(PdfDocument document)
        {
            var referencedFonts = new HashSet<PdfDictionary>(_FindReferencedFonts(document).Select(font => font.Value));
            _AddDescendantFonts(referencedFonts, () => { });
            return _FindDictionaries(document).Where(dictionary => referencedFonts.Contains(dictionary) || dictionary.Elements.GetName("/Type") == "/Font");
        } // !_FindFonts()


        /// <summary>
        /// Finds the fonts in resource dictionaries with their names, and the fonts of graphics states with null as name.
        /// </summary>
        private static IEnumerable<KeyValuePair<string, PdfDictionary>> _FindReferencedFonts(PdfDocument document)
        {
            var visited = new HashSet<PdfItem>(); // the PDF may share one object many times
            foreach (PdfDictionary dictionary in _FindDictionaries(document))
            {
                PdfItem fonts = _Resolve(dictionary.Elements["/Font"]);
                if (fonts == null || !visited.Add(fonts))
                {
                    continue;
                }

                if (fonts is PdfArray graphicsStateFont) // [font size]; a page destination named "Font" has a name instead of the size
                {
                    if (graphicsStateFont.Elements.Count < 2 || !(graphicsStateFont.Elements[1] is PdfName))
                    {
                        foreach (PdfDictionary font in graphicsStateFont.Elements.Select(_Resolve).OfType<PdfDictionary>())
                        {
                            yield return new KeyValuePair<string, PdfDictionary>(null, font);
                        }
                    }
                }
                else if (fonts is PdfDictionary fontResources)
                {
                    foreach (var entry in fontResources.Elements)
                    {
                        if (_Resolve(entry.Value) is PdfDictionary font)
                        {
                            yield return new KeyValuePair<string, PdfDictionary>(entry.Key, font);
                        }
                    }
                }
            }
        } // !_FindReferencedFonts()


        private static IEnumerable<PdfDictionary> _FindDictionaries(PdfDocument document)
        {
            return _FindContainers(document).OfType<PdfDictionary>();
        } // !_FindDictionaries()


        /// <summary>
        /// Finds all arrays and dictionaries.
        /// </summary>
        private static IEnumerable<PdfItem> _FindContainers(PdfDocument document)
        {
            // direct objects are only reachable through the indirect object that contains them
            var items = new Stack<PdfItem>(document.Internals.GetAllObjects());
            while (items.Count > 0)
            {
                PdfItem item = items.Pop();
                if (item is PdfArray array)
                {
                    yield return array;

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
        } // !_FindContainers()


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
