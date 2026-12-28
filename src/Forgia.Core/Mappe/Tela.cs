namespace Forgia.Core.Mappe;

public readonly record struct Colore(byte R, byte G, byte B)
{
    public static Colore Hex(string h) => new(Convert.ToByte(h[0..2], 16), Convert.ToByte(h[2..4], 16), Convert.ToByte(h[4..6], 16));
    public string Esadecimale => $"#{R:X2}{G:X2}{B:X2}";
    public Colore Scurisci(double f) => new((byte)(R * f), (byte)(G * f), (byte)(B * f));
}

public readonly record struct Punto(double X, double Y);

public enum Allinea { Sinistra, Centro, Destra }

/// <summary>
/// Superficie di disegno astratta. Le coordinate sono in quadretti (1 = 1,5 m):
/// ogni implementazione (PDF, SVG, WPF) le converte nella propria unità.
/// </summary>
public interface ITela
{
    void Rettangolo(double x, double y, double l, double a, Colore? riempi, Colore? tratto = null, double spessore = 0.03);
    void Ellisse(double cx, double cy, double rx, double ry, Colore? riempi, Colore? tratto = null, double spessore = 0.03);
    void Poligono(IReadOnlyList<Punto> punti, Colore? riempi, Colore? tratto = null, double spessore = 0.03, bool chiuso = true);
    void Linea(double x1, double y1, double x2, double y2, Colore tratto, double spessore = 0.03, bool tratteggiata = false);
    /// <summary>Testo con la linea di base in (x, y). Dimensione in quadretti.</summary>
    void Testo(double x, double y, string testo, double dimensione, Colore colore, Allinea allinea = Allinea.Sinistra, bool grassetto = false);
    /// <summary>Limita il disegno al rettangolo fino a <see cref="FineRitaglio"/> (serve all'anteprima dei fogli in scala reale).</summary>
    void Ritaglia(double x, double y, double l, double a) { }
    void FineRitaglio() { }
}

public static class TelaUtil
{
    public static void Cerchio(this ITela t, double cx, double cy, double r, Colore? riempi, Colore? tratto = null, double spessore = 0.03) =>
        t.Ellisse(cx, cy, r, r, riempi, tratto, spessore);

    /// <summary>Larghezza approssimata di un testo in Helvetica (in unità di dimensione).</summary>
    public static double LarghezzaTesto(string s, double dimensione, bool grassetto = false) =>
        s.Sum(c => c switch
        {
            'i' or 'l' or 'j' or '\'' or '.' or ',' or ':' or ';' or '!' or '|' or 'ì' or 'í' => 0.24,
            'f' or 't' or 'r' or 'I' or ' ' or '(' or ')' or '-' => 0.32,
            'm' or 'w' or 'M' or 'W' => 0.82,
            >= 'A' and <= 'Z' => 0.68,
            _ => 0.54
        }) * dimensione * (grassetto ? 1.07 : 1.0);
}
