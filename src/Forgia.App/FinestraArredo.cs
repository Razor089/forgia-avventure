using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>Crea o modifica un arredo personalizzato della mappa da tavolo: nome, sigla, forma, colore e misure, con il disegno accanto.</summary>
public sealed class FinestraArredo : Window
{
    private readonly TextBox _nome, _sigla, _larghezza, _profondita;
    private readonly ComboBox _forma, _tinta;
    private readonly CheckBox _scrivi;
    private readonly Disegno _disegno = new() { Width = 190, Height = 190, Margin = new Thickness(14, 0, 0, 0) };
    private readonly Arredo? _originale;

    /// <summary>Apre la finestra; null se l'utente annulla.</summary>
    public static Arredo? Chiedi(Window? sopra, Arredo? originale)
    {
        var w = new FinestraArredo(originale) { Owner = sopra };
        return w.ShowDialog() == true ? w.Arredo : null;
    }

    public FinestraArredo(Arredo? originale)
    {
        _originale = originale;
        var a = originale ?? new Arredo { Tipo = TipoArredo.Personalizzato };
        Title = originale == null ? "Nuovo arredo personalizzato" : "Modifica l'arredo";
        SizeToContent = SizeToContent.WidthAndHeight; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = (Brush)FindResource("TexPergamena");
        Foreground = (Brush)FindResource("Inchiostro");
        FontFamily = (FontFamily)FindResource("FontTesto");

        var campi = new StackPanel { Width = 270 };
        T Campo<T>(string etichetta, T c) where T : Control
        {
            campi.Children.Add(new TextBlock { Text = etichetta, Style = (Style)FindResource("EtichettaCampo") });
            campi.Children.Add(c);
            return c;
        }
        _nome = Campo("Nome (per esempio: pianoforte, incudine, portale)", new TextBox { Text = a.Nome ?? "" });
        _sigla = Campo("Lettere scritte sopra (facoltative, al massimo 3)", new TextBox { Text = a.Sigla ?? "", MaxLength = 3 });
        _forma = Campo("Forma", new ComboBox { ItemsSource = Enum.GetValues<FormaArredo>(), SelectedItem = a.Forma });
        _tinta = Campo("Colore", new ComboBox { ItemsSource = Enum.GetValues<TintaArredo>(), SelectedItem = a.Tinta });
        _larghezza = Campo("Larghezza in quadretti (1 = 1,5 m)", new TextBox { Text = a.Larghezza.ToString() });
        _profondita = Campo("Profondità in quadretti", new TextBox { Text = a.Altezza.ToString() });
        _scrivi = new CheckBox { Content = "Scrivi il nome sulla mappa", IsChecked = originale == null || (a.Etichetta.Length > 0 && a.Etichetta == a.Nome), Margin = new Thickness(0, 10, 0, 0) };
        campi.Children.Add(_scrivi);

        var ok = new Button { Content = originale == null ? "Aggiungi" : "OK", IsDefault = true, Style = (Style)FindResource("PulsanteRosso"), Margin = new Thickness(0, 0, 6, 0) };
        ok.Click += (_, _) => DialogResult = true;
        var annulla = new Button { Content = "Annulla", IsCancel = true, Style = (Style)FindResource("PulsanteBarra") };
        var piede = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0), Children = { ok, annulla } };

        var sopra = new StackPanel { Orientation = Orientation.Horizontal, Children = { campi, _disegno } };
        Content = new StackPanel { Margin = new Thickness(16), Children = { sopra, piede } };

        foreach (var tb in new[] { _nome, _sigla, _larghezza, _profondita }) tb.TextChanged += (_, _) => Mostra();
        foreach (var cb in new[] { _forma, _tinta }) cb.SelectionChanged += (_, _) => Mostra();
        _scrivi.Click += (_, _) => Mostra();
        Loaded += (_, _) => { _nome.Focus(); _nome.SelectAll(); };
        Mostra();
    }

    /// <summary>L'arredo descritto dai campi.</summary>
    public Arredo Arredo
    {
        get
        {
            static int Numero(TextBox t) => int.TryParse(t.Text, out var n) ? Math.Clamp(n, 1, 20) : 1;
            string? Testo(TextBox t) => string.IsNullOrWhiteSpace(t.Text) ? null : t.Text.Trim();
            var n = _originale?.Copia() ?? new Arredo { Tipo = TipoArredo.Personalizzato };
            // un'etichetta scritta a parte resta com'è
            if (_scrivi.IsChecked == true) n.Etichetta = Testo(_nome) ?? "";
            else if (n.Etichetta == (n.Nome ?? "")) n.Etichetta = "";
            (n.Nome, n.Sigla, n.Forma, n.Tinta) = (Testo(_nome), Testo(_sigla), (FormaArredo)_forma.SelectedItem, (TintaArredo)_tinta.SelectedItem);
            (n.Larghezza, n.Altezza) = (Numero(_larghezza), Numero(_profondita));
            return n;
        }
    }

    private void Mostra() { _disegno.Arredo = Arredo; _disegno.InvalidateVisual(); }

    /// <summary>L'arredo disegnato su un pezzo di pavimento.</summary>
    private sealed class Disegno : FrameworkElement
    {
        public Arredo? Arredo { get; set; }
        protected override void OnRender(DrawingContext dc)
        {
            if (Arredo == null) return;
            var a = Arredo.Copia(); a.X = a.Y = 0;
            double lato = Math.Max(a.Larghezza, a.Altezza) + 1, s = ActualWidth / lato;
            double ox = (ActualWidth - a.Larghezza * s) / 2, oy = (ActualHeight - a.Altezza * s) / 2;
            var tela = new TelaWpf(dc, s, ox, oy, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            double mx = ox / s, my = oy / s;
            var linea = Forgia.Core.Mappe.Colore.Hex("9C9182");
            dc.PushClip(new RectangleGeometry(new Rect(0, 0, ActualWidth, ActualHeight)));
            tela.Rettangolo(-mx, -my, lato, lato, DisegnatoreMappa.ColorePavimento(Ambiente.Pietra), linea, 0.02);
            for (int x = -1; x <= lato; x++) { tela.Linea(x, -my, x, lato - my, linea, 0.018); tela.Linea(-mx, x, lato - mx, x, linea, 0.018); }
            DisegnatoreMappa.DisegnaArredo(tela, a, new Random(1));
            dc.Pop();
        }
    }
}
