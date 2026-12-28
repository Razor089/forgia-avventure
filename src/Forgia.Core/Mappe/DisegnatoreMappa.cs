using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

/// <summary>
/// Disegna una <see cref="Pianta"/> su una tela, in stile mappa da tavolo vista dall'alto:
/// pavimento, griglia da 1,5 m, muri, porte, arredi e segnalini. Origine (0,0) = angolo nord-ovest della stanza.
/// </summary>
public static class DisegnatoreMappa
{
    // Tavolozza
    static readonly Colore Inchiostro = Colore.Hex("2B2118");
    static readonly Colore Muro = Colore.Hex("3B342E");
    static readonly Colore Tratteggio = Colore.Hex("7D746A");
    static readonly Colore Legno = Colore.Hex("8B5A2B");
    static readonly Colore LegnoChiaro = Colore.Hex("B9844E");
    static readonly Colore LegnoScuro = Colore.Hex("5E3B1A");
    static readonly Colore PietraC = Colore.Hex("A7A096");
    static readonly Colore PietraS = Colore.Hex("6E675F");
    static readonly Colore Metallo = Colore.Hex("6F7880");
    static readonly Colore Acqua = Colore.Hex("78AFCF");
    static readonly Colore AcquaS = Colore.Hex("4D86A8");
    static readonly Colore Foglia = Colore.Hex("5C8A3E");
    static readonly Colore FogliaS = Colore.Hex("3E6629");
    static readonly Colore Tessuto = Colore.Hex("8E2B2B");
    static readonly Colore Oro = Colore.Hex("C9A24A");
    static readonly Colore Osso = Colore.Hex("EFE8D6");
    static readonly Colore Fuoco = Colore.Hex("E8822A");
    static readonly Colore FuocoC = Colore.Hex("F6CF4A");
    static readonly Colore Bianco = Colore.Hex("FFFFFF");
    static readonly Colore RossoSegnalino = Colore.Hex("B3261E");

    public static Colore ColorePavimento(Ambiente a) => a switch
    {
        Ambiente.Legno => Colore.Hex("D8B98D"),
        Ambiente.Grotta => Colore.Hex("CFC5B3"),
        Ambiente.Esterno => Colore.Hex("BCCB8E"),
        _ => Colore.Hex("E9E1CD"),
    };

    public static Colore ColoreTinta(TintaArredo t) => t switch
    {
        TintaArredo.Pietra => PietraC, TintaArredo.Metallo => Metallo, TintaArredo.Oro => Oro, TintaArredo.Rosso => Tessuto,
        TintaArredo.Verde => Foglia, TintaArredo.Blu => Colore.Hex("2E5A8A"), TintaArredo.Viola => Colore.Hex("6B4A86"),
        TintaArredo.Scuro => Muro, _ => LegnoChiaro,
    };

    /// <summary>Margine (in quadretti) attorno alla stanza occupato da muri ed etichette delle uscite.</summary>
    public const double Margine = 1.2;

    public static void Disegna(ITela t, Pianta p, bool segnalini = true, bool etichette = true)
    {
        int L = p.Larghezza, A = p.Altezza;
        var rnd = new Random(p.Seme);
        var pav = ColorePavimento(p.Ambiente);

        // --- Muri (fascia tratteggiata esterna) ---
        if (p.Ambiente != Ambiente.Esterno)
        {
            const double m = 0.55;
            t.Rettangolo(-m, -m, L + 2 * m, A + 2 * m, Colore.Hex("CFC8BC"));
            // tratteggio stile "dungeon": linee oblique
            // segmenti della retta x - y = k dentro la cornice; l'interno viene poi coperto dal pavimento
            for (double k = -A - 2 * m; k <= L + 2 * m; k += 0.22)
            {
                double x1 = Math.Max(-m, k - m), x2 = Math.Min(L + m, k + A + m);
                if (x2 > x1) t.Linea(x1, x1 - k, x2, x2 - k, Tratteggio, 0.025);
            }
        }

        // --- Pavimento ---
        t.Rettangolo(0, 0, L, A, pav);
        DisegnaTrama(t, p, rnd);

        // --- Griglia ---
        var griglia = p.Ambiente == Ambiente.Esterno ? Colore.Hex("8FA068") : Colore.Hex("9C9182");
        for (int x = 0; x <= L; x++) t.Linea(x, 0, x, A, griglia, 0.018);
        for (int y = 0; y <= A; y++) t.Linea(0, y, L, y, griglia, 0.018);

        // --- Grotta: pareti irregolari che invadono un po' la stanza ---
        if (p.Ambiente == Ambiente.Grotta) DisegnaRocciaGrotta(t, L, A, rnd);

        // --- Muro ---
        if (p.Ambiente != Ambiente.Esterno) t.Rettangolo(0, 0, L, A, null, Muro, 0.22);
        else t.Rettangolo(0, 0, L, A, null, Colore.Hex("6E7F45"), 0.04);

        // --- Arredi (tappeti per primi) ---
        foreach (var a in p.Arredi.OrderBy(a => a.Tipo == TipoArredo.Tappeto ? 0 : 1)) DisegnaArredo(t, a, rnd);

        // --- Aperture ---
        foreach (var ap in p.Aperture.Where(a => a.Lato != null)) DisegnaApertura(t, p, ap, etichette);

        // --- Etichette degli arredi ---
        if (etichette)
            foreach (var a in p.Arredi.Where(a => !string.IsNullOrWhiteSpace(a.Etichetta)))
                Etichetta(t, a.X + a.Larghezza / 2.0, a.Y + a.Altezza + 0.32, a.Etichetta, 0.24);

        // --- Segnalini (copia del master) ---
        if (segnalini)
        {
            foreach (var d in p.Trappole)
            {
                var ap = p.Aperture.FirstOrDefault(a => a.Direzione == d && a.Lato != null);
                if (ap == null) continue;
                var (ix, iy) = p.Ingresso(ap);
                t.Linea(ix + 0.2, iy + 0.2, ix + 0.8, iy + 0.8, RossoSegnalino, 0.07);
                t.Linea(ix + 0.8, iy + 0.2, ix + 0.2, iy + 0.8, RossoSegnalino, 0.07);
                t.Testo(ix + 0.5, iy + 0.98, "trappola", 0.17, RossoSegnalino, Allinea.Centro, true);
            }
            foreach (var s in p.Segnalini)
            {
                double cx = s.X + 0.5, cy = s.Y + 0.5;
                if (s.Mostro)
                {
                    t.Cerchio(cx, cy, 0.4, RossoSegnalino, Bianco, 0.05);
                    t.Testo(cx, cy + 0.15, s.Sigla, 0.42, Bianco, Allinea.Centro, true);
                }
                else
                {
                    t.Poligono(new[] { new Punto(cx, cy - 0.36), new Punto(cx + 0.36, cy), new Punto(cx, cy + 0.36), new Punto(cx - 0.36, cy) }, Oro, Inchiostro, 0.035);
                    t.Testo(cx, cy + 0.12, s.Sigla, 0.32, Inchiostro, Allinea.Centro, true);
                }
            }
        }

    }

    /// <summary>Testo dell'etichetta di un'uscita.</summary>
    public static string TestoUscita(Apertura ap)
    {
        var testo = Avvicina(ap.Direzione.Nome()) + (string.IsNullOrEmpty(ap.Destinazione) ? "" : " → " + ap.Destinazione);
        if (ap.Porta) testo += ap.Chiusa ? " (porta chiusa a chiave)" : " (porta)";
        return testo;
    }

    /// <summary>Spazio (in quadretti) occupato fuori dalla stanza a ovest, est, nord e sud, etichette comprese.</summary>
    public static (double Ovest, double Est, double Nord, double Sud) Estensione(Pianta p)
    {
        double o = Margine, e = Margine, n = Margine, s = Margine;
        foreach (var ap in p.Aperture.Where(a => a.Lato is Lato.Ovest or Lato.Est))
        {
            double w = TelaUtil.LarghezzaTesto(TestoUscita(ap), 0.26) + 0.9;
            if (ap.Lato == Lato.Ovest) o = Math.Max(o, w); else e = Math.Max(e, w);
        }
        // etichette nord/sud più larghe della stanza
        foreach (var ap in p.Aperture.Where(a => a.Lato is Lato.Nord or Lato.Sud))
        {
            double meta = TelaUtil.LarghezzaTesto(TestoUscita(ap), 0.26) / 2 + 0.1;
            o = Math.Max(o, meta - (ap.Posizione + 0.5));
            e = Math.Max(e, meta - (p.Larghezza - ap.Posizione - 0.5));
        }
        return (o, e, n, s);
    }

    private static void DisegnaTrama(ITela t, Pianta p, Random rnd)
    {
        int L = p.Larghezza, A = p.Altezza;
        switch (p.Ambiente)
        {
            case Ambiente.Legno:
                for (double y = 1 / 3.0; y < A; y += 1 / 3.0) t.Linea(0, y, L, y, Colore.Hex("BF9C6C"), 0.015);
                for (int y = 0; y < A * 3; y++)
                {
                    double off = (y % 3) * 0.9 + rnd.NextDouble() * 0.4;
                    for (double x = off; x < L; x += 2.4) t.Linea(x, y / 3.0, x, (y + 1) / 3.0, Colore.Hex("BF9C6C"), 0.015);
                }
                break;
            case Ambiente.Esterno:
                for (int i = 0; i < L * A / 2; i++)
                {
                    double x = rnd.NextDouble() * L, y = rnd.NextDouble() * A;
                    t.Linea(x, y, x - 0.05, y - 0.15, Colore.Hex("8FA068"), 0.02);
                    t.Linea(x + 0.06, y, x + 0.1, y - 0.13, Colore.Hex("8FA068"), 0.02);
                }
                break;
            case Ambiente.Grotta:
                for (int i = 0; i < L * A / 3; i++)
                    t.Cerchio(rnd.NextDouble() * L, rnd.NextDouble() * A, 0.04 + rnd.NextDouble() * 0.05, Colore.Hex("B3A994"));
                break;
            default:
                // lastre di pietra: piccole crepe casuali
                for (int i = 0; i < L * A / 4; i++)
                {
                    double x = rnd.NextDouble() * L, y = rnd.NextDouble() * A, a = rnd.NextDouble() * Math.PI;
                    t.Linea(x, y, x + Math.Cos(a) * 0.3, y + Math.Sin(a) * 0.3, Colore.Hex("C8BEA8"), 0.015);
                }
                break;
        }
    }

    private static void DisegnaRocciaGrotta(ITela t, int L, int A, Random rnd)
    {
        // bordo frastagliato: per ogni lato una spezzata che entra fino a ~0.45 quadretti
        var roccia = Colore.Hex("8C8478");
        void Lato(Func<double, double, Punto> pt, double lunghezza)
        {
            var punti = new List<Punto> { pt(0, 0) };
            for (double s = 0; s <= lunghezza; s += 0.5) punti.Add(pt(s, rnd.NextDouble() * 0.45));
            punti.Add(pt(lunghezza, 0));
            t.Poligono(punti, roccia, PietraS, 0.03);
        }
        Lato((s, d) => new Punto(s, d), L);
        Lato((s, d) => new Punto(s, A - d), L);
        Lato((s, d) => new Punto(d, s), A);
        Lato((s, d) => new Punto(L - d, s), A);
    }

    private static void DisegnaApertura(ITela t, Pianta p, Apertura ap, bool etichette)
    {
        int L = p.Larghezza, A = p.Altezza;
        var pav = ColorePavimento(p.Ambiente);
        double x, y, l, a; // varco nel muro
        double ex, ey; Allinea al = Allinea.Centro; // etichetta
        switch (ap.Lato)
        {
            case Lato.Nord: x = ap.Posizione + 0.1; y = -0.6; l = 0.8; a = 0.62; ex = ap.Posizione + 0.5; ey = -0.75; break;
            case Lato.Sud: x = ap.Posizione + 0.1; y = A - 0.02; l = 0.8; a = 0.62; ex = ap.Posizione + 0.5; ey = A + 0.95; break;
            case Lato.Ovest: x = -0.6; y = ap.Posizione + 0.1; l = 0.62; a = 0.8; ex = -0.75; ey = ap.Posizione + 0.58; al = Allinea.Destra; break;
            default: x = L - 0.02; y = ap.Posizione + 0.1; l = 0.62; a = 0.8; ex = L + 0.75; ey = ap.Posizione + 0.58; al = Allinea.Sinistra; break;
        }
        if (p.Ambiente == Ambiente.Esterno)
        {
            // sentiero di terra battuta che esce dal bordo
            t.Rettangolo(x, y, l, a, Colore.Hex("C9AE7C"));
        }
        else
        {
            t.Rettangolo(x, y, l, a, pav);
            if (ap.Porta)
            {
                bool oriz = ap.Lato is Lato.Nord or Lato.Sud;
                double px = oriz ? x : x + l / 2 - 0.12, py = oriz ? y + a / 2 - 0.12 : y;
                double pl = oriz ? l : 0.24, pa = oriz ? 0.24 : a;
                t.Rettangolo(px, py, pl, pa, LegnoChiaro, LegnoScuro, 0.04);
                if (oriz) t.Linea(px + pl / 2, py, px + pl / 2, py + pa, LegnoScuro, 0.03);
                else t.Linea(px, py + pa / 2, px + pl, py + pa / 2, LegnoScuro, 0.03);
                if (ap.Chiusa) t.Cerchio(px + pl / 2, py + pa / 2, 0.07, Metallo, Inchiostro, 0.02);
            }
        }
        if (etichette)
        {
            Etichetta(t, ex, ey, TestoUscita(ap), 0.26, al);
        }
    }

    private static string Avvicina(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];

    private static void Etichetta(ITela t, double x, double y, string testo, double dim, Allinea al = Allinea.Centro)
    {
        double w = TelaUtil.LarghezzaTesto(testo, dim);
        double x0 = al switch { Allinea.Centro => x - w / 2, Allinea.Destra => x - w, _ => x };
        t.Rettangolo(x0 - 0.06, y - dim * 0.85, w + 0.12, dim * 1.15, Colore.Hex("FFFDF6"), Colore.Hex("B7A98C"), 0.012);
        t.Testo(x, y, testo, dim, Inchiostro, al);
    }

    // ==================================================================
    //  Arredi
    // ==================================================================

    public static void DisegnaArredo(ITela t, Arredo a, Random rnd)
    {
        double x = a.X, y = a.Y, l = a.Larghezza, h = a.Altezza;
        double cx = x + l / 2, cy = y + h / 2;
        bool oriz = l >= h;
        switch (a.Tipo)
        {
            case TipoArredo.Tavolo:
                t.Rettangolo(x + 0.12, y + 0.12, l - 0.24, h - 0.24, LegnoChiaro, LegnoScuro, 0.04);
                for (int i = 1; i < 3; i++)
                    if (oriz) t.Linea(x + 0.12, y + 0.12 + (h - 0.24) * i / 3, x + l - 0.12, y + 0.12 + (h - 0.24) * i / 3, Legno, 0.015);
                    else t.Linea(x + 0.12 + (l - 0.24) * i / 3, y + 0.12, x + 0.12 + (l - 0.24) * i / 3, y + h - 0.12, Legno, 0.015);
                break;
            case TipoArredo.Panca:
                if (oriz) t.Rettangolo(x + 0.08, cy - 0.17, l - 0.16, 0.34, Legno, LegnoScuro, 0.03);
                else t.Rettangolo(cx - 0.17, y + 0.08, 0.34, h - 0.16, Legno, LegnoScuro, 0.03);
                break;
            case TipoArredo.Sedia:
                t.Rettangolo(cx - 0.2, cy - 0.2, 0.4, 0.4, Legno, LegnoScuro, 0.03);
                t.Rettangolo(cx - 0.2, cy - 0.28, 0.4, 0.1, LegnoScuro);
                break;
            case TipoArredo.Letto:
            case TipoArredo.Branda:
                {
                    var tela = a.Tipo == TipoArredo.Letto ? Colore.Hex("D9CBB0") : Colore.Hex("B8A98A");
                    t.Rettangolo(x + 0.1, y + 0.1, l - 0.2, h - 0.2, a.Tipo == TipoArredo.Letto ? Legno : Metallo, Inchiostro, 0.03);
                    t.Rettangolo(x + 0.16, y + 0.16, l - 0.32, h - 0.32, tela);
                    if (oriz) t.Rettangolo(x + 0.2, y + 0.22, 0.35, h - 0.44, Bianco, PietraS, 0.015);
                    else t.Rettangolo(x + 0.22, y + 0.2, l - 0.44, 0.35, Bianco, PietraS, 0.015);
                    if (a.Tipo == TipoArredo.Letto)
                        if (oriz) t.Rettangolo(x + l * 0.45, y + 0.16, l * 0.5 - 0.16, h - 0.32, Tessuto);
                        else t.Rettangolo(x + 0.16, y + h * 0.45, l - 0.32, h * 0.5 - 0.16, Tessuto);
                    break;
                }
            case TipoArredo.Libreria:
            case TipoArredo.Armadio:
            case TipoArredo.Rastrelliera:
                {
                    double sp = 0.42;
                    if (oriz) t.Rettangolo(x + 0.05, cy - sp / 2, l - 0.1, sp, LegnoScuro, Inchiostro, 0.03);
                    else t.Rettangolo(cx - sp / 2, y + 0.05, sp, h - 0.1, LegnoScuro, Inchiostro, 0.03);
                    var c = a.Tipo == TipoArredo.Libreria ? new[] { Tessuto, Colore.Hex("2E5A8A"), Colore.Hex("3E6B3A"), Oro } : new[] { Metallo };
                    if (a.Tipo == TipoArredo.Armadio)
                    {
                        if (oriz) t.Linea(cx, cy - sp / 2, cx, cy + sp / 2, Inchiostro, 0.03); else t.Linea(cx - sp / 2, cy, cx + sp / 2, cy, Inchiostro, 0.03);
                        break;
                    }
                    double lun = oriz ? l - 0.2 : h - 0.2;
                    for (double s = 0.1; s < lun; s += 0.14)
                    {
                        var col = c[(int)(s * 7) % c.Length];
                        if (oriz) t.Rettangolo(x + 0.1 + s, cy - sp / 2 + 0.06, 0.09, sp - 0.12, col);
                        else t.Rettangolo(cx - sp / 2 + 0.06, y + 0.1 + s, sp - 0.12, 0.09, col);
                    }
                    break;
                }
            case TipoArredo.Cassa:
                t.Rettangolo(x + 0.15, y + 0.15, l - 0.3, h - 0.3, LegnoChiaro, LegnoScuro, 0.035);
                t.Linea(x + 0.15, y + 0.15, x + l - 0.15, y + h - 0.15, LegnoScuro, 0.02);
                t.Linea(x + l - 0.15, y + 0.15, x + 0.15, y + h - 0.15, LegnoScuro, 0.02);
                break;
            case TipoArredo.Forziere:
                t.Rettangolo(x + 0.14, y + 0.24, l - 0.28, h - 0.48, Legno, LegnoScuro, 0.035);
                t.Rettangolo(x + 0.14, cy - 0.04, l - 0.28, 0.08, Metallo);
                t.Rettangolo(cx - 0.06, cy - 0.08, 0.12, 0.16, Oro, Inchiostro, 0.015);
                break;
            case TipoArredo.Botte:
                t.Cerchio(cx, cy, Math.Min(l, h) * 0.38, Legno, LegnoScuro, 0.04);
                t.Cerchio(cx, cy, Math.Min(l, h) * 0.27, null, Metallo, 0.025);
                t.Cerchio(cx, cy, 0.04, LegnoScuro);
                break;
            case TipoArredo.Altare:
                t.Rettangolo(x + 0.08, y + 0.12, l - 0.16, h - 0.24, PietraC, PietraS, 0.04);
                t.Rettangolo(x + 0.18, y + 0.22, l - 0.36, h - 0.44, null, PietraS, 0.015);
                t.Linea(cx, cy - 0.18, cx, cy + 0.18, Oro, 0.05);
                t.Linea(cx - 0.12, cy - 0.06, cx + 0.12, cy - 0.06, Oro, 0.05);
                break;
            case TipoArredo.Sarcofago:
            case TipoArredo.Bara:
                {
                    var corpo = a.Tipo == TipoArredo.Sarcofago ? PietraC : LegnoScuro;
                    double r = 0.12;
                    var pts = oriz
                        ? new[] { new Punto(x + 0.1, y + 0.18 + r), new Punto(x + 0.1 + r, y + 0.14), new Punto(x + l - 0.1 - r, y + 0.14), new Punto(x + l - 0.1, y + 0.18 + r),
                                  new Punto(x + l - 0.1, y + h - 0.18 - r), new Punto(x + l - 0.1 - r, y + h - 0.14), new Punto(x + 0.1 + r, y + h - 0.14), new Punto(x + 0.1, y + h - 0.18 - r) }
                        : new[] { new Punto(x + 0.18 + r, y + 0.1), new Punto(x + l - 0.18 - r, y + 0.1), new Punto(x + l - 0.14, y + 0.1 + r), new Punto(x + l - 0.14, y + h - 0.1 - r),
                                  new Punto(x + l - 0.18 - r, y + h - 0.1), new Punto(x + 0.18 + r, y + h - 0.1), new Punto(x + 0.14, y + h - 0.1 - r), new Punto(x + 0.14, y + 0.1 + r) };
                    t.Poligono(pts, corpo, Inchiostro, 0.04);
                    if (a.Tipo == TipoArredo.Sarcofago)
                    {
                        t.Rettangolo(x + 0.26, y + 0.26, l - 0.52, h - 0.52, null, PietraS, 0.02);
                        if (oriz) t.Linea(x + 0.4, cy, x + l - 0.4, cy, PietraS, 0.03); else t.Linea(cx, y + 0.4, cx, y + h - 0.4, PietraS, 0.03);
                    }
                    else
                    {
                        if (oriz) { t.Linea(x + 0.45, cy, x + 0.85, cy, Osso, 0.04); t.Linea(x + 0.65, cy - 0.15, x + 0.65, cy + 0.15, Osso, 0.04); }
                        else { t.Linea(cx, y + 0.45, cx, y + 0.85, Osso, 0.04); t.Linea(cx - 0.15, y + 0.6, cx + 0.15, y + 0.6, Osso, 0.04); }
                    }
                    break;
                }
            case TipoArredo.Colonna:
                t.Rettangolo(cx - 0.42, cy - 0.42, 0.84, 0.84, PietraS);
                t.Cerchio(cx, cy, 0.36, PietraC, Inchiostro, 0.04);
                t.Cerchio(cx, cy, 0.24, null, PietraS, 0.02);
                break;
            case TipoArredo.Statua:
                t.Rettangolo(x + 0.1, y + 0.1, l - 0.2, h - 0.2, PietraS, Inchiostro, 0.03);
                t.Cerchio(cx, cy + 0.05, 0.26, PietraC, Inchiostro, 0.03);
                t.Cerchio(cx, cy - 0.12, 0.12, Osso, Inchiostro, 0.025);
                break;
            case TipoArredo.Trono:
                t.Rettangolo(x + 0.12, y + 0.12, l - 0.24, h - 0.24, Tessuto, Oro, 0.05);
                t.Rettangolo(x + 0.12, y + 0.12, l - 0.24, 0.18, Oro);
                break;
            case TipoArredo.Camino:
                t.Rettangolo(x + 0.02, y + 0.05, l - 0.04, h - 0.1, PietraS, Inchiostro, 0.04);
                t.Rettangolo(x + 0.25, y + 0.2, l - 0.5, h - 0.4, Inchiostro);
                t.Ellisse(cx, cy, (l - 0.6) / 2, (h - 0.5) / 2.5, Fuoco);
                t.Ellisse(cx, cy, (l - 0.6) / 4, (h - 0.5) / 5, FuocoC);
                break;
            case TipoArredo.Falò:
                for (int i = 0; i < 7; i++)
                {
                    double ang = i * Math.PI * 2 / 7;
                    t.Cerchio(cx + Math.Cos(ang) * 0.32, cy + Math.Sin(ang) * 0.32, 0.09, PietraC, PietraS, 0.02);
                }
                t.Cerchio(cx, cy, 0.22, Fuoco);
                t.Cerchio(cx, cy, 0.11, FuocoC);
                break;
            case TipoArredo.Braciere:
                t.Cerchio(cx, cy, 0.28, Metallo, Inchiostro, 0.035);
                t.Cerchio(cx, cy, 0.17, Fuoco);
                t.Cerchio(cx, cy, 0.08, FuocoC);
                break;
            case TipoArredo.Pozzo:
                t.Cerchio(cx, cy, 0.45, PietraC, Inchiostro, 0.04);
                t.Cerchio(cx, cy, 0.3, Colore.Hex("1E2A30"), PietraS, 0.03);
                break;
            case TipoArredo.Fontana:
                t.Cerchio(cx, cy, Math.Min(l, h) / 2 - 0.08, PietraC, Inchiostro, 0.04);
                t.Cerchio(cx, cy, Math.Min(l, h) / 2 - 0.25, Acqua, AcquaS, 0.02);
                t.Cerchio(cx, cy, 0.18, PietraC, PietraS, 0.03);
                break;
            case TipoArredo.Acqua:
                {
                    var pts = new List<Punto>();
                    for (int i = 0; i < 14; i++)
                    {
                        double ang = i * Math.PI * 2 / 14, r = 0.78 + rnd.NextDouble() * 0.22;
                        pts.Add(new Punto(cx + Math.Cos(ang) * (l / 2 - 0.08) * r, cy + Math.Sin(ang) * (h / 2 - 0.08) * r));
                    }
                    t.Poligono(pts, Acqua, AcquaS, 0.03);
                    t.Linea(cx - l * 0.2, cy, cx + l * 0.05, cy, Bianco, 0.02);
                    break;
                }
            case TipoArredo.Tappeto:
                t.Rettangolo(x + 0.1, y + 0.1, l - 0.2, h - 0.2, Tessuto, Oro, 0.04);
                t.Rettangolo(x + 0.3, y + 0.3, l - 0.6, h - 0.6, null, Oro, 0.02);
                t.Poligono(new[] { new Punto(cx, y + 0.45), new Punto(x + l - 0.45, cy), new Punto(cx, y + h - 0.45), new Punto(x + 0.45, cy) }, null, Oro, 0.02);
                break;
            case TipoArredo.Macerie:
            case TipoArredo.Roccia:
                {
                    int pezzi = a.Tipo == TipoArredo.Macerie ? 5 : 1;
                    for (int k = 0; k < pezzi; k++)
                    {
                        double r = a.Tipo == TipoArredo.Roccia ? Math.Min(l, h) * 0.38 : 0.1 + rnd.NextDouble() * 0.12;
                        double px = a.Tipo == TipoArredo.Roccia ? cx : x + 0.2 + rnd.NextDouble() * (l - 0.4);
                        double py = a.Tipo == TipoArredo.Roccia ? cy : y + 0.2 + rnd.NextDouble() * (h - 0.4);
                        var pts = new List<Punto>();
                        for (int i = 0; i < 6; i++)
                        {
                            double ang = i * Math.PI / 3 + rnd.NextDouble() * 0.4, rr = r * (0.75 + rnd.NextDouble() * 0.3);
                            pts.Add(new Punto(px + Math.Cos(ang) * rr, py + Math.Sin(ang) * rr));
                        }
                        t.Poligono(pts, PietraC, PietraS, 0.03);
                    }
                    break;
                }
            case TipoArredo.Ossa:
                for (int k = 0; k < 3; k++)
                {
                    double px = x + 0.2 + rnd.NextDouble() * (l - 0.4), py = y + 0.2 + rnd.NextDouble() * (h - 0.4), ang = rnd.NextDouble() * Math.PI;
                    double dx = Math.Cos(ang) * 0.17, dy = Math.Sin(ang) * 0.17;
                    t.Linea(px - dx, py - dy, px + dx, py + dy, Osso, 0.05);
                    t.Cerchio(px - dx, py - dy, 0.04, Osso); t.Cerchio(px + dx, py + dy, 0.04, Osso);
                }
                t.Cerchio(cx + 0.15, cy + 0.1, 0.12, Osso, PietraS, 0.02);
                break;
            case TipoArredo.Albero:
                {
                    double r = Math.Min(l, h) / 2 - 0.05;
                    for (int i = 0; i < 7; i++)
                    {
                        double ang = i * Math.PI * 2 / 7;
                        t.Cerchio(cx + Math.Cos(ang) * r * 0.55, cy + Math.Sin(ang) * r * 0.55, r * 0.48, Foglia, FogliaS, 0.03);
                    }
                    t.Cerchio(cx, cy, r * 0.5, Foglia);
                    t.Cerchio(cx, cy, 0.1, LegnoScuro);
                    break;
                }
            case TipoArredo.Cespuglio:
                for (int i = 0; i < 4; i++)
                    t.Cerchio(cx + (i % 2 - 0.5) * 0.3, cy + (i / 2 - 0.5) * 0.3, 0.22, Foglia, FogliaS, 0.025);
                break;
            case TipoArredo.Scale:
                {
                    t.Rettangolo(x + 0.08, y + 0.08, l - 0.16, h - 0.16, PietraC, Inchiostro, 0.04);
                    int gradini = (int)(Math.Max(l, h) * 4);
                    for (int i = 1; i < gradini; i++)
                    {
                        double f = i / (double)gradini;
                        if (oriz) t.Linea(x + 0.08 + (l - 0.16) * f, y + 0.08, x + 0.08 + (l - 0.16) * f, y + h - 0.08, PietraS, 0.025);
                        else t.Linea(x + 0.08, y + 0.08 + (h - 0.16) * f, x + l - 0.08, y + 0.08 + (h - 0.16) * f, PietraS, 0.025);
                    }
                    break;
                }
            case TipoArredo.Botola:
                t.Rettangolo(x + 0.12, y + 0.12, l - 0.24, h - 0.24, Legno, Inchiostro, 0.04);
                for (int i = 1; i < 3; i++) t.Linea(x + 0.12 + (l - 0.24) * i / 3, y + 0.12, x + 0.12 + (l - 0.24) * i / 3, y + h - 0.12, LegnoScuro, 0.02);
                t.Cerchio(cx, cy, 0.08, null, Metallo, 0.03);
                break;
            case TipoArredo.Nicchia:
                t.Rettangolo(x + 0.15, y + 0.15, l - 0.3, h - 0.3, Colore.Hex("57504A"), Inchiostro, 0.03);
                t.Cerchio(cx, cy - 0.05, 0.1, Osso);
                break;
            case TipoArredo.Gabbia:
                t.Rettangolo(x + 0.1, y + 0.1, l - 0.2, h - 0.2, null, Metallo, 0.05);
                for (double s = x + 0.3; s < x + l - 0.1; s += 0.22) t.Linea(s, y + 0.1, s, y + h - 0.1, Metallo, 0.025);
                break;
            case TipoArredo.Ragnatela:
                {
                    // ragnatela nell'angolo più vicino a (x, y)
                    for (int i = 0; i <= 4; i++)
                    {
                        double ang = i * Math.PI / 8;
                        t.Linea(x, y, x + Math.Cos(ang) * l, y + Math.Sin(ang) * h, Colore.Hex("8A8A8A"), 0.012);
                    }
                    for (double r = 0.4; r < Math.Min(l, h); r += 0.35)
                    {
                        var pts = Enumerable.Range(0, 5).Select(i => new Punto(x + Math.Cos(i * Math.PI / 8) * r, y + Math.Sin(i * Math.PI / 8) * r)).ToList();
                        t.Poligono(pts, null, Colore.Hex("8A8A8A"), 0.012, chiuso: false);
                    }
                    break;
                }
            case TipoArredo.Carro:
                t.Rettangolo(x + 0.25, y + 0.15, l - 0.5, h - 0.3, Legno, LegnoScuro, 0.04);
                foreach (var (ox, oy) in new[] { (x + 0.12, y + 0.5), (x + l - 0.12, y + 0.5), (x + 0.12, y + h - 0.5), (x + l - 0.12, y + h - 0.5) })
                    t.Rettangolo(ox - 0.07, oy - 0.22, 0.14, 0.44, Inchiostro);
                break;
            case TipoArredo.Tenda:
                t.Poligono(new[] { new Punto(x + 0.1, y + 0.1), new Punto(x + l - 0.1, y + 0.1), new Punto(x + l - 0.1, y + h - 0.1), new Punto(x + 0.1, y + h - 0.1) }, Colore.Hex("C9B58A"), LegnoScuro, 0.04);
                t.Linea(x + 0.1, y + 0.1, x + l - 0.1, y + h - 0.1, LegnoScuro, 0.03);
                t.Linea(x + l - 0.1, y + 0.1, x + 0.1, y + h - 0.1, LegnoScuro, 0.03);
                break;
            case TipoArredo.Personalizzato:
                {
                    var c = ColoreTinta(a.Tinta);
                    var bordo = c.Scurisci(0.55);
                    if (a.Forma == FormaArredo.Ovale) t.Ellisse(cx, cy, l / 2 - 0.1, h / 2 - 0.1, c, bordo, 0.045);
                    else if (a.Forma == FormaArredo.Rombo)
                        t.Poligono(new[] { new Punto(cx, y + 0.06), new Punto(x + l - 0.06, cy), new Punto(cx, y + h - 0.06), new Punto(x + 0.06, cy) }, c, bordo, 0.045);
                    else
                    {
                        t.Rettangolo(x + 0.1, y + 0.1, l - 0.2, h - 0.2, c, bordo, 0.045);
                        t.Rettangolo(x + 0.2, y + 0.2, l - 0.4, h - 0.4, null, bordo, 0.015);
                    }
                    if (!string.IsNullOrWhiteSpace(a.Sigla))
                    {
                        double utile = a.Forma == FormaArredo.Rettangolo ? 0.62 : 0.5;
                        double dim = Math.Min(Math.Min(l, h) * 0.5, l * utile / Math.Max(0.1, TelaUtil.LarghezzaTesto(a.Sigla, 1, true)));
                        bool chiaro = c.R * 0.3 + c.G * 0.59 + c.B * 0.11 > 140;
                        t.Testo(cx, cy + dim * 0.36, a.Sigla, dim, chiaro ? Inchiostro : Bianco, Allinea.Centro, true);
                    }
                    break;
                }
        }
    }
}
