using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>Crea o modifica un arredo personalizzato della mappa da tavolo: nome, sigla, forma, colore e misure, con il disegno accanto.</summary>
public sealed class FinestraArredo : Window
{
    private readonly TextBox _nome, _sigla, _larghezza, _profondita;
    private readonly ComboBox _forma, _tinta;
    private readonly CheckBox _scrivi;
    private readonly Disegno _disegno = new() { Width = 190, Height = 190, Margin = new Thickness(14, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
    private readonly Arredo? _originale;
    public bool Confermato { get; private set; }

    /// <summary>Apre la finestra; null se l'utente annulla.</summary>
    public static async Task<Arredo?> Chiedi(Window sopra, Arredo? originale)
    {
        var w = new FinestraArredo(originale);
        await w.ShowDialog(sopra);
        return w.Confermato ? w.Arredo : null;
    }

    public FinestraArredo(Arredo? originale)
    {
        _originale = originale;
        var a = originale ?? new Arredo { Tipo = TipoArredo.Personalizzato };
        Title = originale == null ? "Nuovo arredo personalizzato" : "Modifica l'arredo";
        SizeToContent = SizeToContent.WidthAndHeight; CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexPergamena;
        FontFamily = Tema.Testo;

        var campi = new StackPanel { Width = 280, Spacing = 3 };
        T Campo<T>(string etichetta, T c) where T : Control
        {
            c.HorizontalAlignment = HorizontalAlignment.Stretch;
            campi.Children.Add(new TextBlock { Text = etichetta, Foreground = Tema.Inchiostro, Margin = new Thickness(0, 5, 0, 0), TextWrapping = TextWrapping.Wrap });
            campi.Children.Add(c);
            return c;
        }
        _nome = Campo("Nome (per esempio: pianoforte, incudine, portale)", new TextBox { Text = a.Nome ?? "" });
        _sigla = Campo("Lettere scritte sopra (facoltative, al massimo 3)", new TextBox { Text = a.Sigla ?? "", MaxLength = 3 });
        _forma = Campo("Forma", new ComboBox { ItemsSource = Enum.GetValues<FormaArredo>(), SelectedItem = a.Forma });
        _tinta = Campo("Colore", new ComboBox { ItemsSource = Enum.GetValues<TintaArredo>(), SelectedItem = a.Tinta });
        _larghezza = Campo("Larghezza in quadretti (1 = 1,5 m)", new TextBox { Text = a.Larghezza.ToString() });
        _profondita = Campo("Profondità in quadretti", new TextBox { Text = a.Altezza.ToString() });
        _scrivi = new CheckBox { Content = "Scrivi il nome sulla mappa", IsChecked = originale == null || (a.Etichetta.Length > 0 && a.Etichetta == a.Nome), Margin = new Thickness(0, 8, 0, 0) };
        campi.Children.Add(_scrivi);

        var ok = new Button { Content = originale == null ? "Aggiungi" : "OK", IsDefault = true, Classes = { "gemma" } };
        ok.Click += (_, _) => { Confermato = true; Close(); };
        var annulla = new Button { Content = "Annulla", IsCancel = true };
        annulla.Click += (_, _) => Close();
        Content = new StackPanel
        {
            Margin = new Thickness(16),
            Children =
            {
                new StackPanel { Orientation = Orientation.Horizontal, Children = { campi, _disegno } },
                new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 14, 0, 0), Children = { ok, annulla } },
            }
        };
        foreach (var tb in new[] { _nome, _sigla, _larghezza, _profondita }) tb.TextChanged += (_, _) => Mostra();
        foreach (var cb in new[] { _forma, _tinta }) cb.SelectionChanged += (_, _) => Mostra();
        _scrivi.IsCheckedChanged += (_, _) => Mostra();
        Opened += (_, _) => { _nome.Focus(); _nome.SelectAll(); };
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
            (n.Nome, n.Sigla, n.Forma, n.Tinta) = (Testo(_nome), Testo(_sigla), (FormaArredo)_forma.SelectedItem!, (TintaArredo)_tinta.SelectedItem!);
            (n.Larghezza, n.Altezza) = (Numero(_larghezza), Numero(_profondita));
            return n;
        }
    }

    private void Mostra() { _disegno.Arredo = Arredo; _disegno.InvalidateVisual(); }

    /// <summary>L'arredo disegnato su un pezzo di pavimento.</summary>
    private sealed class Disegno : Control
    {
        public Arredo? Arredo { get; set; }
        public override void Render(DrawingContext dc)
        {
            if (Arredo == null) return;
            var a = Arredo.Copia(); a.X = a.Y = 0;
            double lato = Math.Max(a.Larghezza, a.Altezza) + 1, s = Bounds.Width / lato;
            double ox = (Bounds.Width - a.Larghezza * s) / 2, oy = (Bounds.Height - a.Altezza * s) / 2;
            var tela = new TelaAvalonia(dc, s, ox, oy);
            double mx = ox / s, my = oy / s;
            var linea = Forgia.Core.Mappe.Colore.Hex("9C9182");
            using var _ = dc.PushClip(new Rect(Bounds.Size));
            tela.Rettangolo(-mx, -my, lato, lato, DisegnatoreMappa.ColorePavimento(Ambiente.Pietra), linea, 0.02);
            for (int x = -1; x <= lato; x++) { tela.Linea(x, -my, x, lato - my, linea, 0.018); tela.Linea(-mx, x, lato - mx, x, linea, 0.018); }
            DisegnatoreMappa.DisegnaArredo(tela, a, new Random(1));
        }
    }
}
