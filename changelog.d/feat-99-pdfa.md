## Add opt-in verified PDF/A-3 preservation for ZUGFeRD 2.5.2

- Add a separate CII preservation API for existing PDF/A-3 documents, including current XRechnung packaging.
- Require independent source and staged-output verification before destination writes; provide a bounded .NET 8 veraPDF adapter with explicit executable configuration.
- Replace known invoice attachments while preserving supported document data; document limits and keep older PDF APIs unchanged.
- Serialize combined Version252 Factur-X seller/buyer person and department contacts as one value to satisfy published CII-SR-465/466; validate the original XML extracted from real verified PDF exports.
