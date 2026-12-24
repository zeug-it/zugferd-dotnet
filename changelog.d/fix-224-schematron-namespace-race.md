## Fix false Schematron errors after concurrent first validations

### Fixed

- `SchematronValidator` no longer reports a valid invoice as invalid (BR-01 to BR-11, BR-16 and others) when the first validations of different profiles or versions ran at the same time. SaxonCS 13.1 registers namespace URIs without a lock, so one compiled rule set could stay broken until the process ended. The rule sets are now compiled one after another; validations still run in parallel (#224).
