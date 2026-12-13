using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Forgia.App;

/// <summary>
/// Cornice disegnata da un'immagine in nove parti (tema Classico): gli angoli restano della loro misura, i lati si ripetono.
/// Le immagini hanno due pixel per unità (scripts/tema-classico) e non passano mai per effetti shader.
/// </summary>
public sealed class CorniceImmagine : FrameworkElement
{
    public static readonly DependencyProperty ImmagineProperty = DependencyProperty.Register(nameof(Immagine), typeof(BitmapSource), typeof(CorniceImmagine),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    /// <summary>Spessore dei bordi da ritagliare, in unità dell'interfaccia.</summary>
    public static readonly DependencyProperty FettaProperty = DependencyProperty.Register(nameof(Fetta), typeof(Thickness), typeof(CorniceImmagine),
        new FrameworkPropertyMetadata(new Thickness(16), FrameworkPropertyMetadataOptions.AffectsRender));
    /// <summary>Di serie i lati verticali si ripetono; con True si allungano (targhe e pulsanti).</summary>
    public static readonly DependencyProperty AllungaProperty = DependencyProperty.Register(nameof(Allunga), typeof(bool), typeof(CorniceImmagine),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    public BitmapSource? Immagine { get => (BitmapSource?)GetValue(ImmagineProperty); set => SetValue(ImmagineProperty, value); }
    public Thickness Fetta { get => (Thickness)GetValue(FettaProperty); set => SetValue(FettaProperty, value); }
    public bool Allunga { get => (bool)GetValue(AllungaProperty); set => SetValue(AllungaProperty, value); }

    private static readonly Dictionary<(BitmapSource, Int32Rect), BitmapSource> Ritagli = new();

    public CorniceImmagine() => IsHitTestVisible = false;

    protected override void OnRender(DrawingContext dc)
    {
        if (Immagine is not { } img || ActualWidth < 1 || ActualHeight < 1) return;
        var f = Fetta;
        // se l'elemento è più piccolo dei suoi angoli, gli angoli si stringono
        double kx = Math.Min(1, ActualWidth / (f.Left + f.Right)), ky = Math.Min(1, ActualHeight / (f.Top + f.Bottom));
        double[] x = { 0, f.Left * kx, ActualWidth - f.Right * kx, ActualWidth }, y = { 0, f.Top * ky, ActualHeight - f.Bottom * ky, ActualHeight };
        int[] u = { 0, (int)(f.Left * 2), img.PixelWidth - (int)(f.Right * 2), img.PixelWidth }, v = { 0, (int)(f.Top * 2), img.PixelHeight - (int)(f.Bottom * 2), img.PixelHeight };
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 3; c++)
            {
                if (r == 1 && c == 1 && !Allunga) continue; // l'interno delle cornici è vuoto
                double w = x[c + 1] - x[c], h = y[r + 1] - y[r];
                var da = new Int32Rect(u[c], v[r], u[c + 1] - u[c], v[r + 1] - v[r]);
                if (w < 0.05 || h < 0.05 || da.Width <= 0 || da.Height <= 0) continue;
                var zona = new Rect(x[c], y[r], w, h);
                if (!Ritagli.TryGetValue((img, da), out var pezzo)) { pezzo = new CroppedBitmap(img, da); pezzo.Freeze(); Ritagli[(img, da)] = pezzo; }
                if (c != 1 && (r != 1 || Allunga)) { dc.DrawImage(pezzo, zona); continue; }
                var b = new ImageBrush(pezzo)
                {
                    TileMode = TileMode.Tile, ViewportUnits = BrushMappingMode.Absolute, Stretch = Stretch.Fill,
                    Viewport = new Rect(zona.X, zona.Y, c == 1 ? da.Width / 2.0 : w, r == 1 && !Allunga ? da.Height / 2.0 : h),
                };
                b.Freeze();
                dc.DrawRectangle(b, null, zona);
            }
    }
}
