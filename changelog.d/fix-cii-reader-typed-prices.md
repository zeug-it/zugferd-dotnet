## CII reader: use the untyped price group when several exist

- CII reader (ZUGFeRD 2.x / Factur-X / XRechnung CII): net price, gross price, their basis quantities and the gross price allowances/charges are read only from the `ram:NetPriceProductTradePrice` / `ram:GrossPriceProductTradePrice` without `ram:TypeCode`. ZUGFeRD 2.6 / Factur-X 1.10 EXTENDED allows up to three typed price groups per line; before, the first group in document order was read, which could be a typed one, and allowances of all gross price groups were mixed (#194).
- Tests confirm that invoices without `ram:ApplicableHeaderTradeDelivery` (BASIC, EN 16931, EXTENDED) and EXTENDED lines without `ram:SpecifiedLineTradeSettlement` load without errors.
