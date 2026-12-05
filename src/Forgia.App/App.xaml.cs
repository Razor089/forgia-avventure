using System.Windows;
using System.Windows.Threading;

namespace Forgia.App;

public partial class App : Application
{
    private void ErroreNonGestito(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show("Si è verificato un errore imprevisto:\n\n" + e.Exception.Message, "Forgia",
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
