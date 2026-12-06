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
            Assert.AreEqual(source.SelectNodes("//ram:IncludedSupplyChainTradeLineItem", namespaces)!.Count, invoice.TradeLineItems.Count);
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
    }
}
