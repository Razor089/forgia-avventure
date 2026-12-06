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
        // Tema "tomo del Master": texture, pennelli del tema Fluent ridefiniti, pulsanti d'ottone
        Resources.MergedDictionaries.Add(new Avalonia.Markup.Xaml.Styling.ResourceInclude(new Uri("avares://Forgia/"))
        {
            Source = new Uri("avares://Forgia/Tema.axaml"),
        });
        RequestedThemeVariant = ThemeVariant.Light;
        Name = "Forgia";
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Un errore dell'interfaccia viene registrato e non chiude l'editor
        Avalonia.Threading.Dispatcher.UIThread.UnhandledException += (_, e) => { Program.Registra("interfaccia", e.Exception); e.Handled = true; };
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

    /// <summary>Cinzel (SIL OFL), incluso nell'app; Georgia se non si carica.</summary>
    public static readonly FontFamily Titoli = new("avares://Forgia/Risorse#Cinzel, Georgia, serif");
    public static readonly FontFamily Testo = new("Palatino, Palatino Linotype, Georgia, serif");
    public static readonly FontFamily Codice = new("Menlo, Consolas, monospace");
    /// <summary>Font per i simboli (☠ ⚔ ⛨ …).</summary>
    public static readonly FontFamily Simboli = new("Apple Symbols, Segoe UI Symbol, DejaVu Sans, sans-serif");

    // ------------------------------------------------------------------
    //  Texture e pennelli del tema (definiti in Tema.axaml)
    // ------------------------------------------------------------------
    public static IBrush Risorsa(string chiave) =>
        Application.Current?.TryGetResource(chiave, null, out var r) == true && r is IBrush b ? b : Brushes.Transparent;

    public static IBrush TexCuoio => Risorsa("TexCuoio");
    public static IBrush TexCuoioRosso => Risorsa("TexCuoioRosso");
    public static IBrush TexLegno => Risorsa("TexLegno");
    public static IBrush TexOttone => Risorsa("TexOttone");
    public static IBrush TexPergamena => Risorsa("TexPergamena");
    public static IBrush SmussoOro => Risorsa("SmussoOro");
    public static IBrush SmussoOroInverso => Risorsa("SmussoOroInverso");
    public static IBrush OmbraInterna => Risorsa("OmbraInterna");
    public static IBrush OttoneLucido => Risorsa("OttoneLucido");

    private static LinearGradientBrush Verticale(params (uint Colore, double Pos)[] stop)
    {
        var g = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative) };
        foreach (var (c, p) in stop) g.GradientStops.Add(new GradientStop(Color.FromUInt32(c), p));
        return g;
    }

    /// <summary>Cornice d'oro smussata con la pergamena incassata e un'ombra portata disegnata a mano.</summary>
    public static Control Cornice(Control contenuto)
    {
        var interno = new Panel();
        interno.Children.Add(contenuto);
        interno.Children.Add(new Border { Height = 6, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top, Background = OmbraInterna, IsHitTestVisible = false });
        var pergamena = new Border { CornerRadius = new CornerRadius(2), BorderBrush = new SolidColorBrush(Color.FromArgb(0xAA, 0x3A, 0x24, 0x10)), BorderThickness = new Thickness(1), Background = TexPergamena, ClipToBounds = true, Child = interno };
        var smusso2 = new Border { CornerRadius = new CornerRadius(3), BorderBrush = SmussoOroInverso, BorderThickness = new Thickness(1), Child = pergamena };
        var smusso = new Border { CornerRadius = new CornerRadius(4), BorderBrush = SmussoOro, BorderThickness = new Thickness(2), Child = smusso2 };
        var bordo = new Border { CornerRadius = new CornerRadius(5), BorderBrush = new SolidColorBrush(Color.FromRgb(0x1A, 0x0F, 0x06)), BorderThickness = new Thickness(1), Child = smusso };
        var tutto = new Panel { Margin = new Thickness(3) };
        tutto.Children.Add(new Border { CornerRadius = new CornerRadius(5), Background = new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0)), Margin = new Thickness(2, 3, -2, -3) });
        tutto.Children.Add(bordo);
        return tutto;
    }

    /// <summary>Intestazione di cuoio rosso cucito con il titolo inciso in oro (testo doppio: ombra e oro).</summary>
    public static Control Intestazione(TextBlock titolo)
    {
        titolo.FontFamily = Titoli; titolo.FontWeight = FontWeight.Bold; titolo.FontSize = 13.5;
        titolo.Foreground = Verticale((0xFFFFF1B8, 0), (0xFFE6C063, 0.5), (0xFFB98A2E, 1));
        titolo.TextTrimming = TextTrimming.CharacterEllipsis;
        var ombra = new TextBlock
        {
            FontFamily = Titoli, FontWeight = FontWeight.Bold, FontSize = 13.5, Foreground = new SolidColorBrush(Color.FromArgb(0xC0, 0, 0, 0)),
            Margin = new Thickness(1, 1.5, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis,
        };
        ombra.Bind(TextBlock.TextProperty, titolo.GetObservable(TextBlock.TextProperty));
        var testi = new Panel { Margin = new Thickness(10, 5, 10, 6) };
        testi.Children.Add(ombra); testi.Children.Add(titolo);
        var p = new Panel();
        p.Children.Add(new Border { Background = TexCuoioRosso, BorderBrush = new SolidColorBrush(Color.FromRgb(0x2A, 0x06, 0x06)), BorderThickness = new Thickness(0, 0, 0, 1) });
        p.Children.Add(new Border { Background = Verticale((0x40FFFFFF, 0), (0x10FFFFFF, 0.48), (0x00000000, 0.52), (0x50000000, 1)) });
        p.Children.Add(Impuntura(new Thickness(3), 0xB0E8C87A));
        p.Children.Add(new Border { Height = 2, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom, Background = SmussoOro });
        p.Children.Add(testi);
        return p;
    }

    /// <summary>Cucitura tratteggiata.</summary>
    public static Control Impuntura(Thickness margine, uint colore) => new Avalonia.Controls.Shapes.Rectangle
    {
        Margin = margine, Stroke = new SolidColorBrush(Color.FromUInt32(colore)), StrokeThickness = 1,
        StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 3, 2 }, RadiusX = 2, RadiusY = 2, IsHitTestVisible = false,
    };

    /// <summary>Fondo di una barra: texture più lucentezza e filo d'oro.</summary>
    public static Control Barra(IBrush texture, Control contenuto, bool filoSopra, Thickness padding)
    {
        var p = new Panel();
        p.Children.Add(new Border { Background = texture });
        p.Children.Add(new Border { Background = Verticale((0x40FFE0B0, 0), (0x00000000, 0.35), (0x60000000, 1)) });
        p.Children.Add(new Border { Height = 2, VerticalAlignment = filoSopra ? Avalonia.Layout.VerticalAlignment.Top : Avalonia.Layout.VerticalAlignment.Bottom, Background = SmussoOro });
        contenuto.Margin = padding;
        p.Children.Add(contenuto);
        return p;
    }
}
