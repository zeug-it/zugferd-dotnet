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
        private static readonly string[] ValidationArguments = { "--format", "xml", "--flavour", "3b", "--maxfailuresdisplayed", "0", "--loglevel", "0" };
        private readonly string executablePath;
        private readonly string[] launcherArguments;
        private readonly TimeSpan timeout;

        /// <summary>Configures an absolute executable path and a finite timeout (default 60 seconds).
        /// The executable is trusted configuration; no shell or custom command arguments are accepted.
        /// On Windows use <see cref="ForCliJar"/>: the installer's <c>verapdf.bat</c> needs a shell and is not supported.</summary>
        public VeraPdfA3Verifier(string executablePath, TimeSpan? timeout = null)
            : this(RequireFile(executablePath, nameof(executablePath), "An existing absolute veraPDF executable path is required."),
                Array.Empty<string>(), timeout)
        {
        }

        private VeraPdfA3Verifier(string executablePath, string[] launcherArguments, TimeSpan? timeout)
        {
            this.executablePath = executablePath;
            this.launcherArguments = launcherArguments;
            this.timeout = timeout ?? TimeSpan.FromSeconds(60);
            if (this.timeout <= TimeSpan.Zero || this.timeout > TimeSpan.FromMinutes(10))
                throw new ArgumentOutOfRangeException(nameof(timeout), "Timeout must be positive and at most ten minutes.");
        }

        /// <summary>Runs the veraPDF CLI jar directly with Java (<c>java -jar cli-{version}.jar</c> plus the same fixed
        /// arguments), the same on Windows, Linux and macOS. Use this on Windows instead of <c>verapdf.bat</c>.
        /// Both paths must be absolute existing files (<paramref name="javaPath"/> e.g. <c>C:\Program Files\...\bin\java.exe</c>,
        /// <paramref name="cliJarPath"/> the installer's <c>bin/cli-{version}.jar</c>). They are trusted configuration and passed
        /// as single process arguments without a shell; no further Java options are added.</summary>
        public static VeraPdfA3Verifier ForCliJar(string javaPath, string cliJarPath, TimeSpan? timeout = null)
        {
            RequireFile(javaPath, nameof(javaPath), "An existing absolute Java executable path is required.");
            RequireFile(cliJarPath, nameof(cliJarPath), "An existing absolute veraPDF CLI jar path is required.");
            if (!string.Equals(Path.GetExtension(cliJarPath), ".jar", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The veraPDF CLI path must name a .jar file.", nameof(cliJarPath));
            return new VeraPdfA3Verifier(javaPath, new[] { "-jar", cliJarPath }, timeout);
        }

        private static string RequireFile(string path, string name, string message)
        {
            if (path == null) throw new ArgumentNullException(name);
            if (!Path.IsPathFullyQualified(path) || !File.Exists(path)) throw new ArgumentException(message, name);
            return path;
        }

        internal string FileName => executablePath;

        internal string[] Arguments(string pdfPath) => launcherArguments.Concat(ValidationArguments).Append(pdfPath).ToArray();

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
                foreach (string argument in Arguments(path))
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
