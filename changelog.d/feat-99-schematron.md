## Add opt-in official Factur-X Schematron validation

- Add the .NET 8 `ZeugIT.ZUGFeRD.Validation` package with structured, versioned validation of original XML using all five bundled official ZUGFeRD 2.5.2 / Factur-X 1.09.2 XSLT 2.0 rule sets and codedb resources.
- Preserve SVRL rule IDs, flags, severity, messages, locations, tests and informational reports; warnings do not invalidate invoices. Reject unsupported versions, UBL, XRechnung and BT-24/profile mismatches.
- Prohibit DTDs and external resource resolution; cache compiled trusted stylesheets and use a separate transformer per call. Leave the core library and existing `InvoiceValidator` unchanged.
- Add independent validation tests and audited dependency restore to CI. Before: no Schematron test invocation. Local additional test invocation: 5.71 s including build, 3.34 s test host (macOS, .NET 10 runtime roll-forward); hosted CI timing remains unmeasured.
