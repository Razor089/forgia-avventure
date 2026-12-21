using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>
/// La finestra «Nuovo progetto», come quella di Visual Studio: all'avvio (se l'utente non l'ha spenta) e con File → Nuova
/// si sceglie che avventura creare: con le regole della quinta edizione o classica. A destra gli esempi e l'apertura di un file.
/// </summary>
public sealed class FinestraNuovoProgetto : Window
{
    /// <summary>L'avventura scelta, se l'utente ne ha creata una nuova o ha aperto un esempio.</summary>
    public Avventura? Avventura { get; private set; }
    /// <summary>Messaggio per la barra di stato.</summary>
    public string Messaggio { get; private set; } = "";
    /// <summary>True se l'utente ha chiesto di aprire un file.</summary>
    public bool ApriFile { get; private set; }
    /// <summary>L'avventura recente scelta, da aprire.</summary>
    public string? FileRecente { get; private set; }

    public FinestraNuovoProgetto(Impostazioni imp, bool avvio)
    {
        Title = "Nuovo progetto";
        Width = 900; Height = 560; MinWidth = 760; MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = (Brush)FindResource("TexCuoio");
        FontFamily = (FontFamily)FindResource("FontTesto");
        ResizeMode = ResizeMode.CanResize;
        // Prima di chiudersi riattiva l'editor: finché questa finestra è in primo piano Windows lo permette,
        // dopo passerebbe il primo piano a un'altra applicazione e l'editor finirebbe dietro
        Closing += (_, _) => Owner?.Activate();

        var sinistra = new StackPanel { Margin = new Thickness(10) };
        sinistra.Children.Add(Nota("Che avventura vuoi creare?"));
        foreach (var m in NuovoProgetto.Modelli)
        {
            var mm = m;
            sinistra.Children.Add(Scheda(mm.Simbolo, mm.Titolo, mm.Descrizione, () => Scegli(mm.Crea(), mm.Messaggio)));
        }

        var destra = new StackPanel { Margin = new Thickness(10) };
        var recenti = Recenti.Esistenti(imp.Recenti).Take(5).ToList();
        if (recenti.Count > 0)
        {
            destra.Children.Add(Nota("Riprendi un'avventura recente:"));
            foreach (var f in recenti)
            {
                var ff = f;
                destra.Children.Add(Scheda("📜", System.IO.Path.GetFileNameWithoutExtension(ff), System.IO.Path.GetDirectoryName(ff) ?? "",
                    () => { FileRecente = ff; DialogResult = true; }, piccola: true, suggerimento: "Apre " + ff));
            }
            destra.Children.Add(new Separator { Margin = new Thickness(0, 4, 0, 8) });
        }
        destra.Children.Add(Nota("Parti da un esempio, da studiare o modificare:"));
        foreach (var e in NuovoProgetto.Esempi)
        {
            var ee = e;
            destra.Children.Add(Scheda("📖", ee.Titolo, ee.Tipo, () => Scegli(ee.Crea(), NuovoProgetto.MessaggioEsempio(ee.Titolo)), piccola: true));
        }
        destra.Children.Add(new Separator { Margin = new Thickness(0, 8, 0, 8) });
        var apri = new Button { Content = "📂  Apri un'avventura salvata…", Style = (Style)FindResource("PulsanteBarra"), HorizontalAlignment = HorizontalAlignment.Stretch };
        apri.Click += (_, _) => { ApriFile = true; DialogResult = true; };
        destra.Children.Add(apri);

        var mostra = new CheckBox
        {
            Content = "Mostra questa finestra all'avvio", IsChecked = imp.MostraNuovoProgetto, Margin = new Thickness(12, 6, 12, 10),
            Foreground = (Brush)FindResource("TestoChiaro"), ToolTip = "Se la togli, Forgia si apre con un'avventura vuota; la finestra resta in File → Nuova",
        };
        mostra.Click += (_, _) => { imp.MostraNuovoProgetto = mostra.IsChecked == true; imp.Salva(); };
        var annulla = new Button { Content = avvio ? "Avventura vuota" : "Annulla", Style = (Style)FindResource("PulsanteBarra"), Margin = new Thickness(12, 4, 12, 10), IsCancel = true,
            ToolTip = avvio ? "Chiude la finestra e lascia l'avventura vuota con le regole della quinta edizione" : "Chiude la finestra senza cambiare niente" };

        var griglia = new Grid();
        griglia.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });
        griglia.ColumnDefinitions.Add(new ColumnDefinition());
        griglia.RowDefinitions.Add(new RowDefinition());
        griglia.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var sx = Pannello("Crea una nuova avventura", new ScrollViewer { Content = sinistra, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        var dx = Pannello(recenti.Count > 0 ? "Recenti ed esempi" : "Esempi", new ScrollViewer { Content = destra, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Grid.SetColumn(dx, 1);
        var piede = new DockPanel();
        DockPanel.SetDock(annulla, Dock.Right);
        piede.Children.Add(annulla);
        piede.Children.Add(mostra);
        Grid.SetRow(piede, 1); Grid.SetColumnSpan(piede, 2);
        griglia.Children.Add(sx); griglia.Children.Add(dx); griglia.Children.Add(piede);
        Content = griglia;
    }

    private void Scegli(Avventura a, string messaggio)
    {
        Avventura = a;
        Messaggio = messaggio;
        DialogResult = true;
    }

    private TextBlock Nota(string testo) => new()
    {
        Text = testo, TextWrapping = TextWrapping.Wrap, FontStyle = FontStyles.Italic, Foreground = (Brush)FindResource("NotaTesto"), Margin = new Thickness(2, 0, 0, 8),
    };

    /// <summary>Una scheda cliccabile: simbolo grande, titolo e descrizione.</summary>
    private Border Scheda(string simbolo, string titolo, string descrizione, Action azione, bool piccola = false, string? suggerimento = null)
    {
        var testo = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        testo.Children.Add(new TextBlock { Text = titolo, FontFamily = (FontFamily)FindResource("FontTitoli"), FontWeight = FontWeights.Bold, FontSize = piccola ? 13 : 16, Foreground = (Brush)FindResource("Inchiostro"), TextWrapping = TextWrapping.Wrap });
        testo.Children.Add(new TextBlock { Text = descrizione, FontSize = piccola ? 12 : 13, Foreground = (Brush)FindResource("Inchiostro"), Opacity = 0.8, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
        var riga = new DockPanel();
        var icona = new TextBlock { Text = simbolo, FontFamily = (FontFamily)FindResource("FontSimboli"), FontSize = piccola ? 20 : 34, Foreground = (Brush)FindResource("Inchiostro"), Width = piccola ? 32 : 54, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
        DockPanel.SetDock(icona, Dock.Left);
        riga.Children.Add(icona);
        riga.Children.Add(testo);
        var b = new Border
        {
            Child = riga, Padding = new Thickness(10, piccola ? 6 : 12, 10, piccola ? 6 : 12), Margin = new Thickness(0, 0, 0, 8), CornerRadius = new CornerRadius(4),
            Background = (Brush)FindResource("Pergamena"), BorderBrush = (Brush)FindResource("OroScuro"), BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
            ToolTip = suggerimento ?? (piccola ? $"Apre una copia di «{titolo}»" : $"Crea: {titolo.ToLowerInvariant()}"),
        };
        b.MouseEnter += (_, _) => b.BorderBrush = (Brush)FindResource("Oro");
        b.MouseLeave += (_, _) => b.BorderBrush = (Brush)FindResource("OroScuro");
        b.MouseLeftButtonUp += (_, _) => azione();
        return b;
    }

    private ContentControl Pannello(string titolo, UIElement contenuto)
    {
        var dp = new DockPanel();
        var testa = new ContentControl { Style = (Style)FindResource("IntestazionePannello"), Content = new ContentControl { Content = titolo, Style = (Style)FindResource("TitoloPannello") } };
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return new ContentControl { Style = (Style)FindResource("CornicePannello"), Content = dp };
    }
}
