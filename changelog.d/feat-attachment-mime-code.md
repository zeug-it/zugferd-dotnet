## Keep the attachment MIME code

- `AdditionalReferencedDocument.MimeType` (BT-125-1) is now settable. If it is not set, it is still derived from the filename as before.
- The UBL reader and the CII readers (ZUGFeRD 2.0 to 2.5) read the `mimeCode` of the embedded attachment, and the UBL and CII writers write it. An attachment `x.xml` with `mimeCode="image/png"` no longer becomes `application/xml`, which BR-CL-24 does not allow.
