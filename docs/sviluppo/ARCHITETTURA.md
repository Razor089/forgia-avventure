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
            Gen["Generazione<br/>GeneratoreInform"]
            Val["Validazione<br/>Validatore"]
            Comp["Compilazione<br/>CompilatoreInform"]
            Cat["Catalogo<br/>SRD 5.2.1, Esempi, Bestiario"]
            Mappe["Mappe<br/>Pianta, PDF, SVG"]
            Salv["Salvataggio<br/>FileAvventura (.forgia JSON)"]
        end
    end
    subgraph Gioco["Gioco (Inform 6 · Glulx)"]
        direction TB
        Motore["motore/dnd_*.h<br/>regole D&D 2024"]
        Lib["Inform Library 6/11<br/>+ INFIT 2.5 (italiano)"]
    end
    Inform6[["inform6.exe<br/>compilatore"]]
    Ulx[("avventura.ulx")]
    Interp[["Interprete Glulx<br/>(Gargoyle…)"]]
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
    direction LR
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
    }
    class Entita {
        <<abstract>>
        +string Id
        +string Nome
        +Genere Genere
        +bool Plurale, NomeProprio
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
    }
    class Oggetto {
        +TipoOggetto Tipo
        +statistiche d'arma e d'armatura
        +Ordine (meccanismo)
        +Fulcro* (sigillo)
        +Prova* (prova di abilità)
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
    Collegamento ..> Stanza : DaStanzaId / AStanzaId
    Porta ..> Oggetto : ChiaveId
    Gemelli ..> Mostro : numera
```

- Tutte le classi derivano da `Osservabile` (`INotifyPropertyChanged`): le proprietà usano `Set(ref campo, valore)`.
- I riferimenti tra elementi sono **id** testuali (`ChiaveId`, `BersaglioId`, `CustoditoDaId`…), mai puntatori:
  il file `.forgia` è il modello serializzato in JSON da `FileAvventura`, e `VersioneFormato` va aumentata se il formato cambia
  in modo incompatibile.
- Le descrizioni `/// <summary>` delle proprietà diventano i **tooltip** dell'editor: dopo averle cambiate esegui
  `python3 scripts/descrizioni.py`, che rigenera `Modello/Descrizioni.g.cs`.
- `Gemelli` numera i mostri con lo stesso nome nella stessa stanza: lo usano il generatore (proprietà Inform `mnum`)
  e le due interfacce (mappa e albero).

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
        +Carica(Avventura, percorso)
        +Salva(percorso)
    }
    class Operazioni {
        +NuovaStanza(x, y) Stanza
        +Collega(da, verso) Collegamento
        +Aggiungi(contenitore, Entita)
        +Elimina(sel) / Duplica(sel)
        +CreaDaCodice(codice)$ Entita
        +CercaMostri(testo)$
    }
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
        +Controlla(Avventura)$ List~Problema~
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
        +RoccaCorvina()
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
    class FinestraPrincipale {
        <<Avalonia>>
    }
    class PannelloProprieta {
        <<Avalonia>>
    }

    Operazioni --> Documento : modifica
    Documento --> FileAvventura
    GeneratoreInform --> CodiceGenerato
    CompilatoreInform --> Validatore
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
    direction LR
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
        soc_* (dialogo)
    }
    class Trappola {
        <<Class Inform>>
        cd_perc, cd_disinnesco, cd_ts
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
| `dnd_mondo.h` | `Stanza`, `Porta`, `Trappola`, forzieri e consumabili |
| `dnd_avanzati.h` | `Meccanismo`, `Fulcro`, prove sugli oggetti, abilità speciali dei mostri |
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

## 5. Verifiche e CI

```
python3 scripts/descrizioni.py                          # tooltip dal modello
dotnet run --project tests/Forgia.Verifiche -c Release -- <inform6> motore <cartella>
scripts/diagrammi.sh [chrome]                           # SVG dei diagrammi per il manuale
scripts/manuale.sh Manuale.pdf <chrome>                 # manuale PDF
```

La CI (`.github/workflows/build.yml`) su Windows compila Inform 6.44, esegue le verifiche, pubblica l'editor ed
esegue il **collaudo dell'interfaccia** (`Forgia.exe --autotest registro.txt`: carica gli esempi, seleziona ogni elemento,
ridimensiona la finestra da 900 a 3840 px) con schermate nel ramo `anteprime-win`; su macOS compila l'app Avalonia e salva
schermate senza schermo (`tests/Forgia.Mac.Anteprima`) nel ramo `anteprime-ci`. Le release si pubblicano creando un tag
`vX.Y.Z` su GitHub: la CI allega gli zip e il manuale.

### Note di piattaforma

- **WPF disegna in software di serie** (`RenderOptions.ProcessRenderMode = SoftwareOnly`): su alcuni sistemi `d3d9.dll`
  faceva cadere il processo in modo nativo durante il ridimensionamento. La voce *Strumenti → Disegna con la scheda video*
  riattiva Direct3D. Non usare `Effect` (shader) nell'interfaccia: le ombre sono disegnate con bordi semitrasparenti.
- Gli errori non gestiti finiscono in `%AppData%\Forgia\errori.log` (Mac: cartella delle impostazioni).
