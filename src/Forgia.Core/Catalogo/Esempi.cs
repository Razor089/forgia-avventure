using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

/// <summary>Avventure di esempio, utili come punto di partenza e come test.</summary>
public static partial class Esempi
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

        // Un personaggio con cui parlare: il boscaiolo scampato alla cripta
        var tobia = Catalogo.CreaPersonaggio("commoner");
        tobia.Nome = "Tobia"; tobia.NomeProprio = true; tobia.Genere = Genere.Maschile; tobia.Sinonimi = "boscaiolo uomo";
        tobia.Descrizione = "Un boscaiolo robusto, con l'ascia appoggiata al ceppo e una benda insanguinata sul braccio.";
        var pozioneTobia = Catalogo.CreaOggetto(TipoOggetto.Pozione);
        tobia.Bottino.Add(pozioneTobia);
        var t1 = new NodoDialogo { Testo = "Il boscaiolo alza lo sguardo: \"Sei venuto per la cripta? Io ci sono scampato per un pelo.\"" };
        var t2 = new NodoDialogo { Testo = "\"Scheletri, nelle nicchie. Sembrano morti, ma se ti fermi troppo nella sala si alzano. " +
                                            "E nel corridoio guarda dove metti i piedi.\"" };
        var t3 = new NodoDialogo { Testo = "\"Il capo dei banditi? Uno che si vende: con qualche moneta ti lascia passare.\"" };
        var t4 = new NodoDialogo { Testo = "Gli pulisci la ferita e stringi una benda nuova. \"Grazie, amico. Prendi questa: a me serve più a te.\"",
                                   Effetto = EffettoDialogo.DaOggetto, OggettoId = pozioneTobia.Id };
        var t5 = new NodoDialogo { Testo = "\"Ahi! Lascia stare, faccio da solo.\"" };
        var t6 = new NodoDialogo { Testo = "\"Che il Re dei Boschi ti protegga.\"", Effetto = EffettoDialogo.Fine };
        t1.Risposte.Add(new RispostaDialogo { Testo = "Cosa hai visto laggiù?", SuccessoId = t2.Id, UnaVolta = true });
        t1.Risposte.Add(new RispostaDialogo { Testo = "E i banditi all'ingresso?", SuccessoId = t3.Id, UnaVolta = true });
        t1.Risposte.Add(new RispostaDialogo { Testo = "Lascia che ti medichi la ferita.", Prova = Abilita.Medicina, Cd = 10, SuccessoId = t4.Id, FallimentoId = t5.Id, UnaVolta = true });
        t1.Risposte.Add(new RispostaDialogo { Testo = "Devo andare.", SuccessoId = t6.Id });
        foreach (var n in new[] { t1, t2, t3, t4, t5, t6 }) tobia.Dialogo.Add(n);
        radura.Contenuto.Add(tobia);
        radura.Dettagli.Add(new DettaglioScena { Parole = "querce, quercia, alberi", Descrizione = "Querce enormi, con i tronchi coperti di licheni. Su una corteccia qualcuno ha inciso un cervo." });
        camera.Dettagli.Add(new DettaglioScena { Parole = "affreschi, affresco, cacciatori, cervi, cervo", Descrizione = "Cacciatori con archi e lance inseguono un grande cervo bianco. Il cervo ha una corona tra le corna." });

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
        forziere.Distruttibile = true; forziere.CdRompere = 15;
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
    /// «Il Mulino dei Lupi», l'avventura costruita passo per passo nel tutorial del manuale (capitolo 5):
    /// una vedetta con cui trattare, mostri dormienti, un forziere, una porta chiusa a chiave, una trappola,
    /// un lupo, il capitano dei banditi e un prigioniero da liberare con la chiave presa al capitano.
    /// </summary>
    public static Avventura MulinoDeiLupi()
    {
        var a = new Avventura
        {
            Titolo = "Il Mulino dei Lupi",
            Sottotitolo = "Un'avventura per un eroe di 1° livello",
            Autore = "Forgia",
            Introduzione = "Da due giorni nessuno vede il vecchio Berto, il mugnaio di Roccabassa. Il mulino è chiuso, la ruota è ferma " +
                           "e di notte, dal fiume, si sentono ululati.\n\nIl borgomastro ti ha offerto venti monete d'oro per scoprire che fine ha fatto.",
            TestoInizio = "Al tramonto imbocchi la strada sterrata che costeggia il fiume. In lontananza, la sagoma scura del mulino.",
            Epilogo = "Berto si appoggia alla tua spalla e insieme tornate a Roccabassa. Quella sera, per la prima volta da giorni, " +
                      "il forno del villaggio è acceso e il pane è caldo. Il borgomastro conta le venti monete e aggiunge una pagnotta.",
            Avanzamento = Avanzamento.Traguardi,
            Traguardi2 = 2, Traguardi3 = 4, Traguardi4 = 7, Traguardi5 = 10, Traguardi6 = 13,
        };

        // --- Stanze -------------------------------------------------------------------------------
        var strada = Stanza(a, "Strada del mulino", 400, 720,
            "La strada sterrata costeggia il fiume fino al vecchio mulino di Berto. La grande ruota di legno è ferma e dal comignolo non esce fumo. " +
            "A nord, oltre uno steccato divelto, si apre l'aia.", sicura: true);
        strada.TestoPrimoIngresso = "Un ululato lungo e basso arriva dal mulino. Poi, di nuovo, silenzio.";
        strada.Dettagli.Add(new DettaglioScena { Parole = "ruota, pale", Descrizione = "Qualcuno ha infilato un tronco tra le pale: la ruota è stata fermata apposta." });
        strada.Dettagli.Add(new DettaglioScena { Parole = "fiume, acqua, riva", Descrizione = "L'acqua corre veloce e fredda. Sulla riva fangosa ci sono impronte di stivali... e di un grosso lupo." });
        strada.Dettagli.Add(new DettaglioScena { Parole = "steccato", Descrizione = "Le assi sono state abbattute a calci, non da molto: il legno spezzato è ancora chiaro." });
        var borsellino = Catalogo.CreaOggetto(TipoOggetto.Monete);
        borsellino.Nome = "borsellino"; borsellino.Genere = Genere.Maschile; borsellino.Valore = 7;
        borsellino.Descrizione = "Un borsellino di cuoio caduto nel fango, accanto allo steccato. Dentro tintinna qualche moneta.";
        strada.Contenuto.Add(borsellino);

        var aia = Stanza(a, "Aia", 400, 480,
            "Un cortile di terra battuta coperto di farina sparsa e di penne di gallina. A nord si apre la porta della sala della macina; " +
            "accanto al pozzo, una botola di legno scende in cantina. Sul tetto del pollaio c'è qualcuno.");
        aia.Dettagli.Add(new DettaglioScena { Parole = "pozzo", Descrizione = "Un pozzo di pietra con il secchio rovesciato. L'acqua, laggiù, brilla appena." });
        aia.Dettagli.Add(new DettaglioScena { Parole = "pollaio, tetto, penne, galline", Descrizione = "Il pollaio è vuoto. Le penne sparse raccontano dove sono finite le galline: nella pancia di un lupo." });

        var cantina = Stanza(a, "Cantina", 720, 480,
            "Una cantina bassa e umida che puzza di muffa e di carne andata a male. Sacchi di farina marciscono contro le pareti; " +
            "in fondo, due figure stanno immobili nell'ombra, con la testa ciondolante.", buia: true);
        cantina.TestoPrimoIngresso = "Qualcosa scricchiola sotto i tuoi stivali: ossa di gallina.";
        cantina.IndizioTesto = "Le due figure in fondo non respirano. Non si muovono. Ma non sono cadaveri qualsiasi: meglio non restare qui troppo a lungo.";
        cantina.IndizioCd = 12;
        cantina.Traguardi = 2;
        cantina.Dettagli.Add(new DettaglioScena { Parole = "sacchi, farina, muffa", Descrizione = "La farina è verde di muffa. Sotto un sacco spunta un mestolo di legno rosicchiato." });

        var macina = Stanza(a, "Sala della macina", 400, 240,
            "Una sala alta e polverosa dominata dalla grande macina di pietra. Gli ingranaggi di legno sono fermi da giorni. " +
            "Una scala ripida sale verso una botola nel soffitto; a sud torni all'aia.");
        macina.Dettagli.Add(new DettaglioScena { Parole = "macina, pietra, macine", Descrizione = "Due dischi di pietra grandi come carri. Tra le scanalature c'è ancora farina bianca... e un ciuffo di pelo grigio." });
        macina.Dettagli.Add(new DettaglioScena { Parole = "ingranaggi, ingranaggio, ruote", Descrizione = "Ruote dentate di quercia, lucide d'olio. Si muoverebbero, se la ruota esterna girasse." });
        macina.Dettagli.Add(new DettaglioScena { Parole = "scala, gradini", Descrizione = "Una scala di legno stretta e ripida. Alcuni gradini sono più chiari degli altri, come se fossero stati segati." });

        var soffitta = Stanza(a, "Soffitta", 400, 0,
            "Una soffitta stretta, piena di sacchi di grano accatastati. La luce entra a lame tra le assi del tetto. " +
            "In un angolo, incatenato a una trave, c'è il vecchio Berto.");
        soffitta.Dettagli.Add(new DettaglioScena { Parole = "sacchi, grano", Descrizione = "Il grano di tutto l'inverno: i banditi volevano portarselo via." });
        soffitta.Dettagli.Add(new DettaglioScena { Parole = "trave, catene, catena", Descrizione = "Una catena robusta, chiusa da un lucchetto di ferro nuovo." });
        a.StanzaInizialeId = strada.Id;

        // --- Uscite ---------------------------------------------------------------------------------
        Collega(a, strada, Direzione.Nord, aia);
        var botolaCantina = Collega(a, aia, Direzione.Giu, cantina);
        botolaCantina.Porta = new Porta { Nome = "botola", Genere = Genere.Femminile, Descrizione = "Una botola di assi grezze, con un anello di ferro." };
        Collega(a, aia, Direzione.Nord, macina);
        var botolaSoffitta = Collega(a, macina, Direzione.Su, soffitta);

        // --- Aia: Ghita, la vedetta (un personaggio con cui trattare) ---------------------------------
        var ghita = Catalogo.CreaPersonaggio("bandit");
        ghita.Nome = "Ghita"; ghita.NomeProprio = true; ghita.Genere = Genere.Femminile; ghita.Sinonimi = "vedetta bandita donna";
        ghita.Descrizione = "Una ragazza magra con un arco corto e un mantello nero di piume di corvo. Ti tiene sotto tiro dal tetto del pollaio.";
        ghita.Comportamento = Comportamento.Guardingo;
        ghita.Saluto = "Dal tetto del pollaio una ragazza ti punta contro un arco: \"Fermo lì! Un altro passo e sei un puntaspilli.\"";
        ghita.Parla = "\"Ancora tu? Ti ho già detto tutto quello che so.\"";
        ghita.Informazioni = "\"D'accordo, d'accordo. La chiave della soffitta è in cantina, nel forziere. E sulla scala della macina guarda dove metti i piedi.\"";
        ghita.Ira = "\"Hai finito di chiacchierare?\" Ghita scocca la prima freccia.";
        ghita.Fuga = "Ghita salta giù dal pollaio e corre verso il bosco senza voltarsi.";
        ghita.Prezzo = 5;
        var moneteGhita = Catalogo.CreaOggetto(TipoOggetto.Monete); moneteGhita.Nome = "borsellino"; moneteGhita.Valore = 8;
        ghita.Bottino.Add(moneteGhita);
        var g1 = new NodoDialogo { Testo = "La ragazza sul pollaio tende l'arco: \"Alt! Il mulino è dei Corvi della Brughiera, adesso. Gira al largo, se ci tieni alla pelle.\"" };
        var g2 = new NodoDialogo { Testo = "\"Il vecchio? È in soffitta, incatenato. Il capitano dice che ci serve per far girare la macina.\" Ghita sputa per terra, ma non abbassa l'arco." };
        var g3 = new NodoDialogo
        {
            Testo = "Ghita abbassa l'arco. \"Va bene... non ti ho visto. La chiave della soffitta il capitano l'ha nascosta in cantina, nel forziere: " +
                    "laggiù non scende nessuno, per via dei morti. E sulla scala della macina guarda dove metti i piedi.\"",
            Effetto = EffettoDialogo.Pacifica,
        };
        var g4 = new NodoDialogo
        {
            Testo = "\"Va bene! Va bene! La chiave è in cantina, nel forziere!\" Ghita salta giù dal pollaio e corre verso il bosco senza voltarsi.",
            Effetto = EffettoDialogo.Fugge,
        };
        var g5 = new NodoDialogo { Testo = "\"Credi che sia nata ieri?\" Ghita scocca la prima freccia.", Effetto = EffettoDialogo.Attacca };
        var g6 = new NodoDialogo { Testo = "\"Saggia scelta. E non tornare.\"", Effetto = EffettoDialogo.Fine };
        g1.Risposte.Add(new RispostaDialogo { Testo = "Cerco Berto, il mugnaio. Dov'è?", SuccessoId = g2.Id, UnaVolta = true });
        g1.Risposte.Add(new RispostaDialogo { Testo = "Cinque monete d'oro per farmi passare. Che ne dici?", Costo = 5, SuccessoId = g3.Id, UnaVolta = true });
        g1.Risposte.Add(new RispostaDialogo { Testo = "Abbassa l'arco, o te lo spezzo sulla testa.", Prova = Abilita.Intimidire, Cd = 13, SuccessoId = g4.Id, FallimentoId = g5.Id, UnaVolta = true });
        g1.Risposte.Add(new RispostaDialogo { Testo = "Mi manda il capitano. Non ti ha avvisata?", Prova = Abilita.Inganno, Cd = 14, SuccessoId = g3.Id, FallimentoId = g5.Id, UnaVolta = true });
        g1.Risposte.Add(new RispostaDialogo { Testo = "Me ne vado.", SuccessoId = g6.Id });
        foreach (var n in new[] { g1, g2, g3, g4, g5, g6 }) ghita.Dialogo.Add(n);
        aia.Contenuto.Add(ghita);

        // --- Cantina: due zombi dormienti e il forziere con la chiave -----------------------------------
        for (int i = 0; i < 2; i++)
        {
            var z = Catalogo.CreaMostro("zombie");
            z.Comportamento = Comportamento.Dormiente;
            z.Descrizione = "Un contadino morto da settimane, con la pelle grigia e gli occhi bianchi. Indossa ancora il grembiule da fornaio.";
            cantina.Contenuto.Add(z);
        }
        var forziere = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        forziere.Descrizione = "Un forziere di quercia con le cerniere arrugginite, nascosto dietro i sacchi.";
        var chiave = Catalogo.CreaOggetto(TipoOggetto.Chiave);
        chiave.Nome = "chiave della soffitta"; chiave.Genere = Genere.Femminile; chiave.Sinonimi = "chiave soffitta";
        chiave.Descrizione = "Una chiave di ferro lunga un palmo, con un corvo inciso sull'impugnatura.";
        forziere.Contenuto.Add(chiave);
        forziere.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));
        // si può anche sfasciare (prova di Forza, CD 15): il fracasso però sveglia gli zombi, e la pozione può rompersi
        forziere.Distruttibile = true; forziere.CdRompere = 15;
        forziere.TestoDistrutto = "Il coperchio di quercia si spacca con un rumore secco e le cerniere arrugginite saltano via.";
        cantina.Contenuto.Add(forziere);
        botolaSoffitta.Porta = new Porta
        {
            Nome = "botola della soffitta", Genere = Genere.Femminile, Descrizione = "Una botola rinforzata con strisce di ferro e un grosso lucchetto.",
            ChiusaAChiave = true, ChiaveId = chiave.Id,
        };

        // --- Sala della macina: il lupo e la trappola sulla scala ---------------------------------------
        var lupo = Catalogo.CreaMostro("wolf");
        lupo.Descrizione = "Un lupo grigio enorme, con il muso sporco di farina e una cicatrice sull'occhio. Ringhia senza fermarsi.";
        lupo.TestoMorte = "Il lupo guaisce, barcolla e si accascia contro la macina.";
        macina.Contenuto.Add(lupo);
        var trappola = Catalogo.CreaTrappola();
        trappola.Nome = "gradino segato"; trappola.Genere = Genere.Maschile; trappola.Sinonimi = "gradino trappola";
        trappola.Direzione = Direzione.Su;
        trappola.CdPercezione = 13; trappola.CdDisinnesco = 12; trappola.CdTiroSalvezza = 12;
        trappola.TiroSalvezza = Caratteristica.Destrezza;
        trappola.DanniN = 2; trappola.DanniD = 6; trappola.TipoDanno = TipoDanno.Contundente; trappola.CdVeleno = 0;
        trappola.TestoTrovata = "Un gradino della scala è stato segato quasi del tutto: basta appoggiarci il piede per farlo cedere.";
        trappola.TestoScatto = "Il gradino si spezza con uno schiocco e precipiti sulla pietra della macina!";
        macina.Contenuto.Add(trappola);

        // --- Soffitta: il capitano e Berto ------------------------------------------------------------
        var capitano = Catalogo.CreaMostro("bandit_captain");
        capitano.Descrizione = "Un uomo alto con un mantello di piume di corvo e due lame alla cintura. Sorride come chi ha già vinto.";
        capitano.Grido = "\"Chi ha fatto entrare questo topo?\" Il capitano dei Corvi sguaina la scimitarra.";
        capitano.TestoMorte = "Il capitano crolla tra i sacchi di grano, sollevando una nuvola di farina.";
        // Il capitano del manuale (52 PF, due attacchi) è troppo forte per un eroe di 2°-3° livello: lo indeboliamo
        capitano.PuntiFerita = 26; capitano.NumeroAttacchi = 1;
        var chiaveCatene = Catalogo.CreaOggetto(TipoOggetto.Chiave);
        chiaveCatene.Nome = "chiave delle catene"; chiaveCatene.Genere = Genere.Femminile; chiaveCatene.Sinonimi = "chiave catene lucchetto";
        chiaveCatene.Descrizione = "Una chiavetta di ferro nuova, appesa a un laccio di cuoio.";
        capitano.Bottino.Add(chiaveCatene);
        soffitta.Contenuto.Add(capitano);

        var berto = Catalogo.CreaPersonaggio("commoner");
        berto.Nome = "Berto"; berto.NomeProprio = true; berto.Genere = Genere.Maschile; berto.Sinonimi = "mugnaio vecchio prigioniero";
        berto.Descrizione = "Un vecchio con la barba bianca di farina, incatenato a una trave. Ha i polsi segnati dalle catene.";
        var anello = new Oggetto
        {
            Tipo = TipoOggetto.Generico, Nome = "anello di rame", Genere = Genere.Maschile, Sinonimi = "anello rame",
            Descrizione = "Un anello di rame consumato. All'interno è inciso: «Berto e Lina, per sempre».",
        };
        berto.Bottino.Add(anello);
        var b1 = new NodoDialogo { Testo = "Berto alza la testa e ti guarda con gli occhi lucidi: \"Grazie agli dèi! Tirami fuori di qui, ti prego.\"" };
        var b2 = new NodoDialogo { Testo = "\"Si fanno chiamare Corvi della Brughiera. Volevano il mio grano per l'inverno, e il mulino come nascondiglio.\"" };
        var b3 = new NodoDialogo
        {
            Testo = "Il lucchetto scatta e la catena cade a terra. Berto si massaggia i polsi, poi si sfila un anello dal dito: " +
                    "\"Era di mia moglie, Lina. Tienilo tu: porta fortuna, e a me l'hai già portata.\"",
            Effetto = EffettoDialogo.DaOggetto, OggettoId = anello.Id,
        };
        var b4 = new NodoDialogo { Testo = "Tiri con tutte le tue forze, ma la catena non cede. \"La chiave ce l'ha il capitano, appesa alla cintura!\"" };
        var b5 = new NodoDialogo
        {
            Testo = "Punti i piedi e tiri: con uno schianto l'anello di ferro si strappa dalla trave. Berto è libero. Si sfila un anello dal dito: " +
                    "\"Era di mia moglie, Lina. Tienilo tu: porta fortuna, e a me l'hai già portata.\"",
            Effetto = EffettoDialogo.DaOggetto, OggettoId = anello.Id,
        };
        b1.Risposte.Add(new RispostaDialogo { Testo = "Chi sono quei banditi?", SuccessoId = b2.Id, UnaVolta = true });
        b1.Risposte.Add(new RispostaDialogo { Testo = "Apro il lucchetto con la chiave del capitano.", RichiedeId = chiaveCatene.Id, SuccessoId = b3.Id });
        b1.Risposte.Add(new RispostaDialogo { Testo = "Provo a strappare la catena dalla trave.", Prova = Abilita.Atletica, Cd = 18, SuccessoId = b5.Id, FallimentoId = b4.Id, UnaVolta = true });
        foreach (var n in new[] { b1, b2, b3, b4, b5 }) berto.Dialogo.Add(n);
        soffitta.Contenuto.Add(berto);

        // Vittoria: ricevere da Berto l'anello (cioè liberarlo)
        a.Vittoria.Tipo = TipoVittoria.PrendereOggetto;
        a.Vittoria.BersaglioId = anello.Id;
        return a;
    }

    /// <summary>
    /// «Le Segrete di Rocca Corvina», l'avventura da cui è nato Forgia, ricostruita con l'editor:
    /// enigma delle statue, Sigillo Nero, incantesimi di Fratello Malvo, erbe, pozzo e diario compresi.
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
            Epilogo = "Sollevi la Reliquia di San Corvo. Un tepore dolce ti risale lungo le braccia, e per un attimo ti sembra di sentire " +
                      "un battito d'ali sopra la tua testa.\n\nRisali le scale, attraversi la navata silenziosa e il cortile, e scendi lungo il sentiero " +
                      "verso Pietrabianca. All'alba le campane del villaggio suonano a festa: la Reliquia è tornata, e la notte di Fratello Malvo è finita per sempre.",
        };

        // --- Stanze
        var sentiero = Stanza(a, "Sentiero sotto il monastero", 400, 520,
            "Il sentiero di pietra si arrampica tra rovi e ginepri fino alle mura del monastero di Rocca Corvina, abbandonato da trent'anni. " +
            "Un portale ad arco, senza più battenti, si apre a nord sul cortile. A sud, la valle e il villaggio di Pietrabianca, dove ti aspettano " +
            "notizie della Reliquia rubata.", sicura: true);
        sentiero.UsciteBloccate = "sud: Non puoi tornare a Pietrabianca senza la Reliquia di San Corvo.";
        var cortile = Stanza(a, "Cortile in rovina", 400, 360,
            "Erbacce crescono tra le lastre sconnesse del cortile. A nord si erge la facciata della chiesa, con il rosone in frantumi. " +
            "A est una porta conduce al refettorio, da cui provengono voci rauche; a ovest un arco basso porta al giardino delle erbe. " +
            "A sud, il portale verso il sentiero.");
        cortile.TestoSuperata = "Il cortile è libero.";
        var refettorio = Stanza(a, "Refettorio", 640, 360,
            "Un lungo tavolo di quercia, sfregiato da coltellate, occupa la sala. Ossa di pollo e boccali rovesciati ingombrano il pavimento. " +
            "Il camino è freddo. Una porta a nord conduce al dormitorio dei monaci; a ovest torni al cortile.");
        var dormitorio = Stanza(a, "Dormitorio dei monaci", 760, 200,
            "File di brande sfondate, coperte ammuffite e un forte odore di goblin. In fondo, il letto del priore è stato trasformato " +
            "in un trono di pellicce. Una rastrelliera è appesa alla parete: guardaci, potrebbe esserci qualcosa di utile. L'unica uscita è a sud.");
        var giardino = Stanza(a, "Giardino delle erbe", 160, 360,
            "Le aiuole che un tempo i monaci curavano con amore sono diventate una giungla di salvia, ruta e malva selvatica. " +
            "Al centro c'è un vecchio pozzo di pietra. L'arco a est riporta al cortile.");
        var navata = Stanza(a, "Navata della chiesa", 400, 200,
            "La luce filtra dal rosone spezzato e disegna macchie colorate sul pavimento. In fondo alla navata c'è l'altare di pietra, " +
            "con un'iscrizione incisa sul fronte. Lungo l'abside si ergono tre statue: un santo che regge una lanterna, una santa con un libro " +
            "aperto e un monaco con il dito sulle labbra.");
        var sacrestia = Stanza(a, "Sacrestia", 560, 60,
            "Una stanzetta silenziosa, protetta da una porta robusta. Armadi di legno scuro, un inginocchiatoio e un'aria di quiete " +
            "che i goblin non sono riusciti a guastare. È un buon posto per un RIPOSO LUNGO.", sicura: true);
        var cripta = Stanza(a, "Cripta superiore", 300, 40,
            "Una volta a botte, bassa e soffocante. Lungo le pareti si aprono decine di nicchie colme di ossa; in due nicchie più grandi " +
            "giacciono due scheletri quasi intatti, con armi arrugginite tra le mani. Una scala sale alla navata; a nord, uno stretto corridoio " +
            "prosegue tra le ossa.");
        var ossario = Stanza(a, "Corridoio dell'ossario", 300, -120,
            "Un corridoio stretto, con le pareti fatte di teschi e femori incastrati nella calce. Il pavimento è lastricato di pietre quadrate. " +
            "A nord il corridoio prosegue verso una luce verdastra; a est una porta socchiusa; a sud torni alla cripta.");
        var laboratorio = Stanza(a, "Laboratorio del necromante", 540, -120,
            "Candele nere illuminano un tavolo ingombro di alambicchi, ossa etichettate e pergamene. Su un leggio c'è un diario rilegato " +
            "in pelle scura. L'uscita è a ovest.");
        var sala = Stanza(a, "Sala del Sigillo", 300, -280,
            "Una sala circolare illuminata da fiamme verdi che ardono senza consumare nulla. Al centro, su un altare d'ossidiana, " +
            "è inciso il Sigillo Nero. L'unica uscita è a sud.");
        a.StanzaInizialeId = sentiero.Id;
        a.Avanzamento = Avanzamento.Traguardi;   // cortile, refettorio, dormitorio, enigma, cripta, trappola: Malvo si affronta al 3° livello

        Collega(a, sentiero, Direzione.Nord, cortile);
        Collega(a, cortile, Direzione.Est, refettorio);
        Collega(a, refettorio, Direzione.Nord, dormitorio);
        Collega(a, cortile, Direzione.Ovest, giardino);
        Collega(a, cortile, Direzione.Nord, navata);
        var portaSacrestia = Collega(a, navata, Direzione.Est, sacrestia);
        var scala = Collega(a, navata, Direzione.Giu, cripta);
        Collega(a, cripta, Direzione.Nord, ossario);
        Collega(a, ossario, Direzione.Est, laboratorio);
        Collega(a, ossario, Direzione.Nord, sala);

        // --- Cortile: la sentinella
        var sentinella = Goblin("goblin di sentinella", "goblin sentinella", "Una creaturina verdastra dalle orecchie a punta, con un arco corto e una scimitarra arrugginita.", 30, conArco: true);
        sentinella.Grido = "Il goblin di sentinella ti vede e balza in piedi: \"Intruso! INTRUSO!\"";
        sentinella.Bottino.Add(Monete(3));
        cortile.Contenuto.Add(sentinella);

        // --- Refettorio: due goblin con cui trattare
        var grasso = Goblin("goblin grasso", "goblin grasso", "Un goblin panciuto con un coltellaccio da cucina e una cotta di cuoio troppo stretta.", 20, conArco: false);
        grasso.NomeAttacco = "il coltellaccio";
        grasso.Comportamento = Comportamento.Guardingo;
        grasso.Saluto = "I due goblin balzano in piedi rovesciando i dadi. Quello grasso brandisce un coltellaccio: \"Ehi! Chi sei? Grisk non ha detto niente di visite!\"";
        grasso.Ira = "\"Basta chiacchiere!\" ringhia il goblin grasso. I due si lanciano su di te!";
        grasso.Fuga = "I goblin si guardano, impallidiscono, e se la danno a gambe dalla finestra.";
        grasso.Informazioni = "\"Va bene, va bene\" borbotta il goblin grasso. \"Noi siamo pagati per stare qui, mica per morire. Il capo, Grisk, " +
                              "dorme di là, nel dormitorio: ha lui la chiave della sacrestia. Il prete pazzo, Malvo, sta giù nella cripta con i suoi " +
                              "morti che camminano. Sotto l'altare della chiesa c'è un passaggio, ma si apre solo con il trucco delle statue: " +
                              "prima la luce, dice lui, sempre prima la luce...\" I due tornano ai loro dadi, ignorandoti.";
        grasso.Parla = "\"Te l'abbiamo già detto: Grisk di là, Malvo giù nella cripta. E prima la luce. Ora lasciaci giocare.\"";
        grasso.CdIntimidire = 13; grasso.CdPersuadere = 15; grasso.CdIngannare = 13; grasso.Prezzo = 10;
        grasso.TestoMorte = "Il goblin grasso stramazza sul tavolo, rovesciando l'ultimo boccale.";
        grasso.Bottino.Add(Monete(4));
        var smilzo = Goblin("goblin smilzo", "goblin smilzo magro", "Un goblin ossuto e nervoso, con un arco corto a tracolla.", 25, conArco: true);
        smilzo.Comportamento = Comportamento.Guardingo;
        smilzo.Bottino.Add(Monete(2));
        refettorio.Contenuto.Add(grasso);
        refettorio.Contenuto.Add(smilzo);
        refettorio.Contenuto.Add(Scena("dadi d'osso", "dadi dado osso", "Tre dadi d'osso, truccati. Tipico.", plurale: true));

        // --- Dormitorio: Grisk
        var grisk = Catalogo.CreaMostro("goblin_boss");
        grisk.Nome = "Grisk"; grisk.NomeProprio = true; grisk.Sinonimi = "grisk capo goblin";
        grisk.Descrizione = "Un goblin muscoloso, con un elmo cornuto e due scimitarre alla cintola. Porta una chiave al collo.";
        Statistiche(grisk, pf: 21, ca: 17, distanza: 20, pp: 9, iniziativa: 2, gs: 1, 0, 2, 0, 0, -1, 0);
        grisk.NomeAttacco = "la scimitarra"; grisk.BonusAttacco = 4; grisk.DanniN = 1; grisk.DanniD = 6; grisk.BonusDanni = 2;
        grisk.TipoDanno = TipoDanno.Tagliente; grisk.NumeroAttacchi = 2;
        grisk.NomeAttaccoDistanza = "un giavellotto"; grisk.BonusDistanza = 4; grisk.DanniDistanzaN = 1; grisk.DanniDistanzaD = 6; grisk.BonusDanniDistanza = 2;
        grisk.TipoDannoDistanza = TipoDanno.Perforante;
        grisk.Grido = "Un goblin più grosso degli altri, con un elmo cornuto, si alza dal trono di pellicce: \"Io sono GRISK! E tu sei MORTO!\"";
        grisk.Sfida = "batte le scimitarre una contro l'altra e ruggisce una sfida, gonfiando il petto. (Perde il turno a pavoneggiarsi!)";
        grisk.TestoMorte = "Grisk crolla con un ultimo ringhio. Al collo porta ancora una grossa chiave di ferro.";
        var chiaveSacrestia = new Oggetto { Tipo = TipoOggetto.Chiave, Nome = "chiave di ferro", Genere = Genere.Femminile, Sinonimi = "chiave ferro",
                                            Descrizione = "Una grossa chiave di ferro con un corvo inciso sull'impugnatura." };
        grisk.Bottino.Add(chiaveSacrestia);
        var borsa = Monete(25); borsa.Nome = "borsa di monete"; borsa.Genere = Genere.Femminile; borsa.Plurale = false; borsa.Sinonimi = "borsa cuoio";
        borsa.Descrizione = "Una borsa di cuoio piena di monete: 25 mo.";
        grisk.Bottino.Add(borsa);
        dormitorio.Contenuto.Add(grisk);
        dormitorio.Contenuto.Add(Scena("rastrelliera", "rastrelliera", "Una rastrelliera di legno su cui era appeso un martello da guerra.", femminile: true));
        var martello = Catalogo.CreaArma("martello");
        martello.Descrizione = "Un martello da guerra, pesante e ben bilanciato.";
        dormitorio.Contenuto.Add(martello);

        // --- Giardino: erbe e pozzo (prove di abilità)
        var erbe = Scena("erbe medicinali", "erbe erba salvia ruta malva aiuole aiuola",
            "Tra le erbacce riconosci piante medicinali... o almeno ti sembra. (Prova a RACCOGLIERE le erbe.)", femminile: true, plurale: true);
        erbe.ProvaAzione = AzioneProva.Raccogliere; erbe.ProvaAbilita = Abilita.Natura; erbe.ProvaAbilita2 = Abilita.Medicina; erbe.ProvaCd = 12;
        erbe.ProvaSuccesso = "Ti chini tra le aiuole e raccogli malva e achillea, che pesti in un impiastro curativo (USA IMPIASTRO per curarti di 2d4+2 PF).";
        erbe.ProvaFallimento = "Le piante si somigliano tutte: non ti fidi a usarle.";
        var impiastro = Catalogo.CreaOggetto(TipoOggetto.Pozione);
        impiastro.Nome = "impiastro di erbe"; impiastro.Genere = Genere.Maschile; impiastro.Sinonimi = "impiastro erbe";
        impiastro.Descrizione = "Un impasto verde e profumato, avvolto in una foglia. Cura 2d4+2 PF (USA IMPIASTRO).";
        erbe.Contenuto.Add(impiastro); erbe.ProvaPremioId = impiastro.Id;
        giardino.Contenuto.Add(erbe);
        var pozzo = Scena("pozzo", "pozzo fondo corda",
            "Un pozzo profondo una decina di metri, con una vecchia corda marcita. Sul fondo, tra il fango, qualcosa luccica: una fiala d'argento? " +
            "(Puoi SCENDERE NEL POZZO, o recuperarla con la magia.)");
        pozzo.ProvaAzione = AzioneProva.Calarsi; pozzo.ProvaAbilita = Abilita.Atletica; pozzo.ProvaCd = 12;
        pozzo.ProvaSuccesso = "Ti cali lungo le pareti viscide del pozzo, raggiungi il fondo, afferri la fiala d'argento e risali con fatica. Fatto!";
        pozzo.ProvaFallimento = "Ti cali lungo le pareti viscide, ma la pietra è troppo scivolosa: cadi sul fondo fangoso!";
        pozzo.ProvaDanniN = 1; pozzo.ProvaDanniD = 6; pozzo.ProvaPremioSempre = true; pozzo.ProvaManoMagica = true;
        var fiala = Catalogo.CreaOggetto(TipoOggetto.Pozione);
        fiala.Nome = "fiala d'argento"; fiala.Genere = Genere.Femminile; fiala.Superiore = true; fiala.Sinonimi = "fiala argento pozione superiore";
        fiala.Descrizione = "Una fiala d'argento sigillata con la cera: una pozione di guarigione superiore (4d4+4 PF).";
        pozzo.Contenuto.Add(fiala); pozzo.ProvaPremioId = fiala.Id;
        giardino.Contenuto.Add(pozzo);

        // --- Navata: l'enigma delle statue apre la scala sotto l'altare
        navata.EnigmaUscitaId = scala.Id;
        navata.EnigmaChiusa = "L'altare blocca ogni passaggio verso il basso.";
        navata.EnigmaDopo = "L'altare è scivolato di lato, rivelando una scala che scende nel buio.";
        navata.EnigmaRisolto = "Un rombo profondo scuote la chiesa! L'altare scivola di lato con un gemito di pietra, rivelando una scala che scende nell'oscurità della cripta.";
        navata.EnigmaErrore = "Un clangore di catene: tutte le statue tornano nella posizione originale.";
        navata.Contenuto.Add(Scena("altare", "altare pietra", "Un blocco di pietra grigia. Sul fronte è incisa un'iscrizione (LEGGI ISCRIZIONE). Pesa tonnellate: non si muove di un millimetro."));
        var iscrizione = Scena("iscrizione", "iscrizione scritta incisione",
            "Le lettere, consumate, recitano: \"Prima viene la luce che scaccia la notte, poi la parola che la memoria custodisce, infine il silenzio che veglia sui morti.\"",
            femminile: true);
        iscrizione.ProvaAzione = AzioneProva.Esaminare; iscrizione.ProvaAbilita = Abilita.Religione; iscrizione.ProvaAbilita2 = Abilita.Storia; iscrizione.ProvaCd = 12;
        iscrizione.ProvaSuccesso = "Ti soffermi sul significato. È una preghiera dei monaci di San Corvo, e i monasteri di questa regione nascondevano le cripte " +
                                   "dietro meccanismi legati alle statue: luce, parola e silenzio sono le tre statue dell'abside. Forse vanno premute in quell'ordine.";
        iscrizione.ProvaFallimento = "Ti soffermi sul significato, ma ti sfugge.";
        navata.Contenuto.Add(iscrizione);
        navata.Contenuto.Add(Scena("statue", "statue tre santi abside",
            "Tre statue di pietra lungo l'abside: la statua del santo con la lanterna (San Lucerio), la statua della santa con il libro (Santa Memoria) " +
            "e la statua del monaco con il dito sulle labbra. Alla base di ognuna la pietra è consumata, come se in passato fossero state spinte molte volte.",
            femminile: true, plurale: true));
        foreach (var (nome, sin, descr, ordine) in new[] {
            ("statua del santo con la lanterna", "statua santo san lucerio lanterna luce", "San Lucerio solleva una lanterna di pietra verso il cielo.", 1),
            ("statua della santa con il libro", "statua santa memoria libro parola", "Santa Memoria tiene aperto un libro di pietra su cui è incisa la parola VERBUM.", 2),
            ("statua del monaco con il dito sulle labbra", "statua monaco fra dito labbra silenzio", "Un monaco incappucciato si porta un dito alle labbra, invitando al silenzio.", 3) })
        {
            var st = new Oggetto { Tipo = TipoOggetto.Meccanismo, Nome = nome, Genere = Genere.Femminile, Sinonimi = sin, Descrizione = descr, Ordine = ordine,
                                   TestoAttivazione = $"Premi la {nome}: con uno scatto la statua ruota leggermente e resta inclinata." };
            navata.Contenuto.Add(st);
        }
        portaSacrestia.Porta = new Porta { Nome = "porta della sacrestia", Genere = Genere.Femminile, Descrizione = "Una porta di quercia rinforzata con il ferro.",
                                           ChiusaAChiave = true, ChiaveId = chiaveSacrestia.Id, CdScasso = 15, CdSfondare = 17 };

        // --- Sacrestia
        var armadio = Catalogo.CreaOggetto(TipoOggetto.Forziere);
        armadio.Nome = "armadio"; armadio.Sinonimi = "armadio armadi"; armadio.Descrizione = "Armadi pieni di paramenti tarlati.";
        armadio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.AcquaSanta));
        armadio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.AcquaSanta));
        armadio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));
        armadio.Distruttibile = true; armadio.CdRompere = 10;
        armadio.TestoDistrutto = "Le ante tarlate cedono con uno schianto e l'armadio crolla in un mucchio di assi e paramenti.";
        sacrestia.Contenuto.Add(armadio);
        sacrestia.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "diario del priore", Sinonimi = "diario priore",
            Descrizione = "Le ultime pagine, scritte con mano tremante: \"...Fratello Malvo è stato cacciato. Studiava i libri proibiti nella cripta. " +
                          "Ha giurato che sarebbe tornato a prendersi la Reliquia per usarla in un rito di risveglio. Che San Corvo ci protegga. " +
                          "Il passaggio della cripta si apre come insegna la preghiera: luce, parola, silenzio. L'acqua santa che conserviamo qui " +
                          "brucia ogni creatura che non dovrebbe camminare.\"" });

        // --- Cripta: due scheletri dormienti che sorvegliano il corridoio
        cripta.IndizioCd = 12;
        cripta.IndizioTesto = "Nelle orbite dei due scheletri brilla una debolissima luce verde. Non sono semplici ossa...";
        cripta.UscitaSorvegliata = Direzione.Nord; cripta.CdSorvegliata = 12;
        var arciere = Catalogo.CreaMostro("skeleton");
        arciere.Nome = "scheletro arciere"; arciere.Sinonimi = "scheletro arciere scheletri";
        arciere.Descrizione = "Uno scheletro con un arco corto e una spada corta arrugginita.";
        Statistiche(arciere, pf: 13, ca: 14, distanza: 20, pp: 9, iniziativa: 2, gs: 0, 0, 2, 2, -4, -1, -3);
        arciere.NomeAttacco = "la spada corta"; arciere.BonusAttacco = 5; arciere.DanniN = 1; arciere.DanniD = 6; arciere.BonusDanni = 3; arciere.TipoDanno = TipoDanno.Perforante;
        arciere.NumeroAttacchi = 1;
        arciere.NomeAttaccoDistanza = "l'arco corto"; arciere.BonusDistanza = 5; arciere.DanniDistanzaN = 1; arciere.DanniDistanzaD = 6; arciere.BonusDanniDistanza = 3;
        arciere.TipoDannoDistanza = TipoDanno.Perforante;
        arciere.TestoMorte = "Lo scheletro si sfascia in un mucchio di ossa e polvere.";
        arciere.Resti = "è ridotto a un mucchio di ossa e polvere";
        var monco = Catalogo.CreaMostro("skeleton");
        monco.Nome = "scheletro monco"; monco.Sinonimi = "scheletro monco scheletri";
        monco.Descrizione = "Uno scheletro a cui manca il braccio sinistro. Nel destro stringe una spada corta.";
        Statistiche(monco, pf: 9, ca: 14, distanza: 15, pp: 9, iniziativa: 2, gs: 0, 0, 2, 2, -4, -1, -3);
        monco.NomeAttacco = "la spada corta"; monco.BonusAttacco = 5; monco.DanniN = 1; monco.DanniD = 6; monco.BonusDanni = 3; monco.TipoDanno = TipoDanno.Perforante;
        monco.NumeroAttacchi = 1; monco.NomeAttaccoDistanza = "";
        monco.TestoMorte = "Lo scheletro monco crolla, e il suo teschio rotola ai tuoi piedi.";
        monco.Resti = "è ridotto a un mucchio di ossa";
        foreach (var sch in new[] { arciere, monco })
        {
            sch.Comportamento = Comportamento.Dormiente; sch.NonMorto = true;
            sch.Resistenze = 0; sch.Vulnerabilita = Catalogo.Bit(TipoDanno.Contundente); sch.Immunita = Catalogo.Bit(TipoDanno.Veleno);
            cripta.Contenuto.Add(sch);
        }

        // --- Ossario: piastra a pressione
        var piastra = Catalogo.CreaTrappola();
        piastra.Nome = "piastra a pressione"; piastra.Genere = Genere.Femminile; piastra.Sinonimi = "piastra fori pietre"; piastra.Direzione = Direzione.Nord;
        piastra.CdPercezione = 13; piastra.CdDisinnesco = 13; piastra.CdTiroSalvezza = 13; piastra.TiroSalvezza = Caratteristica.Destrezza;
        piastra.DanniN = 2; piastra.DanniD = 4; piastra.TipoDanno = TipoDanno.Perforante; piastra.CdVeleno = 11;
        piastra.TestoTrovata = "Ti fermi di colpo: una lastra del pavimento è leggermente sollevata, e nei teschi della parete ci sono dei fori sospetti. Una trappola!";
        piastra.TestoScatto = "La lastra si abbassa con un clic: dai fori tra i teschi schizzano dardi avvelenati!";
        ossario.Contenuto.Add(piastra);

        // --- Laboratorio: il diario che rivela il punto debole del rito
        laboratorio.Contenuto.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "diario di Malvo", Sinonimi = "diario malvo leggio pergamene",
            Descrizione = "Scrittura fitta e febbrile: \"...Il Sigillo Nero sull'altare lega i morti alla mia volontà. Finché resta intatto, i miei servitori " +
                          "si rialzeranno e il mio dardo d'ombra colpirà con tutta la forza della notte. Quando la Reliquia di San Corvo sarà fusa nel sigillo, " +
                          "il rito sarà compiuto e un esercito di ossa marcerà su Pietrabianca...\"",
            DaIspirazione = true, TestoIspirazione = "Ora sai che distruggere il Sigillo Nero lo indebolirebbe!" });
        laboratorio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.FuocoAlchimista));
        laboratorio.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));

        // --- Sala del Sigillo: Fratello Malvo, il Sigillo Nero e i suoi zombi
        var malvo = Catalogo.CreaMostro("cultist_fanatic");
        malvo.Nome = "Fratello Malvo"; malvo.NomeProprio = true; malvo.Sinonimi = "malvo fratello necromante monaco prete";
        malvo.Descrizione = "Un ex monaco smunto, con un saio nero e le dita macchiate d'inchiostro e di sangue.";
        Statistiche(malvo, pf: 27, ca: 12, distanza: 40, pp: 11, iniziativa: 2, gs: 2, -1, 2, 1, 4, 2, 0);
        malvo.NomeAttacco = "il pugnale"; malvo.BonusAttacco = 4; malvo.DanniN = 1; malvo.DanniD = 4; malvo.BonusDanni = 2; malvo.TipoDanno = TipoDanno.Perforante;
        malvo.NumeroAttacchi = 1;
        malvo.NomeAttaccoDistanza = "un dardo d'ombra"; malvo.BonusDistanza = 5; malvo.DanniDistanzaN = 2; malvo.DanniDistanzaD = 6; malvo.BonusDanniDistanza = 0;
        malvo.TipoDannoDistanza = TipoDanno.Necrotico;
        malvo.IncantesimoUsi = 1; malvo.IncantesimoTs = Caratteristica.Costituzione; malvo.IncantesimoCd = 12;
        malvo.IncantesimoDanniN = 2; malvo.IncantesimoDanniD = 6; malvo.IncantesimoTipo = TipoDanno.Veleno; malvo.IncantesimoAvvelena = true;
        malvo.IncantesimoTesto = "punta l'indice verso di te: un raggio verde e nauseabondo (Raggio di infermità)!";
        malvo.RitirataUsi = 2;
        malvo.RitirataTesto = "arretra sibilando una formula (Passo nebbioso) e riappare dall'altra parte della sala.";
        malvo.TestoMorte = "Fratello Malvo barcolla, guarda incredulo la ferita e crolla sull'altare. \"Il rito... era quasi...\" Le fiamme verdi si spengono una dopo l'altra.";
        malvo.CodiceAggiuntivo = "testo_sconfitta \"Mentre giaci inerme, Fratello Malvo si china su di te con un sorriso. Il tuo corpo diventerà il primo servitore del suo nuovo esercito...\"";
        malvo.Bottino.Add(Monete(12));
        malvo.Bottino.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));
        malvo.Bottino.Add(new Oggetto { Tipo = TipoOggetto.Generico, Nome = "amuleto di ossidiana", Sinonimi = "amuleto ossidiana",
            Descrizione = "Un amuleto di ossidiana inciso con le stesse rune del Sigillo Nero. Ora è freddo e spento: senza Malvo non è che un ninnolo inquietante." });
        sala.Contenuto.Add(malvo);
        Mostro Zombi(string nome, string sin, string descr)
        {
            var z = Catalogo.CreaMostro("zombie");
            z.Nome = nome; z.Sinonimi = sin; z.Descrizione = descr;
            Statistiche(z, pf: 15, ca: 8, distanza: 20, pp: 8, iniziativa: -2, gs: 0, 1, -2, 3, -4, 0, -3);
            z.Velocita = 20; z.NomeAttacco = "un pugno marcio"; z.BonusAttacco = 3; z.DanniN = 1; z.DanniD = 8; z.BonusDanni = 1; z.TipoDanno = TipoDanno.Contundente;
            z.NumeroAttacchi = 1; z.NomeAttaccoDistanza = ""; z.NonMorto = true; z.TempraNonMorta = true;
            z.Immunita = Catalogo.Bit(TipoDanno.Veleno); z.Resti = "giace immobile, finalmente in pace";
            return z;
        }
        sala.Contenuto.Add(Zombi("zombi", "zombi zombie morto cadavere", "Un cadavere gonfio con il saio dei monaci, che avanza lentamente con le braccia tese."));
        var zombi2 = Zombi("secondo zombi", "zombi zombie secondo morto cadavere", "Un altro cadavere rianimato, ancora coperto di polvere d'ossa.");
        zombi2.InRiserva = true;
        sala.Contenuto.Add(zombi2);
        var sigillo = new Oggetto { Tipo = TipoOggetto.Fulcro, Nome = "Sigillo Nero", Sinonimi = "sigillo nero altare ossidiana rune",
            Descrizione = "Un cerchio di rune incise nell'ossidiana che pulsa di luce verde, come un cuore malato. (Puoi ATTACCARE il sigillo, oppure " +
                          "SPEZZARE IL SIGILLO con la forza o con la conoscenza arcana.)",
            FulcroCa = 12, FulcroPf = 10, FulcroCd = 14, FulcroNonMorti = true, FulcroLegatoId = malvo.Id,
            FulcroTesto = "Con un urlo di vetro che si spezza, il Sigillo Nero si spacca in due! Le fiamme verdi tremano.",
            FulcroTestoLegato = "\"NO! Che cosa hai fatto?!\" grida Malvo. Il suo potere vacilla visibilmente." };
        sala.Contenuto.Add(sigillo);
        malvo.EvocaId = zombi2.Id; malvo.EvocaFulcroId = sigillo.Id;
        malvo.EvocaTesto = "solleva le braccia e salmodia: dal mucchio di ossa nell'angolo si rialza un secondo zombi!";
        sala.TestoPrimoIngresso = "Un uomo magro, avvolto in un saio nero sbrindellato, si volta verso di te. Ha gli occhi cerchiati e un sorriso storto. " +
                                  "\"Un eroe! Che tempismo. Mi serviva proprio un ultimo corpo per il rito.\" Alza una mano scheletrica e dal buio avanza " +
                                  "barcollando uno zombi. Sull'altare, il Sigillo Nero pulsa di luce verde a ogni passo del morto.";
        sala.TestoSuperata = "La sala è silenziosa. Sull'altare, la Reliquia di San Corvo aspetta solo di essere presa.";
        var reliquia = new Oggetto { Tipo = TipoOggetto.Generico, Nome = "Reliquia di San Corvo", Genere = Genere.Femminile,
            Sinonimi = "reliquia drappo corvo reliquiario",
            Descrizione = "Un piccolo reliquiario d'argento a forma di corvo, avvolto in un drappo rosso. Emana un tepore rassicurante.",
            CustoditoDaId = malvo.Id, TestoCustodito = "Malvo ti si para davanti: prima devi sconfiggerlo!" };
        sala.Contenuto.Add(reliquia);

        a.Vittoria.Tipo = TipoVittoria.PrendereOggetto;
        a.Vittoria.BersaglioId = reliquia.Id;
        return a;
    }

    private static Oggetto Scena(string nome, string sinonimi, string descr, bool femminile = false, bool plurale = false) =>
        new() { Tipo = TipoOggetto.Scenario, Nome = nome, Sinonimi = sinonimi, Descrizione = descr,
                Genere = femminile ? Genere.Femminile : Genere.Maschile, Plurale = plurale };

    private static void Statistiche(Mostro m, int pf, int ca, int distanza, int pp, int iniziativa, int gs, int tsFor, int tsDes, int tsCos, int tsInt, int tsSag, int tsCar)
    {
        m.PuntiFerita = pf; m.ClasseArmatura = ca; m.Distanza = distanza; m.PercezionePassiva = pp; m.Iniziativa = iniziativa; m.GradoSfida = gs;
        m.TsForza = tsFor; m.TsDestrezza = tsDes; m.TsCostituzione = tsCos; m.TsIntelligenza = tsInt; m.TsSaggezza = tsSag; m.TsCarisma = tsCar;
        m.Resistenze = 0; m.Vulnerabilita = 0; m.Immunita = 0;
    }

    private static Mostro Goblin(string nome, string sinonimi, string descr, int distanza, bool conArco)
    {
        var g = Catalogo.CreaMostro("goblin_warrior");
        g.Nome = nome; g.Sinonimi = sinonimi; g.Descrizione = descr;
        Statistiche(g, pf: 10, ca: 15, distanza: distanza, pp: 9, iniziativa: 2, gs: 0, -1, 2, 0, 0, -1, -1);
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
