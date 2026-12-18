using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Forgia.App;

public partial class App : Application
{
    private bool _inErrore;

    /// <summary>Registro degli errori: %AppData%\Forgia\errori.log (con la traccia completa).</summary>
    public static string FileErrori => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Forgia", "errori.log");

    public static int ErroriRegistrati;

    public static void Registra(string origine, Exception? ex)
    {
        ErroriRegistrati++;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FileErrori)!);
            File.AppendAllText(FileErrori, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {origine}\n{ex}\n\n");
        }
        catch { /* il registro non deve mai far cadere il programma */ }
        try { Console.Error.WriteLine($"[{origine}] {ex}"); } catch { }
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, a) => Registra("AppDomain (fatale)", a.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, a) => { Registra("Task", a.Exception); a.SetObserved(); };
        // Di serie si disegna senza scheda video: Direct3D 9 (d3d9.dll) su alcuni sistemi
        // fa cadere il processo in modo nativo, senza eccezioni intercettabili.
        bool gpu = (Impostazioni.Carica().UsaSchedaVideo || e.Args.Contains("--gpu")) && !e.Args.Contains("--software");
        if (!gpu) System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        // Tema: dalle impostazioni, oppure --tema <nome> (usato dal collaudo per fotografare tutti i temi)
        var tema = Temi.Leggi(Impostazioni.Carica().Tema);
        int i = Array.IndexOf(e.Args, "--tema");
        if (i >= 0 && i + 1 < e.Args.Length) tema = Temi.Leggi(e.Args[i + 1]);
        Temi.Applica(this, tema);
        System.Windows.EventManager.RegisterClassHandler(typeof(System.Windows.Controls.ScrollViewer), UIElement.MouseWheelEvent,
            new System.Windows.Input.MouseWheelEventHandler(RotellaProporzionale), handledEventsToo: true);
        base.OnStartup(e);
    }

    private static System.Windows.Input.MouseWheelEventArgs? _ultimaRotella;

    /// <summary>
    /// WPF scorre di tre righe per ogni evento della rotella, qualunque sia l'ampiezza: le rotelle veloci
    /// (e i touchpad) che mandano più scatti in un solo evento scorrevano pochissimo. Qui si aggiungono gli
    /// scatti mancanti, solo sul primo pannello scorrevole che riceve l'evento.
    /// </summary>
    private static void RotellaProporzionale(object sender, System.Windows.Input.MouseWheelEventArgs e)
    {
        if (ReferenceEquals(e, _ultimaRotella) || sender is not System.Windows.Controls.ScrollViewer sv) return;
        _ultimaRotella = e;
        if (!e.Handled) return;   // non l'ha gestito un pannello scorrevole: niente da aggiungere
        int scatti = Math.Abs(e.Delta) / System.Windows.Input.Mouse.MouseWheelDeltaForOneLine;
        int righe = Math.Min(scatti - 1, 50) * Math.Max(1, SystemParameters.WheelScrollLines);
        for (int k = 0; k < righe; k++)
            if (e.Delta < 0) sv.LineDown(); else sv.LineUp();
    }

    private static bool ErroreDiRendering(Exception ex)
    {
        for (var x = ex; x != null; x = x.InnerException)
            if (x.Message.Contains("UCEERR", StringComparison.OrdinalIgnoreCase) || (uint)x.HResult is 0x88980406 or 0x8898009B or 0x88980003)
                return true;
        return false;
    }

    private void ErroreNonGestito(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Registra("Interfaccia", e.Exception);
        e.Handled = true;
        if (ErroreDiRendering(e.Exception))
        {
            // La scheda video ha fatto cadere il thread di rendering di WPF: si passa
            // al disegno software (più lento ma sicuro) e lo si ricorda per le prossime volte.
            System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
            var imp = (MainWindow as MainWindow)?.Impostazioni ?? Impostazioni.Carica();
            if (imp.UsaSchedaVideo)
            {
                imp.UsaSchedaVideo = false;
                imp.Salva();
            }
            return;
        }
        if (MainWindow is MainWindow { InAutotest: true }) return;
        if (Environment.GetCommandLineArgs().Contains("--autotest"))
        {
            // collaudo senza nessuno davanti: niente finestre di messaggio, si esce con un errore
            Console.Error.WriteLine("ERRORE prima del collaudo: " + e.Exception);
            Shutdown(3);
            return;
        }
        // Niente finestre a raffica: se l'errore si ripete mentre il messaggio è aperto
        // (per esempio durante un calcolo del layout) lo registriamo e basta.
        if (_inErrore) return;
        _inErrore = true;
        try
        {
            MessageBox.Show("Si è verificato un errore imprevisto:\n\n" + e.Exception.Message +
                            "\n\nI dettagli sono nel file:\n" + FileErrori, "Forgia",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { _inErrore = false; }
    }
}
