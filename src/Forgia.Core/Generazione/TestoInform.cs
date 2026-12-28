using System.Globalization;
using System.Text;

namespace Forgia.Core.Generazione;

/// <summary>Conversione di testo libero in stringhe, parole di dizionario e identificatori Inform 6.</summary>
public static class TestoInform
{
    private static readonly HashSet<string> ParoleVuote = new(StringComparer.OrdinalIgnoreCase)
    {
        "di", "del", "della", "dello", "dei", "degli", "delle", "da", "dal", "dalla", "dallo", "dai", "dagli", "dalle",
        "il", "lo", "la", "i", "gli", "le", "l", "un", "uno", "una", "e", "ed", "con", "in", "nel", "nella", "a", "al",
        "alla", "allo", "ai", "agli", "alle", "per", "su", "sul", "sulla", "d", "dell", "all", "nell", "sull", "o"
    };

    /// <summary>Articoli e preposizioni, che non distinguono un nome (né una parola d'ordine).</summary>
    public static bool Vuota(string parola) => ParoleVuote.Contains(parola);

    /// <summary>Testo dell'utente → contenuto di una stringa Inform (senza virgolette esterne).</summary>
    public static string Stringa(string? testo)
    {
        if (string.IsNullOrEmpty(testo)) return "";
        var t = testo.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
        var sb = new StringBuilder(t.Length + 16);
        int aCapo = 0;
        foreach (var c in t)
        {
            if (c == '\n') { aCapo++; continue; }
            if (aCapo > 0) { sb.Append(aCapo == 1 ? "^" : "^^"); aCapo = 0; }
            switch (c)
            {
                case '"': case '“': case '”': case '«': case '»': sb.Append('~'); break;
                case '’': case '‘': sb.Append('\''); break;
                case '~': sb.Append("@@126"); break;
                case '^': sb.Append("@@94"); break;
                case '@': sb.Append("@@64"); break;
                case '\\': sb.Append("@@92"); break;
                case '\t': sb.Append(' '); break;
                case '…': sb.Append("..."); break;
                case '–': case '—': sb.Append('-'); break;
                default: sb.Append(c); break;
            }
        }
        return sb.ToString();
    }

    public static string Maiuscola(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];

    public static string Virgolettata(string? testo) => "\"" + Stringa(testo) + "\"";

    /// <summary>Parole del nome (e dei sinonimi) con cui il giocatore può indicare l'oggetto.</summary>
    public static List<string> ParoleDizionario(params string?[] testi)
    {
        var parole = new List<string>();
        foreach (var testo in testi)
        {
            if (string.IsNullOrWhiteSpace(testo)) continue;
            var sb = new StringBuilder();
            foreach (var c in testo.ToLowerInvariant() + " ")
            {
                // «+1» resta una parola sola: è il nome che il gioco stampa per le armi magiche
                if (char.IsLetterOrDigit(c) || c == '+' && sb.Length == 0) { sb.Append(c); continue; }
                if (sb.Length > 0)
                {
                    var p = sb.ToString(); sb.Clear();
                    if (p != "+" && !ParoleVuote.Contains(p) && !parole.Contains(p)) parole.Add(p);
                }
            }
        }
        return parole;
    }

    public static string ParolaInform(string parola) => parola.Length == 1 ? $"'{parola}//'" : $"'{parola}'";

    /// <summary>Identificatore Inform leggibile ("st_cripta", "mo_goblin_2").</summary>
    public static string Identificatore(string prefisso, string? nome, ISet<string> usati)
    {
        var norm = (nome ?? "").Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in norm)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9') sb.Append(char.ToLowerInvariant(c));
            else if (sb.Length > 0 && sb[^1] != '_') sb.Append('_');
        }
        var baseNome = sb.ToString().Trim('_');
        if (baseNome.Length > 20) baseNome = baseNome[..20].Trim('_');
        if (baseNome.Length == 0) baseNome = "x";
        var id = prefisso + "_" + baseNome;
        var finale = id;
        for (int i = 2; usati.Contains(finale); i++) finale = id + "_" + i;
        usati.Add(finale);
        return finale;
    }
}
