using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Forgia.Core.Modello;

namespace Forgia.Core.Salvataggio;

/// <summary>Salva e carica le avventure in formato .forgia (JSON leggibile).</summary>
public static class FileAvventura
{
    public const string Estensione = ".forgia";

    private static readonly JsonSerializerOptions Opzioni = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static string Serializza(Avventura a) => JsonSerializer.Serialize(a, Opzioni);

    public static Avventura Deserializza(string json) =>
        JsonSerializer.Deserialize<Avventura>(json, Opzioni) ?? throw new InvalidDataException("File di avventura vuoto.");

    public static void Salva(Avventura a, string percorso)
    {
        var tmp = percorso + ".tmp";
        File.WriteAllText(tmp, Serializza(a));
        File.Move(tmp, percorso, overwrite: true);
    }

    public static Avventura Carica(string percorso) => Deserializza(File.ReadAllText(percorso));
}
