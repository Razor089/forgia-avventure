using Forgia.Core.Generazione;
using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>
/// Mentre si scrive il nome di un elemento appena creato, mette da solo genere, plurale e «nome proprio» quando il nome
/// li fa capire («sardina», «biscotti», «Berto»). Nei casi dubbi («pesce», «bar») non tocca niente: si sceglie a mano.
/// </summary>
public static class NomeNuovo
{
    private static readonly HashSet<string> PropriMaschiliInA = new(StringComparer.OrdinalIgnoreCase)
        { "andrea", "battista", "elia", "enea", "luca", "mattia", "nicola", "tobia", "zaccaria" };

    public static void Indovina(Entita e)
    {
        var parola = (e.Nome ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
        if (parola.Length < 3) return;
        bool proprio = char.IsUpper(parola[0]);
        e.NomeProprio = proprio;
        if (proprio && PropriMaschiliInA.Contains(parola)) { e.Genere = Genere.Maschile; e.Plurale = false; return; }
        if (GeneratoreInform.GenereSicuro(parola) is not { } g) return;
        if (proprio && g.Plurale) return;   // «Giovanni» non è plurale
        e.Genere = g.Femminile ? Genere.Femminile : Genere.Maschile;
        e.Plurale = g.Plurale;
    }
}
