# Forgia Lingua

Libreria italiana per **Inform 6.12** (Glulx e Z-code), a cura di Cosimo Davide Viggiano. Licenza **MIT** (`LICENZA.txt`):
si può usare, modificare e ridistribuire anche in giochi venduti.

È scritta da zero. Prende il posto di INFIT 2.5, che è ferma alla libreria 6/11 del 2004 e ha una licenza che non permette
copie modificate né usi a pagamento.

## Uso

```
inform6 -G -Cu '$DICT_WORD_SIZE=12' +language_name=forgialingua +include_path=./,inform612/,forgialingua/ gioco.inf gioco.ulx
```

```inform6
Include "parser";
Include "verblib";
! ... il gioco ...
Include "forgialinguag";      ! al posto di "grammar"
```

- `forgialingua.h` — definizione della lingua: articoli, preposizioni, numeri, pronomi, messaggi.
- `forgialinguag.h` — grammatica: verbi, sinonimi, numeri scritti in lettere.
- La libreria 6.12.8 è in `../inform612` (Artistic License 2.0, vedi `COPYING`).

## Cosa fa

- **Articoli** su tre forme: *l'arco, l'hotel, un'ascia* / *lo scudo, lo zaino, lo gnomo, lo iodio, lo xilofono* /
  *il pugnale, la spada*. Plurali: *gli elmi, degli elmi, i dardi, dei dardi, le monete, delle monete*.
- **Preposizioni articolate** in stampa: `(del) (al) (dal) (nel) (sul) (col)` e le maiuscole `(CDel) (CAl) …`.
  Per esempio *dell'ascia, allo gnomo, sugli elmi, nei dardi*; con i nomi propri *di Tobia*; per il giocatore *di te, su di te*.
- **Pronomi attaccati al verbo**: *prendila, dallo a Tobia, dagliele, mostraglielo*. Il pronome si stacca solo se la radice è
  davvero un verbo del dizionario.
- **Più comandi in una frase**: *prendi la lanterna e accendila, spegnila, poi posala*.
  "e" e la virgola separano i comandi solo davanti a un verbo che non è anche il nome di un oggetto.
- **Numeri** in lettere, sia letti sia stampati: *ventitré, trentotto, centottanta, milletré, duemilacinquecento,
  millenovecentonovantanove*.
- **Messaggi** tutti in italiano, in seconda persona e concordati per genere e numero: *Presa. Posati. Non puoi indossarli.*
  Con un ordine a un personaggio: *Tobia ha di meglio da fare*.
- **Domande del parser** con la preposizione giusta: *In cosa vuoi mettere l'arco?*
- **Elenchi**: *Sul tavolo c'è una mela. Qui puoi vedere un baule (chiuso) e uno zaino (in cui c'è un'ascia).*
- "no" è la direzione nord-ovest e "sì" la risposta affermativa.

## Prove

`tests/lingua/prova_lingua.inf` è un piccolo gioco con oggetti scelti apposta. `tests/Forgia.Verifiche` lo compila e lo gioca a
ogni build: la compilazione non deve dare né errori né avvisi.
