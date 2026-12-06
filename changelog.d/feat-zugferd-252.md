## Verify ZUGFeRD 2.5.2 / Factur-X 1.09.2 compatibility

- Verified existing currency XCG, ICD 0241–0248 and EAS 0242/0244/0245/0246/0248 against the bundled EN16931 v17b code lists. ANG and BGN remain available for older invoices.
- The official package is already included under `documentation/zugferd252de`; no duplicate package or renamed enum values are needed.
- Read regression tests cover all 61 bundled invoice XMLs, including XRECHNUNG and parent-line identifiers; optional EXTENDED line totals, tax codes and product characteristics already read safely.
