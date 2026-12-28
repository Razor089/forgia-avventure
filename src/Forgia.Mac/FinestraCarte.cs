using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core;
using Forgia.Core.Editor;
using Forgia.Core.Compilazione;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>Le carte degli oggetti da stampare: a sinistra si scelgono (avventura, «I miei oggetti», catalogo), a destra i fogli A4 come usciranno.</summary>
public sealed class FinestraCarte : Window
{
    private readonly string _titolo;
    private readonly string? _cartella;
    private readonly IReadOnlyList<(string Gruppo, IReadOnlyList<Oggetto> Oggetti)> _gruppi;
    private readonly HashSet<Oggetto> _scelte = new();
    private readonly StackPanel _elenco = new() { Margin = new Thickness(0, 0, 14, 0) };
    private readonly TextBox _cerca = new() { Watermark = "🔍  Cerca un oggetto…", Margin = new Thickness(0, 10, 0, 6) };
    private readonly CheckBox _dorsi = new() { Content = new TextBlock { Text = "Aggiungi il dorso (fronte-retro, lato lungo)", TextWrapping = TextWrapping.Wrap, Foreground = Tema.Inchiostro } };
    private readonly TextBlock _conto = new() { Foreground = Tema.Inchiostro, Margin = new Thickness(0, 6, 0, 0) };
    private readonly Button _salva;
    private readonly SfogliaPdf _sfoglia = new() { Margin = new Thickness(0, 16, 16, 0) };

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
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexPergamena;
        FontFamily = Tema.Testo;

        foreach (var o in Operazioni.CarteDaSpuntare(_gruppi, scelti)) _scelte.Add(o);

        ToolTip.SetTip(_dorsi, "Dopo ogni foglio di carte ne aggiunge uno con i retri, già specchiato per la stampa fronte-retro");
        _salva = new Button { Content = "Salva il PDF…", IsDefault = true, Classes = { "gemma" } };
        _salva.Click += async (_, _) => await Salva();
        var chiudi = new Button { Content = "Chiudi", IsCancel = true };
        chiudi.Click += (_, _) => Close();
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 12, 0, 0), Children = { _salva, chiudi } };
        var testa = new StackPanel
        {
            Children =
            {
                new TextBlock { Text = "Carte degli oggetti", FontFamily = Tema.Titoli, FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Tema.Rosso },
                new TextBlock { Text = "Le carte degli oggetti in formato 63 × 88 mm, come quelle dei giochi di carte: nove per foglio A4, con i segni di taglio. Stampa al 100%, senza adattare alla pagina.", TextWrapping = TextWrapping.Wrap, Foreground = Tema.Inchiostro, Margin = new Thickness(0, 4, 0, 0) },
                _cerca,
            }
        };
        var sotto = new StackPanel { Margin = new Thickness(0, 8, 0, 0), Children = { _dorsi, _conto, piede } };
        DockPanel.SetDock(testa, Dock.Top); DockPanel.SetDock(sotto, Dock.Bottom);
        var sinistra = new DockPanel { Width = 310, Margin = new Thickness(16), Children = { testa, sotto, new ScrollViewer { Content = _elenco, AllowAutoHide = false } } };
        DockPanel.SetDock(sinistra, Dock.Left);
        Content = new DockPanel { Children = { sinistra, _sfoglia } };

        _cerca.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) Elenca(); };
        _dorsi.IsCheckedChanged += (_, _) => Componi();
        AddHandler(KeyDownEvent, (_, e) => _sfoglia.Tasto(e), RoutingStrategies.Tunnel);
        Elenca();
        Componi();
    }

    /// <summary>L'elenco con le spunte; il titolo di un gruppo le mette o le toglie tutte.</summary>
    private void Elenca()
    {
        _elenco.Children.Clear();
        foreach (var (gruppo, oggetti) in _gruppi)
        {
            var visibili = oggetti.Where(o => Operazioni.Corrisponde(o.Nome + " " + gruppo, (_cerca.Text ?? "").Trim())).ToList();
            if (visibili.Count == 0) continue;
            var tutti = new CheckBox { Content = new TextBlock { Text = gruppo, FontWeight = FontWeight.Bold, Foreground = Tema.TitoloSezione }, IsChecked = visibili.All(_scelte.Contains), Margin = new Thickness(0, 6, 0, 0) };
            ToolTip.SetTip(tutti, "Sceglie o toglie tutto il gruppo");
            tutti.Click += (_, _) => { foreach (var o in visibili) Imposta(o, tutti.IsChecked == true); Elenca(); Componi(); };
            _elenco.Children.Add(tutti);
            foreach (var o in visibili)
            {
                var c = new CheckBox { Content = new TextBlock { Text = Operazioni.Maiuscola(o.Nome), TextWrapping = TextWrapping.Wrap, Foreground = Tema.Inchiostro }, IsChecked = _scelte.Contains(o), Margin = new Thickness(14, 0, 0, 0) };
                c.Click += (_, _) => { Imposta(o, c.IsChecked == true); tutti.IsChecked = visibili.All(_scelte.Contains); Componi(); };
                _elenco.Children.Add(c);
            }
        }
    }

    private void Imposta(Oggetto o, bool scelto) { if (scelto) _scelte.Add(o); else _scelte.Remove(o); }

    /// <summary>Per le verifiche automatiche.</summary>
    public void Scegli(string gruppo, bool dorsi)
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

    private async Task Salva()
    {
        var dest = await Dialoghi.SalvaFile(this, "Salva le carte", "PDF", "pdf", CompilatoreInform.NomeFile(_titolo + " carte") + ".pdf", _cartella);
        if (dest == null) return;
        try
        {
            await File.WriteAllBytesAsync(dest, Documento.Salva());
            Salvato = dest;
            Strumenti.Apri(dest);
        }
        catch (Exception ex) { await Dialoghi.Messaggio(this, "Impossibile creare il PDF:\n" + ex.Message); }
    }
}
