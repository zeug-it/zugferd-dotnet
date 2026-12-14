## Write the VAT rate for category O in the UBL tax subtotal

- UBL writer: `cac:TaxSubtotal/cac:TaxCategory/cbc:Percent` (BT-119) is now also written for VAT category O ("Not subject to VAT"). XRechnung 3.0.2 requires BT-119 in every VAT breakdown (BR-DE-14); BR-O-05 only forbids the rate on invoice lines (BT-152), which stay without `cbc:Percent`.
- The CII writer already wrote `ram:RateApplicablePercent` in every header `ram:ApplicableTradeTax`; unchanged.
- KoSIT baseline: 836 -> 834 lines, 934 -> 932 pairs. Both BR-DE-14 pairs are gone; no new rule IDs.
