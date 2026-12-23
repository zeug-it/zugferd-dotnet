## Reject missing mandatory values in the UBL, 2.0 and 1.0 writers

### Changed (breaking)

- Saving as UBL, ZUGFeRD 2.0 or ZUGFeRD 1.0 now throws `MissingDataException` when a value is missing or blank that the target format and profile requires, as the CII writer for 2.1 and later already does for BT-112, BT-151 and BT-91. Before, the value was written as an empty tag or left out, and the file was invalid. The message names the business term; nothing is written to the stream.
- UBL: invoice number (BT-1), payee name (BT-59, when a payee is set), total amount with VAT (BT-112), and per line the identifier (BT-126), VAT category (BT-151) and item name (BT-153, also for comment lines, so pass `name` to `AddTradeLineCommentItem`). `Profile.XRechnung` also requires BT-91 when a debtor account is set (BR-DE-31).
- ZUGFeRD 2.0: BT-1 and BT-112 in every profile; BT-59 and BT-91 in every profile except Minimum (when a payee or debtor account is set); BT-126, BT-151 and BT-153 in Basic, Comfort and Extended. Comment lines still get the default item name `TEXT`.
- ZUGFeRD 1.0: BT-1 and BT-112 in every profile; BT-59 in Extended (when a payee is set); BT-153 when the line has other product data; the document name when it can neither be read from `InvoiceDescriptor.Name` nor derived from the invoice type (see below).
- Not required by the format, so still accepted: BT-91 in UBL outside `Profile.XRechnung`; BT-91, BT-126 and BT-151 in ZUGFeRD 1.0.

### Changed

- ZUGFeRD 1.0: without `InvoiceDescriptor.Name` the mandatory document name is derived from the invoice type (BT-3) instead of being written as an empty tag, e.g. `RECHNUNG` (380), `GUTSCHRIFT` (381, 389), `KORREKTURRECHNUNG` (384). Types that are no invoice, credit note or debit note, e.g. 204 (payment valuation), have no derived name, so `Name` must be set for them.
