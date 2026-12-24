## Reject missing mandatory values in the CII writer for 2.1 and later

### Changed (breaking)

- Saving as CII for ZUGFeRD 2.1 and later (`Version23`, `Version252`, `Version26`) now throws `MissingDataException` when one of these values is missing or blank, as the UBL, 2.0 and 1.0 writers already do. Before, the value was written as an empty tag or left out, and the file was invalid. The message names the business term; nothing is written to the stream.
- Invoice number (BT-1) in every profile; payee name (BT-59) in every profile except Minimum, when a payee is set; line identifier (BT-126) and item name (BT-153) in Basic, Comfort, Extended and XRechnung.
- Comment lines: pass `name` to `AddTradeLineCommentItem` for Basic, Comfort and Extended. XRechnung still writes the default item name `TEXT`.
