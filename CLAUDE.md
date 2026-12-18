# Forgia — istruzioni per Claude Code

Editor (C#/.NET 8) per creare avventure testuali in solitaria con le regole della **quinta edizione 2024**; genera codice
Inform 6 (libreria 6.12.8 + Forgia Lingua) e lo compila in Glulx. Autore: Nemo (Davide), sviluppatore C#/WPF. Si scrive e si risponde **in italiano**,
in modo conciso e diretto, con implementazioni minime e pratiche; onestà tecnica prima del consenso.

## Prima configurazione (cloni git affiancati)
I due repository vanno clonati **uno accanto all'altro** nella stessa cartella (es. `MyProjects`), perché il motore si sincronizza tra i due:
```bash
git clone https://github.com/Razor089/forgia-avventure.git Forgia
git clone https://github.com/Razor089/rocca-corvina.git RoccaCorvina
```
Se le cartelle `Forgia` o `RoccaCorvina` esistono già ma non sono cloni git (non contengono `.git`), rinominarle prima
(es. `Forgia-vecchio`) e clonare da capo; non mescolare file. La cartella `Forgia-prove` contiene solo build scaricate: non toccarla.
Per lavorare sui due repo nella stessa sessione: aprire Claude Code in `Forgia` e aggiungere l'altro con `/add-dir ../RoccaCorvina`.

## Struttura
- `src/Forgia.Core` — modello (`Modello/`), generatore Inform (`Generazione/GeneratoreInform.cs`), compilatore, validatore,
  catalogo (bestiario SRD, esempi in `Catalogo/Esempi.cs`), esportazione (`Esportazione/`: HTML Parchment, app Lectrote, interprete incluso).
- `src/Forgia.App` — editor **WPF** per Windows (temi in `Temi/`: Classico, Standard, Studio, Neumorfico; le immagini del Classico le genera `scripts/tema-classico`).
- `src/Forgia.Mac` — editor **Avalonia** per macOS (stesse funzioni: ogni modifica all'interfaccia va fatta in **entrambi**).
- `motore/forgialingua` — **Forgia Lingua**, libreria italiana nostra (MIT) per la libreria Inform 6.12.8 (`motore/inform612`);
  copia identica in `RoccaCorvina/lib/forgialingua`. Prove: `tests/lingua/prova_lingua.inf` (lo giocano le verifiche).
- `motore/forgia_classica.h` e `forgia_classicag.h` — runtime delle **avventure classiche** (senza regole D&D, generate da
  `GeneratoreClassico`): **non** condivisi con Rocca Corvina. All'avvio la finestra «Nuovo progetto» fa scegliere tra avventura D&D e classica.
- `motore/` — motore D&D in Inform (`dnd_*.h`) **condiviso con Rocca Corvina** (`Razor089/rocca-corvina`, cartella `src/`):
  ogni modifica va copiata identica nell'altro repo e verificata con il bot della Rocca.
- `lectrote/` — sorgente dei modelli Lectrote (app esportate e tasto Gioca), costruiti dalla CI con `scripts/modello-lectrote.sh`.
- `tests/Forgia.Verifiche` — verifiche (console): `dotnet run --project tests/Forgia.Verifiche -c Release -- <inform6> motore <cartella-uscita> [cartella-modelli-lectrote]`.
- `docs/manuale/manuale.html` — manuale (PDF con `scripts/manuale.sh`; di serie senza il capitolo per sviluppatori, racchiuso tra
  `<!--SVILUPPATORI-->` e `<!--/SVILUPPATORI-->`; `completo` come terzo argomento lo include). `docs/sviluppo/ARCHITETTURA.md` e
  `docs/sviluppo/diagrammi/*.mmd` (rigenerare gli SVG con `scripts/diagrammi.sh`).
- `esempi/*.forgia` — si rigenerano dalle verifiche (le scrivono nella cartella di uscita).
- `distribuzione/itch/` — materiale e script butler per la pagina itch.io.

## Regole di lavoro
- **Aggiornare sempre il manuale** (anche la parte per sviluppatori, con diagrammi di classi e UML) e `ARCHITETTURA.md` a ogni funzione nuova.
- **Solo contenuti dell'SRD 5.2.1 (CC-BY 4.0)**; ciò che è fuori dall'SRD è reinterpretazione originale. Eccezione decisa dall'autore
  il 12/12/2026: l'artefice segue le meccaniche del Calderone di Tasha, con testi nostri; i nomi degli incantesimi possono essere quelli
  originali, anche con nomi propri (es. «Miscela caustica di Tasha»), perché l'avventura resta gratuita. Non usare "Dungeons & Dragons"
  come marchio ("compatibile con la quinta edizione"). Restare fedeli alle regole 2024.
- Le stringhe dell'interfaccia e i testi di gioco sono in italiano.
- Inform 6: evitare condizioni come `a && ~~(b && c) && d` (in `RompiOggetto` davano risultati errati): usare variabili intermedie.
- Le proprietà nuove del motore si dichiarano in `dnd_core.h` (`Property individual …`) e si leggono sempre con `provides`.

## Build e CI
- Forgia.Core e le verifiche compilano ovunque; WPF solo su Windows, Avalonia su macOS/Windows.
- CI: `.github/workflows/build.yml` (pull request, release, workflow_dispatch; push su main solo se cambia Lectrote o `build.yml`). Job `modello-windows`/`modello-mac` (Lectrote, in cache),
  `windows` (verifiche, prove di avvio delle app esportate, autotest e schermate WPF sul ramo `anteprime-win`), `mac` (pacchetti arm64/x64).
- Versione: `<Version>` in `src/Forgia.App/Forgia.App.csproj` e `src/Forgia.Mac/Forgia.Mac.csproj` (tenerle uguali).
- **Release**: nuova release GitHub con tag `vX.Y.Z` (pre-release finché è 0.x); la CI allega installer e zip Windows, zip Mac arm64/x64,
  manuale e i file di Velopack per l'aggiornamento automatico (vedi «Aggiornamenti» in `ARCHITETTURA.md`). Il tag deve corrispondere a `<Version>`.
- **Flusso, senza chiedere altre conferme** (deciso dall'autore l'11/12/2026): a modifiche finite, ramo → pull request → CI verde →
  unione in `main` → release da `main`. Se la CI fallisce si corregge prima di unire.

## Da fare / in sospeso
- Togliere il manuale completo allegato alla v0.15.0.
- Pagina itch.io: vedi `distribuzione/itch/PAGINA-ITCH.md`.
- Da valutare: repository privato (attenzione ai minuti CI macOS),
  firma del codice (Microsoft Store MSIX), schermata di avvio con "Dungeons & Dragons" da sostituire, menu di Lectrote in inglese.
