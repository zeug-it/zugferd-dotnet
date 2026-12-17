## Check the attachment MIME code per profile

- `InvoiceValidator` reports `BR-CL-24` when an embedded attachment (BT-125-1) uses a MIME code the profile does not allow: EN 16931, XRechnung and the smaller profiles allow six codes, EXTENDED allows nine (Factur-X 1.10.0 code list 20, adds `application/json`, `application/xml`, `text/xml`). The writers do not throw.
- New overload `InvoiceValidator.Validate(descriptor, version, profile)` for the profile passed to `Save`; the existing overload uses `InvoiceDescriptor.Profile`.
- A `.json` filename now maps to `application/json` instead of `application/octet-stream`.
