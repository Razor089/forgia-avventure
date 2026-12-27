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
Console.WriteLine(errori == 0 ? "ok" : $"{errori} prove non superate");
return errori == 0 ? 0 : 1;
