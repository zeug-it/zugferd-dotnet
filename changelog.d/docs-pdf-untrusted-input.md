## Document the risks of untrusted PDFs

- `LoadFromPdf`, `SaveToPdf` and `SaveToPdfA3Async` parse PDFs in the calling process. The documentation now describes the possible crashes, hangs and high memory use, recommends a separate process with memory and time limits, and lists the known open issues. An API for process isolation is planned for 2.1.0.
- Correct the documentation of `MaxDecodedPdfSize`: it does not limit the peak memory, which can reach about 110 times the decoded size.
