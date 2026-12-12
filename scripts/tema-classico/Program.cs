// Genera le immagini del tema Classico (cuoio, pergamena, bronzo antico): tutto procedurale, niente immagini di terzi.
// Uso (Windows): dotnet run --project scripts/tema-classico -c Release -- src/Forgia.App/Risorse/classico
// Le forme sono maschere vettoriali; dal bordo di ogni forma si ricava un rilievo, poi illuminato come un metallo.
// Si disegna a 4 pixel per unità dell'interfaccia e si salva a 2 (schermi ad alta densità).
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static Forme;

var fine = new Thread(() =>
{
    var uscita = args.Length > 0 ? args[0] : ".";
    Directory.CreateDirectory(uscita);
    Cuoio(uscita); Pergamena(uscita); Cornice(uscita); Angoli(uscita); Stanza(uscita); Targhe(uscita); Barra(uscita); Filigrane(uscita); Medaglioni(uscita);
});
fine.SetApartmentState(ApartmentState.STA);
fine.Start(); fine.Join();

// Cuoio scuro e consumato, ripetibile senza giunture (512×512 unità)
static void Cuoio(string u)
{
    var t = new Tela(512, 512, 2, true);
    float[] a = t.Rumore(1.7), b = t.Rumore(3.1), c = t.Rumore(1), p = t.Rumore(26), l = t.Rumore(60), m = t.Rumore(50);
    var zona = t.Sfoca(t.Campo(i => m[i] > .3 ? 1 : 0), 12);
    var h = t.Sfoca(t.Campo(i => -.27 * (Math.Abs(a[i]) + Math.Abs(b[i])) + .07 * c[i] - .8 * Math.Exp(-Math.Pow(p[i] / .07, 2)) * zona[i] + l[i] * 2), .8);
    var grana = t.Grana;
    t.Sopra(i =>
    {
        var (df, sp, _) = t.Luce(h, i);
        double q = (1 + .16 * grana[i]) * (.18 + 1.25 * Math.Pow(Tela.Cl(df), 1.5)), s = Math.Pow(sp, 26) * .5;
        return new[] { 60 * q + 64 * s, 37 * q + 47 * s, 26 * q + 36 * s };
    }, t.Campo(_ => 1));
    t.Salva(Path.Combine(u, "cuoio.jpg"), 1);
}

static void Pergamena(string u)
{
    var t = new Tela(512, 512, 2, true);
    float[] f = t.Rumore(1.3), l = t.Rumore(90), n = t.Rumore(9), g = t.Grana;
    t.Sopra(i => { double q = 1 + .022 * g[i] + .014 * f[i] + .022 * l[i] + .012 * n[i]; return new[] { 238 * q, 220 * q, 182 * q }; }, t.Campo(_ => 1));
    t.Salva(Path.Combine(u, "pergamena.jpg"), 1);
}

// Cornice dei pannelli: 150×150, angoli da 50, lati ripetibili da 50; il bordo occupa 15 unità
static void Cornice(string u)
{
    const double L = 150; var t = new Tela(L, L, 4);
    var pieno = t.Maschera(Riquadro(3, 3, L - 6, L - 6, 2));
    t.Ombra(pieno, .5, 1, 1.6, .75);
    t.Sopra(t.Tinta(38, 23, 15), pieno);
    var dentro = t.Maschera(Riquadro(15, 15, L - 30, L - 30, 1));
    t.Togli(dentro);
    var d = t.Distanza(dentro);
    t.Sopra(_ => new double[] { 26, 14, 4 }, t.Campo(i => dentro[i] * (.62 * Math.Exp(-d[i] / 8) + .30 * Math.Exp(-d[i] / 26) * Tela.Cl((110 - d[i]) / 40))));
    t.Metallo(t.Maschera(Telaio(6.6, 6.6, L - 13.2, L - 13.2, 5)), 2.5, .85, tondo: true);
    t.Metallo(t.Maschera(Telaio(12.9, 12.9, L - 25.8, L - 25.8, 1.3)), .65, 1, tondo: true, ombra: .6, ruvido: .4);
    t.Ripeti(50, 50, 5, true); t.Ripeti(50, 50, 5, false);
    t.Salva(Path.Combine(u, "cornice.png"));
}

// Piastre d'angolo dei pannelli (stessa griglia della cornice, senza lati)
static void Angoli(string u)
{
    const double L = 150, k = .43; var t = new Tela(L, L, 4);
    t.Metallo(t.Maschera(AiQuattro($"<path d=\"{Piastra}\"/>", 2, 2, L - 4, L - 4, k)), 2.1, .85, t.Maschera(AiQuattro(Incisione, 2, 2, L - 4, L - 4, k)), 1.2);
    t.Metallo(t.Maschera(AiQuattro("<circle cx=\"23\" cy=\"23\" r=\"6\"/>", 2, 2, L - 4, L - 4, k)), 1.8, 1.15, rampa: Tela.Oro, tondo: true, ombra: .8, ruvido: .4);
    t.Salva(Path.Combine(u, "angoli.png"));
}

// Cornice dei blocchi della mappa: 114×114, angoli da 32
static void Stanza(string u)
{
    const double L = 114; var t = new Tela(L, L, 4);
    t.Ombra(t.Maschera(Riquadro(5, 5, L - 10, L - 10, 2)), 1.5, 2.5, 2, .7);
    t.Metallo(t.Maschera(Telaio(6.6, 6.6, L - 13.2, L - 13.2, 4.4)), 2.2, .9, tondo: true);
    t.Metallo(t.Maschera(AiQuattro("<path d=\"M0 0H34C32 8 24 8 22 14C20 20 14 22 14 22C8 24 8 32 0 34Z\"/>", 3, 3, L - 6, L - 6, .6)), 2, .9);
    t.Metallo(t.Maschera(AiQuattro("<circle cx=\"9\" cy=\"9\" r=\"3.4\"/>", 3, 3, L - 6, L - 6, .6)), 1.6, 1.15, rampa: Tela.Oro, tondo: true, ruvido: .4);
    t.Ripeti(32, 50, 5, true); t.Ripeti(32, 50, 5, false);
    t.Salva(Path.Combine(u, "stanza.png"));
}

// Targhe (pulsanti e titoli): 80×32 con 2 unità di margine per l'ombra; lati da 18, centro ripetibile da 44
static void Targhe(string u)
{
    foreach (var (nome, stato) in new[] { ("targa", 0), ("targa_accesa", 1), ("gioca", 2), ("gioca_accesa", 3) })
    {
        var t = new Tela(80, 32, 4) { Seme = 40 };
        t.Metallo(t.Maschera(Targa(2, 1.5, 76, 28, 8)), 1.9, .95, rampa: stato is 1 or 3 ? Tela.BronzoAcceso : Tela.Bronzo);
        var grana = t.Grana;
        var campo = t.Maschera(Targa(6.4, 4.8, 67.2, 21.4, 6.4));
        t.Incavo(campo, stato switch
        {
            0 => t.Tinta(50, 31, 21), 1 => t.Tinta(84, 50, 28),
            _ => i => { double y = (i / t.W) / 4.0, dy = (y - 17.5) / 11; return Tela.Rampa((stato == 3 ? .9 : .72) - .34 * dy * dy + .10 * grana[i], Tela.Brace); },
        }, stato < 2 ? .85 : .55, 1.6);
        t.Ripeti(18, 44, 5, true);
        t.Salva(Path.Combine(u, nome + ".png"));
    }
}

// Profilo delle barre: tondino con le borchie e un filetto (32×10, si ripete in orizzontale); «sotto» ha il filetto in alto
static void Barra(string u)
{
    foreach (var (nome, y, f) in new[] { ("profilo_sotto", 6.0, 1.8), ("profilo_sopra", 3.6, 8.2) })
    {
        var t = new Tela(96, 10, 4, false) { Seme = 60 };
        t.Metallo(t.Maschera($"<rect x=\"-9\" y=\"{N(y - 1.9)}\" width=\"114\" height=\"3.8\"/>"), 1.9, .85, tondo: true);
        t.Metallo(t.Maschera($"<rect x=\"-9\" y=\"{N(f - .55)}\" width=\"114\" height=\"1.1\"/>"), .55, 1, tondo: true, ombra: .6, ruvido: .4);
        t.Metallo(t.Maschera(string.Concat(new[] { 16, 48, 80 }.Select(x => $"<circle cx=\"{x}\" cy=\"{N(y)}\" r=\"2.7\"/>"))), 2, 1.15, rampa: Tela.Oro, tondo: true, ruvido: .4);
        t.Ripeti(32, 32, 5, true);
        t.Salva(Path.Combine(u, nome + ".png"), ritaglio: new Int32Rect(32, 0, 32, 10));
    }
}

// Tralci accanto ai titoli dei pannelli larghi
static void Filigrane(string u)
{
    foreach (var (nome, s) in new[] { ("filigrana_sx", 1), ("filigrana_dx", -1) })
    {
        var t = new Tela(84, 28, 4);
        t.Metallo(t.Maschera($"<g transform=\"translate({(s == 1 ? "-32" : "116")} -6) scale({N(.6 * s)} .6)\">{Tralcio()}</g>"), 1.3, 1.1, tondo: true, ruvido: .5);
        t.Salva(Path.Combine(u, nome + ".png"));
    }
}

static void Medaglioni(string u)
{
    foreach (var (nome, icona) in Icone)
    {
        var t = new Tela(40, 40, 4) { Seme = 80 };
        string C(double r, double w = 0) => w > 0 ? $"<circle cx=\"19.5\" cy=\"19\" r=\"{N(r)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"{N(w)}\"/>" : $"<circle cx=\"19.5\" cy=\"19\" r=\"{N(r)}\"/>";
        t.Incavo(t.Maschera(C(16)), t.Tinta(50, 32, 20), .9, 2);
        t.Metallo(t.Maschera(C(16.2, 3.6)), 1.8, .95, tondo: true);
        t.Metallo(t.Maschera($"<g transform=\"translate(19.5 19) scale(.46)\">{icona}</g>"), 1.5, 1.1, ombra: .85, ruvido: .4, piano: .95);
        t.Salva(Path.Combine(u, $"medaglione_{nome}.png"));
    }
}

/// <summary>Forme in un SVG ridotto all'osso (path, circle, rect, g con transform).</summary>
static class Forme
{
    public static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    public static string Riquadro(double x, double y, double w, double h, double r) => $"<rect x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(w)}\" height=\"{N(h)}\" rx=\"{N(r)}\"/>";
    public static string Telaio(double x, double y, double w, double h, double s) => $"<rect x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(w)}\" height=\"{N(h)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"{N(s)}\"/>";
    public static string AiQuattro(string s, double x, double y, double w, double h, double k) =>
        string.Concat(new[] { (x, y, k, k), (x + w, y, -k, k), (x, y + h, k, -k), (x + w, y + h, -k, -k) }
            .Select(a => $"<g transform=\"translate({N(a.Item1)} {N(a.Item2)}) scale({N(a.Item3)} {N(a.Item4)})\">{s}</g>"));

    public const string Piastra = "M0 0H92C90 10 80 13 70 12C66 24 54 24 50 34C50 44 44 50 34 50C24 54 24 66 12 70C13 80 10 90 0 92Z";
    public const string Incisione =
        "<path d=\"M7 7H76C70 8 66 6 62 8C58 19 48 18 43 30C43 38 38 43 30 43C18 48 19 58 8 62C6 66 8 70 7 76Z\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2.4\"/><circle cx=\"23\" cy=\"23\" r=\"10\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2.4\"/>";

    public static string Targa(double x, double y, double w, double h, double p)
    {
        double m = y + h / 2, q = p * .54, r = h * .18;
        return $"<path d=\"M{N(x + p)} {N(y)}H{N(x + w - p)}Q{N(x + w - p)} {N(y + r)} {N(x + w - p + q)} {N(y + r * 1.15)}L{N(x + w)} {N(m)}L{N(x + w - p + q)} {N(y + h - r * 1.15)}Q{N(x + w - p)} {N(y + h - r)} {N(x + w - p)} {N(y + h)}"
             + $"H{N(x + p)}Q{N(x + p)} {N(y + h - r)} {N(x + p - q)} {N(y + h - r * 1.15)}L{N(x)} {N(m)}L{N(x + p - q)} {N(y + r * 1.15)}Q{N(x + p)} {N(y + r)} {N(x + p)} {N(y)}Z\"/>";
    }

    // ------------------------------------------------------------ tralcio
    private static List<Point> Bezier(double[] p, int n = 40) => Enumerable.Range(0, n + 1).Select(i =>
    {
        double t = i / (double)n, u = 1 - t, a = u * u * u, b = 3 * u * u * t, c = 3 * u * t * t, d = t * t * t;
        return new Point(a * p[0] + b * p[2] + c * p[4] + d * p[6], a * p[1] + b * p[3] + c * p[5] + d * p[7]);
    }).ToList();
    private static string Nastro(List<Point> p, Func<double, double> largo)
    {
        var s = new List<Point>(); var d = new List<Point>(); int n = p.Count;
        for (int i = 0; i < n; i++)
        {
            var v = p[Math.Min(n - 1, i + 1)] - p[Math.Max(0, i - 1)]; v.Normalize();
            double w = largo(i / (n - 1.0)) / 2;
            s.Add(new(p[i].X - v.Y * w, p[i].Y + v.X * w)); d.Add(new(p[i].X + v.Y * w, p[i].Y - v.X * w));
        }
        d.Reverse();
        return $"<path d=\"M{string.Join(" L", s.Concat(d).Select(q => N(q.X) + " " + N(q.Y)))}Z\"/>";
    }
    private static string Voluta(double x, double y, double r, double giri, int verso, double w)
    {
        var p = Enumerable.Range(0, 91).Select(i =>
        {
            double t = i / 90.0, q = r * (1 - .84 * Math.Pow(t, .8)), a = -Math.PI / 2 + verso * giri * 2 * Math.PI * t;
            return new Point(x + q * Math.Cos(a), y + q * Math.Sin(a));
        }).ToList();
        return Nastro(p, t => w * (1 - .55 * t)) + $"<circle cx=\"{N(p[^1].X)}\" cy=\"{N(p[^1].Y)}\" r=\"{N(w * .62)}\"/>";
    }
    private static string Foglia(double x, double y, double a, double l, double w) =>
        $"<g transform=\"translate({N(x)} {N(y)}) rotate({N(a * 180 / Math.PI)})\"><path d=\"M0 0C{N(l * .25)} {N(-w)} {N(l * .75)} {N(-w * .7)} {N(l)} 0C{N(l * .7)} {N(w * .35)} {N(l * .3)} {N(w * .5)} 0 0Z\"/></g>";
    public static string Tralcio() =>
        Nastro(Bezier(new double[] { 58, 30, 84, 14, 104, 48, 132, 30 }), t => 6 * (1 - .35 * t)) + Voluta(131, 41, 11, 1.45, 1, 4.4) + Voluta(84, 40, 9.5, 1.35, -1, 4)
        + Nastro(Bezier(new double[] { 128, 30, 146, 18, 160, 34, 184, 23 }), t => 4.4 * (1 - .75 * t))
        + Foglia(98, 30, -.75, 18, 6) + Foglia(112, 36, -.35, 17, 5) + Foglia(146, 26, .75, 17, 5.5) + Foglia(160, 27, -.5, 14, 4) + Foglia(70, 28, .95, 17, 6) + "<circle cx=\"189\" cy=\"22.5\" r=\"2.6\"/>";

    // ------------------------------------------------------------ icone dei medaglioni (area −26…26)
    private const string K = "fill=\"#000\"";
    private static string Spada(int a) => $"<g transform=\"rotate({a})\"><path d=\"M0 -31L4 -25V10H-4V-25Z\"/><path {K} d=\"M-.7 -24h1.4V9h-1.4z\"/><path d=\"M-11 9C-6 11 6 11 11 9V14C5 15 -5 15 -11 14Z\"/><rect x=\"-2.6\" y=\"14\" width=\"5.2\" height=\"10\"/><circle cx=\"0\" cy=\"27\" r=\"4\"/></g>";
    public static readonly (string Nome, string Svg)[] Icone =
    {
        ("struttura", $"<path d=\"M-17 25V-8A17 18 0 0 1 17 -8V25Z\"/><path {K} d=\"M-12.4 25V-7A12.4 13.4 0 0 1 12.4 -7V25Z\"/><path d=\"M-9.8 24V-6A9.8 11 0 0 1 9.8 -6V24Z\"/><path {K} d=\"M-4 -14h1.6V23h-1.6zM2.6 -14h1.6V23h-1.6z\"/><circle cx=\"7\" cy=\"7\" r=\"2\" {K}/><rect x=\"-21\" y=\"23\" width=\"42\" height=\"5\"/>"),
        ("personaggi", $"<path d=\"M-25 27C-24 13 -16 10 -8 8H8C16 10 24 13 25 27Z\"/><path {K} d=\"M-9 6C-5 14 5 14 9 6L11 8C7 18 -7 18 -11 8Z\"/><path d=\"M-13 4C-15 -19 -10 -26 0 -28C10 -26 15 -19 13 4C8 8 4 9 0 10C-4 9 -8 8 -13 4Z\"/><path {K} d=\"M-10.5 -11L-1.6 -9V-5L-10 -6.8ZM10.5 -11L1.6 -9V-5L10 -6.8ZM-1 -25h2v12h-2zM-1 -2h2v9h-2zM-6.6 -1h1.8v5h-1.8zM4.8 -1h1.8v5h-1.8z\"/>"),
        ("mostri", $"<path d=\"M-27 9C-24 2 -15 -1 -9 -5C-6 -12 1 -15 7 -14L23 -28C21 -18 18 -14 14 -11L28 -14C25 -6 20 -3 16 -2L27 1C23 7 18 8 15 8C18 15 16 23 11 28C10 20 4 17 -2 17C-8 19 -14 19 -18 16L-10 13C-14 12 -18 13 -21 14C-25 14 -27 13 -27 9Z\"/><path {K} d=\"M-6 -3L5 -8L2 -1Z\"/><path {K} d=\"M-23 8C-14 9.4 -6 9 2 5C-3 12 -13 13 -23 8Z\"/><circle cx=\"-21\" cy=\"5\" r=\"1.5\" {K}/><path fill=\"none\" stroke=\"#000\" stroke-width=\"2\" d=\"M9 -8C12 0 11 8 7 14\"/>"),
        ("oggetti", $"<g transform=\"rotate(45)\"><path fill-rule=\"evenodd\" d=\"M0 -30a11 11 0 1 1 -.01 0zM0 -24.4a5.4 5.4 0 1 0 .01 0z\"/><circle cx=\"-10\" cy=\"-27\" r=\"4.6\"/><circle cx=\"10\" cy=\"-27\" r=\"4.6\"/><rect x=\"-6\" y=\"-9\" width=\"12\" height=\"4.6\"/><rect x=\"-3.2\" y=\"-9\" width=\"6.4\" height=\"38\"/><path d=\"M2 13h12v5.4h-5v3h5v6H2z\"/></g>"),
        ("armi", Spada(45) + Spada(-45)),
        ("armature", $"<path d=\"M0 -28C8 -22 16 -21 23 -21C24 2 16 18 0 28C-16 18 -24 2 -23 -21C-16 -21 -8 -22 0 -28Z\"/><path fill=\"none\" stroke=\"#000\" stroke-width=\"2\" d=\"M0 -21.5C7 -17 12 -16 17.6 -16C18 2 12 14 0 21.6C-12 14 -18 2 -17.6 -16C-12 -16 -7 -17 0 -21.5Z\"/><path {K} d=\"M-1.2 -20h2.4V20h-2.4zM-17 -5h34v2.4h-34z\"/><circle cx=\"0\" cy=\"-3.8\" r=\"6\"/>"),
    };
}

/// <summary>Una tela trasparente con le operazioni di illuminazione (S pixel per unità).</summary>
sealed class Tela
{
    public readonly int W, H, N; public readonly double S; private readonly bool _ciclica;
    public int Seme = 7;
    private readonly float[] _c, _a; private float[]? _grana, _f1, _f2, _f3;
    public static readonly double[][]
        Bronzo = { new double[] { 22, 12, 6 }, new double[] { 58, 36, 17 }, new double[] { 104, 71, 36 }, new double[] { 152, 110, 60 }, new double[] { 201, 158, 96 }, new double[] { 246, 216, 156 } },
        BronzoAcceso = { new double[] { 34, 18, 8 }, new double[] { 84, 52, 22 }, new double[] { 142, 98, 46 }, new double[] { 196, 146, 78 }, new double[] { 236, 194, 120 }, new double[] { 255, 236, 184 } },
        Oro = { new double[] { 60, 34, 10 }, new double[] { 122, 80, 28 }, new double[] { 184, 134, 60 }, new double[] { 226, 182, 100 }, new double[] { 250, 222, 152 }, new double[] { 255, 245, 208 } },
        Brace = { new double[] { 70, 14, 4 }, new double[] { 140, 34, 8 }, new double[] { 206, 78, 16 }, new double[] { 244, 138, 40 }, new double[] { 255, 196, 92 } };
    private static readonly double[] L = Norma(-.45, -.68, .58), M = Norma(L[0], L[1], L[2] + 1);

    public Tela(double w, double h, double s, bool ciclica = false) { S = s; W = (int)(w * s); H = (int)(h * s); N = W * H; _ciclica = ciclica; _c = new float[N * 3]; _a = new float[N]; }

    private static double[] Norma(double x, double y, double z) { var n = Math.Sqrt(x * x + y * y + z * z); return new[] { x / n, y / n, z / n }; }
    public static double Cl(double v, double a = 0, double b = 1) => v < a ? a : v > b ? b : v;
    private int X(int x) => _ciclica ? ((x % W) + W) % W : Math.Clamp(x, 0, W - 1);
    private int Y(int y) => _ciclica ? ((y % H) + H) % H : Math.Clamp(y, 0, H - 1);
    public float[] Campo(Func<int, double> f) { var r = new float[N]; Parallel.For(0, H, y => { for (int i = y * W; i < (y + 1) * W; i++) r[i] = (float)f(i); }); return r; }

    /// <summary>Sfocatura in pixel: gaussiana vera se piccola, tre medie mobili se grande.</summary>
    public float[] Sfoca(float[] a, double s)
    {
        var b = new float[N]; var c = (float[])a.Clone();
        if (s < 6)
        {
            int k = Math.Max(1, (int)Math.Ceiling(s * 3)); var w = new float[k + 1]; double t = 0;
            for (int i = 0; i <= k; i++) { w[i] = (float)Math.Exp(-i * i / (2 * s * s)); t += i == 0 ? w[i] : 2 * w[i]; }
            for (int i = 0; i <= k; i++) w[i] /= (float)t;
            Parallel.For(0, H, y => { for (int x = 0; x < W; x++) { float v = a[y * W + x] * w[0]; for (int i = 1; i <= k; i++) v += w[i] * (a[y * W + X(x - i)] + a[y * W + X(x + i)]); b[y * W + x] = v; } });
            Parallel.For(0, H, y => { for (int x = 0; x < W; x++) { float v = b[y * W + x] * w[0]; for (int i = 1; i <= k; i++) v += w[i] * (b[Y(y - i) * W + x] + b[Y(y + i) * W + x]); c[y * W + x] = v; } });
            return c;
        }
        int r = (int)Math.Round(Math.Sqrt(4 * s * s + 1) / 2);
        for (int g = 0; g < 3; g++)
        {
            Parallel.For(0, H, y => { double v = 0; int o = y * W; for (int i = -r; i <= r; i++) v += c[o + X(i)]; for (int x = 0; x < W; x++) { b[o + x] = (float)(v / (2 * r + 1)); v += c[o + X(x + r + 1)] - c[o + X(x - r)]; } });
            Parallel.For(0, W, x => { double v = 0; for (int i = -r; i <= r; i++) v += b[Y(i) * W + x]; for (int y = 0; y < H; y++) { c[y * W + x] = (float)(v / (2 * r + 1)); v += b[Y(y + r + 1) * W + x] - b[Y(y - r) * W + x]; } });
        }
        return c;
    }

    public float[] Rumore(double s)
    {
        var r = new Random(Seme++); var a = new float[N];
        for (int i = 0; i < N; i++) a[i] = (float)(r.NextDouble() + r.NextDouble() + r.NextDouble() - 1.5);
        a = Sfoca(a, s); double q = 0, m = 0; foreach (var v in a) m += v; m /= N; foreach (var v in a) q += (v - m) * (v - m);
        float k = (float)(1 / Math.Sqrt(q / N)); for (int i = 0; i < N; i++) a[i] = (float)(a[i] - m) * k; return a;
    }

    public float[] Grana
    {
        get
        {
            if (_grana != null) return _grana;
            float[] a = Rumore(1.2), b = Rumore(4), c = Rumore(14), d = Rumore(50);
            return _grana = Campo(i => Cl(a[i] * .2 + b[i] * .3 + c[i] * .45 + d[i] * .6, -2, 2));
        }
    }

    /// <summary>Distanza euclidea dal bordo della maschera, in pixel (Felzenszwalb).</summary>
    public float[] Distanza(float[] m)
    {
        const double INF = 1e12; var g = new double[N]; var o = new float[N];
        Parallel.For(0, W, x => { var f = new double[H]; for (int y = 0; y < H; y++) f[y] = m[y * W + x] > .5f ? INF : 0; var d = Riga(f); for (int y = 0; y < H; y++) g[y * W + x] = d[y]; });
        Parallel.For(0, H, y => { var f = new double[W]; Array.Copy(g, y * W, f, 0, W); var d = Riga(f); for (int x = 0; x < W; x++) o[y * W + x] = (float)Math.Min(400, Math.Sqrt(d[x])); });
        return o;
        static double[] Riga(double[] f)
        {
            int n = f.Length, k = 0; var v = new int[n]; var z = new double[n + 1]; var d = new double[n]; z[0] = -1e20; z[1] = 1e20;
            for (int q = 1; q < n; q++)
            {
                double s;
                while (true) { s = (f[q] + (double)q * q - f[v[k]] - (double)v[k] * v[k]) / (2.0 * q - 2 * v[k]); if (s > z[k] || k == 0) break; k--; }
                if (s <= z[k]) { v[0] = q; z[1] = 1e20; continue; }
                k++; v[k] = q; z[k] = s; z[k + 1] = 1e20;
            }
            k = 0;
            for (int q = 0; q < n; q++) { while (z[k + 1] < q) k++; d[q] = (double)(q - v[k]) * (q - v[k]) + f[v[k]]; }
            return d;
        }
    }

    public (double Diffusa, double Speculare, double Ny) Luce(float[] h, int i)
    {
        int x = i % W, y = i / W;
        double gx = (h[y * W + X(x + 1)] - h[y * W + X(x - 1)]) / 2, gy = (h[Y(y + 1) * W + x] - h[Y(y - 1) * W + x]) / 2, n = 1 / Math.Sqrt(gx * gx + gy * gy + 1);
        return ((-gx * L[0] - gy * L[1] + L[2]) * n, Cl((-gx * M[0] - gy * M[1] + M[2]) * n), -gy * n);
    }

    public static double[] Rampa(double t, double[][] p)
    {
        t = Cl(t) * (p.Length - 1); int k = Math.Min(p.Length - 2, (int)t); t -= k;
        return new[] { p[k][0] + (p[k + 1][0] - p[k][0]) * t, p[k][1] + (p[k + 1][1] - p[k][1]) * t, p[k][2] + (p[k + 1][2] - p[k][2]) * t };
    }

    public Func<int, double[]> Tinta(double r, double g, double b) { var f = Grana; return i => { var q = 1 + .2 * f[i]; return new[] { r * q, g * q, b * q }; }; }

    // ------------------------------------------------------------ composizione (colori premoltiplicati)
    public void Sopra(Func<int, double[]> colore, float[] a) => Parallel.For(0, H, y =>
    {
        for (int i = y * W; i < (y + 1) * W; i++)
            if (a[i] > 0)
            {
                var k = colore(i);
                for (int j = 0; j < 3; j++) _c[i * 3 + j] = (float)(_c[i * 3 + j] * (1 - a[i]) + Cl(k[j], 0, 255) * a[i]);
                _a[i] = _a[i] * (1 - a[i]) + a[i];
            }
    });
    public void Togli(float[] m) { for (int i = 0; i < N; i++) { _a[i] *= 1 - m[i]; for (int j = 0; j < 3; j++) _c[i * 3 + j] *= 1 - m[i]; } }
    private float[] Sposta(float[] m, double dx, double dy) { int a = (int)Math.Round(dx * S), b = (int)Math.Round(dy * S); return Campo(i => { int x = i % W - a, y = i / W - b; return x < 0 || y < 0 || x >= W || y >= H ? 0 : m[y * W + x]; }); }
    public void Ombra(float[] m, double dx, double dy, double s, double k) { var o = Sfoca(Sposta(m, dx, dy), s * S); Sopra(_ => new double[] { 10, 5, 2 }, Campo(i => k * o[i])); }

    /// <summary>Metallo sbalzato: b è la larghezza dello smusso in unità.</summary>
    public void Metallo(float[] m, double b, double alto = 1, float[]? inciso = null, double fondo = 0, double[][]? rampa = null, bool tondo = false, double ombra = .75, double piano = .5, double ruvido = 1)
    {
        _f1 ??= Rumore(1.3); _f2 ??= Rumore(5); _f3 ??= Rumore(12); var grana = Grana;
        double bp = b * S; var d = Distanza(m); var gi = inciso == null ? null : Sfoca(inciso, 1);
        var h = Sfoca(Campo(i => { double t = Cl(d[i] / bp); return (tondo ? Math.Sqrt(1 - (1 - t) * (1 - t)) : Math.Sin(t * Math.PI / 2)) * bp * alto - (gi == null ? 0 : gi[i] * fondo * S); }), .9);
        var largo = Sfoca(h, 4); var cavo = Campo(i => Cl((largo[i] - h[i]) / (bp * alto * .6 + 1)));
        var r = Campo(i => h[i] + ruvido * (_f1[i] * .06 + _f2[i] * .18 + _f3[i] * .3));
        Ombra(m, .7, 1.2, 1.1, ombra); Ombra(m, .2, .4, .4, .6 * ombra);
        Sopra(i =>
        {
            var (df, sp, ny) = Luce(r, i);
            double v = piano * .2 + .62 * Math.Pow(Cl(df), 1.3) + .16 * (.5 - .5 * ny) + .055 * grana[i] - .55 * cavo[i] - (gi == null ? 0 : .3 * gi[i]) - .18 * Cl(1 - d[i] / 2.2);
            var c = Rampa(v, rampa ?? Bronzo); double s1 = Math.Pow(sp, 40) * .42, s2 = Math.Pow(sp, 9) * .35;
            return new[] { c[0] + s1 * 255 + s2 * 90, c[1] + s1 * 232 + s2 * 62, c[2] + s1 * 180 + s2 * 28 };
        }, m);
    }

    /// <summary>Campo incassato, con l'ombra del bordo che cade da in alto a sinistra.</summary>
    public void Incavo(float[] m, Func<int, double[]> colore, double k, double s)
    {
        Sopra(colore, m); var sp = Sposta(m, .9, .9); var o = Sfoca(Campo(i => 1 - sp[i]), s * S);
        Sopra(_ => new double[] { 8, 3, 1 }, Campo(i => k * o[i] * m[i]));
    }

    /// <summary>Rende ripetibile la fascia [inizio, inizio+lungo): la coda sfuma nei pixel che precedono l'inizio.</summary>
    public void Ripeti(double inizio, double lungo, double sfuma, bool orizzontale)
    {
        int a = (int)(inizio * S), n = (int)(lungo * S), f = (int)(sfuma * S);
        for (int q = 0; q < (orizzontale ? H : W); q++)
            for (int j = n - f; j < n; j++)
            {
                float t = (j - (n - f) + .5f) / f;
                int P(int z) => orizzontale ? q * W + z : z * W + q;
                int i = P(a + j), k = P(a + j - n);
                _a[i] = _a[i] * (1 - t) + _a[k] * t;
                for (int c = 0; c < 3; c++) _c[i * 3 + c] = _c[i * 3 + c] * (1 - t) + _c[k * 3 + c] * t;
            }
    }

    /// <summary>Rasterizza le forme: bianco dentro, nero dove la forma è scavata.</summary>
    public float[] Maschera(string svg)
    {
        var v = new DrawingVisual();
        using (var dc = v.RenderOpen())
        {
            dc.PushTransform(new ScaleTransform(S, S));
            foreach (var e in System.Xml.Linq.XElement.Parse("<g>" + svg + "</g>").Elements()) Disegna(dc, e);
        }
        var b = new RenderTargetBitmap(W, H, 96, 96, PixelFormats.Pbgra32); b.Render(v);
        var p = new byte[N * 4]; b.CopyPixels(p, W * 4, 0);
        return Campo(i => p[i * 4 + 1] / 255.0);
    }
    private static double D(string? s) => s == null ? 0 : double.Parse(s, CultureInfo.InvariantCulture);
    private static void Disegna(DrawingContext dc, System.Xml.Linq.XElement e)
    {
        string? A(string n) => e.Attribute(n)?.Value;
        Brush? B(string? s) => s == "none" ? null : s == "#000" ? Brushes.Black : Brushes.White;
        if (e.Name.LocalName == "g")
        {
            var g = Matrix.Identity;
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(A("transform") ?? "", @"(\w+)\(([^)]*)\)"))
            {
                var n = m.Groups[2].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => D(x)).ToArray();
                if (m.Groups[1].Value == "translate") g.TranslatePrepend(n[0], n[1]);
                else if (m.Groups[1].Value == "scale") g.ScalePrepend(n[0], n[^1]);
                else g.RotatePrepend(n[0]);
            }
            dc.PushTransform(new MatrixTransform(g)); foreach (var f in e.Elements()) Disegna(dc, f); dc.Pop();
            return;
        }
        var penna = A("stroke") == null ? null : new Pen(B(A("stroke")), D(A("stroke-width")));
        var fondo = B(A("fill"));
        switch (e.Name.LocalName)
        {
            case "circle": dc.DrawEllipse(fondo, penna, new Point(D(A("cx")), D(A("cy"))), D(A("r")), D(A("r"))); break;
            case "rect": dc.DrawRoundedRectangle(fondo, penna, new Rect(D(A("x")), D(A("y")), D(A("width")), D(A("height"))), D(A("rx")), D(A("rx"))); break;
            default: dc.DrawGeometry(fondo, penna, Geometry.Parse((A("fill-rule") == "evenodd" ? "F0 " : "F1 ") + A("d"))); break;
        }
    }

    /// <summary>Salva ridotta di «riduci» volte (PNG con trasparenza o JPEG); il ritaglio è in unità.</summary>
    public void Salva(string file, int riduci = 2, Int32Rect? ritaglio = null)
    {
        int x0 = 0, y0 = 0, w = W, h = H;
        if (ritaglio is { } r) { x0 = (int)(r.X * S); y0 = (int)(r.Y * S); w = (int)(r.Width * S); h = (int)(r.Height * S); }
        int lw = w / riduci, lh = h / riduci; var b = new byte[lw * lh * 4];
        for (int y = 0; y < lh; y++)
            for (int x = 0; x < lw; x++)
            {
                double a = 0; var c = new double[3];
                for (int v = 0; v < riduci; v++) for (int u = 0; u < riduci; u++) { int i = (y0 + y * riduci + v) * W + x0 + x * riduci + u; a += _a[i]; for (int j = 0; j < 3; j++) c[j] += _c[i * 3 + j]; }
                int o = (y * lw + x) * 4;
                if (a <= 0) continue;
                for (int j = 0; j < 3; j++) b[o + 2 - j] = (byte)Cl(255 * Math.Pow(Cl(c[j] / a / 255), .94) + .5, 0, 255);
                b[o + 3] = (byte)Cl(255 * a / (riduci * riduci) + .5, 0, 255);
            }
        bool jpg = file.EndsWith(".jpg");
        BitmapSource s = BitmapSource.Create(lw, lh, 96, 96, jpg ? PixelFormats.Bgr32 : PixelFormats.Bgra32, null, b, lw * 4);
        BitmapEncoder e = jpg ? new JpegBitmapEncoder { QualityLevel = 86 } : new PngBitmapEncoder();
        e.Frames.Add(BitmapFrame.Create(s)); using var f = File.Create(file); e.Save(f);
        Console.WriteLine($"{Path.GetFileName(file)}  {lw}×{lh}  {f.Length / 1024} KB");
    }
}
