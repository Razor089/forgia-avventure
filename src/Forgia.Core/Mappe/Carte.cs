using Forgia.Core.Catalogo;
using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

/// <summary>
/// Le carte degli oggetti per il tavolo, nel formato delle carte da gioco collezionabili (63 × 88 mm):
/// nome, disegno, riga del tipo, regole e descrizione. Le coordinate sono in millimetri; la grafica è tutta vettoriale e nostra.
/// </summary>
public static class Carte
{
    public const double Larghezza = 63, Altezza = 88;
    public const int PerPagina = 9;
    private const double Dx = (210 - 3 * Larghezza) / 2, Dy = (297 - 3 * Altezza) / 2;

    /// <summary>Gli oggetti di cui ha senso stampare la carta: quelli che il giocatore può tenere.</summary>
    public static bool Stampabile(Oggetto o) =>
        o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Forziere or TipoOggetto.Meccanismo or TipoOggetto.Fulcro or TipoOggetto.Monete);

    /// <summary>Nove carte per foglio A4 con i segni di taglio; con <paramref name="dorsi"/> ogni foglio è seguito dal retro.</summary>
    public static DocumentoPdf Componi(IEnumerable<Oggetto> oggetti, string titolo, bool dorsi = false)
    {
        var doc = new DocumentoPdf { Titolo = "Carte degli oggetti: " + titolo };
        foreach (var gruppo in oggetti.Chunk(PerPagina))
        {
            Foglio(doc, gruppo.Length, (t, i) => Disegna(t, gruppo[i], titolo), false);
            if (dorsi) Foglio(doc, gruppo.Length, (t, i) => Dorso(t, titolo), true);
        }
        return doc;
    }

    private static void Foglio(DocumentoPdf doc, int quante, Action<ITela, int> disegna, bool retro)
    {
        const double mm = DocumentoPdf.PuntiPerMm;
        var p = doc.NuovaPagina();
        for (int i = 0; i < quante; i++)
        {
            // il retro si stampa voltando il foglio sul lato lungo: le colonne si scambiano
            int col = retro ? 2 - i % 3 : i % 3;
            disegna(new TelaPdf(p, mm, (Dx + col * Larghezza) * mm, (Dy + i / 3 * Altezza) * mm), i);
        }
        var t = new TelaPdf(p, mm, 0, 0);
        var g = Colore.Hex("808080");
        for (int c = 0; c <= 3; c++)
            foreach (var (a, b) in new[] { (Dy - 6, Dy - 1.5), (Dy + 3 * Altezza + 1.5, Dy + 3 * Altezza + 6) }) t.Linea(Dx + c * Larghezza, a, Dx + c * Larghezza, b, g, 0.1);
        for (int r = 0; r <= 3; r++)
            foreach (var (a, b) in new[] { (Dx - 6, Dx - 1.5), (Dx + 3 * Larghezza + 1.5, Dx + 3 * Larghezza + 6) }) t.Linea(a, Dy + r * Altezza, b, Dy + r * Altezza, g, 0.1);
        p.Fine();
    }

    /// <summary>Colore della cornice: più l'oggetto è raro, più è prezioso.</summary>
    private static Colore Tinta(Oggetto o) => Colore.Hex(o.Scheda?.Rarita switch
    {
        Rarita.Comune => "7A7468", Rarita.NonComune => "3E7A4C", Rarita.Raro => "2F5F98", Rarita.MoltoRaro => "6B4596",
        Rarita.Leggendario => "B8742A", Rarita.Artefatto => "9E2F2F", _ => "7D5F42",
    });

    private static Colore Schiarisci(Colore c, double f) => new((byte)(c.R + (255 - c.R) * f), (byte)(c.G + (255 - c.G) * f), (byte)(c.B + (255 - c.B) * f));

    /// <summary>La carta con l'angolo in alto a sinistra nell'origine della tela (unità: millimetri).</summary>
    public static void Disegna(ITela t, Oggetto o, string piede)
    {
        var tinta = Tinta(o);
        Colore nero = Colore.Hex("1B1714"), carta = Colore.Hex("F6EFDF"), testo = Colore.Hex("221C16"), tenue = Colore.Hex("6A5E50");
        t.Rettangolo(0, 0, Larghezza, Altezza, nero);
        Tondo(t, 2.4, 2.4, Larghezza - 4.8, Altezza - 7.4, 2, tinta, null);
        Tondo(t, 3.1, 3.1, Larghezza - 6.2, Altezza - 8.8, 1.6, Schiarisci(tinta, 0.35), null);

        // nome
        Tondo(t, 3.9, 3.9, 55.2, 6.6, 1.2, carta, nero);
        var nome = Maiuscola(o.Nome);
        double dn = 3.5;
        while (dn > 2.1 && Misura(nome, dn, true) > 52.4) dn -= 0.1;
        Scrivi(t, 5.3, 7.2 + dn * 0.36, Taglia(nome, dn, 52.4, true), dn, testo, true);

        // disegno
        Illustrazione(t, o, 4.6, 11.3, 53.8, 27.5, tinta);

        // tipo e rarità
        Tondo(t, 3.9, 39.6, 55.2, 5.6, 1.1, carta, nero);
        var tipo = SchedeOggetti.Tipo(o);
        if (o.Scheda is { Rarita: not Rarita.Speciale } m) tipo += ", " + SchedeOggetti.RigaTipo(o)[(tipo.Length + 2)..].Split(" (richiede")[0];
        double dt = 2.7;
        while (dt > 1.8 && Misura(tipo, dt, true) > 47.5) dt -= 0.1;
        Scrivi(t, 5.3, 42.4 + dt * 0.36, tipo, dt, testo, true);
        t.Poligono(new[] { new Punto(56, 40.7), new Punto(57.7, 42.4), new Punto(56, 44.1), new Punto(54.3, 42.4) }, tinta, nero, 0.2);

        // regole e descrizione, nella dimensione più grande che ci sta
        const double y0 = 46, h = 34.6;
        t.Rettangolo(4.6, y0, 53.8, h, carta, nero, 0.2);
        var valore = Riquadro(o);
        var blocchi = new List<(string Testo, bool Grassetto, Colore Colore)>();
        if (o.Scheda is { Sintonia: true } s) blocchi.Add(("Richiede sintonia" + (s.Classi != 0 ? $": {SchedeOggetti.Classi(s.Classi)}." : "."), true, tinta.Scurisci(0.8)));
        void Aggiungi(string? x, Colore c) { foreach (var r in (x ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) blocchi.Add((r, false, c)); }
        Aggiungi(SchedeOggetti.Statistiche(o), testo);
        Aggiungi(SchedeOggetti.Testo(o), testo);
        int regole = blocchi.Count;
        Aggiungi(o.Descrizione, tenue);
        double d = 2.95;
        List<(string Riga, bool Grassetto, Colore Colore, double Y)> righe;
        double fine;
        double massimo = y0 + h - (valore.Length > 0 ? 3.6 : 1.2);
        while (true)
        {
            righe = new(); double y = y0 + 1 + d; int i = 0;
            foreach (var b in blocchi)
            {
                if (i == regole && i > 0) y += d * 0.75;
                foreach (var r in ACapo(b.Testo, d, 51, b.Grassetto)) { righe.Add((r, b.Grassetto, b.Colore, y)); y += d * 1.2; }
                y += d * 0.3; i++;
            }
            fine = y - d * 1.5 + d * 0.3;
            if (fine <= massimo || d <= 1.45) break;
            d -= 0.05;
        }
        // nemmeno con i caratteri più piccoli: si accorcia, senza uscire dal riquadro
        if (fine > massimo) { righe.RemoveAll(r => r.Y + d * 0.3 > massimo); if (righe.Count > 0) righe[^1] = righe[^1] with { Riga = righe[^1].Riga.TrimEnd('.', ' ') + "…" }; }
        foreach (var r in righe) Scrivi(t, 6, r.Y, r.Riga, d, r.Colore, r.Grassetto);
        if (regole > 0 && regole < blocchi.Count && righe.FirstOrDefault(r => r.Colore == tenue) is { Riga: not null } prima)
            t.Linea(18, prima.Y - d * 1.3, 45, prima.Y - d * 1.3, Schiarisci(tinta, 0.4), 0.15);

        // danno, CA o cariche nell'angolo
        if (valore.Length > 0)
        {
            double l = Math.Max(11, Misura(valore, 3.2, true) + 4);
            Tondo(t, 59.5 - l, 77.6, l, 5.6, 1.4, carta, nero, 0.35);
            Scrivi(t, 59.5 - l / 2 - Misura(valore, 3.2, true) / 2, 81.5, valore, 3.2, testo, true);
        }
        Scrivi(t, 4.8, 85.9, Taglia(piede, 1.8, 40, false), 1.8, Colore.Hex("D8CDB8"), false);
        const string f = "Forgia · quinta edizione";
        Scrivi(t, 58.4 - Misura(f, 1.5, false), 85.9, f, 1.5, Colore.Hex("9A8F7C"), false);
    }

    private static string Riquadro(Oggetto o)
    {
        var s = o.Scheda;
        switch (o.Tipo)
        {
            case TipoOggetto.Arma: return $"{o.DanniN}d{o.DanniD}" + (s is { BonusArma: not 0 } ? $" {(s.BonusArma > 0 ? "+" : "")}{s.BonusArma}" : "");
            case TipoOggetto.Armatura: return $"CA {o.CaBase + (s?.BonusCa ?? 0)}";
            case TipoOggetto.Scudo: return $"CA +{2 + (s?.BonusCa ?? 0)}";
        }
        if (s == null) return "";
        if (s.Effetto == EffettoMagico.FinoAlRiposo || s.Effetto != EffettoMagico.Nessuno && s.SiConsuma) return "1 uso";
        return s.Effetto != EffettoMagico.Nessuno && s.Cariche > 0 ? $"{s.Cariche} {(s.Cariche == 1 ? "carica" : "cariche")}" : "";
    }

    /// <summary>Il retro, uguale per tutte.</summary>
    public static void Dorso(ITela t, string piede)
    {
        Colore nero = Colore.Hex("1B1714"), cuoio = Colore.Hex("5A3420"), oro = Colore.Hex("C79A4B");
        t.Rettangolo(0, 0, Larghezza, Altezza, nero);
        Tondo(t, 2.8, 2.8, Larghezza - 5.6, Altezza - 5.6, 2.4, cuoio, oro, 0.5);
        Tondo(t, 5, 5, Larghezza - 10, Altezza - 10, 1.6, null, oro, 0.2);
        double cx = Larghezza / 2, cy = Altezza / 2;
        t.Ellisse(cx, cy, 20, 26, cuoio.Scurisci(0.75), oro, 0.4);
        Stella(t, cx, cy, 15, 5, 8, oro);
        t.Cerchio(cx, cy, 3.2, cuoio, oro, 0.4);
        foreach (var (x, y) in new[] { (10.5, 10.5), (Larghezza - 10.5, 10.5), (10.5, Altezza - 10.5), (Larghezza - 10.5, Altezza - 10.5) }) Stella(t, x, y, 3.4, 1.1, 4, oro);
        var nome = Taglia(piede, 2.6, 44, true);
        Scrivi(t, cx - Misura(nome, 2.6, true) / 2, 77, nome, 2.6, oro, true);
    }

    // ---- Disegni ----------------------------------------------------------

    /// <summary>Il disegno scelto o, se è automatico, quello che si addice all'oggetto.</summary>
    public static Emblema EmblemaDi(Oggetto o)
    {
        if (o.Scheda is { Emblema: not Emblema.Automatico } s) return s.Emblema;
        switch (o.Tipo)
        {
            case TipoOggetto.Arma:
                if ((o.Proprieta & Wp.Distanza) != 0) return Emblema.Arco;
                if (o.Modello.StartsWith("ascia")) return Emblema.Ascia;
                if (o.Modello == "martello") return Emblema.Martello;
                if (o.Modello == "mazza") return Emblema.Mazza;
                return o.Modello is "bastone" or "lancia" or "giavellotti" ? Emblema.Asta : Emblema.Spada;
            case TipoOggetto.Armatura: return Emblema.Armatura;
            case TipoOggetto.Scudo: return Emblema.Scudo;
            case TipoOggetto.Pozione or TipoOggetto.AcquaSanta or TipoOggetto.FuocoAlchimista: return Emblema.Pozione;
            case TipoOggetto.Chiave: return Emblema.Chiave;
            case TipoOggetto.PiedeDiPorco: return Emblema.Asta;
        }
        var parole = $"{o.Nome} {o.Scheda?.Tipo} {o.Sinonimi}".ToLowerInvariant();
        foreach (var (p, e) in Parole) if (parole.Contains(p)) return e;
        return Emblema.Stella;
    }

    private static readonly (string, Emblema)[] Parole =
    {
        ("anello", Emblema.Anello), ("amulet", Emblema.Amuleto), ("collana", Emblema.Amuleto), ("ciondolo", Emblema.Amuleto), ("medagli", Emblema.Amuleto), ("spilla", Emblema.Amuleto),
        ("pozion", Emblema.Pozione), ("fiala", Emblema.Pozione), ("elisir", Emblema.Pozione), ("pergamen", Emblema.Pergamena), ("lettera", Emblema.Pergamena), ("mappa", Emblema.Pergamena),
        ("bacchett", Emblema.Bacchetta), ("verga", Emblema.Bacchetta), ("bastone", Emblema.Asta), ("mantell", Emblema.Mantello), ("tunica", Emblema.Mantello), ("cappa", Emblema.Mantello),
        ("stival", Emblema.Stivali), ("scarp", Emblema.Stivali), ("guant", Emblema.Guanti), ("bracci", Emblema.Guanti), ("cintur", Emblema.Cintura), ("coron", Emblema.Corona), ("diadem", Emblema.Corona),
        ("elmo", Emblema.Corona), ("cappell", Emblema.Cappello), ("gemma", Emblema.Gemma), ("pietra", Emblema.Gemma), ("cristall", Emblema.Gemma), ("rubin", Emblema.Gemma), ("corno", Emblema.Corno),
        ("chiave", Emblema.Chiave), ("libro", Emblema.Libro), ("tomo", Emblema.Libro), ("diario", Emblema.Libro), ("borsa", Emblema.Borsa), ("sacc", Emblema.Borsa), ("zain", Emblema.Borsa),
        ("scudo", Emblema.Scudo), ("spada", Emblema.Spada), ("lama", Emblema.Spada), ("pugnal", Emblema.Spada), ("ascia", Emblema.Ascia), ("martell", Emblema.Martello), ("mazza", Emblema.Mazza), ("arco", Emblema.Arco),
    };

    private static void Illustrazione(ITela t, Oggetto o, double x, double y, double l, double a, Colore tinta)
    {
        // fondo sfumato a fasce, raggi e disegno al centro
        const int fasce = 14;
        Colore scuro = tinta.Scurisci(0.35), chiaro = Schiarisci(tinta, 0.25);
        t.Ritaglia(x, y, l, a);
        for (int i = 0; i < fasce; i++)
        {
            double f = (double)i / (fasce - 1);
            var c = new Colore((byte)(scuro.R + (chiaro.R - scuro.R) * f), (byte)(scuro.G + (chiaro.G - scuro.G) * f), (byte)(scuro.B + (chiaro.B - scuro.B) * f));
            t.Rettangolo(x, y + a * i / fasce, l, a / fasce + 0.1, c);
        }
        double cx = x + l / 2, cy = y + a / 2;
        if (o.Scheda is { Rarita: not Rarita.Speciale })
            for (int i = 0; i < 16; i++)
            {
                double w = Math.PI * 2 * i / 16, d = 0.055;
                t.Poligono(new[] { new Punto(cx, cy), new Punto(cx + 40 * Math.Cos(w - d), cy + 40 * Math.Sin(w - d)), new Punto(cx + 40 * Math.Cos(w + d), cy + 40 * Math.Sin(w + d)) }, Schiarisci(tinta, 0.18));
            }
        t.Cerchio(cx, cy, 12.4, tinta.Scurisci(0.5), Schiarisci(tinta, 0.55), 0.35);
        DisegnaEmblema(t, EmblemaDi(o), cx, cy, tinta);
        t.FineRitaglio();
        t.Rettangolo(x, y, l, a, null, Colore.Hex("1B1714"), 0.25);
    }

    private static void DisegnaEmblema(ITela t, Emblema e, double cx, double cy, Colore tinta)
    {
        Colore acciaio = Colore.Hex("D5DADF"), ombra = Colore.Hex("8E979F"), oro = Colore.Hex("DDB45C"), legno = Colore.Hex("8A5A34"), bordo = Colore.Hex("241B14"), gemma = Schiarisci(tinta, 0.45), cuoio = Colore.Hex("A56F45"), avorio = Colore.Hex("EFE3C8");
        const double s = 0.25;
        // coordinate del disegno: centro (0,0), raggio 10
        void P(Colore? c, params double[] v) { var p = new List<Punto>(); for (int i = 0; i + 1 < v.Length; i += 2) p.Add(new(cx + v[i], cy + v[i + 1])); t.Poligono(p, c, bordo, s); }
        void E(double x, double y, double rx, double ry, Colore? c, double sp = s) => t.Ellisse(cx + x, cy + y, rx, ry, c, bordo, sp);
        void Anello(double x, double y, double r, double sp, Colore c) { t.Ellisse(cx + x, cy + y, r, r, null, bordo, sp + 0.5); t.Ellisse(cx + x, cy + y, r, r, null, c, sp); }
        switch (e)
        {
            case Emblema.Spada:
                P(acciaio, 0, -11, 1.3, -8.8, 1.3, 3.6, -1.3, 3.6, -1.3, -8.8); P(ombra, 0, -11, 1.3, -8.8, 1.3, 3.6, 0, 3.6);
                P(oro, -5, 3.4, 5, 3.4, 5.4, 5, -5.4, 5); P(legno, -0.9, 5, 0.9, 5, 0.9, 9, -0.9, 9); E(0, 10, 1.4, 1.4, gemma); break;
            case Emblema.Ascia:
                P(legno, -0.8, -9.5, 0.8, -9.5, 0.8, 10.5, -0.8, 10.5);
                P(acciaio, 0.8, -7, 4, -8.6, 7, -9.2, 8.2, -4.5, 7, 0.4, 4, -0.4, 0.8, -2); P(acciaio, -0.8, -7, -4, -8.6, -7, -9.2, -8.2, -4.5, -7, 0.4, -4, -0.4, -0.8, -2); P(oro, -1.3, -7.6, 1.3, -7.6, 1.3, -1.4, -1.3, -1.4); break;
            case Emblema.Martello:
                P(legno, -0.9, -3, 0.9, -3, 0.9, 10.5, -0.9, 10.5); P(acciaio, -6.5, -9, 6.5, -9, 7.2, -8, 7.2, -4, 6.5, -3, -6.5, -3, -7.2, -4, -7.2, -8); P(oro, -1.8, -9.5, 1.8, -9.5, 1.8, -2.5, -1.8, -2.5); E(0, -6, 1.1, 1.1, gemma); break;
            case Emblema.Mazza:
                P(legno, -0.8, -2, 0.8, -2, 0.8, 10.5, -0.8, 10.5); P(oro, -1.4, -0.6, 1.4, -0.6, 1.4, 1, -1.4, 1); P(oro, -1.3, 8.8, 1.3, 8.8, 1.3, 10.8, -1.3, 10.8);
                P(acciaio, -1.8, -9.8, -5.2, -7.6, -5.8, -5.4, -5.2, -3.2, -1.8, -1); P(acciaio, 1.8, -9.8, 5.2, -7.6, 5.8, -5.4, 5.2, -3.2, 1.8, -1); P(ombra, -1.8, -10.2, 1.8, -10.2, 1.8, -0.6, -1.8, -0.6); E(0, -5.4, 1.2, 1.2, gemma); break;
            case Emblema.Arco:
                P(legno, -2.5, -10.5, 1.8, -8, 4.8, -4, 5.8, 0, 4.8, 4, 1.8, 8, -2.5, 10.5, -1.8, 9, 1, 6.8, 3.4, 3.4, 4.2, 0, 3.4, -3.4, 1, -6.8, -1.8, -9);
                t.Linea(cx - 2.3, cy - 10, cx - 2.3, cy + 10, avorio, 0.25); P(acciaio, 10.5, 0, 7.6, -1.3, 7.6, 1.3); P(avorio, -7.5, -0.3, 7.6, -0.3, 7.6, 0.3, -7.5, 0.3); P(gemma, -9, -1.5, -6.2, -1.5, -5, 0, -6.2, 1.5, -9, 1.5, -7.8, 0); break;
            case Emblema.Asta:
                P(legno, -0.8, -7, 0.8, -7, 0.8, 11, -0.8, 11); P(oro, -2.6, -6, 0, -4, 2.6, -6, 3, -9, 1.6, -7.4, -1.6, -7.4, -3, -9); E(0, -8.6, 2.1, 2.1, gemma); P(oro, -1.2, 2, 1.2, 2, 1.2, 3.4, -1.2, 3.4); break;
            case Emblema.Armatura:
                P(acciaio, -7.5, -8, -3, -9.5, -1.8, -7.4, 1.8, -7.4, 3, -9.5, 7.5, -8, 6.6, -2.5, 5.2, -1.5, 5.6, 6, 0, 10, -5.6, 6, -5.2, -1.5, -6.6, -2.5);
                P(ombra, 0, -7.4, 1.8, -7.4, 3, -9.5, 7.5, -8, 6.6, -2.5, 5.2, -1.5, 5.6, 6, 0, 10); P(oro, -5.3, 1.6, 5.3, 1.6, 5.4, 3.2, -5.4, 3.2); E(0, -3, 1.6, 1.6, gemma); break;
            case Emblema.Scudo:
                P(acciaio, -7.5, -8, 0, -10, 7.5, -8, 7.2, 0, 4.6, 6, 0, 10.5, -4.6, 6, -7.2, 0); P(gemma, -5.8, -6.6, 0, -8.2, 5.8, -6.6, 5.6, -0.2, 3.6, 4.8, 0, 8.3, -3.6, 4.8, -5.6, -0.2);
                P(oro, -0.8, -8.1, 0.8, -8.1, 0.8, 7.6, 0, 8.3, -0.8, 7.6); P(oro, -5.7, -2, 5.7, -2, 5.6, -0.4, -5.6, -0.4); break;
            case Emblema.Anello:
                Anello(0, 2.8, 6.2, 1.7, oro); P(gemma, 0, -10, 3.4, -7.2, 2, -3.4, -2, -3.4, -3.4, -7.2); P(Schiarisci(gemma, 0.5), 0, -10, 3.4, -7.2, 0, -7.2); break;
            case Emblema.Amuleto:
                for (int i = 0; i <= 16; i++) { double w = Math.PI * (0.08 + 0.84 * i / 16); E(-8 * Math.Cos(w), -9.5 + 10 * Math.Sin(w), 0.65, 0.65, oro, 0.15); }
                E(0, 4.6, 4.6, 5, oro); E(0, 4.6, 3.2, 3.6, gemma); E(-1, 3.2, 0.8, 1, Schiarisci(gemma, 0.6), 0.05); break;
            case Emblema.Pozione:
                P(avorio, -1.7, -9.5, 1.7, -9.5, 1.7, -2.8, -1.7, -2.8); E(0, 3.4, 6.6, 6.6, avorio); P(legno, -1.5, -11.4, 1.5, -11.4, 1.7, -8.8, -1.7, -8.8);
                P(gemma, -6, 2, 6, 2, 6.1, 4, 5, 6.8, 2.6, 8.9, 0, 9.5, -2.6, 8.9, -5, 6.8, -6.1, 4); E(-2, 5, 0.8, 0.8, Schiarisci(gemma, 0.6), 0.1); E(1.6, 6.6, 0.5, 0.5, Schiarisci(gemma, 0.6), 0.1); break;
            case Emblema.Pergamena:
                P(avorio, -6, -7.5, 6, -7.5, 6, 7.5, -6, 7.5); P(oro, -7, -9.6, 7, -9.6, 7, -7.2, -7, -7.2); P(oro, -7, 7.2, 7, 7.2, 7, 9.6, -7, 9.6);
                for (int i = 0; i < 5; i++) t.Linea(cx - 4.4, cy - 5 + i * 2, cx + (i == 4 ? 0 : 4.4), cy - 5 + i * 2, legno, 0.3); E(3, 4.6, 1.7, 1.7, gemma); break;
            case Emblema.Bacchetta:
                P(legno, -8.3, 9, -9, 8.3, 4.2, -5, 5, -4.2); P(oro, -5.4, 6.6, -6.6, 5.4, -5.2, 4, -4, 5.2); Stella(t, cx + 6.4, cy - 6.4, 4, 1.3, 4, oro); E(6.4, -6.4, 1.2, 1.2, gemma); break;
            case Emblema.Mantello:
                P(gemma, -3, -9, 3, -9, 6.5, -5, 8.5, 9.5, 3.5, 8, 0, 10, -3.5, 8, -8.5, 9.5, -6.5, -5); P(tinta.Scurisci(0.8), -1.4, -6, 1.4, -6, 2.8, 8.4, 0, 10, -2.8, 8.4); E(0, -7, 1.5, 1.5, oro); break;
            case Emblema.Stivali:
                P(cuoio, -8.5, -7.5, -3, -7.5, -2.8, 3, 0.4, 5.6, 0.4, 8, -8.5, 8); P(cuoio, 0.6, -8.5, 6, -8.5, 6.2, 2, 10, 5, 10, 7.6, 0.6, 7.6); P(oro, -8.8, -8.2, -2.7, -8.2, -2.7, -6, -8.8, -6); P(oro, 0.3, -9.2, 6.3, -9.2, 6.3, -7, 0.3, -7); break;
            case Emblema.Guanti:
                P(cuoio, -4.5, 9.5, -4, 2.5, -6.8, -1.5, -5.6, -3.4, -3.4, -1.2, -3.4, -8, -1.7, -8, -1.5, -3, -1, -9.8, 0.8, -9.8, 0.9, -3, 1.7, -9, 3.3, -8.6, 3, -2.6, 4.2, -6.4, 5.6, -5.8, 4.8, 2.5, 4.8, 9.5); P(oro, -5.2, 5, 5.4, 5, 5.6, 7.4, -5.4, 7.4); E(0.2, 1.4, 1.4, 1.4, gemma); break;
            case Emblema.Cintura:
                P(cuoio, -11, -2.4, 11, -2.4, 11, 2.4, -11, 2.4); P(oro, -4, -4.4, 4, -4.4, 4, 4.4, -4, 4.4); E(0, 0, 2.2, 2.2, gemma); for (int i = 0; i < 3; i++) { E(-9.5 + i * 1.9, 0, 0.4, 0.4, bordo, 0.05); E(5.7 + i * 1.9, 0, 0.4, 0.4, bordo, 0.05); } break;
            case Emblema.Corona:
                P(oro, -8.5, -5.5, -4.6, -0.5, 0, -8.5, 4.6, -0.5, 8.5, -5.5, 7, 6, -7, 6); P(oro.Scurisci(0.8), -7, 4, 7, 4, 7, 6.5, -7, 6.5); E(0, 1.6, 1.6, 1.6, gemma); E(-4.6, 2, 0.9, 0.9, gemma); E(4.6, 2, 0.9, 0.9, gemma); E(0, -9, 0.9, 0.9, gemma); break;
            case Emblema.Cappello:
                E(0, 5, 10.5, 3.2, cuoio); P(cuoio, -5.6, 4.6, -4.4, -3.5, -2.6, -7.6, 1.4, -9.4, 4.4, -7.4, 4.8, -3, 5.6, 4.6, 2.6, 6, -2.6, 6); P(oro, -5.4, 2.4, 5.4, 2.4, 5.7, 4.7, 2.7, 6, -2.7, 6, -5.7, 4.7); P(gemma, 4.4, 3.4, 5.4, -4, 8.6, -9, 8.4, -3.6, 6, 3); break;
            case Emblema.Gemma:
                P(gemma, -4.6, -8, 4.6, -8, 8.4, -3, 0, 9.5, -8.4, -3); P(Schiarisci(gemma, 0.5), -4.6, -8, 0, -3, -8.4, -3); P(Schiarisci(gemma, 0.3), 4.6, -8, 0, -3, -4.6, -8); P(Schiarisci(gemma, 0.15), 0, -3, -3.6, -3, 0, 9.5); break;
            case Emblema.Corno:
                P(avorio, 9.5, -8.5, 10.5, -2, 6.5, 0, 3, 4.5, -3, 7.8, -9.8, 7.4, -10, 6, -4.5, 4.6, -0.5, 0.5, 2, -5); E(9.6, -5.2, 1.5, 3.6, legno); P(oro, 1.2, -3, 4.9, 2, 3.5, 3.9, -0.1, 0); P(oro, -8.4, 5.4, -6.8, 5.2, -6.6, 7.8, -8.2, 7.7); break;
            case Emblema.Chiave:
                Anello(0, -6, 3.4, 1.5, oro); P(oro, -0.9, -1.8, 0.9, -1.8, 0.9, 10, -0.9, 10); P(oro, 0.9, 5, 4.6, 5, 4.6, 6.8, 0.9, 6.8); P(oro, 0.9, 8, 3.6, 8, 3.6, 10, 0.9, 10); break;
            case Emblema.Libro:
                P(avorio, -6.4, -8, 7.2, -8, 7.2, 9.4, -6.4, 9.4); P(gemma, -7.4, -9.4, 6, -9.4, 6, 8, -7.4, 8); P(oro, -7.4, -9.4, -5, -9.4, -5, 8, -7.4, 8); E(0.6, -0.8, 3, 3, oro); E(0.6, -0.8, 1.6, 1.6, tinta); break;
            case Emblema.Borsa:
                P(cuoio, -3, -5, 3, -5, 7.6, 2, 7, 8, 3.6, 10, -3.6, 10, -7, 8, -7.6, 2); P(cuoio, -4.6, -9.6, -1.5, -8.4, 0, -10, 1.5, -8.4, 4.6, -9.6, 2.6, -5, -2.6, -5); P(oro, -3.4, -5.8, 3.4, -5.8, 3.4, -4.2, -3.4, -4.2); E(0, 3, 2.2, 2.2, oro); break;
            default:
                Stella(t, cx, cy, 10.5, 3.4, 8, oro); E(0, 0, 2.6, 2.6, gemma); break;
        }
    }

    private static void Stella(ITela t, double cx, double cy, double fuori, double dentro, int punte, Colore c)
    {
        var p = new List<Punto>();
        for (int i = 0; i < punte * 2; i++)
        {
            double r = i % 2 == 1 ? dentro : i % 4 == 0 || punte < 6 ? fuori : fuori * 0.72, w = Math.PI * i / punte - Math.PI / 2;
            p.Add(new(cx + r * Math.Cos(w), cy + r * Math.Sin(w)));
        }
        t.Poligono(p, c, Colore.Hex("241B14"), 0.2);
    }

    private static void Tondo(ITela t, double x, double y, double l, double a, double r, Colore? riempi, Colore? tratto, double spessore = 0.25)
    {
        var p = new List<Punto>();
        foreach (var (cx, cy, w0) in new[] { (x + l - r, y + r, -90), (x + l - r, y + a - r, 0), (x + r, y + a - r, 90), (x + r, y + r, 180) })
            for (int i = 0; i <= 6; i++) { double w = (w0 + 15 * i) * Math.PI / 180; p.Add(new(cx + r * Math.Cos(w), cy + r * Math.Sin(w))); }
        t.Poligono(p, riempi, tratto, spessore);
    }

    // ---- Testo ------------------------------------------------------------

    // larghezze dei caratteri 32-126 di Helvetica e Helvetica-Bold (millesimi): servono precise per andare a capo senza sbordare
    private static readonly int[] Normale = { 278,278,355,556,556,889,667,191,333,333,389,584,278,333,278,278,556,556,556,556,556,556,556,556,556,556,278,278,584,584,584,556,1015,667,667,722,722,667,611,778,722,278,500,667,556,833,722,778,667,778,722,667,611,722,667,944,667,667,611,278,278,278,469,556,333,556,556,500,556,556,278,556,556,222,222,500,222,833,556,556,556,556,333,500,278,556,500,722,500,500,500,334,260,334,584 };
    private static readonly int[] Grasso = { 278,333,474,556,556,889,722,238,333,333,389,584,278,333,278,278,556,556,556,556,556,556,556,556,556,556,333,333,584,584,584,611,975,722,722,722,722,667,611,778,722,278,556,722,611,833,722,778,667,778,722,667,611,722,667,944,667,667,611,333,278,333,584,556,333,556,611,556,611,556,333,611,611,278,278,556,278,889,611,611,611,611,389,556,333,611,556,778,556,556,500,389,280,389,584 };

    public static double Misura(string s, double d, bool grassetto)
    {
        double w = 0;
        foreach (var x in s.Normalize(System.Text.NormalizationForm.FormD))
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(x) == System.Globalization.UnicodeCategory.NonSpacingMark) continue;
            w += x is >= ' ' and <= '~' ? (grassetto ? Grasso : Normale)[x - 32] : x is '…' or '—' ? 1000 : x is '·' ? 278 : x is '’' or '‘' ? 240 : 556;
        }
        return w * d / 1000;
    }

    private static void Scrivi(ITela t, double x, double y, string s, double d, Colore c, bool grassetto) => t.Testo(x, y, s, d, c, Allinea.Sinistra, grassetto);

    private static string Taglia(string s, double d, double l, bool grassetto)
    {
        if (Misura(s, d, grassetto) <= l) return s;
        while (s.Length > 1 && Misura(s + "…", d, grassetto) > l) s = s[..^1];
        return s.TrimEnd() + "…";
    }

    private static IEnumerable<string> ACapo(string testo, double d, double l, bool grassetto)
    {
        var riga = "";
        foreach (var parola in testo.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var prova = riga.Length == 0 ? parola : riga + " " + parola;
            if (riga.Length > 0 && Misura(prova, d, grassetto) > l) { yield return riga; riga = Taglia(parola, d, l, grassetto); }
            else riga = riga.Length == 0 ? Taglia(parola, d, l, grassetto) : prova;
        }
        if (riga.Length > 0) yield return riga;
    }

    private static string Maiuscola(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];
}
