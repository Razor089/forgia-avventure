using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Forgia.Mac;

/// <summary>I temi dell'editor (gli stessi dell'editor Windows).</summary>
public enum TemaInterfaccia { Classico, Standard, Studio, Neumorfico }

/// <summary>
/// Colori, font e "mattoncini" grafici del tema scelto. I pennelli del tema Fluent e i pulsanti
/// sono in Temi/&lt;tema&gt;.axaml; qui c'è quello che il codice disegna da sé (cornici, mappa…).
/// </summary>
public static class Tema
{
    public static TemaInterfaccia Attuale { get; private set; } = TemaInterfaccia.Classico;
    /// <summary>Cuoio e bronzo antico, con le immagini di Risorse/classico.</summary>
    public static bool Classico => Attuale == TemaInterfaccia.Classico;
    /// <summary>I due temi «di pergamena» (Classico e Standard), che condividono impaginazione e proporzioni.</summary>
    public static bool Pergamena => Attuale is TemaInterfaccia.Classico or TemaInterfaccia.Standard;
    public static bool Studio => Attuale == TemaInterfaccia.Studio;
    public static bool Neumorfico => Attuale == TemaInterfaccia.Neumorfico;

    public static TemaInterfaccia Leggi(string? testo) =>
        Enum.TryParse<TemaInterfaccia>(testo, ignoreCase: true, out var t) ? t : TemaInterfaccia.Classico;

    public static string Nome(TemaInterfaccia t) => t switch
    {
        TemaInterfaccia.Studio => "Studio (scuro, skeumorfico)",
        TemaInterfaccia.Neumorfico => "Neumorfico (chiaro, morbido)",
        TemaInterfaccia.Standard => "Standard (tomo del Master)",
        _ => "Classico (cuoio e bronzo antico)",
    };

    public static string Descrizione(TemaInterfaccia t) => t switch
    {
        TemaInterfaccia.Studio => "Plancia scura come uno strumento da studio: moduli in rilievo, display luminosi, accenti viola e arancio",
        TemaInterfaccia.Neumorfico => "Superfici chiare e morbide: i pannelli emergono dallo sfondo con ombre leggere, i campi sono incavati",
        TemaInterfaccia.Standard => "Cuoio rosso, ottone lucido, pergamena e oro: il tema storico di Forgia, più leggero e compatto",
        _ => "Cuoio scuro, cornici e targhe di bronzo antico, medaglioni in rilievo: il tema di serie di Forgia",
    };

    private static IBrush S(uint argb) => new SolidColorBrush(Color.FromUInt32(argb));

    private static LinearGradientBrush Gradiente(double x1, double y1, double x2, double y2, params (uint Colore, double Pos)[] stop)
    {
        var g = new LinearGradientBrush { StartPoint = new RelativePoint(x1, y1, RelativeUnit.Relative), EndPoint = new RelativePoint(x2, y2, RelativeUnit.Relative) };
        foreach (var (c, p) in stop) g.GradientStops.Add(new GradientStop(Color.FromUInt32(c), p));
        return g;
    }

    private static LinearGradientBrush Verticale(params (uint Colore, double Pos)[] stop) => Gradiente(0, 0, 0, 1, stop);

    // ------------------------------------------------------------------
    //  Font
    // ------------------------------------------------------------------
    /// <summary>Codice e simboli sono uguali in tutti i temi.</summary>
    public static readonly FontFamily Codice = new("Menlo, Consolas, monospace");
    public static readonly FontFamily Simboli = new("Apple Symbols, Segoe UI Symbol, DejaVu Sans, sans-serif");
    public static FontFamily Titoli { get; private set; } = new("avares://Forgia/Risorse#Cinzel, Georgia, serif");
    public static FontFamily Testo { get; private set; } = new("Palatino, Palatino Linotype, Georgia, serif");

    // ------------------------------------------------------------------
    //  Pennelli usati dal codice (i nomi del tema classico restano, il significato è lo stesso)
    // ------------------------------------------------------------------
    /// <summary>Sfondo della finestra.</summary>
    public static IBrush TexCuoio => Risorsa("TexCuoio");
    /// <summary>Piano dei pannelli e delle finestre di dialogo.</summary>
    public static IBrush TexPergamena => Risorsa("TexPergamena");
    public static IBrush TexCuoioRosso => Risorsa("TexCuoioRosso");
    public static IBrush TexLegno => Risorsa("TexLegno");
    public static IBrush TexOttone => Risorsa("TexOttone");
    public static IBrush SmussoOro => Risorsa("SmussoOro");
    public static IBrush SmussoOroInverso => Risorsa("SmussoOroInverso");
    public static IBrush OmbraInterna => Risorsa("OmbraInterna");

    /// <summary>Testo sui pannelli.</summary>
    public static IBrush Inchiostro { get; private set; } = S(0xFF2B1D12);
    /// <summary>Testo sulle barre e sulle intestazioni scure.</summary>
    public static IBrush TestoChiaro { get; private set; } = S(0xFFEADBB8);
    /// <summary>Accento decorativo (frecce, uscite, filetti).</summary>
    public static IBrush Oro { get; private set; } = S(0xFFC9A24A);
    /// <summary>Accento forte: titoli delle sezioni, errori, selezione.</summary>
    public static IBrush Rosso { get; private set; } = S(0xFF8E1B1B);
    /// <summary>Note e spiegazioni sotto i campi.</summary>
    public static IBrush Nota { get; private set; } = S(0xFF7A5C3A);
    public static IBrush Tenue { get; private set; } = Brushes.Gray;
    public static IBrush Avviso { get; private set; } = S(0xFF8A5A00);
    /// <summary>Titoli dei gruppi della casella strumenti e delle sezioni delle proprietà.</summary>
    public static IBrush TitoloSezione { get; private set; } = S(0xFF8E1B1B);
    public static IBrush TitoloProprieta { get; private set; } = S(0xFF8E1B1B);
    public static IBrush TitoloProprietaOmbra { get; private set; } = S(0xC0FFFFF4);
    public static Color FregioFilo { get; private set; } = Color.FromUInt32(0xFFA07830);
    public static IBrush FregioBordo { get; private set; } = S(0xFF5C3E0E);
    public static IBrush CodiceFondo { get; private set; } = S(0xFF1E1E1E);
    public static IBrush CodiceTesto { get; private set; } = S(0xFFDCDCDC);
    public static IBrush TestoStato { get; private set; } = S(0xFFEADBB8);
    public static IBrush Conteggi { get; private set; } = S(0xFFF3DC8E);
    public static IBrush Divisore { get; private set; } = S(0x30000000);
    public static IBrush Selezione { get; private set; } = S(0xFF8E1B1B);

    // Mappa
    public static IBrush MappaSuggerimentoTesto { get; private set; } = S(0xA0EADBB8);
    public static IBrush MappaSuggerimentoFondo { get; private set; } = S(0xB0140A04);
    public static IBrush StanzaTitolo { get; private set; } = S(0xFFEADBB8);
    public static IBrush StanzaSimboli { get; private set; } = S(0xFFC9A24A);
    public static IBrush StanzaTesto { get; private set; } = S(0xFF2B1D12);
    public static IBrush StanzaBordoSelezione { get; private set; } = S(0xFF8E1B1B);
    public static IBrush UscitaLinea { get; private set; } = S(0xFFC9A24A);
    public static IBrush UscitaSelezione { get; private set; } = S(0xFF8E1B1B);
    public static IBrush EtichettaFondo { get; private set; } = S(0xFF2A1A0E);
    public static IBrush EtichettaPorta { get; private set; } = S(0xFF8E1B1B);
    public static IBrush EtichettaBordo { get; private set; } = S(0xFFC9A24A);
    public static IBrush EtichettaTesto { get; private set; } = S(0xFFEADBB8);
    public static IBrush GettoneSelezione { get; private set; } = Brushes.Gold;
    public static double StanzaRaggio { get; private set; } = 6;
    /// <summary>Riquadri (le risposte nell'editor dei dialoghi).</summary>
    public static IBrush Riquadro { get; private set; } = S(0xFFF3E6C4);
    public static IBrush RiquadroBordo { get; private set; } = S(0xFF9C7A44);
    /// <summary>Testo d'aiuto direttamente sullo sfondo della finestra.</summary>
    public static IBrush TestoSuFondo { get; private set; } = S(0xFFF3DC8E);

    public static IBrush Risorsa(string chiave) =>
        Application.Current?.TryGetResource(chiave, Application.Current.ActualThemeVariant, out var r) == true && r is IBrush b ? b : Brushes.Transparent;

    /// <summary>Sceglie il tema: va fatto prima di creare le finestre.</summary>
    public static void Applica(TemaInterfaccia tema)
    {
        Attuale = tema;
        switch (tema)
        {
            case TemaInterfaccia.Classico:
                Oro = S(0xFFC0925A); Rosso = S(0xFF7E2A14); TitoloSezione = S(0xFF7E2A14); TitoloProprieta = S(0xFF7E2A14); Selezione = S(0xFF7E2A14);
                FregioFilo = Color.FromUInt32(0xFF94693A); FregioBordo = S(0xFF3E2610); Conteggi = S(0xFFF0D29A); Divisore = S(0x00000000);
                StanzaSimboli = S(0xFFC0925A); StanzaBordoSelezione = S(0xFFE8741E); UscitaLinea = S(0xFFC0925A); UscitaSelezione = S(0xFFE8741E);
                EtichettaPorta = S(0xFF7E2A14); EtichettaBordo = S(0xFFC0925A); StanzaRaggio = 0;
                Riquadro = Verticale((0xFFF6EEDA, 0), (0xFFE4D2AC, 1)); RiquadroBordo = S(0xFF94693A); TestoSuFondo = S(0xFFF0D29A);
                break;
            case TemaInterfaccia.Studio:
                Titoli = new FontFamily("avares://Forgia/Risorse#Sora, Helvetica Neue, sans-serif");
                Testo = new FontFamily("avares://Forgia/Risorse#Inter, Helvetica Neue, sans-serif");
                Inchiostro = S(0xFFE6E8EF); TestoChiaro = S(0xFFE6E8EF); Oro = S(0xFF8B7BFF); Rosso = S(0xFFFF8C42);
                Nota = S(0xFF8990A3); Tenue = S(0xFF6E7487); Avviso = S(0xFFF2C24C);
                TitoloSezione = S(0xFFE6E8EF); TitoloProprieta = S(0xFFF4F5F9); TitoloProprietaOmbra = S(0x90000000);
                FregioFilo = Color.FromUInt32(0xFF4A4E5E); FregioBordo = S(0xFF5B4BE0);
                CodiceFondo = S(0xFF121318); CodiceTesto = S(0xFFD6D9E2); TestoStato = S(0xFFA5ABBB); Conteggi = S(0xFFB4AAFF);
                Divisore = S(0x00000000); Selezione = S(0xFF8B7BFF);
                MappaSuggerimentoTesto = S(0xFF9DA3B4); MappaSuggerimentoFondo = S(0xD00F1014);
                StanzaTitolo = S(0xFFF2F3F7); StanzaSimboli = S(0xFFFFB27A); StanzaTesto = S(0xFFC9CDD9); StanzaBordoSelezione = S(0xFF8B7BFF);
                UscitaLinea = S(0xE08B7BFF); UscitaSelezione = S(0xFFFF8C42);
                EtichettaFondo = S(0xFF1E2027); EtichettaPorta = Verticale((0xFFF58A44, 0), (0xFFD95E22, 1)); EtichettaBordo = S(0xFF4F5468); EtichettaTesto = S(0xFFDCDFE8);
                GettoneSelezione = Brushes.White; StanzaRaggio = 11;
                Riquadro = Verticale((0xFF363946, 0), (0xFF2E313B, 1)); RiquadroBordo = S(0xFF44485A); TestoSuFondo = S(0xFFB4AAFF);
                break;
            case TemaInterfaccia.Neumorfico:
                Titoli = new FontFamily("avares://Forgia/Risorse#Inter, Helvetica Neue, sans-serif");
                Testo = new FontFamily("avares://Forgia/Risorse#Inter, Helvetica Neue, sans-serif");
                Inchiostro = S(0xFF3D4759); TestoChiaro = S(0xFF3D4759); Oro = S(0xFF3B82F6); Rosso = S(0xFFE0564E);
                Nota = S(0xFF8A94A6); Tenue = S(0xFFA0A9B8); Avviso = S(0xFFC27C0E);
                TitoloSezione = S(0xFF4A5568); TitoloProprieta = S(0xFF2F3A4D); TitoloProprietaOmbra = S(0xFFFFFFFF);
                FregioFilo = Color.FromUInt32(0xFFC5CEDB); FregioBordo = S(0xFFFFFFFF);
                CodiceFondo = S(0xFFDCE2EA); CodiceTesto = S(0xFF2F3A4D); TestoStato = S(0xFF6F7A8E); Conteggi = S(0xFF3B82F6);
                Divisore = S(0x00000000); Selezione = S(0xFF3B82F6);
                MappaSuggerimentoTesto = S(0xFF6F7A8E); MappaSuggerimentoFondo = S(0xE0EEF2F7);
                StanzaTitolo = S(0xFF2F3A4D); StanzaSimboli = S(0xFF3B82F6); StanzaTesto = S(0xFF5E697D); StanzaBordoSelezione = S(0xFF3B82F6);
                UscitaLinea = S(0xFFA9B6C9); UscitaSelezione = S(0xFF3B82F6);
                EtichettaFondo = S(0xFFEEF2F7); EtichettaPorta = Gradiente(0, 0, 1, 1, (0xFFFF9A6E, 0), (0xFFEE6A50, 1)); EtichettaBordo = S(0xFFC9D2DF); EtichettaTesto = S(0xFF4A5568);
                GettoneSelezione = S(0xFF2F3A4D); StanzaRaggio = 15;
                Riquadro = Gradiente(0, 0, 1, 1, (0xFFE9EDF3, 0), (0xFFDFE4EC, 1)); RiquadroBordo = S(0xFFFFFFFF); TestoSuFondo = S(0xFF6F7A8E);
                break;
        }
    }

    // ------------------------------------------------------------------
    //  Mattoncini: cornici dei pannelli, intestazioni, barre
    // ------------------------------------------------------------------

    /// <summary>Cornice di un pannello: oro e pergamena, modulo scuro in rilievo o superficie morbida.</summary>
    public static Control Cornice(Control contenuto)
    {
        if (Studio)
        {
            var interno = new Panel();
            interno.Children.Add(new Border { CornerRadius = new CornerRadius(14, 14, 0, 0), Height = 40, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top, Background = Verticale((0x14FFFFFF, 0), (0x00FFFFFF, 1)), IsHitTestVisible = false });
            contenuto.Margin = new Thickness(8, 2, 8, 9);
            interno.Children.Add(contenuto);
            return new Border
            {
                Margin = new Thickness(5), CornerRadius = new CornerRadius(15), Background = TexPergamena, BorderBrush = SmussoOro, BorderThickness = new Thickness(1),
                BoxShadow = BoxShadows.Parse("0 6 18 0 #70000000, inset 0 1 0 0 #18FFFFFF"), Child = interno,
            };
        }
        if (Neumorfico)
        {
            contenuto.Margin = new Thickness(10, 4, 10, 12);
            return new Border
            {
                Margin = new Thickness(9), CornerRadius = new CornerRadius(22), Background = Risorsa("Rilievo"), BorderBrush = SmussoOro, BorderThickness = new Thickness(1),
                BoxShadow = BoxShadows.Parse("8 8 18 0 #8CA3B1C6, -8 -8 18 0 #FFFFFFFF"), Child = contenuto,
            };
        }
        if (Classico)
        {
            contenuto.Margin = new Thickness(15);
            return new Panel
            {
                Children =
                {
                    new Border { Margin = new Thickness(14), Background = TexPergamena },
                    new CorniceImmagine { Nome = "cornice", Fetta = new Thickness(50) },
                    contenuto,
                    new CorniceImmagine { Nome = "angoli", Fetta = new Thickness(50) },
                },
            };
        }
        var pannello = new Panel();
        pannello.Children.Add(contenuto);
        pannello.Children.Add(new Border { Height = 6, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top, Background = OmbraInterna, IsHitTestVisible = false });
        var pergamena = new Border { CornerRadius = new CornerRadius(2), BorderBrush = S(0xAA3A2410), BorderThickness = new Thickness(1), Background = TexPergamena, ClipToBounds = true, Child = pannello };
        var smusso2 = new Border { CornerRadius = new CornerRadius(3), BorderBrush = SmussoOroInverso, BorderThickness = new Thickness(1), Child = pergamena };
        var smusso = new Border { CornerRadius = new CornerRadius(4), BorderBrush = SmussoOro, BorderThickness = new Thickness(2), Child = smusso2 };
        var bordo = new Border { CornerRadius = new CornerRadius(5), BorderBrush = S(0xFF1A0F06), BorderThickness = new Thickness(1), Child = smusso };
        var tutto = new Panel { Margin = new Thickness(3) };
        tutto.Children.Add(new Border { CornerRadius = new CornerRadius(5), Background = S(0x40000000), Margin = new Thickness(2, 3, -2, -3) });
        tutto.Children.Add(bordo);
        return tutto;
    }

    /// <summary>Intestazione di un pannello con il titolo.</summary>
    public static Control Intestazione(TextBlock titolo)
    {
        titolo.FontFamily = Titoli; titolo.FontWeight = FontWeight.Bold;
        titolo.TextTrimming = TextTrimming.CharacterEllipsis;
        titolo.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        if (!Pergamena)
        {
            // titolo maiuscolo, spia (Studio) o pomello scavato (Neumorfico) a destra
            titolo.FontSize = Studio ? 13 : 12.5;
            titolo.Foreground = Studio ? S(0xFFEFF0F5) : S(0xFF56627A);
            void Maiuscolo() { var t = titolo.Text; if (t != null && t != t.ToUpperInvariant()) titolo.Text = t.ToUpperInvariant(); }
            Maiuscolo();
            titolo.PropertyChanged += (_, e) => { if (e.Property == TextBlock.TextProperty) Maiuscolo(); };
            var dp = new DockPanel { Margin = Studio ? new Thickness(8, 9, 8, 8) : new Thickness(8, 10, 6, 9) };
            Control spia = Studio
                ? new Border { Width = 7, Height = 7, CornerRadius = new CornerRadius(4), Background = S(0xFF8B7BFF), BoxShadow = BoxShadows.Parse("0 0 8 1 #B08B7BFF"), Margin = new Thickness(8, 0, 3, 0) }
                : new Border
                {
                    Width = 18, Height = 18, CornerRadius = new CornerRadius(9), Background = Risorsa("Scavo"), BorderBrush = SmussoOroInverso, BorderThickness = new Thickness(1),
                    Child = new Border { Width = 6, Height = 6, CornerRadius = new CornerRadius(3), Background = Risorsa("Accento") },
                };
            DockPanel.SetDock(spia, Dock.Right);
            spia.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
            dp.Children.Add(spia);
            dp.Children.Add(titolo);
            if (Neumorfico) return dp;
            var pannello = new Panel();
            pannello.Children.Add(dp);
            pannello.Children.Add(new Border { Height = 1, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom, Background = S(0xFF15171C), Margin = new Thickness(2, 0, 2, 1) });
            pannello.Children.Add(new Border { Height = 1, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom, Background = S(0x12FFFFFF), Margin = new Thickness(2, 0) });
            return pannello;
        }
        titolo.FontSize = Classico ? 13 : 13.5;
        titolo.Foreground = Classico ? Risorsa("TestoOro") : Verticale((0xFFFFF1B8, 0), (0xFFE6C063, 0.5), (0xFFB98A2E, 1));
        var ombra = new TextBlock
        {
            FontFamily = Titoli, FontWeight = FontWeight.Bold, FontSize = titolo.FontSize, Foreground = S(0xC0000000),
            Margin = new Thickness(1, 1.5, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis,
        };
        ombra.Bind(TextBlock.TextProperty, titolo.GetObservable(TextBlock.TextProperty));
        var testi = new Panel { Margin = Classico ? new Thickness(19, 6, 19, 7) : new Thickness(10, 5, 10, 6) };
        testi.Children.Add(ombra); testi.Children.Add(titolo);
        if (Classico)
        {
            // fascia di cuoio, targa di bronzo a cavallo della cornice, tralci che si vedono nei pannelli larghi
            Image Tralcio(string nome, bool sinistra) => new()
            {
                Source = CorniceImmagine.Immagine(nome), Width = 84, Height = 28, IsHitTestVisible = false, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
                HorizontalAlignment = sinistra ? Avalonia.Layout.HorizontalAlignment.Left : Avalonia.Layout.HorizontalAlignment.Right,
                Margin = sinistra ? new Thickness(20, -2, -100, 0) : new Thickness(-100, -2, 20, 0),
            };
            testi.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
            return new Panel
            {
                Children =
                {
                    new Border { Background = TexCuoio }, new Border { Background = OmbraInterna },
                    Tralcio("filigrana_sx", true), Tralcio("filigrana_dx", false),
                    new Border { Height = 2, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom, Background = SmussoOro },
                    new Panel
                    {
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, Margin = new Thickness(3, -7, 3, 3), MinWidth = 150,
                        Children = { new CorniceImmagine { Nome = "targa", Fetta = new Thickness(18, 11), Allunga = true }, testi },
                    },
                },
            };
        }
        var p = new Panel();
        p.Children.Add(new Border { Background = TexCuoioRosso, BorderBrush = S(0xFF2A0606), BorderThickness = new Thickness(0, 0, 0, 1) });
        p.Children.Add(new Border { Background = Verticale((0x40FFFFFF, 0), (0x10FFFFFF, 0.48), (0x00000000, 0.52), (0x50000000, 1)) });
        p.Children.Add(Impuntura(new Thickness(3), 0xB0E8C87A));
        p.Children.Add(new Border { Height = 2, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom, Background = SmussoOro });
        p.Children.Add(testi);
        return p;
    }

    /// <summary>Cucitura tratteggiata (tema Standard).</summary>
    public static Control Impuntura(Thickness margine, uint colore) => new Avalonia.Controls.Shapes.Rectangle
    {
        Margin = margine, Stroke = S(colore), StrokeThickness = 1,
        StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 3, 2 }, RadiusX = 2, RadiusY = 2, IsHitTestVisible = false,
    };

    /// <summary>Fondo di una barra (strumenti in alto, stato in basso).</summary>
    public static Control Barra(IBrush texture, Control contenuto, bool filoSopra, Thickness padding)
    {
        var p = new Panel();
        if (Studio)
        {
            p.Children.Add(new Border
            {
                Background = filoSopra ? S(0xFF17191E) : Verticale((0xFF2F323C, 0), (0xFF262830, 1)),
                BorderBrush = filoSopra ? S(0xFF0C0D10) : S(0xFF111216), BorderThickness = filoSopra ? new Thickness(0, 1, 0, 0) : new Thickness(0, 0, 0, 1),
                BoxShadow = filoSopra ? default : BoxShadows.Parse("0 3 8 0 #50000000"),
            });
            contenuto.Margin = filoSopra ? new Thickness(12, 6, 14, 6) : new Thickness(8, 7, 8, 8);
        }
        else if (Neumorfico)
        {
            p.Children.Add(new Border { Background = Risorsa("Base") });
            if (filoSopra) p.Children.Add(new Border { Height = 2, Margin = new Thickness(12, 0), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top, BorderBrush = S(0xFFCFD7E2), BorderThickness = new Thickness(0, 1, 0, 0), Background = S(0xFFFFFFFF) });
            contenuto.Margin = filoSopra ? new Thickness(16, 7, 18, 7) : new Thickness(12, 8, 12, 6);
        }
        else if (Classico)
        {
            p.Children.Add(new Border { Background = TexCuoio });
            p.Children.Add(new Border { Height = 10, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top, Background = Risorsa("ProfiloSopra") });
            if (!filoSopra)
            {
                p.Children.Add(new Border { Height = 10, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom, Background = Risorsa("ProfiloSotto") });
                contenuto.SetValue(Avalonia.Controls.Documents.TextElement.FontFamilyProperty, Titoli); // pulsanti in Cinzel
            }
            contenuto.Margin = filoSopra ? new Thickness(14, 12, 14, 6) : new Thickness(8, 12);
        }
        else
        {
            p.Children.Add(new Border { Background = texture });
            p.Children.Add(new Border { Background = Verticale((0x40FFE0B0, 0), (0x00000000, 0.35), (0x60000000, 1)) });
            p.Children.Add(new Border { Height = 2, VerticalAlignment = filoSopra ? Avalonia.Layout.VerticalAlignment.Top : Avalonia.Layout.VerticalAlignment.Bottom, Background = SmussoOro });
            contenuto.Margin = padding;
        }
        p.Children.Add(contenuto);
        return p;
    }

    /// <summary>Spia accanto al messaggio della barra di stato (non nei temi di pergamena).</summary>
    public static Control? SpiaStato() => Pergamena ? null : new Border
    {
        Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Margin = new Thickness(0, 0, 9, 0), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
        Background = Studio ? S(0xFF35E07E) : Risorsa("Accento"),
        BoxShadow = Studio ? BoxShadows.Parse("0 0 6 1 #9035E07E") : BoxShadows.Parse("1 1 2 0 #A3B1C6, -1 -1 2 0 #FFFFFF"),
    };

    /// <summary>Titolo di un gruppo della casella degli strumenti, con il medaglione nel tema Classico.</summary>
    public static Control TestataGruppo(string titolo)
    {
        var testo = new TextBlock { Text = titolo, FontFamily = Titoli, FontWeight = FontWeight.Bold, Foreground = TitoloSezione, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
        var nome = "medaglione_" + Forgia.Core.Editor.Operazioni.Medaglione(titolo).ToLowerInvariant();
        if (!Classico || !Avalonia.Platform.AssetLoader.Exists(new Uri($"avares://Forgia/Risorse/classico/{nome}.png"))) return testo;
        return new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Children = { new Image { Source = CorniceImmagine.Immagine(nome), Width = 40, Height = 40, Margin = new Thickness(-5, -5, 8, -6) }, testo },
        };
    }

    /// <summary>Menu principale.</summary>
    public static IBrush SfondoMenu => Studio ? S(0xFF1B1D23) : Neumorfico ? Risorsa("Base") : Classico ? TexCuoio : TexOttone;
    public static IBrush TestoMenu => Studio ? S(0xFFB9BECB) : Neumorfico ? S(0xFF56627A) : Classico ? S(0xFFF0D29A) : Inchiostro;
    public static IBrush BordoMenu => Studio ? S(0xFF0F1014) : Neumorfico ? Brushes.Transparent : Classico ? Brushes.Transparent : S(0xFF5C3E0E);
}
