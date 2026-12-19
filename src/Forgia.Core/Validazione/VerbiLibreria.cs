namespace Forgia.Core.Validazione;

/// <summary>
/// Le parole che sono già verbi nella grammatica di Forgia Lingua (forgialinguag.h) e delle avventure classiche
/// (forgia_classicag.h): un comando nuovo dell'autore non può usarle. Le verifiche controllano che l'elenco sia
/// aggiornato rispetto ai file della grammatica.
/// </summary>
public static class VerbiLibreria
{
    public static readonly HashSet<string> Parole = new(StringComparer.OrdinalIgnoreCase)
    {
        "componi", "digita", "pronuncia", "recita", "sussurra", "abbandona", "abbassa", "abbraccia", "abstract", "accarezza", "accendi", "accidenti", "acquista", "actions",
        "afferra", "affetta", "agita", "aiuto", "allaccia", "alza", "alzati", "ammazza", "annoda", "annusa", "apri",
        "arrampica", "arrampicati", "ascolta", "aspetta", "assaggia", "attacca", "attendi", "attiva", "attraversa",
        "avanza", "avvia", "avvisi", "avvita", "aziona", "bacia", "basta", "bestemmia", "bevi", "blocca", "breve",
        "brevissimo", "brief", "brucia", "buttati", "calati", "cammina", "canta", "carica", "cavolo", "cerca",
        "certo", "changes", "chiedi", "chiudi", "colma", "colpisci", "comandi", "combatti", "compra", "congiungi",
        "consegna", "consulta", "controlla", "copri", "corri", "corto", "crediti", "da", "daemons", "dai",
        "dannazione", "dentro", "descrivi", "dettagli", "di", "di'", "dici", "dict", "disattiva", "divora",
        "domanda", "dondola", "dormi", "dì", "entra", "esamina", "esci", "esterno", "estesa", "esteso", "fa", "fai",
        "fine", "fischia", "fissa", "fruga", "full", "fullscore", "fuori", "g", "gettati", "gira", "glklist",
        "gonear", "goto", "grida", "guarda", "gusta", "help", "i", "imposta", "impreca", "in", "incendia", "indossa",
        "infila", "inserisci", "inv", "inventario", "istruzioni", "l", "lancia", "lascia", "lecca", "lega", "leggi",
        "load", "long", "lotta", "lucida", "lungo", "luoghi", "lustra", "maledici", "mangia", "manovra", "medita",
        "merda", "messages", "metti", "modalita", "modalità", "mostra", "muovi", "normal", "normale", "noscript",
        "notifica", "notify", "nouns", "nuota", "objects", "odora", "offri", "oggetti", "oscilla", "paga", "palpa",
        "parla", "pela", "pensa", "perdono", "picchia", "places", "porgi", "posa", "posti", "prega", "premi",
        "prendi", "presenta", "pronomi", "pronouns", "pulisci", "punteggio", "punti", "purloin", "q", "quit",
        "raccogli", "racconta", "random", "recording", "registra", "regola", "replay", "restart", "restore",
        "riavvia", "ricomincia", "riempi", "rifletti", "rileggi", "rimuovi", "riprendi", "rispondi", "risvegliati",
        "rompi", "routines", "rovescia", "ruota", "sali", "salta", "saluta", "salva", "save", "sblocca", "sbuccia",
        "scala", "scassina", "scava", "scendi", "schiaccia", "scope", "scopri", "score", "script", "scuoti", "scusa",
        "scusami", "sdraiati", "senti", "serra", "sfonda", "sfronda", "short", "showdict", "showobj", "showverb",
        "si", "siedi", "siediti", "soffia", "solleva", "sonnecchia", "sorseggia", "spacca", "spegni", "spiacente",
        "spingi", "spolvera", "sposta", "spremi", "stai", "stenditi", "strappa", "stringi", "strofina", "superbrief",
        "sveglia", "svegliati", "sventola", "svita", "svuota", "sì", "taglia", "tasta", "timers", "tira", "tocca",
        "togli", "trace", "trangugia", "transcript", "trascina", "trascrizione", "trasferisci", "trasporta", "tree",
        "trova", "tuffati", "uccidi", "uffa", "unisci", "unscript", "urla", "uscire", "va", "vai", "vedi", "verbose",
        "verifica", "verify", "versa", "version", "versione", "veste", "vestiti", "x", "z",
        "usa", "utilizza", "adopera", "applica", "segui", "insegui",
    };
}
