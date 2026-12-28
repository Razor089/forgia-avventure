using System.Globalization;
using System.Text;
using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

public enum ModalitaStampa
{
    /// <summary>1 quadretto = 1 pollice (2,54 cm), la scala delle miniature: la stanza si divide su più fogli A4.</summary>
    ScalaReale,
    /// <summary>Ogni stanza rimpicciolita su un solo foglio A4.</summary>
    UnFoglio
}

public sealed class OpzioniStampa
{
    public ModalitaStampa Modalita { get; set; } = ModalitaStampa.ScalaReale;
    /// <summary>Segnalini di mostri, oggetti e trappole con legenda (copia del master).</summary>
    public bool Segnalini { get; set; } = true;
}

/// <summary>Esporta le mappe da tavolo delle stanze in PDF (o SVG per l'anteprima).</summary>
public static class EsportatoreMappe
{
    private const double Margine = 10 * DocumentoPdf.PuntiPerMm;     // 1 cm
    private const double Intestazione = 22;                           // spazio per il titolo (punti)
    private const double PollicePt = 72;                              // un quadretto alla scala delle miniature
    private static readonly Colore Nero = Colore.Hex("2B2118");
    private static readonly Colore Grigio = Colore.Hex("7A6E60");

    public static byte[] Pdf(Avventura avv, IEnumerable<Stanza> stanze, OpzioniStampa opz) => Componi(avv, stanze, opz).Salva();

    /// <summary>Compone le pagine senza salvarle: <see cref="DocumentoPdf.Pagine"/> per l'anteprima, <see cref="DocumentoPdf.Salva"/> per il file.</summary>
    public static DocumentoPdf Componi(Avventura avv, IEnumerable<Stanza> stanze, OpzioniStampa opz)
    {
        var doc = new DocumentoPdf { Titolo = avv.Titolo + " - mappe da tavolo" };
        foreach (var s in stanze)
        {
            var p = Pianta.Da(avv, s, opz.Segnalini);
            if (opz.Modalita == ModalitaStampa.UnFoglio) PaginaIntera(doc, avv, p, opz);
            else ScalaReale(doc, avv, p, opz);
        }
        return doc;
    }

    // ------------------------------------------------------------------
    //  Una stanza per foglio
    // ------------------------------------------------------------------
    private static void PaginaIntera(DocumentoPdf doc, Avventura avv, Pianta p, OpzioniStampa opz)
    {
        var (eo, ee, en, es) = DisegnatoreMappa.Estensione(p);
        double wq = p.Larghezza + eo + ee + 0.4, hq = p.Altezza + en + es + 0.4;
        var pag = doc.NuovaPagina(orizzontale: wq > hq);
        double legenda = opz.Segnalini ? 16 + 12 * (p.Segnalini.Count + (p.Trappole.Count > 0 ? 1 : 0)) : 0;
        double areaL = pag.Larghezza - 2 * Margine, areaA = pag.Altezza - 2 * Margine - Intestazione - legenda - 14;
        double scala = Math.Min(Math.Min(areaL / wq, areaA / hq), PollicePt);
        double ox = Margine + (areaL - wq * scala) / 2 + (eo + 0.2) * scala, oy = Margine + Intestazione + 14 + (en + 0.2) * scala;
        Titolo(pag, avv, p, scala);
        DisegnatoreMappa.Disegna(new TelaPdf(pag, scala, ox, oy), p, opz.Segnalini);
        Rosa(pag, pag.Larghezza - Margine - 18, Margine + Intestazione + 22);
        if (opz.Segnalini) Legenda(pag, p, Margine, oy + (p.Altezza + es) * scala + 14);
        pag.Fine();
    }

    // ------------------------------------------------------------------
    //  Scala reale: una pagina di montaggio + i fogli da ritagliare
    // ------------------------------------------------------------------
    private static void ScalaReale(DocumentoPdf doc, Avventura avv, Pianta p, OpzioniStampa opz)
    {
        // regione da stampare (in quadretti), muri ed etichette comprese
        var (eo, ee, en, es) = DisegnatoreMappa.Estensione(p);
        double rx0 = -eo, ry0 = -en, rw = p.Larghezza + eo + ee, rh = p.Altezza + en + es;

        // orientamento che richiede meno fogli
        (int Col, int Righe, bool Oriz, double QL, double QA) Calcola(bool oriz)
        {
            double pl = oriz ? DocumentoPdf.A4Altezza : DocumentoPdf.A4Larghezza, pa = oriz ? DocumentoPdf.A4Larghezza : DocumentoPdf.A4Altezza;
            double ql = Math.Floor((pl - 2 * Margine) / PollicePt), qa = Math.Floor((pa - 2 * Margine - Intestazione) / PollicePt);
            return ((int)Math.Ceiling(rw / ql), (int)Math.Ceiling(rh / qa), oriz, ql, qa);
        }
        var v = Calcola(false); var o = Calcola(true);
        var c = o.Col * o.Righe < v.Col * v.Righe ? o : v;
        int tot = c.Col * c.Righe;

        // Pagina di montaggio: mappa intera rimpicciolita con la divisione in fogli e la legenda
        {
            double wq = rw + 0.4, hq = rh + 0.4;
            var pag = doc.NuovaPagina(orizzontale: wq > hq);
            double legenda = opz.Segnalini ? 16 + 12 * (p.Segnalini.Count + (p.Trappole.Count > 0 ? 1 : 0)) : 0;
            double areaL = pag.Larghezza - 2 * Margine, areaA = pag.Altezza - 2 * Margine - Intestazione - legenda - 40;
            double scala = Math.Min(Math.Min(areaL / wq, areaA / hq), PollicePt);
            double ox = Margine + (areaL - wq * scala) / 2 + (eo + 0.2) * scala, oy = Margine + Intestazione + 14 + (en + 0.2) * scala;
            Titolo(pag, avv, p, scala, $"montaggio: {tot} {(tot == 1 ? "foglio" : "fogli")} in scala 1 quadretto = 2,54 cm");
            var tela = new TelaPdf(pag, scala, ox, oy);
            DisegnatoreMappa.Disegna(tela, p, opz.Segnalini);
            for (int r = 0; r < c.Righe; r++)
                for (int k = 0; k < c.Col; k++)
                {
                    double x = rx0 + k * c.QL, y = ry0 + r * c.QA;
                    tela.Rettangolo(x, y, Math.Min(c.QL, rx0 + rw - x), Math.Min(c.QA, ry0 + rh - y), null, Colore.Hex("1F5FA8"), 0.05);
                    tela.Testo(x + 0.2, y + 0.55, (r * c.Col + k + 1).ToString(), 0.45, Colore.Hex("1F5FA8"), Allinea.Sinistra, true);
                }
            Rosa(pag, pag.Larghezza - Margine - 18, Margine + Intestazione + 22);
            double fondo = oy + (p.Altezza + es) * scala + 8;
            pag.Testo(Margine, fondo + 6, "Stampa i fogli al 100% (senza \"adatta alla pagina\"), rifila i margini lungo i segni e accostali seguendo i numeri.", 8.5, Grigio);
            if (opz.Segnalini) Legenda(pag, p, Margine, fondo + 22);
            pag.Fine();
        }

        // Fogli
        for (int r = 0; r < c.Righe; r++)
            for (int k = 0; k < c.Col; k++)
            {
                var pag = doc.NuovaPagina(c.Oriz);
                int n = r * c.Col + k + 1;
                double x0 = rx0 + k * c.QL, y0 = ry0 + r * c.QA;
                double lq = Math.Min(c.QL, rx0 + rw - x0), aq = Math.Min(c.QA, ry0 + rh - y0);
                double ox = Margine - x0 * PollicePt, oy = Margine + Intestazione - y0 * PollicePt;
                pag.Testo(Margine, Margine + 12, $"{p.Titolo}  -  foglio {n} di {tot} (riga {r + 1}, colonna {k + 1})", 10, Nero, Allinea.Sinistra, true);
                pag.Testo(pag.Larghezza - Margine, Margine + 12, "1 quadretto = 1,5 m", 8, Grigio, Allinea.Destra);
                pag.Ritaglia(Margine, Margine + Intestazione, lq * PollicePt, aq * PollicePt);
                DisegnatoreMappa.Disegna(new TelaPdf(pag, PollicePt, ox, oy), p, opz.Segnalini);
                pag.FineRitaglio();
                SegniDiTaglio(pag, Margine, Margine + Intestazione, lq * PollicePt, aq * PollicePt);
                // numeri dei fogli vicini, per ricomporre
                double cxm = Margine + lq * PollicePt / 2, cym = Margine + Intestazione + aq * PollicePt / 2;
                if (k > 0) pag.Testo(Margine - 3, cym, $"< {n - 1}", 7, Grigio, Allinea.Destra);
                if (k < c.Col - 1) pag.Testo(Margine + lq * PollicePt + 3, cym, $"{n + 1} >", 7, Grigio);
                if (r > 0) pag.Testo(cxm, Margine + Intestazione - 3, $"^ {n - c.Col}", 7, Grigio, Allinea.Centro);
                if (r < c.Righe - 1) pag.Testo(cxm, Margine + Intestazione + aq * PollicePt + 10, $"v {n + c.Col}", 7, Grigio, Allinea.Centro);
                pag.Fine();
            }
    }

    private static void Titolo(PaginaPdf pag, Avventura avv, Pianta p, double scala, string? extra = null)
    {
        pag.Testo(Margine, Margine + 13, p.Titolo, 15, Nero, Allinea.Sinistra, true);
        var dett = $"{avv.Titolo}  ·  {p.Larghezza} × {p.Altezza} quadretti ({Metri(p.Larghezza)} × {Metri(p.Altezza)} m)";
        if (p.Buia) dett += "  ·  stanza buia";
        if (extra != null) dett += "  ·  " + extra;
        else dett += scala >= PollicePt - 0.01 ? "  ·  scala reale" : $"  ·  1 quadretto = {Mm(scala)} mm";
        pag.Testo(pag.Larghezza - Margine, Margine + 13, dett, 8, Grigio, Allinea.Destra);
        pag.Linea(Margine, Margine + 17, pag.Larghezza - Margine, Margine + 17, Colore.Hex("C9A24A"), 0.8);
    }

    private static string Metri(int q) => (q * 1.5).ToString("0.#", CultureInfo.GetCultureInfo("it-IT"));
    private static string Mm(double scala) => (scala / DocumentoPdf.PuntiPerMm).ToString("0", CultureInfo.InvariantCulture);

    private static void Legenda(PaginaPdf pag, Pianta p, double x, double y)
    {
        if (p.Segnalini.Count == 0 && p.Trappole.Count == 0) return;
        pag.Testo(x, y, "Legenda (solo per il master)", 9, Nero, Allinea.Sinistra, true);
        y += 13;
        foreach (var s in p.Segnalini)
        {
            pag.Testo(x, y, (s.Mostro ? "(" + s.Sigla + ")" : "<" + s.Sigla + ">") + "  " + s.Descrizione, 8.5, s.Mostro ? Colore.Hex("B3261E") : Nero);
            y += 12;
        }
        if (p.Trappole.Count > 0) pag.Testo(x, y, "X  trappola sull'uscita: " + string.Join(", ", p.Trappole.Select(d => d.Nome())), 8.5, Colore.Hex("B3261E"));
    }

    private static void Rosa(PaginaPdf pag, double cx, double cy)
    {
        var o = Colore.Hex("8E1B1B");
        pag.Percorso(new[] { (cx, cy - 14), (cx + 5, cy + 4), (cx, cy), (cx - 5, cy + 4) }, true, o, null, 0);
        pag.Testo(cx, cy - 16, "N", 9, o, Allinea.Centro, true);
    }

    private static void SegniDiTaglio(PaginaPdf pag, double x, double y, double l, double a)
    {
        var c = Colore.Hex("555555");
        const double s = 8, d = 2;
        foreach (var (px, py) in new[] { (x, y), (x + l, y), (x, y + a), (x + l, y + a) })
        {
            double sx = px == x ? -1 : 1, sy = py == y ? -1 : 1;
            pag.Linea(px + sx * d, py, px + sx * (d + s), py, c, 0.4);
            pag.Linea(px, py + sy * d, px, py + sy * (d + s), c, 0.4);
        }
    }

    // ------------------------------------------------------------------
    //  SVG (anteprime e verifiche)
    // ------------------------------------------------------------------
    public static string Svg(Avventura avv, Stanza s, bool segnalini = true, double pxPerQuadretto = 40)
    {
        var p = Pianta.Da(avv, s, segnalini);
        var (eo, ee, en, es) = DisegnatoreMappa.Estensione(p);
        var tela = new TelaSvg(pxPerQuadretto, eo + 0.2, en + 0.2);
        DisegnatoreMappa.Disegna(tela, p, segnalini);
        return tela.Documento((p.Larghezza + eo + ee + 0.4) * pxPerQuadretto, (p.Altezza + en + es + 0.4) * pxPerQuadretto);
    }
}

/// <summary>Tela SVG (anteprima nel browser e verifiche automatiche).</summary>
public sealed class TelaSvg : ITela
{
    private readonly StringBuilder _sb = new();
    private readonly double _s, _mx, _my;
    public TelaSvg(double pxPerQuadretto, double margineX, double margineY) { _s = pxPerQuadretto; _mx = margineX; _my = margineY; }

    private static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    private string X(double x) => N((x + _mx) * _s);
    private string Y(double y) => N((y + _my) * _s);
    private static string Stile(Colore? f, Colore? t, double sp, double s) =>
        $"fill=\"{(f is { } ff ? ff.Esadecimale : "none")}\" stroke=\"{(t is { } tt ? tt.Esadecimale : "none")}\" stroke-width=\"{N(sp * s)}\"";

    public void Rettangolo(double x, double y, double l, double a, Colore? riempi, Colore? tratto = null, double spessore = 0.03) =>
        _sb.Append($"<rect x=\"{X(x)}\" y=\"{Y(y)}\" width=\"{N(l * _s)}\" height=\"{N(a * _s)}\" {Stile(riempi, tratto, spessore, _s)}/>\n");

    public void Ellisse(double cx, double cy, double rx, double ry, Colore? riempi, Colore? tratto = null, double spessore = 0.03) =>
        _sb.Append($"<ellipse cx=\"{X(cx)}\" cy=\"{Y(cy)}\" rx=\"{N(rx * _s)}\" ry=\"{N(ry * _s)}\" {Stile(riempi, tratto, spessore, _s)}/>\n");

    public void Poligono(IReadOnlyList<Punto> punti, Colore? riempi, Colore? tratto = null, double spessore = 0.03, bool chiuso = true) =>
        _sb.Append($"<{(chiuso ? "polygon" : "polyline")} points=\"{string.Join(' ', punti.Select(p => X(p.X) + "," + Y(p.Y)))}\" {Stile(chiuso ? riempi : null, tratto, spessore, _s)}/>\n");

    public void Linea(double x1, double y1, double x2, double y2, Colore tratto, double spessore = 0.03, bool tratteggiata = false) =>
        _sb.Append($"<line x1=\"{X(x1)}\" y1=\"{Y(y1)}\" x2=\"{X(x2)}\" y2=\"{Y(y2)}\" stroke=\"{tratto.Esadecimale}\" stroke-width=\"{N(spessore * _s)}\"{(tratteggiata ? " stroke-dasharray=\"4 3\"" : "")}/>\n");

    public void Testo(double x, double y, string testo, double dimensione, Colore colore, Allinea allinea = Allinea.Sinistra, bool grassetto = false)
    {
        var anchor = allinea switch { Allinea.Centro => "middle", Allinea.Destra => "end", _ => "start" };
        var esc = testo.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        _sb.Append($"<text x=\"{X(x)}\" y=\"{Y(y)}\" font-family=\"Helvetica, Arial, sans-serif\" font-size=\"{N(dimensione * _s)}\" fill=\"{colore.Esadecimale}\" text-anchor=\"{anchor}\"{(grassetto ? " font-weight=\"bold\"" : "")}>{esc}</text>\n");
    }

    public string Documento(double l, double a) =>
        $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{N(l)}\" height=\"{N(a)}\" viewBox=\"0 0 {N(l)} {N(a)}\">\n<rect width=\"100%\" height=\"100%\" fill=\"white\"/>\n{_sb}</svg>\n";
}
