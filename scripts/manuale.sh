#!/usr/bin/env bash
# Genera Manuale.pdf da docs/manuale/manuale.html con Chrome headless.
# Uso: scripts/manuale.sh <file-pdf-di-uscita> [percorso-chrome]
set -euo pipefail
cd "$(dirname "$0")/.."
USCITA="$1"
CHROME="${2:-google-chrome}"
VERSIONE=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' src/Forgia.App/Forgia.App.csproj)
DATA=$(LC_ALL=C date +%d/%m/%Y)
TMP=docs/manuale/_manuale.html
sed -e "s/{{VERSIONE}}/$VERSIONE/g" -e "s:{{DATA}}:$DATA:g" docs/manuale/manuale.html > "$TMP"
PROFILO="$(mktemp -d)"
PERCORSO="$(pwd)/$TMP"; DEST="$USCITA"
if command -v cygpath >/dev/null 2>&1; then
  PERCORSO="$(cygpath -m "$PERCORSO")"; DEST="$(cygpath -m "$(realpath -m "$USCITA")")"; PROFILO="$(cygpath -m "$PROFILO")"
fi
"$CHROME" --headless=new --disable-gpu --no-sandbox --no-first-run --user-data-dir="$PROFILO" \
  --no-pdf-header-footer --print-to-pdf="$DEST" "file:///${PERCORSO#/}"
rm -rf "$TMP" "$PROFILO"
test -s "$USCITA"
echo "Manuale $VERSIONE -> $USCITA"
