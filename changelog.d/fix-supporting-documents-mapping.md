## Map supporting documents (BG-24) and the tender reference (BT-17) between CII and UBL

- CII writer: a supporting document (BG-24) without type code is written with `ram:TypeCode` 916. UBL has no type code for BG-24, so a UBL invoice converted to CII carried `ram:Name`/`ram:AttachmentBinaryObject` without 916 (CII-DT-021/022).
- UBL writer: `cbc:DocumentTypeCode` and `cbc:ID/@schemeID` in `cac:AdditionalDocumentReference` are only written for the invoiced object (BT-18, code 130), as UBL-SR-43 requires; before, 916 and other codes were written as well.
- UBL writer: the tender or lot reference (BT-17, type code 50) is written as `cac:OriginatorDocumentReference` (at most one, in the schema position of Invoice and CreditNote) instead of `cac:AdditionalDocumentReference`.
- UBL reader: on credit notes, `cac:AdditionalDocumentReference` with `cbc:DocumentTypeCode` 50 is read as the project reference (BT-11), so BT-11 and BT-17 stay distinct.
- KoSIT baseline: 1169 -> 1014 lines, 2532 -> 1750 pairs (CII-DT-021 288, UBL-SR-43 262, CII-DT-022 232 removed); no new rule IDs.
