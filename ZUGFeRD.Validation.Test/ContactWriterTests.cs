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
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using ZUGFeRD.PDF;

namespace ZUGFeRD.Validation.Test;

[TestClass]
public sealed class ContactWriterTests
{
    private static readonly XNamespace Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";

    [TestMethod]
    [DataRow(Profile.Comfort, true, "CII-SR-465")]
    [DataRow(Profile.Extended, true, "CII-SR-465")]
    [DataRow(Profile.Comfort, false, "CII-SR-466")]
    [DataRow(Profile.Extended, false, "CII-SR-466")]
    public void CombinedSellerOrBuyerContactPassesPublishedRules(Profile profile, bool seller, string rule)
    {
        var invoice = CreateInvoice();
        using var xml = new MemoryStream();
        invoice.Save(xml, ZUGFeRDVersion.Version252, profile, ZUGFeRDFormats.CII);
        xml.Position = 0;
        var result = SchematronValidator.Validate(xml);
        Assert.IsFalse(result.Findings.Any(f => f.Id == rule), string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
        Assert.IsTrue(result.IsValid, string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
        xml.Position = 0;
        var contact = XDocument.Load(xml).Descendants(Ram + (seller ? "SellerTradeParty" : "BuyerTradeParty")).Single().Element(Ram + "DefinedTradeContact")!;
        Assert.AreEqual("Person, Department", contact.Element(Ram + "PersonName")!.Value);
        Assert.IsNull(contact.Element(Ram + "DepartmentName"));
        Assert.AreEqual("Person", seller ? invoice.SellerContact.Name : invoice.BuyerContact.Name);
        Assert.AreEqual("Department", seller ? invoice.SellerContact.OrgUnit : invoice.BuyerContact.OrgUnit);
    }

    [TestMethod]
    [DataRow("Person", "", "PersonName", "Person")]
    [DataRow("", "Department", "DepartmentName", "Department")]
    public void StandaloneContactValueKeepsItsOriginalElement(string name, string department, string element, string expected)
    {
        var invoice = CreateInvoice();
        invoice.SetSellerContact(name, department);
        invoice.SetBuyerContact(name, department);
        using var xml = new MemoryStream();
        invoice.Save(xml, ZUGFeRDVersion.Version252, Profile.Comfort, ZUGFeRDFormats.CII);
        xml.Position = 0;
        var document = XDocument.Load(xml);
        foreach (string party in new[] { "SellerTradeParty", "BuyerTradeParty" })
        {
            var contact = document.Descendants(Ram + party).Single().Element(Ram + "DefinedTradeContact")!;
            Assert.AreEqual(expected, contact.Element(Ram + element)!.Value);
            Assert.HasCount(1, contact.Elements());
        }
    }

    [TestMethod]
    [DataRow(ZUGFeRDVersion.Version23, Profile.Comfort)]
    [DataRow(ZUGFeRDVersion.Version23, Profile.Extended)]
    [DataRow(ZUGFeRDVersion.Version252, Profile.XRechnung)]
    public void OtherTargetsKeepSeparateContactValues(ZUGFeRDVersion version, Profile profile)
    {
        var invoice = CreateInvoice();
        using var xml = new MemoryStream();
        invoice.Save(xml, version, profile, ZUGFeRDFormats.CII);
        xml.Position = 0;
        var document = XDocument.Load(xml);
        foreach (string party in new[] { "SellerTradeParty", "BuyerTradeParty" })
        {
            var contact = document.Descendants(Ram + party).Single().Element(Ram + "DefinedTradeContact")!;
            Assert.AreEqual("Person", contact.Element(Ram + "PersonName")!.Value);
            Assert.AreEqual("Department", contact.Element(Ram + "DepartmentName")!.Value);
        }
    }

    [TestMethod]
    public void OtherPartiesAndManufacturersKeepSeparateContacts()
    {
        var invoice = CreateInvoice();
        invoice.ShipTo = new Party { Name = "Ship-to", Country = CountryCodes.DE };
        invoice.ShipToContact = new Contact { Name = "Person", OrgUnit = "Department" };
        var manufacturer = new ManufacturerParty { Name = "Manufacturer" };
        manufacturer.Contacts.Add(new Contact { Name = "Person", OrgUnit = "Department" });
        invoice.TradeLineItems[0].Manufacturer = manufacturer;
        using var xml = new MemoryStream();
        invoice.Save(xml, ZUGFeRDVersion.Version252, Profile.Extended, ZUGFeRDFormats.CII);
        xml.Position = 0;
        var document = XDocument.Load(xml);
        foreach (string party in new[] { "ShipToTradeParty", "ManufacturerTradeParty" })
        {
            var contact = document.Descendants(Ram + party).Single().Element(Ram + "DefinedTradeContact")!;
            Assert.AreEqual("Person", contact.Element(Ram + "PersonName")!.Value);
            Assert.AreEqual("Department", contact.Element(Ram + "DepartmentName")!.Value);
        }
    }

    [TestMethod]
    [DataRow(Profile.Minimum)]
    [DataRow(Profile.BasicWL)]
    [DataRow(Profile.Basic)]
    [DataRow(Profile.Comfort)]
    [DataRow(Profile.Extended)]
    public async Task OriginalXmlExtractedFromVerifiedPdfPassesOfficialSchematron(Profile profile)
    {
        string? executable = Environment.GetEnvironmentVariable("VERAPDF_EXECUTABLE");
        if (string.IsNullOrEmpty(executable)) Assert.Inconclusive("Set VERAPDF_EXECUTABLE for real PDF/A and extracted-XML validation.");
        string fixture = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../documentation/zugferd252de/Beispiele/2. BASIC/B01_Einfach/B01_01_Einfach_fx.pdf"));
        using var source = File.OpenRead(fixture);
        using var output = new MemoryStream();
        await InvoicePdfProcessor.SaveToPdfA3Async(output, ZUGFeRDVersion.Version252, profile, ZUGFeRDFormats.CII,
            source, CreateInvoice(), new VeraPdfA3Verifier(executable!));
        output.Position = 0;
        using var pdf = PdfReader.Open(output, PdfDocumentOpenMode.Import);
        byte[] bytes = EmbeddedInvoiceXml(pdf, "factur-x.xml", profile is Profile.Minimum or Profile.BasicWL ? "/Data" : "/Alternative");
        using var originalXml = new MemoryStream(bytes, false);
        var result = SchematronValidator.Validate(originalXml);
        Assert.IsTrue(result.IsValid, string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
        string? artifacts = Environment.GetEnvironmentVariable("PDFA_TEST_ARTIFACTS");
        if (!string.IsNullOrEmpty(artifacts))
        {
            Directory.CreateDirectory(artifacts);
            File.WriteAllBytes(Path.Combine(artifacts, "validated-" + profile + ".pdf"), output.ToArray());
            File.WriteAllBytes(Path.Combine(artifacts, "validated-" + profile + ".xml"), bytes);
        }
    }

    [TestMethod]
    [DataRow("SellerTradeParty", "CII-SR-465")]
    [DataRow("BuyerTradeParty", "CII-SR-466")]
    public void CallerSuppliedDuplicateContactStillFailsPublishedRule(string party, string rule)
    {
        using var xml = new MemoryStream();
        CreateInvoice().Save(xml, ZUGFeRDVersion.Version252, Profile.Comfort, ZUGFeRDFormats.CII);
        xml.Position = 0;
        var document = XDocument.Load(xml);
        document.Descendants(Ram + party).Single().Element(Ram + "DefinedTradeContact")!.Add(new XElement(Ram + "DepartmentName", "Duplicate"));
        using var invalid = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
        var result = SchematronValidator.Validate(invalid);
        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Findings.Any(f => f.Id == rule));
    }

    /// <summary>Returns the decoded bytes of the named embedded file after checking its AFRelationship.</summary>
    internal static byte[] EmbeddedInvoiceXml(PdfDocument pdf, string filename, string relationship)
    {
        var names = pdf.Internals.Catalog.Elements.GetDictionary("/Names")!.Elements.GetDictionary("/EmbeddedFiles")!.Elements.GetArray("/Names")!;
        int index = Enumerable.Range(0, names.Elements.Count / 2).Single(i => names.Elements.GetString(2 * i) == filename);
        var file = (PdfDictionary)((PdfReference)names.Elements[2 * index + 1]).Value;
        Assert.AreEqual(relationship, file.Elements.GetName("/AFRelationship"));
        return file.Elements.GetDictionary("/EF")!.Elements.GetDictionary("/F")!.Stream.UnfilteredValue;
    }

    internal static InvoiceDescriptor CreateInvoice()
    {
        var invoice = new ZUGFeRD.PDF.Test.InvoiceProvider().CreateInvoice();
        invoice.SetSellerContact("Person", "Department", "seller@example.test", "+49 1234 5678");
        invoice.SetBuyerContact("Person", "Department", "buyer@example.test", "+49 1234 5678");
        return invoice;
    }
}
