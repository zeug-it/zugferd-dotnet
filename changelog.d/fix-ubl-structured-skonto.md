## Write structured discount and penalty terms to UBL

- UBL writer, profile XRechnung: payment terms with type, days and percentage are written to `cac:PaymentTerms/cbc:Note` (BT-20) as `#SKONTO#TAGE=14#PROZENT=2.00#BASISBETRAG=252.94#` (penalty: `#VERZUG#...#`), as the CII writers do. Before, only the description was written, so loading CII and saving UBL lost the discount. KoSIT rejects `#VERZUG#` lines (BR-DE-18) in both syntaxes.
