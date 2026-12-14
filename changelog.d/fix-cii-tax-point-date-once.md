## Write the CII tax point date only once

- CII writer (ZUGFeRD 2.1 to 2.5.x, all profiles except EXTENDED): `ram:TaxPointDate` (BT-7) is written only on the first `ram:ApplicableTradeTax` that has it. Before, it was written on every tax entry, so an invoice with more than one tax rate (e.g. read from UBL, where BT-7 is set on every tax) broke CII-SR-461 ("Only one TaxPointDate shall be present").
- EXTENDED is unchanged: the FeRD Extended Schematron has not been checked for this rule.
- ZUGFeRD 2.0 writer unchanged: its Schematron has no such rule and it is not a KoSIT target.
- KoSIT baseline: 1014 -> 1008 lines, 1750 -> 1338 pairs. All 412 CII-SR-461 pairs are gone; no new rule IDs.
