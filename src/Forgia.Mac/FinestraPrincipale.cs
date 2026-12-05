using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Compilazione;
using Forgia.Core.Editor;
using Forgia.Core.Generazione;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;
using Forgia.Core.Salvataggio;
using Forgia.Core.Validazione;

namespace Forgia.Mac;

/// <summary>Finestra principale dell'editor (versione Avalonia per macOS): stessa disposizione della versione Windows.</summary>
public sealed class FinestraPrincipale : Window
{
    private readonly Documento _doc = new(Esempi.NuovaVuota());
    private readonly AzioniMac _azioni;
    private readonly MappaEditor _mappa;
    private readonly PannelloProprieta _proprieta;
    private readonly Impostazioni _imp = Impostazioni.Carica();
    private readonly TreeView _albero = new() { Background = Brushes.Transparent };
    private readonly ListBox _problemi = new() { Background = Brushes.Transparent };
    private readonly TextBox _output = new() { IsReadOnly = true, FontFamily = Tema.Codice, FontSize = 12, AcceptsReturn = true };
    private readonly TextBox _codice = new() { IsReadOnly = true, FontFamily = Tema.Codice, FontSize = 12, AcceptsReturn = true, Background = new SolidColorBrush(Color.FromRgb(0x1E, 0x1E, 0x1E)), Foreground = new SolidColorBrush(Color.FromRgb(0xDC, 0xDC, 0xDC)) };
    private readonly TabControl _schede = new();
    private readonly TabItem _schedaProblemi, _schedaOutput, _schedaCodice;
    private readonly TextBlock _stato = new() { Foreground = Tema.TestoChiaro, Text = "Pronto." };
    private readonly TextBlock _conteggi = new() { Foreground = Tema.TestoChiaro };
    private readonly TextBlock _titoloMappa = new();
    private bool _sincronizza, _aggiornamento, _compilazione, _chiusuraConfermata;

    /// <summary>Per le verifiche automatiche (schermate senza schermo).</summary>
    public Documento Documento => _doc;
    public MappaEditor Mappa => _mappa;
    public void CercaMostro(string testo) => _cercaMostri.Text = testo;

    public FinestraPrincipale(string[] args)
    {
        Operazioni.Personale ??= BestiarioPersonale.Carica(Path.Combine(Impostazioni.Cartella, "bestiario.json"));
        _azioni = new AzioniMac(_doc);
        _mappa = new MappaEditor(_doc, _azioni);
        _proprieta = new PannelloProprieta(_doc, _azioni, this);
        _proprieta.MappeRichieste += s => _ = EsportaMappe(s);
        _mappa.MostroSalvato += m => { AggiornaRisultatiMostri(); Stato($"«{m.Nome}» salvato nel bestiario personale."); };

        Width = 1400; Height = 860; MinWidth = 900; MinHeight = 560;
        Background = Tema.Fondo;
        FontFamily = Tema.Testo;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        _schedaProblemi = new TabItem { Header = "Elenco errori", Content = _problemi, FontSize = 14 };
        _schedaOutput = new TabItem { Header = "Output", Content = _output, FontSize = 14 };
        _schedaCodice = new TabItem { Header = "Codice Inform", Content = _codice, FontSize = 14 };
        _schede.Items.Add(_schedaProblemi); _schede.Items.Add(_schedaOutput); _schede.Items.Add(_schedaCodice);
        _schede.SelectionChanged += (_, _) => { if (_schede.SelectedItem == _schedaCodice) _codice.Text = GeneratoreInform.Genera(_doc.Avventura).Testo; };

        Content = CostruisciLayout();

        _doc.StrutturaCambiata += () => { _mappa.Aggiorna(); Pianifica(); };
        _doc.ContenutoCambiato += () => { _mappa.Aggiorna(); Pianifica(); };
        _doc.SelezioneCambiata += () => { SelezionaNellAlbero(_doc.Selezione); _mappa.MostraSelezione(); };
        _doc.StatoCambiato += AggiornaTitolo;
        _albero.SelectionChanged += (_, _) =>
        {
            if (_sincronizza) return;
            if (_albero.SelectedItem is TreeViewItem { Tag: var tag } && tag is not string) _doc.Selezione = tag;
        };
        _problemi.DoubleTapped += (_, _) =>
        {
            if (_problemi.SelectedItem is ListBoxItem { Tag: string id }) { _doc.Selezione = _doc.TrovaPerId(id); _mappa.MostraSelezione(); }
        };
        KeyDown += Tasti;
        Closing += Chiusura;
        Opened += (_, _) =>
        {
            _mappa.Centra();
            var file = args.FirstOrDefault(a => a.EndsWith(FileAvventura.Estensione, StringComparison.OrdinalIgnoreCase) && File.Exists(a));
            if (file != null) ApriFile(file);
        };

        _proprieta.Mostra();
        AggiornaAlbero();
        AggiornaTitolo();
        AggiornaConteggi();
    }

    // ==================================================================
    //  Costruzione dell'interfaccia
    // ==================================================================

    private static Border Pannello(string titolo, Control contenuto, TextBlock? testoTitolo = null)
    {
        var t = testoTitolo ?? new TextBlock();
        t.Text = titolo; t.FontFamily = Tema.Titoli; t.FontWeight = FontWeight.Bold; t.FontSize = 13; t.Foreground = Tema.Oro;
        var dp = new DockPanel();
        var testa = new Border { Background = Tema.RossoScuro, BorderBrush = Tema.Oro, BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(8, 4), Child = t };
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return new Border { BorderBrush = Tema.Oro, BorderThickness = new Thickness(1), Background = Tema.Pergamena, Margin = new Thickness(2), Child = dp };
    }

    private Control CostruisciLayout()
    {
        var radice = new DockPanel();

        // Menu
        var menu = new Menu { Background = Tema.PergamenaScura };
        menu.Items.Add(MenuVoci("_File",
            ("Nuova avventura", "Cmd+N", () => _ = Nuovo(false)), ("Nuova dall'esempio (La Cripta del Bosco)", "", () => _ = Nuovo(true)), ("Nuova dall'esempio (Le Segrete di Rocca Corvina)", "", () => _ = NuovoRocca()),
            ("Apri…", "Cmd+O", () => _ = Apri()), ("-", "", null), ("Salva", "Cmd+S", () => _ = Salva(false)), ("Salva con nome…", "", () => _ = Salva(true)),
            ("-", "", null), ("Esporta il gioco (.ulx)…", "", () => _ = Esporta()), ("Apri la cartella di compilazione", "", ApriCartellaCompilazione)));
        menu.Items.Add(MenuVoci("_Modifica",
            ("Annulla", "Cmd+Z", () => _doc.Annulla()), ("Ripeti", "Cmd+Shift+Z", () => _doc.Ripeti()), ("-", "", null),
            ("Duplica", "Cmd+D", () => _azioni.Duplica(_doc.Selezione)), ("Elimina", "Canc", () => _azioni.Elimina(_doc.Selezione))));
        menu.Items.Add(MenuVoci("_Visualizza",
            ("Inquadra tutta la mappa", "Cmd+0", () => _mappa.Centra()), ("Zoom avanti", "Cmd++", () => _mappa.Zoom(1.2)), ("Zoom indietro", "Cmd+-", () => _mappa.Zoom(1 / 1.2)),
            ("-", "", null), ("Espandi tutte le stanze", "", () => { foreach (var s in _doc.Avventura.Stanze) s.Espansa = true; _mappa.Aggiorna(); }),
            ("Comprimi tutte le stanze", "", () => { foreach (var s in _doc.Avventura.Stanze) s.Espansa = false; _mappa.Aggiorna(); })));
        menu.Items.Add(MenuVoci("_Avventura",
            ("Proprietà dell'avventura", "", () => { _doc.Selezione = null; _proprieta.Mostra(); }), ("Nuova stanza", "", NuovaStanza), ("-", "", null),
            ("Controlla", "F7", Controlla), ("Compila", "F6", () => _ = Compila()), ("Gioca", "F5", () => _ = Gioca()),
            ("Mostra il codice Inform", "", () => { _codice.Text = GeneratoreInform.Genera(_doc.Avventura).Testo; _schede.SelectedItem = _schedaCodice; }),
            ("-", "", null), ("Mappe da tavolo (PDF)…", "", () => _ = EsportaMappe(null))));
        menu.Items.Add(MenuVoci("_Strumenti", ("Bestiario personale (mostri personalizzati)…", "", () => _ = ApriBestiario(false)),
            ("Scegli l'interprete per giocare…", "", () => _ = ScegliInterprete())));
        menu.Items.Add(MenuVoci("_?", ("Manuale (PDF)", "", ApriManuale), ("Guida rapida", "F1", () => _ = Guida()), ("Informazioni su Forgia", "", () => _ = Informazioni())));
        DockPanel.SetDock(menu, Dock.Top);
        radice.Children.Add(menu);

        // Barra degli strumenti
        var barraSx = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
        foreach (var (t, tip, az) in new (string, string, Action)[]
        {
            ("✚  Nuova", "Nuova avventura", () => _ = Nuovo(false)), ("📂  Apri", "Apri un'avventura", () => _ = Apri()), ("💾  Salva", "Salva", () => _ = Salva(false)),
            ("↶", "Annulla", () => _doc.Annulla()), ("↷", "Ripeti", () => _doc.Ripeti()), ("▢  Nuova stanza", "Aggiunge una stanza", NuovaStanza),
            ("⌖  Inquadra", "Inquadra tutta la mappa", () => _mappa.Centra()), ("🖨  Mappe da tavolo", "Esporta le mappe delle stanze in PDF", () => _ = EsportaMappe(null)),
        }) barraSx.Children.Add(PulsanteBarra(t, tip, az));
        var barraDx = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
        barraDx.Children.Add(PulsanteBarra("✔  Controlla", "Cerca errori (F7)", Controlla));
        barraDx.Children.Add(PulsanteBarra("⚒  Compila", "Genera e compila il gioco (F6)", () => _ = Compila()));
        var gioca = PulsanteBarra("▶  Gioca", "Compila e apri il gioco (F5)", () => _ = Gioca());
        gioca.Background = Tema.Rosso; gioca.Foreground = Tema.TestoChiaro; gioca.FontWeight = FontWeight.Bold;
        barraDx.Children.Add(gioca);
        var barra = new DockPanel();
        DockPanel.SetDock(barraDx, Dock.Right);
        barra.Children.Add(barraDx); barra.Children.Add(barraSx);
        var bordoBarra = new Border { Background = Tema.PergamenaScura, BorderBrush = Tema.Oro, BorderThickness = new Thickness(0, 1), Padding = new Thickness(4, 3), Child = barra };
        DockPanel.SetDock(bordoBarra, Dock.Top);
        radice.Children.Add(bordoBarra);

        // Barra di stato
        var stato = new DockPanel();
        DockPanel.SetDock(_conteggi, Dock.Right);
        stato.Children.Add(_conteggi); stato.Children.Add(_stato);
        var bordoStato = new Border { Background = Tema.Rosso, BorderBrush = Tema.Oro, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(8, 3), Child = stato };
        DockPanel.SetDock(bordoStato, Dock.Bottom);
        radice.Children.Add(bordoStato);

        // Area di lavoro
        var griglia = new Grid { ColumnDefinitions = new ColumnDefinitions("250,4,*,4,370"), Margin = new Thickness(2) };
        var sinistra = new Grid { RowDefinitions = new RowDefinitions("*,4,*") };
        var p1 = Pannello("Esplora avventura", _albero);
        var p2 = Pannello("Casella degli strumenti", new ScrollViewer { Content = CasellaStrumenti() });
        Grid.SetRow(p2, 2);
        var split1 = new GridSplitter { Background = Tema.Fondo, ResizeDirection = GridResizeDirection.Rows };
        Grid.SetRow(split1, 1);
        sinistra.Children.Add(p1); sinistra.Children.Add(split1); sinistra.Children.Add(p2);
        griglia.Children.Add(sinistra);

        var centro = new Grid { RowDefinitions = new RowDefinitions("*,4,190") };
        var pm = Pannello("Mappa", _mappa, _titoloMappa);
        var split2 = new GridSplitter { Background = Tema.Fondo, ResizeDirection = GridResizeDirection.Rows };
        Grid.SetRow(split2, 1);
        var basso = new Border { BorderBrush = Tema.Oro, BorderThickness = new Thickness(1), Background = Tema.Pergamena, Margin = new Thickness(2), Child = _schede };
        Grid.SetRow(basso, 2);
        centro.Children.Add(pm); centro.Children.Add(split2); centro.Children.Add(basso);
        Grid.SetColumn(centro, 2);
        griglia.Children.Add(centro);

        var destra = Pannello("Proprietà", _proprieta);
        Grid.SetColumn(destra, 4);
        griglia.Children.Add(destra);
        foreach (var c in new[] { 1, 3 })
        {
            var s = new GridSplitter { Background = Tema.Fondo, ResizeDirection = GridResizeDirection.Columns };
            Grid.SetColumn(s, c);
            griglia.Children.Add(s);
        }
        radice.Children.Add(griglia);
        return radice;
    }

    private static MenuItem MenuVoci(string titolo, params (string Testo, string Tasto, Action? Azione)[] voci)
    {
        var mi = new MenuItem { Header = titolo };
        foreach (var (testo, tasto, azione) in voci)
        {
            if (testo == "-") { mi.Items.Add(new Separator()); continue; }
            var v = new MenuItem { Header = testo, InputGesture = string.IsNullOrEmpty(tasto) ? null : Gesto(tasto) };
            if (azione != null) v.Click += (_, _) => azione();
            mi.Items.Add(v);
        }
        return mi;
    }

    private static KeyGesture? Gesto(string s)
    {
        try { return KeyGesture.Parse(s.Replace("Cmd", OperatingSystem.IsMacOS() ? "Cmd" : "Ctrl").Replace("Canc", "Delete")); }
        catch { return null; }
    }

    private static Button PulsanteBarra(string testo, string tip, Action azione)
    {
        var b = new Button { Content = testo, Background = Brushes.Transparent, Foreground = Tema.Inchiostro, Padding = new Thickness(8, 3), FontSize = 13 };
        ToolTip.SetTip(b, tip);
        b.Click += (_, _) => azione();
        return b;
    }

    private readonly TextBox _cercaMostri = new() { Watermark = "🔍  Cerca un mostro (nome, tipo o «gs 3»)…", Margin = new Thickness(4, 2) };
    private readonly StackPanel _risultatiMostri = new();

    private Control SezioneMostri()
    {
        var sp = new StackPanel();
        _cercaMostri.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) AggiornaRisultatiMostri(); };
        sp.Children.Add(_cercaMostri);
        var nuovo = new Button { Content = "✚  Crea un mostro personalizzato…", HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(4, 2), Background = Brushes.Transparent };
        nuovo.Click += (_, _) => _ = ApriBestiario(true);
        sp.Children.Add(nuovo);
        sp.Children.Add(_risultatiMostri);
        AggiornaRisultatiMostri();
        return new Expander
        {
            Header = new TextBlock { Text = "Mostri", FontFamily = Tema.Titoli, FontWeight = FontWeight.Bold, Foreground = Tema.Rosso },
            IsExpanded = true, Content = sp, Margin = new Thickness(4, 4, 4, 0), HorizontalAlignment = HorizontalAlignment.Stretch,
        };
    }

    private void AggiornaRisultatiMostri()
    {
        _risultatiMostri.Children.Clear();
        const int massimo = 60;
        var trovati = Operazioni.CercaMostri(_cercaMostri.Text ?? "").ToList();
        foreach (var m in trovati.Take(massimo))
        {
            bool personale = m.Chiave.StartsWith("personale:");
            var b = new Button
            {
                Content = $"{(personale ? "★" : "☠")}   {Operazioni.Maiuscola(m.Nome)}  ·  GS {m.GradoSfidaTesto}", HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Left, Background = Tema.PergamenaScura, Foreground = Tema.Inchiostro, Margin = new Thickness(4, 2), FontSize = 13,
            };
            ToolTip.SetTip(b, personale ? "Mostro del tuo bestiario personale" : $"{m.NomeInglese} · {m.Tipo}, taglia {m.Taglia}");
            var codice = "mostro:" + m.Chiave;
            b.Click += (_, _) => ClicStrumento(codice);
            _risultatiMostri.Children.Add(b);
        }
        var nota = trovati.Count == 0 ? "Nessun mostro trovato." : trovati.Count > massimo ? $"… e altri {trovati.Count - massimo}: affina la ricerca." : $"{trovati.Count} mostri.";
        _risultatiMostri.Children.Add(new TextBlock { Text = nota, FontStyle = FontStyle.Italic, Foreground = Brushes.Gray, Margin = new Thickness(8, 2, 4, 4), TextWrapping = TextWrapping.Wrap });
    }

    private async Task ApriBestiario(bool nuovo)
    {
        var w = new FinestraBestiario(Operazioni.Personale!);
        if (nuovo) w.Opened += (_, _) => w.NuovoMostro();
        await w.ShowDialog(this);
        AggiornaRisultatiMostri();
    }

    private Control CasellaStrumenti()
    {
        var sp = new StackPanel();
        foreach (var (gruppo, aperto, voci) in Operazioni.CasellaStrumenti())
        {
            var interno = new StackPanel();
            foreach (var (icona, nome, codice) in voci)
            {
                var b = new Button
                {
                    Content = $"{icona}   {nome}", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left,
                    Background = Tema.PergamenaScura, Foreground = Tema.Inchiostro, Margin = new Thickness(4, 2), FontSize = 13,
                };
                ToolTip.SetTip(b, codice == "stanza" ? "Aggiunge una stanza" : "Aggiunge l'elemento alla stanza selezionata");
                b.Click += (_, _) => ClicStrumento(codice);
                interno.Children.Add(b);
            }
            sp.Children.Add(new Expander
            {
                Header = new TextBlock { Text = gruppo, FontFamily = Tema.Titoli, FontWeight = FontWeight.Bold, Foreground = Tema.Rosso },
                IsExpanded = aperto, Content = interno, Margin = new Thickness(4, 4, 4, 0), HorizontalAlignment = HorizontalAlignment.Stretch,
            });
            if (gruppo == "Struttura") sp.Children.Add(SezioneMostri());
        }
        return sp;
    }

    private void ClicStrumento(string codice)
    {
        if (codice == "stanza") { NuovaStanza(); return; }
        var stanza = _azioni.StanzaDi(_doc.Selezione);
        if (stanza == null) { Stato("Seleziona prima una stanza sulla mappa."); return; }
        var nuova = Operazioni.CreaDaCodice(codice);
        if (nuova != null) { _azioni.Aggiungi(stanza, nuova); Stato($"Aggiunto «{nuova.Nome}» a «{stanza.Nome}»."); }
    }

    // ==================================================================
    //  Aggiornamenti
    // ==================================================================

    private void Pianifica()
    {
        if (_aggiornamento) return;
        _aggiornamento = true;
        Avalonia.Threading.Dispatcher.UIThread.Post(() => { _aggiornamento = false; AggiornaAlbero(); AggiornaConteggi(); }, Avalonia.Threading.DispatcherPriority.Background);
    }

    private void Stato(string s) => _stato.Text = s;

    private void AggiornaTitolo()
    {
        var file = _doc.Percorso != null ? Path.GetFileName(_doc.Percorso) : "non salvata";
        Title = $"Forgia — {_doc.Avventura.Titolo} ({file}){(_doc.Modificato ? " *" : "")}";
        _titoloMappa.Text = "Mappa — " + _doc.Avventura.Titolo;
    }

    private void AggiornaConteggi()
    {
        var a = _doc.Avventura;
        var tutte = a.TutteLeEntita().ToList();
        _conteggi.Text = $"Stanze: {a.Stanze.Count}   Uscite: {a.Collegamenti.Count}   Mostri: {tutte.OfType<Mostro>().Count()}   Oggetti: {tutte.OfType<Oggetto>().Count()}   Trappole: {tutte.OfType<Trappola>().Count()}";
        AggiornaTitolo();
    }

    private void AggiornaAlbero()
    {
        _sincronizza = true;
        var a = _doc.Avventura;
        var radice = new TreeViewItem { Header = $"📜  {a.Titolo}", IsExpanded = true, FontWeight = FontWeight.Bold };
        foreach (var s in a.Stanze.OrderBy(s => s.Nome))
        {
            var ns = new TreeViewItem { Header = $"{(a.StanzaInizialeId == s.Id ? "★" : "▢")}  {s.Nome}", Tag = s, IsExpanded = true, FontWeight = FontWeight.Normal };
            foreach (var e in s.Contenuto) Nodo(ns, e);
            radice.Items.Add(ns);
        }
        if (a.Collegamenti.Count > 0)
        {
            var u = new TreeViewItem { Header = $"⇄  Uscite ({a.Collegamenti.Count})", Tag = "uscite", FontWeight = FontWeight.Normal };
            foreach (var c in a.Collegamenti)
                u.Items.Add(new TreeViewItem { Header = $"{a.TrovaStanza(c.DaStanzaId)?.Nome} → {c.Direzione.Nome()} → {a.TrovaStanza(c.AStanzaId)?.Nome}", Tag = c, FontWeight = FontWeight.Normal });
            radice.Items.Add(u);
        }
        _albero.Items.Clear();
        _albero.Items.Add(radice);
        _sincronizza = false;
        SelezionaNellAlbero(_doc.Selezione);
    }

    private static void Nodo(TreeViewItem padre, Entita e)
    {
        var n = new TreeViewItem { Header = $"{Simboli.Simbolo(e)}  {e.Nome}", Tag = e, IsExpanded = true, FontWeight = FontWeight.Normal };
        foreach (var f in e.Figli()) Nodo(n, f);
        padre.Items.Add(n);
    }

    private void SelezionaNellAlbero(object? sel)
    {
        _sincronizza = true;
        try
        {
            TreeViewItem? Trova(TreeViewItem n)
            {
                if (ReferenceEquals(n.Tag, sel)) return n;
                foreach (var f in n.Items.OfType<TreeViewItem>()) { var t = Trova(f); if (t != null) return t; }
                return null;
            }
            foreach (var n in _albero.Items.OfType<TreeViewItem>())
            {
                var t = Trova(n);
                if (t != null) { _albero.SelectedItem = t; break; }
            }
        }
        finally { _sincronizza = false; }
    }

    // ==================================================================
    //  Tastiera
    // ==================================================================

    private void Tasti(object? sender, KeyEventArgs e)
    {
        bool cmd = (e.KeyModifiers & (KeyModifiers.Meta | KeyModifiers.Control)) != 0;
        bool shift = (e.KeyModifiers & KeyModifiers.Shift) != 0;
        bool scrivendo = FocusManager?.GetFocusedElement() is TextBox;
        switch (e.Key)
        {
            case Key.F5: _ = Gioca(); break;
            case Key.F6: _ = Compila(); break;
            case Key.F7: Controlla(); break;
            case Key.F1: _ = Guida(); break;
            case Key.N when cmd: _ = Nuovo(false); break;
            case Key.O when cmd: _ = Apri(); break;
            case Key.S when cmd: _ = Salva(shift); break;
            case Key.Z when cmd && !scrivendo: if (shift) _doc.Ripeti(); else _doc.Annulla(); break;
            case Key.Y when cmd && !scrivendo: _doc.Ripeti(); break;
            case Key.D when cmd && !scrivendo: _azioni.Duplica(_doc.Selezione); break;
            case Key.Delete or Key.Back when !scrivendo: _azioni.Elimina(_doc.Selezione); break;
            case Key.D0 when cmd: _mappa.Centra(); break;
            case Key.OemPlus when cmd: _mappa.Zoom(1.2); break;
            case Key.OemMinus when cmd: _mappa.Zoom(1 / 1.2); break;
            default: return;
        }
        e.Handled = true;
    }

    // ==================================================================
    //  File
    // ==================================================================

    private async Task<bool> ConfermaAbbandono()
    {
        if (!_doc.Modificato) return true;
        var r = await Dialoghi.Chiedi(this, "Forgia", $"Vuoi salvare le modifiche a «{_doc.Avventura.Titolo}»?", "Salva", "Non salvare", "Annulla");
        if (r == "Salva") return await Salva(false);
        return r == "Non salvare";
    }

    private async Task Nuovo(bool esempio)
    {
        if (!await ConfermaAbbandono()) return;
        _doc.Carica(esempio ? Esempi.CriptaDelBosco() : Esempi.NuovaVuota(), null);
        _mappa.Centra();
        Stato(esempio ? "Caricato l'esempio «La Cripta del Bosco». Premi F5 per giocarlo." : "Nuova avventura.");
    }

    private async Task NuovoRocca()
    {
        if (!await ConfermaAbbandono()) return;
        _doc.Carica(Esempi.RoccaCorvina(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio «Le Segrete di Rocca Corvina». Premi F5 per giocarlo.");
    }

    private async Task Apri()
    {
        if (!await ConfermaAbbandono()) return;
        var file = await Dialoghi.ApriFile(this, "Apri un'avventura", "Avventure di Forgia", "forgia", _imp.UltimaCartella ?? Strumenti.CartellaEsempi);
        if (file != null) ApriFile(file);
    }

    private void ApriFile(string percorso)
    {
        try
        {
            _doc.Carica(FileAvventura.Carica(percorso), percorso);
            _imp.UltimaCartella = Path.GetDirectoryName(percorso); _imp.Salva();
            _mappa.Centra();
            Stato("Aperto " + percorso);
        }
        catch (Exception ex) { _ = Dialoghi.Messaggio(this, "Impossibile aprire il file:\n" + ex.Message); }
    }

    private async Task<bool> Salva(bool conNome)
    {
        var percorso = _doc.Percorso;
        if (conNome || percorso == null)
        {
            percorso = await Dialoghi.SalvaFile(this, "Salva l'avventura", "Avventure di Forgia", "forgia",
                CompilatoreInform.NomeFile(_doc.Avventura.Titolo) + FileAvventura.Estensione, _imp.UltimaCartella);
            if (percorso == null) return false;
        }
        try
        {
            _doc.Salva(percorso);
            _imp.UltimaCartella = Path.GetDirectoryName(percorso); _imp.Salva();
            Stato("Salvato " + percorso);
            return true;
        }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile salvare:\n" + ex.Message); return false; }
    }

    private async Task Esporta()
    {
        var gioco = await CompilaAsync();
        if (gioco == null) return;
        var dest = await Dialoghi.SalvaFile(this, "Esporta il gioco", "Gioco Glulx", "ulx", Path.GetFileName(gioco), _imp.UltimaCartella);
        if (dest == null) return;
        File.Copy(gioco, dest, true);
        Stato("Gioco esportato in " + dest);
    }

    private void ApriCartellaCompilazione()
    {
        var dir = Strumenti.CartellaCompilazione(CompilatoreInform.NomeFile(_doc.Avventura.Titolo));
        Directory.CreateDirectory(dir);
        Strumenti.Apri(dir);
    }

    private async void Chiusura(object? sender, WindowClosingEventArgs e)
    {
        if (_chiusuraConfermata || !_doc.Modificato) return;
        e.Cancel = true;
        if (await ConfermaAbbandono()) { _chiusuraConfermata = true; Close(); }
    }

    private void NuovaStanza()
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

    private void Controlla()
    {
        var p = Validatore.Controlla(_doc.Avventura);
        MostraProblemi(p, Array.Empty<MessaggioCompilatore>());
        Stato(p.Count == 0 ? "Nessun problema trovato." : $"{p.Count(x => x.Gravita == Gravita.Errore)} errori, {p.Count(x => x.Gravita == Gravita.Avviso)} avvisi.");
    }

    private void MostraProblemi(IEnumerable<Problema> problemi, IEnumerable<MessaggioCompilatore> messaggi)
    {
        var voci = new List<ListBoxItem>();
        foreach (var p in problemi.OrderBy(p => p.Gravita))
            voci.Add(new ListBoxItem { Content = $"{p.Icona}  {p.Messaggio}", Tag = p.ElementoId, Foreground = p.Gravita == Gravita.Errore ? Tema.Rosso : new SolidColorBrush(Color.FromRgb(0x8A, 0x5A, 0x00)) });
        foreach (var m in messaggi)
            voci.Add(new ListBoxItem
            {
                Content = $"{(m.Gravita == Gravita.Errore ? "✖" : "⚠")}  Inform: {m.Testo}" + (m.ElementoNome != null ? $"  (in «{m.ElementoNome}»)" : $"  ({m.File}, riga {m.Riga})"),
                Tag = m.ElementoId, Foreground = Tema.Rosso,
            });
        _problemi.ItemsSource = voci;
        _schedaProblemi.Header = voci.Count == 0 ? "Elenco errori" : $"Elenco errori ({voci.Count})";
        _schede.SelectedItem = _schedaProblemi;
    }

    private async Task Compila() => await CompilaAsync();

    private async Task<string?> CompilaAsync()
    {
        if (_compilazione) return null;
        var inform6 = Strumenti.Inform6();
        if (inform6 == null) { await Dialoghi.Messaggio(this, "Non trovo il compilatore Inform 6 (strumenti/inform6 dentro Forgia)."); return null; }
        if (!File.Exists(Path.Combine(Strumenti.CartellaMotore, "dnd_motore.h"))) { await Dialoghi.Messaggio(this, "Non trovo il motore D&D (cartella «motore» dentro Forgia)."); return null; }
        _compilazione = true;
        Stato("Compilazione in corso…");
        try
        {
            var comp = new CompilatoreInform(inform6, Strumenti.CartellaMotore);
            var r = await Task.Run(() => comp.CompilaAsync(_doc.Avventura, Strumenti.CartellaCompilazione(CompilatoreInform.NomeFile(_doc.Avventura.Titolo))));
            _output.Text = r.Output.Length > 0 ? r.Output : "(compilazione non eseguita: correggi prima gli errori)";
            if (r.Codice != null) _codice.Text = r.Codice.Testo;
            MostraProblemi(r.Problemi, r.Messaggi);
            if (r.Riuscita)
            {
                Stato($"Compilazione riuscita: {Path.GetFileName(r.PercorsoGioco)}" + (r.Problemi.Count > 0 ? $" ({r.Problemi.Count} avvisi)" : ""));
                if (r.Problemi.Count == 0) _schede.SelectedItem = _schedaOutput;
                return r.PercorsoGioco;
            }
            Stato("La compilazione non è riuscita: guarda l'elenco errori.");
            return null;
        }
        catch (Exception ex)
        {
            _output.Text = ex.ToString();
            _schede.SelectedItem = _schedaOutput;
            Stato("Errore durante la compilazione.");
            return null;
        }
        finally { _compilazione = false; }
    }

    private async Task Gioca()
    {
        var gioco = await CompilaAsync();
        if (gioco == null) return;
        var interprete = Strumenti.TrovaInterprete(_imp);
        if (interprete == null)
        {
            var r = await Dialoghi.Chiedi(this, "Forgia",
                "Per giocare serve un interprete Glulx, per esempio Gargoyle (gratuito): https://github.com/garglk/garglk/releases\n\nSe è già installato, sceglilo adesso.",
                "Scegli…", "Annulla");
            if (r != "Scegli…") return;
            interprete = await ScegliInterprete();
            if (interprete == null) return;
        }
        try { Strumenti.Gioca(interprete, gioco); Stato("Buona avventura!"); }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile avviare l'interprete:\n" + ex.Message); }
    }

    private async Task<string?> ScegliInterprete()
    {
        var p = await Dialoghi.ScegliApplicazione(this);
        if (p == null) return null;
        _imp.Interprete = p.TrimEnd('/');
        _imp.Salva();
        Stato("Interprete: " + _imp.Interprete);
        return _imp.Interprete;
    }

    // ==================================================================
    //  Mappe da tavolo
    // ==================================================================

    private async Task EsportaMappe(Stanza? sola)
    {
        var selezionata = sola ?? _doc.Selezione as Stanza;
        var scala = new RadioButton { Content = "Scala reale: 1 quadretto = 2,54 cm (per le miniature), su più fogli A4", IsChecked = true, GroupName = "modo" };
        var foglio = new RadioButton { Content = "Una stanza per foglio A4 (rimpicciolita)", GroupName = "modo" };
        var segn = new CheckBox { Content = "Copia del master: segnalini di mostri, oggetti e trappole con legenda", IsChecked = true, Margin = new Thickness(0, 10, 0, 0) };
        var tutte = new RadioButton { Content = $"Tutte le stanze ({_doc.Avventura.Stanze.Count})", GroupName = "quali", IsChecked = selezionata == null, Margin = new Thickness(0, 10, 0, 0) };
        var una = new RadioButton { Content = selezionata != null ? $"Solo «{selezionata.Nome}»" : "Solo la stanza selezionata", GroupName = "quali", IsChecked = selezionata != null, IsEnabled = selezionata != null };
        bool ok = false;
        var w = new Window { Title = "Mappe da tavolo", Width = 540, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = Tema.Pergamena };
        var crea = new Button { Content = "Crea PDF", Background = Tema.Rosso, Foreground = Tema.TestoChiaro, IsDefault = true };
        var annulla = new Button { Content = "Annulla", IsCancel = true };
        crea.Click += (_, _) => { ok = true; w.Close(); };
        annulla.Click += (_, _) => w.Close();
        w.Content = new StackPanel
        {
            Margin = new Thickness(16), Spacing = 4,
            Children =
            {
                new TextBlock { Text = "Mappe da tavolo", FontFamily = Tema.Titoli, FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Tema.Rosso },
                new TextBlock { Text = "Ogni stanza viene disegnata vista dall'alto, con la griglia da 1,5 m, le porte e gli arredi.", TextWrapping = TextWrapping.Wrap, Foreground = Tema.Inchiostro },
                scala, foglio, segn, tutte, una,
                new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 14, 0, 0), Children = { crea, annulla } },
            }
        };
        await w.ShowDialog(this);
        if (!ok) return;

        var stanze = una.IsChecked == true && selezionata != null ? new List<Stanza> { selezionata } : _doc.Avventura.Stanze.ToList();
        var nome = CompilatoreInform.NomeFile(una.IsChecked == true && selezionata != null ? selezionata.Nome : _doc.Avventura.Titolo + " mappe");
        var dest = await Dialoghi.SalvaFile(this, "Salva le mappe", "PDF", "pdf", nome + ".pdf", _imp.UltimaCartella);
        if (dest == null) return;
        try
        {
            var opz = new OpzioniStampa { Modalita = scala.IsChecked == true ? ModalitaStampa.ScalaReale : ModalitaStampa.UnFoglio, Segnalini = segn.IsChecked == true };
            await File.WriteAllBytesAsync(dest, EsportatoreMappe.Pdf(_doc.Avventura, stanze, opz));
            Stato("Mappe salvate in " + dest);
            Strumenti.Apri(dest);
        }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile creare il PDF:\n" + ex.Message); }
    }

    // ==================================================================
    //  Aiuto
    // ==================================================================

    private void ApriManuale()
    {
        var pdf = Path.Combine(Strumenti.CartellaApp, "Manuale.pdf");
        Strumenti.Apri(File.Exists(pdf) ? pdf : "https://github.com/Razor089/forgia-avventure/releases/latest");
    }

    private Task Guida() => Dialoghi.Chiedi(this, "Guida rapida",
        "• Stanze: tasto destro sulla mappa → Nuova stanza, oppure tasto destro su una stanza → Nuova stanza collegata.\n" +
        "• Uscite: trascina il simbolo ⊕ di una stanza sopra un'altra; la direzione si cambia nelle Proprietà.\n" +
        "• Porte: tasto destro su un'uscita → Aggiungi una porta.\n" +
        "• Mostri, oggetti, trappole: seleziona una stanza e clicca nella Casella degli strumenti, o tasto destro → Aggiungi.\n" +
        "• Forzieri e bottino: tasto destro sul forziere o sul mostro.\n" +
        "• Clic su un punto vuoto della mappa: titolo, introduzione e vittoria.\n\n" +
        "F7 controlla, F6 compila, F5 compila e gioca. Il manuale completo è nel menu ?.", "OK");

    private Task Informazioni() => Dialoghi.Chiedi(this, "Informazioni su Forgia",
        $"Forgia {typeof(FinestraPrincipale).Assembly.GetName().Version?.ToString(3)} per macOS\n" +
        "Editor visuale di avventure testuali con le regole di Dungeons & Dragons 2024.\n\n" +
        "Contiene materiale dal System Reference Document 5.2.1 di Wizards of the Coast LLC, con licenza CC-BY-4.0.", "OK");
}
