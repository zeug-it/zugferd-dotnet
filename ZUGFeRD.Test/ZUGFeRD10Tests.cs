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

namespace ZUGFeRD.Test
{
    [TestClass]
    public class ZUGFeRD10Tests : TestBase
    {
        private InvoiceProvider _InvoiceProvider = new InvoiceProvider();

        [TestMethod]
        public void TestReferenceComfortInvoice()
        {
            string path = @"..\..\..\..\demodata\zugferd10\ZUGFeRD_1p0_COMFORT_Einfach.xml";
            path = _makeSurePathIsCrossPlatformCompatible(path);
            InvoiceDescriptor desc = InvoiceDescriptor.Load(path);

            Assert.AreEqual(desc.Profile, Profile.Comfort);
            Assert.AreEqual(desc.Type, InvoiceType.Invoice);
            Assert.IsTrue(desc.IsTest);
        } // !TestReferenceComfortInvoice()


        [TestMethod]
        public void TestReferenceComfortInvoiceRabattiert()
        {
            string path = @"..\..\..\..\demodata\zugferd10\ZUGFeRD_1p0_COMFORT_Rabatte.xml";
            path = _makeSurePathIsCrossPlatformCompatible(path);

            InvoiceDescriptor desc = InvoiceDescriptor.Load(path);

            desc.Save("test.xml", ZUGFeRDVersion.Version1, Profile.Comfort);

            Assert.AreEqual(desc.Profile, Profile.Comfort);
            Assert.AreEqual(desc.Type, InvoiceType.Invoice);
            Assert.AreEqual(desc.CreditorBankAccounts[0].BankName, "Hausbank München");
        } // !TestReferenceComfortInvoiceRabattiert()


        [TestMethod]
        public void TestStoringInvoiceViaFile()
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                InvoiceDescriptor desc = this._InvoiceProvider.CreateInvoice();
                desc.Save(path, ZUGFeRDVersion.Version1, Profile.Comfort);

                InvoiceDescriptor loaded = InvoiceDescriptor.Load(path);
                Assert.AreEqual(desc.InvoiceNo, loaded.InvoiceNo);
                Assert.AreEqual(Profile.Comfort, loaded.Profile);
            }
            finally
            {
                File.Delete(path);
            }
        } // !TestStoringInvoiceViaFile()


        [TestMethod]
        public void TestStoringInvoiceViaStreams()
        {
            InvoiceDescriptor desc = this._InvoiceProvider.CreateInvoice();

            string path = "output_stream.xml";
            FileStream saveStream = new FileStream(path, FileMode.Create);
            desc.Save(saveStream, ZUGFeRDVersion.Version1, Profile.Comfort);
            saveStream.Close();

            FileStream loadStream = new FileStream(path, FileMode.Open);
            InvoiceDescriptor desc2 = InvoiceDescriptor.Load(loadStream);
            loadStream.Close();

            Assert.AreEqual(desc2.Profile, Profile.Comfort);
            Assert.AreEqual(desc2.Type, InvoiceType.Invoice);


            // try again with a memory stream
            MemoryStream ms = new MemoryStream();
            desc.Save(ms, ZUGFeRDVersion.Version1, Profile.Comfort);

            CollectionAssert.AreEqual(File.ReadAllBytes(path), ms.ToArray());
            InvoiceDescriptor desc3 = InvoiceDescriptor.Load(ms);
            Assert.AreEqual(desc.InvoiceNo, desc3.InvoiceNo);
            Assert.AreEqual(desc.GrandTotalAmount, desc3.GrandTotalAmount);
            Assert.HasCount(desc.TradeLineItems.Count, desc3.TradeLineItems);
        } // !TestStoringInvoiceViaStream()


        /// <summary>
        /// This test ensure that a BIC is created for the debitor account if it specified (in contrary to later versions of ZUGFeRD)
        /// </summary>
        [TestMethod]
        public void TestBICIDForDebitorFinancialInstitution()
        {
            DateTime issueDateTime = DateTime.Today;

            InvoiceDescriptor desc = this._InvoiceProvider.CreateInvoice();
            //PayerSpecifiedDebtorFinancialInstitution
            desc.AddDebitorFinancialAccount("DE02120300000000202051", "MYBIC");

            MemoryStream ms = new MemoryStream();
            desc.Save(ms, ZUGFeRDVersion.Version1, Profile.Comfort);

            ms.Seek(0, SeekOrigin.Begin);
            StreamReader reader = new StreamReader(ms);
            string text = reader.ReadToEnd();

            ms.Seek(0, SeekOrigin.Begin);
            XmlDocument doc = new XmlDocument();
            doc.Load(ms);
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.DocumentElement.OwnerDocument.NameTable);
            nsmgr.AddNamespace("rsm", "urn:ferd:CrossIndustryDocument:invoice:1p0");
            nsmgr.AddNamespace("ram", "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:12");
            nsmgr.AddNamespace("udt", "urn:un:unece:uncefact:data:standard:UnqualifiedDataType:15");

            // no financial instituation shall be present for the debitor            
            XmlNodeList debitorFinancialInstitutions = doc.SelectNodes("//ram:ApplicableSupplyChainTradeSettlement/ram:SpecifiedTradeSettlementPaymentMeans/ram:PayerSpecifiedDebtorFinancialInstitution", nsmgr);
            Assert.AreEqual(debitorFinancialInstitutions.Count, 1);
            Assert.AreEqual(debitorFinancialInstitutions[0].SelectSingleNode("./ram:BICID", nsmgr).InnerText, "MYBIC");
        } // !TestBICIDForDebitorFinancialInstitution()


        /// <summary>
        /// Bank accounts without BIC must not produce an empty BICID or an empty financial institution (issue #37).
        /// </summary>
        [TestMethod]
        public void TestBankAccountsWithoutBICOmitEmptyFinancialInstitution()
        {
            InvoiceDescriptor desc = this._InvoiceProvider.CreateInvoice();
            desc.CreditorBankAccounts.Clear();
            desc.AddCreditorFinancialAccount("DE11500105170000000001", null, name: "No institution");
            desc.AddCreditorFinancialAccount("DE22500105170000000002", "", bankleitzahl: "50010517");
            desc.AddCreditorFinancialAccount("DE33500105170000000003", "INGDDEFFXXX");
            desc.AddDebitorFinancialAccount("DE44500105170000000004", null);

            MemoryStream ms = new MemoryStream();
            desc.Save(ms, ZUGFeRDVersion.Version1, Profile.Comfort);

            ms.Seek(0, SeekOrigin.Begin);
            XmlDocument doc = new XmlDocument();
            doc.Load(ms);
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("ram", "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:12");

            Assert.IsEmpty(doc.SelectNodes("//ram:BICID[normalize-space(.)='']", nsmgr)!);
            XmlNodeList creditorInstitutions = doc.SelectNodes("//ram:PayeeSpecifiedCreditorFinancialInstitution", nsmgr)!;
            Assert.HasCount(2, creditorInstitutions);
            Assert.IsNull(creditorInstitutions[0]!.SelectSingleNode("ram:BICID", nsmgr));
            Assert.AreEqual("50010517", creditorInstitutions[0]!.SelectSingleNode("ram:GermanBankleitzahlID", nsmgr)?.InnerText);
            Assert.AreEqual("INGDDEFFXXX", creditorInstitutions[1]!.SelectSingleNode("ram:BICID", nsmgr)?.InnerText);
            Assert.IsEmpty(doc.SelectNodes("//ram:PayerSpecifiedDebtorFinancialInstitution", nsmgr)!);

            ms.Seek(0, SeekOrigin.Begin);
            InvoiceDescriptor loaded = InvoiceDescriptor.Load(ms);
            Assert.HasCount(3, loaded.CreditorBankAccounts);
            Assert.AreEqual("DE11500105170000000001", loaded.CreditorBankAccounts[0].IBAN);
            Assert.AreEqual("No institution", loaded.CreditorBankAccounts[0].Name);
            Assert.AreEqual("50010517", loaded.CreditorBankAccounts[1].Bankleitzahl);
            Assert.AreEqual("INGDDEFFXXX", loaded.CreditorBankAccounts[2].BIC);
            Assert.HasCount(1, loaded.DebitorBankAccounts);
            Assert.AreEqual("DE44500105170000000004", loaded.DebitorBankAccounts[0].IBAN);
        } // !TestBankAccountsWithoutBICOmitEmptyFinancialInstitution()


        [TestMethod]
        public void TestMissingPropertiesAreNull()
        {
            string path = @"..\..\..\..\demodata\zugferd10\ZUGFeRD_1p0_COMFORT_Einfach.xml";
            path = _makeSurePathIsCrossPlatformCompatible(path);

            var invoiceDescriptor = InvoiceDescriptor.Load(path);

            Assert.IsTrue(invoiceDescriptor.TradeLineItems.TrueForAll(x => x.BillingPeriodStart == null));
            Assert.IsTrue(invoiceDescriptor.TradeLineItems.TrueForAll(x => x.BillingPeriodEnd == null));
        } // !TestMissingPropertiesAreNull()


        [TestMethod]
        public void TestSpecifiedTradePaymentTermsDescription()
        {
            string path = @"..\..\..\..\demodata\zugferd10\ZUGFeRD_1p0_EXTENDED_Warenrechnung.xml";
            path = _makeSurePathIsCrossPlatformCompatible(path);

            InvoiceDescriptor desc = InvoiceDescriptor.Load(path);
            Assert.IsNotNull(desc.GetTradePaymentTerms().First().Description);
            Assert.AreEqual("Bei Zahlung innerhalb 14 Tagen gewähren wir 2,0% Skonto.", desc.GetTradePaymentTerms().First().Description);
        } // !TestSpecifiedTradePaymentTermsDescription()


        [TestMethod]
        public void TestSpecifiedTradePaymentTermsCalculationPercent()
        {
            string path = @"..\..\..\..\demodata\zugferd10\ZUGFeRD_1p0_EXTENDED_Warenrechnung.xml";
            path = _makeSurePathIsCrossPlatformCompatible(path);

            InvoiceDescriptor desc = InvoiceDescriptor.Load(path);

            var x = desc.GetTradePaymentTerms();

            Assert.IsNotNull(desc.GetTradePaymentTerms().First().Percentage);
            Assert.AreEqual(2m, desc.GetTradePaymentTerms().First().Percentage);
        } // !TestSpecifiedTradePaymentTermsCalculationPercent()


        [TestMethod]
        public void TestLineAllowancesAreNotAddedToHeader()
        {
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\ZUGFeRD-invoice-1.0.xml");
            XmlDocument xml = new XmlDocument();
            xml.Load(path);
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xml.NameTable);
            nsmgr.AddNamespace("ram", "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:12");
            foreach (XmlNode settlement in xml.SelectNodes("//ram:IncludedSupplyChainTradeLineItem/ram:SpecifiedSupplyChainTradeSettlement", nsmgr)!)
            {
                XmlElement allowance = xml.CreateElement("ram", "SpecifiedTradeAllowanceCharge", nsmgr.LookupNamespace("ram"));
                allowance.InnerXml = "<ram:ChargeIndicator xmlns:ram=\"" + nsmgr.LookupNamespace("ram") + "\"><udt:Indicator xmlns:udt=\"urn:un:unece:uncefact:data:standard:UnqualifiedDataType:15\">false</udt:Indicator></ram:ChargeIndicator>"
                                   + "<ram:ActualAmount xmlns:ram=\"" + nsmgr.LookupNamespace("ram") + "\" currencyID=\"EUR\">1.00</ram:ActualAmount>"
                                   + "<ram:Reason xmlns:ram=\"" + nsmgr.LookupNamespace("ram") + "\">LINE-LEVEL</ram:Reason>";
                settlement.AppendChild(allowance);
            }

            using MemoryStream stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml.OuterXml));
            InvoiceDescriptor desc = InvoiceDescriptor.Load(stream);

            Assert.HasCount(4, desc.TradeAllowanceCharges);
            Assert.IsTrue(desc.TradeLineItems.Count > 0);
            foreach (TradeLineItem line in desc.TradeLineItems)
            {
                Assert.AreEqual("LINE-LEVEL", line.GetSpecifiedTradeAllowances().Single().Reason);
            }
        } // !TestLineAllowancesAreNotAddedToHeader()


        [TestMethod]
        public void TestExtendedReadsReferencesAndProductDetails()
        {
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\zugferd10\ZUGFeRD_1p0_EXTENDED_Warenrechnung.xml");
            InvoiceDescriptor desc = InvoiceDescriptor.Load(path);

            Assert.AreEqual("A456123", desc.AdditionalReferencedDocuments.Single().ID);
            Assert.AreEqual("8211", desc.ShipToContact?.OrgUnit);
            Assert.AreEqual(2m, desc.TradeAllowanceCharges.First().ChargePercentage);
            Assert.AreEqual(4m, desc.TradeLineItems[1].PackageQuantity);
            Assert.AreEqual(QuantityCodes.XCT, desc.TradeLineItems[1].PackageUnitCode);
            Assert.AreEqual("Verpackungsart", desc.TradeLineItems[1].ApplicableProductCharacteristics.Single().Description);
        } // !TestExtendedReadsReferencesAndProductDetails()


        /// <summary>
        /// The elements read from a 1.0 Extended invoice are written again (issue 43); all of them are Extended only.
        /// </summary>
        [TestMethod]
        public void TestExtendedRoundtripKeepsReferencesAndProductDetails()
        {
            string path = _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\demodata\zugferd10\ZUGFeRD_1p0_EXTENDED_Warenrechnung.xml");
            InvoiceDescriptor desc = InvoiceDescriptor.Load(path);
            desc.TradeLineItems[1].IncludedReferencedProducts.Add(new IncludedReferencedProduct() { Name = "Included", UnitQuantity = 2m, UnitCode = QuantityCodes.C62 });

            using MemoryStream stream = new MemoryStream();
            desc.Save(stream, ZUGFeRDVersion.Version1, Profile.Extended);
            XmlDocument document = new XmlDocument();
            document.Load(stream);
            List<string> errors = _ValidateAgainstSchema(document, _makeSurePathIsCrossPlatformCompatible(@"..\..\..\..\documentation\zugferd10\Schema\ZUGFeRD1p0.xsd"));
            Assert.IsEmpty(errors, String.Join(Environment.NewLine, errors));

            stream.Position = 0;
            InvoiceDescriptor loaded = InvoiceDescriptor.Load(stream);
            AdditionalReferencedDocument reference = loaded.AdditionalReferencedDocuments.Single();
            Assert.AreEqual("A456123", reference.ID);
            Assert.AreEqual(desc.AdditionalReferencedDocuments[0].TypeCode, reference.TypeCode);
            Assert.AreEqual(new DateTime(2013, 8, 2), reference.IssueDateTime);
            Assert.AreEqual("8211", loaded.ShipToContact?.OrgUnit);
            CollectionAssert.AreEqual(desc.TradeAllowanceCharges.Select(a => a.ChargePercentage).ToList(), loaded.TradeAllowanceCharges.Select(a => a.ChargePercentage).ToList());
            CollectionAssert.AreEqual(desc.TradeLineItems.Select(l => l.PackageQuantity).ToList(), loaded.TradeLineItems.Select(l => l.PackageQuantity).ToList());
            Assert.AreEqual(QuantityCodes.XCT, loaded.TradeLineItems[1].PackageUnitCode);
            StringAssert.Contains(document.OuterXml, "<ram:PackageQuantity unitCode=\"CT\">4.0000<");
            ApplicableProductCharacteristic characteristic = loaded.TradeLineItems[1].ApplicableProductCharacteristics.Single();
            Assert.AreEqual("PACKAGING_TYPE", characteristic.TypeCode);
            Assert.AreEqual("Verpackungsart", characteristic.Description);
            Assert.AreEqual("BO", characteristic.Value);
            IncludedReferencedProduct product = loaded.TradeLineItems[1].IncludedReferencedProducts.Single();
            Assert.AreEqual("Included", product.Name);
            Assert.AreEqual(2m, product.UnitQuantity);

            stream.SetLength(0);
            desc.Save(stream, ZUGFeRDVersion.Version1, Profile.Comfort);
            string comfort = System.Text.Encoding.UTF8.GetString(stream.ToArray());
            foreach (string element in new[] { "PackageQuantity", "ApplicableProductCharacteristic", "IncludedReferencedProduct" })
            {
                Assert.DoesNotContain(element, comfort);
            }
        } // !TestExtendedRoundtripKeepsReferencesAndProductDetails()
    }
}
