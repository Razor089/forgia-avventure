using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using System.Windows.Input;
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

    /// <summary>Apre nel pannello le reazioni di una cosa, per la schermata del manuale.</summary>
    private void _vociClassiche(Cosa c) { foreach (var r in c.Reazioni.Take(1)) _proprieta.ApriVoce(r); }

    private static string Testi(DependencyObject d)
    {
        var sb = new System.Text.StringBuilder();
        if (d is TextBlock tb) sb.Append(tb.Text);
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++) sb.Append(Testi(VisualTreeHelper.GetChild(d, i)));
        if (d is Panel p && VisualTreeHelper.GetChildrenCount(d) == 0) foreach (UIElement c in p.Children) sb.Append(Testi(c));
        return sb.ToString();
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

        // Con un tema diverso dal Classico (--tema) il collaudo è più breve: poche larghezze e le schermate col prefisso del tema.
        // Con --solo-schermate si saltano le selezioni e i ridimensionamenti
        bool rapido = Temi.Attuale != TemaInterfaccia.Classico;
        string prefisso = rapido ? Temi.Attuale.ToString().ToLowerInvariant() + "-" : "";
        Log($"tema: {Temi.Attuale}");
        var larghezze = rapido ? new[] { 1000.0, 1920 } : new[] { 900.0, 1100, 1440, 1700, 1920, 2200, 2560, 3000, 3840 };
        var avventure = new (string, Func<Avventura>)[]
        {
            ("vuota", Esempi.NuovaVuota), ("Cripta", Esempi.CriptaDelBosco), ("Rocca", Esempi.RoccaCorvina), ("Sesta Lama", Esempi.SestaLama),
            ("Faro (classica)", Esempi.FaroDiCapoNebbia), ("Valdombra (classica)", Esempi.OrologioDiValdombra), ("Campana (classica)", Esempi.CampanaDeiSetteVenti), ("classica vuota", Esempi.NuovaClassica),
        };
        try
        {
            foreach (var (nome, crea) in Environment.GetCommandLineArgs().Contains("--solo-schermate") ? Array.Empty<(string, Func<Avventura>)>() : avventure)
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
            System.Windows.Documents.TextElement.SetFontFamily(ospite, FontFamily);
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
            Width = 1044; Height = 788; await Attendi(); _mappa.Centra(); await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "1-avventura.png"));
            Width = 1600; Height = 1000;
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
            // un dettaglio nuovo nasce aperto, quelli già scritti restano chiusi
            static IEnumerable<DependencyObject> Tutti(DependencyObject d) =>
                LogicalTreeHelper.GetChildren(d).OfType<DependencyObject>().SelectMany(f => Tutti(f).Prepend(f));
            var piu = Tutti(_proprieta).OfType<System.Windows.Controls.Button>().First(x => x.Content is "✚  Aggiungi un dettaglio");
            piu.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            await Attendi();
            var gruppi = Tutti(_proprieta).OfType<System.Windows.Controls.Expander>().Where(x => x.Header is System.Windows.Controls.TextBlock).ToList();
            bool Aperto(string t) => gruppi.First(x => ((System.Windows.Controls.TextBlock)x.Header).Text == t).IsExpanded;
            var stanza = (Stanza)_doc.Selezione!;
            if (!Aperto("(nuovo dettaglio)") || Aperto(stanza.Dettagli[0].Parole)) { errori++; Log("ERRORE: dettagli aperti o chiusi in modo sbagliato"); }
            gruppi.First(x => ((System.Windows.Controls.TextBlock)x.Header).Text == "Dettagli della scena").BringIntoView();
            await Attendi();
            Fotografa(Path.Combine(cartella, prefisso + "8-dettagli.png"));
            // «Quando va in pezzi» deve comparire appena si spunta «Si può distruggere»
            bool Contiene(string testo) => Tutti(_proprieta).OfType<System.Windows.Controls.TextBlock>().Any(x => x.Text.StartsWith(testo));
            var baule = _doc.Avventura.TutteLeEntita().OfType<Oggetto>().First(o => o.Tipo == TipoOggetto.Forziere);
            _doc.Selezione = baule; baule.Distruttibile = false; await Attendi();
            bool prima = Contiene("Quando va in pezzi");
            baule.Distruttibile = true; await Attendi();
            if (prima || !Contiene("Quando va in pezzi")) { errori++; Log("ERRORE: la sezione Distruzione non segue la spunta"); }
            Fotografa(Path.Combine(cartella, prefisso + "9-distruzione.png"));
            // Mappa da tavolo a schermo intero, arredo personalizzato e anteprima di stampa
            {
                _doc.Carica(Esempi.RoccaCorvina(), null);
                var refettorio = _doc.Avventura.Stanze.First(s => s.Nome == "Refettorio");
                _doc.Selezione = refettorio; await Attendi();

                int clic = 0;
                async Task Apri(Window f, string nome)
                {
                    f.WindowState = WindowState.Normal; f.WindowStartupLocation = WindowStartupLocation.Manual; f.Left = f.Top = 0;
                    f.Show(); await Attendi(); f.UpdateLayout();
                    FotografaFinestra(f, Path.Combine(cartella, prefisso + nome));
                }
                var grande = new FinestraMappa(_doc, _azioni, refettorio) { Width = 1280, Height = 760 };
                await Apri(grande, "m1-mappa-intera.png");
                var m = grande.Mappa;
                m.Cliccata += () => clic++;
                var tav = Forgia.Core.Mappe.Pianta.Da(_doc.Avventura, refettorio).Arredi.First(x => x.Tipo == TipoArredo.Tavolo);
                void Trascina(double x, double y, double dx, double dy, bool copia) { m.Premi(m.PuntoDi(x, y), copia); m.Muovi(m.PuntoDi(x + dx, y + dy)); m.Rilascia(); }
                Trascina(tav.X + 0.5, tav.Y + 0.5, 0, 0, false);
                if (clic != 1 || refettorio.Arredi.Count > 0) { errori++; Log("ERRORE: il clic sulla mappa non è riconosciuto o cambia gli arredi"); }
                Trascina(tav.X + 0.5, tav.Y + 0.5, 0, 1, false); await Attendi();
                int quanti = refettorio.Arredi.Count;
                Trascina(tav.X + 0.5, tav.Y + 1.5, 0, -2, true); await Attendi();
                var mostro = Forgia.Core.Mappe.Pianta.Da(_doc.Avventura, refettorio).Segnalini.First(x => x.Mostro);
                Trascina(mostro.X + 0.5, mostro.Y + 0.5, mostro.X > 4 ? -2 : 2, 0, false); await Attendi();
                if (clic != 1 || quanti == 0 || refettorio.Arredi.Count != quanti + 1 || mostro.Elemento.MappaX != mostro.X + (mostro.X > 4 ? -2 : 2))
                { errori++; Log("ERRORE: trascinamento, duplicazione o spostamento del nemico sulla mappa"); }
                _azioni.AggiungiArredo(refettorio, new Arredo { Tipo = TipoArredo.Personalizzato, Nome = "pianoforte", Sigla = "PF", Tinta = TintaArredo.Scuro, Larghezza = 2, Etichetta = "pianoforte" }, 1, 1);
                var voci = m.MenuIn(m.PuntoDi(1.5, 1.5)).Items.OfType<MenuItem>().ToList();
                voci.Single(v => v.Header?.ToString()?.Contains("Duplica") == true).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent)); await Attendi();
                if (refettorio.Arredi.Count(x => x.Nome == "pianoforte") != 2) { errori++; Log("ERRORE: «Duplica» non duplica l'arredo personalizzato"); }
                FotografaFinestra(grande, Path.Combine(cartella, prefisso + "m2-mappa-modificata.png"));
                grande.Close();
                var fa = new FinestraArredo(refettorio.Arredi.First(x => x.Nome == "pianoforte"));
                await Apri(fa, "m3-arredo.png");
                if (fa.Arredo is not { Nome: "pianoforte", Sigla: "PF", Tinta: TintaArredo.Scuro, Larghezza: 2 }) { errori++; Log("ERRORE: la finestra dell'arredo non conserva i valori"); }
                fa.Close();
                var fs = new FinestraStampa(_doc.Avventura, refettorio);
                await Apri(fs, "m4-stampa.png");
                int pagine = fs.Documento.Pagine.Count;
                fs.Vai(1); await Attendi();
                FotografaFinestra(fs, Path.Combine(cartella, prefisso + "m5-stampa-foglio.png"));
                fs.Scegli(unFoglio: true, segnalini: false); await Attendi();
                if (pagine < 2 || fs.Documento.Pagine.Count != 1) { errori++; Log("ERRORE: l'anteprima di stampa non segue le opzioni"); }
                fs.Close();
                _doc.Selezione = null; _doc.Selezione = refettorio; await Attendi();
                Tutti(_proprieta).OfType<AnteprimaMappa>().Single().BringIntoView(); await Attendi();
                Fotografa(Path.Combine(cartella, prefisso + "m6-pannello.png"));

                // oggetti magici e personalizzati, «I miei oggetti» e carte (in una cartella di prova, mai in quella dell'utente)
                var miei = Operazioni.Oggetti;
                Operazioni.Oggetti = new Forgia.Core.Catalogo.OggettiPersonali(Path.Combine(cartella, "oggetti-prova.json"));
                ClicStrumento("magico:lingua_di_fiamme"); await Attendi();
                Fotografa(Path.Combine(cartella, prefisso + "o1-spada.png"));
                if (_doc.Selezione is not Oggetto { Scheda.DannoExtraN: 2 } || Tutti(_proprieta).OfType<AnteprimaCarta>().Count() != 1) { errori++; Log("ERRORE: l'oggetto magico della casella non ha la scheda o la carta"); }
                ClicStrumento("oggetto:Meraviglioso"); await Attendi();
                var mioOggetto = (Oggetto)_doc.Selezione!;
                mioOggetto.Nome = "lanterna di Zarok"; mioOggetto.Scheda!.Rarita = Rarita.Raro;
                mioOggetto.Scheda.Effetto = EffettoMagico.Incantesimo; mioOggetto.Scheda.Incantesimo = "sp_palla"; mioOggetto.Scheda.Cariche = 3; await Attendi();
                Tutti(_proprieta).OfType<TextBlock>().Last(t => t.Text.StartsWith("Le cariche tornano")).BringIntoView(); await Attendi();
                Fotografa(Path.Combine(cartella, prefisso + "o2-effetto.png"));
                Operazioni.SalvaTraIMieiOggetti(mioOggetto); await Attendi();
                if (!_vociStrumenti.Any(v => v.Testo.StartsWith("Lanterna di Zarok"))) { errori++; Log("ERRORE: l'oggetto salvato non compare nella casella strumenti"); }
                async Task ProvaCatalogo(Window f, SceltaCatalogo scelta, string cerca, bool tastiera, Func<int> quanti, string chi)
                {
                    if (Tutti(f).OfType<TextBox>().Count() != 1) { errori++; Log($"ERRORE: {chi} vuoto mostra le proprietà dell'avventura"); }
                    var visto = scelta.CercaEScegli(cerca, tastiera); await Attendi();
                    if (visto == null || quanti() != 1) { errori++; Log($"ERRORE: {chi}: la voce scelta non si vede o non crea la copia ({visto}, {quanti()})"); }
                    scelta.CercaEScegli("nessunacosacosi"); await Attendi();
                    if (quanti() != 1) { errori++; Log($"ERRORE: {chi}: senza risultati crea lo stesso qualcosa"); }
                }
                var vuoti = new Forgia.Core.Catalogo.OggettiPersonali(Path.Combine(cartella, "oggetti-vuoti.json"));
                var fv = new FinestraOggetti(vuoti);
                await Apri(fv, "o6-oggetti-vuoto.png");
                await ProvaCatalogo(fv, fv.Catalogo, "arco lungo +2", false, () => Tutti(fv).OfType<ListBoxItem>().Count(i => i.Tag is Oggetto { Nome: "arco lungo +2" }), "«I miei oggetti»");
                FotografaFinestra(fv, Path.Combine(cartella, prefisso + "o7-oggetti-scelto.png")); fv.Close();
                var fb = new FinestraBestiario(new Forgia.Core.Catalogo.BestiarioPersonale(Path.Combine(cartella, "bestiario-vuoto.json")));
                await Apri(fb, "o8-bestiario-vuoto.png");
                await ProvaCatalogo(fb, fb.Manuale, "goblin", true, () => Tutti(fb).OfType<ListBoxItem>().Count(i => i.Tag is Mostro), "il bestiario personale");
                fb.Close();
                var fo = new FinestraOggetti(Operazioni.Oggetti);
                await Apri(fo, "o3-miei-oggetti.png"); fo.Close();
                if (Operazioni.Oggetti.Oggetti.Count != 1) { errori++; Log("ERRORE: «I miei oggetti» non conserva l'elenco"); }
                var fc = new FinestraCarte(_doc.Avventura);
                await Apri(fc, "o4-carte.png");
                int fogli = fc.Documento.Pagine.Count;
                fc.Scegli("Anelli e amuleti", true); await Attendi();
                if (fogli < 1 || fc.Documento.Pagine.Count < 4) { errori++; Log("ERRORE: le carte non seguono le scelte"); }
                FotografaFinestra(fc, Path.Combine(cartella, prefisso + "o5-carte-dorsi.png"));
                fc.Close();
                Operazioni.Oggetti = miei; CostruisciStrumenti();
            }
            if (!rapido)
            {
                // Schermate del tutorial del manuale: Il Mulino dei Lupi
                Width = 1044; Height = 788; // 1028×749: la misura delle figure del manuale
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

                // Avventure classiche: la finestra Nuovo progetto e Il Faro di Capo Nebbia
                var np = new FinestraNuovoProgetto(_impostazioni, true) { WindowStartupLocation = WindowStartupLocation.Manual, Left = 0, Top = 0 };
                np.Show();
                await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ContextIdle);
                np.UpdateLayout();
                FotografaFinestra(np, Path.Combine(cartella, "c1-nuovo-progetto.png"));
                np.Close();
                _doc.Carica(Esempi.FaroDiCapoNebbia(), null);
                await Attendi(); _mappa.Centra(); await Attendi();
                var f = _doc.Avventura;
                if (!PannelloStrumenti.Children.OfType<Expander>().Any(x => x.Header is FrameworkElement fe && Testi(fe).Contains("Cose")))
                { errori++; Log("ERRORE: la casella strumenti non è quella delle avventure classiche"); }
                Controlla_Click(this, new RoutedEventArgs());
                _doc.Selezione = null; await Attendi();
                _proprieta.ScrollToTop(); await Attendi();
                Fotografa(Path.Combine(cartella, "c2-faro.png"));
                var lanterna = f.TutteLeEntita().OfType<Cosa>().First(c => c.Reazioni.Count == 3);
                _vociClassiche(lanterna);
                _doc.Selezione = lanterna; await Attendi();
                Fotografa(Path.Combine(cartella, "c3-reazioni.png"));
                _doc.Selezione = f.TutteLeEntita().OfType<Persona>().First(); await Attendi();
                Fotografa(Path.Combine(cartella, "c4-personaggio.png"));
                _doc.Selezione = f.Collegamenti.First(c => c.Bloccata); await Attendi();
                Fotografa(Path.Combine(cartella, "c5-uscita-bloccata.png"));

                // un elemento nuovo: cursore sul nome provvisorio, già selezionato
                _azioni.Aggiungi(f.Stanze[0], Catalogo.CreaPersona()); await Attendi(); await Attendi();
                if (FocusManager.GetFocusedElement(this) is not TextBox { SelectedText: "viandante" })
                { errori++; Log("ERRORE: il nome del personaggio nuovo non è selezionato"); }
                // la reazione corta: si vedono solo i campi usati, più quelli aperti dal modello
                var viandante = (Persona)_doc.Selezione!;
                var scambio = ModuloClassico.Modelli(viandante).First().Crea();
                viandante.Reazioni.Add(scambio);
                scambio.DaAlGiocatoreId = f.TutteLeEntita().OfType<Cosa>().First().Id;
                viandante.TestiDopo.Add(new TestoDopo { DopoId = scambio.Id });
                _proprieta.ApriVoce(scambio); _proprieta.ApriVoce(viandante.TestiDopo[0]);
                _doc.Selezione = null; _doc.Selezione = viandante; await Attendi();
                if (!Contiene("Dà al giocatore") || Contiene("Fa sparire") || Contiene("Porta il giocatore in") || !Contiene("Dopo che è successo"))
                { errori++; Log("ERRORE: la reazione non mostra solo i campi usati"); }
                Tutti(_proprieta).OfType<Expander>().First(x => x.Header is TextBlock tb && tb.Text.StartsWith("Reazioni (")).BringIntoView(); await Attendi();
                Fotografa(Path.Combine(cartella, "c6-scambio.png"));
                // ⊕ lasciato su un punto vuoto: la voce suggerita crea lì la stanza, collegata
                var (casa, stanzePrima) = (f.Stanze[0], f.Stanze.Count);
                var suggerita = _mappa.MenuNuovaIn(casa, (casa.X + 700, casa.Y)).Items.OfType<MenuItem>().Single(v => v.Header?.ToString()?.Contains("suggerita") == true);
                suggerita.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent)); await Attendi();
                if (f.Stanze.Count != stanzePrima + 1 || f.Stanze[^1].X != casa.X + 700 || !_azioni.Collegate(casa, f.Stanze[^1]))
                { errori++; Log("ERRORE: ⊕ su un punto vuoto non crea la stanza collegata"); }
                foreach (var (finestra, nome) in new (Window, string)[] { (new FinestraTesto("Descrizione", f.Stanze[0].Descrizione), "c7-testo.png"), (new FinestraProva(f, f.Stanze[0], null), "c8-prova.png"), (new FinestraProva(m, m.Stanze[^1], new OpzioniProva(3, Array.Empty<string>())), "t10-prova.png") })
                {
                    finestra.WindowStartupLocation = WindowStartupLocation.Manual; finestra.Left = finestra.Top = 0;
                    finestra.Show();
                    await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ContextIdle);
                    finestra.UpdateLayout();
                    FotografaFinestra(finestra, Path.Combine(cartella, nome));
                    finestra.Close();
                }
            }
            Log("schermate salvate in " + cartella);
        }
        catch (Exception ex) { errori++; Log("ERRORE schermate: " + ex); }
        errori += App.ErroriRegistrati;
        Log(errori == 0 ? "AUTOTEST OK" : $"AUTOTEST FALLITO: {errori} errori");
        w.Flush();
        Closing -= Chiusura; // le prove modificano l'avventura: niente richiesta di salvataggio
        Application.Current.Shutdown(errori == 0 ? 0 : 1);
    }
}
