## Default business process (BT-23) for XRechnung

- CII writer: for `Profile.XRechnung` without `BusinessProcess`, `ram:BusinessProcessSpecifiedDocumentContextParameter/ram:ID` (BT-23) is now written with the Peppol default `urn:fdc:peppol.eu:2017:poacc:billing:01:1.0` (PEPPOL-EN16931-R001, "Business process MUST be provided"). Other profiles are unchanged and write BT-23 only when it is set.
- UBL writer: `cbc:ProfileID` now uses the descriptor's `BusinessProcess` when it is set and falls back to the same default; before, the constant was always written and a set value was lost. Both writers share one constant.
- KoSIT baseline: 828 -> 824 lines, 924 -> 898 pairs. All 26 PEPPOL-EN16931-R001 pairs are gone; no new rule IDs.
