using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Forgia.Core.Editor;

namespace Forgia.App;

/// <summary>
/// Cerca e sostituisci nei testi di tutta l'avventura (Ctrl+H). La finestra resta aperta accanto all'editor:
/// i risultati si aggiornano a ogni modifica, il doppio clic porta all'elemento, la sostituzione vale per i campi spuntati
/// e si annulla con Ctrl+Z.
/// </summary>
public sealed class FinestraCercaSostituisci : Window
{
    private readonly Documento _doc;
    private readonly TextBox _cerca = new() { Margin = new Thickness(0, 2, 0, 6) };
    private readonly TextBox _con = new() { Margin = new Thickness(0, 2, 0, 6) };
    private readonly CheckBox _maiuscole = new() { Content = "Maiuscole e minuscole", Margin = new Thickness(0, 0, 16, 0), ToolTip = "Distingue «Malvo» da «malvo». Spento, la sostituzione segue le maiuscole del testo trovato" };
    private readonly CheckBox _intera = new() { Content = "Parola intera", ToolTip = "«re» non trova «regina» né «tesoreria»" };
    private readonly ListBox _risultati = new() { Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
    private readonly TextBlock _info = new() { Margin = new Thickness(0, 4, 0, 4), TextWrapping = TextWrapping.Wrap };
    private readonly DispatcherTimer _attesa = new() { Interval = TimeSpan.FromMilliseconds(300) };
    /// <summary>Campi tolti dalla sostituzione: restano tolti anche quando l'elenco si aggiorna.</summary>
    private readonly HashSet<(object, string)> _esclusi = new();
    private List<CercaSostituisci.Occorrenza> _trovate = new();
    /// <summary>L'esito dell'ultima sostituzione, mostrato finché non si cerca altro.</summary>
    private string? _esito;

    public FinestraCercaSostituisci(Documento doc)
    {
        _doc = doc;
        Title = "Cerca e sostituisci nei testi";
        Width = 720; Height = 600; MinWidth = 480; MinHeight = 360;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        Background = (Brush)FindResource("TexCuoio");
        FontFamily = (FontFamily)FindResource("FontTesto");
        var inchiostro = (Brush)FindResource("Inchiostro");
        _info.Foreground = inchiostro;
        _maiuscole.Foreground = _intera.Foreground = inchiostro;

        var modulo = new StackPanel { Margin = new Thickness(10, 6, 10, 4) };
        modulo.Children.Add(Etichetta("Cerca:"));
        modulo.Children.Add(_cerca);
        modulo.Children.Add(Etichetta("Sostituisci con:"));
        modulo.Children.Add(_con);
        var opzioni = new WrapPanel();
        opzioni.Children.Add(_maiuscole);
        opzioni.Children.Add(_intera);
        modulo.Children.Add(opzioni);
        modulo.Children.Add(_info);

        var comandi = new WrapPanel { Margin = new Thickness(10, 4, 10, 10), HorizontalAlignment = HorizontalAlignment.Right };
        comandi.Children.Add(Bottone("☑  Tutti", "Spunta tutti i campi trovati", () => { _esclusi.Clear(); Aggiorna(); }));
        comandi.Children.Add(Bottone("☐  Nessuno", "Toglie la spunta a tutti i campi trovati", () => { foreach (var o in _trovate) _esclusi.Add(Chiave(o)); Aggiorna(); }));
        comandi.Children.Add(Bottone("⇄  Sostituisci nei campi spuntati", "Sostituisce il testo in tutti i campi spuntati (si annulla con Ctrl+Z)", Sostituisci));
        comandi.Children.Add(Bottone("Chiudi", "Chiude la finestra", Close));

        var corpo = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
        var testa = Pannello("Testo da cercare", modulo);
        testa.Margin = new Thickness(6, 0, 6, 6);
        DockPanel.SetDock(testa, Dock.Top);
        DockPanel.SetDock(comandi, Dock.Bottom);
        corpo.Children.Add(testa);
        corpo.Children.Add(comandi);
        corpo.Children.Add(Pannello("Dove compare (doppio clic per andarci)", new ScrollViewer { Content = _risultati, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }));
        Content = corpo;

        _attesa.Tick += (_, _) => { _attesa.Stop(); Aggiorna(); };
        _cerca.TextChanged += (_, _) => { _esito = null; Rinvia(); };
        _maiuscole.Click += (_, _) => Aggiorna();
        _intera.Click += (_, _) => Aggiorna();
        _cerca.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _con.Focus(); e.Handled = true; } };
        _con.KeyDown += (_, e) => { if (e.Key == Key.Enter) { Sostituisci(); e.Handled = true; } };
        PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
        _risultati.MouseDoubleClick += (_, _) => { if (_risultati.SelectedItem is FrameworkElement { Tag: CercaSostituisci.Occorrenza o }) _doc.Selezione = o.Elemento; };
        _doc.StrutturaCambiata += Rinvia;
        _doc.ContenutoCambiato += Rinvia;
        Closed += (_, _) => { _doc.StrutturaCambiata -= Rinvia; _doc.ContenutoCambiato -= Rinvia; _attesa.Stop(); };
        Loaded += (_, _) => _cerca.Focus();
        Aggiorna();
    }

    /// <summary>Propone un testo da cercare (quello selezionato nell'editor).</summary>
    public void Metti(string testo)
    {
        if (testo.Length > 0) _cerca.Text = testo;
        _cerca.Focus();
        _cerca.SelectAll();
    }

    private void Rinvia() { _attesa.Stop(); _attesa.Start(); }

    private static (object, string) Chiave(CercaSostituisci.Occorrenza o) => (o.Oggetto, o.Proprieta.Name);

    private void Aggiorna()
    {
        var testo = _cerca.Text;
        _trovate = CercaSostituisci.Cerca(_doc.Avventura, testo, _maiuscole.IsChecked == true, _intera.IsChecked == true);
        _risultati.Items.Clear();
        var inchiostro = (Brush)FindResource("Inchiostro");
        foreach (var o in _trovate)
        {
            var oo = o;
            var testa = new TextBlock { FontWeight = FontWeights.SemiBold, Foreground = inchiostro, TextTrimming = TextTrimming.CharacterEllipsis };
            testa.Text = $"{VisitaModello.NomeElemento(_doc.Avventura, o.Elemento)} — {o.Campo}" + (o.Volte > 1 ? $"  (×{o.Volte})" : "");
            var estratto = new TextBlock { Text = o.Estratto, Foreground = inchiostro, Opacity = 0.8, FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis };
            var testi = new StackPanel();
            testi.Children.Add(testa);
            testi.Children.Add(estratto);
            var spunta = new CheckBox { IsChecked = !_esclusi.Contains(Chiave(o)), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0), ToolTip = "Spuntato: il testo viene sostituito in questo campo" };
            spunta.Click += (_, _) => { if (spunta.IsChecked == true) _esclusi.Remove(Chiave(oo)); else _esclusi.Add(Chiave(oo)); AggiornaInfo(); };
            var riga = new DockPanel { Tag = o, Margin = new Thickness(2, 3, 2, 3), ToolTip = "Doppio clic per selezionare l'elemento" };
            DockPanel.SetDock(spunta, Dock.Left);
            riga.Children.Add(spunta);
            riga.Children.Add(testi);
            _risultati.Items.Add(riga);
        }
        AggiornaInfo();
    }

    private void AggiornaInfo()
    {
        AggiornaRisultato();
        if (_esito != null) _info.Text = _esito + "\n" + _info.Text;
    }

    private void AggiornaRisultato()
    {
        if (_cerca.Text.Length == 0) { _info.Text = "Scrivi il testo da cercare in nomi, descrizioni, dialoghi e reazioni (il codice Inform aggiuntivo resta escluso)."; return; }
        if (_trovate.Count == 0) { _info.Text = "Nessun risultato."; return; }
        int spuntati = _trovate.Count(o => !_esclusi.Contains(Chiave(o)));
        _info.Text = $"Trovato {_trovate.Sum(o => o.Volte)} volte in {_trovate.Count} campi; spuntati {spuntati}.";
    }

    private void Sostituisci()
    {
        var scelte = _trovate.Where(o => !_esclusi.Contains(Chiave(o))).ToList();
        if (_cerca.Text.Length == 0 || scelte.Count == 0) return;
        int fatte = 0;
        string cerca = _cerca.Text, con = _con.Text;
        bool maiuscole = _maiuscole.IsChecked == true, intera = _intera.IsChecked == true;
        _doc.Modifica(() => fatte = CercaSostituisci.Sostituisci(scelte, cerca, con, maiuscole, intera));
        _esito = $"✔ Sostituito {fatte} volte in {scelte.Count} campi (Ctrl+Z nell'editor per annullare).";
        Aggiorna();
    }

    private TextBlock Etichetta(string testo) => new() { Text = testo, Style = (Style)FindResource("EtichettaCampo") };

    private static Button Bottone(string testo, string suggerimento, Action azione)
    {
        var b = new Button { Content = testo, ToolTip = suggerimento, Margin = new Thickness(4, 2, 0, 2), Padding = new Thickness(10, 3, 10, 3) };
        b.Click += (_, _) => azione();
        return b;
    }

    private ContentControl Pannello(string titolo, UIElement contenuto)
    {
        var dp = new DockPanel();
        var testa = new ContentControl { Style = (Style)FindResource("IntestazionePannello"), Content = new ContentControl { Content = titolo, Style = (Style)FindResource("TitoloPannello") } };
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return new ContentControl { Style = (Style)FindResource("CornicePannello"), Content = dp, Margin = new Thickness(6, 0, 6, 0) };
    }
}
