using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Forgia.Mac;

/// <summary>Schermata d'avvio: l'immagine della forgia, senza bordi, al centro dello schermo.</summary>
public static class SchermataAvvio
{
    public static Window? Mostra()
    {
        try
        {
            var immagine = new Bitmap(Avalonia.Platform.AssetLoader.Open(new Uri("avares://Forgia/Risorse/splash.png")));
            var w = new Window
            {
                Width = 640, Height = 380, CanResize = false, ShowInTaskbar = false, Topmost = true,
                SystemDecorations = SystemDecorations.None, WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = Brushes.Transparent, TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent },
                Content = new Image { Source = immagine, Stretch = Stretch.Uniform },
            };
            w.Show();
            return w;
        }
        catch { return null; }
    }
}
