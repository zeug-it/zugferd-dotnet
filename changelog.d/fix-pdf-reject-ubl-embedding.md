## Reject UBL invoices in SaveToPdf

### Changed (breaking)

- `SaveToPdf` / `SaveToPdfAsync` throw an `ArgumentException` (parameter `format`) for `ZUGFeRDFormats.UBL`. Before, `Profile.XRechnung` embedded the UBL document as `xrechnung.xml` and described it with the Factur-X schema for CII. Embed CII instead, or save the UBL invoice as a separate XML file.
