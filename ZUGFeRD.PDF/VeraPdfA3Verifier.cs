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
#if NET8_0_OR_GREATER
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace ZUGFeRD.PDF
{
    /// <summary>Runs a configured veraPDF executable with the fixed PDF/A-3b profile (.NET 8 only).</summary>
    public sealed class VeraPdfA3Verifier : IPdfA3Verifier
    {
        private readonly string executablePath;
        private readonly TimeSpan timeout;

        /// <summary>Configures an absolute executable path and a finite timeout (default 60 seconds).
        /// The executable is trusted configuration; no shell or custom command arguments are accepted.</summary>
        public VeraPdfA3Verifier(string executablePath, TimeSpan? timeout = null)
        {
            if (executablePath == null) throw new ArgumentNullException(nameof(executablePath));
            if (!Path.IsPathFullyQualified(executablePath) || !File.Exists(executablePath))
                throw new ArgumentException("An existing absolute veraPDF executable path is required.", nameof(executablePath));
            this.executablePath = executablePath;
            this.timeout = timeout ?? TimeSpan.FromSeconds(60);
            if (this.timeout <= TimeSpan.Zero || this.timeout > TimeSpan.FromMinutes(10))
                throw new ArgumentOutOfRangeException(nameof(timeout), "Timeout must be positive and at most ten minutes.");
        }

        /// <inheritdoc/>
        public async Task<bool> IsPdfA3BAsync(Stream pdf, CancellationToken cancellationToken)
        {
            if (pdf == null) throw new ArgumentNullException(nameof(pdf));
            cancellationToken.ThrowIfCancellationRequested();
            var directory = Directory.CreateTempSubdirectory("zugferd-verapdf-");
            Exception failure = null;
            try
            {
                string path = Path.Combine(directory.FullName, "document.pdf");
                // Reuse the parser's raw input budgets before handing data to another parser.
                byte[] bytes = PdfInputGuard.ReadChecked(pdf);
                await File.WriteAllBytesAsync(path, bytes, cancellationToken).ConfigureAwait(false);
                var start = new ProcessStartInfo(executablePath)
                {
                    UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
                    CreateNoWindow = true, WorkingDirectory = directory.FullName,
                    StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
                };
                foreach (string argument in new[] { "--format", "xml", "--flavour", "3b", "--maxfailuresdisplayed", "0", "--loglevel", "0", path })
                    start.ArgumentList.Add(argument);
                using (var process = new Process { StartInfo = start })
                using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
                {
                    deadline.CancelAfter(timeout);
                    if (!process.Start()) throw new InvalidOperationException("veraPDF could not be started.");
                    using (deadline.Token.Register(() => TryKill(process)))
                    {
                        try
                        {
                            var report = ReadBoundedAsync(process.StandardOutput, 4 * 1024 * 1024, deadline);
                            var errors = ReadBoundedAsync(process.StandardError, 64 * 1024, deadline);
                            await Task.WhenAll(report, errors, process.WaitForExitAsync(deadline.Token)).ConfigureAwait(false);
                            if (process.ExitCode != 0) return false;
                            return IsCompliantReport(await report.ConfigureAwait(false));
                        }
                        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                        {
                            throw new TimeoutException("veraPDF validation exceeded its configured deadline or report limit.");
                        }
                        finally
                        {
                            TryKill(process);
                            using (var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                            {
                                try { await process.WaitForExitAsync(cleanup.Token).ConfigureAwait(false); }
                                catch (OperationCanceledException) { }
                            }
                        }
                    }
                }
            }
            catch (Exception error) { failure = error; throw; }
            finally
            {
                try { directory.Delete(true); }
                catch (IOException) when (failure != null) { failure.Data["VeraPdfTemporaryDirectory"] = directory.FullName; }
                catch (UnauthorizedAccessException) when (failure != null) { failure.Data["VeraPdfTemporaryDirectory"] = directory.FullName; }
            }
        }

        private static void TryKill(Process process)
        {
            try { if (!process.HasExited) process.Kill(true); }
            catch (InvalidOperationException) { }
            catch (Win32Exception) { }
        }

        private static async Task<string> ReadBoundedAsync(StreamReader reader, int limit, CancellationTokenSource deadline)
        {
            var result = new StringBuilder();
            var buffer = new char[4096];
            int read;
            while ((read = await reader.ReadAsync(buffer.AsMemory(), deadline.Token).ConfigureAwait(false)) != 0)
            {
                if (read > limit - result.Length)
                {
                    deadline.Cancel();
                    throw new InvalidDataException("veraPDF exceeded the report size limit.");
                }
                result.Append(buffer, 0, read);
            }
            return result.ToString();
        }

        internal static bool IsCompliantReport(string report)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 4 * 1024 * 1024 };
            using (var input = new StringReader(report))
            using (var reader = XmlReader.Create(input, settings))
            {
                var document = XDocument.Load(reader);
                var root = document.Root;
                if (root == null || root.Name != "report") return false;
                var jobs = root.Elements("jobs").Elements("job").ToArray();
                if (jobs.Length != 1) return false;
                var reports = jobs[0].Elements("validationReport").ToArray();
                if (reports.Length != 1) return false;
                var validation = reports[0];
                var summary = root.Element("batchSummary");
                var counts = summary?.Element("validationReports");
                return (string)validation.Attribute("isCompliant") == "true" &&
                    (string)validation.Attribute("profileName") == "PDF/A-3b validation profile" &&
                    (string)validation.Attribute("jobEndStatus") == "normal" &&
                    summary != null && (string)summary.Attribute("totalJobs") == "1" &&
                    new[] { "failedToParse", "encrypted", "outOfMemory", "veraExceptions" }.All(name => (string)summary.Attribute(name) == "0") &&
                    counts != null && (string)counts.Attribute("compliant") == "1" &&
                    (string)counts.Attribute("nonCompliant") == "0" && (string)counts.Attribute("failedJobs") == "0";
            }
        }
    }
}
#endif
