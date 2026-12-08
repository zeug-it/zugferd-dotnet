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
            await Assert.ThrowsExceptionAsync<TimeoutException>(() => verifier.IsPdfA3BAsync(source, CancellationToken.None));
            source.Position = 0;
            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            await Assert.ThrowsExceptionAsync<OperationCanceledException>(() => verifier.IsPdfA3BAsync(source, cancelled.Token));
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
        Assert.ThrowsException<System.Xml.XmlException>(() => VeraPdfA3Verifier.IsCompliantReport(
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
