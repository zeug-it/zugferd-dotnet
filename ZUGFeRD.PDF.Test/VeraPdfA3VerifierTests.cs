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
using ZUGFeRD.PDF;

namespace ZUGFeRD.PDF.Test;

[TestClass]
public sealed class VeraPdfA3VerifierTests
{
    [TestMethod]
    public async Task RealValidatorRejectsOrdinaryPdfAndAcceptsOfficialPdfA3()
    {
        string? executable = Environment.GetEnvironmentVariable("VERAPDF_EXECUTABLE");
        if (string.IsNullOrEmpty(executable)) Assert.Inconclusive("Set VERAPDF_EXECUTABLE to run real PDF/A validation.");
        var verifier = new VeraPdfA3Verifier(executable!);
        using var valid = File.OpenRead(PdfA3PreservationTests.Fixture);
        Assert.IsTrue(await verifier.IsPdfA3BAsync(valid, CancellationToken.None));
        using var invalid = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "../../../dummy.pdf"));
        Assert.IsFalse(await verifier.IsPdfA3BAsync(invalid, CancellationToken.None));
    }

    [TestMethod]
    public async Task RealJavaCliJarRejectsOrdinaryPdfAndAcceptsOfficialPdfA3()
    {
        string? java = Environment.GetEnvironmentVariable("JAVA_EXECUTABLE");
        string? jar = Environment.GetEnvironmentVariable("VERAPDF_CLI_JAR");
        if (string.IsNullOrEmpty(java) || string.IsNullOrEmpty(jar))
            Assert.Inconclusive("Set JAVA_EXECUTABLE and VERAPDF_CLI_JAR to run real PDF/A validation through java -jar.");
        var verifier = VeraPdfA3Verifier.ForCliJar(java!, jar!);
        using var valid = File.OpenRead(PdfA3PreservationTests.Fixture);
        Assert.IsTrue(await verifier.IsPdfA3BAsync(valid, CancellationToken.None));
        using var invalid = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "../../../dummy.pdf"));
        Assert.IsFalse(await verifier.IsPdfA3BAsync(invalid, CancellationToken.None));
    }

    [TestMethod]
    public void CliJarLauncherPassesPathsAsSingleArgumentsBeforeFixedValidationArguments()
    {
        // Spaces and shell metacharacters must reach the process unchanged as one argument each.
        string directory = Directory.CreateTempSubdirectory("verapdf args; & $(x) ").FullName;
        try
        {
            string java = Path.Combine(directory, "java & echo.exe");
            string jar = Path.Combine(directory, "--flavour 1b cli-1.30.4.JAR");
            File.WriteAllText(java, "");
            File.WriteAllText(jar, "");
            var verifier = VeraPdfA3Verifier.ForCliJar(java, jar);
            Assert.AreEqual(java, verifier.FileName);
            CollectionAssert.AreEqual(
                new[] { "-jar", jar, "--format", "xml", "--flavour", "3b", "--maxfailuresdisplayed", "0", "--loglevel", "0", "/tmp/d.pdf" },
                verifier.Arguments("/tmp/d.pdf"));
            CollectionAssert.AreEqual(
                new[] { "--format", "xml", "--flavour", "3b", "--maxfailuresdisplayed", "0", "--loglevel", "0", "/tmp/d.pdf" },
                new VeraPdfA3Verifier(java).Arguments("/tmp/d.pdf"));
        }
        finally { Directory.Delete(directory, true); }
    }

    [TestMethod]
    public void CliJarLauncherRequiresAbsoluteExistingJavaAndJar()
    {
        string directory = Directory.CreateTempSubdirectory("verapdf-launcher-").FullName;
        try
        {
            string java = Path.Combine(directory, "java");
            string jar = Path.Combine(directory, "cli.jar");
            string script = Path.Combine(directory, "verapdf.bat");
            File.WriteAllText(java, "");
            File.WriteAllText(jar, "");
            File.WriteAllText(script, "");
            Assert.ThrowsExactly<ArgumentNullException>(() => VeraPdfA3Verifier.ForCliJar(null!, jar));
            Assert.ThrowsExactly<ArgumentNullException>(() => VeraPdfA3Verifier.ForCliJar(java, null!));
            Assert.ThrowsExactly<ArgumentException>(() => VeraPdfA3Verifier.ForCliJar("java", jar));
            Assert.ThrowsExactly<ArgumentException>(() => VeraPdfA3Verifier.ForCliJar(java, "cli.jar"));
            Assert.ThrowsExactly<ArgumentException>(() => VeraPdfA3Verifier.ForCliJar(java, Path.Combine(directory, "missing.jar")));
            Assert.ThrowsExactly<ArgumentException>(() => VeraPdfA3Verifier.ForCliJar(java, script));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => VeraPdfA3Verifier.ForCliJar(java, jar, TimeSpan.Zero));
        }
        finally { Directory.Delete(directory, true); }
    }

    [TestMethod]
    public async Task HarmlessValidatorStubHasBoundedTimeoutAndCancellation()
    {
        if (OperatingSystem.IsWindows()) { Assert.Inconclusive("The harmless test stub uses a Unix executable script."); return; }
        string path = Path.Combine(Path.GetTempPath(), "verapdf-timeout-" + Guid.NewGuid().ToString("N"));
        try
        {
            File.WriteAllText(path, "#!/bin/sh\nexec /bin/sleep 30\n");
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            using var source = File.OpenRead(PdfA3PreservationTests.Fixture);
            var verifier = new VeraPdfA3Verifier(path, TimeSpan.FromMilliseconds(100));
            await Assert.ThrowsExactlyAsync<TimeoutException>(() => verifier.IsPdfA3BAsync(source, CancellationToken.None));
            source.Position = 0;
            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => verifier.IsPdfA3BAsync(source, cancelled.Token));
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    [DataRow("<report/>")]
    [DataRow("<report><jobs><job><validationReport isCompliant='true' profileName='PDF/A-3b validation profile'/></job></jobs></report>")]
    [DataRow("<report><jobs><job><validationReport isCompliant='true' profileName='PDF/A-1b validation profile'/></job></jobs></report>")]
    public void IncompleteOrWrongProfileReportDoesNotPass(string report)
    {
        Assert.IsFalse(VeraPdfA3Verifier.IsCompliantReport(report));
    }

    [TestMethod]
    public void ValidatorReportRejectsDtd()
    {
        Assert.ThrowsExactly<System.Xml.XmlException>(() => VeraPdfA3Verifier.IsCompliantReport(
            "<!DOCTYPE report [<!ELEMENT report ANY>]><report/>"));
    }

    [TestMethod]
    public async Task ExportWithSupportAttachmentAndBookmarkPassesRealValidation()
    {
        string? executable = Environment.GetEnvironmentVariable("VERAPDF_EXECUTABLE");
        if (string.IsNullOrEmpty(executable)) Assert.Inconclusive("Set VERAPDF_EXECUTABLE to run real PDF/A validation.");
        var verifier = new VeraPdfA3Verifier(executable!);
        using var source = PdfA3PreservationTests.ModifyFixture(document =>
        {
            PdfA3PreservationTests.AddSupport(document, false);
            PdfA3PreservationTests.AddCustomMetadata(document);
            document.Outlines.Add("Invoice bookmark", document.Pages[0], true);
        });
        using var target = new MemoryStream();
        await InvoicePdfProcessor.SaveToPdfA3Async(target, ZUGFeRDVersion.Version252, Profile.Basic, ZUGFeRDFormats.CII,
            source, new InvoiceProvider().CreateInvoice(), verifier);
        target.Position = 0;
        Assert.IsTrue(await verifier.IsPdfA3BAsync(target, CancellationToken.None));
    }

    [TestMethod]
    [DataRow(Profile.Minimum)]
    [DataRow(Profile.BasicWL)]
    [DataRow(Profile.Basic)]
    [DataRow(Profile.Comfort)]
    [DataRow(Profile.Extended)]
    [DataRow(Profile.XRechnung)]
    public async Task ExportPassesRealPdfA3BValidation(Profile profile)
    {
        string? executable = Environment.GetEnvironmentVariable("VERAPDF_EXECUTABLE");
        if (string.IsNullOrEmpty(executable)) Assert.Inconclusive("Set VERAPDF_EXECUTABLE to run real PDF/A validation.");
        var verifier = new VeraPdfA3Verifier(executable!);
        using var source = File.OpenRead(PdfA3PreservationTests.Fixture);
        using var target = new MemoryStream();
        await InvoicePdfProcessor.SaveToPdfA3Async(target, ZUGFeRDVersion.Version252, profile, ZUGFeRDFormats.CII,
            source, new InvoiceProvider().CreateInvoice(), verifier);
        target.Position = 0;
        Assert.IsTrue(await verifier.IsPdfA3BAsync(target, CancellationToken.None));
        string? artifacts = Environment.GetEnvironmentVariable("PDFA_TEST_ARTIFACTS");
        if (!string.IsNullOrEmpty(artifacts))
        {
            Directory.CreateDirectory(artifacts);
            File.WriteAllBytes(Path.Combine(artifacts, profile + ".pdf"), target.ToArray());
        }
    }
}
