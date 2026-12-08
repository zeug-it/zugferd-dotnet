## Correct PDF save argument errors and Excel export failures

- PDF save overloads identify the null input by its public parameter name.
- The Excel demo reports missing input and expands filename patterns in the working directory.
- Excel exports retain missing totals and tax percentages as blank cells and calculate comparisons only where the corresponding detail is available.
