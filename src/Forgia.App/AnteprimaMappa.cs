using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;
using ColoreMappa = Forgia.Core.Mappe.Colore;
using PuntoMappa = Forgia.Core.Mappe.Punto;

namespace Forgia.App;

/// <summary>Disegna la mappa da tavolo con WPF (stesso disegnatore usato per il PDF).</summary>
public sealed class TelaWpf : ITela
{
    private readonly DrawingContext _dc;
    private readonly double _s, _ox, _oy, _ppd;

    public TelaWpf(DrawingContext dc, double scala, double ox, double oy, double pixelsPerDip)
    {
        _dc = dc; _s = scala; _ox = ox; _oy = oy; _ppd = pixelsPerDip;
    }

    private Point P(double x, double y) => new(_ox + x * _s, _oy + y * _s);
    private static Brush? B(ColoreMappa? c) => c is { } x ? new SolidColorBrush(Color.FromRgb(x.R, x.G, x.B)) : null;
    private Pen? Pn(ColoreMappa? c, double sp) => c is { } x ? new Pen(B(x), Math.Max(sp * _s, 0.4)) : null;

    public void Rettangolo(double x, double y, double l, double a, ColoreMappa? riempi, ColoreMappa? tratto = null, double spessore = 0.03) =>
        _dc.DrawRectangle(B(riempi), Pn(tratto, spessore), new Rect(P(x, y), new Size(Math.Max(0, l * _s), Math.Max(0, a * _s))));

    public void Ellisse(double cx, double cy, double rx, double ry, ColoreMappa? riempi, ColoreMappa? tratto = null, double spessore = 0.03) =>
        _dc.DrawEllipse(B(riempi), Pn(tratto, spessore), P(cx, cy), rx * _s, ry * _s);

    public void Poligono(IReadOnlyList<PuntoMappa> punti, ColoreMappa? riempi, ColoreMappa? tratto = null, double spessore = 0.03, bool chiuso = true)
    {
        if (punti.Count < 2) return;
        var g = new StreamGeometry();
        using (var ctx = g.Open())
        {
            ctx.BeginFigure(P(punti[0].X, punti[0].Y), chiuso && riempi != null, chiuso);
            ctx.PolyLineTo(punti.Skip(1).Select(p => P(p.X, p.Y)).ToList(), true, false);
        }
        _dc.DrawGeometry(chiuso ? B(riempi) : null, Pn(tratto, spessore), g);
    }

    public void Linea(double x1, double y1, double x2, double y2, ColoreMappa tratto, double spessore = 0.03, bool tratteggiata = false) =>
        _dc.DrawLine(Pn(tratto, spessore)!, P(x1, y1), P(x2, y2));

    public void Testo(double x, double y, string testo, double dimensione, ColoreMappa colore, Allinea allinea = Allinea.Sinistra, bool grassetto = false)
    {
        if (dimensione * _s < 4) return; // illeggibile in anteprima
        var ft = new FormattedText(testo, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Arial"), FontStyles.Normal, grassetto ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal),
            dimensione * _s, B(colore), _ppd);
        var p = P(x, y);
        double dx = allinea switch { Allinea.Centro => -ft.Width / 2, Allinea.Destra => -ft.Width, _ => 0 };
        _dc.DrawText(ft, new Point(p.X + dx, p.Y - ft.Baseline));
    }
}

/// <summary>
/// Anteprima della mappa da tavolo nel pannello Proprietà. Si possono trascinare gli arredi;
/// tasto destro su un arredo per ruotarlo, ingrandirlo o toglierlo.
/// </summary>
public sealed class AnteprimaMappa : FrameworkElement
{
    private readonly Documento _doc;
    private readonly Stanza _stanza;
    private Pianta? _pianta;
    private double _scala = 20, _mx = DisegnatoreMappa.Margine, _my = DisegnatoreMappa.Margine, _lq = 10, _aq = 8;
    private Arredo? _trascinato;
    private Point _inizio;
    private (int X, int Y) _origine;
    private bool _spostato;
    public bool Segnalini { get; set; } = true;

    public AnteprimaMappa(Documento doc, Stanza stanza)
    {
        _doc = doc;
        _stanza = stanza;
        Cursor = Cursors.Arrow;
        ClipToBounds = true;
        ToolTip = "Trascina gli arredi per spostarli · tasto destro per ruotarli o toglierli";
        MouseLeftButtonDown += Giu;
        MouseMove += Muovi;
        MouseLeftButtonUp += Su;
        MouseRightButtonUp += Menu;
    }

    public void Aggiorna() { _pianta = null; InvalidateMeasure(); InvalidateVisual(); }

    private Pianta Pianta
    {
        get
        {
            if (_pianta != null) return _pianta;
            _pianta = Forgia.Core.Mappe.Pianta.Da(_doc.Avventura, _stanza, Segnalini);
            var (eo, ee, en, es) = DisegnatoreMappa.Estensione(_pianta);
            _mx = eo + 0.2; _my = en + 0.2;
            _lq = _pianta.Larghezza + eo + ee + 0.4; _aq = _pianta.Altezza + en + es + 0.4;
            return _pianta;
        }
    }

    protected override Size MeasureOverride(Size disponibile)
    {
        // Larghezza arrotondata e limitata, altezza proporzionale anch'essa limitata:
        // così la misura è stabile anche mentre la finestra viene ridimensionata.
        double w = double.IsInfinity(disponibile.Width) || disponibile.Width <= 0 ? 320 : Math.Floor(Math.Min(disponibile.Width, 520));
        _ = Pianta;
        if (_lq <= 0 || double.IsNaN(_lq)) _lq = 10;
        _scala = w / _lq;
        return new Size(w, Math.Min(Math.Ceiling(_aq * _scala), 900));
    }

    protected override void OnRender(DrawingContext dc)
    {
        var p = Pianta;
        _scala = ActualWidth / Math.Max(_lq, 0.1);
        dc.DrawRectangle(Brushes.White, new Pen(Brushes.Tan, 1), new Rect(0, 0, ActualWidth, ActualHeight));
        var tela = new TelaWpf(dc, _scala, _mx * _scala, _my * _scala, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        DisegnatoreMappa.Disegna(tela, p, Segnalini, etichette: _scala >= 14);
        if (_trascinato != null)
            dc.DrawRectangle(null, new Pen(Brushes.Red, 2),
                new Rect((_trascinato.X + _mx) * _scala, (_trascinato.Y + _my) * _scala, _trascinato.Larghezza * _scala, _trascinato.Altezza * _scala));
    }

    private (double X, double Y) Quadretto(Point p) => (p.X / _scala - _mx, p.Y / _scala - _my);

    private Arredo? ArredoIn(Point p)
    {
        var (x, y) = Quadretto(p);
        IEnumerable<Arredo> lista = _stanza.Arredi.Count > 0 ? _stanza.Arredi : Pianta.Arredi;
        return lista.Reverse().FirstOrDefault(a => x >= a.X && x < a.X + a.Larghezza && y >= a.Y && y < a.Y + a.Altezza);
    }

    /// <summary>Gli arredi automatici diventano arredi della stanza, modificabili.</summary>
    private Arredo? RendiModificabile(Arredo a)
    {
        if (_stanza.Arredi.Count > 0) return a;
        var generati = Forgia.Core.Mappe.Pianta.GeneraArredi(_doc.Avventura, _stanza);
        _doc.Istantanea();
        foreach (var g in generati) _stanza.Arredi.Add(g);
        return _stanza.Arredi.FirstOrDefault(g => g.Tipo == a.Tipo && g.X == a.X && g.Y == a.Y);
    }

    private void Giu(object sender, MouseButtonEventArgs e)
    {
        var a = ArredoIn(e.GetPosition(this));
        if (a == null) return;
        a = RendiModificabile(a);
        if (a == null) return;
        _trascinato = a;
        _inizio = e.GetPosition(this);
        _origine = (a.X, a.Y);
        _spostato = false;
        CaptureMouse();
        Cursor = Cursors.SizeAll;
        e.Handled = true;
    }

    private void Muovi(object sender, MouseEventArgs e)
    {
        if (_trascinato == null) return;
        var d = e.GetPosition(this) - _inizio;
        int nx = _origine.X + (int)Math.Round(d.X / _scala), ny = _origine.Y + (int)Math.Round(d.Y / _scala);
        nx = Math.Clamp(nx, 0, Math.Max(0, Pianta.Larghezza - _trascinato.Larghezza));
        ny = Math.Clamp(ny, 0, Math.Max(0, Pianta.Altezza - _trascinato.Altezza));
        if (nx == _trascinato.X && ny == _trascinato.Y) return;
        if (!_spostato) { _doc.Istantanea(); _spostato = true; }
        _trascinato.X = nx; _trascinato.Y = ny;
        _pianta = null;
        InvalidateVisual();
    }

    private void Su(object sender, MouseButtonEventArgs e)
    {
        if (_trascinato == null) return;
        _trascinato = null;
        ReleaseMouseCapture();
        Cursor = Cursors.Arrow;
        ClipToBounds = true;
        Aggiorna();
        _doc.ValoreCambiato(_stanza, new System.ComponentModel.PropertyChangedEventArgs(nameof(Stanza.Arredi)));
    }

    private void Menu(object sender, MouseButtonEventArgs e)
    {
        var trovato = ArredoIn(e.GetPosition(this));
        var menu = new ContextMenu();
        if (trovato != null)
        {
            menu.Items.Add(Azioni.Voce($"{trovato.Tipo}", null));
            ((MenuItem)menu.Items[0]).IsEnabled = false;
            menu.Items.Add(new Separator());
            menu.Items.Add(Azioni.Voce("⟳  Ruota", () => Modifica(trovato, a => (a.Larghezza, a.Altezza) = (a.Altezza, a.Larghezza))));
            menu.Items.Add(Azioni.Voce("⬚  Più grande", () => Modifica(trovato, a => { if (a.Larghezza >= a.Altezza) a.Larghezza++; else a.Altezza++; })));
            menu.Items.Add(Azioni.Voce("▫  Più piccolo", () => Modifica(trovato, a => { if (a.Larghezza >= a.Altezza) a.Larghezza--; else a.Altezza--; })));
            menu.Items.Add(Azioni.Voce("✎  Scrivi un'etichetta…", () =>
            {
                var testo = Chiedi("Etichetta da scrivere sulla mappa:", trovato.Etichetta);
                if (testo != null) Modifica(trovato, a => a.Etichetta = testo);
            }));
            menu.Items.Add(Azioni.Voce("✖  Togli", () => Modifica(trovato, a => _stanza.Arredi.Remove(a))));
        }
        else
        {
            var (x, y) = Quadretto(e.GetPosition(this));
            menu.Items.Add(VociNuovoArredo(_doc, _stanza, (int)Math.Floor(x), (int)Math.Floor(y)));
        }
        menu.IsOpen = true;
        e.Handled = true;
    }

    private void Modifica(Arredo a, Action<Arredo> azione)
    {
        var vero = RendiModificabile(a);
        if (vero == null) return;
        _doc.Modifica(() => azione(vero));
    }

    /// <summary>Menu "Aggiungi arredo" con tutti i tipi; li mette nel quadretto indicato (o al centro).</summary>
    public static MenuItem VociNuovoArredo(Documento doc, Stanza stanza, int x = -1, int y = -1)
    {
        var radice = Azioni.Voce("✚  Aggiungi arredo", null);
        foreach (var tipo in Enum.GetValues<TipoArredo>())
        {
            var t = tipo;
            radice.Items.Add(Azioni.Voce(t.ToString(), () =>
            {
                var p = Forgia.Core.Mappe.Pianta.Da(doc.Avventura, stanza, false);
                doc.Modifica(() =>
                {
                    if (stanza.Arredi.Count == 0)
                        foreach (var g in Forgia.Core.Mappe.Pianta.GeneraArredi(doc.Avventura, stanza)) stanza.Arredi.Add(g);
                    var (l, a) = t switch
                    {
                        TipoArredo.Tavolo or TipoArredo.Panca or TipoArredo.Libreria or TipoArredo.Armadio or TipoArredo.Altare
                            or TipoArredo.Camino or TipoArredo.Rastrelliera => (2, 1),
                        TipoArredo.Letto or TipoArredo.Branda or TipoArredo.Sarcofago or TipoArredo.Bara or TipoArredo.Scale => (1, 2),
                        TipoArredo.Fontana or TipoArredo.Acqua or TipoArredo.Albero or TipoArredo.Gabbia or TipoArredo.Ragnatela or TipoArredo.Tenda => (2, 2),
                        TipoArredo.Tappeto => (3, 2),
                        TipoArredo.Carro => (2, 3),
                        _ => (1, 1)
                    };
                    int px = x >= 0 && x < p.Larghezza ? x : (p.Larghezza - l) / 2;
                    int py = y >= 0 && y < p.Altezza ? y : (p.Altezza - a) / 2;
                    stanza.Arredi.Add(new Arredo { Tipo = t, X = Math.Clamp(px, 0, Math.Max(0, p.Larghezza - l)), Y = Math.Clamp(py, 0, Math.Max(0, p.Altezza - a)), Larghezza = l, Altezza = a });
                });
            }));
        }
        return radice;
    }

    private static string? Chiedi(string domanda, string valore)
    {
        var tb = new TextBox { Text = valore, Margin = new Thickness(0, 6, 0, 10), MinWidth = 280 };
        var ok = new Button { Content = "OK", IsDefault = true, Width = 80, Margin = new Thickness(0, 0, 6, 0) };
        var annulla = new Button { Content = "Annulla", IsCancel = true, Width = 80 };
        var pulsanti = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        pulsanti.Children.Add(ok); pulsanti.Children.Add(annulla);
        var sp = new StackPanel { Margin = new Thickness(14) };
        sp.Children.Add(new TextBlock { Text = domanda });
        sp.Children.Add(tb);
        sp.Children.Add(pulsanti);
        var w = new Window
        {
            Title = "Forgia", Content = sp, SizeToContent = SizeToContent.WidthAndHeight, ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = Application.Current.MainWindow, Background = (Brush)Application.Current.FindResource("TexPergamena"),
        };
        ok.Click += (_, _) => w.DialogResult = true;
        tb.Loaded += (_, _) => { tb.Focus(); tb.SelectAll(); };
        return w.ShowDialog() == true ? tb.Text : null;
    }
}
