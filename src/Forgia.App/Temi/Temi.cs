using System.Windows;

namespace Forgia.App;

/// <summary>I temi dell'editor: stessi nomi di risorsa, aspetto diverso.</summary>
public enum TemaInterfaccia
{
    /// <summary>Tomo del Master: cuoio, ottone, pergamena e oro (tema di serie).</summary>
    Classico,
    /// <summary>Studio: plancia scura da strumento musicale, manopole e display luminosi.</summary>
    Studio,
    /// <summary>Neumorfico: superfici chiare e morbide, rilievi e incavi d'ombra.</summary>
    Neumorfico,
}

public static class Temi
{
    public static TemaInterfaccia Attuale { get; private set; } = TemaInterfaccia.Classico;

    public static string Nome(TemaInterfaccia t) => t switch
    {
        TemaInterfaccia.Studio => "Studio (scuro, skeumorfico)",
        TemaInterfaccia.Neumorfico => "Neumorfico (chiaro, morbido)",
        _ => "Classico (tomo del Master)",
    };

    public static string Descrizione(TemaInterfaccia t) => t switch
    {
        TemaInterfaccia.Studio => "Plancia scura come uno strumento da studio: moduli in rilievo, display luminosi, accenti viola e arancio",
        TemaInterfaccia.Neumorfico => "Superfici chiare e morbide: i pannelli emergono dallo sfondo con ombre leggere, i campi sono incavati",
        _ => "Cuoio, ottone, pergamena e oro: il tema di serie di Forgia",
    };

    public static TemaInterfaccia Leggi(string? testo) =>
        Enum.TryParse<TemaInterfaccia>(testo, ignoreCase: true, out var t) ? t : TemaInterfaccia.Classico;

    /// <summary>Carica il dizionario del tema: va fatto prima di creare le finestre (le risorse sono statiche).</summary>
    public static void Applica(Application app, TemaInterfaccia tema)
    {
        var dizionario = new ResourceDictionary { Source = new Uri($"pack://application:,,,/Forgia;component/Temi/{tema}.xaml") };
        app.Resources.MergedDictionaries.Clear();
        app.Resources.MergedDictionaries.Add(dizionario);
        Attuale = tema;
    }
}

/// <summary>Titoli in maiuscolo (temi Studio e Neumorfico).</summary>
public sealed class Maiuscole : System.Windows.Data.IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
        (value as string ?? value?.ToString())?.ToUpper(culture);

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
        System.Windows.Data.Binding.DoNothing;
}
