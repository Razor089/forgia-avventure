using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>«Gioca da questa stanza»: con quale eroe e con quali cose in tasca provare l'avventura da lì.</summary>
public sealed class FinestraProva : Window
{
    private readonly ComboBox _livello = new() { Width = 90, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly List<(string Id, CheckBox Casella)> _cose = new();

    /// <summary>Le scelte dell'utente, valide se la finestra si chiude con «Gioca».</summary>
    public OpzioniProva Opzioni => new(_livello.SelectedIndex + 1, _cose.Where(c => c.Casella.IsChecked == true).Select(c => c.Id).ToList());

    public FinestraProva(Avventura a, Stanza s, OpzioniProva? ultima)
    {
        Title = $"Gioca da «{s.Nome}»";
        Width = 460; SizeToContent = SizeToContent.Height; MaxHeight = 640; MinWidth = 360;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        Background = (Brush)FindResource("TexPergamena");
        FontFamily = (FontFamily)FindResource("FontTesto");

        TextBlock Riga(string t, bool nota = false) => new()
        {
            Text = t, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, nota ? 0 : 8, 0, 4),
            FontWeight = nota ? FontWeights.Normal : FontWeights.SemiBold, FontStyle = nota ? FontStyles.Italic : FontStyles.Normal,
            Foreground = (Brush)FindResource(nota ? "NotaTesto" : "Inchiostro"),
        };

        var ok = new Button { Content = "▶  Gioca", Style = (Style)FindResource("PulsanteBarra"), MinWidth = 100, IsDefault = true };
        ok.Click += (_, _) => DialogResult = true;
        var annulla = new Button { Content = "Annulla", Style = (Style)FindResource("PulsanteBarra"), MinWidth = 90, IsCancel = true };
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        piede.Children.Add(ok);
        piede.Children.Add(annulla);

        var testa = new StackPanel();
        testa.Children.Add(Riga("Compila una copia dell'avventura che comincia da qui: l'originale non cambia.", nota: true));
        _livello.ItemsSource = Enumerable.Range(1, 6).Select(n => n + "°").ToList();
        _livello.SelectedIndex = Math.Clamp(ultima?.Livello ?? a.LivelloIniziale, 1, 6) - 1;
        if (!a.Classica)
        {
            testa.Children.Add(Riga("Livello dell'eroe"));
            testa.Children.Add(_livello);
        }
        var cose = OpzioniProva.CoseDisponibili(a);
        testa.Children.Add(Riga(cose.Count == 0 ? "Nell'avventura non ci sono cose da portare con sé." : "Che cosa ha già con sé"));
        if (cose.Count > 0 && !a.Classica) testa.Children.Add(Riga("Oltre all'equipaggiamento di serie. Le armi vanno impugnate e le armature indossate.", nota: true));

        var elenco = new StackPanel();
        foreach (var (id, testo) in cose)
        {
            var cb = new CheckBox { Content = new TextBlock { Text = testo, TextTrimming = TextTrimming.CharacterEllipsis }, IsChecked = ultima?.Cose.Contains(id) == true, Margin = new Thickness(0, 2, 0, 2), Foreground = (Brush)FindResource("Inchiostro") };
            _cose.Add((id, cb));
            elenco.Children.Add(cb);
        }
        var dp = new DockPanel { Margin = new Thickness(18, 10, 18, 14) };
        DockPanel.SetDock(testa, Dock.Top);
        DockPanel.SetDock(piede, Dock.Bottom);
        dp.Children.Add(testa);
        dp.Children.Add(piede);
        dp.Children.Add(new ScrollViewer { Content = elenco, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(0, 2, 0, 0) });
        Content = new Border { Child = dp };
        Loaded += (_, _) => ok.Focus();
    }
}
