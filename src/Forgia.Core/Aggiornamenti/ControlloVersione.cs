using System.Text.Json;

namespace Forgia.Core.Aggiornamenti;

/// <summary>Una release di Forgia più recente di quella in uso, con l'indirizzo del file da scaricare.</summary>
/// <param name="Sha256">impronta del file pubblicata da GitHub (null se manca)</param>
public sealed record NuovaVersione(Version Versione, string Indirizzo, string? Sha256 = null, long Byte = 0);

/// <summary>
/// Cerca su GitHub una release più recente (la usa l'editor per Mac: su Windows ci pensa Velopack).
/// Considera anche le pre-release, e una release conta solo quando la CI ha già allegato il file per questo sistema.
/// </summary>
public static class ControlloVersione
{
    public const string Repository = "https://github.com/Razor089/forgia-avventure";
    public const string PaginaRelease = Repository + "/releases";
    private const string Api = "https://api.github.com/repos/Razor089/forgia-avventure/releases?per_page=10";

    /// <param name="finaleFile">Come finisce il nome del file adatto, per esempio "-mac-arm64.zip".</param>
    public static async Task<NuovaVersione?> Cerca(Version attuale, string finaleFile)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("Forgia");
        return Scegli(await http.GetStringAsync(Api), attuale, finaleFile);
    }

    public static NuovaVersione? Scegli(string json, Version attuale, string finaleFile)
    {
        NuovaVersione? migliore = null;
        using var doc = JsonDocument.Parse(json);
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.GetProperty("draft").GetBoolean()) continue;
            if (!Version.TryParse(r.GetProperty("tag_name").GetString()?.TrimStart('v'), out var v)) continue;
            if (v <= TreNumeri(migliore?.Versione ?? attuale)) continue;
            foreach (var f in r.GetProperty("assets").EnumerateArray())
                if (f.GetProperty("name").GetString()!.EndsWith(finaleFile, StringComparison.OrdinalIgnoreCase))
                    migliore = new NuovaVersione(v, f.GetProperty("browser_download_url").GetString()!,
                        f.TryGetProperty("digest", out var d) && d.GetString() is { } s && s.StartsWith("sha256:") ? s[7..] : null,
                        f.TryGetProperty("size", out var b) ? b.GetInt64() : 0);
        }
        return migliore;
    }

    /// <summary>Da 0.16.0.0 (assembly) a 0.16.0 (tag): per Version il primo sarebbe maggiore del secondo.</summary>
    private static Version TreNumeri(Version v) => new(v.Major, v.Minor, Math.Max(v.Build, 0));
}
