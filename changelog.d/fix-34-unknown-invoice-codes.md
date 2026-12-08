## Preserve missing and unknown invoice type and currency codes

- Missing or unknown BT-3 invoice types and BT-5 invoice currencies are read as null by all CII and UBL readers. Comma-separated enum names are rejected. Valid AED values, legacy mappings and invoice factory defaults remain supported.
- Allowances and charges retain an unknown inherited currency. After the invoice currency is repaired, CII 1.0 uses it for inherited allowance and charge amounts. Explicit currencies are retained. Tax totals are attributed to their invoice or accounting currency. CII accepts one unattributed legacy tax total.
- Saving rejects missing or undefined mandatory codes before changing a file or stream. InvoiceValidator reports BT-3 and BT-5 errors.
- InvoiceDescriptor.Type, InvoiceDescriptor.Currency and AbstractTradeAllowanceCharge.Currency are now nullable. Callers must handle absent values when reading invoices. Existing public factory and allowance/charge method signatures are retained.
