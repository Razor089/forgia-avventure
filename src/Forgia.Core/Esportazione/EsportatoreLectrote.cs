using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Forgia.Core.Esportazione;

/// <summary>Sistema operativo per cui si esporta l'app del gioco.</summary>
public enum SistemaApp { Windows, Mac }

/// <summary>Dati dell'avventura scritti nell'app esportata.</summary>
public sealed record InfoApp(string Titolo, string Sottotitolo = "", string Autore = "", string Versione = "1.0.0");

/// <summary>
/// Esporta il gioco come app autonoma con l'interprete Lectrote (Andrew Plotkin, MIT) e il motore Quixe.
/// Forgia include due modelli già costruiti (lectrote-windows.zip e lectrote-mac.zip): l'esportazione
/// copia il modello byte per byte, rinomina l'app, sostituisce il gioco e i pochi file di testo
/// che portano il titolo. La copia "grezza" delle voci conserva permessi e collegamenti simbolici
/// dell'app per Mac anche quando si esporta da Windows.
/// </summary>
public static class EsportatoreLectrote
{
    /// <summary>Nome dell'app nei modelli (productName di lectrote/package.json).</summary>
    public const string NomeModello = "Avventura";

    public static string NomeFileModello(SistemaApp s) => s == SistemaApp.Windows ? "lectrote-windows.zip" : "lectrote-mac.zip";

    /// <summary>Cerca il modello accanto al programma (Windows) o nelle risorse dell'app (Mac).</summary>
    public static string? TrovaModello(SistemaApp s, string cartellaProgramma)
    {
        foreach (var dir in new[] { Path.Combine(cartellaProgramma, "lectrote"), Path.Combine(cartellaProgramma, "..", "Resources", "lectrote") })
        {
            var f = Path.GetFullPath(Path.Combine(dir, NomeFileModello(s)));
            if (File.Exists(f)) return f;
        }
        return null;
    }

    /// <summary>Nome dell'app e della sua cartella: il titolo senza caratteri vietati nei nomi di file.</summary>
    public static string NomeApp(string titolo)
    {
        var sb = new StringBuilder();
        foreach (var c in titolo.Trim())
            sb.Append(char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' or '\'' or ',' or '!' ? c : ' ');
        var nome = Regex.Replace(sb.ToString(), " {2,}", " ").Trim(' ', '.');
        if (nome.Length > 60) nome = nome[..60].TrimEnd();
        return nome.Length == 0 ? NomeModello : nome;
    }

    /// <summary>Identificativo ASCII (minuscole, cifre, trattini) per il nome del pacchetto e il bundle Mac.</summary>
    public static string Slug(string titolo)
    {
        var norm = titolo.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in norm)
        {
            if (c < 128 && char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            else if (char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark) sb.Append('-');
        }
        var s = Regex.Replace(sb.ToString(), "-{2,}", "-").Trim('-');
        return s.Length == 0 ? "avventura" : s.Length > 40 ? s[..40].TrimEnd('-') : s;
    }

    /// <summary>Crea lo zip dell'app con il gioco dentro.</summary>
    public static void Crea(SistemaApp sistema, string modelloZip, byte[] gioco, InfoApp info, string zipUscita)
    {
        using var src = File.OpenRead(modelloZip);
        var voci = LeggiDirectory(src);
        if (voci.Count == 0) throw new InvalidDataException("Il modello Lectrote è vuoto.");
        var radice = voci[0].Nome.Split('/')[0] + "/";
        if (voci.Any(v => !v.Nome.StartsWith(radice, StringComparison.Ordinal)))
            throw new InvalidDataException("Il modello Lectrote non ha un'unica cartella principale.");

        var nome = NomeApp(info.Titolo);
        var slug = Slug(info.Titolo);
        var bundle = radice + NomeModello + ".app/";
        var dirApp = sistema == SistemaApp.Windows ? radice + "resources/app/" : bundle + "Contents/Resources/app/";
        var nuovaRadice = nome + "/";

        // Sul Mac Electron cerca gli helper come "Frameworks/<CFBundleName> Helper.app/Contents/MacOS/<CFBundleName> Helper":
        // per cambiare il nome dell'app vanno rinominati insieme eseguibile, helper e i loro Info.plist.
        string Rinomina(string n)
        {
            if (sistema == SistemaApp.Windows && n == radice + NomeModello + ".exe") return nuovaRadice + nome + ".exe";
            if (sistema == SistemaApp.Mac && n.StartsWith(bundle, StringComparison.Ordinal))
            {
                var dentro = n[bundle.Length..];
                if (dentro == "Contents/MacOS/" + NomeModello) dentro = "Contents/MacOS/" + nome;
                var parti = dentro.Split('/');
                for (var i = 0; i < parti.Length; i++)
                    if (parti[i].StartsWith(NomeModello + " Helper", StringComparison.Ordinal)) parti[i] = nome + parti[i][NomeModello.Length..];
                return nuovaRadice + nome + ".app/" + string.Join('/', parti);
            }
            return nuovaRadice + n[radice.Length..];
        }

        var sostituzioni = new Dictionary<string, Func<byte[], byte[]>>
        {
            [dirApp + "gioco/gioco.ulx"] = _ => gioco,
            [dirApp + "package.json"] = b => Utf8(PackageJson(Testo(b), info, nome, slug)),
            [dirApp + "play.html"] = b => Utf8(Html(Testo(b), info)),
            [dirApp + "about.html"] = b => Utf8(Html(Testo(b), info)),
        };
        if (sistema == SistemaApp.Mac)
        {
            sostituzioni[bundle + "Contents/Info.plist"] = b => Utf8(InfoPlist(Testo(b), nome, slug, info.Versione));
            foreach (var v in voci.Where(v => v.Nome.StartsWith(bundle + "Contents/Frameworks/" + NomeModello + " Helper", StringComparison.Ordinal)
                                              && v.Nome.EndsWith(".app/Contents/Info.plist", StringComparison.Ordinal)))
                sostituzioni[v.Nome] = b => Utf8(InfoPlistHelper(Testo(b), nome, slug));
        }
        foreach (var k in sostituzioni.Keys)
            if (!voci.Any(v => v.Nome == k)) throw new InvalidDataException("Il modello Lectrote non contiene " + k);

        var tmp = zipUscita + ".tmp";
        using (var dst = File.Create(tmp))
        {
            var scritte = new List<VoceScritta>();
            foreach (var v in voci)
            {
                var nuovoNome = Rinomina(v.Nome);
                if (sostituzioni.TryGetValue(v.Nome, out var f))
                    scritte.Add(ScriviNuova(dst, nuovoNome, f(LeggiDati(src, v)), v.AttributiEsterni, v.FattoDa));
                else
                    scritte.Add(CopiaGrezza(src, dst, v, nuovoNome));
            }
            scritte.Add(ScriviNuova(dst, nuovaRadice + "LEGGIMI.txt", Utf8(Leggimi(sistema, nome, info)), 0x81A4u << 16, 0x031E));
            ScriviDirectory(dst, scritte);
        }
        File.Move(tmp, zipUscita, overwrite: true);
    }

    // ---------- testi ----------

    private static string Testo(byte[] b) => new UTF8Encoding(false).GetString(b).TrimStart('﻿');
    private static byte[] Utf8(string s) => new UTF8Encoding(false).GetBytes(s);
    private static string Html(string s, InfoApp i) => s
        .Replace("{{FORGIA-TITOLO}}", System.Net.WebUtility.HtmlEncode(i.Titolo))
        .Replace("{{FORGIA-SOTTOTITOLO}}", System.Net.WebUtility.HtmlEncode(i.Sottotitolo))
        .Replace("{{FORGIA-AUTORE}}", string.IsNullOrWhiteSpace(i.Autore) ? "" : "di " + System.Net.WebUtility.HtmlEncode(i.Autore));

    private static string PackageJson(string s, InfoApp i, string nome, string slug)
    {
        var j = JsonNode.Parse(s)!.AsObject();
        j["name"] = "forgia-" + slug;
        j["productName"] = nome;
        j["version"] = i.Versione;
        j["description"] = string.IsNullOrWhiteSpace(i.Sottotitolo) ? i.Titolo : i.Titolo + " - " + i.Sottotitolo;
        j["lectroteCopyright"] = string.IsNullOrWhiteSpace(i.Autore) ? "Creato con Forgia" : "di " + i.Autore;
        return j.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    private static string InfoPlist(string s, string nome, string slug, string versione)
    {
        string Imposta(string t, string chiave, string valore) => Regex.Replace(t,
            "(<key>" + chiave + @"</key>\s*<string>)[^<]*(</string>)",
            m => m.Groups[1].Value + System.Security.SecurityElement.Escape(valore) + m.Groups[2].Value);
        s = Imposta(s, "CFBundleName", nome);
        s = Imposta(s, "CFBundleDisplayName", nome);
        s = Imposta(s, "CFBundleExecutable", nome);
        s = Imposta(s, "CFBundleIdentifier", "io.github.razor089.forgia." + slug);
        s = Imposta(s, "CFBundleShortVersionString", versione);
        return s;
    }

    /// <summary>Info.plist di un helper ("Avventura Helper (GPU)" e simili): nome, eseguibile e identificativo.</summary>
    private static string InfoPlistHelper(string s, string nome, string slug)
    {
        var esc = System.Security.SecurityElement.Escape(nome)!;
        s = Regex.Replace(s, "<string>" + Regex.Escape(NomeModello) + " Helper", "<string>" + esc.Replace("$", "$$") + " Helper");
        return s.Replace("io.github.razor089.forgia.avventura", "io.github.razor089.forgia." + slug);
    }

    public static string Leggimi(SistemaApp s, string nome, InfoApp i)
    {
        var sb = new StringBuilder();
        sb.Append(i.Titolo).Append("\r\n");
        if (!string.IsNullOrWhiteSpace(i.Sottotitolo)) sb.Append(i.Sottotitolo).Append("\r\n");
        if (!string.IsNullOrWhiteSpace(i.Autore)) sb.Append("di ").Append(i.Autore).Append("\r\n");
        sb.Append("\r\n");
        if (s == SistemaApp.Windows)
        {
            sb.Append("COME GIOCARE\r\n");
            sb.Append("1. Estrai tutto lo zip in una cartella (clic destro > Estrai tutto).\r\n");
            sb.Append("2. Apri la cartella e fai doppio clic su \"").Append(nome).Append(".exe\".\r\n\r\n");
            sb.Append("Se compare \"Windows ha protetto il PC\": clic su \"Ulteriori informazioni\" e poi su \"Esegui comunque\".\r\n");
            sb.Append("Succede con i programmi che non sono firmati da un editore registrato.\r\n");
        }
        else
        {
            sb.Append("COME GIOCARE\r\n");
            sb.Append("1. Fai doppio clic sullo zip per estrarlo e sposta \"").Append(nome).Append(".app\" in Applicazioni.\r\n");
            sb.Append("2. La prima volta apri l'app con clic destro > Apri, poi conferma \"Apri\".\r\n\r\n");
            sb.Append("Se macOS dice che l'app \"è danneggiata\" o non la lascia aprire, apri il Terminale e scrivi:\r\n");
            sb.Append("   xattr -cr \"/Applications/").Append(nome).Append(".app\"\r\n");
            sb.Append("   codesign --force --deep --sign - \"/Applications/").Append(nome).Append(".app\"\r\n");
            sb.Append("Il primo comando toglie il blocco sui file scaricati, il secondo rifà la firma locale dell'app.\r\n");
        }
        sb.Append("\r\nI salvataggi si fanno nel gioco con SALVA e CARICA.\r\n\r\n");
        sb.Append("Creato con Forgia. Interprete: Lectrote di Andrew Plotkin (MIT) con il motore Glulx Quixe (MIT),\r\n");
        sb.Append("su Electron (MIT). Le licenze complete sono nei file LICENSE di questa cartella.\r\n");
        return sb.ToString();
    }

    // ---------- zip "grezzo" ----------

    private sealed record Voce(string Nome, ushort FattoDa, ushort Versione, ushort Flag, ushort Metodo, ushort Ora, ushort Data,
        uint Crc, uint Compressa, uint Originale, byte[] Extra, byte[] Commento, ushort AttributiInterni, uint AttributiEsterni, uint Offset);

    private sealed record VoceScritta(byte[] Nome, ushort FattoDa, ushort Versione, ushort Flag, ushort Metodo, ushort Ora, ushort Data,
        uint Crc, uint Compressa, uint Originale, byte[] Extra, byte[] Commento, ushort AttributiInterni, uint AttributiEsterni, uint Offset);

    private static List<Voce> LeggiDirectory(Stream s)
    {
        var lung = s.Length;
        var coda = (int)Math.Min(lung, 65557);
        var buf = new byte[coda];
        s.Position = lung - coda;
        s.ReadExactly(buf);
        var eocd = -1;
        for (var i = coda - 22; i >= 0; i--)
            if (BitConverter.ToUInt32(buf, i) == 0x06054b50) { eocd = i; break; }
        if (eocd < 0) throw new InvalidDataException("Il modello Lectrote non è uno zip valido.");
        var n = BitConverter.ToUInt16(buf, eocd + 10);
        var dimCd = BitConverter.ToUInt32(buf, eocd + 12);
        var offCd = BitConverter.ToUInt32(buf, eocd + 16);
        if (n == 0xFFFF || offCd == 0xFFFFFFFF || dimCd == 0xFFFFFFFF)
            throw new InvalidDataException("Il modello Lectrote usa il formato ZIP64, non supportato.");

        var cd = new byte[dimCd];
        s.Position = offCd;
        s.ReadExactly(cd);
        var voci = new List<Voce>(n);
        var p = 0;
        for (var k = 0; k < n; k++)
        {
            if (BitConverter.ToUInt32(cd, p) != 0x02014b50) throw new InvalidDataException("Directory dello zip danneggiata.");
            ushort U16(int o) => BitConverter.ToUInt16(cd, p + o);
            uint U32(int o) => BitConverter.ToUInt32(cd, p + o);
            int ln = U16(28), le = U16(30), lc = U16(32);
            var flag = U16(8);
            var nome = (flag & 0x800) != 0 ? Encoding.UTF8.GetString(cd, p + 46, ln) : Encoding.Latin1.GetString(cd, p + 46, ln);
            voci.Add(new Voce(nome.Replace('\\', '/'), U16(4), U16(6), flag, U16(10), U16(12), U16(14), U32(16), U32(20), U32(24),
                cd[(p + 46 + ln)..(p + 46 + ln + le)], cd[(p + 46 + ln + le)..(p + 46 + ln + le + lc)], U16(36), U32(38), U32(42)));
            p += 46 + ln + le + lc;
        }
        return voci;
    }

    private static long InizioDati(Stream s, Voce v)
    {
        var h = new byte[30];
        s.Position = v.Offset;
        s.ReadExactly(h);
        if (BitConverter.ToUInt32(h, 0) != 0x04034b50) throw new InvalidDataException("Voce dello zip danneggiata: " + v.Nome);
        return v.Offset + 30L + BitConverter.ToUInt16(h, 26) + BitConverter.ToUInt16(h, 28);
    }

    private static byte[] LeggiDati(Stream s, Voce v)
    {
        s.Position = InizioDati(s, v);
        var compr = new byte[v.Compressa];
        s.ReadExactly(compr);
        if (v.Metodo == 0) return compr;
        if (v.Metodo != 8) throw new InvalidDataException("Metodo di compressione non supportato in " + v.Nome);
        using var d = new DeflateStream(new MemoryStream(compr), CompressionMode.Decompress);
        using var o = new MemoryStream();
        d.CopyTo(o);
        return o.ToArray();
    }

    private static VoceScritta CopiaGrezza(Stream src, Stream dst, Voce v, string nuovoNome)
    {
        var inizio = InizioDati(src, v);
        var nome = Encoding.UTF8.GetBytes(nuovoNome);
        var flag = (ushort)((v.Flag & ~0x0008) | 0x0800);
        var offset = Posizione(dst);
        ScriviIntestazioneLocale(dst, v.Versione, flag, v.Metodo, v.Ora, v.Data, v.Crc, v.Compressa, v.Originale, nome);
        src.Position = inizio;
        var resto = (long)v.Compressa;
        var buf = new byte[1 << 16];
        while (resto > 0)
        {
            var letti = src.Read(buf, 0, (int)Math.Min(buf.Length, resto));
            if (letti <= 0) throw new EndOfStreamException("Modello Lectrote troncato.");
            dst.Write(buf, 0, letti);
            resto -= letti;
        }
        return new VoceScritta(nome, v.FattoDa, v.Versione, flag, v.Metodo, v.Ora, v.Data, v.Crc, v.Compressa, v.Originale,
            v.Extra, v.Commento, v.AttributiInterni, v.AttributiEsterni, offset);
    }

    private static VoceScritta ScriviNuova(Stream dst, string nuovoNome, byte[] dati, uint attributiEsterni, ushort fattoDa)
    {
        using var m = new MemoryStream();
        using (var d = new DeflateStream(m, CompressionLevel.Optimal, leaveOpen: true)) d.Write(dati);
        var compr = m.ToArray();
        var (ora, data) = Dos(DateTime.Now);
        var nome = Encoding.UTF8.GetBytes(nuovoNome);
        var crc = Crc32(dati);
        var offset = Posizione(dst);
        ScriviIntestazioneLocale(dst, 20, 0x0800, 8, ora, data, crc, (uint)compr.Length, (uint)dati.Length, nome);
        dst.Write(compr);
        // se la voce originale veniva da Windows mancano i permessi Unix: si danno quelli di un file normale
        if (fattoDa >> 8 != 3) { fattoDa = 0x031E; attributiEsterni = 0x81A4u << 16; }
        return new VoceScritta(nome, fattoDa, 20, 0x0800, 8, ora, data, crc, (uint)compr.Length, (uint)dati.Length,
            [], [], 0, attributiEsterni, offset);
    }

    private static uint Posizione(Stream s) =>
        s.Position < uint.MaxValue ? (uint)s.Position : throw new IOException("L'app esportata supera i 4 GB.");

    private static void ScriviIntestazioneLocale(Stream s, ushort ver, ushort flag, ushort metodo, ushort ora, ushort data,
        uint crc, uint compr, uint orig, byte[] nome)
    {
        var w = new BinaryWriter(s, Encoding.UTF8, leaveOpen: true);
        w.Write(0x04034b50u); w.Write(ver); w.Write(flag); w.Write(metodo); w.Write(ora); w.Write(data);
        w.Write(crc); w.Write(compr); w.Write(orig); w.Write((ushort)nome.Length); w.Write((ushort)0); w.Write(nome);
    }

    private static void ScriviDirectory(Stream s, List<VoceScritta> voci)
    {
        if (voci.Count >= 0xFFFF) throw new IOException("Troppi file nell'app esportata.");
        var w = new BinaryWriter(s, Encoding.UTF8, leaveOpen: true);
        var inizio = Posizione(s);
        foreach (var v in voci)
        {
            w.Write(0x02014b50u); w.Write(v.FattoDa); w.Write(v.Versione); w.Write(v.Flag); w.Write(v.Metodo); w.Write(v.Ora); w.Write(v.Data);
            w.Write(v.Crc); w.Write(v.Compressa); w.Write(v.Originale);
            w.Write((ushort)v.Nome.Length); w.Write((ushort)v.Extra.Length); w.Write((ushort)v.Commento.Length);
            w.Write((ushort)0); w.Write(v.AttributiInterni); w.Write(v.AttributiEsterni); w.Write(v.Offset);
            w.Write(v.Nome); w.Write(v.Extra); w.Write(v.Commento);
        }
        var fine = Posizione(s);
        w.Write(0x06054b50u); w.Write((ushort)0); w.Write((ushort)0);
        w.Write((ushort)voci.Count); w.Write((ushort)voci.Count); w.Write(fine - inizio); w.Write(inizio); w.Write((ushort)0);
        w.Flush();
    }

    private static (ushort ora, ushort data) Dos(DateTime t) =>
        ((ushort)((t.Hour << 11) | (t.Minute << 5) | (t.Second / 2)), (ushort)(((Math.Max(t.Year, 1980) - 1980) << 9) | (t.Month << 5) | t.Day));

    private static readonly uint[] TabellaCrc = Enumerable.Range(0, 256).Select(n =>
    {
        var c = (uint)n;
        for (var k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();

    public static uint Crc32(byte[] dati)
    {
        var c = 0xFFFFFFFFu;
        foreach (var b in dati) c = TabellaCrc[(c ^ b) & 0xFF] ^ (c >> 8);
        return c ^ 0xFFFFFFFFu;
    }
}
