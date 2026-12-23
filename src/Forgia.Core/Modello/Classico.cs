using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Forgia.Core.Modello;

/// <summary>Il genere di avventura: con le regole della quinta edizione o classica (punti ed enigmi, senza combattimenti).</summary>
public enum TipoAvventura { Dnd, Classica }

/// <summary>
/// Un oggetto delle avventure classiche: tutto ciò che il modello del mondo di Inform sa fare
/// (prendere, aprire, chiudere a chiave, accendere, indossare, mangiare, entrare…) si sceglie con le spunte.
/// </summary>
public sealed class Cosa : Entita
{
    private TipoCosa _tipo;
    private bool _fissa, _scenario, _nascosta, _assente;
    private bool _contenitore, _ripiano, _apribile, _aperta, _chiusaAChiave, _trasparente, _entrabile;
    private string? _chiaveId;
    private bool _luce, _accendibile, _accesa, _indossabile, _commestibile, _bevibile;
    private string _descrizioneIniziale = "", _testoFissa = "", _testoMangia = "";
    private int _punti;

    public TipoCosa Tipo { get => _tipo; set => Set(ref _tipo, value); }
    /// <summary>Non si può prendere (resta dov'è), ma compare nell'elenco della stanza.</summary>
    public bool Fissa { get => _fissa; set => Set(ref _fissa, value); }
    /// <summary>Fa parte della scena: non si prende e non viene elencata (va citata nella descrizione della stanza).</summary>
    public bool Scenario { get => _scenario; set => Set(ref _scenario, value); }
    /// <summary>C'è ma non si vede nell'elenco della stanza: il giocatore deve nominarla.</summary>
    public bool Nascosta { get => _nascosta; set => Set(ref _nascosta, value); }
    /// <summary>All'inizio non è nel mondo: la fa comparire una reazione.</summary>
    public bool Assente { get => _assente; set => Set(ref _assente, value); }
    /// <summary>Si possono mettere cose dentro.</summary>
    public bool Contenitore { get => _contenitore; set => Set(ref _contenitore, value); }
    /// <summary>Si possono appoggiare cose sopra (tavolo, mensola).</summary>
    public bool Ripiano { get => _ripiano; set => Set(ref _ripiano, value); }
    public bool Apribile { get => _apribile; set => Set(ref _apribile, value); }
    /// <summary>Aperta all'inizio.</summary>
    public bool Aperta { get => _aperta; set => Set(ref _aperta, value); }
    public bool ChiusaAChiave { get => _chiusaAChiave; set => Set(ref _chiusaAChiave, value); }
    /// <summary>La chiave che la apre (anche se all'inizio è aperta, per poterla richiudere).</summary>
    public string? ChiaveId { get => _chiaveId; set => Set(ref _chiaveId, value); }
    /// <summary>Contenitore di vetro: si vede cosa c'è dentro anche da chiuso.</summary>
    public bool Trasparente { get => _trasparente; set => Set(ref _trasparente, value); }
    /// <summary>Ci si può entrare o salire (letto, barca, sedia).</summary>
    public bool Entrabile { get => _entrabile; set => Set(ref _entrabile, value); }
    /// <summary>Fa luce (nelle stanze buie).</summary>
    public bool Luce { get => _luce; set => Set(ref _luce, value); }
    /// <summary>Si accende e si spegne; se fa luce, la fa solo da accesa.</summary>
    public bool Accendibile { get => _accendibile; set => Set(ref _accendibile, value); }
    /// <summary>Accesa all'inizio.</summary>
    public bool Accesa { get => _accesa; set => Set(ref _accesa, value); }
    /// <summary>Si può indossare (un indumento).</summary>
    public bool Indossabile { get => _indossabile; set => Set(ref _indossabile, value); }
    public bool Commestibile { get => _commestibile; set => Set(ref _commestibile, value); }
    public bool Bevibile { get => _bevibile; set => Set(ref _bevibile, value); }
    /// <summary>Frase che la descrive nella stanza finché nessuno la sposta ("Una lanterna pende da un gancio.").</summary>
    public string DescrizioneIniziale { get => _descrizioneIniziale; set => Set(ref _descrizioneIniziale, value); }
    /// <summary>Risposta quando il giocatore prova a prendere una cosa fissa (vuoto = frase di serie).</summary>
    public string TestoFissa { get => _testoFissa; set => Set(ref _testoFissa, value); }
    /// <summary>Cosa succede mangiandola o bevendola (vuoto = frase di serie).</summary>
    public string TestoMangia { get => _testoMangia; set => Set(ref _testoMangia, value); }
    /// <summary>Punti la prima volta che il giocatore la prende.</summary>
    public int Punti { get => _punti; set => Set(ref _punti, Math.Clamp(value, 0, 1000)); }
    private string _codiceAggiuntivo = "";
    /// <summary>Proprietà Inform aggiunte alla cosa (per esperti).</summary>
    public string CodiceAggiuntivo { get => _codiceAggiuntivo; set => Set(ref _codiceAggiuntivo, value); }

    /// <summary>Le cose dentro o sopra (contenitori e ripiani).</summary>
    public ObservableCollection<Cosa> Contenuto { get; set; } = new();
    /// <summary>Che cosa succede quando il giocatore fa qualcosa con questa cosa.</summary>
    public ObservableCollection<Reazione> Reazioni { get; set; } = new();
    /// <summary>Descrizioni diverse dopo certe reazioni o certi argomenti.</summary>
    public ObservableCollection<TestoDopo> TestiDopo { get; set; } = new();

    public override IEnumerable<Entita> Figli() => Contenuto;
    [JsonIgnore] public bool PuoContenere => Contenitore || Ripiano;
    [JsonIgnore] public override string Categoria => NomiCosa.Nome(Tipo);
}

/// <summary>Il modello da cui nasce una cosa nella casella strumenti (cambia solo le spunte di partenza e l'icona).</summary>
public enum TipoCosa { Oggetto, Contenitore, Ripiano, Chiave, Luce, Indumento, Cibo, Bevanda, Scritto, Mobile, Scenario }

public static class NomiCosa
{
    public static string Nome(TipoCosa t) => t switch
    {
        TipoCosa.Oggetto => "Oggetto", TipoCosa.Contenitore => "Contenitore", TipoCosa.Ripiano => "Ripiano (tavolo, mensola)",
        TipoCosa.Chiave => "Chiave", TipoCosa.Luce => "Fonte di luce", TipoCosa.Indumento => "Indumento", TipoCosa.Cibo => "Cibo",
        TipoCosa.Bevanda => "Bevanda", TipoCosa.Scritto => "Scritto (libro, lettera)", TipoCosa.Mobile => "Mobile fisso",
        _ => "Elemento di scena",
    };
}

/// <summary>Un personaggio delle avventure classiche: parla di argomenti, reagisce a ciò che gli si dà o si mostra.</summary>
public sealed class Persona : Entita
{
    private string _descrizioneIniziale = "", _saluto = "", _rispostaGenerica = "";
    public Persona() { Genere = Genere.Maschile; }
    /// <summary>Frase che lo descrive nella stanza ("Il guardiano sonnecchia accanto alla stufa.").</summary>
    public string DescrizioneIniziale { get => _descrizioneIniziale; set => Set(ref _descrizioneIniziale, value); }
    /// <summary>Risposta a PARLA CON (senza argomento).</summary>
    public string Saluto { get => _saluto; set => Set(ref _saluto, value); }
    /// <summary>Risposta agli argomenti che non conosce.</summary>
    public string RispostaGenerica { get => _rispostaGenerica; set => Set(ref _rispostaGenerica, value); }
    private string _codiceAggiuntivo = "";
    /// <summary>Proprietà Inform aggiunte al personaggio (per esperti).</summary>
    public string CodiceAggiuntivo { get => _codiceAggiuntivo; set => Set(ref _codiceAggiuntivo, value); }
    /// <summary>CHIEDI A … DI …, PARLA A … DI …: le parole e la risposta.</summary>
    public ObservableCollection<Argomento> Argomenti { get; set; } = new();
    /// <summary>Le cose che porta con sé.</summary>
    public ObservableCollection<Cosa> Contenuto { get; set; } = new();
    public ObservableCollection<Reazione> Reazioni { get; set; } = new();
    /// <summary>Descrizioni diverse dopo certe reazioni o certi argomenti.</summary>
    public ObservableCollection<TestoDopo> TestiDopo { get; set; } = new();

    public override IEnumerable<Entita> Figli() => Contenuto;
    [JsonIgnore] public override string Categoria => "Personaggio";
}

/// <summary>Un argomento di conversazione: CHIEDI AL GUARDIANO DEL FARO.</summary>
public sealed class Argomento : Osservabile
{
    private string _parole = "", _risposta = "";
    private int _punti;
    public string Id { get; set; } = NuovoId.Genera("ar");
    /// <summary>Le parole che lo indicano, separate da virgole: "faro, lanterna, luce".</summary>
    public string Parole { get => _parole; set => Set(ref _parole, value); }
    public string Risposta { get => _risposta; set => Set(ref _risposta, value); }
    /// <summary>Punti la prima volta che il giocatore ne parla.</summary>
    public int Punti { get => _punti; set => Set(ref _punti, Math.Clamp(value, 0, 1000)); }
}

/// <summary>
/// Un testo che cambia: dopo una reazione o un argomento la cosa, il personaggio o la stanza si descrive in un altro modo
/// (la gazza senza più l'anello nel becco). Se ne sono avvenuti più d'uno vale l'ultimo dell'elenco.
/// </summary>
public sealed class TestoDopo : Osservabile
{
    private string? _dopoId;
    private string _descrizione = "", _descrizioneIniziale = "";
    /// <summary>La reazione o l'argomento dopo cui valgono questi testi.</summary>
    public string? DopoId { get => _dopoId; set => Set(ref _dopoId, value); }
    /// <summary>La nuova descrizione (vuoto = resta quella di prima).</summary>
    public string Descrizione { get => _descrizione; set => Set(ref _descrizione, value); }
    /// <summary>Come appare nella stanza da quel momento (vuoto = resta come prima).</summary>
    public string DescrizioneIniziale { get => _descrizioneIniziale; set => Set(ref _descrizioneIniziale, value); }
}

/// <summary>Come finisce l'avventura dopo una reazione.</summary>
public enum FineReazione { Nessuna, Vittoria, Morte }

/// <summary>
/// Che cosa succede quando il giocatore fa una certa azione con una cosa, un personaggio o in una stanza:
/// un testo e, se servono, degli effetti (punti, cose che compaiono o spariscono, un passaggio che si apre…).
/// </summary>
public sealed class Reazione : Osservabile
{
    private AzioneReazione _azione = AzioneReazione.Spingere;
    private string _verbo = "", _testo = "", _testoSeManca = "";
    private string? _conId, _richiedeId, _faApparireId, _daAlGiocatoreId, _faSparireId, _apreUscitaId, _portaInId;
    private bool _unaVolta = true, _prosegue;
    private int _punti;
    private FineReazione _fine;

    public string Id { get; set; } = NuovoId.Genera("re");
    public AzioneReazione Azione { get => _azione; set => Set(ref _azione, value); }
    /// <summary>Azione personalizzata: le parole del nuovo comando, separate da virgole ("suona, rintocca"). Dire una parola: le frasi giuste ("apriti sesamo, sesamo").</summary>
    public string Verbo { get => _verbo; set => Set(ref _verbo, value); }
    /// <summary>L'altra cosa dell'azione: la chiave in APRI … CON, l'oggetto da mettere dentro, da dare o da mostrare.
    /// Vuoto = qualsiasi.</summary>
    public string? ConId { get => _conId; set => Set(ref _conId, value); }
    private bool _consumaCon;
    /// <summary>L'altra cosa dell'azione (quella data, messa o usata) sparisce dal gioco: biscotti mangiati, moneta spesa.</summary>
    public bool ConsumaCon { get => _consumaCon; set => Set(ref _consumaCon, value); }
    /// <summary>Cosa che il giocatore deve avere con sé perché la reazione avvenga.</summary>
    public string? RichiedeId { get => _richiedeId; set => Set(ref _richiedeId, value); }
    private string? _dopoId;
    /// <summary>La reazione avviene solo dopo un'altra reazione o un argomento (versare l'olio prima di accendere).</summary>
    public string? DopoId { get => _dopoId; set => Set(ref _dopoId, value); }
    /// <summary>Risposta se manca la cosa richiesta o non è ancora avvenuta la reazione precedente (vuoto = l'azione va come al solito).</summary>
    public string TestoSeManca { get => _testoSeManca; set => Set(ref _testoSeManca, value); }
    /// <summary>Avviene una volta sola; le volte dopo l'azione va come al solito.</summary>
    public bool UnaVolta { get => _unaVolta; set => Set(ref _unaVolta, value); }
    /// <summary>Che cosa legge il giocatore.</summary>
    public string Testo { get => _testo; set => Set(ref _testo, value); }
    /// <summary>Dopo il testo l'azione prosegue come al solito (per esempio la cosa viene presa davvero).</summary>
    public bool Prosegue { get => _prosegue; set => Set(ref _prosegue, value); }
    public int Punti { get => _punti; set => Set(ref _punti, Math.Clamp(value, 0, 1000)); }
    /// <summary>Una cosa o un personaggio che compare nella stanza in cui si trova il giocatore.</summary>
    public string? FaApparireId { get => _faApparireId; set => Set(ref _faApparireId, value); }
    /// <summary>Una cosa che finisce in mano al giocatore.</summary>
    public string? DaAlGiocatoreId { get => _daAlGiocatoreId; set => Set(ref _daAlGiocatoreId, value); }
    /// <summary>Una cosa o un personaggio che sparisce dal gioco (anche quella della reazione).</summary>
    public string? FaSparireId { get => _faSparireId; set => Set(ref _faSparireId, value); }
    /// <summary>Un'uscita bloccata che si apre.</summary>
    public string? ApreUscitaId { get => _apreUscitaId; set => Set(ref _apreUscitaId, value); }
    /// <summary>Il giocatore si ritrova in un'altra stanza.</summary>
    public string? PortaInId { get => _portaInId; set => Set(ref _portaInId, value); }
    public FineReazione Fine { get => _fine; set => Set(ref _fine, value); }
}

/// <summary>Le azioni a cui una cosa, un personaggio o una stanza possono reagire.</summary>
public enum AzioneReazione
{
    // su una cosa (o un personaggio)
    Esaminare, Prendere, Lasciare, Aprire, Chiudere, Spingere, Tirare, Girare, Toccare, Annusare, Ascoltare, Assaggiare,
    Mangiare, Bere, Strofinare, Schiacciare, Accendere, Spegnere, Salire, Entrare, Cercare, GuardareSotto, Agitare,
    Indossare, Togliere, Attaccare, Baciare, Svegliare, Usare,
    // con un'altra cosa
    UsareSu, AprireCon, TagliareCon, BruciareCon, ScavareCon, LegareA, MettereDentro, MettereSopra, LanciareContro,
    // a un personaggio
    Dare, Mostrare,
    // in una stanza, senza oggetto
    Saltare, Pregare, Cantare, Aspettare, Pensare, Dormire, Nuotare, AscoltareIntorno, AnnusareIntorno,
    /// <summary>Un comando nuovo, con le parole scelte dall'autore.</summary>
    Personalizzata,
    /// <summary>Dire una parola o una frase (parola d'ordine): DI' APRITI SESAMO, APRITI SESAMO, DI' … A personaggio. Le frasi sono in Verbo.</summary>
    Dire,
}

/// <summary>Come si usa un'azione: su chi agisce e quale azione Inform la scatena.</summary>
public enum UsoAzione
{
    /// <summary>VERBO cosa.</summary>
    Cosa,
    /// <summary>VERBO cosa CON altra (la reazione appartiene alla prima).</summary>
    ConStrumento,
    /// <summary>METTI altra DENTRO/SU cosa, LANCIA altra CONTRO cosa (la reazione appartiene alla seconda).</summary>
    Ricevere,
    /// <summary>DAI/MOSTRA altra A personaggio.</summary>
    APersonaggio,
    /// <summary>VERBO, senza oggetto, in una stanza.</summary>
    Stanza,
}

public static class AzioniReazione
{
    public static string Nome(this AzioneReazione a) => a switch
    {
        AzioneReazione.GuardareSotto => "guardare sotto", AzioneReazione.AprireCon => "aprire con (chiave o attrezzo)",
        AzioneReazione.TagliareCon => "tagliare (con)", AzioneReazione.BruciareCon => "bruciare (con)", AzioneReazione.ScavareCon => "scavare (con)",
        AzioneReazione.LegareA => "legare (a)", AzioneReazione.MettereDentro => "metterci dentro", AzioneReazione.MettereSopra => "metterci sopra",
        AzioneReazione.LanciareContro => "lanciarle contro", AzioneReazione.Dare => "dargli", AzioneReazione.Mostrare => "mostrargli",
        AzioneReazione.AscoltareIntorno => "ascoltare (nella stanza)", AzioneReazione.AnnusareIntorno => "annusare (nella stanza)",
        AzioneReazione.UsareSu => "usarci sopra (con)", AzioneReazione.Personalizzata => "un comando nuovo…",
        AzioneReazione.Dire => "dire una parola (parola d'ordine)…",
        _ => a.ToString().ToLowerInvariant(),
    };

    /// <summary>Esempio di comando, per il pannello.</summary>
    public static string Esempio(this AzioneReazione a) => a switch
    {
        AzioneReazione.Esaminare => "ESAMINA", AzioneReazione.Prendere => "PRENDI", AzioneReazione.Lasciare => "LASCIA",
        AzioneReazione.Aprire => "APRI", AzioneReazione.Chiudere => "CHIUDI", AzioneReazione.Spingere => "SPINGI, PREMI",
        AzioneReazione.Tirare => "TIRA", AzioneReazione.Girare => "GIRA, RUOTA", AzioneReazione.Toccare => "TOCCA",
        AzioneReazione.Annusare => "ANNUSA", AzioneReazione.Ascoltare => "ASCOLTA", AzioneReazione.Assaggiare => "ASSAGGIA",
        AzioneReazione.Mangiare => "MANGIA", AzioneReazione.Bere => "BEVI", AzioneReazione.Strofinare => "STROFINA, PULISCI",
        AzioneReazione.Schiacciare => "SCHIACCIA, STRIZZA", AzioneReazione.Accendere => "ACCENDI", AzioneReazione.Spegnere => "SPEGNI",
        AzioneReazione.Salire => "SALI SU, ARRAMPICATI", AzioneReazione.Entrare => "ENTRA", AzioneReazione.Cercare => "CERCA, FRUGA",
        AzioneReazione.GuardareSotto => "GUARDA SOTTO", AzioneReazione.Agitare => "AGITA, SCUOTI", AzioneReazione.Indossare => "INDOSSA",
        AzioneReazione.Togliere => "TOGLI", AzioneReazione.Attaccare => "ATTACCA, ROMPI", AzioneReazione.Baciare => "BACIA",
        AzioneReazione.Svegliare => "SVEGLIA", AzioneReazione.Usare => "USA", AzioneReazione.UsareSu => "USA … SU …", AzioneReazione.AprireCon => "APRI … CON …", AzioneReazione.TagliareCon => "TAGLIA … CON …",
        AzioneReazione.BruciareCon => "BRUCIA … CON …", AzioneReazione.ScavareCon => "SCAVA … CON …", AzioneReazione.LegareA => "LEGA … A …",
        AzioneReazione.MettereDentro => "METTI … NEL …", AzioneReazione.MettereSopra => "METTI … SUL …", AzioneReazione.LanciareContro => "LANCIA … CONTRO …",
        AzioneReazione.Dare => "DAI … A …", AzioneReazione.Mostrare => "MOSTRA … A …", AzioneReazione.Saltare => "SALTA",
        AzioneReazione.Pregare => "PREGA", AzioneReazione.Cantare => "CANTA", AzioneReazione.Aspettare => "ASPETTA",
        AzioneReazione.Pensare => "PENSA", AzioneReazione.Dormire => "DORMI", AzioneReazione.Nuotare => "NUOTA",
        AzioneReazione.AscoltareIntorno => "ASCOLTA", AzioneReazione.AnnusareIntorno => "ANNUSA", AzioneReazione.Dire => "DI' …", _ => "",
    };

    public static UsoAzione Uso(this AzioneReazione a) => a switch
    {
        AzioneReazione.UsareSu or AzioneReazione.AprireCon or AzioneReazione.TagliareCon or AzioneReazione.BruciareCon or AzioneReazione.ScavareCon or AzioneReazione.LegareA => UsoAzione.ConStrumento,
        AzioneReazione.MettereDentro or AzioneReazione.MettereSopra or AzioneReazione.LanciareContro => UsoAzione.Ricevere,
        AzioneReazione.Dare or AzioneReazione.Mostrare => UsoAzione.APersonaggio,
        AzioneReazione.Saltare or AzioneReazione.Pregare or AzioneReazione.Cantare or AzioneReazione.Aspettare or AzioneReazione.Pensare
            or AzioneReazione.Dormire or AzioneReazione.Nuotare or AzioneReazione.AscoltareIntorno or AzioneReazione.AnnusareIntorno
            or AzioneReazione.Dire => UsoAzione.Stanza,
        _ => UsoAzione.Cosa,
    };

    /// <summary>L'azione della libreria Inform (senza ##). Per Ricevere è l'azione del giocatore, non quella finta.</summary>
    public static string AzioneInform(this AzioneReazione a) => a switch
    {
        AzioneReazione.Esaminare => "Examine", AzioneReazione.Prendere => "Take", AzioneReazione.Lasciare => "Drop",
        AzioneReazione.Aprire => "Open", AzioneReazione.Chiudere => "Close", AzioneReazione.Spingere => "Push",
        AzioneReazione.Tirare => "Pull", AzioneReazione.Girare => "Turn", AzioneReazione.Toccare => "Touch",
        AzioneReazione.Annusare or AzioneReazione.AnnusareIntorno => "Smell", AzioneReazione.Ascoltare or AzioneReazione.AscoltareIntorno => "Listen",
        AzioneReazione.Assaggiare => "Taste", AzioneReazione.Mangiare => "Eat", AzioneReazione.Bere => "Drink",
        AzioneReazione.Strofinare => "Rub", AzioneReazione.Schiacciare => "Squeeze", AzioneReazione.Accendere => "SwitchOn",
        AzioneReazione.Spegnere => "SwitchOff", AzioneReazione.Salire => "Climb", AzioneReazione.Entrare => "Enter",
        AzioneReazione.Cercare => "Search", AzioneReazione.GuardareSotto => "LookUnder", AzioneReazione.Agitare => "Wave",
        AzioneReazione.Indossare => "Wear", AzioneReazione.Togliere => "Disrobe", AzioneReazione.Attaccare => "Attack",
        AzioneReazione.Baciare => "Kiss", AzioneReazione.Svegliare => "WakeOther", AzioneReazione.AprireCon => "Unlock",
        AzioneReazione.TagliareCon => "Cut", AzioneReazione.BruciareCon => "Burn", AzioneReazione.ScavareCon => "Dig",
        AzioneReazione.LegareA => "Tie", AzioneReazione.MettereDentro => "Insert", AzioneReazione.MettereSopra => "PutOn",
        AzioneReazione.LanciareContro => "ThrowAt", AzioneReazione.Dare => "Give", AzioneReazione.Mostrare => "Show",
        AzioneReazione.Saltare => "Jump", AzioneReazione.Pregare => "Pray", AzioneReazione.Cantare => "Sing",
        AzioneReazione.Aspettare => "Wait", AzioneReazione.Pensare => "Think", AzioneReazione.Dormire => "Sleep",
        AzioneReazione.Nuotare => "Swim", AzioneReazione.Usare => "Use", AzioneReazione.UsareSu => "UseOn", _ => "",
    };

    /// <summary>Le azioni che hanno senso per una cosa, un personaggio o una stanza.</summary>
    public static IEnumerable<AzioneReazione> PerCosa() => Enum.GetValues<AzioneReazione>()
        .Where(a => a.Uso() is UsoAzione.Cosa or UsoAzione.ConStrumento or UsoAzione.Ricevere && a is not (AzioneReazione.Baciare or AzioneReazione.Svegliare)
                    || a == AzioneReazione.Personalizzata);
    public static IEnumerable<AzioneReazione> PerPersona() => new[]
    {
        AzioneReazione.Dare, AzioneReazione.Mostrare, AzioneReazione.Esaminare, AzioneReazione.Toccare, AzioneReazione.Baciare,
        AzioneReazione.Svegliare, AzioneReazione.Attaccare, AzioneReazione.Ascoltare, AzioneReazione.Annusare, AzioneReazione.Personalizzata,
        AzioneReazione.Dire,
    };
    public static IEnumerable<AzioneReazione> PerStanza() => Enum.GetValues<AzioneReazione>().Where(a => a.Uso() == UsoAzione.Stanza || a == AzioneReazione.Personalizzata);
}
