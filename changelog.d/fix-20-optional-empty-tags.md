## Leave out empty optional elements in the UBL, 2.0 and 1.0 writers

- UBL writer: a creditor account without IBAN is written with its national account number (`BankAccount.ID`, BT-84) and without `cbc:ID` when neither is set. A debtor account without IBAN, a payment card without number and a tax registration without number no longer produce empty tags.
- ZUGFeRD 2.0 and 1.0 writers: `ram:IBANID` is left out when the account has no IBAN; the 2.0 writer also leaves out an empty card `ram:ID` and `ram:CardholderName`.
