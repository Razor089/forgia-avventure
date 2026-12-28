using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace Forgia.Mac;

/// <summary>
/// Ricerca e menu a tendina del catalogo («Bestiario personale», «I miei oggetti»): la voce scelta è usata subito
/// e la tendina torna alla scritta iniziale, pronta per un'altra scelta (versione Avalonia).
/// </summary>
public sealed class SceltaCatalogo : StackPanel
{
    private readonly Func<string, IReadOnlyList<(string Testo, Action Usa)>> _trova;
    private readonly TextBox _cerca = new() { Margin = new Thickness(0, 2) };
    private readonly ComboBox _elenco = new() { HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 2) };

    public SceltaCatalogo(string suggerimento, Func<string, IReadOnlyList<(string Testo, Action Usa)>> trova)
    {
        _trova = trova;
        _cerca.Watermark = suggerimento;
        Children.Add(_cerca);
        Children.Add(_elenco);
        _cerca.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) Filtra(); };
        _cerca.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _elenco.Focus(); _elenco.IsDropDownOpen = true; e.Handled = true; } };
        // la prima voce è la scritta: chi chiude la tendina senza scegliere non crea niente
        _elenco.DropDownOpened += (_, _) => _elenco.SelectedIndex = 0;
        _elenco.DropDownClosed += (_, _) => Dispatcher.UIThread.Post(Usa, DispatcherPriority.Background);
        Filtra();
    }

    private void Filtra()
    {
        var voci = _trova((_cerca.Text ?? "").Trim());
        var righe = new List<ComboBoxItem> { new() { Content = voci.Count == 0 ? "Nessun risultato" : $"Scegli dall'elenco ({voci.Count})…", IsEnabled = false, FontStyle = FontStyle.Italic } };
        righe.AddRange(voci.Select(v => new ComboBoxItem { Content = v.Testo, Tag = v.Usa }));
        _elenco.ItemsSource = righe;
        _elenco.SelectedIndex = 0;
    }

    private void Usa()
    {
        var usa = (_elenco.SelectedItem as ComboBoxItem)?.Tag as Action;
        _elenco.SelectedIndex = 0;
        usa?.Invoke();
    }

    /// <summary>Per le prove: cerca, apre la tendina e sceglie la prima voce, come farebbe l'utente.</summary>
    public void CercaEScegli(string testo)
    {
        _cerca.Text = testo;
        _elenco.IsDropDownOpen = true;
        if (_elenco.ItemCount > 1) _elenco.SelectedIndex = 1;
        _elenco.IsDropDownOpen = false;
    }
}
