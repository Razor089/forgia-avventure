using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Mappe;

namespace Forgia.Mac;

/// <summary>Anteprima di stampa: le pagine di un PDF da sfogliare e ingrandire (mappe da tavolo e carte degli oggetti).</summary>
public sealed class SfogliaPdf : DockPanel
{
    private readonly VistaPagina _vista = new() { Margin = new Thickness(12) };
    private readonly ScrollViewer _scorri;
    private readonly TextBlock _numero = new() { VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center, MinWidth = 120, Foreground = Tema.Inchiostro };
    private readonly Button _prima, _dopo;
    private double _zoom = 1;

    public DocumentoPdf Documento { get; private set; } = new();
    public int Pagina { get; private set; }

    public SfogliaPdf()
    {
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
        Children.Add(comandi);
        Children.Add(_scorri);
    }

    /// <summary>Mostra un altro documento dalla prima pagina (o da quella dov'era).</summary>
    public void Mostra(DocumentoPdf documento, bool dallInizio = true) { Documento = documento; Vai(dallInizio ? 0 : Pagina); }

    /// <summary>Pag↑ e Pag↓ sfogliano da tutta la finestra.</summary>
    public void Tasto(KeyEventArgs e)
    {
        if (e.Key == Key.PageDown) Vai(Pagina + 1); else if (e.Key == Key.PageUp) Vai(Pagina - 1); else return;
        e.Handled = true;
    }

    public void Vai(int pagina)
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
