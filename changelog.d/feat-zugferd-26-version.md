## Add ZUGFeRD 2.6 / Factur-X 1.10 output (`Version26`)

- New `ZUGFeRDVersion.Version26 = 260` writes CII in the `Version252` form (including its EXTENDED additions) for MINIMUM, BASIC WL, BASIC, EN 16931, EXTENDED and XRechnung 3.0. Profile identifiers and `fx:Version` are unchanged in Factur-X 1.10.
- `ApplicableHeaderTradeDelivery` is still always written (optional in 1.10, required by KoSIT 1.6.3).
- `Version23` and `Version252` output is byte-identical to before (golden comparison). `GetVersion()` is unchanged; 2.6 is not detectable from the XML.
- Not included: new 1.10 EXTENDED fields (gross/VAT-inclusive prices), UBL and PDF output for `Version26`.
- Tests: all writer profiles validate against the bundled 1.10.0 XSDs; all 65 bundled 2.6 samples load and round-trip (two EXTENDED sub-invoice-line samples hit the existing BT-151 writer check, same as for 2.5.2).
