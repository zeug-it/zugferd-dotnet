## Cover every value of the Factur-X 1.10 / ZUGFeRD 2.6 code database (code lists v18)

- Code lists v18 (used from 2026-11-15): ICD `0249`, `0250`, `0251` (`GlobalIDSchemeIdentifiers`), EAS `9960` (`ElectronicAddressSchemeIdentifiers`), the 18 Spanish `VATEX-ES-*` codes (`TaxExemptionReasonCodes`).
- Gaps that are older than v18, now closed against the Factur-X 1.10 EXTENDED codedb: `QuantityCodes` (+1995 UN/ECE Rec 20/21 units), `ReferenceTypeCodes` (+780 UNTDID 1153 codes and the Factur-X values `CONTRAT`, `MARCHE`), `SubjectCodes` (+373 UNTDID 4451 codes), `TaxTypes` (`AAO`, `AAP`, `STT`), `CurrencyCodes` (`CNH`), `LineStatusCodes` (`27`-`33`, `119`), `GlobalIDSchemeIdentifiers` (`BY`, `SE`, which the codedb permits for party identifiers only), `InvoiceType` (`935`, customs invoice).
- UBL writer: `935` is written as `Invoice` (BR-CL-01 of the pinned KoSIT configuration lists it under `InvoiceTypeCode`).
- `AdditionalReferencedDocumentTypeCode`: adds every BT-3 document type. Factur-X 1.10 EXTENDED allows them for line-level referenced documents (codedb list 19). Header-level documents stay `50`, `130`, `916`.
- New enums `TradePriceTypeCodes` (UNTDID 5387 subset `AAK`, `AAL`; there is no price property yet) and `ProductCharacteristicListIDs` (`6063`, `6313`, `7143`, `7405`, `FACTUR-X`).
- `ApplicableProductCharacteristic`: new `TypeCode` (BT-X-11) and `TypeCodeListID` (BT-X-11-1). The CII reader reads them; the CII writer for 2.3 / 2.5.x writes them in EXTENDED only.
- Test: every value of the codedb (5090 values in 25 enums) maps onto its enum and back. Source names: FeRD code list workbook for Factur-X 1.10.0 and the EC genericodes v18. Refs #194.
