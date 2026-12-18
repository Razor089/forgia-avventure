using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

public static partial class Esempi
{
    /// <summary>Una nuova avventura classica: una stanza, vittoria decisa dalle reazioni.</summary>
    public static Avventura NuovaClassica()
    {
        var a = new Avventura
        {
            Tipo = TipoAvventura.Classica,
            Titolo = "La mia avventura",
            Sottotitolo = "Un'avventura testuale",
        };
        var s = new Stanza { Nome = "Ingresso", Descrizione = "Il punto da cui parte la tua avventura.", X = 400, Y = 300 };
        a.Stanze.Add(s);
        a.StanzaInizialeId = s.Id;
        a.Vittoria.Tipo = TipoVittoria.DaUnaReazione;
        return a;
    }

    /// <summary>
    /// «Il faro di Capo Nebbia»: avventura classica d'esempio (originale). Mostra contenitori, chiave e porta,
    /// una stanza buia, un personaggio con argomenti e un dono, un'uscita che si apre, un comando nuovo e i punti.
    /// </summary>
    public static Avventura FaroDiCapoNebbia()
    {
        var a = new Avventura
        {
            Tipo = TipoAvventura.Classica,
            Titolo = "Il faro di Capo Nebbia",
            Sottotitolo = "Un'avventura testuale d'esempio",
            Autore = "Forgia",
            Introduzione = "Il postino di Capo Nebbia si è rotto una gamba, e tocca a te portare l'ultima lettera della giornata " +
                           "al guardiano del faro. Il sole è già tramontato, la nebbia sale dal mare e la lanterna del faro, " +
                           "stranamente, è spenta.",
            Epilogo = "Il fascio di luce spazza la nebbia. Laggiù, oltre gli scogli, una sirena risponde tre volte: " +
                      "il peschereccio ha visto il faro e vira verso il porto. Ettore ti stringe la mano senza dire niente.",
            MostraUscite = true,
        };
        a.Vittoria.Tipo = TipoVittoria.DaUnaReazione;

        var scogliera = Stanza(a, "Scogliera", 400, 560,
            "Un sentiero di ghiaia finisce sull'orlo della scogliera. Sotto, il mare batte contro gli scogli. " +
            "A nord si alza la torre bianca del faro.");
        var ingresso = Stanza(a, "Ingresso del faro", 400, 300,
            "Una stanza rotonda e bassa, con una stufa di ghisa ancora tiepida, una branda e un tavolo pieno di carte nautiche. " +
            "Una scala a chiocciola sale verso l'alto; una botola nel pavimento scende in cantina.");
        var cantina = Stanza(a, "Cantina", 680, 300,
            "Una cantina umida che odora di salsedine e di petrolio. Scaffali di legno coprono le pareti.", buia: true);
        var lanterna = Stanza(a, "Sala della lanterna", 400, 40,
            "In cima al faro, dietro grandi vetri appannati, c'è la lanterna: un enorme bruciatore di ottone circondato " +
            "da lenti di cristallo. Dalla finestra si vede soltanto nebbia.");
        lanterna.Punti = 5;
        scogliera.TestoPrimoIngresso = "In lontananza, nella nebbia, suona la sirena di un peschereccio che cerca la rotta.";
        a.StanzaInizialeId = scogliera.Id;

        var portone = Collega(a, scogliera, Direzione.Nord, ingresso);
        portone.Porta = new Porta { Nome = "portone del faro", Genere = Genere.Maschile, ChiusaAChiave = true,
                                    Descrizione = "Un portone di legno verniciato di bianco, con una grossa serratura d'ottone." };
        Collega(a, ingresso, Direzione.Giu, cantina);
        var scala = Collega(a, ingresso, Direzione.Su, lanterna);
        scala.Bloccata = true;
        scala.TestoBloccata = "Un cancelletto di ferro chiuso con un lucchetto sbarra la scala a chiocciola.";

        // Scogliera: lo zerbino nasconde la chiave, la cassetta la lettera
        var chiave = new Cosa { Tipo = TipoCosa.Chiave, Nome = "chiave d'ottone", Genere = Genere.Femminile, Assente = true,
                                Sinonimi = "chiave ottone", Descrizione = "Una chiave d'ottone pesante, verde di salsedine." };
        portone.Porta.ChiaveId = chiave.Id;
        var zerbino = new Cosa { Tipo = TipoCosa.Mobile, Nome = "zerbino", Fissa = true, Sinonimi = "tappetino",
                                 Descrizione = "Uno zerbino di cocco consumato, davanti al portone. C'è scritto BENVENUTI, ma la B è sparita.",
                                 TestoFissa = "È inchiodato alla soglia." };
        var sotto = new Reazione { Azione = AzioneReazione.GuardareSotto, Testo = "Sollevi un angolo dello zerbino: sotto c'è una chiave d'ottone!", FaApparireId = chiave.Id, Punti = 2 };
        zerbino.Reazioni.Add(sotto);
        var cassetta = new Cosa { Tipo = TipoCosa.Contenitore, Nome = "cassetta delle lettere", Genere = Genere.Femminile, Fissa = true,
                                  Contenitore = true, Apribile = true, Sinonimi = "cassetta posta",
                                  Descrizione = "Una cassetta di latta rossa, piantata su un palo accanto al sentiero.",
                                  DescrizioneIniziale = "Accanto al sentiero, su un palo, c'è una cassetta delle lettere rossa." };
        var lettera = new Cosa { Tipo = TipoCosa.Scritto, Nome = "lettera", Genere = Genere.Femminile, Sinonimi = "busta",
                                 Descrizione = "Una busta azzurra indirizzata a «Ettore Scala, guardiano del faro di Capo Nebbia». È ancora chiusa.", Punti = 5 };
        cassetta.Contenuto.Add(lettera);
        scogliera.Contenuto.Add(zerbino);
        scogliera.Contenuto.Add(cassetta);
        scogliera.Contenuto.Add(chiave);
        scogliera.Reazioni.Add(new Reazione { Azione = AzioneReazione.Saltare, Fine = FineReazione.Morte, UnaVolta = false,
                                              Testo = "Ti lanci dalla scogliera. Per un attimo voli nella nebbia; poi il mare ti accoglie, gelido." });
        scogliera.Reazioni.Add(new Reazione { Azione = AzioneReazione.AscoltareIntorno, UnaVolta = false,
                                              Testo = "Il mare, i gabbiani e, ogni tanto, la sirena lontana del peschereccio." });
        scogliera.Dettagli.Add(new DettaglioScena { Parole = "scogli, scoglio, mare", Descrizione = "Onde nere che si rompono in schiuma bianca, molto più in basso." });

        // Ingresso: Ettore, la lampada
        var fiammiferi = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "fiammiferi", Plurale = true, Assente = true, Sinonimi = "scatola fiammiferi cerini",
                                    Descrizione = "Una scatola di fiammiferi da cucina, quasi piena." };
        var ettore = new Persona
        {
            Nome = "Ettore", NomeProprio = true, Sinonimi = "guardiano vecchio uomo",
            Descrizione = "Un vecchio con la barba bianca e un maglione blu, addormentato sulla branda con la bocca aperta.",
            DescrizioneIniziale = "Ettore, il guardiano, russa sulla branda.",
            Saluto = "«Mmh? Chi è?» Ettore si stropiccia gli occhi. «Una lettera, per me? Dammela, dammela.»",
            RispostaGenerica = "Ettore si gratta la barba. «Di questo non so niente.»",
        };
        ettore.Argomenti.Add(new Argomento { Parole = "faro, lanterna, luce", Risposta = "«La lanterna? Si è spenta all'imbrunire: è finito il petrolio. La tanica di scorta è in cantina, ma con questa gamba le scale non le faccio più.»" });
        ettore.Argomenti.Add(new Argomento { Parole = "petrolio, olio, tanica, cantina", Risposta = "«Giù dalla botola. Portati la lampada, che là sotto non si vede niente.»", Punti = 1 });
        ettore.Argomenti.Add(new Argomento { Parole = "peschereccio, nave, sirena", Risposta = "«È la Stella Maris. Se non vede il faro, va dritta sugli scogli.»" });
        var dono = new Reazione
        {
            Azione = AzioneReazione.Dare, ConId = lettera.Id, Punti = 10, ApreUscitaId = scala.Id, DaAlGiocatoreId = fiammiferi.Id,
            Testo = "Ettore apre la busta, legge e gli si inumidiscono gli occhi. «Mia figlia... diventerò nonno!» Poi si ricorda della lanterna. " +
                    "«Tieni, ecco i fiammiferi. E la chiave del lucchetto è questa.» Si alza zoppicando e apre il cancelletto della scala.",
        };
        ettore.Reazioni.Add(dono);
        ettore.Reazioni.Add(new Reazione { Azione = AzioneReazione.Svegliare, UnaVolta = false, Testo = "Ettore apre un occhio. «Sono sveglio, sono sveglio.»" });
        var lampada = new Cosa { Tipo = TipoCosa.Luce, Nome = "lampada a petrolio", Genere = Genere.Femminile, Sinonimi = "lampada lume",
                                 Luce = true, Accendibile = true, Descrizione = "Una lampada a petrolio con il vetro affumicato.",
                                 DescrizioneIniziale = "Sul tavolo, tra le carte, c'è una lampada a petrolio." };
        ingresso.Contenuto.Add(ettore);
        ingresso.Contenuto.Add(lampada);
        ingresso.Contenuto.Add(fiammiferi);
        ingresso.Dettagli.Add(new DettaglioScena { Parole = "carte, carte nautiche, mappe", Descrizione = "Carte della costa, piene di annotazioni a matita: «secca», «relitto», «attenzione!»." });

        // Cantina: la tanica
        var tanica = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "tanica di petrolio", Genere = Genere.Femminile, Sinonimi = "tanica petrolio olio",
                                Descrizione = "Una tanica di latta, piena e pesante.", Punti = 5,
                                DescrizioneIniziale = "In un angolo, dietro gli scaffali, c'è una tanica di petrolio." };
        cantina.Contenuto.Add(tanica);

        // Sala della lanterna: il bruciatore e la campana
        var bruciatore = new Cosa { Tipo = TipoCosa.Mobile, Nome = "lanterna", Genere = Genere.Femminile, Scenario = true, Contenitore = true,
                                    Sinonimi = "bruciatore serbatoio lenti", Descrizione = "Il bruciatore ha un serbatoio aperto, vuoto. Le lenti attorno sono pulite e pronte." };
        var versa = new Reazione { Azione = AzioneReazione.MettereDentro, ConId = tanica.Id, FaSparireId = tanica.Id, Punti = 10,
                                   Testo = "Versi il petrolio nel serbatoio fino all'orlo e lasci la tanica vuota in un angolo." };
        bruciatore.Reazioni.Add(versa);
        var accendi = new Reazione { Azione = AzioneReazione.Accendere, RichiedeId = fiammiferi.Id, DopoId = versa.Id, Punti = 15, Fine = FineReazione.Vittoria,
                                     TestoSeManca = "Ti serve qualcosa per accenderla, e prima il serbatoio dev'essere pieno.",
                                     Testo = "Accendi un fiammifero e lo avvicini allo stoppino. La fiamma prende, cresce, e le lenti la moltiplicano in un fascio bianchissimo." };
        bruciatore.Reazioni.Add(accendi);
        bruciatore.Reazioni.Add(new Reazione { Azione = AzioneReazione.BruciareCon, RichiedeId = fiammiferi.Id, DopoId = versa.Id, Punti = 0, Fine = FineReazione.Vittoria,
                                               TestoSeManca = "Ti serve qualcosa per accenderla, e prima il serbatoio dev'essere pieno.",
                                               Testo = "La fiamma prende, cresce, e le lenti la moltiplicano in un fascio bianchissimo." });
        var campana = new Cosa { Tipo = TipoCosa.Mobile, Nome = "campana della nebbia", Genere = Genere.Femminile, Fissa = true, Sinonimi = "campana",
                                 Descrizione = "Una campana di bronzo appesa a una trave, con una corda per suonarla.",
                                 DescrizioneIniziale = "Da una trave pende una campana di bronzo." };
        campana.Reazioni.Add(new Reazione { Azione = AzioneReazione.Personalizzata, Verbo = "suona, rintocca", Punti = 3,
                                            Testo = "DONG. DONG. Il suono si perde nella nebbia. Da lontano, debole, la sirena risponde." });
        lanterna.Contenuto.Add(bruciatore);
        lanterna.Contenuto.Add(campana);
        return a;
    }
}
