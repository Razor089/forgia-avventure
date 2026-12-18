using System.Diagnostics;
using System.Text.Json;
using Forgia.Core.Modello;
using Forgia.Core.Salvataggio;

namespace Forgia.Core.Editor;

/// <summary>
/// Copia di recupero: ogni tanto l'editor salva l'avventura modificata in una cartella a parte
/// (<c>recupero-&lt;processo&gt;.forgia</c> più un file .json con i dati). Salvando, aprendo un'altra avventura
/// o chiudendo normalmente la copia si cancella: se all'avvio ne resta una di un Forgia non più in esecuzione,
/// il programma si era chiuso male e l'editor propone di recuperarla.
/// </summary>
public sealed class Recupero
{
    public sealed record Copia(string FileAvventura, string FileDati, string? PercorsoOriginale, string Titolo, DateTime Data)
    {
        public Avventura Carica() => Salvataggio.FileAvventura.Carica(FileAvventura);
        public void Cancella() => Recupero.CancellaFile(FileAvventura, FileDati);
    }

    private sealed record Dati(string? Percorso, string Titolo, DateTime Data, int Processo, DateTime AvvioProcesso);

    private readonly string _cartella;
    private readonly string _base;
    private int _revisioneScritta = -1;

    public Recupero(string cartella)
    {
        _cartella = cartella;
        _base = Path.Combine(cartella, $"recupero-{Environment.ProcessId}-{Guid.NewGuid().ToString("N")[..8]}");
    }

    /// <summary>Scrive la copia se il documento è cambiato dall'ultima volta; true se ha scritto.</summary>
    public bool Aggiorna(Documento doc)
    {
        if (!doc.Modificato) { Cancella(); return false; }
        if (doc.Revisione == _revisioneScritta) return false;
        try
        {
            Directory.CreateDirectory(_cartella);
            var temp = _base + ".tmp";
            File.WriteAllText(temp, FileAvventura.Serializza(doc.Avventura));
            File.Move(temp, _base + FileAvventura.Estensione, true);
            File.WriteAllText(_base + ".json", JsonSerializer.Serialize(new Dati(doc.Percorso, doc.Avventura.Titolo, DateTime.Now, Environment.ProcessId, AvvioProcesso())));
            _revisioneScritta = doc.Revisione;
            return true;
        }
        catch { return false; }
    }

    /// <summary>Il lavoro è al sicuro (salvato, chiuso o sostituito): la copia non serve più.</summary>
    public void Cancella()
    {
        _revisioneScritta = -1;
        CancellaFile(_base + FileAvventura.Estensione, _base + ".json");
    }

    /// <summary>Le copie lasciate da un Forgia che non è più in esecuzione, dalla più recente.</summary>
    public static IReadOnlyList<Copia> Rimaste(string cartella)
    {
        var copie = new List<Copia>();
        if (!Directory.Exists(cartella)) return copie;
        foreach (var json in Directory.GetFiles(cartella, "recupero-*.json"))
        {
            var forgia = Path.ChangeExtension(json, FileAvventura.Estensione);
            try
            {
                var d = JsonSerializer.Deserialize<Dati>(File.ReadAllText(json));
                if (d == null || !File.Exists(forgia)) { CancellaFile(forgia, json); continue; }
                if (InEsecuzione(d.Processo, d.AvvioProcesso)) continue;
                copie.Add(new Copia(forgia, json, d.Percorso, d.Titolo, d.Data));
            }
            catch { /* file illeggibile: lo si lascia */ }
        }
        return copie.OrderByDescending(c => c.Data).ToList();
    }

    private static DateTime AvvioProcesso()
    {
        try { using var p = Process.GetCurrentProcess(); return p.StartTime; } catch { return default; }
    }

    private static bool InEsecuzione(int pid, DateTime avvio)
    {
        try
        {
            using var p = Process.GetProcessById(pid);
            return Math.Abs((p.StartTime - avvio).TotalSeconds) < 2;
        }
        catch { return false; }
    }

    internal static void CancellaFile(params string[] file)
    {
        foreach (var f in file) try { File.Delete(f); } catch { }
    }
}

/// <summary>Le ultime avventure aperte o salvate (File → Avventure recenti).</summary>
public static class Recenti
{
    public const int Massimo = 10;

    /// <summary>Mette il percorso in cima all'elenco, senza doppioni.</summary>
    public static void Aggiungi(List<string> elenco, string percorso)
    {
        var pieno = Path.GetFullPath(percorso);
        elenco.RemoveAll(p => string.Equals(p, pieno, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal));
        elenco.Insert(0, pieno);
        if (elenco.Count > Massimo) elenco.RemoveRange(Massimo, elenco.Count - Massimo);
    }

    /// <summary>I recenti che esistono ancora sul disco.</summary>
    public static IEnumerable<string> Esistenti(IEnumerable<string> elenco) => elenco.Where(File.Exists);
}
