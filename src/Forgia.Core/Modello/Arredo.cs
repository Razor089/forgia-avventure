namespace Forgia.Core.Modello;

/// <summary>Tipo di pavimento/ambiente della mappa da tavolo.</summary>
public enum Ambiente { Automatico, Pietra, Legno, Grotta, Esterno }

/// <summary>Elementi disegnabili sulla mappa da tavolo.</summary>
public enum TipoArredo
{
    Tavolo, Panca, Sedia, Letto, Branda, Libreria, Armadio, Cassa, Botte, Forziere, Altare, Sarcofago, Bara,
    Colonna, Statua, Trono, Camino, Falò, Pozzo, Fontana, Acqua, Tappeto, Macerie, Ossa, Albero, Cespuglio,
    Roccia, Scale, Botola, Nicchia, Gabbia, Rastrelliera, Braciere, Ragnatela, Carro, Tenda
}

/// <summary>Un elemento d'arredo posizionato sulla griglia (unità = quadretti da 1,5 m).</summary>
public sealed class Arredo : Osservabile
{
    private TipoArredo _tipo;
    private int _x, _y, _larghezza = 1, _altezza = 1;
    private string _etichetta = "";

    public TipoArredo Tipo { get => _tipo; set => Set(ref _tipo, value); }
    public int X { get => _x; set => Set(ref _x, value); }
    public int Y { get => _y; set => Set(ref _y, value); }
    public int Larghezza { get => _larghezza; set => Set(ref _larghezza, Math.Max(1, value)); }
    public int Altezza { get => _altezza; set => Set(ref _altezza, Math.Max(1, value)); }
    /// <summary>Testo facoltativo scritto accanto all'elemento (es. "Altare di Malvo").</summary>
    public string Etichetta { get => _etichetta; set => Set(ref _etichetta, value); }

    public Arredo Copia() => new() { Tipo = Tipo, X = X, Y = Y, Larghezza = Larghezza, Altezza = Altezza, Etichetta = Etichetta };
}
