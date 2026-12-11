using System.Text;

/// <summary>
/// Interprete Glulx minimo per le verifiche: gioca un'avventura compilata senza programmi esterni.
/// Implementa solo ciò che usano i giochi di Forgia (niente salvataggi su file, grafica o suoni);
/// della finestra di stato non restituisce il testo. Il caso è deterministico: stesso seme, stessa partita.
/// </summary>
sealed class InterpreteGlulx
{
    sealed class Quadro
    {
        public int Pc, Sp, RitTipo, RitInd;
        public int[] Loc = [], Pila = new int[32];
        public Quadro Copia() => new() { Pc = Pc, Sp = Sp, RitTipo = RitTipo, RitInd = RitInd, Loc = (int[])Loc.Clone(), Pila = (int[])Pila.Clone() };
        public void Metti(int v) { if (Sp == Pila.Length) Array.Resize(ref Pila, Sp * 2); Pila[Sp++] = v; }
        public int Togli() => Sp > 0 ? Pila[--Sp] : throw new InvalidOperationException("pila vuota");
    }
    sealed record Presa(int Profondita, int Sp, int Tipo, int Ind, int Pc);
    sealed record Annulla(byte[] Mem, List<Quadro> Quadri, int Tipo, int Ind);
    sealed class FineGioco : Exception { }

    byte[] _mem;
    List<Quadro> _q = new();
    readonly List<Presa> _prese = new();
    readonly Stack<Annulla> _annulla = new();
    readonly int _finePila;
    int _tabella, _ioModo, _ioRoutine;
    uint _seme;
    readonly StringBuilder _uscita = new();

    // Glk: finestre 1, 2… con flussi 1001, 1002…; flussi in memoria da 5000
    int _finestre, _principale, _flusso, _prossimoMem = 5000;
    readonly Dictionary<int, (int Buf, int Max, int Scritti)> _mems = new();
    bool _attesa; int _evento, _attesaTipo, _bufIngresso, _maxIngresso, _finestraIngresso;

    public bool Finito { get; private set; }

    public InterpreteGlulx(byte[] gioco, int seme)
    {
        _seme = (uint)seme * 2654435761u + 1;
        _mem = new byte[Leggi(gioco, 16)];
        Array.Copy(gioco, _mem, Leggi(gioco, 12));
        _finePila = Leggi(gioco, 20);
        _tabella = Leggi(gioco, 28);
        Chiama(Leggi(gioco, 24), [], 0, 0);
    }

    static int Leggi(byte[] b, int i) => b[i] << 24 | b[i + 1] << 16 | b[i + 2] << 8 | b[i + 3];
    int M4(int a) => Leggi(_mem, a);
    int M2(int a) => _mem[a] << 8 | _mem[a + 1];
    void S4(int a, int v) { _mem[a] = (byte)(v >> 24); _mem[a + 1] = (byte)(v >> 16); _mem[a + 2] = (byte)(v >> 8); _mem[a + 3] = (byte)v; }
    void S2(int a, int v) { _mem[a] = (byte)(v >> 8); _mem[a + 1] = (byte)v; }
    Quadro Q => _q[^1];

    /// <summary>Avanza fino alla prossima richiesta di testo e restituisce quello che il gioco ha scritto.</summary>
    public string Comando(string? testo = null)
    {
        _uscita.Clear();
        if (Finito) return "";
        try
        {
            if (_attesa)
            {
                _attesa = false;
                testo ??= "";
                int lun = 0, primo = testo.Length > 0 ? testo[0] : unchecked((int)0xFFFFFFFA);
                if (_attesaTipo == 3)
                {
                    lun = Math.Min(testo.Length, _maxIngresso);
                    for (int i = 0; i < lun; i++) _mem[_bufIngresso + i] = testo[i] < 256 ? (byte)testo[i] : (byte)'?';
                }
                int tipo = _attesaTipo; _attesaTipo = 0;
                Riferimento(_evento, 0, tipo); Riferimento(_evento, 1, _finestraIngresso);
                Riferimento(_evento, 2, tipo == 3 ? lun : primo); Riferimento(_evento, 3, 0);
            }
            while (!_attesa) Passo();
        }
        catch (FineGioco) { Finito = true; }
        return _uscita.ToString();
    }

    void Riferimento(int ind, int n, int v) { if (ind == -1) Q.Metti(v); else if (ind != 0) S4(ind + 4 * n, v); }

    // ---- chiamate ------------------------------------------------------------------------------------
    void Chiama(int f, int[] arg, int ritTipo, int ritInd)
    {
        if (_q.Count > 5000 || f <= 0) throw new InvalidOperationException($"chiamata non valida a {f:x}");
        int tipo = _mem[f], p = f + 1, n = 0;
        while (_mem[p] != 0) { if (_mem[p] != 4) throw new NotSupportedException("variabili locali non a 32 bit"); n += _mem[p + 1]; p += 2; }
        var q = new Quadro { Pc = p + 2, Loc = new int[n], RitTipo = ritTipo, RitInd = ritInd };
        if (tipo == 0xC0) { for (int i = arg.Length - 1; i >= 0; i--) q.Metti(arg[i]); q.Metti(arg.Length); }
        else if (tipo == 0xC1) Array.Copy(arg, q.Loc, Math.Min(n, arg.Length));
        else throw new InvalidOperationException($"non è una routine: {f:x}");
        _q.Add(q);
    }

    void Ritorna(int v)
    {
        var q = Q;
        _q.RemoveAt(_q.Count - 1);
        if (_q.Count == 0) throw new FineGioco();
        if (q.RitTipo != 99) Scrivi(q.RitTipo, q.RitInd, v);
    }

    void ChiamaSubito(int f, params int[] arg)
    {
        int prof = _q.Count;
        Chiama(f, arg, 99, 0);
        while (_q.Count > prof) Passo();
    }

    // ---- operandi ------------------------------------------------------------------------------------
    int Valore(int modo, int dim = 4)
    {
        var q = Q; int a, ram = 0;
        switch (modo)
        {
            case 0: return 0;
            case 1: return (sbyte)_mem[q.Pc++];
            case 2: a = (short)M2(q.Pc); q.Pc += 2; return a;
            case 3: a = M4(q.Pc); q.Pc += 4; return a;
            case 8: a = q.Togli(); return dim == 4 ? a : dim == 2 ? a & 0xFFFF : a & 0xFF;
            case 9: case 10: case 11: a = Indirizzo(modo - 8); a = q.Loc[a / 4]; return dim == 4 ? a : dim == 2 ? a & 0xFFFF : a & 0xFF;
            case 13: case 14: case 15: ram = M4(8); modo -= 8; break;
        }
        a = Indirizzo(modo - 4) + ram;
        return dim == 4 ? M4(a) : dim == 2 ? M2(a) : _mem[a];
    }

    int Indirizzo(int dim)
    {
        var q = Q; int v;
        if (dim == 1) return _mem[q.Pc++];
        if (dim == 2) { v = M2(q.Pc); q.Pc += 2; return v; }
        v = M4(q.Pc); q.Pc += 4; return v;
    }

    (int Tipo, int Ind) Dest(int modo) => modo switch
    {
        0 => (0, 0),
        >= 5 and <= 7 => (1, Indirizzo(modo - 4)),
        8 => (3, 0),
        >= 9 and <= 11 => (2, Indirizzo(modo - 8)),
        >= 13 => (1, Indirizzo(modo - 12) + M4(8)),
        _ => throw new InvalidOperationException("destinazione"),
    };

    void Scrivi(int tipo, int ind, int v, int dim = 4)
    {
        switch (tipo)
        {
            case 1: if (dim == 4) S4(ind, v); else if (dim == 2) S2(ind, v); else _mem[ind] = (byte)v; break;
            case 2: Q.Loc[ind / 4] = v; break;
            case 3: Q.Metti(v); break;
        }
    }

    // ---- un'istruzione ---------------------------------------------------------------------------------
    readonly int[] _modi = new int[8];
    readonly int[] _x = new int[8];

    void Passo()
    {
        var q = Q;
        int op = _mem[q.Pc++];
        if (op >= 0xC0) { op = M4(q.Pc - 1) - unchecked((int)0xC0000000); q.Pc += 3; }
        else if (op >= 0x80) { op = M2(q.Pc - 1) - 0x8000; q.Pc += 1; }
        // L = legge, S = scrive
        string f = op switch
        {
            0 or 0x120 or 0x122 or 0x101 => "",
            >= 0x10 and <= 0x14 or >= 0x18 and <= 0x1A or >= 0x1C and <= 0x1E => "LLS",
            0x15 or 0x1B or 0x40 or 0x41 or 0x42 or 0x44 or 0x45 => "LS",
            0x20 or 0x31 or 0x104 => "L",
            0x22 or 0x23 => "LL",
            >= 0x24 and <= 0x2D => "LLL",
            0x30 => "LLS",
            0x32 => "SL",
            0x33 or 0x34 => "LL",
            >= 0x48 and <= 0x4B => "LLS",
            >= 0x4C and <= 0x4F => "LLL",
            0x50 => "S", 0x51 => "LS", 0x52 => "", 0x53 => "LL", 0x54 => "L",
            >= 0x70 and <= 0x73 => "L",
            0x100 => "LLS", 0x102 => "S", 0x103 => "LS",
            0x110 => "LS", 0x111 => "L",
            0x121 or 0x125 or 0x126 or 0x140 => "S", 0x123 or 0x124 => "LS", 0x127 => "LL",
            0x130 => "LLS", 0x141 => "L", 0x148 => "SS", 0x149 => "LL",
            0x150 or 0x151 => "LLLLLLLS", 0x152 => "LLLLLLS",
            0x160 => "LS", 0x161 => "LLS", 0x162 => "LLLS", 0x163 => "LLLLS",
            0x170 => "LL", 0x171 => "LLL", 0x180 or 0x181 => "LL",
            _ => throw new NotSupportedException($"istruzione Glulx {op:x}"),
        };
        for (int i = 0; i < f.Length; i += 2) { int b = _mem[q.Pc++]; _modi[i] = b & 15; if (i + 1 < 8) _modi[i + 1] = b >> 4; }
        int dim = op == 0x41 ? 2 : op == 0x42 ? 1 : 4, dt = 0, di = 0, dt2 = 0, di2 = 0;
        for (int i = 0; i < f.Length; i++)
        {
            if (f[i] == 'L') _x[i] = Valore(_modi[i], dim);
            else { (dt2, di2) = (dt, di); (dt, di) = Dest(_modi[i]); }
        }
        int a = _x[0], b2 = _x[1], c = _x[2];
        void R(int v) => Scrivi(dt, di, v, dim);
        switch (op)
        {
            case 0x10: R(a + b2); break;
            case 0x11: R(a - b2); break;
            case 0x12: R(a * b2); break;
            case 0x13: R(a / b2); break;
            case 0x14: R(a % b2); break;
            case 0x15: R(-a); break;
            case 0x18: R(a & b2); break;
            case 0x19: R(a | b2); break;
            case 0x1A: R(a ^ b2); break;
            case 0x1B: R(~a); break;
            case 0x1C: R((uint)b2 > 31 ? 0 : a << b2); break;
            case 0x1D: R(a >> ((uint)b2 > 31 ? 31 : b2)); break;
            case 0x1E: R((uint)b2 > 31 ? 0 : (int)((uint)a >> b2)); break;
            case 0x20: Salta(a); break;
            case 0x22: if (a == 0) Salta(b2); break;
            case 0x23: if (a != 0) Salta(b2); break;
            case 0x24: if (a == b2) Salta(c); break;
            case 0x25: if (a != b2) Salta(c); break;
            case 0x26: if (a < b2) Salta(c); break;
            case 0x27: if (a >= b2) Salta(c); break;
            case 0x28: if (a > b2) Salta(c); break;
            case 0x29: if (a <= b2) Salta(c); break;
            case 0x2A: if ((uint)a < (uint)b2) Salta(c); break;
            case 0x2B: if ((uint)a >= (uint)b2) Salta(c); break;
            case 0x2C: if ((uint)a > (uint)b2) Salta(c); break;
            case 0x2D: if ((uint)a <= (uint)b2) Salta(c); break;
            case 0x104: q.Pc = a; break;
            case 0x30: Chiama(a, DallaPila(b2), dt, di); break;
            case 0x31: Ritorna(a); break;
            case 0x34: { var arg = DallaPila(b2); _q.RemoveAt(_q.Count - 1); Chiama(a, arg, q.RitTipo, q.RitInd); break; }
            case 0x160: Chiama(a, [], dt, di); break;
            case 0x161: Chiama(a, [b2], dt, di); break;
            case 0x162: Chiama(a, [b2, c], dt, di); break;
            case 0x163: Chiama(a, [b2, c, _x[3]], dt, di); break;
            case 0x32: _prese.Add(new Presa(_q.Count, q.Sp, dt, di, q.Pc)); R(_prese.Count); Salta(b2); break;
            case 0x33:
            {
                var p = _prese[b2 - 1];
                _q.RemoveRange(p.Profondita, _q.Count - p.Profondita);
                Q.Sp = p.Sp; Q.Pc = p.Pc; Scrivi(p.Tipo, p.Ind, a); break;
            }
            case 0x40: case 0x41: case 0x42: R(a); break;
            case 0x44: R((short)a); break;
            case 0x45: R((sbyte)a); break;
            case 0x48: R(M4(a + 4 * b2)); break;
            case 0x49: R(M2(a + 2 * b2)); break;
            case 0x4A: R(_mem[a + b2]); break;
            case 0x4B: R(_mem[a + (b2 >> 3)] >> (b2 & 7) & 1); break;
            case 0x4C: S4(a + 4 * b2, c); break;
            case 0x4D: S2(a + 2 * b2, c); break;
            case 0x4E: _mem[a + b2] = (byte)c; break;
            case 0x4F: { int k = a + (b2 >> 3), m = 1 << (b2 & 7); _mem[k] = (byte)(c != 0 ? _mem[k] | m : _mem[k] & ~m); break; }
            case 0x50: R(q.Sp); break;
            case 0x51: R(q.Pila[q.Sp - 1 - a]); break;
            case 0x52: { int u = q.Togli(), v = q.Togli(); q.Metti(u); q.Metti(v); break; }
            case 0x53:
                if (a > 0)
                {
                    var t = new int[a]; Array.Copy(q.Pila, q.Sp - a, t, 0, a);
                    for (int i = 0; i < a; i++) q.Pila[q.Sp - a + ((i + b2) % a + a) % a] = t[i];
                }
                break;
            case 0x54: { int s0 = q.Sp - a; for (int i = 0; i < a; i++) q.Metti(q.Pila[s0 + i]); break; }
            case 0x70: Emetti(a & 0xFF); break;
            case 0x71: foreach (var ch in a.ToString()) Emetti(ch); break;
            case 0x72: Stringa(a); break;
            case 0x73: Emetti(a); break;
            case 0x100: R(a switch { 0 => 0x00030102, 1 => 0x00010000, 2 => 1, 3 => 1, 4 => b2 <= 2 ? 1 : 0, 5 => 1, 6 => 1, _ => 0 }); break;
            case 0x102: R(_mem.Length); break;
            case 0x103: Array.Resize(ref _mem, a); R(0); break;
            case 0x110: { uint r = Caso(); R(a == 0 ? (int)r : a > 0 ? (int)(r % (uint)a) : -(int)(r % (uint)-a)); break; }
            case 0x111: break;   // il seme lo decide chi prova
            case 0x120: throw new FineGioco();
            case 0x122: throw new FineGioco();
            case 0x121: R(0); break;
            case 0x123: case 0x124: R(1); break;
            case 0x125: { var copia = new Annulla((byte[])_mem.Clone(), _q.Select(x => x.Copia()).ToList(), dt, di); _annulla.Push(copia); R(0); break; }
            case 0x126:
                if (_annulla.Count == 0) { R(1); break; }
                var an = _annulla.Pop();
                _mem = an.Mem; _q = an.Quadri; Scrivi(an.Tipo, an.Ind, -1); break;
            case 0x127: case 0x180: case 0x181: break;
            case 0x130: { int v = Glk(a, DallaPila(b2)); R(v); break; }
            case 0x140: R(_tabella); break;
            case 0x141: _tabella = a; break;
            case 0x148: Scrivi(dt2, di2, _ioModo); R(_ioRoutine); break;
            case 0x149: _ioModo = a; _ioRoutine = b2; break;
            case 0x150: case 0x151: R(Cerca(a, b2, c, _x[3], _x[4], _x[5], _x[6], op == 0x151)); break;
            case 0x152: R(CercaLista(a, b2, c, _x[3], _x[4], _x[5])); break;
            case 0x170: Array.Clear(_mem, b2, a); break;
            case 0x171: Array.Copy(_mem, b2, _mem, c, a); break;
        }
    }

    void Salta(int d) { if (d is 0 or 1) Ritorna(d); else Q.Pc += d - 2; }
    int[] DallaPila(int n) { var r = new int[n]; for (int i = 0; i < n; i++) r[i] = Q.Togli(); return r; }
    uint Caso() { _seme ^= _seme << 13; _seme ^= _seme >> 17; _seme ^= _seme << 5; return _seme >> 3; }

    int Confronta(byte[] k, int ind) { for (int i = 0; i < k.Length; i++) if (k[i] != _mem[ind + i]) return k[i] < _mem[ind + i] ? -1 : 1; return 0; }
    byte[] Chiave(int k, int dim, int opz)
    {
        if ((opz & 1) != 0) return _mem[k..(k + dim)];
        var r = new byte[dim];
        for (int i = 0; i < dim; i++) r[i] = (byte)(k >> 8 * (dim - 1 - i));
        return r;
    }
    int Cerca(int k, int dimK, int inizio, int dimS, int n, int spost, int opz, bool binaria)
    {
        var chiave = Chiave(k, dimK, opz); int trovato = -1;
        if (binaria)
            for (int lo = 0, hi = n - 1; lo <= hi;)
            {
                int m = (lo + hi) / 2, r = Confronta(chiave, inizio + m * dimS + spost);
                if (r == 0) { trovato = m; break; }
                if (r < 0) hi = m - 1; else lo = m + 1;
            }
        else
            for (int i = 0; n == -1 || i < n; i++)
            {
                int ind = inizio + i * dimS + spost;
                if (Confronta(chiave, ind) == 0) { trovato = i; break; }
                if ((opz & 2) != 0 && Enumerable.Range(0, dimK).All(j => _mem[ind + j] == 0)) break;
            }
        return (opz & 4) != 0 ? trovato : trovato < 0 ? 0 : inizio + trovato * dimS;
    }
    int CercaLista(int k, int dimK, int p, int spost, int spostPross, int opz)
    {
        var chiave = Chiave(k, dimK, opz);
        for (; p != 0; p = M4(p + spostPross)) if (Confronta(chiave, p + spost) == 0) return p;
        return 0;
    }

    // ---- testo -----------------------------------------------------------------------------------------
    void Emetti(int c)
    {
        if (_ioModo == 1) { ChiamaSubito(_ioRoutine, c); return; }
        if (_ioModo != 2) return;
        Stampa(_flusso, c);
    }
    void Stampa(int flusso, int c)
    {
        if (_mems.TryGetValue(flusso, out var m))
        {
            if (m.Scritti < m.Max && m.Buf != 0) _mem[m.Buf + m.Scritti] = c < 256 ? (byte)c : (byte)'?';
            _mems[flusso] = m with { Scritti = m.Scritti + 1 };
        }
        else if (flusso == 1000 + _principale) _uscita.Append(new Rune(c).ToString());
    }
    void Stringa(int s)
    {
        switch (_mem[s])
        {
            case 0xE0: for (s++; _mem[s] != 0; s++) Emetti(_mem[s]); break;
            case 0xE2: for (s += 4; M4(s) != 0; s += 4) Emetti(M4(s)); break;
            case 0xE1:
                int radice = M4(_tabella + 8), bit = 0; s++;
                while (true)
                {
                    int n = radice;
                    while (_mem[n] == 0) { n = M4(n + 1 + 4 * (_mem[s] >> bit & 1)); if (++bit == 8) { bit = 0; s++; } }
                    switch (_mem[n])
                    {
                        case 1: return;
                        case 2: Emetti(_mem[n + 1]); break;
                        case 3: for (int i = n + 1; _mem[i] != 0; i++) Emetti(_mem[i]); break;
                        case 4: Emetti(M4(n + 1)); break;
                        case 5: for (int i = n + 1; M4(i) != 0; i += 4) Emetti(M4(i)); break;
                        case 8: case 9: case 10: case 11:
                            int o = M4(n + 1); if (_mem[n] is 9 or 11) o = M4(o);
                            if (_mem[o] >= 0xE0) Stringa(o); else ChiamaSubito(o);
                            break;
                        default: throw new NotSupportedException("nodo di testo");
                    }
                }
            default: throw new InvalidOperationException($"non è una stringa: {s:x}");
        }
    }

    // ---- Glk -------------------------------------------------------------------------------------------
    int Glk(int id, int[] x)
    {
        switch (id)
        {
            case 0x01: throw new FineGioco();
            case 0x23: _finestre++; if (_principale == 0) _principale = _finestre; return _finestre;
            case 0x25: Riferimento(x[1], 0, 80); Riferimento(x[2], 0, 25); return 0;
            case 0x2C: return 1000 + x[0];
            case 0x2F: _flusso = x[0] == 0 ? 0 : 1000 + x[0]; return 0;
            case 0x43: _mems[++_prossimoMem] = (x[0], x[1], 0); return _prossimoMem;
            case 0x44:
                if (_mems.Remove(x[0], out var m)) { Riferimento(x[1], 0, 0); Riferimento(x[1], 1, m.Scritti); }
                return 0;
            case 0x47: _flusso = x[0]; return 0;
            case 0x48: return _flusso;
            case 0x80: Stampa(_flusso, x[0] & 0xFF); return 0;
            case 0x81: Stampa(x[0], x[1] & 0xFF); return 0;
            case 0x84: for (int i = 0; i < x[1]; i++) Stampa(_flusso, _mem[x[0] + i]); return 0;
            case 0x128: Stampa(_flusso, x[0]); return 0;
            case 0xA0: return x[0] is >= 'A' and <= 'Z' or >= 0xC0 and <= 0xDE and not 0xD7 ? x[0] + 32 : x[0];
            case 0xA1: return x[0] is >= 'a' and <= 'z' or >= 0xE0 and <= 0xFE and not 0xF7 ? x[0] - 32 : x[0];
            case 0xC0: _evento = x[0]; _attesa = true; return 0;
            case 0xC1: for (int i = 0; i < 4; i++) Riferimento(x[0], i, 0); return 0;
            case 0xD0: _attesaTipo = 3; _finestraIngresso = x[0]; _bufIngresso = x[1]; _maxIngresso = x[2]; return 0;
            case 0xD2: _attesaTipo = 2; _finestraIngresso = x[0]; return 0;
            default: return 0;
        }
    }
}
