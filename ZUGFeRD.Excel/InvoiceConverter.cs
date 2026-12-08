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
using ZUGFeRD;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ZUGFeRD.Excel
{
    public class InvoiceConverter
    {
        internal class PosColumns
        {
            public static readonly string LINE_ITEM_NO = "A";
            public static readonly string DESCRIPTION = "B";
            public static readonly string SELLER_ASSIGNED_ID = "C";
            public static readonly string NET_UNIT_PRICE = "D";
            public static readonly string GROSS_UNIT_PRICE = "E";
            public static readonly string QUANTITY = "F";
            public static readonly string LINE_TOTAL_AMOUNT = "G";
            public static readonly string TRADE_ALLOWANCE_CHARGE_0 = "H";
            public static readonly string TRADE_ALLOWANCE_CHARGE_1 = "I";
            public static readonly string TRADE_ALLOWANCE_CHARGE_2 = "J";
            public static readonly string TRADE_ALLOWANCE_CHARGE_TOTAL = "K";
            public static readonly string ADDITIONAL_REFERENCE = "L";
        }

        internal class HeadColumns
        {
            public static readonly string DESCRIPTION = "A";
            public static readonly string VALUE = "B";
            public static readonly string ANALYSIS = "C";
            public static readonly string EXPLANATION = "D";
        }



        public static void ToExcel(string inputPath, string outputPath)
        {
            InvoiceDescriptor desc = InvoiceDescriptor.Load(inputPath);
            ToExcel(desc, outputPath);
        } // !ToExcel()


        public static void ToExcel(InvoiceDescriptor descriptor, string outputPath)
        {
            outputPath = Path.GetFullPath(outputPath);
            string temporaryPath = Path.Combine(Path.GetDirectoryName(outputPath), Guid.NewGuid().ToString("N") + ".tmp");
            bool temporaryFileCreated = false;
            try
            {
                using (var package = new ExcelPackage())
                {
                    WriteWorkbook(descriptor, package);
                    using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        temporaryFileCreated = true;
                        package.SaveAs(stream);
                    }
                }

                // Publish only the complete workbook, replacing the directory entry (including symlinks).
                if (File.Exists(outputPath))
                {
                    string backupPath = System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                        System.Runtime.InteropServices.OSPlatform.Windows) ? temporaryPath + ".bak" : null;
                    ReplaceWorkbook(temporaryPath, outputPath, backupPath);
                }
                else
                    File.Move(temporaryPath, outputPath);
                temporaryFileCreated = false;
            }
            finally
            {
                if (temporaryFileCreated)
                    DeleteTemporaryFile(temporaryPath);
            }
        } // !ToExcel()


        private static void ReplaceWorkbook(string temporaryPath, string outputPath, string backupPath)
        {
            try
            {
                File.Replace(temporaryPath, outputPath, backupPath);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                if (backupPath != null)
                    RecoverPreviousExport(outputPath, backupPath, error);
                throw;
            }
            if (backupPath != null)
                DeleteTemporaryFile(backupPath);
        }


        private static void RecoverPreviousExport(string outputPath, string backupPath, Exception error)
        {
            // ReplaceFileW error 1177 can leave the original under the backup name.
            if (!File.Exists(backupPath))
                return;
            try
            {
                if (!File.Exists(outputPath))
                {
                    File.Move(backupPath, outputPath);
                    return;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            throw new IOException($"Excel replacement failed. The previous export is preserved at '{backupPath}'.", error);
        }


        private static void DeleteTemporaryFile(string path)
        {
            // Cleanup must not hide the export error if the temporary file becomes inaccessible.
            try { File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }


        private static void WriteWorkbook(InvoiceDescriptor descriptor, ExcelPackage pck)
        {
            ExcelWorksheet positionWorksheet = pck.Workbook.Worksheets.Add("Positions");

            new ExcelCell(positionWorksheet, PosColumns.LINE_ITEM_NO, 1).setText("No").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.DESCRIPTION, 1).setText("Name").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.SELLER_ASSIGNED_ID, 1).setText("Seller assigned Id").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.NET_UNIT_PRICE, 1).setText("Net Unit Price").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.GROSS_UNIT_PRICE, 1).setText("Gross Unit Price").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.QUANTITY, 1).setText("Billed Quantity").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.LINE_TOTAL_AMOUNT, 1).setText("Line Total Amount").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_0, 1).setText("Trade Allowance Charge per Unit (0)").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_1, 1).setText("Trade Allowance Charge per Unit (1)").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_2, 1).setText("Trade Allowance Charge per Unit (2)").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_TOTAL, 1).setText("Trade Allowance Charge Total").setBold().setBorderBottom();
            new ExcelCell(positionWorksheet, PosColumns.ADDITIONAL_REFERENCE, 1).setText("Reference").setBold().setBorderBottom();

            string cellForLineTotal = "";

            int i = 2;
            var lineItems = descriptor.GetTradeLineItems();
            foreach (TradeLineItem lineItem in lineItems)
            {
                new ExcelCell(positionWorksheet, PosColumns.LINE_ITEM_NO, i).setText(lineItem.AssociatedDocument?.LineID);

                if (!String.IsNullOrEmpty(lineItem.Name))
                {
                    new ExcelCell(positionWorksheet, PosColumns.DESCRIPTION, i).setText(lineItem.Name);
                }
                else if ((lineItem.AssociatedDocument != null) && (lineItem.AssociatedDocument.Notes.Count > 0))
                {
                    new ExcelCell(positionWorksheet, PosColumns.DESCRIPTION, i).setText(lineItem.AssociatedDocument.Notes[0].Content);
                }
                new ExcelCell(positionWorksheet, PosColumns.SELLER_ASSIGNED_ID, i).setText(lineItem.SellerAssignedID);
                new ExcelCell(positionWorksheet, PosColumns.NET_UNIT_PRICE, i).setValue(lineItem.NetUnitPrice, "0.00##");
                new ExcelCell(positionWorksheet, PosColumns.GROSS_UNIT_PRICE, i).setValue(lineItem.GrossUnitPrice, "0.00##");
                new ExcelCell(positionWorksheet, PosColumns.QUANTITY, i).setValue(lineItem.BilledQuantity, "0.00##");
                if (lineItem.LineTotalAmount.HasValue)
                {
                    new ExcelCell(positionWorksheet, PosColumns.LINE_TOTAL_AMOUNT, i).setValue(lineItem.LineTotalAmount.Value, "0.00");
                }

                foreach (AdditionalReferencedDocument ard in lineItem.GetAdditionalReferencedDocuments())
                {
                    if (ard.ReferenceTypeCode == ReferenceTypeCodes.IV)
                    {
                        new ExcelCell(positionWorksheet, PosColumns.ADDITIONAL_REFERENCE, i).setText(ard.ID);
                    }
                }


                new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_0, i).setValue(0m, "0.00##").formatWithDecimals();
                new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_1, i).setValue(0m, "0.00##").formatWithDecimals();
                new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_2, i).setValue(0m, "0.00##").formatWithDecimals();

                IList<AbstractTradeAllowanceCharge> tradeAllowanceCharges = lineItem.GetTradeAllowanceCharges();
                for (int j = 0; j < tradeAllowanceCharges.Count; j++)
                {
                    AbstractTradeAllowanceCharge tac = tradeAllowanceCharges[j];
                    string column = PosColumns.TRADE_ALLOWANCE_CHARGE_0;
                    if (j == 1)
                    {
                        column = PosColumns.TRADE_ALLOWANCE_CHARGE_1;
                    }
                    else if (j == 2)
                    {
                        column = PosColumns.TRADE_ALLOWANCE_CHARGE_2;
                    }
                    if (tac.ChargeIndicator == false) // Allowance
                    {
                        new ExcelCell(positionWorksheet, column, i).setValue(-tac.ActualAmount, "0.00##");
                    }
                    else
                    {
                        new ExcelCell(positionWorksheet, column, i).setValue(tac.ActualAmount, "0.00##");
                    }
                }

                new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_TOTAL, i).setFormula($"=SUM({PosColumns.TRADE_ALLOWANCE_CHARGE_0}{i}:{PosColumns.TRADE_ALLOWANCE_CHARGE_2}{i})*{PosColumns.QUANTITY}{i}")
                    .formatWithDecimals()
                    .setColor(ExcelColors.Green);

                i += 1;
            }

            i += 2;
            if (lineItems.Count > 0)
            {
                ExcelCell cell = new ExcelCell(positionWorksheet, PosColumns.LINE_TOTAL_AMOUNT, i).setFormula($"=sum({PosColumns.LINE_TOTAL_AMOUNT}2:{PosColumns.LINE_TOTAL_AMOUNT}{i - 3})").setBold(true).setColor(ExcelColors.Green).formatWithDecimals();
                cellForLineTotal = cell.getCellAddress();

                new ExcelCell(positionWorksheet, PosColumns.TRADE_ALLOWANCE_CHARGE_TOTAL, i).setFormula($"=sum({PosColumns.TRADE_ALLOWANCE_CHARGE_TOTAL}{2}:{PosColumns.TRADE_ALLOWANCE_CHARGE_TOTAL}{i - 3})").setBold(true).setColor(ExcelColors.Green).formatWithDecimals();
            }

            positionWorksheet.Cells[positionWorksheet.Dimension.Address].AutoFilter = true;
            positionWorksheet.View.FreezePanes(2, 1);
            positionWorksheet.Cells[positionWorksheet.Dimension.Address].AutoFitColumns();

            // ---- head area ----
            ExcelWorksheet headWorksheet = pck.Workbook.Worksheets.Add("Head");


            i = 1;

            // output allowance charges
            List<string> cellsForAllowanceChargesPerVAT = new List<string>();
            string cellForAllowanceAnalysis = "";
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Allowances and charges").setBold().joinColumns("B").setAlignCenter();

            i += 1;
            foreach (AbstractTradeAllowanceCharge tac in descriptor.TradeAllowanceCharges)
            {
                new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Base amount");
                new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(tac.BasisAmount, "0.00");

                i += 1;
                if (tac.ChargeIndicator == false)
                {
                    new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Allowance amount");
                    new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(-tac.ActualAmount, "0.00");
                }
                else
                {
                    new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Charge amount");
                    new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(tac.ActualAmount, "0.00");
                }
                new ExcelCell(headWorksheet, HeadColumns.EXPLANATION, i).setText("Negative value indicates allowance (discount), position value indicates (sur)charge").setItalic();

                cellForAllowanceAnalysis = String.Format("{0}{1}", HeadColumns.ANALYSIS, i); // placeholder for later
                cellsForAllowanceChargesPerVAT.Add(String.Format("{0}{1}", HeadColumns.VALUE, i));

                i += 1;

                new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Tax percent");
                new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(tac.Tax?.Percent, "0.00");

                i += 1;
            }

            // analysis of allowance charges
            if (cellsForAllowanceChargesPerVAT.Count > 0)
            {
                new ExcelCell(headWorksheet, cellForAllowanceAnalysis)
                    .setFormula("=" + string.Join("+", cellsForAllowanceChargesPerVAT)).formatWithDecimals().setColor(ExcelColors.Green);
            }

            i += 1;

            // output taxes
            List<string> cellsForTaxes = new List<string>();
            string cellForTaxAnalysis = "";
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Tax").setBold().joinColumns("B").setAlignCenter();
            i += 1;

            foreach (Tax tax in descriptor.GetApplicableTradeTaxes())
            {
                new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Base Amount");
                new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(tax.BasisAmount, "0.00");

                i += 1;
                new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Tax percent");
                new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(tax.Percent, "0.00");

                i += 1;
                new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Tax amount");
                new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(tax.TaxAmount, "0.00");

                cellsForTaxes.Add(String.Format("{0}{1}", HeadColumns.VALUE, i));
                cellForTaxAnalysis = String.Format("{0}{1}", HeadColumns.ANALYSIS, i);

                i += 1;
            }

            // analysis of taxes
            if (cellsForTaxes.Count > 0)
            {
                new ExcelCell(headWorksheet, cellForTaxAnalysis)
                    .setFormula("=" + string.Join("+", cellsForTaxes)).formatWithDecimals().setColor(ExcelColors.Green);
            }

            i += 1;
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Totals").setBold().joinColumns("B").setAlignCenter();

            i += 1;
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Line total amount");
            new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(descriptor.LineTotalAmount, "0.00");
            var lineAnalysisTotal = new ExcelCell(headWorksheet, HeadColumns.ANALYSIS, i);
            if (cellForLineTotal.Length > 0)
            {
                lineAnalysisTotal.setFormula("=" + cellForLineTotal).formatWithDecimals().setColor(ExcelColors.Green);
            }

            i += 1;
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Charge total amount");
            new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(descriptor.ChargeTotalAmount, "0.00");

            i += 1;
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Allowance total amount");
            new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(descriptor.AllowanceTotalAmount, "0.00");
            var allowanceAnalysisTotal = new ExcelCell(headWorksheet, HeadColumns.ANALYSIS, i);
            if (cellForAllowanceAnalysis.Length > 0)
            {
                allowanceAnalysisTotal.setFormula("=" + cellForAllowanceAnalysis).formatWithDecimals().setColor(ExcelColors.Green);
            }
            string cellForAllowanceTotal = allowanceAnalysisTotal.getCellAddress();

            i += 1;
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Tax basis amount");
            new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(descriptor.TaxBasisAmount, "0.00");
            var taxBasisAnalysisTotal = new ExcelCell(headWorksheet, HeadColumns.ANALYSIS, i);
            if (cellForLineTotal.Length > 0)
            {
                taxBasisAnalysisTotal.setFormula($"={lineAnalysisTotal.getCellAddress()}+{cellForAllowanceTotal}").formatWithDecimals().setColor(ExcelColors.Green);
            }

            i += 1;
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Tax total amount");
            new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(descriptor.TaxTotalAmount, "0.00");
            var taxAnalysisTotal = new ExcelCell(headWorksheet, HeadColumns.ANALYSIS, i);
            if (cellForTaxAnalysis.Length > 0)
            {
                taxAnalysisTotal.setFormula("=" + cellForTaxAnalysis).formatWithDecimals().setColor(ExcelColors.Green);
            }
            string cellForTaxTotalAmount = taxAnalysisTotal.getCellAddress();

            i += 1;
            new ExcelCell(headWorksheet, HeadColumns.DESCRIPTION, i).setText("Grand total amount");
            new ExcelCell(headWorksheet, HeadColumns.VALUE, i).setValue(descriptor.GrandTotalAmount, "0.00");
            if (cellForLineTotal.Length > 0 && cellForTaxAnalysis.Length > 0)
            {
                new ExcelCell(headWorksheet, HeadColumns.ANALYSIS, i)
                    .setFormula($"={taxBasisAnalysisTotal.getCellAddress()}+{cellForTaxTotalAmount}").formatWithDecimals().setColor(ExcelColors.Green);
            }

            headWorksheet.Cells[headWorksheet.Dimension.Address].AutoFitColumns();

        } // !WriteWorkbook()
    }
}
