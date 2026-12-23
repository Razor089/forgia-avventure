using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>«Gioca da questa stanza»: con quale eroe e con quali cose in tasca provare l'avventura da lì.</summary>
public sealed class FinestraProva : Window
{
    private readonly ComboBox _livello = new() { Width = 100, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly List<(string Id, CheckBox Casella)> _cose = new();

    /// <summary>Vero se la finestra si è chiusa con «Gioca».</summary>
    public bool Confermato { get; private set; }
    public OpzioniProva Opzioni => new(_livello.SelectedIndex + 1, _cose.Where(c => c.Casella.IsChecked == true).Select(c => c.Id).ToList());

    public FinestraProva(Avventura a, Stanza s, OpzioniProva? ultima)
    {
        Title = $"Gioca da «{s.Nome}»";
        Width = 460; SizeToContent = SizeToContent.Height; MaxHeight = 640; MinWidth = 360;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexPergamena;
        FontFamily = Tema.Testo;

        static TextBlock Riga(string t, bool nota = false) => new()
        {
            Text = t, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, nota ? 0 : 8, 0, 4),
            FontWeight = nota ? FontWeight.Normal : FontWeight.SemiBold, FontStyle = nota ? FontStyle.Italic : FontStyle.Normal,
            Foreground = nota ? Tema.Nota : Tema.Inchiostro,
        };

        var ok = new Button { Content = "▶  Gioca", MinWidth = 100, IsDefault = true, HorizontalContentAlignment = HorizontalAlignment.Center };
        ok.Click += (_, _) => { Confermato = true; Close(); };
        var annulla = new Button { Content = "Annulla", MinWidth = 90, IsCancel = true, HorizontalContentAlignment = HorizontalAlignment.Center };
        annulla.Click += (_, _) => Close();
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 12, 0, 0), Children = { ok, annulla } };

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
            var cb = new CheckBox { Content = new TextBlock { Text = testo, TextTrimming = TextTrimming.CharacterEllipsis }, IsChecked = ultima?.Cose.Contains(id) == true, Foreground = Tema.Inchiostro };
            _cose.Add((id, cb));
            elenco.Children.Add(cb);
        }
        DockPanel.SetDock(testa, Dock.Top);
        DockPanel.SetDock(piede, Dock.Bottom);
        Content = new DockPanel { Margin = new Thickness(18, 10, 18, 14), Children = { testa, piede, new ScrollViewer { Content = elenco } } };
        Opened += (_, _) => ok.Focus();
    }
}
