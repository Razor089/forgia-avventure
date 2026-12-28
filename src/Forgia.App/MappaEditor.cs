using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Catalogo;
using Forgia.Core.Modello;
using Linea = System.Windows.Shapes.Line;

namespace Forgia.App;

/// <summary>
/// La mappa al centro dell'editor: un blocco per stanza, linee per le uscite.
/// Trascina i blocchi per spostarli, trascina ⊕ su un'altra stanza per collegarle,
/// rotella per lo zoom, trascina lo sfondo per spostare la vista.
/// </summary>
public sealed class MappaEditor : Grid
{
    public const string FormatoTrascinamento = "ForgiaElemento";
    private const double LarghezzaStanza = 210;

    private readonly Documento _doc;
    private readonly Azioni _azioni;
    private readonly Canvas _mondo = new();
    private readonly ScaleTransform _scala = new(1, 1);
    private readonly TranslateTransform _sposta = new(0, 0);
    private readonly Dictionary<string, Border> _blocchi = new();
    private readonly Dictionary<string, List<UIElement>> _linee = new();
    private readonly TextBlock _suggerimento;

    // Stato delle interazioni col mouse
    private Stanza? _trascinata;
    private Point _inizioMouse, _inizioStanza;
    private bool _spostata;
    private bool _panoramica;
    private Point _inizioPan;
    private Stanza? _collegaDa;
    private Linea? _lineaTemp;
    private bool _ricostruzionePianificata;

    public MappaEditor(Documento doc, Azioni azioni)
    {
        _doc = doc;
        _azioni = azioni;
        ClipToBounds = true;
        Focusable = true;
        AllowDrop = true;
        Background = (Brush)FindResource("MappaSfondo");
        Children.Add(new System.Windows.Shapes.Rectangle { Fill = (Brush)FindResource("MappaVignetta"), IsHitTestVisible = false });

        var gruppo = new TransformGroup();
        gruppo.Children.Add(_scala);
        gruppo.Children.Add(_sposta);
        _mondo.RenderTransform = gruppo;
        Children.Add(_mondo);

        _suggerimento = new TextBlock
        {
            Text = "Tasto destro: nuova stanza e menu  ·  Trascina ⊕ su un'altra stanza per collegarle  ·  Rotella: zoom  ·  Trascina lo sfondo per spostarti",
            Foreground = (Brush)FindResource("MappaSuggerimentoTesto"),
            FontFamily = (FontFamily)FindResource("FontMappaTesto"),
            TextWrapping = TextWrapping.Wrap,
        };
        Children.Add(new Border
        {
            Child = _suggerimento, Background = (Brush)FindResource("MappaSuggerimentoFondo"), CornerRadius = (CornerRadius)FindResource("MappaSuggerimentoRaggio"),
            Padding = new Thickness(8, 3, 8, 4), Margin = new Thickness(8, 0, 8, 8),
            VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Left, IsHitTestVisible = false,
        });

        MouseLeftButtonDown += SfondoGiu;
        MouseMove += MouseSposta;
        MouseLeftButtonUp += MouseSu;
        MouseWheel += Rotella;
        MouseRightButtonUp += SfondoMenu;
        Drop += RilascioSfondo;
        DragOver += (_, e) => { e.Effects = e.Data.GetDataPresent(FormatoTrascinamento) ? DragDropEffects.Copy : DragDropEffects.None; e.Handled = true; };

        _doc.SelezioneCambiata += AggiornaSelezione;
        Loaded += (_, _) => { Ricostruisci(); Centra(); };
    }

    // ==================================================================
    //  Costruzione della scena
    // ==================================================================

    public void PianificaRicostruzione()
    {
        if (_ricostruzionePianificata) return;
        _ricostruzionePianificata = true;
        Dispatcher.BeginInvoke(() =>
        {
            _ricostruzionePianificata = false;
            if (_trascinata != null || _collegaDa != null) { PianificaRicostruzione(); return; }
            Ricostruisci();
        }, System.Windows.Threading.DispatcherPriority.Background);
    }

    public void Ricostruisci()
    {
        _mondo.Children.Clear();
        _blocchi.Clear();
        _linee.Clear();
        var a = _doc.Avventura;
        foreach (var s in a.Stanze)
        {
            var b = CreaBlocco(s, a);
            Canvas.SetLeft(b, s.X);
            Canvas.SetTop(b, s.Y);
            Panel.SetZIndex(b, LivelloStanza);
            _mondo.Children.Add(Ombra(b));
            _mondo.Children.Add(b);
            _blocchi[s.Id] = b;
        }
        _mondo.UpdateLayout();
        foreach (var c in a.Collegamenti) DisegnaCollegamento(c);
        AggiornaSelezione();
    }

    private const int LivelloStanza = 10, LivelloDavanti = 30;

    private Border CreaBlocco(Stanza s, Avventura a)
    {
        var titolo = new TextBlock
        {
            Text = s.Nome, FontFamily = (FontFamily)FindResource("FontMappa"), FontWeight = FontWeights.Bold, FontSize = 14,
            Foreground = (Brush)FindResource("StanzaTitolo"), TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var freccia = new TextBlock
        {
            Text = s.Espansa ? "▾" : "▸", Foreground = (Brush)FindResource("StanzaSimboli"), FontSize = 14, Margin = new Thickness(0, 0, 6, 0),
            Cursor = Cursors.Hand, ToolTip = "Mostra/nascondi il contenuto", VerticalAlignment = VerticalAlignment.Center,
        };
        freccia.MouseLeftButtonDown += (_, e) => { s.Espansa = !s.Espansa; e.Handled = true; Ricostruisci(); };

        var porta = new TextBlock
        {
            Text = "⊕", Foreground = (Brush)FindResource("StanzaSimboli"), FontSize = 16, Margin = new Thickness(6, -2, 0, 0),
            Cursor = Cursors.Cross, ToolTip = "Trascina su un'altra stanza per creare un'uscita", VerticalAlignment = VerticalAlignment.Center,
        };
        porta.MouseLeftButtonDown += (_, e) => { IniziaCollegamento(s, e); e.Handled = true; };

        var distintivi = new List<string>();
        if (a.StanzaInizialeId == s.Id) distintivi.Add("★");
        if (s.Sicura) distintivi.Add("⛺");
        if (s.Buia) distintivi.Add("☾");
        if (a.Vittoria.Tipo == TipoVittoria.RaggiungereStanza && a.Vittoria.BersaglioId == s.Id) distintivi.Add("♛");
        var legenda = "★ stanza iniziale  ⛺ luogo sicuro  ☾ buia  ♛ obiettivo  ⚔ grado sfida delle creature";
        var sfida = a.Classica ? null : SfidaStanza.Di(s, a);
        if (sfida != null) { distintivi.Add(sfida.Distintivo); legenda = sfida.Dettaglio(a.LivelloIniziale) + "\n\n" + legenda; }
        var icone = new TextBlock
        {
            Text = string.Join(" ", distintivi), Foreground = (Brush)FindResource("StanzaSimboli"), FontSize = 13, VerticalAlignment = VerticalAlignment.Center,
            ToolTip = legenda,
        };

        var intestazione = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(freccia, Dock.Left);
        DockPanel.SetDock(porta, Dock.Right);
        DockPanel.SetDock(icone, Dock.Right);
        intestazione.Children.Add(freccia);
        intestazione.Children.Add(porta);
        intestazione.Children.Add(icone);
        intestazione.Children.Add(titolo);

        var corpo = new StackPanel();
        corpo.Children.Add(new Border { Style = (Style)FindResource("IntestazioneStanza"), Child = intestazione });

        var contenuto = new StackPanel { Margin = new Thickness(8, 4, 8, 6) };
        if (s.Espansa)
        {
            if (!string.IsNullOrWhiteSpace(s.Descrizione))
                contenuto.Children.Add(new TextBlock
                {
                    Text = s.Descrizione, TextWrapping = TextWrapping.Wrap, FontStyle = FontStyles.Italic, FontSize = 11.5,
                    Foreground = (Brush)FindResource("StanzaTesto"), MaxHeight = 64, TextTrimming = TextTrimming.WordEllipsis,
                    FontFamily = (FontFamily)FindResource("FontMappaTesto"), Margin = new Thickness(0, 0, 0, 4),
                });
            foreach (var e in s.Contenuto) AggiungiGettone(contenuto, e, 0);
            if (s.Contenuto.Count == 0)
                contenuto.Children.Add(new TextBlock { Text = "Vuota: tasto destro → Aggiungi", FontSize = 11, Foreground = (Brush)FindResource("TestoTenue"), FontStyle = FontStyles.Italic });
        }
        else
        {
            var riepilogo = string.Join("   ", s.Contenuto.SelectMany(e => e.ConDiscendenti())
                .GroupBy(Icone.Simbolo).Select(g => g.Count() > 1 ? $"{g.Key}{g.Count()}" : g.Key));
            contenuto.Children.Add(new TextBlock
            {
                Text = riepilogo.Length > 0 ? riepilogo : " ", FontSize = 13, Foreground = (Brush)FindResource("StanzaTesto"),
                ToolTip = string.Join("\n", s.Contenuto.SelectMany(e => e.ConDiscendenti()).Select(e => $"{Icone.Simbolo(e)} {e.Nome}")),
            });
        }
        corpo.Children.Add(contenuto);

        var blocco = new Border
        {
            Width = LarghezzaStanza, Background = (Brush)FindResource("StanzaFondo"), BorderBrush = (Brush)FindResource("StanzaBordo"),
            BorderThickness = new Thickness(2), CornerRadius = (CornerRadius)FindResource("StanzaRaggio"), Child = corpo, AllowDrop = true, Tag = s,
            ToolTip = (string.IsNullOrWhiteSpace(s.Descrizione) ? s.Nome : $"{s.Nome}\n\n{s.Descrizione}")
                      + (sfida != null ? "\n\n" + sfida.Dettaglio(a.LivelloIniziale) : ""),
        };
        ToolTipService.SetInitialShowDelay(blocco, 900);
        blocco.MouseLeftButtonDown += (_, e) => BloccoGiu(s, e);
        // le stanze espanse possono coprirsi: quella sotto il mouse viene davanti
        blocco.MouseEnter += (_, _) => Panel.SetZIndex(blocco, LivelloDavanti);
        blocco.MouseLeave += (_, _) => Panel.SetZIndex(blocco, _doc.Selezione == s ? LivelloDavanti : LivelloStanza);
        blocco.MouseRightButtonUp += (_, e) => { _doc.Selezione = s; MenuStanza(s).IsOpen = true; e.Handled = true; };
        blocco.Drop += (_, e) => { RilascioSu(s, e); e.Handled = true; };
        return blocco;
    }

    private void AggiungiGettone(Panel pannello, Entita e, int livello)
    {
        var testo = $"{Icone.Simbolo(e)}  {Gemelli.NomeMostrato(_doc.Avventura, e)}";
        if (e is Mostro m && m.Comportamento != Comportamento.Ostile) testo += m.Comportamento switch
        {
            Comportamento.Guardingo => "  (guardingo)", Comportamento.Dormiente => "  (dormiente)", _ => "  (pacifico)"
        };
        if (e is Trappola t) testo += $"  ({t.Direzione.Nome()})";
        if (e is Oggetto { Tipo: TipoOggetto.Monete } mo) testo += $"  ({mo.Valore} mo)";
        var a = _doc.Avventura;
        if (a.Vittoria.BersaglioId == e.Id && a.Vittoria.Tipo != TipoVittoria.RaggiungereStanza) testo += "  ♛";

        var gettone = new Border
        {
            Background = Icone.Colore(e), CornerRadius = new CornerRadius(3), Padding = new Thickness(6, 2, 6, 2),
            Margin = new Thickness(livello * 14, 2, 0, 0), Cursor = Cursors.Hand, Tag = e, BorderThickness = new Thickness(1.5),
            Child = ConSimbolo(testo, Brushes.White, 12),
            ToolTip = $"{testo.Trim()}\n{Icone.NomeTipo(e)} · clic per modificarlo, tasto destro per il menu",
        };
        gettone.MouseLeftButtonDown += (_, ev) => { _doc.Selezione = e; ev.Handled = true; };
        gettone.MouseRightButtonUp += (_, ev) => { _doc.Selezione = e; MenuEntita(e).IsOpen = true; ev.Handled = true; };
        if (e is Mostro or Oggetto { Tipo: TipoOggetto.Forziere })
        {
            gettone.AllowDrop = true;
            gettone.Drop += (_, ev) => { RilascioSu(e, ev); ev.Handled = true; };
        }
        pannello.Children.Add(gettone);
        foreach (var f in e.Figli()) AggiungiGettone(pannello, f, livello + 1);
    }

    /// <summary>Testo il cui primo carattere è un simbolo (☠ ⚔ …): il simbolo usa Segoe UI Symbol, il resto il font del tema.</summary>
    public static TextBlock ConSimbolo(string testo, Brush colore, double dimensione)
    {
        var tb = new TextBlock { Foreground = colore, FontSize = dimensione, TextTrimming = TextTrimming.CharacterEllipsis };
        int i = testo.IndexOf(' ');
        if (i > 0 && i <= 2)
        {
            tb.Inlines.Add(new System.Windows.Documents.Run(testo[..i]) { FontFamily = new FontFamily("Segoe UI Symbol") });
            tb.Inlines.Add(new System.Windows.Documents.Run(testo[i..]));
        }
        else tb.Text = testo;
        return tb;
    }

    private void DisegnaCollegamento(Collegamento c)
    {
        if (!_blocchi.TryGetValue(c.DaStanzaId, out var ba) || !_blocchi.TryGetValue(c.AStanzaId, out var bb)) return;
        var elementi = new List<UIElement>();
        var (p1, p2) = Estremi(ba, bb);

        var oro = (Brush)FindResource("UscitaLinea");
        var linea = new Linea
        {
            X1 = p1.X, Y1 = p1.Y, X2 = p2.X, Y2 = p2.Y, Stroke = oro, StrokeThickness = 2.5,
            StrokeDashArray = c.SoloAndata ? new DoubleCollection { 4, 3 } : null, IsHitTestVisible = false,
        };
        var presa = new Linea { X1 = p1.X, Y1 = p1.Y, X2 = p2.X, Y2 = p2.Y, Stroke = Brushes.Transparent, StrokeThickness = 14, Cursor = Cursors.Hand, Tag = c, ToolTip = DescriviUscita(c) };
        presa.MouseLeftButtonDown += (_, e) => { _doc.Selezione = c; e.Handled = true; };
        presa.MouseRightButtonUp += (_, e) => { _doc.Selezione = c; MenuCollegamento(c).IsOpen = true; e.Handled = true; };
        elementi.Add(linea);
        elementi.Add(presa);

        // Etichette: vicino a ciascuna stanza la direzione con cui se ne esce
        elementi.Add(Etichetta(c, Punto(p1, p2, 0.22), c.Direzione.Nome()));
        if (!c.SoloAndata) elementi.Add(Etichetta(c, Punto(p1, p2, 0.78), c.Direzione.Opposta().Nome()));
        else elementi.Add(Etichetta(c, Punto(p1, p2, 0.85), "▶"));
        if (c.Porta != null)
            elementi.Add(Etichetta(c, Punto(p1, p2, 0.5), (c.Porta.ChiusaAChiave ? "🔒 " : "🚪 ") + c.Porta.Nome, porta: true));

        foreach (var el in elementi) { Panel.SetZIndex(el, el is Linea ? 1 : 20); _mondo.Children.Add(el); }
        _linee[c.Id] = elementi;
    }

    private Border Etichetta(Collegamento c, Point p, string testo, bool porta = false)
    {
        var b = new Border
        {
            Background = porta ? (Brush)FindResource("EtichettaPortaFondo") : (Brush)FindResource("EtichettaUscitaFondo"),
            BorderBrush = (Brush)FindResource("EtichettaUscitaBordo"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8),
            Padding = new Thickness(6, 0, 6, 1), Cursor = Cursors.Hand, Tag = c, ToolTip = DescriviUscita(c),
            Child = new TextBlock { Text = testo, Foreground = (Brush)FindResource("EtichettaUscitaTesto"), FontSize = 11 },
        };
        b.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Canvas.SetLeft(b, p.X - b.DesiredSize.Width / 2);
        Canvas.SetTop(b, p.Y - b.DesiredSize.Height / 2);
        b.MouseLeftButtonDown += (_, e) => { _doc.Selezione = c; e.Handled = true; };
        b.MouseRightButtonUp += (_, e) => { _doc.Selezione = c; MenuCollegamento(c).IsOpen = true; e.Handled = true; };
        return b;
    }

    private string DescriviUscita(Collegamento c)
    {
        var a = _doc.Avventura;
        var da = a.TrovaStanza(c.DaStanzaId)?.Nome; var verso = a.TrovaStanza(c.AStanzaId)?.Nome;
        var t = c.SoloAndata ? $"Da «{da}» verso {c.Direzione.Nome()} si va in «{verso}» (solo andata)"
                             : $"«{da}» ({c.Direzione.Nome()}) ⇄ «{verso}» ({c.Direzione.Opposta().Nome()})";
        if (c.Porta != null) t += $"\nPorta: {c.Porta.Nome}{(c.Porta.ChiusaAChiave ? " (chiusa a chiave)" : "")}";
        return t + "\nClic per modificarla, tasto destro per il menu";
    }

    private static Point Punto(Point a, Point b, double t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

    private static Rect Rettangolo(Border b)
    {
        double w = b.ActualWidth > 0 ? b.ActualWidth : LarghezzaStanza, h = b.ActualHeight > 0 ? b.ActualHeight : 60;
        return new Rect(Canvas.GetLeft(b), Canvas.GetTop(b), w, h);
    }

    /// <summary>Estremi della linea tra due blocchi, tagliata sul bordo di ciascuno.</summary>
    private static (Point, Point) Estremi(Border a, Border b)
    {
        var ra = Rettangolo(a); var rb = Rettangolo(b);
        var ca = new Point(ra.X + ra.Width / 2, ra.Y + ra.Height / 2);
        var cb = new Point(rb.X + rb.Width / 2, rb.Y + rb.Height / 2);
        return (Bordo(ra, ca, cb), Bordo(rb, cb, ca));
    }

    private static Point Bordo(Rect r, Point centro, Point verso)
    {
        double dx = verso.X - centro.X, dy = verso.Y - centro.Y;
        if (Math.Abs(dx) < 0.001 && Math.Abs(dy) < 0.001) return centro;
        double tx = Math.Abs(dx) > 0.001 ? (r.Width / 2) / Math.Abs(dx) : double.MaxValue;
        double ty = Math.Abs(dy) > 0.001 ? (r.Height / 2) / Math.Abs(dy) : double.MaxValue;
        double t = Math.Min(Math.Min(tx, ty), 1);
        return new Point(centro.X + dx * t, centro.Y + dy * t);
    }

    private void AggiornaLineeDi(Stanza s)
    {
        foreach (var c in _doc.Avventura.Collegamenti.Where(c => c.DaStanzaId == s.Id || c.AStanzaId == s.Id))
        {
            if (_linee.TryGetValue(c.Id, out var vecchi)) foreach (var el in vecchi) _mondo.Children.Remove(el);
            DisegnaCollegamento(c);
        }
        AggiornaSelezione();
    }

    private void AggiornaSelezione()
    {
        var sel = _doc.Selezione;
        foreach (var (id, b) in _blocchi)
        {
            bool scelto = sel is Stanza s && s.Id == id;
            b.BorderBrush = scelto ? (Brush)FindResource("StanzaBordoSelezione") : (Brush)FindResource("StanzaBordo");
            b.BorderThickness = new Thickness(scelto ? 3 : 2);
            // la stanza scelta passa davanti alle vicine (e alle etichette delle uscite), così si legge tutta
            Panel.SetZIndex(b, scelto || b.IsMouseOver ? LivelloDavanti : LivelloStanza);
            EvidenziaGettoni(b, sel);
        }
        foreach (var (id, elementi) in _linee)
        {
            bool scelto = sel is Collegamento c && c.Id == id;
            foreach (var l in elementi.OfType<Linea>().Where(l => !l.IsHitTestVisible))
            {
                l.Stroke = scelto ? (Brush)FindResource("UscitaSelezione") : (Brush)FindResource("UscitaLinea");
                l.StrokeThickness = scelto ? 4 : 2.5;
            }
        }
    }

    private static void EvidenziaGettoni(DependencyObject radice, object? sel)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(radice); i++)
        {
            var figlio = VisualTreeHelper.GetChild(radice, i);
            if (figlio is Border { Tag: Entita e } g)
                g.BorderBrush = ReferenceEquals(e, sel) ? (Brush)Application.Current.FindResource("GettoneSelezione") : Brushes.Transparent;
            EvidenziaGettoni(figlio, sel);
        }
    }

    // ==================================================================
    //  Mouse: trascinamento stanze, collegamenti, panoramica, zoom
    // ==================================================================

    private Point Mondo(Point schermo) => new((schermo.X - _sposta.X) / _scala.ScaleX, (schermo.Y - _sposta.Y) / _scala.ScaleY);

    private void BloccoGiu(Stanza s, MouseButtonEventArgs e)
    {
        _doc.Selezione = s;
        Focus();
        if (e.ClickCount == 2) { s.Espansa = !s.Espansa; Ricostruisci(); e.Handled = true; return; }
        _trascinata = s;
        _inizioMouse = e.GetPosition(this);
        _inizioStanza = new Point(s.X, s.Y);
        _spostata = false;
        CaptureMouse();
        e.Handled = true;
    }

    private void IniziaCollegamento(Stanza s, MouseButtonEventArgs e)
    {
        _collegaDa = s;
        var b = _blocchi[s.Id];
        var r = Rettangolo(b);
        _lineaTemp = new Linea
        {
            X1 = r.X + r.Width / 2, Y1 = r.Y + r.Height / 2, Stroke = (Brush)FindResource("UscitaSelezione"), StrokeThickness = 3,
            StrokeDashArray = new DoubleCollection { 3, 2 }, IsHitTestVisible = false,
        };
        var p = Mondo(e.GetPosition(this));
        _lineaTemp.X2 = p.X; _lineaTemp.Y2 = p.Y;
        Panel.SetZIndex(_lineaTemp, 20);
        _mondo.Children.Add(_lineaTemp);
        CaptureMouse();
    }

    private void SfondoGiu(object sender, MouseButtonEventArgs e)
    {
        Focus();
        _panoramica = true;
        _spostata = false;
        _inizioPan = e.GetPosition(this);
        CaptureMouse();
    }

    private void MouseSposta(object sender, MouseEventArgs e)
    {
        var p = e.GetPosition(this);
        if (_trascinata != null)
        {
            var d = p - _inizioMouse;
            if (!_spostata && Math.Abs(d.X) + Math.Abs(d.Y) < 4) return;
            if (!_spostata) { _doc.Istantanea(); _spostata = true; }
            _trascinata.X = Math.Round(_inizioStanza.X + d.X / _scala.ScaleX);
            _trascinata.Y = Math.Round(_inizioStanza.Y + d.Y / _scala.ScaleY);
            var b = _blocchi[_trascinata.Id];
            Canvas.SetLeft(b, _trascinata.X);
            Canvas.SetTop(b, _trascinata.Y);
            AggiornaLineeDi(_trascinata);
        }
        else if (_collegaDa != null && _lineaTemp != null)
        {
            var m = Mondo(p);
            _lineaTemp.X2 = m.X; _lineaTemp.Y2 = m.Y;
        }
        else if (_panoramica && e.LeftButton == MouseButtonState.Pressed)
        {
            var d = p - _inizioPan;
            if (Math.Abs(d.X) + Math.Abs(d.Y) > 2) _spostata = true;
            _sposta.X += d.X; _sposta.Y += d.Y;
            _inizioPan = p;
        }
    }

    private void MouseSu(object sender, MouseButtonEventArgs e)
    {
        ReleaseMouseCapture();
        if (_trascinata != null)
        {
            var s = _trascinata;
            _trascinata = null;
            if (_spostata) _doc.ValoreCambiato(s, new System.ComponentModel.PropertyChangedEventArgs(nameof(Stanza.X)));
        }
        else if (_collegaDa != null)
        {
            var da = _collegaDa;
            _collegaDa = null;
            if (_lineaTemp != null) _mondo.Children.Remove(_lineaTemp);
            _lineaTemp = null;
            var punto = Mondo(e.GetPosition(this));
            var verso = _blocchi.Values.FirstOrDefault(b => Rettangolo(b).Contains(punto))?.Tag as Stanza;
            if (verso == null) MenuNuovaIn(da, (punto.X - LarghezzaStanza / 2, punto.Y - 20)).IsOpen = true;
            else if (verso != da) MenuDirezioni(da, verso).IsOpen = true;
        }
        else if (_panoramica)
        {
            _panoramica = false;
            if (!_spostata) _doc.Selezione = null;
        }
    }

    private void Rotella(object sender, MouseWheelEventArgs e)
    {
        var p = e.GetPosition(this);
        double vecchia = _scala.ScaleX;
        double nuova = Math.Clamp(vecchia * (e.Delta > 0 ? 1.12 : 1 / 1.12), 0.25, 2.5);
        _sposta.X = p.X - (p.X - _sposta.X) * nuova / vecchia;
        _sposta.Y = p.Y - (p.Y - _sposta.Y) * nuova / vecchia;
        _scala.ScaleX = _scala.ScaleY = nuova;
        e.Handled = true;
    }

    public void Zoom(double fattore)
    {
        var centro = new Point(ActualWidth / 2, ActualHeight / 2);
        double vecchia = _scala.ScaleX, nuova = Math.Clamp(vecchia * fattore, 0.25, 2.5);
        _sposta.X = centro.X - (centro.X - _sposta.X) * nuova / vecchia;
        _sposta.Y = centro.Y - (centro.Y - _sposta.Y) * nuova / vecchia;
        _scala.ScaleX = _scala.ScaleY = nuova;
    }

    /// <summary>Inquadra tutte le stanze.</summary>
    public void Centra()
    {
        if (_blocchi.Count == 0 || ActualWidth < 10) { _sposta.X = 40; _sposta.Y = 40; return; }
        var r = _blocchi.Values.Select(Rettangolo).Aggregate(Rect.Union);
        r.Inflate(60, 60);
        double s = Math.Clamp(Math.Min(ActualWidth / r.Width, ActualHeight / r.Height), 0.3, 1.2);
        _scala.ScaleX = _scala.ScaleY = s;
        _sposta.X = (ActualWidth - r.Width * s) / 2 - r.X * s;
        _sposta.Y = (ActualHeight - r.Height * s) / 2 - r.Y * s;
    }

    /// <summary>Porta in vista l'elemento selezionato (dall'albero o dalla lista problemi).</summary>
    public void MostraSelezione()
    {
        var stanza = _doc.Selezione switch
        {
            Stanza s => s,
            Entita e => _doc.Avventura.Stanze.FirstOrDefault(s => s.Contenuto.SelectMany(x => x.ConDiscendenti()).Contains(e)),
            Collegamento c => _doc.Avventura.TrovaStanza(c.DaStanzaId),
            _ => null
        };
        if (stanza == null || !_blocchi.TryGetValue(stanza.Id, out var b)) return;
        if (_doc.Selezione is Entita && !stanza.Espansa) { stanza.Espansa = true; Ricostruisci(); b = _blocchi[stanza.Id]; }
        var r = Rettangolo(b);
        var schermo = new Rect(r.X * _scala.ScaleX + _sposta.X, r.Y * _scala.ScaleY + _sposta.Y, r.Width * _scala.ScaleX, r.Height * _scala.ScaleY);
        if (schermo.Left < 0 || schermo.Top < 0 || schermo.Right > ActualWidth || schermo.Bottom > ActualHeight)
        {
            _sposta.X = ActualWidth / 2 - (r.X + r.Width / 2) * _scala.ScaleX;
            _sposta.Y = ActualHeight / 2 - (r.Y + r.Height / 2) * _scala.ScaleY;
        }
    }

    // ==================================================================
    //  Menu contestuali
    // ==================================================================

    private void SfondoMenu(object sender, MouseButtonEventArgs e)
    {
        var punto = Mondo(e.GetPosition(this));
        var menu = new ContextMenu();
        menu.Items.Add(Azioni.Voce("▢  Nuova stanza qui", () => _azioni.NuovaStanza(punto.X - LarghezzaStanza / 2, punto.Y - 20)));
        menu.Items.Add(Azioni.Voce("⌖  Inquadra tutta la mappa", Centra));
        menu.IsOpen = true;
        e.Handled = true;
    }

    public ContextMenu MenuStanza(Stanza s)
    {
        var menu = new ContextMenu();
        var nuova = Azioni.Voce("▢  Nuova stanza collegata", null);
        foreach (var (dir, libera) in _azioni.DirezioniPerNuova(s))
        {
            var d = dir;
            var voce = Azioni.Voce("a " + d.Nome() + (libera ? "" : "  (già usata)"), () => _azioni.NuovaStanzaVerso(s, d));
            voce.IsEnabled = libera;
            nuova.Items.Add(voce);
        }
        menu.Items.Add(nuova);

        var aggiungi = Azioni.Voce("✚  Aggiungi", null);
        foreach (var v in _azioni.VociAggiungi(s)) aggiungi.Items.Add(v);
        menu.Items.Add(aggiungi);

        var collega = Azioni.Voce("⇄  Collega a", null);
        foreach (var altra in _doc.Avventura.Stanze.Where(x => x != s && !_azioni.Collegate(s, x)).OrderBy(x => x.Nome))
        {
            var voce = Azioni.Voce(altra.Nome, null);
            VociDirezioni(voce.Items, s, altra);
            collega.Items.Add(voce);
        }
        collega.IsEnabled = collega.Items.Count > 0;
        menu.Items.Add(collega);

        menu.Items.Add(new Separator());
        var iniziale = Azioni.Voce("★  Stanza iniziale", () => _azioni.ImpostaIniziale(s));
        iniziale.IsEnabled = _doc.Avventura.StanzaInizialeId != s.Id;
        menu.Items.Add(iniziale);
        menu.Items.Add(Azioni.Voce(s.Espansa ? "▴  Comprimi" : "▾  Espandi", () => { s.Espansa = !s.Espansa; Ricostruisci(); }));
        menu.Items.Add(Azioni.Voce("▶  Gioca da questa stanza…", () => GiocaDa?.Invoke(s)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Azioni.Voce("✖  Elimina stanza", () => _azioni.Elimina(s)));
        return menu;
    }

    /// <summary>Chiesto dal menu di una stanza: compila una copia che comincia lì e la apre nell'interprete.</summary>
    public event Action<Stanza>? GiocaDa;

    /// <summary>Menu delle direzioni per una nuova uscita: ordine sempre uguale, la suggerita (dalla posizione dei blocchi) in grassetto, le già usate in grigio.</summary>
    private ContextMenu MenuDirezioni(Stanza da, Stanza verso)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = $"Uscita da «{da.Nome}» verso «{verso.Nome}»:", IsEnabled = false });
        if (_azioni.Collegate(da, verso)) menu.Items.Add(new MenuItem { Header = "Le due stanze sono già collegate.", IsEnabled = false });
        else VociDirezioni(menu.Items, da, verso);
        return menu;
    }

    private void VociDirezioni(ItemCollection voci, Stanza da, Stanza verso)
    {
        VociDirezioni(voci, _azioni.DirezioniPerCollegare(da, verso), dir => _azioni.Collega(da, verso, dir));
    }

    /// <summary>⊕ lasciato su un punto vuoto della mappa: una stanza nuova lì, già collegata.</summary>
    internal ContextMenu MenuNuovaIn(Stanza da, (double X, double Y) punto)
    {
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = $"Nuova stanza, da «{da.Nome}» verso:", IsEnabled = false });
        VociDirezioni(menu.Items, _azioni.DirezioniPerNuova(da, punto), dir => _azioni.NuovaStanzaVerso(da, dir, punto));
        return menu;
    }

    private static void VociDirezioni(ItemCollection voci, IEnumerable<(Direzione, bool, bool)> direzioni, Action<Direzione> scelta)
    {
        foreach (var (dir, libera, suggerita) in direzioni)
        {
            var v = Azioni.Voce((suggerita ? "➜  " : "     ") + dir.Nome() + (suggerita ? "  (suggerita)" : libera ? "" : "  (già usata)"), () => scelta(dir));
            if (suggerita) v.FontWeight = FontWeights.Bold;
            v.IsEnabled = libera;
            voci.Add(v);
        }
    }

    /// <summary>Dal tasto destro su un oggetto: la sua carta da stampare.</summary>
    public event Action<Oggetto>? CartaRichiesta;

    public ContextMenu MenuEntita(Entita e)
    {
        var menu = new ContextMenu();
        if (e is Mostro || e is Oggetto { Tipo: TipoOggetto.Forziere } || e is Oggetto { ProvaAzione: not AzioneProva.Nessuna } || e is Persona || e is Cosa { PuoContenere: true })
        {
            var dentro = Azioni.Voce(e switch
            {
                Mostro => "✚  Dagli un oggetto (bottino)", Persona => "✚  Dagli una cosa", Cosa { Ripiano: true } => "✚  Metti sopra",
                Cosa or Oggetto { Tipo: TipoOggetto.Forziere } => "✚  Metti dentro", _ => "✚  Metti dentro il premio della prova"
            }, null);
            foreach (var v in _azioni.VociAggiungi(e)) dentro.Items.Add(v);
            menu.Items.Add(dentro);
        }
        menu.Items.Add(Azioni.Voce("⧉  Duplica", () => _azioni.Duplica(e)));
        var copie = Azioni.Voce("⧉  Duplica più volte", null);
        foreach (var n in new[] { 2, 3, 4, 5, 10 }) copie.Items.Add(Azioni.Voce($"{n} copie", () => _azioni.Duplica(e, n)));
        menu.Items.Add(copie);
        var sposta = Azioni.Voce("➜  Sposta in", null);
        var qui = _doc.Avventura.Contenitore(e);
        foreach (var st in _doc.Avventura.Stanze.Where(x => !ReferenceEquals(x, qui)).OrderBy(x => x.Nome))
        {
            var dest = st;
            sposta.Items.Add(Azioni.Voce(dest.Nome, () => _azioni.Sposta(e, dest)));
        }
        sposta.IsEnabled = sposta.Items.Count > 0;
        menu.Items.Add(sposta);
        if (e is Mostro mo)
            menu.Items.Add(Azioni.Voce("★  Salva nel bestiario personale", () =>
            {
                Operazioni.SalvaNelBestiario(mo);
                MessageBox.Show($"«{mo.Nome}» è nel tuo bestiario personale: lo trovi cercando nella sezione Mostri.", "Forgia");
            }));
        if (e is Oggetto og && Oggetto.PuoAvereScheda(og.Tipo)) menu.Items.Add(Azioni.Voce("★  Salva tra i miei oggetti", () => Operazioni.SalvaTraIMieiOggetti(og)));
        if (e is Oggetto oc && Forgia.Core.Mappe.Carte.Stampabile(oc)) menu.Items.Add(Azioni.Voce("🖨  Stampa la carta (PDF)…", () => CartaRichiesta?.Invoke(oc)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Azioni.Voce("✖  Elimina", () => _azioni.Elimina(e)));
        return menu;
    }

    public ContextMenu MenuCollegamento(Collegamento c)
    {
        var menu = new ContextMenu();
        var da = _doc.Avventura.TrovaStanza(c.DaStanzaId);
        var direzione = Azioni.Voce("🧭  Direzione", null);
        if (da != null)
            foreach (var d in DirezioniUtil.Tutte)
            {
                var dir = d;
                bool usata = dir != c.Direzione && _doc.Avventura.UsciteDi(da).Any(x => x != c && Avventura.DirezioneDa(x, da) == dir);
                var v = Azioni.Voce(dir.Nome(), () => _doc.Modifica(() => c.Direzione = dir));
                v.IsCheckable = true; v.IsChecked = dir == c.Direzione; v.IsEnabled = !usata;
                direzione.Items.Add(v);
            }
        menu.Items.Add(direzione);
        menu.Items.Add(Azioni.Voce(c.Porta == null ? "🚪  Aggiungi una porta" : "🚪  Togli la porta", () => _azioni.ImpostaPorta(c, c.Porta == null)));
        var solo = Azioni.Voce("➝  Solo andata", () => _doc.Modifica(() => c.SoloAndata = !c.SoloAndata));
        solo.IsCheckable = true; solo.IsChecked = c.SoloAndata;
        menu.Items.Add(solo);
        menu.Items.Add(Azioni.Voce("⇆  Inverti il verso", () => _doc.Modifica(() =>
        {
            (c.DaStanzaId, c.AStanzaId) = (c.AStanzaId, c.DaStanzaId);
            c.Direzione = c.Direzione.Opposta();
        })));
        menu.Items.Add(new Separator());
        menu.Items.Add(Azioni.Voce("✖  Elimina uscita", () => _azioni.Elimina(c)));
        return menu;
    }

    // ==================================================================
    //  Trascinamento dalla casella degli strumenti
    // ==================================================================

    /// <summary>Crea l'elemento corrispondente a un codice della casella strumenti ("mostro:goblin", "pozione"...).</summary>
    public static Entita? CreaDaCodice(string codice) => Operazioni.CreaDaCodice(codice);

    private void RilascioSu(object contenitore, DragEventArgs e)
    {
        if (e.Data.GetData(FormatoTrascinamento) is not string codice) return;
        if (codice == "stanza") { RilascioSfondo(this, e); return; }
        var nuova = CreaDaCodice(codice);
        if (nuova == null) return;
        if (contenitore is not Stanza && (nuova is not Oggetto o || o.Tipo is TipoOggetto.Forziere or TipoOggetto.Scenario))
        {
            MessageBox.Show("Dentro un forziere o addosso a un mostro puoi mettere solo oggetti trasportabili.", "Forgia");
            return;
        }
        _azioni.Aggiungi(contenitore, nuova);
    }

    private void RilascioSfondo(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(FormatoTrascinamento) is not string codice) return;
        var p = Mondo(e.GetPosition(this));
        if (codice == "stanza") { _azioni.NuovaStanza(p.X - LarghezzaStanza / 2, p.Y - 20); return; }
        var verso = _blocchi.Values.FirstOrDefault(b => Rettangolo(b).Contains(p))?.Tag as Stanza;
        if (verso != null) { RilascioSu(verso, e); return; }
        MessageBox.Show("Rilascia mostri, oggetti e trappole sopra una stanza.", "Forgia");
    }

    // ==================================================================

    /// <summary>
    /// Ombra portata del blocco, legata a posizione e dimensioni del blocco: l'aspetto viene dal tema (stile StanzaOmbra).
    /// </summary>
    private static UIElement Ombra(Border blocco)
    {
        // l'ombra (o il rilievo) la disegna il tema, con lo stile StanzaOmbra
        var g = new ContentControl { IsHitTestVisible = false, Focusable = false, Style = (Style)Application.Current.FindResource("StanzaOmbra") };
        g.SetBinding(Canvas.LeftProperty, new System.Windows.Data.Binding { Source = blocco, Path = new PropertyPath(Canvas.LeftProperty) });
        g.SetBinding(Canvas.TopProperty, new System.Windows.Data.Binding { Source = blocco, Path = new PropertyPath(Canvas.TopProperty) });
        g.SetBinding(WidthProperty, new System.Windows.Data.Binding(nameof(ActualWidth)) { Source = blocco });
        g.SetBinding(HeightProperty, new System.Windows.Data.Binding(nameof(ActualHeight)) { Source = blocco });
        g.SetBinding(VisibilityProperty, new System.Windows.Data.Binding(nameof(Visibility)) { Source = blocco });
        Panel.SetZIndex(g, 5);
        return g;
    }

}
