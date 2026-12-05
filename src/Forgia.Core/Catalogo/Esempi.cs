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
