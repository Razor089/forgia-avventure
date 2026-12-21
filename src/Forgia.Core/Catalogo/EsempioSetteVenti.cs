using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

public static partial class Esempi
{
    /// <summary>
    /// «La campana dei sette venti»: l'avventura classica grande (manuale, capitolo 6, «Dietro le quinte»). Un giallo in un ospizio
    /// di montagna, a mozzo (ospizio, passo, miniera) con indagine, sospettati, falsi indizi, una scala di aiuti, tre finali
    /// e un enigma finale che si risolve solo incrociando tre indizi (la melodia da COMPORRE sul carillon).
    /// </summary>
    public static Avventura CampanaDeiSetteVenti()
    {
        var a = new Avventura
        {
            Tipo = TipoAvventura.Classica,
            Titolo = "La campana dei sette venti",
            Sottotitolo = "Un giallo d'alta quota, nella bufera",
            Autore = "Forgia",
            MostraUscite = true,
            Introduzione =
                "Da trecento anni, quando la bufera chiude il Passo del Vento Bianco, i frati dell'ospizio suonano la campana. Non una campana sola: " +
                "un carillon di sette campane, una per ogni vento, e sopra di loro la campana grande, la Voce. Chi si perde nella tormenta ascolta, " +
                "riconosce la melodia e cammina verso il suono. Così dicono le guide. Così è sempre stato.\n\n" +
                "Sei salito fin quassù con il tuo mestiere in spalla: sei un cartografo, e la Compagnia dei Valichi ti paga per disegnare il passo " +
                "prima che arrivi la strada nuova. Ieri sera ha cominciato a nevicare. Stanotte, il vento ha cominciato a urlare.\n\n" +
                "E stamattina la campana tace.\n\n(Se ti blocchi, nella sala comune scrivi PENSA.)",
            Epilogo =
                "All'alba la bufera si arrende. Dal cortile dell'ospizio la vedi arrivare: una fila di sagome nere che risale il pendio, dodici " +
                "persone e sei muli carichi di sale, con la neve fino alle ginocchia e il viso bruciato dal gelo. La prima è una donna anziana con un " +
                "bastone; quando ti vede, si toglie il cappuccio e ti stringe le mani senza dire niente.\n\n" +
                "Più tardi Ugo e i Salinari scendono nel pozzo con le corde e riportano su Tobia, legato a una barella, che impreca contro il freddo, " +
                "contro le scale, contro i mercanti e contro i medici, e che pretende di suonare lui il vespro. Brina gli cammina accanto, " +
                "con la coda alta come una bandiera.\n\n" +
                "La sera, nella sala comune, Nerina apre l'ultima botte di vino buono. Fra' Anselmo benedice il pane, Lisetta si addormenta sulla tua " +
                "carta del passo, e qualcuno chiede a Tobia di raccontare come è andata. Tobia indica te con il mento.\n\n" +
                "Fuori, sopra la neve nuova, il campanile si staglia contro un cielo pieno di stelle. Domani disegnerai il passo. Questa volta, " +
                "sulla carta, al posto dell'ospizio metterai una piccola campana.",
        };
        a.Vittoria.Tipo = TipoVittoria.DaUnaReazione;

        // ---- Strumenti per scrivere più in fretta -------------------------------------------------------------------
        Cosa Scena(Stanza s, string nome, string sinonimi, string descr, Genere g = Genere.Maschile, bool plurale = false)
        {
            var c = new Cosa { Tipo = TipoCosa.Scenario, Nome = nome, Sinonimi = sinonimi, Descrizione = descr, Genere = g, Plurale = plurale,
                               Scenario = true, Fissa = true };
            s.Contenuto.Add(c);
            return c;
        }
        Cosa Ogg(string nome, string sinonimi, string descr, string iniziale = "", Genere g = Genere.Maschile, int punti = 0,
                 TipoCosa tipo = TipoCosa.Oggetto)
        {
            return new Cosa { Tipo = tipo, Nome = nome, Sinonimi = sinonimi, Descrizione = descr, DescrizioneIniziale = iniziale,
                              Genere = g, Punti = punti };
        }
        void Dett(Stanza s, string parole, string descr) => s.Dettagli.Add(new DettaglioScena { Parole = parole, Descrizione = descr });
        Argomento Arg(Persona p, string parole, string risposta, int punti = 0)
        {
            var x = new Argomento { Parole = parole, Risposta = risposta, Punti = punti };
            p.Argomenti.Add(x);
            return x;
        }
        Reazione Su(Entita e, Reazione r)
        {
            if (e is Cosa c) c.Reazioni.Add(r); else if (e is Persona p) p.Reazioni.Add(r);
            return r;
        }
        Reazione In(Stanza s, Reazione r) { s.Reazioni.Add(r); return r; }

        // =================================================================================================================
        //  LE STANZE
        // =================================================================================================================

        // --- L'ospizio, piano di sopra -----------------------------------------------------------------------------------
        var tuaCella = Stanza(a, "La tua cella", 360, 380,
            "Una cella di frate prestata ai viandanti: un letto stretto sotto tre coperte di lana, un tavolino, un crocifisso di legno e una finestrella " +
            "così incrostata di brina che la luce entra azzurra. Sul tavolino hai lasciato le tue cose da lavoro. La porta si apre a est, sul corridoio.");
        tuaCella.TestoPrimoIngresso =
            "Ti svegli di colpo, senza sapere perché. Poi capisci: è il silenzio. Per tutta la notte, sotto l'ululato del vento, hai sentito la campana " +
            "battere le sue sette note, ostinata come un cuore. Adesso, niente. Solo il vento, che sembra ridere.";
        var corridoio = Stanza(a, "Corridoio delle celle", 600, 380,
            "Un corridoio lungo e gelido, con il soffitto a volta e le pareti bianche di calce. Le porte delle celle si allineano come i grani di un rosario: " +
            "la tua a ovest, quella di Tobia a nord, quella degli ospiti di riguardo a est. Una scala di pietra scende alla sala comune; una scaletta " +
            "di legno sale alla soffitta.");
        var cellaTobia = Stanza(a, "Cella di Tobia", 600, 160,
            "La cella del campanaro sa di sego, di tabacco e di cane. Il letto non è disfatto. Alle pareti, appesi a chiodi, ci sono decine di disegni " +
            "a carboncino: sempre lo stesso campanile, sotto ogni cielo. Su uno sgabello c'è un quaderno con la copertina consumata. La porta è a sud.");
        var cellaBramante = Stanza(a, "Cella degli ospiti di riguardo", 840, 380,
            "La cella migliore dell'ospizio, con un vero letto a baldacchino e un braciere d'ottone ancora tiepido. Profumo di acqua di colonia e di cuoio buono. " +
            "Ai piedi del letto c'è una valigia da viaggio; accanto, un paio di stivali da città messi ad asciugare. Il corridoio è a ovest.");
        var soffitta = Stanza(a, "Soffitta", 360, 160,
            "Sotto le travi del tetto il vento fischia tra le tegole e la neve entra a sbuffi da un abbaino rotto. Ci sono gerle sfondate, slitte senza pattini, " +
            "assi accatastate, un baule con le cinghie di cuoio e, appesi alle travi, salami e mazzi di erbe a seccare. La scaletta scende al corridoio.");
        soffitta.TestoPrimoIngresso = "Qualcosa zampetta via tra le travi: un ghiro, che ti fissa offeso da dietro un salame.";

        // --- L'ospizio, piano terra ------------------------------------------------------------------------------------
        var sala = Stanza(a, "Sala comune", 600, 600,
            "Il cuore dell'ospizio: una sala bassa con le travi annerite, un camino in cui si potrebbe arrostire un mulo e una tavolata di larice che porta " +
            "incisi i nomi di trecento anni di viandanti. Sopra il camino è appesa una campanella d'ottone. Contro la parete c'è il leggio con il registro " +
            "degli ospiti. Una scala sale alle celle; a est c'è la cucina, a ovest la biblioteca, a sud-ovest la cappella. Il portone a sud dà sul cortile.");
        sala.TestoPrimoIngresso =
            "Tutti si voltano quando entri, come se aspettassero qualcun altro. Nessuno parla. Fuori, il vento scuote le imposte.";
        sala.Punti = 1;
        var cucina = Stanza(a, "Cucina", 840, 600,
            "Una cucina di pietra annerita, con un paiolo di polenta che borbotta sul fuoco e un tavolaccio infarinato. Da una mensola alta, fuori dalla " +
            "portata dei bambini, un barattolo di vetro pieno di caramelle d'orzo luccica come un tesoro. A est c'è la dispensa; a ovest la sala comune.");
        var dispensa = Stanza(a, "Dispensa", 1080, 600,
            "Una stanza fredda e profumata: forme di formaggio sugli scaffali, sacchi di farina di castagne, prosciutti appesi, damigiane. In un angolo, una " +
            "botola con l'anello di ferro scende in cantina. La cucina è a ovest.");
        var cantina = Stanza(a, "Cantina", 1080, 820,
            "Una volta di pietra grezza, bassa, che trasuda umidità. Botti di vino allineate come monaci in preghiera, una catasta di legna, " +
            "un vecchio torchio. L'aria sa di muffa e, stranamente, di grappa. La scaletta risale alla dispensa.", buia: true);
        var biblioteca = Stanza(a, "Biblioteca del priore", 360, 600,
            "Libri ovunque: sugli scaffali, sulle sedie, impilati in colonne pericolanti sul pavimento. Atlanti, erbari, registri di trecento inverni. " +
            "Davanti alla finestra c'è uno scrittoio coperto di carte, con sopra un cannocchiale d'ottone. Una stufa di maiolica verde ronfa in un angolo. " +
            "La sala comune è a est.");
        var cappella = Stanza(a, "Cappella dei viandanti", 360, 820,
            "Una cappella piccola e altissima, gelida come una caverna. Sulle pareti, centinaia di ex voto: stampelle, scarponi, ciocche di capelli, piccoli " +
            "quadri ingenui di uomini salvati dalla neve. Tutta la volta è coperta da un grande affresco. Nel pavimento, davanti all'altare, c'è una lastra " +
            "di pietra con un'iscrizione e un anello di bronzo. La sala comune è a nord-est.");
        cappella.Punti = 1;
        var cripta = Stanza(a, "Cripta dei campanari", 120, 820,
            "Una cripta stretta, scavata nella roccia viva, illuminata da tre lumini perenni che nessuno sa chi rabbocchi. Nelle nicchie riposano i campanari " +
            "dell'ospizio, uno sopra l'altro, ciascuno con il suo nome e la sua campana incisi sulla lastra. In fondo, su una mensola di pietra, sono riposti " +
            "gli attrezzi dei soccorsi. La scala risale nella cappella.");
        cripta.TestoPrimoIngresso = "Scendendo, ti accorgi di trattenere il respiro. Qui sotto il vento non si sente. Per la prima volta da ieri.";
        cripta.Punti = 3;

        // --- Il cortile e le sue case ----------------------------------------------------------------------------------
        var cortile = Stanza(a, "Cortile dell'ospizio", 600, 840,
            "Il cortile è un catino di neve chiuso tra l'ospizio, il canile, la stalla e il campanile. Il vento ci entra dall'alto e gira in tondo, " +
            "sollevando fantasmi bianchi. Al centro, la statua del fondatore regge una lanterna di pietra. A nord c'è il portone della sala comune; " +
            "a ovest il canile, a est la stalla, a nord-est la fucina. A sud si alza il campanile. A sud-est, il cancello si apre sul sentiero del passo.");
        cortile.TestoPrimoIngresso =
            "Il freddo ti colpisce come uno schiaffo. Alzi gli occhi al campanile: le sette campane sono ferme nelle loro arcate, e la grande, in alto, " +
            "pende muta come un frutto marcio. Nella tormenta, da qualche parte, c'è una carovana che ascolta. E non sente niente.";
        var canile = Stanza(a, "Canile", 360, 1060,
            "Una stalla bassa e calda, piena di paglia e di cani: grandi cani di montagna con il pelo fulvo e bianco, il petto largo e gli occhi tristi. " +
            "Dormono ammucchiati, uno sull'altro, per scaldarsi. Uno solo è sveglio, in piedi davanti alla porta. Il cortile è a est.");
        var stalla = Stanza(a, "Stalla", 840, 1060,
            "Una stalla che sa di fieno e di bestia. Due muli masticano con aria filosofica; un terzo ti guarda come se ti dovesse dei soldi. " +
            "Contro il muro sono ammucchiati i basti e i finimenti dei viandanti, e un sacco di iuta scolorito. Il cortile è a ovest.");
        var fucina = Stanza(a, "Fucina", 840, 840,
            "Una fucina addossata al muro dell'ospizio. La forgia è accesa e il mantice ansima. Attrezzi appesi a una rastrelliera, ferri di mulo, " +
            "un'incudine consumata. Sul banco c'è una fila di piccoli pezzi di ferro forgiati con cura. Il cortile è a sud-ovest.");
        var baseCampanile = Stanza(a, "Base del campanile", 600, 1060,
            "L'interno del campanile è un pozzo di pietra che sale nel buio. Le corde delle campane pendono dall'alto, irrigidite dal gelo. " +
            "Una scala a pioli sale alla cella campanaria. A nord, la porta dà sul cortile.");
        baseCampanile.Punti = 2;
        var cellaCampanaria = Stanza(a, "Cella campanaria", 600, 1280,
            "La cella delle campane, aperta ai quattro venti da otto arcate. Sette campane di bronzo, ognuna con il nome di un vento fuso sul fianco, " +
            "sono appese in cerchio; sopra di loro, al centro, pende la campana grande, la Voce, alta come un uomo. Il carillon si suona da una tastiera " +
            "di legno con sette leve, una per campana. La neve entra da tutte le parti. La scala a pioli scende; un'altra, più stretta, sale al ballatoio.");
        cellaCampanaria.TestoPrimoIngresso = "Il vento qui dentro suona le campane da solo, sfiorandole: un mormorio di bronzo, senza melodia.";
        var ballatoio = Stanza(a, "Ballatoio", 360, 1280,
            "Il punto più alto del passo. Un ballatoio di legno corre attorno alla cuspide del campanile, a strapiombo sul nulla. Da quassù, quando la " +
            "tormenta si apre per un istante, si vedono il ghiacciaio, i due laghi, le creste. Poi il bianco si richiude. Con un buon cannocchiale, da qui si potrebbe scrutare " +
            "fino ai laghi. La scala scende alla cella campanaria.");
        ballatoio.Punti = 2;

        // --- Il passo -------------------------------------------------------------------------------------------------
        var sentiero = Stanza(a, "Sentiero del passo", 840, 1280,
            "Fuori dal cancello il mondo finisce. Il sentiero è segnato solo dai pali delle guide, neri, piantati ogni venti passi; oltre il terzo palo " +
            "non vedi niente. Il vento ti spinge, ti tira, ti riempie la bocca di neve. A nord-ovest c'è il cancello dell'ospizio; il sentiero prosegue a est.");
        var croce = Stanza(a, "Croce dei dispersi", 1080, 1280,
            "Una croce di ferro, piegata dal vento, su un ometto di pietre. Ogni pietra è stata portata da qualcuno, per qualcuno che non è tornato. " +
            "A nord, mezzo sepolto dalla neve, c'è un rifugio di sassi; a est il sentiero scende verso il Ponte del Diavolo; a ovest risale all'ospizio.");
        var rifugio = Stanza(a, "Rifugio dei Salinari", 1080, 1060,
            "Una capanna di sassi a secco, con il tetto di lose e la porta di tavole. Dentro, il gelo è appena meno feroce. Un focolare spento, una panca, " +
            "segni di carbone sulle pareti: i conti, le preghiere e le bestemmie di generazioni di viandanti. L'uscita è a sud.");
        var ponte = Stanza(a, "Ponte del Diavolo", 1320, 1280,
            "Un ponte di tronchi e di corde gettato sopra un crepaccio senza fondo. Il vento lo fa dondolare come un'amaca. A metà, tre assi mancano: " +
            "al loro posto, il vuoto azzurro del ghiacciaio. Oltre il ponte, a est, la montagna si apre nella bocca nera di una miniera. A ovest risali alla croce.");
        var imbocco = Stanza(a, "Imbocco della miniera", 1560, 1280,
            "La vecchia miniera d'argento dei frati: una bocca quadrata nella roccia, con le travi di sostegno incrostate di ghiaccio, simili a denti. " +
            "Ai lati dell'ingresso i minatori hanno scolpito due santi consumati dal vento. Dentro è buio. A ovest c'è il ponte; la galleria scende a est.");
        imbocco.Punti = 3;
        imbocco.TestoPrimoIngresso = "Sulla neve, davanti all'ingresso, ci sono impronte: grandi, di scarponi, e accanto quelle di un cane. Il vento le sta già cancellando.";

        // --- La miniera -----------------------------------------------------------------------------------------------
        var galleria = Stanza(a, "Galleria dei carrelli", 1800, 1280,
            "Una galleria lunga, puntellata da travi nere. Sul pavimento corrono le rotaie dei carrelli, coperte di brina. Un carrello rovesciato " +
            "giace su un fianco. Dalla roccia gocciola acqua che gela a metà strada, in stalattiti trasparenti. A ovest c'è l'uscita; a est la galleria prosegue.",
            buia: true);
        var bivio = Stanza(a, "Bivio delle tre gallerie", 2040, 1280,
            "La galleria si apre in una caverna rotonda da cui partono tre gallerie, tutte uguali, tutte nere: una a nord, una a est, una a sud-est. " +
            "Sopra ciascuna, i minatori hanno inciso un segno ormai illeggibile. Da tutte e tre arriva un respiro d'aria gelata. A ovest torni ai carrelli.",
            buia: true);
        var pozzo = Stanza(a, "Orlo del pozzo", 2040, 1060,
            "La galleria finisce sull'orlo di un pozzo verticale, largo quanto una stanza. Una trave di larice lo attraversa da parte a parte, con una carrucola " +
            "senza corda. Dal fondo sale una luce debole, gialla. A est, una galleria in discesa porta verso un rumore di ghiaccio che scricchiola. Il bivio è a sud.",
            buia: true);
        var fondoPozzo = Stanza(a, "Fondo del pozzo", 2040, 840,
            "Il fondo del pozzo è un mucchio di detriti e di neve caduta dall'alto, nell'arco di un secolo. In un angolo arde una lanterna quasi spenta. " +
            "Accanto alla lanterna, raggomitolato sotto un mantello, c'è un uomo. Sopra di te, la corda risale verso l'orlo.");
        var lago = Stanza(a, "Lago di sotto", 2280, 1060,
            "Una caverna enorme, nera, occupata da un lago sotterraneo ghiacciato. Il ghiaccio è liscio come vetro e nero come inchiostro: sotto, lontanissimi, " +
            "si muovono riflessi d'acqua viva. Dall'altra parte, a est, brillano cristalli. Il ghiaccio geme ogni tanto, come qualcuno che dorme male. " +
            "A ovest risali verso il pozzo.", buia: true);
        var grotta = Stanza(a, "Grotta dei cristalli", 2520, 1060,
            "Una grotta piccola e meravigliosa: le pareti sono coperte di cristalli di quarzo lunghi come dita, che rimandano la luce in mille arcobaleni. " +
            "Il pavimento è sabbia nera. Qualcuno è passato di qui poco tempo fa: c'è un solco nella sabbia, come di una cosa pesante trascinata. " +
            "A ovest, il lago ghiacciato: per tornare indietro basta strisciare sulle tue stesse tracce.");
        grotta.Punti = 3;
        var filone = Stanza(a, "Sala del filone", 2280, 1280,
            "Una caverna scavata a colpi di piccone, con le pareti striate di una vena grigia che luccica: argento. I frati l'hanno sfruttata per due secoli " +
            "e poi l'hanno lasciata, quando il filone si è perso nella roccia. Per terra, il fango è rosso come ruggine. La galleria torna al bivio, a ovest.",
            buia: true);
        var vento = Stanza(a, "Galleria del vento", 2280, 1500,
            "Una galleria stretta in cui soffia una corrente gelida, tanto forte da far piegare la fiamma. Finisce contro una parete di roccia su cui i minatori " +
            "hanno scolpito, nei secoli, i loro avvertimenti: croci, nomi, date, e una frase più grande delle altre. Il bivio è a nord-ovest.", buia: true);

        a.StanzaInizialeId = tuaCella.Id;

        // =================================================================================================================
        //  LE USCITE
        // =================================================================================================================
        Collega(a, tuaCella, Direzione.Est, corridoio);
        Collega(a, corridoio, Direzione.Nord, cellaTobia);
        var portaBramante = Collega(a, corridoio, Direzione.Est, cellaBramante);
        Collega(a, corridoio, Direzione.Su, soffitta);
        Collega(a, corridoio, Direzione.Giu, sala);
        Collega(a, sala, Direzione.Est, cucina);
        Collega(a, cucina, Direzione.Est, dispensa);
        Collega(a, dispensa, Direzione.Giu, cantina);
        Collega(a, sala, Direzione.Ovest, biblioteca);
        Collega(a, sala, Direzione.SudOvest, cappella);
        var lastra = Collega(a, cappella, Direzione.Giu, cripta);
        lastra.Bloccata = true;
        lastra.TestoBloccata = "La lastra di pietra non si muove: l'anello di bronzo gira a vuoto. Leggi meglio l'iscrizione.";
        Collega(a, sala, Direzione.Sud, cortile);
        Collega(a, cortile, Direzione.Ovest, canile);   // il canile è a sud-ovest sulla mappa, ma dal cortile si va a ovest
        Collega(a, cortile, Direzione.Est, stalla);
        Collega(a, cortile, Direzione.NordEst, fucina);
        var portaCampanile = Collega(a, cortile, Direzione.Sud, baseCampanile);
        portaCampanile.Bloccata = true;
        portaCampanile.TestoBloccata = "La porta del campanile è prigioniera del ghiaccio: la tormenta l'ha murata dentro una corazza bianca. Spingi, tiri, prendi a calci: non si muove di un dito.";
        Collega(a, baseCampanile, Direzione.Su, cellaCampanaria);
        Collega(a, cellaCampanaria, Direzione.Su, ballatoio);
        Collega(a, cortile, Direzione.SudEst, sentiero);
        Collega(a, sentiero, Direzione.Est, croce);
        Collega(a, croce, Direzione.Nord, rifugio);
        Collega(a, croce, Direzione.Est, ponte);
        var passaPonte = Collega(a, ponte, Direzione.Est, imbocco);
        passaPonte.Bloccata = true;
        passaPonte.TestoBloccata = "Arrivi fino al buco dove mancano le assi e ti fermi. Sotto, il crepaccio respira. Non si salta: servirebbe qualcosa da metterci sopra.";
        Collega(a, imbocco, Direzione.Est, galleria);
        Collega(a, galleria, Direzione.Est, bivio);
        var galleriaNord = Collega(a, bivio, Direzione.Nord, pozzo);
        galleriaNord.Bloccata = true;
        galleriaNord.TestoBloccata = "Fai qualche passo nella galleria nord, poi ti accorgi che si divide ancora, e ancora: un labirinto di cunicoli tutti uguali. Torni indietro prima di perderti. Senza qualcuno che ti indichi la strada, non è prudente.";
        Collega(a, bivio, Direzione.Est, filone);
        Collega(a, bivio, Direzione.SudEst, vento);
        var calaPozzo = Collega(a, pozzo, Direzione.Giu, fondoPozzo);
        calaPozzo.Bloccata = true;
        calaPozzo.TestoBloccata = "Ti affacci: venti metri di vuoto. Senza una corda, laggiù ci arrivi in un modo solo, e non torni.";
        Collega(a, pozzo, Direzione.Est, lago);
        lago.UsciteBloccate = "est: Al primo passo il ghiaccio fa un rumore secco, come un osso che si spezza, e una ragnatela bianca si allarga sotto il tuo piede. Torni di corsa a riva. Camminando non arriveresti dall'altra parte.";
        var ritorno = Collega(a, grotta, Direzione.Ovest, lago);
        ritorno.SoloAndata = true;

        // =================================================================================================================
        //  LA TUA CELLA: la carta del passo
        // =================================================================================================================
        var tavolino = new Cosa { Tipo = TipoCosa.Ripiano, Nome = "tavolino", Ripiano = true, Fissa = true, Sinonimi = "tavolo scrittoio",
                                  Descrizione = "Un tavolino di abete, macchiato d'inchiostro: il tuo.", TestoFissa = "Non ti serve un tavolino, fuori." };
        var carta = Ogg("carta del passo", "carta mappa disegno passo rosa venti",
            "La tua carta del passo, disegnata in tre settimane di lavoro. Al centro l'ospizio; a sud-ovest il Lago Nero, a nord-est il Lago Bianco, " +
            "a est la Forcella e la miniera dei frati, a sud la Gola dei Lupi, dove il sentiero vecchio precipita. In un angolo hai disegnato con cura una " +
            "rosa dei venti a otto punte: Tramontana a nord, Grecale a nord-est, Levante a est, Scirocco a sud-est, Ostro a sud, Libeccio a sud-ovest, " +
            "Ponente a ovest, Maestrale a nord-ovest.", g: Genere.Femminile, tipo: TipoCosa.Scritto);
        var mantello = new Cosa { Tipo = TipoCosa.Indumento, Nome = "mantello di lana", Indossabile = true, Sinonimi = "mantello lana tabarro",
                                  Descrizione = "Il tuo mantello da viaggio, di lana cotta, pesante come un rimorso." };
        tavolino.Contenuto.Add(carta);
        tavolino.Contenuto.Add(mantello);
        tuaCella.Contenuto.Add(tavolino);
        Su(mantello, new Reazione { Azione = AzioneReazione.Indossare, Prosegue = true, Punti = 1,
            Testo = "Ti avvolgi nel mantello. Il gelo arretra di un passo, offeso." });
        Dett(tuaCella, "finestrella, finestra, brina", "Grattando la brina con l'unghia vedi solo bianco. Bianco che si muove.");
        Dett(tuaCella, "letto, coperte", "Tre coperte, e hai avuto freddo lo stesso.");
        Dett(tuaCella, "crocifisso", "Un crocifisso intagliato da un campanaro, dicono, in un inverno lunghissimo.");
        In(tuaCella, new Reazione { Azione = AzioneReazione.AscoltareIntorno, UnaVolta = false,
            Testo = "Il vento. Le imposte. Il tuo cuore. Nessuna campana." });

        // =================================================================================================================
        //  IL CORRIDOIO, LA CELLA DI TOBIA, LA SOFFITTA
        // =================================================================================================================
        Dett(corridoio, "porte, celle, porta", "Porte di larice con i numeri dipinti. Quella degli ospiti di riguardo, a est, ha una serratura nuova e lucida.");
        Dett(corridoio, "scala, scaletta", "La scala di pietra scende nella sala comune; la scaletta di legno sale alla soffitta.");

        var sciarpa = Ogg("sciarpa di Tobia", "sciarpa lana rossa tobia",
            "Una sciarpa di lana rossa, rammendata cento volte, che sa di tabacco e di sego. Tobia non esce mai senza. Stanotte è uscito senza.",
            "Una sciarpa rossa pende dal chiodo dietro la porta.", Genere.Femminile, punti: 2);
        var quaderno = Ogg("quaderno di Tobia", "quaderno diario tobia copertina",
            "Il quaderno del campanaro: date, meteo, rintocchi suonati. Le ultime pagine: «12 gennaio. Il mercante Bramante fa domande sulla campana: " +
            "quanto pesa il battaglio, chi lo ha forgiato, se si può togliere. Gli ho detto di comprarsene una.» — «14 gennaio. La coppiglia del battaglio " +
            "cigola. Quella di scorta l'ho data a Ugo da raddrizzare. Ricordarsi.» — «15 gennaio. Arriva la neve. I Salinari sono attesi per domani: se " +
            "la Forcella è chiusa, tornano per il Lago Nero, come sempre. Preparare il segnale del lago.» Poi più niente.", punti: 2, tipo: TipoCosa.Scritto);
        cellaTobia.Contenuto.Add(sciarpa);
        cellaTobia.Contenuto.Add(quaderno);
        Dett(cellaTobia, "disegni, carboncino, campanile", "Il campanile con il sole, con la luna, con la neve, con i fulmini. In un angolo di ogni foglio, piccola, c'è sempre una cagnolona: Brina.");
        Dett(cellaTobia, "letto", "Non ci ha dormito. Sul cuscino c'è un pelo fulvo e bianco.");
        Dett(cellaTobia, "sgabello", "Uno sgabello a tre gambe. La quarta, dice la leggenda, l'ha bruciata Tobia in un inverno di carestia.");

        var baule = new Cosa { Tipo = TipoCosa.Contenitore, Nome = "baule", Contenitore = true, Apribile = true, Fissa = true, Sinonimi = "baule cinghie cassa",
                               Descrizione = "Un baule di legno chiuso da due cinghie di cuoio. Sopra, intagliato col coltello: LISETTA — NON TOCCARE.",
                               TestoFissa = "È pieno di qualcosa di pesante e affettuoso: non lo porti via." };
        var bambola = Ogg("bambola di pezza", "bambola pezza pupazzo bottoni rosina",
            "Una bambola di pezza con i capelli di lana gialla, due bottoni al posto degli occhi e un vestito ricavato da un vecchio tovagliolo. " +
            "Sul grembiule qualcuno ha ricamato: ROSINA.", g: Genere.Femminile);
        baule.Contenuto.Add(bambola);
        soffitta.Contenuto.Add(baule);
        var assi = Scena(soffitta, "assi", "assi tavole catasta legname", "Assi di larice, accatastate per riparare il tetto in primavera. Quasi tutte marce, tranne una.",
                         Genere.Femminile, plurale: true);
        var tavola = Ogg("asse di larice", "asse tavola larice legno",
            "Un'asse di larice lunga tre metri e larga una spanna, dura come il ferro. Pesa, ma la porti.", "Tra le assi marce ce n'è una sana, lunga e robusta.",
            Genere.Femminile, punti: 2);
        soffitta.Contenuto.Add(tavola);
        Dett(soffitta, "gerle, slitte, salami, erbe, travi", "Le provviste di un inverno lungo e il ciarpame di tre secoli.");
        Dett(soffitta, "abbaino, tegole", "Dall'abbaino si vede solo il bianco. Il vento ci soffia dentro come in un flauto.");
        Dett(soffitta, "ghiro", "Ti fissa. Tu fissi lui. Perde lui: sparisce dietro un prosciutto.");

        // =================================================================================================================
        //  LA SALA COMUNE: Nerina, Bramante, il registro; la scala degli aiuti
        // =================================================================================================================
        var nerina = new Persona
        {
            Nome = "Nerina", NomeProprio = true, Genere = Genere.Femminile, Sinonimi = "ostessa donna locandiera madre",
            Descrizione = "La donna che manda avanti l'ospizio da quando il marito è morto sotto una valanga: piccola, dritta, con le maniche rimboccate " +
                          "e le mani screpolate. Ha gli occhi di chi non dorme da due notti.",
            DescrizioneIniziale = "Nerina, la padrona dell'ospizio, rimesta il fuoco come se volesse fargli del male.",
            Saluto = "«Ti sei alzato, finalmente.» Nerina non smette di rimestare. «Tobia è sparito stanotte. La campana grande non ha più il battaglio, " +
                     "e lassù, da qualche parte nella bufera, ci sono i Salinari: dodici persone e sei muli. Senza la campana non trovano la strada. " +
                     "Chiedimi pure, ma fa' presto.»",
            RispostaGenerica = "«Non lo so. Chiedi a Fra' Anselmo: lui sa tutto, almeno di quello che è scritto.»",
        };
        Arg(nerina, "tobia, campanaro", "«Ieri sera ha suonato il vespro, poi ha detto che sentiva un rumore strano nel campanile. Stamattina il suo letto era " +
            "intatto e Brina, la sua cagna, piangeva davanti al cancello. Tobia ha settant'anni e il cervello di un mulo: se gli è venuta un'idea, è uscito.»", 1);
        Arg(nerina, "campana, battaglio, voce, campane, carillon", "«La Voce, la campana grande, dà il tono a tutte le altre. Senza il suo battaglio il carillon " +
            "è un mormorio. E stamattina la porta del campanile era murata dal ghiaccio: nessuno ci è potuto entrare. Ma il battaglio non c'è: si vede dal cortile.»");
        Arg(nerina, "salinari, carovana, sale", "«Portano il sale dalla pianura, tre volte l'anno, da trecento anni. Se la Forcella è chiusa, e oggi lo è, tornano " +
            "per la via dei laghi. Ma nella bufera la via dei laghi è un labirinto. Seguono la campana: è l'unico modo.»", 1);
        Arg(nerina, "bramante, mercante, ospite", "«Un mercante di stoffe, dice lui. Da cinque giorni aspetta che la neve si fermi, e intanto paga bene e fa domande. " +
            "Su tutto: sul passo, sulla miniera, sulla strada nuova. Ha la cella migliore, quella con la serratura nuova.»");
        Arg(nerina, "ugo, fabbro, mulattiere", "«Ugo ferra i muli e aggiusta tutto quello che si rompe. Brav'uomo, se non fosse per la grappa del priore, che sparisce " +
            "dalla cantina quando c'è lui.»");
        Arg(nerina, "anselmo, frate, priore", "«Il priore. Un sant'uomo, ma vive tra i libri: se gli chiedi che ore sono, ti racconta la storia delle meridiane.»");
        Arg(nerina, "lisetta, figlia, bambina", "«Mia figlia. Nove anni e le mani lunghe: tutto quello che luccica, prima o poi, finisce nelle sue tasche. " +
            "Da ieri è triste perché ha perso la sua bambola. Sarà in soffitta, dove nasconde i suoi tesori.»");
        Arg(nerina, "brina, cane, cagna, cani", "«La cagna di Tobia. Ha ritrovato più gente lei sotto le valanghe che tutti i frati di quest'ospizio messi insieme. " +
            "Se le fai annusare qualcosa di suo, Tobia lo trova anche in capo al mondo.»", 1);
        Arg(nerina, "strada, strada nuova, strada bassa, compagnia, pedaggio", "«Una compagnia di banchieri sta facendo una strada a valle, con il pedaggio. " +
            "Se la gente smette di passare di qui, l'ospizio muore. Ma la gente passa finché il passo è sicuro. E il passo è sicuro finché suona la campana.»");
        Arg(nerina, "miniera, argento", "«La miniera vecchia dei frati, oltre il Ponte del Diavolo. Chiusa da cent'anni. Il ponte ha perso tre assi l'inverno scorso: " +
            "nessuno ci va più.»");
        Arg(nerina, "olio, lanterna, luce", "«In dispensa c'è l'olio di noci, per le lampade. Prendilo pure.»");
        Arg(nerina, "porta, ghiaccio, campanile", "«Il ghiaccio non si rompe, si scioglie. Mio marito ci buttava sopra il sale, e in un'ora la porta tornava libera.»");
        sala.Contenuto.Add(nerina);

        var bramante = new Persona
        {
            Nome = "Bramante", NomeProprio = true, Sinonimi = "mercante bramante oddi uomo ospite signore",
            Descrizione = "Un uomo sui cinquant'anni, ben rasato, con una giacca di velluto verde e un anello con sigillo al mignolo. Ha mani bianche, da scrivania, " +
                          "e gli orli dei pantaloni sporchi di un fango rossastro che non è quello del cortile.",
            DescrizioneIniziale = "Accanto al fuoco, un mercante in velluto verde legge un libretto di conti e ogni tanto guarda la finestra.",
            Saluto = "«Bramante Oddi, stoffe e tessuti.» Ti porge la mano senza alzarsi. «Brutta faccenda, la campana. Ma in fondo è solo bronzo, no? " +
                     "La gente sensata, con questo tempo, non viaggia.»",
            RispostaGenerica = "Bramante sorride senza allegria. «Non saprei. Sono solo un mercante.»",
        };
        Arg(bramante, "campana, battaglio", "«Una campana muta è una campana muta. Forse il vecchio l'ha tolto per ripararlo e si è perso. Succede, a quell'età.» " +
            "Sorride. Il sorriso non arriva agli occhi.");
        Arg(bramante, "stoffe, mercante, affari, commercio", "«Velluti, rasi, broccati. Vado in pianura.» Gli chiedi quali colori vanno quest'anno: esita un attimo di troppo.");
        Arg(bramante, "strada, strada nuova, compagnia, pedaggio", "«Il progresso. Una strada larga, sicura, con le stazioni di posta. Chi vorrà più arrampicarsi " +
            "fin quassù, a rischio della vita?» Lo dice con passione, poi si ricorda di essere un mercante di stoffe e tace.");
        Arg(bramante, "fango, pantaloni, stivali, argilla", "Bramante si guarda gli orli e li copre con il mantello. «La stalla. Sono andato a vedere i muli.»");
        Arg(bramante, "tobia, campanaro", "«Il vecchio? Simpatico. Testardo. Diceva che la campana gli parlava.» Si stringe nelle spalle.");
        sala.Contenuto.Add(bramante);

        var registro = Ogg("registro degli ospiti", "registro libro ospiti leggio",
            "Il registro dell'ospizio, aperto sul leggio. Le ultime righe: «Bramante Oddi, da Valbassa, mercante di stoffe. Cella degli ospiti di riguardo. " +
            "Paga in anticipo.» Sotto, un'altra mano ha aggiunto: «Valbassa? Lì non c'è un solo telaio. — N.»", tipo: TipoCosa.Scritto);
        registro.Fissa = true; registro.TestoFissa = "Il registro non lascia la sala: è la memoria dell'ospizio.";
        sala.Contenuto.Add(registro);
        Dett(sala, "camino, fuoco", "Un camino enorme, con due panche di pietra dentro la cappa. Brucia mezzo bosco al giorno.");
        Dett(sala, "tavolata, nomi, tavolo", "Nomi incisi col coltello, dal più vecchio al più recente: pastori, soldati, pellegrini, un vescovo, un brigante pentito.");
        Dett(sala, "campanella, campanella d'ottone", "La campanella per chiamare a tavola. Nella bufera, al confronto della Voce, non la sentirebbe nemmeno un gatto.");

        // la scala degli aiuti: PENSA, tre gradini
        var aiuto1 = In(sala, new Reazione { Azione = AzioneReazione.Pensare,
            Testo = "Metti in fila quello che sai. La campana è muta perché manca il battaglio; Tobia è sparito nella notte; la carovana aspetta un segnale. " +
                    "Prima di tutto: entrare nel campanile, e trovare Tobia. Nerina ha detto qualcosa sul ghiaccio, e qualcosa sulla cagna. (Se resti " +
                    "bloccato, PENSA ancora.)" });
        var aiuto2 = In(sala, new Reazione { Azione = AzioneReazione.Pensare, DopoId = aiuto1.Id,
            Testo = "Il ghiaccio si scioglie col sale, e di sale c'è un sacco nella stalla. Brina trova Tobia se le dai qualcosa di suo: la sciarpa, nella sua " +
                    "cella. Per arrivare alla miniera serve un'asse per il ponte (in soffitta), e là sotto servirà una luce. Nella cripta della cappella " +
                    "ci sono la lanterna e la corda dei soccorsi: la lastra si apre con una parola. (PENSA ancora, se serve.)" });
        In(sala, new Reazione { Azione = AzioneReazione.Pensare, DopoId = aiuto2.Id,
            Testo = "La parola della cripta è il vento che il campanile non chiama: conta le campane e guarda la rosa sulla tua carta. La melodia " +
                    "per guidare la carovana dipende da dove si trova: guardala dal ballatoio con un cannocchiale e confronta con la carta, poi chiedi " +
                    "a Lisetta la filastrocca dei ritorni (la bambina vuole la sua bambola) e leggi nell'affresco della cappella che cosa fa ogni vento. " +
                    "Poi, sul carillon, COMPONI i tre venti nell'ordine." });
        In(sala, new Reazione { Azione = AzioneReazione.Pensare, UnaVolta = false,
            Testo = "Hai già pensato a tutto quello che c'era da pensare. Adesso c'è da fare." });

        // =================================================================================================================
        //  CUCINA, DISPENSA, CANTINA: Lisetta, le caramelle, l'olio, la grappa
        // =================================================================================================================
        var lisetta = new Persona
        {
            Nome = "Lisetta", NomeProprio = true, Genere = Genere.Femminile, Sinonimi = "bambina ragazzina figlia",
            Descrizione = "Una bambina di nove anni con due trecce color stoppa, le guance rosse e il grembiule pieno di tasche. Tutte gonfie.",
            DescrizioneIniziale = "Seduta sotto il tavolaccio, Lisetta tira su col naso e fa finta di non piangere.",
            Saluto = "«Non sto piangendo. È la cipolla.» Non c'è nessuna cipolla. «Ho perso Rosina. È la mia bambola. Se me la ritrovi ti canto una cosa.»",
            RispostaGenerica = "Lisetta alza le spalle. «Boh. Chiedilo ai grandi, che tanto non sanno niente nemmeno loro.»",
        };
        Arg(lisetta, "rosina, bambola", "«Ha i capelli gialli e due bottoni. La nascondo sempre nel baule in soffitta, ma ieri non mi ricordavo se ce l'avevo messa. " +
            "Se la trovi, me la porti?»");
        Arg(lisetta, "filastrocca, canzone, canta, cantare, ritorni", "«Quella dei ritorni? Me l'ha insegnata Tobia. Te la canto quando mi riporti Rosina. Prima no.»");
        Arg(lisetta, "bramante, mercante, signore", "Lisetta abbassa la voce. «Quello lì ha una chiave nuova che luccica, nel taschino del panciotto. Io le chiavi " +
            "che luccicano le so prendere. Ma ci vuole una caramella d'orzo, che la mamma le tiene lassù, dove io non arrivo.»");
        Arg(lisetta, "tobia, campanaro", "«Tobia mi fa suonare la campanella del vespro. Mi ha insegnato tutte le filastrocche delle campane. Stanotte ho sentito " +
            "il cancello. Poi Brina che piangeva.»");
        Arg(lisetta, "caramelle, caramella, orzo, barattolo", "«Sono sulla mensola alta. Io non ci arrivo. Tu sì.» Ti guarda con un'intensità professionale.");
        Arg(lisetta, "brina, cane, cagna", "«Brina è la più brava. Le fai annusare una cosa e lei la trova. Una volta ha trovato un vescovo.»");
        cucina.Contenuto.Add(lisetta);
        var caramella = Ogg("caramella d'orzo", "caramella caramelle orzo zucchero barattolo",
            "Una caramella d'orzo, ambrata e trasparente, avvolta in un pezzetto di carta oleata. Moneta corrente, per chi ha nove anni.",
            "Sulla mensola alta, il barattolo delle caramelle d'orzo.", Genere.Femminile);
        cucina.Contenuto.Add(caramella);
        Su(caramella, new Reazione { Azione = AzioneReazione.Mangiare, UnaVolta = false,
            Testo = "Stai per scartarla, poi incontri lo sguardo di Lisetta da sotto il tavolo. La rimetti in tasca." });
        Dett(cucina, "paiolo, polenta, fuoco", "La polenta borbotta come una vecchia che si lamenta. Profuma di casa.");
        Dett(cucina, "mensola, mensola alta", "Una mensola altissima, fuori dalla portata dei bambini e, a giudicare dai graffi sul muro, non per mancanza di tentativi.");
        Dett(cucina, "tavolaccio, tavolo", "Un tavolaccio infarinato. Sotto, una bambina.");

        var olio = Ogg("bottiglia d'olio", "bottiglia olio noci",
            "Una bottiglia di vetro verde piena di olio di noci, per le lampade dell'ospizio.", "Su uno scaffale, tra i formaggi, c'è una bottiglia d'olio.",
            Genere.Femminile);
        dispensa.Contenuto.Add(olio);
        Dett(dispensa, "formaggi, formaggio, forme, sacchi, prosciutti, damigiane, scaffali", "Abbastanza per un assedio. Su un'etichetta, la grafia di Nerina: «NON PER I MERCANTI».");
        Dett(dispensa, "botola, anello", "Una botola aperta, con una scaletta che scende nel buio della cantina.");

        var bottiglia = Ogg("bottiglia di grappa", "bottiglia grappa vuota",
            "Una bottiglia di grappa del priore, vuota. Dentro, appiccicato al fondo, c'è un pezzetto di carta: «UGO — questa è l'ultima, giuro. U.»",
            "Dietro una botte, nascosta male, c'è una bottiglia vuota.", Genere.Femminile, punti: 1);
        cantina.Contenuto.Add(bottiglia);
        Dett(cantina, "botti, botte, vino", "Botti di vino rosso della pianura, portate quassù a dorso di mulo. Una ha il rubinetto consumato più delle altre.");
        Dett(cantina, "legna, catasta, torchio", "Legna per l'inverno e un torchio che non spreme più niente da trent'anni.");
        In(cantina, new Reazione { Azione = AzioneReazione.AnnusareIntorno, UnaVolta = false,
            Testo = "Muffa, vino, e sopra tutto un odore di grappa di genziana. Qualcuno, qui sotto, beve di nascosto." });

        // =================================================================================================================
        //  LA BIBLIOTECA: Fra' Anselmo, il cannocchiale, il libro proibito
        // =================================================================================================================
        var anselmo = new Persona
        {
            Nome = "Fra' Anselmo", NomeProprio = true, Sinonimi = "anselmo frate priore monaco",
            Descrizione = "Un frate lungo e magro, con la barba bianca a punta e gli occhiali sulla fronte. Le dita sono macchiate di inchiostro fino alle nocche. " +
                          "Quando entri, infila in fretta qualcosa sotto un cuscino.",
            DescrizioneIniziale = "Fra' Anselmo, il priore, è chino sullo scrittoio e parla da solo in latino.",
            Saluto = "«Ah, il cartografo! Venite, venite. Brutta storia, la campana. Ho consultato tre cronache: in trecento anni non era mai successo. " +
                     "Chiedetemi pure, ma di cose scritte: di quelle vive so poco.»",
            RispostaGenerica = "«Interessante. Devo controllare.» Prende un libro, lo apre, se ne dimentica.",
        };
        var argCannocchiale = Arg(anselmo, "cannocchiale, ottone, lente", "«Era del mio predecessore, che guardava le comete. Prendetelo pure: dal ballatoio del campanile, " +
            "quando la tormenta si apre, si vede fino ai laghi.»", 1);
        Arg(anselmo, "venti, vento, affresco, sette venti", "«I sette venti del passo! L'affresco della cappella li mostra tutti, ciascuno con la sua opera: " +
            "chi gela, chi scalda, chi porta la neve. I primi frati fusero una campana per ciascuno, e una melodia per ogni strada di ritorno.»", 1);
        Arg(anselmo, "ostro, ottavo vento, ottavo", "«Ostro, il vento del sud? I vecchi dicono che non passa le montagne: si ferma sulla pianura, come un cane alla catena. " +
            "Per questo il carillon ha sette campane e non otto. Ma perché me lo chiedete?»");
        Arg(anselmo, "cripta, lastra, iscrizione", "«La cripta dei campanari, sotto la cappella. Lì teniamo la lanterna e la corda dei soccorsi, che non devono mai " +
            "mancare. La lastra si apre con una parola: i primi frati amavano gli indovinelli.» Ti strizza l'occhio. «Leggete bene l'iscrizione.»");
        Arg(anselmo, "melodia, melodie, segnale, segnali", "«Per ogni strada di ritorno c'è un segnale di tre note. Tobia li sa tutti a memoria. Io, ahimè, ho orecchio " +
            "solo per il latino. Ma le campane si chiamano come i venti: e i venti, nell'affresco, fanno ciascuno il suo mestiere.»");
        Arg(anselmo, "bramante, mercante", "«Un uomo colto. Troppo. Mi ha chiesto di vedere le carte della miniera e i registri dei soccorsi. Un mercante di stoffe!»");
        Arg(anselmo, "tobia, campanaro", "«Tobia ha imparato a leggere a cinquant'anni, qui, su questi libri. Poi ha scoperto che preferiva le campane. Non gli do torto.»");
        Arg(anselmo, "libro, cuscino, nascosto, segreto", "Il frate arrossisce fino alla tonsura. Tira fuori da sotto il cuscino un volumetto: «Trattato delle stelle " +
            "che non girano. È all'Indice. Lo studio per confutarlo!» Pausa. «Per confutarlo bene, lo sto leggendo tre volte. Non ditelo al vescovo.» " +
            "Ecco il grande segreto del priore.", 2);
        biblioteca.Contenuto.Add(anselmo);
        var scrittoio = new Cosa { Tipo = TipoCosa.Ripiano, Nome = "scrittoio", Ripiano = true, Fissa = true, Sinonimi = "scrittoio carte tavolo",
                                   Descrizione = "Uno scrittoio coperto di carte, appunti e mappe del cielo.", TestoFissa = "È più pesante dei libri che ci sono sopra." };
        var cannocchiale = Ogg("cannocchiale", "cannocchiale ottone lente telescopio",
            "Un cannocchiale d'ottone a tre tubi, con l'astuccio di cuoio. Sul bordo della lente qualcuno ha inciso: «VIDI».", punti: 2);
        scrittoio.Contenuto.Add(cannocchiale);
        biblioteca.Contenuto.Add(scrittoio);
        Su(cannocchiale, new Reazione { Azione = AzioneReazione.Prendere, DopoId = argCannocchiale.Id, Prosegue = true,
            Testo = "«Prendetelo, prendetelo» dice il frate senza alzare gli occhi.",
            TestoSeManca = "Fra' Anselmo ti guarda da sopra gli occhiali. «Le cose del convento si chiedono, figliolo. Anche quelle che nessuno usa.»" });
        Dett(biblioteca, "libri, scaffali, atlanti, erbari, registri", "Trecento inverni rilegati in pelle. Su un dorso leggi: «Registro dei soccorsi, 1612-1700».");
        Dett(biblioteca, "stufa, maiolica", "Una stufa di maiolica verde con le piastrelle dipinte a uccelli. L'unico posto caldo dell'ospizio, oltre alla cucina.");

        // =================================================================================================================
        //  LA CAPPELLA E LA CRIPTA
        // =================================================================================================================
        Scena(cappella, "affresco", "affresco volta venti dipinto pittura",
            "L'affresco della volta: sette figure di giovani dalle guance gonfie, ognuna con il suo nome scritto sotto in lettere d'oro, soffiano sul passo. " +
            "TRAMONTANA, con la barba di ghiaccio, GELA i torrenti. GRECALE porta la NEVE in un sacco. LEVANTE SVEGLIA il sole. SCIROCCO SCALDA i pascoli. " +
            "LIBECCIO BAGNA le valli di pioggia. PONENTE ADDORMENTA il giorno. MAESTRALE, con la scopa, SPAZZA VIA le nubi. Sotto, un cartiglio: " +
            "«Sette sono i venti del passo; chi li conosce torna a casa.»");
        Scena(cappella, "iscrizione", "iscrizione lastra anello pietra scritta",
            "Sulla lastra, lettere scolpite e consumate dai piedi: «OTTO VENTI HA IL MONDO, SETTE NE HA IL PASSO. DI' IL NOME DI QUELLO CHE QUASSÙ NON " +
            "SUONA, E SCENDI.»");
        Dett(cappella, "ex voto, stampelle, scarponi, quadri", "Un quadretto mostra un uomo nella neve, un cane accanto, e in cielo una campana con le ali. «P.G.R. 1788».");
        Dett(cappella, "altare", "Un altare semplice di pietra, con una tovaglia ricamata da mani di donna e due candele di sego.");
        In(cappella, new Reazione { Azione = AzioneReazione.Dire, Verbo = "ostro, vento ostro, l'ostro", ApreUscitaId = lastra.Id, Punti = 4,
            Testo = "Pronunci il nome: «Ostro». Sotto i tuoi piedi qualcosa scatta, come una serratura che aspettava da un secolo. L'anello di bronzo gira, " +
                    "e la lastra si solleva su un perno nascosto. Una scala ripida scende nel buio della cripta." });
        In(cappella, new Reazione { Azione = AzioneReazione.Pregare, UnaVolta = false,
            Testo = "Preghi per i Salinari, per Tobia, e un po' anche per te. Il vento, fuori, non sembra commosso." });

        var lanterna = new Cosa { Tipo = TipoCosa.Luce, Nome = "lanterna dei soccorsi", Genere = Genere.Femminile, Luce = true, Accendibile = true,
                                  Sinonimi = "lanterna lume soccorsi", Punti = 2,
                                  Descrizione = "Una lanterna da minatore con lo schermo di corno e il gancio per la cintura. Il serbatoio è asciutto.",
                                  DescrizioneIniziale = "Sulla mensola dei soccorsi c'è una lanterna da minatore." };
        var corda = Ogg("corda dei soccorsi", "corda fune canapa soccorsi",
            "Una corda di canapa lunga trenta metri, nuova, ancora rigida. Sul nodo d'inizio c'è un sigillo di ceralacca: «SOLO PER I SOCCORSI».",
            "Accanto, una corda di canapa arrotolata.", Genere.Femminile, punti: 2);
        cripta.Contenuto.Add(lanterna);
        cripta.Contenuto.Add(corda);
        var olioNellaLanterna = Su(lanterna, new Reazione { Azione = AzioneReazione.UsareSu, ConId = olio.Id, FaSparireId = olio.Id, Punti = 2,
            Testo = "Riempi il serbatoio della lanterna con l'olio di noci. La bottiglia vuota la lasci in un angolo: non ti serve più." });
        Su(lanterna, new Reazione { Azione = AzioneReazione.Accendere, DopoId = olioNellaLanterna.Id, Prosegue = true,
            Testo = "Lo stoppino beve l'olio, sfrigola, e una fiamma gialla e ferma si alza dietro il corno.",
            TestoSeManca = "Lo stoppino è secco: senza olio non fa nemmeno una scintilla." });
        Dett(cripta, "nicchie, lastre, nomi, campanari", "Ventitré campanari in trecento anni. L'ultima lastra è ancora liscia, senza nome. Ti auguri che resti così a lungo.");
        Dett(cripta, "lumini, lumi", "Tre lumini a olio che non si spengono mai. Fra' Anselmo dice che è un miracolo; Nerina dice che è Tobia.");

        // =================================================================================================================
        //  IL CORTILE, IL CANILE, LA STALLA, LA FUCINA
        // =================================================================================================================
        var portaGhiacciata = Scena(cortile, "porta del campanile", "porta campanile ghiaccio corazza",
            "La porta del campanile, a sud, è chiusa dentro una corazza di ghiaccio spessa una mano. Il ghiaccio, sotto le dita, è liscio e durissimo.", Genere.Femminile);
        Scena(cortile, "statua del fondatore", "statua fondatore frate lanterna di pietra",
            "Il frate che fondò l'ospizio, con il saio di pietra e una lanterna di pietra in mano. Sul piedistallo: «SUONA, E TORNERANNO».", Genere.Femminile);
        Dett(cortile, "campanile, campane, arcate", "Sette campane ferme e, sopra, la grande: dal battente non pende niente.");
        Dett(cortile, "neve, fantasmi", "La neve gira in tondo nel cortile come un cane che si prepara a dormire.");

        var brina = new Persona
        {
            Nome = "Brina", NomeProprio = true, Genere = Genere.Femminile, Sinonimi = "cagna cane cagnolona brina",
            Descrizione = "Una cagna di montagna enorme, fulva e bianca, con il muso nero e gli occhi cerchiati come una vecchia signora. Ha un barilotto " +
                          "di legno legato al collare. Non si siede: aspetta, con il naso puntato verso il cancello.",
            DescrizioneIniziale = "Brina, la cagna di Tobia, sta in piedi davanti alla porta e guaisce piano.",
            Saluto = "Brina ti annusa le mani, poi ti guarda con un'aria di rimprovero, come per dire: e allora? Che cosa aspetti?",
            RispostaGenerica = "Brina inclina la testa. È evidente che capisce tutto, e che lo trova poco utile.",
        };
        canile.Contenuto.Add(brina);
        var fiuto = Su(brina, new Reazione { Azione = AzioneReazione.Dare, ConId = sciarpa.Id, FaSparireId = brina.Id, Punti = 4,
            Testo = "Brina affonda il muso nella sciarpa e respira a lungo, con gli occhi chiusi. Poi si gira, abbaia una volta sola, forte, e parte come una " +
                    "palla di cannone: fuori dal canile, attraverso il cortile, oltre il cancello. Le sue impronte puntano a est, verso il ponte e la miniera." });
        Su(brina, new Reazione { Azione = AzioneReazione.Mostrare, ConId = sciarpa.Id, UnaVolta = false,
            Testo = "Brina scodinzola furiosamente e cerca di afferrare la sciarpa con i denti. Vuole che gliela dai." });
        Su(brina, new Reazione { Azione = AzioneReazione.Toccare, UnaVolta = false,
            Testo = "Le accarezzi la testa enorme. Il pelo è caldo come una coperta. Lei ti lecca la mano, una volta, per educazione." });
        Dett(canile, "cani, paglia, cuccioli", "Una montagna di pelo che respira. Ogni tanto qualcuno sogna e muove le zampe.");
        Dett(canile, "barilotto, collare", "Il famoso barilotto. Dentro c'è il vino caldo per chi è sepolto nella neve. Lo dicono i viandanti; i cani non confermano.");

        var sale = Ogg("sacco di sale", "sacco sale iuta",
            "Un sacco di iuta pieno di sale grosso, con il marchio dei Salinari: una mano aperta. L'hanno lasciato qui in estate, in pegno per il fieno.",
            "Contro il muro c'è un sacco di iuta scolorito.");
        stalla.Contenuto.Add(sale);
        var sciolta = Su(portaGhiacciata, new Reazione { Azione = AzioneReazione.UsareSu, ConId = sale.Id, ApreUscitaId = portaCampanile.Id,
            Testo = "Spargi il sale grosso sulla corazza di ghiaccio, a manciate, fino in alto. Per un po' non succede niente. Poi il ghiaccio comincia a " +
                    "piangere, a fumare, a creparsi; una lastra intera si stacca e si schianta nella neve. La porta del campanile è libera." });
        Su(portaGhiacciata, new Reazione { Azione = AzioneReazione.Attaccare, UnaVolta = false,
            Testo = "Prendi il ghiaccio a calci. Il ghiaccio vince." });
        Dett(stalla, "muli, mulo, basti, finimenti", "Tre muli: Bigio, Testone e un terzo senza nome che nessuno ha il coraggio di chiamare.");
        Su(sale, new Reazione { Azione = AzioneReazione.Assaggiare, UnaVolta = false,
            Testo = "Sale. Sorprendentemente salato." });

        var ugo = new Persona
        {
            Nome = "Ugo", NomeProprio = true, Sinonimi = "fabbro mulattiere omone uomo",
            Descrizione = "Un omone con il grembiule di cuoio bruciacchiato, le braccia nude fino alle spalle anche con questo freddo e un naso che ha preso " +
                          "più pugni di un'incudine. Gli occhi sono rossi e cerchiati: non dalla forgia.",
            DescrizioneIniziale = "Ugo, il fabbro, batte un ferro di mulo con la rabbia di chi ha mal di testa.",
            Saluto = "«Che c'è?» Ugo non smette di battere. «Se è per la campana, io stanotte dormivo. Dormivo. Chiaro?» Lo dice tre volte di troppo.",
            RispostaGenerica = "«Non sono affari miei.» Martellata.",
        };
        Arg(ugo, "notte, stanotte, dormivi, grappa, bottiglia", "Ugo smette di battere. Si guarda intorno, poi abbassa la voce. «D'accordo. Stanotte ero in cantina, " +
            "con la grappa del priore. Verso mezzanotte ho sentito il cancello cigolare due volte. La prima, passi leggeri, da città. La seconda, Tobia e la cagna. " +
            "Non ho detto niente per via della grappa. Non dirlo a Nerina.»", 3);
        Arg(ugo, "coppiglia, battaglio, campana", "«La coppiglia del battaglio della Voce? Quella di scorta me l'ha data Tobia da raddrizzare. È pronta. Ma una " +
            "coppiglia senza battaglio serve a niente: portami il battaglio e te la do, così vedo anche se è della misura giusta.»");
        Arg(ugo, "bramante, mercante", "«Quello lì è venuto a chiedermi quanto pesa il battaglio della Voce e se due uomini lo smontano. Gli ho detto: uno, " +
            "se sa quello che fa. Mi ha dato una moneta d'argento per la risposta.» Si gratta la testa. «Strano, eh?»");
        Arg(ugo, "ponte, ponte del diavolo, assi", "«Mancano tre assi. Ci vuole un'asse lunga e sana, di larice. In soffitta ce n'è una buona.»");
        Arg(ugo, "martello", "«Prendilo, se ti serve. Riportamelo, però.»");
        Arg(ugo, "tobia, campanaro", "«Tobia mi ha insegnato a ferrare un mulo senza farmi prendere a calci. È l'unico in questo posto che non mi tratta da bestia.»");
        fucina.Contenuto.Add(ugo);
        var rastrelliera = new Cosa { Tipo = TipoCosa.Ripiano, Nome = "rastrelliera", Genere = Genere.Femminile, Ripiano = true, Fissa = true,
                                      Sinonimi = "rastrelliera attrezzi", Descrizione = "Una rastrelliera con tenaglie, lime, punteruoli e un martello da campanaro.",
                                      TestoFissa = "È murata alla parete." };
        var martello = Ogg("martello da campanaro", "martello mazza",
            "Un martello corto, con la testa di bronzo, fatto apposta per battere i perni delle campane senza scheggiarle.");
        rastrelliera.Contenuto.Add(martello);
        fucina.Contenuto.Add(rastrelliera);
        var coppiglia = Ogg("coppiglia", "coppiglia perno spina ferro",
            "Una coppiglia di ferro forgiato, lunga una spanna, appena raddrizzata. È il perno che tiene il battaglio della Voce appeso alla campana.",
            g: Genere.Femminile, punti: 2);
        coppiglia.Assente = true;
        fucina.Contenuto.Add(coppiglia);
        Dett(fucina, "forgia, mantice, fuoco", "Il calore della forgia ti scotta la faccia e ti lascia gelata la schiena. Così è la montagna.");
        Dett(fucina, "banco, pezzi, ferri", "Ferri di mulo, chiodi, ganci. In fondo al banco, un posto vuoto della misura di una coppiglia.");

        // =================================================================================================================
        //  IL CAMPANILE: il carillon, la Voce, il ballatoio
        // =================================================================================================================
        Dett(baseCampanile, "corde, corda", "Le corde delle sette campane, rigide di gelo. Le campane però non si suonano da qui, ma dalla tastiera, in cima.");
        Dett(baseCampanile, "scala, pioli", "Una scala a pioli consumata da trecento anni di campanari.");
        var voce = Scena(cellaCampanaria, "campana grande", "campana grande voce battente campanone",
            "La Voce, alta come un uomo, verde di patina. Sul fianco, in rilievo: «VOCO VIVOS, PLANGO PERDITOS». Dentro, al posto del battaglio, pende " +
            "solo il gancio vuoto, con il foro per la coppiglia.", Genere.Femminile);
        Scena(cellaCampanaria, "sette campane", "campane carillon sette nomi",
            "Sette campane in cerchio, dalla più grave alla più acuta, ognuna con il suo vento fuso sul fianco: Tramontana, Grecale, Levante, Scirocco, " +
            "Libeccio, Ponente, Maestrale. Sette, non otto: per un vento non c'è campana.", Genere.Femminile, plurale: true);
        var tastiera = Scena(cellaCampanaria, "tastiera", "tastiera leve leva legno",
            "Una tastiera di legno con sette leve, una per campana, consumate dalle mani dei campanari. Su ogni leva è inciso il nome di un vento. Sopra, " +
            "inchiodata, una tavoletta: «COMPONI LA MELODIA NOMINANDO I VENTI, UNO DOPO L'ALTRO. (Per esempio: COMPONI LEVANTE PONENTE GRECALE.)»",
            Genere.Femminile);
        var battaglio = Ogg("battaglio", "battaglio battente bronzo",
            "Il battaglio della Voce: una clava di bronzo lunga un braccio, pesante come un bambino. Sulla testa, consumata da milioni di colpi, " +
            "si legge ancora una data: 1702.", punti: 5);
        var montato = Su(voce, new Reazione { Azione = AzioneReazione.UsareSu, ConId = battaglio.Id, RichiedeId = coppiglia.Id, FaSparireId = battaglio.Id, Punti = 4,
            Testo = "Ti arrampichi sul castello delle campane, con il battaglio legato alla schiena. Lo agganci dentro la Voce e infili la coppiglia nel foro: " +
                    "entra fino a metà, poi si blocca. Serve un colpo deciso per spingerla fino in fondo.",
            TestoSeManca = "Il battaglio entra nel gancio, ma senza la coppiglia cadrebbe al primo colpo. Ugo ne ha una di scorta." });
        var fissato = Su(voce, new Reazione { Azione = AzioneReazione.UsareSu, ConId = martello.Id, DopoId = montato.Id, Punti = 3,
            Testo = "Tre colpi di martello, secchi. La coppiglia entra fino in fondo e si piega. Il battaglio oscilla, sfiora il bronzo, e la Voce risponde con " +
                    "un mormorio profondo che ti attraversa le ossa. Il carillon è pronto. Ora serve la melodia giusta.",
            TestoSeManca = "Non c'è niente da battere: prima ci vuole il battaglio, al suo posto." });

        // la melodia: COMPONI TRAMONTANA SCIROCCO MAESTRALE (Lago Nero, a sud-ovest)
        In(cellaCampanaria, new Reazione { Azione = AzioneReazione.Dire, Verbo = "tramontana scirocco maestrale", DopoId = fissato.Id, Punti = 10,
            Fine = FineReazione.Vittoria,
            Testo = "Abbassi la leva di Tramontana: la nota scende, grave e gelida. Poi Scirocco, calda e rotonda. Poi Maestrale, acuta, che spazza via tutto. " +
                    "E sopra, a ogni nota, la Voce: BOM. BOM. BOM. La melodia rotola giù dal campanile, si allarga nella tormenta, rimbalza sul ghiaccio. " +
                    "Suoni ancora, e ancora, finché le braccia non ti fanno male.\n\nPoi, nel buio, laggiù a sud-ovest, una luce. Un'altra. Una fila di " +
                    "lanterne che oscilla, si ferma, si gira. E comincia a salire.",
            TestoSeManca = "Abbassi le leve, ma il carillon senza la Voce è solo un mormorio che il vento si mangia: nessuno, nella tormenta, lo sentirebbe. " +
                           "Prima la campana grande deve tornare a suonare." });
        // le melodie degli altri ritorni (dalla filastrocca): suonano, ma portano la carovana dalla parte sbagliata
        In(cellaCampanaria, new Reazione { Azione = AzioneReazione.Dire, Verbo = "grecale levante ponente", DopoId = fissato.Id, UnaVolta = false,
            Testo = "Grecale, Levante, Ponente: la melodia della Forcella. La suoni bene, ma la Forcella è chiusa e laggiù non c'è nessuno. " +
                    "Nessuna luce risponde. Il vento si porta via le note." });
        In(cellaCampanaria, new Reazione { Azione = AzioneReazione.Dire, Verbo = "ponente maestrale libeccio", DopoId = fissato.Id, UnaVolta = false,
            Testo = "Ponente, Maestrale, Libeccio: la melodia del Lago Bianco. Dal nord-est non risponde nessuno. I Salinari non sono là." });
        Dett(cellaCampanaria, "arcate, neve", "Da ogni arcata entra un vento diverso. Qui, almeno, si capisce perché i frati gli hanno dato un nome.");
        In(cellaCampanaria, new Reazione { Azione = AzioneReazione.Saltare, Fine = FineReazione.Morte, UnaVolta = false,
            Testo = "Salti per raggiungere la Voce. Le dita scivolano sul bronzo ghiacciato, e l'arcata è proprio lì dietro." });

        Scena(ballatoio, "panorama", "panorama ghiacciaio laghi creste tormenta orizzonte",
            "Bianco, bianco, bianco. Poi, per un istante, un buco nella tormenta: il ghiacciaio, una cresta nera, la macchia scura di un lago. Troppo lontano " +
            "per distinguere qualcosa a occhio nudo.");
        In(ballatoio, new Reazione { Azione = AzioneReazione.Personalizzata, Verbo = "scruta, avvista", RichiedeId = cannocchiale.Id, UnaVolta = false,
            Testo = "Punti il cannocchiale e aspetti che la tormenta si apra. Nord: niente, solo il ghiacciaio. Est: la Forcella, sepolta dalla neve. " +
                    "Poi, verso sud-ovest, sulla riva di un lago scuro, una scintilla rossa: un fuoco! Piccolo, ostinato, con delle ombre che ci si muovono " +
                    "attorno. Sono loro. Sono vivi, e sono fermi: non sanno dove andare.",
            TestoSeManca = "Scruti la tormenta a occhio nudo. Bianco. Ti servirebbe un cannocchiale." });
        Su(cannocchiale, new Reazione { Azione = AzioneReazione.Usare, UnaVolta = false,
            Testo = "Guardi nel cannocchiale e vedi la parete a un palmo dal naso, enorme e sfocata. Da quassù non si vede niente: va usato dove c'è " +
                    "da guardare lontano. (Prova a SCRUTARE dal ballatoio del campanile.)" });

        // =================================================================================================================
        //  IL PASSO: la croce, il rifugio, il ponte
        // =================================================================================================================
        Dett(sentiero, "pali, palo, guide", "Pali neri, ognuno con un anello di ferro in cima. Nelle bufere peggiori ci si lega una corda, palo per palo.");
        In(sentiero, new Reazione { Azione = AzioneReazione.AscoltareIntorno, UnaVolta = false,
            Testo = "Il vento. Solo il vento. Da qualche parte, lontano, nella tormenta, ti sembra di sentire un mulo che raglia. O forse no." });
        Scena(croce, "ometto", "ometto pietre croce ferro",
            "Centinaia di pietre, una sopra l'altra, ciascuna con un nome inciso o soltanto un segno. Sulla più alta, fresca, c'è scritto TOBIA, " +
            "a carboncino. Ti si gela il sangue, poi vedi la data: è di trent'anni fa. Allora la montagna l'aveva restituito.");
        In(croce, new Reazione { Azione = AzioneReazione.Pregare, Punti = 1,
            Testo = "Raccogli una pietra dalla neve, la posi in cima all'ometto e preghi per i Salinari. Ti sembra di sentire il vento calare, per un attimo." });
        var foglio = Ogg("foglio di viaggio", "foglio viaggio salinari carta tavola",
            "Un foglio inchiodato alla parete del rifugio, scritto in fretta, a carbone, da una mano pesante: «15 gennaio. Carovana dei Salinari, 12 persone, " +
            "6 muli. Forcella chiusa. Torniamo per il LAGO NERO. Se si perde la strada, ci fermiamo al lago e facciamo fuoco. Aspettiamo la campana. — Marta Sale.»",
            "Inchiodato alla parete c'è un foglio scritto a carbone.", tipo: TipoCosa.Scritto);
        foglio.Fissa = true; foglio.TestoFissa = "È inchiodato bene: chi l'ha scritto voleva che restasse qui.";
        rifugio.Contenuto.Add(foglio);
        Su(foglio, new Reazione { Azione = AzioneReazione.Esaminare, Prosegue = true, Punti = 2,
            Testo = "Lago Nero. Lo rileggi due volte, e ti si scalda il cuore: adesso sai dove cercarli." });
        Dett(rifugio, "focolare, panca, segni, carbone", "Conti di sale, nomi di muli, un cuore trafitto. E sopra tutto, cento volte, la stessa preghiera: «Campana, chiamaci».");

        var buco = Scena(ponte, "buco nel ponte", "buco ponte assi vuoto crepaccio tronchi",
            "Tre assi mancanti, una ferita larga due metri nel ponte. Sotto, il crepaccio scende azzurro, poi blu, poi nero.");
        Su(buco, new Reazione { Azione = AzioneReazione.UsareSu, ConId = tavola.Id, FaSparireId = tavola.Id, ApreUscitaId = passaPonte.Id, Punti = 3,
            Testo = "Spingi l'asse di larice sopra il buco, centimetro per centimetro, finché non poggia sui tronchi dall'altra parte. Ci sali sopra a carponi: " +
                    "scricchiola, ma regge. Il passaggio verso la miniera è aperto." });
        In(ponte, new Reazione { Azione = AzioneReazione.Saltare, Fine = FineReazione.Morte, UnaVolta = false,
            Testo = "Prendi la rincorsa e salti oltre il buco. Per un attimo voli. Poi il vento, che aspettava proprio questo, ti dà una spinta di lato." });
        Dett(imbocco, "santi, statue", "Due santi senza faccia, consumati dal vento. Uno regge un piccone, l'altro una lanterna.");
        Dett(imbocco, "impronte, orme, neve", "Scarponi da montagna e le zampe di un cane grande. Più sotto, già quasi sepolte, impronte più piccole: stivali da città.");

        // =================================================================================================================
        //  LA MINIERA
        // =================================================================================================================
        Scena(galleria, "carrello", "carrello rovesciato rotaie binari",
            "Un carrello di ferro rovesciato su un fianco. Sul bordo è rimasta impigliata una striscia di velluto verde, strappata di fresco.");
        Dett(galleria, "stalattiti, ghiaccio, acqua", "Stalattiti di ghiaccio trasparenti, con dentro bolle d'aria vecchie di un secolo.");
        Dett(galleria, "velluto, striscia", "Velluto verde, da città. La giacca di Bramante era di velluto verde.");
        Dett(bivio, "segni, gallerie", "Segni consumati: un piccone, un'onda, una fiamma. Non sai più leggerli.");
        In(bivio, new Reazione { Azione = AzioneReazione.AscoltareIntorno, DopoId = fiuto.Id, ApreUscitaId = galleriaNord.Id, Punti = 3,
            Testo = "Trattieni il respiro e ascolti. Da una delle gallerie, deformato dall'eco, arriva un abbaio. Poi un altro: Brina! Viene dalla galleria " +
                    "nord, e si ripete ogni volta che il labirinto di cunicoli si divide, come se ti chiamasse. Seguendo la sua voce puoi passare.",
            TestoSeManca = "Ascolti. Il respiro della montagna, il gocciolio del ghiaccio, il tuo cuore. Tre gallerie, nessuna risposta." });
        In(bivio, new Reazione { Azione = AzioneReazione.AscoltareIntorno, UnaVolta = false,
            Testo = "La voce di Brina arriva dalla galleria nord, insistente." });

        Scena(pozzo, "trave", "trave larice carrucola",
            "Una trave di larice gettata sopra il pozzo, nera di vecchiaia ma ancora dura. Al centro c'è una carrucola senza corda.", Genere.Femminile);
        var trave = pozzo.Contenuto.Last();
        var legata = Su(corda, new Reazione { Azione = AzioneReazione.LegareA, ConId = trave.Id, FaSparireId = corda.Id, ApreUscitaId = calaPozzo.Id,
            Testo = "Passi la corda nella carrucola e la leghi alla trave con un nodo da campanaro, poi la lasci cadere nel pozzo. Dal fondo arriva un " +
                    "abbaio e una voce rauca: «ERA ORA!»" });
        Su(trave, new Reazione { Azione = AzioneReazione.LegareA, ConId = corda.Id, FaSparireId = corda.Id, ApreUscitaId = calaPozzo.Id,
            Testo = "Passi la corda nella carrucola e la leghi alla trave con un nodo da campanaro, poi la lasci cadere nel pozzo. Dal fondo arriva un " +
                    "abbaio e una voce rauca: «ERA ORA!»" });
        In(pozzo, new Reazione { Azione = AzioneReazione.AscoltareIntorno, UnaVolta = false,
            Testo = "Dal fondo del pozzo arrivano i guaiti di Brina e, ogni tanto, una voce d'uomo che impreca." });
        pozzo.TestoPrimoIngresso = "Brina è qui, sull'orlo del pozzo, e abbaia verso il basso con tutto il fiato che ha. Quando ti vede scodinzola e torna ad abbaiare, giù.";

        var tobia = new Persona
        {
            Nome = "Tobia", NomeProprio = true, Sinonimi = "campanaro vecchio uomo tobia",
            Descrizione = "Un vecchio piccolo e duro come una radice, con la barba bianca incrostata di ghiaccio e una gamba stesa davanti a sé in un modo " +
                          "che non piace a nessuna gamba. Brina gli si è sdraiata addosso per scaldarlo. È pallidissimo, ma gli occhi ridono.",
            DescrizioneIniziale = "Tobia, il campanaro, è seduto contro la roccia, con Brina sdraiata addosso.",
            Saluto = "«Il cartografo! Credevo che mi mandassero il vescovo.» Tossisce. «La gamba è rotta, non provare a portarmi su: mi tireranno fuori " +
                     "Ugo e i muli, dopo. Prima c'è la campana. Chiedimi quello che ti serve, ma in fretta, che i Salinari non aspettano.»",
            RispostaGenerica = "«Non lo so, e mi fa male la gamba. Chiedimi del battaglio, del ghiaccio, del segnale.»",
        };
        Arg(tobia, "battaglio, campana", "«Stanotte ho sentito un rumore nel campanile. Sono salito: il battaglio non c'era più, e qualcuno aveva gettato " +
            "acqua sulla porta perché gelasse. Ho visto una lanterna andare verso il ponte e l'ho seguita, con Brina. Quel bastardo l'ha portato fin qui. " +
            "L'ho visto trascinarlo sul ghiaccio del lago, di là dalla galleria a est, fino alla grotta dei cristalli. Poi sono caduto.» Si tocca la gamba.", 4);
        Arg(tobia, "bramante, mercante, chi, colpevole, ladro", "«Il mercante, sì. Velluto verde e scarpe da ballo. Non è un mercante: è uno della " +
            "Compagnia della Strada Bassa. Se il passo diventa una trappola, la gente paga il pedaggio a valle. Una campana muta, dodici morti, e l'ospizio " +
            "è finito. Lo sapevo che non era venuto per le stoffe.»", 2);
        Arg(tobia, "ghiaccio, lago, grotta", "«Quel ghiaccio è sottile come un'ostia. Lui pesa poco e l'ha passato. Tu non camminarci: sdraiati e striscia, " +
            "come le lontre, così il peso si spartisce. Lo dicevano anche i minatori: c'è scritto sulla parete della galleria del vento.»", 1);
        Arg(tobia, "segnale, melodia, melodie, salinari, carovana", "«Ogni strada di ritorno ha la sua melodia, tre venti. Dipende da dove si sono persi. " +
            "Me le ricordo tutte con le mani, non con la testa: chiedi a Lisetta, le ho insegnato la filastrocca dei ritorni. E guarda l'affresco: " +
            "ogni vento fa il suo mestiere.»", 1);
        Arg(tobia, "coppiglia", "«Ce l'ha Ugo, la scorta. Senza coppiglia il battaglio vola via al primo colpo e ammazza qualcuno.»");
        Arg(tobia, "brina, cane, cagna", "Tobia affonda le dita nel pelo di Brina. «Lei mi ha trovato. Come sempre. Un giorno le faranno una statua, e io " +
            "mi arrabbierò perché la faranno più bella di me.»");
        Arg(tobia, "gamba, aiuto, uscire, portare", "«Lascia stare la gamba. Ho visto di peggio. Prima la campana, poi il vecchio.»");
        fondoPozzo.Contenuto.Add(tobia);
        fondoPozzo.Punti = 3;
        Dett(fondoPozzo, "lanterna, lanterna quasi spenta", "La lanterna di Tobia. Resta poco olio: ancora un'ora, forse.");
        Dett(fondoPozzo, "corda", "La tua corda, che risale verso la luce dell'orlo.");
        Dett(fondoPozzo, "detriti, neve", "Neve vecchia di cento inverni, sporca di carbone e di guano di pipistrello.");

        Scena(lago, "ghiaccio nero", "ghiaccio lago nero lastra",
            "Ghiaccio nero, sottile: ci vedi attraverso. Sotto, l'acqua scorre veloce. In un punto è scheggiato: due solchi paralleli, come quelli di un " +
            "corpo sdraiato che si è trascinato con i gomiti.");
        In(lago, new Reazione { Azione = AzioneReazione.Personalizzata, Verbo = "striscia, strisciare, striscio", PortaInId = grotta.Id, UnaVolta = false,
            Testo = "Ti sdraii sul ghiaccio, a pancia in giù, con le braccia larghe, e cominci a strisciare. Il ghiaccio geme, si lamenta, scricchiola, ma " +
                    "regge: il tuo peso si spartisce su tutto il corpo. Un metro. Dieci. Il freddo ti entra nelle ossa. Poi, finalmente, sabbia sotto le dita." });
        In(lago, new Reazione { Azione = AzioneReazione.Saltare, Fine = FineReazione.Morte, UnaVolta = false,
            Testo = "Salti sul ghiaccio. Il ghiaccio, molto gentilmente, si apre." });
        In(lago, new Reazione { Azione = AzioneReazione.Nuotare, Fine = FineReazione.Morte, UnaVolta = false,
            Testo = "Rompi il ghiaccio e ti tuffi. L'acqua del lago di sotto non ha mai visto il sole, e non ha nessuna intenzione di farti tornare a vederlo." });

        var solco = Scena(grotta, "sabbia nera", "sabbia nera solco",
            "Sabbia nera e fine. Il solco finisce contro la parete, dove la sabbia è stata ammucchiata in fretta, con le mani, come per seppellire qualcosa.",
            Genere.Femminile);
        grotta.Contenuto.Add(battaglio);
        battaglio.Assente = true;
        Su(solco, new Reazione { Azione = AzioneReazione.Cercare, FaApparireId = battaglio.Id, Punti = 2,
            Testo = "Scavi nella sabbia con le mani. Sotto mezzo braccio di sabbia, le dita toccano metallo freddo: il battaglio della Voce, avvolto in un " +
                    "pezzo di tela cerata con un sigillo: una strada che attraversa un monte. La Compagnia della Strada Bassa." });
        Su(solco, new Reazione { Azione = AzioneReazione.ScavareCon, FaApparireId = battaglio.Id,
            Testo = "Scavi nella sabbia. Sotto mezzo braccio di sabbia, le dita toccano metallo freddo: il battaglio della Voce, avvolto in un " +
                    "pezzo di tela cerata con il sigillo della Compagnia della Strada Bassa." });
        Dett(grotta, "cristalli, quarzo, arcobaleni", "I cristalli rimandano la tua lanterna moltiplicata per mille. Se non fosse per il freddo, resteresti qui per sempre.");

        var scaglia = Ogg("scaglia d'argento", "scaglia argento pepita",
            "Una scaglia d'argento grande come un'unghia, staccata dal filone. Ai frati non serve più; a una carovana senza sale, forse sì.",
            "Nel fango rosso luccica una scaglia d'argento.", Genere.Femminile, punti: 2);
        filone.Contenuto.Add(scaglia);
        Dett(filone, "fango, fango rosso, argilla", "Fango rosso come ruggine: è l'argilla del filone. Ce n'era sugli orli dei pantaloni di Bramante. E qui ci sono le impronte dei suoi stivali da città.");
        Dett(filone, "vena, filone, argento", "Una vena grigia che si perde nella roccia, come una traccia che nessuno sa più seguire.");
        Scena(vento, "parete degli avvertimenti", "parete avvertimenti frase incisioni croci nomi date",
            "Croci, nomi, date, cuori. E, più grande di tutte, una frase incisa a colpi di piccone: «SUL GHIACCIO NERO NON SI CAMMINA: SI STRISCIA, COME " +
            "LA LONTRA. CHI CAMMINA RESTA SOTTO.» Sotto, cinque nomi. Per lo più di gente che aveva camminato, immagini.", Genere.Femminile);
        In(vento, new Reazione { Azione = AzioneReazione.AscoltareIntorno, UnaVolta = false,
            Testo = "Il vento soffia nella galleria come in una canna d'organo: una nota sola, bassissima. La montagna che canta." });

        // =================================================================================================================
        //  IL BATTAGLIO E LA COPPIGLIA; LA CELLA DI BRAMANTE; LE PROVE
        // =================================================================================================================
        Su(ugo, new Reazione { Azione = AzioneReazione.Mostrare, ConId = battaglio.Id, DaAlGiocatoreId = coppiglia.Id, Punti = 2,
            Testo = "Ugo prende il battaglio con tutte e due le mani, come un bambino, e lo rigira alla luce della forgia. «La Voce. L'hai trovato tu?» " +
                    "Prova la coppiglia nel foro, annuisce e te la mette in mano. «È della misura giusta. Infilala e battila fino in fondo, col martello " +
                    "da campanaro. E chi l'ha tolto, fammelo sapere.»" });
        Su(ugo, new Reazione { Azione = AzioneReazione.Dare, ConId = battaglio.Id, DaAlGiocatoreId = coppiglia.Id,
            Testo = "Ugo prova la coppiglia nel foro del battaglio, annuisce e ti rende tutto. «Della misura giusta. Infilala e battila col martello da " +
                    "campanaro. La Voce la monti tu: io soffro di vertigini.»" });
        Su(ugo, new Reazione { Azione = AzioneReazione.Mostrare, ConId = bottiglia.Id, UnaVolta = false,
            Testo = "Ugo diventa color mattone. «Quella... quella non è mia.» Poi sospira. «Chiedimi di stanotte, se proprio vuoi sapere.»" });

        var chiaveBramante = Ogg("chiave lucida", "chiave lucida nuova ottone",
            "Una chiave d'ottone nuova di zecca, ancora lucida. Apre la cella degli ospiti di riguardo.", g: Genere.Femminile, tipo: TipoCosa.Chiave);
        chiaveBramante.Assente = true;
        cucina.Contenuto.Add(chiaveBramante);
        portaBramante.Porta = new Porta { Nome = "porta della cella di riguardo", Genere = Genere.Femminile, ChiusaAChiave = true, ChiaveId = chiaveBramante.Id,
                                          Descrizione = "Una porta di larice con una serratura nuova, lucida, che stona con tutto il resto dell'ospizio." };
        Su(lisetta, new Reazione { Azione = AzioneReazione.Dare, ConId = caramella.Id, DaAlGiocatoreId = chiaveBramante.Id, Punti = 2,
            Testo = "Lisetta scarta la caramella con la reverenza di un sacerdote, se la mette in bocca e sparisce. Torna dopo un minuto, con le guance gonfie " +
                    "e l'aria innocente di un angelo di chiesa, e ti mette in mano una chiave d'ottone lucida. «Era nel panciotto. Lui non se n'è accorto. " +
                    "Quelli di città non si accorgono mai di niente.»" });
        var filastrocca = Su(lisetta, new Reazione { Azione = AzioneReazione.Dare, ConId = bambola.Id, Punti = 4,
            Testo = "«ROSINA!» Lisetta stringe la bambola così forte che le schizza fuori un bottone. Poi, tutta seria, si mette in piedi e canta, " +
                    "battendo il tempo con il piede:\n\n«Dalla Forcella torna chi sente: Grecale, Levante e poi Ponente.\nDal Lago Bianco torna chi canta: " +
                    "Ponente, Maestrale, poi Libeccio che schianta.\nDal Lago Nero torna chi sa: prima chi gela, poi chi scalda, poi chi spazza via.»\n\n" +
                    "Si inchina. «Tobia dice che l'ultima strofa è la più difficile, perché i nomi non ci sono. Bisogna sapere chi fa cosa.»" });
        Su(lisetta, new Reazione { Azione = AzioneReazione.Mostrare, ConId = bambola.Id, UnaVolta = false,
            Testo = "Lisetta allunga le mani. «Dammela! È mia!»" });
        Arg(lisetta, "lago nero, strofa, ultima strofa", "«Dal Lago Nero torna chi sa: prima chi gela, poi chi scalda, poi chi spazza via. I nomi sono " +
            "nell'affresco, in cappella. Io lo so a memoria, ma non te lo dico, perché Tobia dice che bisogna capirlo da soli.»");

        var valigia = new Cosa { Tipo = TipoCosa.Contenitore, Nome = "valigia", Genere = Genere.Femminile, Contenitore = true, Apribile = true, Fissa = true,
                                 Sinonimi = "valigia baule cuoio", Descrizione = "Una valigia di cuoio buono, con le fibbie d'argento. Pesante.",
                                 TestoFissa = "Non è tua, e non hai nessuna intenzione di portartela dietro nella bufera." };
        var lettera = Ogg("lettera della Compagnia", "lettera compagnia sigillo foglio",
            "Una lettera su carta pesante, con il sigillo di una strada che attraversa un monte: «Al nostro agente B. O. — L'inaugurazione della Strada Bassa " +
            "è fissata per la primavera. Il consiglio confida che per allora il Passo del Vento Bianco abbia acquistato la reputazione che merita. " +
            "Un incidente grave, durante l'inverno, sarebbe provvidenziale. I mezzi sono a vostra discrezione. Il compenso, come convenuto, è di " +
            "mille scudi.»", g: Genere.Femminile, punti: 4, tipo: TipoCosa.Scritto);
        var pagina = Ogg("pagina strappata", "pagina strappata foglio segnali",
            "Una pagina strappata dal Libro dei segnali dell'ospizio: «Melodie dei ritorni. Forcella: Grecale, Levante, Ponente. Lago Bianco: Ponente, " +
            "Maestrale, Libeccio. Lago Nero: Tramontana, Scirocco, Maestrale.» Qualcuno l'ha strappata perché nessuno potesse consultarla.",
            g: Genere.Femminile, punti: 3, tipo: TipoCosa.Scritto);
        valigia.Contenuto.Add(lettera);
        valigia.Contenuto.Add(pagina);
        cellaBramante.Contenuto.Add(valigia);
        Scena(cellaBramante, "stivali", "stivali stivali da città scarpe",
            "Stivali da città, di capretto fine, rovinati: il cuoio è macchiato di un fango rosso come la ruggine, e le suole sono ancora umide.", plurale: true);
        Dett(cellaBramante, "letto, baldacchino, braciere", "Il letto è fatto con cura maniacale. Il braciere è tiepido: chi dorme qui stanotte non ha dormito.");

        Su(nerina, new Reazione { Azione = AzioneReazione.Mostrare, ConId = lettera.Id, FaSparireId = bramante.Id, Punti = 5,
            Testo = "Nerina legge la lettera una volta, poi un'altra. Diventa bianca, poi rossa. Senza una parola attraversa la sala, afferra Bramante per il " +
                    "bavero e lo solleva dalla sedia come un sacco di farina. «Mille scudi» dice. «Dodici persone e un vecchio, per mille scudi.» Ugo, " +
                    "chiamato a gran voce, arriva con le mani nere di forgia. Bramante prova a sorridere, poi a pagare, poi a urlare. Lo chiudono in " +
                    "cantina, tra le botti, a riflettere sul progresso." });
        Su(nerina, new Reazione { Azione = AzioneReazione.Mostrare, ConId = battaglio.Id, UnaVolta = false,
            Testo = "«Il battaglio!» Nerina ti stringe il braccio. «Corri al campanile. Che cosa aspetti?»" });
        Su(nerina, new Reazione { Azione = AzioneReazione.Mostrare, ConId = bottiglia.Id, UnaVolta = false,
            Testo = "Nerina guarda la bottiglia, poi la porta della fucina, e sospira. «Lo so. Lo so da anni. Non è questo il momento.»" });
        Su(anselmo, new Reazione { Azione = AzioneReazione.Mostrare, ConId = lettera.Id, UnaVolta = false,
            Testo = "Fra' Anselmo legge, si toglie gli occhiali e si stropiccia gli occhi. «Un incidente provvidenziale.» Lo ripete piano. «Portatela a Nerina. " +
                    "Io scriverò al vescovo. E il vescovo scriverà a qualcuno che scrive alla Compagnia. Ci vorrà un anno. Nerina ci metterà un minuto.»" });
        Su(bramante, new Reazione { Azione = AzioneReazione.Mostrare, ConId = lettera.Id, UnaVolta = false,
            Testo = "Bramante impallidisce, poi si ricompone. «Un falso. Chiunque può scrivere una lettera.» Ma le mani gli tremano sul libretto dei conti." });
        Su(bramante, new Reazione { Azione = AzioneReazione.Mostrare, ConId = battaglio.Id, UnaVolta = false,
            Testo = "Bramante guarda il battaglio, poi te. Abbassa la voce. «Siamo persone ragionevoli. Lasciatelo a me, e nella mia borsa ci sono " +
                    "duecento scudi per voi. Nessuno saprà niente. La strada nuova ha bisogno di uomini svegli.» (DARE il battaglio a Bramante è una " +
                    "scelta che non si potrà disfare.)" });
        Su(bramante, new Reazione { Azione = AzioneReazione.Dare, ConId = battaglio.Id, Fine = FineReazione.Morte,
            Testo = "Bramante prende il battaglio e ti stringe la mano. «Saggio. Molto saggio.» Ti accompagna sul cortile, per mostrarti la borsa, lontano " +
                    "da occhi indiscreti. La bufera ruggisce. Non vedi il bastone animato che sfila dalla manica. Senti solo un colpo alla nuca, e poi " +
                    "la neve, che ti accoglie morbida come un letto. All'alba, dicono, un cartografo uscito di notte si è perso nella tormenta. " +
                    "Succede. Il passo è pericoloso." });
        Su(bramante, new Reazione { Azione = AzioneReazione.Attaccare, UnaVolta = false,
            Testo = "Stai per mettergli le mani addosso, poi ti fermi: senza prove, sei solo un forestiero che aggredisce un ospite. Trova le prove." });

        return a;
    }
}
