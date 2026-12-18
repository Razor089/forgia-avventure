using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Forgia.Core.Generazione;
using Forgia.Core.Modello;
using Forgia.Core.Validazione;

namespace Forgia.Core.Compilazione;

public sealed record MessaggioCompilatore(Gravita Gravita, string File, int Riga, string Testo, string? ElementoId, string? ElementoNome);

public sealed class RisultatoCompilazione
{
    public bool Riuscita { get; init; }
    public string? PercorsoGioco { get; init; }
    public string? PercorsoSorgente { get; init; }
    public CodiceGenerato? Codice { get; init; }
    public List<Problema> Problemi { get; init; } = new();
    public List<MessaggioCompilatore> Messaggi { get; init; } = new();
    public string Output { get; init; } = "";
}

/// <summary>Genera il sorgente .inf e lo compila in un gioco Glulx (.ulx) con il compilatore Inform 6.</summary>
public sealed partial class CompilatoreInform
{
    public string PercorsoInform6 { get; }
    /// <summary>Cartella con dnd_motore.h e le sottocartelle inform612 (libreria Inform 6.12.8) e forgialingua.</summary>
    public string CartellaMotore { get; }

    public CompilatoreInform(string percorsoInform6, string cartellaMotore)
    {
        PercorsoInform6 = Path.GetFullPath(percorsoInform6);
        CartellaMotore = Path.GetFullPath(cartellaMotore);
    }

    [GeneratedRegex("^\"(?<file>[^\"]+)\", line (?<riga>\\d+): (?<tipo>Fatal error|Error|Warning):\\s*(?<testo>.*)$")]
    private static partial Regex RigaErrore();

    public static string NomeFile(string titolo)
    {
        var sb = new StringBuilder();
        foreach (var c in titolo.Normalize(NormalizationForm.FormD))
            if (char.IsAsciiLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            else if (c == ' ' || c == '-' || c == '_') sb.Append('_');
        var n = Regex.Replace(sb.ToString(), "_+", "_").Trim('_');
        return n.Length == 0 ? "avventura" : n;
    }

    /// <summary>Copia (appiattiti) i file del motore e delle librerie nella cartella indicata, se cambiati.</summary>
    private void CopiaMotore(string destinazione)
    {
        Directory.CreateDirectory(destinazione);
        foreach (var f in Directory.EnumerateFiles(CartellaMotore, "*.h", SearchOption.AllDirectories))
        {
            var d = Path.Combine(destinazione, Path.GetFileName(f));
            var fi = new FileInfo(f);
            var di = new FileInfo(d);
            if (!di.Exists || di.Length != fi.Length || di.LastWriteTimeUtc != fi.LastWriteTimeUtc)
            {
                File.Copy(f, d, true);
                File.SetLastWriteTimeUtc(d, fi.LastWriteTimeUtc);
            }
        }
    }

    public async Task<RisultatoCompilazione> CompilaAsync(Avventura a, string cartellaUscita, CancellationToken ct = default)
    {
        var problemi = Validatore.Controlla(a);
        if (problemi.Any(p => p.Gravita == Gravita.Errore))
            return new RisultatoCompilazione { Riuscita = false, Problemi = problemi };

        cartellaUscita = Path.GetFullPath(cartellaUscita);
        Directory.CreateDirectory(cartellaUscita);
        var codice = GeneratoreInform.Genera(a);
        var nome = NomeFile(a.Titolo);
        var inf = Path.Combine(cartellaUscita, nome + ".inf");
        var ulx = Path.Combine(cartellaUscita, nome + ".ulx");
        await File.WriteAllTextAsync(inf, codice.Testo, new UTF8Encoding(false), ct);
        try { if (File.Exists(ulx)) File.Delete(ulx); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // il gioco compilato prima è ancora aperto (per esempio dopo GIOCA) e Windows blocca il file
            const string testo = "Il gioco compilato prima è ancora aperto (forse nella finestra di GIOCA): chiudi la partita e compila di nuovo.";
            return new RisultatoCompilazione
            {
                Riuscita = false, PercorsoSorgente = inf, Codice = codice, Problemi = problemi, Output = testo,
                Messaggi = new List<MessaggioCompilatore> { new(Gravita.Errore, nome + ".ulx", 0, testo, null, null) },
            };
        }

        // Inform 6 accetta percorsi di al massimo 127 caratteri (anche l'intero include_path):
        // il motore viene copiato in una sottocartella breve e si usano solo percorsi relativi.
        CopiaMotore(Path.Combine(cartellaUscita, "m"));
        var sep = Path.DirectorySeparatorChar;
        var psi = new ProcessStartInfo(PercorsoInform6)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = cartellaUscita,
            StandardOutputEncoding = Encoding.UTF8,
        };
        foreach (var arg in new[]
        {
            "-G", "-E0", "-Cu", "$DICT_WORD_SIZE=12", "+language_name=forgialingua",
            $"+include_path=.{sep},m{sep}", nome + ".inf", nome + ".ulx"
        }) psi.ArgumentList.Add(arg);

        string output;
        using (var proc = Process.Start(psi) ?? throw new InvalidOperationException("Impossibile avviare il compilatore Inform 6."))
        {
            var outTask = proc.StandardOutput.ReadToEndAsync(ct);
            var errTask = proc.StandardError.ReadToEndAsync(ct);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(120));
            try { await proc.WaitForExitAsync(timeout.Token); }
            catch (OperationCanceledException) { try { proc.Kill(true); } catch { } throw; }
            output = await outTask + await errTask;
        }

        var messaggi = new List<MessaggioCompilatore>();
        foreach (var riga in output.Split('\n'))
        {
            var m = RigaErrore().Match(riga.TrimEnd('\r'));
            if (!m.Success) continue;
            var file = m.Groups["file"].Value;
            var gravita = m.Groups["tipo"].Value == "Warning" ? Gravita.Avviso : Gravita.Errore;
            bool nostro = Path.GetFileName(file).Equals(Path.GetFileName(inf), StringComparison.OrdinalIgnoreCase);
            if (gravita == Gravita.Avviso && !nostro) continue; // gli avvisi del motore non interessano l'autore
            int n = int.Parse(m.Groups["riga"].Value);
            var el = nostro ? codice.ElementoAllaRiga(n) : null;
            messaggi.Add(new(gravita, Path.GetFileName(file), n, m.Groups["testo"].Value.Trim(), el?.Id, el?.Nome));
        }
        // gli errori scoperti a fine compilazione (per esempio un nome che non esiste) non dicono il file: sono del gioco
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(output, @"^line (\d+): Error:\s*(.+?)
?$", System.Text.RegularExpressions.RegexOptions.Multiline))
        {
            int n = int.Parse(m.Groups[1].Value);
            var el = codice.ElementoAllaRiga(n);
            messaggi.Add(new(Gravita.Errore, Path.GetFileName(inf), n, m.Groups[2].Value.Trim(), el?.Id, el?.Nome));
        }
        if (!output.Contains("line") && output.Contains("Fatal error", StringComparison.OrdinalIgnoreCase))
            messaggi.Add(new(Gravita.Errore, "", 0, output.Trim(), null, null));

        bool ok = File.Exists(ulx) && !messaggi.Any(x => x.Gravita == Gravita.Errore);
        return new RisultatoCompilazione
        {
            Riuscita = ok, PercorsoGioco = ok ? ulx : null, PercorsoSorgente = inf, Codice = codice,
            Problemi = problemi, Messaggi = messaggi, Output = output
        };
    }
}
