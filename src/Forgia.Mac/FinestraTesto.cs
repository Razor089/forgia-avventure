using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Forgia.Mac;

/// <summary>Un testo lungo in una finestra grande (pulsante ⤢ accanto alle caselle del pannello Proprietà).</summary>
public sealed class FinestraTesto : Window
{
    private readonly TextBox _testo;
    public string Testo => _testo.Text ?? "";
    /// <summary>Vero se la finestra si è chiusa con OK.</summary>
    public bool Confermato { get; private set; }

    public FinestraTesto(string titolo, string testo)
    {
        Title = titolo;
        Width = 760; Height = 520; MinWidth = 420; MinHeight = 260;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexPergamena;
        FontFamily = Tema.Testo;
        _testo = new TextBox { Text = testo, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, FontSize = 16, Padding = new Thickness(10), Margin = new Thickness(12, 12, 12, 0), VerticalContentAlignment = VerticalAlignment.Top };

        var ok = new Button { Content = "OK", MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };
        ToolTip.SetTip(ok, "Riporta il testo nella casella (⌘ o Ctrl + Invio)");
        ok.Click += (_, _) => Conferma();
        var annulla = new Button { Content = "Annulla", MinWidth = 90, IsCancel = true, HorizontalContentAlignment = HorizontalAlignment.Center };
        ToolTip.SetTip(annulla, "Lascia il testo com'era (Esc)");
        annulla.Click += (_, _) => Close();
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(12, 8, 12, 12), Children = { ok, annulla } };
        DockPanel.SetDock(piede, Dock.Bottom);
        Content = new DockPanel { Children = { piede, _testo } };
        // prima della casella, che altrimenti andrebbe a capo
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Enter && (e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0) { Conferma(); e.Handled = true; }
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        Opened += (_, _) => { _testo.Focus(); _testo.CaretIndex = Testo.Length; };
    }

    private void Conferma() { Confermato = true; Close(); }
}
