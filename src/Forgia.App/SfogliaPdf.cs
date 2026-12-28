using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Mappe;

namespace Forgia.App;

/// <summary>Anteprima di stampa: le pagine di un PDF da sfogliare e ingrandire (mappe da tavolo e carte degli oggetti).</summary>
public sealed class SfogliaPdf : DockPanel
{
    private readonly VistaPagina _vista = new() { Margin = new Thickness(12) };
    private readonly ScrollViewer _scorri;
    private readonly TextBlock _numero = new() { VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center, MinWidth = 120 };
    private readonly Button _prima, _dopo;
    private int _pagina;
    private double _zoom = 1;

    public DocumentoPdf Documento { get; private set; } = new();

    public SfogliaPdf()
    {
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
        DockPanel.SetDock(comandi, Dock.Bottom);
        Children.Add(comandi);
        Children.Add(_scorri);
    }

    /// <summary>Mostra un altro documento dalla prima pagina (o da quella dov'era).</summary>
    public void Mostra(DocumentoPdf documento, bool dallInizio = true) { Documento = documento; Vai(dallInizio ? 0 : _pagina); }

    /// <summary>Pag↑ e Pag↓ sfogliano da tutta la finestra.</summary>
    public void Tasto(KeyEventArgs e)
    {
        if (e.Key == Key.PageDown) Vai(_pagina + 1); else if (e.Key == Key.PageUp) Vai(_pagina - 1); else return;
        e.Handled = true;
    }

    public void Vai(int pagina)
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
