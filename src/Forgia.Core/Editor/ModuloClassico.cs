using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>
/// Elenchi e titoli usati dai pannelli Proprietà delle avventure classiche, condivisi dall'editor per Windows e da quello per Mac.
/// </summary>
public static class ModuloClassico
{
    /// <summary>Le azioni a cui può reagire il proprietario (stanza, cosa o personaggio).</summary>
    public static IEnumerable<AzioneReazione> Azioni(object proprietario) => proprietario switch
    {
        Stanza => AzioniReazione.PerStanza(),
        Persona => AzioniReazione.PerPersona(),
        _ => AzioniReazione.PerCosa(),
    };

    /// <summary>Voce leggibile di un'azione: «spingere (SPINGI, PREMI)».</summary>
    public static string NomeAzione(AzioneReazione a) =>
        a is AzioneReazione.Personalizzata or AzioneReazione.Dire ? a.Nome() : $"{a.Nome()}  ({a.Esempio()})";

    /// <summary>Le reazioni del proprietario.</summary>
    public static IList<Reazione> Reazioni(object proprietario) => proprietario switch
    {
        Stanza s => s.Reazioni, Cosa c => c.Reazioni, Persona p => p.Reazioni, _ => new List<Reazione>(),
    };

    /// <summary>Una reazione nuova con un'azione adatta al proprietario.</summary>
    public static Reazione NuovaReazione(object proprietario) => new()
    {
        Azione = proprietario switch
        {
            Stanza => AzioneReazione.AscoltareIntorno,
            Persona => AzioneReazione.Dare,
            _ => AzioneReazione.Spingere,
        },
    };

    /// <summary>Titolo di una reazione nel pannello: «SPINGI», «METTI … NEL … (tanica)», «suona, rintocca».</summary>
    public static string Titolo(Avventura a, Reazione r)
    {
        var testo = r.Azione switch
        {
            AzioneReazione.Personalizzata => string.IsNullOrWhiteSpace(r.Verbo) ? "comando nuovo" : r.Verbo.Trim().ToUpperInvariant(),
            AzioneReazione.Dire => string.IsNullOrWhiteSpace(r.Verbo) ? "DI' …" : $"DI' «{r.Verbo.Split(',')[0].Trim().ToUpperInvariant()}»",
            _ => r.Azione.Esempio().Split(',')[0],
        };
        if (r.ConId != null && a.TrovaEntita(r.ConId) is { } con) testo += $"  ({con.Nome})";
        if (r.Fine == FineReazione.Vittoria) testo += "  ★";
        else if (r.Fine == FineReazione.Morte) testo += "  ☠";
        return testo;
    }

    /// <summary>Etichetta della seconda cosa, secondo l'uso dell'azione (null se non serve).</summary>
    public static string? EtichettaCon(AzioneReazione a) => a.Uso() switch
    {
        UsoAzione.ConStrumento => "Con quale cosa (vuoto = una qualsiasi)",
        UsoAzione.Ricevere => a == AzioneReazione.LanciareContro ? "Quale cosa le si lancia contro (vuoto = una qualsiasi)" : "Quale cosa ci si mette (vuoto = una qualsiasi)",
        UsoAzione.APersonaggio => a == AzioneReazione.Dare ? "Quale cosa gli si dà (vuoto = una qualsiasi)" : "Quale cosa gli si mostra (vuoto = una qualsiasi)",
        _ => null,
    };

    private static string Dove(Avventura a, Entita e) =>
        a.Stanze.FirstOrDefault(s => s.Contenuto.SelectMany(x => x.ConDiscendenti()).Contains(e))?.Nome ?? "fuori dal gioco";

    /// <summary>Tutte le cose, con la stanza in cui sono.</summary>
    public static IEnumerable<(string? Id, string Testo)> Cose(Avventura a) =>
        a.TutteLeEntita().OfType<Cosa>().Select(c => ((string?)c.Id, $"{c.Nome}  ({Dove(a, c)})"));

    /// <summary>Cose e personaggi (per far sparire qualcosa).</summary>
    public static IEnumerable<(string? Id, string Testo)> CoseEPersonaggi(Avventura a) =>
        a.TutteLeEntita().Where(e => e is Cosa or Persona).Select(e => ((string?)e.Id, $"{e.Nome}  ({Dove(a, e)})"));

    public static IEnumerable<(string? Id, string Testo)> Stanze(Avventura a) => a.Stanze.Select(s => ((string?)s.Id, s.Nome));

    /// <summary>Le uscite bloccate, che una reazione può aprire.</summary>
    public static IEnumerable<(string? Id, string Testo)> UsciteBloccate(Avventura a) =>
        a.Collegamenti.Where(c => c.Bloccata).Select(c => ((string?)c.Id,
            $"{a.TrovaStanza(c.DaStanzaId)?.Nome} → {c.Direzione.Nome()} → {a.TrovaStanza(c.AStanzaId)?.Nome}"));

    /// <summary>Le altre reazioni e gli argomenti, che devono essere già avvenuti.</summary>
    public static IEnumerable<(string? Id, string Testo)> Precedenti(Avventura a, Reazione r) =>
        Generazione.GeneratoreClassico.TutteLeReazioni(a).Where(x => x.R != r)
            .Select(x => ((string?)x.R.Id, $"{Nome(x.Proprietario)}: {Titolo(a, x.R)}"))
            .Concat(a.TutteLeEntita().OfType<Persona>().SelectMany(p => p.Argomenti.Select(x => ((string?)x.Id, $"{p.Nome}: domanda su «{x.Parole}»"))));

    private static string Nome(object o) => o switch { Stanza s => s.Nome, Entita e => e.Nome, _ => "?" };

    public static readonly (FineReazione Valore, string Testo)[] Fini =
    {
        (FineReazione.Nessuna, "l'avventura continua"), (FineReazione.Vittoria, "il giocatore vince"), (FineReazione.Morte, "il giocatore muore"),
    };

    public static readonly (TipoVittoria Valore, string Testo)[] Vittorie =
    {
        (TipoVittoria.DaUnaReazione, "una reazione lo fa vincere"),
        (TipoVittoria.PunteggioMassimo, "raggiunge il punteggio massimo"),
        (TipoVittoria.RaggiungereStanza, "raggiunge una stanza"),
        (TipoVittoria.PrendereOggetto, "prende una cosa"),
    };

    /// <summary>Riassunto del punteggio, per il pannello dell'avventura.</summary>
    public static string NotaPunteggio(Avventura a)
    {
        int max = Generazione.GeneratoreClassico.PunteggioMassimo(a);
        return max == 0
            ? "Nessuna cosa, stanza o reazione dà punti: il gioco non avrà punteggio."
            : $"Punteggio massimo: {max} (la somma dei punti di stanze, cose, reazioni e argomenti).";
    }
}
