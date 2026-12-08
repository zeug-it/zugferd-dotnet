## Preserve EXTENDED manufacturer details

Manufacturer parties now retain repeated identifiers, role, contacts (including contact type), electronic address and VAT/local tax registrations when loading and saving ZUGFeRD 2.5.2 EXTENDED invoices. `TradeLineItem.Manufacturer` uses the new `ManufacturerParty` type; inherited identifiers remain the first values and additional identifiers are editable lists.
