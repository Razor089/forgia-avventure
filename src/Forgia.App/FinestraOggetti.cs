using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>
/// «I miei oggetti»: oggetti magici e speciali inventati dall'utente, disponibili in tutte le avventure.
/// A sinistra l'elenco, a destra lo stesso pannello Proprietà dell'editor.
/// </summary>
public sealed class FinestraOggetti : Window
{
    private readonly OggettiPersonali _oggetti;
    private readonly Documento _doc;
    private readonly Azioni _azioni;
    private readonly ListBox _elenco = new() { Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
    private readonly string? _cartella;
    private bool _sincronizza;

    public FinestraOggetti(OggettiPersonali oggetti, string? cartella = null)
    {
        _oggetti = oggetti; _cartella = cartella;
        _doc = new Documento(oggetti.ComeAvventura());
        _azioni = new Azioni(_doc);
        Title = "I miei oggetti";
        Width = 980; Height = 760; MinWidth = 760; MinHeight = 500;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = (Brush)FindResource("TexCuoio");
        FontFamily = (FontFamily)FindResource("FontTesto");

        var proprieta = new EditorProprieta(_doc, _azioni) { NeiMieiOggetti = true, SenzaSelezione = "Nessun oggetto: creane uno vuoto o scegline uno dal catalogo, qui a sinistra." };
        proprieta.CartaRichiesta += o => Stampa(o);
        _doc.StrutturaCambiata += Aggiorna;
        _doc.ContenutoCambiato += Aggiorna;
        _doc.SelezioneCambiata += () => { if (_doc.Selezione == null && Stanza.Contenuto.Count > 0) _doc.Selezione = Stanza.Contenuto[0]; Seleziona(); };
        _elenco.SelectionChanged += (_, _) => { if (!_sincronizza && _elenco.SelectedItem is ListBoxItem { Tag: Oggetto m }) _doc.Selezione = m; };

        var sinistra = new StackPanel { Margin = new Thickness(8) };
        sinistra.Children.Add(new TextBlock { Text = "I tuoi oggetti sono disponibili in tutte le avventure: li trovi nel gruppo «I miei oggetti» della casella degli strumenti e nei menu «Aggiungi».",
            TextWrapping = TextWrapping.Wrap, FontStyle = FontStyles.Italic, Foreground = (Brush)FindResource("NotaTesto"), Margin = new Thickness(0, 0, 0, 8) });
        sinistra.Children.Add(Pulsante("✚  Nuovo oggetto vuoto", NuovoOggetto));
        sinistra.Children.Add(new TextBlock { Text = "oppure copiane uno dal catalogo:", Margin = new Thickness(0, 10, 0, 0) });
        sinistra.Children.Add(Catalogo = new SceltaCatalogo("🔍  Cerca nel catalogo…", Cerca));
        sinistra.Children.Add(Pulsante("🖨  Stampa le carte (PDF)…", () => Stampa(null)));
        sinistra.Children.Add(new Separator { Margin = new Thickness(0, 10, 0, 6) });
        var scroll = new ScrollViewer { Content = _elenco, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

        var colonna = new DockPanel();
        DockPanel.SetDock(sinistra, Dock.Top);
        colonna.Children.Add(sinistra);
        colonna.Children.Add(scroll);

        var griglia = new Grid();
        griglia.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(300) });
        griglia.ColumnDefinitions.Add(new ColumnDefinition());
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

    private ContentControl Pannello(string titolo, UIElement contenuto)
    {
        var dp = new DockPanel();
        var testa = new ContentControl { Style = (Style)FindResource("IntestazionePannello"), Content = new ContentControl { Content = titolo, Style = (Style)FindResource("TitoloPannello") } };
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return new ContentControl { Style = (Style)FindResource("CornicePannello"), Content = dp };
    }

    private Button Pulsante(string testo, Action azione)
    {
        var b = new Button { Content = testo, Style = (Style)FindResource("PulsanteBarra"), HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 2, 0, 0) };
        b.Click += (_, _) => azione();
        return b;
    }

    public void NuovoOggetto() => _azioni.Aggiungi(Stanza, OggettiMagici.NuovoPersonalizzato());

    public SceltaCatalogo Catalogo { get; private set; } = null!;

    private IReadOnlyList<(string, Action)> Cerca(string testo) => OggettiMagici.Tutti.Where(m => Operazioni.Corrisponde(m.Nome, testo))
        .Select(m => (Operazioni.Maiuscola(m.Nome), (Action)(() => _azioni.Aggiungi(Stanza, m.Crea())))).ToList();

    /// <summary>Apre le carte: solo quella chiesta oppure tutte quelle dell'utente.</summary>
    private void Stampa(Oggetto? una)
    {
        _oggetti.SalvaDa(_doc.Avventura);
        new FinestraCarte(new Avventura { Titolo = "I miei oggetti" }, una != null ? new[] { una } : _oggetti.Oggetti, _cartella) { Owner = this }.ShowDialog();
    }

    private void Aggiorna()
    {
        _sincronizza = true;
        _elenco.Items.Clear();
        foreach (var m in Stanza.Contenuto.OfType<Oggetto>().OrderBy(m => m.Nome))
            _elenco.Items.Add(new ListBoxItem { Content = $"★  {Azioni.Maiuscola(m.Nome)}  ·  {(m.Scheda?.Rarita ?? Rarita.Speciale).Nome(m.Genere == Genere.Femminile).ToLowerInvariant()}", Tag = m, FontSize = 13 });
        if (_elenco.Items.Count == 0)
            _elenco.Items.Add(new ListBoxItem { Content = "Nessun oggetto: creane uno!", IsEnabled = false, FontStyle = FontStyles.Italic });
        _sincronizza = false;
        Seleziona();
    }

    private void Seleziona()
    {
        _sincronizza = true;
        _elenco.SelectedItem = _elenco.Items.OfType<ListBoxItem>().FirstOrDefault(i => i.Tag != null && ReferenceEquals(i.Tag, _doc.Selezione));
        _sincronizza = false;
    }
}
