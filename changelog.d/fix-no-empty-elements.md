## Do not write empty elements

- CII writer (ZUGFeRD 2.1 to 2.5.x, COMFORT/EXTENDED/XRECHNUNG): `ram:SpecifiedProcuringProject` (BT-11) is written only when the project has an ID. An empty project name (the UBL reader always sets one, UBL has no BT-11 name) is written as `Project reference`, the text the KoSIT testsuite uses, because the XSD requires `ram:Name`.
- CII writer, XRECHNUNG: `ram:SpecifiedTradePaymentTerms/ram:Description` (BT-20) is omitted when there is no payment terms text. Before, payment terms with a due date only produced a description containing just a line break.
- UBL writer: `cbc:CityName` and `cbc:PostalZone` of party addresses are written only when they have a value.
- All three broke PEPPOL-EN16931-R008 ("Document MUST not contain empty elements") in XRechnung 3.0.2.
- KoSIT baseline: 1008 -> 853 lines, 1338 -> 951 pairs. All 387 PEPPOL-EN16931-R008 pairs are gone; no new rule IDs.
