using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>
/// Opzioni e anteprima di stampa delle mappe da tavolo: a destra si sfogliano le pagine come usciranno nel PDF,
/// ricomposte a ogni scelta. Il file si salva solo dopo «Salva il PDF…».
/// </summary>
public sealed class FinestraStampa : Window
{
    private readonly Avventura _avventura;
    private readonly Stanza? _stanza;
    private readonly RadioButton _scala, _foglio, _tutte, _una;
    private readonly CheckBox _segnalini;
    private readonly SfogliaPdf _sfoglia = new();

    /// <summary>Le pagine come finiranno nel file.</summary>
    public DocumentoPdf Documento => _sfoglia.Documento;
    public bool SoloUna => _una.IsChecked == true && _stanza != null;

    public FinestraStampa(Avventura a, Stanza? stanza)
    {
        _avventura = a; _stanza = stanza;
        Title = "Mappe da tavolo: anteprima di stampa";
        Width = 1080; Height = 760; MinWidth = 780; MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; ShowInTaskbar = false;
        Background = (Brush)FindResource("TexPergamena");
        Foreground = (Brush)FindResource("Inchiostro");
        FontFamily = (FontFamily)FindResource("FontTesto");

        TextBlock Testo(string t, double sopra = 0) => new() { Text = t, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, sopra, 0, 0) };
        _scala = new RadioButton { Content = Testo("Scala reale: 1 quadretto = 2,54 cm (per le miniature), su più fogli A4 da accostare"), GroupName = "modo", IsChecked = true, Margin = new Thickness(0, 6, 0, 0) };
        _foglio = new RadioButton { Content = Testo("Una stanza per foglio A4 (rimpicciolita)"), GroupName = "modo", Margin = new Thickness(0, 6, 0, 0) };
        _segnalini = new CheckBox { Content = Testo("Copia del master: segnalini di mostri, oggetti e trappole con legenda"), IsChecked = true, Margin = new Thickness(0, 16, 0, 0) };
        _tutte = new RadioButton { Content = $"Tutte le stanze ({a.Stanze.Count})", GroupName = "quali", IsChecked = stanza == null, Margin = new Thickness(0, 16, 0, 0) };
        _una = new RadioButton { Content = Testo(stanza != null ? $"Solo «{stanza.Nome}»" : "Solo la stanza selezionata"), GroupName = "quali", IsChecked = stanza != null, IsEnabled = stanza != null, Margin = new Thickness(0, 6, 0, 0) };

        var ok = new Button { Content = "Salva il PDF…", IsDefault = true, Style = (Style)FindResource("PulsanteRosso"), Margin = new Thickness(0, 0, 6, 0) };
        ok.Click += (_, _) => DialogResult = true;
        var annulla = new Button { Content = "Annulla", IsCancel = true, Style = (Style)FindResource("PulsanteBarra") };
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), Children = { ok, annulla } };
        var opzioni = new StackPanel();
        opzioni.Children.Add(new TextBlock { Text = "Mappe da tavolo", FontFamily = (FontFamily)FindResource("FontTitoli"), FontSize = 18, FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("Rosso") });
        opzioni.Children.Add(Testo("Ogni stanza viene disegnata vista dall'alto, con la griglia da 1,5 m, le porte e gli arredi.", 4));
        foreach (var c in new UIElement[] { _scala, _foglio, _segnalini, _tutte, _una }) opzioni.Children.Add(c);
        var sinistra = new DockPanel { Width = 280, Margin = new Thickness(16) };
        DockPanel.SetDock(piede, Dock.Bottom);
        sinistra.Children.Add(piede);
        sinistra.Children.Add(new ScrollViewer { Content = opzioni, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });

        _sfoglia.Margin = new Thickness(0, 16, 16, 0);
        var tutto = new DockPanel();
        DockPanel.SetDock(sinistra, Dock.Left);
        tutto.Children.Add(sinistra);
        tutto.Children.Add(_sfoglia);
        Content = tutto;

        foreach (var c in new System.Windows.Controls.Primitives.ToggleButton[] { _scala, _foglio, _segnalini, _tutte, _una }) c.Click += (_, _) => Componi();
        PreviewKeyDown += (_, e) => _sfoglia.Tasto(e);
        Componi();
    }

    /// <summary>Per le verifiche automatiche: sceglie le opzioni come farebbe l'utente.</summary>
    internal void Scegli(bool unFoglio, bool segnalini)
    {
        _foglio.IsChecked = unFoglio; _scala.IsChecked = !unFoglio; _segnalini.IsChecked = segnalini;
        Componi();
    }

    private void Componi()
    {
        var stanze = SoloUna ? new[] { _stanza! } : (IEnumerable<Stanza>)_avventura.Stanze;
        _sfoglia.Mostra(EsportatoreMappe.Componi(_avventura, stanze, new OpzioniStampa
        {
            Modalita = _scala.IsChecked == true ? ModalitaStampa.ScalaReale : ModalitaStampa.UnFoglio, Segnalini = _segnalini.IsChecked == true,
        }));
    }

    internal void Vai(int pagina) => _sfoglia.Vai(pagina);
}
