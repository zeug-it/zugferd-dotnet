## Write structured discount and penalty terms to UBL, penalty terms as free text

- UBL writer, profile XRechnung: payment terms with type, days and percentage are written to `cac:PaymentTerms/cbc:Note` (BT-20), discounts as `#SKONTO#TAGE=14#PROZENT=2.00#BASISBETRAG=252.94#` as in CII. Before, only the description was written, so loading CII and saving UBL lost the discount.
- **Breaking:** CII writer, profile XRechnung: penalty terms are written as free text, e.g. `Verzug: 30 Tage, 5.00 Prozent, Basisbetrag 252.94`, instead of `#VERZUG#TAGE=30#PROZENT=5.00#BASISBETRAG=252.94#`, which BR-DE-18 rejects. UBL uses the same text. Reading such a file returns the penalty as description, not as `PaymentTermsType.Verzug`; `#VERZUG#` lines in existing CII files are still parsed.
