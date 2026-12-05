using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace Forgia.Mac;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
}

public sealed class App : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        RequestedThemeVariant = ThemeVariant.Light;
        Name = "Forgia";
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new FinestraPrincipale(desktop.Args ?? Array.Empty<string>());
        base.OnFrameworkInitializationCompleted();
    }
}

/// <summary>Colori e font in stile Dungeons &amp; Dragons (gli stessi dell'editor Windows).</summary>
public static class Tema
{
    public static readonly Color ColoreFondo = Color.FromRgb(0x1B, 0x15, 0x12);
    public static readonly Color ColoreOro = Color.FromRgb(0xC9, 0xA2, 0x4A);
    public static readonly Color ColoreRosso = Color.FromRgb(0x8E, 0x1B, 0x1B);

    public static readonly IBrush Fondo = new SolidColorBrush(ColoreFondo);
    public static readonly IBrush Pannello = new SolidColorBrush(Color.FromRgb(0x2A, 0x21, 0x1B));
    public static readonly IBrush Oro = new SolidColorBrush(ColoreOro);
    public static readonly IBrush Rosso = new SolidColorBrush(ColoreRosso);
    public static readonly IBrush RossoScuro = new SolidColorBrush(Color.FromRgb(0x4A, 0x0E, 0x0E));
    public static readonly IBrush Pergamena = new SolidColorBrush(Color.FromRgb(0xF1, 0xE3, 0xC3));
    public static readonly IBrush PergamenaScura = new SolidColorBrush(Color.FromRgb(0xE2, 0xCC, 0x9A));
    public static readonly IBrush Inchiostro = new SolidColorBrush(Color.FromRgb(0x2B, 0x1D, 0x12));
    public static readonly IBrush TestoChiaro = new SolidColorBrush(Color.FromRgb(0xEA, 0xDB, 0xB8));
    public static readonly IBrush Nota = new SolidColorBrush(Color.FromRgb(0x7A, 0x5C, 0x3A));

    public static readonly FontFamily Titoli = new("Georgia, Times New Roman, serif");
    public static readonly FontFamily Testo = new("Palatino, Palatino Linotype, Georgia, serif");
    public static readonly FontFamily Codice = new("Menlo, Consolas, monospace");
    /// <summary>Font per i simboli (☠ ⚔ ⛨ …).</summary>
    public static readonly FontFamily Simboli = new("Apple Symbols, Segoe UI Symbol, DejaVu Sans, sans-serif");
}
