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
using System.Reflection;
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ZUGFeRD.Test
{
    [TestClass]
    public class CodeListTests
    {
        private static readonly Type _EnumExtensions = typeof(InvoiceDescriptor).Assembly.GetType("ZUGFeRD.EnumExtensions")!;

        private static T RoundTrip<T>(T value, string expectedCode) where T : struct, Enum
        {
            string code = typeof(T).GetField(value.ToString())!.GetCustomAttribute<EnumStringValueAttribute>()!.Value;
            Assert.AreEqual(expectedCode, code);
            MethodInfo stringToEnum = _EnumExtensions.GetMethod("StringToEnum", BindingFlags.NonPublic | BindingFlags.Static)!.MakeGenericMethod(typeof(T));
            return (T)stringToEnum.Invoke(null, [code])!;
        }

        [TestMethod]
        public void CodeListsV17b_NewCodes_RoundTrip()
        {
            Assert.AreEqual(CurrencyCodes.XCG, RoundTrip(CurrencyCodes.XCG, "XCG"));
            Assert.AreEqual(CurrencyCodes.ANG, RoundTrip(CurrencyCodes.ANG, "ANG"));
            Assert.AreEqual(CurrencyCodes.BGN, RoundTrip(CurrencyCodes.BGN, "BGN"));

            (GlobalIDSchemeIdentifiers, string)[] icd =
            [
                (GlobalIDSchemeIdentifiers.HitachiRail, "0241"),
                (GlobalIDSchemeIdentifiers.OpenPeppolServiceProviderIdentificationScheme, "0242"),
                (GlobalIDSchemeIdentifiers.BusinessPartnerNumberCatenaX, "0243"),
                (GlobalIDSchemeIdentifiers.TaxIdentificationNigeria, "0244"),
                (GlobalIDSchemeIdentifiers.TaxIdentificationNumberSlovakia, "0245"),
                (GlobalIDSchemeIdentifiers.GermanElectronicBusinessAddress, "0246"),
                (GlobalIDSchemeIdentifiers.NameUnknown, "0247"),
                (GlobalIDSchemeIdentifiers.OmanVatIdentificationNumber, "0248"),
            ];
            foreach (var (value, code) in icd)
            {
                Assert.AreEqual(value, RoundTrip(value, code));
            }

            (ElectronicAddressSchemeIdentifiers, string)[] eas =
            [
                (ElectronicAddressSchemeIdentifiers.OpenPeppolServiceProviderIdentificationScheme, "0242"),
                (ElectronicAddressSchemeIdentifiers.TaxIdentificationNigeria, "0244"),
                (ElectronicAddressSchemeIdentifiers.TaxIdentificationNumberSlovakia, "0245"),
                (ElectronicAddressSchemeIdentifiers.GermanElectronicBusinessAddress, "0246"),
                (ElectronicAddressSchemeIdentifiers.OmanVatIdentificationNumber, "0248"),
            ];
            foreach (var (value, code) in eas)
            {
                Assert.AreEqual(value, RoundTrip(value, code));
            }
        }

        [TestMethod]
        public void TaxExemptionReasonCodes_Vatex_EU_135_1_RoundTrip()
        {
            Assert.AreEqual(TaxExemptionReasonCodes.VATEX_EU_135_1, RoundTrip(TaxExemptionReasonCodes.VATEX_EU_135_1, "VATEX-EU-135-1"));
        }

        private static string _Code(Type enumType, object value)
        {
            FieldInfo field = enumType.GetField(value.ToString()!)!;
            return field.GetCustomAttribute<EnumStringValueAttribute>()?.Value ?? field.Name;
        }

        [TestMethod]
        public void CodeDbV18_AllValues_MapToEnums()
        {
            MethodInfo stringToEnum = _EnumExtensions.GetMethod("StringToNullableEnum", BindingFlags.NonPublic | BindingFlags.Static)!;
            List<string> missing = [];
            foreach (var (enumType, lists, codes) in CodeDbV18.Values)
            {
                MethodInfo parse = stringToEnum.MakeGenericMethod(enumType);
                foreach (string code in codes.Split(' '))
                {
                    object? value = parse.Invoke(null, [code]);
                    if (value == null || _Code(enumType, value) != code)
                    {
                        missing.Add($"{enumType.Name} (codedb list {lists}): {code}");
                    }
                }
            }
            Assert.IsEmpty(missing, string.Join(Environment.NewLine, missing));
        }

        [TestMethod]
        public void CodeListsV18_NewEnums_RoundTrip()
        {
            Assert.AreEqual(TradePriceTypeCodes.NewPrice, RoundTrip(TradePriceTypeCodes.NewPrice, "AAK"));
            Assert.AreEqual(TradePriceTypeCodes.OldPrice, RoundTrip(TradePriceTypeCodes.OldPrice, "AAL"));
            Assert.AreEqual(ProductCharacteristicListIDs.UNTDID6063, RoundTrip(ProductCharacteristicListIDs.UNTDID6063, "6063"));
            Assert.AreEqual(ProductCharacteristicListIDs.UNTDID6313, RoundTrip(ProductCharacteristicListIDs.UNTDID6313, "6313"));
            Assert.AreEqual(ProductCharacteristicListIDs.UNTDID7143, RoundTrip(ProductCharacteristicListIDs.UNTDID7143, "7143"));
            Assert.AreEqual(ProductCharacteristicListIDs.UNTDID7405, RoundTrip(ProductCharacteristicListIDs.UNTDID7405, "7405"));
            Assert.AreEqual(ProductCharacteristicListIDs.FacturX, RoundTrip(ProductCharacteristicListIDs.FacturX, "FACTUR-X"));
            Assert.AreEqual(InvoiceType.CustomsInvoice, RoundTrip(InvoiceType.CustomsInvoice, "935"));
            Assert.AreEqual(AdditionalReferencedDocumentTypeCode.CustomsInvoice, RoundTrip(AdditionalReferencedDocumentTypeCode.CustomsInvoice, "935"));
            Assert.AreEqual(LineStatusCodes.Observe, RoundTrip(LineStatusCodes.Observe, "119"));
            Assert.AreEqual(GlobalIDSchemeIdentifiers.BY, RoundTrip(GlobalIDSchemeIdentifiers.BY, "BY"));
            Assert.AreEqual(GlobalIDSchemeIdentifiers.SE, RoundTrip(GlobalIDSchemeIdentifiers.SE, "SE"));
            Assert.AreEqual(CurrencyCodes.CNH, RoundTrip(CurrencyCodes.CNH, "CNH"));
        }

        /// <summary>
        /// Factur-X 1.10 EXTENDED: line-level AdditionalReferencedDocument/TypeCode accepts every BT-3 code (codedb list 19,
        /// FX-SCH-A-001025/001127); BT-3 itself accepts 935 (codedb list 2).
        /// </summary>
        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version23)]
        [DataRow(ZUGFeRDVersion.Version252)]
        public void LineReferencedDocument_DocumentTypes_CiiExtendedRoundTrip(ZUGFeRDVersion version)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.Type = InvoiceType.CustomsInvoice;
            TradeLineItem line = desc.TradeLineItems[0];
            line.AddAdditionalReferencedDocument("R-4711", AdditionalReferencedDocumentTypeCode.Invoice, code: null);
            line.AddAdditionalReferencedDocument("Z-0815", AdditionalReferencedDocumentTypeCode.CustomsInvoice, code: null);

            using MemoryStream ms = new MemoryStream();
            desc.Save(ms, version, Profile.Extended);
            ms.Position = 0;
            InvoiceDescriptor loaded = InvoiceDescriptor.Load(ms);

            Assert.AreEqual(InvoiceType.CustomsInvoice, loaded.Type);
            List<AdditionalReferencedDocument> documents = loaded.TradeLineItems[0].AdditionalReferencedDocuments;
            Assert.AreEqual(AdditionalReferencedDocumentTypeCode.Invoice, documents.Single(d => d.ID == "R-4711").TypeCode);
            Assert.AreEqual(AdditionalReferencedDocumentTypeCode.CustomsInvoice, documents.Single(d => d.ID == "Z-0815").TypeCode);
        }

        /// <summary>
        /// ApplicableProductCharacteristic/TypeCode (BT-X-11) and its @listID (BT-X-11-1, codedb list 9) are EXTENDED only.
        /// </summary>
        [TestMethod]
        [DataRow(ZUGFeRDVersion.Version23)]
        [DataRow(ZUGFeRDVersion.Version252)]
        public void ProductCharacteristicTypeCode_CiiExtendedRoundTrip(ZUGFeRDVersion version)
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            TradeLineItem line = desc.TradeLineItems[0];
            line.ApplicableProductCharacteristics.Add(new ApplicableProductCharacteristic() { TypeCode = "AAP", TypeCodeListID = ProductCharacteristicListIDs.UNTDID6313, Description = "Voltage", Value = "230 V" });
            line.ApplicableProductCharacteristics.Add(new ApplicableProductCharacteristic() { TypeCode = "AAO", Description = "Humidity", Value = "40 %" });

            using MemoryStream ms = new MemoryStream();
            desc.Save(ms, version, Profile.Extended);
            ms.Position = 0;
            XmlDocument xml = new XmlDocument();
            xml.Load(ms);
            ms.Position = 0;
            List<ApplicableProductCharacteristic> loaded = InvoiceDescriptor.Load(ms).TradeLineItems[0].ApplicableProductCharacteristics;

            Assert.AreEqual("AAP", loaded[0].TypeCode);
            Assert.AreEqual(ProductCharacteristicListIDs.UNTDID6313, loaded[0].TypeCodeListID);
            Assert.AreEqual("AAO", loaded[1].TypeCode);
            Assert.IsNull(loaded[1].TypeCodeListID);

            XmlNamespaceManager ns = new XmlNamespaceManager(xml.NameTable);
            ns.AddNamespace("ram", "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100");
            XmlNode typeCode = xml.SelectSingleNode("//ram:ApplicableProductCharacteristic/ram:TypeCode", ns)!;
            Assert.AreEqual("6313", typeCode.Attributes!["listID"]!.Value);
            // XSD sequence: TypeCode, Description, ValueMeasure, Value
            Assert.AreEqual("Description", typeCode.NextSibling!.LocalName);
        }

        [TestMethod]
        public void ProductCharacteristicTypeCode_NotWrittenBelowExtended()
        {
            InvoiceDescriptor desc = new InvoiceProvider().CreateInvoice();
            desc.TradeLineItems[0].ApplicableProductCharacteristics.Add(new ApplicableProductCharacteristic() { TypeCode = "AAP", TypeCodeListID = ProductCharacteristicListIDs.UNTDID6313, Description = "Voltage", Value = "230 V" });

            using MemoryStream ms = new MemoryStream();
            desc.Save(ms, ZUGFeRDVersion.Version252, Profile.Comfort);
            ms.Position = 0;
            ApplicableProductCharacteristic loaded = InvoiceDescriptor.Load(ms).TradeLineItems[0].ApplicableProductCharacteristics.Single();
            Assert.AreEqual("Voltage", loaded.Description);
            Assert.AreEqual(string.Empty, loaded.TypeCode);
            Assert.IsNull(loaded.TypeCodeListID);
        }

        [TestMethod]
        public void CodeListsV18_NewCodes_RoundTrip()
        {
            (GlobalIDSchemeIdentifiers, string)[] icd =
            [
                (GlobalIDSchemeIdentifiers.ChamberOfCommerceStEustatiusSabaEstablishmentNumber, "0249"),
                (GlobalIDSchemeIdentifiers.SiemensEnergyClassificationDictionary, "0250"),
                (GlobalIDSchemeIdentifiers.BonaireChamberOfCommerceEstablishmentNumber, "0251"),
            ];
            foreach (var (value, code) in icd)
            {
                Assert.AreEqual(value, RoundTrip(value, code));
            }

            Assert.AreEqual(ElectronicAddressSchemeIdentifiers.TaiwanUnifiedBusinessNumber, RoundTrip(ElectronicAddressSchemeIdentifiers.TaiwanUnifiedBusinessNumber, "9960"));

            (TaxExemptionReasonCodes, string)[] vatex =
            [
                (TaxExemptionReasonCodes.VATEX_ES_N1, "VATEX-ES-N1"),
                (TaxExemptionReasonCodes.VATEX_ES_N2, "VATEX-ES-N2"),
                (TaxExemptionReasonCodes.VATEX_ES_IVA20, "VATEX-ES-IVA20"),
                (TaxExemptionReasonCodes.VATEX_ES_IVA21, "VATEX-ES-IVA21"),
                (TaxExemptionReasonCodes.VATEX_ES_IVA22, "VATEX-ES-IVA22"),
                (TaxExemptionReasonCodes.VATEX_ES_IVA23_24, "VATEX-ES-IVA23/24"),
                (TaxExemptionReasonCodes.VATEX_ES_IVA25, "VATEX-ES-IVA25"),
                (TaxExemptionReasonCodes.VATEX_ES_IVA140BIS, "VATEX-ES-IVA140BIS"),
                (TaxExemptionReasonCodes.VATEX_ES_OTROS, "VATEX-ES-OTROS"),
                (TaxExemptionReasonCodes.VATEX_ES_IGIC1TR, "VATEX-ES-IGIC1TR"),
                (TaxExemptionReasonCodes.VATEX_ES_IGIC11, "VATEX-ES-IGIC11"),
                (TaxExemptionReasonCodes.VATEX_ES_IGIC12, "VATEX-ES-IGIC12"),
                (TaxExemptionReasonCodes.VATEX_ES_IGIC13, "VATEX-ES-IGIC13"),
                (TaxExemptionReasonCodes.VATEX_ES_IGIC25, "VATEX-ES-IGIC25"),
                (TaxExemptionReasonCodes.VATEX_ES_IGIC47, "VATEX-ES-IGIC47"),
                (TaxExemptionReasonCodes.VATEX_ES_IGIC90, "VATEX-ES-IGIC90"),
                (TaxExemptionReasonCodes.VATEX_ES_IPSI7, "VATEX-ES-IPSI7"),
                (TaxExemptionReasonCodes.VATEX_ES_IPSI8, "VATEX-ES-IPSI8"),
            ];
            foreach (var (value, code) in vatex)
            {
                Assert.AreEqual(value, RoundTrip(value, code));
            }
        }
    }
}
