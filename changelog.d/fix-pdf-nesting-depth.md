## Reject deeply nested PDFs before they crash the process

### Fixed

- `LoadFromPdf` and `SaveToPdf` (and their async versions) check the nesting of arrays and dictionaries before PDFsharp opens the PDF. More than 256 levels throw an `InvalidDataException`, wrapped in a `SaveFailedException` when saving. Before, a stack overflow in PDFsharp ended the process.
- Object streams are checked too. PDFs whose object streams use filters other than FlateDecode, decode parameters or indirect values are rejected with a `NotSupportedException`, wrapped in a `SaveFailedException` when saving.
- `SaveToPdf` applies `MaxDecodedPdfSize` to object streams.
