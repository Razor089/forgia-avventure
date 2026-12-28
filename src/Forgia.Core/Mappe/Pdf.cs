using System.Globalization;
using System.IO.Compression;
using System.Text;

namespace Forgia.Core.Mappe;

/// <summary>
/// Scrittore PDF minimo (nessuna dipendenza): pagine A4 con grafica vettoriale e testo
/// nei font standard Helvetica / Helvetica-Bold (codifica WinAnsi, accenti italiani compresi).
/// </summary>
public sealed class DocumentoPdf
{
    public const double A4Larghezza = 595.276, A4Altezza = 841.89;
    public const double PuntiPerMm = 72 / 25.4;

    private readonly List<PaginaPdf> _pagine = new();

    /// <summary>Le pagine già chiuse, per l'anteprima di stampa.</summary>
    public IReadOnlyList<PaginaPdf> Pagine => _pagine;

    public string Titolo { get; set; } = "";

    public PaginaPdf NuovaPagina(bool orizzontale = false)
    {
        var p = orizzontale ? new PaginaPdf(this, A4Altezza, A4Larghezza) : new PaginaPdf(this, A4Larghezza, A4Altezza);
        return p;
    }

    internal void Aggiungi(PaginaPdf p) => _pagine.Add(p);

    public int NumeroPagine => _pagine.Count;

    public byte[] Salva()
    {
        using var ms = new MemoryStream();
        var offset = new List<long>();
        void Scrivi(string s) { var b = Encoding.ASCII.GetBytes(s); ms.Write(b, 0, b.Length); }
        void Oggetto(int n, Action corpo) { while (offset.Count < n) offset.Add(0); offset[n - 1] = ms.Position; Scrivi($"{n} 0 obj\n"); corpo(); Scrivi("\nendobj\n"); }

        Scrivi("%PDF-1.4\n%âãÏÓ\n");
        int nPagine = _pagine.Count;
        // 1 catalogo, 2 albero pagine, 3-4 font, 5 info, poi per pagina: pagina + contenuto
        Oggetto(1, () => Scrivi("<< /Type /Catalog /Pages 2 0 R >>"));
        var kids = string.Join(" ", Enumerable.Range(0, nPagine).Select(i => $"{6 + i * 2} 0 R"));
        Oggetto(2, () => Scrivi($"<< /Type /Pages /Kids [{kids}] /Count {nPagine} >>"));
        Oggetto(3, () => Scrivi("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>"));
        Oggetto(4, () => Scrivi("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>"));
        Oggetto(5, () => { Scrivi("<< /Producer (Forgia) /Title "); ms.Write(StringaPdf(Titolo)); Scrivi(" >>"); });
        for (int i = 0; i < nPagine; i++)
        {
            double l = _pagine[i].Larghezza, a = _pagine[i].Altezza;
            var contenuto = _pagine[i].Contenuto();
            int np = 6 + i * 2, nc = np + 1;
            Oggetto(np, () => Scrivi(string.Create(CultureInfo.InvariantCulture,
                $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {l:0.###} {a:0.###}] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {nc} 0 R >>")));
            var compresso = Comprimi(contenuto);
            Oggetto(nc, () =>
            {
                Scrivi($"<< /Length {compresso.Length} /Filter /FlateDecode >>\nstream\n");
                ms.Write(compresso, 0, compresso.Length);
                Scrivi("\nendstream");
            });
        }
        long xref = ms.Position;
        Scrivi($"xref\n0 {offset.Count + 1}\n0000000000 65535 f \n");
        foreach (var o in offset) Scrivi($"{o:D10} 00000 n \n");
        Scrivi($"trailer\n<< /Size {offset.Count + 1} /Root 1 0 R /Info 5 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        return ms.ToArray();
    }

    private static byte[] Comprimi(byte[] dati)
    {
        using var ms = new MemoryStream();
        using (var z = new ZLibStream(ms, CompressionLevel.Optimal, leaveOpen: true)) z.Write(dati, 0, dati.Length);
        return ms.ToArray();
    }

    /// <summary>Stringa letterale PDF in WinAnsi: (testo) con i caratteri speciali protetti.</summary>
    internal static byte[] StringaPdf(string s)
    {
        var b = new List<byte> { (byte)'(' };
        foreach (var c in s)
        {
            byte v = c switch
            {
                '’' => 0x92, '‘' => 0x91, '“' => 0x93, '”' => 0x94, '–' => 0x96, '—' => 0x97, '…' => 0x85, '€' => 0x80,
                '•' => 0x95, '→' => (byte)'>', _ => c <= 0xFF ? (byte)c : (byte)'?'
            };
            if (c == '→') { b.AddRange("->"u8.ToArray()); continue; }
            if (v is (byte)'(' or (byte)')' or (byte)'\\') b.Add((byte)'\\');
            b.Add(v);
        }
        b.Add((byte)')');
        return b.ToArray();
    }
}

/// <summary>Una pagina PDF. Le coordinate dei metodi sono in punti, con origine in alto a sinistra.</summary>
public sealed class PaginaPdf
{
    private readonly DocumentoPdf _doc;
    private readonly MemoryStream _cs = new();
    // gli stessi comandi scritti nel PDF, da ripetere su un'altra tela
    private readonly List<Action<ITela>> _disegno = new();
    public double Larghezza { get; }
    public double Altezza { get; }

    internal PaginaPdf(DocumentoPdf doc, double l, double a) { _doc = doc; Larghezza = l; Altezza = a; }

    /// <summary>
    /// Ripete il disegno della pagina su una tela (coordinate in punti): l'anteprima di stampa mostra così
    /// esattamente ciò che finisce nel PDF.
    /// </summary>
    public void Disegna(ITela t) { foreach (var d in _disegno) d(t); }

    private static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    internal void Op(string s) { var b = Encoding.ASCII.GetBytes(s + "\n"); _cs.Write(b, 0, b.Length); }
    internal void OpByte(byte[] b) => _cs.Write(b, 0, b.Length);

    internal string Y(double y) => N(Altezza - y);
    internal static string Num(double v) => N(v);

    public void Colore(Colore c, bool riempimento) =>
        Op($"{N(c.R / 255.0)} {N(c.G / 255.0)} {N(c.B / 255.0)} {(riempimento ? "rg" : "RG")}");

    public void Rettangolo(double x, double y, double l, double a, Colore? riempi, Colore? tratto, double spessore)
    {
        _disegno.Add(t => t.Rettangolo(x, y, l, a, riempi, tratto, spessore));
        Op($"{N(x)} {Y(y + a)} {N(l)} {N(a)} re");
        Dipingi(riempi, tratto, spessore);
    }

    public void Percorso(IReadOnlyList<(double X, double Y)> punti, bool chiuso, Colore? riempi, Colore? tratto, double spessore)
    {
        if (punti.Count == 0) return;
        var copia = punti.Select(p => new Punto(p.X, p.Y)).ToList();
        _disegno.Add(t => t.Poligono(copia, riempi, tratto, spessore, chiuso));
        Op($"{N(punti[0].X)} {Y(punti[0].Y)} m");
        for (int i = 1; i < punti.Count; i++) Op($"{N(punti[i].X)} {Y(punti[i].Y)} l");
        if (chiuso) Op("h");
        Dipingi(chiuso ? riempi : null, tratto, spessore);
    }

    public void Ellisse(double cx, double cy, double rx, double ry, Colore? riempi, Colore? tratto, double spessore)
    {
        _disegno.Add(t => t.Ellisse(cx, cy, rx, ry, riempi, tratto, spessore));
        const double k = 0.5522847498;
        double ox = rx * k, oy = ry * k;
        Op($"{N(cx - rx)} {Y(cy)} m");
        Op($"{N(cx - rx)} {Y(cy - oy)} {N(cx - ox)} {Y(cy - ry)} {N(cx)} {Y(cy - ry)} c");
        Op($"{N(cx + ox)} {Y(cy - ry)} {N(cx + rx)} {Y(cy - oy)} {N(cx + rx)} {Y(cy)} c");
        Op($"{N(cx + rx)} {Y(cy + oy)} {N(cx + ox)} {Y(cy + ry)} {N(cx)} {Y(cy + ry)} c");
        Op($"{N(cx - ox)} {Y(cy + ry)} {N(cx - rx)} {Y(cy + oy)} {N(cx - rx)} {Y(cy)} c");
        Op("h");
        Dipingi(riempi, tratto, spessore);
    }

    public void Linea(double x1, double y1, double x2, double y2, Colore c, double spessore, bool tratteggiata = false)
    {
        _disegno.Add(t => t.Linea(x1, y1, x2, y2, c, spessore, tratteggiata));
        Colore(c, false);
        Op($"{N(spessore)} w");
        if (tratteggiata) Op($"[{N(spessore * 4)} {N(spessore * 3)}] 0 d");
        Op($"{N(x1)} {Y(y1)} m {N(x2)} {Y(y2)} l S");
        if (tratteggiata) Op("[] 0 d");
    }

    public void Testo(double x, double y, string testo, double dimensione, Colore c, Allinea al = Allinea.Sinistra, bool grassetto = false)
    {
        double w = TelaUtil.LarghezzaTesto(testo, dimensione, grassetto);
        if (al == Allinea.Centro) x -= w / 2; else if (al == Allinea.Destra) x -= w;
        double sx = x;
        _disegno.Add(t => t.Testo(sx, y, testo, dimensione, c, Allinea.Sinistra, grassetto));
        Colore(c, true);
        Op($"BT /{(grassetto ? "F2" : "F1")} {N(dimensione)} Tf {N(x)} {Y(y)} Td");
        OpByte(DocumentoPdf.StringaPdf(testo));
        Op(" Tj ET");
    }

    /// <summary>Limita il disegno successivo al rettangolo indicato (fino a <see cref="FineRitaglio"/>).</summary>
    public void Ritaglia(double x, double y, double l, double a) 
    {
        _disegno.Add(t => t.Ritaglia(x, y, l, a));
        Op("q"); Op($"{N(x)} {Y(y + a)} {N(l)} {N(a)} re W n");
    }
    public void FineRitaglio() { _disegno.Add(t => t.FineRitaglio()); Op("Q"); }

    private void Dipingi(Colore? riempi, Colore? tratto, double spessore)
    {
        if (riempi is { } f) Colore(f, true);
        if (tratto is { } s) { Colore(s, false); Op($"{N(spessore)} w"); }
        Op(riempi != null && tratto != null ? "B" : riempi != null ? "f" : tratto != null ? "S" : "n");
    }

    /// <summary>Chiude la pagina e la aggiunge al documento.</summary>
    public void Fine() => _doc.Aggiungi(this);

    internal byte[] Contenuto() => _cs.ToArray();
}

/// <summary>Tela che disegna su una pagina PDF: (x, y) in quadretti → punti tramite scala e origine.</summary>
public sealed class TelaPdf : ITela
{
    private readonly PaginaPdf _p;
    private readonly double _s, _ox, _oy;

    /// <param name="scala">punti per quadretto</param>
    /// <param name="origineX">posizione in punti del quadretto (0,0)</param>
    public TelaPdf(PaginaPdf pagina, double scala, double origineX, double origineY)
    {
        _p = pagina; _s = scala; _ox = origineX; _oy = origineY;
    }

    private double X(double x) => _ox + x * _s;
    private double Y(double y) => _oy + y * _s;

    public void Rettangolo(double x, double y, double l, double a, Colore? riempi, Colore? tratto = null, double spessore = 0.03) =>
        _p.Rettangolo(X(x), Y(y), l * _s, a * _s, riempi, tratto, spessore * _s);

    public void Ellisse(double cx, double cy, double rx, double ry, Colore? riempi, Colore? tratto = null, double spessore = 0.03) =>
        _p.Ellisse(X(cx), Y(cy), rx * _s, ry * _s, riempi, tratto, spessore * _s);

    public void Poligono(IReadOnlyList<Punto> punti, Colore? riempi, Colore? tratto = null, double spessore = 0.03, bool chiuso = true) =>
        _p.Percorso(punti.Select(p => (X(p.X), Y(p.Y))).ToList(), chiuso, riempi, tratto, spessore * _s);

    public void Linea(double x1, double y1, double x2, double y2, Colore tratto, double spessore = 0.03, bool tratteggiata = false) =>
        _p.Linea(X(x1), Y(y1), X(x2), Y(y2), tratto, spessore * _s, tratteggiata);

    public void Testo(double x, double y, string testo, double dimensione, Colore colore, Allinea allinea = Allinea.Sinistra, bool grassetto = false) =>
        _p.Testo(X(x), Y(y), testo, dimensione * _s, colore, allinea, grassetto);

    public void Ritaglia(double x, double y, double l, double a) => _p.Ritaglia(X(x), Y(y), l * _s, a * _s);
    public void FineRitaglio() => _p.FineRitaglio();
}
