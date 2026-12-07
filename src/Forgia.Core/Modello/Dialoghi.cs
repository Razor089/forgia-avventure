using System.Collections.ObjectModel;

namespace Forgia.Core.Modello;

/// <summary>Che cosa succede quando il personaggio pronuncia una battuta del dialogo.</summary>
public enum EffettoDialogo
{
    /// <summary>Nessun effetto: dopo la battuta il giocatore sceglie la risposta.</summary>
    Nessuno,
    /// <summary>La conversazione finisce dopo questa battuta.</summary>
    Fine,
    /// <summary>Consegna un oggetto al giocatore.</summary>
    DaOggetto,
    /// <summary>Si prende un oggetto dal giocatore (se ce l'ha), per esempio una consegna.</summary>
    PrendeOggetto,
    /// <summary>Dà delle monete d'oro.</summary>
    DaMonete,
    /// <summary>Si calma (con le creature guardinghe della stanza) e lascia passare.</summary>
    Pacifica,
    /// <summary>Attacca, con il suo gruppo: la conversazione finisce e comincia il combattimento.</summary>
    Attacca,
    /// <summary>Se ne va, lasciando cadere ciò che portava.</summary>
    Fugge,
    /// <summary>Apre il passaggio dell'enigma di una stanza.</summary>
    AprePassaggio,
    /// <summary>Traguardi per l'avanzamento di livello.</summary>
    Traguardi,
    /// <summary>L'avventura è vinta.</summary>
    Vittoria,
}

/// <summary>Una battuta del personaggio (PNG o mostro) e le risposte che il giocatore può dare.</summary>
public sealed class NodoDialogo : Osservabile
{
    private string _testo = "";
    private EffettoDialogo _effetto;
    private string? _oggettoId;
    private int _quantita;

    public string Id { get; set; } = NuovoId.Genera("nd");
    /// <summary>Cosa dice il personaggio (scrivi anche le virgolette, se le vuoi).</summary>
    public string Testo { get => _testo; set => Set(ref _testo, value); }
    /// <summary>Che cosa succede dopo la battuta.</summary>
    public EffettoDialogo Effetto { get => _effetto; set => Set(ref _effetto, value); }
    /// <summary>L'oggetto dato o preso, oppure la stanza di cui si apre il passaggio.</summary>
    public string? OggettoId { get => _oggettoId; set => Set(ref _oggettoId, value); }
    /// <summary>Monete d'oro o traguardi.</summary>
    public int Quantita { get => _quantita; set => Set(ref _quantita, value); }
    /// <summary>Le risposte del giocatore. Se è vuota si torna alle domande della prima battuta.</summary>
    public ObservableCollection<RispostaDialogo> Risposte { get; set; } = new();
}

/// <summary>Una risposta che il giocatore può scegliere.</summary>
public sealed class RispostaDialogo : Osservabile
{
    private string _testo = "";
    private Abilita? _prova;
    private int _cd = 12;
    private string? _successoId, _fallimentoId, _richiedeId;
    private int _costo;
    private bool _unaVolta;

    public string Id { get; set; } = NuovoId.Genera("rd");
    /// <summary>Cosa dice il giocatore (compare nell'elenco numerato).</summary>
    public string Testo { get => _testo; set => Set(ref _testo, value); }
    /// <summary>Prova di abilità da superare (nessuna se vuota).</summary>
    public Abilita? Prova { get => _prova; set => Set(ref _prova, value); }
    /// <summary>Classe Difficoltà della prova.</summary>
    public int Cd { get => _cd; set => Set(ref _cd, value); }
    /// <summary>La battuta con cui risponde il personaggio (se la prova riesce). Vuota: si torna alle domande.</summary>
    public string? SuccessoId { get => _successoId; set => Set(ref _successoId, value); }
    /// <summary>La battuta se la prova fallisce. Vuota: si torna alle domande.</summary>
    public string? FallimentoId { get => _fallimentoId; set => Set(ref _fallimentoId, value); }
    /// <summary>La risposta compare solo se il giocatore ha con sé questo oggetto.</summary>
    public string? RichiedeId { get => _richiedeId; set => Set(ref _richiedeId, value); }
    /// <summary>Monete d'oro da pagare per questa risposta.</summary>
    public int Costo { get => _costo; set => Set(ref _costo, value); }
    /// <summary>Sparisce dopo essere stata scelta.</summary>
    public bool UnaVolta { get => _unaVolta; set => Set(ref _unaVolta, value); }
}

/// <summary>Un dettaglio della scena con una descrizione propria (ESAMINA, PRENDI…).</summary>
public sealed class DettaglioScena : Osservabile
{
    private string _parole = "";
    private string _descrizione = "";
    public string Id { get; set; } = NuovoId.Genera("dt");
    /// <summary>Le parole con cui il giocatore può nominarlo, separate da virgole: "affresco, affreschi, dipinto".</summary>
    public string Parole { get => _parole; set => Set(ref _parole, value); }
    /// <summary>Cosa vede il giocatore quando lo esamina.</summary>
    public string Descrizione { get => _descrizione; set => Set(ref _descrizione, value); }
}
