<#
  Carica una release di Forgia su itch.io con butler.

  Prima volta:
    1. Scarica butler da https://itchio.itch.io/butler e metti butler.exe nel PATH (o in questa cartella).
    2. butler login        (si apre il browser per autorizzarlo)
    3. Crea la pagina del progetto su itch.io (vedi PAGINA-ITCH.md), anche come Draft.

  Uso:
    .\carica-su-itch.ps1 -Versione 0.15.1 -Utente nemo-089
    .\carica-su-itch.ps1 -Versione 0.15.1 -Utente nemo-089 -Prova   (mostra cosa farebbe, senza caricare)
#>
param(
    [Parameter(Mandatory = $true)][string]$Versione,
    [string]$Utente = "nemo-089",   # il nome dell'indirizzo (nemo-089.itch.io), non «Nemo_089»
    [string]$Progetto = "forgia",
    [switch]$Prova
)
$ErrorActionPreference = "Stop"

$butler = Get-Command butler -ErrorAction SilentlyContinue
if (-not $butler -and (Test-Path "$PSScriptRoot\butler.exe")) { $butler = Get-Item "$PSScriptRoot\butler.exe" }
if (-not $butler) { throw "butler non trovato: scaricalo da https://itchio.itch.io/butler" }

$base = "https://github.com/Razor089/forgia-avventure/releases/download/v$Versione"
$lavoro = Join-Path $env:TEMP "forgia-itch-$Versione"
New-Item -ItemType Directory -Force $lavoro | Out-Null

# file della release -> canale itch.io (il nome del canale decide la piattaforma al primo caricamento)
$canali = [ordered]@{
    "Forgia-v$Versione-windows.zip"   = "windows"
    "Forgia-v$Versione-mac-arm64.zip" = "mac-arm64"
    "Forgia-v$Versione-mac-x64.zip"   = "mac-intel"
    "Forgia-v$Versione-manuale.pdf"   = "manuale"
}

foreach ($file in $canali.Keys) {
    $locale = Join-Path $lavoro $file
    if (-not (Test-Path $locale)) {
        Write-Host "Scarico $file..."
        Invoke-WebRequest "$base/$file" -OutFile $locale
    }
    $destinazione = "$Utente/$Progetto`:$($canali[$file])"
    # butler carica cartelle o zip; il PDF va messo in una cartella sua
    $daCaricare = $locale
    if ($file -like "*.pdf") {
        $cartella = Join-Path $lavoro "manuale"
        New-Item -ItemType Directory -Force $cartella | Out-Null
        Copy-Item $locale (Join-Path $cartella "Forgia-manuale.pdf") -Force
        $daCaricare = $cartella
    }
    Write-Host "butler push $daCaricare $destinazione --userversion $Versione"
    if (-not $Prova) { & $butler push $daCaricare $destinazione --userversion $Versione }
}

if (-not $Prova) {
    Write-Host "`nFatto. Stato dei canali:"
    & $butler status "$Utente/$Progetto"
}
