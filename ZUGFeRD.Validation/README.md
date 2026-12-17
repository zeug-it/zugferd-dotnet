# ZeugIT.ZUGFeRD.Validation

Opt-in .NET 10 package for the official ZUGFeRD 2.5.2 / Factur-X 1.09.2 and ZUGFeRD 2.6 / Factur-X 1.10.0 Schematron business rules. The core library and its legacy `InvoiceValidator` remain unchanged.

```csharp
using ZUGFeRD.Validation;
using var xml = File.OpenRead("invoice.xml");
var result = SchematronValidator.Validate(xml); // ZUGFeRD 2.5.2 rules
// SchematronValidator.Validate(xml, ZUGFeRDVersion.Version26) uses the Factur-X 1.10.0 rules
foreach (var finding in result.Findings)
    Console.WriteLine($"{finding.Id}: {finding.Message}");
```

Validates original CII XML for MINIMUM, BASIC WL, BASIC, EN16931 (`Profile.Comfort`) and EXTENDED. BT-24 selects the profile; an explicit profile must match. The version argument selects the rule set: `ZUGFeRDVersion.Version252` (default, Factur-X 1.09.2) or `ZUGFeRDVersion.Version26` (Factur-X 1.10.0); the profile identifiers are the same in both, so the XML cannot tell them apart. XRechnung, UBL and other versions are rejected. This is business-rule validation, not XSD validation, PDF/A validation or a certification of legal compliance. XRechnung 3.0 and EN 16931 in CII and UBL, including the XSD, are checked only in CI with the KoSIT validator (`scripts/kosit-check.sh`), which has no scenario for Factur-X MINIMUM, BASIC WL, BASIC or EXTENDED.

Results retain raw SVRL rule ID, flag, message, location and test, plus mapped severity. Warnings do not invalidate an invoice. `IsReport` distinguishes SVRL successful reports; unflagged reports about unused optional fields are informational. Unflagged failed assertions are errors. Unsupported inputs, malformed XML and engine/report failures throw and never return a valid result. The input stream stays open, is read from its current position and is not rewound. DTDs are prohibited; XML is limited to 32 Mi characters. Runtime resolution permits only the selected embedded codedb, with no network or filesystem fallback. Stylesheets are embedded trusted assets, never caller supplied. Compiled rules are cached per version and profile; each call uses its own transformer.

The five official stylesheets and codedb files per version are embedded unchanged from `documentation/zugferd252de/Schema` and `documentation/zugferd26de/Schema`. Copyright FeRD; Apache-2.0 usage terms: https://www.ferd-net.de/ueber-uns/ressourcen-1/veroeffentlichungen/haftungsausschluss-und-nutzungsrechte . SaxonCS-HE executes the XSLT 2.0 rules; dependency pins also keep its transitive dependencies on audited versions. Uses The Saxon XSLT and XQuery Processor from Saxonica Limited (https://www.saxonica.com/), SaxonCS-HE under the Mozilla Public License 2.0.

When building local packages before the next release, pack both the core and this companion from the same checkout and give both the same new version. The previously published core `2.0.0-preview.1` can predate `Version252`; do not combine this companion with that older binary merely because the package version string matches.
