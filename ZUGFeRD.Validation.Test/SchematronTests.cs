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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ZUGFeRD.Validation;

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

namespace ZUGFeRD.Validation.Test;

[TestClass]
public class SchematronTests
{
    [TestMethod]
    public void PublishedSamplesPassAllFiveProfiles()
    {
        var root = SampleRoot;
        var count = 0;
        var warnings = 0;
        foreach (var file in Directory.EnumerateFiles(root, "*.xml", SearchOption.AllDirectories))
        {
            if (file.Contains("XRECHNUNG")) continue;
            using var xml = File.OpenRead(file);
            var result = SchematronValidator.Validate(xml);
            Assert.IsTrue(result.IsValid, file + " " + string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
            warnings += result.Findings.Count(f => f.Severity == SchematronSeverity.Warning);
            count++;
        }
        Assert.AreEqual(57, count);
        Assert.AreEqual(2, warnings);
    }

    [TestMethod]
    public void PublishedVersion26SamplesPassAllFiveProfiles()
    {
        var count = 0;
        foreach (var file in Directory.EnumerateFiles(SampleRoot26, "*.xml", SearchOption.AllDirectories))
        {
            if (file.Contains("XRECHNUNG")) continue;
            using var xml = File.OpenRead(file);
            var result = SchematronValidator.Validate(xml, ZUGFeRDVersion.Version26);
            Assert.IsTrue(result.IsValid, file + " " + string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
            Assert.AreEqual(ZUGFeRDVersion.Version26, result.Version);
            count++;
        }
        Assert.AreEqual(61, count);
    }

    [TestMethod]
    [DataRow(Profile.Minimum)]
    [DataRow(Profile.BasicWL)]
    [DataRow(Profile.Basic)]
    [DataRow(Profile.Comfort)]
    [DataRow(Profile.Extended)]
    public void Version26WriterOutputPassesOfficialRules(Profile profile)
    {
        using var xml = new MemoryStream();
        ContactWriterTests.CreateInvoice().Save(xml, ZUGFeRDVersion.Version26, profile, ZUGFeRDFormats.CII);
        xml.Position = 0;
        var result = SchematronValidator.Validate(xml, ZUGFeRDVersion.Version26, profile);
        Assert.IsTrue(result.IsValid, string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
    }

    [TestMethod]
    [DataRow(ZUGFeRDVersion.Version252, Profile.BasicWL)]
    [DataRow(ZUGFeRDVersion.Version252, Profile.Basic)]
    [DataRow(ZUGFeRDVersion.Version252, Profile.Comfort)]
    [DataRow(ZUGFeRDVersion.Version26, Profile.Basic)]
    [DataRow(ZUGFeRDVersion.Version26, Profile.Comfort)]
    public void PaymentTermsAsFreeTextPassOfficialRules(ZUGFeRDVersion version, Profile profile)
    {
        InvoiceDescriptor invoice = ContactWriterTests.CreateInvoice();
        invoice.AddTradePaymentTerms(null, null, PaymentTermsType.Skonto, 14, 2m, 252.94m);
        invoice.AddTradePaymentTerms(null, null, PaymentTermsType.Verzug, 30, 5m);
        using var xml = new MemoryStream();
        invoice.Save(xml, version, profile, ZUGFeRDFormats.CII);
        StringAssert.Contains(System.Text.Encoding.UTF8.GetString(xml.ToArray()), "Skonto: 14 Tage, 2.00 Prozent, Basisbetrag 252.94\nVerzug: 30 Tage, 5.00 Prozent</ram:Description>");
        xml.Position = 0;
        var result = SchematronValidator.Validate(xml, version, profile);
        Assert.IsTrue(result.IsValid, string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
    }

    [TestMethod]
    [DataRow(ZUGFeRDVersion.Version252, true)]
    [DataRow(ZUGFeRDVersion.Version26, false)]
    public void VersionSelectsItsOwnRules(ZUGFeRDVersion version, bool fails)
    {
        // BR-CO-09: Factur-X 1.10.0 added the VAT prefix SS (South Sudan); 1.09.2 rejects it.
        var document = System.Xml.Linq.XDocument.Load(Path.Combine(SampleRoot26, "0. MINIMUM_nicht-mehr-unterstuetzt/MINIMUM_Rechnung/MINIMUM_Rechnung.xml"));
        System.Xml.Linq.XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        document.Descendants(ram + "ID").Single(e => (string?)e.Attribute("schemeID") == "VA").Value = "SS123456788";
        using var xml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
        var result = SchematronValidator.Validate(xml, version);
        Assert.AreEqual(fails, result.Findings.Any(f => f.Id == "BR-CO-09"));
        Assert.AreEqual(!fails, result.IsValid);
    }

    [TestMethod]
    [DataRow("9", true)]
    [DataRow("9.01", false)]
    [DataRow("11", false)]
    [DataRow("11.01", true)]
    public void BrZ08UsesPublishedAsymmetricOneEuroBoundary(string basis, bool fails)
    {
        var xml = $"""
            <rsm:CrossIndustryInvoice xmlns:rsm="urn:un:unece:uncefact:data:standard:CrossIndustryInvoice:100"
              xmlns:ram="urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100">
              <rsm:ExchangedDocumentContext><ram:GuidelineSpecifiedDocumentContextParameter><ram:ID>urn:cen.eu:en16931:2017</ram:ID></ram:GuidelineSpecifiedDocumentContextParameter></rsm:ExchangedDocumentContext>
              <rsm:SupplyChainTradeTransaction>
                <ram:IncludedSupplyChainTradeLineItem><ram:SpecifiedLineTradeSettlement><ram:ApplicableTradeTax><ram:CategoryCode>Z</ram:CategoryCode></ram:ApplicableTradeTax><ram:SpecifiedTradeSettlementLineMonetarySummation><ram:LineTotalAmount>10</ram:LineTotalAmount></ram:SpecifiedTradeSettlementLineMonetarySummation></ram:SpecifiedLineTradeSettlement></ram:IncludedSupplyChainTradeLineItem>
                <ram:ApplicableHeaderTradeSettlement><ram:ApplicableTradeTax><ram:BasisAmount>{basis}</ram:BasisAmount><ram:CategoryCode>Z</ram:CategoryCode></ram:ApplicableTradeTax></ram:ApplicableHeaderTradeSettlement>
              </rsm:SupplyChainTradeTransaction>
            </rsm:CrossIndustryInvoice>
            """;
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml));
        var result = SchematronValidator.Validate(stream);
        Assert.AreEqual(fails, result.Findings.Any(f => f.Id == "BR-Z-08"));
        if (fails)
        {
            var finding = result.Findings.Single(f => f.Id == "BR-Z-08");
            Assert.AreEqual(SchematronSeverity.Error, finding.Severity);
            Assert.IsFalse(string.IsNullOrWhiteSpace(finding.Location));
            Assert.IsFalse(string.IsNullOrWhiteSpace(finding.Test));
            StringAssert.Contains(finding.Message, "BR-Z-08");
            Assert.IsFalse(result.IsValid);
        }
    }

    [TestMethod]
    [DataRow("X10_Kleinunternehmer_ohneUStId/X10_01_Kleinunternehmer_ohneUStId.xml")]
    [DataRow("X15_steuerfreie_Innergemeinschaftliche_Lieferung/X15_01_steuerfreie_Innergemeinschaftliche_Lieferung.xml")]
    public void WarningDoesNotInvalidatePublishedInvoice(string sample)
    {
        using var xml = File.OpenRead(Path.Combine(SampleRoot, "4. EXTENDED", sample));
        var result = SchematronValidator.Validate(xml);
        Assert.IsTrue(result.IsValid);
        var warning = result.Findings.Single(f => f.Id == "BR-FXEXT-E-08rev");
        Assert.AreEqual("warning", warning.Flag);
        Assert.AreEqual(SchematronSeverity.Warning, warning.Severity);
        Assert.IsTrue(xml.CanRead);
    }

    [TestMethod]
    [DataRow(TaxTypes.ENV, true)]
    [DataRow(TaxTypes.VAT, false)] // not in the EXTENDED 5153 subset
    public void ChargeReasonTaxTypeCodeIsCheckedAgainstTheTaxTypeList(TaxTypes taxType, bool valid)
    {
        // X07 header charge without its UNTDID 7161 code, so the tax type is written instead
        var document = System.Xml.Linq.XDocument.Load(Path.Combine(SampleRoot26, "4. EXTENDED/X07_Fremdwaehrung/X07_01_Fremdwaehrung.xml"));
        System.Xml.Linq.XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        document.Descendants(ram + "ReasonCode").Single(e => e.Value == "ABK").Remove();
        using var source = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
        var invoice = InvoiceDescriptor.Load(source);
        invoice.GetTradeCharges().Single().ReasonTaxTypeCode = taxType;
        using var xml = new MemoryStream();
        invoice.Save(xml, ZUGFeRDVersion.Version26, Profile.Extended, ZUGFeRDFormats.CII);
        xml.Position = 0;
        var result = SchematronValidator.Validate(xml, ZUGFeRDVersion.Version26, Profile.Extended);
        Assert.AreEqual(valid, result.IsValid, string.Join(";", result.Findings.Select(f => f.Id + ":" + f.Message)));
        Assert.AreEqual(!valid, result.Findings.Any(f => f.Id == "FX-SCH-A-000390"));
    }

    [TestMethod]
    public void MissingRequiredInvoiceIdFailsOfficialMinimumRule()
    {
        var document = System.Xml.Linq.XDocument.Load(Path.Combine(SampleRoot, "0. MINIMUM/MINIMUM_Rechnung/MINIMUM_Rechnung.xml"));
        System.Xml.Linq.XNamespace rsm = "urn:un:unece:uncefact:data:standard:CrossIndustryInvoice:100";
        System.Xml.Linq.XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        document.Root!.Element(rsm + "ExchangedDocument")!.Element(ram + "ID")!.Remove();
        using var xml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
        var result = SchematronValidator.Validate(xml);
        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Findings.Any(f => f.Id == "BR-02"));
    }

    [TestMethod]
    public void RejectsUnsupportedSyntaxVersionAndProfile()
    {
        using var ubl = new MemoryStream("<Invoice xmlns='urn:oasis:names:specification:ubl:schema:xsd:Invoice-2'/>"u8.ToArray());
        Assert.ThrowsExactly<NotSupportedException>(() => SchematronValidator.Validate(ubl));
        using var minimum = File.OpenRead(Path.Combine(SampleRoot, "0. MINIMUM/MINIMUM_Rechnung/MINIMUM_Rechnung.xml"));
        Assert.ThrowsExactly<ArgumentException>(() => SchematronValidator.Validate(minimum, profile: Profile.Extended));
        Assert.ThrowsExactly<NotSupportedException>(() => SchematronValidator.Validate(minimum, ZUGFeRDVersion.Version23));
        var error = Assert.ThrowsExactly<ArgumentNullException>(() => SchematronValidator.Validate(null!));
        Assert.AreEqual("xml", error.ParamName);
    }

    [TestMethod]
    public void DtdAndMalformedXmlNeverReturnValid()
    {
        using var dtd = new MemoryStream("<!DOCTYPE invoice [<!ELEMENT invoice EMPTY>]><invoice/>"u8.ToArray());
        Assert.ThrowsExactly<System.Xml.XmlException>(() => SchematronValidator.Validate(dtd));
        using var malformed = new MemoryStream("<invoice>"u8.ToArray());
        Assert.ThrowsExactly<System.Xml.XmlException>(() => SchematronValidator.Validate(malformed));
    }

    [TestMethod]
    public void ReportsUnusedOptionalFieldsWithoutInvalidatingInvoice()
    {
        var document = System.Xml.Linq.XDocument.Load(Path.Combine(SampleRoot, "0. MINIMUM/MINIMUM_Rechnung/MINIMUM_Rechnung.xml"));
        System.Xml.Linq.XNamespace rsm = "urn:un:unece:uncefact:data:standard:CrossIndustryInvoice:100";
        System.Xml.Linq.XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        document.Root!.Element(rsm + "ExchangedDocument")!.Element(ram + "ID")!.SetAttributeValue("schemeID", "unused");
        using var xml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
        var result = SchematronValidator.Validate(xml);
        Assert.IsTrue(result.IsValid);
        Assert.IsTrue(result.Findings.Any(f => f.IsReport && f.Severity == SchematronSeverity.Information && f.Test == "@schemeID"));
    }

    [TestMethod]
    public void RejectsXRechnungAndDuplicateBt24()
    {
        using var xrechnung = File.OpenRead(Directory.EnumerateFiles(Path.Combine(SampleRoot, "5. XRECHNUNG"), "*.xml", SearchOption.AllDirectories).First());
        Assert.ThrowsExactly<NotSupportedException>(() => SchematronValidator.Validate(xrechnung));
        var document = System.Xml.Linq.XDocument.Load(Path.Combine(SampleRoot, "0. MINIMUM/MINIMUM_Rechnung/MINIMUM_Rechnung.xml"));
        System.Xml.Linq.XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        var guideline = document.Descendants(ram + "GuidelineSpecifiedDocumentContextParameter").Single();
        guideline.Add(new System.Xml.Linq.XElement(ram + "ID", "urn:factur-x.eu:1p0:minimum"));
        using var xml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
        Assert.ThrowsExactly<NotSupportedException>(() => SchematronValidator.Validate(xml));
    }

    [TestMethod]
    public void EmbeddedCodeListsRejectUnknownCurrencyInEveryProfile()
    {
        System.Xml.Linq.XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        foreach (var directory in Directory.EnumerateDirectories(SampleRoot).Where(d => !d.Contains("XRECHNUNG")))
        {
            var sample = Directory.EnumerateFiles(directory, "*.xml", SearchOption.AllDirectories).First();
            var document = System.Xml.Linq.XDocument.Load(sample);
            foreach (var currency in document.Descendants(ram + "InvoiceCurrencyCode")) currency.Value = "QQQ";
            using var xml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
            var result = SchematronValidator.Validate(xml);
            Assert.IsFalse(result.IsValid, sample);
            Assert.IsTrue(result.Findings.Any(f => f.Severity == SchematronSeverity.Error && f.Test.Contains("codedb.xml")), sample);
        }
    }

    [TestMethod]
    public void RuleEngineFailureThrowsInsteadOfReturningAValidResult()
    {
        var sample = Directory.EnumerateFiles(Path.Combine(SampleRoot, "3. EN16931"), "*.xml", SearchOption.AllDirectories).First();
        var document = System.Xml.Linq.XDocument.Load(sample);
        System.Xml.Linq.XNamespace ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
        document.Descendants(ram + "LineTotalAmount").First().Value = "invalid-decimal";
        using var xml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.ToString()));
        Assert.Throws<Saxon.Api.SaxonApiException>(() => SchematronValidator.Validate(xml));
    }

    private static string SampleRoot => Path.GetFullPath("../../../../documentation/zugferd252de/Beispiele", AppContext.BaseDirectory);
    private static string SampleRoot26 => Path.GetFullPath("../../../../documentation/zugferd26de/Beispiele", AppContext.BaseDirectory);
}
