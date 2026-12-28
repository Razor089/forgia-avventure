using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Compilazione;
using Forgia.Core.Esportazione;
using Forgia.Core.Aggiornamenti;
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
    private readonly TextBox _codice = new() { IsReadOnly = true, FontFamily = Tema.Codice, FontSize = 12, AcceptsReturn = true, Background = Tema.CodiceFondo, Foreground = Tema.CodiceTesto };
    private readonly TabControl _schede = new();
    private readonly TabItem _schedaProblemi, _schedaOutput, _schedaCodice;
    private readonly TextBlock _stato = new() { Foreground = Tema.TestoStato, Text = "Pronto." };
    private readonly TextBlock _conteggi = new() { Foreground = Tema.Conteggi };
    private readonly TextBlock _titoloMappa = new();
    private readonly Border _barraAggiornamento = new() { IsVisible = false, Padding = new Thickness(12, 4) };
    private readonly TextBlock _testoAggiornamento = new() { Foreground = Tema.Inchiostro, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
    private NuovaVersione? _nuovaVersione;
    private Button? _pulsanteAggiorna;
    private bool _sincronizza, _aggiornamento, _compilazione, _chiusuraConfermata;
    private readonly Recupero _recupero = new(Path.Combine(Impostazioni.Cartella, "recupero"));
    private readonly Avalonia.Threading.DispatcherTimer _timerRecupero = new() { Interval = TimeSpan.FromSeconds(60) };
    private readonly Avalonia.Threading.DispatcherTimer _timerControllo = new() { Interval = TimeSpan.FromMilliseconds(800) };
    private readonly TextBlock _spiaControllo = new() { Foreground = Tema.Conteggi, Margin = new Thickness(0, 0, 18, 0), Cursor = new Cursor(StandardCursorType.Hand) };
    private readonly MenuItem _menuRecenti = new() { Header = "Avventure recenti" };
    private FinestraCercaSostituisci? _cerca;

    /// <summary>Per le verifiche automatiche (schermate senza schermo).</summary>
    public Documento Documento => _doc;
    public MappaEditor Mappa => _mappa;
    public void CercaMostro(string testo) => _cercaMostri.Text = testo;

    public FinestraPrincipale(string[] args)
    {
        Operazioni.Personale ??= BestiarioPersonale.Carica(Path.Combine(Impostazioni.Cartella, "bestiario.json"));
        Operazioni.Oggetti ??= OggettiPersonali.Carica(Path.Combine(Impostazioni.Cartella, "oggetti.json"));
        _azioni = new AzioniMac(_doc);
        _azioni.Conferma = async domanda => await Dialoghi.Chiedi(this, "Forgia", domanda, "Elimina", "Annulla") == "Elimina";
        _mappa = new MappaEditor(_doc, _azioni);
        _mappa.GiocaDa += s => _ = GiocaDaStanza(s);
        _proprieta = new PannelloProprieta(_doc, _azioni, this);
        _proprieta.MappeRichieste += s => _ = EsportaMappe(s);
        _proprieta.CartaRichiesta += o => _ = StampaCarte(new[] { o });
        _mappa.CartaRichiesta += o => _ = StampaCarte(new[] { o });
        Operazioni.OggettiCambiati += () => { RicostruisciCasella(); Stato("Salvato: lo trovi nel gruppo «I miei oggetti» della casella degli strumenti."); };
        _mappa.MostroSalvato += m => { AggiornaRisultatiMostri(); Stato($"«{m.Nome}» salvato nel bestiario personale."); };

        Width = 1400; Height = 860; MinWidth = 900; MinHeight = 560;
        Background = Tema.TexCuoio;
        FontFamily = Tema.Testo;
        try { Icon = new WindowIcon(Avalonia.Platform.AssetLoader.Open(new Uri("avares://Forgia/Risorse/forgia.png"))); } catch { }
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        _schedaProblemi = new TabItem { Header = "Elenco errori", Content = _problemi, FontSize = 14 };
        _schedaOutput = new TabItem { Header = "Output", Content = _output, FontSize = 14 };
        _schedaCodice = new TabItem { Header = "Codice Inform", Content = _codice, FontSize = 14 };
        _schede.Items.Add(_schedaProblemi); _schede.Items.Add(_schedaOutput); _schede.Items.Add(_schedaCodice);
        _schede.SelectionChanged += (_, _) => { if (_schede.SelectedItem == _schedaCodice) _codice.Text = GeneratoreInform.Genera(_doc.Avventura).Testo; };

        Content = CostruisciLayout();

        _doc.StrutturaCambiata += () => { _mappa.Aggiorna(); Pianifica(); AdattaAlTipo(); PianificaControllo(); };
        _doc.ContenutoCambiato += () => { _mappa.Aggiorna(); Pianifica(); PianificaControllo(); };
        _timerControllo.Tick += (_, _) => { _timerControllo.Stop(); ControlloContinuo(); };
        _timerRecupero.Tick += (_, _) => _recupero.Aggiorna(_doc);
        _timerRecupero.Start();
        Closed += (_, _) => { _timerRecupero.Stop(); _recupero.Cancella(); };
        _spiaControllo.PointerReleased += (_, _) => Controlla();
        ToolTip.SetTip(_spiaControllo, "Controllo dell'avventura, aggiornato mentre scrivi: clic per vedere l'elenco degli errori e degli avvisi (F7)");
        _doc.SelezioneCambiata += () => { SelezionaNellAlbero(_doc.Selezione); _mappa.MostraSelezione(); };
        _doc.StatoCambiato += AggiornaTitolo;
        // la voce scelta sta su un nastro scuro: il testo deve schiarirsi
        _albero.Styles.Add(new Avalonia.Styling.Style(x => Avalonia.Styling.Selectors.Class(Avalonia.Styling.Selectors.OfType<TreeViewItem>(x), ":selected"))
        {
            Setters = { new Avalonia.Styling.Setter(ForegroundProperty, Tema.Risorsa("TreeViewItemForegroundSelected")) },
        });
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
        Opened += async (_, _) =>
        {
            _mappa.Centra();
            var file = args.FirstOrDefault(a => a.EndsWith(FileAvventura.Estensione, StringComparison.OrdinalIgnoreCase) && File.Exists(a));
            bool recuperata = !args.Contains("--anteprima") && await OffriRecupero();
            if (recuperata) { }
            else if (file != null) ApriFile(file);
            else if (_imp.MostraNuovoProgetto && !args.Contains("--anteprima")) _ = NuovoProgetto(avvio: true);
            if (OperatingSystem.IsMacOS()) EsitoAggiornamento();
            if (OperatingSystem.IsMacOS() && _imp.CercaAggiornamenti) _ = CercaAggiornamenti(false);
        };

        AdattaAlTipo();
        _proprieta.Mostra();
        AggiornaAlbero();
        AggiornaTitolo();
        AggiornaConteggi();
        AggiornaRecenti();
        ControlloContinuo();
    }

    // ==================================================================
    //  Copia di recupero, controllo continuo, recenti, cerca e sostituisci
    // ==================================================================

    /// <summary>All'avvio: se Forgia si era chiuso senza salvare, propone di riprendere il lavoro. True se l'ha ripreso.</summary>
    private async Task<bool> OffriRecupero()
    {
        foreach (var c in Recupero.Rimaste(Path.Combine(Impostazioni.Cartella, "recupero")))
        {
            var dove = c.PercorsoOriginale != null ? $"\n({c.PercorsoOriginale})" : "\n(non era ancora stata salvata)";
            var r = await Dialoghi.Chiedi(this, "Recupera il lavoro", $"Forgia si è chiuso senza salvare «{c.Titolo}»{dove}.\n\nC'è una copia di recupero del {c.Data:d MMMM yyyy, HH:mm}: vuoi riprendere da lì?",
                "Recupera", "Elimina la copia", "Più tardi");
            if (r == "Elimina la copia") { c.Cancella(); continue; }
            if (r != "Recupera") return false;
            try
            {
                _doc.Carica(c.Carica(), c.PercorsoOriginale, modificata: true);
                c.Cancella();
                _recupero.Aggiorna(_doc);
                _mappa.Centra();
                Stato("Recuperata la copia di «" + c.Titolo + "»: salvala con Cmd+S.");
                return true;
            }
            catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile leggere la copia di recupero:\n" + ex.Message); }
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
        _spiaControllo.Text = errori + avvisi == 0 ? "✔ nessun problema" : $"✖ {errori}   ⚠ {avvisi}";
        _spiaControllo.FontWeight = errori > 0 ? FontWeight.Bold : FontWeight.Normal;
        if (_elencoDalControllo) { MostraProblemi(problemi, Array.Empty<MessaggioCompilatore>(), porta: false); _elencoDalControllo = true; }
    }

    /// <summary>Ricostruisce File → Avventure recenti.</summary>
    private void AggiornaRecenti()
    {
        _menuRecenti.Items.Clear();
        var recenti = Recenti.Esistenti(_imp.Recenti).ToList();
        if (recenti.Count == 0) { _menuRecenti.Items.Add(new MenuItem { Header = "(nessuna)", IsEnabled = false }); return; }
        foreach (var f in recenti)
        {
            var ff = f;
            var voce = new MenuItem { Header = (Path.GetFileNameWithoutExtension(ff) + "   —   " + Path.GetFileName(Path.GetDirectoryName(ff))).Replace("_", "__") };
            ToolTip.SetTip(voce, ff);
            voce.Click += async (_, _) => { if (await ConfermaAbbandono()) ApriFile(ff); };
            _menuRecenti.Items.Add(voce);
        }
        _menuRecenti.Items.Add(new Separator());
        var svuota = new MenuItem { Header = "Svuota l'elenco" };
        ToolTip.SetTip(svuota, "Dimentica le avventure recenti (i file restano dove sono)");
        svuota.Click += (_, _) => { _imp.Recenti.Clear(); _imp.Salva(); AggiornaRecenti(); };
        _menuRecenti.Items.Add(svuota);
    }

    private void RicordaRecente(string percorso)
    {
        Recenti.Aggiungi(_imp.Recenti, percorso);
        _imp.Salva();
        AggiornaRecenti();
    }

    private void CercaSostituisci()
    {
        var proposta = FocusManager?.GetFocusedElement() is TextBox { SelectedText: { Length: > 0 and < 80 } t } ? t : "";
        if (_cerca is { IsVisible: true }) { _cerca.Activate(); _cerca.Metti(proposta); return; }
        _cerca = new FinestraCercaSostituisci(_doc);
        _cerca.Show(this);
        _cerca.Metti(proposta);
    }

    // ==================================================================
    //  Costruzione dell'interfaccia
    // ==================================================================

    private static Control Pannello(string titolo, Control contenuto, TextBlock? testoTitolo = null, string? suggerimento = null)
    {
        var t = testoTitolo ?? new TextBlock();
        t.Text = titolo;
        var dp = new DockPanel();
        var testa = Tema.Intestazione(t);
        if (suggerimento != null) ToolTip.SetTip(testa, suggerimento);
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return Tema.Cornice(dp);
    }

    private Control CostruisciLayout()
    {
        var radice = new DockPanel();

        // Menu
        _recentiCondiviso = _menuRecenti;
        ToolTip.SetTip(_menuRecenti, "Le ultime avventure aperte o salvate");
        var menu = new Menu { Background = Tema.SfondoMenu, Foreground = Tema.TestoMenu, BorderBrush = Tema.BordoMenu, BorderThickness = new Thickness(0, 0, 0, 1) };
        menu.Items.Add(MenuVoci("_File",
            ("Nuova avventura…", "Cmd+N", () => _ = Nuovo(false)), ("Nuova dall'esempio (Il Faro di Capo Nebbia, classica)", "", () => _ = NuovoEsempio(Esempi.FaroDiCapoNebbia, "Il Faro di Capo Nebbia")), ("Nuova dall'esempio (L'orologio di Valdombra, il tutorial classico)", "", () => _ = NuovoEsempio(Esempi.OrologioDiValdombra, "L'orologio di Valdombra")), ("Nuova dall'esempio (La campana dei sette venti, classica grande)", "", () => _ = NuovoEsempio(Esempi.CampanaDeiSetteVenti, "La campana dei sette venti")), ("Nuova dall'esempio (La Cripta del Bosco)", "", () => _ = Nuovo(true)), ("Nuova dall'esempio (Il Mulino dei Lupi, il tutorial)", "", () => _ = NuovoMulino()), ("Nuova dall'esempio (Le Segrete di Rocca Corvina)", "", () => _ = NuovoRocca()), ("Nuova dall'esempio (La Sesta Lama, vendetta a Sharn)", "", () => _ = NuovoSestaLama()),
            ("Apri…", "Cmd+O", () => _ = Apri()), ("@recenti", "", null), ("-", "", null), ("Salva", "Cmd+S", () => _ = Salva(false)), ("Salva con nome…", "", () => _ = Salva(true)),
            ("-", "", null), ("Esporta il gioco (.ulx)…", "", () => _ = Esporta()), ("Esporta il gioco con interprete (.html)…", "", () => _ = EsportaHtml()),
            ("Esporta l'app per macOS (Lectrote)…", "", () => _ = EsportaApp(SistemaApp.Mac)), ("Esporta l'app per Windows (Lectrote)…", "", () => _ = EsportaApp(SistemaApp.Windows)), ("Apri la cartella di compilazione", "", ApriCartellaCompilazione)));
        menu.Items.Add(MenuVoci("_Modifica",
            ("Annulla", "Cmd+Z", () => _doc.Annulla()), ("Ripeti", "Cmd+Shift+Z", () => _doc.Ripeti()), ("-", "", null),
            ("Duplica", "Cmd+D", () => _azioni.Duplica(_doc.Selezione)), ("Elimina", "Canc", () => _azioni.Elimina(_doc.Selezione)),
            ("-", "", null), ("Cerca e sostituisci nei testi…", "Cmd+Alt+F", CercaSostituisci)));
        menu.Items.Add(MenuVoci("_Visualizza",
            ("Inquadra tutta la mappa", "Cmd+0", () => _mappa.Centra()), ("Zoom avanti", "Cmd++", () => _mappa.Zoom(1.2)), ("Zoom indietro", "Cmd+-", () => _mappa.Zoom(1 / 1.2)),
            ("-", "", null), ("Espandi tutte le stanze", "", () => { foreach (var s in _doc.Avventura.Stanze) s.Espansa = true; _mappa.Aggiorna(); }),
            ("Comprimi tutte le stanze", "", () => { foreach (var s in _doc.Avventura.Stanze) s.Espansa = false; _mappa.Aggiorna(); }),
            ("-", "", null),
            ("Tema: " + Tema.Nome(TemaInterfaccia.Classico), "", () => _ = CambiaTema(TemaInterfaccia.Classico)),
            ("Tema: " + Tema.Nome(TemaInterfaccia.Standard), "", () => _ = CambiaTema(TemaInterfaccia.Standard)),
            ("Tema: " + Tema.Nome(TemaInterfaccia.Studio), "", () => _ = CambiaTema(TemaInterfaccia.Studio)),
            ("Tema: " + Tema.Nome(TemaInterfaccia.Neumorfico), "", () => _ = CambiaTema(TemaInterfaccia.Neumorfico))));
        menu.Items.Add(MenuVoci("_Avventura",
            ("Proprietà dell'avventura", "", () => { _doc.Selezione = null; _proprieta.Mostra(); }), ("Nuova stanza", "", NuovaStanza), ("-", "", null),
            ("Controlla", "F7", Controlla), ("Compila", "F6", () => _ = Compila()), ("Gioca", "F5", () => _ = Gioca()),
            ("Mostra il codice Inform", "", () => { _codice.Text = GeneratoreInform.Genera(_doc.Avventura).Testo; _schede.SelectedItem = _schedaCodice; }),
            ("-", "", null), ("Mappe da tavolo (PDF)…", "", () => _ = EsportaMappe(null)),
            ("Carte degli oggetti (PDF)…", "", () => _ = StampaCarte(null))));
        menu.Items.Add(MenuVoci("_Strumenti", ("Bestiario personale (mostri personalizzati)…", "", () => _ = ApriBestiario(false)),
            ("I miei oggetti (magici e personalizzati)…", "", () => _ = ApriOggetti()),
            ("Usa l'interprete incluso (Lectrote)", "", UsaInterpreteIncluso), ("Scegli un altro interprete per giocare…", "", () => _ = ScegliInterprete())));
        var aiuto = MenuVoci("_?", ("Manuale (PDF)", "", ApriManuale), ("Guida rapida", "F1", () => _ = Guida()), ("-", "", null),
            ("Cerca aggiornamenti", "", () => _ = CercaAggiornamenti(true)), ("Informazioni su Forgia", "", () => _ = Informazioni()));
        var allAvvio = new MenuItem { Header = "Cerca aggiornamenti all'avvio", ToggleType = MenuItemToggleType.CheckBox, IsChecked = _imp.CercaAggiornamenti };
        ToolTip.SetTip(allAvvio, "A ogni avvio controlla su GitHub se è uscita una nuova versione");
        allAvvio.Click += (_, _) => { _imp.CercaAggiornamenti = allAvvio.IsChecked; _imp.Salva(); };
        aiuto.Items.Insert(aiuto.Items.Count - 1, allAvvio);
        menu.Items.Add(aiuto);
        DockPanel.SetDock(menu, Dock.Top);
        radice.Children.Add(menu);

        // Barra degli strumenti
        var barraSx = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, ClipToBounds = true };
        foreach (var (t, tip, az) in new (string, string, Action)[]
        {
            ("✚  Nuova", "Nuova avventura", () => _ = Nuovo(false)), ("📂  Apri", "Apri un'avventura", () => _ = Apri()), ("💾  Salva", "Salva", () => _ = Salva(false)),
            ("↶", "Annulla", () => _doc.Annulla()), ("↷", "Ripeti", () => _doc.Ripeti()), ("▢  Nuova stanza", "Aggiunge una stanza", NuovaStanza),
            ("⌖  Inquadra", "Inquadra tutta la mappa", () => _mappa.Centra()), ("🖨  Mappe da tavolo", "Esporta le mappe delle stanze in PDF", () => _ = EsportaMappe(null)),
        })
        {
            var pb = PulsanteBarra(t, tip, az);
            if (t.Contains("Mappe da tavolo")) _soloDnd.Add(pb);
            barraSx.Children.Add(pb);
        }
        var barraDx = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Margin = new Thickness(8, 0, 0, 0) };
        barraDx.Children.Add(PulsanteBarra("✔  Controlla", "Cerca errori (F7)", Controlla));
        barraDx.Children.Add(PulsanteBarra("⚒  Compila", "Genera e compila il gioco (F6)", () => _ = Compila()));
        var gioca = PulsanteBarra("▶  Gioca", "Compila e apri il gioco (F5)", () => _ = Gioca());
        gioca.Classes.Add("gemma");
        barraDx.Children.Add(gioca);
        var barra = new DockPanel();
        DockPanel.SetDock(barraDx, Dock.Right);
        barra.Children.Add(barraDx); barra.Children.Add(barraSx);
        var bordoBarra = Tema.Barra(Tema.TexLegno, barra, false, new Thickness(6, 5, 6, 7));
        DockPanel.SetDock(bordoBarra, Dock.Top);
        radice.Children.Add(bordoBarra);

        // Avviso di nuova versione
        var dopo = PulsanteBarra("Più tardi", "Nasconde l'avviso fino al prossimo avvio", () => _barraAggiornamento.IsVisible = false);
        var scarica = _pulsanteAggiorna = PulsanteBarra("Aggiorna e riavvia", "Con il tuo permesso scarica la nuova versione, sostituisce l'app e la riapre", () => _ = Aggiorna());
        var pulsanti = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { scarica, dopo } };
        DockPanel.SetDock(pulsanti, Dock.Right);
        _barraAggiornamento.Background = Tema.TexPergamena;
        _barraAggiornamento.Child = new DockPanel { Children = { pulsanti, _testoAggiornamento } };
        DockPanel.SetDock(_barraAggiornamento, Dock.Top);
        radice.Children.Add(_barraAggiornamento);

        // Barra di stato
        var stato = new DockPanel();
        DockPanel.SetDock(_conteggi, Dock.Right);
        stato.Children.Add(_conteggi);
        DockPanel.SetDock(_spiaControllo, Dock.Right);
        stato.Children.Add(_spiaControllo);
        if (Tema.SpiaStato() is { } spia) { DockPanel.SetDock(spia, Dock.Left); stato.Children.Add(spia); }
        stato.Children.Add(_stato);
        ToolTip.SetTip(_conteggi, "Quanti elementi contiene l'avventura");
        _stato.TextTrimming = TextTrimming.CharacterEllipsis;
        var bordoStato = Tema.Barra(Tema.TexCuoioRosso, stato, true, new Thickness(12, 6, 12, 5));
        DockPanel.SetDock(bordoStato, Dock.Bottom);
        radice.Children.Add(bordoStato);

        // Area di lavoro
        var griglia = new Grid { ColumnDefinitions = new ColumnDefinitions("250,5,*,5,400"), Margin = new Thickness(4) };
        var colonna = griglia.ColumnDefinitions[4];
        colonna.MinWidth = 240;
        if (_imp.LarghezzaProprieta is { } larghezza) colonna.Width = new GridLength(Math.Clamp(larghezza, 240, 900));
        Closed += (_, _) =>
        {
            if (colonna.ActualWidth < 1 || Math.Abs(colonna.ActualWidth - (_imp.LarghezzaProprieta ?? 400)) <= 1) return;
            _imp.LarghezzaProprieta = Math.Round(colonna.ActualWidth);
            _imp.Salva();
        };
        var sinistra = new Grid { RowDefinitions = new RowDefinitions("*,5,*") };
        var p1 = Pannello("Esplora avventura", ConRicerca(_cercaAlbero, _albero), suggerimento: "Stanze, contenuti e uscite dell'avventura in forma di elenco");
        var p2 = Pannello("Casella degli strumenti", ConRicerca(_cercaStrumenti, _casella), suggerimento: "Clicca un elemento per aggiungerlo alla stanza selezionata");
        Grid.SetRow(p2, 2);
        var split1 = new GridSplitter { Background = Tema.Divisore, ResizeDirection = GridResizeDirection.Rows };
        Grid.SetRow(split1, 1);
        sinistra.Children.Add(p1); sinistra.Children.Add(split1); sinistra.Children.Add(p2);
        griglia.Children.Add(sinistra);

        var centro = new Grid { RowDefinitions = new RowDefinitions("*,5,190") };
        var pm = Pannello("Mappa", _mappa, _titoloMappa, "Trascina le stanze per spostarle, ⊕ per collegarle; rotella per lo zoom, trascina lo sfondo per spostare la vista");
        var split2 = new GridSplitter { Background = Tema.Divisore, ResizeDirection = GridResizeDirection.Rows };
        Grid.SetRow(split2, 1);
        var basso = Tema.Cornice(_schede);
        Grid.SetRow(basso, 2);
        centro.Children.Add(pm); centro.Children.Add(split2); centro.Children.Add(basso);
        Grid.SetColumn(centro, 2);
        griglia.Children.Add(centro);

        var destra = Pannello("Proprietà", _proprieta, suggerimento: "Le caratteristiche dell'elemento selezionato");
        Grid.SetColumn(destra, 4);
        griglia.Children.Add(destra);
        foreach (var c in new[] { 1, 3 })
        {
            var s = new GridSplitter { Background = Tema.Divisore, ResizeDirection = GridResizeDirection.Columns };
            Grid.SetColumn(s, c);
            griglia.Children.Add(s);
        }
        radice.Children.Add(griglia);
        // voci dei menu che non servono nelle avventure classiche
        foreach (var mi in menu.Items.OfType<MenuItem>().SelectMany(m => m.Items.OfType<MenuItem>()))
            if (mi.Header is string h && (h.StartsWith("Mappe da tavolo") || h.StartsWith("Bestiario personale") || h.StartsWith("Carte degli oggetti") || h.StartsWith("I miei oggetti"))) _soloDnd.Add(mi);
        return radice;
    }

    /// <summary>Suggerimenti delle voci di menu (gli stessi dell'editor Windows).</summary>
    private static readonly Dictionary<string, string> SuggerimentiMenu = new()
    {
        ["?"] = "Manuale e informazioni",
        ["Annulla"] = "Annulla l'ultima modifica",
        ["Apri la cartella di compilazione"] = "Apre la cartella con il codice Inform generato e il gioco compilato",
        ["Apri…"] = "Apre un file .forgia salvato",
        ["Avventura"] = "Proprietà, controllo, compilazione e gioco",
        ["Bestiario personale (mostri personalizzati)…"] = "Crea e modifica i tuoi mostri, disponibili in tutte le avventure",
        ["Compila"] = "Genera il codice Inform e compila il gioco",
        ["Comprimi tutte le stanze"] = "Mostra solo il riepilogo dei contenuti delle stanze",
        ["Controlla"] = "Cerca errori e avvisi nell'avventura",
        ["Disegno senza scheda video (più compatibile)"] = "Se Forgia si blocca o si chiude ridimensionando la finestra, attiva questa voce: il disegno non usa la scheda video",
        ["Duplica"] = "Duplica l'elemento selezionato",
        ["Elimina"] = "Elimina l'elemento selezionato",
        ["Cerca e sostituisci nei testi…"] = "Cerca un testo in nomi, descrizioni, dialoghi e reazioni di tutta l'avventura e, se vuoi, lo sostituisce",
        ["Esci"] = "Chiude Forgia (chiede di salvare le modifiche)",
        ["Espandi tutte le stanze"] = "Mostra il contenuto di tutte le stanze sulla mappa",
        ["Esporta il gioco (.ulx)…"] = "Compila e salva il gioco Glulx (.ulx) da distribuire o giocare con qualsiasi interprete",
        ["Esporta il gioco con interprete (.html)…"] = "Compila e salva un unico file HTML con gioco e interprete: si gioca offline in qualsiasi browser, senza installare nulla",
        ["Esporta l'app per macOS (Lectrote)…"] = "Crea un'app per Mac (Intel e Apple Silicon) con il gioco e l'interprete Lectrote, da avviare con un doppio clic",
        ["Esporta l'app per Windows (Lectrote)…"] = "Crea una cartella con il programma .exe del gioco e l'interprete Lectrote, per giocare su Windows",
        ["Usa l'interprete incluso (Lectrote)"] = "Gioca apre l'avventura con Lectrote, incluso in Forgia (è la scelta predefinita)",
        ["Scegli un altro interprete per giocare…"] = "Indica un altro programma da usare per giocare (per esempio Gargoyle) al posto di quello incluso",
        ["File"] = "Nuove avventure, apertura, salvataggio ed esportazione",
        ["Gioca"] = "Compila e apre il gioco nell'interprete",
        ["Guida rapida"] = "Riassunto dei comandi della mappa e delle scorciatoie",
        ["Informazioni su Forgia"] = "Versione, licenze e riconoscimenti",
        ["Inquadra tutta la mappa"] = "Adatta lo zoom per vedere tutte le stanze",
        ["Manuale (PDF)"] = "Apre il manuale completo di Forgia",
        ["Mappe da tavolo (PDF)…"] = "Esporta in PDF le mappe delle stanze viste dall'alto",
        ["Carte degli oggetti (PDF)…"] = "Stampa gli oggetti magici e personalizzati come carte da gioco, da dare ai giocatori al tavolo",
        ["I miei oggetti (magici e personalizzati)…"] = "Crea e modifica i tuoi oggetti, disponibili in tutte le avventure",
        ["Modifica"] = "Annulla, ripeti, duplica ed elimina",
        ["Mostra il codice Inform"] = "Mostra il codice Inform 6 generato dall'avventura",
        ["Nuova avventura…"] = "Sceglie che avventura creare: con le regole della quinta edizione o classica, oppure un esempio",
        ["Nuova dall'esempio (Il Faro di Capo Nebbia, classica)"] = "Apre una copia della breve avventura classica d'esempio: niente dadi né combattimenti, solo enigmi, personaggi e punteggio",
        ["Nuova dall'esempio (La campana dei sette venti, classica grande)"] = "Apre un'avventura classica grande e completa: un giallo in un ospizio di montagna, con enigmi a più indizi",
        ["Nuova dall'esempio (L'orologio di Valdombra, il tutorial classico)"] = "Apre l'avventura classica costruita passo per passo nel tutorial del manuale (capitolo 15): utile per confrontarla con la tua",
        ["Nuova dall'esempio (La Cripta del Bosco)"] = "Apre una copia della breve avventura d'esempio, da studiare o modificare",
        ["Tema: Classico (cuoio e bronzo antico)"] = "Cuoio scuro, cornici e targhe di bronzo antico, medaglioni: il tema di serie (si applica riavviando Forgia)",
        ["Tema: Standard (tomo del Master)"] = "Cuoio rosso, ottone lucido, pergamena e oro, più leggero e compatto (si applica riavviando Forgia)",
        ["Tema: Studio (scuro, skeumorfico)"] = "Plancia scura come uno strumento da studio, display luminosi, accenti viola e arancio (si applica riavviando Forgia)",
        ["Tema: Neumorfico (chiaro, morbido)"] = "Superfici chiare e morbide con rilievi d'ombra, accento azzurro (si applica riavviando Forgia)",
        ["Nuova dall'esempio (Il Mulino dei Lupi, il tutorial)"] = "Apre l'avventura costruita passo per passo nel tutorial del manuale (capitolo 5)",
        ["Nuova dall'esempio (Le Segrete di Rocca Corvina)"] = "Apre una copia dell'avventura completa Rocca Corvina: enigma, Sigillo Nero, magie di Malvo",
        ["Nuova dall'esempio (La Sesta Lama, vendetta a Sharn)"] = "Apre una copia dell'avventura grande: trentasette stanze, cinque boss da sconfiggere o risparmiare, più strade e tre finali, dal 1° al 6° livello",
        ["Nuova stanza"] = "Aggiunge una stanza al centro della mappa",
        ["Proprietà dell'avventura"] = "Titolo, introduzione, livello iniziale, avanzamento e condizione di vittoria",
        ["Ripeti"] = "Ripete la modifica annullata",
        ["Salva"] = "Salva l'avventura nel file corrente",
        ["Salva con nome…"] = "Salva l'avventura in un nuovo file .forgia",
        ["Strumenti"] = "Bestiario personale, i miei oggetti e interprete",
        ["Visualizza"] = "Zoom e disposizione della mappa",
        ["Zoom avanti"] = "Ingrandisce la mappa",
        ["Zoom indietro"] = "Rimpicciolisce la mappa",
    };

    /// <summary>Il sottomenu dei recenti, da inserire nel menu File (MenuVoci è statico).</summary>
    private static MenuItem? _recentiCondiviso;

    private static MenuItem MenuVoci(string titolo, params (string Testo, string Tasto, Action? Azione)[] voci)
    {
        var mi = new MenuItem { Header = titolo, Foreground = Tema.TestoMenu };
        if (SuggerimentiMenu.TryGetValue(titolo.Replace("_", ""), out var tipMenu)) ToolTip.SetTip(mi, tipMenu);
        foreach (var (testo, tasto, azione) in voci)
        {
            if (testo == "-") { mi.Items.Add(new Separator()); continue; }
            if (testo == "@recenti") { mi.Items.Add(_recentiCondiviso!); continue; }
            var v = new MenuItem { Header = testo, InputGesture = string.IsNullOrEmpty(tasto) ? null : Gesto(tasto) };
            if (azione != null) v.Click += (_, _) => azione();
            ToolTip.SetTip(v, SuggerimentiMenu.TryGetValue(testo, out var tip) ? tip : testo);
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
        var b = new Button { Content = testo };
        ToolTip.SetTip(b, tip);
        b.Click += (_, _) => azione();
        return b;
    }

    private readonly TextBox _cercaMostri = new() { Watermark = "🔍  Cerca un mostro (nome, tipo o «gs 3»)…", Margin = new Thickness(4, 2) };
    private readonly StackPanel _risultatiMostri = new();

    private Expander? _sezioneMostri;

    /// <summary>Si costruisce una volta sola: passando da un'avventura classica a una di quinta edizione si riusa,
    /// staccata dalla casella di prima (un controllo non può stare in due posti).</summary>
    private Control SezioneMostri()
    {
        if (_sezioneMostri != null)
        {
            (_sezioneMostri.Parent as Panel)?.Children.Remove(_sezioneMostri);
            return _sezioneMostri;
        }
        var sp = new StackPanel();
        _cercaMostri.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) AggiornaRisultatiMostri(); };
        sp.Children.Add(_cercaMostri);
        var nuovo = new Button { Content = "✚  Crea un mostro…", HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(4, 2) };
        nuovo.Click += (_, _) => _ = ApriBestiario(true);
        sp.Children.Add(nuovo);
        sp.Children.Add(_risultatiMostri);
        AggiornaRisultatiMostri();
        return _sezioneMostri = new Expander
        {
            Header = Tema.TestataGruppo("Mostri"),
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
                HorizontalContentAlignment = HorizontalAlignment.Left, Margin = new Thickness(4, 2), FontSize = 13, Classes = { "voce" },
            };
            ToolTip.SetTip(b, personale ? "Mostro del tuo bestiario personale" : $"{m.NomeInglese} · {m.Tipo}, taglia {m.Taglia}");
            var codice = "mostro:" + m.Chiave;
            b.Click += (_, _) => ClicStrumento(codice);
            _risultatiMostri.Children.Add(b);
        }
        var nota = trovati.Count == 0 ? "Nessun mostro trovato." : trovati.Count > massimo ? $"… e altri {trovati.Count - massimo}: affina la ricerca." : $"{trovati.Count} mostri.";
        _risultatiMostri.Children.Add(new TextBlock { Text = nota, FontStyle = FontStyle.Italic, Foreground = Tema.Tenue, Margin = new Thickness(8, 2, 4, 4), TextWrapping = TextWrapping.Wrap });
    }

    private async Task ApriBestiario(bool nuovo)
    {
        var w = new FinestraBestiario(Operazioni.Personale!);
        if (nuovo) w.Opened += (_, _) => w.NuovoMostro();
        await w.ShowDialog(this);
        AggiornaRisultatiMostri();
    }

    private async Task ApriOggetti()
    {
        await new FinestraOggetti(Operazioni.Oggetti!, _imp.UltimaCartella).ShowDialog(this);
        RicostruisciCasella();
    }

    /// <summary>Le carte degli oggetti in PDF: quella chiesta o quelle dell'avventura.</summary>
    private async Task StampaCarte(IEnumerable<Oggetto>? scelti)
    {
        var w = new FinestraCarte(_doc.Avventura, scelti, _imp.UltimaCartella);
        await w.ShowDialog(this);
        if (w.Salvato != null) Stato("Carte salvate in " + w.Salvato);
    }

    private readonly ScrollViewer _casella = new();
    private bool? _classicaMostrata;
    private readonly List<Control> _soloDnd = new();

    /// <summary>Casella strumenti e menu cambiano con il tipo di avventura (quinta edizione o classica).</summary>
    private void AdattaAlTipo()
    {
        bool classica = _doc.Avventura.Classica;
        if (_classicaMostrata == classica) return;
        _classicaMostrata = classica;
        RicostruisciCasella();
        foreach (var c in _soloDnd) c.IsVisible = !classica;
    }

    private void RicostruisciCasella() { _casella.Content = CasellaStrumenti(); FiltraStrumenti(); }

    private Control CasellaStrumenti()
    {
        var sp = new StackPanel();
        _vociStrumenti.Clear();
        foreach (var (gruppo, aperto, voci) in Operazioni.CasellaStrumenti(_doc.Avventura).Select(g => g.Gruppo == "Personaggi" ? (g.Gruppo, false, g.Voci) : g)
                     .Concat(_doc.Avventura.Classica ? Array.Empty<(string, bool, (string, string, string)[])>() : Operazioni.GruppiMagici().Select(g => (g.Gruppo, g.Gruppo == "I miei oggetti", g.Voci))))
        {
            var interno = new StackPanel();
            foreach (var (icona, nome, codice) in voci)
            {
                var b = new Button
                {
                    Content = $"{icona}   {nome}", HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(4, 2), FontSize = 13, Classes = { "voce" },
                };
                ToolTip.SetTip(b, codice == "stanza" ? "Aggiunge una stanza" : "Aggiunge l'elemento alla stanza selezionata");
                b.Click += (_, _) => ClicStrumento(codice);
                interno.Children.Add(b);
            }
            var exp = new Expander
            {
                Header = Tema.TestataGruppo(gruppo),
                IsExpanded = aperto, Content = interno, Margin = new Thickness(4, 4, 4, 0), HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            foreach (var (b, (_, nome, _)) in interno.Children.Zip(voci)) _vociStrumenti.Add((b, $"{nome} {gruppo}", exp));
            sp.Children.Add(exp);
            if (gruppo == "Personaggi" && !_doc.Avventura.Classica) sp.Children.Add(SezioneMostri());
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
        if (a.Classica)
            _conteggi.Text = $"Stanze: {a.Stanze.Count}   Uscite: {a.Collegamenti.Count}   Cose: {tutte.OfType<Cosa>().Count()}   Personaggi: {tutte.OfType<Persona>().Count()}   Punti: {Forgia.Core.Generazione.GeneratoreClassico.PunteggioMassimo(a)}";
        else
        _conteggi.Text = $"Stanze: {a.Stanze.Count}   Uscite: {a.Collegamenti.Count}   Mostri: {tutte.OfType<Mostro>().Count()}   Oggetti: {tutte.OfType<Oggetto>().Count()}   Trappole: {tutte.OfType<Trappola>().Count()}";
        AggiornaTitolo();
    }

    private readonly TextBox _cercaAlbero = new() { Watermark = "🔍  Cerca stanze, personaggi, oggetti…", Margin = new Thickness(4, 3) };
    private readonly TextBox _cercaStrumenti = new() { Watermark = "🔍  Cerca nella casella…", Margin = new Thickness(4, 3) };
    private readonly List<(Control Voce, string Testo, Expander Gruppo)> _vociStrumenti = new();

    /// <summary>Casella di ricerca sopra un pannello; Esc la svuota.</summary>
    private Control ConRicerca(TextBox cerca, Control contenuto)
    {
        if (cerca.Tag == null)
        {
            cerca.Tag = "pronta";
            cerca.KeyDown += (_, e) => { if (e.Key == Key.Escape && !string.IsNullOrEmpty(cerca.Text)) { cerca.Text = ""; e.Handled = true; } };
            cerca.PropertyChanged += (_, e) =>
            {
                if (e.Property != TextBox.TextProperty) return;
                if (cerca == _cercaAlbero) AggiornaAlbero();
                else { _cercaMostri.Text = cerca.Text; FiltraStrumenti(); }
            };
        }
        var dp = new DockPanel();
        DockPanel.SetDock(cerca, Dock.Top);
        dp.Children.Add(cerca);
        dp.Children.Add(contenuto);
        return dp;
    }

    private string FiltroAlbero => (_cercaAlbero.Text ?? "").Trim();

    private bool Trovata(Entita e) => Operazioni.Corrisponde($"{e.Nome} {e.Sinonimi} {TipoDi(e)}", FiltroAlbero) || e.Figli().Any(Trovata);

    private static string TipoDi(Entita e) => e switch
    {
        Mostro => "mostro", Oggetto o => Simboli.NomeTipo(o.Tipo), Trappola => "trappola", Persona => "personaggio", _ => "cosa"
    };

    private void FiltraStrumenti()
    {
        var f = (_cercaStrumenti.Text ?? "").Trim();
        foreach (var (voce, testo, _) in _vociStrumenti) voce.IsVisible = Operazioni.Corrisponde(testo, f);
        foreach (var g in _vociStrumenti.Select(v => v.Gruppo).Distinct().ToList())
        {
            bool qualcuna = _vociStrumenti.Any(v => v.Gruppo == g && v.Voce.IsVisible);
            g.IsVisible = qualcuna;
            if (f.Length > 0 && qualcuna) g.IsExpanded = true;
        }
    }

    private void AggiornaAlbero()
    {
        _sincronizza = true;
        var a = _doc.Avventura;
        var filtro = FiltroAlbero;
        bool filtra = filtro.Length > 0;
        var radice = new TreeViewItem { Header = $"📜  {a.Titolo}", IsExpanded = true, FontWeight = FontWeight.Bold };
        foreach (var s in a.Stanze.OrderBy(s => s.Nome))
        {
            bool stanzaTrovata = Operazioni.Corrisponde(s.Nome + " stanza", filtro);
            var contenuto = s.Contenuto.Where(e => !filtra || stanzaTrovata || Trovata(e)).ToList();
            if (filtra && !stanzaTrovata && contenuto.Count == 0) continue;
            var ns = NodoConMenu($"{(a.StanzaInizialeId == s.Id ? "★" : "▢")}  {s.Nome}", s);
            foreach (var e in contenuto) Nodo(ns, e);
            radice.Items.Add(ns);
        }
        var collegamenti = a.Collegamenti.Where(c => !filtra || Operazioni.Corrisponde(
            $"{a.TrovaStanza(c.DaStanzaId)?.Nome} {a.TrovaStanza(c.AStanzaId)?.Nome} {c.Direzione.Nome()} {c.Porta?.Nome} uscita porta", filtro)).ToList();
        if (collegamenti.Count > 0)
        {
            var u = new TreeViewItem { Header = $"⇄  Uscite ({collegamenti.Count})", Tag = "uscite", FontWeight = FontWeight.Normal, IsExpanded = filtra };
            foreach (var c in collegamenti)
                u.Items.Add(NodoConMenu($"{a.TrovaStanza(c.DaStanzaId)?.Nome} → {c.Direzione.Nome()} → {a.TrovaStanza(c.AStanzaId)?.Nome}", c));
            radice.Items.Add(u);
        }
        if (filtra && radice.Items.Count == 0)
            radice.Items.Add(new TreeViewItem { Header = "Nessun elemento trovato.", IsEnabled = false, FontStyle = FontStyle.Italic });
        _albero.Items.Clear();
        _albero.Items.Add(radice);
        _sincronizza = false;
        SelezionaNellAlbero(_doc.Selezione);
    }

    /// <summary>Voce dell'albero con il menu del tasto destro (lo stesso della mappa).</summary>
    private TreeViewItem NodoConMenu(string testo, object tag)
    {
        var n = new TreeViewItem { Header = testo, Tag = tag, IsExpanded = true, FontWeight = FontWeight.Normal };
        n.PointerReleased += (_, e) =>
        {
            if (e.InitialPressMouseButton != MouseButton.Right || e.Handled) return;
            ContextMenu? menu = tag switch
            {
                Entita en => _mappa.MenuEntita(en), Stanza st => _mappa.MenuStanza(st), Collegamento co => _mappa.MenuCollegamento(co), _ => null
            };
            if (menu == null) return;
            _doc.Selezione = tag;
            menu.Open(n);
            e.Handled = true;
        };
        return n;
    }

    private void Nodo(TreeViewItem padre, Entita e)
    {
        var n = NodoConMenu($"{Simboli.Simbolo(e)}  {Gemelli.NomeMostrato(_doc.Avventura, e)}", e);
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
            case Key.F when cmd && (e.KeyModifiers & KeyModifiers.Alt) != 0: CercaSostituisci(); break;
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

    /// <summary>Le risorse dei temi si caricano all'avvio: il cambio si applica riavviando Forgia.</summary>
    private async Task CambiaTema(TemaInterfaccia tema)
    {
        if (tema == Tema.Attuale) { Stato($"Il tema «{Tema.Nome(tema)}» è già quello in uso."); return; }
        _imp.Tema = tema.ToString();
        _imp.Salva();
        var r = await Dialoghi.Chiedi(this, "Forgia", $"Il tema «{Tema.Nome(tema)}» si applica riavviando Forgia.\n\nRiavviare adesso? L'avventura aperta verrà riaperta.", "Riavvia", "Più tardi");
        if (r != "Riavvia") { Stato($"Tema «{Tema.Nome(tema)}»: vale dal prossimo avvio."); return; }
        if (!await ConfermaAbbandono()) return;
        try
        {
            var avvio = new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false };
            if (_doc.Percorso != null && File.Exists(_doc.Percorso)) avvio.ArgumentList.Add(_doc.Percorso);
            System.Diagnostics.Process.Start(avvio);
        }
        catch (Exception ex)
        {
            await Dialoghi.Messaggio(this, "Impossibile riavviare Forgia: " + ex.Message + "\nIl nuovo tema vale dal prossimo avvio.");
            return;
        }
        _chiusuraConfermata = true;
        Close();
    }

    private async Task<bool> ConfermaAbbandono()
    {
        if (!_doc.Modificato) return true;
        var r = await Dialoghi.Chiedi(this, "Forgia", $"Vuoi salvare le modifiche a «{_doc.Avventura.Titolo}»?", "Salva", "Non salvare", "Annulla");
        if (r == "Salva") return await Salva(false);
        return r == "Non salvare";
    }

    private async Task Nuovo(bool esempio)
    {
        if (!esempio) { await NuovoProgetto(avvio: false); return; }
        await NuovoEsempio(Esempi.CriptaDelBosco, "La Cripta del Bosco");
    }

    private async Task NuovoEsempio(Func<Avventura> crea, string titolo)
    {
        if (!await ConfermaAbbandono()) return;
        _doc.Carica(crea(), null);
        _mappa.Centra();
        Stato(Forgia.Core.Editor.NuovoProgetto.MessaggioEsempio(titolo));
    }

    /// <summary>La finestra «Nuovo progetto»: avventura con le regole della quinta edizione, classica, un esempio o un file.</summary>
    private async Task NuovoProgetto(bool avvio)
    {
        if (!avvio && !await ConfermaAbbandono()) return;
        var w = new FinestraNuovoProgetto(_imp, avvio);
        await w.ShowDialog(this);
        Activate();
        if (w.FileRecente != null) { ApriFile(w.FileRecente); return; }
        if (w.ApriFile)
        {
            var file = await Dialoghi.ApriFile(this, "Apri un'avventura", "Avventure di Forgia", "forgia", _imp.UltimaCartella ?? Strumenti.CartellaEsempi);
            if (file != null) ApriFile(file);
            return;
        }
        if (w.Avventura == null) return;
        _doc.Carica(w.Avventura, null);
        _mappa.Centra();
        Stato(w.Messaggio);
    }

    private async Task NuovoMulino()
    {
        if (!await ConfermaAbbandono()) return;
        _doc.Carica(Esempi.MulinoDeiLupi(), null);
        _mappa.Centra();
        Stato("Caricato «Il Mulino dei Lupi», l'avventura del tutorial (capitolo 5 del manuale). Premi F5 per giocarla.");
    }

    private async Task NuovoRocca()
    {
        if (!await ConfermaAbbandono()) return;
        _doc.Carica(Esempi.RoccaCorvina(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio «Le Segrete di Rocca Corvina». Premi F5 per giocarlo.");
    }

    private async Task NuovoSestaLama()
    {
        if (!await ConfermaAbbandono()) return;
        _doc.Carica(Esempi.SestaLama(), null);
        _mappa.Centra();
        Stato("Caricato l'esempio «La Sesta Lama». Premi F5 per giocarlo.");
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
            _imp.UltimaCartella = Path.GetDirectoryName(percorso);
            if (!percorso.StartsWith(Strumenti.CartellaApp)) RicordaRecente(percorso); else _imp.Salva();
            _recupero.Aggiorna(_doc);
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
            _imp.UltimaCartella = Path.GetDirectoryName(percorso);
            RicordaRecente(percorso);
            _recupero.Aggiorna(_doc);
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

    private async Task EsportaHtml()
    {
        var gioco = await CompilaAsync();
        if (gioco == null) return;
        var dest = await Dialoghi.SalvaFile(this, "Esporta il gioco con interprete", "Gioco per il browser", "html", Path.ChangeExtension(Path.GetFileName(gioco), ".html"), _imp.UltimaCartella);
        if (dest == null) return;
        try
        {
            EsportatoreGioco.SalvaHtml(gioco, _doc.Avventura.Titolo, dest);
            Stato("Gioco esportato in " + dest + " — si apre con un doppio clic in qualsiasi browser, anche senza Internet.");
        }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile esportare:\n" + ex.Message); }
    }

    private async Task EsportaApp(SistemaApp sistema)
    {
        var modello = EsportatoreLectrote.TrovaModello(sistema, Strumenti.CartellaApp);
        if (modello == null)
        {
            await Dialoghi.Messaggio(this, $"Manca il modello dell'interprete ({EsportatoreLectrote.NomeFileModello(sistema)}) tra le risorse di Forgia.\nScarica di nuovo Forgia completa dalla pagina delle release.");
            return;
        }
        var gioco = await CompilaAsync();
        if (gioco == null) return;
        var nome = EsportatoreLectrote.NomeApp(_doc.Avventura.Titolo);
        var dest = await Dialoghi.SalvaFile(this, "Esporta l'app del gioco", "App compressa", "zip",
            nome + (sistema == SistemaApp.Mac ? " - Mac" : " - Windows") + ".zip", _imp.UltimaCartella);
        if (dest == null) return;
        var a = _doc.Avventura;
        var info = new InfoApp(a.Titolo, a.Sottotitolo, a.Autore);
        Stato("Creo l'app con l'interprete Lectrote…");
        try
        {
            var dati = await File.ReadAllBytesAsync(gioco);
            var firmata = await Task.Run(() =>
            {
                EsportatoreLectrote.Crea(sistema, modello, dati, info, dest);
                return sistema == SistemaApp.Mac && OperatingSystem.IsMacOS() && FirmaAdHoc(dest, nome);
            });
            Stato("App esportata in " + dest + (sistema == SistemaApp.Mac
                ? firmata ? " (firmata ad-hoc) — il LEGGIMI nello zip spiega come aprirla la prima volta." : " — il LEGGIMI nello zip spiega come aprirla la prima volta."
                : " — si estrae e si avvia con un doppio clic su \"" + nome + ".exe\"."));
        }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile esportare l'app:\n" + ex.Message); }
    }

    /// <summary>Sul Mac rifà la firma ad-hoc dell'app esportata (il gioco aggiunto invalida quella del modello).</summary>
    private static bool FirmaAdHoc(string zip, string nome)
    {
        var lavoro = Path.Combine(Path.GetTempPath(), "forgia-firma-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(lavoro);
            bool Esegui(string cmd, params string[] arg)
            {
                var psi = new System.Diagnostics.ProcessStartInfo(cmd) { RedirectStandardError = true, RedirectStandardOutput = true };
                foreach (var x in arg) psi.ArgumentList.Add(x);
                using var p = System.Diagnostics.Process.Start(psi)!;
                p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd();
                p.WaitForExit();
                return p.ExitCode == 0;
            }
            var cartella = Path.Combine(lavoro, nome);
            if (!Esegui("/usr/bin/ditto", "-x", "-k", zip, lavoro)) return false;
            if (!Esegui("/usr/bin/codesign", "--force", "--deep", "--sign", "-", Path.Combine(cartella, nome + ".app"))) return false;
            var nuovo = zip + ".firmato";
            if (!Esegui("/usr/bin/ditto", "-c", "-k", "--keepParent", cartella, nuovo)) return false;
            File.Move(nuovo, zip, overwrite: true);
            return true;
        }
        catch { return false; }
        finally { try { Directory.Delete(lavoro, true); } catch { } }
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
        _elencoDalControllo = true;
        Stato(p.Count == 0 ? "Nessun problema trovato." : $"{p.Count(x => x.Gravita == Gravita.Errore)} errori, {p.Count(x => x.Gravita == Gravita.Avviso)} avvisi.");
    }

    /// <summary>L'elenco errori mostra il risultato di Controlla (non della compilazione): la spia lo tiene aggiornato.</summary>
    private bool _elencoDalControllo;

    private void MostraProblemi(IEnumerable<Problema> problemi, IEnumerable<MessaggioCompilatore> messaggi, bool porta = true)
    {
        _elencoDalControllo = false;
        var voci = new List<ListBoxItem>();
        foreach (var p in problemi.OrderBy(p => p.Gravita))
            voci.Add(new ListBoxItem { Content = $"{p.Icona}  {p.Messaggio}", Tag = p.ElementoId, Foreground = p.Gravita == Gravita.Errore ? Tema.Rosso : Tema.Avviso });
        foreach (var m in messaggi)
            voci.Add(new ListBoxItem
            {
                Content = $"{(m.Gravita == Gravita.Errore ? "✖" : "⚠")}  Inform: {m.Testo}" + (m.ElementoNome != null ? $"  (in «{m.ElementoNome}»)" : $"  ({m.File}, riga {m.Riga})"),
                Tag = m.ElementoId, Foreground = Tema.Rosso,
            });
        _problemi.ItemsSource = voci;
        _schedaProblemi.Header = voci.Count == 0 ? "Elenco errori" : $"Elenco errori ({voci.Count})";
        if (porta) _schede.SelectedItem = _schedaProblemi;
    }

    private async Task Compila() => await CompilaAsync();

    private async Task<string?> CompilaAsync(Avventura? copia = null)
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
            var avv = copia ?? _doc.Avventura;
            var r = await Task.Run(() => comp.CompilaAsync(avv, Strumenti.CartellaCompilazione(CompilatoreInform.NomeFile(avv.Titolo) + (copia != null ? "-prova" : ""))));
            _output.Text = r.Output.Length > 0 ? r.Output : "(compilazione non eseguita: correggi prima gli errori)";
            if (r.Codice != null) _codice.Text = r.Codice.Testo;
            MostraProblemi(r.Problemi, r.Messaggi);
            if (r.Riuscita)
            {
                _output.Text = $"Gioco compilato: {r.PercorsoGioco}\n(File → Apri la cartella di compilazione; per darlo ad altri: File → Esporta il gioco)\n\n" + _output.Text;
                Stato($"Compilazione riuscita: {r.PercorsoGioco}" + (r.Problemi.Count > 0 ? $" ({r.Problemi.Count} avvisi)" : ""));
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

    /// <summary>Le scelte dell'ultima partita di prova, riproposte alla successiva (finché Forgia è aperta).</summary>
    private OpzioniProva? _ultimaProva;

    private async Task GiocaDaStanza(Stanza s)
    {
        var f = new FinestraProva(_doc.Avventura, s, _ultimaProva);
        await f.ShowDialog(this);
        if (!f.Confermato) return;
        _ultimaProva = f.Opzioni;
        await Gioca(Operazioni.CopiaDaStanza(_doc.Avventura, s, _ultimaProva), $"Partita di prova da «{s.Nome}»: ");
    }

    private async Task Gioca(Avventura? copia = null, string prefisso = "")
    {
        var gioco = await CompilaAsync(copia);
        if (gioco == null) return;
        // ordine: l'interprete scelto dall'utente, poi Lectrote incluso in Forgia, poi Gargoyle se installato
        var scelto = !string.IsNullOrEmpty(_imp.Interprete) && (File.Exists(_imp.Interprete) || Directory.Exists(_imp.Interprete)) ? _imp.Interprete : null;
        if (scelto == null && OperatingSystem.IsMacOS() && EsportatoreLectrote.TrovaModello(SistemaApp.Mac, Strumenti.CartellaApp) is { } modello)
        {
            Stato("Preparo l'interprete incluso (solo la prima volta, qualche secondo)…");
            try
            {
                var exe = await Task.Run(() => InterpreteIncluso.Prepara(SistemaApp.Mac, modello, Impostazioni.Cartella));
                InterpreteIncluso.Gioca(exe, gioco);
                Stato(prefisso + "Buona avventura! (interprete Lectrote incluso)");
                return;
            }
            catch (Exception ex) { Stato("Interprete incluso non disponibile: " + ex.Message); }
        }
        var interprete = scelto ?? Strumenti.TrovaInterprete(_imp);
        if (interprete == null)
        {
            var r = await Dialoghi.Chiedi(this, "Forgia",
                "Per giocare serve un interprete Glulx, per esempio Gargoyle (gratuito): https://github.com/garglk/garglk/releases\n\nSe è già installato, sceglilo adesso.",
                "Scegli…", "Annulla");
            if (r != "Scegli…") return;
            interprete = await ScegliInterprete();
            if (interprete == null) return;
        }
        try { Strumenti.Gioca(interprete, gioco); Stato(prefisso + "Buona avventura!"); }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile avviare l'interprete:\n" + ex.Message); }
    }

    private void UsaInterpreteIncluso()
    {
        _imp.Interprete = null;
        _imp.Salva();
        Stato(EsportatoreLectrote.TrovaModello(SistemaApp.Mac, Strumenti.CartellaApp) != null
            ? "Gioca userà l'interprete incluso (Lectrote)."
            : "L'interprete incluso manca da questa copia di Forgia: Gioca cercherà Gargoyle.");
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
        var w = new FinestraStampa(_doc.Avventura, selezionata);
        await w.ShowDialog(this);
        if (!w.Confermato) return;
        var nome = CompilatoreInform.NomeFile(w.SoloUna ? selezionata!.Nome : _doc.Avventura.Titolo + " mappe");
        var dest = await Dialoghi.SalvaFile(this, "Salva le mappe", "PDF", "pdf", nome + ".pdf", _imp.UltimaCartella);
        if (dest == null) return;
        try
        {
            await File.WriteAllBytesAsync(dest, w.Documento.Salva());
            Stato("Mappe salvate in " + dest);
            Strumenti.Apri(dest);
        }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile creare il PDF:\n" + ex.Message); }
    }

    // ==================================================================
    //  Aiuto
    // ==================================================================

    /// <summary>Cerca su GitHub una versione più recente e, se c'è, lo dice nella barra in alto.</summary>
    private async Task CercaAggiornamenti(bool manuale)
    {
        if (manuale) Stato("Cerco aggiornamenti…");
        try
        {
            var mac = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture == System.Runtime.InteropServices.Architecture.Arm64 ? "-mac-arm64.zip" : "-mac-x64.zip";
            _nuovaVersione = await ControlloVersione.Cerca(typeof(FinestraPrincipale).Assembly.GetName().Version!, mac);
            if (_nuovaVersione != null) MostraAggiornamento(_nuovaVersione);
            if (manuale) Stato(_nuovaVersione != null ? "È disponibile una nuova versione." : "Forgia è aggiornata.");
        }
        catch (Exception ex)
        {
            if (manuale) Stato("Impossibile cercare aggiornamenti: " + ex.Message);
        }
    }

    /// <summary>Pubblico per le schermate di prova.</summary>
    public void MostraAggiornamento(NuovaVersione nuova)
    {
        _nuovaVersione = nuova;
        _testoAggiornamento.Text = $"È disponibile Forgia {nuova.Versione}.";
        _barraAggiornamento.IsVisible = true;
    }

    private static string CartellaAggiornamento => Path.Combine(Impostazioni.Cartella, "aggiornamento");
    private static string FileEsito => Path.Combine(Impostazioni.Cartella, "aggiornamento.txt");

    /// <summary>Chiede il permesso, scarica, controlla e sostituisce l'app: Forgia si chiude e si riapre da sola.</summary>
    private async Task Aggiorna()
    {
        if (_nuovaVersione is not { } nuova) return;
        var app = AggiornamentoMac.App(AppContext.BaseDirectory);
        if (AggiornamentoMac.Impedimento(app) is { } perche)
        {
            if (await Dialoghi.Chiedi(this, "Aggiornamento", $"Non posso aggiornare da sola: {perche}.", "Scarica a mano", "Annulla") == "Scarica a mano") Strumenti.Apri(nuova.Indirizzo);
            return;
        }
        var peso = nuova.Byte > 0 ? $" ({nuova.Byte / 1_000_000} MB)" : "";
        var scelta = await Dialoghi.Chiedi(this, "Aggiornamento",
            $"Autorizzi Forgia a installare la versione {nuova.Versione}?\n\n" +
            $"• La scarica da GitHub{peso} e controlla che il file sia quello pubblicato.\n" +
            $"• Sostituisce l'app in «{Path.GetDirectoryName(app)}» e la riapre.\n\n" +
            "Se la cartella è protetta, macOS chiede la password di un amministratore. Avventure, impostazioni, mostri e oggetti personali restano dove sono.",
            "Autorizza e aggiorna", "Scarica a mano", "Annulla");
        if (scelta == "Scarica a mano") Strumenti.Apri(nuova.Indirizzo);
        if (scelta != "Autorizza e aggiorna") return;
        _pulsanteAggiorna!.IsEnabled = false;
        try
        {
            var zip = await AggiornamentoMac.Scarica(nuova, CartellaAggiornamento,
                p => Avalonia.Threading.Dispatcher.UIThread.Post(() => _testoAggiornamento.Text = $"Scarico Forgia {nuova.Versione}… {p}%"));
            var pronta = await Task.Run(() => AggiornamentoMac.Prepara(zip, nuova.Versione));
            _testoAggiornamento.Text = $"Forgia {nuova.Versione} è pronta: si installa riavviando.";
            if (AltreCopieAperte())
            {
                await Dialoghi.Messaggio(this, "Ci sono altre finestre di Forgia aperte.\n\nSalva e chiudile, poi premi di nuovo «Aggiorna e riavvia».");
                return;
            }
            if (_doc.Modificato && !await ConfermaAbbandono()) return;
            AggiornamentoMac.Avvia(pronta, app!, Environment.ProcessId, FileEsito, _doc.Percorso != null && File.Exists(_doc.Percorso) ? _doc.Percorso : null);
            _chiusuraConfermata = true;
            Close();
        }
        catch (Exception ex)
        {
            Program.Registra("aggiornamento", ex);
            _testoAggiornamento.Text = $"È disponibile Forgia {nuova.Versione}.";
            if (await Dialoghi.Chiedi(this, "Aggiornamento", "Aggiornamento non riuscito: " + ex.Message + "\n\nForgia è rimasta com'era.", "Scarica a mano", "Annulla") == "Scarica a mano") Strumenti.Apri(nuova.Indirizzo);
        }
        finally { _pulsanteAggiorna.IsEnabled = true; }
    }

    /// <summary>Al riavvio: se lo scambio non è riuscito lo dice; poi toglie i file scaricati.</summary>
    private void EsitoAggiornamento()
    {
        try
        {
            if (File.Exists(FileEsito))
            {
                Stato("Aggiornamento non riuscito: " + File.ReadAllText(FileEsito).Trim() + ". Forgia è rimasta com'era.");
                File.Delete(FileEsito);
            }
            if (!AltreCopieAperte() && Directory.Exists(CartellaAggiornamento)) Directory.Delete(CartellaAggiornamento, true);
        }
        catch (Exception ex) { Program.Registra("aggiornamento", ex); }
    }

    private static bool AltreCopieAperte()
    {
        using var io = System.Diagnostics.Process.GetCurrentProcess();
        return System.Diagnostics.Process.GetProcessesByName(io.ProcessName).Any(p => { using (p) return p.Id != io.Id; });
    }

    public void NascondiAggiornamento() => _barraAggiornamento.IsVisible = false;

    private void ApriManuale()
    {
        var pdf = Path.Combine(Strumenti.CartellaApp, "Manuale.pdf");
        Strumenti.Apri(File.Exists(pdf) ? pdf : ControlloVersione.PaginaRelease);
    }

    private Task Guida() => Dialoghi.Chiedi(this, "Guida rapida",
        "• Stanze: tasto destro sulla mappa → Nuova stanza, oppure tasto destro su una stanza → Nuova stanza collegata.\n" +
        "• Uscite: trascina il simbolo ⊕ di una stanza sopra un'altra; la direzione si cambia nelle Proprietà.\n" +
        "• Porte: tasto destro su un'uscita → Aggiungi una porta.\n" +
        "• Mostri, oggetti, trappole: seleziona una stanza e clicca nella Casella degli strumenti, o tasto destro → Aggiungi.\n" +
        "• Forzieri e bottino: tasto destro sul forziere o sul mostro.\n" +
        "• Clic su un punto vuoto della mappa: titolo, introduzione e vittoria.\n" +
        "• Cmd+Alt+F cerca e sostituisce un testo in tutta l'avventura; «Usato da», in fondo alle Proprietà, dice chi richiama l'elemento.\n\n" +
        "F7 controlla, F6 compila, F5 compila e gioca. Il manuale completo è nel menu ?.", "OK");

    private Task Informazioni() => Dialoghi.Chiedi(this, "Informazioni su Forgia",
        $"Forgia {typeof(FinestraPrincipale).Assembly.GetName().Version?.ToString(3)} per macOS\n" +
        "Editor visuale di avventure testuali con le regole di Dungeons & Dragons 2024.\n\n" +
        "Contiene materiale dal System Reference Document 5.2.1 di Wizards of the Coast LLC, con licenza CC-BY-4.0.", "OK");
}
