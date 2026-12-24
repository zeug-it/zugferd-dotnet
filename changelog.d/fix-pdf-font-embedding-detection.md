## Detect fonts in PDFs that only look embedded

### Fixed

- `SaveToPdf` / `SaveToPdfAsync` find fonts without `/Type /Font`, embed them or throw a `SaveFailedException`, and add the missing entry. Before, such fonts were ignored and the file was identified as PDF/A although the font was not embedded.
- A font counts as embedded only if its font program exists. A `/FontFile`, `/FontFile2` or `/FontFile3` that is null, refers to a missing object or has no data no longer counts, and neither does a composite font without a descendant font.
