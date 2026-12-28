using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>
/// La mappa dell'avventura: blocchi delle stanze e linee delle uscite, disegnati interamente in Render.
/// Trascina i blocchi, trascina ⊕ su un'altra stanza per collegarle, rotella o pinza per lo zoom,
/// trascina lo sfondo per spostarti, tasto destro per i menu.
/// </summary>
public sealed class MappaEditor : Control
{
    private const double Larghezza = 210, AltezzaTitolo = 28, AltezzaGettone = 22;

    private readonly Documento _doc;
    private readonly AzioniMac _azioni;
    private double _zoom = 1, _ox = 40, _oy = 40;

    private sealed record Gettone(Entita Entita, Rect Area, int Livello);
    private sealed record Blocco(Stanza Stanza, Rect Area, Rect Freccia, Rect Maniglia, List<Gettone> Gettoni);
    private sealed record Linea(Collegamento Coll, Point A, Point B, List<Rect> Etichette);
    private readonly List<Blocco> _blocchi = new();
    private readonly List<Linea> _linee = new();

    // stato del mouse
    private Stanza? _trascinata;
    private Point _inizioMouse, _inizioStanza;
    private bool _spostata, _panoramica;
    private Stanza? _collegaDa;
    private Point _puntoCollega;

    public MappaEditor(Documento doc, AzioniMac azioni)
    {
        _doc = doc;
        _azioni = azioni;
        ClipToBounds = true;
        Focusable = true;
        _doc.SelezioneCambiata += InvalidateVisual;
    }

    public void Aggiorna() => InvalidateVisual();

    /// <summary>Un mostro è stato copiato nel bestiario personale.</summary>
    public event Action<Mostro>? MostroSalvato;
    /// <summary>Dal tasto destro su un oggetto: la sua carta da stampare.</summary>
    public event Action<Oggetto>? CartaRichiesta;

    // ==================================================================
    //  Impaginazione (coordinate del mondo)
    // ==================================================================

    private static FormattedText Testo(string s, double dim, IBrush colore, bool grassetto = false, FontFamily? font = null, double maxL = double.PositiveInfinity)
    {
        var ft = new FormattedText(s, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(font ?? Tema.Testo, FontStyle.Normal, grassetto ? FontWeight.Bold : FontWeight.Normal), dim, colore)
        { MaxTextWidth = maxL, Trimming = TextTrimming.CharacterEllipsis };
        if (!double.IsInfinity(maxL)) ft.MaxLineCount = 1;
        return ft;
    }

    private void Impagina()
    {
        _blocchi.Clear();
        _linee.Clear();
        var a = _doc.Avventura;
        foreach (var s in a.Stanze)
        {
            double h = AltezzaTitolo;
            var gettoni = new List<Gettone>();
            if (s.Espansa)
            {
                double y = s.Y + AltezzaTitolo + 4;
                if (!string.IsNullOrWhiteSpace(s.Descrizione)) y += 44;
                void Aggiungi(Entita e, int liv)
                {
                    gettoni.Add(new Gettone(e, new Rect(s.X + 8 + liv * 14, y, Larghezza - 16 - liv * 14, AltezzaGettone - 2), liv));
                    y += AltezzaGettone;
                    foreach (var f in e.Figli()) Aggiungi(f, liv + 1);
                }
                foreach (var e in s.Contenuto) Aggiungi(e, 0);
                h = y - s.Y + 6 + (s.Contenuto.Count == 0 ? 18 : 0);
            }
            else h += 26;
            var area = new Rect(s.X, s.Y, Larghezza, h);
            _blocchi.Add(new Blocco(s, area, new Rect(s.X, s.Y, 22, AltezzaTitolo), new Rect(s.X + Larghezza - 24, s.Y, 24, AltezzaTitolo), gettoni));
        }
        foreach (var c in a.Collegamenti)
        {
            var ba = _blocchi.FirstOrDefault(b => b.Stanza.Id == c.DaStanzaId);
            var bb = _blocchi.FirstOrDefault(b => b.Stanza.Id == c.AStanzaId);
            if (ba == null || bb == null) continue;
            var ca = ba.Area.Center; var cb = bb.Area.Center;
            _linee.Add(new Linea(c, Bordo(ba.Area, ca, cb), Bordo(bb.Area, cb, ca), new List<Rect>()));
        }
    }

    private static Point Bordo(Rect r, Point centro, Point verso)
    {
        double dx = verso.X - centro.X, dy = verso.Y - centro.Y;
        if (Math.Abs(dx) < 0.001 && Math.Abs(dy) < 0.001) return centro;
        double tx = Math.Abs(dx) > 0.001 ? (r.Width / 2) / Math.Abs(dx) : double.MaxValue;
        double ty = Math.Abs(dy) > 0.001 ? (r.Height / 2) / Math.Abs(dy) : double.MaxValue;
        double t = Math.Min(Math.Min(tx, ty), 1);
        return new Point(centro.X + dx * t, centro.Y + dy * t);
    }

    private static Point Lungo(Point a, Point b, double t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

    // ==================================================================
    //  Disegno
    // ==================================================================

    public override void Render(DrawingContext dc)
    {
        Impagina();
        var tutto = new Rect(Bounds.Size);
        double passo = 32 * _zoom;
        double x0 = ((_ox % passo) + passo) % passo, y0 = ((_oy % passo) + passo) % passo;
        if (Tema.Pergamena)
        {
            // il tavolo: legno scurito (Standard) o cuoio (Classico) con una griglia d'oro tenue e una vignettatura
            dc.FillRectangle(Tema.TexLegno, tutto);
            dc.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)(Tema.Classico ? 0x38 : 0x78), 0x10, 0x08, 0x04)), tutto);
            var penGriglia = new Pen(new SolidColorBrush(Color.FromArgb(0x26, 0xE8, 0xC8, 0x7A)), 1);
            var penOmbra = new Pen(new SolidColorBrush(Color.FromArgb(0x30, 0, 0, 0)), 1);
            for (double x = x0; x < Bounds.Width; x += passo)
            {
                dc.DrawLine(penOmbra, new Point(x + 1, 0), new Point(x + 1, Bounds.Height));
                dc.DrawLine(penGriglia, new Point(x, 0), new Point(x, Bounds.Height));
            }
            for (double y = y0; y < Bounds.Height; y += passo)
            {
                dc.DrawLine(penOmbra, new Point(0, y + 1), new Point(Bounds.Width, y + 1));
                dc.DrawLine(penGriglia, new Point(0, y), new Point(Bounds.Width, y));
            }
            dc.FillRectangle(Vignetta, tutto);
        }
        else
        {
            // display incassato (Studio) o superficie chiara (Neumorfico) con una griglia di punti
            dc.FillRectangle(new SolidColorBrush(Color.FromUInt32(Tema.Studio ? 0xFF17191Fu : 0xFFE0E5ECu)), tutto);
            var punto = new SolidColorBrush(Color.FromUInt32(Tema.Studio ? 0xFF2E3240u : 0xFFC2CCDAu));
            var luce = Tema.Neumorfico ? new SolidColorBrush(Colors.White) : null;
            double r = Math.Max(1, 1.1 * Math.Min(_zoom, 1.5));
            for (double x = x0; x < Bounds.Width; x += passo)
                for (double y = y0; y < Bounds.Height; y += passo)
                {
                    if (luce != null) dc.FillRectangle(luce, new Rect(x + 1, y + 1, r, r));
                    dc.FillRectangle(punto, new Rect(x, y, r, r));
                }
            dc.FillRectangle(Tema.Studio ? VignettaStudio : VignettaChiara, tutto);
        }

        var sel = _doc.Selezione;
        using (dc.PushTransform(Matrix.CreateScale(_zoom, _zoom) * Matrix.CreateTranslation(_ox, _oy)))
        {
            foreach (var l in _linee) DisegnaLinea(dc, l, ReferenceEquals(sel, l.Coll));
            foreach (var b in _blocchi) if (!ReferenceEquals(b.Stanza, sel)) DisegnaBlocco(dc, b, sel);
            foreach (var l in _linee) DisegnaEtichette(dc, l);   // sopra i blocchi, sempre leggibili
            // la stanza scelta passa davanti alle vicine e alle etichette, così le stanze espanse si leggono tutte
            foreach (var b in _blocchi) if (ReferenceEquals(b.Stanza, sel)) DisegnaBlocco(dc, b, sel);
            if (_collegaDa != null)
            {
                var b = _blocchi.First(x => x.Stanza == _collegaDa);
                dc.DrawLine(new Pen(Tema.UscitaSelezione, 3, new DashStyle(new double[] { 3, 2 }, 0)), b.Area.Center, _puntoCollega);
            }
        }
        var aiuto = Testo("Tasto destro: nuova stanza e menu  ·  Trascina ⊕ su un'altra stanza per collegarle  ·  Rotella: zoom  ·  Trascina lo sfondo per spostarti",
            12, Tema.MappaSuggerimentoTesto, maxL: Math.Max(50, Bounds.Width - 20));
        var fondoAiuto = new Rect(8, Bounds.Height - aiuto.Height - 12, aiuto.Width + 16, aiuto.Height + 6);
        dc.DrawRectangle(Tema.MappaSuggerimentoFondo, null, fondoAiuto, Tema.Pergamena ? 3 : 8, Tema.Pergamena ? 3 : 8);
        dc.DrawText(aiuto, new Point(16, Bounds.Height - aiuto.Height - 9));
    }

    private void DisegnaLinea(DrawingContext dc, Linea l, bool scelta)
    {
        var c = l.Coll;
        var pen = new Pen(scelta ? Tema.UscitaSelezione : Tema.UscitaLinea, scelta ? 4 : 2.5, c.SoloAndata ? new DashStyle(new double[] { 4, 3 }, 0) : null);
        dc.DrawLine(pen, l.A, l.B);
    }

    private void DisegnaEtichette(DrawingContext dc, Linea l)
    {
        var c = l.Coll;
        Etichetta(dc, l, Lungo(l.A, l.B, 0.22), c.Direzione.Nome(), false);
        if (!c.SoloAndata) Etichetta(dc, l, Lungo(l.A, l.B, 0.78), c.Direzione.Opposta().Nome(), false);
        else Etichetta(dc, l, Lungo(l.A, l.B, 0.85), "▶", false);
        if (c.Porta != null) Etichetta(dc, l, Lungo(l.A, l.B, 0.5), (c.Porta.ChiusaAChiave ? "chiusa: " : "porta: ") + c.Porta.Nome, true);
    }

    private void Etichetta(DrawingContext dc, Linea l, Point p, string testo, bool porta)
    {
        var ft = Testo(testo, 11, porta && !Tema.Pergamena ? Brushes.White : Tema.EtichettaTesto);
        var r = new Rect(p.X - ft.Width / 2 - 6, p.Y - ft.Height / 2 - 1, ft.Width + 12, ft.Height + 2);
        if (Tema.Neumorfico)
            dc.DrawRectangle(porta ? Tema.EtichettaPorta : Tema.EtichettaFondo, new Pen(Tema.EtichettaBordo, 1), new RoundedRect(r, 9), BoxShadows.Parse("2 2 4 0 #70A3B1C6, -2 -2 4 0 #FFFFFFFF"));
        else
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(0x50, 0, 0, 0)), null, r.Translate(new Vector(1, 2)), 8, 8);
            dc.DrawRectangle(porta ? Tema.EtichettaPorta : Tema.EtichettaFondo, new Pen(Tema.Pergamena ? Tema.SmussoOro : Tema.EtichettaBordo, 1.2), r, 8, 8);
        }
        dc.DrawText(ft, new Point(r.X + 6, r.Y + 1));
        l.Etichette.Add(r);
    }

    private void DisegnaBlocco(DrawingContext dc, Blocco b, object? sel)
    {
        var s = b.Stanza;
        var a = _doc.Avventura;
        bool scelta = ReferenceEquals(sel, s);
        var titolo = new Rect(b.Area.X, b.Area.Y, b.Area.Width, AltezzaTitolo);
        var testa = titolo.Deflate(new Thickness(2, 2, 2, 0));
        double rr = Tema.StanzaRaggio;
        if (Tema.Classico)
        {
            // cornice di bronzo con gli angolari, che sporge dal blocco, e testa di cuoio
            CorniceImmagine.Disegna(dc, "stanza", b.Area.Inflate(8), new Thickness(32));
            dc.DrawRectangle(Tema.TexPergamena, new Pen(scelta ? Tema.StanzaBordoSelezione : BordoCuoio, scelta ? 3 : 1.5), b.Area);
            dc.DrawRectangle(Tema.TexCuoio, null, testa);
            dc.DrawLine(new Pen(Tema.SmussoOro, 1.5), new Point(testa.X, testa.Bottom), new Point(testa.Right, testa.Bottom));
        }
        else if (Tema.Pergamena)
        {
            // ombra portata morbida (due strati) e pergamena con cornice d'oro smussata
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(0x30, 0, 0, 0)), null, b.Area.Translate(new Vector(4, 5)).Inflate(3), 9, 9);
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(0x50, 0, 0, 0)), null, b.Area.Translate(new Vector(4, 5)), 7, 7);
            dc.DrawRectangle(Tema.TexPergamena, new Pen(scelta ? Tema.Rosso : Tema.SmussoOro, scelta ? 3 : 2), b.Area, 6, 6);
            dc.DrawRectangle(Tema.TexCuoioRosso, null, testa, 4, 4);
            dc.DrawRectangle(Lucido, null, testa, 4, 4);
            dc.DrawLine(new Pen(Tema.SmussoOro, 2), new Point(testa.X, testa.Bottom), new Point(testa.Right, testa.Bottom));
        }
        else if (Tema.Studio)
        {
            // modulo scuro in rilievo, testa con un filo di spettro
            dc.DrawRectangle(StanzaStudio, new Pen(scelta ? Tema.StanzaBordoSelezione : BordoStudio, scelta ? 2.5 : 1.2), new RoundedRect(b.Area, rr),
                BoxShadows.Parse(scelta ? "0 6 16 0 #90000000, 0 0 14 1 #808B7BFF" : "0 6 16 0 #90000000"));
            var t = new Rect(b.Area.X + 1.5, b.Area.Y + 1.5, b.Area.Width - 3, AltezzaTitolo - 1.5);
            dc.DrawRectangle(TestaStudio, null, new RoundedRect(t, rr - 1.5, rr - 1.5, 0, 0));
            dc.DrawLine(new Pen(Tema.Risorsa("Spettro"), 2), new Point(t.X, t.Bottom), new Point(t.Right, t.Bottom));
        }
        else
        {
            // superficie morbida in rilievo, due ombre
            dc.DrawRectangle(StanzaChiara, new Pen(scelta ? Tema.StanzaBordoSelezione : new SolidColorBrush(Colors.White), scelta ? 2.5 : 1.2), new RoundedRect(b.Area, rr),
                BoxShadows.Parse("7 7 14 0 #8CA3B1C6, -7 -7 14 0 #FFFFFFFF"));
            dc.DrawLine(new Pen(new SolidColorBrush(Color.FromUInt32(0xFFD0D8E3)), 1), new Point(b.Area.X + 8, b.Area.Y + AltezzaTitolo), new Point(b.Area.Right - 8, b.Area.Y + AltezzaTitolo));
        }
        dc.DrawText(Testo(s.Espansa ? "▾" : "▸", 14, Tema.StanzaSimboli, font: Tema.Simboli), new Point(b.Area.X + 7, b.Area.Y + 5));
        dc.DrawText(Testo("⊕", 16, Tema.StanzaSimboli, font: Tema.Simboli), new Point(b.Maniglia.X + 4, b.Area.Y + 3));

        var distintivi = new List<string>();
        if (a.StanzaInizialeId == s.Id) distintivi.Add("★");
        if (s.Sicura) distintivi.Add("⛺");
        if (s.Buia) distintivi.Add("☾");
        if (a.Vittoria.Tipo == TipoVittoria.RaggiungereStanza && a.Vittoria.BersaglioId == s.Id) distintivi.Add("♛");
        var sfida = a.Classica ? null : SfidaStanza.Di(s, a);
        if (sfida != null) distintivi.Add(sfida.Distintivo);
        var dist = Testo(string.Join(" ", distintivi), 13, Tema.StanzaSimboli, font: Tema.Simboli);
        double xDist = b.Maniglia.X - dist.Width - 2;
        dc.DrawText(dist, new Point(xDist, b.Area.Y + 6));
        dc.DrawText(Testo(s.Nome, Tema.Pergamena ? 14 : 13, Tema.StanzaTitolo, true, Tema.Titoli, maxL: Math.Max(20, xDist - b.Area.X - 28)), new Point(b.Area.X + 24, b.Area.Y + 5));

        if (s.Espansa)
        {
            double y = b.Area.Y + AltezzaTitolo + 4;
            if (!string.IsNullOrWhiteSpace(s.Descrizione))
            {
                var d = Testo(s.Descrizione, 11.5, Tema.StanzaTesto, maxL: Larghezza - 16);
                d.MaxLineCount = 3;
                d.MaxTextHeight = 42;
                d.Trimming = TextTrimming.WordEllipsis;
                dc.DrawText(d, new Point(b.Area.X + 8, y));
            }
            foreach (var g in b.Gettoni)
            {
                var (r, gg, bb) = Simboli.Colore(g.Entita);
                bool gs = ReferenceEquals(sel, g.Entita);
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(r, gg, bb)), gs ? new Pen(Tema.GettoneSelezione, 2) : null, g.Area, Tema.Pergamena ? 3 : 6, Tema.Pergamena ? 3 : 6);
                dc.DrawText(Testo(TestoGettone(g.Entita), 12, Brushes.White, maxL: g.Area.Width - 10), new Point(g.Area.X + 5, g.Area.Y + 2));
            }
            if (s.Contenuto.Count == 0)
                dc.DrawText(Testo("Vuota: tasto destro → Aggiungi", 11, Tema.Tenue), new Point(b.Area.X + 8, b.Area.Bottom - 22));
        }
        else
        {
            var riepilogo = string.Join("   ", s.Contenuto.SelectMany(e => e.ConDiscendenti()).GroupBy(Simboli.Simbolo)
                .Select(g => g.Count() > 1 ? $"{g.Key}{g.Count()}" : g.Key));
            dc.DrawText(Testo(riepilogo, 13, Tema.StanzaTesto, font: Tema.Simboli), new Point(b.Area.X + 8, b.Area.Y + AltezzaTitolo + 4));
        }
    }

    private static readonly IBrush BordoCuoio = new SolidColorBrush(Color.FromUInt32(0xFF2A1A0E));
    private static readonly IBrush Vignetta = new RadialGradientBrush
    {
        RadiusX = new RelativeScalar(0.8, RelativeUnit.Relative), RadiusY = new RelativeScalar(0.8, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.5), new GradientStop(Color.FromArgb(0x90, 0, 0, 0), 1) },
    };

    private static IBrush Gradiente(double x2, double y2, params (uint C, double P)[] stop)
    {
        var g = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(x2, y2, RelativeUnit.Relative) };
        foreach (var (c, p) in stop) g.GradientStops.Add(new GradientStop(Color.FromUInt32(c), p));
        return g;
    }
    private static readonly IBrush StanzaStudio = Gradiente(0, 1, (0xFF2E313B, 0), (0xFF262830, 1));
    private static readonly IBrush TestaStudio = Gradiente(0, 1, (0xFF3A3D4B, 0), (0xFF2B2E38, 1));
    private static readonly IBrush BordoStudio = Gradiente(0, 1, (0xFF575C70, 0), (0xFF2A2D37, 0.5), (0xFF121318, 1));
    private static readonly IBrush StanzaChiara = Gradiente(1, 1, (0xFFEEF2F7, 0), (0xFFE1E6ED, 1));
    private static readonly IBrush VignettaStudio = new RadialGradientBrush
    {
        RadiusX = new RelativeScalar(0.8, RelativeUnit.Relative), RadiusY = new RelativeScalar(0.8, RelativeUnit.Relative), GradientOrigin = new RelativePoint(0.5, 0.35, RelativeUnit.Relative), Center = new RelativePoint(0.5, 0.35, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Color.FromArgb(0x10, 0x6A, 0x59, 0xF2), 0), new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.55), new GradientStop(Color.FromArgb(0x80, 0, 0, 0), 1) },
    };
    private static readonly IBrush VignettaChiara = new RadialGradientBrush
    {
        RadiusX = new RelativeScalar(0.8, RelativeUnit.Relative), RadiusY = new RelativeScalar(0.8, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Color.FromArgb(0, 0xA3, 0xB1, 0xC6), 0.55), new GradientStop(Color.FromArgb(0x30, 0xA3, 0xB1, 0xC6), 1) },
    };

    private static readonly IBrush Lucido = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Color.FromArgb(0x40, 0xFF, 0xFF, 0xFF), 0), new GradientStop(Color.FromArgb(0x00, 0, 0, 0), 0.5), new GradientStop(Color.FromArgb(0x40, 0, 0, 0), 1) },
    };

    /// <summary>Suggerimento per ciò che sta sotto il puntatore.</summary>
    private string? Suggerimento(Point schermo)
    {
        var (blocco, gettone, linea) = Colpito(Mondo(schermo));
        if (gettone != null) return $"{TestoGettone(gettone.Entita)}\nClic per modificarlo, tasto destro per il menu";
        if (blocco != null)
        {
            var s = blocco.Stanza;
            var t = string.IsNullOrWhiteSpace(s.Descrizione) ? s.Nome : $"{s.Nome}\n\n{s.Descrizione}";
            var a = _doc.Avventura;
            var sfida = a.Classica ? null : SfidaStanza.Di(s, a);
            if (sfida != null) t += "\n\n" + sfida.Dettaglio(a.LivelloIniziale);
            return t + "\n\nTrascina per spostarla · ⊕ per collegarla · doppio clic per espandere";
        }
        if (linea != null)
        {
            var c = linea.Coll; var a = _doc.Avventura;
            var da = a.TrovaStanza(c.DaStanzaId)?.Nome; var verso = a.TrovaStanza(c.AStanzaId)?.Nome;
            var t = c.SoloAndata ? $"Da «{da}» verso {c.Direzione.Nome()} si va in «{verso}» (solo andata)"
                                 : $"«{da}» ({c.Direzione.Nome()}) ⇄ «{verso}» ({c.Direzione.Opposta().Nome()})";
            if (c.Porta != null) t += $"\nPorta: {c.Porta.Nome}{(c.Porta.ChiusaAChiave ? " (chiusa a chiave)" : "")}";
            return t + "\nClic per modificarla";
        }
        return null;
    }

    private string TestoGettone(Entita e)
    {
        var t = $"{Simboli.Simbolo(e)}  {Gemelli.NomeMostrato(_doc.Avventura, e)}";
        if (e is Mostro m && m.Comportamento != Comportamento.Ostile)
            t += m.Comportamento switch { Comportamento.Guardingo => "  (guardingo)", Comportamento.Dormiente => "  (dormiente)", _ => "  (pacifico)" };
        if (e is Trappola tr) t += $"  ({tr.Direzione.Nome()})";
        if (e is Oggetto { Tipo: TipoOggetto.Monete } mo) t += $"  ({mo.Valore} mo)";
        var a = _doc.Avventura;
        if (a.Vittoria.BersaglioId == e.Id && a.Vittoria.Tipo != TipoVittoria.RaggiungereStanza) t += "  ♛";
        return t;
    }

    // ==================================================================
    //  Interazione
    // ==================================================================

    private Point Mondo(Point schermo) => new((schermo.X - _ox) / _zoom, (schermo.Y - _oy) / _zoom);

    private static double DistanzaSegmento(Point p, Point a, Point b)
    {
        var ab = b - a; var ap = p - a;
        double l2 = ab.X * ab.X + ab.Y * ab.Y;
        double t = l2 < 0.001 ? 0 : Math.Clamp((ap.X * ab.X + ap.Y * ab.Y) / l2, 0, 1);
        var q = new Point(a.X + ab.X * t, a.Y + ab.Y * t);
        return Math.Sqrt((p.X - q.X) * (p.X - q.X) + (p.Y - q.Y) * (p.Y - q.Y));
    }

    /// <summary>Cosa c'è sotto il punto (coordinate del mondo): blocco, gettone, linea.</summary>
    private (Blocco? Blocco, Gettone? Gettone, Linea? Linea) Colpito(Point m)
    {
        var scelta = _blocchi.FirstOrDefault(b => ReferenceEquals(b.Stanza, _doc.Selezione));   // disegnata davanti
        for (int i = _blocchi.Count; i >= 0; i--)
        {
            var b = i == _blocchi.Count ? scelta : _blocchi[i];
            if (b == null || !b.Area.Contains(m)) continue;
            return (b, b.Gettoni.FirstOrDefault(g => g.Area.Contains(m)), null);
        }
        foreach (var l in _linee)
            if (l.Etichette.Any(r => r.Contains(m)) || DistanzaSegmento(m, l.A, l.B) < 7 / _zoom) return (null, null, l);
        return (null, null, null);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Focus();
        var schermo = e.GetPosition(this);
        var m = Mondo(schermo);
        var (blocco, gettone, linea) = Colpito(m);
        bool destro = e.GetCurrentPoint(this).Properties.IsRightButtonPressed;

        if (destro)
        {
            ContextMenu menu;
            if (gettone != null) { _doc.Selezione = gettone.Entita; menu = MenuEntita(gettone.Entita); }
            else if (blocco != null) { _doc.Selezione = blocco.Stanza; menu = MenuStanza(blocco.Stanza); }
            else if (linea != null) { _doc.Selezione = linea.Coll; menu = MenuCollegamento(linea.Coll); }
            else menu = MenuSfondo(m);
            menu.Open(this);
            e.Handled = true;
            return;
        }

        if (gettone != null) { _doc.Selezione = gettone.Entita; e.Handled = true; return; }
        if (blocco != null)
        {
            var s = blocco.Stanza;
            if (blocco.Freccia.Contains(m) || e.ClickCount == 2) { s.Espansa = !s.Espansa; InvalidateVisual(); e.Handled = true; return; }
            if (blocco.Maniglia.Contains(m)) { _collegaDa = s; _puntoCollega = m; e.Pointer.Capture(this); e.Handled = true; return; }
            _doc.Selezione = s;
            _trascinata = s;
            _inizioMouse = schermo;
            _inizioStanza = new Point(s.X, s.Y);
            _spostata = false;
            e.Pointer.Capture(this);
            e.Handled = true;
            return;
        }
        if (linea != null) { _doc.Selezione = linea.Coll; e.Handled = true; return; }
        _panoramica = true;
        _spostata = false;
        _inizioMouse = schermo;
        e.Pointer.Capture(this);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var p = e.GetPosition(this);
        if (_trascinata != null)
        {
            var d = p - _inizioMouse;
            if (!_spostata && Math.Abs(d.X) + Math.Abs(d.Y) < 4) return;
            if (!_spostata) { _doc.Istantanea(); _spostata = true; }
            _trascinata.X = Math.Round(_inizioStanza.X + d.X / _zoom);
            _trascinata.Y = Math.Round(_inizioStanza.Y + d.Y / _zoom);
            InvalidateVisual();
        }
        else if (_collegaDa != null) { _puntoCollega = Mondo(p); InvalidateVisual(); }
        else if (_panoramica)
        {
            var d = p - _inizioMouse;
            if (Math.Abs(d.X) + Math.Abs(d.Y) > 2) _spostata = true;
            _ox += d.X; _oy += d.Y;
            _inizioMouse = p;
            InvalidateVisual();
        }
        else
        {
            var tip = Suggerimento(p);
            if (!Equals(ToolTip.GetTip(this), tip))
            {
                ToolTip.SetIsOpen(this, false);
                ToolTip.SetTip(this, tip);
            }
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        e.Pointer.Capture(null);
        if (_trascinata != null)
        {
            var s = _trascinata;
            _trascinata = null;
            if (_spostata) _doc.ValoreCambiato(s, new System.ComponentModel.PropertyChangedEventArgs(nameof(Stanza.X)));
        }
        else if (_collegaDa != null)
        {
            var da = _collegaDa;
            _collegaDa = null;
            var punto = Mondo(e.GetPosition(this));
            var (b, _, _) = Colpito(punto);
            if (b == null) MenuNuovaIn(da, (punto.X - Larghezza / 2, punto.Y - 14)).Open(this);
            else if (b.Stanza != da) MenuDirezioni(da, b.Stanza).Open(this);
            InvalidateVisual();
        }
        else if (_panoramica)
        {
            _panoramica = false;
            if (!_spostata) _doc.Selezione = null;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        Zoom(e.Delta.Y > 0 ? 1.12 : 1 / 1.12, e.GetPosition(this));
        e.Handled = true;
    }

    public void Zoom(double fattore, Point? centro = null)
    {
        var c = centro ?? new Point(Bounds.Width / 2, Bounds.Height / 2);
        double nuovo = Math.Clamp(_zoom * fattore, 0.25, 2.5);
        _ox = c.X - (c.X - _ox) * nuovo / _zoom;
        _oy = c.Y - (c.Y - _oy) * nuovo / _zoom;
        _zoom = nuovo;
        InvalidateVisual();
    }

    public void Centra()
    {
        Impagina();
        if (_blocchi.Count == 0 || Bounds.Width < 10) { _ox = 40; _oy = 40; InvalidateVisual(); return; }
        var r = _blocchi.Select(b => b.Area).Aggregate((x, y) => x.Union(y)).Inflate(60);
        _zoom = Math.Clamp(Math.Min(Bounds.Width / r.Width, Bounds.Height / r.Height), 0.3, 1.2);
        _ox = (Bounds.Width - r.Width * _zoom) / 2 - r.X * _zoom;
        _oy = (Bounds.Height - r.Height * _zoom) / 2 - r.Y * _zoom;
        InvalidateVisual();
    }

    public void MostraSelezione()
    {
        var stanza = _azioni.StanzaDi(_doc.Selezione);
        if (stanza == null) return;
        if (_doc.Selezione is Entita && !stanza.Espansa) stanza.Espansa = true;
        Impagina();
        var b = _blocchi.FirstOrDefault(x => x.Stanza == stanza);
        if (b == null) return;
        var sx = b.Area.X * _zoom + _ox; var sy = b.Area.Y * _zoom + _oy;
        if (sx < 0 || sy < 0 || sx + b.Area.Width * _zoom > Bounds.Width || sy + b.Area.Height * _zoom > Bounds.Height)
        {
            _ox = Bounds.Width / 2 - b.Area.Center.X * _zoom;
            _oy = Bounds.Height / 2 - b.Area.Center.Y * _zoom;
        }
        InvalidateVisual();
    }

    // ==================================================================
    //  Menu contestuali
    // ==================================================================

    private static MenuItem Voce(string testo, Action? azione = null)
    {
        var mi = new MenuItem { Header = testo };
        if (azione != null) mi.Click += (_, _) => azione();
        return mi;
    }

    private ContextMenu MenuSfondo(Point m)
    {
        var menu = new ContextMenu();
        menu.Items.Add(Voce("▢  Nuova stanza qui", () => _azioni.NuovaStanza(m.X - Larghezza / 2, m.Y - 14)));
        menu.Items.Add(Voce("⌖  Inquadra tutta la mappa", Centra));
        return menu;
    }

    public ContextMenu MenuStanza(Stanza s)
    {
        var menu = new ContextMenu();
        var nuova = Voce("▢  Nuova stanza collegata");
        foreach (var (dir, libera) in _azioni.DirezioniPerNuova(s))
        {
            var d = dir;
            var voce = Voce("a " + d.Nome() + (libera ? "" : "  (già usata)"), () => _azioni.NuovaStanzaVerso(s, d));
            voce.IsEnabled = libera;
            nuova.Items.Add(voce);
        }
        menu.Items.Add(nuova);
        var aggiungi = Voce("✚  Aggiungi");
        foreach (var v in _azioni.VociAggiungi(s)) aggiungi.Items.Add(v);
        menu.Items.Add(aggiungi);
        var collega = Voce("⇄  Collega a");
        foreach (var altra in _doc.Avventura.Stanze.Where(x => x != s && !_azioni.Collegate(s, x)).OrderBy(x => x.Nome))
        {
            var voce = Voce(altra.Nome);
            VociDirezioni(voce.Items, s, altra);
            collega.Items.Add(voce);
        }
        collega.IsEnabled = collega.Items.Count > 0;
        menu.Items.Add(collega);
        menu.Items.Add(new Separator());
        var iniziale = Voce("★  Stanza iniziale", () => _azioni.ImpostaIniziale(s));
        iniziale.IsEnabled = _doc.Avventura.StanzaInizialeId != s.Id;
        menu.Items.Add(iniziale);
        menu.Items.Add(Voce(s.Espansa ? "▴  Comprimi" : "▾  Espandi", () => { s.Espansa = !s.Espansa; InvalidateVisual(); }));
        menu.Items.Add(Voce("▶  Gioca da questa stanza…", () => GiocaDa?.Invoke(s)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Voce("✖  Elimina stanza", () => _azioni.Elimina(s)));
        return menu;
    }

    /// <summary>Chiesto dal menu di una stanza: compila una copia che comincia lì e la apre nell'interprete.</summary>
    public event Action<Stanza>? GiocaDa;

    /// <summary>Menu delle direzioni per una nuova uscita: ordine sempre uguale, la suggerita (dalla posizione dei blocchi) in grassetto, le già usate in grigio.</summary>
    private ContextMenu MenuDirezioni(Stanza da, Stanza verso)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = $"Uscita da «{da.Nome}» verso «{verso.Nome}»:", IsEnabled = false });
        if (_azioni.Collegate(da, verso)) menu.Items.Add(new MenuItem { Header = "Le due stanze sono già collegate.", IsEnabled = false });
        else VociDirezioni(menu.Items, da, verso);
        return menu;
    }

    private void VociDirezioni(ItemCollection voci, Stanza da, Stanza verso)
    {
        VociDirezioni(voci, _azioni.DirezioniPerCollegare(da, verso), dir => _azioni.Collega(da, verso, dir));
    }

    /// <summary>⊕ lasciato su un punto vuoto della mappa: una stanza nuova lì, già collegata.</summary>
    private ContextMenu MenuNuovaIn(Stanza da, (double X, double Y) punto)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = $"Nuova stanza, da «{da.Nome}» verso:", IsEnabled = false });
        VociDirezioni(menu.Items, _azioni.DirezioniPerNuova(da, punto), dir => _azioni.NuovaStanzaVerso(da, dir, punto));
        return menu;
    }

    private static void VociDirezioni(ItemCollection voci, IEnumerable<(Direzione, bool, bool)> direzioni, Action<Direzione> scelta)
    {
        foreach (var (dir, libera, suggerita) in direzioni)
        {
            var v = Voce((suggerita ? "➜  " : "     ") + dir.Nome() + (suggerita ? "  (suggerita)" : libera ? "" : "  (già usata)"), () => scelta(dir));
            if (suggerita) v.FontWeight = FontWeight.Bold;
            v.IsEnabled = libera;
            voci.Add(v);
        }
    }

    public ContextMenu MenuEntita(Entita e)
    {
        var menu = new ContextMenu();
        if (e is Mostro || e is Oggetto { Tipo: TipoOggetto.Forziere } || e is Oggetto { ProvaAzione: not AzioneProva.Nessuna } || e is Persona || e is Cosa { PuoContenere: true })
        {
            var dentro = Voce(e switch
            {
                Mostro => "✚  Dagli un oggetto (bottino)", Persona => "✚  Dagli una cosa", Cosa { Ripiano: true } => "✚  Metti sopra",
                Cosa or Oggetto { Tipo: TipoOggetto.Forziere } => "✚  Metti dentro", _ => "✚  Metti dentro il premio della prova"
            });
            foreach (var v in _azioni.VociAggiungi(e)) dentro.Items.Add(v);
            menu.Items.Add(dentro);
        }
        menu.Items.Add(Voce("⧉  Duplica", () => _azioni.Duplica(e)));
        var copie = Voce("⧉  Duplica più volte");
        foreach (var n in new[] { 2, 3, 4, 5, 10 }) copie.Items.Add(Voce($"{n} copie", () => _azioni.Duplica(e, n)));
        menu.Items.Add(copie);
        var sposta = Voce("➜  Sposta in");
        var qui = _doc.Avventura.Contenitore(e);
        foreach (var st in _doc.Avventura.Stanze.Where(x => !ReferenceEquals(x, qui)).OrderBy(x => x.Nome))
        {
            var dest = st;
            sposta.Items.Add(Voce(dest.Nome, () => _azioni.Sposta(e, dest)));
        }
        sposta.IsEnabled = sposta.Items.Count > 0;
        menu.Items.Add(sposta);
        if (e is Mostro mo) menu.Items.Add(Voce("★  Salva nel bestiario personale", () => { Operazioni.SalvaNelBestiario(mo); MostroSalvato?.Invoke(mo); }));
        if (e is Oggetto og && Oggetto.PuoAvereScheda(og.Tipo)) menu.Items.Add(Voce("★  Salva tra i miei oggetti", () => Operazioni.SalvaTraIMieiOggetti(og)));
        if (e is Oggetto oc && Forgia.Core.Mappe.Carte.Stampabile(oc)) menu.Items.Add(Voce("🖨  Stampa la carta (PDF)…", () => CartaRichiesta?.Invoke(oc)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Voce("✖  Elimina", () => _azioni.Elimina(e)));
        return menu;
    }

    public ContextMenu MenuCollegamento(Collegamento c)
    {
        var menu = new ContextMenu();
        var da = _doc.Avventura.TrovaStanza(c.DaStanzaId);
        var direzione = Voce("🧭  Direzione");
        if (da != null)
            foreach (var d in DirezioniUtil.Tutte)
            {
                var dir = d;
                bool usata = dir != c.Direzione && _doc.Avventura.UsciteDi(da).Any(x => x != c && Avventura.DirezioneDa(x, da) == dir);
                var v = Voce((dir == c.Direzione ? "✓  " : "     ") + dir.Nome(), () => _doc.Modifica(() => c.Direzione = dir));
                v.IsEnabled = !usata;
                direzione.Items.Add(v);
            }
        menu.Items.Add(direzione);
        menu.Items.Add(Voce(c.Porta == null ? "🚪  Aggiungi una porta" : "🚪  Togli la porta", () => _azioni.ImpostaPorta(c, c.Porta == null)));
        menu.Items.Add(Voce(c.SoloAndata ? "⇄  Andata e ritorno" : "➝  Solo andata", () => _doc.Modifica(() => c.SoloAndata = !c.SoloAndata)));
        menu.Items.Add(Voce("⇆  Inverti il verso", () => _doc.Modifica(() =>
        {
            (c.DaStanzaId, c.AStanzaId) = (c.AStanzaId, c.DaStanzaId);
            c.Direzione = c.Direzione.Opposta();
        })));
        menu.Items.Add(new Separator());
        menu.Items.Add(Voce("✖  Elimina uscita", () => _azioni.Elimina(c)));
        return menu;
    }
}

/// <summary>Operazioni dell'editor più i menu "Aggiungi" in versione Avalonia.</summary>
public sealed class AzioniMac : Operazioni
{
    public AzioniMac(Documento doc) : base(doc) { }

    public static MenuItem Voce(string testo, Action? azione = null)
    {
        var mi = new MenuItem { Header = testo };
        if (azione != null) mi.Click += (_, _) => azione();
        return mi;
    }

    public IEnumerable<MenuItem> VociAggiungi(object contenitore)
    {
        if (A.Classica)
        {
            if (contenitore is Stanza) yield return Voce("☺  Personaggio", () => Aggiungi(contenitore, Catalogo.CreaPersona()));
            foreach (var t in Enum.GetValues<TipoCosa>())
            {
                var tipo = t;
                if (contenitore is not Stanza && tipo is TipoCosa.Mobile or TipoCosa.Scenario) continue;
                yield return Voce($"{Simboli.Simbolo(tipo)}  {NomiCosa.Nome(tipo)}", () => Aggiungi(contenitore, Catalogo.CreaCosa(tipo)));
            }
            yield break;
        }
        bool stanza = contenitore is Stanza;
        if (stanza)
        {
            var mostri = Voce("☠  Mostro");
            var personali = Personale?.Modelli().ToList() ?? new();
            if (personali.Count > 0)
            {
                var miei = Voce("★  I miei mostri");
                foreach (var m in personali) { var mm = m; miei.Items.Add(Voce(Maiuscola(mm.Nome), () => Aggiungi(contenitore, Catalogo.CreaMostro(mm)))); }
                mostri.Items.Add(miei);
            }
            foreach (var (titolo, min, max) in Bestiario.Fasce)
            {
                var fascia = Voce(titolo);
                foreach (var m in Catalogo.Mostri.Where(m => m.GradoSfida >= min && m.GradoSfida <= max))
                {
                    var mm = m;
                    fascia.Items.Add(Voce($"{Maiuscola(mm.Nome)}  (GS {mm.GradoSfidaTesto})", () => Aggiungi(contenitore, Catalogo.CreaMostro(mm))));
                }
                mostri.Items.Add(fascia);
            }
            yield return mostri;
        }
        var armi = Voce("⚔  Arma");
        foreach (var w in Catalogo.Armi) { var k = w.Chiave; armi.Items.Add(Voce(Maiuscola(w.Nome), () => Aggiungi(contenitore, Catalogo.CreaArma(k)))); }
        yield return armi;
        var armature = Voce("⛨  Armatura");
        foreach (var w in Catalogo.Armature) { var k = w.Chiave; armature.Items.Add(Voce($"{Maiuscola(w.Nome)}  (CA {w.CaBase})", () => Aggiungi(contenitore, Catalogo.CreaArmatura(k)))); }
        yield return armature;

        var magici = Voce("✦  Oggetti magici");
        foreach (var (gruppo, voci) in GruppiMagici())
        {
            var g = Voce(gruppo);
            foreach (var (icona, nome, codice) in voci) g.Items.Add(Voce($"{icona}  {nome}", () => Aggiungi(contenitore, CreaDaCodice(codice)!)));
            magici.Items.Add(g);
        }
        yield return magici;
        foreach (var t in new[] { TipoOggetto.Generico, TipoOggetto.Meraviglioso, TipoOggetto.Pozione, TipoOggetto.Chiave, TipoOggetto.Monete, TipoOggetto.AcquaSanta, TipoOggetto.FuocoAlchimista, TipoOggetto.PiedeDiPorco, TipoOggetto.Scudo })
        {
            var tipo = t;
            yield return Voce($"{Simboli.Simbolo(tipo)}  {Simboli.NomeTipo(tipo)}", () => Aggiungi(contenitore, Catalogo.CreaOggetto(tipo)));
        }
        if (stanza)
        {
            yield return Voce($"{Simboli.Simbolo(TipoOggetto.Forziere)}  Forziere", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Forziere)));
            yield return Voce($"{Simboli.Simbolo(TipoOggetto.Scenario)}  Elemento di scena", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Scenario)));
            yield return Voce($"{Simboli.Simbolo(TipoOggetto.Meccanismo)}  Meccanismo (enigma)", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Meccanismo)));
            yield return Voce($"{Simboli.Simbolo(TipoOggetto.Fulcro)}  Fulcro magico (sigillo)", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Fulcro)));
            yield return Voce("⚠  Trappola", () => Aggiungi(contenitore, Catalogo.CreaTrappola()));
        }
    }
}
