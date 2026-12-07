using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Forgia.Core.Esportazione;

/// <summary>
/// Esporta il gioco compilato: il solo file Glulx (.ulx) oppure una pagina HTML unica
/// che contiene anche l'interprete (Parchment, MIT) e si gioca offline in qualsiasi browser.
/// </summary>
public static class EsportatoreGioco
{
    private const string SegnapostoStoria = "<!--FORGIA-STORIA-->";
    private const string SegnapostoTitolo = "{{FORGIA-TITOLO}}";

    /// <summary>Testo delle licenze dei componenti incorporati nella pagina HTML.</summary>
    public static string Licenze => LeggiRisorsa("Parchment-LICENZE.txt", gzip: false);

    /// <summary>Crea la pagina HTML giocabile con il gioco Glulx incorporato.</summary>
    public static string Html(byte[] gioco, string titolo, string nomeFile = "gioco.ulx")
    {
        var modello = LeggiRisorsa("parchment.html.gz", gzip: true);
        nomeFile = Path.GetFileName(nomeFile);
        if (!nomeFile.EndsWith(".ulx", StringComparison.OrdinalIgnoreCase)) nomeFile += ".ulx";
        nomeFile = string.Concat(nomeFile.Select(c => char.IsLetterOrDigit(c) && c < 128 || c is '.' or '_' or '-' ? c : '_'));

        using var buf = new MemoryStream();
        using (var gz = new GZipStream(buf, CompressionLevel.SmallestSize, leaveOpen: true)) gz.Write(gioco);
        var opzioni = new
        {
            single_file = 1,
            autoplay = 1,
            story = new { url = "embedded:" + nomeFile, format = "glulx", title = titolo },
        };
        // JsonSerializer di default codifica < > & come <..., quindi niente "</script>" nel testo
        var storia = new StringBuilder()
            .Append("<script type=\"text/plain;gzip\" id=\"").Append(nomeFile).Append("\">")
            .Append(Convert.ToBase64String(buf.GetBuffer(), 0, (int)buf.Length)).Append("</script>\n")
            .Append("<script>parchment_options = ").Append(JsonSerializer.Serialize(opzioni)).Append("</script>");

        var html = modello
            .Replace(SegnapostoTitolo, System.Net.WebUtility.HtmlEncode(titolo))
            .Replace(SegnapostoStoria, storia.ToString());
        return html.Replace("<!DOCTYPE html>",
            "<!DOCTYPE html>\n<!-- Creato con Forgia. Interprete: Parchment (MIT, Dannii Willis) con Glulxe (MIT); jQuery (MIT); font Iosevka (OFL 1.1). -->", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Scrive la pagina HTML giocabile accanto (o al posto) del file indicato.</summary>
    public static void SalvaHtml(string giocoUlx, string titolo, string destinazione) =>
        File.WriteAllText(destinazione, Html(File.ReadAllBytes(giocoUlx), titolo, Path.GetFileName(giocoUlx)), new UTF8Encoding(false));

    private static string LeggiRisorsa(string nome, bool gzip)
    {
        var asm = typeof(EsportatoreGioco).Assembly;
        var res = asm.GetManifestResourceNames().First(n => n.EndsWith(nome, StringComparison.Ordinal));
        using var s = asm.GetManifestResourceStream(res)!;
        using var dati = gzip ? new GZipStream(s, CompressionMode.Decompress) : s;
        using var r = new StreamReader(dati, Encoding.UTF8);
        return r.ReadToEnd();
    }
}
