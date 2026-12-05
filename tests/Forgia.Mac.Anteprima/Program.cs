// Apre l'editor Avalonia senza schermo, carica l'esempio e salva schermate PNG nella cartella indicata.
using Avalonia;
using Avalonia.Headless;
using Avalonia.Threading;
using Forgia.Core.Catalogo;
using Forgia.Core.Modello;
using Forgia.Mac;

var uscita = args.Length > 0 ? args[0] : "schermate";
Directory.CreateDirectory(uscita);

AppBuilder.Configure<App>()
    .UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .SetupWithoutStarting();

var w = new FinestraPrincipale(Array.Empty<string>()) { Width = 1440, Height = 900 };
w.Show();
void Attendi() { for (int i = 0; i < 5; i++) { Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); } }
void Scatta(string nome) { Attendi(); w.CaptureRenderedFrame()?.Save(Path.Combine(uscita, nome + ".png")); Console.WriteLine("schermata " + nome); }

Scatta("01_vuota");
var esempio = Esempi.CriptaDelBosco();
w.Documento.Carica(esempio, null);
w.Mappa.Centra();
Scatta("02_esempio");
w.Documento.Selezione = esempio.Stanze.First(s => s.Nome == "Sala delle tombe");
Scatta("03_stanza");
w.Documento.Selezione = esempio.TutteLeEntita().OfType<Mostro>().First(m => m.Comportamento == Comportamento.Guardingo);
Scatta("04_mostro");
w.Documento.Selezione = esempio.Collegamenti.First(c => c.Porta != null);
Scatta("05_uscita");
w.Documento.Selezione = null;
Scatta("06_avventura");
Console.WriteLine("ok");
