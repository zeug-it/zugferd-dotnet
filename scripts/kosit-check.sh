#!/bin/sh
# KoSIT batch check: validates the writer output for the XRechnung 3.0 / EN 16931 targets with the
# KoSIT validator and compares the findings with scripts/kosit-baseline.tsv (ratchet).
#
#   scripts/kosit-check.sh                    check against the baseline
#   scripts/kosit-check.sh --update-baseline  rewrite the baseline from the current output
#
# Variables: JAVA (default java), KOSIT_DIR (download cache, default ~/.cache/kosit),
# KOSIT_WORK (the check works in $KOSIT_WORK/kosit-check and keeps it; default a new temp directory,
# deleted on success). Needs dotnet, java, curl, unzip, awk.
#
# Gate: only outputs whose original (source) is accepted by the validator count; an output of an
# input that KoSIT already rejects says nothing about the writer. The validator exit code is not
# used (it is the number of rejections modulo 256); the reports are evaluated instead.
# The scenario that accepted the source narrows the gate further:
# - "XRechnung Extension" scenario (e.g. BG-DEX-09 third-party payment, sub invoice lines): the
#   source uses extension content that the plain targets cannot carry; none of its outputs is gated.
# - no XRechnung scenario (plain EN 16931): its *_XRechnung_* outputs are not gated, since the source
#   lacks XRechnung mandatory data (e.g. BR-DE-2); its Comfort outputs are.
# - scripts/kosit-accepted.tsv lists rule IDs that are accepted when converting between syntaxes:
#   <rule ID><TAB><source syntax>><target syntax><TAB><reason>, e.g. BR-E-01<TAB>UBL>CII<TAB>...
#   The source syntax comes from its scenario name, the target syntax from the output name. Accepted
#   findings are neither new findings nor baseline entries; an entry that matches nothing is reported.
#
# Rule IDs: the @code of every rep:message whose effective level is error. The effective level is the
# scenario's customLevel for that code if one is set, else the message @level: the report keeps the
# Schematron level (CII-SR-465 is "warning" there), but the XRechnung CII scenario raises it to error via
# customLevel and rejects on it, while BR-CL-21/23 are lowered to warning. So the IDs are exactly the
# causes of a rejection; warnings and information messages (e.g. BR-DE-TMP-32) are not tracked. A
# rejected output without such a message is recorded as NO-SCENARIO (no scenario matched) or REJECTED.
# A gated target output that was not written is MISSING[:exception type from _failures.txt];
# an *_XRechnung_* output whose matched scenario name lacks "XRechnung" is WRONG-SCENARIO.
# XSD errors are tracked by their code (e.g. cvc-complex-type.2.4.a), not by element.
#
# Baseline line: <output name><TAB><rule IDs, comma-separated>, sorted. Compared per (output, rule ID):
# a pair that is not in the baseline fails the check; a baseline pair that no longer occurs is
# reported as a notice only.
set -eu

KOSIT_VALIDATOR=validator-1.6.3-standalone.jar
KOSIT_VALIDATOR_URL=https://github.com/itplr-kosit/validator/releases/download/v1.6.3/$KOSIT_VALIDATOR
KOSIT_VALIDATOR_SHA256=799e64befca97d4080e03608c80b85dd5a5ecc5f4ae4f35d1116ec2855b9a7c9
KOSIT_CONFIG=xrechnung-3.0.2-validator-configuration-2026-08-31.zip
KOSIT_CONFIG_URL=https://github.com/itplr-kosit/validator-configuration-xrechnung/releases/download/v2026-08-31/$KOSIT_CONFIG
KOSIT_CONFIG_SHA256=2530cd107c414511c5d0462ec10f886910395abfca820db82e83d70bf01221a8
TARGETS="230_Comfort_CII 230_Comfort_UBL 230_XRechnung_CII 230_XRechnung_UBL 252_Comfort_CII 252_XRechnung_CII"

update=false
case "${1:-}" in
  --update-baseline) update=true ;;
  "") ;;
  *) echo "usage: $0 [--update-baseline]" >&2; exit 2 ;;
esac

root=$(cd "$(dirname "$0")/.." && pwd)
baseline=$root/scripts/kosit-baseline.tsv
accepted=$root/scripts/kosit-accepted.tsv
# a malformed entry would silently accept nothing or everything
awk -F '\t' '!/^#/ && (NF != 3 || $1 == "" || $2 !~ /^(CII|UBL)>(CII|UBL)$/ || $3 == "") { print FILENAME ":" FNR ": expected <rule ID><TAB><CII|UBL>><CII|UBL><TAB><reason>" >"/dev/stderr"; bad = 1 }
  END { exit bad }' "$accepted"
JAVA=${JAVA:-java}
KOSIT_DIR=${KOSIT_DIR:-${XDG_CACHE_HOME:-$HOME/.cache}/kosit}
if [ -n "${KOSIT_WORK:-}" ]; then
  # only this subdirectory of KOSIT_WORK is ever deleted
  work=$KOSIT_WORK/kosit-check; own=false
  rm -rf "$work"; mkdir -p "$work"
else
  work=$(mktemp -d); own=true
fi
mkdir -p "$KOSIT_DIR"
mkdir "$work/golden" "$work/in" "$work/out" "$work/cfg"
cleanup() {
  rc=$?
  # the golden output is ~0.5 GB; inputs are copies of it
  rm -rf "$work/golden" "$work/in"
  if [ "$rc" -ne 0 ]; then echo "work directory kept: $work" >&2
  elif $own; then rm -rf "$work"; fi
}
trap cleanup EXIT

if command -v sha256sum >/dev/null 2>&1; then sha256="sha256sum"; else sha256="shasum -a 256"; fi
verify() { (cd "$KOSIT_DIR" && printf '%s  %s\n' "$2" "$1" | $sha256 -c -); }
for f in "$KOSIT_VALIDATOR $KOSIT_VALIDATOR_URL $KOSIT_VALIDATOR_SHA256" "$KOSIT_CONFIG $KOSIT_CONFIG_URL $KOSIT_CONFIG_SHA256"; do
  set -- $f
  if [ ! -f "$KOSIT_DIR/$1" ]; then
    # only a complete file with the pinned hash enters the cache
    curl -fsSL --proto =https --proto-redir =https -o "$KOSIT_DIR/$1.part" "$2"
    verify "$1.part" "$3"
    mv "$KOSIT_DIR/$1.part" "$KOSIT_DIR/$1"
  fi
  # always checked, also for a cached file
  verify "$1" "$3"
done
(cd "$work/cfg" && unzip -q "$KOSIT_DIR/$KOSIT_CONFIG")

echo "writing golden output"
# the test project targets net8.0; roll forward where only a newer runtime is installed
GOLDEN_OUT="$work/golden" DOTNET_ROLL_FORWARD=${DOTNET_ROLL_FORWARD:-Major} \
  dotnet test "$root/ZUGFeRD.Test/ZUGFeRD.Test.csproj" --filter FullyQualifiedName~GoldenOutputTests >"$work/dotnet-test.log" 2>&1 \
  || { tail -40 "$work/dotnet-test.log" >&2; exit 1; }

for t in $TARGETS; do
  find "$work/golden" -name "*_$t.xml" -exec sh -c 'cp "$@" "$0"' "$work/in" {} +
done
# all sources, so an accepted source without outputs is noticed
find "$work/golden" -name '*_source.xml' -exec sh -c 'cp "$@" "$0"' "$work/in" {} +
inputs=$(ls "$work/in" | wc -l | tr -d ' ')
echo "validating $inputs files"

"$JAVA" -jar "$KOSIT_DIR/$KOSIT_VALIDATOR" -s "$work/cfg/scenarios.xml" -r "$work/cfg" -o "$work/out" "$work/in" \
  >"$work/validator.log" 2>&1 || true
reports=$(ls "$work/out" | grep -c -- '-report\.xml$' || true)
if [ "$inputs" -eq 0 ] || [ "$reports" -ne "$inputs" ]; then
  tail -40 "$work/validator.log" >&2
  echo "error: $reports reports for $inputs inputs" >&2
  exit 1
fi

# one line per report: "S <name> accept|reject <scenario class> <syntax>" and "F <name> <rule ID>" per
# finding; scenario class: ext (XRechnung Extension), xr (other XRechnung), en (EN 16931 only), none
find "$work/out" -name '*-report.xml' -exec awk '
  function flush(   i, c, lvl, found, errors) {
    if (name == "") return
    print "S", name, status, \
      (noscenario ? "none" : scenario ~ /XRechnung Extension/ ? "ext" : scenario ~ /XRechnung/ ? "xr" : "en"), \
      (scenario ~ /UBL/ ? "UBL" : scenario ~ /CII/ ? "CII" : "-")
    for (i = 1; i <= nmsg; i++) {
      c = msgcode[i]; lvl = (c in custom) ? custom[c] : msglevel[i]
      if (lvl == "error" && !(c in found)) { found[c] = 1; errors++; print "F", name, c }
    }
    if (status == "reject" && !errors) print "F", name, (noscenario ? "NO-SCENARIO" : "REJECTED")
    # an XRechnung output that only matches a plain EN 16931 scenario skips the XRechnung rules
    if (name ~ /_XRechnung_/ && !noscenario && scenario !~ /XRechnung/) print "F", name, "WRONG-SCENARIO"
  }
  function attr(tag, a,   v) {
    if (!match(tag, " " a "=\"[^\"]*\"")) return ""
    v = substr(tag, RSTART, RLENGTH); sub(/^[^"]*"/, "", v); sub(/"$/, "", v); return v
  }
  FNR == 1 {
    flush()
    name = FILENAME; sub(/.*\//, "", name); sub(/-report\.xml$/, "", name)
    status = ""; noscenario = 0; nmsg = 0; scenario = ""
    split("", custom); split("", msgcode); split("", msglevel)
  }
  {
    line = $0
    while (match(line, /<s:customLevel level="[a-z]*">[^<]*</)) {
      t = substr(line, RSTART, RLENGTH); line = substr(line, RSTART + RLENGTH)
      lvl = attr(t, "level"); sub(/^[^>]*>/, "", t); sub(/<$/, "", t); custom[t] = lvl
    }
    line = $0
    while (match(line, /<rep:message [^>]*>/)) {
      t = substr(line, RSTART, RLENGTH); line = substr(line, RSTART + RLENGTH)
      nmsg++; msgcode[nmsg] = attr(t, "code"); msglevel[nmsg] = attr(t, "level")
    }
    if (index($0, "<rep:noScenarioMatched")) noscenario = 1
    if (match($0, /<rep:scenarioMatched><s:scenario><s:name>[^<]*/)) scenario = substr($0, RSTART + 41, RLENGTH - 41)
    if (index($0, "<rep:assessment><rep:accept")) status = "accept"
    if (index($0, "<rep:assessment><rep:reject")) status = "reject"
  }
  END { flush() }
' {} + >"$work/parsed.txt"

# an empty, truncated or reformatted report has no status line or no accept/reject status
statuses=$(grep -c '^S ' "$work/parsed.txt" || true)
unknown=$(awk '$1 == "S" && $3 != "accept" && $3 != "reject" { print $2 }' "$work/parsed.txt")
accepted_sources=$(grep -c '^S [^ ]*_source accept ' "$work/parsed.txt" || true)
if [ "$statuses" -ne "$inputs" ] || [ -n "$unknown" ] || [ "$accepted_sources" -eq 0 ]; then
  echo "error: $statuses report statuses for $inputs inputs, $accepted_sources accepted sources" >&2
  [ -z "$unknown" ] || { echo "reports without accept/reject:" >&2; echo "$unknown" | sed 's/^/  /' >&2; }
  exit 1
fi

# findings of gated outputs, one line per (output, rule ID); a gated target output that was not
# written is MISSING, with the exception type from _failures.txt if the test recorded one
failures=$work/golden/_failures.txt
[ -f "$failures" ] || failures=/dev/null
summary=$work/summary.txt
awk -v targets="$TARGETS" -v failures="$failures" -v accepted="$accepted" -v summary="$summary" -v unused="$work/accepted-unused.tsv" '
  BEGIN { n = split(targets, t, " "); for (i = 1; i <= n; i++) target[t[i]] = 1 }
  FILENAME == accepted { if (!/^#/) { split($0, f, "\t"); acc[f[1] "\t" f[2]] = 0 }; next }
  FILENAME == failures { if ($2 == "load") loadfail[$1] = $3; else fail[$1] = $2; next }
  $1 == "S" { status[$2] = $3; class[$2] = $4; syntax[$2] = $5; next }
  { finding[NR] = $3; owner[NR] = $2 }
  # why an output of an accepted source is not gated, "" if it is
  function skip(key, tgt,   c) {
    c = class[key "_source"]
    if (c == "ext") return "extension"
    if (tgt ~ /_XRechnung_/ && c != "xr") return "xrechnung"
    return ""
  }
  END {
    for (i in finding) {
      split(owner[i], p, "_"); key = p[1]; tgt = substr(owner[i], length(key) + 2)
      if (!(tgt in target) || status[key "_source"] != "accept" || skip(key, tgt) != "") continue
      a = finding[i] "\t" syntax[key "_source"] ">" substr(tgt, length(tgt) - 2)
      if (a in acc) { acc[a]++; nacc++; continue }
      print owner[i] "\t" finding[i]
    }
    for (s in status) {
      if (s !~ /_source$/) continue
      if (status[s] != "accept") { src["reject"]++; continue }
      src["accept"]++; src[class[s]]++
      key = substr(s, 1, length(s) - 7)
      for (tgt in target) {
        o = key "_" tgt; why = skip(key, tgt)
        if (why != "") { notgated[why]++; continue }
        if (o in status) { out[status[o]]++; continue }
        why = (key in loadfail) ? loadfail[key] : fail[o]
        print o "\tMISSING" (why == "" ? "" : ":" why)
      }
    }
    for (a in acc) if (!acc[a]) print a >unused
    printf "sources: %d accepted (%d XRechnung, %d XRechnung Extension, %d EN 16931 only), %d rejected\n", \
      src["accept"], src["xr"], src["ext"], src["en"], src["reject"] >summary
    printf "gated outputs: %d accepted, %d rejected; not gated: %d of extension sources, %d XRechnung outputs of EN 16931 sources\n", \
      out["accept"], out["reject"], notgated["extension"], notgated["xrechnung"] >summary
    printf "accepted findings (kosit-accepted.tsv): %d\n", nacc >summary
  }
' "$accepted" "$failures" "$work/parsed.txt" | LC_ALL=C sort -u >"$work/current-pairs.tsv"
# most are expected: a version/format/profile combination the writer rejects (UnsupportedException), an XRechnung
# output of a source without BT-10/34/49 (MissingDataException), or a source that does not load (XmlException).
# Only a gated target output that is missing counts (see below), so the total alone says nothing.
echo "golden test failures: $(wc -l <"$failures" | tr -d ' ') ($(awk '{ n[$NF]++ } END { for (e in n) { printf "%s%s %d", s, e, n[e]; s = ", " } }' "$failures"), of which unloadable sources: $(grep -c ' load ' "$failures" || true)); missing gated target outputs: $(grep -c "$(printf '\t')MISSING" "$work/current-pairs.tsv" || true)" >>"$summary"
echo "findings (output, rule ID): $(wc -l <"$work/current-pairs.tsv" | tr -d ' ')" >>"$summary"
if [ -s "$work/accepted-unused.tsv" ]; then
  echo "notice: entries of scripts/kosit-accepted.tsv that matched no finding; remove them:"
  LC_ALL=C sort "$work/accepted-unused.tsv" | sed 's/^/  /'
fi

if $update; then
  # one line per output: name<TAB>rule IDs, comma-separated
  awk -F '\t' '
    $1 != name { if (name != "") print name "\t" ids; name = $1; ids = $2; next }
    { ids = ids "," $2 }
    END { if (name != "") print name "\t" ids }
  ' "$work/current-pairs.tsv" >"$baseline"
  cat "$summary"
  echo "baseline written: $(wc -l <"$baseline" | tr -d ' ') lines"
  exit 0
fi

# compared per (output, rule ID), so fixing one rule of an output is not a new finding
awk -F '\t' '{ n = split($2, id, ","); for (i = 1; i <= n; i++) print $1 "\t" id[i] }' "$baseline" \
  | LC_ALL=C sort -u >"$work/baseline-pairs.tsv"
LC_ALL=C comm -13 "$work/baseline-pairs.tsv" "$work/current-pairs.tsv" >"$work/new.tsv"
LC_ALL=C comm -23 "$work/baseline-pairs.tsv" "$work/current-pairs.tsv" >"$work/gone.tsv"
echo "new findings: $(wc -l <"$work/new.tsv" | tr -d ' '); baseline entries no longer found: $(wc -l <"$work/gone.tsv" | tr -d ' ')" >>"$summary"
cat "$summary"
if [ -s "$work/gone.tsv" ]; then
  echo "notice: baseline entries no longer found; remove them with --update-baseline:"
  sed 's/^/  /' "$work/gone.tsv"
fi
if [ -s "$work/new.tsv" ]; then
  echo "error: findings not in the baseline:" >&2
  sed 's/^/  /' "$work/new.tsv" >&2
  { echo; echo "new findings:"; cat "$work/new.tsv"; } >>"$summary"
  mkdir "$work/new-reports"
  cut -f1 "$work/new.tsv" | sort -u | while read -r name; do
    # a MISSING output has no report
    [ ! -f "$work/out/$name-report.xml" ] || cp "$work/out/$name-report.xml" "$work/new-reports/"
  done
  exit 1
fi
