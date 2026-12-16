## Acceptance tests for several creditor bank accounts

- Add a round-trip test (save, load, save, load) with three creditor accounts, the middle one without BIC, for every profile with payment means: 1.0 BASIC/COMFORT/EXTENDED, 2.0 BASIC WL/BASIC/COMFORT/EXTENDED, 2.3 BASIC WL/BASIC/COMFORT/EXTENDED/XRechnung 1/XRechnung (CII and UBL), 2.5.2 COMFORT/EXTENDED. Each IBAN keeps its own BIC; profiles without BT-86 keep the IBANs (closes #37).
- Document the decision "one payment means, several accounts": EN 16931 allows BG-16 at most once and CII-SR-467/468 require the same BT-81/BT-82 in every repetition, so a list of different payment means is not added.
