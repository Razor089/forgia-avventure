using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

public enum Lato { Nord, Sud, Est, Ovest }

/// <summary>Un'uscita disegnata sul muro (o, per su/giù, una scala dentro la stanza).</summary>
public sealed record Apertura(Direzione Direzione, Lato? Lato, int Posizione, bool Porta, bool Chiusa, string Destinazione);

/// <summary>Segnalino numerato di un mostro (rosso) o di un oggetto (oro) sulla mappa del master.</summary>
public sealed record Segnalino(string Sigla, string Descrizione, int X, int Y, bool Mostro, Entita Elemento);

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

        var auto = s.Arredi.Count == 0 ? ArrediAutomatici(s, amb, uscite.Select(u => u.Dir).ToList()) : null;
        if (auto != null)
        {
            // stanza abbastanza grande per ciò che contiene
            int area = auto.Sum(x => x.Voce.L * x.Voce.A * x.Quanti) + s.Contenuto.OfType<Mostro>().Count();
            while (lAuto * aAuto < area * 3 && lAuto < 20) { lAuto += 2; aAuto += 1; }
        }
        else
        {
            // arredi sistemati a mano: la stanza automatica li contiene sempre tutti
            lAuto = Math.Max(lAuto, s.Arredi.Max(a => a.X + a.Larghezza));
            aAuto = Math.Max(aAuto, s.Arredi.Max(a => a.Y + a.Altezza));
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
        var piazzatore = new Piazzatore(p, occupato, rnd);
        foreach (var ap in p.Aperture.Where(a => a.Lato == null))
        {
            var scala = new Arredo { Tipo = TipoArredo.Scale, Larghezza = 1, Altezza = 2, Etichetta = (ap.Direzione == Direzione.Su ? "su: " : "giù: ") + ap.Destinazione };
            piazzatore.Metti(scala, Collocazione.Angolo);
        }

        if (auto == null)
        {
            foreach (var a in s.Arredi) { p.Arredi.Add(a.Copia()); if (a.Tipo != TipoArredo.Tappeto) Segna(occupato, a.X, a.Y, a.Larghezza, a.Altezza); }
        }
        else
        {
            foreach (var (voce, quanti) in auto.OrderBy(x => Ordine(x.Voce.Dove)))
            {
                if (voce.Dove == Collocazione.File) { piazzatore.File(voce, quanti); continue; }
                for (int i = 0; i < quanti; i++) piazzatore.Metti(voce.Crea(i == 0), voce.Dove, voce.Verso);
            }
        }

        // Segnalini: mostri lontano dagli ingressi, oggetti sparsi
        if (conSegnalini)
        {
            var ingressi = p.Aperture.Where(a => a.Lato != null).Select(p.Ingresso).ToList();
            int n = 1; char lettera = 'A';
            foreach (var e in s.Contenuto) if (PostoFisso(e, L, A) is { } f) occupato[f.X, f.Y] = true;
            foreach (var e in s.Contenuto)
            {
                if (e is Trappola t) { p.Trappole.Add(t.Direzione); continue; }
                if (e is Oggetto { Tipo: TipoOggetto.Scenario }) continue;
                if (e is Oggetto { Tipo: TipoOggetto.Forziere } && auto != null) continue; // già disegnato come arredo
                bool mostro = e is Mostro;
                // ognuno ha il suo caso: spostarne o aggiungerne uno non rimescola gli altri
                var (x, y) = PostoFisso(e, L, A) ?? PostoLibero(occupato, ingressi, lontano: mostro, new Random(seme ^ Seme32(e.Id)));
                if (x < 0) continue;
                occupato[x, y] = true;
                var sigla = mostro ? (n++).ToString() : (lettera++).ToString();
                var descr = e is Mostro m ? $"{m.Nome} (PF {m.PuntiFerita}, CA {m.ClasseArmatura}{(m.Comportamento != Comportamento.Ostile ? ", " + m.Comportamento.ToString().ToLowerInvariant() : "")})" : e.Nome;
                p.Segnalini.Add(new Segnalino(sigla, descr, x, y, mostro, e));
            }
        }
        return p;
    }

    /// <summary>Il quadretto scelto trascinando il segnalino, se c'è.</summary>
    private static (int X, int Y)? PostoFisso(Entita e, int L, int A) =>
        e.MappaX is { } x && e.MappaY is { } y ? (Math.Clamp(x, 0, L - 1), Math.Clamp(y, 0, A - 1)) : null;

    /// <summary>Arredi ricavati da descrizione, nomi degli elementi di scena e forzieri.</summary>
    public static List<(VoceArredo Voce, int Quanti)> ArrediAutomatici(Stanza s, Ambiente amb, IReadOnlyCollection<Direzione> uscite)
    {
        var testo = s.Descrizione + " . " + string.Join(" . ", s.Contenuto.OfType<Oggetto>().Where(o => o.Tipo == TipoOggetto.Scenario).Select(o => o.Nome));
        var lista = Riconoscitore.Arredi(testo);
        // le uscite su e giù hanno già la loro scala
        if (uscite.Any(d => d is Direzione.Su or Direzione.Giu)) lista.RemoveAll(x => x.Voce.Tipo is TipoArredo.Scale or TipoArredo.Botola);
        for (int i = 0; i < lista.Count; i++)
        {
            var (v, q) = lista[i];
            // al chiuso il fuoco sta in un camino; in un luogo sacro l'altare sta in fondo
            if (v.Tipo == TipoArredo.Falò && amb is Ambiente.Pietra or Ambiente.Legno && !v.Indicata && Riconoscitore.AlChiuso(s.Nome, s.Descrizione))
                lista[i] = (new VoceArredo(TipoArredo.Camino, 2, 1, Collocazione.Parete, 1), q);
            if (v.Tipo == TipoArredo.Altare && !v.Indicata && Riconoscitore.Sacro(s.Nome, s.Descrizione))
                lista[i] = (v with { Dove = Collocazione.Fondo }, q);
        }
        if (lista.Count(x => x.Voce.Tipo == TipoArredo.Camino) is > 1) lista.Remove(lista.Last(x => x.Voce.Tipo == TipoArredo.Camino));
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

    /// <summary>Sposta l'arredo quanto basta perché stia dentro la stanza (e lo accorcia se è più grande).</summary>
    public static void TieniDentro(Arredo a, Pianta p)
    {
        a.Larghezza = Math.Min(a.Larghezza, p.Larghezza);
        a.Altezza = Math.Min(a.Altezza, p.Altezza);
        a.X = Math.Clamp(a.X, 0, p.Larghezza - a.Larghezza);
        a.Y = Math.Clamp(a.Y, 0, p.Altezza - a.Altezza);
    }

    private static int Ordine(Collocazione c) => c switch
    {
        Collocazione.Sotto => 0, Collocazione.Fondo => 1, Collocazione.Centro => 2, Collocazione.File => 3, Collocazione.Accanto => 4,
        Collocazione.Ingresso => 5, Collocazione.Angolo => 6, Collocazione.Parete => 7, _ => 8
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

    internal static bool Vicini(Arredo a, Arredo b) =>
        a.X <= b.X + b.Larghezza && b.X <= a.X + a.Larghezza && a.Y <= b.Y + b.Altezza && b.Y <= a.Y + a.Altezza;

    internal static void Segna(bool[,] o, int x, int y, int l, int a)
    {
        for (int i = x; i < x + l; i++)
            for (int j = y; j < y + a; j++)
                if (i >= 0 && j >= 0 && i < o.GetLength(0) && j < o.GetLength(1)) o[i, j] = true;
    }

    internal static bool Libero(bool[,] o, int x, int y, int l, int a)
    {
        if (x < 0 || y < 0 || x + l > o.GetLength(0) || y + a > o.GetLength(1)) return false;
        for (int i = x; i < x + l; i++)
            for (int j = y; j < y + a; j++)
                if (o[i, j]) return false;
        return true;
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
