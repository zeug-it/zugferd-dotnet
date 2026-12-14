## Accept all EN 16931 invoice types

- CII writer, XRECHNUNG (ZUGFeRD 2.3 and 2.5.x): invoice types outside the BR-DE-17 subset (e.g. 204, 383, 527) no longer throw `UnsupportedException`. BR-DE-17 is a warning in XRechnung 3.0.2, not an error.
- UBL writer: every type code of BR-CL-01 (EN 16931 UBL validation) is mapped to `Invoice` or `CreditNote`. Before, 21 invoice codes (e.g. 204, 527) and 8 credit note codes (e.g. 261, 420) threw `NotImplementedException`.
- KoSIT baseline: 853 -> 836 lines, 951 -> 934 pairs. All 12 `MISSING:UnsupportedException` and 5 `MISSING:NotImplementedException` entries are gone; the newly written outputs bring no new rule IDs.
