using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>
/// Opzioni e anteprima di stampa delle mappe da tavolo: a destra si sfogliano le pagine come usciranno nel PDF,
/// ricomposte a ogni scelta. Il file si salva solo dopo «Salva il PDF…».
/// </summary>
public sealed class FinestraStampa : Window
{
    private readonly Avventura _avventura;
    private readonly Stanza? _stanza;
    private readonly RadioButton _scala, _foglio, _tutte, _una;
    private readonly CheckBox _segnalini;
    private readonly VistaPagina _vista = new() { Margin = new Thickness(12) };
    private readonly ScrollViewer _scorri;
    private readonly TextBlock _numero = new() { VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center, MinWidth = 120, Foreground = Tema.Inchiostro };
    private readonly Button _prima, _dopo;
    private double _zoom = 1;
    private bool _pronta;

    /// <summary>Le pagine come finiranno nel file.</summary>
    public DocumentoPdf Documento { get; private set; } = new();
    public int Pagina { get; private set; }
    public bool Confermato { get; private set; }
    public bool SoloUna => _una.IsChecked == true && _stanza != null;

    public FinestraStampa(Avventura a, Stanza? stanza)
    {
        _avventura = a; _stanza = stanza;
        Title = "Mappe da tavolo: anteprima di stampa";
        Width = 1080; Height = 760; MinWidth = 780; MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexPergamena;
        FontFamily = Tema.Testo;

        TextBlock Testo(string t) => new() { Text = t, TextWrapping = TextWrapping.Wrap, Foreground = Tema.Inchiostro };
        _scala = new RadioButton { Content = Testo("Scala reale: 1 quadretto = 2,54 cm (per le miniature), su più fogli A4 da accostare"), IsChecked = true, GroupName = "modo" };
        _foglio = new RadioButton { Content = Testo("Una stanza per foglio A4 (rimpicciolita)"), GroupName = "modo" };
        _segnalini = new CheckBox { Content = Testo("Copia del master: segnalini di mostri, oggetti e trappole con legenda"), IsChecked = true, Margin = new Thickness(0, 10, 0, 0) };
        _tutte = new RadioButton { Content = Testo($"Tutte le stanze ({a.Stanze.Count})"), GroupName = "quali", IsChecked = stanza == null, Margin = new Thickness(0, 10, 0, 0) };
        _una = new RadioButton { Content = Testo(stanza != null ? $"Solo «{stanza.Nome}»" : "Solo la stanza selezionata"), GroupName = "quali", IsChecked = stanza != null, IsEnabled = stanza != null };

        var ok = new Button { Content = "Salva il PDF…", IsDefault = true, Classes = { "gemma" } };
        ok.Click += (_, _) => { Confermato = true; Close(); };
        var annulla = new Button { Content = "Annulla", IsCancel = true };
        annulla.Click += (_, _) => Close();
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 12, 0, 0), Children = { ok, annulla } };
        DockPanel.SetDock(piede, Dock.Bottom);
        var opzioni = new StackPanel
        {
            Spacing = 6, Margin = new Thickness(0, 0, 12, 0),
            Children =
            {
                new TextBlock { Text = "Mappe da tavolo", FontFamily = Tema.Titoli, FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Tema.Rosso },
                Testo("Ogni stanza viene disegnata vista dall'alto, con la griglia da 1,5 m, le porte e gli arredi."),
                _scala, _foglio, _segnalini, _tutte, _una,
            }
        };
        var sinistra = new DockPanel { Width = 290, Margin = new Thickness(16), Children = { piede, new ScrollViewer { Content = opzioni } } };
        DockPanel.SetDock(sinistra, Dock.Left);

        Button Piccolo(string t, string suggerimento, Action azione)
        {
            var b = new Button { Content = t };
            ToolTip.SetTip(b, suggerimento);
            b.Click += (_, _) => azione();
            return b;
        }
        _prima = Piccolo("◀", "Pagina precedente (Pag↑)", () => Vai(Pagina - 1));
        _dopo = Piccolo("▶", "Pagina seguente (Pag↓)", () => Vai(Pagina + 1));
        var comandi = new StackPanel
        {
            Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Spacing = 6, Margin = new Thickness(0, 8, 0, 12),
            Children = { _prima, _numero, _dopo, new Border { Width = 18 }, Piccolo("−", "Rimpicciolisci (⌘ + rotella)", () => Zoom(1 / 1.4)), Piccolo("Intera", "Tutta la pagina nella finestra", () => Zoom(0)), Piccolo("+", "Ingrandisci (⌘ + rotella)", () => Zoom(1.4)) }
        };
        DockPanel.SetDock(comandi, Dock.Bottom);
        _scorri = new ScrollViewer { Content = _vista, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = new SolidColorBrush(Color.FromUInt32(0xFF6E6A64)) };
        _scorri.SizeChanged += (_, _) => Adatta();
        double accumulo = 0; // il trackpad manda tanti piccoli passi: si volta pagina ogni passo intero
        _scorri.AddHandler(PointerWheelChangedEvent, (_, e) =>
        {
            if ((e.KeyModifiers & (KeyModifiers.Meta | KeyModifiers.Control)) != 0) Zoom(Math.Pow(1.2, Math.Clamp(e.Delta.Y, -1, 1)));
            else if (_zoom <= 1)
            {
                accumulo += Math.Clamp(e.Delta.Y, -1, 1);
                if (Math.Abs(accumulo) >= 1) { Vai(Pagina - Math.Sign(accumulo)); accumulo = 0; }
            }
            else return;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
        Content = new DockPanel { Children = { sinistra, new DockPanel { Margin = new Thickness(0, 16, 16, 0), Children = { comandi, _scorri } } } };

        foreach (var c in new ToggleButton[] { _scala, _foglio, _segnalini, _tutte, _una })
            c.IsCheckedChanged += (_, _) =>
            {
                // più tardi: qui l'altra voce del gruppo non è ancora stata spenta
                if (!_pronta) return;
                _pronta = false;
                Avalonia.Threading.Dispatcher.UIThread.Post(() => { _pronta = true; Componi(); });
            };
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.PageDown) Vai(Pagina + 1); else if (e.Key == Key.PageUp) Vai(Pagina - 1); else return;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
        _pronta = true;
        Componi();
    }

    private void Componi()
    {
        var stanze = SoloUna ? new[] { _stanza! } : (IEnumerable<Stanza>)_avventura.Stanze;
        Documento = EsportatoreMappe.Componi(_avventura, stanze, new OpzioniStampa
        {
            Modalita = _scala.IsChecked == true ? ModalitaStampa.ScalaReale : ModalitaStampa.UnFoglio, Segnalini = _segnalini.IsChecked == true,
        });
        Vai(0);
    }

    private void Vai(int pagina)
    {
        int n = Documento.Pagine.Count;
        Pagina = Math.Clamp(pagina, 0, Math.Max(0, n - 1));
        _vista.Pagina = n == 0 ? null : Documento.Pagine[Pagina];
        _numero.Text = n == 0 ? "Nessuna pagina" : $"Pagina {Pagina + 1} di {n}";
        _prima.IsEnabled = Pagina > 0; _dopo.IsEnabled = Pagina < n - 1;
        _scorri.Offset = default;
        Adatta();
    }

    private void Zoom(double fattore) { _zoom = fattore == 0 ? 1 : Math.Clamp(_zoom * fattore, 1, 6); Adatta(); }

    private void Adatta()
    {
        if (_vista.Pagina is not { } p || _scorri.Bounds.Width < 60 || _scorri.Bounds.Height < 60) return;
        _vista.Scala = Math.Min((_scorri.Bounds.Width - 30) / p.Larghezza, (_scorri.Bounds.Height - 30) / p.Altezza) * _zoom;
        _vista.InvalidateMeasure();
        _vista.InvalidateVisual();
    }

    /// <summary>Un foglio del PDF, disegnato con gli stessi comandi scritti nel file.</summary>
    private sealed class VistaPagina : Control
    {
        public PaginaPdf? Pagina { get; set; }
        public double Scala { get; set; } = 0.5;

        public VistaPagina() { HorizontalAlignment = HorizontalAlignment.Center; VerticalAlignment = VerticalAlignment.Center; }

        protected override Size MeasureOverride(Size _) => Pagina == null ? default : new Size(Pagina.Larghezza * Scala, Pagina.Altezza * Scala);

        public override void Render(DrawingContext dc)
        {
            if (Pagina == null) return;
            dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, Pagina.Larghezza * Scala, Pagina.Altezza * Scala));
            Pagina.Disegna(new TelaAvalonia(dc, Scala, 0, 0) { TestoMinimo = 1.5 });
        }
    }
}
