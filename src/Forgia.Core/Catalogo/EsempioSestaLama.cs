using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

public static partial class Esempi
{
    // Codice Inform riutilizzato: arma magica (+1) e frammento di drago che rinforza chi lo usa
    private const string ArmaMagica = "importante 1 has infusa";
    private const string FrammentoUsa =
        "usa [; remove self; p_maxhp = p_maxhp + 6; p_hp = p_hp + 6; " +
        "\"Stringi il cristallo nel pugno. La luce dorata di Siberys ti scorre nelle vene come miele caldo, poi la pietra diventa polvere. (+6 punti ferita massimi.)\"; ]";

    /// <summary>
    /// «La Sesta Lama»: una storia di vendetta a Sharn (Eberron) in ventisei stanze, dal 1° al 6° livello.
    /// È l'esempio che usa tutte le possibilità dell'editor: dialoghi, negozi, enigmi, trappole, fulcri, evocazioni e codice Inform.
    /// </summary>
    public static Avventura SestaLama()
    {
        var a = new Avventura
        {
            Titolo = "La Sesta Lama",
            Sottotitolo = "Una storia di vendetta a Sharn, la Città delle Torri",
            Autore = "Forgia",
            Introduzione =
                "Sharn, Città delle Torri. Anno 998. L'Ultima Guerra è finita da due anni, ma nessuno ha ancora imparato a vivere in pace.\n\n" +
                "Eravate in sei. Vi chiamavano le Sei Lame. C'eri tu, e c'erano Varg, il morfico che rideva nelle risse; Fratello Osric, che pregava la Fiamma Argentea " +
                "per tutti voi; Bastione, il forgiato che ti portò in spalla per tre giorni nella Landa Gemente; Ilyana ir'Soren, che pagava i conti; e Kessa, la cangiante, " +
                "che non aveva mai due volte la stessa faccia.\n\n" +
                "Tra le nebbie grigie di Cyre, la nazione morta in un giorno solo, trovaste il Cuore: un cristallo grande come un pugno, in cui sussurrano le voci " +
                "di chi è scomparso quel giorno. Tu volevi riportarlo ai profughi di Cyre. Gli altri avevano già un compratore.\n\n" +
                "Ti svegliasti con un pugnale insanguinato in mano, accanto al cadavere di un nobile del Casato Cannith. Cinque testimoni giurarono di averti visto colpire. " +
                "Li conoscevi tutti per nome.",
            TestoInizio =
                "La Guardia ti ha tolto tutto: armi, monete, perfino gli stivali buoni. Da trentun giorni conti le gocce che cadono dal soffitto. " +
                "All'alba del trentaduesimo ti impiccheranno.\n\nStanotte, però, nella scodella della zuppa c'era un biglietto: «La pietra sotto la branda. Un'amica.»",
            Epilogo =
                "Il volto di Kessa si scioglie come cera: il tuo, poi quello di Maelin, poi cento altri, e infine uno solo, pallido e senza lineamenti. Il suo. Forse non l'aveva mai mostrato a nessuno.\n\n" +
                "Raccogli il Cuore di Cyre. È caldo. Le voci che lo abitano tacciono per un istante, poi una, piccola, di bambina, dice: «Grazie.»\n\n" +
                "Sotto di te Sharn accende le sue mille finestre. Da qualche parte, nei quartieri bassi, i profughi di Cyre aspettano da quattro anni notizie dei loro morti. " +
                "Ora hai qualcosa da portare loro. Cinque nomi sono cancellati dalla lista. Rimane il sesto: il tuo. E, per la prima volta da trentadue giorni, non ti fa male pronunciarlo.\n\n" +
                "Le Sei Lame non esistono più. Ma la sesta taglia ancora.\n\n" +
                "(Avventura amatoriale non ufficiale, gratuita, nello spirito della Fan Content Policy di Wizards of the Coast; non è approvata né sostenuta da Wizards. Eberron e i suoi luoghi sono proprietà di Wizards of the Coast LLC.)",
            Avanzamento = Avanzamento.Tappe,
        };

        // ===================================================================================================
        //  STANZE
        // ===================================================================================================

        // --- Atto I: la prigione ---
        var cella = Stanza(a, "Cella numero sei", 180, 500,
            "Tre passi per due di pietra umida, nelle viscere della Guarnigione di Veglia del Pugnale. Una branda marcia è incatenata al muro. Dalla grata filtra la luce malata di una lanterna magica a fiamma fredda, " +
            "che non scalda e non si spegne mai. Sulla parete ci sono trentuno tacche: le hai incise tu. La porta della cella è a est.");
        Dettaglio(cella, "branda, letto, paglia", "Assi marce e paglia che si muove da sola. Sotto, una pietra del pavimento sembra più chiara delle altre. (Prova a TIRARE LA PIETRA.)");
        Dettaglio(cella, "tacche, parete, muro, incisioni", "Trentuno tacche. Sotto, cinque nomi graffiati con le unghie: VARG. OSRIC. BASTIONE. ILYANA. KESSA.");
        Dettaglio(cella, "lanterna, luce, grata, fiamma", "Fuoco freddo: un incantesimo da due soldi che illumina mezza Sharn. Brucerà ancora quando di te non resterà nemmeno il nome.");

        var corridoio = Stanza(a, "Corridoio delle celle", 420, 500,
            "Un corridoio basso, scavato nella roccia su cui poggia la città. Migliaia di tonnellate di torri gravano sopra la tua testa, e nel silenzio le senti scricchiolare. " +
            "Oltre le sbarre di una cella brillano due occhi vispi. A ovest c'è la tua cella; a est, un arco porta al posto di guardia.");
        corridoio.UsciteBloccate = "su: Le scale salgono dritte alla caserma: duecento guardie che sognano la tua taglia. Non di là.";
        Dettaglio(corridoio, "sbarre, celle", "Sbarre di ferro benedetto dal Casato Kundarak. I nani della custodia non fanno le cose a metà.");
        Dettaglio(corridoio, "scale, scala", "Portano su, alla caserma. Cattiva idea.");

        var posto = Stanza(a, "Posto di guardia", 660, 500,
            "Una stanza soffocante che puzza di birra e di olio per armature. Un tavolo è coperto di carte da gioco; contro la parete c'è un grosso armadio di ferro con un'etichetta: SEQUESTRI. " +
            "Una grata nel pavimento scende verso un rumore d'acqua.");
        posto.IndizioCd = 8; posto.IndizioTesto = "Il sergente ha il sonno leggero: se fai in fretta non si accorgerà di te, ma non potrai restare qui a lungo.";
        posto.UscitaSorvegliata = Direzione.Giu; posto.CdSorvegliata = 8;
        posto.CodiceAggiuntivo = "on_wake [ s; if (s == 0) print \"^Il sergente grugnisce, apre un occhio, poi tutti e due. ~Ma che... EVASIONE!~^\"; ]";
        Dettaglio(posto, "tavolo, carte", "Una mano di Conquista lasciata a metà. Chiunque giocasse il Re di Galifar stava perdendo. Come sempre.");

        var cisterna = Stanza(a, "Cisterna sotterranea", 660, 700,
            "L'acqua nera ti arriva alle caviglie. Sharn non seppellisce le sue vergogne: le lascia scorrere in basso, e qui sotto c'è tutto ciò che la città ha voluto dimenticare. Sul muro, un antico mosaico raffigura tre draghi; " +
            "sotto ciascuno c'è una ruota di bronzo: la ruota di Siberys, la ruota di Eberron e la ruota di Khyber. In un angolo gorgoglia un pozzetto. A est, una saracinesca grande come un portone sbarra il canale.", buia: true);
        cisterna.TestoPrimoIngresso = "Qualcosa di grasso e peloso si tuffa al tuo passaggio. Poi torna indietro.";
        cisterna.EnigmaChiusa = "La saracinesca è di bronzo massiccio. Le tre ruote del mosaico devono comandarla.";
        cisterna.EnigmaRisolto = "I tre draghi del mosaico si illuminano: oro in alto, verde al centro, viola in fondo. Con un gemito di secoli la saracinesca si solleva, e un fiume d'aria fresca ti investe il viso.";
        cisterna.EnigmaErrore = "Le ruote girano all'indietro da sole con uno stridio e tutto torna com'era.";
        cisterna.EnigmaDopo = "La saracinesca è sollevata.";
        Dettaglio(cisterna, "mosaico, draghi, drago", "Siberys, il drago lassù, il cui corpo spezzato è l'anello dorato del cielo. Eberron, il drago quaggiù, che avvolse il mondo con le sue spire. Khyber, il drago di sotto, imprigionato nel buio. Ogni bambino conosce la storia: prima c'era chi splende, poi chi sostiene, infine chi divora.");
        Dettaglio(cisterna, "saracinesca, acqua, canale", "Oltre la saracinesca senti il brusio di un mercato. La libertà odora di cavolo bollito.");

        // --- Atto II: Dura Inferiore ---
        var mercato = Stanza(a, "Mercato dei Topi", 900, 700,
            "Dura Inferiore, il fondo della Città delle Torri. Sopra di te le guglie salgono per un miglio, legate da ponti sottili come fili di ragno, finché il cielo non è che una crepa luminosa. Quaggiù non piove mai: gocciola. " +
            "Goblin, orchi e forgiati senza lavoro si accalcano tra bancarelle di funghi fritti e armi rimaste dalla guerra.\n\nA nord c'è la casa di guarigione; a est la bottega di Nona Vite; a sud l'insegna del Dente Rotto; a nord-est si sale alla Città dei Morti; " +
            "a sud-est un montacarichi cala negli Ingranaggi. Una scala scende alla Fossa, un'altra sale alla stazione delle carrozze volanti.");
        mercato.TestoPrimoIngresso = "Emergi da un tombino tra le gambe di un troll che vende ombrelli. Nessuno ti degna di uno sguardo: a Dura Inferiore gli evasi sono una clientela come un'altra.\n\n" +
            "Ti guardi le mani. Tremano. Non di freddo. Cinque nomi.";
        mercato.SaleDiLivello = LivelloStanza.AllArrivo;
        Dettaglio(mercato, "torri, guglie, ponti, cielo", "Lassù, oltre le nubi, brilla Volta del Cielo: palazzi che galleggiano sopra le torri, tenuti su dalla magia e dall'arroganza. Ilyana abita là.");
        Dettaglio(mercato, "bancarelle, bancarella, funghi, folla, goblin, orchi, forgiati", "Si vende di tutto: funghi, amuleti contro le nebbie della Landa Gemente, pezzi di forgiato. Alcuni dei forgiati in fila li guardano in silenzio.");
        Dettaglio(mercato, "troll, ombrelli", "«Ombrello? Ripara da quello che buttano giù dai piani alti.» Un affare, per chi vive quaggiù.");

        var guarigione = Stanza(a, "Casa di guarigione", 900, 500,
            "Una stanza calda che profuma di erbe e lenzuola pulite. Il grifone del Casato Jorasco è dipinto sopra la porta, un po' storto. Due letti, un braciere e mazzi di radici appesi alle travi.", sicura: true);
        Dettaglio(guarigione, "grifone, insegna, simbolo", "Il grifone di Jorasco. La vernice è fresca: lo stemma è stato dipinto da poco.");
        Dettaglio(guarigione, "letti, letto, coperta, braciere", "Il letto più vicino al braciere è preparato. Sembra che ti aspettassero.");

        var taverna = Stanza(a, "Taverna del Dente Rotto", 900, 900,
            "Il soffitto è la chiglia rovesciata di un'aeronave precipitata durante la guerra; i tavoli sono le sue porte. Si beve in silenzio, si paga in anticipo e si muore fuori. Dietro il bancone, una goblin con una benda di seta asciuga sempre lo stesso boccale.");
        Dettaglio(taverna, "soffitto, chiglia, aeronave", "Si legge ancora il nome sulla fiancata: GLORIA DI GALIFAR. È caduta su un mulino.");
        Dettaglio(taverna, "tavoli, bancone, boccale", "Sul bancone qualcuno ha inciso: QUI FINÌ LA GUERRA. NESSUNO CI HA AVVISATI.");

        var bottega = Stanza(a, "Bottega di Nona Vite", 1140, 700,
            "Scaffali fino al soffitto: elmi ammaccati, orologi che battono ore di altri piani, una mano di forgiato che saluta chi entra. Al banco, sotto una lente d'ingrandimento più grande di lei, lavora una gnoma dai capelli verde rame.");
        Dettaglio(bottega, "scaffali, orologi, elmi", "Ogni pezzo ha un cartellino scritto minuscolo. Su uno leggi: «Quasi sicuro.»");
        Dettaglio(bottega, "mano, dita", "La mano di forgiato ti saluta. Poi, vedendo che la fissi, si copre pudicamente con uno straccio.");

        // --- La Fossa ---
        var anticamera = Stanza(a, "Anticamera della Fossa", 660, 960,
            "Una scala di ferro scende in un vestibolo tappezzato di manifesti strappati. Su tutti lo stesso volto ferino e lo stesso nome: ZANNA ROSSA, CENTO VITTORIE. Il pavimento trema al ritmo di una folla invisibile. A sud, un cancello dà sull'arena.");
        Dettaglio(anticamera, "manifesti, manifesto, volto", "Varg. Ti insegnò a combattere sporco, in una trincea del Thrane. «Se combatti pulito, muori pulito.» Sorride, nel ritratto.");

        var fossa = Stanza(a, "La Fossa", 660, 1140,
            "Un cratere di sabbia nera sotto una cupola di ferro. Attorno, centinaia di scommettitori urlano da gradinate fatte con rottami di torri crollate. Sulla sabbia restano i segni di chi ha perso. A ovest si apre la tana dei gladiatori; a nord, l'uscita.");
        fossa.TestoPrimoIngresso = "La folla ammutolisce. Un uomo enorme, coperto di cicatrici e di pelo rossiccio, smette di salutare il pubblico e ti fissa. Il suo sorriso si spegne piano, come una candela.";
        fossa.TestoSuperata = "La folla esplode. Non sanno chi sei. Non gli importa. Gridano un nome nuovo: «LAMA! LAMA! LAMA!»";
        Dettaglio(fossa, "sabbia, segni, sangue", "Sabbia vulcanica di Xen'drik, dicono. Ha il vantaggio che il sangue non si vede.");
        Dettaglio(fossa, "folla, gradinate, scommettitori", "Nessuno ha scommesso su di te. Peccato per loro.");

        var tana = Stanza(a, "Tana di Varg", 420, 1140,
            "Una stanza scavata nella roccia: pelli ammucchiate, bottiglie vuote e cento tacche alla parete. Sai cosa si prova a contare. Su un tavolo c'è una pergamena macchiata di vino; in fondo, un baule con una testa di lupo.");
        Dettaglio(tana, "pelli, bottiglie, tacche", "Cento tacche, una per vittoria. Più in basso, da sola, una centunesima, cancellata con furia. Accanto c'è il tuo nome.");

        // --- Città dei Morti ---
        var viale = Stanza(a, "Viale dei sepolcri", 1160, 500,
            "Sul crinale sopra la città il vento odora di cipresso e di pioggia. La Città dei Morti di Sharn allinea i suoi sepolcri fino all'orizzonte: cripte grandi come palazzi per chi poté pagarle, buche senza nome per la guerra. In alto brilla l'Anello di Siberys, una falce d'oro da un capo all'altro del cielo. " +
            "A nord, il mausoleo della famiglia Halden; a est, una cappella dal tetto sfondato.");
        Dettaglio(viale, "anello, cielo, stelle", "L'Anello di Siberys. Dicono che sia tutto ciò che resta di un drago che perse una lite di famiglia.");
        Dettaglio(viale, "sepolcri, tombe, cipressi", "Su una lapide piccola e nuova leggi: «Dalian d'Cannith. Ucciso da un amico.» È l'uomo che ti accusano di aver ammazzato. Qualcuno ha scelto le parole con molta cura.");

        var cappella = Stanza(a, "Cappella della Fiamma Spenta", 1400, 500,
            "Era una cappella della Fiamma Argentea. Il braciere d'argento al centro è freddo, e sull'altare qualcuno ha rovesciato cera nera. Dietro l'altare si intravede un reliquiario. Tra le panche spezzate cresce l'erba.");
        Dettaglio(cappella, "braciere, cenere", "La Fiamma che qui ardeva da duecento anni si è spenta la notte del tuo arresto. Osric era di turno.");
        Dettaglio(cappella, "panche, erba, cera", "La cera nera forma un disegno: una goccia di sangue con dentro un teschio di drago. Il Sangue di Vol.");

        var galleria = Stanza(a, "Galleria delle ossa", 1160, 300,
            "Una lunga galleria fredda. Ai lati, in piedi nelle nicchie, gli antenati degli Halden aspettano in armatura. Le loro orbite seguono la tua luce. Almeno, speri che sia la luce a muoversi. A nord, un bagliore rosso.", buia: true);
        galleria.IndizioCd = 12; galleria.IndizioTesto = "La polvere attorno ai piedi di due degli antenati è stata smossa. Di recente. Da loro.";
        galleria.UscitaSorvegliata = Direzione.Nord; galleria.CdSorvegliata = 12;
        galleria.CodiceAggiuntivo = "on_wake [ s; if (s == 0) print \"^Un cigolio di maglia arrugginita. Due antenati scendono dalle nicchie con la lentezza di chi ha l'eternità davanti.^\"; ]";
        Dettaglio(galleria, "nicchie, nicchia, orbite, armature", "Generali, vescovi, eroi. Osric ne parlava con orgoglio. Ora li usa come cani da guardia.");

        var cripta = Stanza(a, "Cripta degli Halden", 1160, 100,
            "Una sala rotonda di marmo nero, illuminata da lampade piene di sangue. Al centro pulsa un grande cristallo scuro, piantato nel pavimento come un cuore di Khyber; i suoi capillari di luce violacea corrono fino alle tombe aperte.");
        cripta.TestoPrimoIngresso = "Un uomo in abiti talari sta inginocchiato di spalle. «Ti ho visto in sogno ogni notte» dice Fratello Osric, senza voltarsi. «Pensavo fosse rimorso. Invece era una profezia.»";
        cripta.TestoSuperata = "Le lampade si spengono una dopo l'altra. Per un istante, in fondo alla cripta, ti sembra di vedere una fiammella d'argento.";
        Dettaglio(cripta, "lampade, sangue, tombe", "Sangue vero. Molto. Quello di Osric: ha le braccia fasciate fino ai gomiti.");

        // --- Ingranaggi ---
        var gola = Stanza(a, "Gola degli Ingranaggi", 1160, 900,
            "Il montacarichi scende per un tempo interminabile, finché l'aria sa di ferro e di zolfo. Gli Ingranaggi: le viscere di fuoco su cui Sharn digerisce se stessa. Fiumi di lava domata alimentano fonderie grandi come quartieri. A sud una porta circolare porta il martello del Casato Cannith; a est si apre un vecchio deposito.");
        gola.EnigmaChiusa = "La porta circolare non ha maniglia né serratura, solo un'orbita vuota al centro. Il forgiato che le sta accanto ti osserva.";
        gola.EnigmaDopo = "La porta circolare è aperta, e ne esce un respiro rovente.";
        Dettaglio(gola, "lava, fiumi, fuoco", "Elementali del fuoco legati nella roccia, secoli fa. Ogni tanto un volto di fiamma affiora e ti guarda con odio.");
        Dettaglio(gola, "porta, orbita", "Al centro c'è un incavo rotondo, della misura di un cristallo di Khyber.");

        var fonderia = Stanza(a, "Fonderia muta", 1160, 1080,
            "Una cattedrale di ferro spento. Catene alte come torri pendono immobili sopra una grande macchina: il mantice, la caldaia, la valvola e il maglio. Su una targa d'ottone c'è un'iscrizione. A sud, un portone di bronzo alto dieci metri.");
        fonderia.EnigmaChiusa = "Il portone pesa quanto una torre: solo la macchina può muoverlo.";
        fonderia.EnigmaRisolto = "Il mantice soffia, il fuoco ruggisce, il vapore fischia e il maglio cala. UNO. Il colpo ti fa tremare i denti. Il portone di bronzo si apre come una palpebra.";
        fonderia.EnigmaErrore = "La macchina tossisce, sbuffa fuliggine e si ferma. Dovrai ricominciare da capo.";
        fonderia.EnigmaDopo = "La macchina respira, e il portone a sud è spalancato.";
        Dettaglio(fonderia, "catene, catena, macchina", "Tutto spento da anni. Dopo il Trattato di Fortetrono nessuno può più fabbricare forgiati. Ufficialmente.");

        var deposito = Stanza(a, "Deposito dei dimenticati", 1400, 900,
            "File di forgiati dismessi, seduti spalla a spalla contro il muro con la testa china, come reclute che aspettano il treno. A ognuno hanno tolto qualcosa: un braccio, il petto, il nome. In fondo c'è una cassa con il sigillo del Casato Cannith.", buia: true);
        deposito.IndizioCd = 11; deposito.IndizioTesto = "Uno dei forgiati non ha polvere sulle spalle.";
        deposito.CodiceAggiuntivo = "on_wake [ s; if (s == 0) print \"^Due occhi azzurri si accendono nel buio. ~Conflitto... in corso?~ chiede una voce arrugginita. Il forgiato si alza. Per lui la guerra non è mai finita.^\"; ]";
        Dettaglio(deposito, "file, dismessi, teste, muro", "Li costruirono per una guerra e poi li congedarono con una stretta di mano. Molti non avevano più la mano.");

        var forgia = Stanza(a, "Forgia di Cenere Nera", 1160, 1260,
            "Il cuore proibito degli Ingranaggi: una forgia della creazione, abbastanza grande da partorire un esercito. Sagome di forgiati mai nati pendono dai ganci come abiti in un armadio. L'aria trema davanti alla bocca del fuoco.");
        forgia.TestoSuperata = "La forgia, senza chi la custodisce, comincia a raffreddarsi. I mai nati resteranno tali.";
        Dettaglio(forgia, "sagome, ganci, stampi", "Stampi di dita, di volti. Uno ha il tuo profilo: lo aveva scolpito lui, per ricordarsi di te.");

        // --- In alto ---
        var stazione = Stanza(a, "Stazione delle carrozze", 1700, 700,
            "Una piattaforma di vento a mezzo miglio da terra. Tra le torri sfrecciano le carrozze volanti, barche eleganti senza acqua sotto, e in lontananza il treno folgore entra ad Approdo di Tavick in una corona di scintille. All'ormeggio dondola una vecchia carrozza scrostata.");
        stazione.EnigmaChiusa = "Tra te e Volta del Cielo c'è solo aria. Tanta. Ti serve una carrozza.";
        stazione.EnigmaDopo = "La carrozza di Zim ronza, pronta a partire verso est.";
        Dettaglio(stazione, "carrozza, barca, ormeggio", "La ZIA PINA, dice la scritta sulla prua. Dove dovrebbe esserci il nucleo elementale c'è un buco con dentro un nido di piccioni.");
        Dettaglio(stazione, "treno, folgore, torri, vento", "Il treno folgore corre su una fila di pietre, senza toccarle. Un elementale dell'aria lo trascina urlando. I passeggeri lo chiamano progresso.");

        var nubi = Stanza(a, "Viale delle Nubi", 1940, 700,
            "Volta del Cielo. La strada è di marmo bianco e galleggia nel nulla. Siepi di rose gelate, musica d'arpa, gente bellissima che finge di non vedere le tue cicatrici. Sotto, molto sotto, le nubi nascondono tutto ciò che è brutto: cioè la città. A nord la villa degli ir'Soren; a sud, una torre d'attracco del Casato Lyrandar.");
        Dettaglio(nubi, "siepi, rose, marmo", "Le rose non appassiscono: un artefice le visita ogni notte. Costa quanto un anno di cibo per Dura Inferiore.");
        Dettaglio(nubi, "gente, musica, nobili", "Una dama si porta un fazzoletto profumato al naso. Le sorridi. Cambia strada.");

        var giardino = Stanza(a, "Giardino dei Simboli", 1940, 500,
            "Un giardino pensile silenzioso. Davanti alla villa si alza un cancello di vetro, e nel vetro sono incastonati cinque simboli d'argento: la fiamma, la maschera, la zanna, la stella e il martello. Sotto, una scritta elegante: «Chi mi conosce sa in quale ordine nacque la nostra leggenda.»");
        giardino.EnigmaChiusa = "Il cancello di vetro non si scalfisce nemmeno. I cinque simboli attendono.";
        giardino.EnigmaRisolto = "I cinque simboli si accendono insieme. Al centro del cancello ne appare un sesto, una spada, incrinata da parte a parte. La tua. Poi il vetro si scioglie in nebbia.";
        giardino.EnigmaErrore = "Un rintocco di cristallo, quasi una risata. I simboli si spengono.";
        giardino.EnigmaDopo = "Del cancello non resta che un velo di nebbia.";
        Dettaglio(giardino, "cancello, vetro, scritta, simboli, simbolo", "Cinque simboli per cinque Lame: la maschera di Kessa, la stella di Ilyana, il martello di Bastione, la zanna di Varg, la fiamma di Osric. Il tuo non c'è. L'ordine... lo scriveste nero su bianco, il giorno del patto.");

        var salone = Stanza(a, "Salone di Ilyana", 1940, 300,
            "Una sala da ballo senza soffitto, aperta sull'Anello di Siberys. Cento candele galleggiano nell'aria. Su un cavalletto c'è un ritratto: le Sei Lame, il giorno della prima vittoria. La tua figura è stata coperta con una mano di nero. A est c'è la porta di uno studio.");
        salone.TestoPrimoIngresso = "Ilyana ir'Soren posa il calice. Ha lo stesso vestito del ritratto. «Finalmente. Ho fatto aggiungere un posto a tavola.» Schiocca le dita, e una spada si stacca dalla parete.";
        salone.TestoSuperata = "Le candele cadono tutte insieme, come stelle stanche. Nel silenzio, da est, senti il ticchettio di un orologio.";
        Dettaglio(salone, "ritratto, quadro, cavalletto", "Sotto la vernice nera si intravede ancora il tuo sorriso. Eri felice, quel giorno. Guardavi loro.");
        Dettaglio(salone, "candele, anello", "Se fosse una notte qualsiasi, sarebbe bellissimo.");

        var studio = Stanza(a, "Studio privato", 2180, 300,
            "Una stanzetta foderata di libri. Una scrivania di legno livido di Karrnath, una cassaforte aperta e vuota, uno scrigno di madreperla. Sulla scrivania c'è una lettera.");
        Dettaglio(studio, "cassaforte, libri", "La cassaforte è vuota. Sul velluto c'è l'impronta di qualcosa grande come un pugno: il Cuore era qui.");

        // --- Finale ---
        var torre = Stanza(a, "Torre d'attracco", 1940, 900,
            "L'ultima torre, la più alta. Il temporale ti colpisce come uno schiaffo. Alla fine della passerella, a est, freme un'aeronave del Casato Lyrandar: uno scafo snello stretto in un anello di fuoco vivo, l'elementale che la spinge nel cielo. Sulla prua, in lettere d'oro: PROMESSA.");
        torre.TestoSuperata = "La passerella è libera. L'anello di fuoco gira più in fretta: stanno per salpare.";
        Dettaglio(torre, "aeronave, anello, scafo, fuoco", "L'elementale ruggisce nella sua prigione ad anello. Sai esattamente come si sente.");

        var ponte = Stanza(a, "Ponte della Promessa", 2180, 900,
            "L'aeronave si stacca dalla torre e Sharn sprofonda sotto di te, una foresta di pietra e di luci. La pioggia evapora contro l'anello di fuoco in nuvole di vapore. Non c'è più nessun posto dove andare. Per nessuno dei due.");
        ponte.TestoPrimoIngresso = "Appoggiata al parapetto c'è Maelin, la guaritrice, con il Cuore di Cyre in grembo. «Quanto ci hai messo» dice. Poi il suo volto scorre come acqua, e davanti a te ci sei tu: le tue cicatrici, i tuoi occhi, il tuo sorriso del ritratto.";
        Dettaglio(ponte, "cuore, cristallo", "Pulsa piano tra le sue mani. Le voci di Cyre sussurrano un nome. Il tuo.");
        Dettaglio(ponte, "parapetto, pioggia, sharn", "Un miglio di vuoto. A Sharn lo chiamano «il lungo addio».");
        a.StanzaInizialeId = cella.Id;

        // ===================================================================================================
        //  USCITE
        // ===================================================================================================
        var portaCella = Collega(a, cella, Direzione.Est, corridoio);
        Collega(a, corridoio, Direzione.Est, posto);
        Collega(a, posto, Direzione.Giu, cisterna);
        var saracinesca = Collega(a, cisterna, Direzione.Est, mercato);
        Collega(a, mercato, Direzione.Nord, guarigione);
        Collega(a, mercato, Direzione.Sud, taverna);
        Collega(a, mercato, Direzione.Est, bottega);
        Collega(a, mercato, Direzione.Giu, anticamera);
        Collega(a, anticamera, Direzione.Sud, fossa);
        Collega(a, fossa, Direzione.Ovest, tana);
        Collega(a, mercato, Direzione.NordEst, viale);
        Collega(a, viale, Direzione.Est, cappella);
        var portaMausoleo = Collega(a, viale, Direzione.Nord, galleria);
        Collega(a, galleria, Direzione.Nord, cripta);
        Collega(a, mercato, Direzione.SudEst, gola);
        Collega(a, gola, Direzione.Est, deposito);
        var portaGola = Collega(a, gola, Direzione.Sud, fonderia);
        var portone = Collega(a, fonderia, Direzione.Sud, forgia);
        Collega(a, mercato, Direzione.Su, stazione);
        var rotta = Collega(a, stazione, Direzione.Est, nubi);
        Collega(a, nubi, Direzione.Nord, giardino);
        var cancello = Collega(a, giardino, Direzione.Nord, salone);
        Collega(a, salone, Direzione.Est, studio);
        var portaTorre = Collega(a, nubi, Direzione.Sud, torre);
        Collega(a, torre, Direzione.Est, ponte);
        cisterna.EnigmaUscitaId = saracinesca.Id;
        gola.EnigmaUscitaId = portaGola.Id;
        fonderia.EnigmaUscitaId = portone.Id;
        stazione.EnigmaUscitaId = rotta.Id;
        giardino.EnigmaUscitaId = cancello.Id;

        // ===================================================================================================
        //  ATTO I — LA PRIGIONE
        // ===================================================================================================
        var chiaveCella = Chiave("chiave della cella", "chiave cella", "Una copia malfatta, ancora calda di lima. Chiunque te l'abbia lasciata conosce bene la Guardia.");
        var pietra = Scena("pietra chiara", "pietra smossa pavimento chiara", "Una lastra più chiara delle altre, sotto la branda. La malta è stata grattata via. (Prova a TIRARE LA PIETRA.)", femminile: true);
        pietra.ProvaAzione = AzioneProva.Raccogliere; pietra.ProvaAbilita = Abilita.Atletica; pietra.ProvaAbilita2 = Abilita.Indagare; pietra.ProvaCd = 10; pietra.ProvaPremioSempre = true;
        pietra.ProvaSuccesso = "Trovi il punto giusto e la pietra si solleva senza un rumore. Sotto c'è una chiave avvolta in uno straccio, che sa di erbe medicinali.";
        pietra.ProvaFallimento = "Ti spezzi due unghie, ma alla fine la pietra cede. Sotto c'è una chiave avvolta in uno straccio, che sa di erbe medicinali.";
        pietra.Contenuto.Add(chiaveCella); pietra.ProvaPremioId = chiaveCella.Id;
        cella.Contenuto.Add(pietra);
        var scheggia = Catalogo.CreaArma("pugnale");
        scheggia.Nome = "scheggia di ferro"; scheggia.Genere = Genere.Femminile; scheggia.Sinonimi = "scheggia ferro pugnale"; scheggia.DanniD = 6;
        cella.Contenuto.Add(scheggia);
        portaCella.Porta = new Porta { Nome = "porta della cella", Descrizione = "Ferro e quercia, con lo stemma del Casato Kundarak: una manticora che non dorme mai.", ChiusaAChiave = true, ChiaveId = chiaveCella.Id, CdScasso = 15, CdSfondare = 20 };

        // All'inizio la Guardia ha già sequestrato tutto l'equipaggiamento: finisce nell'armadio (codice Inform dell'autore)
        cella.CodiceAggiuntivo =
            "visto 0,\n       arrival [ o;\n           if (self.visto == 0) {\n               self.visto = 1;\n" +
            "               while (child(player)) { o = child(player); give o ~worn; move o to og_armadio_dei_sequestr; }\n" +
            "               arma_impugnata = 0;\n               og_borsa_sequestrata.valore = p_gold + 10; p_gold = 0;\n           }\n           ArrivalStealth();\n       ]";

        var chiaveArmadio = Chiave("chiave dei sequestri", "chiave sequestri", "Una chiave piatta con un numero inciso: 6.");
        var hobb = Png("Hobb", "guard", "Un secondino dal naso rotto, con una chiave piatta al collo e l'aria di chi ha scommesso sulla tua impiccagione.", "carceriere secondino guardia uomo", Genere.Maschile);
        Statistiche(hobb, pf: 8, ca: 11, distanza: 15, pp: 10, iniziativa: 0, gs: 0, 1, 0, 1, 0, 0, 0);
        hobb.Comportamento = Comportamento.Guardingo;
        hobb.NomeAttacco = "il manganello"; hobb.BonusAttacco = 3; hobb.DanniN = 1; hobb.DanniD = 4; hobb.BonusDanni = 0; hobb.TipoDanno = TipoDanno.Contundente; hobb.NomeAttaccoDistanza = "";
        hobb.Saluto = "Hobb lascia cadere la pipa. «Tu... tu sei dentro. Cioè, sei FUORI. Torna dentro!»";
        hobb.Ira = "«Adesso mi hai stufato!» Hobb alza il manganello.";
        hobb.Fuga = "Hobb impallidisce. «Non mi pagano abbastanza!» Getta la chiave che ha al collo e va a chiudersi da solo nella cella più lontana.";
        hobb.Informazioni = "«Va bene, va bene. Non ti ho mai visto passare. Le tue cose sono nell'armadio, là a est. Il sergente dorme, quindi fa' piano.»";
        hobb.CdIntimidire = 11; hobb.CdPersuadere = 14; hobb.CdIngannare = 12;
        hobb.TestoMorte = "Hobb scivola lungo il muro. «Avevo... cinque pezzi d'argento... sull'alba...»";
        hobb.Bottino.Add(chiaveArmadio); hobb.Bottino.Add(Monete(4));
        var h1 = Nodo(hobb, "«Ma chi ti ha aperto?»");
        var h2 = Nodo(hobb, "Hobb deglutisce e si sfila la chiave dal collo. «Le tue cose sono nell'armadio. Sul verbale scriverò che eravate in dieci.»", EffettoDialogo.Pacifica);
        var h3 = Nodo(hobb, "«Certo, come no.» Hobb alza il manganello.", EffettoDialogo.Attacca);
        var h4 = Nodo(hobb, "Hobb si gratta il naso. «Un'infermiera. Jorasco, mi pare. Veniva ogni sera a curare i prigionieri. Strano: ieri aveva gli occhi azzurri, oggi verdi.»");
        var h5 = Nodo(hobb, "Te la mette in mano. «Il sergente dorme, di là. Se si sveglia, io non ti ho mai visto.»", EffettoDialogo.DaOggetto, chiaveArmadio);
        Risposta(h1, "Chi è venuto a trovarmi, in questi giorni?", h4, unaVolta: true);
        Risposta(h1, "Domani impiccherete un innocente. Dammi quella chiave, e dormirai meglio.", h2, h3, Abilita.Persuasione, 12, unaVolta: true);
        Risposta(h1, "Cinque testimoni mi hanno incastrato. Immagina cosa farò al sesto.", h2, h3, Abilita.Intimidire, 11, unaVolta: true);
        Risposta(h1, "Trasferimento. Il capitano vuole le mie cose, subito.", h2, h3, Abilita.Inganno, 12, unaVolta: true);
        Risposta(h1, "Peggio per te.", h3);
        Risposta(h2, "Da' qua la chiave.", h5);
        corridoio.Contenuto.Add(hobb);

        var tam = Png("Tam", "commoner", "Uno gnomo di Zilargo vecchissimo, con una barba in cui potrebbe nidificare un gufo. Sta dietro le sbarre da prima della guerra e sembra divertirsi un mondo.", "gnomo vecchio prigioniero occhi", Genere.Maschile);
        NonAttaccabile(tam, "Tam ride. ~Attraverso le sbarre? Con quelle braccia?~");
        var anello = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "anello di Tam", Sinonimi = "anello rame tam", Descrizione = "Un anello di rame fatto di minuscoli ingranaggi. All'interno è inciso: «A Nona, quando sarà brava almeno la metà di me.»", Importante = true };
        tam.Bottino.Add(anello);
        var t1 = Nodo(tam, "«Ah! La cella numero sei! Lo sapevo che il boia sarebbe rimasto a bocca asciutta. Ci avevo scommesso una pagnotta.»");
        var t2 = Nodo(tam, "«Per uscire? La cisterna, giù dal posto di guardia. Ci sono tre ruote. Devi rifare il mondo, capisci? Com'è nato. Prima ciò che splende lassù, poi ciò che ci sostiene quaggiù, infine ciò che ci divora là sotto. Sbagli, e ricominci. Come tutti.»");
        var t3 = Nodo(tam, "«Io sto bene qui, il vitto è pessimo ma la compagnia va e viene. Però... mia figlia Nona ha una bottega a Dura Inferiore. Portale questo. Dille che suo padre è vivo e che le sue saldature fanno ancora schifo.»", EffettoDialogo.DaOggetto, anello);
        var t4 = Nodo(tam, "Lo gnomo smette di sorridere. «La vendetta è come questa prigione: ha una porta comodissima per entrare. Uno dei cinque ti mentirà fino all'ultimo. Guarda sempre gli occhi.»");
        Risposta(t1, "Come si esce di qui?", t2);
        Risposta(t1, "Vieni con me.", t3, unaVolta: true);
        Risposta(t1, "Cinque persone devono morire.", t4, unaVolta: true);
        corridoio.Contenuto.Add(tam);

        var armadio = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        armadio.Nome = "armadio dei sequestri"; armadio.Sinonimi = "armadio sequestri ferro"; armadio.Descrizione = "Un armadio di ferro. Dentro ci sono le tue cose: riconosci l'odore del cuoio.";
        armadio.ChiusoAChiave = true; armadio.ChiaveId = chiaveArmadio.Id; armadio.CdScasso = 12;
        armadio.Distruttibile = true; armadio.CdRompere = 13; armadio.TestoDistrutto = "Le cerniere saltano e le ante di ferro cadono con un fracasso da svegliare i morti. O i sergenti.";
        var borsa = Monete(10); borsa.Nome = "borsa sequestrata"; borsa.Plurale = false; borsa.Sinonimi = "borsa borsello sacchetto";
        armadio.Contenuto.Add(borsa);
        posto.Contenuto.Add(armadio);
        var sergente = Catalogo.CreaMostro("guard");
        sergente.Nome = "sergente"; sergente.Genere = Genere.Maschile; sergente.Sinonimi = "sergente guardia uomo"; sergente.Descrizione = "Un sergente corpulento che russa in tre tonalità diverse.";
        Statistiche(sergente, pf: 8, ca: 11, distanza: 10, pp: 8, iniziativa: -1, gs: 0, 1, 0, 1, 0, 0, 0);
        sergente.Comportamento = Comportamento.Dormiente; sergente.NomeAttacco = "la mazza"; sergente.BonusAttacco = 2; sergente.DanniN = 1; sergente.DanniD = 4; sergente.BonusDanni = 0; sergente.TipoDanno = TipoDanno.Contundente; sergente.NomeAttaccoDistanza = "";
        sergente.TestoMorte = "Il sergente torna a dormire. Questa volta non russa.";
        sergente.Bottino.Add(Monete(6)); sergente.Bottino.Add(Pozione("pozione della Guardia", "pozione guardia"));
        sergente.CodiceAggiuntivo = "describe [; if (self has dormiente && self hasnt morto) \"^Un sergente russa a bocca aperta in un angolo, con la mazza sulle ginocchia.\"; return self.Mostro::describe(); ]";
        posto.Contenuto.Add(sergente);

        var ratto = Catalogo.CreaMostro("giant_rat");
        ratto.Nome = "ratto delle fogne"; ratto.Genere = Genere.Maschile; ratto.Sinonimi = "ratto topo fogne"; ratto.Descrizione = "Grande come un cane e molto meno affettuoso.";
        ratto.Grido = "Un ratto enorme ti soffia contro, con gli occhi rossi nella luce.";
        // tarato come Hobb e il sergente: chi esce dalla cella ha ancora le ferite della prigione
        ratto.BonusAttacco = 4; ratto.DanniN = 1; ratto.DanniD = 4; ratto.BonusDanni = 1;
        ratto.Bottino.Add(Monete(3));
        cisterna.Contenuto.Add(ratto);
        Meccanismo(cisterna, "ruota di Siberys", "siberys oro dorata", Genere.Femminile, "Una ruota di bronzo con un drago d'oro che vola tra le stelle.", 1, "La ruota gira e in alto, nel mosaico, si accende una luce d'oro.");
        Meccanismo(cisterna, "ruota di Eberron", "eberron verde", Genere.Femminile, "Una ruota di bronzo con un drago verde, avvolto attorno al mondo.", 2, "La ruota gira e il drago verde del mosaico sembra respirare.");
        Meccanismo(cisterna, "ruota di Khyber", "khyber viola", Genere.Femminile, "Una ruota di bronzo con un drago viola, incatenato nelle profondità.", 3, "La ruota gira e un bagliore viola sale dal fondo dell'acqua.");
        var pozzetto = Scena("pozzetto", "pozzetto pozzo fondo", "Uno sfioratoio profondo. Sul fondo, tra gli stracci di un evaso meno fortunato, luccica del vetro. (Puoi SCENDERE NEL POZZETTO.)");
        pozzetto.ProvaAzione = AzioneProva.Calarsi; pozzetto.ProvaAbilita = Abilita.Atletica; pozzetto.ProvaAbilita2 = Abilita.Acrobazia; pozzetto.ProvaCd = 11; pozzetto.ProvaDanniN = 1; pozzetto.ProvaDanniD = 4; pozzetto.ProvaPremioSempre = true; pozzetto.ProvaManoMagica = true;
        pozzetto.ProvaSuccesso = "Ti cali trattenendo il respiro e risali con una fiala intatta. «Grazie» dici all'evaso. Non risponde."; pozzetto.ProvaFallimento = "Scivoli e picchi la testa sul fondo.";
        var fialaPozzo = Pozione("fiala verde", "fiala verde pozione"); fialaPozzo.Descrizione = "Una pozione di guarigione (2d4+2 PF) con l'etichetta del Casato Jorasco.";
        pozzetto.Contenuto.Add(fialaPozzo); pozzetto.ProvaPremioId = fialaPozzo.Id;
        cisterna.Contenuto.Add(pozzetto);

        // ===================================================================================================
        //  ATTO II — DURA INFERIORE
        // ===================================================================================================
        // Ciò che portano i boss: apre la strada al boss successivo
        var chiaveSepolcro = Chiave("chiave del sepolcro", "chiave sepolcro mausoleo halden osso", "Una chiave d'osso, con il nome HALDEN. Varg proteggeva le spalle a Osric.");
        var occhio = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "occhio di Khyber", Sinonimi = "occhio khyber frammento", Importante = true, Descrizione = "Un frammento di drago di Khyber, scuro come una pupilla e attraversato da vene viola. Sul bordo c'è inciso un martello: il marchio del Casato Cannith. Apre qualcosa, laggiù negli Ingranaggi." };
        var nucleo = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "nucleo di Bastione", Sinonimi = "nucleo elementale sfera", Importante = true, Descrizione = "Una sfera di vetro in cui vortica un piccolo elementale dell'aria. Spingeva le gambe di Bastione. Potrebbe spingere qualcos'altro. È ancora tiepida." };
        var chiaveLyrandar = Chiave("lasciapassare Lyrandar", "lasciapassare lyrandar chiave medaglione", "Un medaglione con il kraken del Casato Lyrandar, sagomato come una chiave. Permette di imbarcarsi sulla PROMESSA.");
        chiaveLyrandar.Genere = Genere.Maschile;

        var maelin = Png("Maelin", "priest_acolyte", "Una halfling dal viso gentile, con il grembiule del Casato Jorasco. Ha gli occhi verdi. O azzurri. Dipende dalla luce.", "halfling guaritrice infermiera donna amica", Genere.Femminile);
        NonAttaccabile(maelin, "Hai cinque nomi sulla lista. Il suo non c'è.");
        var pozM1 = Pozione("pozione di Maelin", "pozione maelin"); var pozM2 = Pozione("tisana di guarigione", "tisana pozione guarigione");
        maelin.Bottino.Add(pozM1); maelin.Bottino.Add(pozM2);
        var m1 = Nodo(maelin, "«Ce l'hai fatta!» Maelin ti abbraccia e ti accompagna vicino al braciere. «Ero io, il biglietto. Ho visto troppi innocenti sulla forca. Riposa, poi dimmi: da chi cominciamo?»");
        var m2 = Nodo(maelin, "«Varg. Combatte nella Fossa, qui sotto: scendi dalle scale del mercato. Ha lui la chiave del mausoleo dove si nasconde il prete. È forte ma vanitoso: prima di colpire fa sempre spettacolo. Approfittane.»");
        var m3 = Nodo(maelin, "«Osric prega i morti, nella Città dei Morti, a nord-est. Attinge la sua forza da un cristallo di Khyber: se lo spezzi, i suoi servitori crollano. E prendi ciò che gli resta: aprirà la porta degli Ingranaggi.»");
        var m4 = Nodo(maelin, "«Il forgiato sorveglia una forgia proibita, negli Ingranaggi, a sud-est. Non gli serve dormire. Non gli serve mangiare. Però i fulmini gli fanno male.» Esita. «Ti voleva bene, sai? Più di tutti.»");
        var m5 = Nodo(maelin, "«Ilyana vive a Volta del Cielo, dove i poveri non arrivano. Serve una carrozza volante: chiedi a Zim, alla stazione sopra il mercato. E per entrare in casa sua devi ricordare come nacquero le Lame.»");
        var m6 = Nodo(maelin, "Il sorriso di Maelin non si muove. «La cangiante? Sparita. Nessuno l'ha più vista. Al tuo posto la lascerei per ultima: prima pensa agli altri quattro.»");
        var m7 = Nodo(maelin, "«Tieni. Niente soldi, tra amici.»", EffettoDialogo.DaOggetto, pozM1);
        var m8 = Nodo(maelin, "«Per te, prezzo di favore.»", EffettoDialogo.DaOggetto, pozM2);
        var m9 = Nodo(maelin, "«Perché odio i traditori.» Lo dice guardando il fuoco. «Davvero. Sapessi quanto.»");
        Risposta(m1, "Dove trovo Varg?", m2); Risposta(m1, "Dove trovo Osric?", m3); Risposta(m1, "Dove trovo Bastione?", m4); Risposta(m1, "Dove trovo Ilyana?", m5); Risposta(m1, "E Kessa?", m6);
        Risposta(m1, "Perché mi aiuti?", m9, unaVolta: true);
        Risposta(m1, "Hai qualcosa per le mie ferite?", m7, unaVolta: true);
        Risposta(m1, "Vendimi una tisana di guarigione.", m8, costo: 12, unaVolta: true);
        guarigione.Contenuto.Add(maelin);

        var zugga = Png("Zugga", "commoner", "Una goblin con una benda di seta nera ricamata a rose. Sa tutto di tutti e lo vende al bicchiere.", "goblin ostessa oste donna", Genere.Femminile);
        NonAttaccabile(zugga, "Trenta coltelli smettono di tagliare il formaggio e si girano verso di te. Ci ripensi.");
        var gettone = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "gettone della Fossa", Sinonimi = "gettone", Importante = true, Descrizione = "Un dischetto di ferro con una zanna incisa. Vale un ingresso in arena, dalla parte sbagliata della sabbia." };
        zugga.Bottino.Add(gettone);
        var z1 = Nodo(zugga, "«Chi non muore si rivede! La tua impiccagione era quotata uno a uno. Bevi qualcosa o chiedi qualcosa: costa uguale.»");
        var z2 = Nodo(zugga, "«Le Sei Lame? Da quando ti hanno venduto nuotano nell'oro. Ma si odiano. Il forgiato non parla, il prete beve sangue, la nobile non esce. E tutti cercano il Cuore. Sai chi ce l'ha? Nessuno lo sa. Strano, eh?»");
        var z3 = Nodo(zugga, "Ti lancia un dischetto di ferro. «Gettone da sfidante. Mostralo a Skarn, il buttafuori. Se vinci, bevi gratis. Se perdi, ti servo in umido.»", EffettoDialogo.DaOggetto, gettone);
        var z4 = Nodo(zugga, "Zugga si china sul bancone. «Occhio alle facce. L'altra sera Ilyana è scesa fin qui, incappucciata, a litigare con una halfling. La halfling, uscendo, era alta come te.»");
        var z5 = Nodo(zugga, "La goblin ride fino alle lacrime. «Bella! Questa la racconto ai clienti.» Ti fa scivolare delle monete. «Per lo spettacolo.»", EffettoDialogo.DaMonete, quantita: 8);
        var z6 = Nodo(zugga, "Silenzio. Uno sbadiglio. «Con quella faccia speravo di meglio.»");
        Risposta(z1, "Che cosa si dice delle Sei Lame?", z2);
        Risposta(z1, "Voglio entrare nella Fossa.", z3, unaVolta: true);
        Risposta(z1, "Un bicchiere, e un segreto vero.", z4, costo: 3, unaVolta: true);
        Risposta(z1, "Ti racconto come si evade da Veglia del Pugnale.", z5, z6, Abilita.Intrattenere, 12, unaVolta: true);
        taverna.Contenuto.Add(zugga);

        // --- La bottega ---
        var nona = Png("Nona Vite", "commoner", "Una gnoma dai capelli color rame ossidato, le dita macchiate d'olio e sei paia d'occhiali in testa. Nessuno è quello che sta cercando.", "nona vite gnoma bottegaia artefice negoziante", Genere.Femminile);
        NonAttaccabile(nona, "La mano di forgiato sullo scaffale smette di salutare e carica una balestra. Meglio di no.");
        Oggetto In(Oggetto o) { nona.Bottino.Add(o); return o; }
        var bPoz1 = In(Pozione("pozione scarlatta", "pozione scarlatta")); var bPoz2 = In(Pozione("pozione ambrata", "pozione ambrata")); var bPoz3 = In(Pozione("pozione dorata", "pozione dorata superiore", true));
        var bFuoco = In(Catalogo.CreaOggetto(TipoOggetto.FuocoAlchimista)); var bPorco = In(Catalogo.CreaOggetto(TipoOggetto.PiedeDiPorco));
        var bCuoio = In(Catalogo.CreaArmatura("cuoio_borchiato"));
        var bCorazza = In(Catalogo.CreaArmatura("scaglie")); bCorazza.Nome = "corazza della Guardia"; bCorazza.Sinonimi = "corazza guardia armatura";
        var bStrisce = In(Catalogo.CreaArmatura("strisce"));
        var bScudo = In(Catalogo.CreaOggetto(TipoOggetto.Scudo)); bScudo.Nome = "scudo di Karrnath"; bScudo.Sinonimi = "scudo karrnath"; bScudo.Descrizione = "Uno scudo di ferro nero con la testa di lupo di Karrnath: +2 alla CA quando lo imbracci.";
        var bLama = In(Magica("spada_lunga", "spada di Cyre", Genere.Femminile, "spada cyre lunga"));
        var bAscia = In(Magica("ascia_bipenne", "ascia di Droaam", Genere.Femminile, "ascia droaam bipenne"));
        var bArco = In(Magica("arco_corto", "arco di Valenar", Genere.Maschile, "arco valenar"));
        var bDaga = In(Magica("spada_corta", "daga di Zilargo", Genere.Femminile, "daga zilargo spada"));
        var bVerga = In(Magica("bastone", "verga di legno livido", Genere.Femminile, "verga bastone legno livido"));
        var frammento1 = In(Frammento("frammento di Siberys", "frammento siberys"));
        var n1 = Nodo(nona, "«Nona Vite, per servirvi! Riparo, baratto e non chiedo da dove viene. Se esplode, era già rotto.»");
        var n2 = Nodo(nona, "«Intrugli e attrezzi! Le pozioni sono garantite: se muori, rimborso.»");
        var n3 = Nodo(nona, "«Tutte di reduci. Qualche buco, ma i precedenti proprietari non si lamentano più.»");
        var n4 = Nodo(nona, "«Incantate da me. Cioè, quasi tutte da me. Tagliano, di questo sono certa.» Ti mostra le dita fasciate.");
        NodoDialogo Vendi(Oggetto o, string frase) => Nodo(nona, frase, EffettoDialogo.DaOggetto, o);
        Risposta(n1, "Mostrami pozioni e attrezzi.", n2); Risposta(n1, "Mostrami le armature.", n3); Risposta(n1, "Mostrami le armi.", n4);
        Risposta(n2, "La pozione scarlatta (2d4+2 PF).", Vendi(bPoz1, "«Sa di ciliegia. Non chiedere perché.»"), costo: 15, unaVolta: true);
        Risposta(n2, "La pozione ambrata (2d4+2 PF).", Vendi(bPoz2, "«Agitare prima dell'uso. No, non così!»"), costo: 15, unaVolta: true);
        Risposta(n2, "La pozione dorata (4d4+4 PF).", Vendi(bPoz3, "«La migliore che ho. Profuma di casa, per ognuno diversa.»"), costo: 35, unaVolta: true);
        Risposta(n2, "Un'ampolla di fuoco dell'alchimista.", Vendi(bFuoco, "«Lato aperto verso il nemico. NEMICO.»"), costo: 12, unaVolta: true);
        Risposta(n2, "Un piede di porco.", Vendi(bPorco, "«La chiave universale.»"), costo: 4, unaVolta: true);
        Risposta(n2, "Vediamo altro.", n1);
        Risposta(n3, "L'armatura di cuoio borchiato (leggera, CA 12).", Vendi(bCuoio, "«Apparteneva a una spia. Non ne ho mai saputo il nome, ovviamente.»"), costo: 20, unaVolta: true);
        Risposta(n3, "La corazza della Guardia (media, CA 14).", Vendi(bCorazza, "«Gira al largo dalle pattuglie. Ne contano una in meno.»"), costo: 30, unaVolta: true);
        Risposta(n3, "L'armatura a strisce (pesante, CA 17).", Vendi(bStrisce, "«Ferro di Karrnath. Puzza un po' di zombi, ma passa.»"), costo: 55, unaVolta: true);
        Risposta(n3, "Lo scudo di Karrnath (+2 CA).", Vendi(bScudo, "«Ammaccato dove serviva. Vuol dire che funziona.»"), costo: 10, unaVolta: true);
        Risposta(n3, "Vediamo altro.", n1);
        Risposta(n4, "La spada di Cyre (spada lunga +1).", Vendi(bLama, "«Viene dalla Landa Gemente. Di notte piange un poco.»"), costo: 45, unaVolta: true);
        Risposta(n4, "L'ascia di Droaam (ascia bipenne +1).", Vendi(bAscia, "«Ci serve in due a sollevarla. In tre, se uno sono io.»"), costo: 45, unaVolta: true);
        Risposta(n4, "L'arco di Valenar (arco corto +1).", Vendi(bArco, "«Gli elfi dicono che contenga lo spirito di un antenato. Mira lui, tu tira.»"), costo: 40, unaVolta: true);
        Risposta(n4, "La daga di Zilargo (spada corta +1).", Vendi(bDaga, "«Da noi gnomi si usa per tagliare corto le discussioni.»"), costo: 40, unaVolta: true);
        Risposta(n4, "La verga di legno livido (bastone +1).", Vendi(bVerga, "«Legno di Karrnath: cresce solo dove è morto qualcuno.»"), costo: 35, unaVolta: true);
        Risposta(n4, "Vediamo altro.", n1);
        var n5 = Nodo(nona, "Nona si toglie tutti e sei gli occhiali. Rimane zitta a lungo. «È vivo? Quel vecchio... è VIVO?» Si soffia il naso in una cotta di maglia e ti mette in mano una pietra che brilla come un'alba. «Frammento di Siberys. USALO quando vuoi più forza. Non osare pagarmi.»", EffettoDialogo.DaOggetto, frammento1);
        var n6 = Nodo(nona, "Nona si infila l'anello. Le sta largo. «Le mie saldature fanno schifo? Adesso vado a farlo evadere solo per dirgli che si sbaglia.»", EffettoDialogo.PrendeOggetto, anello);
        Risposta(n1, "Ti porto i saluti di tuo padre, Tam.", n5, richiede: anello, unaVolta: true);
        Risposta(n5, "L'anello è per te.", n6, richiede: anello);
        bottega.Contenuto.Add(nona);

        // --- La Fossa: Skarn e Varg ---
        var skarn = Png("Skarn", "tough", "Un orco in marsina, con la catena d'oro del Daask e un libro di poesie sotto il braccio. Ci tiene il segno con un dito non suo.", "orco buttafuori uomo", Genere.Maschile);
        Statistiche(skarn, pf: 18, ca: 12, distanza: 15, pp: 10, iniziativa: 0, gs: 0, 2, 0, 2, 0, 0, 1);
        skarn.Comportamento = Comportamento.Guardingo; skarn.NomeAttacco = "un pugno inanellato"; skarn.BonusAttacco = 4; skarn.DanniN = 1; skarn.DanniD = 6; skarn.BonusDanni = 1; skarn.TipoDanno = TipoDanno.Contundente; skarn.NomeAttaccoDistanza = ""; skarn.NumeroAttacchi = 1;
        skarn.Saluto = "L'orco chiude il libro con un sospiro. «Spettatori dal lato nord. Sfidanti con il gettone. Suicidi in fila ordinata.»";
        skarn.Ira = "«Nessuno rispetta più l'arte.» Skarn ripone il libro e si scrocchia le dita.";
        skarn.Fuga = "«Non vale la pena sgualcirsi la marsina.» Skarn si fa da parte e risale le scale.";
        skarn.Informazioni = "«Prego, il cancello è a sud. Cerca di morire in versi sciolti.»"; skarn.Parla = "«Ora sto leggendo.»";
        skarn.Prezzo = 8; skarn.CdIntimidire = 14; skarn.CdPersuadere = 13; skarn.CdIngannare = 13; skarn.Bottino.Add(Monete(12));
        skarn.TestoMorte = "Skarn cade sul suo libro. «Finale... scontato.»";
        var s1 = Nodo(skarn, "«Tu sei la sesta Lama. Ti credevo sulla forca: avevo già scritto l'elegia.»");
        var s2 = Nodo(skarn, "L'orco esamina il gettone e si inchina. «Una sfida! Prego. Il tuo ex amico fa sempre la stessa entrata: ruggisce, si mette in posa, perde tempo. È lì che devi colpire.»", EffettoDialogo.Pacifica);
        var s3 = Nodo(skarn, "«Bella metrica.» Skarn si asciuga un occhio e apre il cancello. «Va', e fagli male da parte della poesia.»", EffettoDialogo.Pacifica);
        var s4 = Nodo(skarn, "«Non ci siamo. Proprio non ci siamo.» Skarn si toglie la giacca.", EffettoDialogo.Attacca);
        var s5 = Nodo(skarn, "Ti guarda. Ti guarda meglio. «Conosco quello sguardo: l'ho messo in rima.» Si allontana su per le scale.", EffettoDialogo.Fugge);
        Risposta(s1, "Ho il gettone di Zugga.", s2, richiede: gettone, unaVolta: true);
        Risposta(s1, "«Cinque fratelli spezzarono il pane; al sesto lasciarono solo le lame.»", s3, s4, Abilita.Intrattenere, 12, unaVolta: true);
        Risposta(s1, "Sono qui per Varg. Vuoi davvero metterti in mezzo?", s5, s4, Abilita.Intimidire, 13, unaVolta: true);
        Risposta(s1, "Ecco un contributo per la tua prossima raccolta.", s3, costo: 8, unaVolta: true);
        anticamera.Contenuto.Add(skarn);

        var varg = Boss("wereboar", "Varg", "Un gigante dal pelo rossiccio, metà uomo e metà lupo, con zanne dipinte di rosso. Al collo ha una chiave d'osso. Ti ha insegnato tutto quello che sa. Quasi.", "zanna rossa morfico lupo",
            "Varg sputa sulla sabbia. «Te l'avevo detto, cucciolo: se combatti pulito, muori pulito.»");
        Statistiche(varg, pf: 24, ca: 13, distanza: 25, pp: 11, iniziativa: 1, gs: 2, 3, 1, 2, 0, 0, 1);
        varg.Umanoide = true; varg.NomeAttacco = "le zanne"; varg.BonusAttacco = 4; varg.DanniN = 1; varg.DanniD = 8; varg.BonusDanni = 2; varg.TipoDanno = TipoDanno.Perforante; varg.NumeroAttacchi = 1; varg.NomeAttaccoDistanza = "";
        varg.Sfida = "allarga le braccia e ruggisce alla folla: «CENTO VITTORIE! ADESSO CENTOUNO!» (Si mette in posa e perde il turno.)";
        varg.TestoMorte = "Varg cade in ginocchio e, per un istante, ride come una volta. «Sporco... finalmente combatti sporco. Non volevo, cucciolo. Lei ha detto... che eri tu a volerci vendere...» Non dice chi.";
        Sconfitta(varg, "Varg ti solleva per la gola davanti alla folla urlante. «Te l'avevo detto» mormora, quasi triste. E stringe.");
        varg.Bottino.Add(chiaveSepolcro); varg.Bottino.Add(Monete(20));
        fossa.Contenuto.Add(varg);

        var patto = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "patto delle Sei Lame", Sinonimi = "patto pergamena contratto", Importante = true, DaIspirazione = true, TestoIspirazione = "Quelle parole ti bruciano dentro più di una ferita.",
            Descrizione = "La pergamena che firmaste col sangue, in una tenda sotto la pioggia: «Noi, Sei Lame, siamo una sola. Firmiamo nell'ordine in cui ci credemmo. PRIMA Kessa, che ebbe l'idea. SECONDA Ilyana, che ci mise l'oro. TERZO Bastione, che non aveva altro. QUARTO Varg, per la paga. QUINTO Osric, per penitenza.» In fondo, con la tua calligrafia: «E per ultima la sesta lama, perché qualcuno doveva pur crederci.»" };
        tana.Contenuto.Add(patto);
        var bauleVarg = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        bauleVarg.Nome = "baule di Varg"; bauleVarg.Sinonimi = "baule lupo testa"; bauleVarg.Descrizione = "Un baule di cuoio con una testa di lupo sul coperchio."; bauleVarg.ChiusoAChiave = true; bauleVarg.CdScasso = 12; bauleVarg.Distruttibile = true; bauleVarg.CdRompere = 10;
        var chiaveBaule = Chiave("zanna di ferro", "zanna ferro chiave", "Una zanna di ferro che è anche una chiave. Sottile, Varg."); bauleVarg.ChiaveId = chiaveBaule.Id; varg.Bottino.Add(chiaveBaule);
        bauleVarg.Contenuto.Add(Monete(45)); bauleVarg.Contenuto.Add(Pozione("pozione del gladiatore", "pozione gladiatore")); bauleVarg.Contenuto.Add(Catalogo.CreaArmatura("mezza_armatura"));
        bauleVarg.Contenuto.Add(Magica("ascia", "accetta di Varg", Genere.Femminile, "accetta ascia"));
        tana.Contenuto.Add(bauleVarg);

        // ===================================================================================================
        //  ATTO III — LA CITTÀ DEI MORTI
        // ===================================================================================================
        portaMausoleo.Porta = new Porta { Nome = "porta del mausoleo", Descrizione = "Un portale di granito con lo stemma degli Halden. Non c'è leva che lo smuova: serve la chiave.", ChiusaAChiave = true, ChiaveId = chiaveSepolcro.Id, CdScasso = 40, CdSfondare = 40 };
        viale.Contenuto.Add(new Trappola { Nome = "lapide mobile", Genere = Genere.Femminile, Sinonimi = "lapide trappola lastra", Direzione = Direzione.Nord, CdPercezione = 13, CdDisinnesco = 12, CdTiroSalvezza = 12, TiroSalvezza = Caratteristica.Destrezza, DanniN = 2, DanniD = 4, TipoDanno = TipoDanno.Perforante, CdVeleno = 10,
            TestoTrovata = "Davanti al mausoleo una lapide orizzontale è più pulita delle altre. Sotto i bordi luccicano punte sottili.", TestoScatto = "Una lapide sprofonda sotto il tuo piede e dalle fessure scattano spine d'osso intinte di veleno!" });
        var edda = Png("Edda", "commoner", "Un'elfa di Aerenal dal viso dipinto come un teschio. Spazza le tombe con una cura infinita. Ha quattrocento anni e nessuna fretta.", "elfa becchina custode donna", Genere.Femminile);
        NonAttaccabile(edda, "Edda non alza gli occhi dalla scopa. ~Sono già morta una volta. Non fu un granché.~");
        var acquaEdda = Catalogo.CreaOggetto(TipoOggetto.AcquaSanta); edda.Bottino.Add(acquaEdda);
        var e1 = Nodo(edda, "«Parla piano. Alcuni dormono da poco.»");
        var e2 = Nodo(edda, "«Da noi, ad Aerenal, i morti più saggi li teniamo svegli, perché ci consiglino. Il prete degli Halden li tiene svegli perché obbediscano. È la differenza tra l'amore e tutto il resto.»");
        var e3 = Nodo(edda, "«Ha piantato un cristallo di Khyber nella cripta. Finché pulsa, i morti lo ascoltano e il suo potere cresce. SPEZZALO. I tre draghi ti ringrazieranno. Beh, due.»");
        var e4 = Nodo(edda, "L'elfa ti studia il viso. «Cerchi vendetta? Siediti con me a spazzare tombe. In cinquant'anni passa.» Poi sospira e ti porge una fiala. «Immagino tu abbia fretta. LANCIALA contro chi non vuole stare sdraiato.»", EffettoDialogo.DaOggetto, acquaEdda);
        Risposta(e1, "Chi riposa nel mausoleo?", e2); Risposta(e1, "Come si ferma Osric?", e3); Risposta(e1, "Devo uccidere un amico.", e4, unaVolta: true);
        viale.Contenuto.Add(edda);

        var altare = Scena("altare", "altare iscrizione preghiera lettere", "Sotto la cera nera si legge ancora una preghiera alla Fiamma Argentea.");
        altare.ProvaAzione = AzioneProva.Esaminare; altare.ProvaAbilita = Abilita.Religione; altare.ProvaAbilita2 = Abilita.Storia; altare.ProvaCd = 11;
        altare.ProvaSuccesso = "È la preghiera preferita di Osric. In fondo, però, c'è una riga nuova, scavata col coltello: «Perdonami. Lei ha detto che il Cuore poteva riaccendere la Fiamma.» Lei. Di nuovo.";
        altare.ProvaFallimento = "Le lettere sono troppo rovinate per capirne il senso.";
        cappella.Contenuto.Add(altare);
        var reliquiario = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        reliquiario.Nome = "reliquiario"; reliquiario.Sinonimi = "reliquiario cassa forziere"; reliquiario.Descrizione = "Un reliquiario d'argento annerito, dimenticato dietro l'altare.";
        reliquiario.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.AcquaSanta)); reliquiario.Contenuto.Add(Pozione("pozione benedetta", "pozione benedetta")); reliquiario.Contenuto.Add(Monete(15));
        cappella.Contenuto.Add(reliquiario);

        foreach (var (nome, descr) in new[] { ("antenato corazzato", "Lo scheletro di un generale, con l'elmo piumato e la mascella serrata."), ("antenata velata", "Lo scheletro di una badessa guerriera, avvolto in un velo di ragnatele.") })
        {
            var sch = Catalogo.CreaMostro("skeleton");
            sch.Nome = nome; sch.Genere = nome.StartsWith("antenata") ? Genere.Femminile : Genere.Maschile; sch.Sinonimi = "scheletro scheletri antenati"; sch.Descrizione = descr;
            Statistiche(sch, pf: 10, ca: 13, distanza: 15, pp: 9, iniziativa: 1, gs: 0, 0, 2, 2, -4, -1, -3);
            sch.NomeAttacco = "la spada antica"; sch.BonusAttacco = 4; sch.DanniN = 1; sch.DanniD = 6; sch.BonusDanni = 1; sch.TipoDanno = TipoDanno.Tagliente; sch.NomeAttaccoDistanza = "";
            sch.Comportamento = Comportamento.Dormiente; sch.NonMorto = true; sch.Vulnerabilita = Catalogo.Bit(TipoDanno.Contundente); sch.Immunita = Catalogo.Bit(TipoDanno.Veleno);
            sch.Resti = "è un mucchio di ossa illustri"; sch.Bottino.Add(Monete(8));
            galleria.Contenuto.Add(sch);
        }

        var osric = Boss("cultist_fanatic", "Fratello Osric", "Era il più mite di voi. Ora ha le guance scavate, le braccia fasciate e il simbolo della Fiamma appeso a testa in giù.", "osric fratello prete sacerdote",
            "Osric si alza. Piange e sorride insieme. «O mi salverò uccidendoti, o mi salverai uccidendomi. In ogni caso, sia lode.»");
        Statistiche(osric, pf: 28, ca: 13, distanza: 35, pp: 12, iniziativa: 0, gs: 2, 1, 0, 2, 2, 4, 2);
        osric.Umanoide = true; osric.NomeAttacco = "la mazza"; osric.BonusAttacco = 4; osric.DanniN = 1; osric.DanniD = 6; osric.BonusDanni = 2; osric.TipoDanno = TipoDanno.Contundente; osric.NumeroAttacchi = 1;
        osric.NomeAttaccoDistanza = "una fiamma nera"; osric.BonusDistanza = 5; osric.DanniDistanzaN = 1; osric.DanniDistanzaD = 10; osric.BonusDanniDistanza = 0; osric.TipoDannoDistanza = TipoDanno.Necrotico;
        osric.IncantesimoUsi = 1; osric.IncantesimoTs = Caratteristica.Costituzione; osric.IncantesimoCd = 12; osric.IncantesimoDanniN = 2; osric.IncantesimoDanniD = 6; osric.IncantesimoTipo = TipoDanno.Necrotico; osric.IncantesimoAvvelena = false;
        osric.IncantesimoTesto = "si strappa le bende: il suo sangue si alza come fumo e ti entra nei polmoni!";
        osric.TestoMorte = "Osric si accascia contro il cristallo. «La Fiamma... la vedi anche tu?» Poi, con l'ultimo fiato: «Non era l'oro. Ci ha promesso... a ognuno... quello che avevamo perso.»";
        Sconfitta(osric, "Osric ti chiude gli occhi con dita gentili e traccia sulla tua fronte il segno del Sangue. «Servirai. Come tutti. Come me.» Domani camminerai di nuovo, ma non sarai tu.");
        osric.Bottino.Add(occhio); osric.Bottino.Add(Monete(30));
        cripta.Contenuto.Add(osric);
        var servo = Catalogo.CreaMostro("zombie");
        servo.Nome = "penitente"; servo.Sinonimi = "penitente zombi morto"; servo.Descrizione = "Un fedele di Osric, ancora in ginocchio quando è morto. Cammina così.";
        servo.InRiserva = true; servo.Distanza = 20;
        cripta.Contenuto.Add(servo);
        var cristallo = new Oggetto { Tipo = TipoOggetto.Fulcro, Nome = "cristallo di sangue", Sinonimi = "cristallo sangue cuore", Descrizione = "Un cristallo scuro alto come un bambino. Pulsa al ritmo del cuore di Osric. (Puoi ATTACCARLO oppure SPEZZARLO.)", FulcroCa = 11, FulcroPf = 10, FulcroCd = 13, FulcroNonMorti = true, FulcroLegatoId = osric.Id,
            FulcroTesto = "Il cristallo si spacca con il suono di cento respiri trattenuti.", FulcroTestoLegato = "«NO!» Osric si stringe il petto. La fiamma nera tra le sue dita si riduce a una scintilla." };
        cripta.Contenuto.Add(cristallo);
        osric.EvocaId = servo.Id; osric.EvocaFulcroId = cristallo.Id; osric.EvocaTesto = "intona una preghiera al contrario: da una tomba aperta esce, in ginocchio, un penitente!";
        var mazzaFiamma = Magica("mazza", "mazza della Fiamma", Genere.Femminile, "mazza fiamma argento"); mazzaFiamma.TipoDanno = TipoDanno.Radiante; mazzaFiamma.DanniD = 8;
        mazzaFiamma.CustoditoDaId = osric.Id; mazzaFiamma.TestoCustodito = "Osric si mette tra te e la reliquia: «Quella non la merita nessuno dei due!»";
        cripta.Contenuto.Add(mazzaFiamma);

        // ===================================================================================================
        //  ATTO IV — GLI INGRANAGGI
        // ===================================================================================================
        var dodici = Png("Dodici", "commoner", "Un forgiato piccolo e ammaccato, con un fiore finto infilato in una giuntura. È il dodicesimo di una serie. Gli altri undici sono sul muro, a forma di nomi.", "forgiato guardiano portiere automa", Genere.Maschile);
        NonAttaccabile(dodici, "Dodici ti porge il fiore. Non ce la fai, a colpirlo.");
        var d1 = Nodo(dodici, "«Salve. Questa porta è chiusa. Lo è da milleduecentoquattro giorni. Il seicentodue fu un bel giorno: passò un gatto.»");
        var d2 = Nodo(dodici, "«Bastione? È il più gentile. Mi ha regalato lui il fiore. Da quando è tornato senza di te, però, gli si è spenta la voce. Dice che non la merita.»");
        var d3 = Nodo(dodici, "«Serve l'Occhio. Un frammento di Khyber con il martello. Lo portava un uomo che piangeva e profumava di cera.»");
        var d4 = Nodo(dodici, "Dodici posa l'occhio di Khyber nell'orbita, poi te lo restituisce con un inchino. La porta si apre a spirale. «Giorno milleduecentoquattro: la porta si è aperta. Anche questo è un bel giorno. Non fargli troppo male, per favore.»", EffettoDialogo.AprePassaggio, stanza: gola);
        var d5 = Nodo(dodici, "«Una macchina. La targa la scrissi io: mi piace la poesia. Respiro, fuoco, fiato, pugno: così nasciamo noi.»");
        Risposta(d1, "Conosci Bastione?", d2, unaVolta: true); Risposta(d1, "Come si apre la porta?", d3); Risposta(d1, "Che cosa c'è oltre la porta?", d5);
        Risposta(d1, "Ho io l'occhio di Khyber.", d4, richiede: occhio, unaVolta: true);
        gola.Contenuto.Add(dodici);

        fonderia.Contenuto.Add(Scena("targa", "targa iscrizione ottone poesia", "«Prima il respiro, ché senza aria il fuoco muore. Poi il fuoco, ché senza fuoco l'acqua dorme. Poi il fiato dell'acqua, che spinge. E infine il pugno, che crea.» Firmato: 12.", femminile: true));
        Meccanismo(fonderia, "mantice", "mantice soffietto", Genere.Maschile, "Un mantice di cuoio grande come una vela.", 1, "Spingi il mantice: un lungo respiro attraversa la fonderia.");
        Meccanismo(fonderia, "caldaia", "caldaia leva", Genere.Femminile, "Una caldaia panciuta, con una leva d'accensione.", 2, "La leva scatta, e nella caldaia il fuoco si risveglia ruggendo.");
        Meccanismo(fonderia, "valvola", "valvola tubi", Genere.Femminile, "Una valvola rossa da cui partono cento tubi pieni di vapore.", 3, "Giri la valvola: il vapore fischia nei tubi come un coro.");
        Meccanismo(fonderia, "maglio", "maglio pugno", Genere.Maschile, "Un maglio a forma di pugno, sospeso sopra un'incudine.", 4, "Tiri la catena del maglio...");
        fonderia.Contenuto.Add(new Trappola { Nome = "getto di vapore", Genere = Genere.Maschile, Sinonimi = "getto vapore tubo trappola", Direzione = Direzione.Sud, CdPercezione = 13, CdDisinnesco = 13, CdTiroSalvezza = 13, TiroSalvezza = Caratteristica.Destrezza, DanniN = 3, DanniD = 4, TipoDanno = TipoDanno.Fuoco,
            TestoTrovata = "Davanti al portone un tubo incrinato vibra a intervalli regolari: basta un passo sbagliato per prendersi una vampata.", TestoScatto = "Un tubo esplode in un getto di vapore bollente!" });

        var reduce = Catalogo.CreaMostro("animated_armor");
        reduce.Nome = "forgiato smarrito"; reduce.Genere = Genere.Maschile; reduce.Sinonimi = "forgiato reduce soldato smarrito"; reduce.Descrizione = "Un fante forgiato senza stemma. Ripete piano un numero di matricola.";
        Statistiche(reduce, pf: 24, ca: 14, distanza: 15, pp: 9, iniziativa: 0, gs: 1, 2, 0, 2, 0, 0, -2);
        reduce.Comportamento = Comportamento.Dormiente; reduce.NomeAttacco = "un pugno d'acciaio"; reduce.BonusAttacco = 4; reduce.DanniN = 1; reduce.DanniD = 6; reduce.BonusDanni = 2; reduce.NumeroAttacchi = 1; reduce.Immunita = Catalogo.Bit(TipoDanno.Veleno);
        reduce.TestoMorte = "Il forgiato si siede di nuovo al suo posto. «Conflitto... terminato. Grazie, soldato.»"; reduce.Resti = "siede contro il muro, finalmente in congedo";
        deposito.Contenuto.Add(reduce);
        var cassaCannith = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        cassaCannith.Nome = "cassa Cannith"; cassaCannith.Genere = Genere.Femminile; cassaCannith.Sinonimi = "cassa cannith forziere"; cassaCannith.Descrizione = "Una cassa d'acciaio con il martello del Casato Cannith. La serratura è un rompicapo, ma le cerniere sono vecchie."; cassaCannith.ChiusoAChiave = true; cassaCannith.CdScasso = 13; cassaCannith.Distruttibile = true; cassaCannith.CdRompere = 13;
        cassaCannith.TestoDistrutto = "Le cerniere saltano con uno schiocco e il coperchio vola via.";
        var chiaveCassa = Chiave("chiave a martello", "chiave martello cannith", "Una chiave d'acciaio con l'impugnatura a forma di martello, dimenticata accanto alla macchina.");
        cassaCannith.ChiaveId = chiaveCassa.Id; fonderia.Contenuto.Add(chiaveCassa);
        cassaCannith.Contenuto.Add(Catalogo.CreaArmatura("completa")); cassaCannith.Contenuto.Add(Magica("balestra", "balestra Cannith", Genere.Femminile, "balestra cannith"));
        cassaCannith.Contenuto.Add(Frammento("scheggia di Siberys", "scheggia siberys")); cassaCannith.Contenuto.Add(Monete(40)); cassaCannith.Contenuto.Add(Pozione("pozione Cannith", "pozione cannith", true));
        deposito.Contenuto.Add(cassaCannith);

        var bastione = Boss("animated_armor", "Bastione", "Due metri e mezzo d'acciaio e legno scuro. Sul petto, accanto al cuore, ha inciso sei piccole spade. Una è stata riparata con l'oro.", "forgiato colosso gigante", "");
        Statistiche(bastione, pf: 44, ca: 15, distanza: 20, pp: 12, iniziativa: 0, gs: 3, 4, 0, 4, 0, 1, 0);
        bastione.Comportamento = Comportamento.Guardingo; Incorruttibile(bastione);
        bastione.Saluto = "Davanti al fuoco, immobile, sta un colosso d'acciaio. La sua voce gratta, come se non la usasse da un mese. «Trentadue giorni, sette ore. Ti aspettavo prima.»";
        bastione.Ira = "«Non voglio. Ma ho dato la parola.» Bastione alza il maglio. «Anche a te l'avevo data. È questo il difetto.»";
        bastione.NomeAttacco = "il maglio"; bastione.BonusAttacco = 6; bastione.DanniN = 1; bastione.DanniD = 8; bastione.BonusDanni = 3; bastione.TipoDanno = TipoDanno.Contundente; bastione.NumeroAttacchi = 1; bastione.NomeAttaccoDistanza = "";
        bastione.Immunita = Catalogo.Bit(TipoDanno.Veleno); bastione.Vulnerabilita = Catalogo.Bit(TipoDanno.Fulmine);
        bastione.IncantesimoUsi = 2; bastione.IncantesimoTs = Caratteristica.Destrezza; bastione.IncantesimoCd = 13; bastione.IncantesimoDanniN = 2; bastione.IncantesimoDanniD = 6; bastione.IncantesimoTipo = TipoDanno.Fuoco; bastione.IncantesimoAvvelena = false;
        bastione.IncantesimoTesto = "pianta i piedi e spalanca la piastra del petto: un'ondata di fuoco della forgia ti investe!";
        bastione.TestoMorte = "Bastione si inginocchia, piano, per non farti male cadendo. «Hai riparato... l'errore.» Nel petto aperto brilla una sfera di vento. «Prendila. E... Kessa... non è lontana. Non è mai... stata lontana.»";
        Sconfitta(bastione, "Bastione ti raccoglie da terra con infinita cautela, come tre anni fa nella Landa Gemente. Questa volta non cammina verso casa. Cammina verso la forgia.");
        bastione.Bottino.Add(nucleo); bastione.Bottino.Add(Monete(25));
        var b1 = Nodo(bastione, "«Puoi parlare. Io ascolto. Poi dobbiamo combattere.»");
        var b2 = Nodo(bastione, "«Una notte ti vidi vendere il Cuore. Era la tua voce. La tua FACCIA. Contavi le monete. Quando capii che non eri tu, avevo già giurato davanti al giudice. Un forgiato non sa mentire: nessuno dubitò di me.»");
        var b3 = Nodo(bastione, "«Il Casato mi ha messo a guardia della forgia. Se abbandono il posto, il mio nucleo si spegne. Se resto, devo fermare chi entra. Ho fatto i conti milleduecento volte. Finiscono tutti con te che mi abbatti.» Una pausa. «È una bella fine. La preferisco alle altre.»");
        var b4 = Nodo(bastione, "Sembra che sorrida, ma non ha una bocca. «Lo so. Per questo adesso posso colpirti senza paura: so che vincerai. In guardia, piccola spada.»", EffettoDialogo.Attacca);
        var b5 = Nodo(bastione, "«Giusto.» Bastione solleva il maglio. «Mi avresti deluso.»", EffettoDialogo.Attacca);
        Risposta(b1, "Perché hai testimoniato contro di me?", b2, unaVolta: true); Risposta(b1, "Vieni via con me.", b3, unaVolta: true); Risposta(b1, "Ti perdono, Bastione.", b4); Risposta(b1, "Basta parole.", b5);
        forgia.Contenuto.Add(bastione);

        // ===================================================================================================
        //  ATTO V — VOLTA DEL CIELO
        // ===================================================================================================
        var zim = Png("Zim", "commoner", "Un halfling delle Pianure Talenta con gli occhialoni da volo e una penna di dinosauro nel cappello. Guarda la sua carrozza come si guarda un cane malato.", "halfling pilota cocchiere uomo", Genere.Maschile);
        NonAttaccabile(zim, "È l'unico pilota che ti porterebbe. Meglio tenerlo intero.");
        var zm1 = Nodo(zim, "«La Zia Pina è la carrozza più veloce di Sharn! Quando vola. Cioè, adesso no. Le hanno rubato il nucleo elementale. Senza, è una vasca da bagno con delle ambizioni.»");
        var zm2 = Nodo(zim, "«Un nucleo? Ci vorrebbe un elementale dell'aria imbottigliato. Li montano sui forgiati più grossi, giù negli Ingranaggi. Ma chi è così pazzo da chiederlo a uno di loro?»");
        var zm3 = Nodo(zim, "Zim avvita il nucleo al suo posto, sfrattando i piccioni con mille scuse. La Zia Pina tossisce, si scuote e si alza a un palmo dalla piattaforma. «VOLA! Ti porto fin lassù, e anche indietro, quante volte vuoi. Destinazione est!»", EffettoDialogo.AprePassaggio, stanza: stazione);
        var zm4 = Nodo(zim, "«Da noi si dice: se insegui due dinosauri, uno ti mangia. Tu quanti ne insegui? Cinque? Per tutti gli spiriti.»");
        Risposta(zm1, "Dove lo trovo, un nucleo?", zm2); Risposta(zm1, "Devo andare a Volta del Cielo.", zm4, unaVolta: true); Risposta(zm1, "Questo può andare?", zm3, richiede: nucleo, unaVolta: true);
        stazione.Contenuto.Add(zim);

        Meccanismo(giardino, "maschera d'argento", "maschera kessa simbolo simboli", Genere.Femminile, "La maschera: il simbolo di Kessa. Se la guardi di lato, sembra il tuo viso.", 1, "La maschera si illumina di una luce grigia.");
        Meccanismo(giardino, "stella d'argento", "stella ilyana simbolo simboli", Genere.Femminile, "La stella: il simbolo di Ilyana. È l'unica con un diamante vero.", 2, "La stella brilla di luce bianca.");
        Meccanismo(giardino, "martello d'argento", "martello bastione simbolo simboli", Genere.Maschile, "Il martello: il simbolo di Bastione. Il più semplice di tutti.", 3, "Il martello si accende di luce azzurra.");
        Meccanismo(giardino, "zanna d'argento", "zanna varg simbolo simboli", Genere.Femminile, "La zanna: il simbolo di Varg.", 4, "La zanna si tinge di rosso.");
        Meccanismo(giardino, "fiamma d'argento", "fiamma osric simbolo simboli", Genere.Femminile, "La fiamma: il simbolo di Osric. Qualcuno ha provato a grattarla via.", 5, "La fiamma arde, argentea, senza calore.");

        var ilyana = Boss("mage", "Lady Ilyana", "Bellissima, immobile, vestita come il giorno in cui vi conosceste. Attorno alle sue dita l'aria crepita.", "ilyana lady soren maga nobile donna",
            "«Prima che tu mi uccida» dice Ilyana «sappi che il tuo posto a tavola è sempre rimasto apparecchiato.» Le candele si fanno azzurre.");
        ilyana.Genere = Genere.Femminile;
        Statistiche(ilyana, pf: 44, ca: 14, distanza: 40, pp: 12, iniziativa: 2, gs: 4, -1, 2, 1, 5, 3, 2);
        ilyana.Umanoide = true; ilyana.NomeAttacco = "il pugnale d'argento"; ilyana.BonusAttacco = 5; ilyana.DanniN = 1; ilyana.DanniD = 4; ilyana.BonusDanni = 3; ilyana.TipoDanno = TipoDanno.Perforante; ilyana.NumeroAttacchi = 1;
        ilyana.NomeAttaccoDistanza = "un raggio di fuoco"; ilyana.BonusDistanza = 6; ilyana.DanniDistanzaN = 2; ilyana.DanniDistanzaD = 8; ilyana.BonusDanniDistanza = 1; ilyana.TipoDannoDistanza = TipoDanno.Fuoco;
        ilyana.IncantesimoUsi = 1; ilyana.IncantesimoTs = Caratteristica.Destrezza; ilyana.IncantesimoCd = 14; ilyana.IncantesimoDanniN = 4; ilyana.IncantesimoDanniD = 6; ilyana.IncantesimoTipo = TipoDanno.Fulmine; ilyana.IncantesimoAvvelena = false;
        ilyana.IncantesimoTesto = "traccia un arco nell'aria: tutte le candele esplodono in un'unica saetta!";
        ilyana.RitirataUsi = 2; ilyana.RitirataTesto = "svanisce in uno sbuffo di profumo e riappare dall'altra parte della sala.";
        ilyana.TestoMorte = "Ilyana si siede a terra, composta, come a un ricevimento. «Non ho io il Cuore. Me l'ha preso una notte, con la mia stessa faccia.» Indica il medaglione che porta al collo. «Salpa stasera. L'hai già incontrata, sai? Ti ha curato le ferite.»";
        Sconfitta(ilyana, "Ilyana ti adagia sulla sedia vuota in fondo alla tavola e ti versa da bere. «Ecco. Adesso siamo di nuovo tutti.» Le candele si spengono.");
        ilyana.Bottino.Add(chiaveLyrandar); ilyana.Bottino.Add(Monete(40));
        salone.Contenuto.Add(ilyana);
        var spadaVolante = Catalogo.CreaMostro("animated_flying_sword");
        spadaVolante.Nome = "spada da parata"; spadaVolante.Genere = Genere.Femminile; spadaVolante.Sinonimi = "spada volante parata"; spadaVolante.Descrizione = "Una spada da cerimonia che volteggia da sola, in attesa di un inchino o di una gola."; spadaVolante.ClasseArmatura = 14; spadaVolante.TestoMorte = "La spada da parata cade con un tintinnio offeso."; spadaVolante.Resti = "giace sul marmo, ormai soltanto una spada";
        salone.Contenuto.Add(spadaVolante);
        salone.Contenuto.Add(new Trappola { Nome = "glifo di fuoco", Genere = Genere.Maschile, Sinonimi = "glifo fuoco trappola runa", Direzione = Direzione.Est, CdPercezione = 14, CdDisinnesco = 13, CdTiroSalvezza = 13, TiroSalvezza = Caratteristica.Destrezza, DanniN = 3, DanniD = 6, TipoDanno = TipoDanno.Fuoco,
            TestoTrovata = "Sullo stipite della porta a est riluce un glifo sottile: lo studio è sorvegliato dalla magia.", TestoScatto = "Un glifo sullo stipite avvampa in una fiammata!" });

        studio.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "lettera di Ilyana", Genere = Genere.Femminile, Sinonimi = "lettera foglio", DaIspirazione = true, TestoIspirazione = "La rabbia si fa fredda e lucida come una lama.",
            Descrizione = "Non è mai stata spedita. È indirizzata a te: «Kessa ci ha ingannati tutti. A Varg disse che volevi venderci. A Osric promise la Fiamma, a Bastione mostrò il tuo volto, a me offrì di cancellare i debiti di mio padre. Poi rubò il Cuore. Ora ti ha fatto evadere perché tu finisca il lavoro al posto suo: noi quattro siamo gli unici che possono riconoscerla. Finge di essere una guaritrice. Maelin non esiste. La PROMESSA salpa dalla torre a sud del viale. Non ti chiedo perdono. Ti chiedo di vincere.»" });
        var scrigno = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        scrigno.Nome = "scrigno di madreperla"; scrigno.Sinonimi = "scrigno madreperla"; scrigno.Descrizione = "Uno scrigno di madreperla. Sul coperchio: «Per la sesta, se mai tornerà.»";
        var stocco = Magica("stocco", "stocco della Sesta Lama", Genere.Maschile, "stocco sesta lama spada"); stocco.DanniD = 10; stocco.TipoDanno = TipoDanno.Fulmine;
        var scettro = Magica("bastone", "scettro di Siberys", Genere.Maschile, "scettro siberys bastone"); scettro.DanniD = 8; scettro.VersatileD = 10; scettro.TipoDanno = TipoDanno.Radiante;
        scrigno.Contenuto.Add(stocco); scrigno.Contenuto.Add(scettro); scrigno.Contenuto.Add(Pozione("pozione di stelle", "pozione stelle", true)); scrigno.Contenuto.Add(Pozione("pozione d'argento", "pozione argento", true)); scrigno.Contenuto.Add(Frammento("lacrima di Siberys", "lacrima siberys"));
        studio.Contenuto.Add(scrigno);
        portaTorre.Porta = new Porta { Nome = "grata della torre", Descrizione = "Una grata di mithral con il kraken del Casato Lyrandar. Si apre solo con un lasciapassare.", ChiusaAChiave = true, ChiaveId = chiaveLyrandar.Id, CdScasso = 40, CdSfondare = 40 };

        // ===================================================================================================
        //  FINALE
        // ===================================================================================================
        var mercenaria = Catalogo.CreaMostro("bandit");
        mercenaria.Nome = "mercenaria"; mercenaria.Genere = Genere.Femminile; mercenaria.Sinonimi = "mercenaria soldata donna"; mercenaria.Descrizione = "Una veterana dell'Ultima Guerra, pagata per non far salire nessuno. Ha paura, ma ha anche tre figli.";
        Statistiche(mercenaria, pf: 22, ca: 14, distanza: 25, pp: 11, iniziativa: 1, gs: 1, 2, 1, 1, 0, 0, 0);
        mercenaria.NomeAttacco = "la sciabola"; mercenaria.BonusAttacco = 5; mercenaria.DanniN = 1; mercenaria.DanniD = 8; mercenaria.BonusDanni = 2; mercenaria.TipoDanno = TipoDanno.Tagliente; mercenaria.NomeAttaccoDistanza = "la balestra"; mercenaria.BonusDistanza = 4; mercenaria.DanniDistanzaN = 1; mercenaria.DanniDistanzaD = 8; mercenaria.BonusDanniDistanza = 1; mercenaria.TipoDannoDistanza = TipoDanno.Perforante;
        mercenaria.Morale = true; mercenaria.Grido = "«Alt!» La mercenaria ti guarda, poi guarda la nave, confusa. «Ma... non eri già a bordo? Ti ho appena visto salire!»"; mercenaria.Bottino.Add(Pozione("pozione da viaggio", "pozione viaggio"));
        torre.Contenuto.Add(mercenaria);

        var kessa = Boss("spy", "Kessa", "Sei tu. Ogni cicatrice al posto giusto. Solo gli occhi sono sbagliati: cambiano colore a ogni lampo.", "cangiante sosia doppio donna", "");
        kessa.Genere = Genere.Femminile;
        Statistiche(kessa, pf: 70, ca: 15, distanza: 20, pp: 14, iniziativa: 4, gs: 5, 0, 5, 2, 2, 3, 4);
        kessa.Comportamento = Comportamento.Guardingo; Incorruttibile(kessa); kessa.Umanoide = true;
        kessa.Saluto = "«Quattro su quattro. Sapevo che eri la lama migliore: per questo ho scelto te.» La tua voce, in bocca a lei, suona più sicura di quanto sia mai stata.";
        kessa.Ira = "«Peccato. Mi stavo affezionando a questo viso.» Kessa sguaina due pugnali identici a quello che ti misero in mano quella notte.";
        kessa.NomeAttacco = "i pugnali gemelli"; kessa.BonusAttacco = 6; kessa.DanniN = 1; kessa.DanniD = 6; kessa.BonusDanni = 3; kessa.TipoDanno = TipoDanno.Perforante; kessa.NumeroAttacchi = 2;
        kessa.NomeAttaccoDistanza = "una lama da lancio"; kessa.BonusDistanza = 6; kessa.DanniDistanzaN = 1; kessa.DanniDistanzaD = 8; kessa.BonusDanniDistanza = 3; kessa.TipoDannoDistanza = TipoDanno.Perforante;
        kessa.IncantesimoUsi = 1; kessa.IncantesimoTs = Caratteristica.Costituzione; kessa.IncantesimoCd = 14; kessa.IncantesimoDanniN = 3; kessa.IncantesimoDanniD = 6; kessa.IncantesimoTipo = TipoDanno.Veleno; kessa.IncantesimoAvvelena = true;
        kessa.IncantesimoTesto = "ti soffia in viso una polvere che odora di erbe medicinali. La stessa delle sue bende!";
        kessa.RitirataUsi = 2; kessa.RitirataTesto = "si dissolve nel vapore. Per un attimo ci sono tre te sul ponte, poi uno solo, lontano.";
        kessa.TestoMorte = "La trapassi. Kessa ti guarda con i tuoi occhi, piena di stupore. «Volevo solo... sapere... com'era essere qualcuno a cui si vuole bene.»";
        Sconfitta(kessa, "Kessa si inginocchia accanto a te e ti sistema una ciocca di capelli con il tuo stesso gesto. «Riposa. Vivrò io, al posto tuo. Vedrai: nessuno noterà la differenza.»");
        var biglietto = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "biglietto di Maelin", Sinonimi = "biglietto foglio", Descrizione = "La stessa calligrafia del biglietto nella zuppa: «Grazie. Non ce l'avrei mai fatta senza di te. Un'amica.» Sotto, il disegno di una maschera che ride." };
        kessa.Bottino.Add(biglietto);
        var k1 = Nodo(kessa, "«Chiedi pure. Te lo devo. E poi, da domani, dovrò sapere cosa rispondere quando mi chiameranno con il tuo nome.»");
        var k2 = Nodo(kessa, "«Perché eri l'unica cosa vera di quella compagnia. Gli altri erano facili: desideri, paure, debiti. Tu volevi solo riportare a casa dei morti. Non sapevo come si imita, una cosa così. Ci ho provato per tre anni.»");
        var k3 = Nodo(kessa, "«Diecimila voci, e nessuno che le ascolti. I Cannith pagherebbero una nazione per sapere come morì Cyre. E io, con quell'oro, potrei essere chiunque. Perfino te.»");
        var k4 = Nodo(kessa, "Per un istante il viso le trema, e sotto non c'è niente: una pagina bianca. «Non osare.» La voce non è più la tua. «Non osare avere pietà di me!»", EffettoDialogo.Attacca);
        var k5 = Nodo(kessa, "«E cinque.» Sorride con la tua bocca. «Vediamo chi di noi due è la sesta.»", EffettoDialogo.Attacca);
        Risposta(k1, "Perché proprio io?", k2, unaVolta: true); Risposta(k1, "Che cosa vuoi fare del Cuore?", k3, unaVolta: true); Risposta(k1, "Mi fai pena.", k4); Risposta(k1, "Varg. Osric. Bastione. Ilyana.", k5);
        ponte.Contenuto.Add(kessa);

        // Alla casa di guarigione si può riposare a ogni visita. Quando Ilyana è morta, «Maelin» è sparita (codice Inform dell'autore)
        // Maelin sparisce in «initial», prima della descrizione della stanza; la frase arriva subito dopo
        guarigione.CodiceAggiuntivo =
            "maelin_via 0,\n       initial [;\n           if (mo_lady_ilyana has morto && pg_maelin in self) {\n               remove pg_maelin; move og_biglietto_di_maelin to self; self.maelin_via = 1;\n           }\n       ],\n" +
            "       arrival [;\n           long_rest_done = 0;\n           if (self.maelin_via == 1) {\n               self.maelin_via = 2;\n" +
            "               print \"^Il braciere è spento. Sullo sgabello di Maelin c'è solo un grembiule, piegato con cura, e un biglietto.^\";\n           }\n           ArrivalStealth();\n       ]";

        // Un livello all'uscita dalla prigione, poi uno per ciascuno dei primi quattro traditori: Kessa si affronta al 6°
        foreach (var m in new[] { varg, osric, bastione, ilyana }) m.SaleDiLivello = true;
        a.Vittoria.Tipo = TipoVittoria.SconfiggereMostro;
        a.Vittoria.BersaglioId = kessa.Id;
        return a;
    }

    // --- Aiuti per scrivere l'avventura --------------------------------------------------------------------

    private static void Dettaglio(Stanza s, string parole, string descr) => s.Dettagli.Add(new DettaglioScena { Parole = parole, Descrizione = descr });

    private static Oggetto Chiave(string nome, string sinonimi, string descr) =>
        new() { Tipo = TipoOggetto.Chiave, Nome = nome, Genere = Genere.Femminile, Sinonimi = sinonimi, Descrizione = descr };

    private static Oggetto Pozione(string nome, string sinonimi, bool superiore = false) =>
        new() { Tipo = TipoOggetto.Pozione, Nome = nome, Genere = Genere.Femminile, Sinonimi = sinonimi, Superiore = superiore, Descrizione = superiore ? "Una pozione di guarigione superiore (4d4+4 PF)." : "Una pozione di guarigione (2d4+2 PF)." };

    private static Oggetto Magica(string modello, string nome, Genere genere, string sinonimi)
    {
        var o = Catalogo.CreaArma(modello);
        o.Nome = nome; o.Genere = genere; o.Plurale = false; o.Sinonimi = sinonimi; o.CodiceAggiuntivo = ArmaMagica;
        return o;
    }

    private static Oggetto Frammento(string nome, string sinonimi) =>
        new() { Tipo = TipoOggetto.Generico, Nome = nome, Genere = nome.StartsWith("frammento") ? Genere.Maschile : Genere.Femminile, Sinonimi = sinonimi, Importante = true, CodiceAggiuntivo = FrammentoUsa,
                Descrizione = "Un cristallo dorato, caduto dall'Anello nel cielo. È tiepido e vibra appena. (Scrivi USA per assorbirne l'energia.)" };

    private static Personaggio Png(string nome, string modello, string descr, string sinonimi, Genere genere)
    {
        var p = Catalogo.CreaPersonaggio(modello);
        p.Nome = nome; p.NomeProprio = true; p.Descrizione = descr; p.Sinonimi = sinonimi; p.Genere = genere;
        return p;
    }

    private static Mostro Boss(string modello, string nome, string descr, string sinonimi, string grido)
    {
        var m = Catalogo.CreaMostro(modello);
        m.Nome = nome; m.NomeProprio = true; m.Genere = Genere.Maschile; m.Descrizione = descr; m.Sinonimi = sinonimi; m.Grido = grido;
        m.NonMorto = false; m.FugaAgile = false; m.Morale = false; m.TempraNonMorta = false;
        return m;
    }

    /// <summary>Il testo della sconfitta contro un boss (proprietà testo_sconfitta del motore).</summary>
    private static void Sconfitta(Mostro m, string testo) => m.CodiceAggiuntivo = "testo_sconfitta " + Generazione.TestoInform.Virgolettata(testo);

    /// <summary>Attaccarlo stampa una frase e non succede altro.</summary>
    private static void NonAttaccabile(Mostro m, string frase) => m.CodiceAggiuntivo = "before [; Attack, Fight: \"" + frase + "\"; ]";

    /// <summary>Guardingo che non si lascia intimidire, convincere né ingannare: si può solo parlargli o combattere.</summary>
    private static void Incorruttibile(Mostro m) { m.CdIntimidire = m.CdPersuadere = m.CdIngannare = 99; m.Prezzo = 0; }

    private static void Meccanismo(Stanza s, string nome, string sinonimi, Genere genere, string descr, int ordine, string attivazione) =>
        s.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Meccanismo, Nome = nome, Sinonimi = sinonimi, Genere = genere, Descrizione = descr, Ordine = ordine, TestoAttivazione = attivazione });

    private static NodoDialogo Nodo(Mostro m, string testo, EffettoDialogo effetto = EffettoDialogo.Nessuno, Oggetto? oggetto = null, int quantita = 0, Stanza? stanza = null)
    {
        var n = new NodoDialogo { Testo = testo, Effetto = effetto, OggettoId = oggetto?.Id ?? stanza?.Id, Quantita = quantita };
        m.Dialogo.Add(n);
        return n;
    }

    private static void Risposta(NodoDialogo da, string testo, NodoDialogo verso, NodoDialogo? seFallisce = null, Abilita? prova = null, int cd = 12, int costo = 0, Oggetto? richiede = null, bool unaVolta = false) =>
        da.Risposte.Add(new RispostaDialogo { Testo = testo, SuccessoId = verso.Id, FallimentoId = seFallisce?.Id, Prova = prova, Cd = cd, Costo = costo, RichiedeId = richiede?.Id, UnaVolta = unaVolta });
}
