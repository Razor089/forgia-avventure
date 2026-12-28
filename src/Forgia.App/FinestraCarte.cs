using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core;
using Forgia.Core.Editor;
using Forgia.Core.Compilazione;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;
using Microsoft.Win32;

namespace Forgia.App;

/// <summary>Le carte degli oggetti da stampare: a sinistra si scelgono (avventura, «I miei oggetti», catalogo), a destra i fogli A4 come usciranno.</summary>
public sealed class FinestraCarte : Window
{
    private readonly string _titolo;
    private readonly string? _cartella;
    private readonly IReadOnlyList<(string Gruppo, IReadOnlyList<Oggetto> Oggetti)> _gruppi;
    private readonly HashSet<Oggetto> _scelte = new();
    private readonly StackPanel _elenco = new();
    private readonly TextBox _cerca = new() { Margin = new Thickness(0, 10, 0, 6), ToolTip = "Filtra gli oggetti per nome" };
    private readonly CheckBox _dorsi = new() { Content = "Aggiungi il dorso (fronte-retro, lato lungo)", Margin = new Thickness(0, 10, 0, 0), ToolTip = "Dopo ogni foglio di carte ne aggiunge uno con i retri, già specchiato per la stampa fronte-retro" };
    private readonly TextBlock _conto = new() { Margin = new Thickness(0, 8, 0, 0) };
    private readonly Button _salva;
    private readonly SfogliaPdf _sfoglia = new() { Margin = new Thickness(0, 16, 16, 0) };
    private bool _aggiorna;

    public DocumentoPdf Documento => _sfoglia.Documento;
    /// <summary>Il file salvato, se l'utente l'ha salvato.</summary>
    public string? Salvato { get; private set; }

    /// <param name="scelti">gli oggetti già spuntati; null = quelli dell'avventura che hanno una scheda</param>
    public FinestraCarte(Avventura a, IEnumerable<Oggetto>? scelti = null, string? cartella = null)
    {
        _titolo = a.Titolo; _cartella = cartella;
        _gruppi = Operazioni.CarteDisponibili(a);
        Title = "Carte degli oggetti: anteprima di stampa";
        Width = 1080; Height = 760; MinWidth = 780; MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; ShowInTaskbar = false;
        Background = (Brush)FindResource("TexPergamena");
        Foreground = (Brush)FindResource("Inchiostro");
        FontFamily = (FontFamily)FindResource("FontTesto");

        foreach (var o in Operazioni.CarteDaSpuntare(_gruppi, scelti)) _scelte.Add(o);

        _salva = new Button { Content = "Salva il PDF…", IsDefault = true, Style = (Style)FindResource("PulsanteRosso"), Margin = new Thickness(0, 0, 6, 0) };
        _salva.Click += (_, _) => Salva();
        var chiudi = new Button { Content = "Chiudi", IsCancel = true, Style = (Style)FindResource("PulsanteBarra") };
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), Children = { _salva, chiudi } };
        var testa = new StackPanel();
        testa.Children.Add(new TextBlock { Text = "Carte degli oggetti", FontFamily = (FontFamily)FindResource("FontTitoli"), FontSize = 18, FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("Rosso") });
        testa.Children.Add(new TextBlock { Text = "Le carte degli oggetti in formato 63 × 88 mm, come quelle dei giochi di carte: nove per foglio A4, con i segni di taglio. Stampa al 100%, senza adattare alla pagina.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
        var scritta = new TextBlock { Text = "🔍  Cerca un oggetto…", Foreground = (Brush)FindResource("TestoTenue"), Margin = new Thickness(7, 12, 0, 0), IsHitTestVisible = false };
        testa.Children.Add(new Grid { Children = { _cerca, scritta } });
        _cerca.TextChanged += (_, _) => { scritta.Visibility = _cerca.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed; Elenca(); };
        var sotto = new StackPanel { Children = { _dorsi, _conto, piede } };
        var sinistra = new DockPanel { Width = 300, Margin = new Thickness(16) };
        DockPanel.SetDock(testa, Dock.Top); DockPanel.SetDock(sotto, Dock.Bottom);
        sinistra.Children.Add(testa); sinistra.Children.Add(sotto);
        sinistra.Children.Add(new ScrollViewer { Content = _elenco, VerticalScrollBarVisibility = ScrollBarVisibility.Visible });
        var tutto = new DockPanel();
        DockPanel.SetDock(sinistra, Dock.Left);
        tutto.Children.Add(sinistra); tutto.Children.Add(_sfoglia);
        Content = tutto;

        _dorsi.Click += (_, _) => Componi();
        PreviewKeyDown += (_, e) => _sfoglia.Tasto(e);
        Elenca();
        Componi();
    }

    /// <summary>L'elenco con le spunte; il titolo di un gruppo le mette o le toglie tutte.</summary>
    private void Elenca()
    {
        _aggiorna = true;
        _elenco.Children.Clear();
        foreach (var (gruppo, oggetti) in _gruppi)
        {
            var visibili = oggetti.Where(o => Operazioni.Corrisponde(o.Nome + " " + gruppo, _cerca.Text.Trim())).ToList();
            if (visibili.Count == 0) continue;
            var tutti = new CheckBox { Content = new TextBlock { Text = gruppo, FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("TitoloSezione") }, IsChecked = visibili.All(_scelte.Contains), Margin = new Thickness(0, 8, 0, 2), ToolTip = "Sceglie o toglie tutto il gruppo" };
            tutti.Click += (_, _) => { foreach (var o in visibili) Imposta(o, tutti.IsChecked == true); Elenca(); Componi(); };
            _elenco.Children.Add(tutti);
            foreach (var o in visibili)
            {
                var c = new CheckBox { Content = new TextBlock { Text = Operazioni.Maiuscola(o.Nome), TextWrapping = TextWrapping.Wrap }, IsChecked = _scelte.Contains(o), Margin = new Thickness(14, 2, 0, 0) };
                c.Click += (_, _) => { if (_aggiorna) return; Imposta(o, c.IsChecked == true); tutti.IsChecked = visibili.All(_scelte.Contains); Componi(); };
                _elenco.Children.Add(c);
            }
        }
        _aggiorna = false;
    }

    private void Imposta(Oggetto o, bool scelto) { if (scelto) _scelte.Add(o); else _scelte.Remove(o); }

    /// <summary>Per le verifiche automatiche.</summary>
    internal void Scegli(string gruppo, bool dorsi)
    {
        foreach (var o in _gruppi.First(g => g.Gruppo == gruppo).Oggetti) _scelte.Add(o);
        _dorsi.IsChecked = dorsi;
        Elenca(); Componi();
    }

    private void Componi()
    {
        var carte = _gruppi.SelectMany(g => g.Oggetti).Where(_scelte.Contains).ToList();
        _sfoglia.Mostra(Carte.Componi(carte, _titolo, _dorsi.IsChecked == true), dallInizio: false);
        _conto.Text = carte.Count == 0 ? "Spunta gli oggetti da stampare." : carte.Count == 1 ? "1 carta" : $"{carte.Count} carte";
        _salva.IsEnabled = carte.Count > 0;
    }

    private void Salva()
    {
        var dlg = new SaveFileDialog
        {
            Filter = "PDF (*.pdf)|*.pdf", FileName = CompilatoreInform.NomeFile(_titolo + " carte") + ".pdf",
            InitialDirectory = _cartella ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllBytes(dlg.FileName, Documento.Salva());
            Salvato = dlg.FileName;
            Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
        catch (Exception ex) { MessageBox.Show(this, "Impossibile creare il PDF:\n" + ex.Message, "Forgia", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
}
