using System.Windows;
using Velopack;

namespace Forgia.App;

/// <summary>Punto di ingresso: prima Velopack (installazione e aggiornamenti), poi l'editor.</summary>
public static class Avvio
{
    [STAThread]
    public static void Main()
    {
        // Durante installazione e disinstallazione Run() fa il suo lavoro e chiude il processo.
        // Niente aggiornamento automatico all'avvio: chiuderebbe le altre finestre di Forgia senza chiedere di salvare.
        VelopackApp.Build().SetAutoApplyOnStartup(false).Run();

        new SplashScreen("risorse/splash.png").Show(autoClose: true);
        var app = new App();
        app.InitializeComponent();
        app.Run();
    }
}
