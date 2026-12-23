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
    /// <summary>Un testo che cambia, già legato alla reazione dell'elemento se ne ha una sola.</summary>
    public static TestoDopo NuovoTestoDopo(object proprietario)
    {
        IList<Reazione> reazioni = proprietario switch { Stanza s => s.Reazioni, Cosa c => c.Reazioni, Persona p => p.Reazioni, _ => new List<Reazione>() };
        return new() { DopoId = reazioni.Count == 1 ? reazioni[0].Id : null };
    }

    public static Reazione NuovaReazione(object proprietario) => new()
    {
        Azione = proprietario switch
        {
            Stanza => AzioneReazione.AscoltareIntorno,
            Persona => AzioneReazione.Dare,
            _ => AzioneReazione.Spingere,
        },
    };

    // ------------------------------------------------------------------
    //  Reazioni corte: si vedono solo le condizioni e gli effetti usati, gli altri si aggiungono da un menu
    // ------------------------------------------------------------------

    /// <summary>
    /// Una condizione o un effetto facoltativo. <c>Proprieta</c> è la proprietà di <see cref="Reazione"/>; <c>Voci</c> l'elenco da cui
    /// scegliere (null per i numeri, le spunte e il finale).
    /// </summary>
    public sealed record Campo(string Proprieta, bool Condizione, string Menu, string Etichetta,
        Func<Reazione, bool> Usato, Action<Reazione> Togli, Func<Avventura, Reazione, IEnumerable<(string? Id, string Testo)>>? Voci = null);

    public static readonly IReadOnlyList<Campo> Campi = new Campo[]
    {
        new(nameof(Reazione.RichiedeId), true, "…il giocatore ha con sé una cosa", "Solo se il giocatore ha con sé", r => r.RichiedeId != null, r => r.RichiedeId = null, (a, _) => Cose(a)),
        new(nameof(Reazione.DopoId), true, "…è già successa un'altra cosa", "Solo se è già successo", r => r.DopoId != null, r => r.DopoId = null, Precedenti),
        new(nameof(Reazione.Punti), false, "Dà dei punti", "Punti", r => r.Punti != 0, r => r.Punti = 0),
        new(nameof(Reazione.DaAlGiocatoreId), false, "Dà una cosa al giocatore", "Dà al giocatore", r => r.DaAlGiocatoreId != null, r => r.DaAlGiocatoreId = null, (a, _) => Cose(a)),
        new(nameof(Reazione.FaApparireId), false, "Fa comparire una cosa nella stanza", "Fa comparire qui", r => r.FaApparireId != null, r => r.FaApparireId = null, (a, _) => Cose(a)),
        new(nameof(Reazione.FaSparireId), false, "Fa sparire una cosa o un personaggio", "Fa sparire", r => r.FaSparireId != null, r => r.FaSparireId = null, (a, _) => CoseEPersonaggi(a)),
        new(nameof(Reazione.ApreUscitaId), false, "Apre un'uscita bloccata", "Apre l'uscita (bloccata)", r => r.ApreUscitaId != null, r => r.ApreUscitaId = null, (a, _) => UsciteBloccate(a)),
        new(nameof(Reazione.PortaInId), false, "Porta il giocatore in un'altra stanza", "Porta il giocatore in", r => r.PortaInId != null, r => r.PortaInId = null, (a, _) => Stanze(a)),
        new(nameof(Reazione.Prosegue), false, "Lascia continuare l'azione", "Poi l'azione continua come al solito (per esempio la porta si apre davvero)", r => r.Prosegue, r => r.Prosegue = false),
        new(nameof(Reazione.Fine), false, "Finisce l'avventura (vittoria o morte)", "E poi", r => r.Fine != FineReazione.Nessuna, r => r.Fine = FineReazione.Nessuna),
    };

    /// <summary>Un modello di reazione: i valori di partenza e i campi da mostrare subito, da completare.</summary>
    public sealed record Modello(string Nome, string Spiegazione, Func<Reazione> Crea, params string[] DaCompletare);

    /// <summary>I modelli adatti al proprietario, per il menu «Aggiungi una reazione».</summary>
    public static IEnumerable<Modello> Modelli(object proprietario)
    {
        switch (proprietario)
        {
            case Persona:
                yield return new("Scambio: gli dai una cosa, te ne dà un'altra", "Scegli che cosa gli si dà e che cosa dà in cambio.",
                    () => new() { Azione = AzioneReazione.Dare, ConsumaCon = true, Testo = "\"Proprio quello che cercavo! Tieni, questo è per te.\"" }, nameof(Reazione.DaAlGiocatoreId));
                yield return new("Parola d'ordine: gli dici la frase giusta e ti lascia passare", "Scrivi la parola e scegli l'uscita bloccata da aprire.",
                    () => new() { Azione = AzioneReazione.Dire, Testo = "\"Passa pure.\"" }, nameof(Reazione.ApreUscitaId));
                yield return new("Prova: gli mostri una cosa e ti lascia passare", "Scegli la cosa da mostrare e l'uscita bloccata da aprire.",
                    () => new() { Azione = AzioneReazione.Mostrare, Testo = "La osserva con attenzione, poi si fa da parte." }, nameof(Reazione.ApreUscitaId));
                break;
            case Stanza:
                yield return new("Parola d'ordine: la frase giusta apre un passaggio", "Scrivi la parola e scegli l'uscita bloccata da aprire.",
                    () => new() { Azione = AzioneReazione.Dire, Testo = "Con un rumore sordo il passaggio si apre." }, nameof(Reazione.ApreUscitaId));
                break;
            case Cosa c:
                var mettere = c.Ripiano ? AzioneReazione.MettereSopra : c.Contenitore ? AzioneReazione.MettereDentro : AzioneReazione.UsareSu;
                yield return new(c.PuoContenere ? "Finale: ci metti la cosa giusta e vinci" : "Finale: ci usi la cosa giusta e vinci", "Scegli la cosa giusta e scrivi il finale. Ricorda: Avventura → Vittoria → «una reazione lo fa vincere».",
                    () => new() { Azione = mettere, Fine = FineReazione.Vittoria }, nameof(Reazione.Fine));
                yield return new("Serratura: ci usi la cosa giusta e si apre un passaggio", "Scegli la cosa giusta e l'uscita bloccata da aprire.",
                    () => new() { Azione = mettere, Testo = "Qualcosa scatta: il passaggio si apre." }, nameof(Reazione.ApreUscitaId));
                yield return new("Leva: la tiri e si apre un passaggio", "Scegli l'uscita bloccata da aprire.",
                    () => new() { Azione = AzioneReazione.Tirare, Testo = "Con uno scatto, qualcosa si muove: il passaggio si apre." }, nameof(Reazione.ApreUscitaId));
                yield return new("Nascondiglio: frugando salta fuori una cosa", "Scegli la cosa che salta fuori: spunta «All'inizio non c'è» nelle sue proprietà.",
                    () => new() { Azione = AzioneReazione.Cercare, Testo = "Frughi con cura, e qualcosa salta fuori." }, nameof(Reazione.FaApparireId));
                break;
        }
    }

    /// <summary>I testi che cambiano del proprietario.</summary>
    public static IList<TestoDopo> TestiDopo(object proprietario) => proprietario switch
    {
        Stanza s => s.TestiDopo, Cosa c => c.TestiDopo, Persona p => p.TestiDopo, _ => new List<TestoDopo>(),
    };

    /// <summary>Titolo di un testo che cambia: «dopo Berto: DAI … A …  (biscotti)».</summary>
    public static string Titolo(Avventura a, TestoDopo t) =>
        t.DopoId != null && Precedenti(a, null).FirstOrDefault(x => x.Id == t.DopoId).Testo is { } dopo ? "dopo " + dopo : "(scegli dopo che cosa)";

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
    public static IEnumerable<(string? Id, string Testo)> Precedenti(Avventura a, Reazione? r) =>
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
