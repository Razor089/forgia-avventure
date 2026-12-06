#!/usr/bin/env bash
# Genera gli SVG dei diagrammi per il manuale da docs/sviluppo/diagrammi/*.mmd (Mermaid).
# Uso: scripts/diagrammi.sh [percorso-di-chrome]
# Richiede Node.js; mermaid-cli viene scaricato con npx (senza il Chromium di Puppeteer:
# usa il Chrome indicato, o quello di sistema).
set -euo pipefail
cd "$(dirname "$0")/.."
CHROME="${1:-$(command -v google-chrome || command -v chromium || echo /usr/bin/google-chrome)}"
CONF=$(mktemp -d)
echo "{\"executablePath\":\"$CHROME\",\"args\":[\"--no-sandbox\"]}" > "$CONF/puppeteer.json"
cat > "$CONF/mermaid.json" <<'JSON'
{ "theme": "base",
  "themeVariables": { "fontFamily": "Georgia, serif", "primaryColor": "#f1e3c3", "primaryBorderColor": "#8e1b1b",
                      "primaryTextColor": "#2b1d12", "lineColor": "#7a5a1e", "secondaryColor": "#e2cc9a",
                      "tertiaryColor": "#fbf5e6", "noteBkgColor": "#fff6d8", "actorBkg": "#f1e3c3", "actorBorder": "#8e1b1b" } }
JSON
mkdir -p docs/manuale/img
for f in docs/sviluppo/diagrammi/*.mmd; do
  out="docs/manuale/img/diag_$(basename "${f%.mmd}").svg"
  PUPPETEER_SKIP_DOWNLOAD=1 npx -y -p @mermaid-js/mermaid-cli@11 mmdc -q -p "$CONF/puppeteer.json" -c "$CONF/mermaid.json" -b white -i "$f" -o "$out"
  echo "$f -> $out"
done
