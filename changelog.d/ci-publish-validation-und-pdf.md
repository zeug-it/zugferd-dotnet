## Publish ZeugIT.ZUGFeRD.PDF and ZeugIT.ZUGFeRD.Validation with the core package

- `publish.yml` tests, packs and pushes `ZeugIT.ZUGFeRD`, `ZeugIT.ZUGFeRD.PDF` and `ZeugIT.ZUGFeRD.Validation` in one run with the same version; PDF and Validation depend on that core version. A rerun skips packages already pushed (`--skip-duplicate`).
- The publish tests now also run the PDF tests (except the two Arial font tests, issue #53) and the Schematron tests on Linux.
- `ZeugIT.ZUGFeRD.Validation` gets symbol packages, Source Link metadata and tags like the core package; all three projects default to version `2.0.0-preview.3`, release notes point to GitHub releases.
- The Validation README names Saxon as its MPL-2.0 attribution requires.
