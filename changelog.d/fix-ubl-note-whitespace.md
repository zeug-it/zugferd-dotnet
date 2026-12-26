## Write the UBL payment terms note without indentation

- UBL writer: `cac:PaymentTerms/cbc:Note` (BT-20) no longer contains the XML indentation. Lines are separated by a line feed only, Skonto lines (`#...#`) carry no surrounding whitespace and each one ends with a line feed, as BR-DE-18 requires. Before, every load and save added more whitespace.
