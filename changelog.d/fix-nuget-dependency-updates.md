## Fix vulnerable System.Text.Json and update NuGet dependencies

- Security: System.Text.Json 10.0.8 → 10.0.16 in ZUGFeRD.Render (via Scriban) and 10.0.7 → 10.0.16 in ZUGFeRD.Validation (via SaxonCS-HE), now pinned directly; fixes GHSA-jhxf-6qff-p2jg and GHSA-mr7c-36pq-2g89 (CVE-2026-128145, CVE-2026-136570).
- Security: ZUGFeRD.Validation System.Security.Cryptography.Pkcs and System.Security.Cryptography.Xml 10.0.13 → 10.0.16, which moves Microsoft.Bcl.Cryptography 10.0.13 → 10.0.16 (GHSA-jhxf-6qff-p2jg).
- ZUGFeRD.Render: Scriban 7.2.2 → 7.6.1.
- ZUGFeRD.PDF: PDFsharp-extended 1.3.0 → 1.4.0.
- ZUGFeRD.PDF and ZUGFeRD.Excel move off the unsupported .NET 8 package line to LTS 10.0.16: System.Security.Cryptography.Pkcs 8.0.2 → 10.0.16; ZUGFeRD.PDF System.Text.Encoding.CodePages 4.7.1 → 10.0.16 (netstandard2.0, netstandard2.1, net462, net480) and 8.0.0 → 10.0.16 (net8.0). New transitive packages: Microsoft.Bcl.Cryptography (all targets), System.Formats.Asn1 (net462, net480, net8.0) and System.ValueTuple (net462, net480).
- ZUGFeRD.Validation: AngleSharp 1.5.2 → 1.11.1.
- Tests: Microsoft.NET.Test.Sdk 17.12.0/18.0.1 → 18.13.0, MSTest 3.6.3 → 4.5.3 (ZUGFeRD.PDF.Test), MSTest.TestAdapter and MSTest.TestFramework 4.0.2 → 4.5.3, coverlet.collector 6.0.4 → 10.1.1; ZUGFeRD.PDF.Test pins System.Text.Json 10.0.16 (10.0.10 via MSTest).
- Unchanged: SaxonCS-HE 13.0.0 (13.1.0 targets net10.0 only), EPPlus 7.5.0 (8.x requires setting a licence through `ExcelPackage.License`).
