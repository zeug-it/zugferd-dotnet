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
    public class ZUGFeRD26Tests : TestBase
    {
        private static readonly string PackagePath = Path.Combine("..", "..", "..", "..", "documentation", "zugferd26de");
        private const string Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";

        public static IEnumerable<object[]> Samples()
        {
            return Directory.GetFiles(Path.Combine(PackagePath, "Beispiele"), "*.xml", SearchOption.AllDirectories)
                .OrderBy(path => path, StringComparer.Ordinal).Select(path => new object[] { path });
        }

        private static readonly string[] SubInvoiceLinesWithoutTax =
        {
            "X03_01_Abschlagsrechnung_SubInvoiceLine_u_LV_Nr.xml",
            "X18_01_SubInvoiceLines_Kaffee_Bundle_Set_Bsp4___.xml"
        };

        private static XmlDocument _Save(InvoiceDescriptor invoice, Profile profile)
        {
            using MemoryStream stream = new MemoryStream();
            invoice.Save(stream, ZUGFeRDVersion.Version26, profile);
            stream.Position = 0;
            XmlDocument document = new XmlDocument();
            document.Load(stream);
            return document;
        }

        [TestMethod]
        [DataRow(Profile.Minimum, "0", "MINIMUM")]
        [DataRow(Profile.BasicWL, "1", "BASICWL")]
        [DataRow(Profile.Basic, "2", "BASIC")]
        [DataRow(Profile.Comfort, "3", "EN16931")]
        [DataRow(Profile.XRechnung, "3", "EN16931")]
        [DataRow(Profile.Extended, "4", "EXTENDED")]
        public void WriteOrdinaryInvoiceAgainst110Schema(Profile profile, string number, string schema)
        {
            XmlDocument document = _Save(new InvoiceProvider().CreateInvoice(), profile);
            List<string> errors = _ValidateAgainstSchema(document, Path.Combine(PackagePath, "Schema", number + "_Factur-X_1.10.0_" + schema, "Factur-X_1.10.0_" + schema + ".xsd"));
            Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));
        }

        [TestMethod]
        [DynamicData(nameof(Samples))]
        public void RoundTripBundledSample(string path)
        {
            InvoiceDescriptor invoice = InvoiceDescriptor.Load(path);
            using MemoryStream stream = new MemoryStream();
            if (SubInvoiceLinesWithoutTax.Any(name => path.EndsWith(name, StringComparison.Ordinal)))
            {
                // pre-existing writer limit, same for 2.5.2: sub-invoice lines without BT-151 are rejected
                Assert.ThrowsExactly<MissingDataException>(() => invoice.Save(stream, ZUGFeRDVersion.Version252, invoice.Profile));
                Assert.ThrowsExactly<MissingDataException>(() => invoice.Save(stream, ZUGFeRDVersion.Version26, invoice.Profile));
                return;
            }
            invoice.Save(stream, ZUGFeRDVersion.Version26, invoice.Profile);
            stream.Position = 0;
            InvoiceDescriptor loaded = InvoiceDescriptor.Load(stream);
            Assert.AreEqual(invoice.InvoiceNo, loaded.InvoiceNo);
            Assert.AreEqual(invoice.Profile, loaded.Profile);
            Assert.HasCount(invoice.TradeLineItems.Count, loaded.TradeLineItems);
            Assert.AreEqual(invoice.GrandTotalAmount, loaded.GrandTotalAmount);
        }

        [TestMethod]
        public void SamplePackageContainsAllProfiles()
        {
            Assert.HasCount(65, Samples().ToArray());
        }

        [TestMethod]
        [DataRow(Profile.Minimum)]
        [DataRow(Profile.BasicWL)]
        [DataRow(Profile.Basic)]
        [DataRow(Profile.Comfort)]
        [DataRow(Profile.Extended)]
        public void WritesDeliverySectionWithoutDeliveryData(Profile profile)
        {
            // optional in 1.10, but KoSIT 1.6.3 still requires it
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.ActualDeliveryDate = null;
            invoice.ShipTo = null;
            XmlDocument document = _Save(invoice, profile);
            Assert.HasCount(1, document.GetElementsByTagName("ApplicableHeaderTradeDelivery", Ram));
        }

        [TestMethod]
        [DataRow(Profile.Minimum, "urn:factur-x.eu:1p0:minimum")]
        [DataRow(Profile.BasicWL, "urn:factur-x.eu:1p0:basicwl")]
        [DataRow(Profile.Basic, "urn:cen.eu:en16931:2017#compliant#urn:factur-x.eu:1p0:basic")]
        [DataRow(Profile.Comfort, "urn:cen.eu:en16931:2017")]
        [DataRow(Profile.Extended, "urn:cen.eu:en16931:2017#conformant#urn:factur-x.eu:1p0:extended")]
        [DataRow(Profile.XRechnung, "urn:cen.eu:en16931:2017#compliant#urn:xeinkauf.de:kosit:xrechnung_3.0")]
        public void WritesGuidelineIdOfBundledSamples(Profile profile, string expected)
        {
            // identifiers as used by the 1.10 samples (unchanged from 1.09.2)
            XmlDocument document = _Save(new InvoiceProvider().CreateInvoice(), profile);
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            Assert.AreEqual(expected, document.SelectSingleNode("//ram:GuidelineSpecifiedDocumentContextParameter/ram:ID", ns)!.InnerText);
        }

        [TestMethod]
        [DataRow(Profile.Comfort, ZUGFeRDFormats.UBL)]
        [DataRow(Profile.XRechnung1, ZUGFeRDFormats.CII)]
        public void Unsupported26TargetThrows(Profile profile, ZUGFeRDFormats format)
        {
            using MemoryStream stream = new MemoryStream();
            Assert.ThrowsExactly<UnsupportedException>(() => new InvoiceProvider().CreateInvoice().Save(stream, ZUGFeRDVersion.Version26, profile, format));
        }

        [TestMethod]
        public void WritesThe252ExtendedFields()
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.FinancialAdjustments.Add(new FinancialAdjustment { Reason = "Adjustment", ActualAmount = 1m });
            invoice.TradeLineItems[0].Manufacturer = new ManufacturerParty { Name = "Manufacturer" };
            invoice.AddDebitorFinancialAccount("DE02120300000000202051", "BYLADEM1001");
            XmlDocument document = _Save(invoice, Profile.Extended);
            foreach (string element in new[] { "SpecifiedFinancialAdjustment", "ManufacturerTradeParty", "PayerSpecifiedDebtorFinancialInstitution" })
            {
                Assert.HasCount(1, document.GetElementsByTagName(element, Ram), element);
            }
            List<string> errors = _ValidateAgainstSchema(document, Path.Combine(PackagePath, "Schema", "4_Factur-X_1.10.0_EXTENDED", "Factur-X_1.10.0_EXTENDED.xsd"));
            Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));
        }

        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version252, "zugferd252de", "4_Factur-X_1.09.2_EXTENDED/Factur-X_1.09.2_EXTENDED.xsd")]
        [DataRow(ZUGFeRDVersion.Version26, "zugferd26de", "4_Factur-X_1.10.0_EXTENDED/Factur-X_1.10.0_EXTENDED.xsd")]
        public void LanguageRoundTripsInExtended(ZUGFeRDVersion version, string package, string schema)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.Language = "de";
            using MemoryStream stream = new MemoryStream();
            invoice.Save(stream, version, Profile.Extended);
            stream.Position = 0;
            XmlDocument document = new XmlDocument();
            document.Load(stream);
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            ns.AddNamespace("rsm", "urn:un:unece:uncefact:data:standard:CrossIndustryInvoice:100");
            XmlNode language = document.SelectSingleNode("/rsm:CrossIndustryInvoice/rsm:ExchangedDocument/ram:LanguageID", ns);
            Assert.AreEqual("de", language?.InnerText);
            Assert.AreEqual("IssueDateTime", language.PreviousSibling!.LocalName);
            List<string> errors = _ValidateAgainstSchema(document, Path.Combine("..", "..", "..", "..", "documentation", package, "Schema", schema));
            Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));
            stream.Position = 0;
            Assert.AreEqual("de", InvoiceDescriptor.Load(stream).Language);
        }

        [TestMethod]
        [DataRow(Profile.Minimum)]
        [DataRow(Profile.BasicWL)]
        [DataRow(Profile.Basic)]
        [DataRow(Profile.Comfort)]
        [DataRow(Profile.XRechnung)]
        public void LanguageIsOnlyWrittenInExtended(Profile profile)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.Language = "de";
            Assert.HasCount(0, _Save(invoice, profile).GetElementsByTagName("LanguageID", Ram));
        }

        [TestMethod]
        [DataRow(Profile.Extended, 3)]
        [DataRow(Profile.Comfort, 0)]
        public void ChargeReasonTaxTypeCodeRoundTripsWithListId(Profile profile, int expectedCodes)
        {
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.AddTradeCharge(10m, CurrencyCodes.EUR, 1m, "Environmental tax", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
            TradeLineItem item = invoice.TradeLineItems[0];
            item.AddSpecifiedTradeCharge(CurrencyCodes.EUR, 10m, 1m, "Environmental tax");
            item.AddTradeCharge(CurrencyCodes.EUR, 10m, 1m, "Environmental tax");
            List<TradeCharge> charges = new List<TradeCharge> { invoice.GetTradeCharges().Last(), item.GetSpecifiedTradeCharges().Last(), item.GetTradeCharges().Last() };
            charges.ForEach(charge => charge.ReasonTaxTypeCode = TaxTypes.ENV);

            XmlDocument document = _Save(invoice, profile);
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            XmlNodeList codes = document.SelectNodes("//ram:ReasonCode[@listID='5153']", ns)!;
            Assert.HasCount(expectedCodes, codes);
            Assert.IsTrue(codes.Cast<XmlNode>().All(code => code.InnerText == "ENV"));
            if (profile == Profile.Extended)
            {
                List<string> errors = _ValidateAgainstSchema(document, Path.Combine(PackagePath, "Schema", "4_Factur-X_1.10.0_EXTENDED", "Factur-X_1.10.0_EXTENDED.xsd"));
                Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));

                using MemoryStream stream = new MemoryStream();
                document.Save(stream);
                stream.Position = 0;
                InvoiceDescriptor loaded = InvoiceDescriptor.Load(stream);
                TradeLineItem loadedItem = loaded.TradeLineItems[0];
                foreach (TradeCharge charge in new[] { loaded.GetTradeCharges().Last(), loadedItem.GetSpecifiedTradeCharges().Last(), loadedItem.GetTradeCharges().Last() })
                {
                    Assert.AreEqual(TaxTypes.ENV, charge.ReasonTaxTypeCode);
                    Assert.IsNull(charge.ReasonCode);
                }
            }
        }

        [TestMethod]
        public void NegativeUnitPriceInExtendedIsNotBlocked()
        {
            // Records today's behaviour: neither the writer nor InvoiceValidator rejects a negative net unit price (1.10 EXTENDED permits it).
            InvoiceDescriptor invoice = new InvoiceProvider().CreateInvoice();
            invoice.TradeLineItems[0].NetUnitPrice = -1m;
            XmlDocument document = _Save(invoice, Profile.Extended);
            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            Assert.AreEqual("-1.00", document.SelectSingleNode("//ram:NetPriceProductTradePrice/ram:ChargeAmount", ns)!.InnerText);
            ValidationResult result = InvoiceValidator.Validate(invoice, ZUGFeRDVersion.Version26);
            Assert.IsFalse(result.Messages.Any(message => message.Contains("price", StringComparison.OrdinalIgnoreCase)), string.Join(Environment.NewLine, result.Messages));
        }
    }
}
