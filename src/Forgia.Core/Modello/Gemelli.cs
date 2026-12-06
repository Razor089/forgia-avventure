namespace Forgia.Core.Modello;

/// <summary>
/// Mostri "gemelli": nella stessa stanza, con lo stesso nome. Ognuno riceve un numero
/// stabile (1, 2, 3… nell'ordine in cui compaiono nella stanza) che il gioco mostra
/// ("lo scheletro arciere (2)") e che il giocatore può usare ("attacca scheletro 2").
/// </summary>
public static class Gemelli
{
    /// <summary>Id del mostro → numero, solo per i mostri che hanno almeno un gemello.</summary>
    public static Dictionary<string, int> Numeri(Avventura a)
    {
        var numeri = new Dictionary<string, int>();
        foreach (var s in a.Stanze)
        {
            var gruppi = s.Contenuto.SelectMany(e => e.ConDiscendenti()).OfType<Mostro>()
                .GroupBy(m => Chiave(m.Nome));
            foreach (var g in gruppi)
            {
                if (g.Count() < 2) continue;
                int n = 1;
                foreach (var m in g) numeri[m.Id] = n++;
            }
        }
        return numeri;
    }

    /// <summary>Il nome come lo mostra il gioco: con il numero se il mostro ha dei gemelli.</summary>
    public static string NomeMostrato(Avventura a, Entita e) =>
        e is Mostro && Numeri(a).TryGetValue(e.Id, out var n) ? $"{e.Nome} ({n})" : e.Nome;

    private static string Chiave(string nome) => string.Join(' ', nome.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
