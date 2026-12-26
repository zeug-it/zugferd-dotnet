## Write structured discount and penalty terms as free text where the profile has no elements for them

- **Breaking (output):** payment terms with `PaymentTermsType` and at least one of `DueDays`, `Percentage` and `BaseAmount` are now also written to BT-20 as free text after their description, e.g. `Skonto: 14 Tage, 2.00 Prozent, Basisbetrag 252.94` or `Verzug: 30 Tage, 5.00 Prozent`. This applies to CII 2.0 (Basic, Comfort), CII 2.3 and later (all profiles except Minimum, Extended and XRechnung) and UBL Comfort. Before, these values were lost without an error, e.g. when an XRechnung with `#SKONTO#` lines was saved as Comfort. If the description already names the discount, BT-20 now contains it twice; leave the structured values empty to avoid that.
- Reading such an invoice returns the text as description, not as structured values.
- Unchanged: `#SKONTO#` lines in XRechnung and the structured elements in CII Extended. ZUGFeRD 2.0 BasicWL has no BT-20, so the terms are still not written there. ZUGFeRD 1.0 still writes them in Extended only.
- Penalty terms in XRechnung: a percentage with more than two decimals is no longer rounded to two (`2.1250` instead of `2.13`).
