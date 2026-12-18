using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Forgia.Core.Editor;

namespace Forgia.Mac;

/// <summary>
/// Cerca e sostituisci nei testi di tutta l'avventura (versione Avalonia, Cmd+Alt+F). La finestra resta aperta accanto
/// all'editor: i risultati si aggiornano a ogni modifica, il doppio clic porta all'elemento, la sostituzione vale per i
/// campi spuntati e si annulla con Cmd+Z.
/// </summary>
public sealed class FinestraCercaSostituisci : Window
{
    private readonly Documento _doc;
    private readonly TextBox _cerca = new() { Watermark = "Testo da cercare", Margin = new Thickness(0, 2, 0, 6) };
    private readonly TextBox _con = new() { Watermark = "Sostituisci con…", Margin = new Thickness(0, 2, 0, 6) };
    private readonly CheckBox _maiuscole = new() { Content = "Maiuscole e minuscole", Margin = new Thickness(0, 0, 16, 0) };
    private readonly CheckBox _intera = new() { Content = "Parola intera" };
    private readonly ListBox _risultati = new() { Background = Brushes.Transparent };
    private readonly TextBlock _info = new() { Margin = new Thickness(0, 4), TextWrapping = TextWrapping.Wrap, Foreground = Tema.Inchiostro };
    private readonly DispatcherTimer _attesa = new() { Interval = TimeSpan.FromMilliseconds(300) };
    private readonly HashSet<(object, string)> _esclusi = new();
    private List<CercaSostituisci.Occorrenza> _trovate = new();
    private string? _esito;

    public FinestraCercaSostituisci(Documento doc)
    {
        _doc = doc;
        Title = "Cerca e sostituisci nei testi";
        Width = 720; Height = 600; MinWidth = 480; MinHeight = 360;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexCuoio;
        FontFamily = Tema.Testo;
        ToolTip.SetTip(_maiuscole, "Distingue «Malvo» da «malvo». Spento, la sostituzione segue le maiuscole del testo trovato");
        ToolTip.SetTip(_intera, "«re» non trova «regina» né «tesoreria»");

        var modulo = new StackPanel { Margin = new Thickness(10, 6, 10, 4) };
        modulo.Children.Add(Etichetta("Cerca:"));
        modulo.Children.Add(_cerca);
        modulo.Children.Add(Etichetta("Sostituisci con:"));
        modulo.Children.Add(_con);
        modulo.Children.Add(new WrapPanel { Children = { _maiuscole, _intera } });
        modulo.Children.Add(_info);

        var comandi = new WrapPanel { Margin = new Thickness(10, 4, 10, 10), HorizontalAlignment = HorizontalAlignment.Right };
        comandi.Children.Add(Bottone("☑  Tutti", "Spunta tutti i campi trovati", () => { _esclusi.Clear(); Aggiorna(); }));
        comandi.Children.Add(Bottone("☐  Nessuno", "Toglie la spunta a tutti i campi trovati", () => { foreach (var o in _trovate) _esclusi.Add(Chiave(o)); Aggiorna(); }));
        comandi.Children.Add(Bottone("⇄  Sostituisci nei campi spuntati", "Sostituisce il testo in tutti i campi spuntati (si annulla con Cmd+Z)", Sostituisci));
        comandi.Children.Add(Bottone("Chiudi", "Chiude la finestra", Close));

        var testa = Pannello("Testo da cercare", modulo);
        testa.Margin = new Thickness(6, 6, 6, 6);
        var elenco = Pannello("Dove compare (doppio clic per andarci)", new ScrollViewer { Content = _risultati });
        elenco.Margin = new Thickness(6, 0);
        var corpo = new DockPanel();
        DockPanel.SetDock(testa, Dock.Top);
        DockPanel.SetDock(comandi, Dock.Bottom);
        corpo.Children.Add(testa);
        corpo.Children.Add(comandi);
        corpo.Children.Add(elenco);
        Content = corpo;

        _attesa.Tick += (_, _) => { _attesa.Stop(); Aggiorna(); };
        _cerca.TextChanged += (_, _) => { _esito = null; Rinvia(); };
        _maiuscole.Click += (_, _) => Aggiorna();
        _intera.Click += (_, _) => Aggiorna();
        _cerca.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _con.Focus(); e.Handled = true; } };
        _con.KeyDown += (_, e) => { if (e.Key == Key.Enter) { Sostituisci(); e.Handled = true; } };
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
        _risultati.DoubleTapped += (_, _) => { if (_risultati.SelectedItem is Control { Tag: CercaSostituisci.Occorrenza o }) _doc.Selezione = o.Elemento; };
        _doc.StrutturaCambiata += Rinvia;
        _doc.ContenutoCambiato += Rinvia;
        Closed += (_, _) => { _doc.StrutturaCambiata -= Rinvia; _doc.ContenutoCambiato -= Rinvia; _attesa.Stop(); };
        Opened += (_, _) => _cerca.Focus();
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
        _trovate = CercaSostituisci.Cerca(_doc.Avventura, _cerca.Text ?? "", _maiuscole.IsChecked == true, _intera.IsChecked == true);
        var righe = new List<Control>();
        foreach (var o in _trovate)
        {
            var oo = o;
            var testi = new StackPanel();
            testi.Children.Add(new TextBlock
            {
                Text = $"{VisitaModello.NomeElemento(_doc.Avventura, o.Elemento)} — {o.Campo}" + (o.Volte > 1 ? $"  (×{o.Volte})" : ""),
                FontWeight = FontWeight.SemiBold, Foreground = Tema.Inchiostro, TextTrimming = TextTrimming.CharacterEllipsis,
            });
            testi.Children.Add(new TextBlock { Text = o.Estratto, Foreground = Tema.Inchiostro, Opacity = 0.8, FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis });
            var spunta = new CheckBox { IsChecked = !_esclusi.Contains(Chiave(o)), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            ToolTip.SetTip(spunta, "Spuntato: il testo viene sostituito in questo campo");
            spunta.Click += (_, _) => { if (spunta.IsChecked == true) _esclusi.Remove(Chiave(oo)); else _esclusi.Add(Chiave(oo)); AggiornaInfo(); };
            var riga = new DockPanel { Tag = o, Margin = new Thickness(2, 3) };
            ToolTip.SetTip(riga, "Doppio clic per selezionare l'elemento");
            DockPanel.SetDock(spunta, Dock.Left);
            riga.Children.Add(spunta);
            riga.Children.Add(testi);
            righe.Add(riga);
        }
        _risultati.ItemsSource = righe;
        AggiornaInfo();
    }

    private void AggiornaInfo()
    {
        string testo;
        if (string.IsNullOrEmpty(_cerca.Text)) testo = "Scrivi il testo da cercare in nomi, descrizioni, dialoghi e reazioni (il codice Inform aggiuntivo resta escluso).";
        else if (_trovate.Count == 0) testo = "Nessun risultato.";
        else testo = $"Trovato {_trovate.Sum(o => o.Volte)} volte in {_trovate.Count} campi; spuntati {_trovate.Count(o => !_esclusi.Contains(Chiave(o)))}.";
        _info.Text = _esito != null ? _esito + "\n" + testo : testo;
    }

    private void Sostituisci()
    {
        var scelte = _trovate.Where(o => !_esclusi.Contains(Chiave(o))).ToList();
        if (string.IsNullOrEmpty(_cerca.Text) || scelte.Count == 0) return;
        int fatte = 0;
        string cerca = _cerca.Text, con = _con.Text ?? "";
        bool maiuscole = _maiuscole.IsChecked == true, intera = _intera.IsChecked == true;
        _doc.Modifica(() => fatte = CercaSostituisci.Sostituisci(scelte, cerca, con, maiuscole, intera));
        _esito = $"✔ Sostituito {fatte} volte in {scelte.Count} campi (Cmd+Z nell'editor per annullare).";
        Aggiorna();
    }

    private static TextBlock Etichetta(string testo) => new() { Text = testo, FontSize = 12, FontStyle = FontStyle.Italic, Foreground = Tema.Nota, Margin = new Thickness(0, 4, 0, 0) };

    private static Button Bottone(string testo, string suggerimento, Action azione)
    {
        var b = new Button { Content = testo, Margin = new Thickness(4, 2, 0, 2) };
        ToolTip.SetTip(b, suggerimento);
        b.Click += (_, _) => azione();
        return b;
    }

    private static Control Pannello(string titolo, Control contenuto)
    {
        var dp = new DockPanel();
        var testa = Tema.Intestazione(new TextBlock { Text = titolo });
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return Tema.Cornice(dp);
    }
}
