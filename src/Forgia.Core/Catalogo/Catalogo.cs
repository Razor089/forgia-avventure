using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

/// <summary>Costanti del motore (dnd_items.h).</summary>
public static class Wp
{
    public const int Accurata = 1, Leggera = 2, Pesante = 4, DueMani = 8, Versatile = 16, Lancio = 32, Distanza = 64, Guerra = 128;
}

public static class Padronanze
{
    public const int Nessuna = 0, Doppio = 1, Striscio = 2, Graffio = 3, Lentezza = 4, Prosciugamento = 5, Rovesciamento = 6, Spinta = 7, Vessazione = 8;
    public static readonly string[] Nomi = { "Nessuna", "Doppio fendente", "Colpo di striscio", "Graffio", "Lentezza", "Prosciugamento", "Rovesciamento", "Spinta", "Vessazione" };
}

public sealed record ModelloArma(string Chiave, string Nome, Genere Genere, bool Plurale, int N, int D, TipoDanno Tipo,
    int Proprieta, int Padronanza, int VersatileD = 0, int Quantita = 0, string Sinonimi = "");

public sealed record ModelloArmatura(string Chiave, string Nome, Genere Genere, int CaBase, int DesMax, int Tipo, string Sinonimi = "armatura");

public sealed record ModelloMostro(string Chiave, string Nome, Genere Genere, string GradoSfidaTesto, Action<Mostro> Applica);

/// <summary>Armi, armature e mostri pronti all'uso (statistiche dal SRD 5.2.1, regole 2024).</summary>
public static class Catalogo
{
    public static readonly IReadOnlyList<ModelloArma> Armi = new[]
    {
        new ModelloArma("pugnale", "pugnale", Genere.Maschile, false, 1, 4, TipoDanno.Perforante, Wp.Accurata | Wp.Leggera | Wp.Lancio, Padronanze.Graffio, Quantita: 1),
        new ModelloArma("spada_corta", "spada corta", Genere.Femminile, false, 1, 6, TipoDanno.Perforante, Wp.Accurata | Wp.Leggera | Wp.Guerra, Padronanze.Vessazione),
        new ModelloArma("spada_lunga", "spada lunga", Genere.Femminile, false, 1, 8, TipoDanno.Tagliente, Wp.Versatile | Wp.Guerra, Padronanze.Prosciugamento, 10),
        new ModelloArma("spadone", "spadone", Genere.Maschile, false, 2, 6, TipoDanno.Tagliente, Wp.Pesante | Wp.DueMani | Wp.Guerra, Padronanze.Striscio, Sinonimi: "spada"),
        new ModelloArma("scimitarra", "scimitarra", Genere.Femminile, false, 1, 6, TipoDanno.Tagliente, Wp.Accurata | Wp.Leggera | Wp.Guerra, Padronanze.Graffio),
        new ModelloArma("stocco", "stocco", Genere.Maschile, false, 1, 8, TipoDanno.Perforante, Wp.Accurata | Wp.Guerra, Padronanze.Vessazione, Sinonimi: "spada"),
        new ModelloArma("ascia", "ascia", Genere.Femminile, false, 1, 6, TipoDanno.Tagliente, Wp.Leggera | Wp.Lancio, Padronanze.Vessazione, Quantita: 1, Sinonimi: "accetta"),
        new ModelloArma("ascia_bipenne", "ascia bipenne", Genere.Femminile, false, 1, 12, TipoDanno.Tagliente, Wp.Pesante | Wp.DueMani | Wp.Guerra, Padronanze.Doppio),
        new ModelloArma("martello", "martello da guerra", Genere.Maschile, false, 1, 8, TipoDanno.Contundente, Wp.Versatile | Wp.Guerra, Padronanze.Spinta, 10),
        new ModelloArma("mazza", "mazza", Genere.Femminile, false, 1, 6, TipoDanno.Contundente, 0, Padronanze.Prosciugamento),
        new ModelloArma("bastone", "bastone ferrato", Genere.Maschile, false, 1, 6, TipoDanno.Contundente, Wp.Versatile, Padronanze.Rovesciamento, 8),
        new ModelloArma("lancia", "lancia", Genere.Femminile, false, 1, 6, TipoDanno.Perforante, Wp.Versatile | Wp.Lancio, Padronanze.Prosciugamento, 8, 1),
        new ModelloArma("arco_corto", "arco corto", Genere.Maschile, false, 1, 6, TipoDanno.Perforante, Wp.Distanza | Wp.DueMani, Padronanze.Vessazione),
        new ModelloArma("arco_lungo", "arco lungo", Genere.Maschile, false, 1, 8, TipoDanno.Perforante, Wp.Distanza | Wp.DueMani | Wp.Pesante | Wp.Guerra, Padronanze.Lentezza),
        new ModelloArma("balestra", "balestra leggera", Genere.Femminile, false, 1, 8, TipoDanno.Perforante, Wp.Distanza | Wp.DueMani, Padronanze.Lentezza),
        new ModelloArma("giavellotti", "giavellotti", Genere.Maschile, true, 1, 6, TipoDanno.Perforante, Wp.Lancio, Padronanze.Lentezza, Quantita: 3, Sinonimi: "giavellotto"),
    };

    public static readonly IReadOnlyList<ModelloArmatura> Armature = new[]
    {
        new ModelloArmatura("cuoio", "armatura di cuoio", Genere.Femminile, 11, -1, 1),
        new ModelloArmatura("cuoio_borchiato", "armatura di cuoio borchiato", Genere.Femminile, 12, -1, 1),
        new ModelloArmatura("giaco", "giaco di maglia", Genere.Maschile, 13, 2, 2, "armatura maglia"),
        new ModelloArmatura("scaglie", "corazza di scaglie", Genere.Femminile, 14, 2, 2, "armatura"),
        new ModelloArmatura("mezza_armatura", "mezza armatura", Genere.Femminile, 15, 2, 2),
        new ModelloArmatura("cotta", "cotta di maglia", Genere.Femminile, 16, 0, 3, "armatura maglia"),
        new ModelloArmatura("strisce", "armatura a strisce", Genere.Femminile, 17, 0, 3),
        new ModelloArmatura("completa", "armatura completa", Genere.Femminile, 18, 0, 3, "armatura piastre"),
    };

    public static readonly IReadOnlyList<ModelloMostro> Mostri = new[]
    {
        M("goblin", "goblin", Genere.Maschile, "1/4", m =>
        {
            Base(m, pf: 10, ca: 15, vel: 30, pp: 9, ini: 2, ts: (-1, 2, 0, 0, -1, -1));
            Mischia(m, "la scimitarra", 4, 1, 6, 2, TipoDanno.Tagliente);
            Distanza(m, "l'arco corto", 4, 1, 6, 2, TipoDanno.Perforante);
            m.Umanoide = true; m.FugaAgile = true; m.Morale = true;
            m.Descrizione = "Un goblin magro e nervoso, con una scimitarra sbeccata e un arco corto a tracolla.";
        }),
        M("capo_goblin", "capo dei goblin", Genere.Maschile, "1", m =>
        {
            Base(m, pf: 21, ca: 17, vel: 30, pp: 9, ini: 2, ts: (0, 2, 0, 0, -1, 0), gs: 1);
            Mischia(m, "la scimitarra", 4, 1, 6, 2, TipoDanno.Tagliente); m.NumeroAttacchi = 2;
            Distanza(m, "un giavellotto", 4, 1, 6, 2, TipoDanno.Perforante);
            m.Umanoide = true; m.FugaAgile = true;
            m.Descrizione = "Un goblin muscoloso, con un elmo cornuto e due scimitarre alla cintola.";
        }),
        M("coboldo", "coboldo", Genere.Maschile, "1/8", m =>
        {
            Base(m, pf: 7, ca: 14, vel: 30, pp: 8, ini: 2, ts: (-2, 2, -1, -1, -2, -1));
            Mischia(m, "il pugnale", 4, 1, 4, 2, TipoDanno.Perforante);
            m.Umanoide = true; m.Morale = true;
            m.Descrizione = "Un piccolo umanoide squamoso dal muso di cane, che ti fissa con occhietti cattivi.";
        }),
        M("bandito", "bandito", Genere.Maschile, "1/8", m =>
        {
            Base(m, pf: 11, ca: 12, vel: 30, pp: 10, ini: 1, ts: (0, 1, 1, 0, 0, 0));
            Mischia(m, "la scimitarra", 3, 1, 6, 1, TipoDanno.Tagliente);
            Distanza(m, "la balestra", 3, 1, 8, 1, TipoDanno.Perforante);
            m.Umanoide = true; m.Morale = true;
            m.Descrizione = "Un tagliagole dalla barba incolta, con una scimitarra e una balestra leggera.";
        }),
        M("cultista", "cultista", Genere.Maschile, "1/8", m =>
        {
            Base(m, pf: 9, ca: 12, vel: 30, pp: 10, ini: 1, ts: (0, 1, 0, 0, 2, 0));
            Mischia(m, "il falcetto rituale", 3, 1, 4, 1, TipoDanno.Tagliente);
            m.Umanoide = true;
            m.Descrizione = "Una figura incappucciata in una tonaca scura, con un falcetto ricurvo in mano.";
        }),
        M("guardia", "guardia", Genere.Femminile, "1/8", m =>
        {
            Base(m, pf: 11, ca: 16, vel: 30, pp: 12, ini: 1, ts: (1, 1, 1, 0, 0, 0));
            Mischia(m, "la lancia", 3, 1, 6, 1, TipoDanno.Perforante);
            Distanza(m, "la lancia scagliata", 3, 1, 6, 1, TipoDanno.Perforante);
            m.Umanoide = true;
            m.Descrizione = "Una guardia in cotta di maglia, con scudo e lancia.";
        }),
        M("popolano", "popolano", Genere.Maschile, "0", m =>
        {
            Base(m, pf: 4, ca: 10, vel: 30, pp: 10, ini: 0, ts: (0, 0, 0, 0, 0, 0));
            Mischia(m, "il bastone", 2, 1, 4, 0, TipoDanno.Contundente);
            m.Umanoide = true; m.Comportamento = Comportamento.Pacifico;
            m.Descrizione = "Un contadino dall'aria stanca, con le mani callose.";
            m.Parla = "\"Che gli dei ti proteggano, viandante.\"";
        }),
        M("scheletro", "scheletro", Genere.Maschile, "1/4", m =>
        {
            Base(m, pf: 13, ca: 14, vel: 30, pp: 9, ini: 3, ts: (0, 3, 2, -2, -1, -3));
            Mischia(m, "la spada corta", 5, 1, 6, 3, TipoDanno.Perforante);
            Distanza(m, "l'arco corto", 5, 1, 6, 3, TipoDanno.Perforante);
            m.NonMorto = true; m.Vulnerabilita = Bit(TipoDanno.Contundente); m.Immunita = Bit(TipoDanno.Veleno);
            m.Resti = "è ridotto a un mucchio di ossa";
            m.TestoMorte = "Lo scheletro si sfascia in un mucchio di ossa e polvere.";
            m.Descrizione = "Uno scheletro con una spada corta arrugginita e un arco corto.";
        }),
        M("zombi", "zombi", Genere.Maschile, "1/4", m =>
        {
            Base(m, pf: 15, ca: 8, vel: 20, pp: 8, ini: -2, ts: (1, -2, 3, -4, 0, -3));
            Mischia(m, "un pugno marcio", 3, 1, 8, 1, TipoDanno.Contundente);
            m.NonMorto = true; m.TempraNonMorta = true; m.Immunita = Bit(TipoDanno.Veleno);
            m.Resti = "giace immobile, finalmente in pace";
            m.Descrizione = "Un cadavere gonfio che avanza lentamente con le braccia tese.";
        }),
        M("ghoul", "ghoul", Genere.Maschile, "1", m =>
        {
            Base(m, pf: 22, ca: 12, vel: 30, pp: 10, ini: 2, ts: (1, 2, 0, -2, 0, -2), gs: 1);
            Mischia(m, "gli artigli", 4, 1, 6, 2, TipoDanno.Tagliente); m.NumeroAttacchi = 2;
            m.NonMorto = true; m.Immunita = Bit(TipoDanno.Veleno);
            m.Descrizione = "Una creatura scheletrica dalla pelle grigia, con lunghe dita ad artiglio e denti aguzzi.";
        }),
        M("ratto_gigante", "ratto gigante", Genere.Maschile, "1/8", m =>
        {
            Base(m, pf: 7, ca: 13, vel: 30, pp: 10, ini: 3, ts: (-2, 3, 0, -4, 0, -3));
            Mischia(m, "un morso", 5, 1, 4, 3, TipoDanno.Perforante);
            m.Descrizione = "Un ratto grosso come un cane, con denti gialli e pelo arruffato.";
        }),
        M("lupo", "lupo", Genere.Maschile, "1/4", m =>
        {
            Base(m, pf: 11, ca: 12, vel: 40, pp: 15, ini: 2, ts: (2, 2, 1, -4, 1, -2));
            Mischia(m, "un morso", 4, 1, 6, 2, TipoDanno.Perforante);
            m.Morale = true;
            m.Descrizione = "Un lupo grigio dal pelo irto, che ringhia mostrando le zanne.";
        }),
        M("ragno_gigante", "ragno gigante", Genere.Maschile, "1", m =>
        {
            Base(m, pf: 26, ca: 14, vel: 30, pp: 14, ini: 3, ts: (2, 3, 1, -4, 0, -3), gs: 1);
            Mischia(m, "un morso velenoso", 5, 1, 8, 3, TipoDanno.Perforante);
            m.Descrizione = "Un ragno grande come un cavallo, con otto occhi lucidi e zanne che gocciolano veleno.";
        }),
        M("ogre", "ogre", Genere.Maschile, "2", m =>
        {
            Base(m, pf: 68, ca: 11, vel: 40, pp: 8, ini: -1, ts: (4, -1, 3, -3, -2, -2), gs: 2);
            Mischia(m, "il randello", 6, 2, 8, 4, TipoDanno.Contundente);
            Distanza(m, "un giavellotto", 6, 2, 6, 4, TipoDanno.Perforante);
            m.Descrizione = "Un gigante bitorzoluto alto tre metri, con un randello grande quanto un tronco.";
        }),
    };

    public static int Bit(TipoDanno t) => 1 << (int)t;

    private static ModelloMostro M(string k, string n, Genere g, string gs, Action<Mostro> a) => new(k, n, g, gs, a);

    private static void Base(Mostro m, int pf, int ca, int vel, int pp, int ini, (int, int, int, int, int, int) ts, int gs = 0)
    {
        m.PuntiFerita = pf; m.ClasseArmatura = ca; m.Velocita = vel; m.PercezionePassiva = pp; m.Iniziativa = ini; m.GradoSfida = gs;
        (m.TsForza, m.TsDestrezza, m.TsCostituzione, m.TsIntelligenza, m.TsSaggezza, m.TsCarisma) = ts;
    }

    private static void Mischia(Mostro m, string nome, int bonus, int n, int d, int danni, TipoDanno t)
    {
        m.NomeAttacco = nome; m.BonusAttacco = bonus; m.DanniN = n; m.DanniD = d; m.BonusDanni = danni; m.TipoDanno = t;
    }

    private static void Distanza(Mostro m, string nome, int bonus, int n, int d, int danni, TipoDanno t)
    {
        m.NomeAttaccoDistanza = nome; m.BonusDistanza = bonus; m.DanniDistanzaN = n; m.DanniDistanzaD = d; m.BonusDanniDistanza = danni; m.TipoDannoDistanza = t;
    }

    public static Mostro CreaMostro(string chiave)
    {
        var mod = Mostri.First(x => x.Chiave == chiave);
        var m = new Mostro { Modello = chiave, Nome = mod.Nome, Genere = mod.Genere };
        mod.Applica(m);
        return m;
    }

    public static Oggetto CreaArma(string chiave)
    {
        var a = Armi.First(x => x.Chiave == chiave);
        return new Oggetto
        {
            Tipo = TipoOggetto.Arma, Modello = chiave, Nome = a.Nome, Genere = a.Genere, Plurale = a.Plurale, Sinonimi = a.Sinonimi,
            DanniN = a.N, DanniD = a.D, TipoDanno = a.Tipo, Proprieta = a.Proprieta, Padronanza = a.Padronanza,
            VersatileD = a.VersatileD, Quantita = a.Quantita
        };
    }

    public static Oggetto CreaArmatura(string chiave)
    {
        var a = Armature.First(x => x.Chiave == chiave);
        return new Oggetto
        {
            Tipo = TipoOggetto.Armatura, Modello = chiave, Nome = a.Nome, Genere = a.Genere, Sinonimi = a.Sinonimi,
            CaBase = a.CaBase, CaDesMax = a.DesMax, CaTipo = a.Tipo
        };
    }

    /// <summary>Crea un oggetto con valori di partenza sensati per il tipo scelto.</summary>
    public static Oggetto CreaOggetto(TipoOggetto tipo) => tipo switch
    {
        TipoOggetto.Arma => CreaArma("spada_lunga"),
        TipoOggetto.Armatura => CreaArmatura("cuoio"),
        TipoOggetto.Pozione => new() { Tipo = tipo, Nome = "pozione di guarigione", Genere = Genere.Femminile, Sinonimi = "fiala rossa",
            Descrizione = "Una fiala di liquido rosso. Ti fa recuperare 2d4+2 punti ferita (berla è un'azione bonus)." },
        TipoOggetto.Chiave => new() { Tipo = tipo, Nome = "chiave di ferro", Genere = Genere.Femminile, Descrizione = "Una grossa chiave di ferro." },
        TipoOggetto.Monete => new() { Tipo = tipo, Nome = "manciata di monete", Genere = Genere.Femminile, Valore = 10 },
        TipoOggetto.AcquaSanta => new() { Tipo = tipo, Nome = "fiala di acqua santa", Genere = Genere.Femminile },
        TipoOggetto.FuocoAlchimista => new() { Tipo = tipo, Nome = "fuoco dell'alchimista", Genere = Genere.Maschile },
        TipoOggetto.Forziere => new() { Tipo = tipo, Nome = "forziere", Genere = Genere.Maschile, Sinonimi = "baule cassa",
            Descrizione = "Un pesante forziere di legno rinforzato con bande di ferro." },
        TipoOggetto.Scenario => new() { Tipo = tipo, Nome = "statua", Genere = Genere.Femminile, Descrizione = "Una statua di pietra consumata dal tempo." },
        _ => new() { Tipo = tipo, Nome = "oggetto", Genere = Genere.Maschile, Descrizione = "" },
    };

    public static Trappola CreaTrappola() => new()
    {
        Nome = "piastra a pressione", Genere = Genere.Femminile, Sinonimi = "trappola lastra meccanismo",
        TestoTrovata = "Ti fermi di colpo: una lastra del pavimento è leggermente sollevata. Una trappola!",
        TestoScatto = "Senti un clic sotto i piedi: dai fori nelle pareti schizzano dardi!",
    };
}
