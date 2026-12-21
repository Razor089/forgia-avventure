using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>
/// La finestra «Nuovo progetto» (versione Avalonia): si sceglie un'avventura con le regole della quinta edizione o classica,
/// un esempio o un file da aprire. Si apre all'avvio (se l'utente non l'ha spenta) e con File → Nuova.
/// </summary>
public sealed class FinestraNuovoProgetto : Window
{
    public Avventura? Avventura { get; private set; }
    public string Messaggio { get; private set; } = "";
    public bool ApriFile { get; private set; }
    /// <summary>L'avventura recente scelta, da aprire.</summary>
    public string? FileRecente { get; private set; }

    public FinestraNuovoProgetto(Impostazioni imp, bool avvio)
    {
        Title = "Nuovo progetto";
        Width = 900; Height = 560; MinWidth = 760; MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexCuoio;
        FontFamily = Tema.Testo;
        // Prima di chiudersi riattiva l'editor, che altrimenti può finire dietro le altre applicazioni
        Closing += (_, _) => (Owner as Window)?.Activate();

        var sinistra = new StackPanel { Margin = new Thickness(10), Spacing = 8 };
        sinistra.Children.Add(Nota("Che avventura vuoi creare?"));
        foreach (var m in NuovoProgetto.Modelli)
        {
            var mm = m;
            sinistra.Children.Add(Scheda(mm.Simbolo, mm.Titolo, mm.Descrizione, () => Scegli(mm.Crea(), mm.Messaggio), false));
        }

        var destra = new StackPanel { Margin = new Thickness(10), Spacing = 8 };
        var recenti = Recenti.Esistenti(imp.Recenti).Take(5).ToList();
        if (recenti.Count > 0)
        {
            destra.Children.Add(Nota("Riprendi un'avventura recente:"));
            foreach (var f in recenti)
            {
                var ff = f;
                var scheda = Scheda("📜", Path.GetFileNameWithoutExtension(ff), Path.GetDirectoryName(ff) ?? "", () => { FileRecente = ff; Close(); }, true);
                ToolTip.SetTip(scheda, "Apre " + ff);
                destra.Children.Add(scheda);
            }
            destra.Children.Add(new Separator { Margin = new Thickness(0, 4) });
        }
        destra.Children.Add(Nota("Parti da un esempio, da studiare o modificare:"));
        foreach (var e in NuovoProgetto.Esempi)
        {
            var ee = e;
            destra.Children.Add(Scheda("📖", ee.Titolo, ee.Tipo, () => Scegli(ee.Crea(), NuovoProgetto.MessaggioEsempio(ee.Titolo)), true));
        }
        var apri = new Button { Content = "📂  Apri un'avventura salvata…", HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 8, 0, 0) };
        apri.Click += (_, _) => { ApriFile = true; Close(); };
        destra.Children.Add(apri);

        var mostra = new CheckBox { Content = "Mostra questa finestra all'avvio", IsChecked = imp.MostraNuovoProgetto, Foreground = Tema.TestoChiaro, Margin = new Thickness(12, 4) };
        ToolTip.SetTip(mostra, "Se la togli, Forgia si apre con un'avventura vuota; la finestra resta in File → Nuova");
        mostra.IsCheckedChanged += (_, _) => { imp.MostraNuovoProgetto = mostra.IsChecked == true; imp.Salva(); };
        var annulla = new Button { Content = avvio ? "Avventura vuota" : "Annulla", Margin = new Thickness(12, 4, 12, 10), IsCancel = true };
        ToolTip.SetTip(annulla, avvio ? "Chiude la finestra e lascia l'avventura vuota con le regole della quinta edizione" : "Chiude la finestra senza cambiare niente");
        annulla.Click += (_, _) => Close();

        var piede = new DockPanel();
        DockPanel.SetDock(annulla, Dock.Right);
        piede.Children.Add(annulla);
        piede.Children.Add(mostra);
        var griglia = new Grid { ColumnDefinitions = new ColumnDefinitions("1.2*,*"), RowDefinitions = new RowDefinitions("*,Auto"), Margin = new Thickness(4) };
        var sx = Pannello("Crea una nuova avventura", new ScrollViewer { Content = sinistra });
        var dx = Pannello(recenti.Count > 0 ? "Recenti ed esempi" : "Esempi", new ScrollViewer { Content = destra });
        Grid.SetColumn(dx, 1);
        Grid.SetRow(piede, 1); Grid.SetColumnSpan(piede, 2);
        griglia.Children.Add(sx); griglia.Children.Add(dx); griglia.Children.Add(piede);
        Content = griglia;
    }

    private void Scegli(Avventura a, string messaggio)
    {
        Avventura = a;
        Messaggio = messaggio;
        Close();
    }

    private static TextBlock Nota(string testo) => new() { Text = testo, TextWrapping = TextWrapping.Wrap, FontStyle = FontStyle.Italic, Foreground = Tema.Nota };

    private static Border Scheda(string simbolo, string titolo, string descrizione, Action azione, bool piccola)
    {
        var testo = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        testo.Children.Add(new TextBlock { Text = titolo, FontFamily = Tema.Titoli, FontWeight = FontWeight.Bold, FontSize = piccola ? 13 : 16, Foreground = Tema.Inchiostro, TextWrapping = TextWrapping.Wrap });
        testo.Children.Add(new TextBlock { Text = descrizione, FontSize = piccola ? 12 : 13, Foreground = Tema.Inchiostro, Opacity = 0.8, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
        var icona = new TextBlock { Text = simbolo, FontFamily = Tema.Simboli, FontSize = piccola ? 20 : 34, Foreground = Tema.Inchiostro, Width = piccola ? 32 : 54, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
        var riga = new DockPanel();
        DockPanel.SetDock(icona, Dock.Left);
        riga.Children.Add(icona);
        riga.Children.Add(testo);
        var b = new Border
        {
            Child = riga, Padding = new Thickness(10, piccola ? 6 : 12), CornerRadius = new CornerRadius(4),
            Background = Tema.Riquadro, BorderBrush = Tema.RiquadroBordo, BorderThickness = new Thickness(1), Cursor = new Cursor(StandardCursorType.Hand),
        };
        ToolTip.SetTip(b, piccola ? $"Apre una copia di «{titolo}»" : $"Crea: {titolo.ToLowerInvariant()}");
        b.PointerEntered += (_, _) => b.BorderBrush = Tema.Oro;
        b.PointerExited += (_, _) => b.BorderBrush = Tema.RiquadroBordo;
        b.PointerReleased += (_, _) => azione();
        return b;
    }

    private static Control Pannello(string titolo, Control contenuto)
    {
        var dp = new DockPanel();
        var testa = Tema.Intestazione(new TextBlock { Text = titolo });
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return Tema.Cornice(dp);
    }
}
