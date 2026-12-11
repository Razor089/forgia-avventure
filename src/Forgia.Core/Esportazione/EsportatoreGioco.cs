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

    /// <summary>
    /// I telefoni negano cookie e memoria del browser alle pagine aperte come file, e Parchment senza si blocca:
    /// in quel caso si sostituiscono con una memoria che dura finché la pagina resta aperta, avvisando chi gioca.
    /// </summary>
    private const string MemoriaDiRiserva = """
        <script>(function () {
            var provvisoria = false;
            try { document.cookie; } catch (e) { Object.defineProperty(document, "cookie", { value: "", writable: true }); }
            ["localStorage", "sessionStorage"].forEach(function (nome) {
                try { if (window[nome]) { window[nome].getItem("forgia"); return; } } catch (e) { }
                var memoria = Object.create({
                    getItem: function (k) { return Object.prototype.hasOwnProperty.call(this, k) ? this[k] : null; },
                    setItem: function (k, v) { this[k] = String(v); },
                    removeItem: function (k) { delete this[k]; }
                });
                Object.defineProperty(window, nome, { value: memoria });
                provvisoria = true;
            });
            if (provvisoria) addEventListener("DOMContentLoaded", function () {
                var avviso = document.createElement("div");
                avviso.id = "forgia-avviso";
                avviso.textContent = "Qui i salvataggi si perdono chiudendo la pagina.";
                avviso.style.cssText = "position:fixed;left:0;right:0;bottom:0;z-index:99;padding:10px;background:#7a2e1d;color:#fff;font:14px sans-serif;text-align:center";
                avviso.onclick = function () { avviso.remove(); };
                document.body.appendChild(avviso);
                setTimeout(function () { avviso.remove(); }, 12000);
            });
        })();</script>

        """;

    /// <summary>Safari su iPhone e iPad ingrandisce la pagina quando si scrive in un campo con caratteri sotto i 16 pixel (Parchment ne usa 15).</summary>
    private const string CaratteriTattili = """
        <style>@media (any-pointer: coarse) {
            html:root { --glkote-buffer-size: 16px; }
            textarea.Input, .asyncglk_ui input, .asyncglk_ui select, .asyncglk_ui textarea { font-size: 16px !important; }
        }</style>

        """;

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
            play_in_iframe = 1, // itch.io mostra il gioco in un riquadro: altrimenti Parchment vuole aprire un'altra scheda
            story = new { url = "embedded:" + nomeFile, format = "glulx", title = titolo },
        };
        // JsonSerializer di default codifica < > & come <..., quindi niente "</script>" nel testo
        var storia = new StringBuilder(CaratteriTattili).Append(MemoriaDiRiserva)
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
