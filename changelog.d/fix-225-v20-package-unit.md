## Read the units of package and charge-free quantity in ZUGFeRD 2.0

### Fixed

- The ZUGFeRD 2.0 reader now reads the unit codes of the package quantity (`PackageUnitCode`) and the charge-free quantity (`ChargeFreeUnitCode`). Before, both units were lost when the invoice was saved again (#225).
