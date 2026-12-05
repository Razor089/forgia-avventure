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
        if (dimensione * _s < 4) return;
        var ft = new FormattedText(testo, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Helvetica, Arial, sans-serif"), FontStyle.Normal, grassetto ? FontWeight.Bold : FontWeight.Normal),
            dimensione * _s, B(colore));
        var p = P(x, y);
        double dx = allinea switch { Allinea.Centro => -ft.Width / 2, Allinea.Destra => -ft.Width, _ => 0 };
        _dc.DrawText(ft, new Point(p.X + dx, p.Y - ft.Height * 0.78));
    }
}

/// <summary>
/// Anteprima della mappa da tavolo nel pannello Proprietà: si trascinano gli arredi,
/// tasto destro per ruotarli, ingrandirli o toglierli.
/// </summary>
public sealed class AnteprimaMappa : Control
{
    private readonly Documento _doc;
    private readonly Operazioni _op;
    private readonly Stanza _stanza;
    private readonly Window _finestra;
    private Pianta? _pianta;
    private double _scala = 20, _mx = 1.2, _my = 1.2, _lq = 10, _aq = 8;
    private Arredo? _trascinato;
    private Point _inizio;
    private (int X, int Y) _origine;
    private bool _spostato;
    public bool Segnalini { get; set; } = true;

    public AnteprimaMappa(Documento doc, Operazioni op, Stanza stanza, Window finestra)
    {
        _doc = doc; _op = op; _stanza = stanza; _finestra = finestra;
        ClipToBounds = true;
        ToolTip.SetTip(this, "Trascina gli arredi per spostarli · tasto destro per ruotarli o toglierli");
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
        double w = double.IsInfinity(disponibile.Width) ? 320 : disponibile.Width;
        _ = Pianta;
        _scala = w / _lq;
        return new Size(w, _aq * _scala);
    }

    public override void Render(DrawingContext dc)
    {
        var p = Pianta;
        _scala = Bounds.Width / _lq;
        dc.DrawRectangle(Brushes.White, new Pen(Brushes.Tan, 1), new Rect(Bounds.Size));
        DisegnatoreMappa.Disegna(new TelaAvalonia(dc, _scala, _mx * _scala, _my * _scala), p, Segnalini, etichette: _scala >= 14);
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

    private Arredo? RendiModificabile(Arredo a)
    {
        if (_stanza.Arredi.Count > 0) return a;
        _doc.Istantanea();
        foreach (var g in Forgia.Core.Mappe.Pianta.GeneraArredi(_doc.Avventura, _stanza)) _stanza.Arredi.Add(g);
        return _stanza.Arredi.FirstOrDefault(g => g.Tipo == a.Tipo && g.X == a.X && g.Y == a.Y);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var pos = e.GetPosition(this);
        var punto = e.GetCurrentPoint(this);
        if (punto.Properties.IsRightButtonPressed) { Menu(pos); e.Handled = true; return; }
        var a = ArredoIn(pos);
        if (a == null) return;
        a = RendiModificabile(a);
        if (a == null) return;
        _trascinato = a;
        _inizio = pos;
        _origine = (a.X, a.Y);
        _spostato = false;
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_trascinato == null) return;
        var d = e.GetPosition(this) - _inizio;
        int nx = Math.Clamp(_origine.X + (int)Math.Round(d.X / _scala), 0, Math.Max(0, Pianta.Larghezza - _trascinato.Larghezza));
        int ny = Math.Clamp(_origine.Y + (int)Math.Round(d.Y / _scala), 0, Math.Max(0, Pianta.Altezza - _trascinato.Altezza));
        if (nx == _trascinato.X && ny == _trascinato.Y) return;
        if (!_spostato) { _doc.Istantanea(); _spostato = true; }
        _trascinato.X = nx; _trascinato.Y = ny;
        _pianta = null;
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_trascinato == null) return;
        _trascinato = null;
        e.Pointer.Capture(null);
        Aggiorna();
        _doc.ValoreCambiato(_stanza, new System.ComponentModel.PropertyChangedEventArgs(nameof(Stanza.Arredi)));
    }

    private void Menu(Point pos)
    {
        var trovato = ArredoIn(pos);
        var menu = new ContextMenu();
        if (trovato != null)
        {
            menu.Items.Add(new MenuItem { Header = trovato.Tipo.ToString(), IsEnabled = false });
            menu.Items.Add(new Separator());
            menu.Items.Add(Voce("⟳  Ruota", () => Modifica(trovato, a => (a.Larghezza, a.Altezza) = (a.Altezza, a.Larghezza))));
            menu.Items.Add(Voce("⬚  Più grande", () => Modifica(trovato, a => { if (a.Larghezza >= a.Altezza) a.Larghezza++; else a.Altezza++; })));
            menu.Items.Add(Voce("▫  Più piccolo", () => Modifica(trovato, a => { if (a.Larghezza >= a.Altezza) a.Larghezza--; else a.Altezza--; })));
            menu.Items.Add(Voce("✎  Scrivi un'etichetta…", async () =>
            {
                var testo = await Dialoghi.Testo(_finestra, "Etichetta da scrivere sulla mappa:", trovato.Etichetta);
                if (testo != null) Modifica(trovato, a => a.Etichetta = testo);
            }));
            menu.Items.Add(Voce("✖  Togli", () => Modifica(trovato, a => _stanza.Arredi.Remove(a))));
        }
        else
        {
            var (x, y) = Quadretto(pos);
            menu.Items.Add(VociNuovoArredo(_op, _stanza, (int)Math.Floor(x), (int)Math.Floor(y)));
        }
        menu.Open(this);
    }

    private void Modifica(Arredo a, Action<Arredo> azione)
    {
        var vero = RendiModificabile(a);
        if (vero != null) _doc.Modifica(() => azione(vero));
    }

    public static MenuItem Voce(string testo, Action azione)
    {
        var mi = new MenuItem { Header = testo };
        mi.Click += (_, _) => azione();
        return mi;
    }

    public static MenuItem VociNuovoArredo(Operazioni op, Stanza stanza, int x = -1, int y = -1)
    {
        var radice = new MenuItem { Header = "✚  Aggiungi arredo" };
        foreach (var tipo in Enum.GetValues<TipoArredo>())
        {
            var t = tipo;
            radice.Items.Add(Voce(t.ToString(), () => op.AggiungiArredo(stanza, t, x, y)));
        }
        return radice;
    }
}
