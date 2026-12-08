using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;

namespace Forgia.Core.Esportazione;

/// <summary>
/// L'interprete predefinito per "Gioca": una copia di Lectrote ricavata dal modello incluso in Forgia
/// (lo stesso di "Esporta l'app"). La prima volta il modello viene estratto nella cartella dei dati di Forgia
/// e "slegato" dal gioco segnaposto: senza lectrotePackagedGame Lectrote apre il file che riceve sulla riga di
/// comando. Il salvataggio automatico è spento, così ogni "Gioca" riparte dall'inizio.
/// </summary>
public static class InterpreteIncluso
{
    private const string Segno = "pronto.txt";

    /// <summary>Il sistema su cui gira Forgia, o null se non c'è un modello per questo sistema.</summary>
    public static SistemaApp? SistemaCorrente =>
        OperatingSystem.IsWindows() ? SistemaApp.Windows : OperatingSystem.IsMacOS() ? SistemaApp.Mac : null;

    /// <summary>Restituisce l'eseguibile di Lectrote, preparandolo se serve (qualche secondo, solo la prima volta).</summary>
    public static string Prepara(SistemaApp sistema, string modelloZip, string cartellaDati)
    {
        var fi = new FileInfo(modelloZip);
        var versione = $"{fi.Length}-{fi.LastWriteTimeUtc:yyyyMMddHHmmss}";
        var radice = Path.Combine(cartellaDati, "interprete");
        var dir = Path.Combine(radice, sistema == SistemaApp.Windows ? "windows" : "mac");
        var exe = Eseguibile(sistema, dir);
        var segno = Path.Combine(dir, Segno);
        if (File.Exists(exe) && File.Exists(segno) && File.ReadAllText(segno).Trim() == versione) return exe;

        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        Directory.CreateDirectory(dir);
        if (sistema == SistemaApp.Windows)
            ZipFile.ExtractToDirectory(modelloZip, dir);
        else
            // ditto conserva i collegamenti simbolici del framework Electron, che ZipFile scriverebbe come file
            Esegui("/usr/bin/ditto", "-x", "-k", modelloZip, dir);

        Adatta(sistema, dir);
        if (sistema == SistemaApp.Mac)
            Esegui("/usr/bin/codesign", "--force", "--deep", "--sign", "-", Path.Combine(dir, "Avventura-darwin-universal", EsportatoreLectrote.NomeModello + ".app"));
        if (!File.Exists(exe)) throw new FileNotFoundException("Interprete non trovato dopo l'estrazione", exe);
        File.WriteAllText(segno, versione);
        return exe;
    }

    public static string Eseguibile(SistemaApp sistema, string dir) => sistema == SistemaApp.Windows
        ? Path.Combine(dir, "Avventura-win32-x64", EsportatoreLectrote.NomeModello + ".exe")
        : Path.Combine(dir, "Avventura-darwin-universal", EsportatoreLectrote.NomeModello + ".app", "Contents", "MacOS", EsportatoreLectrote.NomeModello);

    /// <summary>Cartella resources/app dentro il modello estratto.</summary>
    public static string CartellaApp(SistemaApp sistema, string dir) => sistema == SistemaApp.Windows
        ? Path.Combine(dir, "Avventura-win32-x64", "resources", "app")
        : Path.Combine(dir, "Avventura-darwin-universal", EsportatoreLectrote.NomeModello + ".app", "Contents", "Resources", "app");

    /// <summary>Slega il modello estratto dal gioco segnaposto e lo prepara per le prove.</summary>
    public static void Adatta(SistemaApp sistema, string dir)
    {
        var app = CartellaApp(sistema, dir);
        var utf8 = new UTF8Encoding(false);

        var pkgPath = Path.Combine(app, "package.json");
        var pkg = JsonNode.Parse(File.ReadAllText(pkgPath))!.AsObject();
        pkg.Remove("lectrotePackagedGame");
        pkg["name"] = "forgia-interprete";
        pkg["productName"] = "Forgia - Gioca";
        File.WriteAllText(pkgPath, pkg.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }), utf8);

        var play = Path.Combine(app, "play.html");
        File.WriteAllText(play, File.ReadAllText(play)
            .Replace("{{FORGIA-TITOLO}}", "Forgia - prova del gioco")
            .Replace("do_vm_autosave: true", "do_vm_autosave: false"), utf8);

        var about = Path.Combine(app, "about.html");
        File.WriteAllText(about, File.ReadAllText(about)
            .Replace("{{FORGIA-TITOLO}}", "Forgia")
            .Replace("{{FORGIA-SOTTOTITOLO}}", "Interprete per provare le avventure")
            .Replace("{{FORGIA-AUTORE}}", ""), utf8);
    }

    /// <summary>Avvia il gioco nell'interprete incluso.</summary>
    public static void Gioca(string eseguibile, string gioco) =>
        Process.Start(new ProcessStartInfo(eseguibile) { ArgumentList = { gioco }, UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(gioco)! });

    private static void Esegui(string cmd, params string[] arg)
    {
        var psi = new ProcessStartInfo(cmd) { RedirectStandardError = true, RedirectStandardOutput = true, UseShellExecute = false };
        foreach (var a in arg) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi)!;
        var err = p.StandardError.ReadToEndAsync();
        p.StandardOutput.ReadToEnd();
        p.WaitForExit();
        if (p.ExitCode != 0) throw new InvalidOperationException($"{Path.GetFileName(cmd)} non riuscito: {err.Result.Trim()}");
    }
}
