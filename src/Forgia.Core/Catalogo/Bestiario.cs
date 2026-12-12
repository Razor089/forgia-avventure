using System.Collections.ObjectModel;
using System.Text.Json;
using Forgia.Core.Modello;
using Forgia.Core.Salvataggio;

namespace Forgia.Core.Catalogo;

/// <summary>Il bestiario dell'SRD 5.2.1 (risorsa incorporata) e il bestiario personale dell'utente.</summary>
public static class Bestiario
{
    private sealed record Attacco(string Nome, int Bonus, int N, int D, int Danni, string Tipo);
    private sealed record Voce(string Chiave, string Nome, string NomeInglese, string Genere, string Tipo, string Taglia, double Gs, string GsTesto,
        int Pf, int Ca, int Velocita, int Percezione, int Iniziativa, int[] Ts, Attacco Attacco, int Attacchi, Attacco? Distanza,
        int Resistenze, int Vulnerabilita, int Immunita, bool NonMorto, bool Umanoide, bool FugaAgile, bool Tempra, string Descrizione);
    private sealed record File(string Fonte, List<Voce> Mostri);

    internal static IReadOnlyList<ModelloMostro> CaricaSrd()
    {
        using var s = typeof(Bestiario).Assembly.GetManifestResourceStream("Forgia.Core.Catalogo.bestiario_srd.json")
                      ?? throw new InvalidOperationException("Bestiario SRD mancante.");
        var dati = JsonSerializer.Deserialize<File>(s, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        return dati.Mostri.Select(v => new ModelloMostro(v.Chiave, v.Nome, v.Genere == "Femminile" ? Genere.Femminile : Genere.Maschile,
            v.GsTesto, v.Gs, v.NomeInglese, v.Tipo, v.Taglia, m => Applica(v, m))).ToList();
    }

    private static TipoDanno Danno(string s) => Enum.TryParse<TipoDanno>(s, out var t) ? t : TipoDanno.Contundente;

    private static void Applica(Voce v, Mostro m)
    {
        m.Descrizione = v.Descrizione;
        m.PuntiFerita = v.Pf; m.ClasseArmatura = v.Ca; m.Velocita = v.Velocita; m.PercezionePassiva = v.Percezione;
        m.Iniziativa = v.Iniziativa; m.GradoSfida = (int)Math.Floor(v.Gs);
        (m.TsForza, m.TsDestrezza, m.TsCostituzione, m.TsIntelligenza, m.TsSaggezza, m.TsCarisma) = (v.Ts[0], v.Ts[1], v.Ts[2], v.Ts[3], v.Ts[4], v.Ts[5]);
        m.NomeAttacco = v.Attacco.Nome; m.BonusAttacco = v.Attacco.Bonus; m.DanniN = v.Attacco.N; m.DanniD = v.Attacco.D;
        m.BonusDanni = v.Attacco.Danni; m.TipoDanno = Danno(v.Attacco.Tipo); m.NumeroAttacchi = v.Attacchi;
        if (v.Distanza is { } r)
        {
            m.NomeAttaccoDistanza = r.Nome; m.BonusDistanza = r.Bonus; m.DanniDistanzaN = r.N; m.DanniDistanzaD = r.D;
            m.BonusDanniDistanza = r.Danni; m.TipoDannoDistanza = Danno(r.Tipo);
        }
        m.Resistenze = v.Resistenze; m.Vulnerabilita = v.Vulnerabilita; m.Immunita = v.Immunita;
        m.NonMorto = v.NonMorto; m.Umanoide = v.Umanoide; m.Inorganico = v.Tipo == "costrutto"; m.FugaAgile = v.FugaAgile; m.TempraNonMorta = v.Tempra;
        if (v.NonMorto) m.Resti = "è ridotto a un mucchio di resti immobili";
    }

    /// <summary>Gruppi per grado sfida, per i menu.</summary>
    public static readonly (string Titolo, double Min, double Max)[] Fasce =
    {
        ("GS 0 – 1/2", 0, 0.5), ("GS 1 – 2", 1, 2), ("GS 3 – 5", 3, 5), ("GS 6 – 10", 6, 10), ("GS 11 – 16", 11, 16), ("GS 17 e oltre", 17, 99),
    };
}

/// <summary>
/// Mostri creati dall'utente, disponibili in tutte le avventure.
/// Si salvano in un file JSON (percorso scelto dall'interfaccia).
/// </summary>
public sealed class BestiarioPersonale
{
    public ObservableCollection<Mostro> Mostri { get; private set; } = new();
    public string Percorso { get; }

    public BestiarioPersonale(string percorso) => Percorso = percorso;

    private static readonly JsonSerializerOptions Opzioni = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
    };

    public static BestiarioPersonale Carica(string percorso)
    {
        var b = new BestiarioPersonale(percorso);
        try
        {
            if (System.IO.File.Exists(percorso))
                b.Mostri = new ObservableCollection<Mostro>(JsonSerializer.Deserialize<List<Mostro>>(System.IO.File.ReadAllText(percorso), Opzioni) ?? new());
        }
        catch { /* file rovinato: si riparte da un bestiario vuoto */ }
        return b;
    }

    public void Sostituisci(IEnumerable<Mostro> mostri) => Mostri = new ObservableCollection<Mostro>(mostri);

    /// <summary>Un'avventura fittizia con una sola stanza che contiene i mostri del bestiario: permette di modificarli
    /// con lo stesso pannello Proprietà dell'editor (annulla compreso).</summary>
    public Avventura ComeAvventura()
    {
        var a = new Avventura { Titolo = "Bestiario personale" };
        var s = new Stanza { Nome = "Bestiario" };
        foreach (var m in Mostri) s.Contenuto.Add(m);
        a.Stanze.Add(s);
        a.StanzaInizialeId = s.Id;
        return a;
    }

    /// <summary>Riprende i mostri dall'avventura fittizia (dopo le modifiche) e salva.</summary>
    public void SalvaDa(Avventura a)
    {
        Sostituisci(a.Stanze.SelectMany(s => s.Contenuto).OfType<Mostro>());
        Salva();
    }

    public static Mostro NuovoMostro() => new()
    {
        Nome = "mostro personalizzato", Modello = "personale", Descrizione = "Descrivi qui il tuo mostro.",
        PuntiFerita = 11, ClasseArmatura = 12, Velocita = 30, PercezionePassiva = 10, Iniziativa = 1,
        NomeAttacco = "un artiglio", BonusAttacco = 3, DanniN = 1, DanniD = 6, BonusDanni = 1, TipoDanno = TipoDanno.Tagliente,
    };

    public void Salva()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Percorso)!);
        System.IO.File.WriteAllText(Percorso, JsonSerializer.Serialize(Mostri.ToList(), Opzioni));
    }

    /// <summary>Copia indipendente di un mostro (nuovi Id), per metterlo in un'avventura o nel bestiario.</summary>
    public static Mostro Copia(Mostro m)
    {
        var json = JsonSerializer.Serialize<Entita>(m, Opzioni);
        var c = (Mostro)JsonSerializer.Deserialize<Entita>(json, Opzioni)!;
        foreach (var e in c.ConDiscendenti()) e.Id = NuovoId.Genera("en");
        return c;
    }

    /// <summary>Le voci del bestiario personale come modelli, per la ricerca e i menu.</summary>
    public IEnumerable<ModelloMostro> Modelli() => Mostri.Select(m => new ModelloMostro("personale:" + m.Id, m.Nome, m.Genere,
        m.GradoSfida.ToString(), m.GradoSfida, m.Nome, "personalizzato", "", dest =>
        {
            var c = Copia(m);
            // copia tutte le proprietà del modello nel mostro di destinazione
            foreach (var p in typeof(Mostro).GetProperties().Where(p => p.CanWrite && p.Name is not (nameof(Mostro.Id))))
                p.SetValue(dest, p.GetValue(c));
            dest.Modello = "personale:" + m.Id;
        }));
}
