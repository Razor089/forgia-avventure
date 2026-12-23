using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>
/// I titoli delle sezioni «di regole» nel pannello di un mostro: nascono chiuse e il titolo riassume quello che contengono,
/// così per un mostro del bestiario bastano comportamento, testi e bottino.
/// </summary>
public static class ModuloMostro
{
    public static string Statistiche(Mostro m) => $"Statistiche: PF {m.PuntiFerita}, CA {m.ClasseArmatura}, GS {SfidaStanza.TestoGs(SfidaStanza.GsDi(m))}";

    public static string Mischia(Mostro m) =>
        $"Attacco in mischia: +{m.BonusAttacco}, {m.DanniN}d{m.DanniD}{Piu(m.BonusDanni)}" + (m.NumeroAttacchi > 1 ? $" ×{m.NumeroAttacchi}" : "");

    public static string Distanza(Mostro m) => string.IsNullOrWhiteSpace(m.NomeAttaccoDistanza)
        ? "Attacco a distanza: nessuno"
        : $"Attacco a distanza: +{m.BonusDistanza}, {m.DanniDistanzaN}d{m.DanniDistanzaD}{Piu(m.BonusDanniDistanza)}";

    /// <summary>Le abilità speciali in uso, per il titolo della sezione.</summary>
    public static string Speciali(Mostro m)
    {
        var usate = new List<string>();
        if (m.InRiserva) usate.Add("in riserva");
        if (!string.IsNullOrWhiteSpace(m.Sfida)) usate.Add("sfida");
        if (m.EvocaIds.Count > 0) usate.Add("evoca");
        if (m.IncantesimoUsi > 0) usate.Add("incantesimo");
        if (m.RitirataUsi > 0) usate.Add("ritirata");
        return "Abilità speciali: " + (usate.Count == 0 ? "nessuna" : string.Join(", ", usate));
    }

    private static string Piu(int n) => n == 0 ? "" : n > 0 ? $"+{n}" : n.ToString();
}
