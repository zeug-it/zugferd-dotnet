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
