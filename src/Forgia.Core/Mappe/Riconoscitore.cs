using System.Globalization;
using System.Text;
using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

/// <summary>Dove preferisce stare un arredo quando viene piazzato automaticamente.</summary>
public enum Collocazione { Centro, Parete, Angolo, Sparso, File, Sotto }

public sealed record VoceArredo(TipoArredo Tipo, int L, int A, Collocazione Dove, int MassimoAutomatico = 6, int PluraleTipico = 2);

/// <summary>
/// Ricava dimensioni, ambiente e arredi di una stanza dal testo della descrizione
/// (e dai nomi degli elementi di scena), cercando parole chiave italiane.
/// </summary>
public static class Riconoscitore
{
    // forme singolari e plurali → voce
    private static readonly (string[] Sing, string[] Plur, VoceArredo Voce)[] Dizionario =
    {
        (new[] { "tavolo", "tavola", "tavolaccio", "scrivania", "banco" }, new[] { "tavoli", "tavole", "scrivanie", "banchi", "tavolacci" }, new(TipoArredo.Tavolo, 2, 1, Collocazione.Centro, 4)),
        (new[] { "panca", "cassapanca" }, new[] { "panche", "cassapanche" }, new(TipoArredo.Panca, 2, 1, Collocazione.Parete)),
        (new[] { "sedia", "sgabello", "seggiola" }, new[] { "sedie", "sgabelli" }, new(TipoArredo.Sedia, 1, 1, Collocazione.Sparso)),
        (new[] { "letto", "giaciglio", "pagliericcio" }, new[] { "letti", "giacigli", "pagliericci" }, new(TipoArredo.Letto, 1, 2, Collocazione.Parete)),
        (new[] { "branda" }, new[] { "brande" }, new(TipoArredo.Branda, 1, 2, Collocazione.Parete, 8, 4)),
        (new[] { "libreria", "scaffale", "mensola" }, new[] { "librerie", "scaffali", "mensole", "libri" }, new(TipoArredo.Libreria, 2, 1, Collocazione.Parete)),
        (new[] { "armadio", "credenza" }, new[] { "armadi", "credenze" }, new(TipoArredo.Armadio, 2, 1, Collocazione.Parete)),
        (new[] { "cassa", "sacco", "baule", "cesta" }, new[] { "casse", "sacchi", "bauli", "ceste" }, new(TipoArredo.Cassa, 1, 1, Collocazione.Sparso, 6, 3)),
        (new[] { "botte", "barile", "barilotto" }, new[] { "botti", "barili" }, new(TipoArredo.Botte, 1, 1, Collocazione.Angolo)),
        (new[] { "forziere", "scrigno" }, new[] { "forzieri", "scrigni" }, new(TipoArredo.Forziere, 1, 1, Collocazione.Parete)),
        (new[] { "altare" }, new[] { "altari" }, new(TipoArredo.Altare, 2, 1, Collocazione.Centro, 2)),
        (new[] { "sarcofago" }, new[] { "sarcofagi" }, new(TipoArredo.Sarcofago, 1, 2, Collocazione.Centro, 4)),
        (new[] { "bara", "feretro", "tomba", "sepolcro" }, new[] { "bare", "feretri", "tombe", "sepolcri" }, new(TipoArredo.Bara, 1, 2, Collocazione.Parete)),
        (new[] { "colonna", "pilastro" }, new[] { "colonne", "pilastri", "colonnato" }, new(TipoArredo.Colonna, 1, 1, Collocazione.File, 8, 4)),
        (new[] { "statua", "idolo" }, new[] { "statue", "idoli" }, new(TipoArredo.Statua, 1, 1, Collocazione.Parete)),
        (new[] { "trono" }, new[] { "troni" }, new(TipoArredo.Trono, 1, 1, Collocazione.Parete, 1)),
        (new[] { "camino", "focolare" }, new[] { "camini" }, new(TipoArredo.Camino, 2, 1, Collocazione.Parete, 1)),
        (new[] { "falò", "fuoco", "bivacco" }, new[] { "fuochi" }, new(TipoArredo.Falò, 1, 1, Collocazione.Centro, 1)),
        (new[] { "pozzo" }, new[] { "pozzi" }, new(TipoArredo.Pozzo, 1, 1, Collocazione.Centro, 1)),
        (new[] { "fontana", "vasca", "fonte" }, new[] { "fontane", "vasche" }, new(TipoArredo.Fontana, 2, 2, Collocazione.Centro, 1)),
        (new[] { "pozza", "stagno", "pozzanghera", "ruscello", "laghetto" }, new[] { "pozze", "pozzanghere", "acque" }, new(TipoArredo.Acqua, 2, 2, Collocazione.Sparso, 2)),
        (new[] { "tappeto", "arazzo", "stuoia" }, new[] { "tappeti", "stuoie" }, new(TipoArredo.Tappeto, 3, 2, Collocazione.Sotto, 1)),
        (new[] { "maceria", "detrito", "crollo" }, new[] { "macerie", "detriti", "rovine", "calcinacci" }, new(TipoArredo.Macerie, 1, 1, Collocazione.Sparso, 4, 3)),
        (new[] { "osso", "teschio", "femore" }, new[] { "ossa", "teschi", "femori" }, new(TipoArredo.Ossa, 1, 1, Collocazione.Sparso, 4, 3)),
        (new[] { "albero", "quercia", "pino", "faggio", "abete" }, new[] { "alberi", "querce", "pini", "faggi", "abeti", "bosco" }, new(TipoArredo.Albero, 2, 2, Collocazione.Parete, 8, 5)),
        (new[] { "cespuglio", "rovo", "arbusto", "ginepro" }, new[] { "cespugli", "rovi", "arbusti", "ginepri", "erbacce" }, new(TipoArredo.Cespuglio, 1, 1, Collocazione.Sparso, 6, 4)),
        (new[] { "roccia", "masso", "macigno" }, new[] { "rocce", "massi", "macigni" }, new(TipoArredo.Roccia, 1, 1, Collocazione.Sparso, 4)),
        (new[] { "scala", "scalinata", "gradini" }, new[] { "scale" }, new(TipoArredo.Scale, 1, 2, Collocazione.Parete, 1)),
        (new[] { "botola" }, new[] { "botole" }, new(TipoArredo.Botola, 1, 1, Collocazione.Sparso, 1)),
        (new[] { "nicchia" }, new[] { "nicchie", "loculi" }, new(TipoArredo.Nicchia, 1, 1, Collocazione.Parete, 8, 6)),
        (new[] { "gabbia" }, new[] { "gabbie" }, new(TipoArredo.Gabbia, 2, 2, Collocazione.Parete)),
        (new[] { "rastrelliera" }, new[] { "rastrelliere" }, new(TipoArredo.Rastrelliera, 2, 1, Collocazione.Parete)),
        (new[] { "braciere", "torcia", "lampada", "candelabro" }, new[] { "bracieri", "torce", "lampade", "candelabri", "candele" }, new(TipoArredo.Braciere, 1, 1, Collocazione.Angolo, 4)),
        (new[] { "ragnatela" }, new[] { "ragnatele" }, new(TipoArredo.Ragnatela, 2, 2, Collocazione.Angolo, 2)),
        (new[] { "carro", "carretto" }, new[] { "carri" }, new(TipoArredo.Carro, 2, 3, Collocazione.Sparso, 1)),
        (new[] { "tenda" }, new[] { "tende" }, new(TipoArredo.Tenda, 2, 2, Collocazione.Sparso, 3)),
    };

    private static readonly Dictionary<string, int> Numeri = new()
    {
        ["un"] = 1, ["uno"] = 1, ["una"] = 1, ["due"] = 2, ["tre"] = 3, ["quattro"] = 4, ["cinque"] = 5, ["sei"] = 6,
        ["sette"] = 7, ["otto"] = 8, ["nove"] = 9, ["dieci"] = 10, ["dodici"] = 12, ["coppia"] = 2, ["paio"] = 2,
        ["file"] = 6, ["fila"] = 4, ["molti"] = 4, ["molte"] = 4, ["numerosi"] = 5, ["numerose"] = 5, ["decine"] = 8,
        ["alcuni"] = 3, ["alcune"] = 3, ["qualche"] = 2, ["vari"] = 3, ["varie"] = 3, ["diversi"] = 3, ["diverse"] = 3,
    };

    public static List<string> Parole(string testo)
    {
        var parole = new List<string>();
        var sb = new StringBuilder();
        foreach (var c in (testo ?? "").ToLowerInvariant() + " ")
        {
            if (char.IsLetterOrDigit(c)) { sb.Append(c); continue; }
            if (sb.Length > 0) { parole.Add(sb.ToString()); sb.Clear(); }
            if (c is '.' or ';' or ':') parole.Add(".");
        }
        return parole;
    }

    /// <summary>Elenco (voce, quantità) trovato nel testo.</summary>
    public static List<(VoceArredo Voce, int Quanti)> Arredi(string testo)
    {
        var parole = Parole(testo);
        var trovati = new Dictionary<TipoArredo, (VoceArredo, int)>();
        for (int i = 0; i < parole.Count; i++)
        {
            foreach (var (sing, plur, voceBase) in Dizionario)
            {
                var voce = voceBase;
                bool s = sing.Contains(parole[i]), p = plur.Contains(parole[i]);
                if (!s && !p) continue;
                if (voce.Tipo == TipoArredo.Falò && parole[i] == "fuoco" && (Precede(parole, i, "verde") || Precede(parole, i, "fiamme"))) continue;
                int n = s ? 1 : voce.PluraleTipico;
                for (int k = 1; k <= 3 && i - k >= 0 && parole[i - k] != "."; k++)
                    if (Numeri.TryGetValue(parole[i - k], out var q) || int.TryParse(parole[i - k], out q)) { n = q; break; }
                if (p && n == 1) n = voce.PluraleTipico;
                if (voce.Tipo == TipoArredo.Tavolo && (Precede(parole, i, "lungo") || Precede(parole, i, "grande") || Precede(parole, i, "banchetto")))
                    voce = voce with { L = 4 };
                n = Math.Clamp(n, 1, voce.MassimoAutomatico);
                if (!trovati.TryGetValue(voce.Tipo, out var prec) || prec.Item2 < n) trovati[voce.Tipo] = (voce, n);
            }
        }
        return trovati.Values.ToList();
    }

    private static bool Precede(List<string> p, int i, string parola)
    {
        for (int k = 1; k <= 2 && i - k >= 0; k++) if (p[i - k] == parola) return true;
        return false;
    }

    public static Ambiente Ambiente(string nome, string descrizione)
    {
        var t = " " + string.Join(' ', Parole(nome + " " + descrizione)) + " ";
        if (Contiene(t, "radura", "bosco", "foresta", "giardino", "cortile", "sentiero", "prato", "campo", "valle", "spiaggia", "accampamento", "cielo"))
            return Modello.Ambiente.Esterno;
        if (Contiene(t, "grotta", "caverna", "antro", "cunicolo", "galleria naturale", "stalattiti", "stalagmiti", "tana"))
            return Modello.Ambiente.Grotta;
        if (Contiene(t, "taverna", "locanda", "osteria", "capanna", "baracca", "nave", "stiva", "assi", "fienile", "magazzino"))
            return Modello.Ambiente.Legno;
        return Modello.Ambiente.Pietra;
    }

    /// <summary>Dimensioni suggerite (in quadretti) in base al tipo di luogo.</summary>
    public static (int L, int A) Dimensioni(string nome, string descrizione, Ambiente amb, bool usciteVerticali)
    {
        var t = " " + string.Join(' ', Parole(nome + " " + descrizione)) + " ";
        (int L, int A) d = (8, 6);
        if (Contiene(t, "corridoio", "cunicolo", "passaggio", "galleria", "budello")) d = usciteVerticali ? (3, 10) : (10, 3);
        else if (Contiene(t, "cella", "stanzetta", "ripostiglio", "sgabuzzino", "angusta", "angusto", "piccola", "piccolo")) d = (5, 5);
        else if (Contiene(t, "salone", "navata", "chiesa", "tempio", "cattedrale", "vasta", "vasto", "enorme", "immensa")) d = (14, 10);
        else if (Contiene(t, "sala", "refettorio", "dormitorio", "grande", "ampia", "ampio", "cripta")) d = (11, 8);
        else if (amb == Modello.Ambiente.Esterno) d = (14, 10);
        else if (amb == Modello.Ambiente.Grotta) d = (10, 8);
        return d;
    }

    private static bool Contiene(string t, params string[] parole) => parole.Any(p => t.Contains(" " + p + " "));

    public static string SenzaAccenti(string s)
    {
        var sb = new StringBuilder();
        foreach (var c in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        return sb.ToString();
    }
}
