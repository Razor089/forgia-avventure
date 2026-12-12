using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Forgia.Mac;

/// <summary>
/// Cornice disegnata da un'immagine in nove parti (tema Classico): gli angoli restano della loro misura, i lati si ripetono.
/// Le immagini hanno due pixel per unità (scripts/tema-classico); stessa logica dell'editor Windows.
/// </summary>
public sealed class CorniceImmagine : Control
{
    /// <summary>Nome del file in Risorse/classico, senza estensione.</summary>
    public static readonly StyledProperty<string?> NomeProperty = AvaloniaProperty.Register<CorniceImmagine, string?>(nameof(Nome));
    /// <summary>Spessore dei bordi da ritagliare, in unità dell'interfaccia.</summary>
    public static readonly StyledProperty<Thickness> FettaProperty = AvaloniaProperty.Register<CorniceImmagine, Thickness>(nameof(Fetta), new Thickness(16));
    /// <summary>Di serie i lati verticali si ripetono; con True si allungano (targhe e pulsanti).</summary>
    public static readonly StyledProperty<bool> AllungaProperty = AvaloniaProperty.Register<CorniceImmagine, bool>(nameof(Allunga));

    public string? Nome { get => GetValue(NomeProperty); set => SetValue(NomeProperty, value); }
    public Thickness Fetta { get => GetValue(FettaProperty); set => SetValue(FettaProperty, value); }
    public bool Allunga { get => GetValue(AllungaProperty); set => SetValue(AllungaProperty, value); }

    static CorniceImmagine() => AffectsRender<CorniceImmagine>(NomeProperty, FettaProperty, AllungaProperty);
    public CorniceImmagine() => IsHitTestVisible = false;

    private static readonly Dictionary<string, Bitmap> Immagini = new();

    /// <summary>Immagine del tema Classico, caricata una volta sola.</summary>
    public static Bitmap Immagine(string nome)
    {
        if (!Immagini.TryGetValue(nome, out var b))
            Immagini[nome] = b = new Bitmap(AssetLoader.Open(new Uri($"avares://Forgia/Risorse/classico/{nome}.png")));
        return b;
    }

    public override void Render(DrawingContext dc)
    {
        if (Nome is { Length: > 0 } n) Disegna(dc, n, new Rect(Bounds.Size), Fetta, Allunga);
    }

    public static void Disegna(DrawingContext dc, string nome, Rect dove, Thickness f, bool allunga = false)
    {
        if (dove.Width < 1 || dove.Height < 1) return;
        var img = Immagine(nome);
        int pw = img.PixelSize.Width, ph = img.PixelSize.Height;
        // DrawImage misura la sorgente in unità dell'immagine: con i DPI del file può non coincidere coi pixel
        double sx = img.Size.Width / pw, sy = img.Size.Height / ph;
        double kx = Math.Min(1, dove.Width / (f.Left + f.Right)), ky = Math.Min(1, dove.Height / (f.Top + f.Bottom));
        double[] x = { dove.X, dove.X + f.Left * kx, dove.Right - f.Right * kx, dove.Right }, y = { dove.Y, dove.Y + f.Top * ky, dove.Bottom - f.Bottom * ky, dove.Bottom };
        double[] u = { 0, f.Left * 2, pw - f.Right * 2, pw }, v = { 0, f.Top * 2, ph - f.Bottom * 2, ph };
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 3; c++)
            {
                if (r == 1 && c == 1 && !allunga) continue; // l'interno delle cornici è vuoto
                double w = x[c + 1] - x[c], h = y[r + 1] - y[r];
                if (w < 0.05 || h < 0.05) continue;
                double pu = u[c + 1] - u[c], pv = v[r + 1] - v[r];
                double passoX = c == 1 ? pu / 2 : w, passoY = r == 1 && !allunga ? pv / 2 : h;
                for (double yy = 0; yy < h - 0.01; yy += passoY)
                    for (double xx = 0; xx < w - 0.01; xx += passoX)
                    {
                        double lw = Math.Min(passoX, w - xx), lh = Math.Min(passoY, h - yy);
                        dc.DrawImage(img, new Rect(u[c] * sx, v[r] * sy, pu * lw / passoX * sx, pv * lh / passoY * sy), new Rect(x[c] + xx, y[r] + yy, lw, lh));
                    }
            }
    }
}
