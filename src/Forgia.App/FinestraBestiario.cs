using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>
/// Il bestiario personale: mostri creati dall'utente, disponibili in tutte le avventure.
/// A sinistra l'elenco, a destra lo stesso pannello Proprietà dell'editor.
/// </summary>
public sealed class FinestraBestiario : Window
{
    private readonly BestiarioPersonale _bestiario;
    private readonly Documento _doc;
    private readonly Azioni _azioni;
    private readonly ListBox _elenco = new() { Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
    private readonly ComboBox _modello = new() { IsEditable = true, IsTextSearchEnabled = true, Margin = new Thickness(0, 2, 0, 2) };
    private bool _sincronizza;

    public FinestraBestiario(BestiarioPersonale bestiario)
    {
        _bestiario = bestiario;
        _doc = new Documento(bestiario.ComeAvventura());
        _azioni = new Azioni(_doc);
        Title = "Bestiario personale";
        Width = 980; Height = 760; MinWidth = 760; MinHeight = 500;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = (Brush)FindResource("TexCuoio");
        FontFamily = (FontFamily)FindResource("FontTesto");

        var proprieta = new EditorProprieta(_doc, _azioni);
        _doc.StrutturaCambiata += Aggiorna;
        _doc.ContenutoCambiato += Aggiorna;
        _doc.SelezioneCambiata += () => { if (_doc.Selezione == null && Stanza.Contenuto.Count > 0) _doc.Selezione = Stanza.Contenuto[0]; Seleziona(); };
        _elenco.SelectionChanged += (_, _) => { if (!_sincronizza && _elenco.SelectedItem is ListBoxItem { Tag: Mostro m }) _doc.Selezione = m; };

        foreach (var m in Catalogo.Mostri) _modello.Items.Add(new ComboBoxItem { Content = $"{Azioni.Maiuscola(m.Nome)} (GS {m.GradoSfidaTesto})", Tag = m });

        var sinistra = new StackPanel { Margin = new Thickness(8) };
        sinistra.Children.Add(new TextBlock { Text = "I tuoi mostri sono disponibili in tutte le avventure: cercali nella sezione Mostri della casella degli strumenti.",
            TextWrapping = TextWrapping.Wrap, FontStyle = FontStyles.Italic, Foreground = new SolidColorBrush(Color.FromRgb(0x7A, 0x5C, 0x3A)), Margin = new Thickness(0, 0, 0, 8) });
        sinistra.Children.Add(Pulsante("✚  Nuovo mostro vuoto", NuovoMostro));
        sinistra.Children.Add(new TextBlock { Text = "oppure parti da un mostro del manuale:", Margin = new Thickness(0, 10, 0, 0) });
        sinistra.Children.Add(_modello);
        sinistra.Children.Add(Pulsante("⧉  Crea una copia da modificare", DaModello));
        sinistra.Children.Add(new Separator { Margin = new Thickness(0, 10, 0, 6) });
        var scroll = new ScrollViewer { Content = _elenco, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

        var colonna = new DockPanel();
        DockPanel.SetDock(sinistra, Dock.Top);
        colonna.Children.Add(sinistra);
        colonna.Children.Add(scroll);

        var griglia = new Grid();
        griglia.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(300) });
        griglia.ColumnDefinitions.Add(new ColumnDefinition());
        var sx = Pannello("Bestiario personale", colonna);
        var dx = Pannello("Proprietà del mostro", proprieta);
        Grid.SetColumn(dx, 1);
        griglia.Children.Add(sx); griglia.Children.Add(dx);
        Content = griglia;

        Closing += (_, _) => _bestiario.SalvaDa(_doc.Avventura);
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

    public void NuovoMostro() => _azioni.Aggiungi(Stanza, BestiarioPersonale.NuovoMostro());

    private void DaModello()
    {
        if (_modello.SelectedItem is not ComboBoxItem { Tag: ModelloMostro mod })
        {
            mod = Catalogo.Mostri.FirstOrDefault(m => m.Corrisponde(_modello.Text ?? ""))!;
            if (mod == null) { MessageBox.Show(this, "Scegli un mostro dall'elenco.", "Forgia"); return; }
        }
        var m = Catalogo.CreaMostro(mod);
        m.Nome = mod.Nome + " personalizzato";
        m.Modello = "personale";
        _azioni.Aggiungi(Stanza, m);
    }

    private void Aggiorna()
    {
        _sincronizza = true;
        _elenco.Items.Clear();
        foreach (var m in Stanza.Contenuto.OfType<Mostro>().OrderBy(m => m.Nome))
            _elenco.Items.Add(new ListBoxItem { Content = $"★  {Azioni.Maiuscola(m.Nome)}  ·  GS {m.GradoSfida}", Tag = m, FontSize = 13 });
        if (_elenco.Items.Count == 0)
            _elenco.Items.Add(new ListBoxItem { Content = "Nessun mostro: creane uno!", IsEnabled = false, FontStyle = FontStyles.Italic });
        _sincronizza = false;
        Seleziona();
    }

    private void Seleziona()
    {
        _sincronizza = true;
        _elenco.SelectedItem = _elenco.Items.OfType<ListBoxItem>().FirstOrDefault(i => ReferenceEquals(i.Tag, _doc.Selezione));
        _sincronizza = false;
    }
}
