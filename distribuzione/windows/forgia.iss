; Installer di Forgia per Windows (Inno Setup 6): chiede la cartella e poi lascia installare Velopack,
; che continua a occuparsi di aggiornamenti, collegamenti e disinstallazione.
; Si compila nella CI: ISCC /DVersione=X.Y.Z /DSetupVelopack=<ForgiaEditor-win-Setup.exe> forgia.iss
;
; ATTENZIONE: Velopack svuota la cartella in cui installa e la cancella quando si disinstalla.
; Per questo sono ammesse solo cartelle nuove, vuote o con un'installazione di Forgia.

[Setup]
AppId=ForgiaEditorSetup
AppName=Forgia
AppVersion={#Versione}
AppPublisher=Nemo
VersionInfoVersion={#Versione}
DefaultDirName={code:CartellaIniziale}
PrivilegesRequired=lowest
DisableWelcomePage=no
DisableDirPage=no
DirExistsWarning=no
UsePreviousAppDir=no
DisableProgramGroupPage=yes
Uninstallable=no
ExtraDiskSpaceRequired=524288000
SetupIconFile=..\..\src\Forgia.App\Risorse\forgia.ico
WizardStyle=modern
Compression=none
OutputBaseFilename=Forgia-windows-setup

[Languages]
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"

[Files]
Source: "{#SetupVelopack}"; DestName: "velopack.exe"; Flags: dontcopy nocompression

[Run]
Filename: "{app}\current\Forgia.exe"; Description: "Avvia Forgia"; Flags: postinstall nowait skipifsilent

[Code]
const
  ChiaveDisinstalla = 'Software\Microsoft\Windows\CurrentVersion\Uninstall\ForgiaEditor';

function InstallazioneIn(Cartella: String): Boolean;
begin
  Result := FileExists(AddBackslash(Cartella) + 'Update.exe') and FileExists(AddBackslash(Cartella) + 'current\Forgia.exe')
    and not FileExists(AddBackslash(Cartella) + '.portable');
end;

// Cartella in cui Forgia è già installata, o stringa vuota
function GiaInstallata: String;
begin
  Result := '';
  if RegQueryStringValue(HKCU, ChiaveDisinstalla, 'InstallLocation', Result) then
    Result := RemoveBackslashUnlessRoot(RemoveQuotes(Result));
  if (Result <> '') and not InstallazioneIn(Result) then Result := '';
end;

function CartellaIniziale(Param: String): String;
begin
  Result := GiaInstallata;
  if Result = '' then Result := ExpandConstant('{localappdata}\Programs\Forgia');
end;

function Velopack(Nome: String): Boolean;
begin
  Nome := Lowercase(Nome);
  Result := (Nome = 'update.exe') or (Nome = 'current') or (Nome = 'packages') or (Nome = 'forgia.exe')
    or (ExtractFileExt(Nome) = '.log') or (Pos('velopack', Nome) = 1);
end;

// Il primo file che andrebbe perso installando o disinstallando qui, o stringa vuota
function FileEstraneo(Cartella: String): String;
var
  Trovato: TFindRec;
  Installata: Boolean;
begin
  Result := '';
  Installata := InstallazioneIn(Cartella);
  if FindFirst(AddBackslash(Cartella) + '*', Trovato) then
  try
    repeat
      if (Trovato.Name <> '.') and (Trovato.Name <> '..') and not (Installata and Velopack(Trovato.Name)) then
        Result := Trovato.Name;
    until (Result <> '') or not FindNext(Trovato);
  finally
    FindClose(Trovato);
  end;
end;

// Windows non lascia scrivere un programma in esecuzione
function ForgiaAperta(Cartella: String): Boolean;
var
  Prova: TFileStream;
begin
  Result := False;
  if not FileExists(AddBackslash(Cartella) + 'current\Forgia.exe') then Exit;
  try
    Prova := TFileStream.Create(AddBackslash(Cartella) + 'current\Forgia.exe', fmOpenReadWrite or fmShareExclusive);
    Prova.Free;
  except
    Result := True;
  end;
end;

function Scrivibile(Cartella: String): Boolean;
var
  Nuova: Boolean;
  Prova: String;
begin
  Nuova := not DirExists(Cartella);
  Prova := AddBackslash(Cartella) + 'forgia-prova.tmp';
  Result := ForceDirectories(Cartella) and SaveStringToFile(Prova, 'x', False);
  if Result then DeleteFile(Prova);
  if Nuova then RemoveDir(Cartella);
end;

function Dentro(Cartella, Contenitore: String): Boolean;
begin
  Result := Pos(AddBackslash(Lowercase(Contenitore)), AddBackslash(Lowercase(Cartella))) = 1;
end;

// Che cosa impedisce di installare nella cartella, o stringa vuota
function Problema(Cartella: String): String;
var
  Vecchia, Estraneo: String;
begin
  Result := '';
  Cartella := RemoveBackslashUnlessRoot(Cartella);
  Vecchia := GiaInstallata;
  if Length(Cartella) <= 3 then
    Result := 'Non si può installare nella radice di un disco: scegli o scrivi una cartella, per esempio ' + AddBackslash(Cartella) + 'Forgia.'
  else if Dentro(Cartella, ExpandConstant('{localappdata}\Forgia')) then
    Result := 'Questa cartella è riservata ai dati di Forgia: scegline un''altra.'
  else if (Vecchia <> '') and Dentro(Cartella, Vecchia) and (CompareText(Cartella, Vecchia) <> 0) then
    Result := 'Questa cartella è dentro quella in cui Forgia è già installata: scegline un''altra.'
  else begin
    Estraneo := FileEstraneo(Cartella);
    if Estraneo <> '' then
      Result := 'La cartella contiene già altri file (per esempio «' + Estraneo + '»), che andrebbero persi.' + #13#10#13#10 + 'Scegli una cartella nuova o vuota.'
    else if not Scrivibile(Cartella) then
      Result := 'Non hai i permessi per scrivere in questa cartella, e Forgia non potrebbe aggiornarsi da sola.' + #13#10#13#10 + 'Scegli un''altra cartella (non Programmi).'
    else if ForgiaAperta(Cartella) or ((Vecchia <> '') and ForgiaAperta(Vecchia)) then
      Result := 'Forgia è aperta: salva l''avventura, chiudila e riprova.'
    else if (Vecchia <> '') and (CompareText(Cartella, Vecchia) <> 0) then begin
      Estraneo := FileEstraneo(Vecchia);
      if Estraneo <> '' then
        Result := 'La copia di Forgia già installata va tolta, ma la sua cartella contiene altri file (per esempio «' + Estraneo + '»).' + #13#10#13#10 + 'Spostali da ' + Vecchia + ' e riprova.';
    end;
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  Motivo, Vecchia: String;
begin
  Result := True;
  if (CurPageID <> wpSelectDir) or WizardSilent then Exit;
  Motivo := Problema(WizardDirValue);
  if Motivo <> '' then begin
    MsgBox(Motivo, mbError, MB_OK);
    Result := False;
    Exit;
  end;
  Vecchia := GiaInstallata;
  if (Vecchia <> '') and (CompareText(RemoveBackslashUnlessRoot(WizardDirValue), Vecchia) <> 0) then
    Result := MsgBox('Forgia è già installata in:' + #13#10 + Vecchia + #13#10#13#10 + 'Verrà spostata nella nuova cartella. Avventure e impostazioni restano dove sono. Continuare?', mbConfirmation, MB_YESNO) = IDYES;
end;

// Installa qui, e non dopo, perché da qui un errore ferma l'installer con un messaggio
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Cartella, Vecchia: String;
  Codice: Integer;
  Pagina: TOutputProgressWizardPage;
begin
  Cartella := RemoveBackslashUnlessRoot(WizardDirValue);
  Result := Problema(Cartella);
  if Result <> '' then Exit;
  Pagina := CreateOutputProgressPage('Installazione in corso', 'Forgia viene installata: può volerci qualche minuto.');
  Pagina.SetText('Preparo i file…', Cartella);
  Pagina.SetProgress(1, 4);
  Pagina.Show;
  try
    try
      ExtractTemporaryFile('velopack.exe');
      Vecchia := GiaInstallata;
      if (Vecchia <> '') and (CompareText(Cartella, Vecchia) <> 0) then begin
        Pagina.SetText('Tolgo la copia precedente…', Vecchia);
        Pagina.SetProgress(2, 4);
        if not Exec(Vecchia + '\Update.exe', '--uninstall --silent', '', SW_HIDE, ewWaitUntilTerminated, Codice) or (Codice <> 0) then begin
          Result := 'Non sono riuscito a togliere la copia di Forgia in ' + Vecchia + '.';
          Exit;
        end;
      end;
      Pagina.SetText('Installo Forgia…', Cartella);
      Pagina.SetProgress(3, 4);
      if not Exec(ExpandConstant('{tmp}\velopack.exe'), '--silent --installto "' + Cartella + '"', '', SW_HIDE, ewWaitUntilTerminated, Codice)
        or (Codice <> 0) or not InstallazioneIn(Cartella) then
        Result := 'L''installazione non è riuscita (codice ' + IntToStr(Codice) + ').';
    except
      Result := 'L''installazione non è riuscita: ' + GetExceptionMessage;
    end;
  finally
    Pagina.Hide;
  end;
end;
