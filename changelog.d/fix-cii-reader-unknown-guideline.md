## Read unknown CII guideline IDs and keep the XRechnung extension ID

- The guideline IDs (BT-24) are listed once (`ProfileExtensions`); the readers' own lists are removed. Known IDs keep their reader and profile; `urn:ferd:CrossIndustryDocument:invoice:1p0:E` is now also accepted by the 1.0 reader, as it already mapped to `Profile.Comfort`.
- A CII invoice with an unknown guideline ID no longer raises `UnsupportedException`: the 2.3 reader reads it with `Profile.Unknown`.
- New `InvoiceDescriptor.GuidelineID`: the guideline ID as read (CII and UBL). Saving writes it only when it is a known extension of the target profile (the XRechnung 3.0 extension); otherwise the profile's own ID is written. Saving with `Profile.Unknown` still raises `UnsupportedException`.
- Golden output: outputs of XRechnung extension sources saved as `XRechnung` now carry the extension ID; inputs with unknown guideline IDs now load.
