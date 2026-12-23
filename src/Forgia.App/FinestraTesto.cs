using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Forgia.App;

/// <summary>Un testo lungo in una finestra grande (pulsante ⤢ accanto alle caselle del pannello Proprietà).</summary>
public sealed class FinestraTesto : Window
{
    private readonly TextBox _testo;
    public string Testo => _testo.Text;

    public FinestraTesto(string titolo, string testo)
    {
        Title = titolo;
        Width = 760; Height = 520; MinWidth = 420; MinHeight = 260;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        Background = (Brush)FindResource("TexCuoio");
        FontFamily = (FontFamily)FindResource("FontTesto");
        _testo = new TextBox
        {
            Text = testo, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, FontSize = 16, Padding = new Thickness(10), Margin = new Thickness(12, 12, 12, 0),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalContentAlignment = VerticalAlignment.Top,
            Language = System.Windows.Markup.XmlLanguage.GetLanguage("it-IT"),
        };
        SpellCheck.SetIsEnabled(_testo, true);

        var ok = new Button { Content = "OK", Style = (Style)FindResource("PulsanteBarra"), MinWidth = 90, ToolTip = "Riporta il testo nella casella (Ctrl+Invio)" };
        ok.Click += (_, _) => DialogResult = true;
        var annulla = new Button { Content = "Annulla", Style = (Style)FindResource("PulsanteBarra"), MinWidth = 90, IsCancel = true, ToolTip = "Lascia il testo com'era (Esc)" };
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 8, 12, 12) };
        piede.Children.Add(ok);
        piede.Children.Add(annulla);
        DockPanel.SetDock(piede, Dock.Bottom);
        var dp = new DockPanel();
        dp.Children.Add(piede);
        dp.Children.Add(_testo);
        Content = dp;
        PreviewKeyDown += (_, e) => { if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control) { DialogResult = true; e.Handled = true; } };
        Loaded += (_, _) => { _testo.Focus(); _testo.CaretIndex = _testo.Text.Length; };
    }
}
