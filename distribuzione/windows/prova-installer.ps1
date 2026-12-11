# Prova l'installer (solo nella CI: installa davvero Forgia). Testo senza accenti: PowerShell 5.1 legge i file senza BOM come ANSI.
param([string]$Setup)
$ErrorActionPreference = 'Stop'
$base = Join-Path $env:RUNNER_TEMP 'prova installer'
Remove-Item $base -Recurse -Force -ErrorAction SilentlyContinue
$chiave = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\ForgiaEditor'

function Installa([string]$cartella) {
    $p = Start-Process $Setup "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /LOG=`"$env:RUNNER_TEMP\installer.log`" /DIR=`"$cartella`"" -PassThru
    if (-not $p.WaitForExit(300000)) { $p.Kill(); throw "L'installer non termina: $cartella" }
    Write-Host "$cartella -> codice $($p.ExitCode)"
    $p.ExitCode
}
function Verifica([bool]$ok, [string]$cosa) {
    if (-not $ok) { Get-Content "$env:RUNNER_TEMP\installer.log" -Tail 40 | Out-Host; throw "FALLITA: $cosa" }
    Write-Host "OK: $cosa"
}
function InstallataIn([string]$c) {
    (Test-Path "$c\Update.exe") -and (Test-Path "$c\current\Forgia.exe") -and
        ((Get-ItemProperty $chiave).InstallLocation.Trim('"').TrimEnd('\') -eq $c)
}

$piena = "$base\piena"
New-Item -ItemType Directory $piena | Out-Null
Set-Content "$piena\prezioso.txt" 'tesi di laurea'
Verifica ((Installa $piena) -ne 0) 'una cartella con altri file viene rifiutata'
Verifica (Test-Path "$piena\prezioso.txt") 'i file che conteneva sono intatti'

$uno = "$base\uno\Forgia"
Verifica ((Installa $uno) -eq 0) 'installa nella cartella scelta'
Verifica (InstallataIn $uno) 'Forgia e nella cartella scelta'
Verifica ((Installa $uno) -eq 0) 'reinstalla sopra se stessa'
Verifica (InstallataIn $uno) 'Forgia c''e ancora'

Set-Content "$uno\appunti.txt" 'x'
$due = "$base\due\Forgia"
Verifica ((Installa $due) -ne 0) 'non si sposta se la vecchia cartella contiene altri file'
Verifica (Test-Path "$uno\appunti.txt") 'i file nella vecchia cartella sono intatti'
Remove-Item "$uno\appunti.txt"

Verifica ((Installa $due) -eq 0) 'si sposta in un''altra cartella'
Verifica (InstallataIn $due) 'Forgia e nella nuova cartella'
Verifica (-not (Test-Path "$uno\current\Forgia.exe")) 'la vecchia copia e stata tolta'

$app = Start-Process "$due\current\Forgia.exe" -PassThru
Start-Sleep 8
Verifica (-not $app.HasExited) 'Forgia si avvia'
Verifica ((Installa $due) -ne 0) 'con Forgia aperta non installa'
Verifica (-not $app.HasExited) 'e non la chiude'
$app.Kill(); $app.WaitForExit()

Start-Process "$due\Update.exe" '--uninstall --silent' -Wait
Verifica (-not (Test-Path "$due\current\Forgia.exe")) 'si disinstalla'
exit 0
