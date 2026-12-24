# ZUGFeRD 2.5.2 PDF/A preservation

`InvoicePdfProcessor.SaveToPdfA3Async` is an opt-in preservation API for
`Version252`, CII, and the Minimum, BasicWL, Basic, Comfort, Extended and current
XRechnung profiles. The older `SaveToPdf` / `SaveToPdfAsync` methods reject
Version252, and they reject UBL with an `ArgumentException`. They embed missing
fonts from the machine and throw a `SaveFailedException` if a used font cannot be
embedded (see [getting started](getting-started.md#working-with-zugferd-pdf-files)).

The source must already pass independent PDF/A-3b validation. This API opens it
in PDFsharp-extended Modify mode, preserving its pages and embedded fonts rather
than attempting to convert ordinary PDFs. It preserves output intents, bookmarks,
structure, unrelated XMP, compatible extension schemas and ordinary document
support attachments. It emits a PDF/A-3B identification and validates the staged
result against the fixed 3b profile before writing any destination bytes.

```csharp
// .NET 8: configure the trusted veraPDF executable explicitly.
var verifier = new VeraPdfA3Verifier("/opt/verapdf/verapdf", TimeSpan.FromSeconds(60));
using var source = File.OpenRead("already-pdfa3.pdf");
using var result = new MemoryStream();
await InvoicePdfProcessor.SaveToPdfA3Async(result, ZUGFeRDVersion.Version252,
    Profile.Comfort, ZUGFeRDFormats.CII, source, invoice, verifier,
    CancellationToken.None);
// Only a successful call yields a verified result. Persist it as appropriate.
```

All library targets expose the `IPdfA3Verifier` contract. Its implementation must
validate the complete PDF/A-3b requirements independently; reading an XMP label
is insufficient. A callback returning true without verification defeats this
contract. The supplied .NET 8 `VeraPdfA3Verifier` was tested against veraPDF CLI
1.30.0. It accepts a configured absolute executable path, invokes it directly
without a shell or configurable arguments, fixes `--flavour 3b --format xml`,
bounds reports, drains stdout/stderr concurrently and enforces a finite timeout.
`.bat`/`.cmd` shell wrappers such as the installer's `verapdf.bat` are not
supported, because Windows starts them through `cmd.exe`. Instead, run the CLI jar
of the veraPDF installation with Java, the same on Windows, Linux and macOS:

```csharp
// java -jar <cli jar> with the same fixed arguments; both paths absolute, no shell.
var verifier = VeraPdfA3Verifier.ForCliJar(
    @"C:\path\to\jre\bin\java.exe",
    @"C:\path\to\veraPDF\bin\cli-1.30.4.jar");
```

The jar (`bin/cli-{version}.jar`, `Main-Class: org.verapdf.apps.GreenfieldCliWrapper`)
gives the same result as the `verapdf` script. The exit code and the XML report are
both evaluated, as for the executable path. On older targets supply an
independently implemented verifier.

The adapter requires exactly one normal job, the `PDF/A-3b validation profile`,
`isCompliant="true"`, and a consistent successful batch summary. Tool errors,
malformed/oversized reports, timeout and missing tools fail closed. It does not
repair files or resolve XML external entities. A timeout/cancellation attempts to
terminate the process tree and bounds waiting for termination. If temporary-file
cleanup fails during another error, that original error is retained and its
`Data["VeraPdfTemporaryDirectory"]` identifies the directory requiring cleanup.
The timeout covers only the veraPDF process and does not impose an operating-system
memory limit.

## Untrusted source PDFs

`SaveToPdfA3Async` checks and parses the source in your process: PDFsharp-extended
1.4.0 opens it after the verifier has accepted it. A crafted PDF can crash the
process with a stack overflow that cannot be caught, hang, or use excessive memory
and CPU time. The cancellation token does not interrupt the parser. Encrypted PDFs
and PDFs that nest arrays and dictionaries deeper than 256 levels are rejected
before the verifier is called, but these checks catch only known cases. Process
untrusted PDFs in a separate process with memory and time limits; an API for process
isolation is planned for 2.1.0. Details and the open issues:
[PDFs from untrusted sources](getting-started.md#pdfs-from-untrusted-sources).

## Packaging and limits

- Factur-X profiles use `factur-x.xml`, namespace
  `urn:factur-x:pdfa:CrossIndustryDocument:invoice:1p0#`, Version `1.0`, and the
  case-sensitive conformance names. Minimum/BasicWL use `/Data`; Basic/Comfort/
  Extended use `/Alternative` for the German variant.
- Current XRechnung uses `xrechnung.xml`, Version `3.0`, conformance `XRECHNUNG`
  and `/Alternative`. XRechnung1, EReporting and UBL are rejected.
- The invoice is referenced from both catalog `/AF` and `/Names/EmbeddedFiles`.
  One known prior invoice (`factur-x.xml`, `xrechnung.xml`, or
  `zugferd-invoice.xml`, case-insensitive) is replaced. Structurally identical
  duplicate catalog associations, present in the official B01 example, are
  collapsed. Other support attachments remain.
- Only flat EmbeddedFiles name trees are accepted. Nested `/Kids`, inconsistent
  filenames or invoice associations, multiple invoices, shared invoice streams,
  unknown invoice filenames in XMP, legacy ZUGFeRD XMP namespaces, forms,
  signatures, PDF/UA claims, noncatalog associated files and attachment
  annotations are rejected before destination writes. This is intentionally a
  bounded preservation path, not an arbitrary PDF conversion service.
- Source and destination must be distinct streams; passing the same stream is rejected before reading it.
- Existing raw input size/decompression limits also apply. Source and output
  validation failures and cancellation before the final write leave the
  destination bytes and position unchanged. Success rewinds and truncates a
  seekable destination; a nonseekable destination must be fresh. The final stream
  write is not transactional if destination I/O fails. The API does not provide
  a file-path overload or an atomic file-replacement guarantee.
- PDF/A validation checks the PDF container. It does not establish XSD or
  Schematron validity of the invoice, or that its business data agrees with the
  rendered pages. The caller must supply matching invoice content and validate
  the XML separately. No PDF/A-3A/3U or PDF/UA conformance is claimed for output.

Packaging source: bundled `documentation/zugferd252de/Dokumentation/0_FACTUR-X
1.09.2 DE.pdf`, pp. 29–34 and 75–76. veraPDF invocation/report semantics:
<https://docs.verapdf.org/cli/validation/>.

Version252 Comfort/Extended seller and buyer contacts with both a person and a
department serialize as one `PersonName` containing `person, department`, as
required by published CII-SR-465/466 (one BT-41/BT-56). Standalone person or
department values retain their own element. This does not change older targets,
XRechnung, manufacturer contacts or other parties, and does not modify caller
objects or repair arbitrary XML supplied to the validator.

## Using a PDF/A-3b created with QuestPDF

`ZUGFeRD.Validation.Test/QuestPdfFacturXTests.cs` verifies this recipe with veraPDF
(3b), the official Schematron on the embedded XML and `InvoicePdfProcessor.LoadFromPdf`
(QuestPDF 2026.9.2, Comfort, Version252):

1. Save the XML with `invoice.Save(stream, ZUGFeRDVersion.Version252, Profile.Comfort, ZUGFeRDFormats.CII)`.
2. Generate the visual PDF with `DocumentSettings { PDFA_Conformance = PDFA_Conformance.PDFA_3B }`.
3. `DocumentOperation.LoadFile(...).AddAttachment(...)` with `AttachmentName = "factur-x.xml"`,
   `MimeType = "text/xml"` and `Relationship = Alternative` (required in Germany for
   BASIC, EN 16931 and EXTENDED; Minimum/BasicWL use `Data`). The QuestPDF example uses `Source`.
4. `ExtendMetadata(...)` with two complete `rdf:Description` elements: the Factur-X PDF/A
   extension schema and the `fx:` properties (`DocumentType`, `DocumentFileName`, `Version` `1.0`,
   `ConformanceLevel` such as `EN 16931`), as in `ZUGFeRD.PDF/Resources/PdfMetadataTemplate-2.3.xml`.
   QuestPDF inserts the text directly into `rdf:RDF`; bare properties make the XMP
   unreadable and veraPDF fails rules 6.6.2.1-4/-5 and 6.6.4-1.

## Verification

Portable tests use a verifier probe to test staging, rejection and preservation.
For independent integration tests, explicitly configure the tool:

```sh
VERAPDF_EXECUTABLE=/absolute/path/to/verapdf dotnet test ZUGFeRD.PDF.Test
```

For the Java launcher set `JAVA_EXECUTABLE=/absolute/path/to/java` and
`VERAPDF_CLI_JAR=/absolute/path/to/cli-{version}.jar`.

Without these variables the real-tool tests report inconclusive. The integration
suite rejects `dummy.pdf`, accepts the bundled official
`Beispiele/2. BASIC/B01_Einfach/B01_01_Einfach_fx.pdf`, and validates exports of all
six supported profiles, including a preserved supporting attachment and bookmark.
Optional `PDFA_TEST_ARTIFACTS=/absolute/output/directory` retains profile exports
for independent inspection. These tool tests establish PDF/A results only.
