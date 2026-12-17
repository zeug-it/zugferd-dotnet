## Read CII date format 205

- CII reader (ZUGFeRD 1.x, 2.0, 2.1 to 2.6): `DateTimeString` with `format="205"` was read as null, so the date was lost when the invoice was saved again. `CCYYMMDDHHMM` and `CCYYMMDDHHMM±HHMM` are now read (clock time as written, offset not applied). Other 205 values go through the existing fallback as before.
- Writer unchanged: dates are still written as `102`, so the time part is not written back.
- Open: the FeRD 2.6 package documents 205 in three different ways (code list, schematron regex, schematron message); see `docs/zugferd-details.md`.
