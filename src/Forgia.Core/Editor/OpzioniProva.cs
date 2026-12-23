using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>«Gioca da questa stanza»: il livello dell'eroe e le cose che ha già con sé (id).</summary>
public sealed record OpzioniProva(int Livello, IReadOnlyList<string> Cose)
{
    /// <summary>Le cose che si possono dare al giocatore per la prova, con la stanza in cui si trovano. Resta fuori quella
    /// che fa vincere: averla dall'inizio non proverebbe niente.</summary>
    public static IReadOnlyList<(string Id, string Testo)> CoseDisponibili(Avventura a) =>
        a.Stanze.SelectMany(s => s.Contenuto.SelectMany(e => e.ConDiscendenti()).Where(e => SiPorta(e) && !(a.Vittoria.Tipo == TipoVittoria.PrendereOggetto && a.Vittoria.BersaglioId == e.Id))
            .Select(e => (e.Id, $"{e.Nome}  ({s.Nome})"))).ToList();

    private static bool SiPorta(Entita e) => e switch
    {
        Cosa c => !c.Fissa && !c.Scenario,
        Oggetto o => o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Forziere or TipoOggetto.Meccanismo or TipoOggetto.Fulcro or TipoOggetto.Monete),
        _ => false,
    };
}
