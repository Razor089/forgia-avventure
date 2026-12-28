using System.Text.Json.Serialization;

namespace Forgia.Core.Modello;

/// <summary>Tipo di pavimento/ambiente della mappa da tavolo.</summary>
public enum Ambiente { Automatico, Pietra, Legno, Grotta, Esterno }

/// <summary>Elementi disegnabili sulla mappa da tavolo.</summary>
public enum TipoArredo
{
    Tavolo, Panca, Sedia, Letto, Branda, Libreria, Armadio, Cassa, Botte, Forziere, Altare, Sarcofago, Bara,
    Colonna, Statua, Trono, Camino, Falò, Pozzo, Fontana, Acqua, Tappeto, Macerie, Ossa, Albero, Cespuglio,
    Roccia, Scale, Botola, Nicchia, Gabbia, Rastrelliera, Braciere, Ragnatela, Carro, Tenda,
    /// <summary>Arredo inventato dall'autore: nome, forma, colore e sigla si scelgono (<see cref="Arredo.Nome"/>…).</summary>
    Personalizzato
}

/// <summary>Come si disegna un arredo personalizzato, visto dall'alto.</summary>
public enum FormaArredo { Rettangolo, Ovale, Rombo }

/// <summary>Il colore di un arredo personalizzato.</summary>
public enum TintaArredo { Legno, Pietra, Metallo, Oro, Rosso, Verde, Blu, Viola, Scuro }

/// <summary>Un elemento d'arredo posizionato sulla griglia (unità = quadretti da 1,5 m).</summary>
public sealed class Arredo : Osservabile
{
    private TipoArredo _tipo;
    private int _x, _y, _larghezza = 1, _altezza = 1;
    private string _etichetta = "";
    private string? _nome, _sigla;
    private FormaArredo _forma;
    private TintaArredo _tinta;

    public TipoArredo Tipo { get => _tipo; set => Set(ref _tipo, value); }
    public int X { get => _x; set => Set(ref _x, value); }
    public int Y { get => _y; set => Set(ref _y, value); }
    public int Larghezza { get => _larghezza; set => Set(ref _larghezza, Math.Max(1, value)); }
    public int Altezza { get => _altezza; set => Set(ref _altezza, Math.Max(1, value)); }
    /// <summary>Testo facoltativo scritto accanto all'elemento (es. "Altare di Malvo").</summary>
    public string Etichetta { get => _etichetta; set => Set(ref _etichetta, value); }

    /// <summary>Solo per gli arredi personalizzati (null negli altri, così non finiscono nel file).</summary>
    public string? Nome { get => _nome; set => Set(ref _nome, value); }
    /// <summary>Una, due o tre lettere scritte al centro dell'arredo personalizzato.</summary>
    public string? Sigla { get => _sigla; set => Set(ref _sigla, value); }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public FormaArredo Forma { get => _forma; set => Set(ref _forma, value); }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public TintaArredo Tinta { get => _tinta; set => Set(ref _tinta, value); }

    /// <summary>Come chiamarlo nei menu.</summary>
    [JsonIgnore]
    public string NomeVisibile => Tipo != TipoArredo.Personalizzato ? Tipo.ToString() : string.IsNullOrWhiteSpace(Nome) ? "Arredo personalizzato" : Nome;

    public Arredo Copia() => new()
    {
        Tipo = Tipo, X = X, Y = Y, Larghezza = Larghezza, Altezza = Altezza, Etichetta = Etichetta,
        Nome = Nome, Sigla = Sigla, Forma = Forma, Tinta = Tinta,
    };
}
