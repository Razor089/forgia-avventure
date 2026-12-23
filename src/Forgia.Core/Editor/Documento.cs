using System.ComponentModel;
using Forgia.Core.Modello;
using Forgia.Core.Salvataggio;

namespace Forgia.Core.Editor;

/// <summary>
/// L'avventura aperta nell'editor: selezione corrente, stato "modificato" e annulla/ripeti
/// (istantanee JSON prese prima di ogni modifica strutturale).
/// </summary>
public sealed class Documento
{
    private readonly Stack<string> _annulla = new();
    private readonly Stack<string> _ripeti = new();
    private object? _selezione;

    public Avventura Avventura { get; private set; }
    public string? Percorso { get; set; }
    public bool Modificato { get; private set; }
    /// <summary>Cresce a ogni modifica: la copia di recupero la usa per sapere se riscriversi.</summary>
    public int Revisione { get; private set; }

    /// <summary>Stanza, Collegamento, Entita oppure null (= proprietà dell'avventura).</summary>
    public object? Selezione
    {
        get => _selezione;
        set { if (!ReferenceEquals(_selezione, value)) { _selezione = value; SelezioneCambiata?.Invoke(); } }
    }

    /// <summary>L'elemento appena creato con un nome provvisorio: il pannello Proprietà mette il cursore sul nome, già selezionato,
    /// e poi azzera il valore.</summary>
    public object? DaNominare { get; set; }

    /// <summary>Struttura cambiata (stanze, collegamenti, contenuti): la mappa e l'albero vanno ricostruiti.</summary>
    public event Action? StrutturaCambiata;
    /// <summary>Un testo o un valore è cambiato: basta aggiornare le etichette.</summary>
    public event Action? ContenutoCambiato;
    public event Action? SelezioneCambiata;
    public event Action? StatoCambiato;

    public Documento(Avventura a) => Avventura = a;

    public bool PuoAnnullare => _annulla.Count > 0;
    public bool PuoRipetere => _ripeti.Count > 0;

    /// <summary>Esegue una modifica strutturale registrandola per l'annulla.</summary>
    public void Modifica(Action azione)
    {
        _annulla.Push(FileAvventura.Serializza(Avventura));
        if (_annulla.Count > 200) Tronca(_annulla, 200);
        _ripeti.Clear();
        azione();
        SegnaModificato();
        StrutturaCambiata?.Invoke();
    }

    /// <summary>Chiamato dal pannello delle proprietà quando cambia un valore.</summary>
    public void ValoreCambiato(object origine, PropertyChangedEventArgs e)
    {
        SegnaModificato();
        // Alcuni valori cambiano l'aspetto della mappa (nome, direzione, porta...): basta un aggiornamento leggero
        ContenutoCambiato?.Invoke();
    }

    /// <summary>Registra un'istantanea senza eseguire nulla (prima di modifiche dal pannello proprietà).</summary>
    public void Istantanea()
    {
        var json = FileAvventura.Serializza(Avventura);
        if (_annulla.Count > 0 && _annulla.Peek() == json) return;
        _annulla.Push(json);
        _ripeti.Clear();
        StatoCambiato?.Invoke();
    }

    public void Annulla()
    {
        if (!PuoAnnullare) return;
        _ripeti.Push(FileAvventura.Serializza(Avventura));
        Ripristina(_annulla.Pop());
    }

    public void Ripeti()
    {
        if (!PuoRipetere) return;
        _annulla.Push(FileAvventura.Serializza(Avventura));
        Ripristina(_ripeti.Pop());
    }

    private void Ripristina(string json)
    {
        var selId = IdDi(Selezione);
        Avventura = FileAvventura.Deserializza(json);
        _selezione = TrovaPerId(selId);
        SegnaModificato();
        StrutturaCambiata?.Invoke();
        SelezioneCambiata?.Invoke();
    }

    /// <summary>Sostituisce l'avventura (nuovo file o file aperto); <paramref name="modificata"/> per una copia recuperata, da salvare.</summary>
    public void Carica(Avventura a, string? percorso, bool modificata = false)
    {
        Avventura = a;
        Percorso = percorso;
        Modificato = modificata;
        Revisione++;
        _annulla.Clear();
        _ripeti.Clear();
        _selezione = null;
        StrutturaCambiata?.Invoke();
        SelezioneCambiata?.Invoke();
        StatoCambiato?.Invoke();
    }

    public void Salva(string percorso)
    {
        FileAvventura.Salva(Avventura, percorso);
        Percorso = percorso;
        Modificato = false;
        StatoCambiato?.Invoke();
    }

    private void SegnaModificato()
    {
        Modificato = true;
        Revisione++;
        StatoCambiato?.Invoke();
    }

    public static string? IdDi(object? o) => o switch
    {
        Stanza s => s.Id, Collegamento c => c.Id, Entita e => e.Id, _ => null
    };

    public object? TrovaPerId(string? id)
    {
        if (id == null) return null;
        return (object?)Avventura.TrovaStanza(id)
               ?? (object?)Avventura.Collegamenti.FirstOrDefault(c => c.Id == id || c.Porta?.Id == id)
               ?? Avventura.TrovaEntita(id);
    }

    private static void Tronca(Stack<string> s, int max)
    {
        var tenuti = s.Take(max).Reverse().ToList();
        s.Clear();
        foreach (var x in tenuti) s.Push(x);
    }
}
