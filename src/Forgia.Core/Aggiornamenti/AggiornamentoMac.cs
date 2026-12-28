using System.Diagnostics;
using System.Security.Cryptography;

namespace Forgia.Core.Aggiornamenti;

/// <summary>
/// Sostituisce Forgia.app con la versione nuova, dopo il consenso dell'utente: scarica lo zip della release, ne controlla
/// l'impronta e la firma, poi affida lo scambio a uno script che aspetta la chiusura di Forgia e la riapre.
/// Se la cartella dell'app non è scrivibile, macOS chiede la password di un amministratore; se qualcosa va storto torna la versione di prima.
/// </summary>
public static class AggiornamentoMac
{
    private const string Identificatore = "io.github.razor089.forgia";

    /// <summary>Il pacchetto .app che contiene l'eseguibile, o null se Forgia non gira da un'app.</summary>
    public static string? App(string cartellaEseguibile)
    {
        for (var d = new DirectoryInfo(cartellaEseguibile); d != null; d = d.Parent)
            if (d.Name.EndsWith(".app", StringComparison.OrdinalIgnoreCase)) return d.FullName;
        return null;
    }

    /// <summary>Perché questa copia non può sostituirsi da sola, o null se può.</summary>
    public static string? Impedimento(string? app) => app switch
    {
        null => "questa copia di Forgia non è un'app installata",
        _ when app.Contains("/AppTranslocation/") => "macOS sta aprendo Forgia da una copia provvisoria: chiudila, trascina Forgia nella cartella Applicazioni e riaprila da lì",
        _ when app.StartsWith("/Volumes/") => "Forgia è su un disco esterno: trascinala nella cartella Applicazioni e riaprila da lì",
        _ => null,
    };

    /// <summary>Scarica lo zip e controlla che sia proprio quello pubblicato (impronta SHA-256).</summary>
    public static async Task<string> Scarica(NuovaVersione nuova, string cartella, Action<int>? percento = null)
    {
        if (!nuova.Indirizzo.StartsWith(ControlloVersione.Repository + "/releases/download/")) throw new InvalidOperationException("indirizzo inatteso");
        if (nuova.Sha256 == null) throw new InvalidOperationException("manca l'impronta del file");
        if (Directory.Exists(cartella)) Directory.Delete(cartella, true);
        Directory.CreateDirectory(cartella);
        var zip = Path.Combine(cartella, "Forgia.zip");
        using var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("Forgia");
        using var risposta = await http.GetAsync(nuova.Indirizzo, HttpCompletionOption.ResponseHeadersRead);
        risposta.EnsureSuccessStatusCode();
        long totale = risposta.Content.Headers.ContentLength ?? nuova.Byte, letti = 0;
        using (var da = await risposta.Content.ReadAsStreamAsync())
        using (var a = File.Create(zip))
        {
            var pezzo = new byte[1 << 17];
            int ultimo = -1;
            while (true)
            {
                using var attesa = new CancellationTokenSource(TimeSpan.FromSeconds(60));   // la rete ferma da un minuto
                int n = await da.ReadAsync(pezzo, attesa.Token);
                if (n == 0) break;
                await a.WriteAsync(pezzo.AsMemory(0, n));
                letti += n;
                int p = totale > 0 ? (int)(letti * 100 / totale) : 0;
                if (p != ultimo) percento?.Invoke(ultimo = p);
            }
        }
        if (!await Impronta(zip, nuova.Sha256)) { File.Delete(zip); throw new InvalidOperationException("il file scaricato è rovinato: riprova"); }
        return zip;
    }

    public static async Task<bool> Impronta(string file, string sha256)
    {
        using var f = File.OpenRead(file);
        return string.Equals(Convert.ToHexString(await SHA256.HashDataAsync(f)), sha256, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Estrae lo zip e restituisce la Forgia.app nuova, controllando che sia Forgia, nella versione attesa e intatta.</summary>
    public static async Task<string> Prepara(string zip, Version versione)
    {
        var dove = Path.Combine(Path.GetDirectoryName(zip)!, "nuova");
        if (Directory.Exists(dove)) Directory.Delete(dove, true);
        await Esegui("/usr/bin/ditto", "-x", "-k", zip, dove);
        var app = Directory.GetDirectories(dove, "Forgia.app", SearchOption.AllDirectories).FirstOrDefault() ?? throw new InvalidOperationException("nello zip manca Forgia.app");
        var plist = Path.Combine(app, "Contents", "Info.plist");
        var id = await Esegui("/usr/bin/plutil", "-extract", "CFBundleIdentifier", "raw", "-o", "-", plist);
        var v = await Esegui("/usr/bin/plutil", "-extract", "CFBundleShortVersionString", "raw", "-o", "-", plist);
        if (id != Identificatore || v != versione.ToString()) throw new InvalidOperationException($"nello zip c'è un'altra app ({id} {v})");
        await Esegui("/usr/bin/codesign", "--verify", "--deep", app);
        return app;
    }

    /// <summary>Avvia lo scambio: parte quando il processo indicato si chiude. L'errore, se c'è, finisce nel file <paramref name="esito"/>.</summary>
    public static void Avvia(string nuova, string app, int processo, string esito, string? avventura)
    {
        if (File.Exists(esito)) File.Delete(esito);
        var script = Path.Combine(Path.GetDirectoryName(esito)!, "aggiorna.sh");
        File.WriteAllText(script, Script.Replace("\r\n", "\n"));
        var avvio = new ProcessStartInfo("/usr/bin/nohup") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true };
        foreach (var x in new[] { "/bin/sh", script, processo.ToString(), nuova, app, esito, avventura ?? "" }) avvio.ArgumentList.Add(x);
        Process.Start(avvio);
    }

    /// <summary>Lo script dello scambio: aspetta la chiusura, prova da utente, poi chiede l'autorizzazione di amministratore, infine riapre Forgia.</summary>
    public const string Script = """
        #!/bin/sh
        # aggiorna.sh <processo> <app nuova> <app da sostituire> <file dell'esito> <avventura da riaprire>
        exec >/dev/null 2>&1
        PROCESSO="$1"; NUOVA="$2"; APP="$3"; ESITO="$4"; AVVENTURA="$5"
        n=0
        while kill -0 "$PROCESSO"; do
          sleep 0.3; n=$((n+1))
          if [ $n -gt 200 ]; then echo "Forgia non si è chiusa" > "$ESITO"; exit 1; fi
        done
        # la vecchia app si sposta di lato e torna al suo posto se la copia non riesce
        SCAMBIO='rm -rf "$2.precedente"; mv "$2" "$2.precedente" || exit 1
        if /usr/bin/ditto "$1" "$2"; then rm -rf "$2.precedente"; exit 0; fi
        rm -rf "$2"; mv "$2.precedente" "$2"; exit 1'
        if [ -w "$(dirname "$APP")" ] && [ -w "$APP" ] && /bin/sh -c "$SCAMBIO" scambio "$NUOVA" "$APP"; then
          rm -rf "$NUOVA"
        elif /usr/bin/osascript -e 'on run a' \
            -e 'do shell script "/bin/sh -c " & quoted form of (item 1 of a) & " scambio " & quoted form of (item 2 of a) & " " & quoted form of (item 3 of a) with prompt "Forgia deve sostituire la sua app con la versione nuova." with administrator privileges' \
            -e 'end run' "$SCAMBIO" "$NUOVA" "$APP"; then
          rm -rf "$NUOVA"
        else
          echo "macOS non ha permesso di sostituire l'app" > "$ESITO"
        fi
        if [ -n "$AVVENTURA" ]; then /usr/bin/open "$APP" --args "$AVVENTURA"; else /usr/bin/open "$APP"; fi
        """;

    private static async Task<string> Esegui(string programma, params string[] argomenti)
    {
        var avvio = new ProcessStartInfo(programma) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var x in argomenti) avvio.ArgumentList.Add(x);
        using var p = Process.Start(avvio)!;
        var testo = p.StandardOutput.ReadToEndAsync(); var errori = p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();
        return p.ExitCode == 0 ? (await testo).Trim() : throw new InvalidOperationException($"{Path.GetFileName(programma)}: {(await errori).Trim()}");
    }
}
