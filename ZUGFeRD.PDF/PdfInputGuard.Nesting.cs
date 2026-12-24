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
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace ZUGFeRD.PDF
{
    internal static partial class PdfInputGuard
    {
        /// <summary>
        /// Maximum nesting of arrays and dictionaries in one object. PDFsharp parses them recursively and a stack
        /// overflow ends the process. Measured with PDFsharp-extended 1.4.0 on .NET 10 (arm64): the overflow starts at
        /// about 600 levels with a stack of 256 KB (IIS), 2,350 with 1 MB and 18,000 with 8 MB.
        /// </summary>
        internal const int MaxNestingDepth = 256;


        /// <summary>
        /// Rejects a PDF with an object that is nested deeper than <see cref="MaxNestingDepth"/>.
        /// PDFsharp starts parsing only behind an "obj" or "trailer" keyword and at the offsets listed in object streams,
        /// so every such position is checked, wherever it occurs. The bytes read are limited because objects may overlap.
        /// </summary>
        /// <remarks>shortcut: encrypted PDFs with object streams are rejected; decrypt the object streams here if such PDFs must be accepted.</remarks>
        internal static void CheckNesting(byte[] pdf)
        {
            long budget = 2L * pdf.Length + 1024 * 1024;
            var objectStreams = new List<KeyValuePair<int, Dictionary<string, int>>>();
            bool hasCrossReferenceStream = false;
            bool isEncrypted = false;
            for (int i = 0; i < pdf.Length; i++)
            {
                bool isTrailer = _IsKeyword(pdf, i, "trailer");
                int start = i + (isTrailer ? 7 : _IsKeyword(pdf, i, "obj") ? 3 : 0);
                if (start == i)
                {
                    continue;
                }

                var lexer = new Lexer(pdf, start);
                var entries = new Dictionary<string, int>(StringComparer.Ordinal);
                if (!_CheckObject(lexer, entries, ref budget))
                {
                    continue;
                }

                // PDFsharp reads /Encrypt only from trailers and cross-reference streams
                isEncrypted |= isTrailer && entries.ContainsKey("Encrypt");
                if (entries.Count > 0 && _Next(lexer, ref budget) == Token.Keyword && lexer.Text == "stream")
                {
                    bool isCrossReferenceStream = entries.ContainsKey("W");
                    hasCrossReferenceStream |= isCrossReferenceStream;
                    isEncrypted |= isCrossReferenceStream && entries.ContainsKey("Encrypt");
                    if (entries.ContainsKey("N")) // required in object streams, but also used by ICC profiles
                    {
                        objectStreams.Add(new KeyValuePair<int, Dictionary<string, int>>(lexer.FindStreamStart(), entries));
                    }
                }
            }

            if (!hasCrossReferenceStream || objectStreams.Count == 0)
            {
                return; // only a cross-reference stream can refer to object streams
            }
            if (isEncrypted)
            {
                throw new NotSupportedException("Encrypted PDFs with object streams are not supported.");
            }

            long remaining = InvoicePdfProcessor.MaxDecodedPdfSize;
            using (var input = new BudgetedInput(pdf, 2L * pdf.Length + 1024 * 1024))
            {
                foreach (var objectStream in objectStreams)
                {
                    _CheckObjectStream(pdf, objectStream.Key, objectStream.Value, input, ref remaining, ref budget);
                }
            }
        } // !CheckNesting()


        /// <summary>
        /// Checks the objects in a stream with an /N entry. The data is read to its natural end, but PDFsharp may stop
        /// earlier because of /Length. That cannot hide an object: the objects must start behind the whole header, so
        /// PDFsharp reads either the same offsets or, if the header is cut, one behind the end of its data.
        /// </summary>
        private static void _CheckObjectStream(byte[] pdf, int dataStart, Dictionary<string, int> entries, BudgetedInput input, ref long remaining, ref long budget)
        {
            int? count = _ReadInteger(pdf, entries["N"]);
            bool hasFirst = entries.TryGetValue("First", out int firstPosition);
            int? first = hasFirst ? _ReadInteger(pdf, firstPosition) : 0;
            int layers = entries.TryGetValue("Filter", out int filterPosition) ? _CountFlateLayers(pdf, filterPosition) : 0;
            if (layers > 0 && entries.TryGetValue("DecodeParms", out int parmsPosition))
            {
                _CheckDecodeParms(pdf, parmsPosition, layers, ref budget);
            }

            byte[] data = pdf;
            if (layers > 0)
            {
                input.Position = Math.Min(dataStart, pdf.Length);
                data = _InflateLayers(input, layers, ref remaining);
                dataStart = 0;
                budget += 2L * data.Length;
            }

            int length = data.Length - dataStart;
            var header = new Lexer(data, dataStart);
            if (!hasFirst && (count == null || count <= length) && !_StartsWithTwoNumbers(header, ref budget))
            {
                return; // an ICC profile; as an object stream PDFsharp could not read it either
            }
            if (count == null || first == null)
            {
                throw new NotSupportedException("PDFs with indirect or invalid values in object streams are not supported.");
            }

            var offsets = new List<long>(); // with repetitions, because PDFsharp parses the object again for every object number
            header = new Lexer(data, dataStart);
            for (int i = 0; i < count; i++)
            {
                if (_Next(header, ref budget) != Token.Integer || _Next(header, ref budget) != Token.Integer || header.Value < 0)
                {
                    throw new InvalidDataException("The header of an object stream in the PDF is invalid.");
                }
                offsets.Add((long)first.Value + header.Value);
            }
            if (offsets.Count > 0 && (header.Position - dataStart > first || offsets.Max() >= length))
            {
                throw new InvalidDataException("The object offsets of an object stream in the PDF are invalid.");
            }

            foreach (long offset in offsets)
            {
                var lexer = new Lexer(data, dataStart + (int)offset);
                if (_CheckObject(lexer, null, ref budget) && _Next(lexer, ref budget) == Token.Keyword && lexer.Text == "stream")
                {
                    // forbidden (ISO 32000-1, 7.5.7), but PDFsharp reads it, even as another object stream
                    throw new NotSupportedException("PDFs with streams inside object streams are not supported.");
                }
            }
        } // !_CheckObjectStream()


        /// <summary>
        /// The second number may have any form, because /Length can cut "3.5" to "3" for PDFsharp.
        /// The first one must be an integer, because nothing follows it if it is cut.
        /// </summary>
        private static bool _StartsWithTwoNumbers(Lexer lexer, ref long budget)
        {
            if (_Next(lexer, ref budget) != Token.Integer)
            {
                return false;
            }
            _Next(lexer, ref budget);
            return lexer.IsNumber;
        } // !_StartsWithTwoNumbers()


        /// <summary>
        /// Reads one array or dictionary. Returns false for anything else and when PDFsharp would throw.
        /// The positions of the values of a dictionary are added to entries if it is not null.
        /// </summary>
        private static bool _CheckObject(Lexer lexer, Dictionary<string, int> entries, ref long budget)
        {
            int depth = 0;
            int items = 0; // keys and values of the outer dictionary
            string key = null;
            bool isDictionary = false;
            while (true)
            {
                int start = lexer.Position;
                Token token = _Next(lexer, ref budget);

                if (token == Token.Close)
                {
                    depth--;
                    if (depth <= 0)
                    {
                        return depth == 0;
                    }
                    continue;
                }
                bool isContainer = token == Token.BeginArray || token == Token.BeginDictionary;
                bool isReference = token == Token.Keyword && lexer.Text == "R";
                if (token == Token.Invalid || (depth == 0 && !isContainer) ||
                    (token == Token.Keyword && !isReference && lexer.Text != "null" && lexer.Text != "true" && lexer.Text != "false"))
                {
                    return false;
                }

                if (depth == 1 && isDictionary && entries != null)
                {
                    if (items % 2 == 1 && key != null && !isReference)
                    {
                        entries[key] = start;
                    }
                    key = items % 2 == 0 && token == Token.Name ? lexer.Text : null;
                    items += isReference ? -1 : 1; // "5 0 R" is one item
                }

                if (isContainer)
                {
                    isDictionary |= depth == 0 && token == Token.BeginDictionary;
                    depth++;
                    if (depth > MaxNestingDepth)
                    {
                        throw new InvalidDataException($"The PDF nests arrays and dictionaries deeper than {MaxNestingDepth} levels.");
                    }
                }
            }
        } // !_CheckObject()


        private static Token _Next(Lexer lexer, ref long budget)
        {
            int start = lexer.Position;
            Token token = lexer.Next();
            budget -= lexer.Position - start;
            if (budget < 0)
            {
                throw new InvalidDataException("The PDF contains too many overlapping objects.");
            }
            return token;
        } // !_Next()


        /// <summary>
        /// Returns null for anything else than a direct integer.
        /// </summary>
        private static int? _ReadInteger(byte[] pdf, int position)
        {
            var lexer = new Lexer(pdf, position);
            if (lexer.Next() != Token.Integer)
            {
                return null;
            }
            int value = lexer.Value;
            return lexer.Next() == Token.Integer ? (int?)null : value; // two integers begin a reference like "5 0 R"
        } // !_ReadInteger()


        private static bool _IsNull(byte[] pdf, int position)
        {
            var lexer = new Lexer(pdf, position);
            return lexer.Next() == Token.Keyword && lexer.Text == "null";
        } // !_IsNull()


        private static int _CountFlateLayers(byte[] pdf, int position)
        {
            if (_IsNull(pdf, position))
            {
                return 0;
            }

            var lexer = new Lexer(pdf, position);
            Token token = lexer.Next();
            bool isArray = token == Token.BeginArray;
            if (isArray)
            {
                token = lexer.Next();
            }

            int layers = 0;
            while (token == Token.Name && (lexer.Text == "FlateDecode" || lexer.Text == "Fl") && layers < MaxFlateLayers)
            {
                layers++;
                if (!isArray)
                {
                    return layers;
                }
                token = lexer.Next();
            }
            if (!isArray || token != Token.Close)
            {
                throw new NotSupportedException("PDFs with other filters than FlateDecode for object streams are not supported.");
            }
            return layers;
        } // !_CountFlateLayers()


        /// <summary>
        /// Accepts only parameters that do not change the data: null and dictionaries without predictor.
        /// </summary>
        private static void _CheckDecodeParms(byte[] pdf, int position, int layers, ref long budget)
        {
            var lexer = new Lexer(pdf, position);
            bool isArray = new Lexer(pdf, position).Next() == Token.BeginArray;
            if (isArray)
            {
                lexer.Next();
            }

            int count = 0;
            while (isArray ? new Lexer(pdf, lexer.Position).Next() != Token.Close : count == 0)
            {
                count++;
                if (_IsNull(pdf, lexer.Position))
                {
                    lexer.Next();
                    continue;
                }

                var parms = new Dictionary<string, int>(StringComparer.Ordinal);
                if (!_CheckObject(lexer, parms, ref budget) || (parms.TryGetValue("Predictor", out int predictor) && _ReadInteger(pdf, predictor) != 1))
                {
                    throw new NotSupportedException("PDFs with decode parameters for object streams are not supported.");
                }
            }

            if (isArray && count != layers)
            {
                // PDFsharp does not decode the data in this case
                throw new NotSupportedException("PDFs with different numbers of filters and decode parameters for object streams are not supported.");
            }
        } // !_CheckDecodeParms()


        private static byte[] _InflateLayers(BudgetedInput input, int layers, ref long remaining)
        {
            Stream source = input;
            byte[] data = null;
            for (int i = 0; i < layers; i++)
            {
                // PDFsharp skips the zlib header without checking it
                source.ReadByte();
                source.ReadByte();
                using (var inflated = new DeflateStream(source, CompressionMode.Decompress, leaveOpen: true))
                using (var result = new MemoryStream())
                {
                    try
                    {
                        CopyBounded(inflated, result, ref remaining);
                    }
                    catch (InvalidDataException ex)
                    {
                        throw new InvalidDataException("The compressed data of an object stream or ICC profile in the PDF is damaged.", ex);
                    }
                    data = result.ToArray();
                }
                if (remaining < 0 || input.Remaining < 0)
                {
                    throw new InvalidDataException($"The object streams in the PDF exceed the maximum decoded size of {InvoicePdfProcessor.MaxDecodedPdfSize} bytes or overlap.");
                }
                source = new MemoryStream(data, writable: false);
            }
            return data;
        } // !_InflateLayers()


        private enum Token
        {
            Invalid, // also the end of the data
            BeginArray,
            BeginDictionary,
            Close,
            Name,
            Integer,
            Keyword,
            Other
        }


        /// <summary>
        /// Splits PDF syntax into tokens exactly like the lexer of PDFsharp, including its handling of invalid input.
        /// Any difference could hide brackets from the check.
        /// </summary>
        private sealed class Lexer
        {
            private const int MaxTextLength = 16; // enough for the names and keywords used here
            private readonly byte[] _data;

            internal int Position { get; private set; }

            /// <summary>Name without slash, or keyword; cut after MaxTextLength + 1 characters</summary>
            internal string Text { get; private set; }

            internal int Value { get; private set; }

            /// <summary>The last token begins like a number, even if it is not an integer</summary>
            internal bool IsNumber { get; private set; }

            internal Lexer(byte[] data, int position)
            {
                _data = data;
                Position = position;
            }


            internal Token Next()
            {
                _SkipWhiteSpace();
                while (_Current == '%')
                {
                    while (_Current >= 0 && _Current != '\r' && _Current != '\n')
                    {
                        Position++;
                    }
                    _SkipWhiteSpace();
                }

                int first = _Current;
                IsNumber = (first >= '0' && first <= '9') || first == '+' || first == '-' || first == '.';
                if (first < 0)
                {
                    return Token.Invalid;
                }
                if (IsNumber)
                {
                    return _ReadNumber();
                }
                if (first >= 'a' && first <= 'z')
                {
                    return _ReadKeyword();
                }

                Position++;
                switch (first)
                {
                    case '[':
                        return Token.BeginArray;
                    case ']':
                        return Token.Close;
                    case '/':
                        return _ReadName();
                    case 'R': // ends a reference; the next token may follow directly
                        Text = "R";
                        return Token.Keyword;
                    case '(':
                        return _SkipString();
                    case '<':
                        if (_Current != '<')
                        {
                            return _SkipHexString();
                        }
                        Position++;
                        return Token.BeginDictionary;
                    case '>':
                        if (_Current != '>')
                        {
                            return Token.Invalid;
                        }
                        Position++;
                        return Token.Close;
                    default:
                        return Token.Invalid;
                }
            } // !Next()


            /// <summary>
            /// Moves from the end of the keyword "stream" to the first byte of the data.
            /// </summary>
            internal int FindStreamStart()
            {
                while (_Current == ' ')
                {
                    Position++;
                }
                if (_Current == '\r' || _Current == '\n')
                {
                    _SkipCharacter();
                }
                return Position;
            } // !FindStreamStart()


            private int _Current => Position < _data.Length ? _data[Position] : -1;


            /// <summary>
            /// CR LF counts as one character.
            /// </summary>
            private void _SkipCharacter()
            {
                bool isCarriageReturn = _Current == '\r';
                Position++;
                if (isCarriageReturn && _Current == '\n')
                {
                    Position++;
                }
            } // !_SkipCharacter()


            private void _SkipWhiteSpace()
            {
                while (Position < _data.Length && _IsWhiteSpace(_data[Position]))
                {
                    Position++;
                }
            } // !_SkipWhiteSpace()


            private Token _ReadNumber()
            {
                bool isNegative = _Current == '-';
                if (isNegative || _Current == '+')
                {
                    Position++;
                }

                long value = 0;
                bool hasPoint = false;
                for (; (_Current >= '0' && _Current <= '9') || _Current == '.'; Position++)
                {
                    if (_Current != '.')
                    {
                        value = Math.Min(value * 10 + _Current - '0', int.MaxValue + 2L);
                    }
                    else if (hasPoint)
                    {
                        return Token.Invalid;
                    }
                    else
                    {
                        hasPoint = true;
                    }
                }

                value = isNegative ? -value : value;
                if (hasPoint || value > int.MaxValue || value < int.MinValue)
                {
                    return Token.Other;
                }
                Value = (int)value;
                return Token.Integer;
            } // !_ReadNumber()


            private Token _ReadKeyword()
            {
                var text = new StringBuilder();
                for (; _Current >= 0 && char.IsLetter((char)_Current); Position++)
                {
                    if (text.Length <= MaxTextLength)
                    {
                        text.Append((char)_Current);
                    }
                }
                Text = text.ToString();
                return Token.Keyword;
            } // !_ReadKeyword()


            private Token _ReadName()
            {
                var text = new StringBuilder();
                while (_Current >= 0 && _IsRegular((byte)_Current))
                {
                    char c = (char)_Current;
                    Position++;
                    if (c == '#')
                    {
                        // the two characters behind # belong to the name even if they are brackets
                        int high = _ReadHexDigit();
                        c = (char)(high * 16 + _ReadHexDigit());
                    }
                    if (text.Length <= MaxTextLength)
                    {
                        text.Append(c);
                    }
                }
                Text = text.ToString();
                return Token.Name;
            } // !_ReadName()


            private int _ReadHexDigit()
            {
                int digit = _Current < 0 ? 0 : Math.Max(0, _HexValue((byte)_Current));
                _SkipCharacter();
                return digit;
            } // !_ReadHexDigit()


            private Token _SkipString()
            {
                int level = 1;
                while (level > 0 && _Current >= 0)
                {
                    int c = _Current;
                    Position++;
                    if (c == '\\')
                    {
                        _SkipCharacter();
                    }
                    else if (c == '(')
                    {
                        level++;
                    }
                    else if (c == ')')
                    {
                        level--;
                    }
                }
                return Token.Other;
            } // !_SkipString()


            /// <summary>
            /// PDFsharp reads pairs of digits and takes any character as a digit. Only a space may stand instead of
            /// the second digit; behind other white-space even > counts as the second digit.
            /// </summary>
            private Token _SkipHexString()
            {
                while (true)
                {
                    _SkipWhiteSpace();
                    if (_Current != '>')
                    {
                        Position++;
                        if (_Current == ' ')
                        {
                            continue;
                        }
                        if (_Current != '>')
                        {
                            _SkipWhiteSpace();
                            Position++;
                            if (Position >= _data.Length)
                            {
                                return Token.Invalid;
                            }
                            continue;
                        }
                    }
                    Position++;
                    return Token.Other;
                }
            } // !_SkipHexString()
        }
    }
}
