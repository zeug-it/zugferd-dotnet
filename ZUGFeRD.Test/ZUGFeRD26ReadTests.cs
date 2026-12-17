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
namespace ZUGFeRD.Test
{
    /// <summary>
    /// Reading ZUGFeRD 2.6 / Factur-X 1.10 (CII D25A-1) documents
    /// (https://github.com/zeug-it/zugferd-dotnet/issues/194).
    /// </summary>
    [TestClass]
    public class ZUGFeRD26ReadTests : TestBase
    {
        private const string BasicId = "urn:cen.eu:en16931:2017#compliant#urn:factur-x.eu:1p0:basic";
        private const string EN16931Id = "urn:cen.eu:en16931:2017";
        private const string ExtendedId = "urn:cen.eu:en16931:2017#conformant#urn:factur-x.eu:1p0:extended";

        private const string LineSettlement = "<ram:SpecifiedLineTradeSettlement><ram:ApplicableTradeTax><ram:TypeCode>VAT</ram:TypeCode>" +
            "<ram:CategoryCode>S</ram:CategoryCode><ram:RateApplicablePercent>19</ram:RateApplicablePercent></ram:ApplicableTradeTax>" +
            "<ram:SpecifiedTradeSettlementLineMonetarySummation><ram:LineTotalAmount>90.00</ram:LineTotalAmount></ram:SpecifiedTradeSettlementLineMonetarySummation>" +
            "</ram:SpecifiedLineTradeSettlement>";


        private static string _Allowance(string amount)
        {
            return "<ram:AppliedTradeAllowanceCharge><ram:ChargeIndicator><udt:Indicator>false</udt:Indicator></ram:ChargeIndicator>" +
                "<ram:ActualAmount>" + amount + "</ram:ActualAmount></ram:AppliedTradeAllowanceCharge>";
        }


        private static string _Price(string element, string typeCode, string amount, string allowance = "")
        {
            string type = typeCode == null ? "" : "<ram:TypeCode>" + typeCode + "</ram:TypeCode>";
            return "<ram:" + element + ">" + type + "<ram:ChargeAmount>" + amount + "</ram:ChargeAmount>" +
                "<ram:BasisQuantity unitCode=\"H87\">1</ram:BasisQuantity>" + allowance + "</ram:" + element + ">";
        }


        /// <summary>
        /// One line item, header agreement and settlement; no ApplicableHeaderTradeDelivery.
        /// </summary>
        private static InvoiceDescriptor _Load(string guidelineId, string lineAgreement, string lineSettlement)
        {
            string xml = _MinimalCii("<ram:ID>INV-26</ram:ID><ram:TypeCode>380</ram:TypeCode>",
                "<ram:IncludedSupplyChainTradeLineItem><ram:AssociatedDocumentLineDocument><ram:LineID>1</ram:LineID></ram:AssociatedDocumentLineDocument>" +
                "<ram:SpecifiedTradeProduct><ram:Name>A</ram:Name></ram:SpecifiedTradeProduct>" +
                "<ram:SpecifiedLineTradeAgreement>" + lineAgreement + "</ram:SpecifiedLineTradeAgreement>" +
                "<ram:SpecifiedLineTradeDelivery><ram:BilledQuantity unitCode=\"H87\">1</ram:BilledQuantity></ram:SpecifiedLineTradeDelivery>" +
                lineSettlement +
                "</ram:IncludedSupplyChainTradeLineItem>" +
                "<ram:ApplicableHeaderTradeAgreement><ram:SellerTradeParty><ram:Name>Seller</ram:Name></ram:SellerTradeParty>" +
                "<ram:BuyerTradeParty><ram:Name>Buyer</ram:Name></ram:BuyerTradeParty></ram:ApplicableHeaderTradeAgreement>" +
                "<ram:ApplicableHeaderTradeSettlement><ram:InvoiceCurrencyCode>EUR</ram:InvoiceCurrencyCode></ram:ApplicableHeaderTradeSettlement>");
            return _LoadFromString(xml.Replace("<ram:ID>" + EN16931Id + "</ram:ID>", "<ram:ID>" + guidelineId + "</ram:ID>"));
        }


        [TestMethod]
        public void UntypedPriceGroupIsReadWhenThreePriceGroupsExist()
        {
            // typed groups first, so a first-match XPath would pick the wrong price
            string agreement =
                _Price("GrossPriceProductTradePrice", "AAK", "130.00", _Allowance("13.00")) +
                _Price("GrossPriceProductTradePrice", "AAL", "120.00", _Allowance("12.00")) +
                _Price("GrossPriceProductTradePrice", null, "100.00", _Allowance("10.00")) +
                _Price("NetPriceProductTradePrice", "AAK", "117.00") +
                _Price("NetPriceProductTradePrice", "AAL", "108.00") +
                _Price("NetPriceProductTradePrice", null, "90.00");

            InvoiceDescriptor desc = _Load(ExtendedId, agreement, LineSettlement);

            TradeLineItem item = desc.TradeLineItems.Single();
            Assert.AreEqual(Profile.Extended, desc.Profile);
            Assert.AreEqual(90.00m, item.NetUnitPrice);
            Assert.AreEqual(100.00m, item.GrossUnitPrice);
            Assert.AreEqual(10.00m, item.GetTradeAllowanceCharges().Single().ActualAmount);
        }


        [TestMethod]
        [DataRow(BasicId, Profile.Basic)]
        [DataRow(EN16931Id, Profile.Comfort)]
        [DataRow(ExtendedId, Profile.Extended)]
        public void InvoiceWithoutHeaderTradeDeliveryLoads(string guidelineId, Profile expectedProfile)
        {
            InvoiceDescriptor desc = _Load(guidelineId, _Price("NetPriceProductTradePrice", null, "90.00"), LineSettlement);

            Assert.AreEqual(expectedProfile, desc.Profile);
            Assert.AreEqual("INV-26", desc.InvoiceNo);
            Assert.IsNull(desc.ShipTo);
            Assert.IsNull(desc.ActualDeliveryDate);
            Assert.IsNull(desc.DeliveryNoteReferencedDocument);
            Assert.AreEqual(90.00m, desc.TradeLineItems.Single().NetUnitPrice);
        }


        [TestMethod]
        public void ExtendedLineWithoutSpecifiedLineTradeSettlementLoads()
        {
            InvoiceDescriptor desc = _Load(ExtendedId, _Price("NetPriceProductTradePrice", null, "90.00"), "");

            TradeLineItem item = desc.TradeLineItems.Single();
            Assert.AreEqual(90.00m, item.NetUnitPrice);
            Assert.IsNull(item.LineTotalAmount);
            Assert.AreEqual(0, item.SpecifiedTradeAllowanceCharges.Count);
        }
    }
}
