namespace Forgia.Core.Modello;

/// <summary>Rarità di un oggetto magico, nell'ordine del motore (mg_rar). Speciale = non è magico, ma ha una scheda sua.</summary>
public enum Rarita { Speciale, Comune, NonComune, Raro, MoltoRaro, Leggendario, Artefatto }

/// <summary>Cosa succede quando il giocatore USA l'oggetto (costanti MGE_* del motore).</summary>
public enum EffettoMagico { Nessuno, Cura, PuntiFeritaTemporanei, Incantesimo, Danno, DannoATutti, Racconto, FinoAlRiposo, Antidoto }

/// <summary>Quando tornano le cariche (mg_ric).</summary>
public enum RicaricaMagica { Mai, TutteConRiposoLungo, AlcuneConRiposoLungo }

/// <summary>Il disegno della carta da stampare.</summary>
public enum Emblema { Automatico, Spada, Ascia, Martello, Mazza, Arco, Asta, Armatura, Scudo, Anello, Amuleto, Pozione, Pergamena, Bacchetta, Mantello, Stivali, Guanti, Cintura, Corona, Cappello, Gemma, Corno, Chiave, Libro, Borsa, Stella }

/// <summary>
/// La scheda di un oggetto magico (o inventato dall'autore): rarità, sintonia, bonus finché è in uso, effetto quando si usa e cariche.
/// Si può dare ad armi, armature, scudi e agli oggetti personalizzati; il motore la legge dalla classe Magico (dnd_magici.h).
/// </summary>
public sealed class SchedaMagica : Osservabile
{
    /// <summary>Bit delle classi che possono entrare in sintonia (1 &lt;&lt; CL_* del motore).</summary>
    public static readonly (int Bit, string Nome)[] NomiClassi =
    {
        (1 << 1, "barbaro"), (1 << 2, "chierico"), (1 << 3, "guerriero"), (1 << 4, "ladro"), (1 << 5, "mago"), (1 << 6, "paladino"),
        (1 << 7, "artefice"), (1 << 8, "ranger"), (1 << 9, "warlock"), (1 << 10, "monaco"),
    };
    /// <summary>Le classi che lanciano incantesimi («richiede sintonia con un incantatore»).</summary>
    public const int Incantatori = 1 << 2 | 1 << 5 | 1 << 6 | 1 << 7 | 1 << 8 | 1 << 9;

    private Rarita _rarita = Rarita.NonComune;
    /// <summary>Quanto è raro: decide il colore della carta. «Speciale» per gli oggetti non magici.</summary>
    public Rarita Rarita { get => _rarita; set => Set(ref _rarita, value); }
    private string _tipo = "";
    /// <summary>La riga del tipo sulla scheda («Anello», «Oggetto meraviglioso»); vuoto = la sceglie Forgia.</summary>
    public string Tipo { get => _tipo; set => Set(ref _tipo, value); }
    private string _testo = "";
    /// <summary>Cosa fa, come lo legge il giocatore; vuoto = Forgia scrive il testo dalle impostazioni qui sotto.</summary>
    public string Testo { get => _testo; set => Set(ref _testo, value); }
    private Emblema _emblema;
    /// <summary>Il disegno sulla carta da stampare.</summary>
    public Emblema Emblema { get => _emblema; set => Set(ref _emblema, value); }
    private bool _siIndossa;
    /// <summary>Va indossato per funzionare (anelli, mantelli, stivali); altrimenti basta portarlo con sé. Solo per gli oggetti personalizzati.</summary>
    public bool SiIndossa { get => _siIndossa; set => Set(ref _siIndossa, value); }
    private bool _sintonia;
    /// <summary>Funziona solo dopo SINTONIZZATI CON l'oggetto: al massimo tre alla volta.</summary>
    public bool Sintonia { get => _sintonia; set => Set(ref _sintonia, value); }
    private int _classi;
    /// <summary>Solo queste classi possono entrare in sintonia (niente = tutte).</summary>
    public int Classi { get => _classi; set => Set(ref _classi, value); }

    // ---- Arma ----
    private int _bonusArma;
    /// <summary>Bonus ai tiri per colpire e ai danni di quest'arma.</summary>
    public int BonusArma { get => _bonusArma; set => Set(ref _bonusArma, value); }
    private int _dannoN, _dannoD = 6;
    /// <summary>Dadi di danno in più a ogni colpo a segno (0 = niente).</summary>
    public int DannoExtraN { get => _dannoN; set => Set(ref _dannoN, value); }
    public int DannoExtraD { get => _dannoD; set => Set(ref _dannoD, value); }
    private TipoDanno _dannoTipo = TipoDanno.Fuoco;
    public TipoDanno DannoExtraTipo { get => _dannoTipo; set => Set(ref _dannoTipo, value); }
    private bool _soloNonMorti;
    /// <summary>Il danno in più vale solo contro i non morti.</summary>
    public bool SoloNonMorti { get => _soloNonMorti; set => Set(ref _soloNonMorti, value); }

    // ---- Bonus finché è in uso ----
    private int _ca, _ts, _prove, _colpire, _cd, _velocita;
    /// <summary>Bonus alla Classe Armatura.</summary>
    public int BonusCa { get => _ca; set => Set(ref _ca, value); }
    private bool _senzaArmatura;
    /// <summary>I bonus valgono solo senza armatura né scudo.</summary>
    public bool SoloSenzaArmatura { get => _senzaArmatura; set => Set(ref _senzaArmatura, value); }
    /// <summary>Bonus a tutti i tiri salvezza.</summary>
    public int BonusTiriSalvezza { get => _ts; set => Set(ref _ts, value); }
    /// <summary>Bonus a tutte le prove di abilità.</summary>
    public int BonusProve { get => _prove; set => Set(ref _prove, value); }
    /// <summary>Bonus ai tiri per colpire degli incantesimi.</summary>
    public int BonusIncantesimi { get => _colpire; set => Set(ref _colpire, value); }
    /// <summary>Bonus alla CD dei tiri salvezza contro gli incantesimi del personaggio.</summary>
    public int BonusCd { get => _cd; set => Set(ref _cd, value); }
    /// <summary>Piedi di velocità in più (10 piedi = 3 metri).</summary>
    public int BonusVelocita { get => _velocita; set => Set(ref _velocita, value); }
    private Caratteristica? _caratteristica;
    /// <summary>Porta una caratteristica a un valore fisso (se non è già più alta).</summary>
    public Caratteristica? Caratteristica { get => _caratteristica; set => Set(ref _caratteristica, value); }
    private int _punteggio = 19;
    public int Punteggio { get => _punteggio; set => Set(ref _punteggio, value); }
    private int _abilita, _resistenze;
    /// <summary>Vantaggio alle prove di queste abilità (1 &lt;&lt; <see cref="Abilita"/>).</summary>
    public int VantaggioAbilita { get => _abilita; set => Set(ref _abilita, value); }
    /// <summary>Dimezza i danni di questi tipi (1 &lt;&lt; <see cref="TipoDanno"/>).</summary>
    public int Resistenze { get => _resistenze; set => Set(ref _resistenze, value); }
    private bool _iniziativa, _niente, _luce;
    /// <summary>Vantaggio ai tiri per l'iniziativa.</summary>
    public bool VantaggioIniziativa { get => _iniziativa; set => Set(ref _iniziativa, value); }
    /// <summary>I colpi critici contro chi lo porta diventano colpi normali.</summary>
    public bool NienteCritici { get => _niente; set => Set(ref _niente, value); }
    /// <summary>Fa luce: nelle stanze buie non serve la fiaccola.</summary>
    public bool FaLuce { get => _luce; set => Set(ref _luce, value); }

    // ---- Effetto quando si usa ----
    private EffettoMagico _effetto;
    /// <summary>Cosa succede con USA (o BEVI). «Fino al riposo»: i bonus qui sopra valgono solo dopo averlo usato, fino al riposo successivo.</summary>
    public EffettoMagico Effetto { get => _effetto; set => Set(ref _effetto, value); }
    private int _dadi = 2, _facce = 4, _piu;
    public int Dadi { get => _dadi; set => Set(ref _dadi, value); }
    public int Facce { get => _facce; set => Set(ref _facce, value); }
    public int Piu { get => _piu; set => Set(ref _piu, value); }
    private TipoDanno _tipoDanno = TipoDanno.Fuoco;
    public TipoDanno TipoDanno { get => _tipoDanno; set => Set(ref _tipoDanno, value); }
    private Caratteristica? _salvezza;
    /// <summary>Tiro salvezza del nemico per dimezzare i danni.</summary>
    public Caratteristica? TiroSalvezza { get => _salvezza; set => Set(ref _salvezza, value); }
    private int _cdEffetto = 13;
    /// <summary>CD del tiro salvezza dell'effetto o dell'incantesimo; 0 = quella del personaggio.</summary>
    public int CdEffetto { get => _cdEffetto; set => Set(ref _cdEffetto, value); }
    private string? _incantesimo;
    /// <summary>L'incantesimo che l'oggetto lancia, senza consumare slot.</summary>
    public string? Incantesimo { get => _incantesimo; set => Set(ref _incantesimo, value); }
    private int _livello;
    /// <summary>Livello a cui viene lanciato (0 = il suo livello base).</summary>
    public int LivelloIncantesimo { get => _livello; set => Set(ref _livello, value); }
    private string _frase = "";
    /// <summary>Cosa legge il giocatore quando lo usa.</summary>
    public string Frase { get => _frase; set => Set(ref _frase, value); }
    private bool _consuma, _bonus;
    /// <summary>Sparisce dopo l'uso (pozioni, pergamene).</summary>
    public bool SiConsuma { get => _consuma; set => Set(ref _consuma, value); }
    /// <summary>Si usa con un'azione bonus invece che con l'azione.</summary>
    public bool AzioneBonus { get => _bonus; set => Set(ref _bonus, value); }
    private int _cariche;
    /// <summary>Quante volte si può usare prima di ricaricarlo (0 = sempre).</summary>
    public int Cariche { get => _cariche; set => Set(ref _cariche, value); }
    private RicaricaMagica _ricarica = RicaricaMagica.TutteConRiposoLungo;
    /// <summary>Quando tornano le cariche.</summary>
    public RicaricaMagica Ricarica { get => _ricarica; set => Set(ref _ricarica, value); }
}
