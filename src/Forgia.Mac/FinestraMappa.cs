using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>
/// La mappa da tavolo di una stanza grande quanto lo schermo (clic sull'anteprima del pannello Proprietà): si modifica come nel pannello.
/// Esc chiude. Occupa l'area di lavoro invece dello schermo intero di macOS, che per una finestra di dialogo aprirebbe un'altra scrivania.
/// </summary>
public sealed class FinestraMappa : Window
{
    /// <summary>Per le verifiche automatiche.</summary>
    public AnteprimaMappa Mappa { get; }

    public FinestraMappa(Documento doc, Operazioni op, Stanza stanza, Window sopra, bool segnalini = true)
    {
        Title = "Mappa da tavolo: " + stanza.Nome;
        MinWidth = 600; MinHeight = 400;
        Background = Tema.TexCuoio;
        FontFamily = Tema.Testo;
        if (sopra.Screens.ScreenFromWindow(sopra) is { } schermo)
        {
            var area = schermo.WorkingArea;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Position = area.Position;
            // la barra del titolo sta sopra il contenuto
            Width = area.Width / schermo.Scaling; Height = area.Height / schermo.Scaling - 30;
        }
        else { WindowStartupLocation = WindowStartupLocation.CenterOwner; Width = sopra.Width; Height = sopra.Height; }
        Mappa = new AnteprimaMappa(doc, op, stanza, this, intera: true) { Segnalini = segnalini, Margin = new Thickness(12, 0, 12, 12) };

        Button Pulsante(string testo, string suggerimento, Action azione)
        {
            var b = new Button { Content = testo };
            ToolTip.SetTip(b, suggerimento);
            b.Click += (_, _) => azione();
            return b;
        }
        Button aggiungi = null!;
        aggiungi = Pulsante("✚  Aggiungi un arredo", "Lo mette al centro; col tasto destro su un quadretto lo metti lì", () =>
        {
            var menu = new ContextMenu();
            foreach (var v in AnteprimaMappa.VociNuovoArredo(op, Mappa.Stanza, this)) menu.Items.Add(v);
            menu.Open(aggiungi);
        });
        var segn = new CheckBox { IsChecked = segnalini, Content = new TextBlock { Text = "Segnalini di mostri e oggetti", Foreground = Tema.TestoStato }, VerticalAlignment = VerticalAlignment.Center };
        segn.IsCheckedChanged += (_, _) => { Mappa.Segnalini = segn.IsChecked == true; Mappa.Aggiorna(); };
        var sinistra = new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 8,
            Children =
            {
                new TextBlock { Text = stanza.Nome, FontFamily = Tema.Titoli, FontSize = 20, FontWeight = FontWeight.Bold, Foreground = Tema.TestoStato, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) },
                aggiungi, Pulsante("↶  Annulla", "Annulla l'ultima modifica (⌘Z)", doc.Annulla), Pulsante("↷  Ripeti", "Ripete (⇧⌘Z)", doc.Ripeti), segn,
            }
        };
        var chiudi = Pulsante("✕  Chiudi", "Torna all'editor (Esc)", Close);
        var aiuto = new TextBlock { Text = "Trascina per spostare · ⌥ + trascina per duplicare · tasto destro per il menu", FontStyle = FontStyle.Italic, Foreground = Tema.TestoStato, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(18, 0, 14, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        DockPanel.SetDock(chiudi, Dock.Right);
        DockPanel.SetDock(sinistra, Dock.Left);
        var barra = new DockPanel { Margin = new Thickness(12, 8), Children = { chiudi, sinistra, aiuto } };
        DockPanel.SetDock(barra, Dock.Top);
        Content = new DockPanel { Children = { barra, Mappa } };

        void Segui()
        {
            if (doc.Avventura.TrovaStanza(stanza.Id) == null) { Close(); return; } // annullata la creazione della stanza
            Mappa.Aggiorna();
        }
        doc.StrutturaCambiata += Segui;
        Closed += (_, _) => doc.StrutturaCambiata -= Segui;
        AddHandler(KeyDownEvent, (_, e) =>
        {
            bool cmd = (e.KeyModifiers & (KeyModifiers.Meta | KeyModifiers.Control)) != 0, maiusc = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            if (e.Key == Key.Escape) Close();
            else if (cmd && e.Key == Key.Y || cmd && maiusc && e.Key == Key.Z) doc.Ripeti();
            else if (cmd && e.Key == Key.Z) doc.Annulla();
            else return;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }
}
