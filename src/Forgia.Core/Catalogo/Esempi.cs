using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

/// <summary>Avventure di esempio, utili come punto di partenza e come test.</summary>
public static class Esempi
{
    public static Avventura NuovaVuota()
    {
        var a = new Avventura { Titolo = "La mia avventura" };
        var s = new Stanza { Nome = "Ingresso", Descrizione = "Il punto da cui parte la tua avventura.", X = 400, Y = 300, Sicura = true };
        a.Stanze.Add(s);
        a.StanzaInizialeId = s.Id;
        a.Vittoria.Tipo = TipoVittoria.RaggiungereStanza;
        return a;
    }

    public static Avventura CriptaDelBosco()
    {
        var a = new Avventura
        {
            Titolo = "La Cripta del Bosco",
            Autore = "Forgia",
            Introduzione = "Da settimane i boscaioli di Valfonda non tornano dal bosco. Si parla di banditi, di morti " +
                           "che camminano, e della vecchia cripta del Re dei Boschi, la cui corona d'argento non è mai stata trovata.\n\n" +
                           "Il capo villaggio ti ha chiesto di scoprire che cosa succede.",
            TestoInizio = "All'alba ti incammini tra gli alberi...",
            Epilogo = "Torni a Valfonda con la corona d'argento del Re dei Boschi. Quella sera, per la prima volta da settimane, " +
                      "nel villaggio si canta.",
        };

        var radura = Stanza(a, "Radura", 400, 420, "Una radura silenziosa tra querce secolari. Il sentiero prosegue a nord verso una collinetta di pietra.", sicura: true);
        var ingresso = Stanza(a, "Ingresso della cripta", 400, 260,
            "Un arco di pietra coperto di muschio si apre nel fianco della collina. Qualcuno ha acceso un fuoco qui davanti, e ci sono coperte sparse a terra.");
        var magazzino = Stanza(a, "Magazzino dei banditi", 640, 260, "Casse sfondate e sacchi di grano rubato. Puzza di topo.");
        var corridoio = Stanza(a, "Corridoio buio", 400, 100,
            "Un corridoio stretto scende nella collina. Le pietre del pavimento sono lisce e regolari.", buia: true);
        var tombe = Stanza(a, "Sala delle tombe", 400, -60,
            "Una sala bassa con nicchie scavate nelle pareti. In ogni nicchia giace uno scheletro con un'arma arrugginita sul petto.");
        var camera = Stanza(a, "Camera del Re", 640, -60,
            "Al centro della camera c'è un sarcofago di pietra con il coperchio spostato. Sulle pareti, affreschi di cacciatori e cervi.");
        radura.TestoPrimoIngresso = "Il vento porta odore di fumo: qualcuno è accampato qui vicino.";
        a.StanzaInizialeId = radura.Id;

        // Avanzamento: ogni stanza superata vale 1 traguardo (la sala delle tombe, lo scontro più duro, ne vale 2)
        // e anche la trappola del corridoio ne dà uno. Con le soglie 2 e 4 l'eroe arriva al ghoul di 3° livello.
        a.Avanzamento = Avanzamento.Traguardi;
        a.Traguardi2 = 2; a.Traguardi3 = 4; a.Traguardi4 = 7; a.Traguardi5 = 10; a.Traguardi6 = 13;
        tombe.Traguardi = 2;

        Collega(a, radura, Direzione.Nord, ingresso);
        var portaMag = Collega(a, ingresso, Direzione.Est, magazzino);
        portaMag.Porta = new Porta { Nome = "porta del magazzino", Descrizione = "Una porta di assi sconnesse." };
        Collega(a, ingresso, Direzione.Giu, corridoio);
        Collega(a, corridoio, Direzione.Nord, tombe);
        var portaRe = Collega(a, tombe, Direzione.Est, camera);

        var capo = Catalogo.CreaMostro("bandit");
        capo.Nome = "capo dei banditi";
        capo.Descrizione = "Un tagliagole dalla barba incolta, con una scimitarra e una balestra leggera."; capo.Comportamento = Comportamento.Guardingo; capo.Sinonimi = "capo bandito banditi";
        capo.Saluto = "Un uomo con una cicatrice sul mento si alza in piedi, la mano sull'elsa: \"Fermo dove sei! Questa cripta è nostra.\"";
        capo.Ira = "\"Basta parlare!\" Il capo dei banditi sguaina la scimitarra.";
        capo.Informazioni = "\"D'accordo, d'accordo. Noi qui ci dormiamo e basta: là sotto ci sono i morti, e non scendiamo più da giorni. " +
                            "La chiave della camera del Re è nel forziere del magazzino. Prendila, se ci tieni a morire.\"";
        capo.Fuga = "Il capo dei banditi impallidisce, raccoglie le sue cose e scappa nel bosco.";
        capo.Prezzo = 5;
        var borsa = Catalogo.CreaOggetto(TipoOggetto.Monete); borsa.Nome = "borsa di monete"; borsa.Valore = 12;
        capo.Bottino.Add(borsa);
        ingresso.Contenuto.Add(capo);

        var ratto = Catalogo.CreaMostro("giant_rat");
        ratto.Descrizione = "Un ratto grosso come un cane, con denti gialli e pelo arruffato.";
        magazzino.Contenuto.Add(ratto);
        var forziere = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        var chiave = Catalogo.CreaOggetto(TipoOggetto.Chiave);
        chiave.Nome = "chiave di bronzo"; chiave.Descrizione = "Una chiave di bronzo con un cervo inciso.";
        forziere.Contenuto.Add(chiave);
        forziere.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));
        magazzino.Contenuto.Add(forziere);
        portaRe.Porta = new Porta { Nome = "porta di bronzo", Descrizione = "Una porta di bronzo decorata con un cervo.", ChiusaAChiave = true, ChiaveId = chiave.Id };

        var trappola = Catalogo.CreaTrappola();
        trappola.Direzione = Direzione.Nord; trappola.CdVeleno = 11;
        corridoio.Contenuto.Add(trappola);

        for (int i = 0; i < 2; i++)
        {
            var sch = Catalogo.CreaMostro("skeleton");
            sch.Comportamento = Comportamento.Dormiente;
            sch.Descrizione = "Uno scheletro con una spada corta arrugginita e un arco corto.";
            if (i == 1) { sch.Nome = "scheletro con l'elmo"; sch.Sinonimi = "elmo"; }
            tombe.Contenuto.Add(sch);
        }
        var acqua = Catalogo.CreaOggetto(TipoOggetto.AcquaSanta);
        tombe.Contenuto.Add(acqua);

        var ghoul = Catalogo.CreaMostro("ghoul");
        ghoul.Descrizione = "Una creatura scheletrica dalla pelle grigia, con lunghe dita ad artiglio e denti aguzzi.";
        ghoul.TestoMorte = "Il ghoul crolla con un rantolo e non si muove più.";
        camera.Contenuto.Add(ghoul);
        var corona = new Oggetto
        {
            Tipo = TipoOggetto.Generico, Nome = "corona d'argento", Genere = Genere.Femminile, Sinonimi = "corona argento re",
            Descrizione = "Una corona d'argento lavorata a foglie di quercia."
        };
        camera.Contenuto.Add(corona);
        a.Vittoria.Tipo = TipoVittoria.PrendereOggetto;
        a.Vittoria.BersaglioId = corona.Id;
        return a;
    }

    /// <summary>
    /// «Le Segrete di Rocca Corvina» rifatta con l'editor. Rispetto all'originale scritta a mano in Inform mancano le parti
    /// che richiedono codice su misura: l'enigma delle statue (qui la cripta si apre con una chiave nascosta in sacrestia),
    /// il Sigillo Nero, gli incantesimi di Fratello Malvo, le erbe e la discesa nel pozzo.
    /// </summary>
    public static Avventura RoccaCorvina()
    {
        var a = new Avventura
        {
            Titolo = "Le Segrete di Rocca Corvina",
            Autore = "Forgia",
            Introduzione = "Da tre notti le campane di Pietrabianca tacciono. Qualcuno ha rubato la Reliquia di San Corvo dalla chiesa " +
                           "del villaggio, e i pastori giurano di aver visto luci verdi tra le rovine del vecchio monastero di Rocca Corvina, " +
                           "sulla montagna. Si parla di goblin, di tombe profanate, e di un monaco cacciato anni fa per aver studiato libri " +
                           "che nessuno dovrebbe leggere: Fratello Malvo.\n\nIl borgomastro ha offerto una ricompensa, ma nessuno ha avuto " +
                           "il coraggio di salire. Nessuno, tranne te.",
            TestoInizio = "Il sole sta tramontando quando raggiungi il sentiero che porta al monastero...",
            Epilogo = "Sollevi la Reliquia di San Corvo dall'altare: un tepore dolce ti risale lungo le braccia. Risali le scale, " +
                      "attraversi la navata silenziosa e scendi verso Pietrabianca. All'alba le campane del villaggio suonano a festa.",
        };

        var sentiero = Stanza(a, "Sentiero sotto il monastero", 400, 520,
            "Il sentiero di pietra si arrampica tra rovi e ginepri fino alle mura del monastero di Rocca Corvina, abbandonato da trent'anni. " +
            "Un portale ad arco, senza più battenti, si apre a nord sul cortile.", sicura: true);
        var cortile = Stanza(a, "Cortile in rovina", 400, 360,
            "Erbacce crescono tra le lastre sconnesse del cortile. A nord si erge la facciata della chiesa, con il rosone in frantumi. " +
            "A est una porta conduce al refettorio, da cui provengono voci rauche; a ovest un arco basso porta al giardino delle erbe.");
        var refettorio = Stanza(a, "Refettorio", 640, 360,
            "Un lungo tavolo di quercia, sfregiato da coltellate, occupa la sala. Ossa di pollo e boccali rovesciati ingombrano il pavimento. " +
            "Il camino è freddo.");
        var dormitorio = Stanza(a, "Dormitorio dei monaci", 760, 200,
            "File di brande sfondate, coperte ammuffite e un forte odore di goblin. In fondo, il letto del priore è stato trasformato " +
            "in un trono di pellicce. Una rastrelliera è appesa alla parete.");
        var giardino = Stanza(a, "Giardino delle erbe", 160, 360,
            "Le aiuole che un tempo i monaci curavano con amore sono diventate una giungla di salvia, ruta e malva selvatica. " +
            "Al centro c'è un vecchio pozzo di pietra.");
        var navata = Stanza(a, "Navata della chiesa", 400, 200,
            "La luce filtra dal rosone spezzato e disegna macchie colorate sul pavimento. In fondo alla navata c'è l'altare di pietra; " +
            "dietro, una botola di ferro chiude la scala che scende alla cripta.");
        var sacrestia = Stanza(a, "Sacrestia", 560, 60,
            "Una stanzetta silenziosa, protetta da una porta robusta. Armadi di legno scuro, un inginocchiatoio e un'aria di quiete " +
            "che i goblin non sono riusciti a guastare.", sicura: true);
        var cripta = Stanza(a, "Cripta superiore", 300, 40,
            "Una volta a botte, bassa e soffocante. Lungo le pareti si aprono decine di nicchie colme di ossa; in due nicchie più grandi " +
            "giacciono due scheletri quasi intatti, con armi arrugginite tra le mani.", buia: true);
        var ossario = Stanza(a, "Corridoio dell'ossario", 300, -120,
            "Un corridoio stretto, con le pareti fatte di teschi e femori incastrati nella calce. Il pavimento è lastricato di pietre quadrate. " +
            "A nord si vede una luce verdastra; a est una porta socchiusa.", buia: true);
        var laboratorio = Stanza(a, "Laboratorio del necromante", 540, -120,
            "Candele nere illuminano un tavolo ingombro di alambicchi, ossa etichettate e pergamene. Su un leggio c'è un diario rilegato in pelle scura.");
        var sala = Stanza(a, "Sala del Sigillo", 300, -280,
            "Una sala circolare illuminata da fiamme verdi che ardono senza consumare nulla. Al centro, su un altare d'ossidiana, " +
            "è inciso il Sigillo Nero.");
        a.StanzaInizialeId = sentiero.Id;
        cortile.TestoPrimoIngresso = "Su un muretto, un goblin con un arco tiene d'occhio il portale.";
        sala.TestoPrimoIngresso = "Un uomo magro, avvolto in un saio nero sbrindellato, si volta verso di te: \"Un eroe! Che tempismo. " +
                                  "Mi serviva proprio un ultimo corpo per il rito.\" Dal buio avanza barcollando uno zombi.";

        // Avanzamento a traguardi: cortile, refettorio, dormitorio, cripta e trappola valgono un traguardo ciascuno,
        // quindi l'eroe affronta Fratello Malvo al 3° livello.
        a.Avanzamento = Avanzamento.Traguardi;

        Collega(a, sentiero, Direzione.Nord, cortile);
        Collega(a, cortile, Direzione.Est, refettorio);
        Collega(a, refettorio, Direzione.Nord, dormitorio);
        Collega(a, cortile, Direzione.Ovest, giardino);
        Collega(a, cortile, Direzione.Nord, navata);
        var portaSacrestia = Collega(a, navata, Direzione.Est, sacrestia);
        var botola = Collega(a, navata, Direzione.Giu, cripta);
        Collega(a, cripta, Direzione.Nord, ossario);
        Collega(a, ossario, Direzione.Est, laboratorio);
        Collega(a, ossario, Direzione.Nord, sala);

        // --- Cortile e refettorio: goblin
        var sentinella = Goblin("goblin di sentinella", "goblin sentinella", "Una creaturina verdastra dalle orecchie a punta, con un arco corto e una scimitarra arrugginita.", 30, conArco: true);
        sentinella.Bottino.Add(Monete(3));
        cortile.Contenuto.Add(sentinella);

        var grasso = Goblin("goblin grasso", "goblin grasso", "Un goblin panciuto con un coltellaccio da cucina e una cotta di cuoio troppo stretta.", 20, conArco: false);
        grasso.NomeAttacco = "il coltellaccio";
        grasso.Comportamento = Comportamento.Guardingo;
        grasso.Saluto = "I due goblin balzano in piedi rovesciando i dadi. Quello grasso brandisce un coltellaccio: \"Ehi! Chi sei? Grisk non ha detto niente di visite!\"";
        grasso.Ira = "\"Basta chiacchiere!\" ringhia il goblin grasso. I due si lanciano su di te!";
        grasso.Fuga = "I goblin si guardano, impallidiscono, e se la danno a gambe dalla finestra.";
        grasso.Informazioni = "\"Va bene, va bene\" borbotta il goblin grasso. \"Noi siamo pagati per stare qui, mica per morire. Il capo, Grisk, " +
                              "dorme di là, nel dormitorio: ha lui la chiave della sacrestia. Il prete pazzo, Malvo, sta giù nella cripta con i suoi " +
                              "morti che camminano. La botola dietro l'altare la apre una chiave che il priore teneva in sacrestia.\"";
        grasso.Parla = "\"Te l'abbiamo già detto: Grisk di là, Malvo giù nella cripta. Ora lasciaci giocare.\"";
        grasso.CdIntimidire = 13; grasso.CdPersuadere = 15; grasso.CdIngannare = 13; grasso.Prezzo = 10;
        grasso.TestoMorte = "Il goblin grasso stramazza sul tavolo, rovesciando l'ultimo boccale.";
        grasso.Bottino.Add(Monete(4));
        var smilzo = Goblin("goblin smilzo", "goblin smilzo magro", "Un goblin ossuto e nervoso, con un arco corto a tracolla.", 25, conArco: true);
        smilzo.Comportamento = Comportamento.Guardingo;
        smilzo.Bottino.Add(Monete(2));
        refettorio.Contenuto.Add(grasso);
        refettorio.Contenuto.Add(smilzo);
        refettorio.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Scenario, Nome = "dadi d'osso", Plurale = true, Sinonimi = "dadi dado osso", Descrizione = "Tre dadi d'osso, truccati. Tipico." });

        // --- Dormitorio: Grisk
        var grisk = Catalogo.CreaMostro("goblin_boss");
        grisk.Nome = "Grisk"; grisk.NomeProprio = true; grisk.Sinonimi = "capo goblin";
        grisk.Descrizione = "Un goblin muscoloso, con un elmo cornuto e due scimitarre alla cintola. Porta una chiave al collo.";
        grisk.PuntiFerita = 21; grisk.ClasseArmatura = 17; grisk.Distanza = 20; grisk.GradoSfida = 1;
        grisk.NomeAttacco = "la scimitarra"; grisk.BonusAttacco = 4; grisk.DanniN = 1; grisk.DanniD = 6; grisk.BonusDanni = 2;
        grisk.TipoDanno = TipoDanno.Tagliente; grisk.NumeroAttacchi = 2;
        grisk.NomeAttaccoDistanza = "un giavellotto"; grisk.BonusDistanza = 4; grisk.DanniDistanzaN = 1; grisk.DanniDistanzaD = 6; grisk.BonusDanniDistanza = 2;
        grisk.TestoMorte = "Grisk crolla con un ultimo ringhio. Al collo porta ancora una grossa chiave di ferro.";
        var chiaveSacrestia = new Oggetto { Tipo = TipoOggetto.Chiave, Nome = "chiave di ferro", Genere = Genere.Femminile, Sinonimi = "chiave ferro",
                                            Descrizione = "Una grossa chiave di ferro con un corvo inciso sull'impugnatura." };
        grisk.Bottino.Add(chiaveSacrestia);
        var borsa = Monete(25); borsa.Nome = "borsa di monete"; borsa.Genere = Genere.Femminile; borsa.Plurale = false;
        grisk.Bottino.Add(borsa);
        dormitorio.Contenuto.Add(grisk);
        var martello = Catalogo.CreaArma("martello");
        martello.Descrizione = "Un martello da guerra appeso alla rastrelliera.";
        dormitorio.Contenuto.Add(martello);

        // --- Giardino
        giardino.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Scenario, Nome = "pozzo", Sinonimi = "pozzo fondo corda",
            Descrizione = "Un pozzo profondo una decina di metri, con una vecchia corda marcita. Qualcuno ci ha lasciato accanto una fiala d'argento." });
        var fiala = Catalogo.CreaOggetto(TipoOggetto.Pozione);
        fiala.Nome = "fiala d'argento"; fiala.Genere = Genere.Femminile; fiala.Superiore = true; fiala.Sinonimi = "fiala argento pozione";
        fiala.Descrizione = "Una fiala d'argento sigillata con la cera: una pozione di guarigione superiore.";
        giardino.Contenuto.Add(fiala);

        // --- Navata e sacrestia
        navata.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Scenario, Nome = "altare", Sinonimi = "altare pietra",
            Descrizione = "Un blocco di pietra grigia. Sul fronte è incisa una preghiera: «Prima la luce, poi la parola, infine il silenzio»." });
        var armadio = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        armadio.Nome = "armadio"; armadio.Sinonimi = "armadio armadi"; armadio.Descrizione = "Armadi pieni di paramenti tarlati.";
        armadio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.AcquaSanta));
        armadio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.AcquaSanta));
        armadio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));
        var chiaveCripta = new Oggetto { Tipo = TipoOggetto.Chiave, Nome = "chiave della cripta", Genere = Genere.Femminile, Sinonimi = "chiave cripta argento",
                                         Descrizione = "Una piccola chiave d'argento con l'immagine di un corvo." };
        armadio.Contenuto.Add(chiaveCripta);
        sacrestia.Contenuto.Add(armadio);
        sacrestia.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "diario del priore", Sinonimi = "diario priore",
            Descrizione = "Le ultime pagine, scritte con mano tremante: \"...Fratello Malvo è stato cacciato. Studiava i libri proibiti nella cripta. " +
                          "Ha giurato che sarebbe tornato a prendersi la Reliquia per un rito di risveglio. L'acqua santa che conserviamo qui " +
                          "brucia ogni creatura che non dovrebbe camminare.\"" });
        portaSacrestia.Porta = new Porta { Nome = "porta della sacrestia", Genere = Genere.Femminile, Descrizione = "Una porta di quercia rinforzata con il ferro.",
                                           ChiusaAChiave = true, ChiaveId = chiaveSacrestia.Id, CdScasso = 15, CdSfondare = 17 };
        botola.Porta = new Porta { Nome = "botola di ferro", Genere = Genere.Femminile, Descrizione = "Una botola di ferro dietro l'altare, con un corvo in rilievo.",
                                   ChiusaAChiave = true, ChiaveId = chiaveCripta.Id, CdScasso = 18, CdSfondare = 20 };

        // --- Cripta: scheletri dormienti
        foreach (var (nome, sin, pf, descr) in new[] {
            ("scheletro arciere", "scheletro arciere", 13, "Uno scheletro con un arco corto e una spada corta arrugginita."),
            ("scheletro monco", "scheletro monco", 9, "Uno scheletro a cui manca il braccio sinistro. Nel destro stringe una spada corta.") })
        {
            var sch = Catalogo.CreaMostro("skeleton");
            sch.Nome = nome; sch.Sinonimi = sin + " scheletri"; sch.Descrizione = descr; sch.PuntiFerita = pf;
            sch.Comportamento = Comportamento.Dormiente;
            sch.Vulnerabilita = Catalogo.Bit(TipoDanno.Contundente); sch.Immunita = Catalogo.Bit(TipoDanno.Veleno);
            sch.Resti = "è ridotto a un mucchio di ossa e polvere";
            cripta.Contenuto.Add(sch);
        }

        // --- Ossario: trappola sulla via per la sala del Sigillo
        var piastra = Catalogo.CreaTrappola();
        piastra.Nome = "piastra a pressione"; piastra.Genere = Genere.Femminile; piastra.Direzione = Direzione.Nord;
        piastra.CdPercezione = 13; piastra.CdDisinnesco = 13; piastra.CdTiroSalvezza = 13; piastra.TiroSalvezza = Caratteristica.Destrezza;
        piastra.DanniN = 2; piastra.DanniD = 4; piastra.TipoDanno = TipoDanno.Perforante; piastra.CdVeleno = 11;
        piastra.TestoTrovata = "Ti fermi di colpo: una lastra del pavimento è leggermente sollevata, e nei teschi della parete ci sono dei fori sospetti. Una trappola!";
        piastra.TestoScatto = "La lastra si abbassa con un clic: dai fori tra i teschi schizzano dardi avvelenati!";
        ossario.Contenuto.Add(piastra);

        // --- Laboratorio
        laboratorio.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "diario di Malvo", Sinonimi = "diario malvo pergamene",
            Descrizione = "Scrittura fitta e febbrile: \"...Il Sigillo Nero lega i morti alla mia volontà. Quando la Reliquia di San Corvo sarà fusa " +
                          "nel sigillo, un esercito di ossa marcerà su Pietrabianca...\" Ora sai che cosa ti aspetta." });
        laboratorio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.FuocoAlchimista));
        laboratorio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));

        // --- Sala del Sigillo: Fratello Malvo e i suoi zombi
        var malvo = Catalogo.CreaMostro("cultist_fanatic");
        malvo.Nome = "Fratello Malvo"; malvo.NomeProprio = true; malvo.Sinonimi = "malvo fratello necromante monaco prete";
        malvo.Descrizione = "Un ex monaco smunto, con un saio nero e le dita macchiate d'inchiostro e di sangue.";
        malvo.PuntiFerita = 27; malvo.ClasseArmatura = 12; malvo.Distanza = 40; malvo.PercezionePassiva = 11; malvo.GradoSfida = 2;
        malvo.NomeAttacco = "il pugnale"; malvo.BonusAttacco = 4; malvo.DanniN = 1; malvo.DanniD = 4; malvo.BonusDanni = 2; malvo.TipoDanno = TipoDanno.Perforante;
        malvo.NumeroAttacchi = 1;
        malvo.NomeAttaccoDistanza = "un dardo d'ombra"; malvo.BonusDistanza = 5; malvo.DanniDistanzaN = 2; malvo.DanniDistanzaD = 6; malvo.BonusDanniDistanza = 0;
        malvo.TipoDannoDistanza = TipoDanno.Necrotico;
        malvo.TestoMorte = "Fratello Malvo barcolla, guarda incredulo la ferita e crolla sull'altare. \"Il rito... era quasi...\" Le fiamme verdi si spengono una dopo l'altra.";
        malvo.Bottino.Add(Monete(12));
        malvo.Bottino.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));
        malvo.Bottino.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "amuleto di ossidiana", Sinonimi = "amuleto ossidiana",
            Descrizione = "Un amuleto di ossidiana inciso con le stesse rune del Sigillo Nero. Ora è freddo e spento." });
        sala.Contenuto.Add(malvo);
        var z = Catalogo.CreaMostro("zombie");
        z.Nome = "zombi"; z.Sinonimi = "zombi zombie morto cadavere";
        z.Descrizione = "Un cadavere gonfio con il saio dei monaci, che avanza lentamente con le braccia tese.";
        z.Resti = "giace immobile, finalmente in pace";
        sala.Contenuto.Add(z);
        sala.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Scenario, Nome = "Sigillo Nero", NomeProprio = true, Sinonimi = "sigillo nero altare ossidiana",
            Descrizione = "Un cerchio di rune incise nell'ossidiana che pulsa di luce verde, come un cuore malato." });
        sala.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "Reliquia di San Corvo", NomeProprio = true, Genere = Genere.Femminile,
            Sinonimi = "reliquia drappo corvo reliquiario", Descrizione = "Un piccolo reliquiario d'argento a forma di corvo, avvolto in un drappo rosso." });

        a.Vittoria.Tipo = TipoVittoria.SconfiggereMostro;
        a.Vittoria.BersaglioId = malvo.Id;
        return a;
    }

    private static Mostro Goblin(string nome, string sinonimi, string descr, int distanza, bool conArco)
    {
        var g = Catalogo.CreaMostro("goblin_warrior");
        g.Nome = nome; g.Sinonimi = sinonimi; g.Descrizione = descr;
        g.PuntiFerita = 10; g.ClasseArmatura = 15; g.Distanza = distanza;
        g.NomeAttacco = "la scimitarra"; g.BonusAttacco = 4; g.DanniN = 1; g.DanniD = 6; g.BonusDanni = 2; g.TipoDanno = TipoDanno.Tagliente;
        g.NomeAttaccoDistanza = conArco ? "l'arco corto" : "";
        g.BonusDistanza = 4; g.DanniDistanzaN = 1; g.DanniDistanzaD = 6; g.BonusDanniDistanza = 2; g.TipoDannoDistanza = TipoDanno.Perforante;
        g.FugaAgile = true; g.Morale = true;
        return g;
    }

    private static Oggetto Monete(int valore)
    {
        var m = Catalogo.CreaOggetto(TipoOggetto.Monete);
        m.Valore = valore;
        return m;
    }

    private static Stanza Stanza(Avventura a, string nome, double x, double y, string descr, bool sicura = false, bool buia = false)
    {
        var s = new Stanza { Nome = nome, X = x, Y = y, Descrizione = descr, Sicura = sicura, Buia = buia };
        a.Stanze.Add(s);
        return s;
    }

    private static Collegamento Collega(Avventura a, Stanza da, Direzione d, Stanza verso)
    {
        var c = new Collegamento { DaStanzaId = da.Id, AStanzaId = verso.Id, Direzione = d };
        a.Collegamenti.Add(c);
        return c;
    }
}
