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
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ZUGFeRD.Test
{
    [TestClass]
    public class ZUGFeRD252Tests : TestBase
    {
        private static readonly string PackagePath = Path.Combine("..", "..", "..", "..", "documentation", "zugferd252de");
        private const string Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";

        public static IEnumerable<object[]> Samples()
        {
            return Directory.GetFiles(Path.Combine(PackagePath, "Beispiele"), "*.xml", SearchOption.AllDirectories)
                .OrderBy(path => path, StringComparer.Ordinal).Select(path => new object[] { path });
        }

        [TestMethod]
        public void SamplePackageContainsAllProfiles()
        {
            string[] paths = Samples().Select(row => (string)row[0]).ToArray();
            Assert.HasCount(61, paths);
            foreach (var (folder, count) in new[] { ("0. MINIMUM", 2), ("1. BASIC WL", 2), ("2. BASIC", 3), ("3. EN16931", 25), ("4. EXTENDED", 25), ("5. XRECHNUNG", 4) })
            {
                Assert.AreEqual(count, paths.Count(path => Path.GetRelativePath(Path.Combine(PackagePath, "Beispiele"), path).StartsWith(folder + Path.DirectorySeparatorChar)), folder);
            }
        }

        [TestMethod]
        [DynamicData(nameof(Samples))]
        public void ReadBundledSample(string path)
        {
            InvoiceDescriptor invoice = InvoiceDescriptor.Load(path);
            XmlDocument source = new XmlDocument();
            source.Load(path);
            XmlNamespaceManager namespaces = new XmlNamespaceManager(source.NameTable);
            namespaces.AddNamespace("ram", Ram);
            namespaces.AddNamespace("rsm", "urn:un:unece:uncefact:data:standard:CrossIndustryInvoice:100");
            Assert.AreEqual(source.SelectSingleNode("/rsm:CrossIndustryInvoice/rsm:ExchangedDocument/ram:ID", namespaces)!.InnerText, invoice.InvoiceNo);
            Assert.HasCount(source.SelectNodes("//ram:IncludedSupplyChainTradeLineItem", namespaces)!.Count, invoice.TradeLineItems);
            string guideline = source.SelectSingleNode("//ram:GuidelineSpecifiedDocumentContextParameter/ram:ID", namespaces)!.InnerText;
            Profile expected = guideline.Contains("xrechnung") ? Profile.XRechnung : guideline.EndsWith(":extended") ? Profile.Extended : guideline.EndsWith(":basicwl") ? Profile.BasicWL : guideline.EndsWith(":minimum") ? Profile.Minimum : guideline.EndsWith(":basic") ? Profile.Basic : Profile.Comfort;
            Assert.AreEqual(expected, invoice.Profile);
            XmlNodeList lines = source.SelectNodes("//ram:IncludedSupplyChainTradeLineItem", namespaces)!;
            for (int i = 0; i < lines.Count; i++)
            {
                Assert.AreEqual(lines[i]!.SelectSingleNode("ram:AssociatedDocumentLineDocument/ram:LineID", namespaces)!.InnerText, invoice.TradeLineItems[i].AssociatedDocument.LineID);
                string? parent = lines[i]!.SelectSingleNode("ram:AssociatedDocumentLineDocument/ram:ParentLineID", namespaces)?.InnerText;
                Assert.AreEqual(parent, invoice.TradeLineItems[i].AssociatedDocument.ParentLineID);
            }
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("<ram:SpecifiedTradeSettlementLineMonetarySummation />")]
        public void ReadMissingOptionalExtendedValues(string summation)
        {
            string line = "<ram:IncludedSupplyChainTradeLineItem><ram:AssociatedDocumentLineDocument><ram:LineID>1</ram:LineID></ram:AssociatedDocumentLineDocument>" +
                "<ram:SpecifiedTradeProduct><ram:Name>Parent</ram:Name><ram:ApplicableProductCharacteristic /><ram:ApplicableProductCharacteristic><ram:Value>value</ram:Value></ram:ApplicableProductCharacteristic></ram:SpecifiedTradeProduct>" +
                "<ram:SpecifiedLineTradeSettlement><ram:ApplicableTradeTax />" + summation + "</ram:SpecifiedLineTradeSettlement></ram:IncludedSupplyChainTradeLineItem>";
            InvoiceDescriptor invoice = _LoadFromString(_MinimalCii("<ram:ID>optional</ram:ID>", line).Replace("urn:cen.eu:en16931:2017</ram:ID>", "urn:cen.eu:en16931:2017#conformant#urn:factur-x.eu:1p0:extended</ram:ID>"));
            TradeLineItem item = invoice.TradeLineItems.Single();
            Assert.IsNull(item.LineTotalAmount);
            Assert.IsNull(item.TaxType);
            Assert.IsNull(item.TaxCategoryCode);
            Assert.HasCount(2, item.ApplicableProductCharacteristics);
            Assert.AreEqual("", item.ApplicableProductCharacteristics[0].Description);
            Assert.AreEqual("", item.ApplicableProductCharacteristics[0].Value);
            Assert.AreEqual("value", item.ApplicableProductCharacteristics[1].Value);
        }
        [TestMethod]
        [DataRow(Profile.Minimum, "0", "MINIMUM")]
        [DataRow(Profile.BasicWL, "1", "BASICWL")]
        [DataRow(Profile.Basic, "2", "BASIC")]
        [DataRow(Profile.Comfort, "3", "EN16931")]
        [DataRow(Profile.XRechnung, "3", "EN16931")]
        [DataRow(Profile.Extended, "4", "EXTENDED")]
        public void WriteOrdinaryInvoiceAgainst252Schema(Profile profile, string number, string schema)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            using MemoryStream stream = new MemoryStream();
            invoice.Save(stream, ZUGFeRDVersion.Version252, profile);
            stream.Position = 0;
            XmlDocument document = new XmlDocument();
            document.Load(stream);
            Assert.IsEmpty(_ValidateAgainstSchema(document, Path.Combine(PackagePath, "Schema", number + "_Factur-X_1.09.2_" + schema, "Factur-X_1.09.2_" + schema + ".xsd")));
            Assert.HasCount(0, document.GetElementsByTagName("SpecifiedFinancialAdjustment", Ram));
            Assert.HasCount(0, document.GetElementsByTagName("ManufacturerTradeParty", Ram));
            Assert.HasCount(0, document.GetElementsByTagName("PayerSpecifiedDebtorFinancialInstitution", Ram));
        }

        [TestMethod]
        [DataRow(false, false)]
        [DataRow(true, false)]
        [DataRow(false, true)]
        [DataRow(true, true)]
        public void HistoricTargetOmits252Fields(bool defaultVersion, bool fileTarget)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.FinancialAdjustments.Add(new FinancialAdjustment { Reason = "Adjustment", ActualAmount = 1m });
            invoice.TradeLineItems[0].Manufacturer = new ManufacturerParty { Name = "Manufacturer" };
            invoice.AddDebitorFinancialAccount("DE02120300000000202051", "BYLADEM1001");
            invoice.DebitorBankAccounts.Last().Name = "Account holder";
            using MemoryStream stream = new MemoryStream();
            if (fileTarget)
            {
                string path = Path.GetTempFileName();
                try
                {
                    if (defaultVersion) { invoice.Save(path, profile: Profile.Extended); }
                    else { invoice.Save(path, ZUGFeRDVersion.Version23, Profile.Extended); }
                    stream.Write(File.ReadAllBytes(path));
                    stream.Position = 0;
                }
                finally { File.Delete(path); }
            }
            else if (defaultVersion) { invoice.Save(stream, profile: Profile.Extended); }
            else { invoice.Save(stream, ZUGFeRDVersion.Version23, Profile.Extended); }
            XmlDocument document = new XmlDocument();
            document.Load(stream);
            foreach (string element in new[] { "SpecifiedFinancialAdjustment", "ManufacturerTradeParty", "PayerSpecifiedDebtorFinancialInstitution" })
            {
                Assert.HasCount(0, document.GetElementsByTagName(element, Ram));
            }
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            Assert.IsNull(document.SelectSingleNode("//ram:PayerPartyDebtorFinancialAccount/ram:AccountName", ns));
            List<string> errors = _ValidateAgainstSchema(document, Path.Combine("..", "..", "..", "..", "documentation", "zugferd23de", "Schema", "4. Factur-X_1.07.2_EXTENDED", "Factur-X_1.07.2_EXTENDED.xsd"));
            Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));
        }

        [TestMethod]
        [DataRow(Profile.Comfort, ZUGFeRDFormats.UBL)]
        [DataRow(Profile.XRechnung1, ZUGFeRDFormats.CII)]
        public void Unsupported252TargetPreservesDestination(Profile profile, ZUGFeRDFormats format)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            using MemoryStream stream = new MemoryStream(new byte[] { 1, 2, 3 });
            Assert.ThrowsExactly<UnsupportedException>(() => invoice.Save(stream, ZUGFeRDVersion.Version252, profile, format));
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, stream.ToArray());
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "original");
                Assert.ThrowsExactly<UnsupportedException>(() => invoice.Save(path, ZUGFeRDVersion.Version252, profile, format));
                Assert.AreEqual("original", File.ReadAllText(path));
            }
            finally { File.Delete(path); }
        }

        [TestMethod]
        public void HistoricTargetStillSupportsXRechnung1()
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            using MemoryStream stream = new MemoryStream();
            invoice.Save(stream, ZUGFeRDVersion.Version23, Profile.XRechnung1);
            XmlDocument document = new XmlDocument();
            document.Load(stream);
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            Assert.AreEqual("urn:cen.eu:en16931:2017#compliant#urn:xoev-de:kosit:standard:xrechnung_1.2",
                document.SelectSingleNode("//ram:GuidelineSpecifiedDocumentContextParameter/ram:ID", ns)!.InnerText);
        }

        [TestMethod]
        [DataRow(Profile.Minimum, false)]
        [DataRow(Profile.BasicWL, false)]
        [DataRow(Profile.Basic, false)]
        [DataRow(Profile.Comfort, false)]
        [DataRow(Profile.XRechnung, false)]
        [DataRow(Profile.Extended, false)]
        [DataRow(Profile.Extended, true)]
        public void WriteNewExtendedFieldsAndRoundTrip(Profile profile, bool manufacturerAddress)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.FinancialAdjustments.Add(new FinancialAdjustment { Reason = "Third-party claim", ActualAmount = 12.34m });
            invoice.FinancialAdjustments.Add(new FinancialAdjustment { Reason = "Correction", ActualAmount = -2m });
            invoice.FinancialAdjustments.Add(new FinancialAdjustment { Reason = "Zero", ActualAmount = 0m });
            invoice.TradeLineItems[0].Manufacturer = new ManufacturerParty { Name = "Manufacturer", ID = new GlobalID { ID = "M1" }, SpecifiedLegalOrganization = new LegalOrganization { TradingBusinessName = "Maker" } };
            if (manufacturerAddress)
            {
                invoice.TradeLineItems[0].Manufacturer.Country = CountryCodes.DE;
                invoice.TradeLineItems[0].Manufacturer.Street = "Factory road";
            }
            invoice.AddDebitorFinancialAccount("DE02120300000000202051", "BYLADEM1001", id: "not-permitted");
            invoice.DebitorBankAccounts.Last().Name = "Account holder";
            decimal? total = invoice.GrandTotalAmount;
            using MemoryStream stream = new MemoryStream();
            invoice.Save(stream, ZUGFeRDVersion.Version252, profile);
            stream.Position = 0;
            XmlDocument document = new XmlDocument();
            document.Load(stream);
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            bool extended = profile == Profile.Extended;
            Assert.HasCount(extended ? 3 : 0, document.SelectNodes("//ram:SpecifiedFinancialAdjustment", ns)!);
            Assert.HasCount(extended ? 1 : 0, document.SelectNodes("//ram:ManufacturerTradeParty", ns)!);
            Assert.HasCount(extended ? 1 : 0, document.SelectNodes("//ram:PayerSpecifiedDebtorFinancialInstitution/ram:BICID", ns)!);
            Assert.HasCount(extended ? 1 : 0, document.SelectNodes("//ram:PayerPartyDebtorFinancialAccount/ram:AccountName", ns)!);
            Assert.IsNull(document.SelectSingleNode("//ram:PayerPartyDebtorFinancialAccount/ram:ProprietaryID", ns));
            if (extended)
            {
                List<string> errors = _ValidateAgainstSchema(document, Path.Combine(PackagePath, "Schema", "4_Factur-X_1.09.2_EXTENDED", "Factur-X_1.09.2_EXTENDED.xsd"));
                Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));
                Assert.AreEqual("SpecifiedTradeSettlementHeaderMonetarySummation", document.SelectSingleNode("//ram:SpecifiedFinancialAdjustment[1]", ns)!.PreviousSibling!.LocalName);
                Assert.AreEqual("12.34", document.SelectSingleNode("//ram:SpecifiedFinancialAdjustment[1]/ram:ActualAmount", ns)!.InnerText);
                Assert.AreEqual("Third-party claim", document.SelectSingleNode("//ram:SpecifiedFinancialAdjustment[1]/ram:Reason", ns)!.InnerText);
                Assert.AreEqual("BYLADEM1001", document.SelectSingleNode("//ram:PayerSpecifiedDebtorFinancialInstitution/ram:BICID", ns)!.InnerText);
                Assert.AreEqual("Account holder", document.SelectSingleNode("//ram:PayerPartyDebtorFinancialAccount/ram:AccountName", ns)!.InnerText);
            }
            stream.Position = 0;
            InvoiceDescriptor loaded = InvoiceDescriptor.Load(stream);
            Assert.AreEqual(total, invoice.GrandTotalAmount);
            Assert.AreEqual(total, loaded.GrandTotalAmount);
            Assert.HasCount(extended ? 3 : 0, loaded.FinancialAdjustments);
            if (extended)
            {
                CollectionAssert.AreEqual(new[] { 12.34m, -2m, 0m }, loaded.FinancialAdjustments.Select(adjustment => adjustment.ActualAmount).ToArray());
                Assert.AreEqual("Third-party claim", loaded.FinancialAdjustments[0].Reason);
                Assert.AreEqual("Manufacturer", loaded.TradeLineItems[0].Manufacturer.Name);
                Assert.AreEqual("M1", loaded.TradeLineItems[0].Manufacturer.ID.ID);
                Assert.AreEqual("Maker", loaded.TradeLineItems[0].Manufacturer.SpecifiedLegalOrganization.TradingBusinessName);
                Assert.AreEqual(manufacturerAddress ? "Factory road" : "", loaded.TradeLineItems[0].Manufacturer.Street);
                Assert.IsNull(loaded.TradeLineItems[1].Manufacturer);
                Assert.AreEqual("BYLADEM1001", loaded.DebitorBankAccounts.Last().BIC);
                Assert.AreEqual("Account holder", loaded.DebitorBankAccounts.Last().Name);
            }
        }
    }
}
