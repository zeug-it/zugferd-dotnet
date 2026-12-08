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
using OfficeOpenXml;
using ZUGFeRD.Excel;

namespace ZUGFeRD.Test
{
    [TestClass]
    public class ExcelExportTests
    {
        private static InvoiceDescriptor CreateInvoice()
        {
            var invoice = new InvoiceProvider().CreateInvoice();
            invoice.AddTradeAllowance(100m, CurrencyCodes.EUR, 1m, "discount", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
            invoice.ChargeTotalAmount = 0m;
            invoice.AllowanceTotalAmount = 1m;
            return invoice;
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void PartialReplacementFailureRecoversOrRetainsOriginal(bool destinationReappeared)
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "invoice.xlsx");
            string backup = Path.Combine(directory, "original.bak");
            File.WriteAllText(backup, "original");
            if (destinationReappeared)
                File.WriteAllText(output, "concurrent output");
            try
            {
                var recover = typeof(InvoiceConverter).GetMethod("RecoverPreviousExport",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                Assert.IsNotNull(recover);
                if (destinationReappeared)
                {
                    var error = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() =>
                        recover.Invoke(null, new object[] { output, backup, new IOException("replacement failed") }));
                    Assert.IsInstanceOfType<IOException>(error.InnerException);
                    Assert.Contains(backup, error.InnerException.Message);
                    Assert.AreEqual("original", File.ReadAllText(backup));
                    Assert.AreEqual("concurrent output", File.ReadAllText(output));
                }
                else
                {
                    recover.Invoke(null, new object[] { output, backup, new IOException("replacement failed") });
                    Assert.AreEqual("original", File.ReadAllText(output));
                    Assert.IsFalse(File.Exists(backup));
                }
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void RecoveryHandlesAbsentBackupAndBlockedDestination(bool backupExists)
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "invoice.xlsx");
            string backup = Path.Combine(directory, "original.bak");
            Directory.CreateDirectory(output);
            if (backupExists)
                File.WriteAllText(backup, "original");
            try
            {
                var recover = typeof(InvoiceConverter).GetMethod("RecoverPreviousExport",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                Assert.IsNotNull(recover);
                if (backupExists)
                {
                    var error = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() =>
                        recover.Invoke(null, new object[] { output, backup, new IOException("replacement failed") }));
                    Assert.IsInstanceOfType<IOException>(error.InnerException);
                    Assert.Contains(backup, error.InnerException.Message);
                    Assert.AreEqual("original", File.ReadAllText(backup));
                }
                else
                    recover.Invoke(null, new object[] { output, backup, new IOException("replacement failed") });
                Assert.IsTrue(Directory.Exists(output));
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void BackupReplacementPublishesOrPreservesPreviousFile(bool replacementExists)
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "invoice.xlsx");
            string staged = Path.Combine(directory, "staged.xlsx");
            string backup = Path.Combine(directory, "original.bak");
            File.WriteAllText(output, "original");
            if (replacementExists)
                File.WriteAllText(staged, "replacement");
            try
            {
                var replace = typeof(InvoiceConverter).GetMethod("ReplaceWorkbook",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                Assert.IsNotNull(replace);
                if (replacementExists)
                {
                    replace.Invoke(null, new object[] { staged, output, backup });
                    Assert.AreEqual("replacement", File.ReadAllText(output));
                }
                else
                {
                    var error = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() =>
                        replace.Invoke(null, new object[] { staged, output, backup }));
                    Assert.IsInstanceOfType<IOException>(error.InnerException);
                    Assert.AreEqual("original", File.ReadAllText(output));
                }
                Assert.IsFalse(File.Exists(backup));
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        public void TemporaryCleanupFailureDoesNotRemoveDestination()
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "sentinel");
            File.WriteAllText(output, "keep");
            try
            {
                var cleanup = typeof(InvoiceConverter).GetMethod("DeleteTemporaryFile",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                Assert.IsNotNull(cleanup);
                // A directory at the owned temporary name cannot be deleted with File.Delete.
                cleanup.Invoke(null, new object[] { directory });
                Assert.AreEqual("keep", File.ReadAllText(output));
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        public void LockedWindowsWorkbookPreservesPreviousExport()
        {
            if (!OperatingSystem.IsWindows())
                Assert.Inconclusive("Windows file sharing semantics are required.");
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "invoice.xlsx");
            try
            {
                InvoiceConverter.ToExcel(CreateInvoice(), output);
                byte[] original = File.ReadAllBytes(output);
                using (var locked = new FileStream(output, FileMode.Open, FileAccess.Read, FileShare.Read))
                    Assert.ThrowsExactly<IOException>(() => InvoiceConverter.ToExcel(CreateInvoice(), output));
                CollectionAssert.AreEqual(original, File.ReadAllBytes(output));
                Assert.HasCount(1, Directory.GetFiles(directory));
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        public void FailedExportPreservesExistingWorkbook()
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "invoice.xlsx");
            try
            {
                InvoiceConverter.ToExcel(CreateInvoice(), output);
                byte[] original = File.ReadAllBytes(output);
                Assert.ThrowsExactly<NullReferenceException>(() => InvoiceConverter.ToExcel((InvoiceDescriptor)null!, output));
                CollectionAssert.AreEqual(original, File.ReadAllBytes(output));
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        public void FailedPublicationPreservesDestinationAndCleansStagingFile()
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            string output = Path.Combine(directory, "invoice.xlsx");
            Directory.CreateDirectory(output);
            string sentinel = Path.Combine(output, "sentinel");
            File.WriteAllText(sentinel, "keep");
            try
            {
                Exception? error = null;
                try { InvoiceConverter.ToExcel(CreateInvoice(), output); }
                catch (Exception exception) { error = exception; }
                Assert.IsTrue(error is IOException || error is UnauthorizedAccessException);
                Assert.AreEqual("keep", File.ReadAllText(sentinel));
                Assert.HasCount(0, Directory.GetFiles(directory));
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        public void SuccessfulExportReplacesSymlinkWithoutChangingItsTarget()
        {
            if (OperatingSystem.IsWindows())
                Assert.Inconclusive("Creating symbolic links on Windows requires a privilege or Developer Mode.");
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "invoice.xlsx");
            string target = Path.Combine(directory, "target.xlsx");
            File.WriteAllText(target, "keep target");
            File.CreateSymbolicLink(output, target);
            try
            {
                InvoiceConverter.ToExcel(CreateInvoice(), output);
                Assert.IsNull(new FileInfo(output).LinkTarget);
                Assert.AreEqual("keep target", File.ReadAllText(target));
                using (var workbook = new ExcelPackage(new FileInfo(output)))
                    Assert.AreEqual("Name", workbook.Workbook.Worksheets["Positions"].Cells["B1"].Text);
            }
            finally { Directory.Delete(directory, true); }
        }

        [TestMethod]
        public void SuccessfulExportCreatesAndReplacesWorkbook()
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string output = Path.Combine(directory, "invoice.xlsx");
            try
            {
                InvoiceConverter.ToExcel(CreateInvoice(), output);
                using (var workbook = new ExcelPackage(new FileInfo(output)))
                    Assert.AreEqual("Name", workbook.Workbook.Worksheets["Positions"].Cells["B1"].Text);
                File.WriteAllText(output, "previous output");
                InvoiceConverter.ToExcel(CreateInvoice(), output);
                using (var workbook = new ExcelPackage(new FileInfo(output)))
                    Assert.AreEqual("Name", workbook.Workbook.Worksheets["Positions"].Cells["B1"].Text);
            }
            finally { Directory.Delete(directory, true); }
        }
    }
}
