## ZUGFeRD 1.0: no empty BICID for bank accounts without BIC

- ZUGFeRD 1.0 writer: `ram:BICID` of `ram:PayeeSpecifiedCreditorFinancialInstitution` and `ram:PayerSpecifiedDebtorFinancialInstitution` is written only when a BIC is set; the institution element is omitted when it has no content (no BIC, Bankleitzahl or bank name). Before, an account without BIC produced `<ram:BICID />` (all children are optional in the 1.0 XSD). Accounts without BIC still round-trip their IBAN, account name and Bankleitzahl (#37).
