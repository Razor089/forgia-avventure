# Pagina itch.io di Forgia: cosa mettere in ogni campo

Su itch.io: **Dashboard → Create new project**. I campi sono nell'ordine in cui li trovi nel modulo.

## Intestazione

| Campo | Valore |
|---|---|
| **Title** | Forgia |
| **Project URL** | `forgia` (la pagina sarà `https://<tuo-nome>.itch.io/forgia`) |
| **Short description or tagline** | Crea avventure testuali: in solitaria con le regole della quinta edizione (2024) o classiche. Senza programmare. |
| **Classification** | Tools |
| **Kind of project** | Downloadable |
| **Release status** | In development (passa a *Released* con la 1.0) |

## Prezzo

| Campo | Valore |
|---|---|
| **Pricing** | **$0 or donate** |
| **Suggested donation** | lascia vuoto (niente prezzo "consigliato": la donazione deve restare davvero libera) |

In **Dashboard → Settings → Payment** colleghi PayPal o Stripe e scegli la modalità di incasso; nella stessa sezione regoli la percentuale che lasci a itch.io (puoi metterla a 0%).

## Upload

Si caricano con lo script `carica-su-itch.ps1` (vedi sotto) oppure a mano con *Upload files*. Dopo il primo caricamento controlla le spunte di piattaforma:

| File | Canale butler | Spunta nel modulo | Nome mostrato (Display name) |
|---|---|---|---|
| `Forgia-vX.Y.Z-windows.zip` | `windows` | Windows | Forgia per Windows (64 bit) |
| `Forgia-vX.Y.Z-mac-arm64.zip` | `mac-arm64` | macOS | Forgia per macOS – Apple Silicon (M1 e successivi) |
| `Forgia-vX.Y.Z-mac-x64.zip` | `mac-intel` | macOS | Forgia per macOS – Intel |
| `Forgia-vX.Y.Z-manuale.pdf` | `manuale` | nessuna piattaforma | Manuale (PDF) |

## Dettagli

| Campo | Valore |
|---|---|
| **Description** | incolla da `descrizione.html` (aperta nel browser) |
| **Genre** | (per i Tools non serve) |
| **Tags** | `interactive-fiction`, `text-based`, `text-adventure`, `game-maker`, `tool`, `tabletop`, `5e`, `solo-rpg`, `italian`, `inform`, `parser` |
| **App store links** | niente |
| **Custom noun** | lascia vuoto |
| **Community** | Comments (così i giocatori segnalano i problemi sotto la pagina) |
| **Visibility & access** | prima **Draft** per controllare tutto, poi **Public** |

## Metadati (sezione "More information" / "Metadata")

| Campo | Valore |
|---|---|
| **Languages** | Italian |
| **Inputs** | Keyboard, Mouse |
| **Average session** | lascia vuoto |
| **Made with** | **Inform**, se compare nell'elenco (è il motore dei giochi) |

## Divulgazione dell'IA generativa (obbligatoria da compilare con onestà)

itch.io chiede se il progetto contiene contenuti prodotti con IA generativa, anche se ritoccati a mano. Forgia è stata scritta con l'aiuto di Claude (codice, testi del manuale, testi degli esempi, grafica in SVG): la risposta corretta è **Yes**, e nelle categorie spunta **Code** e **Text/Dialogue** (aggiungi **Graphics** se consideri tali le illustrazioni vettoriali generate in codice). Rispondere *No* farebbe finire la pagina tra i progetti "No AI" in modo scorretto e itch.io può toglierla dall'indice se la classificazione è sbagliata.

## Immagini

| Dove | File |
|---|---|
| **Cover image** (630×500) | `copertina-630x500.png` (oppure `@2x` per gli schermi ad alta risoluzione) |
| **Screenshots** | la cartella `schermate/`, in quest'ordine: 1 editor classico, 2 tema Studio, 3 tema Neumorfico, 4 dialoghi, 5 il gioco |
| **Banner** (Edit theme → Banner) | `banner-960x280.png` (oppure `@2x`) |

## Tema della pagina (Edit theme)

| Voce | Valore |
|---|---|
| Background | `#1E110D` |
| Background 2 (riquadro del testo) | `#2A1812` |
| Text | `#EAD7AD` |
| Link | `#E8C56E` |
| Buttons | `#B8862E`, testo dei pulsanti `#1E110D` |
| Font titoli | Cinzel, se è nell'elenco (altrimenti un serif) |
| Font testo | Lato o Inter |

## Prima di pubblicare

- [ ] Ultima release di GitHub scaricata e caricata in tutti e quattro i canali
- [ ] Spunte di piattaforma giuste (il PDF senza piattaforma)
- [ ] Prezzo **$0 or donate**, nessun importo suggerito
- [ ] Divulgazione IA compilata
- [ ] Attribuzione dell'SRD 5.2.1 presente in fondo alla descrizione
- [ ] Pagina vista in anteprima (*View page*) anche da telefono
- [ ] Visibilità su **Public**

## Aggiornare una versione

1. Pubblica la release su GitHub come al solito.
2. Lancia `carica-su-itch.ps1 -Versione X.Y.Z`: butler invia solo le differenze.
3. Scrivi un post nel devlog (modelli in `devlog-0.15.md`, `devlog-0.23.md` e `devlog-0.26.md`).
4. Se sono cambiate le funzioni, aggiorna la descrizione incollandola di nuovo da `descrizione.html`.
