using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Catalogo;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>Una voce di menu a tendina: il valore salvato e il testo mostrato.</summary>
public sealed record Voce(object? Valore, string Testo);

/// <summary>
/// Il pannello "Proprietà": costruisce il modulo adatto all'elemento selezionato
/// (avventura, stanza, uscita, mostro, oggetto, trappola) con binding bidirezionali sul modello.
/// </summary>
public sealed partial class EditorProprieta : ScrollViewer
{
    private readonly Documento _doc;
    private readonly Azioni _azioni;
    private readonly StackPanel _pannello = new() { Margin = new Thickness(10, 4, 10, 16) };
    private readonly List<INotifyPropertyChanged> _osservati = new();
    private bool _ricostruzionePianificata;
    // Sezioni richiudibili: le aggiunte vanno in _dove (il corpo della sezione aperta per ultima).
    // Lo stato aperto/chiuso si ricorda finché Forgia è aperta.
    private StackPanel _dove;
    private readonly Dictionary<string, bool> _sezioni = new();
    private readonly HashSet<DettaglioScena> _dettagliAperti = new();
    private Action? _pulizia;

    public EditorProprieta(Documento doc, Azioni azioni)
    {
        _doc = doc;
        _azioni = azioni;
        _dove = _pannello;
        // Sempre visibile: con «Auto» la barra che compare e scompare cambia la larghezza
        // del contenuto, il testo va a capo in modo diverso e il layout può oscillare.
        VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        Content = _pannello;
        _doc.SelezioneCambiata += Mostra;
        _doc.StrutturaCambiata += PianificaMostra;
    }

    private void PianificaMostra()
    {
        if (_ricostruzionePianificata) return;
        _ricostruzionePianificata = true;
        Dispatcher.BeginInvoke(() => { _ricostruzionePianificata = false; Mostra(); }, System.Windows.Threading.DispatcherPriority.Background);
    }

    /// <summary>Nelle finestre senza un'avventura: il messaggio da mostrare quando non è selezionato niente.</summary>
    public string? SenzaSelezione { get; init; }

    public void Mostra()
    {
        foreach (var o in _osservati) o.PropertyChanged -= ValoreCambiato;
        _osservati.Clear();
        _pulizia?.Invoke();
        _pulizia = null;
        _pannello.Children.Clear();
        FineSezioni();
        bool classica = _doc.Avventura.Classica;
        switch (_doc.Selezione)
        {
            case Stanza s when classica: MostraStanzaClassica(s); break;
            case Collegamento c when classica: MostraCollegamentoClassico(c); break;
            case Cosa c: MostraEntita(c); MostraCosa(c); break;
            case Persona p: MostraEntita(p); MostraPersona(p); break;
            case null when SenzaSelezione != null: Nota(SenzaSelezione); break;
            case null when classica: MostraAvventuraClassica(_doc.Avventura); break;
            case Stanza s: MostraStanza(s); break;
            case Collegamento c: MostraCollegamento(c); break;
            case Mostro m: MostraEntita(m); MostraMostro(m); break;
            case Oggetto o: MostraEntita(o); MostraOggetto(o); break;
            case Trappola t: MostraEntita(t); MostraTrappola(t); break;
            default: MostraAvventura(_doc.Avventura); break;
        }
        if (_doc.Selezione is Stanza or Collegamento or Entita) SezioneUsatoDa(_doc.Selezione);
        AggiungiSuggerimenti();
        // un elemento diverso si guarda dall'inizio; la stessa selezione ricostruita resta dov'era
        if (!ReferenceEquals(_doc.Selezione, _ultimaSelezione)) ScrollToTop();
        _ultimaSelezione = _doc.Selezione;
        if (_doc.DaNominare != null && ReferenceEquals(_doc.DaNominare, _doc.Selezione))
            Dispatcher.BeginInvoke(NominaNuovo, System.Windows.Threading.DispatcherPriority.ContextIdle);
    }

    /// <summary>L'elemento appena creato: cursore sul nome provvisorio, già selezionato, così basta scrivere quello giusto.
    /// Si fa a pannello fermo, dopo la ricostruzione che segue la modifica.</summary>
    private void NominaNuovo()
    {
        if (_doc.DaNominare == null || !ReferenceEquals(_doc.DaNominare, _doc.Selezione) || _campoNome is not { IsLoaded: true } campo) return;
        var nuovo = _doc.DaNominare as Entita;
        _doc.DaNominare = null;
        campo.Focus();
        campo.SelectAll();
        if (nuovo == null) return;
        // finché si scrive il nome, genere, plurale e nome proprio lo seguono
        var partenza = nuovo.Nome;
        bool scrive = true;
        campo.LostFocus += (_, _) => scrive = false;
        campo.TextChanged += (_, _) => { if (scrive && nuovo.Nome != partenza) NomeNuovo.Indovina(nuovo); };
    }

    /// <summary>La casella del nome dell'elemento mostrato. Esc la lascia, per tornare alle scorciatoie della mappa.</summary>
    private TextBox? _campoNome;

    private void Nome(string etichetta, object fonte, string prop)
    {
        var campo = _campoNome = Testo(etichetta, fonte, prop);
        campo.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Escape) { Focusable = true; Focus(); e.Handled = true; } };
    }

    private object? _ultimaSelezione;

    // ==================================================================
    //  Suggerimenti: ogni campo riceve un tooltip con la sua etichetta completa
    //  e, se c'è, la descrizione della proprietà presa dal modello.
    // ==================================================================

    private void AggiungiSuggerimenti()
    {
        string? etichetta = null;
        foreach (var el in _pannello.Children.OfType<DependencyObject>().ToList()) Visita(el, ref etichetta);
    }

    private static void Visita(DependencyObject d, ref string? etichetta)
    {
        switch (d)
        {
            case TextBlock tb:
                if (tb.Style != null && tb.Style == tb.TryFindResource("EtichettaCampo") && !string.IsNullOrWhiteSpace(tb.Text))
                {
                    etichetta = tb.Text;
                    tb.ToolTip ??= tb.Text;
                }
                return;
            case Control c when c.ToolTip == null:
            {
                string? testo = c switch
                {
                    CheckBox { Content: string t } cb2 => BindingOperations.GetBinding(cb2, ToggleButton.IsCheckedProperty) == null && etichetta != null ? $"{etichetta}: {t}" : t,
                    Button { Content: string t } => t,
                    Expander { Header: string t } => t,
                    TextBox or ComboBox => etichetta,
                    _ => null,
                };
                var desc = DescrizioneLegata(c);
                if (desc != null && desc != testo) testo = testo == null ? desc : testo + "\n\n" + desc;
                if (testo != null)
                {
                    c.ToolTip = testo;
                    if (c is ComboBox cb)
                    {
                        var base_ = testo;
                        cb.ToolTipOpening += (_, _) =>
                            cb.ToolTip = cb.SelectedItem is Voce v ? $"{base_}\n\nScelta attuale: {v.Testo}" : base_;
                    }
                }
                break;
            }
        }
        foreach (var figlio in LogicalTreeHelper.GetChildren(d).OfType<DependencyObject>().ToList()) Visita(figlio, ref etichetta);
    }

    private static string? DescrizioneLegata(Control c)
    {
        var prop = c switch
        {
            TextBox => TextBox.TextProperty,
            ComboBox => Selector.SelectedValueProperty,
            CheckBox => ToggleButton.IsCheckedProperty,
            _ => null,
        };
        if (prop == null) return null;
        var b = BindingOperations.GetBinding(c, prop);
        return b?.Source != null && b.Path?.Path is { Length: > 0 } p ? Descrizioni.Di(b.Source, p) : null;
    }

    private void Osserva(INotifyPropertyChanged o)
    {
        o.PropertyChanged += ValoreCambiato;
        _osservati.Add(o);
    }

    private void ValoreCambiato(object? sender, PropertyChangedEventArgs e)
    {
        if (sender != null) _doc.ValoreCambiato(sender, e);
        // Alcune scelte cambiano i campi da mostrare
        if (e.PropertyName is nameof(Mostro.Comportamento) or nameof(CondizioneVittoria.Tipo) or nameof(Oggetto.ChiusoAChiave) or nameof(Avventura.Avanzamento)
            or nameof(Oggetto.ProvaAzione) or nameof(Oggetto.DaIspirazione) or nameof(Oggetto.CustoditoDaId) or nameof(Mostro.EvocaIds)
            or nameof(Mostro.IncantesimoUsi) or nameof(Mostro.RitirataUsi) or nameof(Stanza.EnigmaUscitaId)
            or nameof(Oggetto.Distruttibile) or nameof(Oggetto.Fragile)
            or nameof(SchedaMagica.Effetto) or nameof(SchedaMagica.Sintonia) or nameof(SchedaMagica.Caratteristica) or nameof(SchedaMagica.SiConsuma)
            or nameof(Reazione.Azione) or nameof(Reazione.RichiedeId) or nameof(Reazione.DopoId) or nameof(Collegamento.Bloccata)
            or nameof(Cosa.Fissa) or nameof(Cosa.Apribile) or nameof(Cosa.ChiusaAChiave) or nameof(Cosa.Contenitore) or nameof(Cosa.Ripiano)
            or nameof(Cosa.Accendibile) or nameof(Cosa.Luce) or nameof(Cosa.Commestibile))
            PianificaMostra();
    }

    // ==================================================================
    //  Moduli per tipo di elemento
    // ==================================================================

    private void MostraAvventura(Avventura a)
    {
        Osserva(a); Osserva(a.Vittoria);
        Titolo("📜  Avventura");
        Testo("Titolo", a, nameof(a.Titolo));
        Testo("Sottotitolo", a, nameof(a.Sottotitolo));
        Testo("Autore", a, nameof(a.Autore));
        Riferimento("Stanza iniziale", a, nameof(a.StanzaInizialeId), a.Stanze.Select(s => new Voce(s.Id, s.Nome)));
        Spunta("Elenca le uscite in fondo a ogni descrizione", a, nameof(a.MostraUscite));
        Scelta("Livello iniziale dell'eroe", a, nameof(a.LivelloIniziale), new[] { new Voce(1, "1°"), new Voce(2, "2°"), new Voce(3, "3° (con sottoclasse)"), new Voce(4, "4°"), new Voce(5, "5° (Attacco extra, incantesimi di 3° livello)"), new Voce(6, "6°") });

        Sezione("Testi");
        Testo("Introduzione (prima della creazione del personaggio)", a, nameof(a.Introduzione), righe: 5);
        Testo("Inizio (dopo la creazione del personaggio)", a, nameof(a.TestoInizio), righe: 3);
        Testo("Epilogo (quando il giocatore vince)", a, nameof(a.Epilogo), righe: 4);

        Sezione("Vittoria");
        Scelta("Il giocatore vince quando…", a.Vittoria, nameof(CondizioneVittoria.Tipo), new[]
        {
            new Voce(TipoVittoria.PrendereOggetto, "prende un oggetto"),
            new Voce(TipoVittoria.SconfiggereMostro, "sconfigge un mostro"),
            new Voce(TipoVittoria.RaggiungereStanza, "raggiunge una stanza"),
        });
        IEnumerable<Voce> bersagli = a.Vittoria.Tipo switch
        {
            TipoVittoria.RaggiungereStanza => a.Stanze.Select(s => new Voce(s.Id, s.Nome)),
            TipoVittoria.SconfiggereMostro => a.TutteLeEntita().OfType<Mostro>().Select(m => new Voce(m.Id, $"{m.Nome}  ({NomeStanzaDi(a, m)})")),
            _ => a.TutteLeEntita().OfType<Oggetto>().Where(o => o.Tipo is not (TipoOggetto.Monete or TipoOggetto.Scenario or TipoOggetto.Forziere))
                    .Select(o => new Voce(o.Id, $"{o.Nome}  ({NomeStanzaDi(a, o)})")),
        };
        Riferimento("Obiettivo", a.Vittoria, nameof(CondizioneVittoria.BersaglioId), bersagli);

        Sezione("Avanzamento di livello");
        Scelta("L'eroe sale di livello…", a, nameof(a.Avanzamento), new[] { new Voce(Avanzamento.Traguardi, "a traguardi (stanze superate, trappole, incontri risolti)"), new Voce(Avanzamento.Tappe, "a tappe (solo nei punti che scegli tu)"), new Voce(Avanzamento.Fisso, "livello fisso (l'eroe non sale mai)") });
        if (a.Avanzamento == Avanzamento.Traguardi)
        {
            Numeri(("2°", a, nameof(a.Traguardi2)), ("3°", a, nameof(a.Traguardi3)), ("4°", a, nameof(a.Traguardi4)), ("5°", a, nameof(a.Traguardi5)), ("6°", a, nameof(a.Traguardi6)));
            Nota("Traguardi necessari per ogni livello. Ogni stanza superata (combattimento vinto o incontro risolto con le parole) dà i traguardi scritti nella stanza, di solito 1; ogni trappola superata ne dà 1.");
        }
        if (a.Avanzamento != Avanzamento.Fisso)
            Nota("Tappe: una stanza, un mostro o un oggetto possono far salire subito di livello (proprietà «Sale di livello»). Valgono in entrambe le modalità.");

        Sezione("Avanzate");
        Testo("Codice Inform aggiunto in fondo al gioco (routine, oggetti, grammatica: per esperti)", a, nameof(a.CodiceAggiuntivo), righe: 4);

        FineSezioni();
        Nota("Suggerimento: clicca un punto vuoto della mappa per tornare a queste impostazioni.");
    }

    private static string NomeStanzaDi(Avventura a, Entita e) =>
        a.Stanze.FirstOrDefault(s => s.Contenuto.SelectMany(x => x.ConDiscendenti()).Contains(e))?.Nome ?? "?";

    private void MostraStanza(Stanza s)
    {
        Osserva(s);
        Titolo("▢  Stanza");
        Nome("Nome", s, nameof(s.Nome));
        Testo("Descrizione", s, nameof(s.Descrizione), righe: 6);
        Nota("Descrivi ciò che il personaggio vede. Gli elementi di scena vanno citati qui; mostri e oggetti vengono elencati da soli.");
        Testo("Testo del primo ingresso (facoltativo)", s, nameof(s.TestoPrimoIngresso), righe: 3);
        Spunta("Luogo sicuro: si può fare un riposo lungo", s, nameof(s.Sicura));
        Spunta("Buia: serve una fonte di luce (la fiaccola)", s, nameof(s.Buia));

        Sezione("Avanzamento");
        Numeri(("Traguardi quando è superata", s, nameof(s.Traguardi)));
        Scelta("Fa salire di livello", s, nameof(s.SaleDiLivello), new[] { new Voce(LivelloStanza.Mai, "no"), new Voce(LivelloStanza.AllArrivo, "appena l'eroe entra"), new Voce(LivelloStanza.QuandoSuperata, "quando è superata") });

        Sezione("Elementi speciali");
        Testo("Testo quando la stanza è superata (facoltativo)", s, nameof(s.TestoSuperata), righe: 2);
        Testo("Uscite bloccate: una per riga, «sud: Non puoi tornare indietro.»", s, nameof(s.UsciteBloccate), righe: 2);
        Numeri(("Indizio: Percezione passiva (0 = no)", s, nameof(s.IndizioCd)));
        Testo("Indizio sui mostri dormienti (chi ha la Percezione passiva sufficiente lo legge entrando)", s, nameof(s.IndizioTesto), righe: 2);
        Riferimento("Uscita sorvegliata dai mostri dormienti (si passa solo di soppiatto)", s, nameof(s.UscitaSorvegliata), _doc.Avventura.UsciteDi(s).Select(c => new Voce(Avventura.DirezioneDa(c, s), Avventura.DirezioneDa(c, s).Nome())), nessuna: "(nessuna)");
        Numeri(("CD Furtività per passare", s, nameof(s.CdSorvegliata)));
        if (s.EnigmaUscitaId != null || s.Contenuto.OfType<Oggetto>().Any(o => o.Tipo == TipoOggetto.Meccanismo))
        {
            Sezione("Enigma dei meccanismi");
            Nota("I meccanismi ⚙ della stanza vanno attivati nell'ordine scritto in ciascuno. Risolto l'enigma, si apre l'uscita scelta qui.");
            Riferimento("Uscita che si apre", s, nameof(s.EnigmaUscitaId), _doc.Avventura.UsciteDi(s).Select(c => new Voce(c.Id, Avventura.DirezioneDa(c, s).Nome() + " → " + _doc.Avventura.TrovaStanza(Avventura.AltroCapo(c, s))?.Nome)), nessuna: "(nessuna)");
            Testo("Se si prova a passare prima", s, nameof(s.EnigmaChiusa), righe: 2);
            Testo("Quando l'enigma è risolto", s, nameof(s.EnigmaRisolto), righe: 2);
            Testo("Se si sbaglia l'ordine (tutto torna come prima)", s, nameof(s.EnigmaErrore), righe: 2);
            Testo("Frase aggiunta alla descrizione dopo la soluzione", s, nameof(s.EnigmaDopo), righe: 2);
        }
        SezioneDettagli(s);

        Sezione("Avanzate");
        Testo("Codice Inform aggiuntivo (proprietà della stanza, per esperti)", s, nameof(s.CodiceAggiuntivo), righe: 3);

        SezioneUscite(s);

        Sezione("Contenuto");
        var aggiungi = Pulsante("✚  Aggiungi mostro, oggetto o trappola…", null);
        aggiungi.Click += (_, _) =>
        {
            var menu = new ContextMenu { PlacementTarget = aggiungi, Placement = PlacementMode.Bottom };
            foreach (var v in _azioni.VociAggiungi(s)) menu.Items.Add(v);
            menu.IsOpen = true;
        };
        foreach (var e in s.Contenuto.SelectMany(x => x.ConDiscendenti()))
        {
            var en = e;
            var p = Pulsante($"{Icone.Simbolo(en)}  {en.Nome}", () => _doc.Selezione = en);
            p.HorizontalContentAlignment = HorizontalAlignment.Left;
        }
        if (_doc.Avventura.StanzaInizialeId != s.Id)
            Pulsante("★  Fai partire l'avventura da qui", () => _azioni.ImpostaIniziale(s));

        MostraMappaDaTavolo(s);
    }

    private void SezioneDettagli(Stanza s)
    {
        Sezione("Dettagli della scena");
        Nota("Le cose citate nella descrizione che il giocatore potrebbe voler esaminare. Senza dettaglio rispondono comunque " +
             "«fa solo parte dell'ambiente»; con un dettaglio ricevono una descrizione tutta loro.");
        foreach (var d in s.Dettagli.ToList())
        {
            Osserva(d);
            var sezione = _dove;
            _dove = GruppoDettaglio(d);
            Testo("Parole (separate da virgole): «affresco, affreschi, dipinto»", d, nameof(d.Parole));
            Testo("Cosa vede il giocatore", d, nameof(d.Descrizione), righe: 2);
            var dd = d;
            Pulsante("✖  Elimina questo dettaglio", () => { _doc.Modifica(() => s.Dettagli.Remove(dd)); Mostra(); });
            _dove = sezione;
        }
        Pulsante("✚  Aggiungi un dettaglio", () => NuovoDettaglio(s))
            .ToolTip = "Un elemento della descrizione con una descrizione propria (ESAMINA)";
    }

    private void SezioneUscite(Stanza s)
    {
        Sezione("Uscite");
        var uscite = _doc.Avventura.UsciteDi(s).ToList();
        if (uscite.Count == 0) Nota("Nessuna uscita: trascina ⊕ dalla stanza a un'altra, oppure tasto destro → Nuova stanza collegata.");
        foreach (var c in uscite)
        {
            var dest = _doc.Avventura.TrovaStanza(Avventura.AltroCapo(c, s));
            var link = Pulsante($"{Avventura.DirezioneDa(c, s).Nome()}  →  {dest?.Nome}{(c.Porta != null ? "  (" + c.Porta.Nome + ")" : "")}", () => _doc.Selezione = c);
            link.HorizontalContentAlignment = HorizontalAlignment.Left;
        }
    }

    private void MostraMappaDaTavolo(Stanza s)
    {
        Sezione("Mappa da tavolo");
        var anteprima = new AnteprimaMappa(_doc, _azioni, s) { Margin = new Thickness(0, 4, 0, 2), HorizontalAlignment = HorizontalAlignment.Center };
        _dove.Children.Add(anteprima);
        void SchermoIntero() => new FinestraMappa(_doc, _azioni, s, anteprima.Segnalini) { Owner = Window.GetWindow(this) }.ShowDialog();
        anteprima.Cliccata += SchermoIntero;
        Pulsante("⛶  Vedi la mappa a schermo intero", SchermoIntero);
        // la mappa cambia con descrizione, uscite e contenuto
        PropertyChangedEventHandler h = (_, e) => { if (e.PropertyName is nameof(Stanza.Descrizione) or nameof(Stanza.Nome) or nameof(Stanza.LarghezzaMappa) or nameof(Stanza.AltezzaMappa) or nameof(Stanza.Ambiente)) anteprima.Aggiorna(); };
        s.PropertyChanged += h;
        _pulizia += () => s.PropertyChanged -= h;
        Nota(s.Arredi.Count == 0
            ? "Gli arredi sono ricavati dalla descrizione (tavoli, colonne, altari, alberi…). Trascinane uno o aggiungine altri per sistemarli a mano; si spostano anche i segnalini dei mostri."
            : "Arredi sistemati a mano: trascinali per spostarli (con Ctrl li duplichi), tasto destro per ruotarli, duplicarli o toglierli.");
        Numeri(("Larghezza (quadretti)", s, nameof(s.LarghezzaMappa)), ("Profondità (quadretti)", s, nameof(s.AltezzaMappa)));
        Nota("0 = automatica. Un quadretto = 1,5 m.");
        Scelta("Ambiente", s, nameof(s.Ambiente), new[]
        {
            new Voce(Ambiente.Automatico, "automatico (dalla descrizione)"), new Voce(Ambiente.Pietra, "pietra (dungeon)"),
            new Voce(Ambiente.Legno, "legno"), new Voce(Ambiente.Grotta, "grotta"), new Voce(Ambiente.Esterno, "all'aperto"),
        });
        var segn = new CheckBox { Content = "Mostra i segnalini di mostri e oggetti", IsChecked = true };
        segn.Click += (_, _) => { anteprima.Segnalini = segn.IsChecked == true; anteprima.Aggiorna(); };
        _dove.Children.Add(segn);
        var aggiungi = Pulsante("✚  Aggiungi un arredo…", null);
        aggiungi.Click += (_, _) =>
        {
            var menu = new ContextMenu { PlacementTarget = aggiungi, Placement = PlacementMode.Bottom };
            foreach (var v in AnteprimaMappa.VociNuovoArredo(_azioni, s, Window.GetWindow(this))) menu.Items.Add(v);
            menu.IsOpen = true;
        };
        if (s.Arredi.Count > 0)
            Pulsante("↺  Torna agli arredi automatici", () => _doc.Modifica(() => s.Arredi.Clear()));
        if (s.Contenuto.Any(e => e.MappaX != null))
            Pulsante("↺  Rimetti i segnalini dove li mette Forgia", () => _azioni.LiberaSegnalini(s));
        Pulsante("🖨  Anteprima di stampa e PDF…", () => MappeRichieste?.Invoke(s));
    }

    /// <summary>Richiesta di esportare le mappe (null = tutte le stanze).</summary>
    public event Action<Stanza?>? MappeRichieste;

    private void MostraCollegamento(Collegamento c)
    {
        Osserva(c);
        var a = _doc.Avventura;
        var da = a.TrovaStanza(c.DaStanzaId); var verso = a.TrovaStanza(c.AStanzaId);
        Titolo("⇄  Uscita");
        Nota($"Da «{da?.Nome}» a «{verso?.Nome}».");
        Scelta("Direzione (da «" + da?.Nome + "»)", c, nameof(c.Direzione), DirezioniUtil.Tutte.Select(d => new Voce(d, d.Nome())));
        Nota(c.SoloAndata ? "Si può solo andare, non tornare." : "Il ritorno usa la direzione opposta.");
        Spunta("Solo andata (non si può tornare indietro)", c, nameof(c.SoloAndata));

        Sezione("Porta");
        var haPorta = new CheckBox { Content = "C'è una porta", IsChecked = c.Porta != null };
        haPorta.Click += (_, _) => _azioni.ImpostaPorta(c, haPorta.IsChecked == true);
        _dove.Children.Add(haPorta);
        if (c.Porta is { } p)
        {
            Osserva(p);
            Testo("Nome della porta", p, nameof(p.Nome));
            Scelta("Genere", p, nameof(p.Genere), Generi);
            Testo("Descrizione (facoltativa)", p, nameof(p.Descrizione), righe: 2);
            Spunta("Chiusa a chiave", p, nameof(p.ChiusaAChiave));
            Riferimento("Chiave che la apre", p, nameof(p.ChiaveId), Chiavi(), nessuna: "(nessuna)");
            Numeri(("CD scassinare", p, nameof(p.CdScasso)), ("CD sfondare", p, nameof(p.CdSfondare)));
            Nota("Senza chiave la porta si può scassinare (strumenti da scasso, Rapidità di mano) o sfondare (Atletica).");
        }
        FineSezioni();
        Pulsante("✖  Elimina questa uscita", () => _azioni.Elimina(c));
    }

    private void MostraEntita(Entita e)
    {
        Osserva(e);
        Titolo($"{Icone.Simbolo(e)}  {e.Categoria}");
        Nome("Nome (senza articolo)", e, nameof(e.Nome));
        var riga = new WrapPanel();
        _dove.Children.Add(riga);
        riga.Children.Add(ComboScelta(e, nameof(e.Genere), Generi, 110));
        riga.Children.Add(Casella("Plurale", e, nameof(e.Plurale), new Thickness(10, 3, 0, 0)));
        riga.Children.Add(Casella("Nome proprio", e, nameof(e.NomeProprio), new Thickness(10, 3, 0, 0)));
        Testo("Altre parole per indicarlo (sinonimi)", e, nameof(e.Sinonimi));
        if (e is not Oggetto { Tipo: TipoOggetto.Arma or TipoOggetto.Armatura or TipoOggetto.Monete } || e is Oggetto { Scheda: not null })
            Testo("Descrizione (quando lo si esamina)", e, nameof(e.Descrizione), righe: 3);
    }

    private void MostraOggetto(Oggetto o)
    {
        switch (o.Tipo)
        {
            case TipoOggetto.Arma:
                Sezione("Statistiche dell'arma");
                Numeri(("Dadi", o, nameof(o.DanniN)), ("Facce", o, nameof(o.DanniD)), ("Versatile (facce)", o, nameof(o.VersatileD)), ("Quantità", o, nameof(o.Quantita)));
                Scelta("Tipo di danno", o, nameof(o.TipoDanno), TipiDanno);
                Scelta("Padronanza", o, nameof(o.Padronanza), Padronanze.Nomi.Select((n, i) => new Voce(i, n)));
                Etichetta("Proprietà");
                var w = new WrapPanel();
                foreach (var (bit, nome) in new[] { (Wp.Guerra, "da guerra"), (Wp.Accurata, "accurata"), (Wp.Leggera, "leggera"), (Wp.Pesante, "pesante"),
                                                    (Wp.DueMani, "a due mani"), (Wp.Versatile, "versatile"), (Wp.Lancio, "da lancio"), (Wp.Distanza, "a distanza") })
                    w.Children.Add(Bit(nome, () => o.Proprieta, v => o.Proprieta = v, bit));
                _dove.Children.Add(w);
                Nota("Il gioco descrive le armi da solo, con le loro statistiche. Quantità: solo per le armi da lancio.");
                break;
            case TipoOggetto.Armatura:
                Sezione("Statistiche dell'armatura");
                Numeri(("CA base", o, nameof(o.CaBase)), ("Max Destrezza", o, nameof(o.CaDesMax)));
                Scelta("Categoria", o, nameof(o.CaTipo), new[] { new Voce(1, "leggera"), new Voce(2, "media"), new Voce(3, "pesante") });
                Nota("Max Destrezza: -1 = tutto il modificatore, 0 = niente, 2 = al massimo +2.");
                break;
            case TipoOggetto.Pozione:
                Spunta("Pozione superiore (4d4+4 invece di 2d4+2)", o, nameof(o.Superiore));
                break;
            case TipoOggetto.Monete:
                Numeri(("Monete d'oro", o, nameof(o.Valore)));
                Nota("Quando il giocatore le prende vengono aggiunte al suo oro.");
                break;
            case TipoOggetto.Forziere:
                Sezione("Serratura");
                Spunta("Chiuso a chiave", o, nameof(o.ChiusoAChiave));
                Riferimento("Chiave che lo apre", o, nameof(o.ChiaveId), Chiavi(), nessuna: "(nessuna)");
                Numeri(("CD scassinare", o, nameof(o.CdScasso)));
                Pulsante("✚  Metti un oggetto dentro…", null).Click += (s, _) => ApriMenuAggiungi((Button)s, o);
                break;
            case TipoOggetto.Scenario:
                Nota("Gli elementi di scena non vengono elencati: citali nella descrizione della stanza, così il giocatore saprà di poterli esaminare.");
                break;
            case TipoOggetto.AcquaSanta:
                Nota("Si lancia contro un non morto: 2d8 danni radianti se fallisce un TS su Destrezza.");
                break;
            case TipoOggetto.FuocoAlchimista:
                Nota("Si lancia contro un nemico: 1d4 danni da fuoco e continua a bruciare.");
                break;
            case TipoOggetto.Chiave:
                Nota("Per usarla, sceglila come chiave di una porta o di un forziere.");
                break;
            case TipoOggetto.Scudo:
                Nota("+2 alla CA quando il giocatore lo imbraccia (IMBRACCIA LO SCUDO). Maghi e ladri non hanno competenza negli scudi.");
                break;
            case TipoOggetto.PiedeDiPorco:
                Nota("Dà vantaggio alle prove di Forza dove si può fare leva: forzare un forziere o un mobile distruttibile, sfondare una porta.");
                break;
        }
        FineSezioni();
        MostraScheda(o);
        if (o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Monete or TipoOggetto.Forziere or TipoOggetto.PiedeDiPorco))
            Spunta("Prenderlo fa salire di livello (tappa)", o, nameof(o.SaleDiLivello));
        if (Oggetto.PuoEssereDistruttibile(o.Tipo))
        {
            Sezione("Distruzione (ROMPI, FORZA)");
            Spunta("Si può distruggere con la forza", o, nameof(o.Distruttibile));
            if (o.Distruttibile)
            {
                Numeri(("CD della prova di Forza (Atletica)", o, nameof(o.CdRompere)));
                Testo("Quando va in pezzi (facoltativo)", o, nameof(o.TestoDistrutto), righe: 2);
                Spunta("Il fracasso sveglia i mostri dormienti della stanza", o, nameof(o.RompereFaRumore));
                Nota("Un solo tentativo: prova di Forza (Atletica) contro la CD, con vantaggio se il personaggio ha un piede di porco o è in ira. " +
                     "CD 10 facile, 15 media (un forziere di legno), 20 difficile (rinforzato in ferro), 25 molto difficile. " +
                     "Se riesce, il contenuto cade a terra: gli oggetti fragili hanno il 50% di probabilità di rompersi, quelli importanti mai.");
            }
        }
        var contenitore = _doc.Avventura.TutteLeEntita().OfType<Oggetto>().FirstOrDefault(x => x.Contenuto.Contains(o));
        if (contenitore is { Distruttibile: true } && o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Forziere))
        {
            Sezione("Se il contenitore va in pezzi");
            Spunta("Fragile: 50% di probabilità di rompersi", o, nameof(o.Fragile));
            if (o.Fragile) Testo("Quando si rompe (vuoto = frase di serie)", o, nameof(o.TestoFrantumi), righe: 2);
            Spunta("Importante: non si rompe mai", o, nameof(o.Importante));
            Nota("Le pozioni, l'acqua santa e il fuoco dell'alchimista sono fragili di serie. Le chiavi, l'oggetto della vittoria e quelli che fanno salire di livello sono sempre protetti.");
        }

        if (o.Tipo == TipoOggetto.Meccanismo)
        {
            Sezione("Meccanismo");
            Numeri(("Ordine nella sequenza", o, nameof(o.Ordine)));
            Testo("Quando lo attivi al momento giusto", o, nameof(o.TestoAttivazione), righe: 2);
            Nota("Il giocatore lo attiva con PREMI, SPINGI, TIRA, GIRA o USA. Testi e uscita dell'enigma si impostano nella stanza.");
        }
        if (o.Tipo == TipoOggetto.Fulcro)
        {
            Sezione("Fulcro magico");
            Numeri(("CA", o, nameof(o.FulcroCa)), ("PF", o, nameof(o.FulcroPf)), ("CD Arcano/Atletica", o, nameof(o.FulcroCd)));
            Testo("Quando si spezza", o, nameof(o.FulcroTesto), righe: 2);
            Spunta("Spezzandolo, i non morti della stanza crollano", o, nameof(o.FulcroNonMorti));
            Riferimento("Mostro legato", o, nameof(o.FulcroLegatoId), _doc.Avventura.TutteLeEntita().OfType<Mostro>().Select(m => new Voce(m.Id, m.Nome)), nessuna: "(nessuno)");
            Testo("Cosa succede al mostro legato", o, nameof(o.FulcroTestoLegato), righe: 2);
            Nota("Si spezza colpendolo (CA e PF) o con una prova di Arcano o Atletica. Il mostro legato dimezza i dadi del suo attacco a distanza (e non evoca più, se la sua evocazione dipende dal fulcro); se muore, il fulcro si spezza da solo.");
        }
        Sezione("Prova di abilità");
        Scelta("Il giocatore tenta una prova quando…", o, nameof(o.ProvaAzione), new[] { new Voce(AzioneProva.Nessuna, "nessuna prova"), new Voce(AzioneProva.Raccogliere, "lo raccoglie o lo fruga (PRENDI, CERCA, RACCOGLI)"), new Voce(AzioneProva.Calarsi, "ci entra o ci scende (SCENDI NEL…, ARRAMPICATI)"), new Voce(AzioneProva.Esaminare, "lo esamina o lo legge (prova di conoscenza)") });
        if (o.ProvaAzione != AzioneProva.Nessuna)
        {
            Scelta("Abilità", o, nameof(o.ProvaAbilita), VociAbilita);
            Riferimento("oppure (si usa la migliore delle due)", o, nameof(o.ProvaAbilita2), VociAbilita, nessuna: "(nessuna)");
            Numeri(("CD", o, nameof(o.ProvaCd)), ("Danni se fallisce: dadi", o, nameof(o.ProvaDanniN)), ("facce", o, nameof(o.ProvaDanniD)));
            Testo("Se riesce", o, nameof(o.ProvaSuccesso), righe: 2);
            Testo("Se fallisce", o, nameof(o.ProvaFallimento), righe: 2);
            Riferimento("Premio (un oggetto messo dentro)", o, nameof(o.ProvaPremioId), o.Contenuto.Select(x => new Voce(x.Id, x.Nome)), nessuna: "(nessuno)");
            Pulsante("✚  Metti dentro il premio…", null).Click += (b, _) => ApriMenuAggiungi((Button)b, o);
            Spunta("Il premio si ottiene anche fallendo", o, nameof(o.ProvaPremioSempre));
            Spunta("Anche l'incantesimo Mano magica fa ottenere il premio", o, nameof(o.ProvaManoMagica));
            Nota("La prova si tenta una volta sola. Il premio resta nascosto finché il giocatore non lo ottiene.");
        }
        Sezione("Altro");
        Spunta("Esaminarlo la prima volta dà l'Ispirazione eroica", o, nameof(o.DaIspirazione));
        if (o.DaIspirazione) Testo("Testo dell'Ispirazione", o, nameof(o.TestoIspirazione), righe: 2);
        Riferimento("Non si può prendere finché è vivo", o, nameof(o.CustoditoDaId), _doc.Avventura.TutteLeEntita().OfType<Mostro>().Select(m => new Voce(m.Id, m.Nome)), nessuna: "(nessuno)");
        if (o.CustoditoDaId != null) Testo("Cosa succede se ci provi", o, nameof(o.TestoCustodito), righe: 2);
        Testo("Codice Inform aggiuntivo (proprietà dell'oggetto, per esperti)", o, nameof(o.CodiceAggiuntivo), righe: 3);
        FondoEntita(o);
    }

    private void MostraMostro(Mostro m)
    {
        Sezione("Comportamento");
        Scelta("Quando vede il personaggio…", m, nameof(m.Comportamento), new[]
        {
            new Voce(Comportamento.Ostile, "attacca subito (ostile)"),
            new Voce(Comportamento.Guardingo, "si può trattare (guardingo)"),
            new Voce(Comportamento.Dormiente, "resta immobile finché non lo provochi (dormiente)"),
            new Voce(Comportamento.Pacifico, "è amichevole (pacifico)"),
        });
        Testo("Grido quando ti vede (facoltativo)", m, nameof(m.Grido), righe: 2);

        Sezione("Conversazione (PARLA CON)");
        if (m.Dialogo.Count == 0)
        {
            Nota("Un dialogo a scelta multipla: il personaggio dice qualcosa, il giocatore sceglie una risposta (anche con prove di abilità), " +
                 "e le battute possono dare oggetti, calmare, far attaccare, aprire passaggi o far vincere.");
            Pulsante("💬  Crea un dialogo…", () => ApriDialogo(m)).ToolTip = "Apre l'editor del dialogo con una prima battuta da completare";
        }
        else
        {
            Nota($"{m.Dialogo.Count} battute, {m.Dialogo.Sum(n => n.Risposte.Count)} risposte. Apertura: «{Operazioni.Etichetta(m, m.Dialogo[0])[3..]}»");
            Pulsante("💬  Modifica il dialogo…", () => ApriDialogo(m)).ToolTip = "Apre l'editor delle battute e delle risposte";
            Pulsante("✖  Elimina il dialogo", () => { _doc.Modifica(() => m.Dialogo.Clear()); Mostra(); }).ToolTip = "Toglie tutta la conversazione (si può annullare)";
        }
        if (m.Dialogo.Count > 0 && m.Comportamento is Comportamento.Ostile or Comportamento.Dormiente)
            Nota("Attenzione: con questo comportamento non si potrà parlarci. Scegli «guardingo» o «pacifico».");

        if (m.Comportamento is Comportamento.Guardingo or Comportamento.Pacifico)
        {
            Sezione(m.Comportamento == Comportamento.Guardingo ? "Reazioni semplici (intimidire, persuadere, ingannare, pagare)" : "Reazioni semplici");
            if (m.Dialogo.Count > 0) Nota("Con un dialogo, PARLA apre la conversazione; questi testi valgono per INTIMIDISCI, PERSUADI, INGANNA e PAGA.");
            if (m.Comportamento == Comportamento.Guardingo)
            {
                Testo("Saluto: cosa dice quando ti vede", m, nameof(m.Saluto), righe: 2);
                Testo("Se le parole falliscono (poi attacca)", m, nameof(m.Ira), righe: 2);
                Testo("Se lo convinci o lo paghi: cosa ti racconta", m, nameof(m.Informazioni), righe: 3);
                Testo("Se lo intimidisci: come fugge", m, nameof(m.Fuga), righe: 2);
            }
            Testo("Se gli riparli dopo", m, nameof(m.Parla), righe: 2);
            if (m.Comportamento == Comportamento.Guardingo)
            {
                Numeri(("CD Intimidire", m, nameof(m.CdIntimidire)), ("CD Persuadere", m, nameof(m.CdPersuadere)),
                       ("CD Ingannare", m, nameof(m.CdIngannare)), ("Prezzo (mo)", m, nameof(m.Prezzo)));
                Nota("Prezzo 0 = non accetta denaro. Se il giocatore aspetta troppo senza parlare, attacca.");
            }
        }

        Sezione("Bottino");
        foreach (var o in m.Bottino)
        {
            var oo = o;
            Pulsante($"{Icone.Simbolo(oo)}  {oo.Nome}", () => _doc.Selezione = oo).HorizontalContentAlignment = HorizontalAlignment.Left;
        }
        Pulsante("✚  Dagli un oggetto (si troverà perquisendolo)…", null).Click += (s, _) => ApriMenuAggiungi((Button)s, m);

        // Le regole: chiuse all'inizio, il titolo riassume quello che c'è dentro
        Sezione("Statistiche", m, () => ModuloMostro.Statistiche(m), aperta: false);
        Numeri(("PF", m, nameof(m.PuntiFerita)), ("CA", m, nameof(m.ClasseArmatura)), ("Velocità", m, nameof(m.Velocita)),
               ("Distanza iniz.", m, nameof(m.Distanza)), ("Percezione pass.", m, nameof(m.PercezionePassiva)),
               ("Iniziativa", m, nameof(m.Iniziativa)), ("GS", m, nameof(m.GradoSfida)));
        Nota("Velocità e distanza in piedi (30 piedi = 9 metri). GS 2 o più: il mostro è un capo.");
        Etichetta("Modificatori ai tiri salvezza");
        Numeri(("FOR", m, nameof(m.TsForza)), ("DES", m, nameof(m.TsDestrezza)), ("COS", m, nameof(m.TsCostituzione)),
               ("INT", m, nameof(m.TsIntelligenza)), ("SAG", m, nameof(m.TsSaggezza)), ("CAR", m, nameof(m.TsCarisma)));

        Sezione("Mischia", m, () => ModuloMostro.Mischia(m), aperta: false);
        Testo("Con cosa attacca (con l'articolo: «la scimitarra»)", m, nameof(m.NomeAttacco));
        Numeri(("Bonus", m, nameof(m.BonusAttacco)), ("Dadi", m, nameof(m.DanniN)), ("Facce", m, nameof(m.DanniD)),
               ("+ Danni", m, nameof(m.BonusDanni)), ("Attacchi", m, nameof(m.NumeroAttacchi)));
        Scelta("Tipo di danno", m, nameof(m.TipoDanno), TipiDanno);

        Sezione("Distanza", m, () => ModuloMostro.Distanza(m), aperta: false);
        Testo("Con cosa (vuoto = nessuno)", m, nameof(m.NomeAttaccoDistanza));
        Numeri(("Bonus", m, nameof(m.BonusDistanza)), ("Dadi", m, nameof(m.DanniDistanzaN)), ("Facce", m, nameof(m.DanniDistanzaD)),
               ("+ Danni", m, nameof(m.BonusDanniDistanza)));
        Scelta("Tipo di danno", m, nameof(m.TipoDannoDistanza), TipiDanno);

        Sezione("Tratti, resistenze e immunità", "Tratti", aperta: false);
        var t = new WrapPanel();
        t.Children.Add(Casella("Non morto", m, nameof(m.NonMorto), new Thickness(0, 3, 12, 0)));
        t.Children.Add(Casella("Umanoide", m, nameof(m.Umanoide), new Thickness(0, 3, 12, 0)));
        t.Children.Add(Casella("Inorganico", m, nameof(m.Inorganico), new Thickness(0, 3, 12, 0)));
        t.Children.Add(Casella("Fuga agile", m, nameof(m.FugaAgile), new Thickness(0, 3, 12, 0)));
        t.Children.Add(Casella("Fugge se resta solo", m, nameof(m.Morale), new Thickness(0, 3, 12, 0)));
        t.Children.Add(Casella("Tempra non morta", m, nameof(m.TempraNonMorta), new Thickness(0, 3, 12, 0)));
        _dove.Children.Add(t);

        var esp = new Expander { Header = "Resistenze, vulnerabilità e immunità", Margin = new Thickness(0, 8, 0, 0), Foreground = (Brush)FindResource("Inchiostro") };
        var sp = new StackPanel();
        foreach (var (titolo, get, set) in new (string, Func<int>, Action<int>)[]
        {
            ("Resistenze (danni dimezzati)", () => m.Resistenze, v => m.Resistenze = v),
            ("Vulnerabilità (danni raddoppiati)", () => m.Vulnerabilita, v => m.Vulnerabilita = v),
            ("Immunità (nessun danno)", () => m.Immunita, v => m.Immunita = v),
        })
        {
            sp.Children.Add(new TextBlock { Text = titolo, Style = (Style)FindResource("EtichettaCampo") });
            var wp = new WrapPanel();
            foreach (var td in Enum.GetValues<TipoDanno>()) wp.Children.Add(Bit(td.ToString().ToLowerInvariant(), get, set, Catalogo.Bit(td)));
            sp.Children.Add(wp);
        }
        esp.Content = sp;
        _dove.Children.Add(esp);

        Sezione("Morte");
        Testo("Cosa succede quando muore (facoltativo)", m, nameof(m.TestoMorte), righe: 2);
        Testo("Come appare il corpo («giace a terra, privo di vita»)", m, nameof(m.Resti));
        Spunta("Sconfiggerlo fa salire di livello (tappa)", m, nameof(m.SaleDiLivello));

        Sezione("Speciali", m, () => ModuloMostro.Speciali(m), aperta: false);
        Spunta("In riserva: compare solo quando un altro mostro lo evoca", m, nameof(m.InRiserva));
        Testo("Sfida: al primo turno, se è lontano, fa questo e perde il turno", m, nameof(m.Sfida), righe: 2);
        Evocati(m);
        if (m.EvocaIds.Count > 0)
        {
            Testo("Testo dell'evocazione", m, nameof(m.EvocaTesto), righe: 2);
            Riferimento("…solo finché è intatto il fulcro", m, nameof(m.EvocaFulcroId), _doc.Avventura.TutteLeEntita().OfType<Oggetto>().Where(x => x.Tipo == TipoOggetto.Fulcro).Select(x => new Voce(x.Id, x.Nome)), nessuna: "(sempre)");
        }
        Numeri(("Incantesimo con TS: usi", m, nameof(m.IncantesimoUsi)), ("CD", m, nameof(m.IncantesimoCd)), ("Dadi", m, nameof(m.IncantesimoDanniN)), ("Facce", m, nameof(m.IncantesimoDanniD)));
        if (m.IncantesimoUsi > 0)
        {
            Scelta("Tiro salvezza su", m, nameof(m.IncantesimoTs), Enum.GetValues<Caratteristica>().Select(c => new Voce(c, c.ToString().ToLowerInvariant())));
            Scelta("Tipo di danno", m, nameof(m.IncantesimoTipo), TipiDanno);
            Spunta("Avvelena chi lo subisce", m, nameof(m.IncantesimoAvvelena));
            Testo("Testo dell'incantesimo", m, nameof(m.IncantesimoTesto), righe: 2);
        }
        Numeri(("Ritirata magica dalla mischia: usi", m, nameof(m.RitirataUsi)));
        if (m.RitirataUsi > 0) Testo("Testo della ritirata", m, nameof(m.RitirataTesto), righe: 2);
        Nota("Ogni turno il mostro prova, in quest'ordine: sfida, evocazione, ritirata (se è in mischia, una volta su tre), incantesimo; altrimenti attacca normalmente.");
        Testo("Codice Inform aggiuntivo (proprietà del mostro, per esperti)", m, nameof(m.CodiceAggiuntivo), righe: 3);
        FineSezioni();
        FondoEntita(m);
    }

    private void MostraTrappola(Trappola t)
    {
        var stanza = _doc.Avventura.Stanze.FirstOrDefault(s => s.Contenuto.Contains(t));
        Sezione("La trappola");
        var uscite = stanza == null ? DirezioniUtil.Tutte.ToList()
            : _doc.Avventura.UsciteDi(stanza).Select(c => Avventura.DirezioneDa(c, stanza)).ToList();
        if (!uscite.Contains(t.Direzione)) uscite.Add(t.Direzione);
        Scelta("Protegge l'uscita verso", t, nameof(t.Direzione), uscite.Select(d => new Voce(d, d.Nome())));
        Numeri(("CD scoprirla", t, nameof(t.CdPercezione)), ("CD disinnescarla", t, nameof(t.CdDisinnesco)), ("CD tiro salvezza", t, nameof(t.CdTiroSalvezza)));
        Scelta("Tiro salvezza su", t, nameof(t.TiroSalvezza), Enum.GetValues<Caratteristica>().Select(c => new Voce(c, c.ToString())));
        Numeri(("Dadi", t, nameof(t.DanniN)), ("Facce", t, nameof(t.DanniD)), ("CD veleno (0 = no)", t, nameof(t.CdVeleno)));
        Scelta("Tipo di danno", t, nameof(t.TipoDanno), TipiDanno);
        Testo("Quando viene scoperta", t, nameof(t.TestoTrovata), righe: 2);
        Testo("Quando scatta", t, nameof(t.TestoScatto), righe: 2);
        Nota("Il personaggio la nota con la Percezione passiva o cercandola (CERCA TRAPPOLE); può DISINNESCARLA o provare a scavalcarla.");
        FondoEntita(t);
    }

    private void FondoEntita(Entita e)
    {
        FineSezioni();
        _dove.Children.Add(new Separator { Margin = new Thickness(0, 14, 0, 6) });
        var riga = new WrapPanel();
        var dup = new Button { Content = "⧉  Duplica", Style = (Style)FindResource("PulsanteBarra") };
        dup.Click += (_, _) => _azioni.Duplica(e);
        var del = new Button { Content = "✖  Elimina", Style = (Style)FindResource("PulsanteBarra") };
        del.Click += (_, _) => _azioni.Elimina(e);
        riga.Children.Add(dup); riga.Children.Add(del);
        _dove.Children.Add(riga);
    }

    /// <summary>«Usato da»: chi richiama l'elemento (porte, reazioni, dialoghi, vittoria…); un clic porta lì.</summary>
    private void SezioneUsatoDa(object elemento)
    {
        var usi = Riferimenti.Di(_doc.Avventura, elemento);
        Sezione("Usato da");
        if (usi.Count == 0) { Nota("Nessun altro elemento lo richiama."); FineSezioni(); return; }
        foreach (var u in usi)
        {
            var uu = u;
            var link = new Hyperlink(new Run(VisitaModello.NomeElemento(_doc.Avventura, u.Elemento))) { Foreground = (Brush)FindResource("Inchiostro"), ToolTip = "Clic per andare all'elemento" };
            link.Click += (_, _) => _doc.Selezione = uu.Elemento;
            var riga = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0), FontSize = 12.5 };
            riga.Inlines.Add(new Run("• "));
            riga.Inlines.Add(link);
            riga.Inlines.Add(new Run(" — " + u.Descrizione) { Foreground = (Brush)FindResource("NotaTesto") });
            _dove.Children.Add(riga);
        }
        FineSezioni();
    }

    private void ApriMenuAggiungi(Button origine, object contenitore)
    {
        var menu = new ContextMenu { PlacementTarget = origine, Placement = PlacementMode.Bottom };
        foreach (var v in _azioni.VociAggiungi(contenitore)) menu.Items.Add(v);
        menu.IsOpen = true;
    }

    private IEnumerable<Voce> Chiavi() =>
        _doc.Avventura.TutteLeEntita().OfType<Oggetto>().Where(o => o.Tipo == TipoOggetto.Chiave)
            .Select(o => new Voce(o.Id, $"{o.Nome}  ({NomeStanzaDi(_doc.Avventura, o)})"));

    private static readonly Voce[] VociAbilita = Enum.GetValues<Abilita>().Select(x => new Voce(x, x.Nome())).ToArray();
    private static readonly Voce[] Generi = { new(Genere.Maschile, "maschile"), new(Genere.Femminile, "femminile") };
    private static readonly Voce[] TipiDanno = Enum.GetValues<TipoDanno>().Select(t => new Voce(t, t.ToString().ToLowerInvariant())).ToArray();

    // ==================================================================
    //  Mattoncini del modulo
    // ==================================================================

    private void Titolo(string testo)
    {
        // Titolo inciso: ombra chiara sotto, rosso scuro sopra
        var g = new Grid { Margin = new Thickness(0, 6, 0, 2), ToolTip = testo };
        TextBlock T(Brush colore, Thickness m) => new()
        {
            Text = testo, FontFamily = (FontFamily)FindResource("FontTitoli"), FontSize = 19, FontWeight = FontWeights.Bold,
            Foreground = colore, Margin = m, TextWrapping = TextWrapping.Wrap,
        };
        g.Children.Add(T((Brush)FindResource("TitoloProprietaOmbra"), new Thickness(0, 1.2, 0, 0)));
        g.Children.Add(T((Brush)FindResource("TitoloProprieta"), new Thickness(0)));
        _dove.Children.Add(g);
        _dove.Children.Add(Fregio());
    }

    private void NuovoDettaglio(Stanza s)
    {
        var d = new DettaglioScena();
        _dettagliAperti.Add(d);
        _doc.Modifica(() => s.Dettagli.Add(d));
        Mostra();
    }

    /// <summary>Chiude la sezione corrente: quello che segue va in fondo al pannello, sempre visibile.</summary>
    private void FineSezioni() => _dove = _pannello;

    private static string TitoloDettaglio(DettaglioScena d) => string.IsNullOrWhiteSpace(d.Parole) ? "(nuovo dettaglio)" : d.Parole;

    /// <summary>Una sezione il cui titolo riassume i valori di <paramref name="fonte"/> e li segue mentre cambiano.</summary>
    private void Sezione(string chiave, INotifyPropertyChanged fonte, Func<string> titolo, bool aperta)
    {
        Sezione(titolo(), chiave, aperta);
        var testa = _testaSezione!;
        PropertyChangedEventHandler h = (_, _) => testa.Text = titolo();
        fonte.PropertyChanged += h;
        _pulizia += () => fonte.PropertyChanged -= h;
    }

    private TextBlock? _testaSezione;

    private void Sezione(string testo, string? nome = null, bool aperta = true)
    {
        var chiave = (_doc.Selezione?.GetType().Name ?? nameof(Avventura)) + "/" + (nome ?? testo);
        FineSezioni();
        _dove.Children.Add(new Border { Child = Fregio(), Margin = new Thickness(0, 8, 0, 0) }); // separatore del tema
        _testaSezione = new TextBlock { Text = testo, Style = (Style)FindResource("SezioneProprieta"), Margin = new Thickness(0), ToolTip = "Clic per aprire o chiudere" };
        _dove = Gruppo(_testaSezione, _sezioni.GetValueOrDefault(chiave, aperta), ora => _sezioni[chiave] = ora);
    }

    /// <summary>Sottosezione di un dettaglio della scena: il titolo segue le parole mentre si scrive.</summary>
    private StackPanel GruppoDettaglio(DettaglioScena d)
    {
        var testa = new TextBlock { Text = TitoloDettaglio(d), FontWeight = FontWeights.SemiBold, Foreground = (Brush)FindResource("Inchiostro"), TextTrimming = TextTrimming.CharacterEllipsis };
        PropertyChangedEventHandler h = (_, _) => testa.Text = TitoloDettaglio(d);
        d.PropertyChanged += h;
        _pulizia += () => d.PropertyChanged -= h;
        return Gruppo(testa, _dettagliAperti.Contains(d), aperto => { if (aperto) _dettagliAperti.Add(d); else _dettagliAperti.Remove(d); });
    }

    /// <summary>Aggiunge in _dove un gruppo richiudibile e restituisce il pannello del suo contenuto.</summary>
    private StackPanel Gruppo(TextBlock testa, bool aperto, Action<bool> cambiato)
    {
        var corpo = new StackPanel { Margin = new Thickness(6, 0, 2, 4) };
        var esp = new Expander { Header = testa, Content = corpo, IsExpanded = aperto, Margin = new Thickness(0, 8, 0, 0) };
        // gli eventi risalgono dai gruppi interni: conta solo quello di questo
        esp.Expanded += (_, e) => { if (e.OriginalSource == esp) cambiato(true); };
        esp.Collapsed += (_, e) => { if (e.OriginalSource == esp) cambiato(false); };
        _dove.Children.Add(esp);
        return corpo;
    }

    /// <summary>Divisore ornamentale: filo d'oro che sfuma ai lati con una losanga al centro.</summary>
    private static UIElement Fregio()
    {
        var g = new Grid { Height = 9, Margin = new Thickness(0, 1, 0, 3), IsHitTestVisible = false };
        var colore = ((SolidColorBrush)Application.Current.FindResource("FregioFilo")).Color;
        var filo = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
        filo.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, colore.R, colore.G, colore.B), 0));
        filo.GradientStops.Add(new GradientStop(colore, 0.25));
        filo.GradientStops.Add(new GradientStop(colore, 0.75));
        filo.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, colore.R, colore.G, colore.B), 1));
        g.Children.Add(new Border { Height = 1, Background = filo, VerticalAlignment = VerticalAlignment.Center });
        g.Children.Add(new Border { Height = 1, Margin = new Thickness(0, 2, 0, 0), Background = (Brush)Application.Current.FindResource("FregioLuce"), VerticalAlignment = VerticalAlignment.Center, Opacity = 0.6 });
        g.Children.Add(new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M 0 4.5 L 4.5 0 L 9 4.5 L 4.5 9 Z"), Fill = (Brush)Application.Current.FindResource("FregioLosanga"),
            Stroke = (Brush)Application.Current.FindResource("FregioLosangaBordo"), StrokeThickness = 0.8, HorizontalAlignment = HorizontalAlignment.Center,
        });
        return g;
    }

    private void Etichetta(string testo)
    {
        if (testo.Length > 0) _dove.Children.Add(new TextBlock { Text = testo, Style = (Style)FindResource("EtichettaCampo") });
    }

    /// <summary>Un'etichetta con un piccolo comando a destra (ingrandire un testo, togliere un effetto).</summary>
    private void Etichetta(string testo, string simbolo, string suggerimento, Action azione)
    {
        var riga = new DockPanel();
        var link = new Hyperlink(new Run(simbolo)) { Foreground = (Brush)FindResource("Inchiostro"), TextDecorations = null, Focusable = false, ToolTip = suggerimento };
        link.Click += (_, _) => azione();
        var b = new TextBlock(link) { FontSize = 11.5, Margin = new Thickness(8, 6, 2, 2), VerticalAlignment = VerticalAlignment.Bottom };
        DockPanel.SetDock(b, Dock.Right);
        riga.Children.Add(b);
        riga.Children.Add(new TextBlock { Text = testo, Style = (Style)FindResource("EtichettaCampo"), VerticalAlignment = VerticalAlignment.Bottom });
        _dove.Children.Add(riga);
    }

    private void Nota(string testo) => _dove.Children.Add(new TextBlock
    {
        Text = testo, TextWrapping = TextWrapping.Wrap, FontStyle = FontStyles.Italic, FontSize = 11.5,
        Foreground = (Brush)FindResource("NotaTesto"), Margin = new Thickness(0, 3, 0, 0),
    });

    private static Binding Lega(object fonte, string prop) => new(prop)
    {
        Source = fonte, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
    };

    private TextBox Testo(string etichetta, object fonte, string prop, int righe = 1)
    {
        var tb = new TextBox();
        if (righe > 1) Etichetta(etichetta, "⤢ ingrandisci", "Scrivi in una finestra grande", () => Ingrandisci(etichetta, tb));
        else Etichetta(etichetta);
        if (righe > 1)
        {
            tb.AcceptsReturn = true;
            tb.TextWrapping = TextWrapping.Wrap;
            tb.MinHeight = 20 * righe;
            tb.MaxHeight = 170;   // i testi lunghi scorrono dentro la casella: i campi sotto restano al loro posto
            tb.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            SpellCheck.SetIsEnabled(tb, true);
            tb.Language = System.Windows.Markup.XmlLanguage.GetLanguage("it-IT");
        }
        tb.SetBinding(TextBox.TextProperty, Lega(fonte, prop));
        tb.GotKeyboardFocus += (_, _) => _doc.Istantanea();
        _dove.Children.Add(tb);
        return tb;
    }

    /// <summary>Apre il testo in una finestra grande; con OK torna nella casella (e si annulla con Ctrl+Z).</summary>
    private void Ingrandisci(string etichetta, TextBox tb)
    {
        var f = new FinestraTesto(etichetta, tb.Text) { Owner = Window.GetWindow(this) };
        if (f.ShowDialog() != true || f.Testo == tb.Text) return;
        _doc.Istantanea();
        tb.Text = f.Testo;
    }

    private void Spunta(string testo, object fonte, string prop) =>
        _dove.Children.Add(Casella(testo, fonte, prop, new Thickness(0, 6, 0, 0)));

    private CheckBox Casella(string testo, object fonte, string prop, Thickness margine)
    {
        var cb = new CheckBox { Content = testo, Margin = margine };
        cb.SetBinding(ToggleButton.IsCheckedProperty, Lega(fonte, prop));
        cb.PreviewMouseLeftButtonDown += (_, _) => _doc.Istantanea();
        return cb;
    }

    /// <summary>I mostri in riserva che il mostro evoca, tutti insieme: una casella per ciascuno.</summary>
    private void Evocati(Mostro m)
    {
        Etichetta("Evoca una volta, tutti insieme, i mostri in riserva");
        var riserva = _doc.Avventura.TutteLeEntita().OfType<Mostro>().Where(x => x.InRiserva && x != m).ToList();
        if (riserva.Count == 0)
        {
            Nota("Nessun mostro in riserva. Aggiungi il mostro da evocare e spunta «In riserva»; per evocarne più d'uno (un negromante con cinque scheletri) duplicalo.");
            return;
        }
        var sp = new StackPanel();
        foreach (var x in riserva)
        {
            var cb = new CheckBox { Content = Gemelli.NomeMostrato(_doc.Avventura, x), IsChecked = m.EvocaIds.Contains(x.Id), Margin = new Thickness(0, 3, 0, 0) };
            cb.PreviewMouseLeftButtonDown += (_, _) => _doc.Istantanea();
            cb.Click += (_, _) =>
            {
                var l = new List<string>(m.EvocaIds);
                if (cb.IsChecked == true) { if (!l.Contains(x.Id)) l.Add(x.Id); } else l.Remove(x.Id);
                m.EvocaIds = l;
            };
            sp.Children.Add(cb);
        }
        _dove.Children.Add(sp);

        // altre copie in un colpo: un pulsante per ogni tipo di mostro in riserva
        Etichetta("Aggiungi altre copie in riserva");
        var quante = new ComboBox { ItemsSource = Enumerable.Range(1, 10).ToList(), SelectedIndex = 0, Width = 60, Margin = new Thickness(0, 0, 8, 4) };
        var riga = new WrapPanel();
        riga.Children.Add(quante);
        foreach (var modello in riserva.DistinctBy(x => x.Nome))
        {
            var b = new Button { Content = $"✚  {modello.Nome}", Style = (Style)FindResource("PulsanteBarra"), Margin = new Thickness(0, 0, 6, 4),
                                 ToolTip = $"Aggiunge le copie di «{modello.Nome}», già in riserva ed evocate da «{m.Nome}»" };
            b.Click += (_, _) => _azioni.AggiungiEvocati(m, modello, (int)quante.SelectedItem);
            riga.Children.Add(b);
        }
        _dove.Children.Add(riga);
    }

    private CheckBox Bit(string testo, Func<int> get, Action<int> set, int bit)
    {
        var cb = new CheckBox { Content = testo, IsChecked = (get() & bit) != 0, Margin = new Thickness(0, 3, 12, 0) };
        cb.PreviewMouseLeftButtonDown += (_, _) => _doc.Istantanea();
        cb.Click += (_, _) => set(cb.IsChecked == true ? get() | bit : get() & ~bit);
        return cb;
    }

    private void Scelta(string etichetta, object fonte, string prop, IEnumerable<Voce> voci)
    {
        Etichetta(etichetta);
        var lista = voci.ToList();
        var cb = ComboScelta(fonte, prop, lista, double.NaN);
        if (lista.Count > 12) _dove.Children.Add(FiltroElenco(cb, lista));
        _dove.Children.Add(cb);
    }

    /// <summary>
    /// Casella che filtra un elenco lungo (verbi delle reazioni, stanze, oggetti…): la voce scelta resta sempre nell'elenco,
    /// così il filtro non cambia il valore. Invio apre l'elenco filtrato.
    /// </summary>
    private Grid FiltroElenco(ComboBox cb, List<Voce> lista)
    {
        var vista = System.Windows.Data.CollectionViewSource.GetDefaultView(lista);
        cb.ItemsSource = vista;
        var box = new TextBox { Margin = new Thickness(0, 0, 0, 2), FontSize = 11.5, ToolTip = "Scrivi per filtrare l'elenco qui sotto; Invio lo apre" };
        var scritta = new TextBlock { Text = "🔍  filtra l'elenco…", FontSize = 11.5, Foreground = (Brush)FindResource("TestoTenue"), Margin = new Thickness(6, 2, 0, 0), IsHitTestVisible = false };
        box.TextChanged += (_, _) =>
        {
            scritta.Visibility = box.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            var f = box.Text.Trim();
            vista.Filter = f.Length == 0 ? null : o => ReferenceEquals(o, cb.SelectedItem) || Operazioni.Corrisponde(((Voce)o).Testo, f);
        };
        box.KeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.Enter) { cb.Focus(); cb.IsDropDownOpen = true; e.Handled = true; }
            else if (e.Key == System.Windows.Input.Key.Escape) { box.Clear(); e.Handled = true; }
        };
        var g = new Grid { Margin = new Thickness(0, 2, 0, 0) };
        g.Children.Add(box);
        g.Children.Add(scritta);
        return g;
    }

    private ComboBox ComboScelta(object fonte, string prop, IEnumerable<Voce> voci, double larghezza)
    {
        var cb = new ComboBox { ItemsSource = voci.ToList(), DisplayMemberPath = nameof(Voce.Testo), SelectedValuePath = nameof(Voce.Valore), Width = larghezza };
        var lega = Lega(fonte, prop);
        lega.Converter = NullVuoto.Unico;
        cb.SetBinding(Selector.SelectedValueProperty, lega);
        cb.DropDownOpened += (_, _) => _doc.Istantanea();
        return cb;
    }

    /// <summary>«(nessuna)» è la stringa vuota nell'elenco e null nel modello.</summary>
    private sealed class NullVuoto : IValueConverter
    {
        public static readonly NullVuoto Unico = new();
        public object Convert(object? v, Type t, object? p, System.Globalization.CultureInfo c) => v ?? "";
        public object? ConvertBack(object? v, Type t, object? p, System.Globalization.CultureInfo c) => v is "" ? null : v;
    }

    private void Riferimento(string etichetta, object fonte, string prop, IEnumerable<Voce> voci, string? nessuna = null)
    {
        var lista = voci.ToList();
        if (nessuna != null) lista.Insert(0, new Voce("", nessuna));   // non null: WPF lascerebbe vuota la casella
        Scelta(etichetta, fonte, prop, lista);
    }

    /// <summary>Più campi numerici sulla stessa riga.</summary>
    private void Numeri(params (string Etichetta, object Fonte, string Prop)[] campi)
    {
        var w = new WrapPanel();
        foreach (var (et, fonte, prop) in campi)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 0, 10, 0) };
            if (et.Length > 0) sp.Children.Add(new TextBlock { Text = et, Style = (Style)FindResource("EtichettaCampo") });
            var tb = new TextBox { Width = 72, HorizontalContentAlignment = HorizontalAlignment.Right };
            tb.SetBinding(TextBox.TextProperty, Lega(fonte, prop));
            tb.GotKeyboardFocus += (_, _) => _doc.Istantanea();
            sp.Children.Add(tb);
            w.Children.Add(sp);
        }
        _dove.Children.Add(w);
    }

    private void ApriDialogo(Mostro m)
    {
        new FinestraDialogo(_doc, m).ShowDialog();
        Mostra();
    }

    private Button Pulsante(string testo, Action? azione)
    {
        var b = new Button { Content = testo, Style = (Style)FindResource("PulsanteBarra"), HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 3, 0, 0) };
        if (azione != null) b.Click += (_, _) => azione();
        _dove.Children.Add(b);
        return b;
    }
}
