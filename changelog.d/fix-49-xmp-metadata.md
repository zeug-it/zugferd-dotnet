## Correct the PDF/A-3 metadata of SaveToPdf

- ZUGFeRD 2.0: the PDF/A extension schema declares the namespace of the written properties (`urn:zugferd:pdfa:CrossIndustryDocument:invoice:2p0#`). Before, every ZUGFeRD 2.0 PDF failed veraPDF.
- All versions declare PDF/A-3**b** instead of 3a: the content is not tagged. The empty structure tree and `/MarkInfo` are no longer written.
- ZUGFeRD 1.0 writes the conformance level `COMFORT` instead of `EN 16931`. `Profile.XRechnung1` writes `fx:Version` `1p2` instead of `1.0` (ZUGFeRD 2.1.1 technical supplement, reference profiles).
- `GetXMPName` and the timestamps no longer depend on the current culture; the attachment's `/ModDate` is written in UTC instead of UTC digits with the local offset.
- The product name in the metadata is `zugferd-dotnet`; Info `/Creator` and `/Producer` match `xmp:CreatorTool` and `pdf:Producer`. The attachment description names ZUGFeRD, Factur-X or XRechnung.
- New `SaveToPdf` / `SaveToPdfAsync` overloads with `documentTitle` and `documentDescription`; the values are XML-escaped.
