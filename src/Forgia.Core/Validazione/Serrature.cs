using Forgia.Core.Generazione;
using Forgia.Core.Modello;

namespace Forgia.Core.Validazione;

/// <summary>
/// Trova le serrature che bloccano il giocatore: la chiave sta dietro la porta che apre (o dentro il suo stesso contenitore),
/// oppure un passaggio lo apre solo una reazione che ha bisogno di qualcosa che sta dall'altra parte.
/// Esplora l'avventura come farebbe un giocatore che prova tutto: ogni giro aggiunge stanze, cose e reazioni finché non cambia più niente.
/// Nel dubbio è ottimista (enigmi, prove e combattimenti si danno per superati), così segnala solo i blocchi certi.
/// </summary>
internal static class Serrature
{
    public static IEnumerable<(string Messaggio, string Id)> Controlla(Avventura a, Stanza inizio)
    {
        string Stanza(string id) => a.TrovaStanza(id)?.Nome ?? "?";
        bool Esiste(string? chiave) => a.TrovaEntita(chiave) != null;

        // classica: tutte le serrature insieme (due chiavi possono bloccarsi a vicenda). Quinta edizione: una alla volta,
        // perché ogni porta o forziere si può sempre scassinare o sfondare
        var tutte = a.Classica ? new Esplorazione(a, inizio, _ => true) : null;

        foreach (var c in a.Collegamenti)
        {
            if (c.Porta is { ChiusaAChiave: true } porta && Esiste(porta.ChiaveId))
            {
                var e = tutte ?? new Esplorazione(a, inizio, id => id == porta.Id);
                if (e.Cose.Contains(porta.ChiaveId!) || e.Stanze.Contains(c.DaStanzaId) == e.Stanze.Contains(c.AStanzaId)) continue;
                yield return ($"La chiave della porta «{porta.Nome}» («{a.TrovaEntita(porta.ChiaveId)!.Nome}») non si può raggiungere senza aprire prima la porta: " +
                              (a.Classica ? "il giocatore resterebbe bloccato." : "il giocatore potrà solo scassinarla o sfondarla."), c.Id);
            }
            else if (a.Classica && c.Bloccata && !tutte!.Stanze.Contains(c.AStanzaId) && tutte.Stanze.Contains(c.DaStanzaId)
                     && GeneratoreClassico.TutteLeReazioni(a).Any(x => x.R.ApreUscitaId == c.Id))
                yield return ($"L'uscita bloccata tra «{Stanza(c.DaStanzaId)}» e «{Stanza(c.AStanzaId)}» la apre una reazione a cui manca qualcosa " +
                              "che il giocatore non può ancora avere: resterebbe bloccato.", c.Id);
        }
        foreach (var x in a.TutteLeEntita())
        {
            var (chiusa, chiave) = Serratura(x);
            if (!chiusa || !Esiste(chiave)) continue;
            var e = tutte ?? new Esplorazione(a, inizio, id => id == x.Id);
            if (e.Cose.Contains(x.Id) && !e.Cose.Contains(chiave!))
                yield return ($"La chiave di «{x.Nome}» («{a.TrovaEntita(chiave)!.Nome}») non si può raggiungere senza aprirlo prima: " +
                              (a.Classica ? "il giocatore non potrà mai aprirlo." : "il giocatore potrà solo scassinarlo."), x.Id);
        }
    }

    private static (bool Chiusa, string? Chiave) Serratura(Entita e) => e switch
    {
        Cosa c => (c.ChiusaAChiave, c.ChiaveId),
        Oggetto { Tipo: TipoOggetto.Forziere } o => (o.ChiusoAChiave, o.ChiaveId),
        _ => (false, null),
    };

    /// <summary>Tutto ciò che il giocatore può raggiungere; <c>vale</c> dice quali serrature (id di porta o contenitore) contano.</summary>
    private sealed class Esplorazione
    {
        public HashSet<string> Stanze { get; } = new();
        public HashSet<string> Cose { get; } = new();
        private readonly HashSet<string> _fatte = new();   // reazioni e argomenti
        private readonly Avventura _a;
        private readonly Func<string, bool> _vale;

        public Esplorazione(Avventura a, Stanza inizio, Func<string, bool> vale)
        {
            _a = a; _vale = vale;
            Stanze.Add(inizio.Id);
            var reazioni = a.Classica ? GeneratoreClassico.TutteLeReazioni(a).ToList() : new();
            int prima;
            do
            {
                prima = Stanze.Count + Cose.Count + _fatte.Count;
                foreach (var s in a.Stanze.Where(s => Stanze.Contains(s.Id)))
                    foreach (var e in s.Contenuto) Raggiungi(e, false);
                foreach (var c in a.Collegamenti.Where(Aperto))
                {
                    if (Stanze.Contains(c.DaStanzaId)) Stanze.Add(c.AStanzaId);
                    else if (!c.SoloAndata && Stanze.Contains(c.AStanzaId)) Stanze.Add(c.DaStanzaId);
                }
                foreach (var (chi, r) in reazioni.Where(x => !_fatte.Contains(x.R.Id)))
                {
                    if (!(chi is Stanza st ? Stanze.Contains(st.Id) : Cose.Contains(((Entita)chi).Id))) continue;
                    if (!Ho(r.ConId) || !Ho(r.RichiedeId) || r.DopoId != null && !_fatte.Contains(r.DopoId)) continue;
                    _fatte.Add(r.Id);
                    foreach (var id in new[] { r.FaApparireId, r.DaAlGiocatoreId })
                        if (_a.TrovaEntita(id) is { } nuova) Raggiungi(nuova, true);
                    if (_a.TrovaStanza(r.PortaInId) is { } arrivo) Stanze.Add(arrivo.Id);
                }
            } while (Stanze.Count + Cose.Count + _fatte.Count > prima);
        }

        private bool Ho(string? id) => id == null || Cose.Contains(id);

        private bool Aperto(Collegamento c) =>
            (c.Porta is not { ChiusaAChiave: true, ChiaveId: { } k } p || !_vale(p.Id) || Cose.Contains(k))
            && (!_a.Classica || !c.Bloccata || GeneratoreClassico.TutteLeReazioni(_a).Any(x => x.R.ApreUscitaId == c.Id && _fatte.Contains(x.R.Id)));

        private void Raggiungi(Entita e, bool comparsa)
        {
            if (e is Cosa { Assente: true } && !comparsa && !Cose.Contains(e.Id)) return;
            Cose.Add(e.Id);
            if (e is Persona p) foreach (var x in p.Argomenti) _fatte.Add(x.Id);
            if (e is Mostro m)
                foreach (var n in m.Dialogo.Where(n => n.Effetto == EffettoDialogo.DaOggetto && n.OggettoId != null)) Cose.Add(n.OggettoId!);
            var (chiusa, chiave) = Serratura(e);
            if (chiusa && chiave != null && _vale(e.Id) && !Cose.Contains(chiave)) return;
            foreach (var f in e.Figli()) Raggiungi(f, false);
        }
    }
}
