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
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ZUGFeRD.Test
{
    [TestClass]
    public class ManufacturerPartyTests : TestBase
    {
        private const string Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        private const string ManufacturerXml = """
            <ram:ManufacturerTradeParty xmlns:ram="urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100">
              <ram:ID schemeID="local">first</ram:ID><ram:ID>second</ram:ID>
              <ram:GlobalID schemeID="0088">global-first</ram:GlobalID><ram:GlobalID schemeID="0060">global-second</ram:GlobalID>
              <ram:Name>Maker</ram:Name><ram:RoleCode>MF</ram:RoleCode><ram:Description>Legal description</ram:Description>
              <ram:SpecifiedLegalOrganization><ram:ID schemeID="0088">legal</ram:ID><ram:TradingBusinessName>Maker trading</ram:TradingBusinessName></ram:SpecifiedLegalOrganization>
              <ram:DefinedTradeContact><ram:PersonName>First contact</ram:PersonName><ram:DepartmentName>Sales</ram:DepartmentName><ram:TypeCode>IC</ram:TypeCode><ram:TelephoneUniversalCommunication><ram:CompleteNumber>123</ram:CompleteNumber></ram:TelephoneUniversalCommunication><ram:FaxUniversalCommunication><ram:CompleteNumber>456</ram:CompleteNumber></ram:FaxUniversalCommunication><ram:EmailURIUniversalCommunication><ram:URIID>first@example.test</ram:URIID></ram:EmailURIUniversalCommunication></ram:DefinedTradeContact>
              <ram:DefinedTradeContact><ram:TypeCode>PD</ram:TypeCode></ram:DefinedTradeContact>
              <ram:PostalTradeAddress><ram:PostcodeCode>12345</ram:PostcodeCode><ram:LineOne>Factory</ram:LineOne><ram:LineTwo>Building 2</ram:LineTwo><ram:LineThree>Gate 3</ram:LineThree><ram:CityName>Berlin</ram:CityName><ram:CountryID>DE</ram:CountryID><ram:CountrySubDivisionName>Berlin</ram:CountrySubDivisionName></ram:PostalTradeAddress>
              <ram:URIUniversalCommunication><ram:URIID schemeID="EM">maker@example.test</ram:URIID></ram:URIUniversalCommunication>
              <ram:SpecifiedTaxRegistration><ram:ID schemeID="VA">DE123</ram:ID></ram:SpecifiedTaxRegistration><ram:SpecifiedTaxRegistration><ram:ID schemeID="FC">local-tax</ram:ID></ram:SpecifiedTaxRegistration>
            </ram:ManufacturerTradeParty>
            """;

        [TestMethod]
        [DataRow("tax registrations")]
        [DataRow("postcode")]
        [DataRow("street")]
        [DataRow("street2")]
        [DataRow("line3")]
        [DataRow("city")]
        [DataRow("subdivision")]
        public void InvalidManufacturerIsRejectedBeforeWriting(string invalidField)
        {
            var invoice = new InvoiceProvider().CreateInvoice();
            var party = new ManufacturerParty { Name = "Maker" };
            switch (invalidField)
            {
                case "tax registrations":
                    for (int i = 0; i < 3; i++)
                        party.TaxRegistrations.Add(new TaxRegistration { No = "tax" + i, SchemeID = TaxRegistrationSchemeID.FC });
                    break;
                case "postcode": party.Postcode = "12345"; break;
                case "street": party.Street = "Factory"; break;
                case "street2": party.Street2 = "Building 2"; break;
                case "line3": party.AddressLine3 = "Gate 3"; break;
                case "city": party.City = "Berlin"; break;
                case "subdivision": party.CountrySubdivisionName = "Berlin"; break;
            }
            invoice.TradeLineItems[0].Manufacturer = party;
            using var stream = new MemoryStream();
            byte[] marker = new byte[] { 1, 2, 3 };
            stream.Write(marker);
            stream.Position = 0;
            Assert.ThrowsExactly<MissingDataException>(() => invoice.Save(stream, ZUGFeRDVersion.Version252, Profile.Extended));
            CollectionAssert.AreEqual(marker, stream.ToArray());
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllBytes(path, marker);
                Assert.ThrowsExactly<MissingDataException>(() => invoice.Save(path, ZUGFeRDVersion.Version252, Profile.Extended));
                CollectionAssert.AreEqual(marker, File.ReadAllBytes(path));
            }
            finally { File.Delete(path); }
        }

        [TestMethod]
        [DataRow(true, true)]
        [DataRow(false, true)]
        [DataRow(true, false)]
        [DataRow(false, false)]
        public void LoadAndSaveManufacturerPreservesAllAnnexFields(bool withContactAndAddress, bool editFirstID)
        {
            var invoice = new InvoiceProvider().CreateInvoice();
            using var seed = new MemoryStream();
            invoice.Save(seed, ZUGFeRDVersion.Version252, Profile.Extended);
            var document = new XmlDocument();
            document.Load(seed);
            var ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("ram", Ram);
            var manufacturer = new XmlDocument();
            manufacturer.LoadXml(ManufacturerXml);
            if (!withContactAndAddress)
            {
                foreach (XmlNode node in manufacturer.SelectNodes("//ram:DefinedTradeContact | //ram:PostalTradeAddress", ns)!)
                    node.ParentNode!.RemoveChild(node);
            }
            document.SelectSingleNode("//ram:SpecifiedTradeProduct", ns)!.AppendChild(document.ImportNode(manufacturer.DocumentElement!, true));
            string schema = Path.Combine("..", "..", "..", "..", "documentation", "zugferd252de", "Schema", "4_Factur-X_1.09.2_EXTENDED", "Factur-X_1.09.2_EXTENDED.xsd");
            Assert.IsEmpty(_ValidateAgainstSchema(document, schema));
            using var input = new MemoryStream();
            document.Save(input);
            var loaded = InvoiceDescriptor.Load(input);
            var party = loaded.TradeLineItems[0].Manufacturer;
            Assert.AreEqual("first", party.ID.ID);
            Assert.AreEqual("second", party.AdditionalIDs.Single().ID);
            Assert.AreEqual("global-second", party.AdditionalGlobalIDs.Single().ID);
            Assert.AreEqual("MF", party.RoleCode);
            Assert.HasCount(withContactAndAddress ? 2 : 0, party.Contacts);
            if (withContactAndAddress) Assert.AreEqual("IC", party.Contacts[0].TypeCode);
            Assert.AreEqual("maker@example.test", party.ElectronicAddress.Address);
            Assert.HasCount(2, party.TaxRegistrations);
            if (editFirstID)
            {
                party.ID.ID = "edited";
                manufacturer.SelectSingleNode("/ram:ManufacturerTradeParty/ram:ID", ns)!.InnerText = "edited";
            }
            else
            {
                party.Name = "Renamed maker";
                manufacturer.SelectSingleNode("/ram:ManufacturerTradeParty/ram:Name", ns)!.InnerText = "Renamed maker";
            }
            using var output = new MemoryStream();
            loaded.Save(output, ZUGFeRDVersion.Version252, Profile.Extended);
            var actual = new XmlDocument();
            actual.Load(output);
            Assert.IsEmpty(_ValidateAgainstSchema(actual, schema));
            Assert.IsTrue(XNode.DeepEquals(XElement.Parse(manufacturer.DocumentElement!.OuterXml), XElement.Parse(actual.SelectSingleNode("//ram:ManufacturerTradeParty", ns)!.OuterXml)));
        }
    }
}
