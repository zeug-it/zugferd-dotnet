## Write all data read from ZUGFeRD 1.0 Extended invoices

- The ZUGFeRD 1.0 writer now writes the elements the 1.0 reader reads: `CalculationPercent` of header allowances and charges, `DefinedTradeContact` of the ship-to party, `PackageQuantity`, `ApplicableProductCharacteristic` and `IncludedReferencedProduct` of the lines. All of them only in EXTENDED, as the 1.0 specification prescribes.
- Line allowances and charges (`SpecifiedTradeAllowanceCharge` in the line settlement) are read but not written: the 1.0 Schematron marks the element as not used there.
