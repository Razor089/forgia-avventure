#!/usr/bin/env bash
# Crea Forgia.app (firmata ad-hoc) e lo zip per macOS.
# Uso: scripts/pacchetto-mac.sh <cartella-publish> <inform6> <architettura> <file-zip>
set -euo pipefail
cd "$(dirname "$0")/.."
PUB="$1"; INFORM6="$2"; ARCH="$3"; ZIP="$4"
VERSIONE=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' src/Forgia.Mac/Forgia.Mac.csproj)
LAVORO="$(mktemp -d)/Forgia"
APP="$LAVORO/Forgia.app"
mkdir -p "$APP/Contents/MacOS/strumenti" "$APP/Contents/Resources"
cp -R "$PUB"/. "$APP/Contents/MacOS/"
cp "$INFORM6" "$APP/Contents/MacOS/strumenti/inform6"
chmod +x "$APP/Contents/MacOS/strumenti/inform6" "$APP/Contents/MacOS/Forgia"
cp grafica/forgia.icns "$APP/Contents/Resources/Forgia.icns"
# modelli dell'app Lectrote per "Esporta l'app" (se presenti)
if ls modelli/lectrote-*.zip >/dev/null 2>&1; then
  mkdir -p "$APP/Contents/Resources/lectrote" && cp modelli/lectrote-*.zip "$APP/Contents/Resources/lectrote/"
fi
[ -f Manuale.pdf ] && cp Manuale.pdf "$APP/Contents/MacOS/" && cp Manuale.pdf "$LAVORO/"
cat > "$APP/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>Forgia</string>
  <key>CFBundleDisplayName</key><string>Forgia</string>
  <key>CFBundleIdentifier</key><string>io.github.razor089.forgia</string>
  <key>CFBundleExecutable</key><string>Forgia</string>
  <key>CFBundleIconFile</key><string>Forgia</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>$VERSIONE</string>
  <key>CFBundleVersion</key><string>$VERSIONE</string>
  <key>LSMinimumSystemVersion</key><string>11.0</string>
  <key>NSHighResolutionCapable</key><true/>
  <key>LSApplicationCategoryType</key><string>public.app-category.developer-tools</string>
</dict>
</plist>
PLIST
cp LEGGIMI-MAC.txt "$LAVORO/LEGGIMI.txt"
# firma ad-hoc: prima gli eseguibili interni, poi l'app
codesign --force --sign - "$APP/Contents/MacOS/strumenti/inform6"
codesign --force --deep --sign - "$APP"
codesign --verify --deep "$APP"
rm -f "$ZIP"
ditto -c -k --keepParent "$LAVORO" "$ZIP"
echo "Creato $ZIP ($ARCH, versione $VERSIONE)"
