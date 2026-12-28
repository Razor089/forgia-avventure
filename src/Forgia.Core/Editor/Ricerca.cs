using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>
/// Visita tutto il modello di un'avventura (per riflessione): ogni oggetto con l'elemento a cui appartiene
/// (stanza, uscita, entità o null per l'avventura) e il percorso per arrivarci («Reazione 2 → »).
/// La usano <see cref="Riferimenti"/> e <see cref="CercaSostituisci"/>.
/// </summary>
public static class VisitaModello
{
    public readonly record struct Nodo(object? Elemento, object Oggetto, string Percorso);

    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> Cache = new();

    /// <summary>Le proprietà salvate nel file (pubbliche, leggibili e scrivibili, senza [JsonIgnore]).</summary>
    public static PropertyInfo[] Proprieta(Type t) => Cache.GetOrAdd(t, x => x
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0 && p.GetCustomAttribute<JsonIgnoreAttribute>() == null)
        .ToArray());

    public static IEnumerable<Nodo> Tutti(Avventura a)
    {
        var visti = new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach (var n in Visita(a, null, "", visti)) yield return n;
    }

    private static IEnumerable<Nodo> Visita(object o, object? elemento, string percorso, HashSet<object> visti)
    {
        if (!visti.Add(o)) yield break;
        yield return new Nodo(elemento, o, percorso);
        foreach (var p in Proprieta(o.GetType()))
        {
            if (p.PropertyType == typeof(string) || p.PropertyType.IsValueType) continue;
            var v = p.GetValue(o);
            if (v == null) continue;
            if (v is IEnumerable lista)
            {
                int i = 0;
                foreach (var x in lista)
                {
                    i++;
                    if (x == null || !DelModello(x)) continue;
                    foreach (var n in Figlio(x, elemento, percorso, i, visti)) yield return n;
                }
            }
            else if (DelModello(v))
                foreach (var n in Figlio(v, elemento, percorso, 0, visti)) yield return n;
        }
    }

    private static IEnumerable<Nodo> Figlio(object x, object? elemento, string percorso, int indice, HashSet<object> visti)
    {
        // stanze, uscite ed entità sono elementi a sé: chi le contiene non ne è il proprietario
        if (x is Stanza or Collegamento or Entita) return Visita(x, x, "", visti);
        var nome = NomeParte(x) + (indice > 0 ? $" {indice}" : "");
        return Visita(x, elemento, percorso + nome + " → ", visti);
    }

    private static bool DelModello(object o) => o.GetType().Namespace == typeof(Avventura).Namespace && !o.GetType().IsEnum;

    private static string NomeParte(object x) => x switch
    {
        Reazione => "Reazione",
        NodoDialogo => "Battuta",
        RispostaDialogo => "Risposta",
        DettaglioScena => "Dettaglio",
        Argomento => "Argomento",
        TestoDopo => "Testo che cambia",
        Porta => "Porta",
        CondizioneVittoria => "Condizione di vittoria",
        Arredo => "Arredo",
        SchedaMagica => "Scheda",
        _ => Umano(x.GetType().Name, maiuscola: true),
    };

    /// <summary>«TestoPrimoIngresso» → «testo primo ingresso»; «ChiaveId» → «chiave».</summary>
    public static string Umano(string nome, bool maiuscola = false)
    {
        if (nome.EndsWith("Id") && nome.Length > 2) nome = nome[..^2];
        var s = Regex.Replace(nome, "(?<=[a-zà-ù])(?=[A-Z])", " ").ToLowerInvariant();
        return maiuscola && s.Length > 0 ? char.ToUpperInvariant(s[0]) + s[1..] : s;
    }

    /// <summary>Come chiamare un elemento negli elenchi: «Stanza «Cripta»», «Mostro «Lupo»», «Uscita Cripta → Sala».</summary>
    public static string NomeElemento(Avventura a, object? e) => e switch
    {
        null => "Avventura",
        Stanza s => $"Stanza «{s.Nome}»",
        Collegamento c => $"Uscita {a.TrovaStanza(c.DaStanzaId)?.Nome} → {a.TrovaStanza(c.AStanzaId)?.Nome}" + (c.Porta != null ? $" ({c.Porta.Nome})" : ""),
        Entita x => $"{x.Categoria} «{x.Nome}»",
        _ => e.ToString() ?? "",
    };
}

/// <summary>«Usato da…»: chi richiama un elemento (chiavi, condizioni, reazioni, dialoghi, vittoria…).</summary>
public static class Riferimenti
{
    public sealed record Voce(object? Elemento, string Descrizione);

    private static readonly Dictionary<string, string> Campi = new()
    {
        ["ChiaveId"] = "chiave",
        ["BersaglioId"] = "obiettivo per vincere",
        ["StanzaInizialeId"] = "stanza iniziale",
        ["ConId"] = "con che cosa",
        ["RichiedeId"] = "richiede",
        ["DopoId"] = "solo dopo",
        ["FaApparireId"] = "fa apparire",
        ["DaAlGiocatoreId"] = "dà al giocatore",
        ["FaSparireId"] = "fa sparire",
        ["ApreUscitaId"] = "apre l'uscita",
        ["PortaInId"] = "porta il giocatore in",
        ["OggettoId"] = "oggetto",
        ["SuccessoId"] = "se riesce",
        ["FallimentoId"] = "se fallisce",
        ["FulcroLegatoId"] = "fulcro legato",
        ["ProvaPremioId"] = "premio della prova",
        ["CustoditoDaId"] = "custodito da",
        ["EvocaIds"] = "evoca",
        ["EvocaFulcroId"] = "fulcro dell'evocazione",
        ["EnigmaUscitaId"] = "uscita dell'enigma",
    };

    /// <summary>Gli elementi che richiamano <paramref name="bersaglio"/> (stanza, uscita o entità).</summary>
    public static IReadOnlyList<Voce> Di(Avventura a, object bersaglio)
    {
        var ids = new HashSet<string>();
        switch (bersaglio)
        {
            case Stanza s: ids.Add(s.Id); break;
            case Collegamento c: ids.Add(c.Id); if (c.Porta != null) ids.Add(c.Porta.Id); break;
            case Entita e: ids.Add(e.Id); break;
            default: return Array.Empty<Voce>();
        }
        var voci = new List<Voce>();
        foreach (var n in VisitaModello.Tutti(a))
        {
            if (ReferenceEquals(n.Elemento, bersaglio)) continue;
            foreach (var p in VisitaModello.Proprieta(n.Oggetto.GetType()))
            {
                // elenchi di id («EvocaIds»)
                if (p.PropertyType == typeof(List<string>) && p.Name.EndsWith("Ids"))
                {
                    if (p.GetValue(n.Oggetto) is List<string> l && l.Any(ids.Contains))
                        voci.Add(new Voce(n.Elemento, n.Percorso + (Campi.TryGetValue(p.Name, out var cl) ? cl : VisitaModello.Umano(p.Name))));
                    continue;
                }
                if (p.PropertyType != typeof(string) || p.Name == "Id" || !p.Name.EndsWith("Id")) continue;
                // le uscite collegano le stanze: non è un «uso»
                if (p.Name is "DaStanzaId" or "AStanzaId") continue;
                if (p.GetValue(n.Oggetto) is string v && ids.Contains(v))
                    voci.Add(new Voce(n.Elemento, n.Percorso + (Campi.TryGetValue(p.Name, out var c) ? c : VisitaModello.Umano(p.Name))));
            }
        }
        return voci;
    }
}

/// <summary>Cerca e sostituisce un testo in tutti i testi dell'avventura (nomi, descrizioni, dialoghi, reazioni…).</summary>
public static class CercaSostituisci
{
    public sealed record Occorrenza(object? Elemento, object Oggetto, PropertyInfo Proprieta, string Campo, string Estratto, int Volte);

    /// <summary>Campi di testo che non si toccano: identificatori, codice Inform, chiavi del catalogo e verbi.</summary>
    private static bool Escluso(string nome) =>
        nome == "Id" || nome.EndsWith("Id") || nome.Contains("Codice") || nome is "Modello" or "Sfida" or "Verbo" or "UsciteBloccate";

    public static Regex Espressione(string testo, bool maiuscole, bool parolaIntera)
    {
        var e = Regex.Escape(testo);
        if (parolaIntera) e = $@"(?<![\p{{L}}\p{{N}}_]){e}(?![\p{{L}}\p{{N}}_])";
        return new Regex(e, maiuscole ? RegexOptions.CultureInvariant : RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    public static List<Occorrenza> Cerca(Avventura a, string testo, bool maiuscole = false, bool parolaIntera = false)
    {
        var risultati = new List<Occorrenza>();
        if (string.IsNullOrEmpty(testo)) return risultati;
        var re = Espressione(testo, maiuscole, parolaIntera);
        foreach (var n in VisitaModello.Tutti(a))
            foreach (var p in VisitaModello.Proprieta(n.Oggetto.GetType()))
            {
                if (p.PropertyType != typeof(string) || Escluso(p.Name)) continue;
                if (p.GetValue(n.Oggetto) is not string v || v.Length == 0) continue;
                var trovate = re.Matches(v);
                if (trovate.Count == 0) continue;
                risultati.Add(new Occorrenza(n.Elemento, n.Oggetto, p, n.Percorso + VisitaModello.Umano(p.Name), Estratto(v, trovate[0]), trovate.Count));
            }
        return risultati;
    }

    /// <summary>Sostituisce nelle occorrenze scelte; da chiamare dentro <see cref="Documento.Modifica"/>. Restituisce quante sostituzioni.</summary>
    public static int Sostituisci(IEnumerable<Occorrenza> occorrenze, string testo, string con, bool maiuscole = false, bool parolaIntera = false)
    {
        var re = Espressione(testo, maiuscole, parolaIntera);
        int fatte = 0;
        foreach (var o in occorrenze)
        {
            if (o.Proprieta.GetValue(o.Oggetto) is not string v) continue;
            var nuovo = re.Replace(v, m => { fatte++; return maiuscole ? con : ComeOriginale(m.Value, con); });
            if (nuovo != v) o.Proprieta.SetValue(o.Oggetto, nuovo);
        }
        return fatte;
    }

    /// <summary>Senza distinguere le maiuscole, «Malvo» → «Tharn» e «MALVO» → «THARN» anche se si è scritto «tharn».</summary>
    public static string ComeOriginale(string trovato, string con)
    {
        if (con.Length == 0) return con;
        bool lettere = trovato.Any(char.IsLetter);
        if (lettere && trovato.Length > 1 && trovato.Where(char.IsLetter).All(char.IsUpper)) return con.ToUpperInvariant();
        if (char.IsUpper(trovato[0]) && char.IsLower(con[0])) return char.ToUpperInvariant(con[0]) + con[1..];
        return con;
    }

    private static string Estratto(string v, Match m)
    {
        const int intorno = 30;
        int da = Math.Max(0, m.Index - intorno), a = Math.Min(v.Length, m.Index + m.Length + intorno);
        var s = v[da..a].Replace('\n', ' ').Replace('\r', ' ');
        return (da > 0 ? "…" : "") + s + (a < v.Length ? "…" : "");
    }
}
