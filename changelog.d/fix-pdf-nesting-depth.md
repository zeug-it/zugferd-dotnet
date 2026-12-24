## Reject deeply nested PDFs before they crash the process

### Fixed

- `LoadFromPdf`, `SaveToPdf` (and their async versions) and `SaveToPdfA3Async` check the nesting of arrays and dictionaries before PDFsharp opens the PDF. More than 256 levels throw an `InvalidDataException`, wrapped in a `SaveFailedException` when saving. Before, a stack overflow in PDFsharp ended the process.
- Object streams are checked too. PDFs whose object streams use filters other than FlateDecode, a predictor or indirect values are rejected with a `NotSupportedException`, wrapped in a `SaveFailedException` when saving.
- PDFs with streams inside object streams (forbidden by ISO 32000-1) are rejected with a `NotSupportedException`. They also bypassed `MaxDecodedPdfSize`. Object streams with an invalid header, invalid object offsets or damaged data are rejected with an `InvalidDataException`.
- `SaveToPdf` rejects encrypted PDFs with object streams (typical for PDF 1.5 and later), also if they open without a password, because their nesting cannot be checked. Encrypted PDFs without object streams are still accepted.
- `SaveToPdf` applies `MaxDecodedPdfSize` to object streams.
