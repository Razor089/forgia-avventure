using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>Difficoltà di un combattimento secondo la Guida del Dungeon Master 2024 (capitolo 4, «Difficoltà dei combattimenti»).</summary>
public enum DifficoltaScontro { Facile, Media, Difficile, OltreDifficile }

/// <summary>
/// Il grado sfida complessivo delle creature di una stanza, per l'anteprima sulla mappa.
/// Regole 2024: si sommano i PE delle creature (tabella «Punti esperienza per grado di sfida» del Manuale dei Mostri)
/// e si confrontano con il budget di PE per personaggio (Guida del DM); l'eroe è uno solo, quindi il budget non si moltiplica.
/// Il «GS totale» è il grado sfida più alto i cui PE non superano la somma.
/// </summary>
public sealed class SfidaStanza
{
    /// <summary>Le creature che possono combattere: tutti i mostri della stanza (anche quelli in riserva, che arrivano evocati), non i pacifici.</summary>
    public IReadOnlyList<Mostro> Creature { get; }
    public int Pe { get; }
    public double GsTotale { get; }
    /// <summary>Il grado sfida più alto fra le creature.</summary>
    public double GsMassimo { get; }

    private SfidaStanza(IReadOnlyList<Mostro> creature)
    {
        Creature = creature;
        Pe = creature.Sum(m => PeDiGs(GsDi(m)));
        GsTotale = GsPerPe(Pe);
        GsMassimo = creature.Max(GsDi);
    }

    /// <summary>Null se nella stanza non c'è nessuna creatura con cui combattere. Con l'avventura, i mostri in riserva contano
    /// nella stanza di chi li evoca (ovunque siano stati messi), e quelli che nessuno evoca non contano.</summary>
    public static SfidaStanza? Di(Stanza s, Avventura? a = null)
    {
        var creature = s.Contenuto.SelectMany(e => e.ConDiscendenti()).OfType<Mostro>()
            .Where(m => m is not Personaggio && m.Comportamento != Comportamento.Pacifico).ToList();
        if (a != null)
        {
            creature.RemoveAll(m => m.InRiserva);
            foreach (var id in creature.SelectMany(m => m.EvocaIds).Distinct().ToList())
                if (a.TrovaEntita(id) is Mostro ev && !creature.Contains(ev)) creature.Add(ev);
        }
        return creature.Count == 0 ? null : new SfidaStanza(creature);
    }

    // Manuale dei Mostri 2024, «Punti esperienza per grado di sfida» (GS 0 vale 0 o 10 PE: qui 10, una creatura che può combattere)
    private static readonly (double Gs, int Pe)[] TabellaPe =
    {
        (0, 10), (0.125, 25), (0.25, 50), (0.5, 100), (1, 200), (2, 450), (3, 700), (4, 1100), (5, 1800), (6, 2300), (7, 2900),
        (8, 3900), (9, 5000), (10, 5900), (11, 7200), (12, 8400), (13, 10000), (14, 11500), (15, 13000), (16, 15000), (17, 18000),
        (18, 20000), (19, 22000), (20, 25000), (21, 33000), (22, 41000), (23, 50000), (24, 62000), (25, 75000), (26, 90000),
        (27, 105000), (28, 120000), (29, 135000), (30, 155000),
    };

    // Guida del DM 2024, «Budget di PE per personaggio»: facile, media, difficile, per livello 1-20
    private static readonly int[,] Budget =
    {
        { 50, 75, 100 }, { 100, 150, 200 }, { 150, 225, 400 }, { 250, 375, 500 }, { 500, 750, 1100 },
        { 600, 1000, 1400 }, { 750, 1300, 1700 }, { 1000, 1700, 2100 }, { 1300, 2000, 2600 }, { 1600, 2300, 3100 },
        { 1900, 2900, 4100 }, { 2200, 3700, 4700 }, { 2600, 4200, 5400 }, { 2900, 4900, 6200 }, { 3300, 5400, 7800 },
        { 3800, 6100, 9800 }, { 4500, 7200, 11700 }, { 5000, 8700, 14200 }, { 5500, 10700, 17200 }, { 6400, 13200, 22000 },
    };

    public static int PeDiGs(double gs) => TabellaPe.LastOrDefault(r => r.Gs <= gs, TabellaPe[0]).Pe;

    public static double GsPerPe(int pe) => TabellaPe.LastOrDefault(r => r.Pe <= pe, TabellaPe[0]).Gs;

    /// <summary>Il grado sfida della creatura. Il modello del bestiario dà le frazioni (1/8, 1/4, 1/2), che il campo intero non conserva.</summary>
    public static double GsDi(Mostro m)
    {
        if (!string.IsNullOrEmpty(m.Modello))
        {
            var mod = Catalogo.Catalogo.Mostri.FirstOrDefault(x => x.Chiave == m.Modello);
            if (mod != null && (int)Math.Floor(mod.GradoSfida) == m.GradoSfida) return mod.GradoSfida;
        }
        return Math.Max(0, m.GradoSfida);
    }

    public static string TestoGs(double gs) => gs switch
    {
        0.125 => "1/8", 0.25 => "1/4", 0.5 => "1/2", _ => ((int)gs).ToString(),
    };

    /// <summary>Budget di PE (facile, media, difficile) per un personaggio del livello dato.</summary>
    public static (int Facile, int Media, int Difficile) BudgetPer(int livello)
    {
        int i = Math.Clamp(livello, 1, 20) - 1;
        return (Budget[i, 0], Budget[i, 1], Budget[i, 2]);
    }

    public DifficoltaScontro DifficoltaPer(int livello)
    {
        var b = BudgetPer(livello);
        return Pe <= b.Facile ? DifficoltaScontro.Facile : Pe <= b.Media ? DifficoltaScontro.Media
            : Pe <= b.Difficile ? DifficoltaScontro.Difficile : DifficoltaScontro.OltreDifficile;
    }

    public static string Nome(DifficoltaScontro d) => d switch
    {
        DifficoltaScontro.Facile => "facile", DifficoltaScontro.Media => "media",
        DifficoltaScontro.Difficile => "difficile", _ => "oltre il difficile",
    };

    /// <summary>Il testo del distintivo sulla mappa: «⚔ GS 1/2».</summary>
    public string Distintivo => $"⚔ GS {TestoGs(GsTotale)}";

    /// <summary>Il suggerimento del distintivo: creature, PE, difficoltà per i livelli dell'eroe (1-6) e gli avvisi della Guida del DM.</summary>
    public string Dettaglio(int livelloIniziale = 1)
    {
        var righe = new List<string>();
        foreach (var g in Creature.GroupBy(m => (m.Nome, Gs: GsDi(m))))
        {
            var n = g.Count();
            righe.Add($"{(n > 1 ? n + " × " : "")}{g.Key.Nome}: GS {TestoGs(g.Key.Gs)}, {PeDiGs(g.Key.Gs) * n} PE"
                      + (g.Any(m => m.InRiserva) ? " (evocato)" : ""));
        }
        righe.Add($"Totale {Pe} PE: GS {TestoGs(GsTotale)}");
        righe.Add("");
        righe.Add("Per un eroe da solo (Guida del DM 2024):");
        int da = Math.Clamp(livelloIniziale, 1, 6);
        for (int l = 1; l <= 6; l++)
        {
            int fine = l;
            while (fine < 6 && DifficoltaPer(fine + 1) == DifficoltaPer(l)) fine++;
            righe.Add($"  {(fine > l ? $"{l}°-{fine}°" : $"{l}°")} livello: {Nome(DifficoltaPer(l))}");
            l = fine;
        }
        if (GsMassimo > da)
            righe.Add($"Attenzione: una creatura ha GS {TestoGs(GsMassimo)}, più del livello iniziale ({da}°): può abbattere l'eroe con pochi colpi.");
        if (Creature.Count > 2)
            righe.Add("Più di due creature per un eroe solo: un colpo fortunato fa molto male. Meglio creature deboli, che cadono presto.");
        return string.Join("\n", righe);
    }
}
