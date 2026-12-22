// Apre l'editor Avalonia senza schermo, carica l'esempio e salva schermate PNG nella cartella indicata.
using Avalonia;
using Avalonia.Headless;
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
Console.WriteLine("ok");
