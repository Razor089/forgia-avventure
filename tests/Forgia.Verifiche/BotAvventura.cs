using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Gioca un'avventura D&amp;D seguendo un percorso scritto (cartella «percorsi») e combatte da solo, in modo semplice.
/// Serve a provare che le strade di un'avventura grande arrivano fino in fondo.
/// </summary>
sealed class BotAvventura
{
    readonly InterpreteGlulx t; readonly int cls; public string Out = ""; public StringBuilder Log = new(); readonly SortedSet<string> nemici = new(); bool inCombat; int liv = 1; public List<string> Note = new();
    static readonly Dictionary<int, string[]> CC = new()
    {
        [1] = new[] { "ira", "attacca" },
        [2] = new[] { "lancia benedizione", "lancia dardo tracciante", "attacca" },
        [3] = new[] { "attacca" },
        [4] = new[] { "attacca" },
        [5] = new[] { "lancia dardo incantato", "lancia dardo di fuoco" },
        [6] = new[] { "attacca" },
        [7] = new[] { "crea cannone", "attacca" },
        [8] = new[] { "lancia marchio del cacciatore", "attacca" },
        [9] = new[] { "lancia sortilegio", "lancia deflagrazione occulta" },
        [10] = new[] { "attacca" }
    };
    public BotAvventura(byte[] ulx, int seme, int c) { cls = c; t = new InterpreteGlulx(ulx, seme); Out = t.Comando(); Log.Append(Out); }
    static string Tail(string s, int n) => s.Length > n ? s[^n..] : s;
    string Q(string c)
    {
        Log.Append("[" + c + "]\n"); Out = t.Comando(c); Log.Append(Out);
        foreach (Match m in Regex.Matches(Out, @"SALI AL (\d)")) liv = int.Parse(m.Groups[1].Value);
        int a = Math.Max(Out.LastIndexOf("è il tuo turno"), Out.LastIndexOf("COMBATTIMENTO")), b = Out.LastIndexOf("combattimento è finito");
        foreach (Match m in Regex.Matches(Out, @"Nemici: ([^\n]*)")) foreach (var x in m.Groups[1].Value.Split("), ")) { var n = x.Split(" (")[0].Trim(); if (n != "") nemici.Add(n); }
        if (a > b) inCombat = true; else if (b >= 0) inCombat = false;
        return Out;
    }
    public string Cmd(string c)
    {
        Q(c);
        for (int n = 0; n < 12; n++)
        {
            if (Morto) return Out;
            if (Tail(Out, 200).Contains("sì/no")) Q(Tail(Out, 400).Contains("spirazione") ? "si" : "no");
            else if (Regex.IsMatch(Out, @"\n1\) [^\n]+(\n\d+\) [^\n]+)+\s*\n> ?$") || Out.Contains("Scrivi un numero da")) Q("1");
            else break;
        }
        return Out;
    }
    bool Morto => Out.Contains("eroe è caduto") || Out.Contains("RICOMINCIA") || Out.Contains("avventura finisce");
    static (int, int) Hp(string s) { var m = Regex.Matches(s, @"PF (\d+)/(\d+)"); return m.Count > 0 ? (int.Parse(m[^1].Groups[1].Value), int.Parse(m[^1].Groups[2].Value)) : (99, 99); }
    void Fight()
    {
        var used = new HashSet<string>(); int fermo = 0;
        for (int i = 0; i < 120 && inCombat && !Morto; i++)
        {
            var o = Out; var (hp, mx) = Hp(o);
            if (Tail(o, 300).Contains("Ti resta l'azione bonus"))
            {
                if (hp < mx / 2 && used.Add("b" + i / 4)) { Cmd("bevi pozione"); if (!Out.Contains("Non ")) continue; }
                if (cls == 7 && used.Add("s" + i)) { Cmd("spara"); continue; }
                if (cls == 10 && used.Add("s" + i)) { Cmd("assalto"); continue; }
                Cmd("passa"); continue;
            }
            if (hp <= mx * 2 / 5 && used.Count(u => u.StartsWith("pot")) < 4) { used.Add("pot" + i); Cmd("bevi pozione"); if (!Out.Contains("Non ")) continue; }
            if (hp <= mx / 2 && used.Add("cura")) { var cu = cls == 3 ? "recupera energie" : cls == 2 ? "lancia cura ferite" : cls == 6 ? "imponi le mani" : null; if (cu != null) { Cmd(cu); continue; } }
            var cm = CC[cls]; var c = cm.FirstOrDefault(x => x != cm[^1] && used.Add(x)) ?? cm[^1];
            var prima = Out; Cmd(c);
            if (Out.Contains("esaurito il movimento")) Cmd("scatta");
            if (Out.Contains("Hai già usato") || Out.Contains("Non hai slot") || Out.Contains("Non conosci")) { Cmd(cm[^1]); }
            if (Out == prima && ++fermo > 5) { Note.Add("scontro fermo"); return; }
            if (Out.Contains("Hai già usato") || Out.Contains("Ti resta l'azione")) Cmd("passa");
        }
    }
    public string Gioca(string[] passi)
    {
        foreach (var c in new[] { "Eroe", "3", cls.ToString() }) Q(c); Cmd("1"); if (cls == 5) Cmd("lancia armatura magica");
        int np = 0;
        foreach (var p0 in passi)
        {
            np++; var p = p0; bool opz = p.StartsWith("~"); if (opz) p = p[1..].Trim();
            if (p.StartsWith("!")) { if (!Log.ToString().Contains(p[1..].Trim())) Note.Add($"MANCA({np}) «{p[1..].Trim()}»"); continue; }
            if (p.StartsWith("?"))
            {
                var testo = p[1..].Trim(); var m = Regex.Matches(Out, @"(?m)^\s*(\d+)[\.\)]?\s+(.*)$").LastOrDefault(x => x.Groups[2].Value.Contains(testo));
                if (m == null) { if (!opz) Note.Add($"RISPOSTA({np}) «{testo}»"); continue; }
                Cmd(m.Groups[1].Value);
            }
            else if (p == "EQUIP") { foreach (var c in new[] { "indossa armatura", "indossa cotta", "imbraccia scudo", "impugna " + (cls switch { 1 => "ascia", 2 => "mazza", 3 => "spada", 4 => "spada", 5 => "bastone", 6 => "spada", _ => "balestra" }) }) { Cmd(c); if (inCombat) Fight(); } if (cls == 5) Cmd("lancia armatura magica"); Cmd("inventario"); }
            else if (p == "RIPOSA") { for (int k = 0; k < 3; k++) { var (h, x) = Hp(Cmd("scheda")); if (h >= x * 7 / 10) break; Cmd("riposa"); } }
            else { Cmd(p); if (Regex.IsMatch(p, "^(nord|sud|est|ovest|su|giu)") && !Out.Contains("Uscite:") && !inCombat && Note.Count < 3) Note.Add($"FERMO({np}) {p}: " + Tail(Out.Trim().Replace("\n", " "), 110)); }
            if (inCombat)
            {
                bool dir = Regex.IsMatch(p, "^(nord|sud|est|ovest|su|giu)"), entrato = Out.Contains("Uscite:");
                Fight(); if (!Morto && dir && !entrato) { Cmd(p); if (inCombat) Fight(); }
                if (!Morto) foreach (var n in nemici) { Cmd("perquisisci " + n); if (!inCombat && Out.TrimEnd().TrimEnd('>').TrimEnd().EndsWith("?")) Cmd("guarda"); if (inCombat) Fight(); }
                nemici.Clear();
            }
            if (Out.Contains("RICOMINCIA") || Out.Contains("eroe è caduto") || Out.Contains("avventura finisce")) { foreach (var r in passi.Skip(np).Where(r => r.StartsWith('!'))) if (!Log.ToString().Contains(r[1..].Trim())) Note.Add($"MANCA «{r[1..].Trim()}»"); var vinto = !Out.Contains("eroe è caduto") && !Log.ToString().Contains("eroe è caduto"); return (vinto ? "FINE" : "MORTO") + $" liv{liv} passo {np} «{p}» " + string.Join("; ", Note); }
        }
        return $"NON FINITA liv{liv} " + string.Join("; ", Note);
    }
}
