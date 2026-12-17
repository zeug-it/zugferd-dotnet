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
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ZUGFeRD.Test
{
    /// <summary>
    /// Readers return null for absent or malformed values instead of inventing them
    /// (https://github.com/zeug-it/zugferd-dotnet/issues/33, https://github.com/zeug-it/zugferd-dotnet/issues/34).
    /// </summary>
    [TestClass]
    public class ReaderValueTests : TestBase
    {
        private const string Allowance = "<ram:SpecifiedTradeAllowanceCharge><ram:ChargeIndicator><udt:Indicator>false</udt:Indicator></ram:ChargeIndicator>" +
            "<ram:ActualAmount>5.00</ram:ActualAmount><ram:Reason>Discount</ram:Reason></ram:SpecifiedTradeAllowanceCharge>";


        private static InvoiceDescriptor _LoadCii(string settlement = "", string agreement = "", string line = "", string exchangedDocument = "<ram:ID>INV-1</ram:ID><ram:TypeCode>380</ram:TypeCode>")
        {
            string lineItem = line.Length == 0 ? "" :
                "<ram:IncludedSupplyChainTradeLineItem><ram:AssociatedDocumentLineDocument><ram:LineID>1</ram:LineID></ram:AssociatedDocumentLineDocument>" +
                "<ram:SpecifiedTradeProduct><ram:Name>A</ram:Name></ram:SpecifiedTradeProduct>" + line + "</ram:IncludedSupplyChainTradeLineItem>";
            return _LoadFromString(_MinimalCii(exchangedDocument,
                lineItem +
                "<ram:ApplicableHeaderTradeAgreement>" + agreement + "</ram:ApplicableHeaderTradeAgreement>" +
                "<ram:ApplicableHeaderTradeSettlement><ram:InvoiceCurrencyCode>EUR</ram:InvoiceCurrencyCode>" + settlement + "</ram:ApplicableHeaderTradeSettlement>"));
        }


        private string _ReadDemo(string relativePath)
        {
            return File.ReadAllText(_makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\" + relativePath));
        }


        [TestMethod]
        public void HeaderAllowanceWithoutReasonCodeRoundTripsWithoutReasonCode()
        {
            InvoiceDescriptor desc = _LoadCii(Allowance);

            Assert.IsNull(desc.GetTradeAllowances().Single().ReasonCode);
            desc.GrandTotalAmount = 0m; // BT-112 is mandatory for writing
            using MemoryStream ms = new MemoryStream();
            desc.Save(ms, ZUGFeRDVersion.Version23, Profile.Extended);
            Assert.DoesNotContain("ReasonCode", Encoding.UTF8.GetString(ms.ToArray()));
        }


        [TestMethod]
        public void TaxCurrencyAedIsNotDropped()
        {
            Assert.AreEqual(CurrencyCodes.AED, _LoadCii("<ram:TaxCurrencyCode>AED</ram:TaxCurrencyCode>").TaxCurrency);
        }


        [TestMethod]
        public void AllowanceChargeWithoutChargeIndicatorIsNeitherAllowanceNorCharge()
        {
            string noIndicator = "<ram:SpecifiedTradeAllowanceCharge><ram:ActualAmount>5.00</ram:ActualAmount></ram:SpecifiedTradeAllowanceCharge>";
            InvoiceDescriptor desc = _LoadCii(noIndicator,
                line: "<ram:SpecifiedLineTradeSettlement>" + noIndicator + "</ram:SpecifiedLineTradeSettlement>");

            Assert.IsEmpty(desc.GetTradeCharges());
            Assert.IsEmpty(desc.GetTradeAllowances());
            Assert.IsEmpty(desc.TradeLineItems.Single().GetSpecifiedTradeCharges());
            Assert.IsEmpty(desc.TradeLineItems.Single().GetSpecifiedTradeAllowances());
        }


        [TestMethod]
        public void LineAllowanceWithoutBasisAmountUsesInvoiceCurrency()
        {
            InvoiceDescriptor desc = _LoadCii(line: "<ram:SpecifiedLineTradeSettlement>" + Allowance + "</ram:SpecifiedLineTradeSettlement>");

            TradeAllowance allowance = desc.TradeLineItems.Single().GetSpecifiedTradeAllowances().Single();
            Assert.AreEqual(CurrencyCodes.EUR, allowance.Currency);
            Assert.IsNull(allowance.BasisAmount);
            Assert.IsNull(allowance.ReasonCode);
        }


        [TestMethod]
        public void TaxRegistrationWithoutSchemeIsUnknown()
        {
            InvoiceDescriptor desc = _LoadCii(agreement: "<ram:SellerTradeParty><ram:Name>S</ram:Name><ram:SpecifiedTaxRegistration><ram:ID>DE123</ram:ID></ram:SpecifiedTaxRegistration></ram:SellerTradeParty>");

            Assert.AreEqual(TaxRegistrationSchemeID.Unknown, desc.SellerTaxRegistration.Single().SchemeID);
        }


        [TestMethod]
        public void ReferencedDocumentWithoutTypeCodeHasNoTypeCode()
        {
            InvoiceDescriptor desc = _LoadCii(agreement: "<ram:AdditionalReferencedDocument><ram:IssuerAssignedID>D-1</ram:IssuerAssignedID></ram:AdditionalReferencedDocument>");

            Assert.IsNull(desc.AdditionalReferencedDocuments.Single().TypeCode);
        }


        [TestMethod]
        public void AccountingAccountWithoutTypeCodeHasNoTypeCode()
        {
            InvoiceDescriptor desc = _LoadCii("<ram:ReceivableSpecifiedTradeAccountingAccount><ram:ID>4711</ram:ID></ram:ReceivableSpecifiedTradeAccountingAccount>");

            Assert.IsNull(desc.GetReceivableSpecifiedTradeAccountingAccounts().Single().TradeAccountTypeCode);
        }


        [TestMethod]
        public void UblTaxSubtotalAndAllowanceWithoutCodesStayEmpty()
        {
            InvoiceDescriptor desc = _LoadFromString("<ubl:Invoice xmlns:ubl=\"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2\" " +
                "xmlns:cac=\"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2\" " +
                "xmlns:cbc=\"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2\">" +
                "<cbc:ID>INV-1</cbc:ID><cbc:IssueDate>2024-01-01</cbc:IssueDate><cbc:InvoiceTypeCode>380</cbc:InvoiceTypeCode><cbc:DocumentCurrencyCode>EUR</cbc:DocumentCurrencyCode>" +
                "<cac:AllowanceCharge><cbc:ChargeIndicator>false</cbc:ChargeIndicator><cbc:Amount currencyID=\"EUR\">5.00</cbc:Amount></cac:AllowanceCharge>" +
                "<cac:TaxTotal><cbc:TaxAmount currencyID=\"EUR\">19.00</cbc:TaxAmount><cac:TaxSubtotal><cbc:TaxableAmount currencyID=\"EUR\">100.00</cbc:TaxableAmount>" +
                "<cbc:TaxAmount currencyID=\"EUR\">19.00</cbc:TaxAmount><cac:TaxCategory><cbc:Percent>19</cbc:Percent></cac:TaxCategory></cac:TaxSubtotal></cac:TaxTotal>" +
                "</ubl:Invoice>");

            Tax tax = desc.GetApplicableTradeTaxes().Single();
            Assert.IsNull(tax.CategoryCode);
            Assert.IsNull(tax.TypeCode);
            TradeAllowance allowance = desc.GetTradeAllowances().Single();
            Assert.IsNull(allowance.BasisAmount);
            Assert.IsNull(allowance.ReasonCode);
        }


        [TestMethod]
        public void ZUGFeRD1MissingTotalsAndSubjectCodeAreNull()
        {
            string xml = _ReadDemo(@"ZUGFeRD-invoice-1.0.xml");
            xml = Regex.Replace(xml, "<ram:SubjectCode>[^<]*</ram:SubjectCode>", "", RegexOptions.None, TimeSpan.FromSeconds(1));
            int start = xml.IndexOf("<ram:SpecifiedTradeSettlementMonetarySummation>", StringComparison.Ordinal);
            int end = xml.IndexOf("</ram:SpecifiedTradeSettlementMonetarySummation>", start, StringComparison.Ordinal) + "</ram:SpecifiedTradeSettlementMonetarySummation>".Length;
            InvoiceDescriptor desc = _LoadFromString(xml.Remove(start, end - start));

            Assert.IsNull(desc.TaxTotalAmount);
            Assert.IsNull(desc.GrandTotalAmount);
            Assert.IsNull(desc.DuePayableAmount);
            Assert.IsTrue(desc.Notes.All(n => n.SubjectCode == null));
        }


        [TestMethod]
        public void ZUGFeRD20AllowanceWithoutReasonCodeHasNoReasonCode()
        {
            InvoiceDescriptor desc = _LoadFromString(_ReadDemo(@"zugferd20\zugferd_2p0_EXTENDED_Warenrechnung.xml"));

            Assert.IsNotEmpty(desc.GetTradeAllowances());
            Assert.IsTrue(desc.GetTradeAllowances().All(a => a.ReasonCode == null));
        }


        [TestMethod]
        [DataRow("1,5", null)]
        [DataRow("(12)", null)]
        [DataRow("1e3", null)]
        [DataRow("$5", null)]
        [DataRow("12.50", "12.50")]
        [DataRow("-3", "-3")]
        [DataRow(" 7.1 ", "7.1")]
        public void AmountsAcceptOnlyXsdDecimals(string raw, string? expected)
        {
            InvoiceDescriptor desc = _LoadCii("<ram:SpecifiedTradeSettlementHeaderMonetarySummation><ram:LineTotalAmount>" + raw +
                "</ram:LineTotalAmount></ram:SpecifiedTradeSettlementHeaderMonetarySummation>");

            Assert.AreEqual(expected == null ? null : decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), desc.LineTotalAmount);
        }


        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void ChargeReasonCodeWithTaxTypeListIdIsReadAsTaxType(bool version20)
        {
            // listID 5153 marks a tax type code (AAA = petroleum tax), not UNTDID 7161 (AAA = telecommunication)
            const string charge = "<ram:SpecifiedTradeAllowanceCharge><ram:ChargeIndicator><udt:Indicator>true</udt:Indicator></ram:ChargeIndicator>" +
                "<ram:ActualAmount>5.00</ram:ActualAmount><ram:ReasonCode listID=\"5153\">AAA</ram:ReasonCode></ram:SpecifiedTradeAllowanceCharge>";
            string grossPriceCharge = charge.Replace("SpecifiedTradeAllowanceCharge", "AppliedTradeAllowanceCharge");
            string line = "<ram:SpecifiedLineTradeAgreement><ram:GrossPriceProductTradePrice><ram:ChargeAmount>10</ram:ChargeAmount>" + grossPriceCharge +
                "</ram:GrossPriceProductTradePrice></ram:SpecifiedLineTradeAgreement><ram:SpecifiedLineTradeSettlement>" + charge + "</ram:SpecifiedLineTradeSettlement>";
            string exchangedDocument = "<ram:ID>INV-1</ram:ID><ram:TypeCode>380</ram:TypeCode>";
            string xml = _MinimalCii(exchangedDocument,
                "<ram:IncludedSupplyChainTradeLineItem><ram:AssociatedDocumentLineDocument><ram:LineID>1</ram:LineID></ram:AssociatedDocumentLineDocument>" +
                "<ram:SpecifiedTradeProduct><ram:Name>A</ram:Name></ram:SpecifiedTradeProduct>" + line + "</ram:IncludedSupplyChainTradeLineItem>" +
                "<ram:ApplicableHeaderTradeAgreement/><ram:ApplicableHeaderTradeSettlement><ram:InvoiceCurrencyCode>EUR</ram:InvoiceCurrencyCode>" + charge + "</ram:ApplicableHeaderTradeSettlement>");
            if (version20) xml = xml.Replace("urn:cen.eu:en16931:2017", "urn:cen.eu:en16931:2017#conformant#urn:zugferd.de:2p0:extended", StringComparison.Ordinal);
            InvoiceDescriptor desc = _LoadFromString(xml);
            TradeLineItem item = desc.TradeLineItems.Single();

            foreach (TradeCharge read in new[] { desc.GetTradeCharges().Single(), item.GetSpecifiedTradeCharges().Single(), item.GetTradeCharges().Single() })
            {
                Assert.IsNull(read.ReasonCode);
                Assert.AreEqual(TaxTypes.AAA, read.ReasonTaxTypeCode);
            }

            // without listID (or another one) the code stays a UNTDID 7161 reason code
            TradeCharge plain = _LoadFromString(xml.Replace(" listID=\"5153\"", "", StringComparison.Ordinal)).GetTradeCharges().Single();
            Assert.AreEqual(ChargeReasonCodes.Telecommunication, plain.ReasonCode);
            Assert.IsNull(plain.ReasonTaxTypeCode);
        }


        [TestMethod]
        public void CodesResolveOnlyMappedValues()
        {
            Assert.IsNull(_LoadCii("<ram:TaxCurrencyCode>5</ram:TaxCurrencyCode>").TaxCurrency);
            Assert.AreEqual(InvoiceType.Invoice, _LoadCii(exchangedDocument: "<ram:ID>INV-1</ram:ID><ram:TypeCode> 380 </ram:TypeCode>").Type);
            foreach (string unknownType in new[] { "2", "999" })
            {
                InvoiceType? type = _LoadCii(exchangedDocument: "<ram:ID>INV-1</ram:ID><ram:TypeCode>" + unknownType + "</ram:TypeCode>").Type;
                Assert.IsNull(type, unknownType);
            }

            InvoiceDescriptor desc = _LoadCii("<ram:SpecifiedTradeAllowanceCharge><ram:ChargeIndicator><udt:Indicator>true</udt:Indicator></ram:ChargeIndicator>" +
                "<ram:ActualAmount>5.00</ram:ActualAmount><ram:ReasonCode> FC </ram:ReasonCode></ram:SpecifiedTradeAllowanceCharge>");
            Assert.AreEqual(ChargeReasonCodes.FreightService, desc.GetTradeCharges().Single().ReasonCode);
        }


        [TestMethod]
        [DataRow("ZUGFeRD-invoice-1.0.xml")]
        [DataRow(@"zugferd20\zugferd_2p0_EXTENDED_Warenrechnung.xml")]
        [DataRow(@"zugferd22\zugferd_2p2_EXTENDED_Fremdwaehrung-factur-x.xml")]
        [DataRow(@"xRechnung\01.01a-INVOICE_ubl.xml")]
        public void MissingAndUnknownMandatoryCodesStayNull(string fixture)
        {
            string xml = _ReadDemo(fixture);
            foreach (string? value in new[] { null, "", "999", "2", "garbage", "AED,AFN", "Invoice,Invoice" })
            {
                string changed = Regex.Replace(xml, @"(<(?:\w+:)?(?:InvoiceTypeCode|CreditNoteTypeCode|TypeCode)>)[^<]*(</(?:\w+:)?(?:InvoiceTypeCode|CreditNoteTypeCode|TypeCode)>)", value == null ? "" : "${1}" + value + "${2}", RegexOptions.None, TimeSpan.FromSeconds(1));
                changed = Regex.Replace(changed, @"(<(?:\w+:)?(?:InvoiceCurrencyCode|DocumentCurrencyCode)>)[^<]*(</(?:\w+:)?(?:InvoiceCurrencyCode|DocumentCurrencyCode)>)", value == null ? "" : "${1}" + value + "${2}", RegexOptions.None, TimeSpan.FromSeconds(1));
                InvoiceDescriptor desc = _LoadFromString(changed);
                Assert.IsNull(desc.Type, fixture + " type " + value);
                Assert.IsNull(desc.Currency, fixture + " currency " + value);
            }
        }


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version1, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version20, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version23, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version23, ZUGFeRDFormats.UBL)]
        public void MissingMandatoryCodesFailValidationAndLeaveSaveDestinationsUnchanged(ZUGFeRDVersion version, ZUGFeRDFormats format)
        {
            foreach (string field in new[] { "BT-3", "BT-5" })
            foreach (bool undefined in new[] { false, true })
            {
                InvoiceDescriptor desc = InvoiceDescriptor.CreateInvoice("INV-1", new DateTime(2026, 1, 1), CurrencyCodes.EUR);
                desc.GrandTotalAmount = 0m;
                if (field == "BT-3") desc.Type = undefined ? (InvoiceType)999 : null;
                else desc.Currency = undefined ? (CurrencyCodes)999 : null;
                ValidationResult result = InvoiceValidator.Validate(desc, version);
                Assert.IsFalse(result.IsValid);
                Assert.IsTrue(result.Messages.Any(m => m.Contains(field, StringComparison.Ordinal)));
                object writer = typeof(InvoiceDescriptor).GetMethod("_SelectInvoiceDescriptorWriter", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object[] { version })!;
                Assert.AreEqual(false, writer.GetType().GetMethod("Validate", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(writer, new object[] { desc, false }));
                using MemoryStream stream = new MemoryStream();
                stream.WriteByte(42);
                Assert.ThrowsExactly<MissingDataException>(() => desc.Save(stream, version, Profile.Comfort, format));
                CollectionAssert.AreEqual(new byte[] { 42 }, stream.ToArray());
                Assert.AreEqual(1L, stream.Position);
                string path = Path.GetTempFileName();
                try
                {
                    File.WriteAllText(path, "original");
                    Assert.ThrowsExactly<MissingDataException>(() => desc.Save(path, version, Profile.Comfort, format));
                    Assert.AreEqual("original", File.ReadAllText(path));
                }
                finally { File.Delete(path); }
            }
        }


        [TestMethod]
        [DataRow("EUR", "CHF", false)]
        [DataRow("ZZZ", "CHF", false)]
        [DataRow("", "AED", false)]
        [DataRow("EUR", "CHF", true)]
        [DataRow("ZZZ", "CHF", true)]
        [DataRow("", "AED", true)]
        public void CiiAccountingTaxAmountIsNeverUsedAsInvoiceTaxAmount(string documentCurrency, string accountingCurrency, bool version20)
        {
            string xml = _MinimalCii("<ram:ID>INV-1</ram:ID><ram:TypeCode>380</ram:TypeCode>",
                "<ram:ApplicableHeaderTradeSettlement><ram:InvoiceCurrencyCode>" + documentCurrency + "</ram:InvoiceCurrencyCode>" +
                "<ram:TaxCurrencyCode>" + accountingCurrency + "</ram:TaxCurrencyCode><ram:SpecifiedTradeSettlementHeaderMonetarySummation>" +
                "<ram:TaxTotalAmount currencyID=\"" + accountingCurrency + "\">62.50</ram:TaxTotalAmount>" +
                "</ram:SpecifiedTradeSettlementHeaderMonetarySummation></ram:ApplicableHeaderTradeSettlement>");
            if (version20) xml = xml.Replace("urn:cen.eu:en16931:2017", "urn:FacturX.de:2p0:basicwl", StringComparison.Ordinal);
            InvoiceDescriptor desc = _LoadFromString(xml);
            Assert.IsNull(desc.TaxTotalAmount);
            Assert.AreEqual(62.50m, desc.TaxTotalAmountInAccountingCurrency);
        }


        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void CiiTaxAmountsWithWhitespaceCurrencyIdsKeepTheirAttribution(bool version20)
        {
            string xml = _MinimalCii("<ram:ID>INV-1</ram:ID><ram:TypeCode>380</ram:TypeCode>",
                "<ram:ApplicableHeaderTradeSettlement><ram:InvoiceCurrencyCode>EUR</ram:InvoiceCurrencyCode>" +
                "<ram:TaxCurrencyCode>CHF</ram:TaxCurrencyCode><ram:SpecifiedTradeSettlementHeaderMonetarySummation>" +
                "<ram:TaxTotalAmount currencyID=\" CHF \">62.50</ram:TaxTotalAmount><ram:TaxTotalAmount currencyID=\" EUR \">19.00</ram:TaxTotalAmount>" +
                "</ram:SpecifiedTradeSettlementHeaderMonetarySummation></ram:ApplicableHeaderTradeSettlement>");
            if (version20) xml = xml.Replace("urn:cen.eu:en16931:2017", "urn:FacturX.de:2p0:basicwl", StringComparison.Ordinal);
            InvoiceDescriptor desc = _LoadFromString(xml);
            Assert.AreEqual(19m, desc.TaxTotalAmount);
            Assert.AreEqual(62.50m, desc.TaxTotalAmountInAccountingCurrency);
        }


        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version1, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version20, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version23, ZUGFeRDFormats.CII)]
        [DataRow(ZUGFeRDVersion.Version23, ZUGFeRDFormats.UBL)]
        public void UnknownInvoiceCurrencyPropagatesToInheritedAllowanceCurrencies(ZUGFeRDVersion version, ZUGFeRDFormats format)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AddTradeAllowance(100m, CurrencyCodes.EUR, 5m, "Discount", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
            desc.TradeLineItems.First().AddTradeAllowance(CurrencyCodes.EUR, 100m, 5m, "Discount");
            desc.TradeLineItems.First().AddSpecifiedTradeAllowance(CurrencyCodes.EUR, 100m, 5m, "Discount");
            using MemoryStream stream = new MemoryStream();
            desc.Save(stream, version, format == ZUGFeRDFormats.UBL ? Profile.XRechnung : Profile.Extended, format);
            string xml = Encoding.UTF8.GetString(stream.ToArray());
            xml = Regex.Replace(xml, @"(<(?:\w+:)?(?:InvoiceCurrencyCode|DocumentCurrencyCode)>)[^<]*(</(?:\w+:)?(?:InvoiceCurrencyCode|DocumentCurrencyCode)>)", "${1}ZZZ${2}", RegexOptions.None, TimeSpan.FromSeconds(1));
            xml = Regex.Replace(xml, " currencyID=\"[^\"]*\"", "", RegexOptions.None, TimeSpan.FromSeconds(1));
            InvoiceDescriptor loaded = _LoadFromString(xml);
            Assert.IsNull(loaded.Currency);
            Assert.IsNotEmpty(loaded.GetTradeAllowances());
            Assert.IsTrue(loaded.GetTradeAllowances().All(a => a.Currency == null));
            List<TradeAllowance> lineAllowances = loaded.TradeLineItems.SelectMany(l => l.GetTradeAllowances().Concat(l.GetSpecifiedTradeAllowances())).ToList();
            Assert.IsNotEmpty(lineAllowances);
            Assert.IsTrue(lineAllowances.All(a => a.Currency == null));
        }


        [TestMethod]
        public void UblAccountingTaxAmountWithSubtotalIsNotUsedAsInvoiceTaxAmount()
        {
            InvoiceDescriptor desc = _LoadFromString("<Invoice xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2\" " +
                "xmlns:cac=\"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2\" " +
                "xmlns:cbc=\"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2\">" +
                "<cbc:InvoiceTypeCode>380</cbc:InvoiceTypeCode><cbc:DocumentCurrencyCode>ZZZ</cbc:DocumentCurrencyCode><cbc:TaxCurrencyCode>AED</cbc:TaxCurrencyCode>" +
                "<cac:TaxTotal><cbc:TaxAmount currencyID=\" AED \">62.50</cbc:TaxAmount><cac:TaxSubtotal/></cac:TaxTotal></Invoice>");
            Assert.IsNull(desc.Currency);
            Assert.IsNull(desc.TaxTotalAmount);
            Assert.AreEqual(62.50m, desc.TaxTotalAmountInAccountingCurrency);
        }


        [TestMethod]
        [DataRow("PCE", QuantityCodes.C62)]
        [DataRow(" C62 ", QuantityCodes.C62)]
        [DataRow(" c62 ", QuantityCodes.C62)]
        public void SingleAndLegacyQuantityCodesRemainSupported(string code, QuantityCodes expected)
        {
            InvoiceDescriptor desc = _LoadCii(line: "<ram:SpecifiedLineTradeDelivery><ram:BilledQuantity unitCode=\"" + code + "\">1</ram:BilledQuantity></ram:SpecifiedLineTradeDelivery>");
            Assert.AreEqual(expected, desc.TradeLineItems.Single().UnitCode);
        }


        [TestMethod]
        public void RepairedCii1CurrencyIsUsedForInheritedAllowanceAmounts()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.AddTradeAllowance(100m, CurrencyCodes.EUR, 5m, "Inherited currency", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
            desc.TradeLineItems.First().AddTradeAllowance(CurrencyCodes.EUR, 100m, 5m, "Inherited currency");
            using MemoryStream original = new MemoryStream();
            desc.Save(original, ZUGFeRDVersion.Version1, Profile.Extended);
            string xml = Encoding.UTF8.GetString(original.ToArray())
                .Replace("<ram:InvoiceCurrencyCode>EUR</ram:InvoiceCurrencyCode>", "<ram:InvoiceCurrencyCode>ZZZ</ram:InvoiceCurrencyCode>", StringComparison.Ordinal)
                .Replace(" currencyID=\"EUR\"", "", StringComparison.Ordinal);
            InvoiceDescriptor loaded = _LoadFromString(xml);
            Assert.IsNull(loaded.Currency);
            Assert.IsNull(loaded.GetTradeAllowances().Single().Currency);
            Assert.IsNull(loaded.TradeLineItems.First().GetTradeAllowances().Single().Currency);
            loaded.Currency = CurrencyCodes.CHF;
            loaded.AddTradeCharge(100m, CurrencyCodes.USD, 5m, "Explicit currency", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
            loaded.TradeLineItems.First().AddTradeCharge(CurrencyCodes.USD, 100m, 5m, "Explicit currency");
            using MemoryStream repaired = new MemoryStream();
            loaded.Save(repaired, ZUGFeRDVersion.Version1, Profile.Extended);
            repaired.Position = 0;
            XDocument document = XDocument.Load(repaired);
            XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:12";
            List<XElement> groups = document.Descendants().Where(e =>
                (e.Name == ram + "SpecifiedTradeAllowanceCharge" || e.Name == ram + "AppliedTradeAllowanceCharge") &&
                e.Element(ram + "Reason") != null).ToList();
            Assert.HasCount(4, groups);
            foreach (XElement group in groups)
            {
                string expected = group.Element(ram + "Reason")!.Value == "Explicit currency" ? "USD" : "CHF";
                List<XElement> amounts = group.Elements().Where(e => e.Name == ram + "BasisAmount" || e.Name == ram + "ActualAmount").ToList();
                Assert.HasCount(2, amounts);
                Assert.IsTrue(amounts.All(a => (string?)a.Attribute("currencyID") == expected), group.ToString());
            }
        }


        [TestMethod]
        public void IdentifiersAreTrimmed()
        {
            Assert.AreEqual("INV-1", _LoadCii(exchangedDocument: "<ram:ID>\n  INV-1\n</ram:ID><ram:TypeCode>380</ram:TypeCode>").InvoiceNo);
        }


        /// <summary>
        /// Integers are read as xs:integer, not with the current culture (e.g. ar-SA has a different negative sign).
        /// </summary>
        [TestMethod]
        public void IntegersAreParsedIndependentOfCurrentCulture()
        {
            CultureInfo originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ar-SA");

                InvoiceDescriptor structured = _LoadCii("<ram:SpecifiedTradePaymentTerms><ram:ApplicableTradePaymentDiscountTerms>" +
                    "<ram:BasisPeriodMeasure unitCode=\"DAY\">-5</ram:BasisPeriodMeasure><ram:CalculationPercent>2</ram:CalculationPercent>" +
                    "</ram:ApplicableTradePaymentDiscountTerms></ram:SpecifiedTradePaymentTerms>");
                Assert.AreEqual(-5, structured.GetTradePaymentTerms().Single().DueDays);

                InvoiceDescriptor xrechnung = _LoadCii("<ram:SpecifiedTradePaymentTerms><ram:Description>#SKONTO#TAGE=-5#PROZENT=2.00#\n</ram:Description></ram:SpecifiedTradePaymentTerms>");
                Assert.AreEqual(-5, xrechnung.GetTradePaymentTerms().Single().DueDays);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }


        [TestMethod]
        public void LoadOfMissingFileNamesThePath()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".xml");

            FileNotFoundException ex = Assert.ThrowsExactly<FileNotFoundException>(() => InvoiceDescriptor.Load(path));

            Assert.AreEqual(path, ex.FileName);
            Assert.Contains(path, ex.Message);
        }
    }
}
