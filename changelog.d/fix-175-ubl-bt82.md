## Write BT-82 payment means text in UBL

- The UBL writer now writes `PaymentMeans.Information` (BT-82) as `cbc:PaymentMeansCode/@name` on every `cac:PaymentMeans`, so the value survives a UBL round trip (#175).
