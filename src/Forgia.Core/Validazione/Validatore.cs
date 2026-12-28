using Forgia.Core.Modello;

namespace Forgia.Core.Validazione;

public enum Gravita { Errore, Avviso }

/// <summary>Un problema dell'avventura. ElementoId punta a stanza, collegamento o entità.</summary>
public sealed record Problema(Gravita Gravita, string Messaggio, string? ElementoId = null)
{
    public string Icona => Gravita == Gravita.Errore ? "✖" : "⚠";
}

/// <summary>Controlla l'avventura prima di generare il codice: gli errori impediscono la compilazione.</summary>
public static class Validatore
{
    /// <summary>I posti nell'ordine di iniziativa del motore (<c>INIT_MAX</c> in dnd_combat.h), tolto quello dell'eroe.</summary>
    public const int MassimoCombattenti = 31;

    /// <summary>Stanze, mostri e oggetti che fanno salire di livello.</summary>
    public static IEnumerable<string> TappeDiLivello(Avventura a) =>
        a.Stanze.Where(s => s.SaleDiLivello != LivelloStanza.Mai).Select(s => s.Id)
         .Concat(a.TutteLeEntita().Where(e => e is Mostro { SaleDiLivello: true } or Oggetto { SaleDiLivello: true }).Select(e => e.Id));

    public static List<Problema> Controlla(Avventura a)
    {
        var p = new List<Problema>();
        void Err(string m, string? id = null) => p.Add(new(Gravita.Errore, m, id));
        void Avv(string m, string? id = null) => p.Add(new(Gravita.Avviso, m, id));

        if (string.IsNullOrWhiteSpace(a.Titolo)) Err("L'avventura non ha un titolo.");
        if (a.Stanze.Count == 0) { Err("L'avventura non ha nessuna stanza."); return p; }
        var inizio = a.TrovaStanza(a.StanzaInizialeId);
        if (inizio == null) Err("Scegli la stanza da cui parte l'avventura (tasto destro su una stanza → Stanza iniziale).");

        foreach (var s in a.Stanze)
        {
            if (string.IsNullOrWhiteSpace(s.Nome)) Err("Una stanza non ha nome.", s.Id);
            if (string.IsNullOrWhiteSpace(s.Descrizione)) Avv($"La stanza «{s.Nome}» non ha una descrizione.", s.Id);

            foreach (var g in a.UsciteDi(s).GroupBy(c => Avventura.DirezioneDa(c, s)).Where(g => g.Count() > 1))
                Err($"La stanza «{s.Nome}» ha più uscite verso {g.Key.Nome()}.", s.Id);

            foreach (var t in s.Contenuto.OfType<Trappola>())
                if (!a.UsciteDi(s).Any(c => Avventura.DirezioneDa(c, s) == t.Direzione))
                    Err($"La trappola «{t.Nome}» protegge l'uscita {t.Direzione.Nome()}, ma «{s.Nome}» non ha un'uscita in quella direzione.", t.Id);

            if (s.Contenuto.OfType<Trappola>().GroupBy(t => t.Direzione).Any(g => g.Count() > 1))
                Err($"La stanza «{s.Nome}» ha due trappole sulla stessa uscita.", s.Id);
        }

        var soglie = a.SoglieTraguardi;
        if (a.Classica) { } else
        if (a.Avanzamento == Avanzamento.Traguardi)
        {
            if (soglie[0] < 1 || soglie.Zip(soglie.Skip(1)).Any(x => x.Second <= x.First))
                Err("Le soglie dei traguardi per i livelli devono crescere (per esempio 2, 4, 7, 10, 13).");
            int disponibili = a.Stanze.Sum(s => s.Traguardi) + a.Stanze.Sum(s => s.Contenuto.OfType<Trappola>().Count());
            if (disponibili < soglie[0] && !TappeDiLivello(a).Any())
                Avv($"Nell'avventura ci sono al massimo {disponibili} traguardi: l'eroe non arriverà mai al 2° livello ({soglie[0]} traguardi).");
        }
        if (!a.Classica && a.Avanzamento == Avanzamento.Tappe && !TappeDiLivello(a).Any())
            Avv("L'avanzamento è «a tappe» ma nessuna stanza, mostro o oggetto fa salire di livello: l'eroe resterà al livello iniziale.");
        if (!a.Classica && a.Avanzamento == Avanzamento.Fisso && TappeDiLivello(a).Any())
            Avv("Il livello è fisso: le tappe «sale di livello» impostate su stanze, mostri o oggetti non avranno effetto.");

        // Elementi avanzati
        var mostri = a.TutteLeEntita().OfType<Mostro>().ToList();
        var apertiDaDialogo = mostri.SelectMany(m => m.Dialogo)
            .Where(n => n.Effetto == EffettoDialogo.AprePassaggio && n.OggettoId != null).Select(n => n.OggettoId!).ToHashSet();
        foreach (var s in a.Stanze)
        {
            var mecc = s.Contenuto.OfType<Oggetto>().Where(o => o.Tipo == TipoOggetto.Meccanismo).ToList();
            if (mecc.Count > 0)
            {
                if (!mecc.Select(m => m.Ordine).OrderBy(x => x).SequenceEqual(Enumerable.Range(1, mecc.Count)))
                    Err($"I meccanismi di «{s.Nome}» devono avere gli ordini 1, 2, 3... senza buchi né doppioni.", s.Id);
                if (s.EnigmaUscitaId == null) Avv($"«{s.Nome}» ha un enigma ma non hai scelto quale uscita si apre risolvendolo.", s.Id);
            }
            if (s.EnigmaUscitaId != null && !a.UsciteDi(s).Any(c => c.Id == s.EnigmaUscitaId))
                Err($"L'uscita che l'enigma di «{s.Nome}» dovrebbe aprire non esiste più.", s.Id);
            if (s.EnigmaUscitaId != null && mecc.Count == 0 && !apertiDaDialogo.Contains(s.Id))
                Err($"In «{s.Nome}» c'è un'uscita bloccata da un enigma, ma nessun meccanismo per risolverlo: il giocatore resterebbe bloccato.", s.Id);
            var reali = a.UsciteDi(s).Select(c => Avventura.DirezioneDa(c, s)).ToHashSet();
            foreach (var riga in (s.UsciteBloccate ?? "").Split('\n').Where(r => r.Trim().Length > 0))
                if (!Generazione.GeneratoreInform.UsciteBloccate(new Stanza { UsciteBloccate = riga }).Any())
                    Avv($"In «{s.Nome}» la riga «{riga.Trim()}» delle uscite bloccate non è nella forma «direzione: messaggio».", s.Id);
            foreach (var (dir, _) in Generazione.GeneratoreInform.UsciteBloccate(s))
                if (reali.Contains(dir)) Avv($"In «{s.Nome}» l'uscita {dir.Nome()} esiste davvero: il messaggio di uscita bloccata non verrà usato.", s.Id);
            if (s.UscitaSorvegliata is { } sorv && !reali.Contains(sorv))
                Err($"«{s.Nome}» sorveglia l'uscita {sorv.Nome()}, che non esiste.", s.Id);
        }
        foreach (var o in a.TutteLeEntita().OfType<Oggetto>())
        {
            if (o.Scheda is { } sm && Oggetto.PuoAvereScheda(o.Tipo))
            {
                if (sm.Effetto == EffettoMagico.Incantesimo && Catalogo.SchedeOggetti.Incantesimo(sm.Incantesimo) == null)
                    Err($"«{o.Nome}» lancia un incantesimo, ma non hai scelto quale (sezione «Quando si usa»).", o.Id);
                if (sm.Effetto is EffettoMagico.Danno or EffettoMagico.DannoATutti or EffettoMagico.Cura or EffettoMagico.PuntiFeritaTemporanei && sm.Dadi <= 0 && sm.Piu <= 0)
                    Err($"«{o.Nome}» ha un effetto senza dadi: scrivi quanti ne tira.", o.Id);
                if (o.Tipo == TipoOggetto.Meraviglioso && sm.Rarita != Rarita.Speciale && string.IsNullOrWhiteSpace(Catalogo.SchedeOggetti.Testo(o)))
                    Avv($"«{o.Nome}» è magico ma non fa niente: scegli un bonus, un effetto o scrivi il testo della scheda.", o.Id);
                if (sm.Effetto == EffettoMagico.FinoAlRiposo && !sm.SiConsuma)
                    Avv($"«{o.Nome}» dà bonus fino al riposo ma non si consuma: il gioco lo fa sparire lo stesso dopo l'uso.", o.Id);
            }
            if (o.Tipo == TipoOggetto.Fulcro && o.FulcroLegatoId != null && a.TrovaEntita(o.FulcroLegatoId) is not Mostro)
                Err($"Il mostro legato a «{o.Nome}» non esiste più.", o.Id);
            if (o.ProvaAzione != AzioneProva.Nessuna && o.ProvaPremioId != null && !o.Contenuto.Any(x => x.Id == o.ProvaPremioId))
                Err($"Il premio della prova di «{o.Nome}» deve essere un oggetto messo dentro «{o.Nome}» (tasto destro → Metti dentro).", o.Id);
            if (o.CustoditoDaId != null && a.TrovaEntita(o.CustoditoDaId) is not Mostro)
                Err($"Il mostro che custodisce «{o.Nome}» non esiste più.", o.Id);
        }
        foreach (var s in a.Stanze)
            if (Editor.SfidaStanza.Di(s, a) is { } sfida && sfida.Creature.Count > MassimoCombattenti)
                Avv($"In «{s.Nome}» possono combattere {sfida.Creature.Count} creature: nell'ordine di iniziativa ce ne stanno {MassimoCombattenti}, le altre non agiranno.", s.Id);
        foreach (var m in mostri)
        {
            foreach (var id in m.EvocaIds)
                if (a.TrovaEntita(id) is not Mostro { InRiserva: true })
                    Err(a.TrovaEntita(id) is Mostro ev ? $"«{m.Nome}» evoca «{ev.Nome}», che non è «in riserva»." : $"«{m.Nome}» evoca un mostro che non esiste più.", m.Id);
            if (m.InRiserva && !mostri.Any(x => x.EvocaIds.Contains(m.Id)))
                Avv($"«{m.Nome}» è in riserva ma nessun mostro lo evoca: non comparirà mai.", m.Id);
            if (m.EvocaFulcroId != null && a.TrovaEntita(m.EvocaFulcroId) is not Oggetto { Tipo: TipoOggetto.Fulcro })
                Err($"Il fulcro da cui dipende l'evocazione di «{m.Nome}» non esiste più.", m.Id);
        }

        foreach (var c in a.Collegamenti)
        {
            if (a.TrovaStanza(c.DaStanzaId) == null || a.TrovaStanza(c.AStanzaId) == null) { Err("Un collegamento punta a una stanza che non esiste più.", c.Id); continue; }
            if (c.DaStanzaId == c.AStanzaId) Err("Un collegamento porta dalla stanza a se stessa.", c.Id);
            if (c.Porta is { } porta)
            {
                if (string.IsNullOrWhiteSpace(porta.Nome)) Err("Una porta non ha nome.", c.Id);
                if (porta.ChiaveId != null && (a.Classica ? a.TrovaEntita(porta.ChiaveId) is not Cosa : a.TrovaEntita(porta.ChiaveId) is not Oggetto { Tipo: TipoOggetto.Chiave }))
                    Err($"La chiave della porta «{porta.Nome}» non esiste più.", c.Id);
                if (a.Classica && porta.ChiusaAChiave && porta.ChiaveId == null)
                    Avv($"La porta «{porta.Nome}» è chiusa a chiave ma non ha una chiave: non si potrà mai aprire.", c.Id);
                else if (porta.ChiusaAChiave && porta.ChiaveId == null)
                    Avv($"La porta «{porta.Nome}» è chiusa a chiave ma non ha una chiave: si potrà solo scassinare o sfondare.", c.Id);
            }
        }

        foreach (var e in a.TutteLeEntita())
        {
            if (string.IsNullOrWhiteSpace(e.Nome)) Err($"C'è un elemento ({e.Categoria}) senza nome.", e.Id);
            else if (Generazione.TestoInform.ParoleDizionario(e.Nome, e.Sinonimi).Count == 0)
                Err($"«{e.Nome}»: il giocatore non avrebbe parole per indicarlo. Aggiungi un sinonimo.", e.Id);

            if (e is Oggetto { Tipo: TipoOggetto.Forziere } f && f.ChiaveId != null && a.TrovaEntita(f.ChiaveId) == null)
                Err($"La chiave del forziere «{f.Nome}» non esiste più.", f.Id);
            if (e is Mostro m)
            {
                if (m.PuntiFerita <= 0) Err($"«{m.Nome}» deve avere almeno 1 punto ferita.", m.Id);
                // In una stanza con più guardinghi parla il primo che ha un saluto: basta che uno ce l'abbia
                if (m.Comportamento == Comportamento.Guardingo && string.IsNullOrWhiteSpace(m.Saluto)
                    && !(a.Stanze.FirstOrDefault(s => s.Contenuto.Contains(m))?.Contenuto.OfType<Mostro>()
                          .Any(x => x.Comportamento == Comportamento.Guardingo && !string.IsNullOrWhiteSpace(x.Saluto)) ?? false))
                    Avv($"«{m.Nome}» è guardingo: scrivi cosa dice quando ti vede (Saluto).", m.Id);
            }
        }

        foreach (var (m, id) in TestiDiPartenza.Controlla(a)) Avv(m, id);

        // Vittoria
        var v = a.Vittoria;
        if (a.Classica) Classica(a, Err, Avv);
        else switch (v.Tipo)
        {
            case TipoVittoria.RaggiungereStanza:
                if (a.TrovaStanza(v.BersaglioId) is not { } sv) Err("Scegli la stanza da raggiungere per vincere (Avventura → Vittoria).");
                else if (sv.Id == a.StanzaInizialeId) Err("La stanza della vittoria non può essere quella di partenza.");
                break;
            case TipoVittoria.PrendereOggetto:
                if (a.TrovaEntita(v.BersaglioId) is not Oggetto ov) Err("Scegli l'oggetto da prendere per vincere (Avventura → Vittoria).");
                else if (ov.Tipo is TipoOggetto.Monete or TipoOggetto.Scenario or TipoOggetto.Forziere)
                    Err($"«{ov.Nome}» non si può prendere: scegli un altro oggetto per la vittoria.", ov.Id);
                break;
            case TipoVittoria.SconfiggereMostro:
                if (a.TrovaEntita(v.BersaglioId) is not Mostro mv) Err("Scegli il mostro da sconfiggere per vincere (Avventura → Vittoria).");
                else if (mv.Comportamento == Comportamento.Pacifico)
                    Avv($"«{mv.Nome}» è pacifico: il giocatore dovrà provocarlo per poterlo sconfiggere.", mv.Id);
                break;
        }

        // Dialoghi
        foreach (var m in mostri.Where(m => m.Dialogo.Count > 0))
        {
            var ids = m.Dialogo.Select(n => n.Id).ToHashSet();
            if (m.Comportamento is Comportamento.Ostile or Comportamento.Dormiente)
                Avv($"«{m.Nome}» ha un dialogo ma è {(m.Comportamento == Comportamento.Ostile ? "ostile" : "dormiente")}: si potrà parlarci solo se lo rendi pacifico o guardingo.", m.Id);
            if (m.Dialogo[0].Risposte.Count == 0 && m.Dialogo[0].Effetto != EffettoDialogo.Fine)
                Avv($"La prima battuta di «{m.Nome}» non ha risposte: il giocatore potrà solo congedarsi.", m.Id);
            var raggiunti = new HashSet<string> { m.Dialogo[0].Id };
            foreach (var n in m.Dialogo)
            {
                if (string.IsNullOrWhiteSpace(n.Testo)) Avv($"Nel dialogo di «{m.Nome}» c'è una battuta senza testo.", m.Id);
                switch (n.Effetto)
                {
                    case EffettoDialogo.DaOggetto or EffettoDialogo.PrendeOggetto:
                        if (n.OggettoId == null || a.TrovaEntita(n.OggettoId) is not Oggetto og)
                            Err($"Nel dialogo di «{m.Nome}» una battuta dà o prende un oggetto, ma non hai scelto quale.", m.Id);
                        else if (n.Effetto == EffettoDialogo.DaOggetto && !m.Bottino.Contains(og))
                            Avv($"«{og.Nome}» viene consegnato da «{m.Nome}» ma non è nel suo bottino: verrà preso da dove si trova.", m.Id);
                        break;
                    case EffettoDialogo.AprePassaggio:
                        if (n.OggettoId == null || a.TrovaStanza(n.OggettoId) is not { } st)
                            Err($"Nel dialogo di «{m.Nome}» una battuta apre un passaggio, ma non hai scelto in quale stanza.", m.Id);
                        else if (st.EnigmaUscitaId == null)
                            Err($"Il dialogo di «{m.Nome}» apre il passaggio di «{st.Nome}», ma in quella stanza non hai scelto l'uscita dell'enigma.", m.Id);
                        break;
                    case EffettoDialogo.DaMonete or EffettoDialogo.Traguardi when n.Quantita <= 0:
                        Avv($"Nel dialogo di «{m.Nome}» una battuta dà monete o traguardi ma la quantità è 0.", m.Id);
                        break;
                }
                foreach (var r in n.Risposte)
                {
                    if (string.IsNullOrWhiteSpace(r.Testo)) Avv($"Nel dialogo di «{m.Nome}» c'è una risposta senza testo.", m.Id);
                    foreach (var dest in new[] { r.SuccessoId, r.FallimentoId })
                        if (dest != null && !ids.Contains(dest)) Err($"Nel dialogo di «{m.Nome}» una risposta porta a una battuta che non esiste più.", m.Id);
                        else if (dest != null) raggiunti.Add(dest);
                    if (r.RichiedeId != null && a.TrovaEntita(r.RichiedeId) is not Oggetto)
                        Err($"Nel dialogo di «{m.Nome}» una risposta richiede un oggetto che non esiste più.", m.Id);
                }
            }
            foreach (var n in m.Dialogo.Where(n => !raggiunti.Contains(n.Id)))
                Avv($"Nel dialogo di «{m.Nome}» la battuta «{Breve(n.Testo)}» non è raggiungibile da nessuna risposta.", m.Id);
        }

        // Dettagli della scena
        foreach (var s in a.Stanze)
            foreach (var d in s.Dettagli.Where(d => string.IsNullOrWhiteSpace(d.Parole)))
                Avv($"In «{s.Nome}» c'è un dettaglio della scena senza parole: il giocatore non potrà nominarlo.", s.Id);

        // Raggiungibilità
        if (inizio != null)
        {
            var visti = new HashSet<string> { inizio.Id };
            var coda = new Queue<Stanza>(new[] { inizio });
            void Visita(string? id) { if (id != null && a.TrovaStanza(id) is { } st && visti.Add(id)) coda.Enqueue(st); }
            // avventure classiche: una reazione può portare il giocatore in un'altra stanza (salire su un verme, cadere in un pozzo);
            // quelle delle cose che si portano dietro possono avvenire ovunque
            var reazioni = a.Classica ? Generazione.GeneratoreClassico.TutteLeReazioni(a).Where(x => x.R.PortaInId != null).ToList() : new();
            foreach (var (_, r) in reazioni.Where(x => x.Proprietario is Cosa { Fissa: false, Scenario: false }))
                Visita(r.PortaInId);
            while (coda.Count > 0)
            {
                var s = coda.Dequeue();
                foreach (var c in a.Collegamenti.Where(c => c.DaStanzaId == s.Id || (!c.SoloAndata && c.AStanzaId == s.Id)))
                    Visita(Avventura.AltroCapo(c, s));
                var qui = s.Contenuto.SelectMany(e => e.ConDiscendenti()).Cast<object>().Append(s).ToHashSet();
                foreach (var (_, r) in reazioni.Where(x => qui.Contains(x.Proprietario)))
                    Visita(r.PortaInId);
            }
            foreach (var s in a.Stanze.Where(s => !visti.Contains(s.Id)))
                Avv($"La stanza «{s.Nome}» non è raggiungibile da quella iniziale.", s.Id);
            foreach (var (messaggio, id) in Serrature.Controlla(a, inizio)) Avv(messaggio, id);
        }
        return p;
    }

    /// <summary>I controlli propri delle avventure classiche: cose, personaggi, reazioni e vittoria.</summary>
    private static void Classica(Avventura a, Action<string, string?> Err, Action<string, string?> Avv)
    {
        foreach (var e in a.TutteLeEntita().Where(e => e is not (Cosa or Persona)))
            Err($"«{e.Nome}» ({e.Categoria}) appartiene alle avventure con le regole della quinta edizione: in un'avventura classica usa le cose e i personaggi.", e.Id);

        var cose = a.TutteLeEntita().OfType<Cosa>().ToList();
        var reazioni = Generazione.GeneratoreClassico.TutteLeReazioni(a).ToList();
        var idReazioni = reazioni.Select(x => x.R.Id).Concat(a.TutteLeEntita().OfType<Persona>().SelectMany(p => p.Argomenti).Select(x => x.Id)).ToHashSet();
        string Nome(object o) => o switch { Stanza s => s.Nome, Entita e => e.Nome, _ => "?" };
        string? IdDi(object o) => o switch { Stanza s => s.Id, Entita e => e.Id, _ => null };

        foreach (var c in cose)
        {
            if (c.ChiaveId != null && a.TrovaEntita(c.ChiaveId) is not Cosa) Err($"La chiave di «{c.Nome}» non esiste più.", c.Id);
            if (c.ChiusaAChiave && !c.Apribile) Err($"«{c.Nome}» è chiusa a chiave ma non si apre: spunta «Si apre e si chiude».", c.Id);
            if (c.ChiusaAChiave && c.ChiaveId == null && !reazioni.Any(x => x.Proprietario == c))
                Avv($"«{c.Nome}» è chiusa a chiave ma non ha una chiave: non si potrà mai aprire.", c.Id);
            if (c.Contenuto.Count > 0 && !c.PuoContenere)
                Err($"Dentro «{c.Nome}» ci sono delle cose, ma non è né un contenitore né un ripiano.", c.Id);
            if (c.Assente && !reazioni.Any(x => x.R.FaApparireId == c.Id || x.R.DaAlGiocatoreId == c.Id))
                Avv($"«{c.Nome}» all'inizio non è nel gioco e nessuna reazione la fa comparire.", c.Id);
        }
        foreach (var p in a.TutteLeEntita().OfType<Persona>())
            foreach (var x in p.Argomenti)
            {
                if (Generazione.TestoInform.ParoleDizionario(x.Parole.Replace(',', ' ')).Count == 0) Avv($"Un argomento di «{p.Nome}» non ha parole: il giocatore non potrà chiederglielo.", p.Id);
                else if (string.IsNullOrWhiteSpace(x.Risposta)) Avv($"L'argomento «{x.Parole}» di «{p.Nome}» non ha una risposta.", p.Id);
            }
        if (a.Stanze.Any(s => s.Buia) && !cose.Any(c => c.Luce))
            Avv("Ci sono stanze buie ma nessuna fonte di luce: il giocatore non vedrà niente.", null);

        foreach (var (prop, r) in reazioni)
        {
            var dove = $"«{Nome(prop)}» ({r.Azione.Nome()})";
            var id = IdDi(prop);
            if (r.Azione == AzioneReazione.Personalizzata)
            {
                var parole = Generazione.GeneratoreClassico.ParoleVerbo(r.Verbo);
                if (parole.Count == 0) Err($"La reazione a un comando nuovo di «{Nome(prop)}» non ha le parole del comando.", id);
                foreach (var w in parole.Where(VerbiLibreria.Parole.Contains))
                    Err($"«{w}» è già un comando di Forgia: nella reazione di «{Nome(prop)}» scegli l'azione corrispondente invece di un comando nuovo.", id);
                if (parole.Count > 0 && !parole.Any(w => SuggeritoNeiTesti(a, w, r.Id)))
                    Avv($"Il comando «{parole[0]}» di «{Nome(prop)}» non è suggerito in nessun testo: il giocatore difficilmente lo indovinerà. " +
                        "Fallo capire in una descrizione, in uno scritto da leggere o nella risposta di un personaggio" +
                        (prop is Cosa ? " (USA funziona comunque)." : "."), id);
            }
            if (r.Azione == AzioneReazione.Dire)
            {
                var frasi = Generazione.GeneratoreClassico.FrasiDire(r.Verbo);
                if (frasi.Count == 0) Err($"La reazione «dire una parola» di «{Nome(prop)}» non ha le parole da dire.", id);
                foreach (var f in frasi.Where(f => VerbiLibreria.Parole.Contains(f[0])))
                    Avv($"«{string.Join(' ', f)}» comincia con «{f[0]}», che è già un comando: il giocatore dovrà scrivere DI' {string.Join(' ', f).ToUpperInvariant()}.", id);
                if (frasi.Count > 0 && !frasi.SelectMany(f => f).Any(w => SuggeritoNeiTesti(a, w, r.Id)))
                    Avv($"La parola d'ordine «{string.Join(' ', frasi[0])}» di «{Nome(prop)}» non compare in nessun testo: il giocatore non potrà scoprirla. " +
                        "Mettila in uno scritto, in un dettaglio o nella risposta di un personaggio.", id);
            }
            foreach (var (rif, cosa) in new[] { (r.ConId, "l'altra cosa"), (r.RichiedeId, "la cosa richiesta"), (r.FaApparireId, "la cosa che compare"),
                                                (r.DaAlGiocatoreId, "la cosa data al giocatore"), (r.FaSparireId, "la cosa che sparisce") })
                if (rif != null && a.TrovaEntita(rif) == null) Err($"Nella reazione {dove} {cosa} non esiste più.", id);
            if (r.ConsumaCon && r.ConId == null && r.Azione.Uso() is UsoAzione.ConStrumento or UsoAzione.Ricevere or UsoAzione.APersonaggio)
                Avv($"La reazione {dove} fa sparire qualsiasi cosa il giocatore usi, anche una che gli serve: scegli quale.", id);
            if (r.PortaInId != null && a.TrovaStanza(r.PortaInId) == null) Err($"Nella reazione {dove} la stanza di arrivo non esiste più.", id);
            if (r.ApreUscitaId != null && a.Collegamenti.FirstOrDefault(c => c.Id == r.ApreUscitaId) is not { Bloccata: true })
                Err($"Nella reazione {dove} l'uscita da aprire non esiste più o non è bloccata.", id);
            if (r.DopoId != null && !idReazioni.Contains(r.DopoId)) Err($"Nella reazione {dove} la reazione che deve avvenire prima non esiste più.", id);
            if (r.DopoId == r.Id) Err($"La reazione {dove} non può dipendere da se stessa.", id);
            if (r.FaApparireId != null && a.TrovaEntita(r.FaApparireId) is Cosa { Assente: false } ca)
                Avv($"Nella reazione {dove} «{ca.Nome}» è già nel gioco: verrà spostata accanto al giocatore. Se deve comparire, spunta «All'inizio non c'è».", id);
            bool effetti = r.Punti > 0 || r.FaApparireId != null || r.DaAlGiocatoreId != null || r.FaSparireId != null || r.ApreUscitaId != null
                           || r.PortaInId != null || r.Fine != FineReazione.Nessuna;
            if (string.IsNullOrWhiteSpace(r.Testo) && !effetti) Avv($"La reazione {dove} non ha né un testo né un effetto.", id);
        }
        foreach (var chi in a.Stanze.Cast<object>().Concat(a.TutteLeEntita()))
            foreach (var t in Editor.ModuloClassico.TestiDopo(chi))
            {
                if (t.DopoId == null) Avv($"Un testo che cambia di «{Nome(chi)}» non dice dopo che cosa cambia: non comparirà mai.", IdDi(chi));
                else if (!idReazioni.Contains(t.DopoId)) Err($"Un testo che cambia di «{Nome(chi)}» dipende da una reazione che non esiste più.", IdDi(chi));
                else if (string.IsNullOrWhiteSpace(t.Descrizione) && (chi is Stanza || string.IsNullOrWhiteSpace(t.DescrizioneIniziale)))
                    Avv($"Un testo che cambia di «{Nome(chi)}» è vuoto.", IdDi(chi));
            }
        foreach (var c in a.Collegamenti.Where(c => c.Bloccata))
            if (!reazioni.Any(x => x.R.ApreUscitaId == c.Id))
                Avv($"L'uscita bloccata tra «{a.TrovaStanza(c.DaStanzaId)?.Nome}» e «{a.TrovaStanza(c.AStanzaId)?.Nome}» non la apre nessuna reazione.", c.Id);

        var v = a.Vittoria;
        switch (v.Tipo)
        {
            case TipoVittoria.RaggiungereStanza:
                if (a.TrovaStanza(v.BersaglioId) is not { } sv) Err("Scegli la stanza da raggiungere per vincere (Avventura → Vittoria).", null);
                else if (sv.Id == a.StanzaInizialeId) Err("La stanza della vittoria non può essere quella di partenza.", null);
                break;
            case TipoVittoria.PrendereOggetto:
                if (a.TrovaEntita(v.BersaglioId) is not Cosa cv) Err("Scegli la cosa da prendere per vincere (Avventura → Vittoria).", null);
                else if (cv.Fissa || cv.Scenario) Err($"«{cv.Nome}» non si può prendere: scegli un'altra cosa per la vittoria.", cv.Id);
                break;
            case TipoVittoria.PunteggioMassimo:
                if (Generazione.GeneratoreClassico.PunteggioMassimo(a) == 0) Err("Si vince con il punteggio massimo, ma nessuna cosa, stanza o reazione dà punti.", null);
                break;
            case TipoVittoria.DaUnaReazione:
                if (!reazioni.Any(x => x.R.Fine == FineReazione.Vittoria)) Err("La vittoria la decide una reazione, ma nessuna reazione fa vincere: il giocatore non potrà mai finire l'avventura.", null);
                break;
            default:
                Err("In un'avventura classica si vince raggiungendo una stanza, prendendo una cosa, con il punteggio massimo o con una reazione.", null);
                break;
        }
    }

    private static string Breve(string t) => t.Length <= 40 ? t : t[..40] + "…";
    /// <summary>
    /// Il verbo di un comando nuovo (o una sua forma: «pianta» → «piantare», «piantalo») compare in qualche testo
    /// del gioco, esclusa la reazione stessa (che il giocatore legge solo dopo averlo indovinato)?
    /// </summary>
    private static bool SuggeritoNeiTesti(Avventura a, string verbo, string idReazione)
    {
        var radice = (verbo.Length >= 5 ? verbo[..^1] : verbo).ToLowerInvariant();
        using var doc = System.Text.Json.JsonDocument.Parse(Salvataggio.FileAvventura.Serializza(a));
        return Cerca(doc.RootElement, null);

        bool Cerca(System.Text.Json.JsonElement e, string? nome)
        {
            switch (e.ValueKind)
            {
                case System.Text.Json.JsonValueKind.Object:
                    if (e.TryGetProperty("Id", out var id) && id.ValueKind == System.Text.Json.JsonValueKind.String && id.GetString() == idReazione) return false;
                    foreach (var p in e.EnumerateObject())
                        if (p.Name is not ("Verbo" or "CodiceAggiuntivo" or "Id") && Cerca(p.Value, p.Name)) return true;
                    return false;
                case System.Text.Json.JsonValueKind.Array:
                    foreach (var x in e.EnumerateArray()) if (Cerca(x, nome)) return true;
                    return false;
                case System.Text.Json.JsonValueKind.String:
                    return System.Text.RegularExpressions.Regex.Split(e.GetString()!.ToLowerInvariant(), @"[^\p{L}\p{N}]+")
                        .Any(w => w.StartsWith(radice, StringComparison.Ordinal));
                default: return false;
            }
        }
    }
}
