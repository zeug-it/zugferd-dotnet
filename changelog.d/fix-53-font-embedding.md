## Embed missing fonts correctly in SaveToPdf

- Missing fonts are found everywhere in the PDF (form XObjects, patterns, annotations), not only in the page resources.
- Type1 fonts, including the standard 14 fonts, are replaced by a matching TrueType font. Before, they were skipped or got a font program of the wrong type.
- PostScript names such as `Arial-BoldMT`, `Times-Roman` and `Helvetica-Oblique` map to the installed font of the same style. A font is never replaced by another style. The Liberation fonts serve as metric-compatible replacement for Arial/Helvetica, Times and Courier.
- Fonts with `WinAnsiEncoding` are embedded as a subset (`not-embedded.pdf`: 128 KB instead of 880 KB). Fonts whose licence forbids subsetting are embedded completely.
- If a font cannot be embedded, the output no longer claims PDF/A, and a trace warning names the font and the reason.
