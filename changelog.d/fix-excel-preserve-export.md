## Preserve existing Excel exports when conversion fails

Build and serialize Excel workbooks before replacing the output file, and dispose workbook resources.
On Windows, retain a recovery backup during replacement and restore it after partial replacement failures when the output path is free.
