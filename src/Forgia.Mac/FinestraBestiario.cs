using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>Il bestiario personale (versione Avalonia): elenco a sinistra, pannello Proprietà a destra.</summary>
public sealed class FinestraBestiario : Window
{
    private readonly BestiarioPersonale _bestiario;
    private readonly Documento _doc;
    private readonly AzioniMac _azioni;
    private readonly ListBox _elenco = new() { Background = Brushes.Transparent };
    private readonly ComboBox _modello = new() { HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 2) };
    private readonly TextBox _cerca = new() { Watermark = "Cerca nel manuale…", Margin = new Thickness(0, 2) };
    private List<ModelloMostro> _trovati = new();
    private bool _sincronizza;

    public FinestraBestiario(BestiarioPersonale bestiario)
    {
        _bestiario = bestiario;
        _doc = new Documento(bestiario.ComeAvventura());
        _azioni = new AzioniMac(_doc);
        Title = "Bestiario personale";
        Width = 1000; Height = 760; MinWidth = 760; MinHeight = 500;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.Fondo;
        FontFamily = Tema.Testo;

        var proprieta = new PannelloProprieta(_doc, _azioni, this);
        _doc.StrutturaCambiata += Aggiorna;
        _doc.ContenutoCambiato += Aggiorna;
        _doc.SelezioneCambiata += () => { if (_doc.Selezione == null && Stanza.Contenuto.Count > 0) _doc.Selezione = Stanza.Contenuto[0]; Seleziona(); };
        _elenco.SelectionChanged += (_, _) => { if (!_sincronizza && _elenco.SelectedItem is ListBoxItem { Tag: Mostro m }) _doc.Selezione = m; };
        _cerca.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) Filtra(); };
        Filtra();

        var nuovo = new Button { Content = "✚  Nuovo mostro vuoto", HorizontalAlignment = HorizontalAlignment.Stretch };
        nuovo.Click += (_, _) => NuovoMostro();
        var copia = new Button { Content = "⧉  Crea una copia da modificare", HorizontalAlignment = HorizontalAlignment.Stretch };
        copia.Click += (_, _) => DaModello();
        var sinistra = new StackPanel
        {
            Margin = new Thickness(8), Spacing = 4,
            Children =
            {
                new TextBlock { Text = "I tuoi mostri sono disponibili in tutte le avventure: cercali nella sezione Mostri della casella degli strumenti.",
                                TextWrapping = TextWrapping.Wrap, FontStyle = FontStyle.Italic, Foreground = Tema.Nota },
                nuovo,
                new TextBlock { Text = "oppure parti da un mostro del manuale:", Foreground = Tema.Inchiostro, Margin = new Thickness(0, 8, 0, 0) },
                _cerca, _modello, copia,
                new Border { Height = 1, Background = Tema.Oro, Margin = new Thickness(0, 8) },
            }
        };
        var colonna = new DockPanel();
        DockPanel.SetDock(sinistra, Dock.Top);
        colonna.Children.Add(sinistra);
        colonna.Children.Add(new ScrollViewer { Content = _elenco });

        var griglia = new Grid { ColumnDefinitions = new ColumnDefinitions("300,*") };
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

    private static Border Pannello(string titolo, Control contenuto)
    {
        var dp = new DockPanel();
        var testa = new Border
        {
            Background = Tema.RossoScuro, BorderBrush = Tema.Oro, BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(8, 4),
            Child = new TextBlock { Text = titolo, FontFamily = Tema.Titoli, FontWeight = FontWeight.Bold, Foreground = Tema.Oro },
        };
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return new Border { BorderBrush = Tema.Oro, BorderThickness = new Thickness(1), Background = Tema.Pergamena, Margin = new Thickness(2), Child = dp };
    }

    private void Filtra()
    {
        _trovati = Catalogo.Mostri.Where(m => m.Corrisponde(_cerca.Text ?? "")).ToList();
        _modello.ItemsSource = _trovati.Select(m => $"{Operazioni.Maiuscola(m.Nome)} (GS {m.GradoSfidaTesto})").ToList();
        _modello.SelectedIndex = _trovati.Count > 0 ? 0 : -1;
    }

    public void NuovoMostro() => _azioni.Aggiungi(Stanza, BestiarioPersonale.NuovoMostro());

    private void DaModello()
    {
        if (_modello.SelectedIndex < 0 || _modello.SelectedIndex >= _trovati.Count) return;
        var mod = _trovati[_modello.SelectedIndex];
        var m = Catalogo.CreaMostro(mod);
        m.Nome = mod.Nome + " personalizzato";
        m.Modello = "personale";
        _azioni.Aggiungi(Stanza, m);
    }

    private void Aggiorna()
    {
        _sincronizza = true;
        var voci = Stanza.Contenuto.OfType<Mostro>().OrderBy(m => m.Nome)
            .Select(m => new ListBoxItem { Content = $"★  {Operazioni.Maiuscola(m.Nome)}  ·  GS {m.GradoSfida}", Tag = m, Foreground = Tema.Inchiostro }).ToList();
        if (voci.Count == 0) voci.Add(new ListBoxItem { Content = "Nessun mostro: creane uno!", IsEnabled = false });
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
