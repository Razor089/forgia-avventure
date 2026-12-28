using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Forgia.App;

/// <summary>
/// Ricerca e menu a tendina del catalogo («Bestiario personale», «I miei oggetti»): la voce scelta è usata subito
/// e la tendina torna alla scritta iniziale, pronta per un'altra scelta.
/// </summary>
public sealed class SceltaCatalogo : StackPanel
{
    private readonly Func<string, IReadOnlyList<(string Testo, Action Usa)>> _trova;
    private readonly TextBox _cerca = new() { Margin = new Thickness(0, 2, 0, 2), ToolTip = "Filtra l'elenco; Invio lo apre" };
    private readonly ComboBox _elenco = new() { Margin = new Thickness(0, 2, 0, 2) };

    public SceltaCatalogo(string suggerimento, Func<string, IReadOnlyList<(string Testo, Action Usa)>> trova)
    {
        _trova = trova;
        var scritta = new TextBlock { Text = suggerimento, IsHitTestVisible = false, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
        scritta.SetResourceReference(TextBlock.ForegroundProperty, "TestoTenue");
        Children.Add(new Grid { Children = { _cerca, scritta } });
        Children.Add(_elenco);
        _cerca.TextChanged += (_, _) => { scritta.Visibility = _cerca.Text.Length > 0 ? Visibility.Collapsed : Visibility.Visible; Filtra(); };
        _cerca.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _elenco.Focus(); _elenco.IsDropDownOpen = true; e.Handled = true; } };
        // la prima voce è la scritta: chi chiude la tendina senza scegliere non crea niente
        _elenco.DropDownOpened += (_, _) => _elenco.SelectedIndex = 0;
        // non DropDownClosed, che nei temi con la tendina animata arriva in ritardo; si legge la scelta poco dopo, perché con Invio WPF la imposta a tendina già chiusa
        DependencyPropertyDescriptor.FromProperty(ComboBox.IsDropDownOpenProperty, typeof(ComboBox)).AddValueChanged(_elenco, (_, _) =>
        {
            if (!_elenco.IsDropDownOpen) Dispatcher.BeginInvoke(Usa, DispatcherPriority.Background);
        });
        _elenco.PreviewKeyDown += (_, e) => { if (e.Key == Key.Enter && !_elenco.IsDropDownOpen) { Usa(); e.Handled = true; } };
        Filtra();
    }

    private void Filtra()
    {
        var voci = _trova(_cerca.Text.Trim());
        _elenco.Items.Clear();
        _elenco.Items.Add(new ComboBoxItem { Content = voci.Count == 0 ? "Nessun risultato" : $"Scegli dall'elenco ({voci.Count})…", IsEnabled = false, FontStyle = FontStyles.Italic });
        foreach (var (testo, usa) in voci) _elenco.Items.Add(new ComboBoxItem { Content = testo, Tag = usa });
        _elenco.SelectedIndex = 0;
    }

    private void Usa()
    {
        var usa = (_elenco.SelectedItem as ComboBoxItem)?.Tag as Action;
        _elenco.SelectedIndex = 0;
        usa?.Invoke();
    }

    /// <summary>Per l'autotest: cerca, apre la tendina e sceglie la prima voce, con l'ordine di eventi del mouse o della tastiera.</summary>
    internal string? CercaEScegli(string testo, bool tastiera = false)
    {
        _cerca.Text = testo;
        _elenco.IsDropDownOpen = true;
        if (tastiera) _elenco.IsDropDownOpen = false;
        if (_elenco.Items.Count > 1) _elenco.SelectedIndex = 1;
        var scelta = _elenco.SelectionBoxItem?.ToString();
        _elenco.IsDropDownOpen = false;
        return scelta;
    }
}
