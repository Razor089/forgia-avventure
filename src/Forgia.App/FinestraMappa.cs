using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>La mappa da tavolo di una stanza a schermo intero (clic sull'anteprima del pannello Proprietà): si modifica come nel pannello. Esc chiude.</summary>
public sealed class FinestraMappa : Window
{
    private readonly Documento _doc;
    /// <summary>Per le verifiche automatiche.</summary>
    internal AnteprimaMappa Mappa { get; }

    public FinestraMappa(Documento doc, Operazioni op, Stanza stanza, bool segnalini = true)
    {
        _doc = doc;
        Title = "Mappa da tavolo";
        WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false;
        WindowState = WindowState.Maximized;
        Background = (Brush)FindResource("TexCuoio");
        FontFamily = (FontFamily)FindResource("FontTesto");
        Mappa = new AnteprimaMappa(doc, op, stanza, intera: true) { Segnalini = segnalini, Margin = new Thickness(12, 0, 12, 12) };

        Button Pulsante(string testo, string suggerimento, Action azione)
        {
            var b = new Button { Content = testo, ToolTip = suggerimento, Style = (Style)FindResource("PulsanteBarra"), Margin = new Thickness(0, 0, 6, 0) };
            b.Click += (_, _) => azione();
            return b;
        }
        var titolo = new TextBlock { Text = stanza.Nome, FontFamily = (FontFamily)FindResource("FontTitoli"), FontSize = 20, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 18, 0) };
        titolo.SetResourceReference(TextBlock.ForegroundProperty, "TestoChiaro");
        Button aggiungi = null!;
        aggiungi = Pulsante("✚  Aggiungi un arredo", "Lo mette al centro; col tasto destro su un quadretto lo metti lì", () =>
        {
            var menu = new ContextMenu { PlacementTarget = aggiungi, Placement = PlacementMode.Bottom };
            foreach (var v in AnteprimaMappa.VociNuovoArredo(op, Mappa.Stanza, this)) menu.Items.Add(v);
            menu.IsOpen = true;
        });
        var segn = new CheckBox { IsChecked = segnalini, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        var testoSegn = new TextBlock { Text = "Segnalini di mostri e oggetti" };
        testoSegn.SetResourceReference(TextBlock.ForegroundProperty, "TestoChiaro");
        segn.Content = testoSegn;
        segn.Click += (_, _) => { Mappa.Segnalini = segn.IsChecked == true; Mappa.Aggiorna(); };
        var sinistra = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Children = { titolo, aggiungi, Pulsante("↶  Annulla", "Annulla l'ultima modifica (Ctrl+Z)", _doc.Annulla), Pulsante("↷  Ripeti", "Ripete (Ctrl+Y)", _doc.Ripeti), segn }
        };
        var chiudi = Pulsante("✕  Chiudi", "Torna all'editor (Esc)", Close);
        var barra = new DockPanel { Margin = new Thickness(12, 8, 6, 8) };
        DockPanel.SetDock(chiudi, Dock.Right);
        barra.Children.Add(chiudi);
        var aiuto = new TextBlock { Text = "Trascina per spostare · Ctrl + trascina per duplicare · tasto destro per il menu", FontStyle = FontStyles.Italic, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(18, 0, 14, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        aiuto.SetResourceReference(TextBlock.ForegroundProperty, "TestoChiaro");
        DockPanel.SetDock(sinistra, Dock.Left);
        barra.Children.Add(sinistra);
        barra.Children.Add(aiuto);
        DockPanel.SetDock(barra, Dock.Top);
        Content = new DockPanel { Children = { barra, Mappa } };

        _doc.StrutturaCambiata += Segui;
        Closed += (_, _) => _doc.StrutturaCambiata -= Segui;
        void Segui()
        {
            if (_doc.Avventura.TrovaStanza(stanza.Id) == null) { Close(); return; } // annullata la creazione della stanza
            Mappa.Aggiorna();
        }
        PreviewKeyDown += (_, e) =>
        {
            bool ctrl = Keyboard.Modifiers == ModifierKeys.Control;
            if (e.Key == Key.Escape) Close();
            else if (ctrl && e.Key == Key.Z) _doc.Annulla();
            else if (ctrl && e.Key == Key.Y) _doc.Ripeti();
            else return;
            e.Handled = true;
        };
    }
}
