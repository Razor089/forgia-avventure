using Forgia.Core.Catalogo;
using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>
/// Operazioni di modifica dell'avventura, comuni a tutte le interfacce (Windows WPF e Mac Avalonia).
/// Ogni operazione passa da <see cref="Documento.Modifica"/>, quindi si può annullare.
/// </summary>
public class Operazioni
{
    protected readonly Documento _doc;
    public Operazioni(Documento doc) => _doc = doc;
    protected Avventura A => _doc.Avventura;

    public Stanza NuovaStanza(double x, double y, string nome = "Nuova stanza")
    {
        var s = new Stanza { Nome = NomeLibero(nome), X = x, Y = y };
        _doc.Modifica(() =>
        {
            A.Stanze.Add(s);
            A.StanzaInizialeId ??= s.Id;
        });
        _doc.DaNominare = s;
        _doc.Selezione = s;
        return s;
    }

    /// <summary>Crea una stanza nella direzione indicata e la collega; la mette accanto a <paramref name="da"/>, o nel punto indicato della mappa.</summary>
    public Stanza NuovaStanzaVerso(Stanza da, Direzione d, (double X, double Y)? punto = null)
    {
        const double passo = 260;
        var (dx, dy) = d switch
        {
            Direzione.Nord => (0.0, -passo * 0.7), Direzione.Sud => (0.0, passo * 0.7),
            Direzione.Est => (passo, 0.0), Direzione.Ovest => (-passo, 0.0),
            Direzione.NordEst => (passo, -passo * 0.7), Direzione.NordOvest => (-passo, -passo * 0.7),
            Direzione.SudEst => (passo, passo * 0.7), Direzione.SudOvest => (-passo, passo * 0.7),
            Direzione.Su => (passo * 0.5, -passo * 0.9), _ => (passo * 0.5, passo * 0.9)
        };
        var s = new Stanza { Nome = NomeLibero("Nuova stanza"), X = punto?.X ?? da.X + dx, Y = punto?.Y ?? da.Y + dy };
        _doc.Modifica(() =>
        {
            A.Stanze.Add(s);
            A.Collegamenti.Add(new Collegamento { DaStanzaId = da.Id, AStanzaId = s.Id, Direzione = d });
        });
        _doc.DaNominare = s;
        _doc.Selezione = s;
        return s;
    }

    public Collegamento? Collega(Stanza da, Stanza verso, Direzione? scelta = null)
    {
        if (da == verso) return null;
        if (A.Collegamenti.Any(c => (c.DaStanzaId == da.Id && c.AStanzaId == verso.Id) || (c.DaStanzaId == verso.Id && c.AStanzaId == da.Id)))
            return null;
        var d = scelta ?? DirezioneLibera(da, verso);
        var c = new Collegamento { DaStanzaId = da.Id, AStanzaId = verso.Id, Direzione = d };
        _doc.Modifica(() => A.Collegamenti.Add(c));
        _doc.Selezione = c;
        return c;
    }

    /// <summary>La direzione suggerita dalla posizione dei blocchi; se è già usata, la più vicina libera.</summary>
    protected Direzione DirezioneLibera(Stanza da, Stanza verso) =>
        DirezioneLibera(A.UsciteDi(da).Select(c => Avventura.DirezioneDa(c, da))
            .Concat(A.UsciteDi(verso).Select(c => Avventura.DirezioneDa(c, verso).Opposta())).ToHashSet(), verso.X - da.X, verso.Y - da.Y);

    private static Direzione DirezioneLibera(HashSet<Direzione> usate, double dx, double dy)
    {
        var base_ = DirezioniUtil.DaVettore(dx, dy);
        Direzione[] giro = { Direzione.Nord, Direzione.NordEst, Direzione.Est, Direzione.SudEst, Direzione.Sud, Direzione.SudOvest, Direzione.Ovest, Direzione.NordOvest };
        int i = Array.IndexOf(giro, base_);
        foreach (var off in new[] { 0, 1, -1, 2, -2, 3, -3, 4 })
        {
            var d = giro[(i + off + 8) % 8];
            if (!usate.Contains(d)) return d;
        }
        return usate.Contains(Direzione.Su) ? Direzione.Giu : Direzione.Su;
    }

    /// <summary>Aggiunge un'entità a una stanza, a un forziere o all'equipaggiamento di un mostro.</summary>
    public void Aggiungi(object contenitore, Entita e)
    {
        _doc.Modifica(() => Inserisci(contenitore, e));
        _doc.DaNominare = NomeProvvisorio(e) ? e : null;
        _doc.Selezione = e;
    }

    /// <summary>Il nome di partenza è solo un esempio da cambiare? (non per i mostri, le armi e gli oggetti con un nome loro)</summary>
    public static bool NomeProvvisorio(Entita e) => e switch
    {
        Personaggio => true,
        Oggetto o => o.Tipo is TipoOggetto.Generico or TipoOggetto.Chiave or TipoOggetto.Forziere or TipoOggetto.Scenario or TipoOggetto.Meccanismo or TipoOggetto.Fulcro,
        Cosa or Persona => true,
        _ => false,
    };

    /// <summary>Sposta un elemento (con quello che contiene) in un'altra stanza.</summary>
    public void Sposta(Entita e, Stanza verso)
    {
        if (ReferenceEquals(A.Contenitore(e), verso)) return;
        _doc.Modifica(() => { A.RimuoviEntita(e); Inserisci(verso, e); });
        _doc.Selezione = e;
    }

    /// <summary>Tutte le direzioni per un'uscita da <paramref name="da"/> a <paramref name="verso"/>, sempre nello stesso ordine:
    /// quali sono libere e quale è suggerita dalla posizione dei blocchi.</summary>
    public IReadOnlyList<(Direzione Direzione, bool Libera, bool Suggerita)> DirezioniPerCollegare(Stanza da, Stanza verso)
    {
        var usate = A.UsciteDi(da).Select(c => Avventura.DirezioneDa(c, da))
            .Concat(A.UsciteDi(verso).Select(c => Avventura.DirezioneDa(c, verso).Opposta())).ToHashSet();
        var suggerita = DirezioneLibera(da, verso);
        return DirezioniUtil.Tutte.Select(d => (d, !usate.Contains(d), d == suggerita && !usate.Contains(d))).ToList();
    }

    /// <summary>Tutte le direzioni per una stanza nuova collegata a <paramref name="da"/>, sempre nello stesso ordine: quali sono libere.</summary>
    public IReadOnlyList<(Direzione Direzione, bool Libera)> DirezioniPerNuova(Stanza da)
    {
        var usate = A.UsciteDi(da).Select(c => Avventura.DirezioneDa(c, da)).ToHashSet();
        return DirezioniUtil.Tutte.Select(d => (d, !usate.Contains(d))).ToList();
    }

    /// <summary>Le stesse direzioni, con quella suggerita dal punto della mappa in cui nascerà la stanza.</summary>
    public IReadOnlyList<(Direzione Direzione, bool Libera, bool Suggerita)> DirezioniPerNuova(Stanza da, (double X, double Y) punto)
    {
        var usate = A.UsciteDi(da).Select(c => Avventura.DirezioneDa(c, da)).ToHashSet();
        var suggerita = DirezioneLibera(usate, punto.X - da.X, punto.Y - da.Y);
        return DirezioniUtil.Tutte.Select(d => (d, !usate.Contains(d), d == suggerita && !usate.Contains(d))).ToList();
    }

    /// <summary>Già collegate (in un verso o nell'altro)?</summary>
    public bool Collegate(Stanza a, Stanza b) =>
        A.Collegamenti.Any(c => (c.DaStanzaId == a.Id && c.AStanzaId == b.Id) || (c.DaStanzaId == b.Id && c.AStanzaId == a.Id));

    /// <summary>
    /// Copia dell'avventura che comincia nella stanza indicata, per provarla da lì con GIOCA: l'originale non cambia.
    /// Quello che si raccoglie prima della stanza il giocatore non lo ha, a meno di indicarlo in <paramref name="prova"/>.
    /// </summary>
    public static Avventura CopiaDaStanza(Avventura a, Stanza s, OpzioniProva? prova = null)
    {
        var copia = Salvataggio.FileAvventura.Deserializza(Salvataggio.FileAvventura.Serializza(a));
        copia.StanzaInizialeId = s.Id;
        if (prova != null)
        {
            if (!copia.Classica) copia.LivelloIniziale = prova.Livello;
            copia.InTascaPerProva.AddRange(prova.Cose.Where(id => copia.TrovaEntita(id) != null));
        }
        return copia;
    }

    /// <summary>Il testo cercato compare nel nome, nei sinonimi o nel tipo? (minuscole, senza accenti)</summary>
    public static bool Corrisponde(string testo, string cercato)
    {
        if (string.IsNullOrWhiteSpace(cercato)) return true;
        var t = SenzaAccenti(testo);
        return SenzaAccenti(cercato).Split(' ', StringSplitOptions.RemoveEmptyEntries).All(t.Contains);
    }

    private static string SenzaAccenti(string s)
    {
        var d = s.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
        return new string(d.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray());
    }

    private void Inserisci(object contenitore, Entita e)
    {
        e.MappaX = e.MappaY = null; // in un'altra stanza (o accanto all'originale) il segnalino cerca un posto suo
        {
            switch (contenitore)
            {
                case Stanza s: s.Contenuto.Add(e); s.Espansa = true; break;
                case Oggetto { Tipo: TipoOggetto.Forziere } f when e is Oggetto o: f.Contenuto.Add(o); break;
                // premio di una prova di abilità: resta nascosto finché il giocatore non riesce
                case Oggetto p when e is Oggetto o && p.ProvaAzione != AzioneProva.Nessuna: p.Contenuto.Add(o); p.ProvaPremioId ??= o.Id; break;
                case Mostro m when e is Oggetto o: m.Bottino.Add(o); break;
                case Cosa c when e is Cosa x: c.Contenuto.Add(x); break;
                case Persona p when e is Cosa x: p.Contenuto.Add(x); break;
            }
            if (e is Trappola t && contenitore is Stanza st)
            {
                var uscita = A.UsciteDi(st).Select(c => Avventura.DirezioneDa(c, st)).Cast<Direzione?>().FirstOrDefault();
                if (uscita != null) t.Direzione = uscita.Value;
            }
        }
    }

    /// <summary>
    /// Chiede conferma all'utente (testo della domanda → sì/no). Se c'è, prima di eliminare un elemento ancora usato
    /// altrove (una chiave richiamata da una porta, una stanza che contiene l'obiettivo…) l'interfaccia lo chiede.
    /// </summary>
    public Func<string, Task<bool>>? Conferma { get; set; }

    /// <summary>Chi richiama l'elemento o quello che contiene, da fuori di ciò che verrebbe eliminato.</summary>
    public IReadOnlyList<Riferimenti.Voce> UsiEsterni(object sel)
    {
        var via = new HashSet<object>(ReferenceEqualityComparer.Instance) { sel };
        if (sel is Stanza s)
        {
            foreach (var e in s.Contenuto.SelectMany(x => x.ConDiscendenti())) via.Add(e);
            foreach (var c in A.Collegamenti.Where(c => c.DaStanzaId == s.Id || c.AStanzaId == s.Id)) via.Add(c);
        }
        else if (sel is Entita en) foreach (var e in en.ConDiscendenti()) via.Add(e);
        return via.SelectMany(x => Riferimenti.Di(A, x))
            .Where(v => v.Elemento == null || !via.Contains(v.Elemento)).Distinct().ToList();
    }

    public async void Elimina(object? sel)
    {
        if (sel is not (Stanza or Collegamento or Entita)) return;
        if (Conferma != null && UsiEsterni(sel) is { Count: > 0 } usi)
        {
            var elenco = string.Join("\n", usi.Take(8).Select(u => $"• {VisitaModello.NomeElemento(A, u.Elemento)}: {u.Descrizione}"))
                         + (usi.Count > 8 ? $"\n• … e altri {usi.Count - 8}" : "");
            if (!await Conferma($"{VisitaModello.NomeElemento(A, sel)} è ancora usato da:\n\n{elenco}\n\nEliminandolo, quei campi resteranno vuoti. Vuoi eliminarlo lo stesso? (Si può sempre annullare.)"))
                return;
        }
        switch (sel)
        {
            case Stanza s: _doc.Modifica(() => A.RimuoviStanza(s)); break;
            case Collegamento c: _doc.Modifica(() => A.Collegamenti.Remove(c)); break;
            case Entita e: _doc.Modifica(() => A.RimuoviEntita(e)); break;
            default: return;
        }
        _doc.Selezione = null;
    }

    /// <summary>Quante copie si fanno al massimo in un colpo solo.</summary>
    public const int MassimoCopie = 20;

    /// <summary>Duplica l'elemento, anche più volte: le copie finiscono accanto all'originale e si annullano tutte insieme.</summary>
    public IReadOnlyList<Entita> Duplica(object? sel, int copie = 1)
    {
        if (sel is not Entita e || A.Contenitore(e) is not { } contenitore) return Array.Empty<Entita>();
        var nuove = Enumerable.Range(0, Math.Clamp(copie, 1, MassimoCopie)).Select(_ => Copia(e)).ToList();
        _doc.Modifica(() => { foreach (var x in nuove) Inserisci(contenitore, x); });
        _doc.Selezione = nuove[^1];
        return nuove;
    }

    /// <summary>Aggiunge altre copie di un mostro in riserva e le fa evocare a <paramref name="evocatore"/> (un negromante con cinque scheletri).</summary>
    public void AggiungiEvocati(Mostro evocatore, Mostro modello, int copie)
    {
        if (A.Contenitore(modello) is not { } contenitore) return;
        var nuove = Enumerable.Range(0, Math.Clamp(copie, 1, MassimoCopie)).Select(_ => (Mostro)Copia(modello)).ToList();
        _doc.Modifica(() =>
        {
            foreach (var x in nuove) { x.InRiserva = true; Inserisci(contenitore, x); }
            evocatore.EvocaIds = evocatore.EvocaIds.Append(modello.Id).Concat(nuove.Select(x => x.Id)).Distinct().ToList();
        });
        _doc.Selezione = evocatore;
    }

    private static Entita Copia(Entita e)
    {
        var json = System.Text.Json.JsonSerializer.Serialize<Entita>(e, OpzioniCopia);
        var copia = System.Text.Json.JsonSerializer.Deserialize<Entita>(json, OpzioniCopia)!;
        // reazioni e argomenti copiati: vecchio identificatore → nuovo, per aggiornare anche chi li richiama nella copia
        var nuovi = new Dictionary<string, string>();
        string Rinomina(string vecchio, string prefisso) => nuovi[vecchio] = NuovoId.Genera(prefisso);
        foreach (var x in copia.ConDiscendenti())
        {
            x.Id = NuovoId.Genera("en");
            // reazioni e argomenti copiati: nuovi identificatori, altrimenti condividerebbero lo stato «già successo»
            if (x is Cosa c) foreach (var r in c.Reazioni) r.Id = Rinomina(r.Id, "re");
            if (x is Persona p)
            {
                foreach (var r in p.Reazioni) r.Id = Rinomina(r.Id, "re");
                foreach (var g in p.Argomenti) g.Id = Rinomina(g.Id, "ar");
            }
        }
        foreach (var x in copia.ConDiscendenti())
        {
            var (reazioni, testi) = x switch { Cosa c => (c.Reazioni, c.TestiDopo), Persona p => (p.Reazioni, p.TestiDopo), _ => (new(), new()) };
            foreach (var r in reazioni) if (r.DopoId != null && nuovi.TryGetValue(r.DopoId, out var n)) r.DopoId = n;
            foreach (var t in testi) if (t.DopoId != null && nuovi.TryGetValue(t.DopoId, out var n)) t.DopoId = n;
        }
        return copia;
    }

    private static readonly System.Text.Json.JsonSerializerOptions OpzioniCopia = new()
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public void ImpostaIniziale(Stanza s) => _doc.Modifica(() => A.StanzaInizialeId = s.Id);

    public void ImpostaPorta(Collegamento c, bool presente) =>
        _doc.Modifica(() => c.Porta = presente ? new Porta() : null);

    protected string NomeLibero(string nome)
    {
        if (A.Stanze.All(s => s.Nome != nome)) return nome;
        for (int i = 2; ; i++) if (A.Stanze.All(s => s.Nome != $"{nome} {i}")) return $"{nome} {i}";
    }

    public static string Maiuscola(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];

    /// <summary>Crea l'elemento corrispondente a un codice della casella strumenti ("mostro:goblin", "oggetto:Pozione"...).</summary>
    public static Entita? CreaDaCodice(string codice)
    {
        var parti = codice.Split(':', 2);
        return parti[0] switch
        {
            "mostro" => CreaMostro(parti[1]),
            "personaggio" => CreaPersonaggio(parti[1]),
            "arma" => Catalogo.Catalogo.CreaArma(parti[1]),
            "armatura" => Catalogo.Catalogo.CreaArmatura(parti[1]),
            "magico" => Catalogo.OggettiMagici.Trova(parti[1])?.Crea(),
            "mio" => Oggetti?.Oggetti.FirstOrDefault(o => o.Id == parti[1]) is { } mio ? Catalogo.OggettiPersonali.Copia(mio) : null,
            "trappola" => Catalogo.Catalogo.CreaTrappola(),
            "oggetto" => Catalogo.Catalogo.CreaOggetto(Enum.Parse<TipoOggetto>(parti[1])),
            "cosa" => Catalogo.Catalogo.CreaCosa(Enum.Parse<TipoCosa>(parti[1])),
            "persona" => Catalogo.Catalogo.CreaPersona(),
            _ => null
        };
    }

    /// <summary>Il bestiario personale dell'utente (impostato dall'interfaccia all'avvio).</summary>
    public static Catalogo.BestiarioPersonale? Personale { get; set; }

    /// <summary>Tutti i modelli di mostro: prima quelli personali, poi l'SRD.</summary>
    public static IEnumerable<Catalogo.ModelloMostro> TuttiIMostri() =>
        (Personale?.Modelli() ?? Enumerable.Empty<Catalogo.ModelloMostro>()).Concat(Catalogo.Catalogo.Mostri);

    public static IEnumerable<Catalogo.ModelloMostro> CercaMostri(string testo) => TuttiIMostri().Where(m => m.Corrisponde(testo));

    public static Personaggio? CreaPersonaggio(string chiave)
    {
        var mod = TuttiIMostri().FirstOrDefault(m => m.Chiave == chiave);
        return mod == null ? null : Catalogo.Catalogo.CreaPersonaggio(mod);
    }

    /// <summary>Aggiunge al dialogo una battuta nuova (la prima diventa l'apertura).</summary>
    public static NodoDialogo NuovaBattuta(Mostro m, string testo = "")
    {
        var n = new NodoDialogo { Testo = testo };
        m.Dialogo.Add(n);
        return n;
    }

    /// <summary>Elimina una battuta e scollega le risposte che portavano a lei.</summary>
    public static void EliminaBattuta(Mostro m, NodoDialogo n)
    {
        m.Dialogo.Remove(n);
        foreach (var r in m.Dialogo.SelectMany(x => x.Risposte))
        {
            if (r.SuccessoId == n.Id) r.SuccessoId = null;
            if (r.FallimentoId == n.Id) r.FallimentoId = null;
        }
    }

    /// <summary>Un'etichetta breve per riconoscere una battuta negli elenchi.</summary>
    public static string Etichetta(Mostro m, NodoDialogo n)
    {
        int i = m.Dialogo.IndexOf(n) + 1;
        var t = (n.Testo ?? "").Replace('\n', ' ').Trim();
        if (t.Length > 48) t = t[..48] + "…";
        return $"{i}. {(t.Length == 0 ? "(battuta vuota)" : t)}";
    }

    public static Mostro? CreaMostro(string chiave)
    {
        var mod = TuttiIMostri().FirstOrDefault(m => m.Chiave == chiave);
        return mod == null ? null : Catalogo.Catalogo.CreaMostro(mod);
    }

    /// <summary>Gli oggetti inventati dall'utente, condivisi da tutte le avventure.</summary>
    public static Catalogo.OggettiPersonali? Oggetti { get; set; }

    /// <summary>Copia un oggetto dell'avventura tra «I miei oggetti».</summary>
    public static void SalvaTraIMieiOggetti(Oggetto o)
    {
        if (Oggetti == null) return;
        Oggetti.Oggetti.Add(Catalogo.OggettiPersonali.Copia(o));
        Oggetti.Salva();
        OggettiCambiati?.Invoke();
    }

    /// <summary>«I miei oggetti» sono cambiati: la casella strumenti si aggiorna.</summary>
    public static event Action? OggettiCambiati;

    /// <summary>Le carte che si possono stampare, per gruppi: gli oggetti dell'avventura (bottini compresi, senza doppioni), quelli dell'utente, il catalogo.</summary>
    public static IReadOnlyList<(string Gruppo, IReadOnlyList<Oggetto> Oggetti)> CarteDisponibili(Avventura a)
    {
        var g = new List<(string, IReadOnlyList<Oggetto>)>();
        void Gruppo(string nome, IEnumerable<Oggetto> oggetti) { var l = oggetti.Where(Mappe.Carte.Stampabile).ToList(); if (l.Count > 0) g.Add((nome, l)); }
        Gruppo("In questa avventura", a.TutteLeEntita().OfType<Oggetto>().GroupBy(o => (o.Nome.ToLowerInvariant(), o.Tipo)).Select(x => x.First())
            .OrderBy(o => o.Scheda == null).ThenBy(o => o.Nome));
        Gruppo("I miei oggetti", (Oggetti?.Oggetti ?? new()).OrderBy(o => o.Nome));
        foreach (var n in Catalogo.OggettiMagici.Gruppi) Gruppo(n, Catalogo.OggettiMagici.Tutti.Where(m => m.Gruppo == n).Select(m => m.Esempio));
        return g;
    }

    /// <summary>Le carte già spuntate all'apertura: quelle chieste, oppure gli oggetti dell'avventura che hanno una scheda.</summary>
    public static IEnumerable<Oggetto> CarteDaSpuntare(IReadOnlyList<(string Gruppo, IReadOnlyList<Oggetto> Oggetti)> gruppi, IEnumerable<Oggetto>? scelti)
    {
        if (scelti == null) return gruppi.Where(g => g.Gruppo == "In questa avventura").SelectMany(g => g.Oggetti).Where(o => o.Scheda != null);
        var tutti = gruppi.SelectMany(g => g.Oggetti).ToList();
        return scelti.Select(s => tutti.FirstOrDefault(o => o.Id == s.Id) ?? tutti.FirstOrDefault(o => o.Tipo == s.Tipo && string.Equals(o.Nome, s.Nome, StringComparison.OrdinalIgnoreCase))).OfType<Oggetto>();
    }

    /// <summary>Il medaglione (tema Classico) di un gruppo della casella strumenti.</summary>
    public static string Medaglione(string gruppo) => gruppo switch
    {
        "Armi magiche" => "Armi", "Armature e scudi" => "Armature",
        "Cose" or "I miei oggetti" => "Oggetti",
        _ => Catalogo.OggettiMagici.Gruppi.Contains(gruppo) ? "Oggetti" : gruppo,
    };

    /// <summary>I gruppi degli oggetti magici per la casella strumenti e i menu: prima quelli dell'utente, poi il catalogo.</summary>
    public static IReadOnlyList<(string Gruppo, (string Icona, string Nome, string Codice)[] Voci)> GruppiMagici()
    {
        var g = new List<(string, (string, string, string)[])>();
        if (Oggetti is { Oggetti.Count: > 0 } mie)
            g.Add(("I miei oggetti", mie.Oggetti.OrderBy(o => o.Nome).Select(o => ("★", Maiuscola(o.Nome), "mio:" + o.Id)).ToArray()));
        foreach (var n in Catalogo.OggettiMagici.Gruppi)
            g.Add((n, Catalogo.OggettiMagici.Tutti.Where(m => m.Gruppo == n).Select(m => ("✦", Maiuscola(m.Nome), "magico:" + m.Chiave)).ToArray()));
        return g;
    }

    /// <summary>Copia un mostro dell'avventura nel bestiario personale.</summary>
    public static void SalvaNelBestiario(Mostro m)
    {
        if (Personale == null) return;
        var c = Catalogo.BestiarioPersonale.Copia(m);
        c.Bottino.Clear();
        Personale.Mostri.Add(c);
        Personale.Salva();
    }

    /// <summary>Voci della casella strumenti: (simbolo, nome, codice) raggruppate. I mostri hanno una sezione con la ricerca.</summary>
    public static IReadOnlyList<(string Gruppo, bool Aperto, (string Icona, string Nome, string Codice)[] Voci)> CasellaStrumenti() => new[]
    {
        ("Struttura", true, new[] { ("▢", "Stanza", "stanza") }),
        ("Personaggi", true, Catalogo.Catalogo.ModelliPersonaggi.Select(m => ("☺", $"{Maiuscola(m.Nome)}  ·  GS {m.GradoSfidaTesto}", "personaggio:" + m.Chiave)).ToArray()),
        ("Oggetti", true, new[] { TipoOggetto.Generico, TipoOggetto.Meraviglioso, TipoOggetto.Pozione, TipoOggetto.Chiave, TipoOggetto.Monete, TipoOggetto.Forziere, TipoOggetto.Meccanismo, TipoOggetto.Fulcro,
                                  TipoOggetto.AcquaSanta, TipoOggetto.FuocoAlchimista, TipoOggetto.PiedeDiPorco, TipoOggetto.Scudo, TipoOggetto.Scenario }
            .Select(t => (Simboli.Simbolo(t), Simboli.NomeTipo(t), "oggetto:" + t)).Append(("⚠", "Trappola", "trappola")).ToArray()),
        ("Armi", false, Catalogo.Catalogo.Armi.Select(w => ("⚔", Maiuscola(w.Nome), "arma:" + w.Chiave)).ToArray()),
        ("Armature", false, Catalogo.Catalogo.Armature.Select(w => ("⛨", $"{Maiuscola(w.Nome)}  ·  CA {w.CaBase}", "armatura:" + w.Chiave)).ToArray()),
    };

    /// <summary>Casella strumenti delle avventure classiche: stanze, cose già impostate e personaggi.</summary>
    public static IReadOnlyList<(string Gruppo, bool Aperto, (string Icona, string Nome, string Codice)[] Voci)> CasellaStrumentiClassica() => new[]
    {
        ("Struttura", true, new[] { ("▢", "Stanza", "stanza") }),
        ("Personaggi", true, new[] { ("☺", "Personaggio", "persona") }),
        ("Cose", true, Enum.GetValues<TipoCosa>().Select(t => (Simboli.Simbolo(t), NomiCosa.Nome(t), "cosa:" + t)).ToArray()),
    };

    /// <summary>La casella strumenti adatta al tipo di avventura.</summary>
    public static IReadOnlyList<(string Gruppo, bool Aperto, (string Icona, string Nome, string Codice)[] Voci)> CasellaStrumenti(Avventura a) =>
        a.Classica ? CasellaStrumentiClassica() : CasellaStrumenti();

    /// <summary>Stanza che contiene (anche indirettamente) l'elemento selezionato.</summary>
    public Stanza? StanzaDi(object? sel) => sel switch
    {
        Stanza s => s,
        Entita e => A.Stanze.FirstOrDefault(s => s.Contenuto.SelectMany(x => x.ConDiscendenti()).Contains(e)),
        Collegamento c => A.TrovaStanza(c.DaStanzaId),
        _ => null
    };

    /// <summary>Aggiunge un arredo alla mappa da tavolo della stanza (gli arredi automatici diventano modificabili).</summary>
    public void AggiungiArredo(Stanza stanza, TipoArredo t, int x = -1, int y = -1)
    {
        var (l, a) = DimensioniArredo(t);
        AggiungiArredo(stanza, new Arredo { Tipo = t, Larghezza = l, Altezza = a }, x, y);
    }

    /// <summary>Aggiunge una copia dell'arredo (per esempio uno personalizzato) nel quadretto indicato, o al centro.</summary>
    public Arredo AggiungiArredo(Stanza stanza, Arredo modello, int x = -1, int y = -1)
    {
        var nuovo = modello.Copia();
        _doc.Modifica(() =>
        {
            FissaArredi(stanza);
            var p = Mappe.Pianta.Da(A, stanza, false);
            nuovo.X = x >= 0 && x < p.Larghezza ? x : (p.Larghezza - nuovo.Larghezza) / 2;
            nuovo.Y = y >= 0 && y < p.Altezza ? y : (p.Altezza - nuovo.Altezza) / 2;
            stanza.Arredi.Add(nuovo);
            Mappe.Pianta.TieniDentro(nuovo, p);
        });
        return nuovo;
    }

    /// <summary>Gli arredi automatici diventano arredi della stanza, modificabili. Da chiamare dentro una modifica già registrata.</summary>
    public void FissaArredi(Stanza stanza)
    {
        if (stanza.Arredi.Count > 0) return;
        var prima = Mappe.Pianta.Da(A, stanza, false);
        foreach (var g in Mappe.Pianta.GeneraArredi(A, stanza)) stanza.Arredi.Add(g);
        if (stanza.Arredi.Count == 0) return;
        // la stanza automatica si allarga per far posto agli arredi: senza fissarla, ora si restringerebbe lasciandoli fuori
        var dopo = Mappe.Pianta.Da(A, stanza, false);
        if (dopo.Larghezza != prima.Larghezza) stanza.LarghezzaMappa = prima.Larghezza;
        if (dopo.Altezza != prima.Altezza) stanza.AltezzaMappa = prima.Altezza;
    }

    /// <summary>L'arredo della stanza che corrisponde a quello visto sulla mappa (che può essere ancora automatico).</summary>
    public Arredo? ArredoModificabile(Stanza stanza, Arredo a)
    {
        // a è quello disegnato sulla mappa, che è sempre una copia
        FissaArredi(stanza);
        return stanza.Arredi.FirstOrDefault(g => ReferenceEquals(g, a)) ?? stanza.Arredi.LastOrDefault(g => g.Tipo == a.Tipo && g.X == a.X && g.Y == a.Y);
    }

    /// <summary>Cambia un arredo in un solo passo annullabile, tenendolo dentro la stanza.</summary>
    public void ModificaArredo(Stanza stanza, Arredo a, Action<Arredo> azione) => _doc.Modifica(() =>
    {
        if (ArredoModificabile(stanza, a) is not { } vero) return;
        azione(vero);
        Mappe.Pianta.TieniDentro(vero, Mappe.Pianta.Da(A, stanza, false));
    });

    public void TogliArredo(Stanza stanza, Arredo a) => _doc.Modifica(() =>
    {
        if (ArredoModificabile(stanza, a) is { } vero) stanza.Arredi.Remove(vero);
    });

    /// <summary>Duplica un arredo nel posto libero più vicino.</summary>
    public Arredo? DuplicaArredo(Stanza stanza, Arredo a)
    {
        Arredo? copia = null;
        _doc.Modifica(() =>
        {
            if (ArredoModificabile(stanza, a) is not { } vero) return;
            var p = Mappe.Pianta.Da(A, stanza, false);
            bool Libero(int x, int y) => !stanza.Arredi.Any(o => (o.Tipo != TipoArredo.Tappeto || vero.Tipo == TipoArredo.Tappeto)
                && x < o.X + o.Larghezza && o.X < x + vero.Larghezza && y < o.Y + o.Altezza && o.Y < y + vero.Altezza);
            var posti = from y in Enumerable.Range(0, Math.Max(1, p.Altezza - vero.Altezza + 1))
                        from x in Enumerable.Range(0, Math.Max(1, p.Larghezza - vero.Larghezza + 1))
                        where Libero(x, y)
                        let dx = x - vero.X let dy = y - vero.Y
                        // non subito sotto o sopra, se c'è un'etichetta: la coprirebbe
                        orderby vero.Etichetta.Length > 0 && Math.Abs(dx) < vero.Larghezza && Math.Abs(dy) <= vero.Altezza, dx * dx + dy * dy, dy != 0, dx < 0 || dy < 0
                        select ((int X, int Y)?)(x, y);
            var posto = posti.FirstOrDefault() ?? (vero.X + 1, vero.Y + 1); // stanza piena: sopra, un po' spostato
            copia = vero.Copia();
            (copia.X, copia.Y) = posto;
            stanza.Arredi.Add(copia);
            Mappe.Pianta.TieniDentro(copia, p);
        });
        return copia;
    }

    /// <summary>I segnalini di mostri e oggetti restano nel quadretto in cui si vedono ora. Da chiamare dentro una modifica già registrata.</summary>
    public void FissaSegnalini(Stanza stanza)
    {
        foreach (var s in Mappe.Pianta.Da(A, stanza).Segnalini) { s.Elemento.MappaX = s.X; s.Elemento.MappaY = s.Y; }
    }

    /// <summary>I segnalini tornano dove li mette Forgia: tutti quelli della stanza, o uno solo.</summary>
    public void LiberaSegnalini(Stanza stanza, Entita? solo = null) => _doc.Modifica(() =>
    {
        foreach (var e in stanza.Contenuto.Where(e => solo == null || e == solo)) e.MappaX = e.MappaY = null;
    });

    /// <summary>Gli arredi personalizzati già usati nell'avventura, uno per aspetto: si riusano dal menu «Aggiungi arredo».</summary>
    public List<Arredo> ArrediPersonalizzati() => A.Stanze.SelectMany(s => s.Arredi).Where(a => a.Tipo == TipoArredo.Personalizzato)
        .DistinctBy(a => (a.Nome, a.Sigla, a.Forma, a.Tinta)).OrderBy(a => a.NomeVisibile, StringComparer.CurrentCultureIgnoreCase).ToList();

    public static (int L, int A) DimensioniArredo(TipoArredo t) => t switch
    {
        TipoArredo.Tavolo or TipoArredo.Panca or TipoArredo.Libreria or TipoArredo.Armadio or TipoArredo.Altare
            or TipoArredo.Camino or TipoArredo.Rastrelliera => (2, 1),
        TipoArredo.Letto or TipoArredo.Branda or TipoArredo.Sarcofago or TipoArredo.Bara or TipoArredo.Scale => (1, 2),
        TipoArredo.Fontana or TipoArredo.Acqua or TipoArredo.Albero or TipoArredo.Gabbia or TipoArredo.Ragnatela or TipoArredo.Tenda => (2, 2),
        TipoArredo.Tappeto => (3, 2),
        TipoArredo.Carro => (2, 3),
        _ => (1, 1)
    };
}

/// <summary>Simboli, nomi e colori delle categorie, comuni alle interfacce.</summary>
public static class Simboli
{
    public static string Simbolo(Entita e) => e switch
    {
        Personaggio => "☺", Mostro => "☠", Trappola => "⚠", Oggetto o => Simbolo(o.Tipo), Persona => "☺", Cosa c => Simbolo(c.Tipo), _ => "◆"
    };

    public static string Simbolo(TipoCosa t) => t switch
    {
        TipoCosa.Contenitore => "▣", TipoCosa.Ripiano => "▭", TipoCosa.Chiave => "⚷", TipoCosa.Luce => "☀", TipoCosa.Indumento => "♔",
        TipoCosa.Cibo => "♣", TipoCosa.Bevanda => "⚱", TipoCosa.Scritto => "✉", TipoCosa.Mobile => "⌸", TipoCosa.Scenario => "⌂", _ => "◆"
    };

    public static string Simbolo(TipoOggetto t) => t switch
    {
        TipoOggetto.Arma => "⚔", TipoOggetto.Armatura => "⛨", TipoOggetto.Pozione => "⚗", TipoOggetto.Chiave => "⚷",
        TipoOggetto.Monete => "⛀", TipoOggetto.AcquaSanta => "✚", TipoOggetto.FuocoAlchimista => "♨",
        TipoOggetto.Forziere => "▣", TipoOggetto.Scenario => "⌂", TipoOggetto.Meccanismo => "⚙", TipoOggetto.Fulcro => "✶", TipoOggetto.PiedeDiPorco => "⚒", TipoOggetto.Scudo => "⛉", TipoOggetto.Meraviglioso => "✦", _ => "◆"
    };

    public static string NomeTipo(TipoOggetto t) => t switch
    {
        TipoOggetto.Generico => "Oggetto", TipoOggetto.Pozione => "Pozione di guarigione", TipoOggetto.Chiave => "Chiave",
        TipoOggetto.Monete => "Monete d'oro", TipoOggetto.AcquaSanta => "Acqua santa", TipoOggetto.FuocoAlchimista => "Fuoco dell'alchimista",
        TipoOggetto.Forziere => "Forziere", TipoOggetto.Scenario => "Elemento di scena", TipoOggetto.Arma => "Arma",
        TipoOggetto.Meccanismo => "Meccanismo (enigma)", TipoOggetto.Fulcro => "Fulcro magico (sigillo)",
        TipoOggetto.Armatura => "Armatura", TipoOggetto.PiedeDiPorco => "Piede di porco", TipoOggetto.Scudo => "Scudo", TipoOggetto.Meraviglioso => "Oggetto personalizzato", _ => t.ToString()
    };

    /// <summary>Colore del gettone sulla mappa (r, g, b).</summary>
    public static (byte R, byte G, byte B) Colore(Entita e) => e switch
    {
        Personaggio { Comportamento: Comportamento.Pacifico } => (0x1F, 0x5A, 0x6E),
        Mostro m => m.Comportamento switch
        {
            Comportamento.Pacifico => (0x2E, 0x6B, 0x3A),
            Comportamento.Guardingo => (0xA0, 0x62, 0x10),
            Comportamento.Dormiente => (0x55, 0x4A, 0x6E),
            _ => (0x8E, 0x1B, 0x1B)
        },
        Trappola => (0x6A, 0x2C, 0x70),
        Persona => (0x1F, 0x5A, 0x6E),
        Cosa { Tipo: TipoCosa.Chiave } => (0x8A, 0x6A, 0x12),
        Cosa { Tipo: TipoCosa.Scenario or TipoCosa.Mobile } => (0x4A, 0x55, 0x62),
        Oggetto { Scheda: not null } => (0x6A, 0x3A, 0x8E),
        Oggetto { Tipo: TipoOggetto.Arma or TipoOggetto.Armatura } => (0x4A, 0x55, 0x62),
        Oggetto { Tipo: TipoOggetto.Chiave or TipoOggetto.Monete } => (0x8A, 0x6A, 0x12),
        _ => (0x6B, 0x4A, 0x2B)
    };
}
