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
    /// <summary>Sotto questa altezza in pixel il testo non si disegna.</summary>
    public double TestoMinimo { get; init; } = 4;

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
        if (dimensione * _s < TestoMinimo) return; // illeggibile in anteprima
        var ft = new FormattedText(testo, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Arial"), FontStyles.Normal, grassetto ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal),
            dimensione * _s, B(colore), _ppd);
        var p = P(x, y);
        double dx = allinea switch { Allinea.Centro => -ft.Width / 2, Allinea.Destra => -ft.Width, _ => 0 };
        _dc.DrawText(ft, new Point(p.X + dx, p.Y - ft.Baseline));
    }

    public void Ritaglia(double x, double y, double l, double a) => _dc.PushClip(new RectangleGeometry(new Rect(P(x, y), new Size(l * _s, a * _s))));
    public void FineRitaglio() => _dc.Pop();
}

/// <summary>
/// La mappa da tavolo di una stanza, nel pannello Proprietà o a schermo intero. Si trascinano arredi e segnalini
/// (con Ctrl si trascina una copia dell'arredo); tasto destro per il menu; nel pannello un clic la apre a schermo intero.
/// </summary>
public sealed class AnteprimaMappa : FrameworkElement
{
    private readonly Documento _doc;
    private readonly Operazioni _op;
    private readonly Stanza _stanza;
    private readonly ManoMappa _mano;
    private readonly bool _intera;
    private Pianta? _pianta;
    private double _scala = 20, _ox, _oy, _mx = DisegnatoreMappa.Margine, _my = DisegnatoreMappa.Margine, _lq = 10, _aq = 8;
    private Point? _premuto;
    private bool _mosso;
    public bool Segnalini { get; set; } = true;
    /// <summary>Clic sulla mappa senza trascinare: nel pannello la apre a schermo intero.</summary>
    public event Action? Cliccata;

    /// <param name="intera">vero = riempie tutto lo spazio (schermo intero)</param>
    public AnteprimaMappa(Documento doc, Operazioni op, Stanza stanza, bool intera = false)
    {
        _doc = doc; _op = op; _stanza = stanza; _intera = intera;
        _mano = new ManoMappa(doc, op, () => Stanza);
        ClipToBounds = true;
        if (!intera) ToolTip = "Clic: a schermo intero · trascina arredi e segnalini per spostarli (con Ctrl duplichi l'arredo) · tasto destro per ruotare, duplicare, togliere…";
        Cursor = Cursors.Arrow;
        MouseLeftButtonDown += (_, e) => { Premi(e.GetPosition(this), Keyboard.Modifiers.HasFlag(ModifierKeys.Control)); CaptureMouse(); e.Handled = true; };
        MouseMove += (_, e) => { if (_premuto == null) Sorvola(e.GetPosition(this)); else Muovi(e.GetPosition(this)); };
        MouseLeftButtonUp += (_, e) => { if (_premuto == null) return; _premuto = null; ReleaseMouseCapture(); Rilascia(); e.Handled = true; };
        LostMouseCapture += (_, _) => { if (_premuto != null) { _mosso = true; Rilascia(); } };
        MouseRightButtonUp += (_, e) => { if (_premuto == null) MenuIn(e.GetPosition(this)).IsOpen = true; e.Handled = true; };
    }

    /// <summary>La stanza com'è ora nel documento: dopo un annulla è un altro oggetto con lo stesso identificatore.</summary>
    public Stanza Stanza => _doc.Avventura.TrovaStanza(_stanza.Id) ?? _stanza;

    public void Aggiorna() { _pianta = null; InvalidateMeasure(); InvalidateVisual(); }

    private Pianta Pianta
    {
        get
        {
            if (_pianta != null) return _pianta;
            _pianta = Forgia.Core.Mappe.Pianta.Da(_doc.Avventura, Stanza, Segnalini);
            var (eo, ee, en, es) = DisegnatoreMappa.Estensione(_pianta);
            _mx = eo + 0.2; _my = en + 0.2;
            _lq = _pianta.Larghezza + eo + ee + 0.4; _aq = _pianta.Altezza + en + es + 0.4;
            return _pianta;
        }
    }

    protected override Size MeasureOverride(Size disponibile)
    {
        _ = Pianta;
        if (_intera) return new Size(double.IsInfinity(disponibile.Width) ? 800 : disponibile.Width, double.IsInfinity(disponibile.Height) ? 600 : disponibile.Height);
        // Larghezza arrotondata e limitata, altezza proporzionale anch'essa limitata:
        // così la misura è stabile anche mentre la finestra viene ridimensionata.
        double w = double.IsInfinity(disponibile.Width) || disponibile.Width <= 0 ? 320 : Math.Floor(Math.Min(disponibile.Width, 520));
        if (_lq <= 0 || double.IsNaN(_lq)) _lq = 10;
        return new Size(w, Math.Min(Math.Ceiling(_aq * w / _lq), 900));
    }

    protected override void OnRender(DrawingContext dc)
    {
        var p = Pianta;
        _scala = Math.Min(ActualWidth / Math.Max(_lq, 0.1), ActualHeight / Math.Max(_aq, 0.1));
        _ox = (ActualWidth - _lq * _scala) / 2; _oy = (ActualHeight - _aq * _scala) / 2;
        dc.DrawRectangle(Brushes.White, new Pen(Brushes.Tan, 1), new Rect(0, 0, ActualWidth, ActualHeight));
        var tela = new TelaWpf(dc, _scala, _ox + _mx * _scala, _oy + _my * _scala, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        DisegnatoreMappa.Disegna(tela, p, Segnalini, etichette: _scala >= 14);
        if (_mano.Trascinato is { } t)
            dc.DrawRectangle(null, new Pen(Brushes.Red, 2), new Rect(_ox + (t.X + _mx) * _scala, _oy + (t.Y + _my) * _scala, t.L * _scala, t.A * _scala));
    }

    private (double X, double Y) Quadretto(Point p) => ((p.X - _ox) / _scala - _mx, (p.Y - _oy) / _scala - _my);
    /// <summary>Il punto dello schermo al centro di un quadretto (per le verifiche automatiche).</summary>
    internal Point PuntoDi(double x, double y) => new(_ox + (x + _mx) * _scala, _oy + (y + _my) * _scala);

    private void Sorvola(Point pos)
    {
        var (x, y) = Quadretto(pos);
        var (s, a) = ManoMappa.In(Pianta, x, y);
        Cursor = s != null || a != null ? Cursors.SizeAll : _intera ? Cursors.Arrow : Cursors.Hand;
    }

    internal void Premi(Point pos, bool copia)
    {
        var (x, y) = Quadretto(pos);
        _premuto = pos; _mosso = false;
        _mano.Premi(Pianta, x, y, copia);
    }

    internal void Muovi(Point pos)
    {
        if (_premuto is not { } inizio) return;
        if ((pos - inizio).Length > 4) _mosso = true;
        var (x, y) = Quadretto(pos);
        if (!_mano.Muovi(x, y)) return;
        _pianta = null;
        InvalidateVisual();
    }

    internal void Rilascia()
    {
        _premuto = null;
        if (_mano.Rilascia()) { Aggiorna(); return; }
        if (!_mosso) Cliccata?.Invoke();
    }

    /// <summary>Il menu del tasto destro nel punto indicato.</summary>
    internal ContextMenu MenuIn(Point pos)
    {
        var (x, y) = Quadretto(pos);
        var (segnalino, arredo) = ManoMappa.In(Pianta, x, y);
        var menu = new ContextMenu { PlacementTarget = this };
        void Titolo(string testo) { var v = Azioni.Voce(testo, null); v.IsEnabled = false; menu.Items.Add(v); menu.Items.Add(new Separator()); }
        if (segnalino != null)
        {
            Titolo(segnalino.Elemento.Nome);
            var auto = Azioni.Voce("↺  Rimetti dove lo mette Forgia", () => _op.LiberaSegnalini(Stanza, segnalino.Elemento));
            auto.IsEnabled = segnalino.Elemento.MappaX != null;
            menu.Items.Add(auto);
        }
        else if (arredo != null)
        {
            Titolo(arredo.NomeVisibile);
            if (arredo.Tipo == TipoArredo.Personalizzato)
                menu.Items.Add(Azioni.Voce("✎  Modifica l'arredo…", () =>
                {
                    if (FinestraArredo.Chiedi(Window.GetWindow(this), arredo) is { } n)
                        _op.ModificaArredo(Stanza, arredo, a => (a.Nome, a.Sigla, a.Forma, a.Tinta, a.Larghezza, a.Altezza, a.Etichetta) = (n.Nome, n.Sigla, n.Forma, n.Tinta, n.Larghezza, n.Altezza, n.Etichetta));
                }));
            menu.Items.Add(Azioni.Voce("⧉  Duplica", () => _op.DuplicaArredo(Stanza, arredo)));
            menu.Items.Add(Azioni.Voce("⟳  Ruota", () => _op.ModificaArredo(Stanza, arredo, a => (a.Larghezza, a.Altezza) = (a.Altezza, a.Larghezza))));
            menu.Items.Add(Azioni.Voce("⬚  Più grande", () => _op.ModificaArredo(Stanza, arredo, a => { if (a.Larghezza >= a.Altezza) a.Larghezza++; else a.Altezza++; })));
            menu.Items.Add(Azioni.Voce("▫  Più piccolo", () => _op.ModificaArredo(Stanza, arredo, a => { if (a.Larghezza >= a.Altezza) a.Larghezza--; else a.Altezza--; })));
            menu.Items.Add(Azioni.Voce("✎  Scrivi un'etichetta…", () =>
            {
                var testo = Chiedi("Etichetta da scrivere sulla mappa:", arredo.Etichetta);
                if (testo != null) _op.ModificaArredo(Stanza, arredo, a => a.Etichetta = testo);
            }));
            menu.Items.Add(Azioni.Voce("✖  Togli", () => _op.TogliArredo(Stanza, arredo)));
        }
        else
        {
            var radice = Azioni.Voce("✚  Aggiungi arredo", null);
            foreach (var v in VociNuovoArredo(_op, Stanza, Window.GetWindow(this), (int)Math.Floor(x), (int)Math.Floor(y))) radice.Items.Add(v);
            menu.Items.Add(radice);
        }
        return menu;
    }

    /// <summary>Le voci per aggiungere un arredo: personalizzato, quelli già inventati nell'avventura, poi tutti i tipi.
    /// Lo mettono nel quadretto indicato (o al centro).</summary>
    public static IEnumerable<object> VociNuovoArredo(Operazioni op, Stanza stanza, Window? finestra, int x = -1, int y = -1)
    {
        yield return Azioni.Voce("✎  Personalizzato…", () => { if (FinestraArredo.Chiedi(finestra, null) is { } n) op.AggiungiArredo(stanza, n, x, y); });
        foreach (var mio in op.ArrediPersonalizzati())
            yield return Azioni.Voce("★  " + mio.NomeVisibile, () => op.AggiungiArredo(stanza, mio, x, y));
        yield return new Separator();
        foreach (var t in Enum.GetValues<TipoArredo>().Where(t => t != TipoArredo.Personalizzato))
            yield return Azioni.Voce(t.ToString(), () => op.AggiungiArredo(stanza, t, x, y));
    }

    private string? Chiedi(string domanda, string valore)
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
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = Window.GetWindow(this), Background = (Brush)Application.Current.FindResource("TexPergamena"),
        };
        ok.Click += (_, _) => w.DialogResult = true;
        tb.Loaded += (_, _) => { tb.Focus(); tb.SelectAll(); };
        return w.ShowDialog() == true ? tb.Text : null;
    }
}
