using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

public static partial class Esempi
{
    /// <summary>
    /// «L'orologio di Valdombra»: l'avventura classica del tutorial (manuale, capitoli 6 e 15). Usa tutto ciò che offre
    /// l'editor classico: porte a chiave, uscita bloccata, stanza buia, contenitore trasparente chiuso a chiave, cose nascoste e
    /// assenti, ripiani, indumento, cibo e bevanda, scritti, tre personaggi con argomenti, reazioni di ogni tipo (guardare sotto,
    /// legare, usare su, dare, mostrare, entrare con spostamento, comando nuovo, ascoltare, annusare, aspettare, saltare),
    /// condizioni («solo se ha con sé», «solo dopo»), punti e due finali.
    /// </summary>
    public static Avventura OrologioDiValdombra()
    {
        var a = new Avventura
        {
            Tipo = TipoAvventura.Classica,
            Titolo = "L'orologio di Valdombra",
            Sottotitolo = "Un'avventura testuale d'esempio",
            Autore = "Forgia",
            Introduzione = "Sei arrivato a Valdombra a piedi, al tramonto, in cerca di un letto per la notte. Ma la notte non è più finita: " +
                           "tutti gli orologi del paese si sono fermati a mezzanotte, e il sole non è sorto. Dal bosco, a ogni ora che non passa, " +
                           "gli ululati si fanno più vicini.",
            Epilogo = "Valdombra ha ricominciato a contare le ore.",
            MostraUscite = true,
        };
        a.Vittoria.Tipo = TipoVittoria.DaUnaReazione;

        // --- Le stanze ---------------------------------------------------------
        var locanda = Stanza(a, "Locanda del Pendolo", 650, 420,
            "Una sala bassa e calda, l'unico posto acceso di Valdombra. Sul camino un orologio a cucù tace con il becco aperto. " +
            "A ovest la porta dà sulla piazza.");
        var piazza = Stanza(a, "Piazza", 400, 420,
            "Le lancette della torre segnano mezzanotte, come ieri, come domani. Sotto, il pozzo respira un'aria fredda. " +
            "A est la locanda è l'unica finestra accesa del paese; a ovest la bottega dell'orologiaia ha la porta socchiusa. " +
            "A nord si alza la torre; a sud c'è la fucina, a sudest il forno, a nordovest la stalla.");
        var bottega = Stanza(a, "Bottega di Iride", 150, 420,
            "Una bottega stretta, piena di orologi fermi: a pendolo, da tasca, a cucù. Segnano tutti mezzanotte. Contro la parete di fondo " +
            "c'è un orologio a cassa alto come un uomo. La piazza è a est.");
        var stalla = Stanza(a, "Stalla", 150, 200,
            "Una stalla vuota che sa di fieno e di cavallo: le bestie sono scappate quando è sceso il buio. Il fieno è ammucchiato in un angolo. " +
            "A sudest si torna in piazza.");
        var fucina = Stanza(a, "Fucina", 400, 640,
            "La fucina è fredda: il fuoco è spento da quando il fabbro è fuggito con i cavalli. Un mantice sfondato, una rastrelliera di attrezzi: " +
            "tenaglie, lime, martelli e un gancio di ferro. La piazza è a nord.");
        var forno = Stanza(a, "Forno di Bruno", 650, 640,
            "Il forno è tiepido, ma le pale sono appese e le madie quasi vuote. Odora di farina e di qualcosa di bruciato. La piazza è a nordovest.");
        var baseTorre = Stanza(a, "Base della torre", 400, 200,
            "L'interno della torre è un camino di pietra che sale nel buio. Una scala di legno si arrampica lungo le pareti. La piazza è a sud.");
        var ingranaggi = Stanza(a, "Sala degli ingranaggi", 650, 200,
            "Ruote dentate grandi come carri, catene, perni: il cuore dell'orologio, immobile e rosso di ruggine. Al centro un perno vuoto " +
            "aspetta il bilanciere. In alto una botola porta al quadrante. La scala scende alla base.", buia: true);
        var cella = Stanza(a, "Dietro il quadrante", 650, -20,
            "Sei dietro il quadrante, un'enorme ruota di vetro smerigliato. Le dodici figure delle ore si vedono al contrario: in cima la luna, " +
            "poi il gallo, il fornaio, la tessitrice e le altre, giù fino all'allodola. Al centro sporge il perno delle lancette, " +
            "ma la lancetta delle ore non c'è. Una botola scende agli ingranaggi.");
        cella.Punti = 5;
        cella.TestoPrimoIngresso = "Qualcuno, nell'ombra, trattiene il respiro.";
        piazza.TestoPrimoIngresso = "Dal bosco, oltre i tetti, arriva un ululato. Poi un altro, più vicino.";
        piazza.UsciteBloccate = "sud-ovest: Il sentiero per il bosco sprofonda nel buio. Senza il sole, laggiù non ci vai.";
        a.StanzaInizialeId = locanda.Id;

        // --- Le uscite ---------------------------------------------------------
        Collega(a, piazza, Direzione.Est, locanda);
        Collega(a, piazza, Direzione.Ovest, bottega);
        Collega(a, piazza, Direzione.Sud, fucina);
        Collega(a, piazza, Direzione.SudEst, forno);
        Collega(a, piazza, Direzione.NordOvest, stalla);
        var portone = Collega(a, piazza, Direzione.Nord, baseTorre);
        portone.Porta = new Porta { Nome = "portone della torre", Genere = Genere.Maschile, ChiusaAChiave = true,
                                    Descrizione = "Un portone di quercia rinforzato con borchie di ferro. Sopra l'arco è scolpita una clessidra." };
        Collega(a, baseTorre, Direzione.Su, ingranaggi);
        var botola = Collega(a, ingranaggi, Direzione.Su, cella);
        botola.Bloccata = true;
        botola.TestoBloccata = "Una ruota dentata ferma di traverso blocca la botola. Finché l'orologio non si muove, non si muove nemmeno lei.";

        // --- La locanda: Marta, la lanterna ------------------------------------
        var marta = new Persona
        {
            Nome = "Marta", NomeProprio = true, Genere = Genere.Femminile, Sinonimi = "ostessa oste locandiera",
            Descrizione = "Una donna robusta con un grembiule a quadri. Asciuga lo stesso bicchiere da quando sei entrato.",
            DescrizioneIniziale = "Marta, l'ostessa, asciuga lo stesso bicchiere da un'ora.",
            Saluto = "«Un forestiero, a quest'ora? Che poi, quale ora... Da quando l'orologio della torre si è fermato, a Valdombra è sempre " +
                     "mezzanotte. Prendi pure la lanterna, là fuori non si vede a un palmo. E chiedimi quello che vuoi: dell'orologio, di Iride, di Bruno.»",
            RispostaGenerica = "Marta alza le spalle. «Chiedi a Bruno, il fornaio. È lui che sa tutto, e non dice niente.»",
        };
        marta.Argomenti.Add(new Argomento { Parole = "orologio, torre, quadrante, ore, figure", Punti = 2,
            Risposta = "«Iride l'ha costruito con le sue mani. Non ha numeri, sai? Ha dodici figure: la luna è la mezzanotte, l'allodola è l'alba, " +
                       "poi vengono il gallo, il fornaio, la tessitrice... I bambini imparano le ore guardando lassù.»" });
        marta.Argomenti.Add(new Argomento { Parole = "iride, orologiaia",
            Risposta = "«È sparita la notte stessa in cui si è fermato tutto. Suo fratello Bruno dice che è partita. Bruno dice tante cose.»" });
        marta.Argomenti.Add(new Argomento { Parole = "bruno, fornaio, fratello, forno",
            Risposta = "«Il forno è a sudest della piazza. Era un uomo allegro, una volta. Adesso impasta pane che nessuno mangia.»" });
        marta.Argomenti.Add(new Argomento { Parole = "bottega, orologio a cassa, cassa, stalla",
            Risposta = "«Nella bottega di Iride c'è un orologio a cassa alto come un uomo. Lei ci entrava dentro per andare alla stalla: diceva che " +
                       "era la strada più corta. Matta come un cucù, quella ragazza.»" });
        marta.Argomenti.Add(new Argomento { Parole = "buio, notte, bosco, lupi, ululati",
            Risposta = "«Li senti? Più dura il buio, più si avvicinano. Se il sole non torna, prima o poi entreranno in paese.»" });
        var bancone = new Cosa { Tipo = TipoCosa.Ripiano, Nome = "bancone", Ripiano = true, Fissa = true, Sinonimi = "banco bancone",
                                 Descrizione = "Un bancone di castagno, lucido di gomiti.", TestoFissa = "Ci vorrebbero quattro uomini." };
        var lanterna = new Cosa { Tipo = TipoCosa.Luce, Nome = "lanterna", Genere = Genere.Femminile, Luce = true, Accendibile = true,
                                  Sinonimi = "lume", Descrizione = "Una lanterna di latta con il vetro pulito e lo stoppino nuovo." };
        var sidro = new Cosa { Tipo = TipoCosa.Bevanda, Nome = "boccale di sidro", Bevibile = true, Sinonimi = "boccale sidro",
                               Descrizione = "Sidro di mele, torbido e profumato.",
                               TestoMangia = "Il sidro è aspro e ti scalda fino alle orecchie." };
        bancone.Contenuto.Add(lanterna);
        bancone.Contenuto.Add(sidro);
        var panca = new Cosa { Tipo = TipoCosa.Mobile, Nome = "panca", Genere = Genere.Femminile, Fissa = true, Entrabile = true,
                               Descrizione = "Una panca di legno davanti al camino.", DescrizioneIniziale = "Davanti al camino c'è una panca di legno." };
        locanda.Contenuto.Add(marta);
        locanda.Contenuto.Add(bancone);
        locanda.Contenuto.Add(panca);
        locanda.Dettagli.Add(new DettaglioScena { Parole = "orologio a cucù, cucù, uccellino, becco",
            Descrizione = "L'uccellino di legno è rimasto fuori, a becco aperto, come se gli avessero tolto la voce a metà del verso." });
        locanda.Dettagli.Add(new DettaglioScena { Parole = "camino, fuoco, brace", Descrizione = "Un fuoco basso e testardo: l'unico calore del paese." });

        // --- La piazza: il pozzo -----------------------------------------------
        var pozzo = new Cosa { Tipo = TipoCosa.Scenario, Nome = "pozzo", Scenario = true, Sinonimi = "pozzo fondo",
                               Descrizione = "Un pozzo di pietra senza secchio né carrucola. In fondo, molto in basso, qualcosa luccica." };
        piazza.Contenuto.Add(pozzo);
        piazza.Reazioni.Add(new Reazione { Azione = AzioneReazione.AscoltareIntorno, UnaVolta = false,
            Testo = "Nessun ticchettio, da nessuna parte. Solo gli ululati, oltre i tetti." });
        piazza.Reazioni.Add(new Reazione { Azione = AzioneReazione.Aspettare, UnaVolta = false,
            Testo = "Aspetti. Le lancette della torre non si muovono. Le ombre, invece, sì." });
        piazza.Dettagli.Add(new DettaglioScena { Parole = "torre, lancette, orologio della torre",
            Descrizione = "Il quadrante della torre non ha numeri ma figure dipinte. Le lancette sono ferme sulla luna, in cima." });
        piazza.Dettagli.Add(new DettaglioScena { Parole = "finestra, locanda", Descrizione = "Una luce gialla e calda, l'unica del paese." });

        // --- La stalla: la corda, il mantello, il fieno ------------------------
        var corda = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "corda", Genere = Genere.Femminile, Sinonimi = "fune",
                               Descrizione = "Una corda di canapa, lunga e robusta.",
                               DescrizioneIniziale = "Da un chiodo pende una corda arrotolata." };
        var mantello = new Cosa { Tipo = TipoCosa.Indumento, Nome = "mantello da cocchiere", Indossabile = true, Sinonimi = "mantello",
                                  Descrizione = "Un mantello di lana grezza, pesante e un po' bucato." };
        mantello.Reazioni.Add(new Reazione { Azione = AzioneReazione.Indossare, Prosegue = true, Punti = 1,
            Testo = "Il mantello ti pesa sulle spalle, ma il freddo della notte infinita fa un po' meno paura." });
        var fieno = new Cosa { Tipo = TipoCosa.Scenario, Nome = "fieno", Scenario = true, Sinonimi = "mucchio paglia",
                               Descrizione = "Fieno secco, ammucchiato contro la parete. Da una parte è schiacciato, come se qualcuno ci fosse passato attraverso." };
        fieno.Reazioni.Add(new Reazione { Azione = AzioneReazione.Cercare, UnaVolta = false,
            Testo = "Frughi nel fieno: dietro c'è uno sportello di legno, chiuso dall'altra parte. Da lì si va nella bottega di Iride, ma solo dalla bottega." });
        stalla.Contenuto.Add(corda);
        stalla.Contenuto.Add(mantello);
        stalla.Contenuto.Add(fieno);

        // --- La fucina: il gancio, l'oliera ------------------------------------
        var gancio = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "gancio di ferro", Nascosta = true, Sinonimi = "gancio uncino",
                                Descrizione = "Un gancio a tre punte, di quelli che si usano per ripescare i secchi caduti nei pozzi." };
        var oliera = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "oliera", Genere = Genere.Femminile, Sinonimi = "olio oliatore",
                                Descrizione = "Un'oliera di latta con il beccuccio lungo, ancora mezza piena.",
                                DescrizioneIniziale = "Su una mensola c'è un'oliera di latta." };
        var incudine = new Cosa { Tipo = TipoCosa.Mobile, Nome = "incudine", Genere = Genere.Femminile, Fissa = true,
                                  Descrizione = "Un'incudine nera, consumata al centro da anni di martellate.", TestoFissa = "Pesa quanto un mulo." };
        fucina.Contenuto.Add(gancio);
        fucina.Contenuto.Add(oliera);
        fucina.Contenuto.Add(incudine);
        fucina.Dettagli.Add(new DettaglioScena { Parole = "mantice", Descrizione = "Il cuoio è squarciato: non soffierà più." });
        fucina.Dettagli.Add(new DettaglioScena { Parole = "rastrelliera, attrezzi, tenaglie, lime, martelli",
            Descrizione = "Attrezzi da fabbro, ordinati per grandezza. In fondo alla fila, un gancio di ferro a tre punte." });

        // la corda e il gancio, legati in un verso o nell'altro
        var legaCorda = new Reazione { Azione = AzioneReazione.LegareA, ConId = gancio.Id, FaSparireId = gancio.Id,
            Testo = "Leghi il gancio in fondo alla corda con un nodo stretto. Ora hai un rampino." };
        corda.Reazioni.Add(legaCorda);
        var legaGancio = new Reazione { Azione = AzioneReazione.LegareA, ConId = corda.Id, FaSparireId = gancio.Id,
            Testo = "Leghi il gancio in fondo alla corda con un nodo stretto. Ora hai un rampino." };
        gancio.Reazioni.Add(legaGancio);

        // il pozzo restituisce il bilanciere e il medaglione
        var bilanciere = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "bilanciere", Assente = true, Punti = 5, Sinonimi = "pendolo",
                                    Descrizione = "Il bilanciere dell'orologio della torre: una barra d'ottone lunga un braccio, con un disco pesante in fondo." };
        var medaglione = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "medaglione", Assente = true, Punti = 2, Sinonimi = "ciondolo",
                                    Descrizione = "Un medaglione d'argento annerito. Sul coperchio è incisa un'allodola, e sotto c'è scritto: " +
                                                  "«L'alba scioglie ogni promessa della notte.»" };
        piazza.Contenuto.Add(medaglione);
        piazza.Contenuto.Add(bilanciere);
        const string ripesca = "Cali il rampino nel pozzo e lo muovi piano, finché non fa presa. Tiri su: appeso alle punte c'è il bilanciere " +
                               "dell'orologio della torre! Qualcuno l'ha gettato laggiù. Mentre lo sganci, dal gancio cade sul selciato anche un medaglione.";
        pozzo.Reazioni.Add(new Reazione { Azione = AzioneReazione.UsareSu, ConId = corda.Id, DopoId = legaCorda.Id,
                                          DaAlGiocatoreId = bilanciere.Id, FaApparireId = medaglione.Id, Testo = ripesca });
        pozzo.Reazioni.Add(new Reazione { Azione = AzioneReazione.UsareSu, ConId = corda.Id, DopoId = legaGancio.Id,
                                          DaAlGiocatoreId = bilanciere.Id, FaApparireId = medaglione.Id, Testo = ripesca,
                                          TestoSeManca = "Cali la corda nel pozzo, ma risale vuota: in fondo serve qualcosa che faccia presa." });
        pozzo.Reazioni.Add(new Reazione { Azione = AzioneReazione.Entrare, UnaVolta = false, Testo = "È troppo stretto, e troppo profondo." });

        // --- La bottega: il banco, la teca, l'orologio a cassa -----------------
        var banco = new Cosa { Tipo = TipoCosa.Ripiano, Nome = "banco da lavoro", Ripiano = true, Fissa = true, Sinonimi = "banco tavolo",
                               Descrizione = "Il banco è coperto di attrezzi minuscoli: pinzette, lenti, molle sottili come capelli. C'è anche una tazza.",
                               DescrizioneIniziale = "Al centro della bottega c'è un banco da lavoro.", TestoFissa = "È imbullonato al pavimento." };
        var lettera = new Cosa { Tipo = TipoCosa.Scritto, Nome = "lettera", Genere = Genere.Femminile, Assente = true, Punti = 2, Sinonimi = "busta",
                                 Descrizione = "Una busta sigillata con la ceralacca. Sopra, una calligrafia minuta: «A Bruno. Da aprire se non torno.»" };
        bottega.Contenuto.Add(lettera);
        banco.Reazioni.Add(new Reazione { Azione = AzioneReazione.GuardareSotto, FaApparireId = lettera.Id, Punti = 3,
            Testo = "Sotto il banco, fissata al legno con una puntina, c'è una lettera. La stacchi e la posi a terra." });
        var orologioTasca = new Cosa { Tipo = TipoCosa.Contenitore, Nome = "orologio da tasca", Contenitore = true, Apribile = true,
                                       Sinonimi = "orologio tasca cipolla",
                                       Descrizione = "Un orologio da tasca d'argento. Non ticchetta, e il coperchio è chiuso." };
        var chiavetta = new Cosa { Tipo = TipoCosa.Chiave, Nome = "chiavetta", Genere = Genere.Femminile, Sinonimi = "chiave piccola",
                                   Descrizione = "Una chiavetta d'ottone, lunga come un dito." };
        orologioTasca.Contenuto.Add(chiavetta);
        banco.Contenuto.Add(orologioTasca);
        var teca = new Cosa { Tipo = TipoCosa.Contenitore, Nome = "teca di vetro", Genere = Genere.Femminile, Fissa = true, Contenitore = true,
                              Apribile = true, ChiusaAChiave = true, ChiaveId = chiavetta.Id, Trasparente = true, Sinonimi = "teca vetrina",
                              Descrizione = "Una teca di vetro con una serratura minuscola, della misura di una chiavetta.",
                              DescrizioneIniziale = "Su una mensola c'è una teca di vetro.", TestoFissa = "È avvitata alla mensola." };
        var diario = new Cosa { Tipo = TipoCosa.Scritto, Nome = "diario", Punti = 3, Sinonimi = "quaderno libro",
                                Descrizione = "Le ultime pagine del diario di Iride: «Ho firmato. Bruno vivrà. Il Signore delle Ore verrà a prendermi al primo " +
                                              "rintocco della mezzanotte. Ma ho letto bene il patto: vale finché dura la notte. Se l'alba arrivasse prima del " +
                                              "rintocco, sarei libera. Ho fermato l'orologio e ho gettato via il bilanciere. Gli ingranaggi gemono di ruggine: " +
                                              "chi volesse rimetterli in moto dovrebbe prima oliarli.»" };
        diario.Reazioni.Add(new Reazione { Azione = AzioneReazione.Esaminare, Prosegue = true,
            Testo = "Rileggi due volte la stessa riga: se l'alba arrivasse prima del rintocco..." });
        teca.Contenuto.Add(diario);
        var cassa = new Cosa { Tipo = TipoCosa.Mobile, Nome = "orologio a cassa", Fissa = true, Sinonimi = "cassa sportello pendolo",
                               Descrizione = "Un orologio a cassa di noce, alto come un uomo. Lo sportello di vetro è socchiuso e il pendolo è fermo. " +
                                             "Il fondo della cassa è sporco di fieno.",
                               TestoFissa = "Pesa troppo. Però lo sportello è aperto, e dentro c'è spazio per una persona." };
        cassa.Reazioni.Add(new Reazione { Azione = AzioneReazione.Entrare, UnaVolta = false, PortaInId = stalla.Id, Punti = 2,
            Testo = "Ti infili nella cassa, dietro il pendolo fermo, e spingi il fondo: cede. Un cunicolo che odora di fieno ti porta, " +
                    "carponi, fino alla stalla." });
        bottega.Contenuto.Add(banco);
        bottega.Contenuto.Add(teca);
        bottega.Contenuto.Add(cassa);
        bottega.Dettagli.Add(new DettaglioScena { Parole = "tazza, tè",
            Descrizione = "Il tè è freddo, ma qualcuno l'ha zuccherato e non l'ha mai bevuto." });
        bottega.Dettagli.Add(new DettaglioScena { Parole = "orologi, pendoli, cucù",
            Descrizione = "Decine di orologi, tutti fermi sulla mezzanotte. Il silenzio è più forte di qualunque ticchettio." });

        // --- Il forno: Bruno ---------------------------------------------------
        var chiaveTorre = new Cosa { Tipo = TipoCosa.Chiave, Nome = "chiave della torre", Genere = Genere.Femminile, Assente = true,
                                     Sinonimi = "chiave ferro", Descrizione = "Una chiave di ferro lunga una spanna, con l'impugnatura a forma di clessidra." };
        portone.Porta.ChiaveId = chiaveTorre.Id;
        forno.Contenuto.Add(chiaveTorre);
        var bruno = new Persona
        {
            Nome = "Bruno", NomeProprio = true, Sinonimi = "fornaio fratello omone",
            Descrizione = "Un omone con le braccia bianche di farina fino ai gomiti. Impasta anche quando non c'è pane da fare.",
            DescrizioneIniziale = "Bruno, il fornaio, impasta un pane che nessuno mangerà.",
            Saluto = "Bruno non smette di impastare. «Se cerchi la chiave della torre, ragazzo, non ce l'ho. E se ce l'avessi non te la darei. " +
                     "Le torri crollano. Stanne lontano.»",
            RispostaGenerica = "«Mh.» Bruno affonda le mani nella pasta.",
        };
        var patto = new Argomento { Parole = "patto, signore delle ore, debito, diario", Punti = 2,
            Risposta = "Bruno impallidisce. «Chi te l'ha detto?» Poi abbassa la voce. «Ero malato, stavo morendo. Lei ha fatto una cosa per me. " +
                       "Una cosa brutta. Se vuoi aiutarla, portami notizie sue, non chiacchiere.»" };
        bruno.Argomenti.Add(patto);
        bruno.Argomenti.Add(new Argomento { Parole = "iride, sorella",
            Risposta = "«Mia sorella è partita. Così ha detto. Così dico io.» Le mani gli tremano nella pasta." });
        bruno.Argomenti.Add(new Argomento { Parole = "torre, chiave, orologio",
            Risposta = "«Te l'ho detto: le torri crollano. E certi orologi è meglio che restino fermi.»" });
        bruno.Reazioni.Add(new Reazione { Azione = AzioneReazione.Dare, ConId = lettera.Id, DaAlGiocatoreId = chiaveTorre.Id, Punti = 5,
            Testo = "Bruno riconosce la calligrafia. Rompe il sigillo, legge, e per la prima volta smette di impastare. «Ha fermato il tempo per non " +
                    "farsi portare via. Per colpa mia.» Si pulisce le mani e ti mette in mano una chiave di ferro. «La chiave della torre. " +
                    "Se riesci a salvarla, salvala. Se non puoi... fai ripartire l'orologio. Il paese non può restare al buio per sempre.»" });
        bruno.Reazioni.Add(new Reazione { Azione = AzioneReazione.Mostrare, ConId = diario.Id, UnaVolta = false,
            Testo = "Bruno distoglie lo sguardo dal diario. «Lo so che cosa c'è scritto. Se hai qualcosa di suo per me, dammelo.»" });
        var pagnotta = new Cosa { Tipo = TipoCosa.Cibo, Nome = "pagnotta", Genere = Genere.Femminile, Commestibile = true, Sinonimi = "pane",
                                  Descrizione = "Una pagnotta rotonda, con la crosta che scrocchia.",
                                  DescrizioneIniziale = "Su una madia è rimasta una pagnotta.",
                                  TestoMangia = "È ancora calda. Per un momento ti dimentichi del buio." };
        forno.Contenuto.Add(bruno);
        forno.Contenuto.Add(pagnotta);
        forno.Reazioni.Add(new Reazione { Azione = AzioneReazione.AnnusareIntorno, UnaVolta = false,
            Testo = "Farina, lievito e bruciato: in un angolo c'è una teglia di dolci dimenticata, decorati con fiorellini minuscoli." });
        forno.Dettagli.Add(new DettaglioScena { Parole = "dolci, teglia, fiorellini",
            Descrizione = "Fiorellini di zucchero, uno per uno, fatti da mani enormi. I preferiti di Iride, scommetti." });
        forno.Dettagli.Add(new DettaglioScena { Parole = "pale, madie, madia", Descrizione = "Le pale sono appese al muro; le madie sono quasi vuote." });

        // --- La torre: gli ingranaggi ------------------------------------------
        var meccanismo = new Cosa { Tipo = TipoCosa.Scenario, Nome = "ingranaggi", Plurale = true, Scenario = true,
                                    Sinonimi = "ruote ruota dentate catene meccanismo ruggine",
                                    Descrizione = "Ruote di ferro rosse di ruggine. Anche con il bilanciere al suo posto, così non girerebbero: andrebbero oliate." };
        var olia = new Reazione { Azione = AzioneReazione.Personalizzata, Verbo = "olia, oliare, lubrifica, ungi", RichiedeId = oliera.Id, Punti = 3,
            Testo = "Versi l'olio goccia a goccia nei perni e lungo le catene. Il ferro beve, la ruggine si scioglie: spingendo una ruota con la mano, " +
                    "ora gira senza un lamento.",
            TestoSeManca = "Servirebbe dell'olio." };
        meccanismo.Reazioni.Add(olia);
        var perno = new Cosa { Tipo = TipoCosa.Scenario, Nome = "perno", Scenario = true, Sinonimi = "perno vuoto centro",
                               Descrizione = "Un perno d'acciaio, al centro degli ingranaggi, fatto per reggere un bilanciere." };
        var rimetti = new Reazione { Azione = AzioneReazione.UsareSu, ConId = bilanciere.Id, DopoId = olia.Id, FaSparireId = bilanciere.Id,
            ApreUscitaId = botola.Id, Punti = 5,
            Testo = "Agganci il bilanciere al perno e gli dai una spinta. Tic. Tac. Le ruote si mettono in moto, le catene scorrono, e la ruota " +
                    "che bloccava la botola si sposta con un cigolio. Ma lassù il quadrante resta fermo: senza lancetta, l'orologio non sa che ora è.",
            TestoSeManca = "Agganci il bilanciere al perno, ma gli ingranaggi sono così arrugginiti che non oscilla nemmeno. Lo stacchi: prima " +
                           "bisognerebbe oliarli." };
        perno.Reazioni.Add(rimetti);
        ingranaggi.Contenuto.Add(meccanismo);
        ingranaggi.Contenuto.Add(perno);
        ingranaggi.Reazioni.Add(new Reazione { Azione = AzioneReazione.Saltare, Fine = FineReazione.Morte, UnaVolta = false,
            Testo = "Salti tra le ruote dentate. Il piede scivola sulla ruggine, e il buio sotto la scala è molto più profondo di quanto sembrava." });
        baseTorre.Dettagli.Add(new DettaglioScena { Parole = "scala, pareti, pietra", Descrizione = "La scala sale a spirale, gradino dopo gradino, nel buio." });

        // --- Dietro il quadrante: Iride, la lancetta, le figure -----------------
        var lancetta = new Cosa { Tipo = TipoCosa.Oggetto, Nome = "lancetta delle ore", Genere = Genere.Femminile, Assente = true, Punti = 3,
                                  Sinonimi = "lancetta", Descrizione = "La lancetta delle ore, lunga come un braccio, d'ottone traforato." };
        var iride = new Persona
        {
            Nome = "Iride", NomeProprio = true, Genere = Genere.Femminile, Sinonimi = "orologiaia ragazza donna",
            Descrizione = "Una giovane donna con gli occhiali sulla fronte e le dita macchiate d'olio. Stringe al petto qualcosa di lungo e sottile.",
            DescrizioneIniziale = "Rannicchiata tra le ruote, Iride stringe qualcosa al petto.",
            Saluto = "«Non farlo ripartire.» La voce è un filo. «Se l'orologio batte la mezzanotte, lui viene a prendermi.»",
            RispostaGenerica = "Iride scuote la testa. «Non c'è tempo. Cioè: c'è solo tempo. È questo il guaio.»",
        };
        iride.Argomenti.Add(new Argomento { Parole = "patto, signore delle ore, lui, debito", Punti = 1,
            Risposta = "«Il Signore delle Ore. Ho barattato il mio ultimo rintocco con la vita di Bruno. Al primo colpo della mezzanotte sono sua.»" });
        iride.Argomenti.Add(new Argomento { Parole = "alba, allodola, sole",
            Risposta = "«Il patto vale finché dura la notte, lo so. Ma l'orologio può ripartire solo da dove l'ho fermato: dalla mezzanotte. " +
                       "A meno che qualcuno non sposti la lancetta.» Stringe più forte quello che ha in mano." });
        iride.Argomenti.Add(new Argomento { Parole = "lancetta, lancette",
            Risposta = "«L'ho tolta io. Senza lancetta l'orologio non sa che ora è.» Non te la dà." });
        iride.Argomenti.Add(new Argomento { Parole = "bruno, fratello",
            Risposta = "«Gli hai dato la lettera? Allora sa.» Si asciuga gli occhi con il dorso della mano." });
        const string dono = "Iride guarda il medaglione e scoppia a piangere. «L'avevo gettato nel pozzo per non pensarci più. Era di nostra madre: " +
                            "guarda l'allodola. L'alba scioglie ogni promessa della notte, diceva sempre.» Ti porge la lancetta delle ore. " +
                            "«Fai tu. Io non ho più il coraggio.»";
        var mostra = new Reazione { Azione = AzioneReazione.Mostrare, ConId = medaglione.Id, DaAlGiocatoreId = lancetta.Id, Testo = dono };
        iride.Reazioni.Add(mostra);
        iride.Reazioni.Add(new Reazione { Azione = AzioneReazione.Dare, ConId = medaglione.Id, DaAlGiocatoreId = lancetta.Id, Testo = dono });
        cella.Contenuto.Add(iride);
        cella.Contenuto.Add(lancetta);

        var quadrante = new Cosa { Tipo = TipoCosa.Scenario, Nome = "quadrante", Scenario = true, Sinonimi = "vetro ruota figure perno delle lancette",
                                   Descrizione = "Le dodici figure delle ore, dipinte sul vetro: la luna in cima, l'allodola in fondo, e in mezzo il gallo, " +
                                                 "il fornaio, la tessitrice e gli altri mestieri del paese. La lancetta si fissa puntandola su una figura." };
        quadrante.Reazioni.Add(new Reazione { Azione = AzioneReazione.UsareSu, ConId = lancetta.Id, UnaVolta = false,
            Testo = "Su quale figura vuoi puntarla? (Per esempio: METTI LA LANCETTA SULLA LUNA.)" });
        var luna = new Cosa { Tipo = TipoCosa.Scenario, Nome = "luna", Genere = Genere.Femminile, Scenario = true, Sinonimi = "mezzanotte figura",
                              Descrizione = "La luna, in cima al quadrante: la mezzanotte." };
        var allodola = new Cosa { Tipo = TipoCosa.Scenario, Nome = "allodola", Genere = Genere.Femminile, Scenario = true, Sinonimi = "alba uccello",
                                  Descrizione = "Un'allodola con le ali aperte, in fondo al quadrante: l'alba." };
        const string primaIlBilanciere = "Fissi la lancetta, ma il quadrante resta immobile: sotto, l'orologio non ha ancora il suo bilanciere. La riprendi.";
        allodola.Reazioni.Add(new Reazione { Azione = AzioneReazione.UsareSu, ConId = lancetta.Id, DopoId = rimetti.Id, FaSparireId = lancetta.Id,
            Punti = 10, Fine = FineReazione.Vittoria, TestoSeManca = primaIlBilanciere,
            Testo = "Punti la lancetta sull'allodola e la fissi al perno. Sotto i tuoi piedi il bilanciere oscilla: tic, tac. La mezzanotte non suona: " +
                    "per l'orologio è già passata. Dalla finestra del quadrante sale una luce grigia, poi rosa, da dietro il bosco. Gli ululati tacciono. " +
                    "Iride si alza, incredula, e ride: il debito è scaduto all'alba." });
        luna.Reazioni.Add(new Reazione { Azione = AzioneReazione.UsareSu, ConId = lancetta.Id, DopoId = rimetti.Id, FaSparireId = lancetta.Id,
            Fine = FineReazione.Vittoria, TestoSeManca = primaIlBilanciere,
            Testo = "Punti la lancetta sulla luna e la fissi al perno. Gli ingranaggi riprendono a girare e la torre batte la mezzanotte: un colpo, due... " +
                    "Al primo rintocco Iride sospira. Al dodicesimo non c'è più. Domattina Valdombra rivedrà il sole, ma la bottega dell'orologiaia " +
                    "resterà chiusa per sempre." });
        cella.Contenuto.Add(quadrante);
        cella.Contenuto.Add(luna);
        cella.Contenuto.Add(allodola);
        cella.Dettagli.Add(new DettaglioScena { Parole = "gallo, fornaio, tessitrice, mestieri",
            Descrizione = "Figure dipinte a colori vivaci, una per ogni ora del giorno." });
        return a;
    }
}
