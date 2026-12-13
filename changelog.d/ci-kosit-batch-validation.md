## Add KoSIT batch check of the XRechnung and EN 16931 output

- Add `scripts/kosit-check.sh`: validates the writer output for six targets (2.3 Comfort/XRechnung in CII and UBL, 2.5.2 Comfort/XRechnung CII) with KoSIT validator 1.6.3 and configuration 2026-08-31 (XRechnung 3.0.2), both pinned by SHA-256. Only outputs whose source the validator accepts count; the rejection rule IDs are ratcheted against `scripts/kosit-baseline.tsv` (925 rejected outputs at introduction). New findings fail, fixed ones are reported.
- Golden output tests copy each source next to its outputs when `GOLDEN_OUT` is set.
- Add the `KoSIT` pull request workflow (path filter, not a required check). Before: no KoSIT check; existing `.NET` workflow 2 min 38 s to 3 min 46 s. New workflow on hosted CI: OPEN until the first run; local run 2 min 41 s (macOS, .NET 10 roll-forward, Java 27).
