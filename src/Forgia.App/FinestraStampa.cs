using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.App;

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
    private readonly TextBlock _numero = new() { VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center, MinWidth = 120 };
    private readonly Button _prima, _dopo;
    private int _pagina;
    private double _zoom = 1;

    /// <summary>Le pagine come finiranno nel file.</summary>
    public DocumentoPdf Documento { get; private set; } = new();
    public bool SoloUna => _una.IsChecked == true && _stanza != null;

    public FinestraStampa(Avventura a, Stanza? stanza)
    {
        _avventura = a; _stanza = stanza;
        Title = "Mappe da tavolo: anteprima di stampa";
        Width = 1080; Height = 760; MinWidth = 780; MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; ShowInTaskbar = false;
        Background = (Brush)FindResource("TexPergamena");
        Foreground = (Brush)FindResource("Inchiostro");
        FontFamily = (FontFamily)FindResource("FontTesto");

        TextBlock Testo(string t, double sopra = 0) => new() { Text = t, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, sopra, 0, 0) };
        _scala = new RadioButton { Content = Testo("Scala reale: 1 quadretto = 2,54 cm (per le miniature), su più fogli A4 da accostare"), GroupName = "modo", IsChecked = true, Margin = new Thickness(0, 6, 0, 0) };
        _foglio = new RadioButton { Content = Testo("Una stanza per foglio A4 (rimpicciolita)"), GroupName = "modo", Margin = new Thickness(0, 6, 0, 0) };
        _segnalini = new CheckBox { Content = Testo("Copia del master: segnalini di mostri, oggetti e trappole con legenda"), IsChecked = true, Margin = new Thickness(0, 16, 0, 0) };
        _tutte = new RadioButton { Content = $"Tutte le stanze ({a.Stanze.Count})", GroupName = "quali", IsChecked = stanza == null, Margin = new Thickness(0, 16, 0, 0) };
        _una = new RadioButton { Content = Testo(stanza != null ? $"Solo «{stanza.Nome}»" : "Solo la stanza selezionata"), GroupName = "quali", IsChecked = stanza != null, IsEnabled = stanza != null, Margin = new Thickness(0, 6, 0, 0) };

        var ok = new Button { Content = "Salva il PDF…", IsDefault = true, Style = (Style)FindResource("PulsanteRosso"), Margin = new Thickness(0, 0, 6, 0) };
        ok.Click += (_, _) => DialogResult = true;
        var annulla = new Button { Content = "Annulla", IsCancel = true, Style = (Style)FindResource("PulsanteBarra") };
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), Children = { ok, annulla } };
        var opzioni = new StackPanel();
        opzioni.Children.Add(new TextBlock { Text = "Mappe da tavolo", FontFamily = (FontFamily)FindResource("FontTitoli"), FontSize = 18, FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("Rosso") });
        opzioni.Children.Add(Testo("Ogni stanza viene disegnata vista dall'alto, con la griglia da 1,5 m, le porte e gli arredi.", 4));
        foreach (var c in new UIElement[] { _scala, _foglio, _segnalini, _tutte, _una }) opzioni.Children.Add(c);
        var sinistra = new DockPanel { Width = 280, Margin = new Thickness(16) };
        DockPanel.SetDock(piede, Dock.Bottom);
        sinistra.Children.Add(piede);
        sinistra.Children.Add(new ScrollViewer { Content = opzioni, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });

        Button Piccolo(string t, string suggerimento, Action azione)
        {
            var b = new Button { Content = t, ToolTip = suggerimento, Style = (Style)FindResource("PulsanteBarra"), Margin = new Thickness(3, 0, 3, 0) };
            b.Click += (_, _) => azione();
            return b;
        }
        _prima = Piccolo("◀", "Pagina precedente (Pag↑)", () => Vai(_pagina - 1));
        _dopo = Piccolo("▶", "Pagina seguente (Pag↓)", () => Vai(_pagina + 1));
        var comandi = new StackPanel
        {
            Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 8, 0, 12),
            Children = { _prima, _numero, _dopo, new Border { Width = 24 }, Piccolo("−", "Rimpicciolisci (Ctrl + rotella)", () => Zoom(1 / 1.4)), Piccolo("Intera", "Tutta la pagina nella finestra", () => Zoom(0)), Piccolo("+", "Ingrandisci (Ctrl + rotella)", () => Zoom(1.4)) }
        };
        _scorri = new ScrollViewer { Content = _vista, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = new SolidColorBrush(Color.FromRgb(0x6E, 0x6A, 0x64)), Focusable = false };
        _scorri.SizeChanged += (_, _) => Adatta();
        _scorri.PreviewMouseWheel += (_, e) =>
        {
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) Zoom(e.Delta > 0 ? 1.2 : 1 / 1.2);
            else if (_scorri.ScrollableHeight < 1) Vai(_pagina + (e.Delta > 0 ? -1 : 1)); // pagina intera: la rotella sfoglia
            else return;
            e.Handled = true;
        };
        var destra = new DockPanel { Margin = new Thickness(0, 16, 16, 0) };
        DockPanel.SetDock(comandi, Dock.Bottom);
        destra.Children.Add(comandi);
        destra.Children.Add(_scorri);
        var tutto = new DockPanel();
        DockPanel.SetDock(sinistra, Dock.Left);
        tutto.Children.Add(sinistra);
        tutto.Children.Add(destra);
        Content = tutto;

        foreach (var c in new System.Windows.Controls.Primitives.ToggleButton[] { _scala, _foglio, _segnalini, _tutte, _una }) c.Click += (_, _) => Componi();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.PageDown) Vai(_pagina + 1); else if (e.Key == Key.PageUp) Vai(_pagina - 1); else return;
            e.Handled = true;
        };
        Componi();
    }

    /// <summary>Per le verifiche automatiche: sceglie le opzioni come farebbe l'utente.</summary>
    internal void Scegli(bool unFoglio, bool segnalini)
    {
        _foglio.IsChecked = unFoglio; _scala.IsChecked = !unFoglio; _segnalini.IsChecked = segnalini;
        Componi();
    }

    private void Componi()
    {
        var stanze = SoloUna ? new[] { _stanza! } : (IEnumerable<Stanza>)_avventura.Stanze;
        Documento = EsportatoreMappe.Componi(_avventura, stanze, new OpzioniStampa
        {
            Modalita = _scala.IsChecked == true ? ModalitaStampa.ScalaReale : ModalitaStampa.UnFoglio, Segnalini = _segnalini.IsChecked == true,
        });
        _pagina = 0;
        Vai(0);
    }

    internal void Vai(int pagina)
    {
        int n = Documento.Pagine.Count;
        _pagina = Math.Clamp(pagina, 0, Math.Max(0, n - 1));
        _vista.Pagina = n == 0 ? null : Documento.Pagine[_pagina];
        _numero.Text = n == 0 ? "Nessuna pagina" : $"Pagina {_pagina + 1} di {n}";
        _prima.IsEnabled = _pagina > 0; _dopo.IsEnabled = _pagina < n - 1;
        _scorri.ScrollToTop();
        Adatta();
    }

    private void Zoom(double fattore) { _zoom = fattore == 0 ? 1 : Math.Clamp(_zoom * fattore, 1, 6); Adatta(); }

    private void Adatta()
    {
        if (_vista.Pagina is not { } p || _scorri.ActualWidth < 60 || _scorri.ActualHeight < 60) return;
        _vista.Scala = Math.Min((_scorri.ActualWidth - 30) / p.Larghezza, (_scorri.ActualHeight - 30) / p.Altezza) * _zoom;
        _vista.InvalidateMeasure();
        _vista.InvalidateVisual();
    }

    /// <summary>Un foglio del PDF, disegnato con gli stessi comandi scritti nel file.</summary>
    private sealed class VistaPagina : FrameworkElement
    {
        public PaginaPdf? Pagina { get; set; }
        public double Scala { get; set; } = 0.5;

        public VistaPagina() { HorizontalAlignment = HorizontalAlignment.Center; VerticalAlignment = VerticalAlignment.Center; }

        protected override Size MeasureOverride(Size _) => Pagina == null ? default : new Size(Pagina.Larghezza * Scala, Pagina.Altezza * Scala);

        protected override void OnRender(DrawingContext dc)
        {
            if (Pagina == null) return;
            dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, Pagina.Larghezza * Scala, Pagina.Altezza * Scala));
            Pagina.Disegna(new TelaWpf(dc, Scala, 0, 0, VisualTreeHelper.GetDpi(this).PixelsPerDip) { TestoMinimo = 1.5 });
        }
    }
}
