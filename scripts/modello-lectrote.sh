#!/usr/bin/env bash
# Costruisce il modello dell'app Lectrote che Forgia usa per "Esporta l'app".
# Uso: scripts/modello-lectrote.sh <win32-x64|darwin-universal> <file-zip-di-uscita>
# Richiede node, npm, python3, git (e 7z su Windows). LECTROTE_COMMIT fissa la versione di Lectrote.
set -euo pipefail
cd "$(dirname "$0")/.."
TARGET="$1"; ZIP="$(mkdir -p "$(dirname "$2")" && cd "$(dirname "$2")" && pwd)/$(basename "$2")"
COMMIT="${LECTROTE_COMMIT:-a7ce3015ee1a250d62690baae1e4ca23453aae05}"
LT="$(mktemp -d)/lt"
git clone -q https://github.com/erkyrath/lectrote.git "$LT"
cp -r lectrote "$LT/gioco"
cd "$LT"
git checkout -q "$COMMIT"
git submodule update --init --depth 1
if [ "${RUNNER_OS:-}" = "Windows" ] || [[ "$(uname -s)" == MINGW* ]]; then
  # gli script npm di Lectrote sono per bash; electron-packager su Windows è un .cmd
  npm config set script-shell "$(cygpath -w "$(command -v bash)")"
  python - <<'PY'
s = open('makedist.py').read()
s = s.replace("cmd = 'node_modules/.bin/electron-packager'",
              "cmd = os.path.join('node_modules', '.bin', 'electron-packager.cmd')")
open('makedist.py', 'w').write(s)
PY
fi
npm install --no-audit --no-fund
python makedist.py --game gioco -b "$TARGET"
DIST="dist/Avventura-$TARGET"
test -d "$DIST"
rm -f "$ZIP"
if [ "$TARGET" = "darwin-universal" ]; then
  codesign --force --deep --sign - "$DIST/Avventura.app"
  codesign --verify --deep "$DIST/Avventura.app"
  ditto -c -k --keepParent "$DIST" "$ZIP"
else
  (cd dist && 7z a -tzip "$ZIP" "Avventura-$TARGET" > /dev/null)
fi
ls -la "$ZIP"
