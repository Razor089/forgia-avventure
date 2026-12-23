using System.Diagnostics;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace Forgia.Mac;

/// <summary>Impostazioni dell'utente (~/Library/Application Support/Forgia/impostazioni.json).</summary>
public sealed class Impostazioni
{
    public string? Interprete { get; set; }
    public string? UltimaCartella { get; set; }
    /// <summary>Tema dell'interfaccia: Classico (di serie), Standard, Studio o Neumorfico.</summary>
    public string? Tema { get; set; }
    /// <summary>All'avvio cerca su GitHub una nuova versione di Forgia.</summary>
    public bool CercaAggiornamenti { get; set; } = true;
    /// <summary>All'avvio mostra la finestra «Nuovo progetto» per scegliere che avventura creare.</summary>
    public bool MostraNuovoProgetto { get; set; } = true;
    /// <summary>Larghezza del pannello Proprietà, com'era alla chiusura (null = quella di serie).</summary>
    public double? LarghezzaProprieta { get; set; }
    /// <summary>Le ultime avventure aperte o salvate, dalla più recente (File → Avventure recenti).</summary>
    public List<string> Recenti { get; set; } = new();

    public static string Cartella => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Forgia");
    private static string Percorso => Path.Combine(Cartella, "impostazioni.json");

    public static Impostazioni Carica()
    {
        try { return File.Exists(Percorso) ? JsonSerializer.Deserialize<Impostazioni>(File.ReadAllText(Percorso)) ?? new() : new(); }
        catch { return new(); }
    }

    public void Salva()
    {
        try { Directory.CreateDirectory(Cartella); File.WriteAllText(Percorso, JsonSerializer.Serialize(this)); } catch { }
    }
}

/// <summary>Compilatore, motore, interprete e apertura di file sul Mac.</summary>
public static class Strumenti
{
    public static string CartellaApp => AppContext.BaseDirectory;
    public static string CartellaMotore => Path.Combine(CartellaApp, "motore");
    public static string CartellaEsempi => Path.Combine(CartellaApp, "esempi");
    public static string CartellaCompilazione(string nome) => Path.Combine(Impostazioni.Cartella, "compilazione", nome);

    public static string? Inform6()
    {
        foreach (var nome in new[] { "inform6", "inform6.exe" })
        {
            var p = Path.Combine(CartellaApp, "strumenti", nome);
            if (File.Exists(p)) return p;
        }
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            var p = Path.Combine(dir, "inform6");
            if (File.Exists(p)) return p;
        }
        return null;
    }

    /// <summary>Interprete Glulx: quello scelto dall'utente o Gargoyle nelle Applicazioni.</summary>
    public static string? TrovaInterprete(Impostazioni imp)
    {
        if (!string.IsNullOrEmpty(imp.Interprete) && (File.Exists(imp.Interprete) || Directory.Exists(imp.Interprete))) return imp.Interprete;
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        foreach (var p in new[] { "/Applications/Gargoyle.app", Path.Combine(home, "Applications", "Gargoyle.app"), "/Applications/Lectrote.app" })
            if (Directory.Exists(p)) return p;
        return null;
    }

    /// <summary>Apre un file o un indirizzo con l'applicazione predefinita (open su macOS).</summary>
    public static void Apri(string percorso)
    {
        if (OperatingSystem.IsMacOS()) Process.Start("open", new[] { percorso });
        else if (OperatingSystem.IsWindows()) Process.Start(new ProcessStartInfo(percorso) { UseShellExecute = true });
        else Process.Start("xdg-open", new[] { percorso });
    }

    /// <summary>Avvia il gioco nell'interprete (una .app su macOS, un eseguibile altrove).</summary>
    public static void Gioca(string interprete, string gioco)
    {
        if (OperatingSystem.IsMacOS() && interprete.EndsWith(".app", StringComparison.OrdinalIgnoreCase))
            Process.Start("open", new[] { "-a", interprete, gioco });
        else
            Process.Start(new ProcessStartInfo(interprete) { ArgumentList = { gioco }, UseShellExecute = false });
    }
}

/// <summary>Finestre di dialogo semplici (Avalonia non ha MessageBox).</summary>
public static class Dialoghi
{
    public static async Task<string?> Chiedi(Window owner, string titolo, string testo, params string[] pulsanti)
    {
        string? scelta = null;
        var w = new Window
        {
            Title = titolo, Width = 480, SizeToContent = SizeToContent.Height, CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = Tema.TexPergamena,
        };
        var riga = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 16, 0, 0) };
        foreach (var p in pulsanti.Length == 0 ? new[] { "OK" } : pulsanti)
        {
            var b = new Button { Content = p, MinWidth = 80, HorizontalContentAlignment = HorizontalAlignment.Center };
            b.Click += (_, _) => { scelta = p; w.Close(); };
            riga.Children.Add(b);
        }
        w.Content = new StackPanel
        {
            Margin = new Thickness(18),
            Children =
            {
                new TextBlock { Text = testo, TextWrapping = TextWrapping.Wrap, Foreground = Tema.Inchiostro, FontFamily = Tema.Testo, FontSize = 14 },
                riga,
            }
        };
        await w.ShowDialog(owner);
        return scelta;
    }

    public static Task Messaggio(Window owner, string testo) => Chiedi(owner, "Forgia", testo, "OK");

    public static async Task<string?> Testo(Window owner, string domanda, string valore)
    {
        string? risultato = null;
        var tb = new TextBox { Text = valore, MinWidth = 320, Margin = new Thickness(0, 8, 0, 0) };
        var ok = new Button { Content = "OK", MinWidth = 80, IsDefault = true };
        var annulla = new Button { Content = "Annulla", MinWidth = 80, IsCancel = true };
        var w = new Window
        {
            Title = "Forgia", SizeToContent = SizeToContent.WidthAndHeight, CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = Tema.TexPergamena,
        };
        ok.Click += (_, _) => { risultato = tb.Text ?? ""; w.Close(); };
        annulla.Click += (_, _) => w.Close();
        w.Content = new StackPanel
        {
            Margin = new Thickness(16),
            Children =
            {
                new TextBlock { Text = domanda, Foreground = Tema.Inchiostro },
                tb,
                new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 12, 0, 0), Children = { ok, annulla } },
            }
        };
        w.Opened += (_, _) => { tb.Focus(); tb.SelectAll(); };
        await w.ShowDialog(owner);
        return risultato;
    }

    public static async Task<string?> ApriFile(Window owner, string titolo, string descrizione, string estensione, string? cartella)
    {
        var opz = new FilePickerOpenOptions
        {
            Title = titolo, AllowMultiple = false,
            FileTypeFilter = new[] { new FilePickerFileType(descrizione) { Patterns = new[] { "*." + estensione } } },
        };
        if (cartella != null && Directory.Exists(cartella))
            opz.SuggestedStartLocation = await owner.StorageProvider.TryGetFolderFromPathAsync(cartella);
        var file = await owner.StorageProvider.OpenFilePickerAsync(opz);
        return file.Count > 0 ? file[0].TryGetLocalPath() : null;
    }

    public static async Task<string?> SalvaFile(Window owner, string titolo, string descrizione, string estensione, string nome, string? cartella)
    {
        var opz = new FilePickerSaveOptions
        {
            Title = titolo, SuggestedFileName = nome, DefaultExtension = estensione, ShowOverwritePrompt = true,
            FileTypeChoices = new[] { new FilePickerFileType(descrizione) { Patterns = new[] { "*." + estensione } } },
        };
        if (cartella != null && Directory.Exists(cartella))
            opz.SuggestedStartLocation = await owner.StorageProvider.TryGetFolderFromPathAsync(cartella);
        var file = await owner.StorageProvider.SaveFilePickerAsync(opz);
        return file?.TryGetLocalPath();
    }

    /// <summary>Sceglie un'applicazione o un eseguibile (l'interprete).</summary>
    public static async Task<string?> ScegliApplicazione(Window owner)
    {
        var opz = new FilePickerOpenOptions { Title = "Scegli l'interprete (per esempio Gargoyle.app)", AllowMultiple = false };
        opz.SuggestedStartLocation = await owner.StorageProvider.TryGetFolderFromPathAsync("/Applications");
        var file = await owner.StorageProvider.OpenFilePickerAsync(opz);
        if (file.Count > 0) return file[0].TryGetLocalPath();
        return null;
    }
}
