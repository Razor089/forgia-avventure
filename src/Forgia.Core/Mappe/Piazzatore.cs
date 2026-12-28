using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

/// <summary>
/// Trova il posto agli arredi automatici: rispetta la posizione detta nella descrizione, lascia respiro attorno ai mobili
/// e non chiude mai il passaggio tra le uscite.
/// </summary>
internal sealed class Piazzatore
{
    private readonly Pianta _p;
    private readonly bool[,] _occupato;   // dove non si può mettere altro
    private readonly bool[,] _pieno;      // dove non si cammina
    private readonly List<(int X, int Y)> _ingressi;
    private readonly Random _rnd;
    private readonly int L, A;

    public Piazzatore(Pianta p, bool[,] occupato, Random rnd)
    {
        _p = p; _occupato = occupato; _rnd = rnd;
        L = p.Larghezza; A = p.Altezza;
        _pieno = new bool[L, A];
        _ingressi = p.Aperture.Where(a => a.Lato != null).Select(p.Ingresso).ToList();
    }

    private static bool SiCammina(TipoArredo t) => t is TipoArredo.Tappeto or TipoArredo.Ossa or TipoArredo.Ragnatela or TipoArredo.Scale or TipoArredo.Botola or TipoArredo.Nicchia;

    private readonly record struct Posto(int X, int Y, int L, int A, double Peso);

    /// <summary>Mette l'arredo nel posto migliore e lo aggiunge alla pianta; falso se non c'è spazio.</summary>
    public bool Metti(Arredo a, Collocazione dove, Direzione? verso = null)
    {
        if (dove == Collocazione.Sotto)
        {
            a.Larghezza = Math.Min(a.Larghezza, Math.Max(1, L - 2)); a.Altezza = Math.Min(a.Altezza, Math.Max(1, A - 2));
            a.X = (L - a.Larghezza) / 2; a.Y = (A - a.Altezza) / 2;
            _p.Arredi.Add(a);
            return true;
        }
        // se il posto chiesto è pieno si ripiega: stessa zona senza direzione, poi una parete, poi dove capita
        foreach (var (d, v) in new[] { (dove, verso), (dove, null), (Collocazione.Parete, null), (Collocazione.Sparso, null) })
            foreach (var c in Candidati(a, d, v).OrderByDescending(c => c.Peso))
            {
                if (!SiCammina(a.Tipo) && Ostruisce(c)) continue;
                (a.X, a.Y, a.Larghezza, a.Altezza) = (c.X, c.Y, c.L, c.A);
                _p.Arredi.Add(a);
                Pianta.Segna(_occupato, c.X, c.Y, c.L, c.A);
                if (!SiCammina(a.Tipo)) Pianta.Segna(_pieno, c.X, c.Y, c.L, c.A);
                return true;
            }
        return false;
    }

    private List<Posto> Candidati(Arredo a, Collocazione dove, Direzione? verso)
    {
        var lista = new List<Posto>();
        void Prova(int x, int y, int l, int al, double peso) { if (Pianta.Libero(_occupato, x, y, l, al)) lista.Add(new(x, y, l, al, peso)); }
        int lo = Math.Max(a.Larghezza, a.Altezza), co = Math.Min(a.Larghezza, a.Altezza);
        var uguali = _p.Arredi.Where(o => o.Tipo == a.Tipo && o.Nome == a.Nome).ToList();

        // lungo un muro; gli arredi uguali si mettono in fila, con un quadretto in mezzo se sono letti, nicchie, statue…
        void LungoMuro(Lato lato, Func<int, int, double> peso)
        {
            bool orizz = lato is Lato.Nord or Lato.Sud;
            int stacco = a.Tipo is TipoArredo.Libreria or TipoArredo.Cassa or TipoArredo.Rastrelliera ? 0 : 1;
            // i letti stanno con la testata al muro
            bool testata = a.Tipo is TipoArredo.Letto or TipoArredo.Branda or TipoArredo.Bara;
            var (l, al) = orizz != testata ? (lo, co) : (co, lo);
            int passi = orizz ? L - l : A - al;
            for (int i = 0; i <= passi; i++)
            {
                int x = orizz ? i : lato == Lato.Ovest ? 0 : L - l, y = orizz ? (lato == Lato.Nord ? 0 : A - al) : i;
                int lungo = orizz ? l : al;
                double w = peso(i, lungo);
                if (uguali.Any(o => orizz ? o.Y == y && Math.Abs(o.X - x) == lungo + stacco : o.X == x && Math.Abs(o.Y - y) == lungo + stacco)) w += 1.5;
                Prova(x, y, l, al, w);
            }
        }

        switch (dove)
        {
            case Collocazione.Centro:
                for (int x = 0; x + a.Larghezza <= L; x++)
                    for (int y = 0; y + a.Altezza <= A; y++)
                    {
                        // niente arredi centrali attaccati al muro, se la stanza lo permette
                        if (L >= 5 && A >= 5 && (x < 1 || y < 1 || x + a.Larghezza > L - 1 || y + a.Altezza > A - 1)) continue;
                        double d = Math.Abs(x + a.Larghezza / 2.0 - L / 2.0) + Math.Abs(y + a.Altezza / 2.0 - A / 2.0);
                        Prova(x, y, a.Larghezza, a.Altezza, -d - (Tocca(x, y, a.Larghezza, a.Altezza) ? 3 : 0));
                    }
                break;
            case Collocazione.Parete:
                foreach (var lato in Muri(verso)) LungoMuro(lato, (_, _) => _rnd.NextDouble());
                break;
            case Collocazione.Fondo:
                {
                    var ingresso = _p.Aperture.FirstOrDefault(x => x.Lato != null);
                    var fondo = ingresso?.Lato switch { Lato.Nord => Lato.Sud, Lato.Ovest => Lato.Est, Lato.Est => Lato.Ovest, _ => Lato.Nord };
                    int mezzo = fondo is Lato.Nord or Lato.Sud ? L : A;
                    LungoMuro(fondo, (i, lungo) => -Math.Abs(i + lungo / 2.0 - mezzo / 2.0));
                    break;
                }
            case Collocazione.Angolo:
                {
                    var angoli = new[] { (Direzione.NordOvest, 0, 0), (Direzione.NordEst, L - a.Larghezza, 0), (Direzione.SudOvest, 0, A - a.Altezza), (Direzione.SudEst, L - a.Larghezza, A - a.Altezza) };
                    foreach (var (d, x, y) in angoli)
                        if (verso == null || Verso(verso.Value).All(Verso(d).Contains)) Prova(x, y, a.Larghezza, a.Altezza, _rnd.NextDouble());
                    break;
                }
            case Collocazione.Accanto:
                {
                    // sedie e panche attorno ai tavoli, inginocchiatoi davanti all'altare
                    var centri = _p.Arredi.Where(o => o.Tipo == TipoArredo.Tavolo).ToList();
                    if (centri.Count == 0) centri = _p.Arredi.Where(o => o.Tipo == TipoArredo.Altare).ToList();
                    foreach (var t in centri)
                    {
                        double w = _rnd.NextDouble() - uguali.Count(o => Pianta.Vicini(o, t)) * 0.5;
                        for (int x = t.X; x + lo <= t.X + Math.Max(t.Larghezza, lo); x++) { Prova(x, t.Y - co, lo, co, w + (t.Larghezza >= t.Altezza ? 1 : 0) + _rnd.NextDouble()); Prova(x, t.Y + t.Altezza, lo, co, w + (t.Larghezza >= t.Altezza ? 1 : 0) + _rnd.NextDouble()); }
                        for (int y = t.Y; y + lo <= t.Y + Math.Max(t.Altezza, lo); y++) { Prova(t.X - co, y, co, lo, w + (t.Altezza > t.Larghezza ? 1 : 0) + _rnd.NextDouble()); Prova(t.X + t.Larghezza, y, co, lo, w + (t.Altezza > t.Larghezza ? 1 : 0) + _rnd.NextDouble()); }
                    }
                    break;
                }
            case Collocazione.Ingresso:
                for (int x = 0; x + a.Larghezza <= L; x++)
                    for (int y = 0; y + a.Altezza <= A; y++)
                    {
                        bool muro = x == 0 || y == 0 || x + a.Larghezza == L || y + a.Altezza == A;
                        double d = _ingressi.Count == 0 ? 0 : _ingressi.Min(i => Math.Abs(i.X - (x + (a.Larghezza - 1) / 2.0)) + Math.Abs(i.Y - (y + (a.Altezza - 1) / 2.0)));
                        Prova(x, y, a.Larghezza, a.Altezza, -d + (muro ? 0.5 : 0) + _rnd.NextDouble() * 0.2);
                    }
                break;
            default:
                for (int x = 0; x + a.Larghezza <= L; x++)
                    for (int y = 0; y + a.Altezza <= A; y++)
                        Prova(x, y, a.Larghezza, a.Altezza, _rnd.NextDouble() - (Tocca(x, y, a.Larghezza, a.Altezza) ? 0.6 : 0));
                break;
        }
        return lista;
    }

    private static Lato[] Verso(Direzione d) => d switch
    {
        Direzione.Nord => new[] { Lato.Nord }, Direzione.Sud => new[] { Lato.Sud }, Direzione.Est => new[] { Lato.Est }, Direzione.Ovest => new[] { Lato.Ovest },
        Direzione.NordEst => new[] { Lato.Nord, Lato.Est }, Direzione.NordOvest => new[] { Lato.Nord, Lato.Ovest },
        Direzione.SudEst => new[] { Lato.Sud, Lato.Est }, Direzione.SudOvest => new[] { Lato.Sud, Lato.Ovest }, _ => Array.Empty<Lato>()
    };

    private static Lato[] Muri(Direzione? verso) => verso is { } d && Verso(d).Length > 0 ? Verso(d) : new[] { Lato.Nord, Lato.Sud, Lato.Est, Lato.Ovest };

    private bool Tocca(int x, int y, int l, int a)
    {
        for (int i = Math.Max(0, x - 1); i < Math.Min(L, x + l + 1); i++)
            for (int j = Math.Max(0, y - 1); j < Math.Min(A, y + a + 1); j++)
                if (_pieno[i, j]) return true;
        return false;
    }

    /// <summary>Con questo arredo qualche uscita resterebbe irraggiungibile, o un pezzo di stanza chiuso?</summary>
    private bool Ostruisce(Posto c)
    {
        bool Muro(int x, int y) => _pieno[x, y] || x >= c.X && x < c.X + c.L && y >= c.Y && y < c.Y + c.A;
        int liberi = 0; (int X, int Y) partenza = (-1, -1);
        for (int x = 0; x < L; x++)
            for (int y = 0; y < A; y++)
                if (!Muro(x, y)) { liberi++; if (partenza.X < 0) partenza = (x, y); }
        if (liberi == 0) return true;
        if (_ingressi.Count > 0) partenza = _ingressi[0];
        if (Muro(partenza.X, partenza.Y)) return true;
        var visti = new bool[L, A];
        var coda = new Queue<(int X, int Y)>();
        coda.Enqueue(partenza); visti[partenza.X, partenza.Y] = true;
        int raggiunti = 0;
        while (coda.Count > 0)
        {
            var (x, y) = coda.Dequeue();
            raggiunti++;
            foreach (var (nx, ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                if (nx >= 0 && ny >= 0 && nx < L && ny < A && !visti[nx, ny] && !Muro(nx, ny)) { visti[nx, ny] = true; coda.Enqueue((nx, ny)); }
        }
        return _ingressi.Any(i => !visti[i.X, i.Y]) || raggiunti < liberi * 0.9;
    }

    /// <summary>Colonne e simili: in due file simmetriche lungo il lato lungo.</summary>
    public void File(VoceArredo voce, int quanti)
    {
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
                if (!Pianta.Libero(_occupato, x, y, 1, 1) || Ostruisce(new(x, y, 1, 1, 0))) continue;
                var a = voce.Crea(i == 0 && r == r1);
                a.X = x; a.Y = y;
                _p.Arredi.Add(a);
                Pianta.Segna(_occupato, x, y, 1, 1);
                Pianta.Segna(_pieno, x, y, 1, 1);
            }
        }
    }
}
