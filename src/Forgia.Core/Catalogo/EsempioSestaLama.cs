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
    /// «La Sesta Lama»: una storia di vendetta a Sharn (Eberron) in trentasette stanze, dal 1° al 6° livello.
    /// È l'esempio che usa tutte le possibilità dell'editor: dialoghi, negozi, enigmi, trappole, fulcri, evocazioni e codice Inform.
    /// Non è lineare: dalla prigione si esce per due vie, i traditori si affrontano in qualunque ordine (i loro punti ferita seguono il livello
    /// dell'eroe) e ciascuno si può sconfiggere, ingannare o risparmiare. Chi viene risparmiato aiuta nel finale, che ha tre conclusioni.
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
                "Sotto di te Sharn accende le sue mille finestre. Da trentadue giorni porti addosso cinque nomi come cinque schegge. Li ripeti piano, uno alla volta, per sentire se fanno ancora male. " +
                "Poi dici il sesto: il tuo.\n\n" +
                "Le Sei Lame non esistono più. Ma la sesta, finalmente, sa per che cosa taglia.\n\n" +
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
            "Una grata nel pavimento scende verso un rumore d'acqua. A nord, dietro una tenda, c'è il guardaroba.");
        posto.IndizioCd = 8; posto.IndizioTesto = "Il sergente ha il sonno leggero: se fai in fretta non si accorgerà di te, ma non potrai restare qui a lungo.";
        posto.UscitaSorvegliata = Direzione.Giu; posto.CdSorvegliata = 8;
        posto.CodiceAggiuntivo = "on_wake [ s; if (s == 0) print \"^Il sergente grugnisce, apre un occhio, poi tutti e due. ~Ma che... EVASIONE!~^\"; ]";
        Dettaglio(posto, "tavolo, carte", "Una mano di Conquista lasciata a metà. Chiunque giocasse il Re di Galifar stava perdendo. Come sempre.");

        var guardaroba = Stanza(a, "Guardaroba della Guardia", 660, 300,
            "Una stanzetta stipata di divise appese come impiccati. C'è odore di naftalina e di calzini. Su un leggio è aperto il registro delle visite; una porticina, a est, dà sul cortile.");
        Dettaglio(guardaroba, "calzini, naftalina, leggio", "Qualcuno ha appeso un cartello: «CHI RUBA I CALZINI DEL SERGENTE FA IL TURNO DI NOTTE.» Sotto, una firma: «Hobb, turno di notte.»");

        var cortile = Stanza(a, "Cortile della Guarnigione", 900, 300,
            "Un cortile stretto tra muri altissimi, sotto una pioggia sottile. In mezzo, un patibolo nuovo di zecca: l'hanno montato per te, e hanno usato legno buono. " +
            "A sud-est, un portone ferrato dà sul mercato.");
        cortile.TestoPrimoIngresso = "Il cappio oscilla nel vento, della misura giusta. È strano vedere quanto lavoro c'è dietro la propria morte.";
        Dettaglio(cortile, "patibolo, cappio, legno, forca", "Quercia di Aundair, piallata a mano. Sulla botola qualcuno ha scritto col gesso: «Ore 6. Puntuali.»");
        Dettaglio(cortile, "pioggia, muri, muro", "Trenta metri di pietra liscia. Il portone è una compagnia migliore.");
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
            "a sud-est un montacarichi cala negli Ingranaggi; a sud-ovest un vicolo porta al campo dei profughi di Cyre. A ovest c'è il canale della cisterna, a nord-ovest il portone della Guarnigione. Una scala scende alla Fossa, un'altra sale alla stazione delle carrozze volanti.");
        mercato.TestoPrimoIngresso = "Aria. Rumore. Un troll che vende ombrelli per poco non ti calpesta. Nessuno ti degna di uno sguardo: a Dura Inferiore gli evasi sono una clientela come un'altra.\n\n" +
            "Ti guardi le mani. Tremano. Non di freddo. Cinque nomi.";
        mercato.SaleDiLivello = LivelloStanza.AllArrivo;
        Dettaglio(mercato, "torri, guglie, ponti, cielo", "Lassù, oltre le nubi, brilla Volta del Cielo: palazzi che galleggiano sopra le torri, tenuti su dalla magia e dall'arroganza. Ilyana abita là.");
        Dettaglio(mercato, "bancarelle, bancarella, funghi, folla, goblin, orchi, forgiati", "Si vende di tutto: funghi, amuleti contro le nebbie della Landa Gemente, pezzi di forgiato. Alcuni dei forgiati in fila li guardano in silenzio.");
        Dettaglio(mercato, "troll, ombrelli", "«Ombrello? Ripara da quello che buttano giù dai piani alti.» Un affare, per chi vive quaggiù.");

        var guarigione = Stanza(a, "Casa di guarigione", 900, 500,
            "Una stanza calda che profuma di erbe e lenzuola pulite. Il grifone del Casato Jorasco è dipinto sopra la porta, un po' storto. Due letti, un braciere e mazzi di radici appesi alle travi.", sicura: true);
        Dettaglio(guarigione, "grifone, insegna, simbolo", "Il grifone di Jorasco. La vernice è fresca: lo stemma è stato dipinto da poco.");
        Dettaglio(guarigione, "letti, letto, coperta, braciere", "Il letto più vicino al braciere è preparato. Sembra che ti aspettassero.");

        var campo = Stanza(a, "Campo dei profughi", 420, 740,
            "Tende cucite con bandiere di Cyre, tirate tra i piloni di una torre. Vivono qui da quattro anni, e hanno ancora i bauli pronti vicino all'ingresso, come se la patria potesse richiamarli da un momento all'altro. " +
            "Su un muro ci sono centinaia di nomi scritti col carbone: quelli di chi non è mai arrivato. Il mercato è a nord-est.");
        campo.TestoPrimoIngresso = "Tre anni fa promettesti a questa gente di riportare il Cuore. Alcuni ti riconoscono. Nessuno dice niente, ed è peggio.";
        Dettaglio(campo, "nomi, muro, carbone", "Ogni nome ha una data, sempre la stessa: 20 olarune 994. Il Giorno del Lutto. In basso qualcuno ha aggiunto il tuo, poi l'ha cancellato, poi l'ha riscritto.");
        Dettaglio(campo, "tende, bandiere, bauli, baule", "La corona e la campana di Cyre, sbiadite dalla pioggia. I bauli sono chiusi con lo spago.");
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
            "Una scala di ferro scende in un vestibolo tappezzato di manifesti strappati. Su tutti lo stesso volto ferino e lo stesso nome: ZANNA ROSSA, CENTO VITTORIE. Il pavimento trema al ritmo di una folla invisibile. A sud, un cancello dà sull'arena; a ovest, dal serraglio, arrivano versi poco rassicuranti.");
        Dettaglio(anticamera, "manifesti, manifesto, volto", "Varg. Ti insegnò a combattere sporco, in una trincea del Thrane. «Se combatti pulito, muori pulito.» Sorride, nel ritratto.");

        var serraglio = Stanza(a, "Serraglio della Fossa", 420, 960,
            "Gabbie, paglia e un odore che ha una sua personalità. Quasi tutte le gabbie sono vuote. Quella in fondo, no: ha la porta aperta, e non da poco. Un cartello avverte: NON FISSARE IL GENERALISSIMO.");
        serraglio.TestoSuperata = "Nel serraglio torna la calma. Una piuma scende piano, con molta dignità.";
        Dettaglio(serraglio, "gabbie, gabbia, paglia, cartello", "Sotto, in piccolo: «E NON DIRGLI CHE È UNA GALLINA.»");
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
            "Era una cappella della Fiamma Argentea. Il braciere d'argento al centro è freddo, e sull'altare qualcuno ha rovesciato cera nera. Dietro l'altare si intravede un reliquiario; davanti, tre candele votive, spente, e una targa d'ottone. Tra le panche spezzate cresce l'erba.");
        Dettaglio(cappella, "braciere, cenere", "La Fiamma che qui ardeva da duecento anni si è spenta la notte del tuo arresto. Osric era di turno.");
        Dettaglio(cappella, "panche, erba, cera", "La cera nera forma un disegno: una goccia di sangue con dentro un teschio di drago. Il Sangue di Vol.");

        cappella.EnigmaChiusa = "Sotto l'altare c'è una lastra con tre fori anneriti, uno per candela. È chiusa.";
        cappella.EnigmaRisolto = "Le tre fiammelle si piegano insieme verso l'altare, come se qualcuno avesse trattenuto il respiro. La lastra scivola di lato: una scala scende nel buio.";
        cappella.EnigmaErrore = "Uno spiffero gelido spegne tutte le candele.";
        cappella.EnigmaDopo = "Sotto l'altare, una scala scende nell'ossario.";

        var ossario = Stanza(a, "Ossario", 1400, 300,
            "Le pareti sono fatte di teschi, disposti con un ordine quasi affettuoso. Qui la Fiamma seppelliva i suoi. In un angolo c'è un confessionale di quercia; in fondo, una teca d'argento. Un cunicolo sale a nord-ovest, verso una luce rossa.", buia: true);
        ossario.IndizioCd = 13; ossario.IndizioTesto = "Un confessionale, sottoterra, in un ossario. Chi dovrebbe confessarsi? E perché non ha un filo di polvere?";
        ossario.UscitaSorvegliata = Direzione.NordOvest; ossario.CdSorvegliata = 12;
        ossario.CodiceAggiuntivo = "on_wake [ s; if (s == 0) print \"^La grata del confessionale si apre in un sorriso. Ha molti denti. ~Dimmi, creatura~ gorgoglia. ~Da quanto non ti confessi?~^\"; ]";
        Dettaglio(ossario, "teschi, teschio, pareti", "Ognuno ha una fiammella incisa sulla fronte. Uno, il più piccolo, porta un nome: Halden. Era la sorella di Osric.");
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
            "Il montacarichi scende per un tempo interminabile, finché l'aria sa di ferro e di zolfo. Gli Ingranaggi: le viscere di fuoco su cui Sharn digerisce se stessa. Fiumi di lava domata alimentano fonderie grandi come quartieri. A sud una porta circolare porta il martello del Casato Cannith; a est si apre un vecchio deposito. Il montacarichi risale al mercato, a nord-ovest.");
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
            "File di forgiati dismessi, seduti spalla a spalla contro il muro con la testa china, come reclute che aspettano il treno. A ognuno hanno tolto qualcosa: un braccio, il petto, il nome. In fondo c'è una cassa con il sigillo del Casato Cannith; a sud, una grata chiude un condotto da cui esce vapore.", buia: true);
        deposito.IndizioCd = 11; deposito.IndizioTesto = "Uno dei forgiati non ha polvere sulle spalle.";
        deposito.CodiceAggiuntivo = "on_wake [ s; if (s == 0) print \"^Due occhi azzurri si accendono nel buio. ~Conflitto... in corso?~ chiede una voce arrugginita. Il forgiato si alza. Per lui la guerra non è mai finita.^\"; ]";
        Dettaglio(deposito, "file, dismessi, teste, muro", "Li costruirono per una guerra e poi li congedarono con una stretta di mano. Molti non avevano più la mano.");

        var condotto = Stanza(a, "Condotto del vapore", 1400, 1080,
            "Un tubo di rame largo quanto una strada, pieno di nebbia bollente. Su una cassa rovesciata è in corso una partita a carte. Il tubo riporta al deposito, a nord, e a sud-ovest finisce davanti a un bagliore di fucina.");
        condotto.TestoSuperata = "Il vapore si dirada, un po' offeso.";
        Dettaglio(condotto, "carte, partita, cassa, mazzo", "Le carte sono fradice. Un re di Galifar si sta sciogliendo in faccia a una regina.");
        Dettaglio(condotto, "tubo, rame, vapore, nebbia", "Un bypass di manutenzione. I Cannith non ci mandano più nessuno: tornavano tutti bolliti.");
        var forgia = Stanza(a, "Forgia di Cenere Nera", 1160, 1260,
            "Il cuore proibito degli Ingranaggi: una forgia della creazione, abbastanza grande da partorire un esercito. Sagome di forgiati mai nati pendono dai ganci come abiti in un armadio. L'aria trema davanti alla bocca del fuoco.");
        forgia.TestoSuperata = "La forgia, senza chi la custodisce, comincia a raffreddarsi. I mai nati resteranno tali.";
        Dettaglio(forgia, "sagome, ganci, stampi", "Stampi di dita, di volti. Uno ha il tuo profilo: lo aveva scolpito lui, per ricordarsi di te.");

        // --- In alto ---
        var stazione = Stanza(a, "Stazione delle carrozze", 1700, 700,
            "Una piattaforma di vento a mezzo miglio da terra. Tra le torri sfrecciano le carrozze volanti, barche eleganti senza acqua sotto, e in lontananza il treno folgore entra ad Approdo di Tavick in una corona di scintille. All'ormeggio dondola una vecchia carrozza scrostata. A nord una passerella porta al binario del treno.");
        stazione.EnigmaChiusa = "Tra te e Volta del Cielo c'è solo aria. Tanta. Ti serve una carrozza.";
        stazione.EnigmaDopo = "La carrozza di Zim ronza, pronta a partire verso est.";
        Dettaglio(stazione, "carrozza, barca, ormeggio", "La ZIA PINA, dice la scritta sulla prua. Dove dovrebbe esserci il nucleo elementale c'è un buco con dentro un nido di piccioni.");
        Dettaglio(stazione, "treno, folgore, torri, vento", "Il treno folgore corre su una fila di pietre, senza toccarle. Un elementale dell'aria lo trascina urlando. I passeggeri lo chiamano progresso.");

        var binario = Stanza(a, "Binario del treno folgore", 1700, 500,
            "Una banchina sospesa, battuta dal vento e dalle scintille. Il treno folgore fa il giro delle torri senza mai spegnersi e si ferma qui per il tempo di uno starnuto. In coda c'è un vagone merci con il martello dei Cannith.");
        binario.EnigmaChiusa = "Il controllore ti si mette davanti con la paletta alzata. «Senza biglietto si vola. Verso il basso.»";
        binario.EnigmaDopo = "Il vagone di coda, a nord, è a portata di salto.";
        Dettaglio(binario, "treno, scintille, pietre, vagone", "Ogni vagone galleggia sopra pietre cariche di fulmine. Se le tocchi, dicono, vedi tuo nonno. Anche se è vivo.");

        var vagone = Stanza(a, "Vagone merci Cannith", 1700, 300,
            "Casse inchiodate, cinghie, e il ronzio del fulmine sotto le assi. Una cassa è già stata forzata: nella paglia resta l'impronta tonda di una sfera. In un angolo, un facchino d'acciaio sta in piedi, spento, con un'etichetta appesa al collo. Una botola sale sul tetto; la banchina è a sud, a ogni giro.");
        vagone.TestoPrimoIngresso = "Salti. Il treno riparte prima che i tuoi stivali tocchino le assi, e Sharn diventa una striscia di luci.";
        vagone.IndizioCd = 11; vagone.IndizioTesto = "L'etichetta al collo del facchino dice: «IN CASO DI FURTO, SI SVEGLIA.»";
        vagone.CodiceAggiuntivo = "on_wake [ s; if (s == 0) print \"^Il facchino d'acciaio solleva la testa. ~BIGLIETTO~ tuona. Non sembra una domanda.^\"; ]";
        Dettaglio(vagone, "paglia, impronta, sfera, casse", "«Nucleo elementale di scorta. Fragile. Offende facilmente.» La sfera non c'è più. Impronte di fango salgono verso la botola.");

        var tetto = Stanza(a, "Tetto del treno folgore", 1700, 100,
            "Vento. Solo vento, e torri che ti passano accanto a un braccio di distanza. Il tetto del vagone è largo tre passi e bagnato di pioggia. Ogni tanto arriva un ponte, e bisogna ricordarsi di abbassare la testa.");
        tetto.TestoSuperata = "Un ponte passa a un palmo dalla tua testa. Ti abbassi, ridi, e ti accorgi che non ridevi da trentadue giorni.";
        Dettaglio(tetto, "torri, ponte, ponti, vento", "Da qui Sharn è bellissima. È la velocità: non fa in tempo a vedersi il resto.");
        var nubi = Stanza(a, "Viale delle Nubi", 1940, 700,
            "Volta del Cielo. La strada è di marmo bianco e galleggia nel nulla. Siepi di rose gelate, musica d'arpa, gente bellissima che finge di non vedere le tue cicatrici. Sotto, molto sotto, le nubi nascondono tutto ciò che è brutto: cioè la città. A nord la villa degli ir'Soren; a nord-est le sue cucine, da cui esce un profumo di arrosto; a ovest la carrozza di Zim; a sud, una torre d'attracco del Casato Lyrandar.");
        Dettaglio(nubi, "siepi, rose, marmo", "Le rose non appassiscono: un artefice le visita ogni notte. Costa quanto un anno di cibo per Dura Inferiore.");
        Dettaglio(nubi, "gente, musica, nobili", "Una dama si porta un fazzoletto profumato al naso. Le sorridi. Cambia strada.");

        var giardino = Stanza(a, "Giardino dei Simboli", 1940, 500,
            "Un giardino pensile silenzioso. Davanti alla villa si alza un cancello di vetro, e nel vetro sono incastonati cinque simboli d'argento: la fiamma, la maschera, la zanna, la stella e il martello. Sotto, una scritta elegante: «Chi mi conosce sa in quale ordine nacque la nostra leggenda.»");
        giardino.EnigmaChiusa = "Il cancello di vetro non si scalfisce nemmeno. I cinque simboli attendono.";
        giardino.EnigmaRisolto = "I cinque simboli si accendono insieme. Al centro del cancello ne appare un sesto, una spada, incrinata da parte a parte. La tua. Poi il vetro si scioglie in nebbia.";
        giardino.EnigmaErrore = "Un rintocco di cristallo, quasi una risata. I simboli si spengono.";
        giardino.EnigmaDopo = "Del cancello non resta che un velo di nebbia.";
        Dettaglio(giardino, "cancello, vetro, scritta, simboli, simbolo", "Cinque simboli per cinque Lame: la maschera di Kessa, la stella di Ilyana, il martello di Bastione, la zanna di Varg, la fiamma di Osric. Il tuo non c'è. L'ordine... lo scriveste nero su bianco, il giorno del patto.");

        var cucine = Stanza(a, "Cucine di villa ir'Soren", 2180, 500,
            "Rame lucidato, dodici fuochi accesi e una cena per cento invitati che non verranno. Nell'aria i coltelli affettano da soli, a tempo. Un montavivande, a nord-ovest, sale nel salone; la porta dei fornitori, a sud-ovest, dà sul viale.");
        cucine.TestoSuperata = "I fuochi si abbassano. Il brasato, purtroppo, è perduto.";
        Dettaglio(cucine, "fuochi, brasato, cena, rame, arrosto", "Cento porzioni ogni sera, da trentadue sere. Ilyana non scende mai ad assaggiarle. Poi finiscono nei canali di Dura Inferiore: i ratti, laggiù, sono intenditori.");
        var salone = Stanza(a, "Salone di Ilyana", 1940, 300,
            "Una sala da ballo senza soffitto, aperta sull'Anello di Siberys. Cento candele galleggiano nell'aria. Su un cavalletto c'è un ritratto: le Sei Lame, il giorno della prima vittoria. La tua figura è stata coperta con una mano di nero. A est c'è la porta di uno studio.");
        salone.TestoPrimoIngresso = "Ilyana ir'Soren posa il calice. Ha lo stesso vestito del ritratto. «Finalmente. Ho fatto aggiungere un posto a tavola.» ";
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
            "L'aeronave si stacca dalla torre e Sharn sprofonda sotto di te, una foresta di pietra e di luci. La pioggia evapora contro l'anello di fuoco in nuvole di vapore. Non c'è più nessun posto dove andare. Per nessuno dei due. A est, la porta della plancia.");
        ponte.TestoPrimoIngresso = "Appoggiata al parapetto c'è Maelin, la guaritrice, con il Cuore di Cyre in grembo. «Quanto ci hai messo» dice. Poi il suo volto scorre come acqua, e davanti a te ci sei tu: le tue cicatrici, i tuoi occhi, il tuo sorriso del ritratto.";
        Dettaglio(ponte, "cuore, cristallo", "Pulsa piano tra le sue mani. Le voci di Cyre sussurrano un nome. Il tuo.");
        Dettaglio(ponte, "parapetto, pioggia, sharn", "Un miglio di vuoto. A Sharn lo chiamano «il lungo addio».");
        var plancia = Stanza(a, "Plancia della Promessa", 2420, 900,
            "Una cupola di vetro sulla prua, piena di pioggia e di lampi. Al timone c'è la pilota; intorno a lei, incise nel legno, tutte le rotte di Khorvaire partono da un unico punto e non tornano mai.");
        Dettaglio(plancia, "rotte, legno, cupola, timone, lampi", "Una rotta porta a sud-est e si ferma in mezzo a una macchia grigia: la Landa Gemente. Qualcuno ci ha appoggiato sopra il pollice, molte volte. Il legno è consumato.");
        a.StanzaInizialeId = cella.Id;

        // ===================================================================================================
        //  USCITE
        // ===================================================================================================
        var portaCella = Collega(a, cella, Direzione.Est, corridoio);
        Collega(a, corridoio, Direzione.Est, posto);
        Collega(a, posto, Direzione.Giu, cisterna);
        var saracinesca = Collega(a, cisterna, Direzione.Est, mercato);
        Collega(a, posto, Direzione.Nord, guardaroba);
        Collega(a, guardaroba, Direzione.Est, cortile);
        var portoneGuardia = Collega(a, cortile, Direzione.SudEst, mercato);
        Collega(a, mercato, Direzione.SudOvest, campo);
        Collega(a, mercato, Direzione.Nord, guarigione);
        Collega(a, mercato, Direzione.Sud, taverna);
        Collega(a, mercato, Direzione.Est, bottega);
        Collega(a, mercato, Direzione.Giu, anticamera);
        Collega(a, anticamera, Direzione.Sud, fossa);
        Collega(a, anticamera, Direzione.Ovest, serraglio);
        Collega(a, fossa, Direzione.Ovest, tana);
        Collega(a, mercato, Direzione.NordEst, viale);
        Collega(a, viale, Direzione.Est, cappella);
        var scalaOssario = Collega(a, cappella, Direzione.Giu, ossario);
        Collega(a, ossario, Direzione.NordOvest, cripta);
        var portaMausoleo = Collega(a, viale, Direzione.Nord, galleria);
        Collega(a, galleria, Direzione.Nord, cripta);
        Collega(a, mercato, Direzione.SudEst, gola);
        Collega(a, gola, Direzione.Est, deposito);
        var portaGola = Collega(a, gola, Direzione.Sud, fonderia);
        var portone = Collega(a, fonderia, Direzione.Sud, forgia);
        var grataCondotto = Collega(a, deposito, Direzione.Sud, condotto);
        Collega(a, condotto, Direzione.SudOvest, forgia);
        Collega(a, mercato, Direzione.Su, stazione);
        var rotta = Collega(a, stazione, Direzione.Est, nubi);
        Collega(a, stazione, Direzione.Nord, binario);
        var salitaTreno = Collega(a, binario, Direzione.Nord, vagone);
        Collega(a, vagone, Direzione.Su, tetto);
        Collega(a, nubi, Direzione.NordEst, cucine);
        var montavivande = Collega(a, cucine, Direzione.NordOvest, salone);
        Collega(a, nubi, Direzione.Nord, giardino);
        var cancello = Collega(a, giardino, Direzione.Nord, salone);
        Collega(a, salone, Direzione.Est, studio);
        var portaTorre = Collega(a, nubi, Direzione.Sud, torre);
        Collega(a, torre, Direzione.Est, ponte);
        var portaPlancia = Collega(a, ponte, Direzione.Est, plancia);
        cappella.EnigmaUscitaId = scalaOssario.Id;
        binario.EnigmaUscitaId = salitaTreno.Id;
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
        var h6 = Nodo(hobb, "Hobb tossisce, ci pensa, tossisce di nuovo. «Miele e salvia, dici? Mia moglie dice zolfo.» Si sfila la chiave dal collo. «Nessuno mi chiede mai come sto. Prendi. E copriti, che fuori piove.»", EffettoDialogo.Pacifica);
        Risposta(h1, "Quella tosse non mi piace. Miele e salvia, e niente umidità.", h6, h1, Abilita.Medicina, 12, unaVolta: true);
        Risposta(h6, "Grazie, Hobb. Dico sul serio.", h5);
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
        var t5 = Nodo(tam, "«Oh, un'altra via c'è: la porta. Nel guardaroba, a nord del posto di guardia, ci sono le divise. Il caporale Rusk, in cortile, non ha mai guardato in faccia nessuno sopra il colletto. E già che ci sei, da' un'occhiata al registro delle visite: è una lettura interessante.»");
        Risposta(t1, "Cinque persone devono morire.", t4, unaVolta: true);
        Risposta(t1, "Non mi piace l'acqua. C'è un'altra strada?", t5);
        var t6 = Nodo(tam, "«Io? Ho costruito la serratura di questa prigione.» Ammicca. «È per questo che resto: un artigiano non abbandona un lavoro ben fatto.»");
        Risposta(t1, "Perché ti hanno messo dentro?", t6, unaVolta: true);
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

        var divisa = new Oggetto
        {
            Tipo = TipoOggetto.Generico,
            Nome = "divisa della Guardia",
            Genere = Genere.Femminile,
            Sinonimi = "divisa uniforme guardia",
            Importante = true,
            Descrizione = "Una divisa verde e nera, di una taglia che non è la tua. Se nessuno guarda sopra il colletto, può funzionare."
        };
        var registro = new Oggetto
        {
            Tipo = TipoOggetto.Generico,
            Nome = "registro delle visite",
            Sinonimi = "registro visite libro",
            Importante = true,
            Descrizione = "Trentuno righe, una per sera: «Maelin, Casato Jorasco, cure ai prigionieri.» La firma, però, cambia. Il primo giorno è la grafia di Varg. Poi quella di Osric. Poi quella di Ilyana. L'ultima sera è la tua. Chiunque sia Maelin, si allena."
        };
        guardaroba.Contenuto.Add(divisa); guardaroba.Contenuto.Add(registro);

        var chiaveGuarnigione = Chiave("chiave del portone", "chiave portone guarnigione", "Una chiave lunga una spanna. Apre l'unica porta di Sharn da cui tutti vogliono uscire.");
        portoneGuardia.Porta = new Porta { Nome = "portone della Guarnigione", Genere = Genere.Maschile, Descrizione = "Quercia e ferro. Da questa parte ci sono molti graffi.", ChiusaAChiave = true, ChiaveId = chiaveGuarnigione.Id, CdScasso = 16, CdSfondare = 20 };
        var rusk = Png("Rusk", "guard", "Un caporale con i baffi incerati e gli occhi fissi sul tuo colletto. Gioca a dadi contro se stesso, e bara.", "caporale guardia uomo rusk", Genere.Maschile);
        Statistiche(rusk, pf: 9, ca: 12, distanza: 15, pp: 10, iniziativa: 0, gs: 0, 1, 0, 1, 0, 0, 0);
        rusk.Comportamento = Comportamento.Guardingo; rusk.NomeAttacco = "la daga d'ordinanza"; rusk.BonusAttacco = 3; rusk.DanniN = 1; rusk.DanniD = 4; rusk.BonusDanni = 1; rusk.TipoDanno = TipoDanno.Perforante; rusk.NomeAttaccoDistanza = "";
        rusk.Saluto = "«Alto là» dice il caporale ai suoi dadi. «Parola d'ordine.»";
        rusk.Ira = "Rusk alza finalmente gli occhi sopra il tuo colletto. «Ma tu... tu sei la cella numero sei!»";
        rusk.Fuga = "Rusk raccoglie i dadi, perde la chiave e corre dentro a dare l'allarme nella direzione sbagliata.";
        rusk.Informazioni = "«Passa, passa. Hai interrotto una mano vincente.»"; rusk.CdIntimidire = 12; rusk.CdPersuadere = 13; rusk.CdIngannare = 12;
        rusk.TestoMorte = "Rusk si siede sui gradini del patibolo. «Doppio uno» mormora. «Lo sapevo.»";
        rusk.Bottino.Add(chiaveGuarnigione); rusk.Bottino.Add(Monete(7));
        var rk1 = Nodo(rusk, "«La parola d'ordine, ho detto. O i dadi. Accetto entrambi.»");
        var rk2 = Nodo(rusk, "Rusk controlla il colletto. Il colletto è in ordine. «Cambio della guardia. Era ora.» Ti allunga la chiave. «Lasciala nel solito posto.»", EffettoDialogo.DaOggetto, chiaveGuarnigione);
        var rk3 = Nodo(rusk, "«EVASIONE?» I baffi gli si raddrizzano da soli. «Tocca a me! Finalmente tocca a me!»", EffettoDialogo.Fugge);
        var rk4 = Nodo(rusk, "Mentre lui conta i punti, la chiave cambia tasca. «Hai vinto» sospira. «Non so che cosa, ma hai vinto.»", EffettoDialogo.DaOggetto, chiaveGuarnigione);
        var rk5 = Nodo(rusk, "Rusk ti guarda in faccia. È la prima volta che lo fa con qualcuno, e gli va malissimo. «ALLARME!»", EffettoDialogo.Attacca);
        var rk6 = Nodo(rusk, "I dadi cadono male. «Doppio sei. Per me.» Sembra dispiaciuto. «Riprova con la parola d'ordine.»");
        Risposta(rk1, "(Ti sistemi la divisa.) Cambio della guardia.", rk2, richiede: divisa);
        Risposta(rk1, "C'è un'evasione, di sotto, e il sergente dorme. Corri!", rk3, rk5, Abilita.Persuasione, 12, unaVolta: true);
        Risposta(rk1, "La parola d'ordine è «calzini». L'ha cambiata Hobb.", rk2, rk5, Abilita.Inganno, 12, unaVolta: true);
        Risposta(rk1, "Tiro io. (Giochi, e intanto allunghi l'altra mano.)", rk4, rk6, Abilita.RapiditaDiMano, 13, unaVolta: true);
        Risposta(rk1, "La parola d'ordine è questa. (Attacchi.)", rk5);
        cortile.Contenuto.Add(rusk);
        var ratto = Catalogo.CreaMostro("giant_rat");
        ratto.Nome = "ratto delle fogne"; ratto.Genere = Genere.Maschile; ratto.Sinonimi = "ratto topo fogne"; ratto.Descrizione = "Grande come un cane e molto meno affettuoso.";
        ratto.Grido = "Un ratto enorme ti soffia contro, con gli occhi rossi nella luce.";
        // tarato come Hobb e il sergente: chi esce dalla cella ha ancora le ferite della prigione
        ratto.BonusAttacco = 3; ratto.DanniN = 1; ratto.DanniD = 4; ratto.BonusDanni = 0;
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
        var nucleo = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "nucleo elementale", Sinonimi = "nucleo elementale sfera forgia", Importante = true, Descrizione = "Una sfera di vetro in cui vortica un piccolo elementale dell'aria. Era il respiro della forgia, e Bastione lo custodiva nel petto. Potrebbe spingere qualcos'altro." };
        var nucleoScorta = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "sfera di scorta", Genere = Genere.Femminile, Sinonimi = "sfera scorta nucleo elementale cannith", Importante = true, Descrizione = "Un elementale dell'aria in una sfera di vetro, con il marchio Cannith e un'etichetta: «Offende facilmente.» Ti fa una linguaccia." };
        var chiaveLyrandar = Chiave("lasciapassare Lyrandar", "lasciapassare lyrandar chiave medaglione", "Un medaglione con il kraken del Casato Lyrandar, sagomato come una chiave. Permette di imbarcarsi sulla PROMESSA.");
        chiaveLyrandar.Genere = Genere.Maschile;
        // Ogni Lama portava una spilla uguale. Prenderla fa salire di livello, comunque sia finita: vale per chi è stato sconfitto e per chi è stato risparmiato
        Oggetto Spilla(string di, string ricordo) => new()
        {
            Tipo = TipoOggetto.Generico,
            Nome = "spilla di " + di,
            Genere = Genere.Femminile,
            Sinonimi = "spilla lama " + di.ToLowerInvariant(),
            Importante = true,
            SaleDiLivello = true,
            Descrizione = "Una piccola lama d'argento con sei tacche. " + ricordo
        };
        var spillaVarg = Spilla("Varg", "Ti torna in mente la prima cosa che ti insegnò: dove guardano gli occhi, un attimo prima del colpo.");
        var spillaOsric = Spilla("Osric", "Ti torna in mente la prima cosa che ti insegnò: respirare, quando tutto il resto grida.");
        var spillaBastione = Spilla("Bastione", "Ti torna in mente la prima cosa che ti insegnò: stare in piedi un minuto più degli altri.");
        var spillaIlyana = Spilla("Ilyana", "Ti torna in mente la prima cosa che ti insegnò: ogni nemico ha un prezzo, e quasi mai è oro.");
        // Le prove che le Lame sono state ingannate: con queste i traditori si possono convincere
        var schizzo = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "schizzo di Zugga", Sinonimi = "schizzo disegno carboncino foglio", Importante = true, Descrizione = "Carboncino su carta unta. Una halfling esce dalla taverna; la sua ombra, sul muro, è la tua. In un angolo Zugga ha scritto l'ora: la stessa in cui, secondo cinque testimoni, uccidevi un uomo." };
        var bambola = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "bambola senza volto", Genere = Genere.Femminile, Sinonimi = "bambola pezza volto", Importante = true, Descrizione = "Una bambola di pezza, consumata dagli abbracci. Il viso è bianco: non è cancellato, non c'è mai stato. Sulla schiena, in filo rosso: KESSA, STANZA 6." };
        var matricola = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "matricola di Bastione", Genere = Genere.Femminile, Sinonimi = "matricola targhetta numero", Importante = true, Descrizione = "Una targhetta di latta con un numero di sette cifre. Qualcuno, con un chiodo, ci ha inciso sotto: «Bastione. Lo ha scelto lui.»" };
        var congedo = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "foglio di congedo", Sinonimi = "foglio congedo documento carta", Importante = true, Descrizione = "«Il Casato Cannith scioglie da ogni ordine e custodia l'unità sopra indicata.» C'è un sigillo di piombo. In un angolo, una macchia d'olio a forma di gatto." };
        var fiammella = new Oggetto
        {
            Tipo = TipoOggetto.Generico,
            Nome = "fiammella d'argento",
            Genere = Genere.Femminile,
            Sinonimi = "fiammella tizzone fuoco argento",
            Importante = true,
            DaIspirazione = true,
            TestoIspirazione = "Il fuoco non scalda le mani. Scalda qualcosa più in dentro.",
            Descrizione = "Un tizzone che arde di fuoco argenteo, senza consumarsi. La Fiamma della cappella non si era spenta: qualcuno l'aveva nascosta quaggiù, al sicuro, prima che Osric la cercasse nel posto sbagliato."
        };

        var maelin = Png("Maelin", "priest_acolyte", "Una halfling dal viso gentile, con il grembiule del Casato Jorasco. Ha gli occhi verdi. O azzurri. Dipende dalla luce.", "halfling guaritrice infermiera donna amica", Genere.Femminile);
        NonAttaccabile(maelin, "Hai cinque nomi sulla lista. Il suo non c'è.");
        var pozM1 = Pozione("pozione di Maelin", "pozione maelin"); var pozM2 = Pozione("tisana di guarigione", "tisana pozione guarigione");
        maelin.Bottino.Add(pozM1); maelin.Bottino.Add(pozM2);
        var m1 = Nodo(maelin, "«Ce l'hai fatta!» Maelin ti abbraccia e ti accompagna vicino al braciere. «Ero io, il biglietto. Ho visto troppi innocenti sulla forca. Riposa, poi dimmi: da chi cominciamo? Varg, Osric, Bastione: scegli tu. Per Ilyana, prima, ti serviranno le ali.»");
        var m2 = Nodo(maelin, "«Varg combatte nella Fossa, qui sotto: scendi dalle scale del mercato. È il più facile da trovare, ed è vanitoso: prima di colpire fa sempre spettacolo. Porta al collo la chiave del mausoleo dove si nasconde il prete. Attenzione ai lupi.»");
        var m3 = Nodo(maelin, "«Osric prega i morti, nella Città dei Morti, a nord-est. Attinge la sua forza da un cristallo di Khyber: se lo spezzi, i suoi servitori crollano. Il mausoleo ha una porta sola. Be', una sola che si veda.»");
        var m4 = Nodo(maelin, "«Il forgiato sorveglia una forgia proibita, negli Ingranaggi, a sud-est. Non gli serve dormire. Non gli serve mangiare. Però i fulmini gli fanno male.» Esita. «Ti voleva bene, sai? Più di tutti. Non lasciarlo parlare: ti farebbe esitare.»");
        var m5 = Nodo(maelin, "«Ilyana vive a Volta del Cielo, dove i poveri non arrivano. Serve una carrozza volante: chiedi a Zim, alla stazione sopra il mercato. Dal cancello entra solo chi ricorda come nacquero le Lame. Dalle cucine, chi sa portare un vassoio.»");
        var m6 = Nodo(maelin, "Il sorriso di Maelin non si muove. «La cangiante? Sparita. Nessuno l'ha più vista. Al tuo posto la lascerei per ultima: prima pensa agli altri quattro.»");
        var m7 = Nodo(maelin, "«Tieni. Niente soldi, tra amici.»", EffettoDialogo.DaOggetto, pozM1);
        var m8 = Nodo(maelin, "«Per te, prezzo di favore.»", EffettoDialogo.DaOggetto, pozM2);
        var m9 = Nodo(maelin, "«Perché odio i traditori.» Lo dice guardando il fuoco. «Davvero. Sapessi quanto.»");
        Risposta(m1, "Dove trovo Varg?", m2); Risposta(m1, "Dove trovo Osric?", m3); Risposta(m1, "Dove trovo Bastione?", m4); Risposta(m1, "Dove trovo Ilyana?", m5); Risposta(m1, "E Kessa?", m6);
        Risposta(m1, "Perché mi aiuti?", m9, unaVolta: true);
        Risposta(m1, "Hai qualcosa per le mie ferite?", m7, unaVolta: true);
        Risposta(m1, "Vendimi una tisana di guarigione.", m8, costo: 12, unaVolta: true);
        var m10 = Nodo(maelin, "Silenzio. Il braciere scoppietta. Quando Maelin alza la testa, i suoi occhi sono viola, poi gialli, poi i tuoi.\n\n«Trentuno firme» dice, con una voce che non è più la sua. «Una l'ho sbagliata, vero? È sempre una.» Si slaccia il grembiule e lo piega, con cura. «Puoi smettere qui. Puoi anche perdonarli tutti, se ci riesci. Io ti aspetto dove finiscono le strade.»\n\nLa porta non si apre. Eppure lei non c'è più.", EffettoDialogo.Fugge);
        var m11 = Nodo(maelin, "Maelin ride piano. «Io firmo sempre di fretta. E tu dormi troppo poco.» Ha ragione: è tardi, sei a pezzi, e gli occhi le cambiano solo per via del fuoco. Vero?");
        var m12 = Nodo(maelin, "Il cucchiaio si ferma nella tazza. «Risparmiarli?» Per un attimo sembra davvero curiosa. «Non ci avevo pensato. Che strano. A te, invece, viene naturale.»");
        Risposta(m1, "E se li risparmiassi?", m12, unaVolta: true);
        Risposta(m1, "Nel registro delle visite la tua firma cambia ogni sera. Guardami negli occhi.", m10, m11, Abilita.Intuizione, 15, richiede: registro, unaVolta: true);
        guarigione.Contenuto.Add(maelin);

        var zugga = Png("Zugga", "commoner", "Una goblin con una benda di seta nera ricamata a rose. Sa tutto di tutti e lo vende al bicchiere.", "goblin ostessa oste donna", Genere.Femminile);
        NonAttaccabile(zugga, "Trenta coltelli smettono di tagliare il formaggio e si girano verso di te. Ci ripensi.");
        var gettone = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "gettone della Fossa", Sinonimi = "gettone", Importante = true, Descrizione = "Un dischetto di ferro con una zanna incisa. Vale un ingresso in arena, dalla parte sbagliata della sabbia." };
        zugga.Bottino.Add(gettone); zugga.Bottino.Add(schizzo);
        var z1 = Nodo(zugga, "«Chi non muore si rivede! La tua impiccagione era quotata uno a uno. Bevi qualcosa o chiedi qualcosa: costa uguale.»");
        var z2 = Nodo(zugga, "«Le Sei Lame? Da quando ti hanno venduto nuotano nell'oro. Ma si odiano. Il forgiato non parla, il prete beve sangue, la nobile non esce. E tutti cercano il Cuore. Sai chi ce l'ha? Nessuno lo sa. Strano, eh?»");
        var z3 = Nodo(zugga, "Ti lancia un dischetto di ferro. «Gettone da sfidante. Mostralo a Skarn, il buttafuori. Se vinci, bevi gratis. Se perdi, ti servo in umido.»", EffettoDialogo.DaOggetto, gettone);
        var z4 = Nodo(zugga, "Zugga si china sul bancone. «Occhio alle facce. La notte del delitto una halfling è uscita di qui da sola. Io disegno, quando mi annoio. Tieni, guarda l'ombra.»", EffettoDialogo.DaOggetto, schizzo);
        var z5 = Nodo(zugga, "La goblin ride fino alle lacrime. «Bella! Questa la racconto ai clienti.» Ti fa scivolare delle monete. «Per lo spettacolo.»", EffettoDialogo.DaMonete, quantita: 8);
        var z6 = Nodo(zugga, "Silenzio. Uno sbadiglio. «Con quella faccia speravo di meglio.»");
        Risposta(z1, "Che cosa si dice delle Sei Lame?", z2);
        Risposta(z1, "Voglio entrare nella Fossa.", z3, unaVolta: true);
        Risposta(z1, "Un bicchiere, e un segreto vero.", z4, costo: 3, unaVolta: true);
        Risposta(z1, "Ti racconto come si evade da Veglia del Pugnale.", z5, z6, Abilita.Intrattenere, 12, unaVolta: true);
        var z7 = Nodo(zugga, "«Lui? È il Capitano. Non è mio: è lui che ha un'ostessa. Se riesci a prenderlo in braccio, portalo dove vuoi. Torna sempre.»");
        var z8 = Nodo(zugga, "«Il Daask ha la Fossa, i Boromar hanno il resto. Laggiù al campo dei profughi riscuotono la «tassa sulle tende». Tre brutti ceffi. Il capo si chiama Rocco e ha paura di una cosa sola: le malattie.»");
        Risposta(z1, "Di chi è quel gatto?", z7, unaVolta: true);
        Risposta(z1, "Chi comanda, quaggiù?", z8, unaVolta: true);
        var gatto = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "gatto grigio", Sinonimi = "gatto capitano micio felino", Importante = true, Descrizione = "Il Capitano. Un orecchio solo, uno sguardo da creditore. Fa le fusa come una macina." };
        var sedia = Scena("sedia del gatto", "sedia cuscino gatto capitano", "Su una sedia, sopra un cuscino ricamato, dorme un grosso gatto grigio. (Puoi provare a PRENDERLO: PRENDI IL GATTO.)", femminile: true);
        sedia.ProvaAzione = AzioneProva.Raccogliere; sedia.ProvaAbilita = Abilita.AddestrareAnimali; sedia.ProvaAbilita2 = Abilita.RapiditaDiMano; sedia.ProvaCd = 11; sedia.ProvaPremioSempre = true; sedia.ProvaDanniN = 1; sedia.ProvaDanniD = 2;
        sedia.ProvaSuccesso = "Gli lasci annusare le dita. Il Capitano riflette, poi ti sale in braccio come se fosse stata una sua idea."; sedia.ProvaFallimento = "Il Capitano ti spiega con quattro unghie che cosa pensa della fretta. Poi, chiarite le gerarchie, si lascia prendere.";
        sedia.Contenuto.Add(gatto); sedia.ProvaPremioId = gatto.Id;
        taverna.Contenuto.Add(sedia);

        // --- Il campo dei profughi ---
        var velda = Png("Velda", "commoner", "Una donna anziana con la schiena dritta e un mazzo di chiavi di case che non esistono più. Tiene lei il conto dei nomi sul muro.", "donna anziana vecchia profuga", Genere.Femminile);
        NonAttaccabile(velda, "Velda ti guarda e aspetta, come si aspetta la pioggia. Abbassi la mano.");
        var cassettaOfferte = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "cassetta delle offerte", Genere = Genere.Femminile, Sinonimi = "cassetta offerte scatola", Importante = true, Descrizione = "Una scatola di latta con la campana di Cyre. Dentro ci sono monete di rame, un bottone, un dente da latte. È tutto quello che hanno." };
        var infuso = Pozione("infuso di Velda", "infuso velda pozione"); infuso.Genere = Genere.Maschile;
        velda.Bottino.Add(bambola); velda.Bottino.Add(infuso);
        var v1 = Nodo(velda, "«Tre anni fa eri qui, sotto questa tenda, e giurasti.» Non lo dice con rabbia. «Siediti. Anche chi arriva tardi ha diritto a una tazza.»");
        var v2 = Nodo(velda, "«Nel Cuore ci sono le nostre voci. Non tutte: quelle che stavano parlando, in quel momento. Mia figlia stava cantando.» Rimette a posto una chiave. «Non mi serve che risplenda. Mi basta sentirla finire la canzone.»");
        var v3 = Nodo(velda, "«Una Kessa c'era, all'orfanotrofio di Metrol. Cangiante. Ogni domenica venivano le famiglie, e lei ogni domenica aveva la faccia che quella famiglia cercava. La prendevano, poi si stancavano, e la riportavano indietro.» Una pausa. «Sei volte. Io ero la cuoca. Avrei dovuto prenderla io.»");
        var v4 = Nodo(velda, "Velda conta le monete senza guardarle: guarda te. Poi fruga in un baule e ne tira fuori una bambola di pezza. «Era sua. L'ho portata via dal fuoco e non so nemmeno perché. Forse per darla a te.»", EffettoDialogo.DaOggetto, bambola);
        var v5 = Nodo(velda, "«Che non si rida di loro. Che non si vendano. Se puoi, portale qui. Se è vero quello che dicono i preti, invece, tra le nebbie della Landa Gemente quelle voci troverebbero la strada da sole.» Si stringe nelle spalle. «Io sono egoista: le vorrei qui.»");
        var v6 = Nodo(velda, "Le abbassi la febbre a tre bambini e fasci una caviglia. Velda ti osserva le mani. «Allora non ti hanno insegnato solo a tagliare.» Ti mette in tasca una boccetta. «Prendi. Sa di pantofola, ma funziona.»", EffettoDialogo.DaOggetto, infuso);
        var v7 = Nodo(velda, "Fai quello che puoi, che non è molto. Velda ti ringrazia lo stesso, e questo è peggio.");
        Risposta(v1, "Che cos'è il Cuore, per voi?", v2, unaVolta: true);
        Risposta(v1, "Conoscevi una cangiante di nome Kessa?", v3, unaVolta: true);
        Risposta(v1, "Questa è vostra. (Le dai la cassetta delle offerte.)", v4, richiede: cassettaOfferte, unaVolta: true);
        Risposta(v1, "Se lo trovo, che cosa devo farne?", v5);
        Risposta(v1, "Fammi vedere i malati.", v6, v7, Abilita.Medicina, 11, unaVolta: true);
        campo.Contenuto.Add(velda);

        var pim = Png("Pim", "commoner", "Una bambina di sette anni con un cappotto da adulto. Parla con qualcuno che non c'è, poi ascolta la risposta.", "bambina bimba", Genere.Femminile);
        NonAttaccabile(pim, "No.");
        var pm1 = Nodo(pim, "«Zitta un momento» dice Pim all'aria. Poi, a te: «Dimmi.»");
        var pm2 = Nodo(pim, "«Con la mia mamma. Sta dentro una pietra. Adesso è in alto, dove c'è vento. Dice che la persona che la tiene piange quando crede di essere sola.»");
        var pm3 = Nodo(pim, "Pim batte le mani a tempo: «Prima chi ride, seconda chi paga, terzo chi porta, quarto chi morde, quinto chi prega... e la sesta che resta a guardare!» Riprende fiato. «Me l'ha insegnata la signora con tante facce. Diceva che era la conta dei suoi amici.»");
        var pm4 = Nodo(pim, "Ci pensa seriamente. «Se una persona cattiva piange, è ancora cattiva? La mamma dice che dipende da chi la guarda.»");
        Risposta(pm1, "Con chi parli?", pm2); Risposta(pm1, "Conosci qualche filastrocca?", pm3); Risposta(pm1, "A che cosa pensi?", pm4, unaVolta: true);
        campo.Contenuto.Add(pim);

        var rocco = Catalogo.CreaMostro("tough");
        rocco.Nome = "Rocco il Corto"; rocco.NomeProprio = true; rocco.Genere = Genere.Maschile; rocco.Sinonimi = "rocco corto esattore boromar halfling"; rocco.Descrizione = "Un halfling in doppiopetto, con un registro sotto il braccio e un fazzoletto profumato sul naso. Due uomini il doppio di lui gli fanno ombra.";
        Statistiche(rocco, pf: 11, ca: 12, distanza: 20, pp: 11, iniziativa: 1, gs: 0, 0, 2, 1, 1, 0, 1);
        rocco.Umanoide = true; rocco.Comportamento = Comportamento.Guardingo; rocco.NomeAttacco = "il bastone animato"; rocco.BonusAttacco = 4; rocco.DanniN = 1; rocco.DanniD = 6; rocco.BonusDanni = 1; rocco.TipoDanno = TipoDanno.Perforante; rocco.NumeroAttacchi = 1; rocco.NomeAttaccoDistanza = "";
        rocco.Saluto = "«Tassa sulle tende» sta dicendo un halfling, con una scatola di latta sotto il braccio. «Tassa sulla pioggia che cade sulle tende. E tassa sulle domande.» Si volta. «Tu hai una domanda?»";
        rocco.Ira = "«Ragazzi» sospira Rocco, togliendosi i guanti. «C'è da tassare anche questo reclamo.»";
        rocco.Fuga = "«Trasferta annullata! ANNULLATA!» I tre esattori se ne vanno a passo svelto, senza la scatola.";
        rocco.Informazioni = "«Per oggi siete esenti.» Rocco fa un segno sul registro."; rocco.CdIntimidire = 13; rocco.CdPersuadere = 15; rocco.CdIngannare = 12;
        rocco.TestoMorte = "Rocco cade sul suo registro. L'ultima riga dice: «Imprevisti».";
        rocco.Bottino.Add(cassettaOfferte); rocco.Bottino.Add(Monete(18));
        var rc1 = Nodo(rocco, "«Sii breve. Il tempo è tassato.»");
        var rc2 = Nodo(rocco, "Rocco impallidisce sotto il profumo. «Febbre della Landa? E ce lo dici ADESSO?» Lascia cadere la scatola come se scottasse.", EffettoDialogo.Fugge);
        var rc3 = Nodo(rocco, "Rocco conta, morde una moneta, approva. «Un piacere trattare con gente istruita.» Ti consegna la scatola. «Ricevuta?»", EffettoDialogo.DaOggetto, cassettaOfferte);
        var rc4 = Nodo(rocco, "«No, eh? Peccato. Mi piace compilarle.» Fa un cenno ai due bestioni, e se ne vanno.", EffettoDialogo.Fugge);
        var rc5 = Nodo(rocco, "Rocco guarda i tuoi polsi, segnati dalle catene, poi la tua faccia. Qualcuno, in fondo alla fila, sussurra: «È la sesta.» L'halfling chiude il registro. «Oggi il campo è in perdita. Capita.»", EffettoDialogo.Fugge);
        var rc6 = Nodo(rocco, "«Ci hanno provato anche ieri» dice Rocco. «Con più talento.»", EffettoDialogo.Attacca);
        Risposta(rc1, "Non toccare niente. Febbre della Landa Gemente: due morti stanotte.", rc2, rc6, Abilita.Inganno, 12, unaVolta: true);
        Risposta(rc1, "Posa la scatola. Non te lo chiederò due volte.", rc5, rc6, Abilita.Intimidire, 13, unaVolta: true);
        Risposta(rc1, "Compro io il vostro incasso. Scatola compresa.", rc3, costo: 12, unaVolta: true);
        Risposta(rc1, "C'è anche una tassa sui denti rotti?", rc6);
        Risposta(rc3, "No, tienila.", rc4);
        campo.Contenuto.Add(rocco);
        for (int i = 1; i <= 2; i++)
        {
            var bestione = Catalogo.CreaMostro("bandit");
            bestione.Nome = "bravaccio"; bestione.Genere = Genere.Maschile; bestione.Sinonimi = "bravaccio bestione scagnozzo uomo"; bestione.Descrizione = "Un muro con le mani. Muove le labbra quando pensa, cioè adesso no.";
            bestione.Comportamento = Comportamento.Guardingo; bestione.PuntiFerita = 7; bestione.NomeAttacco = "un tirapugni"; bestione.BonusAttacco = 3; bestione.DanniN = 1; bestione.DanniD = 4; bestione.BonusDanni = 1; bestione.TipoDanno = TipoDanno.Contundente; bestione.NomeAttaccoDistanza = "";
            bestione.Morale = true; bestione.Bottino.Add(Monete(4));
            campo.Contenuto.Add(bestione);
        }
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
        In(congedo);
        var n7 = Nodo(nona, "Nona legge il numero sulla targhetta, e le si appannano sei paia d'occhiali. «Un congedo Cannith? Falsificarlo è un crimine contro due casate e tre trattati.» Sta già sciogliendo il piombo. «Il sigillo lo faccio col coperchio delle acciughe. Nessuno se n'è mai accorto.»", EffettoDialogo.DaOggetto, congedo);
        var n8 = Nodo(nona, "«Mio padre dice che le mie saldature fanno schifo. Però la serratura di Veglia del Pugnale l'abbiamo fatta insieme.» Abbassa la voce. «Ha una porta sul retro. Non l'ha mai detto a nessuno, il vecchio orgoglioso.»");
        Risposta(n1, "Mi serve un foglio di congedo per questa matricola.", n7, richiede: matricola, costo: 25, unaVolta: true);
        Risposta(n6, "Tuo padre dice di aver costruito la prigione.", n8, unaVolta: true);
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

        var fischietto = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "fischietto d'osso", Sinonimi = "fischietto osso", Importante = true, Descrizione = "Il fischietto dell'addestratore, che non si vede in giro da un po'. Un'etichetta: «Un soffio: i lupi si siedono. Due soffi: il Generalissimo si offende.»" };
        var generalissimo = Catalogo.CreaMostro("axe_beak");
        generalissimo.Nome = "Generalissimo"; generalissimo.Genere = Genere.Maschile; generalissimo.Sinonimi = "generalissimo gallina beccascia struzzo uccello"; generalissimo.Descrizione = "Una beccascia alta due metri, con un elmo da ufficiale legato sotto il becco e un fischietto al collo. Ha perso tre guerre e le ricorda tutte.";
        generalissimo.Comportamento = Comportamento.Guardingo; generalissimo.PuntiFerita = 12; generalissimo.DanniD = 6; generalissimo.Distanza = 20;
        generalissimo.Saluto = "Un'enorme beccascia con un elmo in testa esce dalla gabbia a passo di parata. Dietro, due reclute piumate. Il Generalissimo si ferma, ti ispeziona dalla testa ai piedi e aspetta.";
        generalissimo.Ira = "Il Generalissimo emette un suono che non si può scrivere. Le reclute caricano!";
        generalissimo.Fuga = "Il Generalissimo ordina una ritirata strategica. Il fischietto resta sulla paglia.";
        generalissimo.Informazioni = "Il Generalissimo ti concede il passaggio con un colpetto d'ala."; generalissimo.CdIntimidire = 14; generalissimo.CdPersuadere = 99; generalissimo.CdIngannare = 99;
        generalissimo.TestoMorte = "Il Generalissimo cade sull'attenti."; generalissimo.Resti = "giace con tutti gli onori";
        generalissimo.Bottino.Add(fischietto); generalissimo.Bottino.Add(Monete(30));
        var gz1 = Nodo(generalissimo, "Il Generalissimo inclina la testa. Un occhio tondo ti fissa. (Il cartello diceva di non farlo.)");
        var gz2 = Nodo(generalissimo, "Il saluto è perfetto. Il Generalissimo gonfia il petto, abbassa il collo e ti lascia sfilare il fischietto, come se ti decorasse. Le reclute rompono le righe.", EffettoDialogo.DaOggetto, fischietto);
        var gz3 = Nodo(generalissimo, "Il Generalissimo si allontana a passo di marcia, seguito dal suo intero esercito.", EffettoDialogo.Fugge);
        var gz4 = Nodo(generalissimo, "Il silenzio è terribile. Una recluta copre gli occhi all'altra con un'ala.", EffettoDialogo.Attacca);
        Risposta(gz1, "(Batti i tacchi e fai il saluto militare.)", gz2, gz4, Abilita.AddestrareAnimali, 12, unaVolta: true);
        Risposta(gz1, "(Reciti a memoria la disfatta di Scioltacqua, comprese le perdite.)", gz2, gz4, Abilita.Storia, 12, unaVolta: true);
        Risposta(gz1, "Bella gallina.", gz4);
        Risposta(gz2, "Riposo, Generalissimo.", gz3);
        serraglio.Contenuto.Add(generalissimo);
        for (int i = 1; i <= 2; i++)
        {
            var recluta = Catalogo.CreaMostro("axe_beak");
            recluta.Nome = "recluta piumata"; recluta.Genere = Genere.Femminile; recluta.Sinonimi = "recluta beccascia gallina uccello"; recluta.Descrizione = "Una beccascia giovane, con un secchio per elmo. Non è sicura di quale sia la sinistra.";
            recluta.Comportamento = Comportamento.Guardingo; recluta.PuntiFerita = 6; recluta.BonusAttacco = 3; recluta.BonusDanni = 1; recluta.Distanza = 25; recluta.DanniD = 4; recluta.Morale = true;
            serraglio.Contenuto.Add(recluta);
        }
        var varg = Boss("wereboar", "Varg", "Un gigante dal pelo rossiccio, metà uomo e metà lupo, con zanne dipinte di rosso. Al collo ha una chiave d'osso. Ti ha insegnato tutto quello che sa. Quasi.", "zanna rossa morfico lupo", "");
        Statistiche(varg, pf: 24, ca: 13, distanza: 25, pp: 11, iniziativa: 1, gs: 2, 3, 1, 2, 0, 0, 1);
        varg.Umanoide = true; varg.NomeAttacco = "le zanne"; varg.BonusAttacco = 4; varg.DanniN = 1; varg.DanniD = 8; varg.BonusDanni = 2; varg.TipoDanno = TipoDanno.Perforante; varg.NumeroAttacchi = 1; varg.NomeAttaccoDistanza = "";
        varg.Sfida = "allarga le braccia e ruggisce alla folla: «CENTO VITTORIE! ADESSO CENTOUNO!» (Si mette in posa e perde il turno.)";
        varg.TestoMorte = "Varg cade in ginocchio e, per un istante, ride come una volta. «Sporco... finalmente combatti sporco. Non volevo, cucciolo. Lei ha detto... che eri tu a volerci vendere...» Non dice chi.";
        Sconfitta(varg, "Varg ti solleva per la gola davanti alla folla urlante. «Te l'avevo detto» mormora, quasi triste. E stringe.");
        varg.Bottino.Add(chiaveSepolcro); varg.Bottino.Add(spillaVarg); varg.Bottino.Add(Monete(20));
        varg.Comportamento = Comportamento.Guardingo; Incorruttibile(varg);
        varg.Saluto = "«Cucciolo» dice Varg, e la folla si zittisce per sentire. «Ti facevo sulla forca. Avevo già bevuto alla tua salute.» Non riesce a guardarti negli occhi.";
        varg.Ira = "Varg sputa sulla sabbia. «Te l'avevo detto: se combatti pulito, muori pulito.»";
        varg.Fuga = "Varg si strappa la chiave dal collo, si stacca la spilla dal petto e le lascia cadere nella sabbia. Poi alza le braccia verso la folla. «CENTOUNO!» ruggisce. «E HO PERSO IO!» Esce tra i fischi, ridendo, come non rideva da anni.";
        var lupi = new List<Mostro>();
        for (int i = 1; i <= 2; i++)
        {
            var lupo = Catalogo.CreaMostro("wolf");
            lupo.Nome = "lupo da arena"; lupo.Genere = Genere.Maschile; lupo.Sinonimi = "lupo lupi bestia"; lupo.Descrizione = "Un lupo grigio con il collare chiodato e un orecchio strappato. Fa questo mestiere da prima di Varg.";
            lupo.InRiserva = true; lupo.PuntiFerita = 5; lupo.DanniD = 4; lupo.BonusDanni = 1; fossa.Contenuto.Add(lupo); lupi.Add(lupo);
        }
        varg.EvocaIds = lupi.Select(x => x.Id).ToList(); varg.EvocaTesto = "lancia un ululato. Due cancelletti si alzano, e due lupi da arena corrono sulla sabbia!";
        var vg1 = Nodo(varg, "Varg si passa una mano sulle zanne dipinte. «Parla in fretta. Pagano a minuto.»");
        var vg2 = Nodo(varg, "«Perché ti sentii.» La sua voce si abbassa. «Una notte, dietro la tenda. Contavi i soldi e dicevi: il lupo lo vendiamo per ultimo, che è affezionato.» Stringe i pugni. «Era la tua voce, cucciolo. Io le voci non le sbaglio.»");
        var vg3 = Nodo(varg, "Varg tiene lo schizzo a un palmo dal naso. Lo gira. Lo annusa. «Erba medicinale» dice piano. «Quella notte, dietro la tenda. C'era odore di erba medicinale. E tu puzzavi di cavallo.» Il gigante si siede sulla sabbia, davanti a trecento persone. «Che cosa ho fatto?»");
        var vg4 = Nodo(varg, "«Uno scarabocchio» ringhia Varg. «Mi hai portato uno scarabocchio.» Ma la mano gli trema.", EffettoDialogo.Attacca);
        var vg5 = Nodo(varg, "I gomiti affondano nella sabbia. Le vene di Varg sembrano corde. Poi, con un tonfo, il suo pugno tocca terra. Silenzio. Il gigante guarda la propria mano, e scoppia a ridere. «Con il polso! Hai girato il POLSO! Te l'ho insegnato io!»");
        var vg6 = Nodo(varg, "Il tuo braccio si schianta sulla sabbia. «Troppo pulito» sospira Varg. «Sempre troppo pulito. In piedi.»", EffettoDialogo.Attacca);
        var vg7 = Nodo(varg, "Ti tende la mano, enorme, e aspetta di vedere se la prendi. «Quando troverai chi ha usato la tua voce, fischiami. Ho un conto anch'io.»", EffettoDialogo.Fugge);
        var vg8 = Nodo(varg, "Varg sorride, finalmente. «Ecco. Così si fa.»", EffettoDialogo.Attacca);
        Risposta(vg1, "Perché mi hai venduto, Varg?", vg2, unaVolta: true);
        Risposta(vg1, "Guarda questo schizzo. Guarda l'ombra.", vg3, vg4, Abilita.Persuasione, 11, richiede: schizzo, unaVolta: true);
        Risposta(vg1, "Braccio di ferro. Se vinco, te ne vai. Come ai vecchi tempi.", vg5, vg6, Abilita.Atletica, 15, unaVolta: true);
        Risposta(vg1, "Basta chiacchiere. Combattiamo sporco.", vg8);
        Risposta(vg3, "Hai creduto alla persona sbagliata. Come me.", vg7);
        Risposta(vg5, "Sparisci, Zanna Rossa. E lascia la chiave.", vg7);
        fossa.Contenuto.Add(varg);
        // I punti ferita di Varg seguono il livello dell'eroe; con il fischietto del serraglio i lupi restano al loro posto
        fossa.CodiceAggiuntivo = Tarata("mo_varg", 2, 8, "if (og_fischietto_d_osso in player) mo_varg.ab_evoca = 1;");

        var patto = new Oggetto
        {
            Tipo = TipoOggetto.Generico,
            Nome = "patto delle Sei Lame",
            Sinonimi = "patto pergamena contratto",
            Importante = true,
            DaIspirazione = true,
            TestoIspirazione = "Quelle parole ti bruciano dentro più di una ferita.",
            Descrizione = "La pergamena che firmaste col sangue, in una tenda sotto la pioggia: «Noi, Sei Lame, siamo una sola. Firmiamo nell'ordine in cui ci credemmo. PRIMA Kessa, che ebbe l'idea. SECONDA Ilyana, che ci mise l'oro. TERZO Bastione, che non aveva altro. QUARTO Varg, per la paga. QUINTO Osric, per penitenza.» In fondo, con la tua calligrafia: «E per ultima la sesta lama, perché qualcuno doveva pur crederci.»"
        };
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
        viale.Contenuto.Add(new Trappola
        {
            Nome = "lapide mobile",
            Genere = Genere.Femminile,
            Sinonimi = "lapide trappola lastra",
            Direzione = Direzione.Nord,
            CdPercezione = 13,
            CdDisinnesco = 12,
            CdTiroSalvezza = 12,
            TiroSalvezza = Caratteristica.Destrezza,
            DanniN = 2,
            DanniD = 4,
            TipoDanno = TipoDanno.Perforante,
            CdVeleno = 10,
            TestoTrovata = "Davanti al mausoleo una lapide orizzontale è più pulita delle altre. Sotto i bordi luccicano punte sottili.",
            TestoScatto = "Una lapide sprofonda sotto il tuo piede e dalle fessure scattano spine d'osso intinte di veleno!"
        });
        var edda = Png("Edda", "commoner", "Un'elfa di Aerenal dal viso dipinto come un teschio. Spazza le tombe con una cura infinita. Ha quattrocento anni e nessuna fretta.", "elfa becchina custode donna", Genere.Femminile);
        NonAttaccabile(edda, "Edda non alza gli occhi dalla scopa. ~Sono già morta una volta. Non fu un granché.~");
        var acquaEdda = Catalogo.CreaOggetto(TipoOggetto.AcquaSanta); edda.Bottino.Add(acquaEdda);
        var e1 = Nodo(edda, "«Parla piano. Alcuni dormono da poco.»");
        var e2 = Nodo(edda, "«Da noi, ad Aerenal, i morti più saggi li teniamo svegli, perché ci consiglino. Il prete degli Halden li tiene svegli perché obbediscano. È la differenza tra l'amore e tutto il resto.»");
        var e3 = Nodo(edda, "«Ha piantato un cristallo di Khyber nella cripta. Finché pulsa, i morti lo ascoltano e il suo potere cresce. SPEZZALO. I tre draghi ti ringrazieranno. Beh, due.»");
        var e4 = Nodo(edda, "L'elfa ti studia il viso. «Cerchi vendetta? Siediti con me a spazzare tombe. In cinquant'anni passa.» Poi sospira e ti porge una fiala. «Immagino tu abbia fretta. LANCIALA contro chi non vuole stare sdraiato.»", EffettoDialogo.DaOggetto, acquaEdda);
        Risposta(e1, "Chi riposa nel mausoleo?", e2); Risposta(e1, "Come si ferma Osric?", e3); Risposta(e1, "Devo uccidere un amico.", e4, unaVolta: true);
        var e5 = Nodo(edda, "«Per la porta serve la chiave, e la chiave l'ha un lupo. Ma i preti della Fiamma avevano la loro strada, sotto la cappella: tre candele, nell'ordine in cui si torna indietro. Prima si dubita. Poi si trova il coraggio. Il perdono arriva per ultimo, quando arriva.»");
        var e6 = Nodo(edda, "L'elfa smette di spazzare. È la prima volta. «Allora scendi nell'ossario. Il vecchio cappellano, la notte che la Fiamma si spense, portò laggiù qualcosa di avvolto nel mantello. Brillava. Se il tuo amico lo vedesse, forse ricorderebbe chi era.»");
        Risposta(e1, "C'è un altro modo di entrare nel mausoleo?", e5);
        Risposta(e1, "E se non volessi ucciderlo?", e6);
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

        cappella.Contenuto.Add(Scena("targa votiva", "targa votiva iscrizione ottone candele", "«Tu che torni, accendi nell'ordine in cui sei tornato: prima il dubbio, poi il coraggio, infine il perdono.»", femminile: true));
        Meccanismo(cappella, "candela grigia", "candela grigia dubbio", Genere.Femminile, "Una candela grigia. Sul piedistallo è inciso: DUBBIO.", 1, "Accendi la candela grigia. La fiamma esita, poi prende.");
        Meccanismo(cappella, "candela rossa", "candela rossa coraggio", Genere.Femminile, "Una candela rossa. Sul piedistallo è inciso: CORAGGIO.", 2, "Accendi la candela rossa. La fiamma sale dritta.");
        Meccanismo(cappella, "candela bianca", "candela bianca perdono", Genere.Femminile, "Una candela bianca, mai usata. Sul piedistallo è inciso: PERDONO.", 3, "Accendi la candela bianca. Ci vogliono tre tentativi.");

        var confessionale = Catalogo.CreaMostro("mimic");
        confessionale.Nome = "confessionale"; confessionale.Genere = Genere.Maschile; confessionale.Sinonimi = "confessionale mimic mimo quercia grata"; confessionale.Descrizione = "Un confessionale di quercia scura, lucidissimo. La grata sembra seguirti con lo sguardo.";
        Statistiche(confessionale, pf: 28, ca: 12, distanza: 10, pp: 11, iniziativa: 0, gs: 1, 3, 1, 2, -3, 1, -1);
        confessionale.Comportamento = Comportamento.Dormiente; confessionale.NomeAttacco = "la grata piena di denti"; confessionale.BonusAttacco = 5; confessionale.DanniN = 1; confessionale.DanniD = 8; confessionale.BonusDanni = 2; confessionale.TipoDanno = TipoDanno.Perforante; confessionale.NumeroAttacchi = 1; confessionale.NomeAttaccoDistanza = ""; confessionale.Immunita = Catalogo.Bit(TipoDanno.Acido);
        confessionale.TestoMorte = "Il confessionale si affloscia. «Ti... assolvo» gorgoglia, e sputa fuori due secoli di elemosine."; confessionale.Resti = "è una pozza di quercia molle";
        confessionale.CodiceAggiuntivo = "describe [; if (self has dormiente && self hasnt morto) \"^In un angolo c'è un confessionale di quercia, lucido e invitante.\"; return self.Mostro::describe(); ]";
        confessionale.Bottino.Add(Monete(35)); confessionale.Bottino.Add(Pozione("pozione del penitente", "pozione penitente"));
        ossario.Contenuto.Add(confessionale);
        fiammella.CustoditoDaId = confessionale.Id; fiammella.TestoCustodito = "Un tentacolo di legno ti schiaffeggia la mano. «Prima» dice il confessionale «i peccati.»";
        ossario.Contenuto.Add(fiammella);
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

        var osric = Boss("cultist_fanatic", "Fratello Osric", "Era il più mite di voi. Ora ha le guance scavate, le braccia fasciate e il simbolo della Fiamma appeso a testa in giù.", "osric fratello prete sacerdote", "");
        Statistiche(osric, pf: 28, ca: 13, distanza: 35, pp: 12, iniziativa: 0, gs: 2, 1, 0, 2, 2, 4, 2);
        osric.Umanoide = true; osric.NomeAttacco = "la mazza"; osric.BonusAttacco = 4; osric.DanniN = 1; osric.DanniD = 6; osric.BonusDanni = 2; osric.TipoDanno = TipoDanno.Contundente; osric.NumeroAttacchi = 1;
        osric.NomeAttaccoDistanza = "una fiamma nera"; osric.BonusDistanza = 5; osric.DanniDistanzaN = 1; osric.DanniDistanzaD = 10; osric.BonusDanniDistanza = 0; osric.TipoDannoDistanza = TipoDanno.Necrotico;
        osric.IncantesimoUsi = 1; osric.IncantesimoTs = Caratteristica.Costituzione; osric.IncantesimoCd = 12; osric.IncantesimoDanniN = 2; osric.IncantesimoDanniD = 6; osric.IncantesimoTipo = TipoDanno.Necrotico; osric.IncantesimoAvvelena = false;
        osric.IncantesimoTesto = "si strappa le bende: il suo sangue si alza come fumo e ti entra nei polmoni!";
        osric.TestoMorte = "Osric si accascia contro il cristallo. «La Fiamma... la vedi anche tu?» Poi, con l'ultimo fiato: «Non era l'oro. Ci ha promesso... a ognuno... quello che avevamo perso.»";
        Sconfitta(osric, "Osric ti chiude gli occhi con dita gentili e traccia sulla tua fronte il segno del Sangue. «Servirai. Come tutti. Come me.» Domani camminerai di nuovo, ma non sarai tu.");
        osric.Bottino.Add(occhio); osric.Bottino.Add(spillaOsric); osric.Bottino.Add(Monete(30));
        osric.Comportamento = Comportamento.Guardingo; Incorruttibile(osric);
        osric.Saluto = "Osric si alza e si volta. Piange e sorride insieme. «Vieni avanti. Non ti farò del male finché non avremo finito di parlare. È una regola che mi sono dato. Me ne restano poche.»";
        osric.Ira = "«O mi salverò uccidendoti, o mi salverai uccidendomi» dice Osric. «In ogni caso, sia lode.»";
        osric.Fuga = "Osric posa a terra la spilla, l'occhio di Khyber e il simbolo capovolto. Se ne va scalzo, con la fiammella tra le mani, riparandola dal vento come si ripara un bambino.";
        var os1 = Nodo(osric, "«Chiedi. Le confessioni sono la sola cosa che so ancora ascoltare.»");
        var os2 = Nodo(osric, "«Mia sorella.» Guarda una tomba piccola, vuota. «Morì a dieci anni, e la Fiamma non disse niente. Lei, invece, mi disse che il Cuore ricorda le voci dei morti. Tutti i morti. Bastava una testimonianza davanti a un giudice.» Si guarda le bende. «Quando la Fiamma si spense, pensai che fosse una risposta.»");
        var os3 = Nodo(osric, "«Una donna. No: un uomo, all'inizio. Poi tu.» Aggrotta la fronte. «Ricordo che mi curò le mani. È strano, vero? Non ricordo il viso. Solo quanto era gentile.»");
        var os4 = Nodo(osric, "Inizi tu, e la voce ti trema. Al terzo verso Osric si unisce, senza volerlo. Alla fine tace a lungo. «Avevo dimenticato che finiva così» sussurra. «Credevo finisse con la cenere.»");
        var os5 = Nodo(osric, "Sbagli il secondo verso. Osric chiude gli occhi, come per un dolore ai denti. «No. Neanche tu ci credi.» Le lampade di sangue si alzano.", EffettoDialogo.Attacca);
        var os6 = Nodo(osric, "La luce d'argento gli arriva in faccia, e tutte le lampade della cripta impallidiscono. Osric cade in ginocchio. «Era accesa» dice. «Era sempre stata accesa. Sono io che ho smesso di guardare.»");
        var os7 = Nodo(osric, "Va al cristallo e ci posa sopra le mani fasciate. «Non torno indietro. Non si può. Ma c'è un campo di gente di Cyre che dorme sotto la pioggia, e io so ancora accendere un fuoco.»", EffettoDialogo.Fugge);
        var os8 = Nodo(osric, "«Grazie» dice Osric. E sembra sincero.", EffettoDialogo.Attacca);
        Risposta(os1, "Che cosa ti hanno promesso?", os2, unaVolta: true);
        Risposta(os1, "Chi te l'ha promesso?", os3, unaVolta: true);
        Risposta(os1, "(Alzi la fiammella d'argento.) Non si era spenta, Osric.", os6, richiede: fiammella);
        Risposta(os1, "Preghiamo insieme. Come in trincea.", os4, os5, Abilita.Religione, 14, unaVolta: true);
        Risposta(os1, "Hai finito di confessarti. In piedi.", os8);
        Risposta(os4, "Finisce con la luce, Osric. Vieni via.", os7);
        Risposta(os6, "Allora riportala a chi ne ha bisogno.", os7);
        cripta.CodiceAggiuntivo = Tarata("mo_fratello_osric", 3, 8);
        cripta.Contenuto.Add(osric);
        var servi = new List<Mostro>();
        for (int i = 1; i <= 2; i++)
        {
            var servo = Catalogo.CreaMostro("zombie");
            servo.Nome = "penitente"; servo.PuntiFerita = 9; servo.Sinonimi = "penitente zombi morto"; servo.Descrizione = "Un fedele di Osric, ancora in ginocchio quando è morto. Cammina così.";
            servo.InRiserva = true; servo.Distanza = 20;
            cripta.Contenuto.Add(servo); servi.Add(servo);
        }
        var cristallo = new Oggetto
        {
            Tipo = TipoOggetto.Fulcro,
            Nome = "cristallo di sangue",
            Sinonimi = "cristallo sangue cuore",
            Descrizione = "Un cristallo scuro alto come un bambino. Pulsa al ritmo del cuore di Osric. (Puoi ATTACCARLO oppure SPEZZARLO.)",
            FulcroCa = 11,
            FulcroPf = 10,
            FulcroCd = 13,
            FulcroNonMorti = true,
            FulcroLegatoId = osric.Id,
            FulcroTesto = "Il cristallo si spacca con il suono di cento respiri trattenuti.",
            FulcroTestoLegato = "«NO!» Osric si stringe il petto. La fiamma nera tra le sue dita si riduce a una scintilla."
        };
        cripta.Contenuto.Add(cristallo);
        osric.EvocaIds = servi.Select(x => x.Id).ToList(); osric.EvocaFulcroId = cristallo.Id; osric.EvocaTesto = "intona una preghiera al contrario: dalle tombe aperte escono, in ginocchio, due penitenti!";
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
        var chiaveGrata = Chiave("chiave della grata", "chiave grata condotto", "Una chiave a brugola arrugginita. Il cartellino dice: «Restituire a Dodici.» La data è di tre anni fa.");
        dodici.Bottino.Add(matricola); dodici.Bottino.Add(chiaveGrata);
        var d6 = Nodo(dodici, "«Un forgiato ha una matricola e un ordine. Per togliere l'ordine ci vuole un foglio di congedo con il sigillo Cannith. Io non ce l'ho. Però ho questa: gliela tenevo da parte.» Ti porge una targhetta di latta. «Nona Vite dice che i sigilli sono solo piombo con delle opinioni.»", EffettoDialogo.DaOggetto, matricola);
        var d7 = Nodo(dodici, "Dodici rimane immobile per undici secondi. Poi tende le braccia, pianissimo. Il gatto lo annusa, gli gira intorno alla testa e si addormenta sulla sua spalla. «Oh» dice Dodici. «Oh.»", EffettoDialogo.PrendeOggetto, gatto);
        var d8 = Nodo(dodici, "«Il regolamento dice: apri solo a chi porta qualcosa di importante.» La porta si apre a spirale, senza fare rumore, per non svegliare nessuno. «Giorno milleduecentoquattro. Il migliore.»", EffettoDialogo.AprePassaggio, stanza: gola);
        var d9 = Nodo(dodici, "«Sì. Dal deposito, a est, parte un condotto del vapore. Finisce davanti alla forgia. La chiave ce l'ho io: in tre anni non me l'ha chiesta nessuno.» Te la porge. «Però ci abitano tre mephit, e barano.»", EffettoDialogo.DaOggetto, chiaveGrata);
        Risposta(d1, "Come si libera un forgiato dai suoi ordini?", d6, unaVolta: true);
        Risposta(d1, "Ti ho portato un amico. (Gli mostri il gatto.)", d7, richiede: gatto, unaVolta: true);
        Risposta(d1, "C'è un'altra strada?", d9, unaVolta: true);
        Risposta(d7, "Si chiama Capitano.", d8);
        gola.Contenuto.Add(dodici);

        grataCondotto.Porta = new Porta { Nome = "grata del condotto", Genere = Genere.Femminile, Descrizione = "Una grata arrugginita, avvitata male. Dall'altra parte qualcuno ride e sbatte una carta sul tavolo.", ChiusaAChiave = true, ChiaveId = chiaveGrata.Id, CdScasso = 13, CdSfondare = 13 };
        var sbuffo = Catalogo.CreaMostro("steam_mephit");
        sbuffo.Nome = "Sbuffo"; sbuffo.NomeProprio = true; sbuffo.Genere = Genere.Maschile; sbuffo.Sinonimi = "sbuffo mephit vapore folletto"; sbuffo.Descrizione = "Un ometto di vapore con ali da pipistrello e una visiera verde da croupier. Ha un asso nella manica e nessuna manica.";
        sbuffo.Comportamento = Comportamento.Guardingo; sbuffo.PuntiFerita = 17; sbuffo.Distanza = 20;
        sbuffo.Saluto = "Tre creature di vapore alzano gli occhi dalle carte. «Finalmente» fischia quella con la visiera. «Ci manca il quarto.»";
        sbuffo.Ira = "«Ha guardato le mie carte!» Il condotto si riempie di vapore e di insulti."; sbuffo.Fuga = "I tre mephit si infilano in un buco della tubatura, portandosi via il tavolo.";
        sbuffo.Informazioni = "«Vai, vai. Tanto stavo perdendo.»"; sbuffo.CdIntimidire = 13; sbuffo.CdPersuadere = 13; sbuffo.CdIngannare = 13; sbuffo.Prezzo = 10;
        sbuffo.TestoMorte = "Sbuffo fa un fischio lungo, come una teiera soddisfatta."; sbuffo.Resti = "è una pozzanghera tiepida con una visiera"; sbuffo.Bottino.Add(Monete(22));
        var sb1 = Nodo(sbuffo, "«Si gioca a Tre Draghi. Posta: dieci monete. Oppure la pelle, se sei al verde.»");
        var sb2 = Nodo(sbuffo, "Cali il drago d'oro. Silenzio. Una goccia cade nel tubo. «Ha vinto» dice uno. «Impossibile» dice l'altro: «stavamo barando in tre!» Ti spingono davanti un mucchietto di monete, con molto rispetto.", EffettoDialogo.DaMonete, quantita: 25);
        var sb3 = Nodo(sbuffo, "«Tris di Khyber!» esultano i mephit, con carte diverse da quelle di prima. Le tue monete evaporano. Letteralmente.");
        var sb4 = Nodo(sbuffo, "«È giusto. Hai pagato, o hai vinto: qui fa lo stesso.» Sbuffo si scosta dal passaggio. «Laggiù c'è quello grosso. Non sa giocare: dice sempre la verità.»", EffettoDialogo.Pacifica);
        var sb5 = Nodo(sbuffo, "Sbuffo si toglie la visiera, con lentezza. «Al tavolo certe cose non si dicono.»", EffettoDialogo.Attacca);
        Risposta(sb1, "Gioco. (Guardi le loro facce, per quanto si può.)", sb2, sb3, Abilita.Intuizione, 12, costo: 10, unaVolta: true);
        Risposta(sb1, "Gioco. (E baro meglio di loro.)", sb2, sb5, Abilita.RapiditaDiMano, 13, costo: 10, unaVolta: true);
        Risposta(sb1, "Pago il pedaggio e passo.", sb4, costo: 8);
        Risposta(sb1, "Avete tutti e tre lo stesso asso.", sb5);
        Risposta(sb2, "Alla prossima, signori.", sb4); Risposta(sb3, "Almeno fatemi passare.", sb4);
        condotto.Contenuto.Add(sbuffo);
        for (int i = 1; i <= 2; i++)
        {
            var mephit = Catalogo.CreaMostro("steam_mephit");
            mephit.Nome = "mephit del vapore"; mephit.Genere = Genere.Maschile; mephit.Sinonimi = "mephit vapore folletto"; mephit.Descrizione = "Vapore, ali e cattive intenzioni. Tiene le carte al contrario: le vedi tutte."; mephit.PuntiFerita = 10; mephit.Distanza = 25;
            mephit.Comportamento = Comportamento.Guardingo; mephit.TestoMorte = "Il mephit si dissolve con un PUF risentito."; mephit.Resti = "è una pozzanghera tiepida";
            condotto.Contenuto.Add(mephit);
        }

        fonderia.Contenuto.Add(Scena("targa", "targa iscrizione ottone poesia", "«Prima il respiro, ché senza aria il fuoco muore. Poi il fuoco, ché senza fuoco l'acqua dorme. Poi il fiato dell'acqua, che spinge. E infine il pugno, che crea.» Firmato: 12.", femminile: true));
        Meccanismo(fonderia, "mantice", "mantice soffietto", Genere.Maschile, "Un mantice di cuoio grande come una vela.", 1, "Spingi il mantice: un lungo respiro attraversa la fonderia.");
        Meccanismo(fonderia, "caldaia", "caldaia leva", Genere.Femminile, "Una caldaia panciuta, con una leva d'accensione.", 2, "La leva scatta, e nella caldaia il fuoco si risveglia ruggendo.");
        Meccanismo(fonderia, "valvola", "valvola tubi", Genere.Femminile, "Una valvola rossa da cui partono cento tubi pieni di vapore.", 3, "Giri la valvola: il vapore fischia nei tubi come un coro.");
        Meccanismo(fonderia, "maglio", "maglio pugno", Genere.Maschile, "Un maglio a forma di pugno, sospeso sopra un'incudine.", 4, "Tiri la catena del maglio...");
        fonderia.Contenuto.Add(new Trappola
        {
            Nome = "getto di vapore",
            Genere = Genere.Maschile,
            Sinonimi = "getto vapore tubo trappola",
            Direzione = Direzione.Sud,
            CdPercezione = 13,
            CdDisinnesco = 13,
            CdTiroSalvezza = 13,
            TiroSalvezza = Caratteristica.Destrezza,
            DanniN = 3,
            DanniD = 4,
            TipoDanno = TipoDanno.Fuoco,
            TestoTrovata = "Davanti al portone un tubo incrinato vibra a intervalli regolari: basta un passo sbagliato per prendersi una vampata.",
            TestoScatto = "Un tubo esplode in un getto di vapore bollente!"
        });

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
        bastione.Bottino.Add(nucleo); bastione.Bottino.Add(spillaBastione); bastione.Bottino.Add(Monete(25));
        bastione.Fuga = "Bastione si apre il petto, ne toglie una sfera di vento e la posa a terra, accanto alla spilla. Il suo nucleo, quello vero, continua a battere. Se ne va contando i passi ad alta voce. Arrivato a dieci smette di contare.";
        forgia.CodiceAggiuntivo = Tarata("mo_bastione", 4, 9);
        var b1 = Nodo(bastione, "«Puoi parlare. Io ascolto. Poi dobbiamo combattere.»");
        var b2 = Nodo(bastione, "«Una notte ti vidi vendere il Cuore. Era la tua voce. La tua FACCIA. Contavi le monete. Quando capii che non eri tu, avevo già giurato davanti al giudice. Un forgiato non sa mentire: nessuno dubitò di me.»");
        var b3 = Nodo(bastione, "«Il Casato mi ha messo a guardia della forgia. Se abbandono il posto, il mio nucleo si spegne. Se resto, devo fermare chi entra. Ho fatto i conti milleduecento volte. Finiscono tutti con te che mi abbatti.» Una pausa. «È una bella fine. La preferisco alle altre.»");
        var b4 = Nodo(bastione, "Sembra che sorrida, ma non ha una bocca. «Lo so. Per questo adesso posso colpirti senza paura: so che vincerai. In guardia, piccola spada.»", EffettoDialogo.Attacca);
        var b5 = Nodo(bastione, "«Giusto.» Bastione solleva il maglio. «Mi avresti deluso.»", EffettoDialogo.Attacca);
        Risposta(b1, "Perché hai testimoniato contro di me?", b2, unaVolta: true); Risposta(b1, "Vieni via con me.", b3, unaVolta: true); Risposta(b1, "Ti perdono, Bastione.", b4); Risposta(b1, "Basta parole.", b5);
        var b6 = Nodo(bastione, "Bastione legge il foglio. Lo rilegge. «Qui dice che non ho più ordini.» Il maglio gli scivola di mano e fa tremare il pavimento. «Il sigillo profuma di acciughe.» Una lunga pausa. «Non sono autorizzato a notarlo.»");
        var b7 = Nodo(bastione, "«Che cosa fa, uno che può fare quello che vuole?» Ci pensa. Sei secondi: per lui sono un'eternità. «Vorrei vedere il mare. E poi vorrei tornare da te. In quest'ordine. O nell'altro.»", EffettoDialogo.Fugge);
        var b8 = Nodo(bastione, "«Il tuo ragionamento è corretto.» Il maglio si abbassa di un palmo. «Se la parola data a te era precedente, l'ordine del Casato è nullo. Sono stato in errore per trentadue giorni.» Un altro palmo. «È una sensazione molto spiacevole. Come la sopportate?»");
        var b9 = Nodo(bastione, "«C'è un errore al terzo passaggio» dice Bastione, con dolcezza. «Mi dispiace. Speravo che non ci fosse.»", EffettoDialogo.Attacca);
        Risposta(b1, "Ho qui il tuo congedo.", b6, richiede: congedo);
        Risposta(b1, "Avevi giurato prima a me. Un ordine non annulla un giuramento.", b8, b9, Abilita.Storia, 15, unaVolta: true);
        Risposta(b6, "Sei libero, Bastione.", b7);
        Risposta(b8, "Con gli amici. Va', adesso.", b7);
        forgia.Contenuto.Add(bastione);

        // ---- Il treno folgore: un altro nucleo, per chi non vuole affrontare Bastione ----
        var orlo = Png("Orlo", "commoner", "Il controllore del Casato Orien: berretto, paletta e un fischietto che tiene tra i denti anche quando parla.", "controllore orien uomo capotreno", Genere.Maschile);
        NonAttaccabile(orlo, "Orlo fischia. Sul binario accanto, sei persone in divisa alzano la testa. Lasci perdere.");
        var or1 = Nodo(orlo, "«Fiii! Biglietto. Il vagone di coda è merci: vietato ai passeggeri, sconsigliato ai vivi.»");
        var or2 = Nodo(orlo, "«Fiii! In carrozza!» Orlo buca il biglietto, poi ne buca un altro per sicurezza. «Tra un giro si ripassa di qui. Se cadi, il resto non è rimborsabile.»", EffettoDialogo.AprePassaggio, stanza: binario);
        var or3 = Nodo(orlo, "Rincorsa, vento, un secondo di niente sotto i piedi: poi la maniglia del vagone. Torni a terra con un salto e un inchino. «Fiii...» fa Orlo, ammirato. «Va bene. Quello vale un biglietto.»", EffettoDialogo.AprePassaggio, stanza: binario);
        var or4 = Nodo(orlo, "La maniglia ti sfugge di un dito. Orlo ti riacchiappa per la cintura senza smettere di fischiare. «Biglietto» ripete.");
        var or5 = Nodo(orlo, "«Una donna di Talenta, stamattina. Aveva un biglietto regolare e due pteranodonti nel bagaglio a mano. È salita e non è più scesa. Il regolamento non dice niente sugli pteranodonti.»");
        var or6 = Nodo(orlo, "«Un'ISPEZIONE?» Si raddrizza il berretto. «Il facchino del vagone è in regola! Morde solo i ladri!» Si fa da parte, sull'attenti.", EffettoDialogo.AprePassaggio, stanza: binario);
        Risposta(or1, "Un biglietto, anche in piedi.", or2, costo: 8, unaVolta: true);
        Risposta(or1, "Ispezione del Casato. Apra il vagone, e speriamo per lei.", or6, or4, Abilita.Inganno, 13, unaVolta: true);
        Risposta(or1, "(Prendi la rincorsa.)", or3, or4, Abilita.Acrobazia, 13, unaVolta: true);
        Risposta(or1, "Che cosa trasporta?", or5);
        binario.Contenuto.Add(orlo);

        var facchino = Catalogo.CreaMostro("animated_armor");
        facchino.Nome = "facchino d'acciaio"; facchino.Genere = Genere.Maschile; facchino.Sinonimi = "facchino acciaio armatura automa"; facchino.Descrizione = "Un'armatura da trasporto con quattro braccia e un berretto da ferroviere saldato in testa.";
        Statistiche(facchino, pf: 26, ca: 15, distanza: 15, pp: 8, iniziativa: 0, gs: 1, 2, 0, 1, -4, -2, -4);
        facchino.Comportamento = Comportamento.Dormiente; facchino.Inorganico = true; facchino.NomeAttacco = "una valigia"; facchino.BonusAttacco = 4; facchino.DanniN = 1; facchino.DanniD = 6; facchino.BonusDanni = 2; facchino.TipoDanno = TipoDanno.Contundente; facchino.NumeroAttacchi = 1; facchino.NomeAttaccoDistanza = ""; facchino.Vulnerabilita = Catalogo.Bit(TipoDanno.Fulmine); facchino.Immunita = Catalogo.Bit(TipoDanno.Veleno);
        facchino.TestoMorte = "Il facchino d'acciaio crolla in dodici pezzi, tutti etichettati."; facchino.Resti = "è in attesa di smistamento";
        vagone.Contenuto.Add(facchino);
        var valigetta = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        valigetta.Nome = "valigetta Cannith"; valigetta.Genere = Genere.Femminile; valigetta.Sinonimi = "valigetta valigia documenti forziere"; valigetta.Descrizione = "Una valigetta di cuoio con una serratura a combinazione. La combinazione è scritta sotto, a matita, e poi cancellata male."; valigetta.ChiusoAChiave = true; valigetta.CdScasso = 11; valigetta.Distruttibile = true; valigetta.CdRompere = 11;
        valigetta.TestoDistrutto = "La valigetta si apre come un'ostrica, spargendo ricevute.";
        valigetta.Contenuto.Add(Monete(30)); valigetta.Contenuto.Add(Pozione("pozione del viaggiatore", "pozione viaggiatore")); valigetta.Contenuto.Add(Frammento("frammento folgore", "frammento folgore siberys"));
        valigetta.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "ordine di acquisto", Sinonimi = "ordine acquisto lettera foglio", Descrizione = "«Casato Cannith a K.: confermiamo il prezzo pattuito per il Cuore di Cyre. Nessuno dei suoi cinque soci dovrà poterla riconoscere. Come lo ottenga, non ci riguarda.» Cinque soci. Ti contano ancora." });
        vagone.Contenuto.Add(valigetta);

        var skree = Catalogo.CreaMostro("tough");
        skree.Nome = "Comandante Skree"; skree.NomeProprio = true; skree.Genere = Genere.Femminile; skree.Sinonimi = "comandante skree halfling ladra predona donna"; skree.Descrizione = "Una halfling delle Pianure Talenta, con una maschera d'osso di dinosauro e una sciarpa lunga il doppio di lei. Tiene sotto il braccio una sfera di vetro che le fa le linguacce.";
        Statistiche(skree, pf: 22, ca: 14, distanza: 25, pp: 12, iniziativa: 3, gs: 1, 0, 3, 1, 1, 1, 2);
        skree.Umanoide = true; skree.Comportamento = Comportamento.Guardingo; skree.NomeAttacco = "il boomerang affilato"; skree.BonusAttacco = 5; skree.DanniN = 1; skree.DanniD = 6; skree.BonusDanni = 3; skree.TipoDanno = TipoDanno.Tagliente; skree.NumeroAttacchi = 1;
        skree.NomeAttaccoDistanza = "il boomerang affilato"; skree.BonusDistanza = 5; skree.DanniDistanzaN = 1; skree.DanniDistanzaD = 6; skree.BonusDanniDistanza = 2; skree.TipoDannoDistanza = TipoDanno.Tagliente;
        skree.Saluto = "In fondo al tetto, con la sciarpa che schiocca nel vento, c'è una halfling mascherata. «Ferma lì!» grida. «Questo è un furto! Cioè, il MIO furto! Trovatene un altro!»";
        skree.Ira = "«Artiglio! Beccuccio! Colazione!»"; skree.Fuga = "Skree fischia, salta nel vuoto e atterra su uno pteranodonte. «Salutami Sharn!» Dietro di lei qualcosa rotola sul tetto.";
        skree.Informazioni = "«Passa pure. Occhio al ponte.»"; skree.CdIntimidire = 14; skree.CdPersuadere = 14; skree.CdIngannare = 14;
        skree.TestoMorte = "Skree si accascia contro un comignolo. La maschera le scivola via: avrà vent'anni. «Uffa» dice.";
        skree.Bottino.Add(nucleoScorta); skree.Bottino.Add(Monete(20));
        var ptera = new List<Mostro>();
        foreach (var nomeP in new[] { "Artiglio", "Beccuccio" })
        {
            var pt = Catalogo.CreaMostro("pteranodon");
            pt.Nome = nomeP; pt.NomeProprio = true; pt.Genere = Genere.Maschile; pt.Sinonimi = "pteranodonte rettile dinosauro " + nomeP.ToLowerInvariant(); pt.Descrizione = "Uno pteranodonte con le redini e un campanellino. Vola controvento per il gusto di farlo."; pt.PuntiFerita = 10; pt.InRiserva = true;
            tetto.Contenuto.Add(pt); ptera.Add(pt);
        }
        skree.EvocaIds = ptera.Select(x => x.Id).ToList(); skree.EvocaTesto = "fischia con due dita. Dalle nuvole piombano due pteranodonti, scampanellando!";
        var sk1 = Nodo(skree, "«Hai tre ponti di tempo» grida Skree. «Poi mi annoio.»");
        var sk2 = Nodo(skree, "«Zim? Zim di Zia Pina?» Skree alza la maschera. «È mio cugino! Mi disse che gli avevano rubato il nucleo!» Un silenzio, pieno di vento. «Oh. OH. Quella era la SUA carrozza?»", EffettoDialogo.DaOggetto, nucleoScorta);
        var sk3 = Nodo(skree, "Skree pesa la borsa, poi la sfera, poi te. «Affare fatto. Tanto mi morde.» Te la lancia. L'elementale protesta.", EffettoDialogo.DaOggetto, nucleoScorta);
        var sk4 = Nodo(skree, "«Digli che la zia vuole sapere quando si sposa!» Si calca la maschera e prende la rincorsa.", EffettoDialogo.Fugge);
        var sk5 = Nodo(skree, "«Zim non parla mai di me» dice Skree, ferita. «Quindi menti.» Si porta due dita alla bocca.", EffettoDialogo.Attacca);
        var sk6 = Nodo(skree, "«PONTE!» urli. Skree si butta a terra. Il ponte passa. La sfera rotola, e quando lei rialza la testa ce l'hai in mano tu. «Questa» ammette «era buona.»", EffettoDialogo.DaOggetto, nucleoScorta);
        Risposta(sk1, "Zim ha bisogno di quella sfera. Sei di Talenta anche tu: lo conosci?", sk2, sk5, Abilita.Persuasione, 12, unaVolta: true);
        Risposta(sk1, "Te la compro.", sk3, costo: 25, unaVolta: true);
        Risposta(sk1, "(Guardi oltre le sue spalle e spalanchi gli occhi.)", sk6, sk5, Abilita.Intrattenere, 13, unaVolta: true);
        Risposta(sk1, "Facciamo che il furto è mio.", sk5);
        Risposta(sk2, "Ci penso io a ridargliela.", sk4); Risposta(sk3, "È un piacere.", sk4); Risposta(sk6, "Alla prossima, Comandante.", sk4);
        tetto.Contenuto.Add(skree);

        // ===================================================================================================
        //  ATTO V — VOLTA DEL CIELO
        // ===================================================================================================
        var zim = Png("Zim", "commoner", "Un halfling delle Pianure Talenta con gli occhialoni da volo e una penna di dinosauro nel cappello. Guarda la sua carrozza come si guarda un cane malato.", "halfling pilota cocchiere uomo", Genere.Maschile);
        NonAttaccabile(zim, "È l'unico pilota che ti porterebbe. Meglio tenerlo intero.");
        var zm1 = Nodo(zim, "«La Zia Pina è la carrozza più veloce di Sharn! Quando vola. Cioè, adesso no. Le hanno rubato il nucleo elementale. Senza, è una vasca da bagno con delle ambizioni.»");
        var zm2 = Nodo(zim, "«Un nucleo? Ci vorrebbe un elementale dell'aria imbottigliato. Il più grosso sta giù negli Ingranaggi, nella forgia proibita, con un bestione d'acciaio a fargli la guardia. Oppure...» Indica il binario, a nord. «I Cannith ne spediscono uno al mese, col treno folgore. Vagone di coda.»");
        var zm3 = Nodo(zim, "Zim avvita il nucleo al suo posto, sfrattando i piccioni con mille scuse. La Zia Pina tossisce, si scuote e si alza a un palmo dalla piattaforma. «VOLA! Ti porto fin lassù, e anche indietro, quante volte vuoi. Destinazione est!»", EffettoDialogo.AprePassaggio, stanza: stazione);
        var zm4 = Nodo(zim, "«Da noi si dice: se insegui due dinosauri, uno ti mangia. Tu quanti ne insegui? Cinque? Per tutti gli spiriti.»");
        Risposta(zm1, "Dove lo trovo, un nucleo?", zm2); Risposta(zm1, "Devo andare a Volta del Cielo.", zm4, unaVolta: true); Risposta(zm1, "Questo può andare?", zm3, richiede: nucleo, unaVolta: true);
        Risposta(zm1, "Ti riporto una sfera che fa le linguacce.", zm3, richiede: nucleoScorta, unaVolta: true);
        stazione.Contenuto.Add(zim);

        Meccanismo(giardino, "maschera d'argento", "maschera kessa simbolo simboli", Genere.Femminile, "La maschera: il simbolo di Kessa. Se la guardi di lato, sembra il tuo viso.", 1, "La maschera si illumina di una luce grigia.");
        Meccanismo(giardino, "stella d'argento", "stella ilyana simbolo simboli", Genere.Femminile, "La stella: il simbolo di Ilyana. È l'unica con un diamante vero.", 2, "La stella brilla di luce bianca.");
        Meccanismo(giardino, "martello d'argento", "martello bastione simbolo simboli", Genere.Maschile, "Il martello: il simbolo di Bastione. Il più semplice di tutti.", 3, "Il martello si accende di luce azzurra.");
        Meccanismo(giardino, "zanna d'argento", "zanna varg simbolo simboli", Genere.Femminile, "La zanna: il simbolo di Varg.", 4, "La zanna si tinge di rosso.");
        Meccanismo(giardino, "fiamma d'argento", "fiamma osric simbolo simboli", Genere.Femminile, "La fiamma: il simbolo di Osric. Qualcuno ha provato a grattarla via.", 5, "La fiamma arde, argentea, senza calore.");

        // --- Le cucine: l'ingresso di servizio ---
        var chiaveMonta = Chiave("chiave del montavivande", "chiave montavivande", "Una chiavetta unta di burro.");
        montavivande.Porta = new Porta { Nome = "sportello del montavivande", Genere = Genere.Maschile, Descrizione = "Uno sportello di rame, largo quanto basta. Sopra, un cartello: «NON È UN GIOCO.»", ChiusaAChiave = true, ChiaveId = chiaveMonta.Id, CdScasso = 16, CdSfondare = 17 };
        var bertoldo = Png("Monsù Bertoldo", "tough", "Uno gnomo rotondo con un cappello da cuoco più alto di lui. Dirige i coltelli volanti con un mestolo, come un'orchestra.", "bertoldo cuoco chef gnomo monsù", Genere.Maschile);
        Statistiche(bertoldo, pf: 24, ca: 12, distanza: 20, pp: 12, iniziativa: 0, gs: 0, 1, 0, 2, 2, 1, 1);
        bertoldo.Comportamento = Comportamento.Guardingo; bertoldo.NomeAttacco = "il mestolo rovente"; bertoldo.BonusAttacco = 5; bertoldo.DanniN = 1; bertoldo.DanniD = 6; bertoldo.BonusDanni = 2; bertoldo.TipoDanno = TipoDanno.Fuoco; bertoldo.NomeAttaccoDistanza = "una padella"; bertoldo.BonusDistanza = 5; bertoldo.DanniDistanzaN = 1; bertoldo.DanniDistanzaD = 6; bertoldo.BonusDanniDistanza = 1; bertoldo.TipoDannoDistanza = TipoDanno.Contundente; bertoldo.NumeroAttacchi = 1;
        bertoldo.Saluto = "«Tu!» Uno gnomo ti punta contro un mestolo. «Sei il cameriere nuovo o sei la cena?»";
        bertoldo.Ira = "«NELLA MIA CUCINA?» I coltelli smettono di affettare e si girano, tutti insieme."; bertoldo.Fuga = "Bertoldo si toglie il cappello, lo posa sul brasato e se ne va in lutto.";
        bertoldo.Informazioni = "«Vai, vai, si raffredda!»"; bertoldo.CdIntimidire = 14; bertoldo.CdPersuadere = 13; bertoldo.CdIngannare = 12;
        bertoldo.TestoMorte = "Bertoldo crolla nella panna montata. «Troppa... cannella...»"; bertoldo.Bottino.Add(chiaveMonta); bertoldo.Bottino.Add(Monete(15)); bertoldo.Bottino.Add(Pozione("brodo ristretto", "brodo ristretto pozione", true));
        var lame = new List<Mostro>();
        for (int i = 1; i <= 3; i++)
        {
            var lama = Catalogo.CreaMostro("animated_flying_sword");
            lama.Nome = "coltello volante"; lama.Genere = Genere.Maschile; lama.Sinonimi = "coltello coltelli volante lama"; lama.Descrizione = "Un trinciante che vola, affilato e servile."; lama.PuntiFerita = 7; lama.ClasseArmatura = 14; lama.DanniD = 4; lama.BonusDanni = 1; lama.InRiserva = true; lama.TestoMorte = "Il coltello si pianta nel tagliere e ci resta."; lama.Resti = "è conficcato in un tagliere";
            cucine.Contenuto.Add(lama); lame.Add(lama);
        }
        bertoldo.EvocaIds = lame.Select(x => x.Id).ToList(); bertoldo.EvocaTesto = "batte il mestolo sul leggio: «Tagliare a JULIENNE!» Tre coltelli si alzano in volo!";
        var be1 = Nodo(bertoldo, "«Allora? Il soufflé non aspetta. Il soufflé non ha MAI aspettato nessuno.»");
        var be2 = Nodo(bertoldo, "Bertoldo ti raddrizza le spalle, ti mette in mano un vassoio e una chiavetta. «Finalmente uno che sa stare in piedi! Il montavivande è là. La signora non mangia, ma tu portaglielo lo stesso. È importante che qualcuno glielo porti.»", EffettoDialogo.DaOggetto, chiaveMonta);
        var be3 = Nodo(bertoldo, "«Cannella.» Bertoldo assaggia. Impallidisce. Riassaggia. «Un pizzico di CANNELLA. Trent'anni che cercavo...» Ti bacia sulle guance e ti dà una chiave. «Sali. Diglielo tu, che stasera è perfetto.»", EffettoDialogo.DaOggetto, chiaveMonta);
        var be4 = Nodo(bertoldo, "Bertoldo assaggia. Sputa. Ti guarda come si guarda un incendio. «ACETO?»", EffettoDialogo.Attacca);
        var be5 = Nodo(bertoldo, "«Da trentadue sere apparecchia per sei e non tocca niente. Una sera ha pianto nel consommé: era salatissimo.» Abbassa il mestolo. «Prima era una buona padrona. Poi venne quella sua amica, quella che non sbagliava mai un nome. Io non mi fido di chi non sbaglia mai.»");
        Risposta(be1, "Il cameriere nuovo. Da quale lato si serve?", be2, be4, Abilita.Inganno, 12, unaVolta: true);
        Risposta(be1, "(Assaggi la salsa.) Manca qualcosa.", be3, be4, Abilita.Sopravvivenza, 12, unaVolta: true);
        Risposta(be1, "Com'è, la signora, in questi giorni?", be5, unaVolta: true);
        Risposta(be1, "La cena sei tu.", be4);
        cucine.Contenuto.Add(bertoldo);
        var ilyana = Boss("mage", "Lady Ilyana", "Bellissima, immobile, vestita come il giorno in cui vi conosceste. Attorno alle sue dita l'aria crepita.", "ilyana lady soren maga nobile donna", "");
        ilyana.Genere = Genere.Femminile;
        Statistiche(ilyana, pf: 38, ca: 14, distanza: 40, pp: 12, iniziativa: 2, gs: 4, -1, 2, 1, 5, 3, 2);
        ilyana.Umanoide = true; ilyana.NomeAttacco = "il pugnale d'argento"; ilyana.BonusAttacco = 5; ilyana.DanniN = 1; ilyana.DanniD = 4; ilyana.BonusDanni = 3; ilyana.TipoDanno = TipoDanno.Perforante; ilyana.NumeroAttacchi = 1;
        ilyana.NomeAttaccoDistanza = "un raggio di fuoco"; ilyana.BonusDistanza = 6; ilyana.DanniDistanzaN = 2; ilyana.DanniDistanzaD = 6; ilyana.BonusDanniDistanza = 1; ilyana.TipoDannoDistanza = TipoDanno.Fuoco;
        ilyana.IncantesimoUsi = 1; ilyana.IncantesimoTs = Caratteristica.Destrezza; ilyana.IncantesimoCd = 14; ilyana.IncantesimoDanniN = 3; ilyana.IncantesimoDanniD = 6; ilyana.IncantesimoTipo = TipoDanno.Fulmine; ilyana.IncantesimoAvvelena = false;
        ilyana.IncantesimoTesto = "traccia un arco nell'aria: tutte le candele esplodono in un'unica saetta!";
        ilyana.RitirataUsi = 2; ilyana.RitirataTesto = "svanisce in uno sbuffo di profumo e riappare dall'altra parte della sala.";
        ilyana.TestoMorte = "Ilyana si siede a terra, composta, come a un ricevimento. «Non ho io il Cuore. Me l'ha preso una notte, con la mia stessa faccia.» Indica il medaglione che porta al collo. «Salpa stasera. L'hai già incontrata, sai? Ti ha curato le ferite.»";
        Sconfitta(ilyana, "Ilyana ti adagia sulla sedia vuota in fondo alla tavola e ti versa da bere. «Ecco. Adesso siamo di nuovo tutti.» Le candele si spengono.");
        ilyana.Bottino.Add(chiaveLyrandar); ilyana.Bottino.Add(spillaIlyana); ilyana.Bottino.Add(Monete(40));
        ilyana.Comportamento = Comportamento.Guardingo; Incorruttibile(ilyana);
        ilyana.Saluto = "«Siediti» dice Ilyana. La tavola è apparecchiata per sei. «Il tuo posto è sempre rimasto apparecchiato. Se devi uccidermi, almeno non farlo a stomaco vuoto.»";
        ilyana.Ira = "«Peccato» dice Ilyana, posando il tovagliolo. «C'era il soufflé.» Le candele si fanno azzurre.";
        ilyana.Fuga = "Ilyana si slaccia il medaglione e la spilla e li posa nel tuo piatto. Poi esce sulla terrazza, senza mantello, e per la prima volta da trentadue sere qualcuno la sente ridere. O piangere. Dal salone non si capisce.";
        var il1 = Nodo(ilyana, "Ilyana ti versa da bere. La mano è fermissima. «Parla. Ho pagato per il silenzio così a lungo che non lo sopporto più.»");
        var il2 = Nodo(ilyana, "«I debiti di mio padre.» Lo dice come si nomina una malattia. «Trecentomila galifar. Mi disse che bastava una frase davanti a un giudice, e che tu avresti già avuto un accordo per fuggire. Volli crederci. È la cosa più costosa che abbia mai comprato.»");
        var il3 = Nodo(ilyana, "«Nessuno di noi.» Indica lo studio, e la cassaforte che immagini vuota. «Lo tenevo io. Una notte entrai e ne uscii con il Cuore in mano. Mi vide il maggiordomo, mi vide il cuoco. Peccato che stessi dormendo.»");
        var il4 = Nodo(ilyana, "Imiti quel suo sorriso, un secondo in ritardo sulla frase. «Cara. Sono io.» Il calice si ferma a mezz'aria. «Tu» sussurra Ilyana. «Con QUELLA faccia, stasera. Hai del coraggio.» Si slaccia il medaglione con le dita che tremano. «Ecco il lasciapassare. I patti erano questi. Vattene, Kessa, prima che trovi il coraggio anch'io.»", EffettoDialogo.DaOggetto, chiaveLyrandar);
        var il5 = Nodo(ilyana, "«Kessa non chiede mai due volte» dice Ilyana. «E non trattiene il respiro.» Le candele si fanno azzurre.", EffettoDialogo.Attacca);
        var il6 = Nodo(ilyana, "Scorre le firme con un dito. Quella di Varg. Quella di Osric. Si ferma sulla propria. «Io non so nemmeno dove sia, Veglia del Pugnale.» Alza gli occhi. «Allora non hai mai avuto un accordo. E io ti ho mandato a morire per una bugia scritta in bella grafia.»");
        var il7 = Nodo(ilyana, "«Una firma si falsifica» dice Ilyana. «Io ne so qualcosa.» Ma ha gli occhi lucidi, e questo la fa infuriare.", EffettoDialogo.Attacca);
        var il8 = Nodo(ilyana, "«Salpa stasera, sulla Promessa. Finge di essere una guaritrice: ti ha curato le ferite. Nello studio c'è una lettera che non ho avuto il coraggio di spedirti.» Si alza. «C'è anche il tuo stocco. Lucidato ogni settimana.»", EffettoDialogo.Fugge);
        var il9 = Nodo(ilyana, "Senza aggiungere altro, volta le spalle a chi crede tu sia. Trema.", EffettoDialogo.Fugge);
        var il10 = Nodo(ilyana, "«No» conviene Ilyana. «Non basta.» Una spada si stacca dalla parete, poi un'altra.", EffettoDialogo.Attacca);
        Risposta(il1, "Quanto valevo?", il2, unaVolta: true);
        Risposta(il1, "Dov'è il Cuore?", il3, unaVolta: true);
        Risposta(il1, "Leggi questo registro. Guarda le firme.", il6, il7, Abilita.Persuasione, 12, richiede: registro, unaVolta: true);
        Risposta(il1, "(Sorridi come sorriderebbe Kessa.) Cara. Sono io.", il4, il5, Abilita.Inganno, 15, unaVolta: true);
        Risposta(il1, "Un posto a tavola non basta.", il10);
        Risposta(il4, "(Te ne vai senza una parola, come farebbe lei.)", il9);
        Risposta(il6, "Dimmi dove trovo Kessa, e siamo pari.", il8);
        salone.Contenuto.Add(ilyana);
        salone.CodiceAggiuntivo = Tarata("mo_lady_ilyana", 5, 8);
        var spade = new List<Mostro>();
        for (int i = 1; i <= 2; i++)
        {
            var spadaVolante = Catalogo.CreaMostro("animated_flying_sword");
            spadaVolante.Nome = "spada da parata"; spadaVolante.Genere = Genere.Femminile; spadaVolante.Sinonimi = "spada volante parata"; spadaVolante.Descrizione = "Una spada da cerimonia che volteggia da sola, in attesa di un inchino o di una gola."; spadaVolante.ClasseArmatura = 13; spadaVolante.PuntiFerita = 9; spadaVolante.DanniD = 6; spadaVolante.BonusDanni = 1; spadaVolante.TestoMorte = "La spada da parata cade con un tintinnio offeso."; spadaVolante.Resti = "giace sul marmo, ormai soltanto una spada";
            spadaVolante.InRiserva = true; salone.Contenuto.Add(spadaVolante); spade.Add(spadaVolante);
        }
        ilyana.EvocaIds = spade.Select(x => x.Id).ToList(); ilyana.EvocaTesto = "schiocca le dita. Due spade da parata si staccano dalla parete e fanno un inchino!";
        salone.Contenuto.Add(new Trappola
        {
            Nome = "glifo di fuoco",
            Genere = Genere.Maschile,
            Sinonimi = "glifo fuoco trappola runa",
            Direzione = Direzione.Est,
            CdPercezione = 14,
            CdDisinnesco = 13,
            CdTiroSalvezza = 13,
            TiroSalvezza = Caratteristica.Destrezza,
            DanniN = 3,
            DanniD = 6,
            TipoDanno = TipoDanno.Fuoco,
            TestoTrovata = "Sullo stipite della porta a est riluce un glifo sottile: lo studio è sorvegliato dalla magia.",
            TestoScatto = "Un glifo sullo stipite avvampa in una fiammata!"
        });

        studio.Contenuto.Add(new Oggetto
        {
            Tipo = TipoOggetto.Generico,
            Nome = "lettera di Ilyana",
            Genere = Genere.Femminile,
            Sinonimi = "lettera foglio",
            DaIspirazione = true,
            TestoIspirazione = "La rabbia si fa fredda e lucida come una lama.",
            Descrizione = "Non è mai stata spedita. È indirizzata a te: «Kessa ci ha ingannati tutti. A Varg disse che volevi venderci. A Osric promise la Fiamma, a Bastione mostrò il tuo volto, a me offrì di cancellare i debiti di mio padre. Poi rubò il Cuore. Ora ti ha fatto evadere perché tu finisca il lavoro al posto suo: noi quattro siamo gli unici che possono riconoscerla. Non sperava che ci uccidessi: ne era sicura. È il suo solo errore, se vorrai. Finge di essere una guaritrice. Maelin non esiste. La PROMESSA salpa dalla torre a sud del viale. Non ti chiedo perdono. Ti chiedo di vincere.»"
        });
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
        var mercenarie = new List<Mostro>();
        for (int i = 1; i <= 2; i++)
        {
            var mercenaria = Catalogo.CreaMostro("bandit");
            mercenaria.Nome = "mercenaria"; mercenaria.Genere = Genere.Femminile; mercenaria.Sinonimi = "mercenaria soldata donna"; mercenaria.Descrizione = "Una veterana dell'Ultima Guerra, pagata per non far salire nessuno. Ha paura, ma ha anche tre figli.";
            Statistiche(mercenaria, pf: 22, ca: 14, distanza: 25, pp: 11, iniziativa: 1, gs: 1, 2, 1, 1, 0, 0, 0);
            mercenaria.NomeAttacco = "la sciabola"; mercenaria.BonusAttacco = 5; mercenaria.DanniN = 1; mercenaria.DanniD = 8; mercenaria.BonusDanni = 2; mercenaria.TipoDanno = TipoDanno.Tagliente; mercenaria.NomeAttaccoDistanza = "la balestra"; mercenaria.BonusDistanza = 4; mercenaria.DanniDistanzaN = 1; mercenaria.DanniDistanzaD = 8; mercenaria.BonusDanniDistanza = 1; mercenaria.TipoDannoDistanza = TipoDanno.Perforante;
            mercenaria.Morale = true; mercenaria.Grido = "«Alt!» La mercenaria ti guarda, poi guarda la nave, confusa. «Ma... non eri già a bordo? Ti ho appena visto salire!»"; mercenaria.Bottino.Add(Pozione("pozione da viaggio", "pozione viaggio"));
            if (i == 2) { mercenaria.Grido = ""; mercenaria.Bottino.Clear(); mercenaria.Bottino.Add(Monete(12)); }
            torre.Contenuto.Add(mercenaria); mercenarie.Add(mercenaria);
        }
        var voss = Catalogo.CreaMostro("bandit");
        voss.Nome = "capitana Voss"; voss.Genere = Genere.Femminile; voss.Sinonimi = "capitana voss ufficiale donna"; voss.Descrizione = "Un occhio di vetro e un contratto firmato. Li prende sul serio tutti e due.";
        Statistiche(voss, pf: 34, ca: 15, distanza: 20, pp: 12, iniziativa: 2, gs: 2, 2, 2, 2, 1, 1, 1);
        voss.Umanoide = true; voss.NomeAttacco = "lo spadone"; voss.BonusAttacco = 5; voss.DanniN = 1; voss.DanniD = 10; voss.BonusDanni = 2; voss.TipoDanno = TipoDanno.Tagliente; voss.NumeroAttacchi = 1; voss.NomeAttaccoDistanza = "";
        voss.TestoMorte = "La capitana Voss si toglie il contratto dal corsetto e lo strappa a metà. «Clausola di forza maggiore» dice."; voss.Bottino.Add(Monete(25)); voss.Bottino.Add(Pozione("pozione della capitana", "pozione capitana", true));
        torre.Contenuto.Add(voss);
        // Chi hai risparmiato mantiene la parola: Bastione toglie di mezzo le due mercenarie, Varg la capitana (codice Inform dell'autore)
        torre.CodiceAggiuntivo =
            "aiuti 0,\n       initial [;\n           if (self.aiuti) return;\n           self.aiuti = 1;\n" +
            "           if (" + Salvo("mo_bastione") + ") { remove " + "mo_mercenaria" + "; remove " + "mo_mercenaria_2" + "; self.aiuti = 2; }\n" +
            "           if (" + Salvo("mo_varg") + ") { remove mo_capitana_voss; self.aiuti = self.aiuti + 2; if (self.aiuti == 4) self.aiuti = 5; }\n       ],\n" +
            "       detto 0,\n       arrival [;\n           if (self.detto == 0) {\n               self.detto = 1;\n" +
            "               if (" + Salvo("mo_bastione") + ") print \"^Due mercenarie siedono contro il muro, legate con molta delicatezza. Accanto a loro c'è Bastione. ~Ho visto il mare~ dice. ~È grande. Poi sono tornato.~^\";\n" +
            "               if (" + Salvo("mo_varg") + ") print \"^In fondo alla passerella Varg tiene per la collottola una donna con un occhio di vetro. ~Va', cucciolo. Questa la intrattengo io.~^\";\n" +
            "               if (self.aiuti == 5) { print \"^La passerella è libera. Non hai nemmeno sguainato la spada.^\"; }\n" +
            "           }\n           ArrivalStealth();\n       ]";

        var kessa = Boss("spy", "Kessa", "Sei tu. Ogni cicatrice al posto giusto. Solo gli occhi sono sbagliati: cambiano colore a ogni lampo.", "cangiante sosia doppio donna", "");
        kessa.Genere = Genere.Femminile;
        Statistiche(kessa, pf: 58, ca: 15, distanza: 20, pp: 14, iniziativa: 4, gs: 4, 0, 5, 2, 2, 3, 4);
        kessa.Comportamento = Comportamento.Guardingo; Incorruttibile(kessa); kessa.Umanoide = true;
        kessa.Saluto = "«Eccoti. Sapevo che eri la lama migliore: per questo ho scelto te.» La tua voce, in bocca a lei, suona più sicura di quanto sia mai stata.";
        kessa.Ira = "«Peccato. Mi stavo affezionando a questo viso.» Kessa sguaina due pugnali identici a quello che ti misero in mano quella notte.";
        kessa.NomeAttacco = "i pugnali gemelli"; kessa.BonusAttacco = 6; kessa.DanniN = 1; kessa.DanniD = 6; kessa.BonusDanni = 3; kessa.TipoDanno = TipoDanno.Perforante; kessa.NumeroAttacchi = 2;
        kessa.NomeAttaccoDistanza = "una lama da lancio"; kessa.BonusDistanza = 6; kessa.DanniDistanzaN = 1; kessa.DanniDistanzaD = 8; kessa.BonusDanniDistanza = 3; kessa.TipoDannoDistanza = TipoDanno.Perforante;
        kessa.IncantesimoUsi = 1; kessa.IncantesimoTs = Caratteristica.Costituzione; kessa.IncantesimoCd = 14; kessa.IncantesimoDanniN = 3; kessa.IncantesimoDanniD = 6; kessa.IncantesimoTipo = TipoDanno.Veleno; kessa.IncantesimoAvvelena = true;
        kessa.IncantesimoTesto = "ti soffia in viso una polvere che odora di erbe medicinali. La stessa delle sue bende!";
        kessa.RitirataUsi = 2; kessa.RitirataTesto = "si dissolve nel vapore. Per un attimo ci sono tre te sul ponte, poi uno solo, lontano.";
        kessa.TestoMorte = "La trapassi. Kessa ti guarda con i tuoi occhi, piena di stupore. «Volevo solo... sapere... com'era essere qualcuno a cui si vuole bene.»";
        Sconfitta(kessa, "Kessa si inginocchia accanto a te e ti sistema una ciocca di capelli con il tuo stesso gesto. «Riposa. Vivrò io, al posto tuo. Vedrai: nessuno noterà la differenza.»");
        var biglietto = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "biglietto di Maelin", Sinonimi = "biglietto foglio", Descrizione = "La stessa calligrafia del biglietto nella zuppa: «Grazie. Non ce l'avrei mai fatta senza di te. Un'amica.» Sotto, il disegno di una maschera che ride." };
        var cuore = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "Cuore di Cyre", NomeProprio = false, Sinonimi = "cuore cyre cristallo voci", Importante = true, Descrizione = "Un cristallo grande come un pugno, caldo come una mano. Dentro, diecimila voci parlano piano, tutte insieme, come in una casa piena quando fuori piove. Una, di donna, canta. Si ferma sempre allo stesso verso." };
        var anelloTimone = Chiave("anello del timone", "anello timone chiave", "Un anello di comando del Casato Lyrandar, con un minuscolo kraken. Apre la plancia."); anelloTimone.Genere = Genere.Maschile;
        kessa.Bottino.Add(biglietto); kessa.Bottino.Add(cuore); kessa.Bottino.Add(anelloTimone);
        kessa.Fuga = "Kessa ti mette tra le mani il Cuore, l'anello del timone e un biglietto stropicciato. Tiene solo la bambola. Poi il suo viso smette di cambiare, uno qualunque, pallido, un po' storto. Il suo. Scende le scale della stiva e chiude piano la porta.";
        portaPlancia.Porta = new Porta { Nome = "porta della plancia", Genere = Genere.Femminile, Descrizione = "Vetro e ottone. Sull'architrave: «Chi tiene il timone decide.»", ChiusaAChiave = true, ChiaveId = anelloTimone.Id, CdScasso = 40, CdSfondare = 40 };
        var specchio = new Oggetto
        {
            Tipo = TipoOggetto.Fulcro,
            Nome = "specchio di fumo",
            Sinonimi = "specchio fumo cornice",
            Descrizione = "Uno specchio alto quanto te, legato all'albero. Riflette il ponte, la pioggia, te. Con un attimo di ritardo. (Puoi ATTACCARLO oppure SPEZZARLO.)",
            FulcroCa = 12,
            FulcroPf = 12,
            FulcroCd = 14,
            FulcroNonMorti = true,
            FulcroLegatoId = kessa.Id,
            FulcroTesto = "Lo specchio esplode in mille schegge, e in ognuna, per un istante, c'è una faccia diversa.",
            FulcroTestoLegato = "Kessa si porta le mani al viso, come se qualcuno gliel'avesse tolto."
        };
        ponte.Contenuto.Add(specchio);
        var riflessi = new List<Mostro>();
        for (int i = 1; i <= 2; i++)
        {
            var riflesso = Catalogo.CreaMostro("shadow");
            riflesso.Nome = "riflesso"; riflesso.Genere = Genere.Maschile; riflesso.Sinonimi = "riflesso immagine copia sosia"; riflesso.Descrizione = "Sei tu, ma al contrario: la cicatrice è dall'altra parte. Sorride quando non sorridi.";
            Statistiche(riflesso, pf: 11, ca: 12, distanza: 20, pp: 10, iniziativa: 2, gs: 0, 0, 2, 0, 0, 0, 0);
            // «non morto» lo lega allo specchio: quando si spezza, i riflessi svaniscono
            riflesso.NonMorto = true; riflesso.InRiserva = true; riflesso.NomeAttacco = "una lama di vetro"; riflesso.BonusAttacco = 5; riflesso.DanniN = 1; riflesso.DanniD = 6; riflesso.BonusDanni = 1; riflesso.TipoDanno = TipoDanno.Tagliente; riflesso.NumeroAttacchi = 1;
            riflesso.TestoMorte = "Il riflesso si incrina e cade in pezzi, sorpreso."; riflesso.Resti = "è un mucchietto di vetro";
            ponte.Contenuto.Add(riflesso); riflessi.Add(riflesso);
        }
        kessa.EvocaIds = riflessi.Select(x => x.Id).ToList(); kessa.EvocaFulcroId = specchio.Id; kessa.EvocaTesto = "sfiora lo specchio, e dal vetro escono altri due te. «Scegli bene» dicono in coro.";
        var k1 = Nodo(kessa, "«Chiedi pure. Te lo devo. E poi, da domani, dovrò sapere cosa rispondere quando mi chiameranno con il tuo nome.»");
        var k2 = Nodo(kessa, "«Perché eri l'unica cosa vera di quella compagnia. Gli altri erano facili: desideri, paure, debiti. Tu volevi solo riportare a casa dei morti. Non sapevo come si imita, una cosa così. Ci ho provato per tre anni.»");
        var k3 = Nodo(kessa, "«Diecimila voci, e nessuno che le ascolti. I Cannith pagherebbero una nazione per sapere come morì Cyre. E io, con quell'oro, potrei essere chiunque. Perfino te.»");
        var k4 = Nodo(kessa, "Per un istante il viso le trema, e sotto non c'è niente: una pagina bianca. «Non osare.» La voce non è più la tua. «Non osare avere pietà di me!»", EffettoDialogo.Attacca);
        var k5 = Nodo(kessa, "«E cinque.» Sorride con la tua bocca. «Vediamo chi di noi due è la sesta.»", EffettoDialogo.Attacca);
        Risposta(k1, "Perché proprio io?", k2, unaVolta: true); Risposta(k1, "Che cosa vuoi fare del Cuore?", k3, unaVolta: true); Risposta(k1, "Mi fai pena.", k4); Risposta(k1, "Varg. Osric. Bastione. Ilyana.", k5);
        var k6 = Nodo(kessa, "Kessa vede la bambola, e tutte le facce le passano sul viso insieme: la tua, quella di Maelin, quelle di sei famiglie. Poi più nessuna. «Dove...» La voce è quella di una bambina. «Stanza sei. Il letto vicino alla finestra. Chi l'ha tenuta?»");
        var k7 = Nodo(kessa, "«Velda» ripete Kessa. «La cuoca. Mi metteva da parte il pane bruciato, perché mi piaceva.» Si siede sulle assi bagnate, con la bambola in grembo. «Se scendo da questa nave senza una faccia, che cosa divento?»");
        var k8 = Nodo(kessa, "«Una che resta» le rispondi. Lei ci pensa. Ci pensa davvero.", EffettoDialogo.Fugge);
        var k9 = Nodo(kessa, "«NO.» Ti strappa gli occhi dalla bambola come da una ferita. «Non puoi arrivare qui e avere anche QUESTO!»", EffettoDialogo.Attacca);
        var k10 = Nodo(kessa, "«Li ho guardati, sai? Quelli che hai lasciato andare.» La tua faccia, su di lei, è improvvisamente stanca. «Avevo previsto tutto. Ti avevo costruito con tanta cura una ragione per odiarli. E tu hai cominciato a parlare.»");
        Risposta(k1, "Non tutti e quattro sono morti.", k10, unaVolta: true);
        Risposta(k1, "Questa era tua. (Le tendi la bambola senza volto.)", k6, k9, Abilita.Persuasione, 12, richiede: bambola, unaVolta: true);
        Risposta(k6, "Velda. Dice che avrebbe dovuto prenderti lei.", k7);
        Risposta(k7, "Una che resta.", k8);
        ponte.Contenuto.Add(kessa);
        // Osric cura chi gli ha ridato la Fiamma, Ilyana incrina l'incantesimo di Kessa
        ponte.CodiceAggiuntivo = Tarata("mo_kessa", 6, 9,
            "if (" + Salvo("mo_lady_ilyana") + ") { mo_kessa.mhp = mo_kessa.mhp - 14; mo_kessa.mmaxhp = mo_kessa.mhp; } if (" + Salvo("mo_fratello_osric") + ") p_hp = p_maxhp;");

        // --- La plancia: tre rotte, tre finali ---
        var lysse = Png("Lysse", "commoner", "Una mezzelfa del Casato Lyrandar, con il marchio del drago sul collo e le mani sul timone. Ha volato attraverso tutto, stanotte, senza voltarsi.", "pilota mezzelfa lyrandar timoniera donna", Genere.Femminile);
        NonAttaccabile(lysse, "È l'unica che sa come si scende. Meglio di no.");
        var rottaCasa = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "rotta di casa", Genere = Genere.Femminile, Sinonimi = "rotta casa carta", Importante = true, Descrizione = "Una riga di matita, corta: da qui fino a Dura Inferiore." };
        lysse.Bottino.Add(rottaCasa);
        var ly1 = Nodo(lysse, "«Mi hanno pagato per portare qualcuno con la tua faccia» dice la pilota, senza voltarsi. «Non mi hanno detto dove. Ho pensato: lo deciderà chi arriva fin qui.» Le sue dita tamburellano sul timone. «Allora. Dove?»");
        var ly2 = Nodo(lysse, "L'aeronave vira. All'alba scende tra i piloni di Dura Inferiore, e cento tende si gonfiano come vele. Velda è la prima. Non chiede niente. Tende le mani, e tu ci posi il Cuore.\n\nPer un po' si sentono solo voci. Poi una donna, dentro il cristallo, ricomincia a cantare. Arriva al verso dove si ferma sempre. Velda, piano, glielo suggerisce. E la canzone finisce.\n\nPim ti tira la manica. «Ha detto grazie» spiega. «Tutti insieme. È stato un po' confuso.»", EffettoDialogo.DaOggetto, rottaCasa);
        var ly3 = Nodo(lysse, "Due notti di volo, e poi il grigio: un muro di nebbia alto fino alle stelle. Lysse ferma la nave a un braccio dal confine. Tu vai a prua, insieme a diecimila voci, e apri le mani.\n\nIl Cuore non cade. Si scioglie, come fa la neve sull'acqua, e la nebbia si riempie di piccole luci che sanno la strada. Qualcuno ride. Qualcuno chiama un cane. Poi, per la prima volta in quattro anni, nella Landa Gemente c'è silenzio.\n\nAl campo, quella sera, Velda alza la testa da una tazza. «È arrivata» dice. E cancella un nome dal muro.", EffettoDialogo.Vittoria);
        var ly4 = Nodo(lysse, "I Cannith pagano in lingotti, e contano due volte. Non ti chiedono dove l'hai preso. Un uomo con i guanti chiude il Cuore in una scatola foderata di piombo, e le voci si interrompono a metà di una parola.\n\nOra puoi essere chiunque. Compri una casa a Volta del Cielo, con le finestre dalla parte del cielo. Dormi male. Una notte, allo specchio, ti sembra che la tua faccia arrivi con un attimo di ritardo.\n\nAdesso capisci Kessa. Era questo, che voleva insegnarti.", EffettoDialogo.Vittoria);
        var ly5 = Nodo(lysse, "«Ne porto tanta, di gente che scappa. Quasi tutti dicono una città. Pochi dicono un nome.» Un lampo le illumina il profilo. «Quelli arrivano.»");
        Risposta(ly1, "Dura Inferiore. C'è una donna che aspetta la fine di una canzone.", ly2, richiede: cuore);
        Risposta(ly1, "La Landa Gemente. Riportiamoli a casa.", ly3, richiede: cuore);
        Risposta(ly1, "Dai Cannith. Qualcuno deve pur guadagnarci qualcosa.", ly4, richiede: cuore);
        Risposta(ly1, "Che cosa faresti tu?", ly5, unaVolta: true);
        plancia.Contenuto.Add(lysse);
        plancia.CodiceAggiuntivo =
            "detto 0,\n       arrival [ n;\n           if (self.detto == 0) {\n               self.detto = 1;\n" +
            "               if (" + Salvo("mo_varg") + ") { n++; print \"^Dal vetro vedi la torre che si allontana. Varg ti saluta con tutt'e due le braccia, come si saluta una folla.^\"; }\n" +
            "               if (" + Salvo("mo_fratello_osric") + ") { n++; print \"^Laggiù, a Dura Inferiore, tra le tende dei profughi, brilla un punto d'argento. Osric ha acceso il fuoco.^\"; }\n" +
            "               if (" + Salvo("mo_bastione") + ") { n++; print \"^Bastione è ancora sulla passerella. Non saluta: conta. Vuole sapere esattamente tra quanto tornerai.^\"; }\n" +
            "               if (" + Salvo("mo_lady_ilyana") + ") { n++; print \"^A Volta del Cielo, in una sala senza soffitto, una tavola per sei ha tutte le candele accese.^\"; }\n" +
            "               if (" + Salvo("mo_kessa") + ") { n++; print \"^Dalla stiva sale una ninna nanna, stonata, cantata con una voce sola.^\"; }\n" +
            "               if (mo_varg has morto && mo_fratello_osric has morto && mo_bastione has morto && mo_lady_ilyana has morto && mo_kessa has morto) print \"^Dal vetro non vedi nessuno. Cinque nomi, cinque croci. La lista è finita, e la cabina è molto silenziosa.^\";\n" +
            "               if (n == 5) print \"^Cinque nomi, e nessuna croce. Non credevi che si potesse contare anche così.^\";\n" +
            "           }\n           ArrivalStealth();\n       ]";

        // Alla casa di guarigione si può riposare a ogni visita. Quando Ilyana è uscita di scena, «Maelin» è sparita (codice Inform dell'autore)
        // Maelin sparisce in «initial», prima della descrizione della stanza; la frase arriva subito dopo
        guarigione.CodiceAggiuntivo =
            "maelin_via 0,\n       initial [;\n           if ((mo_lady_ilyana has morto || parent(mo_lady_ilyana) == nothing) && pg_maelin in self) {\n               remove pg_maelin; move og_biglietto_di_maelin to self; self.maelin_via = 1;\n           }\n       ],\n" +
            "       arrival [;\n           long_rest_done = 0;\n           if (self.maelin_via == 1) {\n               self.maelin_via = 2;\n" +
            "               print \"^Il braciere è spento. Sullo sgabello di Maelin c'è solo un grembiule, piegato con cura, e un biglietto.^\";\n           }\n           ArrivalStealth();\n       ]";

        // Un livello all'uscita dalla prigione, poi uno per ciascuna delle quattro spille: Kessa si affronta di solito al 6°.
        // La vittoria è la rotta che la pilota ti dà; gli altri due finali usano l'effetto «Vittoria» del dialogo
        a.Vittoria.Tipo = TipoVittoria.PrendereOggetto;
        a.Vittoria.BersaglioId = rottaCasa.Id;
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
        new()
        {
            Tipo = TipoOggetto.Generico,
            Nome = nome,
            Genere = nome.StartsWith("frammento") ? Genere.Maschile : Genere.Femminile,
            Sinonimi = sinonimi,
            Importante = true,
            CodiceAggiuntivo = FrammentoUsa,
            Descrizione = "Un cristallo dorato, caduto dall'Anello nel cielo. È tiepido e vibra appena. (Scrivi USA per assorbirne l'energia.)"
        };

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

    /// <summary>
    /// Codice della stanza di un boss: al primo arrivo ne adatta i punti ferita e i colpi al livello dell'eroe (<paramref name="livello"/> è quello previsto),
    /// così i traditori si possono affrontare in qualunque ordine. Se l'eroe è molto indietro, il boss non lancia il suo incantesimo.
    /// </summary>
    private static string Tarata(string mostro, int livello, int pfPerLivello, string altro = "") =>
        "tarata 0,\n       initial [ d;\n           if (self.tarata) return;\n           self.tarata = 1;\n" +
        $"           d = p_level - {livello};\n           {mostro}.mhp = {mostro}.mhp + d * {pfPerLivello}; {mostro}.mmaxhp = {mostro}.mhp;\n" +
        $"           {mostro}.att_bonus = {mostro}.att_bonus + d / 2; {mostro}.r_bonus = {mostro}.r_bonus + d / 2;\n" +
        $"           if (d < 0) {mostro}.att_dmg = {mostro}.att_dmg - 1;\n" +
        $"           if (d < -1 && {mostro} provides ab_inc) {mostro}.ab_inc = 9;\n" +
        (altro.Length > 0 ? "           " + altro + "\n" : "") + "       ]";

    /// <summary>Condizione Inform: il traditore è stato risparmiato (è vivo e non è più in nessuna stanza).</summary>
    private static string Salvo(string mostro) => $"{mostro}.mhp > 0 && parent({mostro}) == nothing";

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
