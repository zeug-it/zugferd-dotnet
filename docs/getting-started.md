# Introduction

The ZUGFeRD library allows to create XML files as required by German electronic invoice initiative ZUGFeRD as well invoices in the successor Factur-X. One special profile of Factur-X is the German XRechnung format.

The library is meant to be as simple as possible, however it is not straight forward to use as the resulting XML file contains a complete invoice in XML format. Please take a look at the ZUGFeRD-Test project to find sample creation code. This code creates the same XML file as shipped with the ZUGFeRD information package.



# Consulting/ Commercial Support

*Auf Deutsch:* Falls Sie kommerzielle Unterstützung bei der Umsetzung von ZUGFeRD/ XRechnung in Ihrem Unternehmen benötigen, schreiben Sie mir gerne an stephan@s2-industries.com



*In English* In case you need consulting or commercial support for implementing ZUGFeRD/ XRechnung/ Factur-X in your company, please send an email to stephan@s2-industries.com



# Relationship between the different standards

Since there are a lot of terms and standards around electronic invoices, I'd like to lay out my understanding:



- ZUGFeRD was developed by a German initiative as a standard for electronic invoices (https://www.ferd-net.de/).

- ZUGFeRD 2.1 is identical to the German/French cooperation Factur-X (ZUGFeRD 2.1 = Factur-X 1.0) (https://www.ferd-net.de/en/standards/zugferd/factur-x).

- The standard Factur-X 1.0 (respectively ZUGFeRD 2.1) is conform with the European norm EN 16931.

- EN 16931 in turn is based on worldwide UN/CEFACT standard 'Cross Industry Invoice' (CII).

- XRechnung as another German standard is a subset of EN 16931. It is defined by another party called KoSIT (https://www.xoev.de/). It comes with its own validation rules (https://xeinkauf.de/dokumente/).

- This means that both Factur-X 1.0 (respectively ZUGFeRD 2.1) and XRechnung are conform with EN 16931. This does not automatically result that those invoices are per se identical.

- To achieve compatibility, ZUGFeRD 2.1.1 introduced a XRechnung reference profile to guarantee compatibility between the two sister formats.



# License

Subject to the Apache license http://www.apache.org/licenses/LICENSE-2.0.html



# Installation

Just use nuget or Visual Studio Package Manager and download 'ZeugIT.ZUGFeRD'.



You can find more information about the nuget package here:



[![NuGet](https://img.shields.io/nuget/vpre/ZeugIT.ZUGFeRD?color=blue)](https://www.nuget.org/packages/ZeugIT.ZUGFeRD/)



https://www.nuget.org/packages/ZeugIT.ZUGFeRD/



# Building on your own

Build with the .NET 10 SDK. The solution file is `zugferd-dotnet.slnx` in the repository root. The test projects target .NET 8; when only the .NET 10 runtime is installed, set `DOTNET_ROLL_FORWARD=Major` for the test commands.

```bash
dotnet build zugferd-dotnet.slnx
dotnet test ZUGFeRD.Test/ZUGFeRD.Test.csproj
```

The tests show good cases on how to use the library.



# Step-by-step guide for creating invoices

Central class for users is class `InvoiceDescriptor`.

This class does not only allow to read and set all ZUGFeRD attributes and structures but also allows to load and save ZUGFeRD files.



However, the standard has become quite large during the recent years. So it is worthwhile to go through the creation process step by step.



## Creating an invoice



```csharp

InvoiceDescriptor desc = InvoiceDescriptor.CreateInvoice("471102", new DateTime(2013, 6, 5), CurrencyCodes.EUR, "GE2020211-471102");

desc.Name = "WARENRECHNUNG";

desc.ReferenceOrderNo = "AB-312";

desc.AddNote("Rechnung gemäß Bestellung Nr. 2013-471331 vom 01.03.2013.");

desc.AddNote("Es bestehen Rabatt- und Bonusvereinbarungen.", SubjectCodes.AAK);

desc.SetBuyer("Kunden Mitte AG", "69876", "Frankfurt", "Kundenstraße 15", CountryCodes.DE, "88", new GlobalID(GlobalIDSchemeIdentifiers.GLN, "4000001123452"));

desc.AddBuyerTaxRegistration("DE234567890", TaxRegistrationSchemeID.VA);

desc.SetBuyerContact("Hans Muster");

desc.SetSeller("Lieferant GmbH", "80333", "München", "Lieferantenstraße 20", CountryCodes.DE, "88", new GlobalID(GlobalIDSchemeIdentifiers.GLN, "4000001123452"));

desc.AddSellerTaxRegistration("201/113/40209", TaxRegistrationSchemeID.FC);

desc.AddSellerTaxRegistration("DE123456789", TaxRegistrationSchemeID.VA);

desc.SetBuyerOrderReferenceDocument("2013-471331", new DateTime(2013, 03, 01));

desc.SetDeliveryNoteReferenceDocument("2013-51111", new DateTime(2013, 6, 3));

desc.ActualDeliveryDate = new DateTime(2013, 6, 3);

desc.SetTotals(202.76m, 5.80m, 14.73m, 193.83m, 21.31m, 215.14m, 50.0m, 165.14m);

desc.AddApplicableTradeTax(129.37m, 7m, TaxTypes.VAT, TaxCategoryCodes.S);

desc.AddApplicableTradeTax(64.46m, 19m, TaxTypes.VAT, TaxCategoryCodes.S);

desc.AddLogisticsServiceCharge(5.80m, "Versandkosten", TaxTypes.VAT, TaxCategoryCodes.S, 7m);

desc.AddTradePaymentTerms("Zahlbar innerhalb 30 Tagen netto bis 04.04.2018", new DateTime(2018, 4, 4));

desc.AddTradePaymentTerms("3% Skonto innerhalb 10 Tagen bis 15.03.2018", new DateTime(2018, 3, 15), PaymentTermsType.Skonto, 30, 3m);

```



Optionally, to support Peppol, an electronic address can be passed:



```csharp

desc.SetSellerElectronicAddress("DE123456789", ElectronicAddressSchemeIdentifiers.GermanyVatNumber);

desc.SetBuyerElectronicAddress("LU987654321", ElectronicAddressSchemeIdentifiers.LuxemburgVatNumber);

```



The fields are only necessary if you want to send the XRechnung via the Peppol network.

A description of the fields can be found in the following documents:



[https://docs.peppol.eu/edelivery/policies/PEPPOL-EDN-Policy-for-use-of-identifiers-4.3.0-2024-10-03.pdf](https://docs.peppol.eu/edelivery/policies/PEPPOL-EDN-Policy-for-use-of-identifiers-4.3.0-2024-10-03.pdf)





In Luxembourg, it has been mandatory since this year to process all invoices via Peppol:



https://gouvernement.lu/de/dossiers.gouv/_digitalisation%2Bde%2Bdossiers%2B2021%2Bfacturation-electronique.html



In Germany, this has so far only been necessary for invoices in the course of a public contract from the federal government:



https://www.e-rechnung-bund.de/ubertragungskanale/peppol/



## Adding line items

### Handling of line ids

The library allows to operate in two modes: you can either let the library generate the line ids automatically or you can alternatively pass distinct line ids. This is helpful if you want to convert existing invoices, e.g. from ERP systems, to ZUGFeRD/ Factur-X.



To let the library create line ids, you can use:



```csharp

InvoiceDescriptor desc = InvoiceDescriptor.CreateInvoice("471102", new DateTime(2013, 6, 5), CurrencyCodes.EUR, "GE2020211-471102");

desc.AddTradeLineItem("Item name", 23.99m, QuantityCodes.H87, "Detail description", ....);

```



This will generate an invoice with trade line item numbered as '1'.



To pass pre-defined line ids, this is the way to go:



```csharp

InvoiceDescriptor desc = InvoiceDescriptor.CreateInvoice("471102", new DateTime(2013, 6, 5), CurrencyCodes.EUR, "GE2020211-471102");

desc.AddTradeLineItem(lineID: "0001", 23.99m, QuantityCodes.H87, "Item name", "Detail description", ....);

desc.AddTradeLineItem(lineID: "0002", 49.99m, QuantityCodes.H87, "Item name", "Detail description", ....);

```

which will generate an invoice with two trade line items, with the first one as number '0001' and the second one as number '0002'.


## Storing the invoice
```csharp
FileStream stream = new FileStream(filename, FileMode.Create, FileAccess.Write);
desc.Save(stream, ZUGFeRDVersion.Version23, Profile.XRechnung);
stream.Flush();
stream.Close();    
```



# Working with ZUGFeRD PDF files
The zugferd-dotnet library has a sister component which relies on [PDFSharp](https://github.com/empira/PDFsharp) to read and write PDF files.

The package ID `ZeugIT.ZUGFeRD.PDF` has no published version on nuget.org yet. Reference the project from a source copy:

```bash
dotnet add reference /path/to/zugferd-dotnet/ZUGFeRD.PDF/ZUGFeRD.PDF.csproj
```

The component makes loading the invoice from a pdf as easy as this:

```csharp
InvoiceDescriptor desc = await InvoicePdfProcessor.LoadFromPdfAsync("invoice.pdf");

// alternatively, you can invoke the function in synchronous manner:
InvoiceDescriptor desc = InvoicePdfProcessor.LoadFromPdf("invoice.pdf");
```

Loading checks untrusted input before PDFsharp parses it: PDFs larger than `InvoicePdfProcessor.MaxPdfSize` (100 MiB) or with FlateDecode streams that decode to more than `InvoicePdfProcessor.MaxDecodedPdfSize` (100 MiB in total) throw an `InvalidDataException`; encrypted PDFs and PDFs with LZWDecode, ASCIIHexDecode or ASCII85Decode filters throw a `NotSupportedException`, because those streams cannot be checked (PDF/A-3 forbids encryption and LZWDecode; the ASCII filters are allowed there but rare). Both limits can be changed. They do not limit the peak memory; see [PDFs from untrusted sources](#pdfs-from-untrusted-sources).

Converting a PDF file to a ZUGFeRD PDF/A-3b is almost as simple. A document title and description for the PDF metadata can be passed as additional last arguments; both default to "Invoice". The accessible level 3a is not claimed, because the source pages are not tagged.

Only CII can be embedded: `ZUGFeRDFormats.UBL` throws an `ArgumentException`. Factur-X and ZUGFeRD define no UBL attachment; save a UBL invoice as a separate XML file with `InvoiceDescriptor.Save`.

```csharp
InvoiceDescriptor descriptor = InvoiceDescriptor.CreateInvoice("471102", new DateTime(2018, 03, 05), CurrencyCodes.EUR);
// ... fill the descriptor

await InvoicePdfProcessor.SaveToPdfAsync("zugferd-invoice.pdf", ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, "input-invoice.pdf", descriptor);

// alternatively, you can invoke the function in synchronous manner:
InvoicePdfProcessor.SaveToPdf("zugferd-invoice.pdf", ZUGFeRDVersion.Version23, Profile.Comfort, ZUGFeRDFormats.CII, "input-invoice.pdf", descriptor);
```

PDF/A requires every font to be embedded. `SaveToPdf` embeds missing fonts from the fonts installed on the machine:

- Type1 (including the standard 14 fonts such as Helvetica) and TrueType fonts with `WinAnsiEncoding` get a subset with the WinAnsi characters. TrueType fonts with another encoding, and fonts whose licence forbids subsetting, get the whole font file.
- The style always matches; a missing bold font is not replaced by the regular one. Helvetica/Arial, Times/Times New Roman and Courier/Courier New may be replaced by each other or by the metric-compatible Liberation fonts (Debian/Ubuntu: `apt-get install fonts-liberation`).
- Not supported: composite (Type0) fonts, `Symbol` and `ZapfDingbats`, fonts with CFF outlines, font collections (`.ttc`), and fonts whose licence forbids embedding.

If a used font cannot be embedded, `SaveToPdf` throws a `SaveFailedException` that names the font and the reason, and writes nothing. Embed all fonts in the source PDF to avoid this, or install the missing fonts; typical Linux container images contain none. Fonts that are only listed in the PDF but not used are ignored, because PDF/A does not require them.

## PDFs from untrusted sources

`ZUGFeRD.PDF` parses PDFs inside your process with PDFsharp-extended 1.4.0. This applies to `LoadFromPdf`, `SaveToPdf` (and their async versions) and `SaveToPdfA3Async`. A crafted PDF can

- end the process with a stack overflow, which .NET code cannot catch,
- keep a thread busy for hours or forever; a timeout around the call does not stop the parser,
- use gigabytes of memory, even if the file has only a few hundred bytes.

The built-in checks run before PDFsharp opens the file and catch only known cases:

- All methods above reject PDFs that nest arrays and dictionaries deeper than 256 levels.
- `LoadFromPdf` and `SaveToPdfA3Async` apply `MaxPdfSize` and `MaxDecodedPdfSize` and reject every encrypted PDF.
- `SaveToPdf` does not apply `MaxPdfSize` and applies `MaxDecodedPdfSize` only to object streams. It rejects encrypted PDFs with object streams (typical for PDF 1.5 and later), even if they open without a password, because their nesting cannot be checked. Other encrypted PDFs that open without a password are accepted.

`LoadFromPdf` and `SaveToPdfA3Async` throw an `InvalidDataException` or a `NotSupportedException` for these cases, `SaveToPdf` a `SaveFailedException`.

`MaxDecodedPdfSize` limits the decoded bytes, not the memory for the objects that PDFsharp builds from them. With many small objects, about 110 times the decoded size was measured (8 MB decoded, 930 MB of memory).

**Recommendation:** process PDFs from untrusted sources in a separate process with a memory limit and a time limit, for example a worker process in a container with a memory limit, in a cgroup (Linux) or in a job object (Windows). End the worker when the time is up, and treat a crash as a rejected PDF. An API for process isolation is planned for 2.1.0; version 2.0.0 does not contain one.

Known open problems:

- [#235](https://github.com/zeug-it/zugferd-dotnet/issues/235): a deeply nested page tree crashes `SaveToPdf` with a stack overflow.
- [#236](https://github.com/zeug-it/zugferd-dotnet/issues/236): cross-reference streams with an invalid zlib header bypass `MaxDecodedPdfSize`.
- [#237](https://github.com/zeug-it/zugferd-dotnet/issues/237): an unterminated hex string at the end of the file makes `LoadFromPdf` hang.
- [#238](https://github.com/zeug-it/zugferd-dotnet/issues/238): a long chain of indirect `/Length` values crashes the process with a stack overflow.
- [#239](https://github.com/zeug-it/zugferd-dotnet/issues/239): a `/Prev` entry that points to its own cross-reference table causes an endless loop.
- [#243](https://github.com/zeug-it/zugferd-dotnet/issues/243): a cross-reference stream with `/W [0 0 0]` and a huge `/Index` exhausts the memory.
- [#244](https://github.com/zeug-it/zugferd-dotnet/issues/244): overlapping uncompressed streams make the memory use grow quadratically.
- [#245](https://github.com/zeug-it/zugferd-dotnet/issues/245): many cross-reference entries that point to one long comment keep the CPU busy for hours.
- [#246](https://github.com/zeug-it/zugferd-dotnet/issues/246): `MaxDecodedPdfSize` does not limit the memory of the object tree.
