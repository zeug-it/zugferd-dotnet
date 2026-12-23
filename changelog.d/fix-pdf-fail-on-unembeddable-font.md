## Fail in SaveToPdf when a font cannot be embedded

### Changed (breaking)

- `SaveToPdf` / `SaveToPdfAsync` throw a `SaveFailedException` when a font used in the source PDF is not embedded and cannot be embedded from the installed fonts. The message names the font and the reason; nothing is written. Before, the file was written without the PDF/A identification and only a trace warning was issued. Embed all fonts in the source PDF, or install them on the machine (typical Linux containers have none).

### Fixed

- Fonts that are only listed in the PDF but never used are ignored; PDF/A does not require them to be embedded.
- A `SaveFailedException` is no longer wrapped in a second one, for example for a source PDF that cannot be read.
