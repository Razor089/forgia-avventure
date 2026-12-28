using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Forgia.Core.Modello;

public sealed class Oggetto : Entita
{
    private TipoOggetto _tipo;
    private string? _modello;
    private int _valore = 10;
    private bool _chiusoAChiave;
    private string? _chiaveId;
    private int _cdScasso = 13;
    private bool _superiore;
    // Statistiche d'arma
    private int _danniN = 1, _danniD = 6, _versatileD;
    private TipoDanno _tipoDanno = TipoDanno.Tagliente;
    private int _proprieta, _padronanza, _quantita;
    // Statistiche d'armatura
    private int _caBase = 11, _caDesMax = -1, _caTipo = 1;

    public TipoOggetto Tipo { get => _tipo; set { if (Set(ref _tipo, value)) Notifica(nameof(Fragile)); } }
    /// <summary>Voce del catalogo da cui è stato creato (arma o armatura).</summary>
    public string? Modello { get => _modello; set => Set(ref _modello, value); }
    /// <summary>Monete: quante monete d'oro vale.</summary>
    public int Valore { get => _valore; set => Set(ref _valore, value); }
    /// <summary>Forziere chiuso a chiave.</summary>
    public bool ChiusoAChiave { get => _chiusoAChiave; set => Set(ref _chiusoAChiave, value); }
    public string? ChiaveId { get => _chiaveId; set => Set(ref _chiaveId, value); }
    public int CdScasso { get => _cdScasso; set => Set(ref _cdScasso, value); }
    /// <summary>Pozione di guarigione superiore (4d4+4 invece di 2d4+2).</summary>
    public bool Superiore { get => _superiore; set => Set(ref _superiore, value); }
    private bool _saleDiLivello;
    /// <summary>Prenderlo fa salire di livello (tappa).</summary>
    public bool SaleDiLivello { get => _saleDiLivello; set => Set(ref _saleDiLivello, value); }

    public int DanniN { get => _danniN; set => Set(ref _danniN, value); }
    public int DanniD { get => _danniD; set => Set(ref _danniD, value); }
    public int VersatileD { get => _versatileD; set => Set(ref _versatileD, value); }
    public TipoDanno TipoDanno { get => _tipoDanno; set => Set(ref _tipoDanno, value); }
    /// <summary>Maschera WP_* del motore.</summary>
    public int Proprieta { get => _proprieta; set => Set(ref _proprieta, value); }
    /// <summary>Costante MA_* del motore (0 = nessuna).</summary>
    public int Padronanza { get => _padronanza; set => Set(ref _padronanza, value); }
    /// <summary>Armi da lancio: quanti esemplari.</summary>
    public int Quantita { get => _quantita; set => Set(ref _quantita, value); }

    public int CaBase { get => _caBase; set => Set(ref _caBase, value); }
    /// <summary>-1 = Destrezza piena, 0 = niente Destrezza, n = massimo n.</summary>
    public int CaDesMax { get => _caDesMax; set => Set(ref _caDesMax, value); }
    /// <summary>1 leggera, 2 media, 3 pesante.</summary>
    public int CaTipo { get => _caTipo; set => Set(ref _caTipo, value); }

    // ---- Distruzione (ROMPI, FORZA: prova di Forza/Atletica, un solo tentativo) ----
    private bool _distruttibile;
    private int _cdRompere = 15;
    private string _testoDistrutto = "";
    private bool _rompereFaRumore = true;
    /// <summary>Il giocatore può romperlo con una prova di Forza (Atletica).</summary>
    public bool Distruttibile { get => _distruttibile; set => Set(ref _distruttibile, value); }
    /// <summary>CD della prova (15 = media, come la CA del legno nelle regole sugli oggetti).</summary>
    public int CdRompere { get => _cdRompere; set => Set(ref _cdRompere, value); }
    /// <summary>Cosa succede quando si rompe (vuoto = frase predefinita).</summary>
    public string TestoDistrutto { get => _testoDistrutto; set => Set(ref _testoDistrutto, value); }
    /// <summary>Il fracasso sveglia i mostri dormienti della stanza.</summary>
    public bool RompereFaRumore { get => _rompereFaRumore; set => Set(ref _rompereFaRumore, value); }

    // ---- Contenuto di un contenitore distruttibile ----
    private bool _importante;
    private bool? _fragileScelto;
    private string _testoFrantumi = "";
    /// <summary>Non si rompe mai, nemmeno se il contenitore va in pezzi (chiavi, oggetti di missione).</summary>
    public bool Importante { get => _importante; set => Set(ref _importante, value); }
    /// <summary>Scelta esplicita dell'autore; null = il valore di serie del tipo.</summary>
    public bool? FragileScelto { get => _fragileScelto; set { if (Set(ref _fragileScelto, value)) Notifica(nameof(Fragile)); } }
    /// <summary>Se il contenitore va in pezzi, ha il 50% di probabilità di rompersi.</summary>
    [JsonIgnore] public bool Fragile { get => _fragileScelto ?? FragileDiSerie(Tipo); set => FragileScelto = value; }
    /// <summary>Frase quando va in pezzi (vuoto = quella di serie del tipo).</summary>
    public string TestoFrantumi { get => _testoFrantumi; set => Set(ref _testoFrantumi, value); }

    public static bool FragileDiSerie(TipoOggetto t) => t is TipoOggetto.Pozione or TipoOggetto.AcquaSanta or TipoOggetto.FuocoAlchimista;
    /// <summary>Tipi che si possono rendere distruttibili.</summary>
    public static bool PuoEssereDistruttibile(TipoOggetto t) => t is TipoOggetto.Forziere or TipoOggetto.Scenario or TipoOggetto.Generico;

    /// <summary>Contenuto (solo forzieri).</summary>
    public ObservableCollection<Oggetto> Contenuto { get; set; } = new();

    public override IEnumerable<Entita> Figli() => Contenuto;

    [JsonIgnore]
    private int _ordine = 1;
    /// <summary>Meccanismo: posizione nella sequenza giusta (1 = il primo da attivare).</summary>
    public int Ordine { get => _ordine; set => Set(ref _ordine, value); }
    private string _testoAttivazione = "";
    /// <summary>Meccanismo: cosa succede quando lo attivi al momento giusto.</summary>
    public string TestoAttivazione { get => _testoAttivazione; set => Set(ref _testoAttivazione, value); }
    private int _fulcroCa = 12;
    public int FulcroCa { get => _fulcroCa; set => Set(ref _fulcroCa, value); }
    private int _fulcroPf = 10;
    public int FulcroPf { get => _fulcroPf; set => Set(ref _fulcroPf, value); }
    private int _fulcroCd = 14;
    /// <summary>Fulcro: CD della prova di Arcano o Atletica per spezzarlo a mani nude.</summary>
    public int FulcroCd { get => _fulcroCd; set => Set(ref _fulcroCd, value); }
    private string _fulcroTesto = "";
    /// <summary>Fulcro: cosa succede quando si spezza.</summary>
    public string FulcroTesto { get => _fulcroTesto; set => Set(ref _fulcroTesto, value); }
    private string? _fulcroLegatoId;
    /// <summary>Fulcro: mostro legato (si indebolisce quando il fulcro si spezza; se muore, il fulcro si spezza).</summary>
    public string? FulcroLegatoId { get => _fulcroLegatoId; set => Set(ref _fulcroLegatoId, value); }
    private string _fulcroTestoLegato = "";
    public string FulcroTestoLegato { get => _fulcroTestoLegato; set => Set(ref _fulcroTestoLegato, value); }
    private bool _fulcroNonMorti = true;
    /// <summary>Fulcro: spezzandolo, i non morti della stanza crollano.</summary>
    public bool FulcroNonMorti { get => _fulcroNonMorti; set => Set(ref _fulcroNonMorti, value); }
    private AzioneProva _provaAzione;
    /// <summary>Prova di abilità sull'oggetto.</summary>
    public AzioneProva ProvaAzione { get => _provaAzione; set => Set(ref _provaAzione, value); }
    private Abilita _provaAbilita = Abilita.Atletica;
    public Abilita ProvaAbilita { get => _provaAbilita; set => Set(ref _provaAbilita, value); }
    private Abilita? _provaAbilita2;
    /// <summary>Seconda abilità: si usa la migliore delle due.</summary>
    public Abilita? ProvaAbilita2 { get => _provaAbilita2; set => Set(ref _provaAbilita2, value); }
    private int _provaCd = 12;
    public int ProvaCd { get => _provaCd; set => Set(ref _provaCd, value); }
    private string _provaSuccesso = "";
    public string ProvaSuccesso { get => _provaSuccesso; set => Set(ref _provaSuccesso, value); }
    private string _provaFallimento = "";
    public string ProvaFallimento { get => _provaFallimento; set => Set(ref _provaFallimento, value); }
    private string? _provaPremioId;
    /// <summary>Oggetto contenuto che si ottiene riuscendo (resta nascosto fino ad allora).</summary>
    public string? ProvaPremioId { get => _provaPremioId; set => Set(ref _provaPremioId, value); }
    private bool _provaPremioSempre;
    /// <summary>Il premio si ottiene anche fallendo.</summary>
    public bool ProvaPremioSempre { get => _provaPremioSempre; set => Set(ref _provaPremioSempre, value); }
    private int _provaDanniN;
    public int ProvaDanniN { get => _provaDanniN; set => Set(ref _provaDanniN, value); }
    private int _provaDanniD = 6;
    public int ProvaDanniD { get => _provaDanniD; set => Set(ref _provaDanniD, value); }
    private bool _provaManoMagica;
    /// <summary>Anche l'incantesimo Mano magica fa ottenere il premio.</summary>
    public bool ProvaManoMagica { get => _provaManoMagica; set => Set(ref _provaManoMagica, value); }
    private bool _daIspirazione;
    /// <summary>Esaminarlo (o leggerlo) la prima volta dà l'Ispirazione eroica.</summary>
    public bool DaIspirazione { get => _daIspirazione; set => Set(ref _daIspirazione, value); }
    private string _testoIspirazione = "";
    public string TestoIspirazione { get => _testoIspirazione; set => Set(ref _testoIspirazione, value); }
    private string? _custoditoDaId;
    /// <summary>Non si può prendere finché questo mostro è vivo nella stanza.</summary>
    public string? CustoditoDaId { get => _custoditoDaId; set => Set(ref _custoditoDaId, value); }
    private string _testoCustodito = "";
    public string TestoCustodito { get => _testoCustodito; set => Set(ref _testoCustodito, value); }
    private string _codiceAggiuntivo = "";
    /// <summary>Proprietà Inform aggiunte all'oggetto (per utenti esperti).</summary>
    public string CodiceAggiuntivo { get => _codiceAggiuntivo; set => Set(ref _codiceAggiuntivo, value); }

    private SchedaMagica? _scheda;
    /// <summary>La scheda dell'oggetto magico o personalizzato (null = oggetto comune).</summary>
    public SchedaMagica? Scheda { get => _scheda; set => Set(ref _scheda, value); }
    /// <summary>Tipi che possono avere una scheda.</summary>
    public static bool PuoAvereScheda(TipoOggetto t) => t is TipoOggetto.Arma or TipoOggetto.Armatura or TipoOggetto.Scudo or TipoOggetto.Meraviglioso;

    public override string Categoria => Tipo switch
    {
        TipoOggetto.Meraviglioso => Scheda is { Rarita: not Rarita.Speciale } ? "Oggetto magico" : "Oggetto personalizzato",
        TipoOggetto.Generico => "Oggetto", TipoOggetto.Scenario => "Elemento di scena",
        TipoOggetto.AcquaSanta => "Acqua santa", TipoOggetto.FuocoAlchimista => "Fuoco dell'alchimista",
        TipoOggetto.Meccanismo => "Meccanismo", TipoOggetto.Fulcro => "Fulcro magico", TipoOggetto.PiedeDiPorco => "Piede di porco", TipoOggetto.Scudo => "Scudo",
        _ => Tipo.ToString()
    };
}

public class Mostro : Entita
{
    private string _modello = "";
    private Comportamento _comportamento = Comportamento.Ostile;
    private int _pf = 10, _ca = 12, _velocita = 30, _distanza = 30, _percezione = 10, _iniziativa, _gradoSfida;
    private int _for, _des, _cos, _int, _sag, _car;
    private string _nomeAttacco = "un colpo";
    private int _bonusAttacco = 3, _danniN = 1, _danniD = 6, _bonusDanni = 1, _numeroAttacchi = 1;
    private TipoDanno _tipoDanno = TipoDanno.Contundente;
    private string _nomeAttaccoDistanza = "";
    private int _bonusDistanza, _danniDistanzaN = 1, _danniDistanzaD = 6, _bonusDanniDistanza;
    private TipoDanno _tipoDannoDistanza = TipoDanno.Perforante;
    private bool _nonMorto, _umanoide, _fugaAgile, _morale, _tempraNonMorta, _inorganico;
    private int _resistenze, _vulnerabilita, _immunita;
    private string _testoMorte = "", _resti = "";
    private string _saluto = "", _ira = "", _informazioni = "", _fuga = "", _parla = "";
    private int _cdIntimidire = 13, _cdPersuadere = 15, _cdIngannare = 13, _prezzo;

    public string Modello { get => _modello; set => Set(ref _modello, value); }
    public Comportamento Comportamento { get => _comportamento; set => Set(ref _comportamento, value); }
    public int PuntiFerita { get => _pf; set => Set(ref _pf, value); }
    public int ClasseArmatura { get => _ca; set => Set(ref _ca, value); }
    /// <summary>Velocità in piedi.</summary>
    public int Velocita { get => _velocita; set => Set(ref _velocita, value); }
    /// <summary>Distanza iniziale dal personaggio, in piedi.</summary>
    public int Distanza { get => _distanza; set => Set(ref _distanza, value); }
    public int PercezionePassiva { get => _percezione; set => Set(ref _percezione, value); }
    public int Iniziativa { get => _iniziativa; set => Set(ref _iniziativa, value); }
    /// <summary>Grado sfida (0 per GS inferiore a 1). Da 2 in su il mostro è un "boss".</summary>
    public int GradoSfida { get => _gradoSfida; set => Set(ref _gradoSfida, value); }

    // Modificatori dei tiri salvezza
    public int TsForza { get => _for; set => Set(ref _for, value); }
    public int TsDestrezza { get => _des; set => Set(ref _des, value); }
    public int TsCostituzione { get => _cos; set => Set(ref _cos, value); }
    public int TsIntelligenza { get => _int; set => Set(ref _int, value); }
    public int TsSaggezza { get => _sag; set => Set(ref _sag, value); }
    public int TsCarisma { get => _car; set => Set(ref _car, value); }

    /// <summary>Con articolo: "la scimitarra", "un morso".</summary>
    public string NomeAttacco { get => _nomeAttacco; set => Set(ref _nomeAttacco, value); }
    public int BonusAttacco { get => _bonusAttacco; set => Set(ref _bonusAttacco, value); }
    public int DanniN { get => _danniN; set => Set(ref _danniN, value); }
    public int DanniD { get => _danniD; set => Set(ref _danniD, value); }
    public int BonusDanni { get => _bonusDanni; set => Set(ref _bonusDanni, value); }
    public TipoDanno TipoDanno { get => _tipoDanno; set => Set(ref _tipoDanno, value); }
    public int NumeroAttacchi { get => _numeroAttacchi; set => Set(ref _numeroAttacchi, value); }

    /// <summary>Vuoto = nessun attacco a distanza.</summary>
    public string NomeAttaccoDistanza { get => _nomeAttaccoDistanza; set => Set(ref _nomeAttaccoDistanza, value); }
    public int BonusDistanza { get => _bonusDistanza; set => Set(ref _bonusDistanza, value); }
    public int DanniDistanzaN { get => _danniDistanzaN; set => Set(ref _danniDistanzaN, value); }
    public int DanniDistanzaD { get => _danniDistanzaD; set => Set(ref _danniDistanzaD, value); }
    public int BonusDanniDistanza { get => _bonusDanniDistanza; set => Set(ref _bonusDanniDistanza, value); }
    public TipoDanno TipoDannoDistanza { get => _tipoDannoDistanza; set => Set(ref _tipoDannoDistanza, value); }

    public bool NonMorto { get => _nonMorto; set => Set(ref _nonMorto, value); }
    public bool Umanoide { get => _umanoide; set => Set(ref _umanoide, value); }
    /// <summary>Fatto di pietra, metallo o cristallo (costrutti): svantaggio al TS contro Frantumare.</summary>
    public bool Inorganico { get => _inorganico; set => Set(ref _inorganico, value); }
    /// <summary>Fuga agile: si disimpegna con un'azione bonus (goblin).</summary>
    public bool FugaAgile { get => _fugaAgile; set => Set(ref _fugaAgile, value); }
    /// <summary>Fugge quando gli alleati cadono.</summary>
    public bool Morale { get => _morale; set => Set(ref _morale, value); }
    /// <summary>Tempra non morta (zombi).</summary>
    public bool TempraNonMorta { get => _tempraNonMorta; set => Set(ref _tempraNonMorta, value); }
    private bool _saleDiLivello;
    /// <summary>Sconfiggerlo fa salire di livello (tappa).</summary>
    public bool SaleDiLivello { get => _saleDiLivello; set => Set(ref _saleDiLivello, value); }
    /// <summary>Maschere di bit: 1 &lt;&lt; TipoDanno.</summary>
    public int Resistenze { get => _resistenze; set => Set(ref _resistenze, value); }
    public int Vulnerabilita { get => _vulnerabilita; set => Set(ref _vulnerabilita, value); }
    public int Immunita { get => _immunita; set => Set(ref _immunita, value); }

    public string TestoMorte { get => _testoMorte; set => Set(ref _testoMorte, value); }
    private string _grido = "";
    /// <summary>Cosa grida quando ti vede (mostri ostili).</summary>
    public string Grido { get => _grido; set => Set(ref _grido, value); }
    private bool _inRiserva;
    /// <summary>Non è nella stanza all'inizio: compare quando un altro mostro lo evoca.</summary>
    public bool InRiserva { get => _inRiserva; set => Set(ref _inRiserva, value); }
    private string _sfida = "";
    /// <summary>Primo turno, se è lontano: questo testo e perde il turno (per esempio si pavoneggia).</summary>
    public string Sfida { get => _sfida; set => Set(ref _sfida, value); }
    private List<string> _evocaIds = new();
    // si assegna sempre una lista nuova, così la modifica passa dal setter (annulla, salvataggio, mappa)
    /// <summary>Mostri in riserva che evoca, tutti insieme, una volta sola (un negromante che rialza cinque scheletri).</summary>
    public List<string> EvocaIds { get => _evocaIds; set => Set(ref _evocaIds, value ?? new()); }
    /// <summary>Il formato fino alla 0.28.1, con un solo mostro evocato: si legge ancora dai file vecchi e si aggiunge a <see cref="EvocaIds"/>.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EvocaId
    {
        get => null;
        set { if (!string.IsNullOrEmpty(value) && !_evocaIds.Contains(value)) EvocaIds = new List<string>(_evocaIds) { value }; }
    }
    private string _evocaTesto = "";
    public string EvocaTesto { get => _evocaTesto; set => Set(ref _evocaTesto, value); }
    private string? _evocaFulcroId;
    /// <summary>Evoca solo finché questo fulcro è intatto.</summary>
    public string? EvocaFulcroId { get => _evocaFulcroId; set => Set(ref _evocaFulcroId, value); }
    private int _incantesimoUsi;
    /// <summary>Incantesimo con tiro salvezza: quante volte lo lancia (0 = nessuno).</summary>
    public int IncantesimoUsi { get => _incantesimoUsi; set => Set(ref _incantesimoUsi, value); }
    private string _incantesimoTesto = "";
    public string IncantesimoTesto { get => _incantesimoTesto; set => Set(ref _incantesimoTesto, value); }
    private Caratteristica _incantesimoTs = Caratteristica.Costituzione;
    public Caratteristica IncantesimoTs { get => _incantesimoTs; set => Set(ref _incantesimoTs, value); }
    private int _incantesimoCd = 12;
    public int IncantesimoCd { get => _incantesimoCd; set => Set(ref _incantesimoCd, value); }
    private int _incantesimoDanniN = 2;
    public int IncantesimoDanniN { get => _incantesimoDanniN; set => Set(ref _incantesimoDanniN, value); }
    private int _incantesimoDanniD = 6;
    public int IncantesimoDanniD { get => _incantesimoDanniD; set => Set(ref _incantesimoDanniD, value); }
    private TipoDanno _incantesimoTipo = TipoDanno.Veleno;
    public TipoDanno IncantesimoTipo { get => _incantesimoTipo; set => Set(ref _incantesimoTipo, value); }
    private bool _incantesimoAvvelena;
    public bool IncantesimoAvvelena { get => _incantesimoAvvelena; set => Set(ref _incantesimoAvvelena, value); }
    private int _ritirataUsi;
    /// <summary>Quando è in mischia, a volte si allontana con la magia (0 = mai).</summary>
    public int RitirataUsi { get => _ritirataUsi; set => Set(ref _ritirataUsi, value); }
    private string _ritirataTesto = "";
    public string RitirataTesto { get => _ritirataTesto; set => Set(ref _ritirataTesto, value); }
    private string _codiceAggiuntivo = "";
    /// <summary>Proprietà Inform aggiunte al mostro (per utenti esperti).</summary>
    public string CodiceAggiuntivo { get => _codiceAggiuntivo; set => Set(ref _codiceAggiuntivo, value); }
    /// <summary>Come appare il corpo ("è ridotto a un mucchio di ossa").</summary>
    public string Resti { get => _resti; set => Set(ref _resti, value); }

    // Testi sociali (guardinghi e pacifici)
    public string Saluto { get => _saluto; set => Set(ref _saluto, value); }
    public string Ira { get => _ira; set => Set(ref _ira, value); }
    public string Informazioni { get => _informazioni; set => Set(ref _informazioni, value); }
    public string Fuga { get => _fuga; set => Set(ref _fuga, value); }
    public string Parla { get => _parla; set => Set(ref _parla, value); }
    public int CdIntimidire { get => _cdIntimidire; set => Set(ref _cdIntimidire, value); }
    public int CdPersuadere { get => _cdPersuadere; set => Set(ref _cdPersuadere, value); }
    public int CdIngannare { get => _cdIngannare; set => Set(ref _cdIngannare, value); }
    /// <summary>Monete d'oro per corromperlo (0 = non accetta).</summary>
    public int Prezzo { get => _prezzo; set => Set(ref _prezzo, value); }

    /// <summary>Oggetti che porta addosso (si trovano perquisendo il corpo).</summary>
    public ObservableCollection<Oggetto> Bottino { get; set; } = new();

    /// <summary>
    /// Conversazione a scelta multipla (PARLA CON): la prima battuta apre il dialogo.
    /// Vuota: valgono i testi sociali semplici (Saluto, Parla, Informazioni…).
    /// </summary>
    public ObservableCollection<NodoDialogo> Dialogo { get; set; } = new();

    public override IEnumerable<Entita> Figli() => Bottino;

    [JsonIgnore] public override string Categoria => "Mostro";
}

/// <summary>
/// Personaggio non giocante: una creatura con statistiche (si può anche combattere),
/// pacifica di serie e pensata per parlare con il giocatore.
/// </summary>
public sealed class Personaggio : Mostro
{
    public Personaggio() { Comportamento = Comportamento.Pacifico; Distanza = 10; }
    [JsonIgnore] public override string Categoria => "Personaggio non giocante";
}

public sealed class Trappola : Entita
{
    private Direzione _direzione;
    private int _cdPercezione = 13, _cdDisinnesco = 13, _cdTiroSalvezza = 13, _cdVeleno;
    private Caratteristica _tiroSalvezza = Caratteristica.Destrezza;
    private int _danniN = 2, _danniD = 4;
    private TipoDanno _tipoDanno = TipoDanno.Perforante;
    private string _testoTrovata = "", _testoScatto = "";

    /// <summary>L'uscita della stanza protetta dalla trappola.</summary>
    public Direzione Direzione { get => _direzione; set => Set(ref _direzione, value); }
    public int CdPercezione { get => _cdPercezione; set => Set(ref _cdPercezione, value); }
    public int CdDisinnesco { get => _cdDisinnesco; set => Set(ref _cdDisinnesco, value); }
    public int CdTiroSalvezza { get => _cdTiroSalvezza; set => Set(ref _cdTiroSalvezza, value); }
    public Caratteristica TiroSalvezza { get => _tiroSalvezza; set => Set(ref _tiroSalvezza, value); }
    public int DanniN { get => _danniN; set => Set(ref _danniN, value); }
    public int DanniD { get => _danniD; set => Set(ref _danniD, value); }
    public TipoDanno TipoDanno { get => _tipoDanno; set => Set(ref _tipoDanno, value); }
    /// <summary>CD del tiro salvezza su Costituzione contro il veleno (0 = niente veleno).</summary>
    public int CdVeleno { get => _cdVeleno; set => Set(ref _cdVeleno, value); }
    public string TestoTrovata { get => _testoTrovata; set => Set(ref _testoTrovata, value); }
    public string TestoScatto { get => _testoScatto; set => Set(ref _testoScatto, value); }

    [JsonIgnore] public override string Categoria => "Trappola";
}
