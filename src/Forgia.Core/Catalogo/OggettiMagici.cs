using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

/// <summary>Una voce del catalogo degli oggetti magici.</summary>
public sealed record ModelloMagico(string Chiave, string Gruppo, Func<Oggetto> Crea)
{
    private Oggetto? _esempio;
    /// <summary>Un esemplare da mostrare (carta, elenco): per l'avventura se ne crea sempre uno nuovo.</summary>
    public Oggetto Esempio => _esempio ??= Crea();
    public string Nome => Esempio.Nome;
}

/// <summary>
/// Oggetti magici dell'SRD 5.2.1 (CC-BY 4.0): le regole sono quelle del 2024, le descrizioni sono nostre.
/// Dove il gioco semplifica una regola, il testo della scheda dice quello che succede davvero.
/// </summary>
public static class OggettiMagici
{
    public static readonly IReadOnlyList<string> Gruppi = new[] { "Armi magiche", "Armature e scudi", "Anelli e amuleti", "Indumenti", "Bacchette e bastoni", "Meraviglie", "Pozioni e pergamene" };

    public static IReadOnlyList<ModelloMagico> Tutti { get; } = Elenco().ToList();

    public static ModelloMagico? Trova(string chiave) => Tutti.FirstOrDefault(m => m.Chiave == chiave);

    /// <summary>Un oggetto vuoto da personalizzare.</summary>
    public static Oggetto NuovoPersonalizzato() => new()
    {
        Tipo = TipoOggetto.Meraviglioso, Nome = "oggetto personalizzato", Genere = Genere.Maschile, Descrizione = "Descrivi qui il tuo oggetto.",
        Scheda = new SchedaMagica { Rarita = Rarita.Speciale },
    };

    /// <summary>La scheda di partenza quando si rende magica un'arma, un'armatura o uno scudo: +1.</summary>
    public static SchedaMagica SchedaDiPartenza(TipoOggetto t) => t switch
    {
        TipoOggetto.Arma => new() { BonusArma = 1 },
        TipoOggetto.Armatura => new() { Rarita = Rarita.Raro, BonusCa = 1 },
        TipoOggetto.Scudo => new() { BonusCa = 1 },
        _ => new() { Rarita = Rarita.Speciale },
    };

    private static Oggetto Rifinisci(Oggetto o, string nome, string descrizione, SchedaMagica s, string sinonimi, bool femminile, bool plurale = false)
    {
        o.Nome = nome; o.Descrizione = descrizione; o.Scheda = s; o.Sinonimi = (o.Sinonimi + " " + sinonimi).Trim();
        o.Genere = femminile ? Genere.Femminile : Genere.Maschile; o.Plurale = plurale;
        return o;
    }

    private static IEnumerable<ModelloMagico> Elenco()
    {
        var bonus = new[] { ("+1", Rarita.NonComune), ("+2", Rarita.Raro), ("+3", Rarita.MoltoRaro) };
        ModelloMagico Arma(string chiave, string baseArma, string nome, bool f, string testo, Func<SchedaMagica> s, string sinonimi = "", Action<Oggetto>? altro = null) =>
            new(chiave, Gruppi[0], () => { var o = Rifinisci(Catalogo.CreaArma(baseArma), nome, testo, s(), sinonimi, f); altro?.Invoke(o); return o; });
        ModelloMagico Armatura(string chiave, string baseArm, string nome, bool f, string testo, Func<SchedaMagica> s, string sinonimi = "") =>
            new(chiave, Gruppi[1], () => Rifinisci(Catalogo.CreaArmatura(baseArm), nome, testo, s(), sinonimi, f));
        ModelloMagico Cosa(int gruppo, string chiave, string nome, bool f, string testo, Func<SchedaMagica> s, string sinonimi = "", bool plurale = false) =>
            new(chiave, Gruppi[gruppo], () => Rifinisci(new Oggetto { Tipo = TipoOggetto.Meraviglioso }, nome, testo, s(), sinonimi, f, plurale));

        // ---- Armi ----
        foreach (var (k, b, n, f, d) in new[]
                 {
                     ("spada_lunga", "spada_lunga", "spada lunga", true, "Una lama ben bilanciata, con una runa incisa vicino all'elsa. Taglia più di quanto dovrebbe."),
                     ("pugnale", "pugnale", "pugnale", false, "Un pugnale sottile che non perde mai il filo e sembra trovare da solo la via tra le costole."),
                     ("mazza", "mazza", "mazza", true, "La testa di ferro è coperta di simboli sacri; nella mano è più leggera di quanto sembri."),
                     ("arco_lungo", "arco_lungo", "arco lungo", false, "Un arco di tasso scuro. Tendendo la corda si sente un sussurro, e la freccia parte dritta."),
                 })
            for (int i = 0; i < 3; i++)
            {
                var (piu, r) = bonus[i]; int v = i + 1;
                yield return Arma($"{k}_{v}", b, $"{n} {piu}", f, d, () => new() { Rarita = r, BonusArma = v }, "arma magica");
            }
        yield return Arma("lingua_di_fiamme", "spada_lunga", "lingua di fiamme", true, "Una spada con venature rosse nell'acciaio. A un tuo cenno la lama si accende, e il fuoco non ti scotta.",
            () => new() { Rarita = Rarita.Raro, Sintonia = true, DannoExtraN = 2, DannoExtraTipo = TipoDanno.Fuoco, FaLuce = true }, "spada lama fuoco");
        yield return Arma("spadone_del_gelo", "spadone", "spadone del gelo", false, "La brina ne copre la lama anche d'estate. Chi lo impugna non teme più le fiamme.",
            () => new() { Rarita = Rarita.MoltoRaro, Sintonia = true, DannoExtraN = 1, DannoExtraTipo = TipoDanno.Freddo, Resistenze = 1 << (int)TipoDanno.Fuoco }, "spada lama ghiaccio");
        yield return Arma("lama_del_sole", "spada_lunga", "lama del sole", true, "Sembra solo un'elsa, finché non l'afferri: allora ne esce una lama di luce pura.",
            () => new() { Rarita = Rarita.Raro, Sintonia = true, BonusArma = 2, DannoExtraN = 1, DannoExtraD = 8, DannoExtraTipo = TipoDanno.Radiante, SoloNonMorti = true, FaLuce = true },
            "spada elsa luce", o => { o.TipoDanno = TipoDanno.Radiante; o.Proprieta |= Wp.Accurata; });
        yield return Arma("mazza_della_distruzione", "mazza", "mazza della distruzione", true, "Splende di una luce calda. I non morti la riconoscono, e arretrano.",
            () => new() { Rarita = Rarita.Raro, Sintonia = true, DannoExtraN = 2, DannoExtraTipo = TipoDanno.Radiante, SoloNonMorti = true, FaLuce = true }, "arma luce");
        yield return Arma("sacro_vendicatore", "spada_lunga", "sacro vendicatore", false, "La spada di un paladino caduto secoli fa. Aspetta ancora qualcuno che mantenga il suo giuramento.",
            () => new() { Rarita = Rarita.Leggendario, Sintonia = true, Classi = 1 << 6, BonusArma = 3, DannoExtraN = 2, DannoExtraD = 10, DannoExtraTipo = TipoDanno.Radiante, SoloNonMorti = true, BonusTiriSalvezza = 2 }, "spada lama");
        yield return Arma("giavellotto_del_fulmine", "giavellotti", "giavellotto del fulmine", false, "Una saetta incisa corre lungo l'asta. Se la scagli gridando il suo nome, il metallo diventa fulmine.",
            () => new() { Rarita = Rarita.NonComune, Effetto = EffettoMagico.DannoATutti, Dadi = 4, Facce = 6, TipoDanno = TipoDanno.Fulmine, TiroSalvezza = Caratteristica.Destrezza, CdEffetto = 13, Cariche = 1,
                Frase = "Scagli il giavellotto: a mezz'aria diventa una saetta che attraversa tutto, poi ti riappare in mano." }, "saetta", o => { o.Plurale = false; o.Quantita = 0; });

        // ---- Armature e scudi ----
        foreach (var (k, b, n, f, d) in new[]
                 {
                     ("cuoio", "cuoio", "armatura di cuoio", true, "Cuoio scuro e morbido, cucito con filo d'argento: i colpi ci scivolano sopra."),
                     ("cotta", "cotta", "cotta di maglia", true, "Ogni anello porta un segno minuscolo. Insieme formano una preghiera di protezione."),
                 })
            for (int i = 0; i < 3; i++)
            {
                int v = i + 1; var r = (Rarita)((int)Rarita.Raro + i);
                yield return Armatura($"{k}_{v}", b, $"{n} +{v}", f, d, () => new() { Rarita = r, BonusCa = v }, "armatura magica");
            }
        yield return Armatura("adamantio", "cotta", "cotta di adamantio", true, "Il metallo più duro che si conosca, nero e opaco. Nessuna lama ha mai trovato il punto debole.",
            () => new() { Rarita = Rarita.NonComune, NienteCritici = true }, "armatura maglia");
        yield return Armatura("giaco_elfico", "giaco", "giaco di maglia elfico", false, "Maglie sottili come seta: si porta sotto la camicia e non fa rumore.",
            () => new() { Rarita = Rarita.Raro, BonusCa = 1 }, "armatura");
        yield return Armatura("corazza_nanica", "completa", "armatura completa nanica", true, "Forgiata in una montagna che non ha più nome. Le piastre combaciano senza una fessura.",
            () => new() { Rarita = Rarita.MoltoRaro, BonusCa = 2 }, "corazza piastre");
        foreach (var (t, n) in new[] { (TipoDanno.Fuoco, "al fuoco"), (TipoDanno.Freddo, "al freddo"), (TipoDanno.Necrotico, "alla morte") })
            yield return Armatura("resistenza_" + t.ToString().ToLowerInvariant(), "scaglie", $"corazza della resistenza {n}", true, "Le scaglie cambiano colore quando il pericolo per cui sono nate si avvicina.",
                () => new() { Rarita = Rarita.Raro, Sintonia = true, Resistenze = 1 << (int)t }, "armatura scaglie");
        for (int i = 0; i < 3; i++)
        {
            var (piu, r) = bonus[i]; int v = i + 1;
            yield return new($"scudo_{v}", Gruppi[1], () => Rifinisci(Catalogo.CreaOggetto(TipoOggetto.Scudo), $"scudo {piu}",
                "Uno scudo leggero che sembra spostarsi da solo verso il colpo.", new() { Rarita = r, BonusCa = v }, "magico", false));
        }

        // ---- Anelli e amuleti ----
        SchedaMagica Anello(Rarita r) => new() { Rarita = r, Tipo = "Anello", Emblema = Emblema.Anello, SiIndossa = true, Sintonia = true };
        SchedaMagica Indossato(Rarita r, Emblema e, bool sintonia = true) => new() { Rarita = r, Emblema = e, SiIndossa = true, Sintonia = sintonia };
        static SchedaMagica Con(SchedaMagica s, Action<SchedaMagica> f) { f(s); return s; }

        yield return Cosa(2, "anello_protezione", "anello della protezione", false, "Un cerchio d'argento con uno scudo inciso all'interno, consumato da chi l'ha portato prima.",
            () => Con(Anello(Rarita.Raro), s => { s.BonusCa = 1; s.BonusTiriSalvezza = 1; }));
        foreach (var (t, n, gemma) in new[] { (TipoDanno.Fuoco, "al fuoco", "un granato"), (TipoDanno.Freddo, "al freddo", "una tormalina"), (TipoDanno.Veleno, "al veleno", "un'ametista") })
            yield return Cosa(2, "anello_resistenza_" + t.ToString().ToLowerInvariant(), $"anello della resistenza {n}", false, $"Un anello di bronzo con {gemma} che si scalda quando sei in pericolo.",
                () => Con(Anello(Rarita.Raro), s => s.Resistenze = 1 << (int)t));
        yield return Cosa(2, "anello_saltare", "anello del saltare", false, "Leggerissimo. Appena lo infili ti viene voglia di fare le scale a tre a tre.",
            () => Con(Anello(Rarita.NonComune), s => { s.Effetto = EffettoMagico.Incantesimo; s.Incantesimo = "sp_saltare"; s.AzioneBonus = true; s.CdEffetto = 0; }));
        yield return Cosa(2, "anello_invisibilita", "anello dell'invisibilità", false, "Un cerchietto d'oro senza alcun segno. A volte ti sembra di averlo perso, e invece è ancora al dito.",
            () => Con(Anello(Rarita.Leggendario), s => { s.Effetto = EffettoMagico.Incantesimo; s.Incantesimo = "sp_invisibile"; s.CdEffetto = 0; }));
        yield return Cosa(2, "amuleto_salute", "amuleto della salute", false, "Un cuore di corallo appeso a una catenella. Se lo tieni sul petto, batte insieme al tuo.",
            () => Con(Indossato(Rarita.Raro, Emblema.Amuleto), s => { s.Caratteristica = Caratteristica.Costituzione; s.Punteggio = 19; }), "ciondolo collana");
        yield return Cosa(2, "talismano_salute", "talismano della salute", false, "Una pietra verde levigata dal tocco di generazioni di guaritori.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Amuleto), s => { s.Effetto = EffettoMagico.Cura; s.Dadi = 2; s.Facce = 4; s.Piu = 2; s.Cariche = 1; }), "ciondolo pietra");
        yield return Cosa(2, "fermaglio_scudo", "fermaglio dello scudo", false, "Una spilla d'argento a forma di scudo, con un graffio profondo proprio nel mezzo.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Amuleto), s => s.Resistenze = 1 << (int)TipoDanno.Forza), "spilla");

        // ---- Indumenti ----
        yield return Cosa(3, "mantello_protezione", "mantello della protezione", false, "Lana grigia, pesante. Le lame ci restano impigliate un attimo di troppo.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Mantello), s => { s.BonusCa = 1; s.BonusTiriSalvezza = 1; }), "cappa");
        yield return Cosa(3, "mantello_elfico", "mantello elfico", false, "Non riesci a dire di che colore sia: è sempre quello di ciò che hai alle spalle.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Mantello), s => s.VantaggioAbilita = 1 << (int)Abilita.Furtivita), "cappa");
        yield return Cosa(3, "stivali_elfici", "stivali elfici", false, "Stivali morbidi, senza cuciture. Le foglie secche, sotto, non fanno rumore.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Stivali, false), s => s.VantaggioAbilita = 1 << (int)Abilita.Furtivita), "scarpe", true);
        yield return Cosa(3, "stivali_inverno", "stivali dell'inverno", false, "Foderati di pelliccia bianca. Dentro, i piedi restano sempre tiepidi.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Stivali), s => s.Resistenze = 1 << (int)TipoDanno.Freddo), "scarpe pelliccia", true);
        yield return Cosa(3, "stivali_velocita", "stivali della velocità", false, "Batti i tacchi due volte e il mondo rallenta.",
            () => Con(Indossato(Rarita.Raro, Emblema.Stivali), s => { s.BonusVelocita = 30; }), "scarpe", true);
        yield return Cosa(3, "stivali_levitazione", "stivali della levitazione", false, "Le suole sono come nuove: chi li portava non toccava quasi mai terra.",
            () => Con(Indossato(Rarita.Raro, Emblema.Stivali), s => { s.Effetto = EffettoMagico.Incantesimo; s.Incantesimo = "sp_levitazione"; s.CdEffetto = 0; }), "scarpe", true);
        yield return Cosa(3, "guanti_ogre", "guanti del potere ogre", false, "Cuoio spesso e borchie arrugginite. Una stretta di mano può diventare un incidente.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Guanti), s => { s.Caratteristica = Caratteristica.Forza; s.Punteggio = 19; }), "guanto", true);
        yield return Cosa(3, "fascia_intelletto", "fascia dell'intelletto", true, "Una fascia di seta blu con un piccolo zaffiro. I pensieri si mettono in fila da soli.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Corona), s => { s.Caratteristica = Caratteristica.Intelligenza; s.Punteggio = 19; }), "zaffiro");
        yield return Cosa(3, "bracciali_difesa", "bracciali della difesa", false, "Due bracciali d'acciaio lucido. L'aria intorno a te diventa più densa.",
            () => Con(Indossato(Rarita.Raro, Emblema.Guanti), s => { s.BonusCa = 2; s.SoloSenzaArmatura = true; }), "bracciale", true);
        foreach (var (k, n, p, r) in new[] { ("colline", "delle colline", 21, Rarita.Raro), ("gelo", "del gelo", 23, Rarita.MoltoRaro), ("fuoco", "del fuoco", 25, Rarita.MoltoRaro), ("nuvole", "delle nuvole", 27, Rarita.Leggendario), ("tempeste", "delle tempeste", 29, Rarita.Leggendario) })
            yield return Cosa(3, "cintura_" + k, $"cintura della forza dei giganti {n}", true, "Una cinta larga una spanna, fatta per un fianco molto più grande del tuo. Eppure si stringe da sola.",
                () => Con(Indossato(r, Emblema.Cintura), s => { s.Caratteristica = Caratteristica.Forza; s.Punteggio = p; }), "cinta gigante");
        yield return Cosa(3, "cappello_camuffamento", "cappello del camuffamento", false, "Un cappello qualunque: anzi, ogni volta che lo guardi è un cappello diverso.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Cappello), s => { s.Effetto = EffettoMagico.Incantesimo; s.Incantesimo = "sp_camuffare"; s.CdEffetto = 0; }));
        yield return Cosa(3, "diadema_incandescente", "diadema incandescente", false, "Un cerchietto di rame ancora caldo, come appena uscito dalla fucina.",
            () => Con(Indossato(Rarita.NonComune, Emblema.Corona, false), s => { s.Effetto = EffettoMagico.Incantesimo; s.Incantesimo = "sp_raggiorov"; s.CdEffetto = 0; s.Cariche = 1; }), "corona");

        // ---- Bacchette e bastoni ----
        SchedaMagica Bacchetta(Rarita r, string sp, int cd, int cariche, bool sintonia) => new()
        {
            Rarita = r, Tipo = "Bacchetta", Emblema = Emblema.Bacchetta, Sintonia = sintonia, Classi = sintonia ? SchedaMagica.Incantatori : 0,
            Effetto = EffettoMagico.Incantesimo, Incantesimo = sp, CdEffetto = cd, Cariche = cariche, Ricarica = RicaricaMagica.AlcuneConRiposoLungo,
        };
        for (int i = 0; i < 3; i++)
        {
            var (piu, r) = bonus[i]; int v = i + 1;
            yield return Cosa(4, $"bacchetta_guerra_{v}", $"bacchetta del mago da guerra {piu}", true, "Legno di quercia bruciato in punta, con una tacca per ogni battaglia vinta.",
                () => new() { Rarita = r, Tipo = "Bacchetta", Emblema = Emblema.Bacchetta, Sintonia = true, Classi = SchedaMagica.Incantatori, BonusIncantesimi = v });
        }
        yield return Cosa(4, "bacchetta_dardi", "bacchetta dei dardi incantati", true, "Sottile e diritta. La punta manda scintille quando la punti contro qualcuno.",
            () => Bacchetta(Rarita.NonComune, "sp_dardoinc", 0, 7, false));
        yield return Cosa(4, "bacchetta_ragnatela", "bacchetta della ragnatela", true, "Sempre un po' appiccicosa, per quanto la si pulisca.",
            () => Bacchetta(Rarita.NonComune, "sp_ragnatela", 13, 7, true));
        yield return Cosa(4, "bacchetta_individuazione", "bacchetta dell'individuazione del magico", true, "Vibra piano, come un gatto, quando la magia è vicina.",
            () => Con(Bacchetta(Rarita.NonComune, "sp_individuazione", 0, 3, false), s => { }));
        yield return Cosa(4, "bacchetta_fuoco", "bacchetta delle palle di fuoco", true, "Ossidiana nera, calda al tatto. Meglio non usarla in una stanza piccola.",
            () => Bacchetta(Rarita.Raro, "sp_palla", 15, 7, true));
        yield return Cosa(4, "bacchetta_fulmini", "bacchetta dei fulmini", true, "Vetro soffiato con un filo di rame dentro. I capelli si rizzano a chi le sta vicino.",
            () => Bacchetta(Rarita.Raro, "sp_fulmine", 15, 7, true));
        yield return Cosa(4, "bastone_fuoco", "bastone del fuoco", false, "Un bastone rosso scuro che fuma appena. La neve si scioglie dove lo appoggi.",
            () => new() { Rarita = Rarita.MoltoRaro, Tipo = "Bastone", Emblema = Emblema.Asta, Sintonia = true, Classi = SchedaMagica.Incantatori, Resistenze = 1 << (int)TipoDanno.Fuoco,
                Effetto = EffettoMagico.Incantesimo, Incantesimo = "sp_palla", CdEffetto = 0, Cariche = 3, Ricarica = RicaricaMagica.AlcuneConRiposoLungo });
        yield return Cosa(4, "bastone_guarigione", "bastone della guarigione", false, "Legno chiaro, con una foglia verde che spunta sempre dallo stesso nodo.",
            () => new() { Rarita = Rarita.Raro, Tipo = "Bastone", Emblema = Emblema.Asta, Sintonia = true, Classi = 1 << 2,
                Effetto = EffettoMagico.Incantesimo, Incantesimo = "sp_curaferite", CdEffetto = 0, Cariche = 10, Ricarica = RicaricaMagica.AlcuneConRiposoLungo });

        // ---- Meraviglie ----
        yield return Cosa(5, "pietra_fortuna", "pietra della buona fortuna", true, "Un ciottolo d'agata, liscio. Lanciandolo in aria, cade sempre dalla parte che speravi.",
            () => new() { Rarita = Rarita.NonComune, Emblema = Emblema.Gemma, Sintonia = true, BonusProve = 1, BonusTiriSalvezza = 1 }, "agata portafortuna");
        yield return Cosa(5, "collana_fuoco", "collana delle palle di fuoco", true, "Sei perle rosse su un filo d'oro. Ognuna, staccata e lanciata, è un incendio.",
            () => new() { Rarita = Rarita.Raro, Emblema = Emblema.Amuleto, SiIndossa = true, Effetto = EffettoMagico.Incantesimo, Incantesimo = "sp_palla", CdEffetto = 15, Cariche = 6, Ricarica = RicaricaMagica.Mai,
                Frase = "Stacchi una perla e la lanci." }, "perle");
        yield return Cosa(5, "corno_distruzione", "corno della distruzione", false, "Un corno ricurvo incrinato in più punti. Chi lo suona sente i vetri tremare per tutta la contrada.",
            () => new() { Rarita = Rarita.Raro, Emblema = Emblema.Corno, Effetto = EffettoMagico.DannoATutti, Dadi = 5, Facce = 8, TipoDanno = TipoDanno.Tuono, TiroSalvezza = Caratteristica.Costituzione, CdEffetto = 15,
                Cariche = 1, Frase = "Soffi nel corno: un muro di suono travolge tutto." });

        // ---- Pozioni e pergamene ----
        SchedaMagica Pozione(Rarita r, bool azioneBonus = true) => new() { Rarita = r, Tipo = "Pozione", Emblema = Emblema.Pozione, SiConsuma = true, AzioneBonus = azioneBonus, CdEffetto = 0 };
        foreach (var (k, n, d, p, r) in new[] { ("eccellente", "eccellente", 8, 8, Rarita.Raro), ("suprema", "suprema", 10, 20, Rarita.MoltoRaro) })
            yield return Cosa(6, "guarigione_" + k, $"pozione di guarigione {n}", true, "Il liquido rosso gira da solo nella fiala, e luccica.",
                () => Con(Pozione(r), s => { s.Effetto = EffettoMagico.Cura; s.Dadi = d; s.Facce = 4; s.Piu = p; }), "fiala rossa");
        foreach (var (k, n, p, r) in new[] { ("colline", "delle colline", 21, Rarita.NonComune), ("gelo", "del gelo", 23, Rarita.Raro), ("fuoco", "del fuoco", 25, Rarita.Raro), ("nuvole", "delle nuvole", 27, Rarita.MoltoRaro), ("tempeste", "delle tempeste", 29, Rarita.Leggendario) })
            yield return Cosa(6, "forza_" + k, $"pozione della forza dei giganti {n}", true, "Nel liquido trasparente galleggia un'unghia, grande come una moneta.",
                () => Con(Pozione(r), s => { s.Effetto = EffettoMagico.FinoAlRiposo; s.Caratteristica = Caratteristica.Forza; s.Punteggio = p; s.Frase = "I muscoli ti si gonfiano sotto la pelle."; }), "fiala gigante");
        foreach (var (t, n) in new[] { (TipoDanno.Fuoco, "al fuoco"), (TipoDanno.Freddo, "al freddo"), (TipoDanno.Veleno, "al veleno") })
            yield return Cosa(6, "pozione_resistenza_" + t.ToString().ToLowerInvariant(), $"pozione di resistenza {n}", true, "Sa di metallo. Per un attimo la pelle formicola, poi ti senti protetto.",
                () => Con(Pozione(Rarita.NonComune), s => { s.Effetto = EffettoMagico.FinoAlRiposo; s.Resistenze = 1 << (int)t; }), "fiala");
        yield return Cosa(6, "pozione_invisibilita", "pozione di invisibilità", true, "La fiala sembra vuota, ma a scuoterla si sente il liquido.",
            () => Con(Pozione(Rarita.Raro), s => { s.Effetto = EffettoMagico.Incantesimo; s.Incantesimo = "sp_invisibile"; }), "fiala");
        foreach (var (k, sp, n, r, cd, d) in new[]
                 {
                     ("dardo", "sp_dardoinc", "del dardo incantato", Rarita.Comune, 0, "Tre frecce d'inchiostro viola corrono lungo il margine."),
                     ("cura", "sp_curaferite", "della cura ferite", Rarita.Comune, 0, "Una preghiera breve, scritta con mano ferma."),
                     ("raggio", "sp_raggiorov", "del raggio rovente", Rarita.NonComune, 0, "La pergamena è bruciacchiata agli angoli."),
                     ("palla", "sp_palla", "della palla di fuoco", Rarita.NonComune, 15, "Le lettere brillano come braci. Conviene leggerla in fretta."),
                     ("fulmine", "sp_fulmine", "del fulmine", Rarita.NonComune, 15, "L'inchiostro scoppietta e pizzica le dita."),
                 })
            yield return Cosa(6, "pergamena_" + k, $"pergamena {n}", true, d,
                () => new() { Rarita = r, Tipo = "Pergamena", Emblema = Emblema.Pergamena, SiConsuma = true, Effetto = EffettoMagico.Incantesimo, Incantesimo = sp, CdEffetto = cd }, "rotolo magica");
    }
}

/// <summary>Gli oggetti inventati dall'utente, disponibili in tutte le avventure (file oggetti.json, come il bestiario personale).</summary>
public sealed class OggettiPersonali
{
    private static readonly System.Text.Json.JsonSerializerOptions Opzioni = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
    };

    public List<Oggetto> Oggetti { get; private set; } = new();
    public string Percorso { get; }
    public OggettiPersonali(string percorso) => Percorso = percorso;

    public static OggettiPersonali Carica(string percorso)
    {
        var p = new OggettiPersonali(percorso);
        try
        {
            if (File.Exists(percorso)) p.Oggetti = System.Text.Json.JsonSerializer.Deserialize<List<Oggetto>>(File.ReadAllText(percorso), Opzioni) ?? new();
        }
        catch { /* file rovinato: si riparte da un elenco vuoto */ }
        return p;
    }

    public void Salva()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Percorso)!);
        File.WriteAllText(Percorso, System.Text.Json.JsonSerializer.Serialize(Oggetti, Opzioni));
    }

    /// <summary>Un'avventura fittizia con gli oggetti in una stanza, per modificarli con il pannello Proprietà dell'editor.</summary>
    public Avventura ComeAvventura()
    {
        var a = new Avventura { Titolo = "I miei oggetti" };
        var s = new Stanza { Nome = "I miei oggetti" };
        foreach (var o in Oggetti) s.Contenuto.Add(o);
        a.Stanze.Add(s);
        a.StanzaInizialeId = s.Id;
        return a;
    }

    public void SalvaDa(Avventura a)
    {
        Oggetti = a.Stanze.SelectMany(s => s.Contenuto).OfType<Oggetto>().ToList();
        Salva();
    }

    /// <summary>Copia indipendente (identificatori nuovi), senza i legami con l'avventura da cui viene.</summary>
    public static Oggetto Copia(Oggetto o)
    {
        var c = (Oggetto)System.Text.Json.JsonSerializer.Deserialize<Entita>(System.Text.Json.JsonSerializer.Serialize<Entita>(o, Opzioni), Opzioni)!;
        c.Contenuto.Clear();
        c.Id = NuovoId.Genera("en");
        c.MappaX = c.MappaY = null;
        c.ChiaveId = c.CustoditoDaId = c.ProvaPremioId = c.FulcroLegatoId = null;
        return c;
    }
}
