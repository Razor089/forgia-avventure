# Forgia

Editor visuale di avventure testuali con le regole di **Dungeons & Dragons 2024**, per chi non sa programmare.

Disegni la mappa a blocchi (una stanza per blocco, le uscite sono le linee tra i blocchi), ci trascini dentro mostri, oggetti, porte e trappole, scrivi le descrizioni, e Forgia genera il codice **Inform 6** e lo compila in un gioco Glulx (`.ulx`) giocabile con Gargoyle o Lectrote. Il motore di gioco è quello di [Le Segrete di Rocca Corvina](https://github.com/Razor089/rocca-corvina): creazione del personaggio con dieci classi, combattimento con iniziativa e azioni bonus, padronanze delle armi, incantesimi, prove di abilità, furtività, trappole, mostri con cui si può trattare.

## Scaricare e usare

Scarica dall'ultima [release](https://github.com/Razor089/forgia-avventure/releases) il file per il tuo sistema: `Forgia-…-windows-setup.exe` (oppure `Forgia-…-windows.zip`, senza installazione), `Forgia-…-mac-arm64.zip` per i Mac con chip Apple o `Forgia-…-mac-x64.zip` per i Mac Intel (trascina `Forgia.app` in Applicazioni; vedi `LEGGIMI.txt` per sbloccarla al primo avvio). Non serve installare .NET né Inform: compilatore e motore sono inclusi. Quando esce una nuova versione Forgia avvisa: su Windows si aggiorna da sola, su Mac apre il download. Il tasto Gioca usa l'interprete [Lectrote](https://github.com/erkyrath/lectrote), incluso; si può scegliere un altro interprete Glulx, per esempio [Gargoyle](https://github.com/garglk/garglk/releases). Per distribuire le avventure, Forgia le esporta anche come pagina HTML (Parchment) o come app per Windows e macOS con l'interprete [Lectrote](https://github.com/erkyrath/lectrote), già incluso.

Il manuale d'uso (`Manuale.pdf`) è nello zip e tra i file di ogni release; si genera da [`docs/manuale/manuale.html`](docs/manuale/manuale.html) con `scripts/manuale.sh`, quindi va aggiornato insieme alle nuove funzioni.

**File → Nuova dall'esempio** apre le avventure da giocare (F5) e smontare: dalla breve *La Cripta del Bosco* a *La Sesta Lama*, una storia di vendetta (o di perdono) in trentasette stanze, con tre finali.

| Cosa | Come |
|---|---|
| Nuova stanza | tasto destro sulla mappa, oppure tasto destro su una stanza → *Nuova stanza collegata → a nord…* |
| Uscita tra due stanze | trascina il ⊕ di una stanza sopra l'altra (la direzione si deduce dalla posizione) |
| Porta, chiave | tasto destro sull'uscita → *Aggiungi una porta*; nelle Proprietà scegli la chiave |
| Mostri, oggetti, trappole | trascinali dalla *Casella degli strumenti* su una stanza |
| Bottino, contenuto dei forzieri | tasto destro sul mostro o sul forziere |
| Titolo, introduzione, vittoria | clic su un punto vuoto della mappa |
| Controlla / Compila / Gioca | F7 / F6 / F5 |

**Mappe da tavolo**: per ogni stanza Forgia disegna la pianta vista dall'alto (griglia da 1,5 m, muri, porte, scale, arredi riconosciuti nella descrizione: tavoli, colonne, altari, sarcofagi, alberi, camini…) e la esporta in PDF, in scala reale per le miniature (1 quadretto = 2,54 cm, su più fogli A4 da accostare) oppure una stanza per foglio. La copia del master aggiunge segnalini numerati di mostri, oggetti e trappole con legenda. Arredi e segnalini si spostano trascinandoli, nel pannello o a schermo intero; gli arredi si duplicano, si ruotano e se ne creano di personalizzati. Prima di salvare il PDF si sfoglia l'anteprima di stampa.

**Oggetti magici e personalizzati**: 87 oggetti magici dell'SRD 5.2.1 con scheda, sintonia e cariche, e la possibilità di inventarne di propri da mettere nelle stanze o dare come ricompensa. Ogni oggetto si stampa come **carta** da 63 × 88 mm (PDF, nove per foglio A4, con dorsi e segni di taglio) per chi gioca al tavolo.

Il bestiario contiene i 331 mostri dell'SRD 5.2.1 con nomi italiani, con una ricerca per nome (italiano o inglese), tipo o grado sfida; il **bestiario personale** permette di creare mostri propri o varianti di quelli esistenti, disponibili in tutte le avventure. Il bestiario si rigenera con `scripts/bestiario_srd.py` dai dati SRD 2024 di [Open5e](https://github.com/open5e/open5e-api).

I mostri hanno quattro comportamenti: **ostile** (attacca), **guardingo** (si può intimidire, persuadere, ingannare o pagare), **dormiente** (si anima se ti trattieni o lo provochi), **pacifico** (ci si parla). Le statistiche di bestiario, armi e armature vengono dall'SRD 5.2.1 e sono modificabili.

## Struttura

```
src/Forgia.Core      modello, catalogo SRD, salvataggio .forgia (JSON), validazione,
                     generatore Inform 6, compilatore (net8.0, nessuna dipendenza)
src/Forgia.App       editor per Windows in WPF (net8.0-windows)
src/Forgia.Mac       editor per macOS in Avalonia 11 (stessa interfaccia, stessa logica)
tests/Forgia.Verifiche  verifiche automatiche: genera, compila e controlla le avventure di prova
tests/Forgia.Mac.Anteprima  apre l'editor Mac senza schermo e salva schermate (CI)
motore/              il motore D&D in Inform 6 (dnd_motore.h + libreria 6.12.8 e Forgia Lingua)
esempi/              avventure di esempio
```

Il generatore (`GeneratoreInform`) traduce il modello in un `.inf` che include `dnd_motore.h` e usa le sue classi (`Stanza`, `Porta`, `Trappola`, `Mostro`, `Arma`, `Forziere`…). Ogni definizione è preceduta da un commento `! [forgia:<id>]`, così gli errori del compilatore vengono ricondotti all'elemento della mappa.

Per l'architettura, i diagrammi UML delle classi e le convenzioni vedi [`docs/sviluppo/ARCHITETTURA.md`](docs/sviluppo/ARCHITETTURA.md).

### Compilare da sorgente

Visual Studio 2022 con .NET 8: apri `Forgia.sln`, imposta `Forgia.App` come progetto di avvio. Per compilare le avventure dall'editor in debug metti `inform6.exe` in `src/Forgia.App/bin/Debug/net8.0-windows/strumenti/` (oppure nel `PATH`). La CI su GitHub Actions compila Inform 6.44 dai sorgenti, esegue le verifiche e pubblica lo zip nelle release.

```
dotnet run --project tests/Forgia.Verifiche -- <inform6> motore <cartella-uscita>
```

## Crediti e licenze

- Motore D&D e editor: Nemo (Davide).
- Compilatore [Inform 6](https://github.com/DavidKinder/Inform6) di Graham Nelson e David Kinder (Artistic License 2.0); Inform Library 6.12.8 (Artistic License 2.0); Forgia Lingua © Cosimo Davide Viggiano (MIT) (vedi `motore/`).
- This work includes material from the System Reference Document 5.2.1 ("SRD 5.2.1") by Wizards of the Coast LLC, available at https://www.dndbeyond.com/srd. The SRD 5.2.1 is licensed under the Creative Commons Attribution 4.0 International License, available at https://creativecommons.org/licenses/by/4.0/legalcode.

Forgia non è affiliato a Wizards of the Coast. *Dungeons & Dragons* è un marchio di Wizards of the Coast LLC.
