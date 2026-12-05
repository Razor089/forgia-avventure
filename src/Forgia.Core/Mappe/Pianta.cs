using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

public enum Lato { Nord, Sud, Est, Ovest }

/// <summary>Un'uscita disegnata sul muro (o, per su/giù, una scala dentro la stanza).</summary>
public sealed record Apertura(Direzione Direzione, Lato? Lato, int Posizione, bool Porta, bool Chiusa, string Destinazione);

/// <summary>Segnalino numerato di un mostro (rosso) o di un oggetto (oro) sulla mappa del master.</summary>
public sealed record Segnalino(string Sigla, string Descrizione, int X, int Y, bool Mostro);

/// <summary>La pianta di una stanza pronta da disegnare: dimensioni, uscite, arredi e segnalini.</summary>
public sealed class Pianta
{
    public string Titolo { get; init; } = "";
    public int Larghezza { get; init; }
    public int Altezza { get; init; }
    public Ambiente Ambiente { get; init; }
    public bool Buia { get; init; }
    public int Seme { get; init; }
    public List<Apertura> Aperture { get; } = new();
    public List<Arredo> Arredi { get; } = new();
    public List<Segnalino> Segnalini { get; } = new();
    /// <summary>Uscite protette da trappole (per il master).</summary>
    public List<Direzione> Trappole { get; } = new();

    /// <summary>Quadretto davanti all'apertura, all'interno della stanza.</summary>
    public (int X, int Y) Ingresso(Apertura a) => a.Lato switch
    {
        Lato.Nord => (a.Posizione, 0),
        Lato.Sud => (a.Posizione, Altezza - 1),
        Lato.Ovest => (0, a.Posizione),
        Lato.Est => (Larghezza - 1, a.Posizione),
        _ => (-1, -1)
    };

    // ==================================================================
    //  Costruzione
    // ==================================================================

    /// <summary>
    /// Costruisce la pianta di una stanza. Usa gli arredi messi a mano se ci sono,
    /// altrimenti li ricava dalla descrizione e dagli elementi di scena.
    /// </summary>
    public static Pianta Da(Avventura avv, Stanza s, bool conSegnalini = true)
    {
        var uscite = avv.UsciteDi(s).Select(c => (Dir: Avventura.DirezioneDa(c, s), Coll: c)).ToList();
        var amb = s.Ambiente != Ambiente.Automatico ? s.Ambiente : Riconoscitore.Ambiente(s.Nome, s.Descrizione);
        bool verticali = uscite.Any(u => u.Dir is Direzione.Nord or Direzione.Sud) && !uscite.Any(u => u.Dir is Direzione.Est or Direzione.Ovest);
        var (lAuto, aAuto) = Riconoscitore.Dimensioni(s.Nome, s.Descrizione, amb, verticali);
        int seme = Seme32(s.Id);

        var auto = s.Arredi.Count == 0 ? ArrediAutomatici(s) : null;
        if (auto != null)
        {
            // stanza abbastanza grande per ciò che contiene
            int area = auto.Sum(x => x.Voce.L * x.Voce.A * x.Quanti) + s.Contenuto.OfType<Mostro>().Count();
            while (lAuto * aAuto < area * 3 && lAuto < 20) { lAuto += 2; aAuto += 1; }
        }
        int L = s.LarghezzaMappa > 0 ? s.LarghezzaMappa : lAuto;
        int A = s.AltezzaMappa > 0 ? s.AltezzaMappa : aAuto;
        L = Math.Max(L, 3); A = Math.Max(A, 3);

        var p = new Pianta { Titolo = s.Nome, Larghezza = L, Altezza = A, Ambiente = amb, Buia = s.Buia, Seme = seme };
        var occupato = new bool[L, A];

        foreach (var (dir, c) in uscite)
        {
            var dest = avv.TrovaStanza(Avventura.AltroCapo(c, s))?.Nome ?? "";
            var (lato, pos) = PosizioneUscita(dir, L, A);
            var ap = new Apertura(dir, lato, pos, c.Porta != null, c.Porta?.ChiusaAChiave == true, dest);
            p.Aperture.Add(ap);
            if (lato != null)
            {
                var (ix, iy) = p.Ingresso(ap);
                Segna(occupato, ix, iy, 1, 1);
                // passaggio libero davanti alla porta
                var (dx, dy) = lato switch { Lato.Nord => (0, 1), Lato.Sud => (0, -1), Lato.Ovest => (1, 0), _ => (-1, 0) };
                Segna(occupato, ix + dx, iy + dy, 1, 1);
            }
        }

        // Scale per su/giù
        var rnd = new Random(seme);
        foreach (var ap in p.Aperture.Where(a => a.Lato == null))
        {
            var scala = new Arredo { Tipo = TipoArredo.Scale, Larghezza = 1, Altezza = 2, Etichetta = (ap.Direzione == Direzione.Su ? "su: " : "giù: ") + ap.Destinazione };
            if (Piazza(scala, Collocazione.Angolo, occupato, rnd)) p.Arredi.Add(scala);
        }

        if (auto == null)
        {
            foreach (var a in s.Arredi) { p.Arredi.Add(a.Copia()); if (a.Tipo != TipoArredo.Tappeto) Segna(occupato, a.X, a.Y, a.Larghezza, a.Altezza); }
        }
        else
        {
            foreach (var (voce, quanti) in auto.OrderBy(x => Ordine(x.Voce.Dove)))
            {
                if (voce.Dove == Collocazione.File) { PiazzaFile(p, voce, quanti, occupato); continue; }
                for (int i = 0; i < quanti; i++)
                {
                    var a = new Arredo { Tipo = voce.Tipo, Larghezza = voce.L, Altezza = voce.A };
                    if (Piazza(a, voce.Dove, occupato, rnd)) p.Arredi.Add(a);
                }
            }
        }

        // Segnalini: mostri lontano dagli ingressi, oggetti sparsi
        if (conSegnalini)
        {
            var ingressi = p.Aperture.Where(a => a.Lato != null).Select(p.Ingresso).ToList();
            int n = 1; char lettera = 'A';
            foreach (var e in s.Contenuto)
            {
                if (e is Trappola t) { p.Trappole.Add(t.Direzione); continue; }
                if (e is Oggetto { Tipo: TipoOggetto.Scenario }) continue;
                if (e is Oggetto { Tipo: TipoOggetto.Forziere } && auto != null) continue; // già disegnato come arredo
                bool mostro = e is Mostro;
                var (x, y) = PostoLibero(occupato, ingressi, lontano: mostro, rnd);
                if (x < 0) continue;
                occupato[x, y] = true;
                var sigla = mostro ? (n++).ToString() : (lettera++).ToString();
                var descr = e is Mostro m ? $"{m.Nome} (PF {m.PuntiFerita}, CA {m.ClasseArmatura}{(m.Comportamento != Comportamento.Ostile ? ", " + m.Comportamento.ToString().ToLowerInvariant() : "")})" : e.Nome;
                p.Segnalini.Add(new Segnalino(sigla, descr, x, y, mostro));
            }
        }
        return p;
    }

    /// <summary>Arredi ricavati da descrizione, nomi degli elementi di scena e forzieri.</summary>
    public static List<(VoceArredo Voce, int Quanti)> ArrediAutomatici(Stanza s)
    {
        var testo = s.Descrizione + " . " + string.Join(" . ", s.Contenuto.OfType<Oggetto>().Where(o => o.Tipo == TipoOggetto.Scenario).Select(o => o.Nome));
        var lista = Riconoscitore.Arredi(testo);
        int forzieri = s.Contenuto.OfType<Oggetto>().Count(o => o.Tipo == TipoOggetto.Forziere);
        if (forzieri > 0)
        {
            lista.RemoveAll(x => x.Voce.Tipo == TipoArredo.Forziere);
            lista.Add((new VoceArredo(TipoArredo.Forziere, 1, 1, Collocazione.Parete), forzieri));
        }
        return lista;
    }

    /// <summary>Genera gli arredi automatici e li restituisce come arredi modificabili.</summary>
    public static List<Arredo> GeneraArredi(Avventura avv, Stanza s)
    {
        var copia = new Stanza { Id = s.Id, Nome = s.Nome, Descrizione = s.Descrizione, Ambiente = s.Ambiente,
                                 LarghezzaMappa = s.LarghezzaMappa, AltezzaMappa = s.AltezzaMappa, Contenuto = s.Contenuto };
        var p = Da(avv, copia, conSegnalini: false);
        return p.Arredi.Where(a => !(a.Tipo == TipoArredo.Scale && a.Etichetta.Contains(':'))).ToList();
    }

    private static int Ordine(Collocazione c) => c switch
    {
        Collocazione.Sotto => 0, Collocazione.Centro => 1, Collocazione.File => 2, Collocazione.Parete => 3, Collocazione.Angolo => 4, _ => 5
    };

    private static (Lato?, int) PosizioneUscita(Direzione d, int L, int A) => d switch
    {
        Direzione.Nord => (Lato.Nord, (L - 1) / 2),
        Direzione.Sud => (Lato.Sud, (L - 1) / 2),
        Direzione.Est => (Lato.Est, (A - 1) / 2),
        Direzione.Ovest => (Lato.Ovest, (A - 1) / 2),
        Direzione.NordEst => (Lato.Nord, L - 2),
        Direzione.NordOvest => (Lato.Nord, 1),
        Direzione.SudEst => (Lato.Sud, L - 2),
        Direzione.SudOvest => (Lato.Sud, 1),
        _ => (null, 0)
    };

    private static void Segna(bool[,] o, int x, int y, int l, int a)
    {
        for (int i = x; i < x + l; i++)
            for (int j = y; j < y + a; j++)
                if (i >= 0 && j >= 0 && i < o.GetLength(0) && j < o.GetLength(1)) o[i, j] = true;
    }

    private static bool Libero(bool[,] o, int x, int y, int l, int a)
    {
        if (x < 0 || y < 0 || x + l > o.GetLength(0) || y + a > o.GetLength(1)) return false;
        for (int i = x; i < x + l; i++)
            for (int j = y; j < y + a; j++)
                if (o[i, j]) return false;
        return true;
    }

    private static bool Piazza(Arredo a, Collocazione dove, bool[,] occ, Random rnd)
    {
        int L = occ.GetLength(0), A = occ.GetLength(1);
        if (dove == Collocazione.Sotto)
        {
            a.Larghezza = Math.Min(a.Larghezza, Math.Max(1, L - 2)); a.Altezza = Math.Min(a.Altezza, Math.Max(1, A - 2));
            a.X = (L - a.Larghezza) / 2; a.Y = (A - a.Altezza) / 2;
            return true;
        }
        var candidati = new List<(int X, int Y, int L, int A, double Peso)>();
        void Prova(int x, int y, int l, int al, double peso) { if (Libero(occ, x, y, l, al)) candidati.Add((x, y, l, al, peso)); }

        double cx = L / 2.0, cy = A / 2.0;
        switch (dove)
        {
            case Collocazione.Centro:
                for (int x = 0; x < L; x++)
                    for (int y = 0; y < A; y++)
                    {
                        // niente arredi centrali attaccati al muro, se la stanza lo permette
                        bool margine = (x >= 1 && y >= 1 && x + a.Larghezza <= L - 1 && y + a.Altezza <= A - 1) || L < 5 || A < 5;
                        if (!margine) continue;
                        double d = Math.Abs(x + a.Larghezza / 2.0 - cx) + Math.Abs(y + a.Altezza / 2.0 - cy);
                        Prova(x, y, a.Larghezza, a.Altezza, -d);
                    }
                break;
            case Collocazione.Parete:
                {
                    int lo = Math.Max(a.Larghezza, a.Altezza), co = Math.Min(a.Larghezza, a.Altezza);
                    for (int x = 0; x + lo <= L; x++) { Prova(x, 0, lo, co, rnd.NextDouble()); Prova(x, A - co, lo, co, rnd.NextDouble()); }
                    for (int y = 0; y + lo <= A; y++) { Prova(0, y, co, lo, rnd.NextDouble()); Prova(L - co, y, co, lo, rnd.NextDouble()); }
                    break;
                }
            case Collocazione.Angolo:
                Prova(0, 0, a.Larghezza, a.Altezza, 4); Prova(L - a.Larghezza, 0, a.Larghezza, a.Altezza, 3);
                Prova(0, A - a.Altezza, a.Larghezza, a.Altezza, 2); Prova(L - a.Larghezza, A - a.Altezza, a.Larghezza, a.Altezza, 1);
                if (candidati.Count == 0) goto case Collocazione.Parete;
                break;
            default:
                for (int x = 0; x < L; x++)
                    for (int y = 0; y < A; y++)
                        Prova(x, y, a.Larghezza, a.Altezza, rnd.NextDouble());
                break;
        }
        if (candidati.Count == 0) return false;
        double max = candidati.Max(c => c.Peso);
        var scelto = dove == Collocazione.Centro ? candidati.First(c => c.Peso == max) : candidati.OrderByDescending(c => c.Peso).First();
        a.X = scelto.X; a.Y = scelto.Y; a.Larghezza = scelto.L; a.Altezza = scelto.A;
        Segna(occ, a.X, a.Y, a.Larghezza, a.Altezza);
        // un quadretto di respiro attorno agli arredi grandi
        return true;
    }

    /// <summary>Colonne e simili: in due file simmetriche lungo il lato lungo.</summary>
    private static void PiazzaFile(Pianta p, VoceArredo voce, int quanti, bool[,] occ)
    {
        int L = p.Larghezza, A = p.Altezza;
        bool orizzontale = L >= A;
        int lungo = orizzontale ? L : A, corto = orizzontale ? A : L;
        int perFila = Math.Max(1, (quanti + 1) / 2);
        int r1 = corto >= 5 ? 1 : 0, r2 = corto - 1 - r1;
        for (int i = 0; i < perFila; i++)
        {
            int pos = (int)Math.Round((i + 1) * lungo / (double)(perFila + 1)) - 1;
            foreach (var r in quanti - i * 2 >= 2 || i < quanti / 2 ? new[] { r1, r2 } : new[] { r1 })
            {
                int x = orizzontale ? pos : r, y = orizzontale ? r : pos;
                if (!Libero(occ, x, y, 1, 1)) continue;
                p.Arredi.Add(new Arredo { Tipo = voce.Tipo, X = x, Y = y });
                Segna(occ, x, y, 1, 1);
            }
        }
    }

    private static (int, int) PostoLibero(bool[,] occ, List<(int X, int Y)> ingressi, bool lontano, Random rnd)
    {
        int L = occ.GetLength(0), A = occ.GetLength(1);
        (int, int) migliore = (-1, -1); double best = double.MinValue;
        for (int x = 0; x < L; x++)
            for (int y = 0; y < A; y++)
            {
                if (occ[x, y]) continue;
                double d = ingressi.Count == 0 ? Math.Abs(x - L / 2.0) + Math.Abs(y - A / 2.0) : ingressi.Min(i => Math.Abs(i.X - x) + Math.Abs(i.Y - y));
                // i mostri stanno lontano dagli ingressi ma non schiacciati nell'angolo
                double peso = lontano ? Math.Min(d, (L + A) / 2.5) + rnd.NextDouble() * 1.5 : rnd.NextDouble() * 3 + (d > 1 ? 1 : 0);
                // evita di attaccare i segnalini tra loro
                if (x > 0 && occ[x - 1, y]) peso -= 0.3;
                if (peso > best) { best = peso; migliore = (x, y); }
            }
        return migliore;
    }

    private static int Seme32(string s)
    {
        unchecked
        {
            int h = 17;
            foreach (var c in s) h = h * 31 + c;
            return h;
        }
    }
}
