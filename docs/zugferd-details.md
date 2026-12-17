# Working with product characteristics

Product characteristics are used to add information for the specified trade product in the 'ApplicableProductCharacteristic' section.

One trade product can have one or more product characteristics, which can contain description, value, typecode and value measurand elements.



```csharp

// you can optionally add product characteristics:

desc.TradeLineItems.Add(new TradeLineItem("0003")
{
    ApplicableProductCharacteristics = new List<ApplicableProductCharacteristic>
    {
        new ApplicableProductCharacteristic()
        { 
            Description = "Description",
            Value = "Value"
        }
    }
});

```



# Document references

The library allows to add special references to an invoice which are pretty rare but nevertheless supported:



```csharp

// you can optionally add a reference to a procuring project:

desc.SpecifiedProcuringProject = new SpecifiedProcuringProject {Name = "Projekt AB-312", ID = "AB-312"};



// you can optionally reference a contract:

desc.ContractReferencedDocument = new ContractReferencedDocument {ID = "AB-312-1", IssueDateTime = new DateTime(2013,1,1)};



// you can optionally reference an order confirmation (seller's order) at invoice level

desc.SellerOrderReferencedDocument = new SellerOrderReferencedDocument {ID = "SO-2013-471331", IssueDateTime = new DateTime(2013, 3, 1)};

```



Order confirmations can also be referenced at the trade line item level:



```csharp
// reference an order confirmation at line item level:
TradeLineItem item = desc.AddTradeLineItem(...);
item.SellerOrderReferencedDocument = new SellerOrderReferencedDocument {ID = "SO-2013-471331-001", IssueDateTime = new DateTime(2013, 3, 1)};
```



# Date formats (CII)

The CII reader reads `udt:DateTimeString` / `qdt:DateTimeString` with these `format` codes (UNTDID 2379):

| Code | Read form | Result |
|---|---|---|
| 102 | `CCYYMMDD` | date |
| 205 | `CCYYMMDDHHMM` or `CCYYMMDDHHMM±HHMM` | date and clock time as written; the offset is checked but not applied |
| 610 | `CCYYMM` | first day of the month |
| 616 | `CCYYWW` | Monday of the ISO week |

The writer always writes `102`, so the time of a 205 date is not written back.

**Open:** the FeRD 2.6 package does not agree on the 205 syntax. The code list (`EN16931 code lists values v18`) and the EXTENDED technical appendix give `CCYYMMDDHHMMZHHMM`. The EXTENDED schematron rule `BR-FXEXT-CII-DT-097a` only accepts `CCYYMMDDHHMM`, while its message says `YYYYMMDDHHMMSS`. Both forms with a source for their syntax are read. The 14-digit seconds form appears only in that message, so it is not read (null).



# Payment means and several bank accounts

An invoice has one payment means type (`PaymentMeans`) and any number of creditor bank accounts:

```csharp
desc.SetPaymentMeans(PaymentMeansTypeCodes.SEPACreditTransfer, "Bank transfer");
desc.AddCreditorFinancialAccount(iban: "DE02120300000000202051", bic: "BYLADEM1001");
desc.AddCreditorFinancialAccount(iban: "AT611904300234573201", bic: "BKAUATWW");
```

The writers repeat the payment means (CII `SpecifiedTradeSettlementPaymentMeans`, UBL `cac:PaymentMeans`) once per account with the same type code and information. The readers take IBAN and BIC from the same payment means, so an account without BIC does not shift the BICs of the other accounts.

A list of different payment means per invoice (e.g. credit transfer plus direct debit) is not supported on purpose: EN 16931 allows BG-16 at most once, and the CII rules CII-SR-467/468 require the same type code (BT-81) and text (BT-82) in every repetition.

BASIC WL (and BASIC from 2.3 on) has no BIC (BT-86); the IBANs are written, the BICs are dropped.



# Invoice Line Status

The library supports setting a status code and a reason for each line item. This feature helps clarifying whether a line item contributes to the invoice total or is for information only. It can be useful for marking items as informational, subtotal lines, or fully processed items, adding context to each invoiced item.

```csharp

// Example: Adding a trade line item with a specific status and reason

TradeLineItem tradeLineItem3 = desc.AddTradeLineItem(
    name: "Abschlagsrechnung vom 01.01.2024",
    netUnitPrice: 500,
    unitCode: QuantityCodes.H87,
    billedQuantity: -1m,
    categoryCode: TaxCategoryCodes.S,
    taxPercent: 19.0m,
    taxType: TaxTypes.VAT
);



// Set a line status code and reason code to indicate that this line is for documentation only

tradeLineItem3.SetLineStatus(LineStatusCodes.DocumentationClaim, LineStatusReasonCodes.INFORMATION);

```

# Document language

`InvoiceDescriptor.Language` holds the language of the document (BT-X-4, `rsm:ExchangedDocument/ram:LanguageID`), as a plain language code such as `"de"`. It is read from ZUGFeRD 2.x / Factur-X CII files and written only in profile EXTENDED (after `IssueDateTime`, as the schema requires); other profiles, ZUGFeRD 1.0/2.0 and UBL ignore it. The value is not checked against a code list.

```csharp
desc.Language = "de";
```

# Charges for a tax or duty

In CII, the reason code of a charge (header, line or gross price) can name a tax type instead of a UNTDID 7161 reason: `ram:ReasonCode` then carries `listID="5153"`. The reader puts such a code into `TradeCharge.ReasonTaxTypeCode` (and leaves `ReasonCode` empty); the writer writes it with `listID="5153"` in the EXTENDED profile only, because the CEN rule BR-CL-20 checks every charge reason code of the other profiles against UNTDID 7161. The EXTENDED rules accept the 5153 codes except `VAT`. If `ReasonCode` is set as well, it wins.

```csharp
desc.AddTradeCharge(100m, CurrencyCodes.EUR, 2.50m, "Environmental tax", TaxTypes.VAT, TaxCategoryCodes.S, 19m);
desc.GetTradeCharges().Last().ReasonTaxTypeCode = TaxTypes.ENV;
// <ram:ReasonCode listID="5153">ENV</ram:ReasonCode>
```

# Configuration
In order to make the xml more readable for humans, you can optionally add comments to the xml file (currently available only in German).
If you like to enable these comments, you can use the options builder and pass the resulting options to the Save() command:

```csharp
InvoiceFormatOptions options = InvoiceOptionsBuilder
.Create()
.EnableXmlComments(true)
.Build();
desc.Save(ms, version, profile, format, options);
```

This will work with all ZUGFeRD versions and also with XRechnung UBL files.

## Cleaning
Another new feature in version 18.0.0 of the library is cleaning of invalid xml characters or throwing an exception when invalid xml characters are found.
Can you enable automatic cleaning of xml files using:

```csharp
InvoiceFormatOptions options = InvoiceOptionsBuilder
.Create()
.AutomaticallyCleanInvalidCharacters()
.Build();
desc.Save(ms, version, profile, format, options);
```

Otherweise, an exception will be thrown once an invalid character is written to the xml file.