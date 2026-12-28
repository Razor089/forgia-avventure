// Apre l'editor Avalonia senza schermo, carica l'esempio e salva schermate PNG nella cartella indicata.
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Threading;
using Forgia.Core.Catalogo;
using Forgia.Core.Modello;
using Forgia.Mac;

var uscita = args.Length > 0 ? args[0] : "schermate";
// --tema standard|studio|neumorfico: schermate principali con il prefisso del tema (il tema lo legge App.Initialize)
int it = Array.IndexOf(args, "--tema");
string prefisso = it >= 0 && it + 1 < args.Length && !args[it + 1].Equals("classico", StringComparison.OrdinalIgnoreCase) ? args[it + 1].ToLowerInvariant() + "-" : "";
Directory.CreateDirectory(uscita);

// bestiario personale di prova, in una cartella temporanea
var bestiario = Forgia.Core.Catalogo.BestiarioPersonale.Carica(Path.Combine(Path.GetTempPath(), "forgia-prova", "bestiario.json"));
var mio = Forgia.Core.Catalogo.BestiarioPersonale.NuovoMostro();
mio.Nome = "drago di carta";
bestiario.Mostri.Clear();
bestiario.Mostri.Add(mio);
Forgia.Core.Editor.Operazioni.Personale = bestiario;
Forgia.Core.Editor.Operazioni.Oggetti = new Forgia.Core.Catalogo.OggettiPersonali(Path.Combine(Path.GetTempPath(), "forgia-prova", "oggetti.json"));

AppBuilder.Configure<App>()
    .UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .SetupWithoutStarting();

var w = new FinestraPrincipale(Array.Empty<string>()) { Width = 1440, Height = 900 };
w.Show();
void Attendi() { for (int i = 0; i < 5; i++) { Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); } }
void Scatta(string nome) { Attendi(); w.CaptureRenderedFrame()?.Save(Path.Combine(uscita, prefisso + nome + ".png")); Console.WriteLine("schermata " + prefisso + nome); }

Scatta("01_vuota");
var esempio = Esempi.CriptaDelBosco();
w.Documento.Carica(esempio, null);
w.Mappa.Centra();
Scatta("02_esempio");
w.MostraAggiornamento(new(new Version(9, 9, 9), ""));
Scatta("02_esempio_aggiornamento");
w.NascondiAggiornamento();
w.Documento.Selezione = esempio.Stanze.First(s => s.Nome == "Sala delle tombe");
Scatta("03_stanza");
w.Documento.Selezione = esempio.TutteLeEntita().OfType<Mostro>().First(m => m.Comportamento == Comportamento.Guardingo);
Scatta("04_mostro");
w.Documento.Selezione = esempio.Collegamenti.First(c => c.Porta != null);
Scatta("05_uscita");
w.Documento.Selezione = null;
Scatta("06_avventura");
w.CercaMostro("drago");
Scatta("07_cerca_drago");
var rocca = Esempi.RoccaCorvina();
w.Documento.Carica(rocca, null);
w.Mappa.Centra();
w.Documento.Selezione = rocca.TutteLeEntita().OfType<Oggetto>().First(o => o.Tipo == TipoOggetto.Fulcro);
Scatta("09_rocca_fulcro");
var evocatore = rocca.TutteLeEntita().OfType<Mostro>().First(m => m.EvocaIds.Count > 0);
w.Documento.Selezione = evocatore;
w.Height = 5200;
Scatta("12_evocazione");
w.Documento.Selezione = rocca.TutteLeEntita().OfType<Oggetto>().First(o => o.Tipo == TipoOggetto.Fulcro);
w.Width = 980; w.Height = 680;
Scatta("10_stretta");
w.Width = 2400; w.Height = 1000;
Scatta("11_larga");
w.Width = 1440; w.Height = 900;
var cripta = Esempi.CriptaDelBosco();
w.Documento.Carica(cripta, null);
var tobia = cripta.TutteLeEntita().OfType<Personaggio>().First();
w.Documento.Selezione = tobia;
Scatta("12_personaggio");
var fd = new FinestraDialogo(w.Documento, tobia);
fd.Show();

Attendi(); fd.CaptureRenderedFrame()?.Save(Path.Combine(uscita, prefisso + "13_dialogo.png"));
fd.Close();
var b = new FinestraBestiario(bestiario) { Width = 1100, Height = 800 };
b.Show();
for (int i = 0; i < 5; i++) { Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); }
b.CaptureRenderedFrame()?.Save(Path.Combine(uscita, prefisso + "08_bestiario.png"));
Console.WriteLine("schermata 08_bestiario");
// avventure classiche: la finestra Nuovo progetto e Il Faro di Capo Nebbia
var np = new FinestraNuovoProgetto(new Impostazioni(), true);
np.Show();
for (int i = 0; i < 5; i++) { Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); }
np.CaptureRenderedFrame()?.Save(Path.Combine(uscita, prefisso + "14_nuovo_progetto.png"));
np.Close();
var faro = Esempi.FaroDiCapoNebbia();
w.Documento.Carica(faro, null);
w.Mappa.Centra();
w.Documento.Selezione = null;
Scatta("15_faro");
w.Documento.Selezione = faro.TutteLeEntita().OfType<Cosa>().First(c => c.Reazioni.Count == 3);
Scatta("16_faro_reazioni");
w.Documento.Selezione = faro.TutteLeEntita().OfType<Persona>().First();
Scatta("17_faro_personaggio");
w.Documento.Selezione = faro.Collegamenti.First(c => c.Bloccata);
Scatta("18_faro_uscita");

// Il pannello Proprietà deve scorrere: rotella in ogni punto, barra trascinata, posizione tenuta dopo una modifica.
// Le schermate da sole non lo dicono (il pannello senza stile si vedeva, ma restava fermo).
int errori = 0;
void Verifica(bool ok, string cosa) { Console.WriteLine((ok ? "  ok   " : "  FAIL ") + cosa); if (!ok) errori++; }
w.Width = 1280; w.Height = 760;
void ProvaScorrimento(string nome, Avventura a, object? selezione)
{
    w.Documento.Selezione = selezione; Attendi();
    var p = w.GetVisualDescendants().OfType<PannelloProprieta>().Single();
    var o = p.TranslatePoint(new Point(0, 0), w)!.Value;
    var prima = Forgia.Core.Salvataggio.FileAvventura.Serializza(a);
    int fermi = 0;
    for (double y = 20; y < p.Bounds.Height - 10; y += 40)
        foreach (var x in new[] { 15.0, 120, 300 })
        {
            p.Offset = default; Attendi();
            w.MouseMove(o + new Point(x, y)); w.MouseWheel(o + new Point(x, y), new Vector(0, -1)); Attendi();
            if (p.Offset.Y <= 0) fermi++;
        }
    Verifica(p.Extent.Height > p.Viewport.Height && p.Viewport.Height > 0 && fermi == 0, $"proprietà ({nome}): la rotella scorre ovunque{(fermi > 0 ? $" (fermo in {fermi} punti)" : "")}");
    Verifica(Forgia.Core.Salvataggio.FileAvventura.Serializza(a) == prima, $"proprietà ({nome}): la rotella non cambia i valori");
    p.Offset = new Vector(0, 100000); Attendi();
    Verifica(Math.Abs(p.Offset.Y + p.Viewport.Height - p.Extent.Height) < 2, $"proprietà ({nome}): si arriva in fondo");
    p.Offset = default; Attendi();
    var barra = p.GetVisualDescendants().OfType<ScrollBar>().Single(b => ReferenceEquals(b.TemplatedParent, p) && b.Orientation == Avalonia.Layout.Orientation.Vertical);
    var cursore = barra.GetVisualDescendants().OfType<Thumb>().First();
    var c = cursore.TranslatePoint(new Point(cursore.Bounds.Width / 2, cursore.Bounds.Height / 2), w)!.Value;
    w.MouseMove(c); w.MouseDown(c, MouseButton.Left); w.MouseMove(c + new Point(0, 60)); w.MouseUp(c + new Point(0, 60), MouseButton.Left); Attendi();
    Verifica(p.Offset.Y > 0, $"proprietà ({nome}): si scorre trascinando la barra");
    p.Offset = new Vector(0, 300); Attendi();
    w.Documento.Modifica(() => { }); Attendi();
    Verifica(Math.Abs(p.Offset.Y - 300) < 2, $"proprietà ({nome}): dopo una modifica resta dov'era (ora {p.Offset.Y:0})");
}
var bosco = Esempi.CriptaDelBosco();
w.Documento.Carica(bosco, null);
ProvaScorrimento("stanza", bosco, bosco.Stanze.First(s => s.Nome == "Sala delle tombe"));
Scatta("19_proprieta_scorse");
ProvaScorrimento("mostro", bosco, bosco.TutteLeEntita().OfType<Mostro>().First());
ProvaScorrimento("avventura", bosco, null);
w.Documento.Carica(faro, null);
ProvaScorrimento("cosa classica", faro, faro.TutteLeEntita().OfType<Cosa>().First(x => x.Reazioni.Count == 3));

// Mappa da tavolo: clic = schermo intero, trascinare, duplicare, segnalini, arredo personalizzato, anteprima di stampa
{
    void Foto(Avalonia.Controls.Window f, string nome) { Attendi(); f.CaptureRenderedFrame()?.Save(Path.Combine(uscita, prefisso + nome + ".png")); Console.WriteLine("schermata " + prefisso + nome); }
    var a = Esempi.RoccaCorvina();
    w.Documento.Carica(a, null);
    w.Height = 1000;
    var stanza = a.Stanze.First(s => s.Nome == "Refettorio");
    w.Documento.Selezione = stanza; Attendi();
    AnteprimaMappa Mappa() => w.GetVisualDescendants().OfType<AnteprimaMappa>().Single();
    void Porta() { Avalonia.Controls.ControlExtensions.BringIntoView(Mappa()); Attendi(); }
    void Trascina(Avalonia.Controls.Window f, AnteprimaMappa m, double x, double y, double dx, double dy, RawInputModifiers tasti = RawInputModifiers.None)
    {
        var da = m.TranslatePoint(m.PuntoDi(x, y), f)!.Value; var verso = m.TranslatePoint(m.PuntoDi(x + dx, y + dy), f)!.Value;
        f.MouseMove(da, tasti); f.MouseDown(da, MouseButton.Left, tasti); f.MouseMove((da + verso) / 2, tasti); f.MouseMove(verso, tasti); f.MouseUp(verso, MouseButton.Left, tasti); Attendi();
    }
    Porta();
    var prima = Forgia.Core.Salvataggio.FileAvventura.Serializza(a);
    var pianta = Forgia.Core.Mappe.Pianta.Da(a, stanza);
    var tavolo = pianta.Arredi.First(x => x.Tipo == TipoArredo.Tavolo);
    Trascina(w, Mappa(), tavolo.X + 0.5, tavolo.Y + 0.5, 0, 0);
    var grande = w.OwnedWindows.OfType<FinestraMappa>().SingleOrDefault();
    Verifica(grande != null, "mappa: un clic la apre a schermo intero");
    Verifica(Forgia.Core.Salvataggio.FileAvventura.Serializza(a) == prima && !w.Documento.PuoAnnullare, "mappa: il clic non cambia l'avventura");
    if (grande != null)
    {
        Attendi();
        Foto(grande, "20_mappa_intera");
        var m = grande.Mappa;
        Trascina(grande, m, tavolo.X + 0.5, tavolo.Y + 0.5, 0, 1);
        var spostato = stanza.Arredi.FirstOrDefault(x => x.Tipo == TipoArredo.Tavolo);
        Verifica(spostato?.Y == tavolo.Y + 1 && spostato.X == tavolo.X, "mappa intera: si trascina un arredo");
        int quanti = stanza.Arredi.Count;
        Trascina(grande, m, spostato!.X + 0.5, spostato.Y + 0.5, 0, -2, RawInputModifiers.Alt);
        Verifica(stanza.Arredi.Count == quanti + 1 && spostato.Y == tavolo.Y + 1 && stanza.Arredi[^1].Y == tavolo.Y - 1, "mappa intera: ⌥ + trascina duplica l'arredo");
        var mostro = Forgia.Core.Mappe.Pianta.Da(a, stanza).Segnalini.First(x => x.Mostro);
        var altri = Forgia.Core.Mappe.Pianta.Da(a, stanza).Segnalini.Where(x => x != mostro).Select(x => (x.X, x.Y)).ToList();
        int dx = mostro.X > pianta.Larghezza / 2 ? -3 : 3;
        Trascina(grande, m, mostro.X + 0.5, mostro.Y + 0.5, dx, 0);
        var dopo = Forgia.Core.Mappe.Pianta.Da(a, stanza).Segnalini;
        Verifica(dopo.First(x => x.Elemento == mostro.Elemento).X == mostro.X + dx, "mappa intera: si trascina un nemico");
        Verifica(dopo.Where(x => x.Elemento != mostro.Elemento).Select(x => (x.X, x.Y)).SequenceEqual(altri), "mappa intera: gli altri segnalini restano fermi");
        var voci = m.MenuIn(m.PuntoDi(spostato.X + 0.5, spostato.Y + 0.5)).Items.OfType<Avalonia.Controls.MenuItem>().ToList();
        voci.Single(v => v.Header!.ToString()!.Contains("Duplica")).RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.MenuItem.ClickEvent)); Attendi();
        Verifica(stanza.Arredi.Count == quanti + 2, "mappa intera: «Duplica» dal menu");
        Foto(grande, "21_mappa_modificata");
        grande.KeyPress(Key.Z, RawInputModifiers.Control, PhysicalKey.Z, "z"); Attendi();
        Verifica(m.Stanza.Arredi.Count == quanti + 1 && !ReferenceEquals(m.Stanza, stanza), "mappa intera: annulla e continua sulla stanza ripristinata");
        grande.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null); Attendi();
        Verifica(!w.OwnedWindows.OfType<FinestraMappa>().Any(), "mappa intera: Esc la chiude");
    }
    var fa = new FinestraArredo(new Arredo { Tipo = TipoArredo.Personalizzato, Nome = "pianoforte", Sigla = "PF", Tinta = TintaArredo.Scuro, Larghezza = 2, Altezza = 1, Etichetta = "pianoforte" });
    fa.Show(); Foto(fa, "22_arredo");
    Verifica(fa.Arredo is { Nome: "pianoforte", Sigla: "PF", Tinta: TintaArredo.Scuro, Larghezza: 2, Altezza: 1, Etichetta: "pianoforte" }, "arredo personalizzato: la finestra conserva i valori");
    fa.Close();
    var fs = new FinestraStampa(w.Documento.Avventura, w.Documento.Avventura.Stanze.First(s => s.Nome == "Refettorio"));
    fs.Show(); Foto(fs, "23_stampa");
    Verifica(fs.Documento.Pagine.Count > 1, $"anteprima di stampa: {fs.Documento.Pagine.Count} pagine in scala reale");
    fs.KeyPress(Key.PageDown, RawInputModifiers.None, PhysicalKey.PageDown, null); Foto(fs, "24_stampa_foglio");
    Verifica(fs.Pagina == 1, "anteprima di stampa: si sfoglia");
    fs.GetVisualDescendants().OfType<Avalonia.Controls.RadioButton>().Single(r => r.Content is Avalonia.Controls.TextBlock { Text: var t } && t!.StartsWith("Una stanza")).IsChecked = true; Attendi();
    Verifica(fs.Documento.Pagine.Count == 1 && fs.Pagina == 0, "anteprima di stampa: segue le opzioni");
    fs.Close();

    // oggetti magici e personalizzati, «I miei oggetti» e carte
    var refett = w.Documento.Avventura.Stanze.First(s => s.Nome == "Refettorio");
    var spada = Forgia.Core.Editor.Operazioni.CreaDaCodice("magico:lingua_di_fiamme")!;
    var lanterna = (Oggetto)Forgia.Core.Editor.Operazioni.CreaDaCodice("oggetto:Meraviglioso")!;
    w.Documento.Modifica(() => { refett.Contenuto.Add(spada); refett.Contenuto.Add(lanterna); });
    w.Documento.Selezione = spada; Attendi(); Foto(w, "25_spada");
    Verifica(w.GetVisualDescendants().OfType<AnteprimaCarta>().Count() == 1, "oggetto magico: scheda con la carta");
    w.Documento.Selezione = lanterna; Attendi();
    lanterna.Nome = "lanterna di Zarok"; lanterna.Scheda!.Rarita = Rarita.Raro; lanterna.Scheda.Effetto = EffettoMagico.Incantesimo; lanterna.Scheda.Incantesimo = "sp_palla"; Attendi();
    var incantesimi = w.GetVisualDescendants().OfType<Avalonia.Controls.TextBlock>().LastOrDefault(t => t.Text == "Incantesimo");
    Verifica(incantesimi != null, "oggetto personalizzato: con l'effetto compaiono i suoi campi");
    incantesimi?.RaiseEvent(new Avalonia.Controls.RequestBringIntoViewEventArgs { RoutedEvent = Avalonia.Controls.Control.RequestBringIntoViewEvent, TargetObject = incantesimi, TargetRect = new Avalonia.Rect(incantesimi.Bounds.Size) }); Attendi(); Foto(w, "26_effetto");
    Forgia.Core.Editor.Operazioni.SalvaTraIMieiOggetti(lanterna); Attendi();
    foreach (var (finestra, scelta, cerca, chi) in new Func<(Avalonia.Controls.Window, SceltaCatalogo, string, string)>[]
    {
        () => { var f = new FinestraOggetti(new Forgia.Core.Catalogo.OggettiPersonali(Path.Combine(uscita, prefisso + "oggetti-vuoti.json"))); return (f, f.Catalogo, "arco lungo +2", "oggetti"); },
        () => { var f = new FinestraBestiario(new Forgia.Core.Catalogo.BestiarioPersonale(Path.Combine(uscita, prefisso + "bestiario-vuoto.json"))); return (f, f.Manuale, "goblin", "bestiario"); },
    }.Select(crea => crea()))
    {
        int Copie() => finestra.GetVisualDescendants().OfType<Avalonia.Controls.ListBoxItem>().Count(i => i.Tag is Entita);
        finestra.Show(); Attendi(); Foto(finestra, "30_" + chi + "_vuoto");
        Verifica(finestra.GetVisualDescendants().OfType<Avalonia.Controls.TextBox>().Count(t => t.IsEffectivelyVisible) == 1, chi + ": senza voci non mostra le proprietà dell'avventura");
        scelta.CercaEScegli(cerca); Attendi(); Foto(finestra, "31_" + chi + "_scelto");
        Verifica(Copie() == 1, chi + ": la voce scelta crea la copia");
        scelta.CercaEScegli("nessunacosacosi"); Attendi();
        Verifica(Copie() == 1, chi + ": senza risultati non crea niente");
        finestra.Close();
    }
    var fo = new FinestraOggetti(Forgia.Core.Editor.Operazioni.Oggetti!) { Width = 1100, Height = 800 };
    fo.Show(); Foto(fo, "27_miei_oggetti"); fo.Close();
    Verifica(Forgia.Core.Editor.Operazioni.Oggetti!.Oggetti.Any(o => o.Nome == "lanterna di Zarok"), "«I miei oggetti» conserva l'oggetto salvato");
    var fc = new FinestraCarte(w.Documento.Avventura);
    fc.Show(); Foto(fc, "28_carte");
    int fogli = fc.Documento.Pagine.Count;
    fc.Scegli("Anelli e amuleti", true); Foto(fc, "29_carte_dorsi");
    Verifica(fogli >= 1 && fc.Documento.Pagine.Count >= 4, $"carte: {fogli} foglio, poi {fc.Documento.Pagine.Count} con anelli e dorsi");
    fc.Close();
}
Console.WriteLine(errori == 0 ? "ok" : $"{errori} prove non superate");
return errori == 0 ? 0 : 1;
