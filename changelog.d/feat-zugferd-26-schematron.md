## Validate ZUGFeRD 2.6 / Factur-X 1.10.0 with the official Schematron rules

- `SchematronValidator.Validate(xml, ZUGFeRDVersion.Version26)` runs the five official Factur-X 1.10.0 stylesheets and codedb files from `documentation/zugferd26de`, embedded unchanged next to the 1.09.2 rules. Compiled rules are cached per version and profile; `Version252` (default) is unchanged.
- Tests: all 61 Factur-X samples of the 2.6 package pass; `Version26` writer output passes in all five profiles; BR-CO-09 shows each version uses its own rules. The 2.5.2 results are unchanged (57 samples, 2 warnings).
- Package size: `ZeugIT.ZUGFeRD.Validation` nupkg 220 KB -> 432 KB, DLL 4.0 MB -> 8.4 MB.
