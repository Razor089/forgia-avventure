using System.IO;
using System.Text.Json;

namespace Forgia.App;

/// <summary>Impostazioni dell'utente, in %AppData%\Forgia\impostazioni.json.</summary>
public sealed class Impostazioni
{
    public string? Interprete { get; set; }
    public string? UltimaCartella { get; set; }
    /// <summary>
    /// Disegna con la scheda video (Direct3D). Spento di serie: su alcuni sistemi d3d9.dll
    /// fa cadere WPF durante il ridimensionamento, e per l'editor il disegno software basta.
    /// </summary>
    public bool UsaSchedaVideo { get; set; }
    /// <summary>Tema dell'interfaccia: Classico (di serie), Studio o Neumorfico.</summary>
    public string? Tema { get; set; }

    private static string Percorso => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Forgia", "impostazioni.json");

    public static Impostazioni Carica()
    {
        try { return File.Exists(Percorso) ? JsonSerializer.Deserialize<Impostazioni>(File.ReadAllText(Percorso)) ?? new() : new(); }
        catch { return new(); }
    }

    public void Salva()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Percorso)!);
            File.WriteAllText(Percorso, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* non è grave */ }
    }
}

/// <summary>Dove si trovano compilatore, motore e interprete.</summary>
public static class Strumenti
{
    public static string CartellaApp => AppContext.BaseDirectory;
    public static string CartellaMotore => Path.Combine(CartellaApp, "motore");
    public static string CartellaEsempi => Path.Combine(CartellaApp, "esempi");

    public static string? Inform6()
    {
        var accanto = Path.Combine(CartellaApp, "strumenti", "inform6.exe");
        if (File.Exists(accanto)) return accanto;
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            try
            {
                var p = Path.Combine(dir.Trim(), "inform6.exe");
                if (File.Exists(p)) return p;
            }
            catch { }
        }
        return null;
    }

    public static string CartellaCompilazione(string nome) =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Forgia", "compilazione", nome);

    /// <summary>Cerca un interprete Glulx installato (Gargoyle).</summary>
    public static string? TrovaInterprete(Impostazioni imp)
    {
        if (!string.IsNullOrEmpty(imp.Interprete) && File.Exists(imp.Interprete)) return imp.Interprete;
        var candidati = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Gargoyle", "gargoyle.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Gargoyle", "gargoyle.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Gargoyle", "gargoyle.exe"),
            Path.Combine(CartellaApp, "interprete", "gargoyle.exe"),
        };
        return candidati.FirstOrDefault(File.Exists);
    }
}
