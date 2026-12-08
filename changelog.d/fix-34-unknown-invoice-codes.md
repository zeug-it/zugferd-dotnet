## Preserve missing and unknown invoice type and currency codes

- All CII and UBL readers now return null for missing or unknown BT-3 invoice types and BT-5 invoice currencies instead of inventing RequestForPayment or AED values. Valid AED values and invoice factory defaults remain unchanged.
- Allowances and charges retain an unknown inherited currency. Tax totals no longer fall back to an explicitly different accounting currency; CII still accepts one unattributed legacy tax total.
- Saving rejects missing or undefined mandatory codes before changing a file or stream. InvoiceValidator reports BT-3 and BT-5 errors.
- **Breaking change:** InvoiceDescriptor.Type, InvoiceDescriptor.Currency and AbstractTradeAllowanceCharge.Currency are now nullable. Callers must handle absent values when reading invoices. Existing public factory and allowance/charge method signatures are retained.
