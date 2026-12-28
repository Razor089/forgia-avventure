using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Forgia.Core.Modello;

namespace Forgia.Core.Mappe;

/// <summary>
/// Dove preferisce stare un arredo quando viene piazzato automaticamente. Fondo = la parete di fronte all'ingresso,
/// Accanto = attorno a un tavolo (o a un altare), Ingresso = vicino a una porta senza ostruirla.
/// </summary>
public enum Collocazione { Centro, Parete, Angolo, Sparso, File, Sotto, Fondo, Accanto, Ingresso }

public sealed record VoceArredo(TipoArredo Tipo, int L, int A, Collocazione Dove, int MassimoAutomatico = 6, int PluraleTipico = 2)
{
    /// <summary>Per ciò che non ha un disegno suo (incudine, leggio…): un arredo personalizzato con il nome scritto sotto.</summary>
    public string? Nome { get; init; }
    public FormaArredo Forma { get; init; }
    public TintaArredo Tinta { get; init; }
    /// <summary>La parete o l'angolo detti nella descrizione («contro la parete nord»).</summary>
    public Direzione? Verso { get; init; }
    /// <summary>La posizione viene dal testo, non è quella abituale dell'arredo.</summary>
    public bool Indicata { get; init; }

    public Arredo Crea(bool conNome = true) => new() { Tipo = Tipo, Larghezza = L, Altezza = A, Nome = Nome, Forma = Forma, Tinta = Tinta, Etichetta = conNome ? Nome ?? "" : "" };
}

/// <summary>
/// Ricava dimensioni, ambiente e arredi di una stanza dal testo della descrizione
/// (e dai nomi degli elementi di scena), cercando parole chiave italiane. Capisce quantità, posizioni («in un angolo»,
/// «contro la parete nord», «in fondo»), grandezze e misure; scarta paragoni («come un letto»), negazioni («non c'è un letto»),
/// materiali («tavolo di quercia») e quello che sta oltre le uscite («a sud torni al cortile»).
/// </summary>
public static class Riconoscitore
{
    private static string[] P(string parole) => parole.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    private static (string[], string[], VoceArredo) V(string sing, string plur, TipoArredo t, int l, int a, Collocazione dove, int max = 6, int tipico = 2) =>
        (P(sing), P(plur), new(t, l, a, dove, max, tipico));

    private static (string[], string[], VoceArredo) Mio(string sing, string plur, string nome, int l, int a, Collocazione dove, FormaArredo forma, TintaArredo tinta, int max = 3, int tipico = 2) =>
        (P(sing), P(plur), new(TipoArredo.Personalizzato, l, a, dove, max, tipico) { Nome = nome, Forma = forma, Tinta = tinta });

    // forme singolari e plurali → voce
    private static readonly (string[] Sing, string[] Plur, VoceArredo Voce)[] Dizionario =
    {
        V("tavolo tavola tavolaccio scrivania scrittoio banco", "tavoli tavole scrivanie scrittoi banchi tavolacci", TipoArredo.Tavolo, 2, 1, Collocazione.Centro, 4),
        V("tavolata", "tavolate", TipoArredo.Tavolo, 4, 1, Collocazione.Centro, 3),
        V("bancone", "banconi", TipoArredo.Tavolo, 3, 1, Collocazione.Fondo, 2),
        V("tavolino comodino", "tavolini comodini", TipoArredo.Tavolo, 1, 1, Collocazione.Sparso, 4),
        V("panca cassapanca divano", "panche cassapanche divani", TipoArredo.Panca, 2, 1, Collocazione.Accanto),
        V("sedia sgabello seggiola poltrona", "sedie sgabelli seggiole poltrone", TipoArredo.Sedia, 1, 1, Collocazione.Accanto, 8, 4),
        V("letto giaciglio pagliericcio", "letti giacigli pagliericci", TipoArredo.Letto, 1, 2, Collocazione.Parete, 8, 3),
        V("branda", "brande", TipoArredo.Branda, 1, 2, Collocazione.Parete, 8, 4),
        V("libreria scaffale scaffalatura mensola", "librerie scaffali scaffalature mensole libri", TipoArredo.Libreria, 2, 1, Collocazione.Parete),
        V("armadio credenza cassaforte", "armadi credenze", TipoArredo.Armadio, 2, 1, Collocazione.Parete),
        V("cassa sacco baule cesta valigia", "casse sacchi bauli ceste valigie gerle", TipoArredo.Cassa, 1, 1, Collocazione.Sparso, 6, 3),
        V("botte barile barilotto", "botti barili barilotti", TipoArredo.Botte, 1, 1, Collocazione.Angolo),
        V("forziere scrigno", "forzieri scrigni", TipoArredo.Forziere, 1, 1, Collocazione.Parete),
        V("altare", "altari", TipoArredo.Altare, 2, 1, Collocazione.Centro, 2),
        V("sarcofago", "sarcofagi", TipoArredo.Sarcofago, 1, 2, Collocazione.Centro, 4),
        V("bara feretro tomba sepolcro", "bare feretri tombe sepolcri", TipoArredo.Bara, 1, 2, Collocazione.Parete),
        V("colonna pilastro", "colonne pilastri colonnato", TipoArredo.Colonna, 1, 1, Collocazione.File, 8, 4),
        V("statua idolo", "statue idoli", TipoArredo.Statua, 1, 1, Collocazione.Parete),
        V("trono", "troni", TipoArredo.Trono, 1, 1, Collocazione.Fondo, 1),
        V("camino focolare fornace forno forgia", "camini", TipoArredo.Camino, 2, 1, Collocazione.Parete, 1),
        V("falò fuoco bivacco", "fuochi", TipoArredo.Falò, 1, 1, Collocazione.Centro, 1),
        V("pozzo pozzetto", "pozzi", TipoArredo.Pozzo, 1, 1, Collocazione.Centro, 1),
        V("fontana vasca fonte", "fontane vasche", TipoArredo.Fontana, 2, 2, Collocazione.Centro, 1),
        V("lago", "", TipoArredo.Acqua, 5, 4, Collocazione.Centro, 1),
        V("pozza stagno pozzanghera ruscello laghetto", "pozze pozzanghere acque", TipoArredo.Acqua, 2, 2, Collocazione.Sparso, 2),
        V("tappeto stuoia", "tappeti stuoie", TipoArredo.Tappeto, 3, 2, Collocazione.Sotto, 1),
        V("maceria detrito crollo", "macerie detriti rovine calcinacci", TipoArredo.Macerie, 1, 1, Collocazione.Sparso, 4, 3),
        V("osso teschio femore", "ossa teschi femori", TipoArredo.Ossa, 1, 1, Collocazione.Sparso, 4, 3),
        V("albero quercia pino faggio abete salice cipresso", "alberi querce pini faggi abeti salici cipressi bosco", TipoArredo.Albero, 2, 2, Collocazione.Parete, 8, 5),
        V("cespuglio rovo arbusto ginepro siepe aiuola", "cespugli rovi arbusti ginepri erbacce siepi aiuole", TipoArredo.Cespuglio, 1, 1, Collocazione.Sparso, 6, 4),
        V("roccia masso macigno stalagmite", "rocce massi macigni stalagmiti", TipoArredo.Roccia, 1, 1, Collocazione.Sparso, 4, 3),
        V("scala scalinata gradini", "scale", TipoArredo.Scale, 1, 2, Collocazione.Parete, 1),
        V("botola", "botole", TipoArredo.Botola, 1, 1, Collocazione.Sparso, 1),
        V("nicchia", "nicchie loculi", TipoArredo.Nicchia, 1, 1, Collocazione.Parete, 8, 6),
        V("gabbia", "gabbie", TipoArredo.Gabbia, 2, 2, Collocazione.Parete),
        V("rastrelliera", "rastrelliere", TipoArredo.Rastrelliera, 2, 1, Collocazione.Parete),
        V("braciere torcia lampada candelabro", "bracieri torce lampade candelabri candele", TipoArredo.Braciere, 1, 1, Collocazione.Angolo, 4),
        V("ragnatela", "ragnatele", TipoArredo.Ragnatela, 2, 2, Collocazione.Angolo, 2),
        V("carro carretto carrozza", "carri carretti carrozze", TipoArredo.Carro, 2, 3, Collocazione.Sparso, 1),
        V("tenda", "tende", TipoArredo.Tenda, 2, 2, Collocazione.Sparso, 3),

        Mio("incudine", "incudini", "incudine", 1, 1, Collocazione.Centro, FormaArredo.Rettangolo, TintaArredo.Metallo),
        Mio("mantice", "mantici", "mantice", 1, 1, Collocazione.Parete, FormaArredo.Ovale, TintaArredo.Legno, 1),
        Mio("leggio", "leggii", "leggio", 1, 1, Collocazione.Sparso, FormaArredo.Rombo, TintaArredo.Legno, 2),
        Mio("macina", "macine", "macina", 2, 2, Collocazione.Centro, FormaArredo.Ovale, TintaArredo.Pietra, 2),
        Mio("patibolo forca palco", "palchi", "patibolo", 3, 2, Collocazione.Centro, FormaArredo.Rettangolo, TintaArredo.Legno, 1),
        Mio("bancarella", "bancarelle", "bancarella", 2, 1, Collocazione.Sparso, FormaArredo.Rettangolo, TintaArredo.Verde, 5, 4),
        Mio("gogna", "gogne", "gogna", 1, 1, Collocazione.Centro, FormaArredo.Rettangolo, TintaArredo.Legno),
        Mio("campana", "campane", "campana", 1, 1, Collocazione.Centro, FormaArredo.Ovale, TintaArredo.Oro, 7, 3),
        Mio("cristallo", "cristalli", "cristallo", 1, 1, Collocazione.Sparso, FormaArredo.Rombo, TintaArredo.Viola, 5, 4),
        Mio("calderone paiolo pentolone", "calderoni paioli pentoloni", "calderone", 1, 1, Collocazione.Centro, FormaArredo.Ovale, TintaArredo.Scuro),
        Mio("stufa", "stufe", "stufa", 1, 1, Collocazione.Angolo, FormaArredo.Rettangolo, TintaArredo.Scuro, 2),
        Mio("specchio", "specchi", "specchio", 1, 1, Collocazione.Parete, FormaArredo.Ovale, TintaArredo.Blu),
        Mio("pianoforte clavicembalo", "", "pianoforte", 2, 1, Collocazione.Parete, FormaArredo.Rettangolo, TintaArredo.Scuro, 1),
        Mio("telaio", "telai", "telaio", 2, 1, Collocazione.Parete, FormaArredo.Rettangolo, TintaArredo.Legno),
        Mio("torchio", "torchi", "torchio", 1, 1, Collocazione.Sparso, FormaArredo.Rettangolo, TintaArredo.Legno),
        Mio("lapide", "lapidi", "lapide", 1, 1, Collocazione.Sparso, FormaArredo.Rettangolo, TintaArredo.Pietra, 6, 4),
        Mio("piedistallo obelisco cippo", "piedistalli obelischi cippi", "piedistallo", 1, 1, Collocazione.Centro, FormaArredo.Rettangolo, TintaArredo.Pietra),
        Mio("barca scialuppa zattera", "barche scialuppe zattere", "barca", 2, 3, Collocazione.Sparso, FormaArredo.Ovale, TintaArredo.Legno, 2),
        Mio("cannone", "cannoni", "cannone", 1, 2, Collocazione.Parete, FormaArredo.Rettangolo, TintaArredo.Metallo, 4, 3),
        Mio("vaso anfora giara urna damigiana", "vasi anfore giare urne damigiane", "vaso", 1, 1, Collocazione.Angolo, FormaArredo.Ovale, TintaArredo.Rosso, 4, 3),
        Mio("fieno paglia", "", "paglia", 2, 1, Collocazione.Angolo, FormaArredo.Ovale, TintaArredo.Oro, 1),
        Mio("legna", "", "legna", 2, 1, Collocazione.Parete, FormaArredo.Rettangolo, TintaArredo.Legno, 1),
        Mio("carrello vagoncino", "carrelli vagoncini", "carrello", 1, 2, Collocazione.Sparso, FormaArredo.Rettangolo, TintaArredo.Metallo),
        Mio("teca vetrina", "teche vetrine", "teca", 1, 1, Collocazione.Parete, FormaArredo.Rettangolo, TintaArredo.Blu),
        Mio("confessionale", "confessionali", "confessionale", 1, 1, Collocazione.Parete, FormaArredo.Rettangolo, TintaArredo.Legno, 2),
        Mio("inginocchiatoio", "inginocchiatoi", "inginocchiatoio", 1, 1, Collocazione.Accanto, FormaArredo.Rettangolo, TintaArredo.Rosso, 4),
        Mio("macchina macchinario", "macchine macchinari", "macchina", 3, 2, Collocazione.Centro, FormaArredo.Rettangolo, TintaArredo.Metallo, 2),
        Mio("timone", "", "timone", 1, 1, Collocazione.Fondo, FormaArredo.Ovale, TintaArredo.Legno, 1),
        Mio("cavalletto", "cavalletti", "cavalletto", 1, 1, Collocazione.Sparso, FormaArredo.Rombo, TintaArredo.Legno, 2),
        Mio("manichino", "manichini", "manichino", 1, 1, Collocazione.Parete, FormaArredo.Ovale, TintaArredo.Legno, 4, 3),
    };

    private static readonly Dictionary<string, int> Numeri = new()
    {
        ["un"] = 1, ["uno"] = 1, ["una"] = 1, ["due"] = 2, ["tre"] = 3, ["quattro"] = 4, ["cinque"] = 5, ["sei"] = 6,
        ["sette"] = 7, ["otto"] = 8, ["nove"] = 9, ["dieci"] = 10, ["undici"] = 11, ["dodici"] = 12, ["quindici"] = 15, ["venti"] = 20,
        ["trenta"] = 30, ["quaranta"] = 40, ["cinquanta"] = 50, ["cento"] = 100, ["dozzina"] = 12, ["decina"] = 10, ["coppia"] = 2, ["paio"] = 2,
        ["file"] = 6, ["fila"] = 4, ["molti"] = 4, ["molte"] = 4, ["numerosi"] = 5, ["numerose"] = 5, ["decine"] = 8, ["centinaia"] = 12,
        ["alcuni"] = 3, ["alcune"] = 3, ["qualche"] = 2, ["vari"] = 3, ["varie"] = 3, ["diversi"] = 3, ["diverse"] = 3,
    };

    // «una catasta di legna», «piena di casse»: qui il «di» non indica un materiale
    private static readonly HashSet<string> PrimaDelDi = new(P("fila file coppia paio mucchio mucchi cumulo cumuli serie decina decine dozzina centinaia gruppo catasta cataste pila pile " +
        "resti pieno piena pieni piene colmo colma ingombro ingombra coperto coperta stipato stipata circondato circondata distesa balla balle cerchio paia"));
    private static readonly HashSet<string> Grande = new(P("grande grosso grossa enorme immenso immensa gigantesco gigantesca imponente lungo lunga"));
    private static readonly HashSet<string> Mete = new(P("al allo alla all ai agli alle sul sullo sulla sull sui verso dal dallo dalla dall dai del dello della dell dei delle degli"));

    public static List<string> Parole(string testo)
    {
        var parole = new List<string>();
        var sb = new StringBuilder();
        foreach (var c in (testo ?? "").ToLowerInvariant() + " ")
        {
            if (char.IsLetterOrDigit(c)) { sb.Append(c); continue; }
            if (sb.Length > 0) { parole.Add(sb.ToString()); sb.Clear(); }
            if (c is '.' or ';' or ':' or '!' or '?') parole.Add(".");
            else if (c is ',' or '(' or ')') parole.Add(",");
        }
        return parole;
    }

    private static bool Stacco(string p) => p is "." or ",";

    // ==================================================================
    //  Arredi
    // ==================================================================

    /// <summary>Elenco (voce, quantità) trovato nel testo.</summary>
    public static List<(VoceArredo Voce, int Quanti)> Arredi(string testo)
    {
        var parole = Parole(testo);
        var trovati = new Dictionary<int, (VoceArredo Voce, int Quanti)>();
        for (int i = 0; i < parole.Count; i++)
            for (int d = 0; d < Dizionario.Length; d++)
            {
                var (sing, plur, voce) = Dizionario[d];
                bool s = sing.Contains(parole[i]), p = plur.Contains(parole[i]);
                if ((!s && !p) || DaScartare(parole, i)) continue;

                int n = s ? 1 : voce.PluraleTipico;
                for (int k = 1; k <= 3 && i - k >= 0 && !Stacco(parole[i - k]); k++)
                    if (Numeri.TryGetValue(parole[i - k], out var q) || int.TryParse(parole[i - k], out q)) { n = q; break; }
                if (p && n == 1) n = voce.PluraleTipico;
                n = Math.Clamp(n, 1, voce.MassimoAutomatico);

                bool grande = Vicino(parole, i, 2, 1, Grande.Contains) || Vicino(parole, i, 3, 0, x => x == "banchetto");
                if (grande && n <= 2 && voce.Dove != Collocazione.File)
                    voce = voce.Tipo == TipoArredo.Tavolo ? voce with { L = Math.Max(4, voce.L) }
                         : voce.L == voce.A ? voce with { L = voce.L + 1, A = voce.A + 1 }
                         : voce.L > voce.A ? voce with { L = voce.L + 1 } : voce with { A = voce.A + 1 };

                var (dove, verso) = Posizione(parole, i);
                if (dove != null && voce.Dove is not (Collocazione.File or Collocazione.Sotto)) voce = voce with { Dove = dove.Value, Verso = verso, Indicata = true };

                if (!trovati.TryGetValue(d, out var prec)) { trovati[d] = (voce, n); continue; }
                // citato più volte: vale la quantità maggiore e la prima posizione indicata
                var buona = prec.Voce.Indicata || dove == null ? prec.Voce : voce;
                trovati[d] = (buona with { L = Math.Max(prec.Voce.L, voce.L), A = Math.Max(prec.Voce.A, voce.A) }, Math.Max(prec.Quanti, n));
            }
        return trovati.OrderBy(x => x.Key).Select(x => x.Value).ToList();
    }

    private static bool Vicino(List<string> p, int i, int prima, int dopo, Func<string, bool> prova)
    {
        for (int k = 1; k <= prima && i - k >= 0 && !Stacco(p[i - k]); k++) if (prova(p[i - k])) return true;
        for (int k = 1; k <= dopo && i + k < p.Count && !Stacco(p[i + k]); k++) if (prova(p[i + k])) return true;
        return false;
    }

    /// <summary>Paragoni, negazioni, materiali e nomi di altri luoghi: la parola c'è, l'arredo no.</summary>
    private static bool DaScartare(List<string> p, int i)
    {
        string Prima(int k) => i - k >= 0 ? p[i - k] : ".";
        var w = p[i];
        if (Vicino(p, i, 4, 0, x => x is "come" or "simile" or "simili")) return true;
        if (Vicino(p, i, 3, 0, x => x == "senza")) return true;
        for (int k = 1; k <= 7 && !Stacco(Prima(k)); k++)
            if (Prima(k) == "non" && p[i - k + 1] is "c" or "ci" or "vi" or "v" or "ha" or "hanno" or "esiste" or "esistono") return true;
        if (Prima(1) is "di" or "d" && !PrimaDelDi.Contains(Prima(2))) return true;
        if (w is "fuoco" or "fuochi" && Prima(1) is "del" or "nel") return true;
        if (w == "fuoco" && (Vicino(p, i, 0, 1, x => x is "verde" or "vivo") || Vicino(p, i, 2, 0, x => x == "verde"))) return true;
        if (w is "cassa" or "botte" && Prima(1) == "a") return true;                                  // orologio a cassa, volta a botte
        if (w == "letto" && Prima(1) is "ho" or "hai" or "ha" or "hanno" or "aver") return true; // hai letto
        if (w == "colonne" && Prima(1) == "in") return true;                                          // impilati in colonne
        if (w == "roccia" && Prima(1) is "nella" or "dalla" or "alla" or "sulla" or "la") return true; // scavata nella roccia
        if (Prima(1) == "verso" || Mete.Contains(Prima(1)) && Prima(2) == "verso") return true;
        // «la porta della sala della macina»
        return Prima(1) is "del" or "della" or "dell" or "dei" or "delle" && (Prima(2) is "porta" or "portone" || Luogo(Prima(2)) != null);
    }

    /// <summary>La posizione detta nella frase, se c'è: «al centro», «in un angolo», «contro la parete nord», «in fondo», «accanto alla porta».</summary>
    private static (Collocazione?, Direzione?) Posizione(List<string> p, int i)
    {
        // prima: «Contro la parete c'è un armadio», «Al centro, la statua»
        for (int k = i - 1; k >= 0 && k >= i - 10 && p[k] != "."; k--)
        {
            if (Indizio(p, k, i) is not { } t) continue;
            int virgole = 0;
            for (int j = k + 1; j < i; j++) if (p[j] == "," && j != t.Fine) virgole++;
            if (virgole == 0) return (t.Dove, t.Verso);
            break;
        }
        // dopo: «un pozzo al centro», «due statue lungo la parete est»
        for (int k = i + 1; k < p.Count && k <= i + 7 && !Stacco(p[k]) && p[k] != "e"; k++)
            if (Indizio(p, k, i) is { } t && p[k - 1] != "a") return (t.Dove, t.Verso);
        return (null, null);
    }

    private static (Collocazione Dove, Direzione? Verso, int Fine)? Indizio(List<string> p, int k, int nome)
    {
        string Prima(int n) => k - n >= 0 ? p[k - n] : ".";
        bool Preceduta(string parole) => P(parole).Contains(Prima(1)) || P(parole).Contains(Prima(2));
        switch (p[k])
        {
            case "centro" when Preceduta("al nel"):
            case "mezzo" when Prima(1) is "in" or "nel" && Prima(2) != "a":
                return (Collocazione.Centro, null, k + 1);
            case "angolo" or "angoli":
                {
                    var (v, fine) = DirezioneDa(p, k + 1);
                    return (Collocazione.Angolo, v, fine);
                }
            case "parete" or "pareti" or "muro" or "muri" or "lato" or "lati" when Preceduta("contro lungo sul sulla sulle sui al alla alle ai nel nella nelle"):
                {
                    var (v, fine) = DirezioneDa(p, k + 1);
                    return (Collocazione.Parete, v, fine);
                }
            case "fondo" when Prima(1) is "in" or "sul" && (k + 1 >= p.Count || p[k + 1] is not ("al" or "alla" or "allo")
                                                             || k + 2 < p.Count && Luogo(p[k + 2]) != null):
                return (Collocazione.Fondo, null, k + 1);
            case "porta" or "ingresso" or "entrata" or "uscita" when Prima(2) is "accanto" or "vicino" or "presso" or "fianco":
                return (Collocazione.Ingresso, null, k + 1);
            case "nord" or "sud" or "est" or "ovest" or "nordest" or "nordovest" or "sudest" or "sudovest" when Prima(1) == "a" && k < nome:
                {
                    // «A nord c'è un altare»: contro quella parete (scale, botole e simili sono uscite, e lì decide la mappa)
                    var (v, fine) = DirezioneDa(p, k);
                    return (Collocazione.Parete, v, fine);
                }
        }
        return null;
    }

    private static (Direzione?, int Fine) DirezioneDa(List<string> p, int k)
    {
        if (k < p.Count && p[k] == "a") k++;
        if (k >= p.Count) return (null, k);
        string w = p[k], dopo = k + 1 < p.Count ? p[k + 1] : "";
        if (w is "nord" or "sud" && dopo is "est" or "ovest") { w += dopo; k++; }
        Direzione? d = w switch
        {
            "nord" or "settentrionale" => Direzione.Nord, "sud" or "meridionale" => Direzione.Sud, "est" or "orientale" => Direzione.Est,
            "ovest" or "occidentale" => Direzione.Ovest, "nordest" => Direzione.NordEst, "nordovest" => Direzione.NordOvest,
            "sudest" => Direzione.SudEst, "sudovest" => Direzione.SudOvest, _ => null
        };
        return (d, d == null ? k : k + 1);
    }

    // ==================================================================
    //  Che luogo è
    // ==================================================================

    private sealed record TipoLuogo(int L, int A, Ambiente? Ambiente);

    // il tipo di luogo dà la misura di partenza e, quando è chiaro, l'ambiente
    private static readonly Dictionary<string, TipoLuogo> Luoghi = CreaLuoghi();

    private static Dictionary<string, TipoLuogo> CreaLuoghi()
    {
        var d = new Dictionary<string, TipoLuogo>();
        void L(string parole, int l, int a, Ambiente? amb = null) { foreach (var x in P(parole)) d[x] = new(l, a, amb); }
        L("radura bosco foresta giardino cortile prato campo valle spiaggia accampamento piazza aia orto cimitero palude scogliera mercato molo giungla collina deserto riva", 14, 10, Modello.Ambiente.Esterno);
        L("sentiero strada viale vicolo ponte", 14, 6, Modello.Ambiente.Esterno);
        L("grotta caverna antro miniera", 10, 8, Modello.Ambiente.Grotta);
        L("tana", 7, 6, Modello.Ambiente.Grotta);
        L("cunicolo", 10, 3, Modello.Ambiente.Grotta);
        L("taverna locanda osteria magazzino deposito fienile stiva", 11, 8, Modello.Ambiente.Legno);
        L("capanna baracca soffitta stalla canile mulino", 8, 6, Modello.Ambiente.Legno);
        L("corridoio passaggio galleria budello condotto", 10, 3);
        L("cella stanzetta ripostiglio sgabuzzino guardaroba dispensa sacrestia", 5, 5);
        L("studio", 6, 5);
        L("salone navata chiesa tempio cattedrale arena", 14, 10);
        L("cappella", 9, 8);
        L("sala refettorio dormitorio cripta", 11, 8);
        L("stanza camera bottega cucina cantina biblioteca laboratorio fucina anticamera vestibolo atrio", 8, 6);
        return d;
    }

    private static TipoLuogo? Luogo(string parola) => Luoghi.GetValueOrDefault(parola);

    /// <summary>Le parole che parlano della stanza: senza quello che sta oltre le uscite («a est c'è la cucina») e senza i paragoni.</summary>
    private static List<string> SoloQui(List<string> p)
    {
        var qui = new List<string>();
        for (int i = 0; i < p.Count; i++)
        {
            bool dir = p[i] == "a" && i + 1 < p.Count && p[i + 1] is "nord" or "sud" or "est" or "ovest" or "nordest" or "nordovest" or "sudest" or "sudovest";
            if (dir && (i == 0 || p[i - 1] is not ("parete" or "muro" or "lato" or "angolo")) || p[i] is "come" or "senza")
                while (i < p.Count && !Stacco(p[i])) i++;
            if (i < p.Count) qui.Add(p[i]);
        }
        return qui;
    }

    /// <summary>Il primo luogo nominato (prima il nome della stanza, poi la descrizione) e la sua posizione nelle parole.</summary>
    private static (TipoLuogo Luogo, List<string> Parole, int Indice)? TrovaLuogo(string nome, string descrizione)
    {
        foreach (var testo in new[] { nome, descrizione })
        {
            var p = SoloQui(Parole(testo));
            for (int i = 0; i < p.Count; i++)
                if (Luogo(p[i]) is { } l && (i == 0 || !Mete.Contains(p[i - 1]) && p[i - 1] is not ("di" or "tra" or "fra"))) return (l, p, i);
        }
        return null;
    }

    public static Ambiente Ambiente(string nome, string descrizione)
    {
        var luogo = TrovaLuogo(nome, descrizione);
        if (luogo?.Luogo.Ambiente is { } certo) return certo;
        var t = " " + string.Join(' ', SoloQui(Parole(nome + " . " + descrizione))) + " ";
        if (luogo == null && Contiene(t, "all aperto", "cielo aperto", "aria aperta", "tetto del", "terrazza", "tra gli alberi")) return Modello.Ambiente.Esterno;
        if (Contiene(t, "stalattiti", "stalagmiti", "galleria naturale", "scavata nella roccia", "scavato nella roccia", "nella roccia viva")) return Modello.Ambiente.Grotta;
        if (Contiene(t, "nave", "assi", "veliero", "pavimento di legno", "pareti di legno", "tavolato")) return Modello.Ambiente.Legno;
        return Modello.Ambiente.Pietra;
    }

    /// <summary>La stanza è di sicuro un interno (sala, cella, taverna…): il fuoco acceso sta in un camino.</summary>
    public static bool AlChiuso(string nome, string descrizione) => TrovaLuogo(nome, descrizione) is { Luogo.Ambiente: null or Modello.Ambiente.Legno };

    /// <summary>Un luogo di culto: l'altare sta in fondo e non al centro.</summary>
    public static bool Sacro(string nome, string descrizione) =>
        Contiene(" " + string.Join(' ', SoloQui(Parole(nome + " . " + descrizione))) + " ", "chiesa", "cappella", "navata", "tempio", "santuario", "cattedrale");

    /// <summary>Dimensioni suggerite (in quadretti): le misure scritte nel testo, oppure il tipo di luogo con i suoi aggettivi.</summary>
    public static (int L, int A) Dimensioni(string nome, string descrizione, Ambiente amb, bool usciteVerticali)
    {
        if (Misure(descrizione, usciteVerticali) is { } m) return m;
        var trovato = TrovaLuogo(nome, descrizione);
        var l = trovato?.Luogo ?? (amb == Modello.Ambiente.Esterno ? new(14, 10, null) : amb == Modello.Ambiente.Grotta ? new(10, 8, null) : new(8, 6, null));
        double L = l.L, A = l.A;
        if (l.L >= 2 * l.A && usciteVerticali) (L, A) = (A, L);

        // gli aggettivi contano solo se parlano della stanza («una grande sala», «la stanza è angusta»), non di ciò che contiene
        bool Detto(string parole)
        {
            var cerca = P(parole);
            if (P(nome.ToLowerInvariant()).Any(cerca.Contains)) return true;
            var p = SoloQui(Parole(descrizione));
            for (int i = 0; i < p.Count; i++)
            {
                if (Luogo(p[i]) == null || i > 0 && Mete.Contains(p[i - 1])) continue;
                for (int k = Math.Max(0, i - 2); k <= Math.Min(p.Count - 1, i + 6); k++)
                    if (p[k] == "." && k > i) break;
                    else if (k > i + 1 && p[k] is "con" or "dove" or "in" or "un" or "una" or "il" or "la" or "le" or "i") break;
                    else if (cerca.Contains(p[k])) return true;
            }
            return false;
        }
        bool corridoio = Math.Min(L, A) <= 3;
        if (Detto("enorme immensa immenso immane sterminata sterminato gigantesca gigantesco vasta vasto vastissima")) (L, A) = (L * 1.45, A * 1.45);
        else if (Detto("grande ampia ampio spaziosa spazioso")) (L, A) = (L * 1.25, A * 1.25);
        else if (Detto("piccola piccolo angusta angusto minuscola minuscolo")) (L, A) = (L * 0.72, A * 0.72);
        if (Detto("lunga lungo") && !Detto("larga largo")) { if (L >= A) L *= 1.3; else A *= 1.3; }
        if (!corridoio && Detto("stretta stretto")) { if (L >= A && !usciteVerticali) A *= 0.6; else if (L >= A) (L, A) = (A * 0.6, L); else L *= 0.6; }
        if (Detto("rotonda rotondo circolare tonda tondo quadrata quadrato ottagonale")) L = A = Math.Round((L + A) / 2);
        return (Math.Clamp((int)Math.Round(L), 3, 22), Math.Clamp((int)Math.Round(A), 3, 18));
    }

    private static readonly Regex MisureDoppie = new(@"\b(\p{L}+|\d+)\s+(metri|passi|quadretti|piedi)?\s*per\s+(\p{L}+|\d+)(?:\s+(metri|passi|quadretti|piedi))?", RegexOptions.IgnoreCase);
    private static readonly Regex MisuraSingola = new(@"\b(lung|larg)[oahie]+\s+(?:circa\s+|quasi\s+)?(\p{L}+|\d+)\s+(metri|passi|quadretti|piedi)", RegexOptions.IgnoreCase);

    /// <summary>«sei metri per quattro», «lunga venti metri e larga tre»: misure scritte dall'autore (1 quadretto = 1,5 m, un passo = 75 cm).</summary>
    private static (int, int)? Misure(string testo, bool verticale)
    {
        static double? Quadretti(string numero, string unita)
        {
            if (!int.TryParse(numero, out var n) && !(Numeri.TryGetValue(numero.ToLowerInvariant(), out n) && n >= 1)) return null;
            return n * unita.ToLowerInvariant() switch { "metri" => 1 / 1.5, "passi" => 0.5, "piedi" => 0.2, _ => 1.0 };
        }
        static int Lato(double q) => Math.Clamp((int)Math.Round(q), 3, 24);
        testo ??= "";
        foreach (Match m in MisureDoppie.Matches(testo))
        {
            var unita = m.Groups[2].Success ? m.Groups[2].Value : m.Groups[4].Value;
            if (unita.Length == 0) continue;
            if (Quadretti(m.Groups[1].Value, unita) is { } a && Quadretti(m.Groups[3].Value, m.Groups[4].Success ? m.Groups[4].Value : unita) is { } b)
                return verticale ? (Lato(Math.Min(a, b)), Lato(Math.Max(a, b))) : (Lato(Math.Max(a, b)), Lato(Math.Min(a, b)));
        }
        double? lungo = null, largo = null;
        foreach (Match m in MisuraSingola.Matches(testo))
        {
            var q = Quadretti(m.Groups[2].Value, m.Groups[3].Value);
            if (m.Groups[1].Value.StartsWith("lung", StringComparison.OrdinalIgnoreCase)) lungo ??= q; else largo ??= q;
        }
        // una misura sola può essere quella di un tavolo o di un ponte: servono tutte e due
        if (lungo == null || largo == null) return null;
        return verticale ? (Lato(largo.Value), Lato(lungo.Value)) : (Lato(lungo.Value), Lato(largo.Value));
    }

    private static bool Contiene(string t, params string[] parole) => parole.Any(p => t.Contains(" " + p + " "));
}
