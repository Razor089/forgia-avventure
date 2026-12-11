using System.Diagnostics;
using System.IO;
using System.Windows;
using Forgia.Core.Aggiornamenti;
using Velopack;
using Velopack.Sources;

namespace Forgia.App;

/// <summary>Aggiornamento di Forgia: cerca le release su GitHub, scarica e riavvia (Velopack).</summary>
public partial class MainWindow
{
    private readonly UpdateManager _aggiornamenti = new(SorgenteAggiornamenti());
    private UpdateInfo? _nuovaVersione;
    private bool _aggiornamentoScaricato;

    private static IUpdateSource SorgenteAggiornamenti()
    {
#if PROVA_AGGIORNAMENTI
        // solo nelle build di prova (-p:ProvaAggiornamenti=true): release da una cartella locale
        return new SimpleFileSource(new DirectoryInfo(Environment.GetEnvironmentVariable("FORGIA_AGGIORNAMENTI")!));
#else
        return new GithubSource(ControlloVersione.Repository, null, prerelease: true);
#endif
    }

    /// <param name="manuale">Chiesto dal menu: si risponde anche quando non c'è nulla di nuovo o la rete manca.</param>
    private async Task CercaAggiornamenti(bool manuale)
    {
        if (!_aggiornamenti.IsInstalled)
        {
            if (manuale && MessageBox.Show(this, "Questa copia di Forgia non si aggiorna da sola.\n\nAprire la pagina da cui scaricare l'ultima versione?",
                    "Forgia", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) ApriPaginaRelease();
            return;
        }
        if (manuale) Stato("Cerco aggiornamenti…");
        try
        {
            var trovata = await _aggiornamenti.CheckForUpdatesAsync();
            if (trovata == null)
            {
                if (manuale) Stato("Forgia è aggiornata.");
                return;
            }
            if (trovata.TargetFullRelease.Version != _nuovaVersione?.TargetFullRelease.Version) _aggiornamentoScaricato = false;
            _nuovaVersione = trovata;
            TestoAggiornamento.Text = $"È disponibile Forgia {trovata.TargetFullRelease.Version}.";
            BarraAggiornamento.Visibility = Visibility.Visible;
            if (manuale) Stato("È disponibile una nuova versione.");
        }
        catch (Exception ex)
        {
            // senza rete all'avvio non si disturba nessuno
            if (manuale) Stato("Impossibile cercare aggiornamenti: " + ex.Message);
        }
    }

    private static void ApriPaginaRelease()
    {
        try { Process.Start(new ProcessStartInfo(ControlloVersione.PaginaRelease) { UseShellExecute = true }); } catch { }
    }

    private async void Aggiorna_Click(object sender, RoutedEventArgs e)
    {
        if (_nuovaVersione is not { } nuova) return;
        PulsanteAggiorna.IsEnabled = false;
        try
        {
            if (!_aggiornamentoScaricato)
            {
                await _aggiornamenti.DownloadUpdatesAsync(nuova, p => Dispatcher.BeginInvoke(() => TestoAggiornamento.Text = $"Scarico Forgia {nuova.TargetFullRelease.Version}… {p}%"));
                _aggiornamentoScaricato = true;
            }
            await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background);
            TestoAggiornamento.Text = $"Forgia {nuova.TargetFullRelease.Version} è pronta: si installa riavviando.";

            // Per sostituire i file Velopack chiude ogni copia di Forgia: le altre finestre perderebbero le modifiche
            if (AltreCopieAperte())
            {
                MessageBox.Show(this, "Ci sono altre finestre di Forgia aperte.\n\nSalva e chiudile, poi premi di nuovo «Aggiorna e riavvia».", "Forgia", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!ConfermaAbbandono()) return;
            var argomenti = _doc.Percorso != null && File.Exists(_doc.Percorso) ? new[] { _doc.Percorso } : Array.Empty<string>();
            _aggiornamenti.WaitExitThenApplyUpdates(nuova.TargetFullRelease, silent: false, restart: true, restartArgs: argomenti);
            Closing -= Chiusura; // abbiamo già chiesto
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            App.Registra("Aggiornamento", ex);
            TestoAggiornamento.Text = "Aggiornamento non riuscito: " + ex.Message;
        }
        finally { PulsanteAggiorna.IsEnabled = true; }
    }

    private static bool AltreCopieAperte()
    {
        using var io = Process.GetCurrentProcess();
        return Process.GetProcessesByName(io.ProcessName).Any(p =>
        {
            using (p)
            {
                if (p.Id == io.Id) return false;
                try { return string.Equals(p.MainModule?.FileName, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase); }
                catch { return true; } // non si può sapere: meglio chiedere
            }
        });
    }

    private void AggiornamentoDopo_Click(object sender, RoutedEventArgs e) => BarraAggiornamento.Visibility = Visibility.Collapsed;
    private async void CercaAggiornamenti_Click(object sender, RoutedEventArgs e) => await CercaAggiornamenti(true);

    private void AggiornamentiAllAvvio_Click(object sender, RoutedEventArgs e)
    {
        _impostazioni.CercaAggiornamenti = VoceAggiornamenti.IsChecked;
        _impostazioni.Salva();
    }
}
