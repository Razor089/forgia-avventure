using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>«I miei oggetti», inventati dall'utente e disponibili in tutte le avventure (versione Avalonia): elenco a sinistra, pannello Proprietà a destra.</summary>
public sealed class FinestraOggetti : Window
{
    private readonly OggettiPersonali _oggetti;
    private readonly Documento _doc;
    private readonly AzioniMac _azioni;
    private readonly ListBox _elenco = new() { Background = Brushes.Transparent };
    private readonly ComboBox _modello = new() { HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 2) };
    private readonly TextBox _cerca = new() { Watermark = "Cerca nel catalogo…", Margin = new Thickness(0, 2) };
    private List<ModelloMagico> _trovati = new();
    private readonly string? _cartella;
    private bool _sincronizza;

    public FinestraOggetti(OggettiPersonali oggetti, string? cartella = null)
    {
        _oggetti = oggetti; _cartella = cartella;
        _doc = new Documento(oggetti.ComeAvventura());
        _azioni = new AzioniMac(_doc);
        Title = "I miei oggetti";
        Width = 1000; Height = 760; MinWidth = 760; MinHeight = 500;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexCuoio;
        FontFamily = Tema.Testo;

        var proprieta = new PannelloProprieta(_doc, _azioni, this) { NeiMieiOggetti = true };
        proprieta.CartaRichiesta += o => Stampa(o);
        _doc.StrutturaCambiata += Aggiorna;
        _doc.ContenutoCambiato += Aggiorna;
        _doc.SelezioneCambiata += () => { if (_doc.Selezione == null && Stanza.Contenuto.Count > 0) _doc.Selezione = Stanza.Contenuto[0]; Seleziona(); };
        _elenco.SelectionChanged += (_, _) => { if (!_sincronizza && _elenco.SelectedItem is ListBoxItem { Tag: Oggetto m }) _doc.Selezione = m; };
        _cerca.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) Filtra(); };
        Filtra();

        var nuovo = new Button { Content = "✚  Nuovo oggetto vuoto", HorizontalAlignment = HorizontalAlignment.Stretch };
        nuovo.Click += (_, _) => NuovoOggetto();
        var copia = new Button { Content = "⧉  Crea una copia da modificare", HorizontalAlignment = HorizontalAlignment.Stretch };
        copia.Click += (_, _) => DaModello();
        var stampa = new Button { Content = "🖨  Stampa le carte (PDF)…", HorizontalAlignment = HorizontalAlignment.Stretch };
        stampa.Click += (_, _) => Stampa(null);
        var sinistra = new StackPanel
        {
            Margin = new Thickness(8), Spacing = 4,
            Children =
            {
                new TextBlock { Text = "I tuoi oggetti sono disponibili in tutte le avventure: li trovi nel gruppo «I miei oggetti» della casella degli strumenti e nei menu «Aggiungi».",
                                TextWrapping = TextWrapping.Wrap, FontStyle = FontStyle.Italic, Foreground = Tema.Nota },
                nuovo,
                new TextBlock { Text = "oppure parti da un oggetto magico del catalogo:", Foreground = Tema.Inchiostro, Margin = new Thickness(0, 8, 0, 0) },
                _cerca, _modello, copia, stampa,
                new Border { Height = 1, Background = Tema.Oro, Margin = new Thickness(0, 8) },
            }
        };
        var colonna = new DockPanel();
        DockPanel.SetDock(sinistra, Dock.Top);
        colonna.Children.Add(sinistra);
        colonna.Children.Add(new ScrollViewer { Content = _elenco });

        var griglia = new Grid { ColumnDefinitions = new ColumnDefinitions("300,*") };
        var sx = Pannello("I miei oggetti", colonna);
        var dx = Pannello("Proprietà dell'oggetto", proprieta);
        Grid.SetColumn(dx, 1);
        griglia.Children.Add(sx); griglia.Children.Add(dx);
        Content = griglia;

        Closing += (_, _) => _oggetti.SalvaDa(_doc.Avventura);
        Aggiorna();
        if (Stanza.Contenuto.Count > 0) _doc.Selezione = Stanza.Contenuto[0];
        proprieta.Mostra();
    }

    private Stanza Stanza => _doc.Avventura.Stanze[0];

    private static Control Pannello(string titolo, Control contenuto)
    {
        var dp = new DockPanel();
        var testa = Tema.Intestazione(new TextBlock { Text = titolo });
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return Tema.Cornice(dp);
    }

    private void Filtra()
    {
        _trovati = OggettiMagici.Tutti.Where(m => Operazioni.Corrisponde(m.Nome, (_cerca.Text ?? "").Trim())).ToList();
        _modello.ItemsSource = _trovati.Select(m => Operazioni.Maiuscola(m.Nome)).ToList();
        _modello.SelectedIndex = _trovati.Count > 0 ? 0 : -1;
    }

    public void NuovoOggetto() => _azioni.Aggiungi(Stanza, OggettiMagici.NuovoPersonalizzato());

    private void DaModello()
    {
        if (_modello.SelectedIndex < 0 || _modello.SelectedIndex >= _trovati.Count) return;
        _azioni.Aggiungi(Stanza, _trovati[_modello.SelectedIndex].Crea());
    }

    /// <summary>Apre le carte: solo quella chiesta oppure tutte quelle dell'utente.</summary>
    private async void Stampa(Oggetto? una)
    {
        _oggetti.SalvaDa(_doc.Avventura);
        await new FinestraCarte(new Avventura { Titolo = "I miei oggetti" }, una != null ? new[] { una } : _oggetti.Oggetti, _cartella).ShowDialog(this);
    }

    private void Aggiorna()
    {
        _sincronizza = true;
        var voci = Stanza.Contenuto.OfType<Oggetto>().OrderBy(m => m.Nome)
            .Select(m => new ListBoxItem { Content = $"★  {Operazioni.Maiuscola(m.Nome)}  ·  {(m.Scheda?.Rarita ?? Rarita.Speciale).Nome(m.Genere == Genere.Femminile).ToLowerInvariant()}", Tag = m, Foreground = Tema.Inchiostro }).ToList();
        if (voci.Count == 0) voci.Add(new ListBoxItem { Content = "Nessun oggetto: creane uno!", IsEnabled = false });
        _elenco.ItemsSource = voci;
        _sincronizza = false;
        Seleziona();
    }

    private void Seleziona()
    {
        _sincronizza = true;
        _elenco.SelectedItem = (_elenco.ItemsSource as IEnumerable<ListBoxItem>)?.FirstOrDefault(i => ReferenceEquals(i.Tag, _doc.Selezione));
        _sincronizza = false;
    }
}
