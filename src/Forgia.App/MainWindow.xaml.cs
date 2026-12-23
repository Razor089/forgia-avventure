using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Catalogo;
using Forgia.Core.Compilazione;
using Forgia.Core.Esportazione;
using Forgia.Core.Generazione;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;
using Forgia.Core.Salvataggio;
using Forgia.Core.Validazione;
using Microsoft.Win32;

namespace Forgia.App;

public partial class MainWindow : Window
{
    private readonly Documento _doc;
    private readonly Azioni _azioni;
    private readonly MappaEditor _mappa;
    private readonly EditorProprieta _proprieta;
    private readonly Impostazioni _impostazioni = Impostazioni.Carica();
    public Impostazioni Impostazioni => _impostazioni;
    private bool _sincronizzaAlbero;
    private bool _aggiornamentoPianificato;
    private string? _ultimoGioco;
    private bool _compilazioneInCorso;
    private readonly Recupero _recupero = new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Forgia", "recupero"));
    private readonly System.Windows.Threading.DispatcherTimer _timerRecupero = new() { Interval = TimeSpan.FromSeconds(60) };
    private readonly System.Windows.Threading.DispatcherTimer _timerControllo = new() { Interval = TimeSpan.FromMilliseconds(800) };

    public MainWindow()
    {
        InitializeComponent();
        Operazioni.Personale = BestiarioPersonale.Carica(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Forgia", "bestiario.json"));
        _doc = new Documento(Esempi.NuovaVuota());
        _azioni = new Azioni(_doc);
        _azioni.Conferma = domanda => Task.FromResult(MessageBox.Show(this, domanda, "Forgia", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes);
        _mappa = new MappaEditor(_doc, _azioni);
        _mappa.GiocaDa += GiocaDaStanza;
        if (_impostazioni.LarghezzaProprieta is { } larghezza) ColonnaProprieta.Width = new GridLength(Math.Clamp(larghezza, 240, 900));
        _proprieta = new EditorProprieta(_doc, _azioni);
        ContenitoreMappa.Content = _mappa;
        ContenitoreProprieta.Content = _proprieta;

        _doc.StrutturaCambiata += () => { _mappa.Ricostruisci(); PianificaAggiornamento(); AdattaAlTipo(); PianificaControllo(); };
        _doc.ContenutoCambiato += () => { _mappa.PianificaRicostruzione(); PianificaAggiornamento(); PianificaControllo(); };
        _timerControllo.Tick += (_, _) => { _timerControllo.Stop(); ControlloContinuo(); };
        _timerRecupero.Tick += (_, _) => _recupero.Aggiorna(_doc);
        _timerRecupero.Start();
        _doc.SelezioneCambiata += SelezioneCambiata;
        _doc.StatoCambiato += AggiornaTitolo;

        Albero.SelectedItemChanged += Albero_SelectedItemChanged;
        ContenitoreRicercaAlbero.Content = CasellaRicerca("🔍  Cerca stanze, personaggi, oggetti…",
            "Filtra l'elenco: nome, sinonimi o tipo (mostro, pozione, porta…). Esc per svuotare", t => { _filtroAlbero = t; AggiornaAlbero(); });
        ContenitoreRicercaStrumenti.Content = CasellaRicerca("🔍  Cerca nella casella…",
            "Filtra personaggi, mostri, oggetti, armi e armature. Esc per svuotare", FiltraStrumenti);
        _proprieta.MappeRichieste += EsportaMappe;
        CostruisciStrumenti();
        PreviewKeyDown += Tasti;
        Closing += Chiusura;

        // Apertura con doppio clic su un file .forgia
        var argomenti = Environment.GetCommandLineArgs();
        if (argomenti.Length > 1 && File.Exists(argomenti[1])) Loaded += (_, _) => { if (!OffriRecupero()) ApriFile(argomenti[1]); };
        else if (!argomenti.Contains("--autotest"))
            ContentRendered += (_, _) => { if (!OffriRecupero() && _impostazioni.MostraNuovoProgetto) NuovoProgetto(avvio: true); };
        if (argomenti.Length > 2 && argomenti[1] == "--autotest") Loaded += (_, _) => Autotest(argomenti[2]);

        VoceAggiornamenti.IsChecked = _impostazioni.CercaAggiornamenti;
        if (_impostazioni.CercaAggiornamenti && !argomenti.Contains("--autotest")) Loaded += async (_, _) => await CercaAggiornamenti(false);

        VoceSchedaVideo.IsChecked = _impostazioni.UsaSchedaVideo;
        CostruisciMenuTemi();
        AdattaAlTipo();
        _proprieta.Mostra();
        AggiornaAlbero();
        AggiornaTitolo();
        AggiornaConteggi();
        ControlloContinuo();
    }

    // ==================================================================
    //  Copia di recupero e controllo continuo
    // ==================================================================

    /// <summary>All'avvio: se Forgia si era chiuso senza salvare, propone di riprendere il lavoro. True se l'ha ripreso.</summary>
    private bool OffriRecupero()
    {
        var cartella = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Forgia", "recupero");
        foreach (var c in Recupero.Rimaste(cartella))
        {
            var dove = c.PercorsoOriginale != null ? $"\n({c.PercorsoOriginale})" : "\n(non era ancora stata salvata)";
            var r = MessageBox.Show(this, $"Forgia si è chiuso senza salvare «{c.Titolo}»{dove}.\n\nC'è una copia di recupero del {c.Data:d MMMM yyyy, HH:mm}: vuoi riprendere da lì?\n\n" +
                                          "Sì: apre la copia (poi salvala). No: la copia viene eliminata.", "Recupera il lavoro", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (r == MessageBoxResult.Cancel) return false;
            if (r == MessageBoxResult.No) { c.Cancella(); continue; }
            try
            {
                _doc.Carica(c.Carica(), c.PercorsoOriginale, modificata: true);
                c.Cancella();
                _recupero.Aggiorna(_doc);
                _mappa.Centra();
                Stato("Recuperata la copia di «" + c.Titolo + "»: salvala con Ctrl+S.");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Impossibile leggere la copia di recupero:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        return false;
    }

    private void PianificaControllo()
    {
        _timerControllo.Stop();
        _timerControllo.Start();
    }

    /// <summary>La spia nella barra di stato: errori e avvisi del controllo, aggiornati poco dopo ogni modifica.</summary>
    private void ControlloContinuo()
    {
        List<Problema> problemi;
        try { problemi = Validatore.Controlla(_doc.Avventura).ToList(); }
        catch { return; }
        int errori = problemi.Count(p => p.Gravita == Gravita.Errore), avvisi = problemi.Count(p => p.Gravita == Gravita.Avviso);
        StatoControllo.Text = errori + avvisi == 0 ? "✔ nessun problema" : $"✖ {errori}   ⚠ {avvisi}";
        StatoControllo.FontWeight = errori > 0 ? FontWeights.Bold : FontWeights.Normal;
        if (_elencoDalControllo) { MostraProblemi(problemi, Array.Empty<MessaggioCompilatore>(), porta: false); _elencoDalControllo = true; }
    }

    private void StatoControllo_Click(object sender, MouseButtonEventArgs e) => Controlla_Click(sender, e);

    // ==================================================================
    //  Aggiornamenti dell'interfaccia
    // ==================================================================

    private void PianificaAggiornamento()
    {
        if (_aggiornamentoPianificato) return;
        _aggiornamentoPianificato = true;
        Dispatcher.BeginInvoke(() =>
        {
            _aggiornamentoPianificato = false;
            AggiornaAlbero();
            AggiornaConteggi();
        }, System.Windows.Threading.DispatcherPriority.Background);
    }

    private void AggiornaTitolo()
    {
        var file = _doc.Percorso != null ? Path.GetFileName(_doc.Percorso) : "non salvata";
        Title = $"Forgia — {_doc.Avventura.Titolo} ({file}){(_doc.Modificato ? " *" : "")}";
        TitoloMappa.Content = "Mappa — " + _doc.Avventura.Titolo;
        PulsanteAnnulla.IsEnabled = _doc.PuoAnnullare;
        PulsanteRipeti.IsEnabled = _doc.PuoRipetere;
    }

    private void AggiornaConteggi()
    {
        var a = _doc.Avventura;
        var tutte = a.TutteLeEntita().ToList();
        if (a.Classica)
            StatoConteggi.Text = $"Stanze: {a.Stanze.Count}   Uscite: {a.Collegamenti.Count}   Cose: {tutte.OfType<Cosa>().Count()}   " +
                                 $"Personaggi: {tutte.OfType<Persona>().Count()}   Punti: {Forgia.Core.Generazione.GeneratoreClassico.PunteggioMassimo(a)}";
        else
        StatoConteggi.Text = $"Stanze: {a.Stanze.Count}   Uscite: {a.Collegamenti.Count}   Mostri: {tutte.OfType<Mostro>().Count()}   " +
                             $"Oggetti: {tutte.OfType<Oggetto>().Count()}   Trappole: {tutte.OfType<Trappola>().Count()}";
        AggiornaTitolo();
    }

    private void Stato(string testo) => StatoMessaggio.Text = testo;

    private void SelezioneCambiata()
    {
        SelezionaNellAlbero(_doc.Selezione);
        _mappa.MostraSelezione();
    }

    // ==================================================================
    //  Esploratore (albero)
    // ==================================================================

    private string _filtroAlbero = "";

    /// <summary>Casella di ricerca con il testo di aiuto in trasparenza; Esc la svuota.</summary>
    private Grid CasellaRicerca(string segnaposto, string aiuto, Action<string> cambiato)
    {
        var box = new TextBox { Margin = new Thickness(4, 3, 4, 3), ToolTip = aiuto };
        var scritta = new TextBlock { Text = segnaposto, Foreground = (Brush)FindResource("TestoTenue"), Margin = new Thickness(10, 5, 0, 0), IsHitTestVisible = false };
        box.TextChanged += (_, _) => { scritta.Visibility = box.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed; cambiato(box.Text.Trim()); };
        box.KeyDown += (_, e) => { if (e.Key == Key.Escape && box.Text.Length > 0) { box.Clear(); e.Handled = true; } };
        var g = new Grid();
        g.Children.Add(box);
        g.Children.Add(scritta);
        return g;
    }

    private bool Trovata(Entita e) => Operazioni.Corrisponde($"{e.Nome} {e.Sinonimi} {Icone.NomeTipo(e)}", _filtroAlbero)
                                      || e.Figli().Any(Trovata);

    private void AggiornaAlbero()
    {
        _sincronizzaAlbero = true;
        Albero.Items.Clear();
        var a = _doc.Avventura;
        bool filtro = _filtroAlbero.Length > 0;
        var radice = Nodo($"📜  {a.Titolo}", null, true);
        foreach (var s in a.Stanze.OrderBy(s => s.Nome))
        {
            bool stanzaTrovata = Operazioni.Corrisponde(s.Nome + " stanza", _filtroAlbero);
            var contenuto = s.Contenuto.Where(e => !filtro || stanzaTrovata || Trovata(e)).ToList();
            if (filtro && !stanzaTrovata && contenuto.Count == 0) continue;
            var ns = Nodo($"{(a.StanzaInizialeId == s.Id ? "★" : "▢")}  {s.Nome}", s, false);
            foreach (var e in contenuto) AggiungiNodo(ns, e);
            if (filtro) EspandiTutto(ns);
            radice.Items.Add(ns);
        }
        var collegamenti = a.Collegamenti.Where(c => !filtro || Operazioni.Corrisponde(
            $"{a.TrovaStanza(c.DaStanzaId)?.Nome} {a.TrovaStanza(c.AStanzaId)?.Nome} {c.Direzione.Nome()} {c.Porta?.Nome} uscita porta", _filtroAlbero)).ToList();
        if (collegamenti.Count > 0)
        {
            var uscite = Nodo($"⇄  Uscite ({collegamenti.Count})", "uscite", false);
            uscite.IsExpanded = filtro;
            foreach (var c in collegamenti)
            {
                var da = a.TrovaStanza(c.DaStanzaId)?.Nome; var verso = a.TrovaStanza(c.AStanzaId)?.Nome;
                uscite.Items.Add(Nodo($"{da} → {c.Direzione.Nome()} → {verso}{(c.Porta != null ? "  🚪" : "")}", c, false));
            }
            radice.Items.Add(uscite);
        }
        if (filtro && radice.Items.Count == 0)
            radice.Items.Add(new TreeViewItem { Header = "Nessun elemento trovato.", IsEnabled = false, FontStyle = FontStyles.Italic });
        Albero.Items.Add(radice);
        _sincronizzaAlbero = false;
        SelezionaNellAlbero(_doc.Selezione);
    }

    private static void EspandiTutto(TreeViewItem n)
    {
        n.IsExpanded = true;
        foreach (var f in n.Items.OfType<TreeViewItem>()) EspandiTutto(f);
    }

    private void AggiungiNodo(TreeViewItem padre, Entita e)
    {
        var n = Nodo($"{Icone.Simbolo(e)}  {Gemelli.NomeMostrato(_doc.Avventura, e)}", e, false);
        foreach (var f in e.Figli()) AggiungiNodo(n, f);
        padre.Items.Add(n);
    }

    private TreeViewItem Nodo(string testo, object? tag, bool grassetto)
    {
        var suggerimento = tag switch
        {
            Stanza => $"{testo.Trim()}\nStanza · clic per selezionarla, tasto destro per il menu",
            Entita e => $"{testo.Trim()}\n{Icone.NomeTipo(e)} · clic per selezionarlo, tasto destro per il menu",
            Collegamento => $"{testo.Trim()}\nUscita · clic per modificarla, tasto destro per il menu",
            "uscite" => "Tutte le uscite tra le stanze",
            _ => $"{testo.Trim()}\nL'avventura: clic per modificarne titolo, testi, avanzamento e vittoria",
        };
        var n = new TreeViewItem
        {
            Header = new TextBlock { Text = testo, TextTrimming = TextTrimming.CharacterEllipsis, ToolTip = suggerimento },
            Tag = tag, FontWeight = grassetto ? FontWeights.Bold : FontWeights.Normal,
        };
        n.MouseRightButtonUp += (s, e) =>
        {
            if (!ReferenceEquals(s, e.Source) && e.OriginalSource is FrameworkElement fe && FindParent(fe) != n) return;
            ContextMenu? menu = n.Tag switch
            {
                Entita en => _mappa.MenuEntita(en), Stanza st => _mappa.MenuStanza(st), Collegamento co => _mappa.MenuCollegamento(co), _ => null
            };
            if (menu == null) return;
            _doc.Selezione = n.Tag;
            menu.IsOpen = true; e.Handled = true;
        };
        return n;
    }

    private static TreeViewItem? FindParent(DependencyObject d)
    {
        while (d != null && d is not TreeViewItem) d = VisualTreeHelper.GetParent(d);
        return d as TreeViewItem;
    }

    private void Albero_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (_sincronizzaAlbero) return;
        if (e.NewValue is TreeViewItem { Tag: var tag })
        {
            if (tag is string) return;
            _doc.Selezione = tag;
        }
    }

    private void SelezionaNellAlbero(object? sel)
    {
        _sincronizzaAlbero = true;
        try
        {
            foreach (TreeViewItem n in Albero.Items)
            {
                var trovato = Trova(n, sel);
                if (trovato != null) { trovato.IsSelected = true; trovato.BringIntoView(); break; }
            }
        }
        finally { _sincronizzaAlbero = false; }
    }

    private static TreeViewItem? Trova(TreeViewItem n, object? sel)
    {
        if (ReferenceEquals(n.Tag, sel)) return n;
        foreach (TreeViewItem f in n.Items)
        {
            var t = Trova(f, sel);
            if (t != null) return t;
        }
        return null;
    }

    // ==================================================================
    //  Casella degli strumenti
    // ==================================================================

    private readonly List<(Border Voce, string Testo, Expander Gruppo)> _vociStrumenti = new();
    private string _filtroStrumenti = "";

    private void FiltraStrumenti(string filtro)
    {
        _filtroStrumenti = filtro;
        if (_cercaMostri != null) _cercaMostri.Text = filtro;   // i mostri si cercano nel bestiario
        ApplicaFiltroStrumenti();
    }

    private void ApplicaFiltroStrumenti()
    {
        bool filtro = _filtroStrumenti.Length > 0;
        foreach (var (voce, testo, _) in _vociStrumenti)
            voce.Visibility = Operazioni.Corrisponde(testo, _filtroStrumenti) ? Visibility.Visible : Visibility.Collapsed;
        foreach (var g in PannelloStrumenti.Children.OfType<Expander>())
        {
            var mie = _vociStrumenti.Where(v => v.Gruppo == g).ToList();
            if (mie.Count == 0) continue;   // i mostri: risultati della loro ricerca
            bool qualcuna = mie.Any(v => v.Voce.Visibility == Visibility.Visible);
            g.Visibility = qualcuna ? Visibility.Visible : Visibility.Collapsed;
            if (filtro && qualcuna) g.IsExpanded = true;
        }
    }

    private void CostruisciStrumenti()
    {
        PannelloStrumenti.Children.Clear();
        _vociStrumenti.Clear();
        if (_doc.Avventura.Classica)
        {
            foreach (var (g, aperto, voci) in Operazioni.CasellaStrumentiClassica()) Gruppo(g, aperto, voci);
            return;
        }
        Gruppo("Struttura", true, ("▢", "Stanza", "stanza"));
        Gruppo("Personaggi", false, Catalogo.ModelliPersonaggi.Select(m => ("☺", $"{Azioni.Maiuscola(m.Nome)}  ·  GS {m.GradoSfidaTesto}", "personaggio:" + m.Chiave)).ToArray());
        SezioneMostri();
        Gruppo("Oggetti", true,
            new[] { TipoOggetto.Generico, TipoOggetto.Pozione, TipoOggetto.Chiave, TipoOggetto.Monete, TipoOggetto.Forziere, TipoOggetto.Meccanismo, TipoOggetto.Fulcro,
                    TipoOggetto.AcquaSanta, TipoOggetto.FuocoAlchimista, TipoOggetto.PiedeDiPorco, TipoOggetto.Scudo, TipoOggetto.Scenario }
            .Select(t => (Icone.Simbolo(t), Icone.NomeTipo(t), "oggetto:" + t)).Append(("⚠", "Trappola", "trappola")).ToArray());
        Gruppo("Armi", false, Catalogo.Armi.Select(w => ("⚔", Azioni.Maiuscola(w.Nome), "arma:" + w.Chiave)).ToArray());
        Gruppo("Armature", false, Catalogo.Armature.Select(w => ("⛨", $"{Azioni.Maiuscola(w.Nome)}  ·  CA {w.CaBase}", "armatura:" + w.Chiave)).ToArray());
    }

    private void Gruppo(string titolo, bool aperto, params (string Icona, string Nome, string Codice)[] voci)
    {
        var sp = new StackPanel();
        var gruppo = AggiungiGruppo(titolo, aperto, sp);
        foreach (var (icona, nome, codice) in voci)
        {
            var v = VoceStrumento(icona, nome, codice);
            sp.Children.Add(v);
            _vociStrumenti.Add((v, $"{nome} {titolo}", gruppo));
        }
        if (_filtroStrumenti.Length > 0) ApplicaFiltroStrumenti();
    }

    private Expander AggiungiGruppo(string titolo, bool aperto, UIElement contenuto)
    {
        var e = new Expander
        {
            Header = TestataGruppo(titolo),
            IsExpanded = aperto, Content = contenuto, Margin = new Thickness(4, 4, 4, 0),
        };
        PannelloStrumenti.Children.Add(e);
        return e;
    }

    /// <summary>Titolo di un gruppo, con il medaglione se il tema ne ha uno (Classico).</summary>
    private FrameworkElement TestataGruppo(string titolo)
    {
        var testo = new TextBlock { Text = titolo, FontFamily = (FontFamily)FindResource("FontTitoli"), FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("TitoloSezione"), VerticalAlignment = VerticalAlignment.Center };
        var riga = new StackPanel { Orientation = Orientation.Horizontal, ToolTip = $"{titolo}: clic per aprire o chiudere il gruppo" };
        if (TryFindResource("Medaglione" + (titolo == "Cose" ? "Oggetti" : titolo)) is ImageSource medaglione)
            riga.Children.Add(new Image { Source = medaglione, Width = 40, Height = 40, Margin = new Thickness(-3, -5, 8, -6) });
        riga.Children.Add(testo);
        return riga;
    }

    /// <summary>Voce della casella strumenti: si trascina sulla mappa o si clicca per aggiungerla alla stanza selezionata.</summary>
    private Border VoceStrumento(string icona, string nome, string codice, string? tooltip = null)
    {
        var voce = new Border
        {
            Style = (Style)FindResource("VoceStrumenti"),
            Child = MappaEditor.ConSimbolo($"{icona}   {nome}", (Brush)FindResource("Inchiostro"), 13),
            ToolTip = tooltip ?? (codice == "stanza" ? "Trascina sulla mappa per creare una stanza" : "Trascina su una stanza, o clicca per aggiungerlo alla stanza selezionata"),
        };
        Point? inizio = null;
        voce.MouseLeftButtonDown += (_, e) => { inizio = e.GetPosition(voce); };
        voce.MouseMove += (_, e) =>
        {
            if (inizio == null || e.LeftButton != MouseButtonState.Pressed) return;
            var d = e.GetPosition(voce) - inizio.Value;
            if (Math.Abs(d.X) + Math.Abs(d.Y) < 5) return;
            inizio = null;
            DragDrop.DoDragDrop(voce, new DataObject(MappaEditor.FormatoTrascinamento, codice), DragDropEffects.Copy);
        };
        voce.MouseLeftButtonUp += (_, _) =>
        {
            if (inizio == null) return;
            inizio = null;
            ClicStrumento(codice);
        };
        return voce;
    }

    // ------------------------------------------------------------------
    //  Mostri: ricerca nel bestiario (SRD + personali)
    // ------------------------------------------------------------------
    private TextBox? _cercaMostri;
    private StackPanel? _risultatiMostri;

    private void SezioneMostri()
    {
        var sp = new StackPanel();
        _cercaMostri = new TextBox { Margin = new Thickness(4, 2, 4, 2), ToolTip = "Nome italiano o inglese, tipo (non morto, drago…) oppure «gs 3»" };
        var segnaposto = new TextBlock { Text = "🔍  Cerca un mostro…", Foreground = (Brush)FindResource("TestoTenue"), Margin = new Thickness(10, 4, 0, 0), IsHitTestVisible = false };
        var griglia = new Grid();
        griglia.Children.Add(_cercaMostri);
        griglia.Children.Add(segnaposto);
        _cercaMostri.TextChanged += (_, _) => { segnaposto.Visibility = string.IsNullOrEmpty(_cercaMostri.Text) ? Visibility.Visible : Visibility.Collapsed; AggiornaRisultatiMostri(); };
        sp.Children.Add(griglia);
        var nuovo = new Button { Content = "✚  Crea un mostro…", ToolTip = "Apre il bestiario personale con un mostro nuovo", Style = (Style)FindResource("PulsanteBarra"), HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(4, 0, 4, 2) };
        nuovo.Click += (_, _) => ApriBestiario(nuovoMostro: true);
        sp.Children.Add(nuovo);
        _risultatiMostri = new StackPanel();
        sp.Children.Add(_risultatiMostri);
        AggiungiGruppo("Mostri", true, sp);
        AggiornaRisultatiMostri();
    }

    private void AggiornaRisultatiMostri()
    {
        if (_risultatiMostri == null || _cercaMostri == null) return;
        _risultatiMostri.Children.Clear();
        const int massimo = 60;
        var trovati = Operazioni.CercaMostri(_cercaMostri.Text).ToList();
        foreach (var m in trovati.Take(massimo))
        {
            bool personale = m.Chiave.StartsWith("personale:");
            _risultatiMostri.Children.Add(VoceStrumento(personale ? "★" : "☠", $"{Azioni.Maiuscola(m.Nome)}  ·  GS {m.GradoSfidaTesto}", "mostro:" + m.Chiave,
                personale ? "Mostro del tuo bestiario personale" : $"{m.NomeInglese} · {m.Tipo}, taglia {m.Taglia}"));
        }
        var nota = trovati.Count == 0 ? "Nessun mostro trovato."
                 : trovati.Count > massimo ? $"… e altri {trovati.Count - massimo}: affina la ricerca."
                 : $"{trovati.Count} mostri.";
        _risultatiMostri.Children.Add(new TextBlock { Text = nota, FontStyle = FontStyles.Italic, Foreground = (Brush)FindResource("TestoTenue"), Margin = new Thickness(8, 2, 4, 4), TextWrapping = TextWrapping.Wrap });
    }

    private void ApriBestiario(bool nuovoMostro = false)
    {
        var w = new FinestraBestiario(Operazioni.Personale!) { Owner = this };
        if (nuovoMostro) w.Loaded += (_, _) => w.NuovoMostro();
        w.ShowDialog();
        AggiornaRisultatiMostri();
    }

    private void Bestiario_Click(object sender, RoutedEventArgs e) => ApriBestiario();

    private void ClicStrumento(string codice)
    {
        if (codice == "stanza") { NuovaStanza_Click(this, new RoutedEventArgs()); return; }
        var stanza = _doc.Selezione switch
        {
            Stanza s => s,
            Entita e => _doc.Avventura.Stanze.FirstOrDefault(s => s.Contenuto.SelectMany(x => x.ConDiscendenti()).Contains(e)),
            _ => null
        };
        if (stanza == null) { Stato("Seleziona prima una stanza, oppure trascina l'elemento sulla mappa."); return; }
        var nuova = MappaEditor.CreaDaCodice(codice);
        if (nuova != null) { _azioni.Aggiungi(stanza, nuova); Stato($"Aggiunto «{nuova.Nome}» a «{stanza.Nome}»."); }
    }

    // ==================================================================
    //  Tastiera
    // ==================================================================

    private void Tasti(object sender, KeyEventArgs e)
    {
        bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) != 0;
        bool scrivendo = Keyboard.FocusedElement is TextBox;
        switch (e.Key)
        {
            case Key.F5: Gioca_Click(this, e); e.Handled = true; break;
            case Key.F6: Compila_Click(this, e); e.Handled = true; break;
            case Key.F7: Controlla_Click(this, e); e.Handled = true; break;
            case Key.F1: Guida_Click(this, e); e.Handled = true; break;
            case Key.N when ctrl: Nuovo_Click(this, e); e.Handled = true; break;
            case Key.O when ctrl: Apri_Click(this, e); e.Handled = true; break;
            case Key.S when ctrl: Salva_Click(this, e); e.Handled = true; break;
            case Key.Z when ctrl && !scrivendo: _doc.Annulla(); e.Handled = true; break;
            case Key.Y when ctrl && !scrivendo: _doc.Ripeti(); e.Handled = true; break;
            case Key.D when ctrl && !scrivendo: _azioni.Duplica(_doc.Selezione); e.Handled = true; break;
            case Key.H when ctrl: CercaSostituisci_Click(this, e); e.Handled = true; break;
            case Key.Delete when !scrivendo: _azioni.Elimina(_doc.Selezione); e.Handled = true; break;
            case Key.D0 or Key.NumPad0 when ctrl: _mappa.Centra(); e.Handled = true; break;
            case Key.OemPlus or Key.Add when ctrl: _mappa.Zoom(1.2); e.Handled = true; break;
            case Key.OemMinus or Key.Subtract when ctrl: _mappa.Zoom(1 / 1.2); e.Handled = true; break;
        }
    }

    // ==================================================================
    //  File
    // ==================================================================

    private bool ConfermaAbbandono()
    {
        if (!_doc.Modificato) return true;
        var r = MessageBox.Show(this, $"Vuoi salvare le modifiche a «{_doc.Avventura.Titolo}»?", "Forgia",
            MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (r == MessageBoxResult.Cancel) return false;
        if (r == MessageBoxResult.Yes) return SalvaDocumento(false);
        return true;
    }

    private void Nuovo_Click(object sender, RoutedEventArgs e) => NuovoProgetto(avvio: false);

    /// <summary>La finestra «Nuovo progetto»: avventura con le regole della quinta edizione, classica, un esempio o un file.</summary>
    private void NuovoProgetto(bool avvio)
    {
        if (!avvio && !ConfermaAbbandono()) return;
        var w = new FinestraNuovoProgetto(_impostazioni, avvio) { Owner = this };
        var scelta = w.ShowDialog();
        Activate();
        if (scelta != true) return;
        if (w.ApriFile) { Apri(); return; }
        if (w.FileRecente != null) { ApriFile(w.FileRecente); return; }
        if (w.Avventura == null) return;
        _doc.Carica(w.Avventura, null);
        _mappa.Centra();
        Stato(w.Messaggio);
    }

    private void NuovoEsempioFaro_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        _doc.Carica(Esempi.FaroDiCapoNebbia(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio classico «Il Faro di Capo Nebbia». Premi F5 per giocarlo.");
    }

    private void NuovoEsempioValdombra_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        _doc.Carica(Esempi.OrologioDiValdombra(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio classico «L'orologio di Valdombra», il tutorial del capitolo 15. Premi F5 per giocarlo.");
    }

    private void NuovoEsempioCampana_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        _doc.Carica(Esempi.CampanaDeiSetteVenti(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio classico «La campana dei sette venti». Premi F5 per giocarlo; la soluzione è nel manuale.");
    }

    private bool? _classicaMostrata;

    /// <summary>Casella strumenti e menu cambiano con il tipo di avventura (quinta edizione o classica).</summary>
    private void AdattaAlTipo()
    {
        bool classica = _doc.Avventura.Classica;
        if (_classicaMostrata == classica) return;
        _classicaMostrata = classica;
        CostruisciStrumenti();
        var soloDnd = classica ? Visibility.Collapsed : Visibility.Visible;
        VoceMappeTavolo.Visibility = PulsanteMappeTavolo.Visibility = VoceBestiario.Visibility = soloDnd;
    }

    private void NuovoEsempio_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        _doc.Carica(Esempi.CriptaDelBosco(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio «La Cripta del Bosco». Premi F5 per giocarlo.");
    }

    private void NuovoEsempioRocca_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        _doc.Carica(Esempi.RoccaCorvina(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio «Le Segrete di Rocca Corvina». Premi F5 per giocarlo.");
    }

    private void NuovoEsempioSestaLama_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        _doc.Carica(Esempi.SestaLama(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio «La Sesta Lama». Premi F5 per giocarlo.");
    }

    private void NuovoEsempioMulino_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        _doc.Carica(Esempi.MulinoDeiLupi(), null);
        _mappa.Centra();
        Stato("Caricato «Il Mulino dei Lupi», l'avventura del tutorial (capitolo 5 del manuale). Premi F5 per giocarla.");
    }

    private void Apri_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfermaAbbandono()) return;
        Apri();
    }

    private void Apri()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Avventure di Forgia (*.forgia)|*.forgia|Tutti i file|*.*",
            InitialDirectory = _impostazioni.UltimaCartella ?? (Directory.Exists(Strumenti.CartellaEsempi) ? Strumenti.CartellaEsempi : ""),
        };
        if (dlg.ShowDialog(this) == true) ApriFile(dlg.FileName);
    }

    private void ApriFile(string percorso)
    {
        try
        {
            _doc.Carica(FileAvventura.Carica(percorso), percorso);
            if (!Strumenti.NellaCartellaApp(percorso))
            {
                _impostazioni.UltimaCartella = Path.GetDirectoryName(percorso);
                Recenti.Aggiungi(_impostazioni.Recenti, percorso);
            }
            _impostazioni.Salva();
            _recupero.Aggiorna(_doc);
            _mappa.Centra();
            Stato("Aperto " + percorso);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile aprire il file:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Salva_Click(object sender, RoutedEventArgs e) => SalvaDocumento(false);
    private void SalvaConNome_Click(object sender, RoutedEventArgs e) => SalvaDocumento(true);

    private bool SalvaDocumento(bool conNome)
    {
        var percorso = _doc.Percorso;
        // un file aperto dalla cartella del programma (gli esempi) andrebbe perso al primo aggiornamento
        if (conNome || percorso == null || Strumenti.NellaCartellaApp(percorso))
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Avventure di Forgia (*.forgia)|*.forgia",
                FileName = CompilatoreInform.NomeFile(_doc.Avventura.Titolo) + FileAvventura.Estensione,
                InitialDirectory = _impostazioni.UltimaCartella ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };
            if (dlg.ShowDialog(this) != true) return false;
            percorso = dlg.FileName;
            if (Strumenti.NellaCartellaApp(percorso))
            {
                MessageBox.Show(this, "La cartella del programma viene sostituita a ogni aggiornamento e l'avventura andrebbe persa.\n\nScegli un'altra cartella, per esempio Documenti.", "Forgia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }
        try
        {
            _doc.Salva(percorso);
            _impostazioni.UltimaCartella = Path.GetDirectoryName(percorso);
            Recenti.Aggiungi(_impostazioni.Recenti, percorso);
            _impostazioni.Salva();
            _recupero.Aggiorna(_doc);
            Stato("Salvato " + percorso);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile salvare:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }

    private async void Esporta_Click(object sender, RoutedEventArgs e)
    {
        var gioco = await CompilaAsync();
        if (gioco == null) return;
        var dlg = new SaveFileDialog
        {
            Filter = "Gioco Glulx (*.ulx)|*.ulx",
            FileName = Path.GetFileName(gioco),
            InitialDirectory = _impostazioni.UltimaCartella ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (dlg.ShowDialog(this) != true) return;
        File.Copy(gioco, dlg.FileName, true);
        Stato("Gioco esportato in " + dlg.FileName + " — si apre con qualsiasi interprete Glulx (Gargoyle, Lectrote...).");
    }

    private async void EsportaHtml_Click(object sender, RoutedEventArgs e)
    {
        var gioco = await CompilaAsync();
        if (gioco == null) return;
        var dlg = new SaveFileDialog
        {
            Filter = "Gioco con interprete, per il browser (*.html)|*.html",
            FileName = Path.ChangeExtension(Path.GetFileName(gioco), ".html"),
            InitialDirectory = _impostazioni.UltimaCartella ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            EsportatoreGioco.SalvaHtml(gioco, _doc.Avventura.Titolo, dlg.FileName);
            Stato("Gioco esportato in " + dlg.FileName + " — si apre con un doppio clic in qualsiasi browser, anche senza Internet.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile esportare:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void EsportaApp_Click(object sender, RoutedEventArgs e)
    {
        var sistema = (sender as FrameworkElement)?.Tag as string == "mac" ? SistemaApp.Mac : SistemaApp.Windows;
        var modello = EsportatoreLectrote.TrovaModello(sistema, AppContext.BaseDirectory);
        if (modello == null)
        {
            MessageBox.Show(this, $"Manca il modello dell'interprete ({EsportatoreLectrote.NomeFileModello(sistema)}) nella cartella \"lectrote\" di Forgia.\nScarica di nuovo Forgia completa dalla pagina delle release.",
                "Forgia", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var gioco = await CompilaAsync();
        if (gioco == null) return;
        var nome = EsportatoreLectrote.NomeApp(_doc.Avventura.Titolo);
        var dlg = new SaveFileDialog
        {
            Filter = "App compressa (*.zip)|*.zip",
            FileName = nome + (sistema == SistemaApp.Mac ? " - Mac" : " - Windows") + ".zip",
            InitialDirectory = _impostazioni.UltimaCartella ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (dlg.ShowDialog(this) != true) return;
        var a = _doc.Avventura;
        var info = new InfoApp(a.Titolo, a.Sottotitolo, a.Autore);
        Stato("Creo l'app con l'interprete Lectrote…");
        Mouse.OverrideCursor = Cursors.Wait;
        try
        {
            var dati = await File.ReadAllBytesAsync(gioco);
            await Task.Run(() => EsportatoreLectrote.Crea(sistema, modello, dati, info, dlg.FileName));
            Stato("App esportata in " + dlg.FileName + (sistema == SistemaApp.Mac
                ? " — il LEGGIMI dentro lo zip spiega come aprirla la prima volta sul Mac."
                : " — si estrae e si avvia con un doppio clic su \"" + nome + ".exe\"."));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile esportare l'app:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { Mouse.OverrideCursor = null; }
    }

    private void CartellaCompilazione_Click(object sender, RoutedEventArgs e)
    {
        var dir = Strumenti.CartellaCompilazione(CompilatoreInform.NomeFile(_doc.Avventura.Titolo));
        Directory.CreateDirectory(dir);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{dir}\"") { UseShellExecute = true });
    }

    private void Esci_Click(object sender, RoutedEventArgs e) => Close();

    private void Chiusura(object? sender, CancelEventArgs e)
    {
        if (!ConfermaAbbandono()) { e.Cancel = true; return; }
        _timerRecupero.Stop();
        _recupero.Cancella();
        if (Math.Abs(ColonnaProprieta.ActualWidth - (_impostazioni.LarghezzaProprieta ?? 400)) > 1)
        {
            _impostazioni.LarghezzaProprieta = Math.Round(ColonnaProprieta.ActualWidth);
            _impostazioni.Salva();
        }
    }

    private void MenuRecenti_Opened(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource != MenuRecenti) return;
        MenuRecenti.Items.Clear();
        var recenti = Recenti.Esistenti(_impostazioni.Recenti).ToList();
        if (recenti.Count == 0) { MenuRecenti.Items.Add(new MenuItem { Header = "(nessuna)", IsEnabled = false }); return; }
        int n = 1;
        foreach (var f in recenti)
        {
            var ff = f;
            var voce = new MenuItem { Header = $"_{n++ % 10}  {Path.GetFileNameWithoutExtension(ff).Replace("_", "__")}", ToolTip = ff, InputGestureText = Path.GetFileName(Path.GetDirectoryName(ff)) };
            voce.Click += (_, _) => { if (ConfermaAbbandono()) ApriFile(ff); };
            MenuRecenti.Items.Add(voce);
        }
        MenuRecenti.Items.Add(new Separator());
        var svuota = new MenuItem { Header = "_Svuota l'elenco", ToolTip = "Dimentica le avventure recenti (i file restano dove sono)" };
        svuota.Click += (_, _) => { _impostazioni.Recenti.Clear(); _impostazioni.Salva(); };
        MenuRecenti.Items.Add(svuota);
    }

    private FinestraCercaSostituisci? _cerca;

    private void CercaSostituisci_Click(object sender, RoutedEventArgs e)
    {
        if (_cerca is { IsLoaded: true }) { _cerca.Activate(); _cerca.Metti(SelezioneDiTesto()); return; }
        _cerca = new FinestraCercaSostituisci(_doc) { Owner = this };
        _cerca.Show();
        _cerca.Metti(SelezioneDiTesto());
    }

    /// <summary>Il testo selezionato nella casella che ha il fuoco, da proporre nella ricerca.</summary>
    private static string SelezioneDiTesto() => Keyboard.FocusedElement is TextBox { SelectedText: { Length: > 0 and < 80 } t } ? t : "";

    // ==================================================================
    //  Modifica / Visualizza
    // ==================================================================

    private void Annulla_Click(object sender, RoutedEventArgs e) => _doc.Annulla();
    private void Ripeti_Click(object sender, RoutedEventArgs e) => _doc.Ripeti();
    private void Duplica_Click(object sender, RoutedEventArgs e) => _azioni.Duplica(_doc.Selezione);
    private void Elimina_Click(object sender, RoutedEventArgs e) => _azioni.Elimina(_doc.Selezione);
    private void Inquadra_Click(object sender, RoutedEventArgs e) => _mappa.Centra();
    private void ZoomPiu_Click(object sender, RoutedEventArgs e) => _mappa.Zoom(1.2);
    private void ZoomMeno_Click(object sender, RoutedEventArgs e) => _mappa.Zoom(1 / 1.2);
    private void EspandiTutte_Click(object sender, RoutedEventArgs e) { foreach (var s in _doc.Avventura.Stanze) s.Espansa = true; _mappa.Ricostruisci(); }
    private void ComprimiTutte_Click(object sender, RoutedEventArgs e) { foreach (var s in _doc.Avventura.Stanze) s.Espansa = false; _mappa.Ricostruisci(); }
    private void ProprietaAvventura_Click(object sender, RoutedEventArgs e) { _doc.Selezione = null; _proprieta.Mostra(); }

    private void NuovaStanza_Click(object sender, RoutedEventArgs e)
    {
        var a = _doc.Avventura;
        double x = a.Stanze.Count == 0 ? 400 : a.Stanze.Max(s => s.X) + 260;
        double y = a.Stanze.Count == 0 ? 300 : a.Stanze.Average(s => s.Y);
        _azioni.NuovaStanza(x, y);
        _mappa.MostraSelezione();
    }

    // ==================================================================
    //  Controlla, compila, gioca
    // ==================================================================

    private void Controlla_Click(object sender, RoutedEventArgs e)
    {
        var problemi = Validatore.Controlla(_doc.Avventura);
        MostraProblemi(problemi, Array.Empty<MessaggioCompilatore>());
        _elencoDalControllo = true;
        Stato(problemi.Count == 0 ? "Nessun problema trovato." : $"{problemi.Count(p => p.Gravita == Gravita.Errore)} errori, {problemi.Count(p => p.Gravita == Gravita.Avviso)} avvisi.");
    }

    /// <summary>L'elenco errori mostra il risultato di Controlla (non della compilazione): la spia lo tiene aggiornato.</summary>
    private bool _elencoDalControllo;

    private void MostraProblemi(IEnumerable<Problema> problemi, IEnumerable<MessaggioCompilatore> messaggi, bool porta = true)
    {
        _elencoDalControllo = false;
        ListaProblemi.Items.Clear();
        foreach (var p in problemi.OrderBy(p => p.Gravita))
            ListaProblemi.Items.Add(new ListBoxItem
            {
                Content = $"{p.Icona}  {p.Messaggio}", Tag = p.ElementoId, FontSize = 13,
                Foreground = p.Gravita == Gravita.Errore ? (Brush)FindResource("Rosso") : (Brush)FindResource("Avviso"),
            });
        foreach (var m in messaggi)
            ListaProblemi.Items.Add(new ListBoxItem
            {
                Content = $"{(m.Gravita == Gravita.Errore ? "✖" : "⚠")}  Inform: {m.Testo}" + (m.ElementoNome != null ? $"  (in «{m.ElementoNome}»)" : $"  ({m.File}, riga {m.Riga})"),
                Tag = m.ElementoId, FontSize = 13, Foreground = (Brush)FindResource("Rosso"),
            });
        foreach (ListBoxItem li in ListaProblemi.Items)
            li.ToolTip = li.Content + (li.Tag != null ? "\n\nDoppio clic per andare all'elemento" : "");
        if (porta) SchedeOutput.SelectedItem = SchedaProblemi;
        SchedaProblemi.Header = ListaProblemi.Items.Count == 0 ? "Elenco errori" : $"Elenco errori ({ListaProblemi.Items.Count})";
    }

    private void ListaProblemi_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ListaProblemi.SelectedItem is ListBoxItem { Tag: string id })
        {
            _doc.Selezione = _doc.TrovaPerId(id);
            _mappa.MostraSelezione();
        }
    }

    private async void Compila_Click(object sender, RoutedEventArgs e) => await CompilaAsync();

    private void Gioca_Click(object sender, RoutedEventArgs e) => GiocaAsync();

    /// <summary>Le scelte dell'ultima partita di prova, riproposte alla successiva (finché Forgia è aperta).</summary>
    private OpzioniProva? _ultimaProva;

    private void GiocaDaStanza(Stanza s)
    {
        var f = new FinestraProva(_doc.Avventura, s, _ultimaProva) { Owner = this };
        if (f.ShowDialog() != true) return;
        _ultimaProva = f.Opzioni;
        GiocaAsync(Operazioni.CopiaDaStanza(_doc.Avventura, s, _ultimaProva), $"Partita di prova da «{s.Nome}»: ");
    }

    /// <summary>Compila (l'avventura o una sua copia, per esempio che comincia da un'altra stanza) e la apre nell'interprete.</summary>
    private async void GiocaAsync(Avventura? copia = null, string prefisso = "")
    {
        var gioco = await CompilaAsync(copia);
        if (gioco == null) return;
        // ordine: l'interprete scelto dall'utente, poi Lectrote incluso in Forgia, poi Gargoyle se installato
        var scelto = !string.IsNullOrEmpty(_impostazioni.Interprete) && File.Exists(_impostazioni.Interprete) ? _impostazioni.Interprete : null;
        if (scelto == null && await PreparaInterpreteIncluso() is { } incluso)
        {
            try { InterpreteIncluso.Gioca(incluso, gioco); Stato(prefisso + "Buona avventura! (interprete Lectrote incluso)"); }
            catch (Exception ex) { MessageBox.Show(this, "Impossibile avviare l'interprete:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error); }
            return;
        }
        var interprete = scelto ?? Strumenti.TrovaInterprete(_impostazioni) ?? ChiediInterprete();
        if (interprete == null) return;
        try
        {
            Process.Start(new ProcessStartInfo(interprete) { ArgumentList = { gioco }, UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(gioco)! });
            Stato(prefisso + "Buona avventura!");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile avviare l'interprete:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Genera e compila; restituisce il percorso del gioco .ulx o null.</summary>
    private async Task<string?> CompilaAsync(Avventura? copia = null)
    {
        if (_compilazioneInCorso) return null;
        var inform6 = Strumenti.Inform6();
        if (inform6 == null)
        {
            MessageBox.Show(this, "Non trovo il compilatore Inform 6 (strumenti\\inform6.exe accanto a Forgia).", "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
            return null;
        }
        if (!File.Exists(Path.Combine(Strumenti.CartellaMotore, "dnd_motore.h")))
        {
            MessageBox.Show(this, "Non trovo il motore D&D (cartella «motore» accanto a Forgia).", "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
            return null;
        }
        _compilazioneInCorso = true;
        Mouse.OverrideCursor = Cursors.Wait;
        Stato("Compilazione in corso…");
        try
        {
            var comp = new CompilatoreInform(inform6, Strumenti.CartellaMotore);
            var avv = copia ?? _doc.Avventura;
            var dir = Strumenti.CartellaCompilazione(CompilatoreInform.NomeFile(avv.Titolo) + (copia != null ? "-prova" : ""));
            var r = await Task.Run(() => comp.CompilaAsync(avv, dir));
            TestoOutput.Text = r.Output.Length > 0 ? r.Output : "(compilazione non eseguita: correggi prima gli errori)";
            if (r.Codice != null) TestoCodice.Text = r.Codice.Testo;
            MostraProblemi(r.Problemi, r.Messaggi);
            if (r.Riuscita)
            {
                if (copia == null) _ultimoGioco = r.PercorsoGioco;
                var avvisi = r.Problemi.Count;
                TestoOutput.Text = $"Gioco compilato: {r.PercorsoGioco}\n(File → Apri la cartella di compilazione; per darlo ad altri: File → Esporta il gioco)\n\n" + TestoOutput.Text;
                Stato($"Compilazione riuscita: {r.PercorsoGioco}" + (avvisi > 0 ? $" ({avvisi} avvisi)" : ""));
                if (avvisi == 0) SchedeOutput.SelectedItem = SchedaOutput;
                return r.PercorsoGioco;
            }
            Stato("La compilazione non è riuscita: guarda l'elenco errori.");
            return null;
        }
        catch (Exception ex)
        {
            TestoOutput.Text = ex.ToString();
            SchedeOutput.SelectedItem = SchedaOutput;
            Stato("Errore durante la compilazione.");
            return null;
        }
        finally
        {
            _compilazioneInCorso = false;
            Mouse.OverrideCursor = null;
        }
    }

    // ==================================================================
    //  Mappe da tavolo
    // ==================================================================

    private void MappeTavolo_Click(object sender, RoutedEventArgs e) => EsportaMappe(null);

    /// <summary>Chiede le opzioni e salva il PDF delle mappe (di una stanza o di tutte).</summary>
    private void EsportaMappe(Stanza? sola)
    {
        var selezionata = sola ?? _doc.Selezione as Stanza;
        var scala = new RadioButton { Content = "Scala reale: 1 quadretto = 2,54 cm (per le miniature), su più fogli A4 da accostare", IsChecked = true, Margin = new Thickness(0, 4, 0, 0) };
        var foglio = new RadioButton { Content = "Una stanza per foglio A4 (rimpicciolita)", Margin = new Thickness(0, 4, 0, 0) };
        var segnalini = new CheckBox { Content = "Copia del master: segnalini di mostri, oggetti e trappole con legenda", IsChecked = true, Margin = new Thickness(0, 12, 0, 0) };
        var tutte = new RadioButton { Content = $"Tutte le stanze ({_doc.Avventura.Stanze.Count})", GroupName = "quali", IsChecked = selezionata == null, Margin = new Thickness(0, 12, 0, 0) };
        var una = new RadioButton { Content = selezionata != null ? $"Solo «{selezionata.Nome}»" : "Solo la stanza selezionata", GroupName = "quali", IsChecked = selezionata != null, IsEnabled = selezionata != null, Margin = new Thickness(0, 4, 0, 0) };
        var ok = new Button { Content = "Crea PDF", IsDefault = true, Style = (Style)FindResource("PulsanteRosso"), Margin = new Thickness(0, 0, 6, 0) };
        var annulla = new Button { Content = "Annulla", IsCancel = true, Style = (Style)FindResource("PulsanteBarra") };
        var pulsanti = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
        pulsanti.Children.Add(ok); pulsanti.Children.Add(annulla);
        var sp = new StackPanel { Margin = new Thickness(16) };
        sp.Children.Add(new TextBlock { Text = "Mappe da tavolo", FontFamily = (FontFamily)FindResource("FontTitoli"), FontSize = 18, FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("Rosso") });
        sp.Children.Add(new TextBlock { Text = "Ogni stanza viene disegnata vista dall'alto, con la griglia da 1,5 m, le porte e gli arredi.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 6) });
        foreach (var c in new UIElement[] { scala, foglio, segnalini, tutte, una, pulsanti }) sp.Children.Add(c);
        var w = new Window
        {
            Title = "Mappe da tavolo", Content = sp, Owner = this, Width = 560, SizeToContent = SizeToContent.Height, ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = (Brush)FindResource("TexPergamena"), FontFamily = (FontFamily)FindResource("FontTesto"),
        };
        ok.Click += (_, _) => w.DialogResult = true;
        if (w.ShowDialog() != true) return;

        var stanze = una.IsChecked == true && selezionata != null ? new List<Stanza> { selezionata } : _doc.Avventura.Stanze.ToList();
        var nome = CompilatoreInform.NomeFile(una.IsChecked == true && selezionata != null ? selezionata.Nome : _doc.Avventura.Titolo + " mappe");
        var dlg = new SaveFileDialog
        {
            Filter = "PDF (*.pdf)|*.pdf", FileName = nome + ".pdf",
            InitialDirectory = _impostazioni.UltimaCartella ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            var opz = new OpzioniStampa
            {
                Modalita = scala.IsChecked == true ? ModalitaStampa.ScalaReale : ModalitaStampa.UnFoglio,
                Segnalini = segnalini.IsChecked == true,
            };
            File.WriteAllBytes(dlg.FileName, EsportatoreMappe.Pdf(_doc.Avventura, stanze, opz));
            Stato("Mappe salvate in " + dlg.FileName);
            Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile creare il PDF:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void MostraCodice_Click(object sender, RoutedEventArgs e)
    {
        TestoCodice.Text = GeneratoreInform.Genera(_doc.Avventura).Testo;
        SchedeOutput.SelectedItem = SchedaCodice;
    }

    private void SchedeOutput_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.OriginalSource != SchedeOutput) return;
        if (SchedeOutput.SelectedItem == SchedaCodice) TestoCodice.Text = GeneratoreInform.Genera(_doc.Avventura).Testo;
    }

    /// <summary>Estrae (solo la prima volta) e restituisce Lectrote incluso; null se il modello manca o non si prepara.</summary>
    private async Task<string?> PreparaInterpreteIncluso()
    {
        var modello = EsportatoreLectrote.TrovaModello(SistemaApp.Windows, Strumenti.CartellaApp);
        if (modello == null) return null;
        var dati = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Forgia");
        Stato("Preparo l'interprete incluso (solo la prima volta, qualche secondo)…");
        Mouse.OverrideCursor = Cursors.Wait;
        try { return await Task.Run(() => InterpreteIncluso.Prepara(SistemaApp.Windows, modello, dati)); }
        catch (Exception ex)
        {
            Stato("Interprete incluso non disponibile: " + ex.Message);
            return null;
        }
        finally { Mouse.OverrideCursor = null; }
    }

    private void InterpreteIncluso_Click(object sender, RoutedEventArgs e)
    {
        _impostazioni.Interprete = null;
        _impostazioni.Salva();
        Stato(EsportatoreLectrote.TrovaModello(SistemaApp.Windows, Strumenti.CartellaApp) != null
            ? "Gioca userà l'interprete incluso (Lectrote)."
            : "L'interprete incluso manca da questa copia di Forgia: Gioca cercherà Gargoyle.");
    }

    private string? ChiediInterprete()
    {
        var r = MessageBox.Show(this,
            "Per giocare serve un interprete Glulx, per esempio Gargoyle (gratuito):\n" +
            "https://github.com/garglk/garglk/releases\n\n" +
            "Se è già installato, scegli adesso il suo eseguibile (gargoyle.exe).\nVuoi sceglierlo?",
            "Forgia", MessageBoxButton.YesNo, MessageBoxImage.Information);
        return r == MessageBoxResult.Yes ? SceltaInterprete() : null;
    }

    private string? SceltaInterprete()
    {
        var dlg = new OpenFileDialog { Filter = "Programmi (*.exe)|*.exe", Title = "Scegli l'interprete (gargoyle.exe)" };
        if (dlg.ShowDialog(this) != true) return null;
        _impostazioni.Interprete = dlg.FileName;
        _impostazioni.Salva();
        return dlg.FileName;
    }

    // ------------------------------------------------------------------
    //  Temi: le risorse dei temi sono statiche, quindi il cambio si applica riavviando
    // ------------------------------------------------------------------
    private void CostruisciMenuTemi()
    {
        MenuTemi.Items.Clear();
        foreach (var t in Enum.GetValues<TemaInterfaccia>())
        {
            var voce = new MenuItem { Header = Temi.Nome(t), IsCheckable = true, IsChecked = t == Temi.Attuale, ToolTip = Temi.Descrizione(t) };
            voce.Click += (_, _) => CambiaTema(t);
            MenuTemi.Items.Add(voce);
        }
    }

    private void CambiaTema(TemaInterfaccia tema)
    {
        CostruisciMenuTemi();
        if (tema == Temi.Attuale) return;
        _impostazioni.Tema = tema.ToString();
        _impostazioni.Salva();
        var r = MessageBox.Show(this, $"Il tema «{Temi.Nome(tema)}» si applica riavviando Forgia.\n\nRiavviare adesso? L'avventura aperta verrà riaperta (se ci sono modifiche non salvate, Forgia chiede prima di salvarle).",
            "Forgia", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (r != MessageBoxResult.Yes) { Stato($"Tema «{Temi.Nome(tema)}»: vale dal prossimo avvio."); return; }
        if (!ConfermaAbbandono()) return;
        try
        {
            var avvio = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false };
            if (_doc.Percorso != null && File.Exists(_doc.Percorso)) avvio.ArgumentList.Add(_doc.Percorso);
            Process.Start(avvio);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Impossibile riavviare Forgia: " + ex.Message + "\nIl nuovo tema vale dal prossimo avvio.", "Forgia");
            return;
        }
        Closing -= Chiusura; // abbiamo già chiesto
        Application.Current.Shutdown();
    }

    private void SchedaVideo_Click(object sender, RoutedEventArgs e)
    {
        _impostazioni.UsaSchedaVideo = VoceSchedaVideo.IsChecked;
        _impostazioni.Salva();
        Stato(_impostazioni.UsaSchedaVideo
            ? "Disegno con la scheda video: vale dal prossimo avvio. Se Forgia si chiude ridimensionando la finestra, disattivalo."
            : "Disegno senza scheda video: vale dal prossimo avvio.");
    }

    private void Interprete_Click(object sender, RoutedEventArgs e)
    {
        var attuale = Strumenti.TrovaInterprete(_impostazioni);
        if (attuale != null) Stato("Interprete attuale: " + attuale);
        SceltaInterprete();
    }

    // ==================================================================
    //  Aiuto
    // ==================================================================

    private void Manuale_Click(object sender, RoutedEventArgs e)
    {
        var pdf = Path.Combine(Strumenti.CartellaApp, "Manuale.pdf");
        var dove = File.Exists(pdf) ? pdf : Forgia.Core.Aggiornamenti.ControlloVersione.PaginaRelease;
        try { Process.Start(new ProcessStartInfo(dove) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(this, "Impossibile aprire il manuale:\n" + ex.Message, "Forgia"); }
    }

    private void Guida_Click(object sender, RoutedEventArgs e) => MessageBox.Show(this,
        "COME SI CREA UN'AVVENTURA\n\n" +
        "• Stanze: tasto destro sulla mappa → Nuova stanza, oppure tasto destro su una stanza → Nuova stanza collegata → a nord/sud/…\n" +
        "• Uscite: trascina il simbolo ⊕ di una stanza sopra un'altra. La direzione viene scelta dalla posizione: puoi cambiarla nelle Proprietà.\n" +
        "• Porte: tasto destro su un'uscita → Aggiungi una porta. Nelle Proprietà scegli se è chiusa a chiave e quale chiave la apre.\n" +
        "• Mostri, oggetti, trappole: trascinali dalla Casella degli strumenti sopra una stanza, o usa tasto destro → Aggiungi.\n" +
        "• Per mettere oggetti in un forziere o addosso a un mostro: tasto destro sul forziere/mostro.\n" +
        "• Clicca su un elemento per modificarlo nel pannello Proprietà; clicca su un punto vuoto per le impostazioni dell'avventura (titolo, introduzione, vittoria).\n" +
        "• ▸ su una stanza mostra il suo contenuto. ★ = stanza iniziale, ⛺ = luogo sicuro, ☾ = buia, ♛ = obiettivo.\n\n" +
        "• Ctrl+H cerca e sostituisce un testo in tutta l'avventura; «Usato da», in fondo alle Proprietà, dice chi richiama l'elemento.\n\n" +
        "F7 controlla gli errori (la spia in basso li conta mentre scrivi), F6 compila, F5 compila e gioca.\n\n" +
        "Forgia scrive il codice Inform 6 per te: puoi vederlo nella scheda «Codice Inform».",
        "Guida rapida", MessageBoxButton.OK, MessageBoxImage.Information);

    private void Informazioni_Click(object sender, RoutedEventArgs e) => MessageBox.Show(this,
        "Forgia " + typeof(MainWindow).Assembly.GetName().Version?.ToString(3) + "\n" +
        "Editor visuale di avventure testuali con le regole di Dungeons & Dragons 2024.\n\n" +
        "Genera codice Inform 6 (libreria 6.12.8 + Forgia Lingua) per il motore di «Le Segrete di Rocca Corvina» e lo compila in un gioco Glulx.\n\n" +
        "Contiene materiale dal System Reference Document 5.2.1 di Wizards of the Coast LLC, con licenza CC-BY-4.0.",
        "Informazioni su Forgia", MessageBoxButton.OK, MessageBoxImage.Information);
}
