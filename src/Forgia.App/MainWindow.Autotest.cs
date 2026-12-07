using System.IO;
using System.Windows;
using System.Windows.Threading;
using Forgia.Core.Catalogo;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>
/// Collaudo automatico dell'interfaccia (usato dalla CI): Forgia.exe --autotest registro.txt
/// Carica gli esempi, seleziona ogni elemento e ridimensiona la finestra a molte larghezze;
/// scrive ogni passo nel registro (così un crash fatale indica l'ultimo passo eseguito).
/// </summary>
public partial class MainWindow
{
    public bool InAutotest { get; private set; }

    private static void FotografaFinestra(Window w, string file)
    {
        var radice = (FrameworkElement)w.Content;
        int lw = (int)Math.Ceiling(radice.ActualWidth), lh = (int)Math.Ceiling(radice.ActualHeight);
        var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(lw, lh, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
        var sfondo = new System.Windows.Media.DrawingVisual();
        using (var dc = sfondo.RenderOpen()) dc.DrawRectangle(w.Background, null, new Rect(0, 0, lw, lh));
        rtb.Render(sfondo);
        rtb.Render(radice);
        var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
        enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(rtb));
        using var f = File.Create(file);
        enc.Save(f);
    }

    private void Fotografa(string file)
    {
        UpdateLayout();
        var radice = (FrameworkElement)Content;
        int w = (int)Math.Ceiling(radice.ActualWidth), h = (int)Math.Ceiling(radice.ActualHeight);
        var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(w, h, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
        rtb.Render(radice);
        var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
        enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(rtb));
        using var f = File.Create(file);
        enc.Save(f);
    }

    public async void Autotest(string registro)
    {
        InAutotest = true;
        int errori = 0;
        using var w = new StreamWriter(registro, false) { AutoFlush = true };
        void Log(string s) { w.WriteLine(s); Console.Out.WriteLine(s); }
        async Task Attendi()
        {
            UpdateLayout();
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ContextIdle);
        }
        async Task Passo(string nome, Action a)
        {
            Log(nome);
            try { a(); await Attendi(); }
            catch (Exception ex) { errori++; Log("  ERRORE: " + ex); }
        }

        // Con un tema diverso dal classico (--tema) il collaudo è più breve: poche larghezze e le schermate col prefisso del tema
        bool rapido = Temi.Attuale != TemaInterfaccia.Classico;
        string prefisso = rapido ? Temi.Attuale.ToString().ToLowerInvariant() + "-" : "";
        Log($"tema: {Temi.Attuale}");
        var larghezze = rapido ? new[] { 1000.0, 1920 } : new[] { 900.0, 1100, 1440, 1700, 1920, 2200, 2560, 3000, 3840 };
        var avventure = new (string, Func<Avventura>)[]
        {
            ("vuota", Esempi.NuovaVuota), ("Cripta", Esempi.CriptaDelBosco), ("Rocca", Esempi.RoccaCorvina),
        };
        try
        {
            foreach (var (nome, crea) in avventure)
            {
                await Passo($"carica {nome}", () => { _doc.Carica(crea(), null); _mappa.Centra(); });
                var a = _doc.Avventura;
                var selezioni = new List<object?> { null };
                selezioni.AddRange(a.Stanze);
                selezioni.AddRange(a.TutteLeEntita());
                selezioni.AddRange(a.Collegamenti);
                foreach (var sel in selezioni)
                {
                    var etichetta = sel switch { Stanza s => "stanza " + s.Nome, Entita e => "entità " + e.Nome, Collegamento c => "uscita " + c.Id, _ => "avventura" };
                    await Passo($"  seleziona {etichetta}", () => _doc.Selezione = sel);
                    if (rapido && sel is not (null or Stanza)) continue;
                    foreach (var lw in larghezze)
                        await Passo($"    larghezza {lw}", () => { WindowState = WindowState.Normal; Width = lw; Height = 900; });
                    await Passo("    massimizza", () => WindowState = WindowState.Maximized);
                    await Passo("    ripristina", () => WindowState = WindowState.Normal);
                }
            }
        }
        catch (Exception ex) { errori++; Log("ERRORE FATALE: " + ex); }

        // Schermate per controllare il tema
        try
        {
            var cartella = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(registro))!, "schermate-win");
            Directory.CreateDirectory(cartella);
            WindowState = WindowState.Normal; Width = 1600; Height = 1000;
            _doc.Carica(Esempi.CriptaDelBosco(), null);
            await Attendi(); _mappa.Centra(); await Attendi();
            // per il manuale: 1424×850, disegnata fuori dalla finestra (lo schermo della CI è più piccolo)
            var radice = (FrameworkElement)Content;
            Content = null;
            var ospite = new System.Windows.Controls.Border { Child = radice, Background = (System.Windows.Media.Brush)FindResource("TexCuoio") };
            ospite.Measure(new Size(1424, 850));
            ospite.Arrange(new Rect(0, 0, 1424, 850));
            ospite.UpdateLayout();
            _mappa.Centra();
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ContextIdle);
            ospite.Measure(new Size(1424, 850)); ospite.Arrange(new Rect(0, 0, 1424, 850)); ospite.UpdateLayout();
            var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(1424, 850, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            rtb.Render(ospite);
            var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
            enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(rtb));
            using (var f = File.Create(Path.Combine(cartella, prefisso + "0-cripta.png"))) enc.Save(f);
            ospite.Child = null;
            Content = radice;
            _doc.Carica(Esempi.RoccaCorvina(), null);
            await Attendi(); _mappa.Centra(); await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "1-avventura.png"));
            _doc.Selezione = _doc.Avventura.Stanze.First(s => s.Contenuto.Count > 2);
            await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "2-stanza.png"));
            _doc.Selezione = _doc.Avventura.TutteLeEntita().OfType<Mostro>().First();
            await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "3-mostro.png"));
            Controlla_Click(this, new RoutedEventArgs());
            _doc.Selezione = _doc.Avventura.TutteLeEntita().OfType<Oggetto>().First(o => o.Tipo == TipoOggetto.Fulcro);
            await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "4-fulcro-errori.png"));
            Width = 1000; Height = 700; await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "5-stretta.png"));
            // Editor del dialogo (Tobia, nella Cripta del Bosco)
            Width = 1600; Height = 1000;
            _doc.Carica(Esempi.CriptaDelBosco(), null);
            await Attendi();
            var tobia = _doc.Avventura.TutteLeEntita().OfType<Personaggio>().First();
            _doc.Selezione = tobia;
            await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "6-personaggio.png"));
            var fd = new FinestraDialogo(_doc, tobia) { WindowStartupLocation = WindowStartupLocation.Manual, Left = 0, Top = 0 };
            fd.Show();
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ContextIdle);
            fd.UpdateLayout();
            FotografaFinestra(fd, Path.Combine(cartella, prefisso + "7-dialogo.png"));
            fd.Close();
            _doc.Selezione = _doc.Avventura.Stanze.First(s => s.Dettagli.Count > 0);
            await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "8-dettagli.png"));
            if (!rapido)
            {
                // Schermate del tutorial del manuale: Il Mulino dei Lupi
                _doc.Carica(Esempi.MulinoDeiLupi(), null);
                await Attendi(); _mappa.Centra(); await Attendi();
                var m = _doc.Avventura;
                _doc.Selezione = null; await Attendi();
                Fotografa(Path.Combine(cartella, "t1-avventura.png"));
                _doc.Selezione = m.Stanze.First(x => x.Nome == "Strada del mulino"); await Attendi();
                Fotografa(Path.Combine(cartella, "t2-strada.png"));
                var ghita = m.TutteLeEntita().OfType<Personaggio>().First(x => x.Nome == "Ghita");
                _doc.Selezione = ghita; await Attendi();
                Fotografa(Path.Combine(cartella, "t3-ghita.png"));
                var fg = new FinestraDialogo(_doc, ghita) { WindowStartupLocation = WindowStartupLocation.Manual, Left = 0, Top = 0 };
                fg.Show();
                await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ContextIdle);
                fg.UpdateLayout();
                FotografaFinestra(fg, Path.Combine(cartella, "t4-dialogo-ghita.png"));
                fg.Close();
                _doc.Selezione = m.TutteLeEntita().OfType<Oggetto>().First(o => o.Tipo == TipoOggetto.Forziere); await Attendi();
                Fotografa(Path.Combine(cartella, "t5-forziere.png"));
                _doc.Selezione = m.Collegamenti.First(c => c.Porta?.ChiusaAChiave == true); await Attendi();
                Fotografa(Path.Combine(cartella, "t6-porta.png"));
                _doc.Selezione = m.TutteLeEntita().OfType<Trappola>().First(); await Attendi();
                Fotografa(Path.Combine(cartella, "t7-trappola.png"));
                _doc.Selezione = m.TutteLeEntita().OfType<Mostro>().First(x => x.Modello == "bandit_captain"); await Attendi();
                Fotografa(Path.Combine(cartella, "t8-capitano.png"));
                // un errore voluto: la porta senza chiave, per mostrare l'elenco errori
                m.Collegamenti.First(c => c.Porta?.ChiusaAChiave == true).Porta!.ChiaveId = null;
                Controlla_Click(this, new RoutedEventArgs());
                _doc.Selezione = null; await Attendi();
                Fotografa(Path.Combine(cartella, "t9-errori.png"));
            }
            Log("schermate salvate in " + cartella);
        }
        catch (Exception ex) { errori++; Log("ERRORE schermate: " + ex); }
        errori += App.ErroriRegistrati;
        Log(errori == 0 ? "AUTOTEST OK" : $"AUTOTEST FALLITO: {errori} errori");
        w.Flush();
        Application.Current.Shutdown(errori == 0 ? 0 : 1);
    }
}
