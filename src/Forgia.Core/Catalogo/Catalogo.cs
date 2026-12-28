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

/// <summary>Una voce del bestiario: statistiche pronte da copiare in un nuovo <see cref="Mostro"/>.</summary>
public sealed record ModelloMostro(string Chiave, string Nome, Genere Genere, string GradoSfidaTesto, double GradoSfida,
    string NomeInglese, string Tipo, string Taglia, Action<Mostro> Applica)
{
    /// <summary>Vero se il testo cercato compare nel nome italiano, inglese, nel tipo o nel grado sfida ("gs 3").</summary>
    public bool Corrisponde(string cerca)
    {
        if (string.IsNullOrWhiteSpace(cerca)) return true;
        var c = cerca.Trim().ToLowerInvariant();
        if (c.StartsWith("gs ")) return GradoSfidaTesto == c[3..].Trim();
        return c.Split(' ', StringSplitOptions.RemoveEmptyEntries).All(p =>
            Nome.Contains(p, StringComparison.OrdinalIgnoreCase) || NomeInglese.Contains(p, StringComparison.OrdinalIgnoreCase) ||
            Tipo.Contains(p, StringComparison.OrdinalIgnoreCase));
    }
}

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

    /// <summary>I mostri dell'SRD 5.2.1 (bestiario_srd.json, generato da scripts/bestiario_srd.py), ordinati per nome.</summary>
    public static IReadOnlyList<ModelloMostro> Mostri => _mostri ??= Bestiario.CaricaSrd();
    private static IReadOnlyList<ModelloMostro>? _mostri;

    public static int Bit(TipoDanno t) => 1 << (int)t;





    public static Mostro CreaMostro(string chiave) => CreaMostro(Mostri.First(x => x.Chiave == chiave));

    public static Mostro CreaMostro(ModelloMostro mod)
    {
        var m = new Mostro { Modello = mod.Chiave, Nome = mod.Nome, Genere = mod.Genere };
        mod.Applica(m);
        return m;
    }

    /// <summary>I modelli adatti ai personaggi non giocanti: gli umanoidi dell'SRD (popolano, guardia, nobile…).</summary>
    public static IEnumerable<ModelloMostro> ModelliPersonaggi => Mostri.Where(m => m.Tipo.Contains("umanoide", StringComparison.OrdinalIgnoreCase)).OrderBy(m => m.GradoSfida).ThenBy(m => m.Nome);

    /// <summary>Crea un personaggio non giocante dalle statistiche di un modello (di solito un umanoide).</summary>
    public static Personaggio CreaPersonaggio(string chiave = "commoner") =>
        CreaPersonaggio(Mostri.FirstOrDefault(x => x.Chiave == chiave) ?? ModelliPersonaggi.First());

    public static Personaggio CreaPersonaggio(ModelloMostro mod)
    {
        var p = new Personaggio { Modello = mod.Chiave, Nome = mod.Nome, Genere = mod.Genere };
        mod.Applica(p);
        p.Comportamento = Comportamento.Pacifico;
        p.Distanza = 10;
        return p;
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
        TipoOggetto.Meraviglioso => OggettiMagici.NuovoPersonalizzato(),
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
        TipoOggetto.Meccanismo => new() { Tipo = tipo, Nome = "leva", Genere = Genere.Femminile, Sinonimi = "leva", Ordine = 1,
            Descrizione = "Una leva di ferro arrugginita, fissata alla parete." },
        TipoOggetto.Fulcro => new() { Tipo = tipo, Nome = "sigillo", Genere = Genere.Maschile, Sinonimi = "sigillo rune",
            Descrizione = "Un cerchio di rune che pulsa di luce malsana. (Puoi ATTACCARLO, oppure SPEZZARLO con la forza o con la conoscenza arcana.)" },
        TipoOggetto.PiedeDiPorco => new() { Tipo = tipo, Nome = "piede di porco", Genere = Genere.Maschile, Sinonimi = "leva palanchino",
            Descrizione = "Una sbarra di ferro con un'estremità piatta e ricurva. Dove si può fare leva dà vantaggio alle prove di Forza." },
        TipoOggetto.Scudo => new() { Tipo = tipo, Nome = "scudo", Genere = Genere.Maschile, Sinonimi = "scudo",
            Descrizione = "Uno scudo di legno rinforzato con il ferro: +2 alla CA quando lo imbracci." },
        _ => new() { Tipo = tipo, Nome = "oggetto", Genere = Genere.Maschile, Descrizione = "" },
    };

    /// <summary>Una cosa delle avventure classiche, già impostata secondo il tipo.</summary>
    public static Cosa CreaCosa(TipoCosa tipo)
    {
        var c = new Cosa { Tipo = tipo };
        switch (tipo)
        {
            case TipoCosa.Oggetto: c.Nome = "sasso"; c.Descrizione = "Un sasso liscio e grigio."; break;
            case TipoCosa.Contenitore: c.Nome = "scatola"; c.Genere = Genere.Femminile; c.Descrizione = "Una scatola di legno con il coperchio."; c.Contenitore = c.Apribile = true; break;
            case TipoCosa.Ripiano: c.Nome = "tavolo"; c.Descrizione = "Un tavolo di legno massiccio."; c.Ripiano = c.Fissa = true; c.TestoFissa = "È troppo pesante da spostare."; break;
            case TipoCosa.Chiave: c.Nome = "chiave"; c.Genere = Genere.Femminile; c.Descrizione = "Una piccola chiave di ferro."; break;
            case TipoCosa.Luce: c.Nome = "lanterna"; c.Genere = Genere.Femminile; c.Descrizione = "Una lanterna a olio."; c.Luce = c.Accendibile = true; break;
            case TipoCosa.Indumento: c.Nome = "mantello"; c.Descrizione = "Un mantello di lana pesante."; c.Indossabile = true; break;
            case TipoCosa.Cibo: c.Nome = "mela"; c.Genere = Genere.Femminile; c.Descrizione = "Una mela rossa e lucida."; c.Commestibile = true; c.TestoMangia = "Croccante e dolce."; break;
            case TipoCosa.Bevanda: c.Nome = "borraccia"; c.Genere = Genere.Femminile; c.Descrizione = "Una borraccia piena d'acqua fresca."; c.Bevibile = true; break;
            case TipoCosa.Scritto: c.Nome = "biglietto"; c.Descrizione = "Un biglietto scritto a mano: \"Ci vediamo a mezzanotte.\""; break;
            case TipoCosa.Mobile: c.Nome = "armadio"; c.Descrizione = "Un vecchio armadio a due ante."; c.Contenitore = c.Apribile = c.Fissa = c.Entrabile = true; c.TestoFissa = "È troppo pesante da spostare."; break;
            case TipoCosa.Scenario: c.Nome = "affresco"; c.Descrizione = "Un affresco sbiadito copre la parete."; c.Scenario = true; c.TestoFissa = "Fa parte della parete."; break;
        }
        return c;
    }

    /// <summary>Un personaggio delle avventure classiche.</summary>
    public static Persona CreaPersona() => new()
    {
        Nome = "viandante", Descrizione = "Un viandante con il cappello impolverato.",
        Saluto = "\"Buongiorno a te.\"", RispostaGenerica = "\"Non saprei proprio.\"",
    };

    public static Trappola CreaTrappola() => new()
    {
        Nome = "piastra a pressione", Genere = Genere.Femminile, Sinonimi = "trappola lastra meccanismo",
        TestoTrovata = "Ti fermi di colpo: una lastra del pavimento è leggermente sollevata. Una trappola!",
        TestoScatto = "Senti un clic sotto i piedi: dai fori nelle pareti schizzano dardi!",
    };
}
