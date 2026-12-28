using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Forgia.Core.Editor;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;
using ColoreMappa = Forgia.Core.Mappe.Colore;
using PuntoMappa = Forgia.Core.Mappe.Punto;

namespace Forgia.Mac;

/// <summary>Disegna la mappa da tavolo con Avalonia (stesso disegnatore del PDF).</summary>
public sealed class TelaAvalonia : ITela
{
    private readonly DrawingContext _dc;
    private readonly double _s, _ox, _oy;
    private readonly Stack<DrawingContext.PushedState> _ritagli = new();
    /// <summary>Sotto questa altezza in pixel il testo non si disegna.</summary>
    public double TestoMinimo { get; init; } = 4;

    public TelaAvalonia(DrawingContext dc, double scala, double ox, double oy) { _dc = dc; _s = scala; _ox = ox; _oy = oy; }

    private Point P(double x, double y) => new(_ox + x * _s, _oy + y * _s);
    private static IBrush? B(ColoreMappa? c) => c is { } x ? new SolidColorBrush(Color.FromRgb(x.R, x.G, x.B)) : null;
    private IPen? Pn(ColoreMappa? c, double sp) => c is { } x ? new Pen(B(x), Math.Max(sp * _s, 0.4)) : null;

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
            ctx.BeginFigure(P(punti[0].X, punti[0].Y), chiuso && riempi != null);
            foreach (var p in punti.Skip(1)) ctx.LineTo(P(p.X, p.Y));
            ctx.EndFigure(chiuso);
        }
        _dc.DrawGeometry(chiuso ? B(riempi) : null, Pn(tratto, spessore), g);
    }

    public void Linea(double x1, double y1, double x2, double y2, ColoreMappa tratto, double spessore = 0.03, bool tratteggiata = false) =>
        _dc.DrawLine(Pn(tratto, spessore)!, P(x1, y1), P(x2, y2));

    public void Testo(double x, double y, string testo, double dimensione, ColoreMappa colore, Allinea allinea = Allinea.Sinistra, bool grassetto = false)
    {
        if (dimensione * _s < TestoMinimo) return;
        var ft = new FormattedText(testo, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Helvetica, Arial, sans-serif"), FontStyle.Normal, grassetto ? FontWeight.Bold : FontWeight.Normal),
            dimensione * _s, B(colore));
        var p = P(x, y);
        double dx = allinea switch { Allinea.Centro => -ft.Width / 2, Allinea.Destra => -ft.Width, _ => 0 };
        _dc.DrawText(ft, new Point(p.X + dx, p.Y - ft.Height * 0.78));
    }

    public void Ritaglia(double x, double y, double l, double a) => _ritagli.Push(_dc.PushClip(new Rect(P(x, y), new Size(l * _s, a * _s))));
    public void FineRitaglio() => _ritagli.Pop().Dispose();
}

/// <summary>
/// La mappa da tavolo di una stanza, nel pannello Proprietà o a schermo intero. Si trascinano arredi e segnalini
/// (con ⌥ si trascina una copia dell'arredo); tasto destro per il menu; nel pannello un clic la apre a schermo intero.
/// </summary>
public sealed class AnteprimaMappa : Control
{
    private static readonly Cursor Freccia = new(StandardCursorType.Arrow), Mano = new(StandardCursorType.Hand), Sposta = new(StandardCursorType.SizeAll);
    private readonly Documento _doc;
    private readonly Operazioni _op;
    private readonly Stanza _stanza;
    private readonly Window _finestra;
    private readonly ManoMappa _mano;
    private readonly bool _intera;
    private Pianta? _pianta;
    private double _scala = 20, _ox, _oy, _mx = 1.2, _my = 1.2, _lq = 10, _aq = 8;
    private Point? _premuto;
    private bool _mosso;
    public bool Segnalini { get; set; } = true;
    /// <summary>Clic sulla mappa senza trascinare: nel pannello la apre a schermo intero.</summary>
    public event Action? Cliccata;

    /// <param name="intera">vero = riempie tutto lo spazio (schermo intero)</param>
    public AnteprimaMappa(Documento doc, Operazioni op, Stanza stanza, Window finestra, bool intera = false)
    {
        _doc = doc; _op = op; _stanza = stanza; _finestra = finestra; _intera = intera;
        _mano = new ManoMappa(doc, op, () => Stanza);
        ClipToBounds = true;
        if (!intera) ToolTip.SetTip(this, "Clic: a schermo intero · trascina arredi e segnalini per spostarli (con ⌥ duplichi l'arredo) · tasto destro per ruotare, duplicare, togliere…");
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
        double w = double.IsInfinity(disponibile.Width) ? 320 : disponibile.Width;
        return new Size(w, _aq * w / _lq);
    }

    public override void Render(DrawingContext dc)
    {
        var p = Pianta;
        Misura();
        dc.DrawRectangle(Brushes.White, new Pen(Brushes.Tan, 1), new Rect(Bounds.Size));
        DisegnatoreMappa.Disegna(new TelaAvalonia(dc, _scala, _ox + _mx * _scala, _oy + _my * _scala), p, Segnalini, etichette: _scala >= 14);
        if (_mano.Trascinato is { } t)
            dc.DrawRectangle(null, new Pen(Brushes.Red, 2), new Rect(_ox + (t.X + _mx) * _scala, _oy + (t.Y + _my) * _scala, t.L * _scala, t.A * _scala));
    }

    private void Misura()
    {
        _ = Pianta;
        _scala = Math.Min(Bounds.Width / _lq, Bounds.Height / _aq);
        _ox = (Bounds.Width - _lq * _scala) / 2; _oy = (Bounds.Height - _aq * _scala) / 2;
    }

    private (double X, double Y) Quadretto(Point p) => ((p.X - _ox) / _scala - _mx, (p.Y - _oy) / _scala - _my);
    /// <summary>Il punto del controllo che corrisponde a una posizione in quadretti (per le verifiche automatiche).</summary>
    public Point PuntoDi(double x, double y) { Misura(); return new(_ox + (x + _mx) * _scala, _oy + (y + _my) * _scala); }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var pos = e.GetPosition(this);
        var tasti = e.GetCurrentPoint(this).Properties;
        // sul Mac Ctrl + clic è il tasto destro
        bool destro = tasti.IsRightButtonPressed || (OperatingSystem.IsMacOS() && e.KeyModifiers.HasFlag(KeyModifiers.Control));
        if (destro) { if (_premuto == null) MenuIn(pos).Open(this); e.Handled = true; return; }
        if (!tasti.IsLeftButtonPressed) return;
        var (x, y) = Quadretto(pos);
        _premuto = pos; _mosso = false;
        _mano.Premi(Pianta, x, y, copia: (e.KeyModifiers & (KeyModifiers.Alt | KeyModifiers.Control)) != 0);
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var pos = e.GetPosition(this);
        var (x, y) = Quadretto(pos);
        if (_premuto is not { } inizio)
        {
            var (s, a) = ManoMappa.In(Pianta, x, y);
            Cursor = s != null || a != null ? Sposta : _intera ? Freccia : Mano;
            return;
        }
        var d = pos - inizio;
        if (d.X * d.X + d.Y * d.Y > 16) _mosso = true;
        if (!_mano.Muovi(x, y)) return;
        _pianta = null;
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_premuto == null) return;
        _premuto = null;
        e.Pointer.Capture(null);
        if (_mano.Rilascia()) Aggiorna();
        else if (!_mosso) Cliccata?.Invoke();
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (_premuto == null) return;
        _premuto = null;
        if (_mano.Rilascia()) Aggiorna();
    }

    /// <summary>Il menu del tasto destro nel punto indicato.</summary>
    public ContextMenu MenuIn(Point pos)
    {
        var (x, y) = Quadretto(pos);
        var (segnalino, arredo) = ManoMappa.In(Pianta, x, y);
        var menu = new ContextMenu();
        void Titolo(string testo) { menu.Items.Add(new MenuItem { Header = testo, IsEnabled = false }); menu.Items.Add(new Separator()); }
        if (segnalino != null)
        {
            Titolo(segnalino.Elemento.Nome);
            var auto = Voce("↺  Rimetti dove lo mette Forgia", () => _op.LiberaSegnalini(Stanza, segnalino.Elemento));
            auto.IsEnabled = segnalino.Elemento.MappaX != null;
            menu.Items.Add(auto);
        }
        else if (arredo != null)
        {
            Titolo(arredo.NomeVisibile);
            if (arredo.Tipo == TipoArredo.Personalizzato)
                menu.Items.Add(Voce("✎  Modifica l'arredo…", async () =>
                {
                    if (await FinestraArredo.Chiedi(_finestra, arredo) is { } n)
                        _op.ModificaArredo(Stanza, arredo, a => (a.Nome, a.Sigla, a.Forma, a.Tinta, a.Larghezza, a.Altezza, a.Etichetta) = (n.Nome, n.Sigla, n.Forma, n.Tinta, n.Larghezza, n.Altezza, n.Etichetta));
                }));
            menu.Items.Add(Voce("⧉  Duplica", () => _op.DuplicaArredo(Stanza, arredo)));
            menu.Items.Add(Voce("⟳  Ruota", () => _op.ModificaArredo(Stanza, arredo, a => (a.Larghezza, a.Altezza) = (a.Altezza, a.Larghezza))));
            menu.Items.Add(Voce("⬚  Più grande", () => _op.ModificaArredo(Stanza, arredo, a => { if (a.Larghezza >= a.Altezza) a.Larghezza++; else a.Altezza++; })));
            menu.Items.Add(Voce("▫  Più piccolo", () => _op.ModificaArredo(Stanza, arredo, a => { if (a.Larghezza >= a.Altezza) a.Larghezza--; else a.Altezza--; })));
            menu.Items.Add(Voce("✎  Scrivi un'etichetta…", async () =>
            {
                var testo = await Dialoghi.Testo(_finestra, "Etichetta da scrivere sulla mappa:", arredo.Etichetta);
                if (testo != null) _op.ModificaArredo(Stanza, arredo, a => a.Etichetta = testo);
            }));
            menu.Items.Add(Voce("✖  Togli", () => _op.TogliArredo(Stanza, arredo)));
        }
        else
        {
            var radice = new MenuItem { Header = "✚  Aggiungi arredo" };
            foreach (var v in VociNuovoArredo(_op, Stanza, _finestra, (int)Math.Floor(x), (int)Math.Floor(y))) radice.Items.Add(v);
            menu.Items.Add(radice);
        }
        return menu;
    }

    public static MenuItem Voce(string testo, Action azione)
    {
        var mi = new MenuItem { Header = testo };
        mi.Click += (_, _) => azione();
        return mi;
    }

    /// <summary>Le voci per aggiungere un arredo: personalizzato, quelli già inventati nell'avventura, poi tutti i tipi.
    /// Lo mettono nel quadretto indicato (o al centro).</summary>
    public static IEnumerable<Control> VociNuovoArredo(Operazioni op, Stanza stanza, Window finestra, int x = -1, int y = -1)
    {
        yield return Voce("✎  Personalizzato…", async () => { if (await FinestraArredo.Chiedi(finestra, null) is { } n) op.AggiungiArredo(stanza, n, x, y); });
        foreach (var mio in op.ArrediPersonalizzati())
            yield return Voce("★  " + mio.NomeVisibile, () => op.AggiungiArredo(stanza, mio, x, y));
        yield return new Separator();
        foreach (var t in Enum.GetValues<TipoArredo>().Where(t => t != TipoArredo.Personalizzato))
            yield return Voce(t.ToString(), () => op.AggiungiArredo(stanza, t, x, y));
    }
}
