## Verify that a QuestPDF PDF/A-3b plus generated XML is a valid Factur-X file

- Add `QuestPdfFacturXTests` (test only, refs #194): a QuestPDF 2026.9.2 PDF/A-3b with the generated 2.5.2 Comfort XML attached as `factur-x.xml` (`Alternative`) and the Factur-X XMP extension passes veraPDF 3b (when `VERAPDF_EXECUTABLE` is set), the official Schematron on the embedded XML, and loads through `InvoicePdfProcessor.LoadFromPdf`.
- QuestPDF is referenced by `ZUGFeRD.Validation.Test` only (Community license, OSI open-source project); no production project depends on it.
- Document the working recipe in `docs/pdfa-preservation.md`: `ExtendMetadata` needs complete `rdf:Description` elements.
