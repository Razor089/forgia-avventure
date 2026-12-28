using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Forgia.Core.Modello;

public sealed class Avventura : Osservabile
{
    private string _titolo = "La mia avventura";
    private string _sottotitolo = "Un'avventura in solitaria con le regole di Dungeons & Dragons 2024";
    private string _autore = "";
    private string _introduzione = "";
    private string _testoInizio = "";
    private string _epilogo = "";
    private string? _stanzaInizialeId;
    private bool _mostraUscite = true;
    private int _livelloIniziale = 1;
    private Avanzamento _avanzamento;
    private int _trag2 = 2, _trag3 = 4, _trag4 = 7, _trag5 = 10, _trag6 = 13;

    public int VersioneFormato { get; set; } = 1;
    private TipoAvventura _tipo;
    /// <summary>Con le regole della quinta edizione (personaggio, combattimenti) o classica (punti ed enigmi).</summary>
    public TipoAvventura Tipo { get => _tipo; set => Set(ref _tipo, value); }
    [JsonIgnore] public bool Classica => Tipo == TipoAvventura.Classica;
    public string Titolo { get => _titolo; set => Set(ref _titolo, value); }
    public string Sottotitolo { get => _sottotitolo; set => Set(ref _sottotitolo, value); }
    public string Autore { get => _autore; set => Set(ref _autore, value); }
    /// <summary>Testo mostrato all'avvio, prima della creazione del personaggio.</summary>
    public string Introduzione { get => _introduzione; set => Set(ref _introduzione, value); }
    /// <summary>Testo mostrato dopo la creazione del personaggio, prima della prima stanza.</summary>
    public string TestoInizio { get => _testoInizio; set => Set(ref _testoInizio, value); }
    /// <summary>Testo finale in caso di vittoria.</summary>
    public string Epilogo { get => _epilogo; set => Set(ref _epilogo, value); }
    public string? StanzaInizialeId { get => _stanzaInizialeId; set => Set(ref _stanzaInizialeId, value); }
    /// <summary>Aggiunge in fondo a ogni descrizione l'elenco delle uscite.</summary>
    public bool MostraUscite { get => _mostraUscite; set => Set(ref _mostraUscite, value); }
    private string _codiceAggiuntivo = "";
    /// <summary>Codice Inform aggiunto in fondo al gioco (routine, oggetti, grammatica: per utenti esperti).</summary>
    public string CodiceAggiuntivo { get => _codiceAggiuntivo; set => Set(ref _codiceAggiuntivo, value); }
    /// <summary>Livello con cui l'eroe inizia l'avventura (1-6): le scelte di sottoclasse vengono chieste alla creazione.</summary>
    public int LivelloIniziale { get => _livelloIniziale; set => Set(ref _livelloIniziale, Math.Clamp(value, 1, 6)); }
    /// <summary>Traguardi: si sale alle soglie TraguardiPerLivelloN. Tappe: solo nei punti scelti. Fisso: mai.</summary>
    public Avanzamento Avanzamento { get => _avanzamento; set => Set(ref _avanzamento, value); }
    public int Traguardi2 { get => _trag2; set => Set(ref _trag2, Math.Max(0, value)); }
    public int Traguardi3 { get => _trag3; set => Set(ref _trag3, Math.Max(0, value)); }
    public int Traguardi4 { get => _trag4; set => Set(ref _trag4, Math.Max(0, value)); }
    public int Traguardi5 { get => _trag5; set => Set(ref _trag5, Math.Max(0, value)); }
    public int Traguardi6 { get => _trag6; set => Set(ref _trag6, Math.Max(0, value)); }
    /// <summary>Solo per la partita di prova: gli id delle cose che il giocatore ha con sé dall'inizio (non si salva).</summary>
    [JsonIgnore] public List<string> InTascaPerProva { get; } = new();
    [JsonIgnore] public int[] SoglieTraguardi => new[] { Traguardi2, Traguardi3, Traguardi4, Traguardi5, Traguardi6 };

    public CondizioneVittoria Vittoria { get; set; } = new();
    public ObservableCollection<Stanza> Stanze { get; set; } = new();
    public ObservableCollection<Collegamento> Collegamenti { get; set; } = new();

    public Stanza? TrovaStanza(string? id) => id is null ? null : Stanze.FirstOrDefault(s => s.Id == id);

    /// <summary>Tutte le entità, comprese quelle dentro forzieri o addosso ai mostri.</summary>
    public IEnumerable<Entita> TutteLeEntita() =>
        Stanze.SelectMany(s => s.Contenuto).SelectMany(e => e.ConDiscendenti());

    public Entita? TrovaEntita(string? id) => id is null ? null : TutteLeEntita().FirstOrDefault(e => e.Id == id);

    public IEnumerable<Collegamento> UsciteDi(Stanza s) => Collegamenti.Where(c => c.DaStanzaId == s.Id || (!c.SoloAndata && c.AStanzaId == s.Id));

    /// <summary>Direzione con cui l'uscita parte dalla stanza indicata.</summary>
    public static Direzione DirezioneDa(Collegamento c, Stanza s) => c.DaStanzaId == s.Id ? c.Direzione : c.Direzione.Opposta();

    public static string AltroCapo(Collegamento c, Stanza s) => c.DaStanzaId == s.Id ? c.AStanzaId : c.DaStanzaId;

    /// <summary>Restituisce l'oggetto/stanza che contiene l'entità (Stanza, Oggetto forziere o Mostro).</summary>
    public object? Contenitore(Entita e)
    {
        foreach (var s in Stanze)
        {
            if (s.Contenuto.Contains(e)) return s;
            foreach (var x in s.Contenuto.SelectMany(c => c.ConDiscendenti()))
                if (x.Figli().Contains(e)) return x;
        }
        return null;
    }

    public void RimuoviEntita(Entita e)
    {
        switch (Contenitore(e))
        {
            case Stanza s: s.Contenuto.Remove(e); break;
            case Oggetto o: o.Contenuto.Remove((Oggetto)e); break;
            case Mostro m: m.Bottino.Remove((Oggetto)e); break;
            case Cosa c: c.Contenuto.Remove((Cosa)e); break;
            case Persona p: p.Contenuto.Remove((Cosa)e); break;
        }
    }

    public void RimuoviStanza(Stanza s)
    {
        foreach (var c in Collegamenti.Where(c => c.DaStanzaId == s.Id || c.AStanzaId == s.Id).ToList())
            Collegamenti.Remove(c);
        Stanze.Remove(s);
        if (StanzaInizialeId == s.Id) StanzaInizialeId = Stanze.FirstOrDefault()?.Id;
    }
}

public sealed class CondizioneVittoria : Osservabile
{
    private TipoVittoria _tipo = TipoVittoria.PrendereOggetto;
    private string? _bersaglioId;
    public TipoVittoria Tipo { get => _tipo; set => Set(ref _tipo, value); }
    /// <summary>Id dell'oggetto da prendere, del mostro da sconfiggere o della stanza da raggiungere.</summary>
    public string? BersaglioId { get => _bersaglioId; set => Set(ref _bersaglioId, value); }
}

public sealed class Stanza : Osservabile
{
    private string _nome = "Nuova stanza";
    private string _descrizione = "";
    private string _testoPrimoIngresso = "";
    private double _x, _y;
    private bool _sicura, _buia, _espansa;
    private int _larghezzaMappa, _altezzaMappa;
    private Ambiente _ambiente;
    private int _traguardi = 1;
    private LivelloStanza _saleDiLivello;

    public string Id { get; set; } = NuovoId.Genera("st");
    public string Nome { get => _nome; set => Set(ref _nome, value); }
    public string Descrizione { get => _descrizione; set => Set(ref _descrizione, value); }
    /// <summary>Testo che compare solo la prima volta che il personaggio entra.</summary>
    public string TestoPrimoIngresso { get => _testoPrimoIngresso; set => Set(ref _testoPrimoIngresso, value); }
    public double X { get => _x; set => Set(ref _x, value); }
    public double Y { get => _y; set => Set(ref _y, value); }
    /// <summary>Luogo sicuro: si può fare un riposo lungo.</summary>
    public bool Sicura { get => _sicura; set => Set(ref _sicura, value); }
    /// <summary>Stanza senza luce: serve la fiaccola accesa.</summary>
    public bool Buia { get => _buia; set => Set(ref _buia, value); }
    /// <summary>Solo per l'editor: il blocco mostra il contenuto.</summary>
    public bool Espansa { get => _espansa; set => Set(ref _espansa, value); }

    public ObservableCollection<Entita> Contenuto { get; set; } = new();

    // --- Mappa da tavolo ---
    /// <summary>Larghezza della mappa in quadretti da 1,5 m (0 = automatica).</summary>
    public int LarghezzaMappa { get => _larghezzaMappa; set => Set(ref _larghezzaMappa, Math.Clamp(value, 0, 60)); }
    /// <summary>Profondità della mappa in quadretti (0 = automatica).</summary>
    public int AltezzaMappa { get => _altezzaMappa; set => Set(ref _altezzaMappa, Math.Clamp(value, 0, 60)); }
    public Ambiente Ambiente { get => _ambiente; set => Set(ref _ambiente, value); }
    /// <summary>Traguardi assegnati quando la stanza è superata (combattimento vinto o incontro risolto).</summary>
    public int Traguardi { get => _traguardi; set => Set(ref _traguardi, Math.Clamp(value, 0, 10)); }
    /// <summary>La stanza fa salire subito di livello (tappa).</summary>
    public LivelloStanza SaleDiLivello { get => _saleDiLivello; set => Set(ref _saleDiLivello, value); }
    private string _testoSuperata = "";
    /// <summary>Testo quando la stanza è superata (combattimento vinto o incontro risolto).</summary>
    public string TestoSuperata { get => _testoSuperata; set => Set(ref _testoSuperata, value); }
    private string _usciteBloccate = "";
    /// <summary>Una riga per uscita finta: «sud: Non puoi tornare senza la Reliquia.»</summary>
    public string UsciteBloccate { get => _usciteBloccate; set => Set(ref _usciteBloccate, value); }
    private string? _enigmaUscitaId;
    /// <summary>Uscita che si apre risolvendo l'enigma dei meccanismi della stanza.</summary>
    public string? EnigmaUscitaId { get => _enigmaUscitaId; set => Set(ref _enigmaUscitaId, value); }
    private string _enigmaChiusa = "";
    /// <summary>Cosa si legge provando a passare prima di risolvere l'enigma.</summary>
    public string EnigmaChiusa { get => _enigmaChiusa; set => Set(ref _enigmaChiusa, value); }
    private string _enigmaRisolto = "";
    /// <summary>Testo quando l'enigma è risolto.</summary>
    public string EnigmaRisolto { get => _enigmaRisolto; set => Set(ref _enigmaRisolto, value); }
    private string _enigmaErrore = "";
    /// <summary>Testo quando si sbaglia l'ordine (tutto torna come prima).</summary>
    public string EnigmaErrore { get => _enigmaErrore; set => Set(ref _enigmaErrore, value); }
    private string _enigmaDopo = "";
    /// <summary>Frase aggiunta alla descrizione dopo la soluzione.</summary>
    public string EnigmaDopo { get => _enigmaDopo; set => Set(ref _enigmaDopo, value); }
    private int _indizioCd;
    /// <summary>Percezione passiva necessaria per notare i mostri dormienti (0 = niente indizio).</summary>
    public int IndizioCd { get => _indizioCd; set => Set(ref _indizioCd, value); }
    private string _indizioTesto = "";
    public string IndizioTesto { get => _indizioTesto; set => Set(ref _indizioTesto, value); }
    private Direzione? _uscitaSorvegliata;
    /// <summary>Uscita sorvegliata dai mostri dormienti: si passa solo di soppiatto.</summary>
    public Direzione? UscitaSorvegliata { get => _uscitaSorvegliata; set => Set(ref _uscitaSorvegliata, value); }
    private int _cdSorvegliata = 12;
    public int CdSorvegliata { get => _cdSorvegliata; set => Set(ref _cdSorvegliata, value); }
    private string _codiceAggiuntivo = "";
    /// <summary>Proprietà Inform aggiunte alla stanza (per utenti esperti).</summary>
    public string CodiceAggiuntivo { get => _codiceAggiuntivo; set => Set(ref _codiceAggiuntivo, value); }
    /// <summary>Arredi posizionati a mano. Se è vuota, la mappa li ricava dalla descrizione.</summary>
    public ObservableCollection<Arredo> Arredi { get; set; } = new();
    /// <summary>Dettagli della scena con una descrizione propria. Le altre parole della descrizione
    /// ricevono comunque una risposta ("fa solo parte dell'ambiente") invece di "Non vedi niente del genere".</summary>
    public ObservableCollection<DettaglioScena> Dettagli { get; set; } = new();

    // --- Avventure classiche ---
    private int _punti;
    /// <summary>Punti la prima volta che il giocatore ci entra (avventure classiche).</summary>
    public int Punti { get => _punti; set => Set(ref _punti, Math.Clamp(value, 0, 1000)); }
    /// <summary>Che cosa succede facendo qualcosa in questa stanza, senza oggetto (SALTA, PREGA, un comando nuovo).</summary>
    public ObservableCollection<Reazione> Reazioni { get; set; } = new();
    /// <summary>Descrizioni diverse dopo certe reazioni o certi argomenti (avventure classiche).</summary>
    public ObservableCollection<TestoDopo> TestiDopo { get; set; } = new();
}

public sealed class Collegamento : Osservabile
{
    private Direzione _direzione;
    private bool _soloAndata;
    private Porta? _porta;

    public string Id { get; set; } = NuovoId.Genera("co");
    public string DaStanzaId { get; set; } = "";
    public string AStanzaId { get; set; } = "";
    /// <summary>Direzione con cui si esce dalla stanza di partenza (il ritorno usa l'opposta).</summary>
    public Direzione Direzione { get => _direzione; set => Set(ref _direzione, value); }
    public bool SoloAndata { get => _soloAndata; set => Set(ref _soloAndata, value); }
    public Porta? Porta { get => _porta; set => Set(ref _porta, value); }
    private bool _bloccata;
    private string _testoBloccata = "";
    /// <summary>Avventure classiche: il passaggio è chiuso finché non lo apre una reazione (e non compare tra le uscite).</summary>
    public bool Bloccata { get => _bloccata; set => Set(ref _bloccata, value); }
    /// <summary>Cosa si legge provando a passare prima.</summary>
    public string TestoBloccata { get => _testoBloccata; set => Set(ref _testoBloccata, value); }
}

public sealed class Porta : Osservabile
{
    private string _nome = "porta";
    private Genere _genere = Genere.Femminile;
    private string _descrizione = "";
    private bool _chiusaAChiave;
    private string? _chiaveId;
    private int _cdScasso = 15, _cdSfondare = 17;

    public string Id { get; set; } = NuovoId.Genera("po");
    public string Nome { get => _nome; set => Set(ref _nome, value); }
    public Genere Genere { get => _genere; set => Set(ref _genere, value); }
    public string Descrizione { get => _descrizione; set => Set(ref _descrizione, value); }
    public bool ChiusaAChiave { get => _chiusaAChiave; set => Set(ref _chiusaAChiave, value); }
    public string? ChiaveId { get => _chiaveId; set => Set(ref _chiaveId, value); }
    /// <summary>CD della prova di Rapidità di mano con gli strumenti da scasso.</summary>
    public int CdScasso { get => _cdScasso; set => Set(ref _cdScasso, value); }
    /// <summary>CD della prova di Atletica per sfondarla.</summary>
    public int CdSfondare { get => _cdSfondare; set => Set(ref _cdSfondare, value); }
    private bool _aperta;
    /// <summary>Avventure classiche: aperta all'inizio.</summary>
    public bool Aperta { get => _aperta; set => Set(ref _aperta, value); }
}

public static class NuovoId
{
    public static string Genera(string prefisso) => prefisso + "-" + Guid.NewGuid().ToString("N")[..10];
}

/// <summary>Qualsiasi cosa che sta in una stanza: oggetti, mostri, trappole.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$tipo")]
[JsonDerivedType(typeof(Oggetto), "oggetto")]
[JsonDerivedType(typeof(Mostro), "mostro")]
[JsonDerivedType(typeof(Personaggio), "personaggio")]
[JsonDerivedType(typeof(Trappola), "trappola")]
[JsonDerivedType(typeof(Cosa), "cosa")]
[JsonDerivedType(typeof(Persona), "persona")]
public abstract class Entita : Osservabile
{
    private string _nome = "";
    private Genere _genere;
    private bool _plurale, _nomeProprio;
    private string _descrizione = "";
    private string _sinonimi = "";

    public string Id { get; set; } = NuovoId.Genera("en");
    /// <summary>Nome come appare nel gioco, senza articolo ("spada arrugginita").</summary>
    public string Nome { get => _nome; set => Set(ref _nome, value); }
    public Genere Genere { get => _genere; set => Set(ref _genere, value); }
    public bool Plurale { get => _plurale; set => Set(ref _plurale, value); }
    /// <summary>Nome proprio (niente articolo: "Grisk").</summary>
    public bool NomeProprio { get => _nomeProprio; set => Set(ref _nomeProprio, value); }
    public string Descrizione { get => _descrizione; set => Set(ref _descrizione, value); }
    /// <summary>Altre parole con cui il giocatore può indicarlo, separate da spazi.</summary>
    public string Sinonimi { get => _sinonimi; set => Set(ref _sinonimi, value); }

    private int? _mappaX, _mappaY;
    /// <summary>Quadretto del segnalino sulla mappa da tavolo, se è stato spostato a mano (null = automatico).</summary>
    public int? MappaX { get => _mappaX; set => Set(ref _mappaX, value); }
    public int? MappaY { get => _mappaY; set => Set(ref _mappaY, value); }

    public virtual IEnumerable<Entita> Figli() => Enumerable.Empty<Entita>();

    public IEnumerable<Entita> ConDiscendenti()
    {
        yield return this;
        foreach (var f in Figli())
            foreach (var d in f.ConDiscendenti()) yield return d;
    }

    [JsonIgnore] public abstract string Categoria { get; }
}
