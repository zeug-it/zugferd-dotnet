## Verify ZUGFeRD 2.5.2 / Factur-X 1.09.2 compatibility

- Verified existing currency XCG, ICD 0241–0248 and EAS 0242/0244/0245/0246/0248 against the bundled EN16931 v17b code lists. ANG and BGN remain available for older invoices.
- The official package is already included under `documentation/zugferd252de`; no duplicate package or renamed enum values are needed. The additive `Version252` target opts into 2.5.2 CII output; `Version23` and default saves retain their historic output.
- Read regression tests cover all 61 bundled invoice XMLs, including XRECHNUNG and parent-line identifiers; optional EXTENDED line totals, tax codes and product characteristics already read safely.
- Explicit `Version252` EXTENDED CII output and readback now support header financial adjustments (`FinancialAdjustments`), product manufacturers (`TradeLineItem.Manufacturer`), and debtor account name/BIC using existing bank-account fields. Adjustments preserve caller-supplied invoice totals.
- Writer tests validate ordinary output for all six supported invoice profiles against the bundled 2.5.2 schemas and verify new fields stay in EXTENDED. Unchanged historic debtor-BIC input and default/`Version23` exports retain older-schema coverage. UBL and PDF output for `Version252` fail before modifying the destination; those formats remain outside this change.

Validation scope: these tests establish sample readability and XSD compatibility. `InvoiceValidator` checks monetary totals; it does not execute the bundled 2.5.2 Schematron or establish full business-rule compliance (issues #31/#32). The package's EN16931 Schematron retains mixed BR/FX/CII/PEPPOL rule identifiers; BR-Z-08 now includes its lower tolerance boundary (`<=`). No unrelated validator behavior was changed.

Manufacturer parties now retain repeated identifiers, role, contacts (including contact type), electronic address and VAT/local tax registrations when loading and saving ZUGFeRD 2.5.2 EXTENDED invoices. `TradeLineItem.Manufacturer` uses the new `ManufacturerParty` type; inherited identifiers remain the first values and additional identifiers are editable lists.
