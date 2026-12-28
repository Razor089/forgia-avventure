using System.Text.RegularExpressions;
using Forgia.Core.Modello;
using Cat = Forgia.Core.Catalogo.Catalogo;

namespace Forgia.Core.Validazione;

/// <summary>
/// Trova i testi di esempio rimasti come nella casella strumenti: la «Nuova stanza», il sasso liscio e grigio mai cambiato,
/// la fontana che ha ancora la descrizione della statua.
/// </summary>
internal static class TestiDiPartenza
{
    public static IEnumerable<(string Messaggio, string Id)> Controlla(Avventura a)
    {
        foreach (var s in a.Stanze.Where(s => Regex.IsMatch(s.Nome ?? "", @"^Nuova stanza( \d+)?$")))
            yield return ($"La stanza «{s.Nome}» ha ancora il nome di partenza.", s.Id);
        foreach (var e in a.TutteLeEntita())
        {
            // la scheda del bestiario è per l'autore: il giocatore che esamina il mostro leggerebbe il grado sfida
            if (e is Mostro && Regex.IsMatch(e.Descrizione ?? "", @"grado sfida [\d/]+\.\s*$"))
                yield return ($"«{e.Nome}» ha ancora la descrizione del bestiario («{e.Descrizione}»): il giocatore la legge quando lo esamina.", e.Id);
            Entita? inizio = e switch
            {
                Cosa c => Cat.CreaCosa(c.Tipo),
                Persona => Cat.CreaPersona(),
                Oggetto { Tipo: TipoOggetto.Meraviglioso or TipoOggetto.Generico or TipoOggetto.Chiave or TipoOggetto.Scenario or TipoOggetto.Meccanismo } o => Cat.CreaOggetto(o.Tipo),
                _ => null,
            };
            if (inizio == null) continue;
            bool stessoNome = Uguali(e.Nome, inizio.Nome), stessaDescrizione = Uguali(e.Descrizione, inizio.Descrizione);
            // un tavolo, una mela o una chiave vanno bene anche come nascono; il sasso, il biglietto e il viandante sono solo esempi
            bool soloEsempio = e is Persona or Cosa { Tipo: TipoCosa.Oggetto or TipoCosa.Scritto } or Oggetto { Tipo: TipoOggetto.Generico or TipoOggetto.Meraviglioso };
            if (stessoNome && soloEsempio && (stessaDescrizione || e is Oggetto))
                yield return ($"«{e.Nome}» è ancora l'esempio della casella strumenti: scrivi il nome e la descrizione giusti.", e.Id);
            else if (!stessoNome && stessaDescrizione)
                yield return ($"«{e.Nome}» ha ancora la descrizione di partenza («{inizio.Descrizione}»).", e.Id);
            if (!stessoNome && e is Persona p && inizio is Persona q && Uguali(p.Saluto, q.Saluto))
                yield return ($"«{e.Nome}» saluta ancora con la frase di partenza ({q.Saluto}).", e.Id);
            if (!stessoNome && e is Cosa x && inizio is Cosa y)
            {
                if (x.Scenario && Uguali(x.TestoFissa, y.TestoFissa) && x.Tipo == TipoCosa.Scenario)
                    yield return ($"«{e.Nome}» ha ancora la risposta di partenza quando si prova a prenderla («{y.TestoFissa}»).", e.Id);
                if (x.Commestibile && Uguali(x.TestoMangia, y.TestoMangia))
                    yield return ($"«{e.Nome}» ha ancora il sapore di partenza («{y.TestoMangia}»).", e.Id);
            }
        }
    }

    private static bool Uguali(string? a, string? b) => !string.IsNullOrWhiteSpace(b) && string.Equals(a?.Trim(), b.Trim(), StringComparison.Ordinal);
}
