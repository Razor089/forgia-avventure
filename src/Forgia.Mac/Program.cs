using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace Forgia.Mac;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Registra("fatale", e.ExceptionObject as Exception);
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>Registro degli errori: errori.log nella cartella delle impostazioni di Forgia.</summary>
    public static void Registra(string origine, Exception? ex)
    {
        try
        {
            Directory.CreateDirectory(Impostazioni.Cartella);
            File.AppendAllText(Path.Combine(Impostazioni.Cartella, "errori.log"), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {origine}\n{ex}\n\n");
        }
        catch { }
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
}

public sealed class App : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        // Tema scelto (Classico, Standard, Studio o Neumorfico): pennelli del tema Fluent ridefiniti e pulsanti propri.
        // Si può forzare con --tema <nome> (lo usa il collaudo per fotografare tutti i temi).
        var tema = Tema.Leggi(Impostazioni.Carica().Tema);
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "--tema");
        if (i >= 0 && i + 1 < args.Length) tema = Tema.Leggi(args[i + 1]);
        Tema.Applica(tema);
        Resources.MergedDictionaries.Add(new Avalonia.Markup.Xaml.Styling.ResourceInclude(new Uri("avares://Forgia/"))
        {
            Source = new Uri($"avares://Forgia/Temi/{tema}.axaml"),
        });
        RequestedThemeVariant = tema == TemaInterfaccia.Studio ? ThemeVariant.Dark : ThemeVariant.Light;
        Name = "Forgia";
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Un errore dell'interfaccia viene registrato e non chiude l'editor
        Avalonia.Threading.Dispatcher.UIThread.UnhandledException += (_, e) => { Program.Registra("interfaccia", e.Exception); e.Handled = true; };
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var argomenti = desktop.Args ?? Array.Empty<string>();
            // schermata d'avvio: compare subito e si chiude quando l'editor è pronto
            Window? avvio = argomenti.Contains("--anteprima") ? null : SchermataAvvio.Mostra();
            var principale = new FinestraPrincipale(argomenti);
            desktop.MainWindow = principale;
            if (avvio != null)
                principale.Opened += async (_, _) => { await Task.Delay(700); avvio.Close(); };
        }
        base.OnFrameworkInitializationCompleted();
    }
}

