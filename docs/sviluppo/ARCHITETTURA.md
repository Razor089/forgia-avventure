# Forgia: architettura per gli sviluppatori

Guida per chi lavora al codice dell'editor **Forgia** o del motore D&D in Inform 6.
I diagrammi qui sotto sono scritti in [Mermaid](https://mermaid.js.org) e GitHub li disegna direttamente;
i sorgenti sono in [`diagrammi/`](diagrammi/) e `scripts/diagrammi.sh` li trasforma negli SVG del manuale
(capitolo *Per gli sviluppatori*). **Se cambi una classe importante, aggiorna il `.mmd` corrispondente e
rigenera gli SVG**, così manuale e guida restano veri.

## 1. Componenti

```mermaid
flowchart LR
    subgraph Editor["Editor (C# .NET 8)"]
        direction TB
        App["Forgia.App<br/><i>WPF · Windows</i>"]
        Mac["Forgia.Mac<br/><i>Avalonia · macOS/Linux</i>"]
        subgraph Core["Forgia.Core (nessuna dipendenza grafica)"]
            direction TB
            Modello["Modello<br/>Avventura, Stanza, Entità…"]
            EdCore["Editor<br/>Documento, Operazioni"]
            Gen["Generazione<br/>GeneratoreInform, GeneratoreClassico"]
            Val["Validazione<br/>Validatore"]
            Comp["Compilazione<br/>CompilatoreInform"]
            Cat["Catalogo<br/>SRD 5.2.1, Esempi, Bestiario"]
            Mappe["Mappe<br/>Pianta, PDF, SVG"]
            Salv["Salvataggio<br/>FileAvventura (.forgia JSON)"]
            Esp["Esportazione<br/>EsportatoreGioco (.html)<br/>EsportatoreLectrote (app)"]
        end
    end
    subgraph Gioco["Gioco (Inform 6 · Glulx)"]
        direction TB
        Motore["motore/dnd_*.h<br/>regole D&D 2024"]
        Lib["Inform Library 6.12.8<br/>+ Forgia Lingua"]
    end
    Inform6[["inform6.exe<br/>compilatore"]]
    Ulx[("avventura.ulx")]
    Interp[["Interprete Glulx<br/>(Gargoyle…)"]]
    Html[("gioco.html<br/>Parchment + Glulxe<br/>+ gioco incorporato")]
    AppL[("App Windows / macOS<br/>Lectrote + Quixe<br/>+ gioco")]
    Modelli[["lectrote/*.zip<br/>modelli costruiti in CI"]]
    Verifiche["tests/Forgia.Verifiche<br/>tests/Forgia.Mac.Anteprima"]

    App --> Core
    Mac --> Core
    EdCore --> Modello
    Gen --> Modello
    Val --> Modello
    Comp --> Gen
    Comp --> Val
    Salv --> Modello
    Cat --> Modello
    Mappe --> Modello
    Gen -- "avventura.inf" --> Inform6
    Motore --> Inform6
    Lib --> Inform6
    Inform6 --> Ulx --> Interp
    Ulx --> Esp --> Html
    Modelli --> Esp --> AppL
    Verifiche -.-> Core
    Verifiche -.-> Inform6
```

- **`Forgia.Core`** (net8.0, nessuna dipendenza grafica): tutto ciò che non è interfaccia. Le due interfacce
  non duplicano logica: se una funzione serve a entrambe, va nel Core (`Operazioni`, `Gemelli`, `Descrizioni`…).
- **`Forgia.App`** (WPF, Windows) e **`Forgia.Mac`** (Avalonia 11, macOS/Linux): stesse funzioni, codice separato.
  Ogni modifica all'interfaccia va fatta in **entrambe**.
- **`motore/`**: il motore D&D in Inform 6, identico a `src/` del repository
  [rocca-corvina](https://github.com/Razor089/rocca-corvina). Si modifica lì e si copia qui (o viceversa),
  verificando che i due restino uguali.

## 2. Modello dell'avventura

```mermaid
classDiagram
    direction TB
    class Osservabile {
        <<abstract>>
        +PropertyChanged event
        #Set~T~(ref campo, valore) bool
    }
    class Avventura {
        +string Titolo
        +string Introduzione
        +string Epilogo
        +string StanzaInizialeId
        +int LivelloIniziale
        +Avanzamento Avanzamento
        +int Traguardi2..6
        +string CodiceAggiuntivo
        +TutteLeEntita() IEnumerable~Entita~
        +UsciteDi(Stanza) IEnumerable~Collegamento~
    }
    class CondizioneVittoria {
        +TipoVittoria Tipo
        +string BersaglioId
    }
    class Stanza {
        +string Id
        +string Nome
        +string Descrizione
        +double X, Y
        +bool Sicura, Buia
        +int Traguardi
        +LivelloStanza SaleDiLivello
        +string EnigmaUscitaId
        +int IndizioCd
    }
    class Collegamento {
        +string DaStanzaId
        +string AStanzaId
        +Direzione Direzione
        +bool SoloAndata
    }
    class Porta {
        +string Nome
        +bool ChiusaAChiave
        +string ChiaveId
        +int CdScasso, CdSfondare
    }
    class Arredo {
        +TipoArredo Tipo
        +int X, Y, L, A
        +string Etichetta
        +string Nome, Sigla (Personalizzato)
        +FormaArredo Forma
        +TintaArredo Tinta
        +Copia() Arredo
    }
    class Entita {
        <<abstract>>
        +string Id
        +string Nome
        +Genere Genere
        +bool Plurale, NomeProprio
        +int? MappaX, MappaY
        +string Sinonimi
        +Figli() IEnumerable~Entita~
        +ConDiscendenti() IEnumerable~Entita~
    }
    class Mostro {
        +string Modello
        +int PuntiFerita, ClasseArmatura
        +double GradoSfida
        +Comportamento Comportamento
        +attacco in mischia e a distanza
        +Grido, Sfida, Evoca, Incantesimo, Ritirata
        +bool InRiserva
        +Dialogo List~NodoDialogo~
    }
    class Personaggio {
        +Personaggio() pacifico, distanza 10
    }
    class NodoDialogo {
        +string Id
        +string Testo
        +EffettoDialogo Effetto
        +string OggettoId
        +int Quantita
    }
    class RispostaDialogo {
        +string Testo
        +Abilita? Prova
        +int Cd, Costo
        +string SuccessoId, FallimentoId
        +string RichiedeId
        +bool UnaVolta
    }
    class DettaglioScena {
        +string Parole
        +string Descrizione
    }
    class Oggetto {
        +TipoOggetto Tipo
        +statistiche d'arma e d'armatura
        +Ordine (meccanismo)
        +Fulcro* (sigillo)
        +Prova* (prova di abilità)
        +bool Distruttibile
        +int CdRompere
        +bool RompereFaRumore
        +bool Importante
        +bool Fragile
        +string TestoDistrutto, TestoFrantumi
    }
    class Trappola {
        +Direzione Direzione
        +int CdPercezione, CdDisinnesco
        +int CdTiroSalvezza
        +int DanniN, DanniD
    }
    class Gemelli {
        <<static>>
        +Numeri(Avventura) Dictionary~string,int~
        +NomeMostrato(Avventura, Entita) string
    }
    class Descrizioni {
        <<static, generata>>
        +Di(fonte, proprieta) string
    }

    Osservabile <|-- Avventura
    Osservabile <|-- CondizioneVittoria
    Osservabile <|-- Stanza
    Osservabile <|-- Collegamento
    Osservabile <|-- Porta
    Osservabile <|-- Arredo
    Osservabile <|-- Entita
    Entita <|-- Mostro
    Mostro <|-- Personaggio
    Entita <|-- Oggetto
    Entita <|-- Trappola
    Avventura "1" *-- "1" CondizioneVittoria : Vittoria
    Avventura "1" *-- "*" Stanza : Stanze
    Avventura "1" *-- "*" Collegamento : Collegamenti
    Collegamento "1" *-- "0..1" Porta
    Stanza "1" *-- "*" Entita : Contenuto
    Stanza "1" *-- "*" Arredo : Arredi
    Oggetto "1" *-- "*" Oggetto : Contenuto (forziere)
    Mostro "1" *-- "*" Oggetto : Bottino
    Mostro "1" *-- "*" NodoDialogo : Dialogo
    NodoDialogo "1" *-- "*" RispostaDialogo : Risposte
    RispostaDialogo ..> NodoDialogo : SuccessoId / FallimentoId
    Stanza "1" *-- "*" DettaglioScena : Dettagli
    Collegamento ..> Stanza : DaStanzaId / AStanzaId
    Porta ..> Oggetto : ChiaveId
    Gemelli ..> Mostro : numera
```

- Tutte le classi derivano da `Osservabile` (`INotifyPropertyChanged`): le proprietà usano `Set(ref campo, valore)`.
- I riferimenti tra elementi sono **id** testuali (`ChiaveId`, `BersaglioId`, `CustoditoDaId`…), mai puntatori:
  il file `.forgia` è il modello serializzato in JSON da `FileAvventura`, e `VersioneFormato` va aumentata se il formato cambia
  in modo incompatibile.
- Nel pannello Proprietà (`EditorProprieta`, `PannelloProprieta`) `Sezione()` apre un gruppo richiudibile e `FineSezioni()` torna in fondo
  al pannello; le proprietà che fanno comparire altri campi vanno elencate in `ValoreCambiato`/`Cambiato`.
- Le descrizioni `/// <summary>` delle proprietà diventano i **tooltip** dell'editor: dopo averle cambiate esegui
  `python3 scripts/descrizioni.py`, che rigenera `Modello/Descrizioni.g.cs`.
- `Gemelli` numera i mostri con lo stesso nome nella stessa stanza: lo usano il generatore (proprietà Inform `mnum`)
  e le due interfacce (mappa e albero).

### Mappe da tavolo (`Core/Mappe`)

```mermaid
classDiagram
    direction TB
    class AnteprimaMappa {
        <<WPF / Avalonia>>
        mappa da tavolo, pannello o FinestraMappa
    }
    class ManoMappa {
        +Premi(pianta, x, y, copia)
        +Muovi(x, y) bool
        +Rilascia() bool
    }
    class Pianta {
        +Arredi, Aperture, Segnalini
        +Da(avventura, stanza)$ Pianta
    }
    class FinestraStampa {
        <<WPF / Avalonia>>
        opzioni e pagine del PDF
    }
    class EsportatoreMappe {
        <<static>>
        +Componi(avventura, stanze, opzioni)$ DocumentoPdf
    }
    class Riconoscitore {
        <<static>>
        +Arredi(testo)$ voci e quantità
        +Ambiente(nome, testo)$
        +Dimensioni(...)$
    }
    class Piazzatore {
        +Metti(arredo, dove, verso) bool
        +File(voce, quanti)
    }
    class DisegnatoreMappa {
        <<static>>
        +Disegna(tela, pianta)$
    }
    class ITela {
        <<interface>>
        WPF, Avalonia, PDF, SVG
    }
    class DocumentoPdf {
        +Pagine : PaginaPdf
        +Salva() byte[]
    }
    class Operazioni {
        AggiungiArredo, DuplicaArredo
        FissaArredi, FissaSegnalini
    }
    AnteprimaMappa --> ManoMappa
    AnteprimaMappa ..> Pianta
    AnteprimaMappa ..> DisegnatoreMappa
    ManoMappa --> Operazioni
    Pianta ..> Riconoscitore
    Pianta ..> Piazzatore
    DisegnatoreMappa ..> ITela
    FinestraStampa ..> EsportatoreMappe
    EsportatoreMappe ..> Pianta
    EsportatoreMappe ..> DisegnatoreMappa
    EsportatoreMappe --> DocumentoPdf
```

- `Riconoscitore`: dal testo a voci (`VoceArredo`: tipo, misure, `Dove`, `Verso`) con quantità; `DaScartare` toglie paragoni, negazioni, materiali e altri luoghi,
  `SoloQui` le frasi sulle stanze vicine. Le cose senza disegno proprio (`Mio(...)`) diventano `TipoArredo.Personalizzato` con nome.
- `Piazzatore`: sceglie il posto in base a `Collocazione` e non chiude mai il passaggio tra le uscite (le verifiche lo controllano su tutti gli esempi).
- `Pianta.Da`: se `Stanza.Arredi` è vuoto gli arredi sono automatici; la prima modifica li fissa (`Operazioni.FissaArredi`), la stanza non cambia misura.
  `Entita.MappaX/MappaY` è il posto del segnalino scelto a mano (null = automatico): si azzera quando l'elemento cambia stanza.
- `Editor/ManoMappa`: trascinamento comune alle due interfacce; premere senza muovere non modifica nulla (è il clic che apre `FinestraMappa`).
- `EsportatoreMappe.Componi` → `DocumentoPdf`; `PaginaPdf.Disegna(ITela)` ripete i comandi registrati e serve a `FinestraStampa`.
- `TipoArredo.Personalizzato` è della 0.31: le versioni precedenti non aprono i file che lo contengono.
- Su Mac `FinestraMappa` occupa l'area di lavoro invece di usare `WindowState.FullScreen` (è una finestra di dialogo). Copiare trascinando: Ctrl su Windows, ⌥ su Mac (Ctrl + clic lì è il tasto destro).

## 3. Editor, generazione e compilazione

```mermaid
classDiagram
    direction TB
    class Documento {
        +Avventura Avventura
        +object Selezione
        +string Percorso
        +bool Modificato
        +StrutturaCambiata event
        +ContenutoCambiato event
        +SelezioneCambiata event
        +Modifica(Action)
        +Istantanea()
        +Annulla() / Ripeti()
        +int Revisione
        +Carica(Avventura, percorso, modificata)
        +Salva(percorso)
    }
    class VisitaModello {
        <<static>>
        +Tutti(Avventura)$ Nodo[]
        +NomeElemento(a, e)$ string
    }
    class Riferimenti {
        <<static>>
        +Di(Avventura, elemento)$ List~Voce~
    }
    class CercaSostituisci {
        <<static>>
        +Cerca(a, testo, maiuscole, intera)$ List~Occorrenza~
        +Sostituisci(occorrenze, testo, con)$ int
    }
    class Recupero {
        +Aggiorna(Documento) bool
        +Cancella()
        +Rimaste(cartella)$ List~Copia~
    }
    class Operazioni {
        +NuovaStanza(x, y) Stanza
        +Collega(da, verso, direzione?) Collegamento
        +DirezioniPerCollegare(da, verso) Direzione[]
        +DirezioniPerNuova(da, punto?) Direzione[]
        +Sposta(Entita, Stanza)
        +CopiaDaStanza(Avventura, Stanza, OpzioniProva?)$ Avventura
        +Corrisponde(testo, cercato)$ bool
        +UsiEsterni(sel) List~Voce~
        +Conferma(domanda) sì o no
        +Aggiungi(contenitore, Entita)
        +Elimina(sel) / Duplica(sel, copie)
        +AggiungiEvocati(evocatore, modello, copie)
        +CreaDaCodice(codice)$ Entita
        +CercaMostri(testo)$
        +CreaPersonaggio()$ Personaggio
        +NuovaBattuta(m) / EliminaBattuta(m, n)
    }
    class OpzioniProva {
        +int Livello
        +List~string~ Cose
        +CoseDisponibili(Avventura)$
    }
    class NomeNuovo {
        <<static>>
        +Indovina(Entita)$
    }
    class ModuloClassico {
        <<static>>
        +Campi / Modelli(proprietario)
        +NuovoTestoDopo(proprietario)$ TestoDopo
    }
    class ModuloMostro {
        <<static>>
        +Statistiche(m) / Mischia(m) / Distanza(m) / Speciali(m)
    }
    Operazioni ..> OpzioniProva
    class GeneratoreInform {
        +Genera(Avventura)$ CodiceGenerato
        -ScriviStanza() / ScriviMostro() / ScriviOggetto()
    }
    class CodiceGenerato {
        +string Testo
        +ElementoAllaRiga(riga)
    }
    class Validatore {
        <<static>>
        +int MassimoCombattenti$
        +Controlla(Avventura)$ List~Problema~
    }
    class Serrature {
        <<static>>
        +Controlla(Avventura, inizio)$ messaggi
    }
    class CompilatoreInform {
        +CompilaAsync(Avventura, cartella) RisultatoCompilazione
    }
    class RisultatoCompilazione {
        +bool Riuscita
        +string PercorsoGioco
        +List~Problema~ Problemi
        +List~MessaggioCompilatore~ Messaggi
    }
    class FileAvventura {
        <<static>>
        +Serializza() / Deserializza()
        +Salva() / Carica()
    }
    class Catalogo {
        <<static>>
        +Mostri, Armi, Armature
        +CreaMostro() / CreaArma() / CreaOggetto()
    }
    class Esempi {
        <<static>>
        +NuovaVuota()
        +CriptaDelBosco()
        +MulinoDeiLupi()
        +RoccaCorvina()
        +SestaLama()
        +NuovaClassica()
        +FaroDiCapoNebbia()
        +OrologioDiValdombra()
        +CampanaDeiSetteVenti()
    }
    class MainWindow {
        <<WPF>>
        Menu, barra, albero, casella strumenti
        Controlla / Compila / Gioca
    }
    class MappaEditor {
        <<WPF Grid>>
        blocchi delle stanze, linee delle uscite
        Ricostruisci() / Centra()
    }
    class EditorProprieta {
        <<WPF ScrollViewer>>
        Mostra() modulo per tipo
        AggiungiSuggerimenti()
    }
    class FinestraDialogo {
        <<WPF / Avalonia>>
        battute, risposte, anteprima
    }
    class EsportatoreGioco {
        <<static>>
        +Html(ulx, titolo)$ string
        +SalvaHtml(ulx, titolo, dest)$
    }
    class FinestraPrincipale {
        <<Avalonia>>
    }
    class PannelloProprieta {
        <<Avalonia>>
    }

    Operazioni --> Documento : modifica
    Operazioni ..> Riferimenti
    Riferimenti ..> VisitaModello
    CercaSostituisci ..> VisitaModello
    Recupero ..> Documento
    Documento --> FileAvventura
    GeneratoreInform --> CodiceGenerato
    CompilatoreInform --> Validatore
    Validatore ..> Serrature
    CompilatoreInform --> GeneratoreInform
    CompilatoreInform --> RisultatoCompilazione
    MainWindow --> Documento
    MainWindow --> MappaEditor
    MainWindow --> EditorProprieta
    MainWindow --> CompilatoreInform
    MappaEditor --> Operazioni
    EditorProprieta --> Documento
    FinestraPrincipale --> Documento
    FinestraPrincipale --> PannelloProprieta
    FinestraPrincipale --> CompilatoreInform
    Operazioni ..> Catalogo
    MainWindow ..> Esempi
    EditorProprieta --> FinestraDialogo
    FinestraDialogo --> Operazioni
    MainWindow ..> EsportatoreGioco
    FinestraPrincipale ..> EsportatoreGioco
```

```mermaid
sequenceDiagram
    autonumber
    actor Autore
    participant UI as MainWindow
    participant C as CompilatoreInform
    participant V as Validatore
    participant G as GeneratoreInform
    participant I as inform6.exe
    participant T as Interprete Glulx
    Autore->>UI: Gioca (F5)
    UI->>C: CompilaAsync(avventura, cartella)
    C->>V: Controlla(avventura)
    V-->>C: problemi
    alt ci sono errori
        C-->>UI: Riuscita = false, Problemi
        UI-->>Autore: Elenco errori (doppio clic → elemento)
    else nessun errore
        C->>G: Genera(avventura)
        G-->>C: CodiceGenerato (.inf + mappa righe→elementi)
        C->>I: compila .inf con motore/ e libreria
        I-->>C: .ulx oppure messaggi di errore
        C-->>UI: RisultatoCompilazione
        UI->>T: apre avventura.ulx
    end
```

- Ogni modifica del modello passa da `Documento.Modifica(...)` o da `Istantanea()` prima di un cambiamento,
  così Annulla/Ripeti funzionano.
- `GeneratoreInform` scrive prima di ogni definizione un commento `! [forgia:<id>]`: `CodiceGenerato.ElementoAllaRiga`
  riconduce gli errori del compilatore all'elemento della mappa.
- Ogni nuova funzione del modello richiede: proprietà nel modello, campi nei due pannelli Proprietà, generazione,
  controlli nel `Validatore`, una verifica in `tests/Forgia.Verifiche` e una voce nel manuale.

## 4. Motore di gioco (Inform 6)

```mermaid
classDiagram
    direction TB
    class Stanza {
        <<Class Inform>>
        traguardi, livello_su
        testo_superata
        enigma_passo, enigma_risolto
        cleared → StanzaSuperata()
    }
    class Porta {
        <<Class Inform>>
        with_key, cd_scasso, cd_sfondare
    }
    class Mostro {
        <<Class Inform>>
        mhp, mac, mdist, mcond
        att_*, r_* (attacchi)
        mturn, mdeath, mnum
        short_name / parse_name (gemelli)
        soc_* (reazioni semplici)
        dialogo → NodoDialogo
    }
    class NodoDialogo {
        <<Class Inform · dnd_dialoghi.h>>
        testo, effetto
        effetto_ogg, effetto_n
    }
    class Battuta {
        <<Class Inform · dnd_dialoghi.h>>
        testo, prova, cd
        verso, verso_ko
        richiede, costo, una_volta
    }
    class Dialoghi {
        <<routine in dnd_dialoghi.h>>
        AvviaDialogo(m), EffettoNodo()
        BattutaDisponibile()
    }
    class Scena {
        <<routine in dnd_scena.h>>
        ParserError(CANTSEE_PE)
        cerca la parola nelle descrizioni
    }
    class Trappola {
        <<Class Inform>>
        cd_perc, cd_disinnesco, cd_ts, testo_esame
    }
    class Arma {
        <<Class Inform>>
        dmg_n, dmg_d, dmg_t, wprops, mastery
    }
    class Armatura {
        <<Class Inform>>
        ca_base, ca_dexmax, ca_tipo
    }
    class Pozione
    class Incantesimo {
        <<Class Inform>>
        sp_lvl, sp_time, sp_target, sp_conc
    }
    class Meccanismo {
        <<Class Inform>>
        ordine, testo_ok
    }
    class Fulcro {
        <<Class Inform>>
        f_integro, f_ca, f_pf, f_cd
        f_legato
    }
    class VoceInfo {
        <<Class Inform>>
        icat, testo (comando INFO)
    }
    class Monete
    class Forziere
    class AcquaSanta
    class FuocoAlchimista
    class Personaggio {
        <<globali in dnd_core.h>>
        p_class, p_sub, p_level, p_hp
        slot, risorse, condizioni
    }
    class Combattimento {
        <<routine in dnd_combat.h>>
        EnsureCombat(), iniziativa
        MonsterAttack(), DamageMonster()
        ChooseObjects() preferenze del parser
        ultimo_bersaglio
    }
    Mostro "0..*" o-- "0..*" Fulcro : f_legato
    Fulcro ..> Mostro : FulcroSpezzato()
    Stanza o-- Mostro
    Mostro ..> NodoDialogo : dialogo
    NodoDialogo o-- Battuta : figli
    Battuta ..> NodoDialogo : verso / verso_ko
    Dialoghi ..> NodoDialogo
    Scena ..> Stanza : description
    Stanza o-- Trappola
    Stanza o-- Meccanismo
    Porta ..> Stanza : collega
    Combattimento ..> Mostro
    Combattimento ..> Personaggio
    Personaggio ..> Arma : arma_impugnata
    Personaggio ..> Armatura
    Personaggio ..> Incantesimo : conosce
```

| File | Contenuto |
|---|---|
| `dnd_core.h` | personaggio (globali `p_*`), dadi (`TiraMostra`), tiri e prove |
| `dnd_char.h` | creazione del personaggio, scheda |
| `dnd_combat.h` | classe `Mostro`, iniziativa, attacchi dei mostri, danni, preferenze del parser (`ChooseObjects`), gemelli |
| `dnd_actions.h` | azioni del giocatore (attacco, schivata, disimpegno…) |
| `dnd_spells.h` | incantesimi |
| `dnd_sottoclassi.h` | livelli 2-6, sottoclassi, avanzamento |
| `dnd_classi.h` | ranger, warlock e monaco: privilegi 1-6, dodici sottoclassi, suppliche, punti concentrazione, i loro incantesimi |
| `dnd_magici.h` | classe `Magico` (proprietà `mg_*`): scheda, sintonia, bonus passivi, cariche ed effetti con USA |
| `dnd_artefice.h` | artefice: resto della lista degli incantesimi, Servo omuncolo, stivali, oggetti replicati (`OggettoReplicato`) |
| `dnd_mondo.h` | `Stanza`, `Porta`, `Trappola`, forzieri e consumabili |
| `dnd_avanzati.h` | `Meccanismo`, `Fulcro`, prove sugli oggetti, abilità speciali dei mostri |
| `dnd_dialoghi.h` | conversazioni a scelta multipla: `NodoDialogo`, `Battuta`, `AvviaDialogo`, `EffettoNodo`; `LeggiScelta` (un comando al posto del numero chiude la conversazione e torna al parser con `held_back_mode`); `DialogoConOggetto` (DAI/MOSTRA/USA un oggetto = la battuta che lo richiede) |
| `dnd_scena.h` | `ParserError`: risposta adatta quando il giocatore nomina una cosa citata solo nelle descrizioni; `ScenaAddosso` dice se ce l'ha un mostro |
| `dnd_parser.h` | `BeforeParsing`: filtro italiano dei comandi (forme verbali, pronomi, azioni concatenate, refusi) |
| `dnd_info.h` | comando INFO (`VoceInfo`) |
| `dnd_grammar.h`, `dnd_main.h` | verbi, AIUTO, ciclo dei turni |

### Esempio: mostri gemelli

```mermaid
sequenceDiagram
    autonumber
    actor G as Giocatore
    participant P as Parser Inform
    participant M as Mostro.parse_name
    participant C as ChooseObjects
    participant F as FightSub
    G->>P: ATTACCA LO SCHELETRO ARCIERE
    P->>M: per ogni mostro: quante parole corrispondono?
    M-->>P: (1) 2 parole · (2) 2 parole · (3) 2 parole
    P->>C: punteggio di ciascun candidato
    C-->>P: ultimo bersaglio 4 · in mischia 3 · vivo 2 · sconfitto 0
    alt un candidato vince
        P->>F: Fight(scheletro arciere (2))
    else parità
        P-->>G: Cosa intendi, lo scheletro arciere (1), (2) oppure (3)?
        G->>P: 2
        P->>M: "2" corrisponde a mnum?
        M-->>P: solo lo scheletro arciere (2)
        P->>F: Fight(scheletro arciere (2))
    end
    F->>F: ultimo_bersaglio = scheletro arciere (2)
```

`Mostro.short_name` aggiunge il numero al nome, `Mostro.parse_name` riconosce numero e ordinale
(`NomeGemello`) e, per `##TheSame`, dichiara distinguibili due gemelli: così il parser chiede *«Cosa intendi…»*
invece di sceglierne uno a caso. `ChooseObjects` dà la precedenza a `ultimo_bersaglio`, poi ai mostri in mischia.

### Esempio: conversazione a scelta multipla

```mermaid
sequenceDiagram
    actor G as Giocatore
    participant P as Parser (6.12)
    participant T as TalkToSub (dnd_main.h)
    participant D as AvviaDialogo (dnd_dialoghi.h)
    participant N as NodoDialogo / Battuta
    G->>P: PARLA CON TOBIA
    P->>T: ##TalkTo, noun = Tobia
    T->>D: HaDialogo(Tobia)? sì → AvviaDialogo(Tobia)
    loop finché la conversazione non finisce
        D->>N: stampa testo del nodo
        D->>N: BattutaDisponibile() per ogni Battuta (richiede, una_volta)
        D-->>G: risposte numerate + "0. Congedati"
        G->>D: numero (ReadNumber)
        alt risposta con prova
            D->>D: SkillCheck(abilità, cd)
            D->>N: verso (riuscita) o verso_ko (fallita)
        else risposta semplice
            D->>N: verso
        end
        D->>D: EffettoNodo(): dà/prende oggetti, monete, pacifica, attacca, apre passaggio, vittoria
    end
    D-->>G: fine (0, effetto FINE o OSTILE)
```

Il generatore scrive ogni `NodoDialogo` del modello come oggetto `NodoDialogo` (`dl_<id mostro>_<n>`) con le risposte
come oggetti `Battuta` figli; `verso`/`verso_ko` puntano ad altri nodi, `0` significa «torna alle domande della prima battuta».
La proprietà `dialogo` del mostro punta al primo nodo. Gli effetti che danno un oggetto lo spostano al giocatore e chiamano
`alla_presa` dell'oggetto, così la vittoria «prendi l'oggetto» scatta anche se l'oggetto arriva da una conversazione. Dalla 0.29 la chiama
anche `LootCorpse` (PERQUISISCI), dopo aver consegnato tutto il bottino; e una creatura guardinga che consegna un oggetto diventa pacifica con
il suo gruppo, invece di attaccare allo scadere dell'attesa.

### Parole citate nelle descrizioni

`dnd_scena.h` ridefinisce `ParserError`: con `CANTSEE_PE` copia in `scena_testo` la descrizione della stanza e quelle (stringhe)
degli oggetti presenti, poi cerca le parole del comando (dalla seconda; almeno 4 lettere; prefisso comune ≥ 4 e ≥ lunghezza − 1,
per i plurali), saltando quelle che nominano qualcosa in vista (`ScenaNominaVisibile`: in «dai il vino a Mapes» manca il vino,
non Mapes, anche se la sua descrizione lo nomina). Se ne trova una stampa un messaggio adatto all'azione
(`action_to_be`) senza ripetere la parola. I `DettaglioScena` dell'editor diventano invece oggetti `scenery` con `name` e `description`; genere e numero (`female`, `pluralname`) li ricava `GeneratoreInform.GenereDettaglio` dall'articolo scritto dall'autore o dalla desinenza della prima parola, con le eccezioni comuni.

### Forgia Lingua (`motore/forgialingua`)

La libreria italiana, scritta da zero per la libreria Inform **6.12.8** (`motore/inform612`, Artistic License 2.0) e distribuita con
licenza **MIT**: si può modificare e usare in giochi venduti. Fino alla 0.18 Forgia usava la libreria 6/11 con INFIT 2.5, la cui licenza
non permette copie modificate né usi a pagamento.

- `forgialingua.h` è il file della lingua (si sceglie con `+language_name=forgialingua`). Contiene la bussola, le parole del parser
  (`*__WD`), pronomi e descrittori, `LanguageToInformese`, articoli e preposizioni articolate, numeri, infiniti dei verbi
  (`LanguageVerb`, `LanguageCommand` per le domande del parser) e tutti i messaggi (`LanguageLM`).
- `forgialinguag.h` sostituisce `grammar.h`: verbi di servizio, verbi del gioco con le preposizioni in tutte le forme articolate,
  `Locale` (senza il blocco della 6.12 che elencava, in inglese, il contenuto dei contenitori di scenario), l'oggetto
  `FL_Estensione` con `ext_parsenumber` per i numeri in lettere, e la coda di `grammar.h` (`Stub`, `Default`, `LIBRARY_STAGE`).
- **Articoli**: `LanguageContraction` sceglie fra tre forme (vocale o h + vocale; s impura, z, x, y, gn, ps, pn, pt, i + vocale; il resto).
  `LanguageArticles` ha quattro gruppi (maschile/femminile × singolare/plurale) di tre forme ciascuno.
- **Preposizioni articolate**: `FL_PrepArt(o, prep, maiuscola)` e le regole di stampa `(del) (al) (dal) (nel) (sul) (col)` e
  `(CDel)…`; con `proper` o `articles` la preposizione resta semplice (*di Tobia*), con il giocatore diventa *di te*, *su di te*.
- **Pronomi attaccati** (`FL_Clitici`): solo a inizio comando, o dopo *e* se la parola non è il nome di un oggetto; il pronome si stacca
  se quel che resta (anche togliendo la consonante raddoppiata: *dallo → da*) è un verbo del dizionario.
- **Comandi concatenati**: *e* e la virgola davanti a un verbo diventano un punto, purché il verbo non sia il nome di un oggetto
  (`FL_SoloVerbo`; il flag `DICT_NOUN` non basta, il compilatore lo dà a ogni parola citata nel codice) e non sia un articolo
  (*i dardi*). La virgola dopo il primo nome resta (*Tobia, prendi la mela*).
- **Precedenza in Inform**: nelle condizioni si usano variabili intermedie; `c == a or b || (…)` non fa quello che sembra.
- **Prove**: `tests/lingua/prova_lingua.inf` (giocato da `Forgia.Verifiche`) e il bot di Rocca Corvina, che deve dare gli stessi
  risultati di prima. La copia in `RoccaCorvina/lib/forgialingua` dev'essere identica.

```mermaid
flowchart TB
    In["Il giocatore scrive<br/><i>prendi la lanterna e accendila</i>"]
    subgraph FL["Forgia Lingua · forgialingua.h"]
        direction TB
        LTI["LanguageToInformese<br/>1. spazio dopo l'apostrofo<br/>2. pronomi attaccati: <i>accendila → accendi essa</i><br/>3. <i>e</i> / virgola davanti a un verbo → <i>.</i>"]
        Num["ext_parsenumber (forgialinguag.h)<br/><i>centottanta → 180</i>"]
        LM["LanguageLM, LanguageCommand<br/>messaggi, domande del parser"]
        Art["LanguageArticles, (del) (nel) (sul)…<br/><i>lo scudo · l'hotel · sugli elmi</i>"]
    end
    BP["BeforeParsing (motore, dnd_parser.h)<br/>infiniti, cortesie, refusi"]
    Par["parser.h · libreria 6.12.8<br/>+ grammatica forgialinguag.h<br/>+ dnd_grammar.h"]
    Az["Azione<br/>##Take lanterna · ##SwitchOn lanterna"]
    Out["<i>Presa.<br/>Accendi la lanterna.</i>"]

    In --> LTI --> BP --> Par
    Par -. "un numero?" .-> Num
    Par --> Az --> LM --> Out
    LM --> Art
```

### Filtro italiano dei comandi (`dnd_parser.h`)

Il parser vero è quello della libreria Inform (`parser.h`). `LanguageToInformese` di Forgia Lingua sistema apostrofi, pronomi e
comandi concatenati; poi `dnd_parser.h` applica, nel punto d'ingresso `BeforeParsing`, le regole proprie del motore. Passaggi:

1. `PulisciCaratteri`: apostrofi (quello tipografico arriva come `?`), punteggiatura; `ProvaAccenti` per le parole ignote.
2. `FormeDellaLibreria`: le forme che grammatica e libreria si aspettano (`tutte` → `tutto`, `tranne` → `eccetto`, `no` → `nov`…).
3. `SistemaVerbo`: solo sulla prima parola del comando. Toglie «voglio», «prova a»…; `FormaVerbo` riporta infiniti, prima persona e
   pronomi attaccati o anteposti all'imperativo, accettando il risultato solo se è un verbo del dizionario.
4. `TogliSuperflue` («per favore», «bene»), 5. `Concatena` («e», «poi», virgola + verbo → `.`).
6. `CorreggiRefusi`: distanza di una lettera. I nomi si cercano solo tra le cose in vista, visibili e non segrete; con i verbi di
   `VerboRischioso` non si corregge, si suggerisce (`refuso_parola`, stampato da `ParserError`).

Il parser può rileggere la stessa frase più volte (domande «Cosa intendi…», comandi concatenati): il filtro dev'essere **idempotente**.
`SistemaPronomi` rimette a posto i pronomi che la libreria fa puntare alle direzioni. Con `Constant PARSER_TEST;` il gioco stampa
ogni frase riscritta.

### Oggetti distruttibili

`ROMPI`, `SPEZZA`, `SFONDA`, `FORZA`, `SFASCIA` (e `APRI … CON IL PIEDE DI PORCO` su un forziere) arrivano a `RompiOggetto(o)` in
`dnd_mondo.h`, chiamata da `GamePreRoutine` per `##Attack`/`##BreakObj` quando l'oggetto ha `cd_rompere > 0`. Regole (PHB/DMG 2024):
prova di Forza (Atletica) contro `cd_rompere`, vantaggio con il piede di porco (`HaLeva`) o in ira (già in `CheckRoll`), un solo
tentativo (`rompi_tentato`), azione in combattimento (`UseAction`). Se riesce l'oggetto viene rimosso e il contenuto va a terra: chi ha
`frantumi` (stringa; 1 = «X va in pezzi»; 0 = non fragile) e non ha `importante` si rompe con `random(2) == 1`; `rompi_premio` fa cadere anche
il premio nascosto di una prova. Con `rompi_rumore` il fracasso chiama `WakeDormant(0); StartCombat()` se ci sono dormienti.

Nel generatore: `Distruttibile` → `cd_rompere, rompi_tentato 0, rompi_rumore, testo_rotto`; `Fragile` → `frantumi` (le classi Pozione,
AcquaSanta e FuocoAlchimista hanno già una frase; `frantumi 0` se l'autore toglie la spunta); `importante 1` se l'oggetto è fragile e
importante per scelta o perché è una chiave, l'oggetto della vittoria o fa salire di livello (`ImportanteEffettivo`). `Fragile` nel modello
è calcolato: `FragileScelto ?? FragileDiSerie(Tipo)`, così i file vecchi prendono il valore di serie.

### Esportazione HTML

`Forgia.Core/Esportazione/EsportatoreGioco.Html` legge la risorsa `parchment.html.gz` (Parchment single-file con il solo
interprete Glulxe) e sostituisce i segnaposto `{{FORGIA-TITOLO}}` e `<!--FORGIA-STORIA-->` con il titolo e con
`<script type="text/plain;gzip" id="gioco.ulx">base64(gzip(ulx))</script>` più `parchment_options`
(`single_file`, `autoplay`, `play_in_iframe`, `story.url = "embedded:gioco.ulx"`, `format`, `title`).
Lo script `MemoriaDiRiserva`, in testa, sostituisce cookie e memoria del browser quando sono negati (file locali sui telefoni).
`parchment-modello.py` toglie anche `import("data:…")` e `fetch("data:…")`, che Safari su iPhone rifiuta: il motore Glulxe è uno script normale. `CaratteriTattili`
porta il testo a 16 pixel sugli schermi tattili: sotto, Safari ingrandisce la pagina appena si scrive. Per aggiornare Parchment:
`node tools/make-single-file.js --story_file=X.ulx` nel suo repository, poi `scripts/parchment-modello.py parchment.html`.

### Esportazione come app (Lectrote)

`Forgia.Core/Esportazione/EsportatoreLectrote` crea un'app autonoma con [Lectrote](https://github.com/erkyrath/lectrote)
(Andrew Plotkin, MIT: Electron + motore Glulx Quixe), come quella delle release di Rocca Corvina.
Costruire un'app Electron richiede Node e `electron-packager`, che l'utente non ha: per questo la CI prepara una volta due
**modelli** con un gioco segnaposto (`scripts/modello-lectrote.sh`, dalla cartella `lectrote/`: `package.json` con
`productName` "Avventura" e `lectrotePackagedGame` "gioco/gioco.ulx", `play.html` e `about.html` con i segnaposto
`{{FORGIA-TITOLO}}`, `{{FORGIA-SOTTOTITOLO}}`, `{{FORGIA-AUTORE}}`, icone in `resources/`). I job `modello-windows` e `modello-mac`
li tengono in cache finché non cambiano `lectrote/` o lo script; i pacchetti di Forgia li includono in `lectrote/` (Windows)
e in `Forgia.app/Contents/Resources/lectrote/` (Mac).

All'esportazione `Crea(sistema, modello, ulx, InfoApp, zip)` riscrive lo zip **a livello di byte**: legge la directory centrale
del modello e copia ogni voce compressa così com'è con il nuovo percorso (cartella e `.exe` / `.app` col nome del gioco),
ricomprimendo solo `gioco/gioco.ulx`, `package.json` (`name`, `productName`, `version`, `description`, `lectroteCopyright`),
`play.html`, `about.html` e, per il Mac, `Info.plist` (`CFBundleName`, `CFBundleDisplayName`, `CFBundleExecutable`, `CFBundleIdentifier`).
Sul Mac Electron cerca gli helper come `Frameworks/<CFBundleName> Helper….app`: per questo vengono rinominati anche l'eseguibile
`Contents/MacOS/Avventura`, le cartelle e gli eseguibili `Avventura Helper (GPU|Renderer|Plugin)` e i loro `Info.plist`. Aggiunge
`LEGGIMI.txt`. La copia grezza conserva gli attributi Unix (eseguibili e collegamenti simbolici del framework Electron) e il
campo "creato da", che `ZipArchive` su Windows riscriverebbe: così l'app per Mac esportata da Windows si estrae correttamente.
Il gioco aggiunto invalida la firma ad-hoc del modello: Forgia per Mac la rifà (`ditto -x`, `codesign --force --deep --sign -`,
`ditto -c`); da Windows non si può, e il LEGGIMI spiega i due comandi da Terminale. Nessuna delle due app è firmata da un
editore registrato, quindi SmartScreen e Gatekeeper chiedono conferma al primo avvio.

```mermaid
sequenceDiagram
    actor U as Autore
    participant F as Editor (WPF / Avalonia)
    participant C as CompilatoreInform
    participant E as EsportatoreLectrote
    participant M as Modello lectrote-*.zip
    U->>F: File → Esporta l'app (Windows o macOS)
    F->>E: TrovaModello(sistema, cartella del programma)
    F->>C: CompilaAsync(avventura)
    C-->>F: gioco.ulx
    U->>F: sceglie dove salvare lo zip
    F->>E: Crea(sistema, modello, ulx, InfoApp, zip)
    E->>M: legge la directory centrale
    loop ogni voce del modello
        alt gioco.ulx, package.json, play.html, about.html, Info.plist
            E->>E: sostituisce il contenuto (deflate + CRC-32)
        else tutte le altre
            E->>E: copia i byte compressi così come sono, col nuovo percorso
        end
    end
    E->>E: aggiunge LEGGIMI.txt e scrive la directory centrale
    opt Forgia per Mac, app per macOS
        F->>F: ditto -x, codesign --force --deep --sign -, ditto -c
    end
    F-->>U: zip pronto da condividere
```

**Interprete di "Gioca".** `InterpreteIncluso.Prepara(sistema, modello, cartellaDati)` usa lo stesso modello come interprete:
lo estrae una volta in `<dati>/interprete/windows|mac` (sul Mac con `ditto -x -k`, per i collegamenti simbolici), toglie
`lectrotePackagedGame` da `package.json` (Lectrote in modalità libera apre il file passato in `argv`; un secondo avvio passa il
file all'istanza già aperta), imposta `do_vm_autosave: false` in `play.html` (ogni prova riparte da capo), rifirma ad-hoc sul Mac
e scrive `pronto.txt` con dimensione e data del modello. Ordine di scelta in `Gioca`: interprete scelto dall'utente
(`Impostazioni.Interprete`), Lectrote incluso, Gargoyle trovato nelle cartelle standard, richiesta all'utente.

```mermaid
flowchart TD
    A([Gioca F5]) --> B[CompilaAsync: gioco.ulx]
    B --> C{Interprete scelto<br/>dall'utente?}
    C -- sì --> G[Avvia l'interprete scelto con gioco.ulx]
    C -- no --> D{Modello lectrote-*.zip<br/>per questo sistema?}
    D -- no --> H{Gargoyle installato?}
    D -- sì --> E{interprete/…/pronto.txt<br/>uguale al modello?}
    E -- sì --> F[Avvia Lectrote con gioco.ulx]
    E -- no --> P[Estrai il modello · togli lectrotePackagedGame ·<br/>autosalvataggio spento · firma ad-hoc sul Mac · scrivi pronto.txt]
    P --> F
    H -- sì --> G
    H -- no --> I[Chiedi all'utente di sceglierne uno]
```

La CI verifica l'esportazione con modelli finti (`Forgia.Verifiche`: nomi, contenuti, permessi, link, "creato da Unix") e con quelli
veri: esporta il Mulino dei Lupi per i due sistemi, avvia l'app Windows sul runner Windows e, sul runner macOS, controlla link ed
eseguibile, rifà la firma e avvia l'app per 20 secondi.

### Condizioni e aree persistenti
- **Unto** (`sp_unto`): oltre al TS iniziale salva `unto_fine` (round in cui finisce) e `unto_centro` (distanza del centro dell'area);
  `FineTurnoUnto`, chiamata da `RunUntilPlayer` dopo ogni `MonsterTurn`, rifà il TS su Destrezza a chi finisce il turno entro 1,5 metri dal centro.
- **A terra** (`MC_PRONO`): vantaggio agli attacchi del giocatore se il bersaglio è entro 1,5 metri (`mdist <= 5`), svantaggio oltre;
  lo stesso per i mostri contro il giocatore a terra.
- **Sfocatura** (`PC_SFOCATO`, concentrazione) e **Immagine speculare** (`immagini`, da 3 a 0) agiscono in `MonsterAttack`;
  **Frantumare** dà svantaggio al TS ai mostri con l'attributo `inorganico` (proprietà `Mostro.Inorganico` dell'editor, automatica per i costrutti del bestiario).
- **Scudo**: classe `Scudo` del motore (l'oggetto di serie `scudo_obj` e quelli dell'editor, `TipoOggetto.Scudo`); `ScudoImbracciato()` restituisce quello indossato.

### Artefice (Calderone di Tasha)
L'artefice è l'unica parte del motore fuori dall'SRD: segue le meccaniche e i nomi del *Calderone omnicomprensivo di Tasha* con testi nostri
(decisione dell'autore del 12/12/2026: l'avventura è gratuita). Sottoclassi e infusioni sono in fondo a `dnd_sottoclassi.h`, il resto degli
incantesimi e gli oggetti in `dnd_artefice.h`, le variabili in `dnd_core.h`.
- **Armaiolo** (`p_sub == 3`): `arm_modello` 1 Guardiano / 2 Infiltrato, scelto in `ScegliSottoclasse` e cambiato con MODELLO
  (`CambiaModello`, permesso da `cambio_modello` dopo un riposo). `Infiltrato()` rende a distanza l'arma naturale (`ArmaNaturaleD` 1d6
  fulmine, `FightSub`/`PlayerWeaponAttack`), aggiunge 1d6 una volta per turno (`t_fulmine` in `DanniExtraSub`), 5 piedi di movimento
  (`StartPlayerTurn`) e il vantaggio alla Furtività (`CheckRoll`).
- **Infusioni**: bit `IN_*` in `infusioni`, al massimo `InfusioniMax()` (2, 3 dal 6°). `ScegliInfusioni` (2° livello e INFONDI dopo un
  riposo lungo, flag `infondi_ok`) e `NuovaInfusione` (6°); le armi infuse ricevono l'attributo `infusa` e sono ricordate in
  `inf_arma`/`inf_dist`/`inf_lancio`/`inf_splend`. Le infusioni sono `NUM_INFUSIONI` (14), numerate nel menu senza buchi. Effetti: `PlayerAC` (Difesa, Repulsione), `SpellAttackBonus` (Focus), `PlayerResists`
  (Armatura resistente), `PlayerWeaponAttack` (Ritorno dell'arma), `RicaricaSub` (anello). Le cariche tornano in `RiposoLungoArtefice`.
- **Replicare un oggetto magico** (`IN_REPLICA`): oggetti di classe `OggettoReplicato` (`repl_lv` livello minimo, `repl_desc`, `cariche`/`cariche_max`,
  `usa`), fuori dal mondo finché `ReplicaOggetto` non li dà al giocatore; `RimuoviReplicati` li toglie quando cambiano le infusioni e
  `RicaricaReplicati` li ricarica. I bonus passivi passano da `VantaggioProva` e `BonusOggetti` (chiamate da `CheckRoll`), la luce da `AggiornaLuce`.
- **Servo omuncolo** (`IN_OMUNCOLO`): `OmuncoloSub` con l'azione bonus, `FineTurnoServitori` da solo se è rimasta; `OmuncoloIncanala` evita il
  movimento negli incantesimi con `sp_contatto 1`. Non è un bersaglio dei mostri. **Stivali** (`SentieroSub`): serve `t_mosso`.
- **Armatura della forza magica**: `BonusForzaMagica`, in `CheckRoll` e `SaveRoll`. Con `ripeti_tiro` (Ispirazione e simili) i bonus già spesi restano.
- **Reazioni**: `AssorbireElementi` (da `PlayerTakeDamage`), `MenteAcuta` (TS di concentrazione fallito), `ReazioniInfusioni`
  (da `MonsterAttack` dopo un colpo: scudo della repulsione, arma splendente con `MC_ACCECATO`).
- **Effetti nel tempo**: `FineTurnoArtefice` (dopo il turno di ogni mostro: acido della Freccia acida, fine della cecità),
  `FineTurnoPGArtefice` (dopo il turno del PG: la Sfera infuocata agisce da sola, scadono Assorbire elementi e Raggio di infermità),
  `DanniSeparatiSub` (danni con un tipo proprio dopo un colpo: Assorbire elementi, Punizione marchiante), `AzzeraArtefice` a fine scontro.
- **Trucchetti**: `trucchetti_art` (bit, nell'ordine di `lista_trucchetti`) scelti in `ScegliTrucchettiArtefice` nella creazione completa;
  `TrucchettiArtefice` li insegna. Le due lame (`sp_contatto 2`) fanno un attacco con l'arma: `lama_tipo` attiva `EffettoLama` da `DanniSeparatiSub`.
- **Proprietà degli incantesimi** usate da `CastSub`: `sp_gittata`, `sp_rituale` (niente slot fuori dal combattimento), `sp_area` (la concentrazione
  non è legata a un bersaglio), `TG_OPZ` (su di sé o contro un nemico), `prima` (può rifiutare il lancio senza spendere nulla).
- **Agganci degli incantesimi nel combattimento**: `InizioTurnoMostroArtefice` (acido), `LottaRagnatela`, `MovimentoImpedito` (da `Approach`:
  trattenuto, levitato, spaventato, Lama roboante, trabocchetto), `AttaccoImpedito` (da `MonsterAttack`: Santuario, Levitazione),
  `FineTurnoIncantesimi` (falò, trabocchetto, paura), `FineConcArtefice` (da `EndConcentration`: toglie condizioni ed effetti).
  Condizioni nuove: `MC_LUMIN`, `MC_ACIDO`, `MC_TRATTENUTO`, `MC_LEVITATO`, `MC_SPAVENTATO`, `MC_RIDOTTO`; la cecità ha un contatore per mostro (`mcieco`).
- **Effetti fino al riposo**: `FineEffettiOra` (da `ShortRestSub` e `LongRestSub`). Fuori dal combattimento: `CadutaMorbida` e Movimenti del ragno in `PassTrap`.
  Gli incantesimi a contatto (`sp_contatto`, Stretta folgorante) fanno raggiungere il bersaglio in `CastSub` prima di spendere l'azione;
  `scosso` toglie l'attacco di opportunità a chi è stato colpito.

```mermaid
sequenceDiagram
    participant M as MonsterAttack
    participant D as PlayerTakeDamage
    participant A as AssorbireElementi
    participant R as ReazioniInfusioni
    participant P as PlayerWeaponAttack
    M->>D: danni (tipo t)
    D->>A: t è acido, freddo, fuoco, fulmine o tuono?
    A-->>D: sì/no del giocatore: resistenza, assorbi_t e assorbi_n
    D-->>M: PF aggiornati (Mente acuta se cade la concentrazione)
    M->>R: colpito: scudo della repulsione o arma splendente?
    Note over P: turno successivo del PG
    P->>P: DanniSeparatiSub: +Nd6 di tipo assorbi_t al primo colpo in mischia
```

### Bestiario SRD
`src/Forgia.Core/Catalogo/bestiario_srd.json` si rigenera con `python3 scripts/bestiario_srd.py <cartella>`, dove la cartella contiene
`Creature.json`, `CreatureAction.json`, `CreatureActionAttack.json` e `CreatureTrait.json` di Open5e
(`open5e-api`, `data/v2/wizards-of-the-coast/srd-2024`). Quando un'azione non ha l'attacco in forma strutturata, lo script lo legge dal
testo («Melee Attack Roll: +5 … 10 (2d6 + 3) Slashing damage plus 3 (1d6) Acid damage»); i nomi italiani degli attacchi sono nel
dizionario `ARMI`. Solo le creature senza attacchi nell'SRD (mosca gigante, ippocampo, fungo urlante) ricevono un colpo generico.

## Avventure classiche

Dalla 0.23 Forgia crea due tipi di progetto, scelti all'avvio nella finestra **Nuovo progetto** (`FinestraNuovoProgetto` in WPF e Avalonia;
modelli ed esempi in `Core/Editor/NuovoProgetto.cs`; si spegne con `Impostazioni.MostraNuovoProgetto`). Dalla 0.28.2 la finestra, nel suo
`Closing`, riattiva il proprietario (e l'editor chiama `Activate()` dopo `ShowDialog`): chiudendo un dialogo modale Windows può dare il
primo piano a un'altra applicazione, e l'editor finiva dietro.

I due tipi:

- **quinta edizione** (`TipoAvventura.Dnd`, il valore di serie, quindi i vecchi `.forgia` restano così): il motore `dnd_*.h`;
- **classica** (`TipoAvventura.Classica`): avventura testuale tradizionale senza regole di gioco di ruolo.

Il modello aggiunge `Cosa` (`$tipo` `cosa`: flag che diventano attributi Inform, contenuto, chiave, punti) e `Persona` (`persona`: saluto,
risposta generica, `Argomento`), entrambi con una lista di `Reazione`; anche `Stanza` ha `Reazioni` e `Punti`, `Collegamento` ha `Bloccata`
e `TestoBloccata`, `Porta` ha `Aperta`. `TipoVittoria` aggiunge `PunteggioMassimo` e `DaUnaReazione`. Tutto è in `Modello/Classico.cs`.

`GeneratoreInform.Genera` passa le avventure classiche a `GeneratoreClassico`, che scrive il gioco con `motore/forgia_classica.h`
(classi `Luogo`, `Porta`, `Cosa`, `Persona`; `Guadagna`, `Vinci`, `Muori`, `ReazPronta`/`ReazManca`/`ReazFatta`, `Appare`, `DaAlGiocatore`,
`Sparisce`, `ApriUscita`, `PortaIn`) e `forgia_classicag.h` (AIUTO, BEVI DA). Del motore D&D riusa solo `dnd_parser.h` e `dnd_scena.h`; i due nomi
D&D che citano (`Trappola.trovata`, `FightSub`) sono dichiarati vuoti in `forgia_classica.h`. **Questi file non sono condivisi con Rocca Corvina.**
`Cosa`, `Persona` e `Porta` usano `ParseNoun` (copia di quella di `dnd_core.h`) per capire i nomi con preposizioni («corpo di Jafar»,
«cassetta delle lettere»); `DaAlGiocatore` conta come una presa (punti della cosa ed eventuale vittoria). Il validatore considera
raggiungibili anche le stanze in cui porta una reazione (`PortaIn`). Una reazione a Esaminare con *Poi la libreria continua*
chiama `ExamineSub()` prima del suo testo e poi restituisce `true`: la descrizione viene prima del commento.

**USA e SEGUI.** `forgia_classicag.h` definisce `usa`/`utilizza`/`adopera`/`applica` (`* noun -> Use`, `* held 'su'... noun -> UseOn reverse`:
`noun` è il bersaglio, `second` lo strumento, come in APRI … CON) e `segui`/`insegui`. `GeneratoreClassico.UsiDi` scrive per ogni cosa la proprietà
`usa_su`: coppie `oggetto ##Azione` delle reazioni che la vogliono come `ConId` (APRI CON, METTI NEL, DAI A… prima le altre, DAI per ultima) e, in fondo,
`self ##Fv_<parola>` per i suoi comandi nuovi. `UsaCerca` prova le coppie con il primo oggetto a portata (`TestScope`); poi `UseSub` ripiega sull'uso
naturale (sblocca ciò che ha `with_key` uguale alla cosa, accende, mangia, beve, indossa, apre) e `UseOnSub` su metti dentro/sopra, sblocca, mostra.
Una reazione a Usare o UsareSu passa prima dal `before` della cosa, come ogni altra. `GamePreRoutine` (in `forgia_classica.h`) trasforma
METTI X SU/IN Y in `<<UseOn Y X>>` quando X ha in `usa_su` la coppia `Y ##UseOn`: per il giocatore «metti» e «usa» sono la stessa cosa. Il validatore avvisa quando le parole di un comando nuovo
(o una loro forma: «pianta» → «piantare») non compaiono in nessun testo dell'avventura fuori dalla reazione stessa (`SuggeritoNeiTesti`, sul JSON salvato).

**Parole d'ordine** (`AzioneReazione.Dire`, su stanze e personaggi; le frasi stanno in `Reazione.Verbo`, separate da virgole).
`GeneratoreClassico.FrasiDire` le riduce a parole di dizionario senza articoli, preposizioni e punteggiatura e il generatore scrive un array
`fr_<reazione>_<n> --> n 'parola' …` per frase. Nella stanza la reazione è un caso `Parola` del `before`; su un personaggio è un caso `Answer`
della `life`, unito a quello degli argomenti (`action == ##Answer && FraseDetta(…)` prima di `ParlaDi`), e il personaggio riceve `parole_dette`.
In `forgia_classicag.h`: `Extend 'rispondi' first * FraseLibera -> Parola` (DI' senza «a qualcuno»: il token `FraseLibera` fallisce se c'è
«a/al/alla…», così resta la riga di Answer e la libreria non sceglie «(a te)») e `Verb 'digita' 'componi' 'pronuncia' 'sussurra' 'recita'`.
La prima parola di ogni frase che non è già un verbo diventa un verbo del gioco (`* -> Parola`, `* topic -> Parola`), per scrivere
APRITI SESAMO da solo. In `forgia_classica.h`: `FraseCalcola` (dopo DI', DIGITA… o dalla prima parola, fino al punto), `FraseUguale` (salta
virgolette, punteggiatura e `fr_vuote`), `FraseDetta(arr)` (con Answer usa `consult_from`/`consult_words`) e `ParolaSub`, che prova la
`life` dei personaggi presenti con `parole_dette` (con `sw__var = ##Answer`) e poi risponde «Le tue parole si perdono nel silenzio».
Il validatore segnala frasi vuote, frasi che cominciano con un comando del gioco e parole che non compaiono in nessun testo.

In CHIEDI/DOMANDA/PARLA DI (`action_to_be` Ask, AskTo, Tell) `ParseNoun` si ferma al primo «di»: «chiedi a Kynes di Liet» non legge più
«Kynes di Liet» come un nome solo (vale anche in `dnd_core.h`, condiviso con Rocca Corvina).

`Reazione.ConsumaCon` fa sparire l'altra cosa (`Sparisce(second)`); i `TestoDopo` diventano routine `description`/`initial` che guardano `f_reaz` partendo dall'ultimo dell'elenco.
Le `Persona` sono `transparent`: ciò che portano si vede e si esamina, ma non si prende.
Una reazione diventa un caso nel `before` del suo oggetto (nel `life` per Dare, Mostrare, Baciare, Svegliare e Attaccare sui personaggi):

```inform
Push:
    if (ReazPronta(3, 1, co_lampada, 2)) {      ! numero, una volta, richiede, dopo la reazione 2
        print "Testo^"; ReazFatta(3, 5);        ! segna «già successo» e dà 5 punti una volta sola
        Appare(co_chiave); ApriUscita(1); Vinci(); rtrue;
    }
```

`AzioniReazione.AzioneInform` dà l'azione: `MettereDentro`/`MettereSopra` sono l'azione finta `Receive` (con `receive_action`) sulla cosa che riceve,
`LanciareContro` è `ThrownAt`, `Dare`/`Mostrare` sono `Give`/`Show` nel `life` del personaggio, un comando nuovo è un verbo `Fv_<parola>`
(`Verb 'w1' 'w2' * noun -> Fv_w1 * -> Fv_w1`). Il numero di ogni reazione e di ogni argomento è l'indice dell'array `f_reaz` (lo stato «già successo»
che serve a `DopoId`); le uscite bloccate leggono `f_uscita`. `PunteggioMassimo` somma i punti di stanze, cose, reazioni e argomenti (`MAX_SCORE`).

Il `Validatore` ha un ramo `Classica`: elementi della quinta edizione in un'avventura classica, riferimenti delle reazioni, comandi nuovi che sono già verbi
della libreria (`Validazione/VerbiLibreria.cs`, generato dalla grammatica: le verifiche controllano che sia aggiornato), uscite bloccate che nessuna reazione apre,
cose assenti che nessuno fa comparire, vittoria irraggiungibile, testi di esempio mai cambiati (`Validazione/TestiDiPartenza.cs`, anche per la quinta edizione). Gli editor scelgono pannelli (`EditorProprieta.Classico.cs`, `PannelloProprieta.Classico.cs`),
casella strumenti (`Operazioni.CasellaStrumentiClassica`, codici `cosa:Tipo` e `persona`) e menu `Aggiungi` dal tipo dell'avventura; gli elenchi comuni
sono in `Core/Editor/ModuloClassico.cs`. L'esempio è `Esempi.FaroDiCapoNebbia()` (`Catalogo/EsempioFaro.cs`): le verifiche lo giocano fino alla vittoria con 56 punti su 56.

```mermaid
classDiagram
    direction TB
    class Avventura {
        +TipoAvventura Tipo
        +bool Classica
    }
    class Stanza {
        +int Punti
        +ObservableCollection~Reazione~ Reazioni
        +ObservableCollection~TestoDopo~ TestiDopo
    }
    class Collegamento {
        +bool Bloccata
        +string TestoBloccata
    }
    class Cosa {
        +TipoCosa Tipo
        +bool Fissa, Scenario, Nascosta, Assente
        +bool Contenitore, Ripiano, Apribile, ChiusaAChiave
        +bool Luce, Accendibile, Indossabile, Commestibile, Bevibile
        +int Punti
        +ObservableCollection~Cosa~ Contenuto
        +ObservableCollection~Reazione~ Reazioni
        +ObservableCollection~TestoDopo~ TestiDopo
    }
    class Persona {
        +string Saluto
        +string RispostaGenerica
        +ObservableCollection~Argomento~ Argomenti
        +ObservableCollection~Cosa~ Contenuto
        +ObservableCollection~Reazione~ Reazioni
        +ObservableCollection~TestoDopo~ TestiDopo
    }
    class TestoDopo {
        +string DopoId
        +string Descrizione
        +string DescrizioneIniziale
    }
    class Argomento {
        +string Parole
        +string Risposta
        +int Punti
    }
    class Reazione {
        +AzioneReazione Azione
        +string Verbo
        +string ConId
        +bool ConsumaCon
        +string RichiedeId, DopoId
        +bool UnaVolta
        +string Testo
        +int Punti
        +string FaApparireId, DaAlGiocatoreId, FaSparireId
        +string ApreUscitaId, PortaInId
        +FineReazione Fine
    }
    class GeneratoreClassico {
        +Genera(Avventura)$ CodiceGenerato
        +PunteggioMassimo(Avventura)$ int
        +TutteLeReazioni(Avventura)$
    }
    class forgia_classica_h {
        <<Inform 6>>
        Class Luogo, Porta, Cosa, Persona
        ReazPronta() / ReazFatta()
        Appare() / Sparisce() / ApriUscita()
        Vinci() / Muori() / FraseDetta()
    }
    Entita <|-- Cosa
    Entita <|-- Persona
    Avventura "1" *-- "*" Stanza
    Avventura "1" *-- "*" Collegamento
    Stanza "1" *-- "*" Cosa
    Stanza "1" *-- "*" Persona
    Cosa "1" *-- "*" Cosa : dentro o sopra
    Persona "1" *-- "*" Argomento
    Cosa "1" *-- "*" Reazione
    Persona "1" *-- "*" Reazione
    Stanza "1" *-- "*" Reazione
    Cosa "1" *-- "*" TestoDopo
    Persona "1" *-- "*" TestoDopo
    Stanza "1" *-- "*" TestoDopo
    TestoDopo ..> Reazione : dopo
    GeneratoreClassico ..> Avventura : legge
    GeneratoreClassico ..> forgia_classica_h : include
```

## Oggetti magici e carte

`Oggetto.Scheda` è null per gli oggetti comuni. Il generatore aggiunge `class Magico` e le proprietà `mg_*` solo se la scheda c'è; gli enum
`EffettoMagico`, `Rarita` e `RicaricaMagica` seguono l'ordine delle costanti del motore. Le carte (63 × 88 mm) sono vettoriali e disegnate su `ITela`,
come le mappe; `SfogliaPdf` è l'anteprima condivisa.

```mermaid
classDiagram
    class Oggetto {
        +TipoOggetto Tipo
        +SchedaMagica Scheda
        +PuoAvereScheda(tipo) bool
    }
    class SchedaMagica {
        +Rarita Rarita
        +bool Sintonia
        +int BonusCa
        +EffettoMagico Effetto
        +string Incantesimo
        +int Cariche
    }
    class OggettiMagici {
        <<static>>
        +Tutti ModelloMagico[]
        +NuovoPersonalizzato() Oggetto
    }
    class OggettiPersonali {
        +List~Oggetto~ Oggetti
        +Carica(percorso)
        +Salva()
    }
    class SchedeOggetti {
        <<static>>
        +Testo(oggetto) string
        +RigaTipo(oggetto) string
        +Incantesimi
    }
    class Carte {
        <<static>>
        +Componi(oggetti, titolo, dorsi) DocumentoPdf
        +Disegna(tela, oggetto, piede)
    }
    class FinestraCarte
    class FinestraOggetti
    class SfogliaPdf
    class Magico {
        <<Inform>>
        mg_rar, mg_sint, mg_ca
        mg_eff, mg_car
    }
    Oggetto --> "0..1" SchedaMagica
    OggettiMagici ..> Oggetto : crea
    OggettiPersonali o-- Oggetto
    SchedeOggetti ..> SchedaMagica : legge
    Carte ..> SchedeOggetti
    FinestraCarte --> Carte
    FinestraCarte *-- SfogliaPdf
    FinestraOggetti --> OggettiPersonali
    FinestraOggetti --> FinestraCarte
    GeneratoreInform ..> Magico : genera
```

## Aggiornamenti

Windows usa [Velopack](https://velopack.io) (`Avvio.cs`, `MainWindow.Aggiornamenti.cs`); il Mac cerca la release con `ControlloVersione` e,
avuto il consenso dell'utente, si sostituisce con `AggiornamentoMac` (`Forgia.Core/Aggiornamenti`).

```mermaid
sequenceDiagram
    actor U as Utente
    participant F as MainWindow (Windows)
    participant V as Velopack UpdateManager
    participant G as GitHub Releases
    F->>V: CheckForUpdatesAsync() all'avvio
    V->>G: releases.win.json
    G-->>V: versioni disponibili
    V-->>F: UpdateInfo (o null)
    F-->>U: barra "È disponibile Forgia X.Y.Z"
    U->>F: Aggiorna e riavvia
    F->>V: DownloadUpdatesAsync()
    V->>G: pacchetto differenze o completo
    F->>U: altre finestre aperte? modifiche da salvare?
    F->>V: WaitExitThenApplyUpdates(avventura aperta)
    Note over F,V: Forgia si chiude, Update.exe sostituisce la cartella current e la riapre
```

```mermaid
classDiagram
    class Avvio { +Main() }
    class MainWindow {
        -UpdateManager _aggiornamenti
        -CercaAggiornamenti(manuale)
        -Aggiorna_Click()
        -AltreCopieAperte() bool
    }
    class FinestraPrincipale {
        -CercaAggiornamenti(manuale)
        +MostraAggiornamento(nuova)
    }
    class ControlloVersione {
        <<static>>
        +Cerca(attuale, finaleFile) NuovaVersione
        +Scegli(json, attuale, finaleFile) NuovaVersione
    }
    class NuovaVersione {
        <<record>>
        +Version Versione
        +string Indirizzo
    }
    Avvio --> VelopackApp : Run()
    MainWindow --> UpdateManager : Windows
    FinestraPrincipale --> ControlloVersione : Mac
    ControlloVersione ..> NuovaVersione
```

Su Mac:

```mermaid
sequenceDiagram
    actor U as Utente
    participant F as FinestraPrincipale (Mac)
    participant A as AggiornamentoMac
    participant G as GitHub Releases
    participant S as aggiorna.sh
    F->>G: ControlloVersione.Cerca()
    G-->>F: zip, impronta SHA-256, dimensione
    U->>F: Aggiorna e riavvia, poi Autorizza
    F->>A: Scarica() e controllo dell'impronta
    F->>A: Prepara(): ditto, identificatore, versione, codesign
    F->>U: altre finestre aperte? modifiche da salvare?
    F->>A: Avvia()
    A->>S: processo da aspettare, app nuova, app vecchia
    Note over F,S: Forgia si chiude
    S->>S: vecchia da parte, copia della nuova
    alt cartella non scrivibile
        S->>U: macOS chiede la password di un amministratore
    end
    S->>F: open Forgia.app con l'avventura
    Note over S: se la copia non riesce torna la vecchia e al riavvio Forgia lo dice
```

- **Mac, limiti**: l'app non è firmata con un certificato Apple. Scaricata dal browser va sbloccata a mano la prima volta; gli aggiornamenti
  scaricati da Forgia non ricevono la quarantena. Forgia non toglie quarantene da sola. Da una copia provvisoria di macOS (AppTranslocation)
  o da un disco esterno non si aggiorna: chiede di spostarla in Applicazioni (`Impedimento`).
- **Mac, prova**: `Forgia.Verifiche aggiorna-mac <zip> <versione> <cartella>` esegue lo scambio vero e controlla che l'app si riapra; lo fa la CI.
- **Installer**: `distribuzione/windows/forgia.iss` (Inno Setup) chiede la cartella e lancia il setup di Velopack con `--silent --installto`.
  Velopack svuota la cartella di destinazione e la cancella alla disinstallazione: `Problema()` accetta solo cartelle nuove, vuote o con
  un'installazione di Forgia, scrivibili e con Forgia chiusa. Se Forgia è già altrove, la vecchia copia viene tolta. La CI lo collauda con
  `prova-installer.ps1` (che installa davvero: non lanciarlo sul proprio PC).
- **Id del pacchetto `ForgiaEditor`**: senza indicazioni Velopack installa in `%LocalAppData%\<id>`; `%LocalAppData%\Forgia` contiene già compilazione e
  interprete, e la disinstallazione li cancellerebbe.
- **Niente applicazione automatica all'avvio**: Velopack chiude tutte le copie di Forgia, quindi prima si controlla che non ce ne siano altre.
- **La cartella `current` viene sostituita**: `Strumenti.NellaCartellaApp` impedisce di salvarci le avventure.
- **Release**: il tag deve corrispondere a `<Version>`. I file `.nupkg` e `releases.win.json` non vanno rinominati né tolti.
  `releases.win.json` si carica per ultimo: è quello che rende visibile l'aggiornamento.
- **Repository privato**: il controllo smetterebbe di funzionare; servirebbe un repository pubblico per le sole release.
- **Prova in locale**: pubblicare con `-p:ProvaAggiornamenti=true -p:Version=…` due versioni, impacchettarle con `vpk pack` nella stessa
  cartella e avviare la prima con la variabile `FORGIA_AGGIORNAMENTI` che indica quella cartella.

## Manuale per il pubblico e completo

`scripts/manuale.sh` produce di serie il manuale **per il pubblico**: toglie le parti racchiuse tra `<!--SVILUPPATORI-->` e
`<!--/SVILUPPATORI-->` (il capitolo 22 e la sua voce nell'indice) e rinumera i crediti, togliendo 1 al loro numero qualunque sia. È quello incluso nei pacchetti e allegato
alle release. Con il terzo argomento `completo` include anche il capitolo per gli sviluppatori: la CI lo salva solo come artefatto
della build (`manuale-completo`, 90 giorni). Per aggiungere altro materiale tecnico al manuale basta racchiuderlo tra gli stessi marcatori.
La copertina è un'immagine (`docs/manuale/img/copertina.jpg`) senza la riga della versione: versione e data le scrive sopra la pagina
(`.cop-versione`, con `{{VERSIONE}}` e `{{DATA}}` sostituiti da `manuale.sh`), così l'immagine non va rifatta a ogni release.
Il capitolo 19 è il glossario dei comandi di gioco (quinta edizione e classiche): va aggiornato quando si aggiungono verbi a
`dnd_grammar.h`, `forgia_classicag.h` o alla grammatica di Forgia Lingua.
Il capitolo 6 («L'arte di scrivere un'avventura») è una guida di scrittura per gli autori, comune ai due tipi di avventura; i riquadri
`.lab` (verdi) seguono un esempio unico, *L'orologio di Valdombra*, e le etichette `.tag.d20` / `.tag.cla` segnano ciò che vale per un solo tipo.
Il capitolo 15 è il tutorial classico che costruisce quell'esempio nell'editor: il risultato è `Esempi.OrologioDiValdombra()`
(`Catalogo/EsempioValdombra.cs`), apribile da «Nuova dall'esempio» e dalla finestra Nuovo progetto (`NuovoProgetto.Esempi`). Se si cambia
l'esempio vanno aggiornati i testi del capitolo 15 (campi e testi coincidono con il codice) e la sua soluzione.

«La campana dei sette venti» (`Esempi.CampanaDeiSetteVenti()`, `Catalogo/EsempioSetteVenti.cs`, dalla 0.27) è l'avventura classica grande:
32 stanze, 7 personaggi, 117 punti. Il file ha piccoli aiuti locali (`Scena`, `Ogg`, `Dett`, `Arg`, `Su`, `In`) per scrivere stanze, cose e
reazioni in poche righe. Il manuale racconta come è stata pensata (capitolo 6, sezione 6.18 `#scrivere-quinte`, con il diagramma delle
dipendenze) e ne dà la soluzione (capitolo 18, `#soluzione-campana`): cambiando l'esempio vanno aggiornati entrambi e il percorso nelle verifiche.

## 5. Verifiche e CI

«La Sesta Lama» (`Catalogo/EsempioSestaLama.cs`, parte di `Esempi`) è l'avventura d'esempio più grande: usa insieme dialoghi, negozio,
enigmi, trappole, fulcro, evocazione e codice Inform dell'autore. Attenzione: il suo codice cita gli identificatori generati
(`og_armadio_dei_sequestr`, `mo_lady_ilyana`...), che `TestoInform.Identificatore` tronca a 20 caratteri: cambiando un nome va cambiato anche lì.
Dalla 0.29 ha 37 stanze e non è lineare. Gli aiuti privati `Tarata` (al primo ingresso adatta il boss a `p_level`) e `Salvo` (condizione «è stato
risparmiato»: vivo e fuori da ogni stanza) generano il codice Inform delle stanze; i livelli arrivano dalle spille nel bottino
(`SaleDiLivello`), i tre finali da un oggetto consegnato in dialogo e da due nodi con effetto Vittoria. Le verifiche la giocano per intero con
`BotAvventura` su tre strade (`tests/Forgia.Verifiche/percorsi/sesta_lama_*.txt`): se si cambia una risposta o un nome va aggiornato il percorso.

Inform scopre alcuni errori solo alla fine (per esempio un nome inesistente): li scrive come `line N: Error`, senza il file, e produce
comunque il gioco. `CompilatoreInform` li riconosce e li attribuisce al sorgente generato.

Se il PG è stabile ma a terra, `StabilizedDefeat` (`dnd_combat.h`) fa andare via i nemici, che lasciano cadere le `Chiave` e gli oggetti con `importante 1`
(il generatore lo scrive per `ImportanteEffettivo`: vittoria, livelli, dialoghi); un mostro con `mcr` ≥ 2 o `finale 1` (la vittoria chiede di sconfiggerlo) uccide il PG.
`EndCombat(1)` in questo caso non chiama `cleared`: la stanza resta non superata (niente traguardi né `livello_su`).
Nel motore, la sconfitta contro un mostro con `mcr` ≥ 2 stampa la sua `testo_sconfitta` (proprietà individuale di `dnd_core.h`), o una frase
generica se manca; l'effetto `EFF_OSTILE` dei dialoghi rende ostile chi parla, e lo scontro comincia a fine turno.

Le verifiche giocano l'esempio, il prologo della Sesta Lama, tutto il Faro di Capo Nebbia, L'orologio di Valdombra fino ai due finali e La campana dei sette venti (177 comandi, con una morte e un `annulla`, fino alla vittoria a pieno punteggio) (avventure classiche) con `InterpreteGlulx.cs`, un interprete Glulx minimo e deterministico. Si può usare anche a mano:
`dotnet run --project tests/Forgia.Verifiche -c Release -- gioca <file.ulx> <seme>` (comandi da tastiera, uno per riga).
Le verifiche compilano e giocano anche `tests/lingua/prova_lingua.inf` (articoli, preposizioni, pronomi, numeri di Forgia Lingua):
la compilazione non deve dare né errori né avvisi.

```
python3 scripts/descrizioni.py                          # tooltip dal modello
dotnet run --project tests/Forgia.Verifiche -c Release -- <inform6> motore <cartella>
scripts/diagrammi.sh [chrome]                           # SVG dei diagrammi per il manuale
scripts/manuale.sh Manuale.pdf <chrome>                 # manuale PDF
```

La CI (`.github/workflows/build.yml`) parte sulle pull request, sulle release e a mano (*Run workflow*, che aggiorna anche i rami con
le schermate); su `main` parte da sola solo se cambiano Lectrote o `build.yml`, per rifare la cache dei modelli. Il lavoro `motore-condiviso`
confronta `motore/dnd_*.h` e `motore/forgialingua` con la copia su `main` di Rocca Corvina: una modifica al motore va quindi unita **prima** là. Su Windows compila Inform 6.44, esegue le verifiche, pubblica l'editor ed
esegue il **collaudo dell'interfaccia** (`Forgia.exe --autotest registro.txt`: carica gli esempi, seleziona ogni elemento,
ridimensiona la finestra da 900 a 3840 px) con schermate nel ramo `anteprime-win`; su macOS compila l'app Avalonia e salva
schermate senza schermo (`tests/Forgia.Mac.Anteprima`) nel ramo `anteprime-ci`; lo stesso programma prova lo scorrimento del pannello Proprietà
(rotella, barra, posizione dopo una modifica) e fa fallire la CI se non va. Una classe derivata da un controllo Avalonia con uno stile
(`PannelloProprieta : ScrollViewer`) deve ridefinire `StyleKeyOverride`, altrimenti resta senza modello. Le release si pubblicano creando un tag
`vX.Y.Z` su GitHub: la CI allega gli zip e il manuale.

### Note di piattaforma

- **WPF disegna in software di serie** (`RenderOptions.ProcessRenderMode = SoftwareOnly`): su alcuni sistemi `d3d9.dll`
  faceva cadere il processo in modo nativo durante il ridimensionamento. La voce *Strumenti → Disegna con la scheda video*
  riattiva Direct3D. Non usare `Effect` (shader) nell'interfaccia: le ombre sono disegnate con bordi semitrasparenti.
- Gli errori non gestiti finiscono in `%AppData%\Forgia\errori.log` (Mac: cartella delle impostazioni).

## Temi dell'interfaccia

Ergonomia dell'editor (WPF e Avalonia): casella **Cerca** sopra l'albero e sopra la casella degli strumenti (`Operazioni.Corrisponde`:
minuscole, senza accenti, tutte le parole); il tasto destro nell'albero apre i menu della mappa (`MenuStanza`, `MenuEntita`, `MenuCollegamento`);
**Sposta in** (`Operazioni.Sposta`); il ⊕ trascinato su un'altra stanza apre il menu delle direzioni (`DirezioniPerCollegare`: ordine fisso, la suggerita
in grassetto, le già usate disattivate) e l'uscita ha il sottomenu **Direzione**; **Gioca da questa stanza** (`MappaEditor.GiocaDa` → `FinestraProva`, livello e cose in tasca → `CopiaDaStanza` con `OpzioniProva`, compilata in `<nome>-prova`);
filtro sugli elenchi con più di 12 voci (`FiltroElenco` in WPF, dentro `Scelta` su Mac); caselle di testo alte al massimo 170 px.

Dalla 0.25 (Core in `Editor/Ricerca.cs` e `Editor/Recupero.cs`, interfacce in entrambe le app):
- **Usato da**: `Riferimenti.Di` sulla visita per riflessione `VisitaModello` (proprietà stringa `…Id` che contengono l'id; escluse
  `DaStanzaId`/`AStanzaId`); sezione in fondo al pannello Proprietà; `Operazioni.Elimina` chiede conferma (`Operazioni.Conferma`) se `UsiEsterni` non è vuoto.
- **Cerca e sostituisci** (`CercaSostituisci`, finestra `FinestraCercaSostituisci` non modale, Ctrl+H / Cmd+Alt+F): campi di testo del modello esclusi id,
  `Codice…`, `Modello`, `Sfida`, `Verbo`, `UsciteBloccate`; senza «maiuscole» la sostituzione copia le maiuscole del testo trovato (`ComeOriginale`); un solo `Modifica`.
- **Copia di recupero** (`Recupero`): ogni 60 s se `Documento.Revisione` è cambiata, in `<impostazioni>/recupero`; si cancella quando il documento
  non è modificato e alla chiusura; all'avvio `Rimaste` (processi non più vivi, confrontando pid e ora di avvio) e la proposta di recupero.
- **Recenti** (`Recenti`, `Impostazioni.Recenti`): menu File e finestra Nuovo progetto.
- **Controllo continuo**: timer di 800 ms → `Validatore.Controlla` → spia nella barra di stato; aggiorna anche l'elenco errori se mostra un Controlla.

Dalla 0.28, **grado sfida della stanza** (`Core/Editor/SfidaStanza.cs`): `SfidaStanza.Di(stanza)` somma i PE delle creature che possono combattere
(`Mostro` non `Personaggio`, non `Pacifico` e non `InRiserva`, più gli evocati in `EvocaIds`, ovunque siano) con la tabella «PE per grado di sfida» del Manuale dei Mostri 2024; `GsTotale` è il GS più alto
che non supera la somma; `DifficoltaPer(livello)` usa il «Budget di PE per personaggio» della Guida del DM 2024 (cap. 4), per un solo personaggio.
`GsDi` legge le frazioni dal modello del bestiario (`Mostro.GradoSfida` è intero: senza modello 0 = GS 0, 10 PE). Le mappe (WPF `CreaBlocco`, Avalonia
`DisegnaStanza` e `Suggerimento`) mostrano `Distintivo` («⚔ GS 1/2») tra le icone e `Dettaglio(LivelloIniziale)` nel suggerimento (creature, totale,
difficoltà per i livelli 1-6, avvisi su GS oltre il livello e più di due creature); non nelle avventure classiche. Verifiche: «Grado sfida della stanza».

Dalla 0.28.2 l'**evocazione** è un elenco: `Mostro.EvocaIds` (`List<string>`, sempre riassegnata per passare dal setter). `EvocaId`
resta solo in lettura dei file vecchi (getter `null`, `JsonIgnore` se nullo; il setter aggiunge all'elenco). Con un solo evocato il generatore
usa ancora `AbEvoca` del motore; con più evocati scrive nel `mturn` un testo unico e, per ciascuno che non è già lì, gli stessi passi di `AbEvoca`
(`move`, `ostile`, `mdist = 20`, `AddToInitiative`): il motore condiviso con Rocca Corvina non cambia. `Riferimenti` legge anche le proprietà
`List<string>` che finiscono in `Ids`. Il pannello Proprietà mostra una casella per ogni mostro in riserva (`Evocati`, WPF e Avalonia).

Dalla 0.29:
- **Copie multiple**: `Operazioni.Duplica(sel, copie)` (menu «Duplica più volte») e `Operazioni.AggiungiEvocati(evocatore, modello, copie)`
  (pannello Proprietà, sotto i mostri evocati) creano fino a `MassimoCopie` copie in un solo `Modifica`, quindi con un solo annulla.
- **Chiavi irraggiungibili** (`Core/Validazione/Serrature.cs`): esplorazione a punto fisso di stanze, cose e reazioni, ottimista su enigmi, prove
  e scontri. Classica: tutte le serrature insieme, comprese le uscite bloccate aperte da una reazione; quinta edizione: una serratura alla volta.
- **Posti in iniziativa**: `INIT_MAX` (32) in `dnd_combat.h`, controllato da `StartCombat` e `AddToInitiative` (prima gli elenchi avevano 12 posti
  e nessun controllo); `Validatore.MassimoCombattenti` è `INIT_MAX` meno l'eroe.
- Avalonia 11.3.

Note comuni: la stanza selezionata (o sotto il mouse, in WPF) sulla mappa si disegna davanti alle altre; il pannello Proprietà torna in cima
quando cambia la selezione; in WPF `App.RotellaProporzionale` (gestore di classe, chiamato prima di quello di WPF) scorre di uno scatto ogni 120 di ampiezza
quando un evento ne porta più d'uno (WPF ne conterebbe uno solo).
`Pozione.parse_name` risponde a `##TheSame`: due pozioni con gli stessi dadi sono indistinguibili, così «bevi la pozione» non chiede «quale?».

Quattro temi, scelti in **Visualizza → Tema** e salvati nelle impostazioni (`Tema`); si applicano all'avvio (le risorse sono statiche).
Il collaudo può forzarli con `--tema classico|standard|studio|neumorfico` (con `--solo-schermate` l'autotest WPF salta i ridimensionamenti).

- **WPF** (`src/Forgia.App/Temi/`): `Classico.xaml`, `Standard.xaml`, `Studio.xaml`, `Neumorfico.xaml` definiscono **le stesse chiavi**:
  i pennelli storici (`TexCuoio` = sfondo della finestra, `TexPergamena` = piano dei pannelli, `Inchiostro`, `Rosso`, `Oro`…),
  gli stili (`CornicePannello`, `IntestazionePannello`, `PulsanteBarra`, `PulsanteRosso`, `BarraStrumenti`, `BarraStato`…) e le
  risorse semantiche usate dal codice (`MappaSfondo`, `StanzaFondo`, `StanzaOmbra`, `UscitaLinea`, `EtichettaPortaFondo`, `TitoloSezione`, `NotaTesto`…).
  `Temi.Applica` carica il dizionario in `App.OnStartup`. Ombre e bagliori sono disegnati a strati, senza effetti shader.
  Attenzione: niente `<StaticResource x:Key=… ResourceKey=…/>` come alias nei dizionari: un bug di WPF fa sparire la chiave precedente.
- **Classico** (dalla 0.22; il vecchio Classico d'ottone è `Standard`): le immagini stanno in `src/Forgia.App/Risorse/classico` (2 pixel per unità)
  e le genera `scripts/tema-classico` (C#, solo Windows: `dotnet run --project scripts/tema-classico -c Release -- src/Forgia.App/Risorse/classico`):
  forme vettoriali → distanza dal bordo → rilievo → illuminazione da metallo; cuoio e pergamena sono rumore periodico. Le monta
  `CorniceImmagine` (una classe per editor, stessa logica): nove parti, angoli fissi, lati ripetuti, `Allunga` per le targhe che si stirano in verticale.
  Chi cambia una misura nel generatore deve aggiornare `Fetta` nei due temi (cornice e angoli 50, stanza 32, targhe 18×11).
  I medaglioni dei gruppi sono risorse facoltative: `Medaglione<titolo>` in WPF, `medaglione_<titolo>.png` in Avalonia; senza, resta il solo testo.
  Sulla mappa la cornice di bronzo di una stanza è disegnata **dietro** il blocco (`StanzaOmbra` in WPF, `DisegnaBlocco` in Avalonia) e sporge di 8 unità.
- **Avalonia** (`src/Forgia.Mac/Temi/*.axaml` + `Tema.cs`): gli axaml ridefiniscono i pennelli del tema Fluent e i pulsanti;
  `Tema.Applica` imposta colori e font usati dal codice; `Tema.Cornice/Intestazione/Barra` costruiscono le cornici per ogni tema
  (con `BoxShadow` per Studio e Neumorfico). `Tema.Pergamena` vale per Classico e Standard, che condividono proporzioni e caratteri. La mappa disegna sfondo e blocchi secondo `Tema.Attuale`.

Icona: `grafica/icona.svg` (grande) e `icona_piccola.svg` (16–32 px) → `Risorse/forgia.ico`, `forgia.png`, `grafica/forgia.icns`.
Schermata d'avvio: `grafica/splash.html` → `Risorse/splash.png` (WPF: `SplashScreen`; Mac: `SchermataAvvio`).
