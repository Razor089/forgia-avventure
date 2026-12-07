using System.ComponentModel;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>
/// Editor della conversazione di un mostro o PNG (stessa struttura dell'editor Windows):
/// battute del personaggio a sinistra, battuta scelta e risposte a destra, anteprima in basso.
/// </summary>
public sealed class FinestraDialogo : Window
{
    private sealed record Voce(object? Valore, string Testo);

    private readonly Documento _doc;
    private readonly Mostro _m;
    private readonly ListBox _battute = new() { Background = Brushes.Transparent };
    private readonly StackPanel _editor = new() { Margin = new Thickness(10, 6, 14, 10) };
    private readonly TextBlock _anteprima = new() { TextWrapping = TextWrapping.Wrap, FontFamily = new FontFamily("Menlo, Consolas, monospace"), FontSize = 12.5, Margin = new Thickness(10, 6, 10, 8) };
    private NodoDialogo? _corrente;
    private bool _ricostruendo;
    private Panel? _dove;

    public FinestraDialogo(Documento doc, Mostro m)
    {
        _doc = doc; _m = m;
        Title = $"Dialogo di {m.Nome}";
        Width = 1100; Height = 760; MinWidth = 760; MinHeight = 520;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Tema.TexCuoio;
        FontFamily = Tema.Testo;

        if (_m.Dialogo.Count == 0) _doc.Modifica(() => Operazioni.NuovaBattuta(_m, "\"Salve, viandante.\""));

        var griglia = new Grid { Margin = new Thickness(6), ColumnDefinitions = new ColumnDefinitions("330,5,*"), RowDefinitions = new RowDefinitions("*,5,200") };

        var comandi = new UniformGrid { Columns = 2, Margin = new Thickness(6, 4, 6, 6) };
        comandi.Children.Add(Bottone("✚  Nuova battuta", "Aggiunge una battuta del personaggio", () =>
        {
            NodoDialogo? n = null;
            _doc.Modifica(() => n = Operazioni.NuovaBattuta(_m));
            Aggiorna(n);
        }));
        comandi.Children.Add(Bottone("✖  Elimina", "Elimina la battuta scelta; le risposte che portavano lì tornano alle domande", () =>
        {
            if (_corrente == null || _m.Dialogo.Count <= 1) return;
            var i = _m.Dialogo.IndexOf(_corrente);
            var c = _corrente;
            _doc.Modifica(() => Operazioni.EliminaBattuta(_m, c));
            Aggiorna(_m.Dialogo[Math.Max(0, i - 1)]);
        }));
        comandi.Children.Add(Bottone("▲  Su", "Sposta in su la battuta (la prima apre la conversazione)", () => Sposta(-1)));
        comandi.Children.Add(Bottone("▼  Giù", "Sposta in giù la battuta", () => Sposta(1)));
        var sinistra = new DockPanel();
        DockPanel.SetDock(comandi, Dock.Bottom);
        sinistra.Children.Add(comandi);
        var spiega = new TextBlock
        {
            Text = "La prima battuta apre la conversazione. Una battuta senza risposte riporta alle domande della prima.",
            TextWrapping = TextWrapping.Wrap, FontStyle = FontStyle.Italic, FontSize = 11.5, Margin = new Thickness(8, 6, 8, 4), Foreground = Tema.Nota,
        };
        DockPanel.SetDock(spiega, Dock.Top);
        sinistra.Children.Add(spiega);
        sinistra.Children.Add(new ScrollViewer { Content = _battute, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        _battute.SelectionChanged += (_, _) =>
        {
            if (_ricostruendo) return;
            if (_battute.SelectedItem is ListBoxItem { Tag: NodoDialogo n }) { _corrente = n; MostraBattuta(); }
        };
        griglia.Children.Add(Pannello("Battute del personaggio", sinistra));

        var dx = Pannello("Battuta e risposte", new ScrollViewer { Content = _editor, VerticalScrollBarVisibility = ScrollBarVisibility.Visible, AllowAutoHide = false, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        Grid.SetColumn(dx, 2);
        griglia.Children.Add(dx);
        var ant = Pannello("Anteprima nel gioco", new ScrollViewer { Content = _anteprima });
        Grid.SetRow(ant, 2); Grid.SetColumnSpan(ant, 3);
        griglia.Children.Add(ant);
        var sp1 = new GridSplitter { Background = new SolidColorBrush(Color.FromArgb(0x30, 0, 0, 0)), ResizeDirection = GridResizeDirection.Rows };
        Grid.SetRow(sp1, 1); Grid.SetColumnSpan(sp1, 3);
        griglia.Children.Add(sp1);
        var sp2 = new GridSplitter { Background = new SolidColorBrush(Color.FromArgb(0x30, 0, 0, 0)) };
        Grid.SetColumn(sp2, 1);
        griglia.Children.Add(sp2);

        var fondo = new DockPanel { Margin = new Thickness(8, 0, 8, 8) };
        var chiudi = new Button { Content = "Chiudi", IsCancel = true, IsDefault = true, MinWidth = 100 };
        ToolTip.SetTip(chiudi, "Chiude l'editor: le modifiche sono già nell'avventura");
        chiudi.Click += (_, _) => Close();
        DockPanel.SetDock(chiudi, Dock.Right);
        fondo.Children.Add(chiudi);
        fondo.Children.Add(new TextBlock
        {
            Text = "Nel gioco: PARLA CON <nome>. Il giocatore sceglie con un numero, 0 per congedarsi.",
            Foreground = new SolidColorBrush(Color.FromRgb(0xF3, 0xDC, 0x8E)), VerticalAlignment = VerticalAlignment.Center, FontStyle = FontStyle.Italic,
        });
        var radice = new DockPanel();
        DockPanel.SetDock(fondo, Dock.Bottom);
        radice.Children.Add(fondo);
        radice.Children.Add(griglia);
        Content = radice;

        Aggiorna(_m.Dialogo[0]);
    }

    private void Aggiorna(NodoDialogo? scegli)
    {
        _ricostruendo = true;
        _battute.Items.Clear();
        foreach (var n in _m.Dialogo)
        {
            var li = new ListBoxItem { Content = new TextBlock { Text = Etichetta(n), TextWrapping = TextWrapping.Wrap }, Tag = n };
            ToolTip.SetTip(li, string.IsNullOrWhiteSpace(n.Testo) ? "Battuta vuota" : n.Testo);
            _battute.Items.Add(li);
        }
        _corrente = scegli ?? _m.Dialogo.FirstOrDefault();
        foreach (var o in _battute.Items) if (o is ListBoxItem { Tag: var t } li && t == _corrente) _battute.SelectedItem = li;
        _ricostruendo = false;
        MostraBattuta();
    }

    private string Etichetta(NodoDialogo n) => Operazioni.Etichetta(_m, n) + (n == _m.Dialogo[0] ? "   (apertura)" : "");

    private void Sposta(int verso)
    {
        if (_corrente == null) return;
        int i = _m.Dialogo.IndexOf(_corrente), j = i + verso;
        if (j < 0 || j >= _m.Dialogo.Count) return;
        _doc.Modifica(() => _m.Dialogo.Move(i, j));
        Aggiorna(_corrente);
    }

    private void MostraBattuta()
    {
        _editor.Children.Clear();
        _dove = _editor;
        var n = _corrente;
        if (n == null) return;
        Osserva(n);
        Sezione($"Battuta {_m.Dialogo.IndexOf(n) + 1}" + (n == _m.Dialogo[0] ? " · apre la conversazione" : ""));
        Campo("Cosa dice il personaggio (scrivi anche le virgolette)", n, nameof(n.Testo), 4);
        Scelta("Poi…", n, nameof(n.Effetto), new[]
        {
            new Voce(EffettoDialogo.Nessuno, "niente: il giocatore risponde"), new Voce(EffettoDialogo.Fine, "la conversazione finisce"),
            new Voce(EffettoDialogo.DaOggetto, "dà un oggetto al giocatore"), new Voce(EffettoDialogo.PrendeOggetto, "si prende un oggetto dal giocatore"),
            new Voce(EffettoDialogo.DaMonete, "dà monete d'oro"), new Voce(EffettoDialogo.Pacifica, "si calma e lascia passare"),
            new Voce(EffettoDialogo.Attacca, "attacca (fine della conversazione)"), new Voce(EffettoDialogo.Fugge, "se ne va (fine della conversazione)"),
            new Voce(EffettoDialogo.AprePassaggio, "apre il passaggio di un enigma"), new Voce(EffettoDialogo.Traguardi, "dà traguardi (avanzamento)"),
            new Voce(EffettoDialogo.Vittoria, "fa vincere l'avventura"),
        }, ricostruisci: true);
        switch (n.Effetto)
        {
            case EffettoDialogo.DaOggetto or EffettoDialogo.PrendeOggetto:
                Scelta("Quale oggetto", n, nameof(n.OggettoId), VociOggetti("(scegli)"));
                if (n.Effetto == EffettoDialogo.DaOggetto) Nota("Conviene metterlo nel bottino del personaggio: lo tiene addosso finché non lo consegna.");
                break;
            case EffettoDialogo.AprePassaggio:
                Scelta("Stanza dell'enigma", n, nameof(n.OggettoId), new[] { new Voce(null, "(scegli)") }.Concat(
                    _doc.Avventura.Stanze.Select(s => new Voce(s.Id, s.Nome + (s.EnigmaUscitaId == null ? "  (senza uscita dell'enigma)" : "")))));
                Nota("Si apre l'uscita scelta nella sezione «Enigma» della stanza (anche senza meccanismi).");
                break;
            case EffettoDialogo.DaMonete or EffettoDialogo.Traguardi:
                Campo(n.Effetto == EffettoDialogo.DaMonete ? "Monete d'oro" : "Traguardi", n, nameof(n.Quantita));
                break;
        }
        Sezione("Risposte del giocatore");
        if (n.Risposte.Count == 0)
            Nota(n.Effetto is EffettoDialogo.Fine or EffettoDialogo.Attacca or EffettoDialogo.Fugge or EffettoDialogo.Vittoria
                ? "La conversazione finisce qui." : "Nessuna risposta: dopo questa battuta si torna alle domande della prima.");
        int k = 1;
        foreach (var r in n.Risposte.ToList()) Risposta(n, r, k++);
        var barra = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        barra.Children.Add(Bottone("✚  Aggiungi una risposta", "Una nuova scelta per il giocatore", () =>
        {
            _doc.Modifica(() => n.Risposte.Add(new RispostaDialogo { Testo = "…" }));
            MostraBattuta();
        }));
        barra.Children.Add(Bottone("✚  Risposta con una nuova battuta", "Aggiunge una risposta e la battuta con cui il personaggio replica", () =>
        {
            _doc.Modifica(() => { var nuova = Operazioni.NuovaBattuta(_m); n.Risposte.Add(new RispostaDialogo { Testo = "…", SuccessoId = nuova.Id }); });
            Aggiorna(n);
        }));
        _editor.Children.Add(barra);
        AggiornaAnteprima();
    }

    private void Risposta(NodoDialogo n, RispostaDialogo r, int k)
    {
        Osserva(r);
        var box = new StackPanel();
        var cornice = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0xF3, 0xE6, 0xC4)), BorderBrush = new SolidColorBrush(Color.FromRgb(0x9C, 0x7A, 0x44)),
            BorderThickness = new Thickness(1, 1, 1, 2), CornerRadius = new CornerRadius(4), Padding = new Thickness(10, 6, 10, 8), Margin = new Thickness(0, 6, 0, 2), Child = box,
        };
        var testa = new DockPanel();
        var elimina = Bottone("✖", "Elimina questa risposta", () => { _doc.Modifica(() => n.Risposte.Remove(r)); MostraBattuta(); });
        DockPanel.SetDock(elimina, Dock.Right);
        testa.Children.Add(elimina);
        testa.Children.Add(new TextBlock { Text = $"Risposta {k}", FontFamily = Tema.Titoli, FontWeight = FontWeight.Bold, Foreground = Tema.Rosso, VerticalAlignment = VerticalAlignment.Center });
        box.Children.Add(testa);
        _dove = box;
        var battute = new[] { new Voce(null, "(torna alle domande)") }.Concat(_m.Dialogo.Select(x => new Voce(x.Id, Operazioni.Etichetta(_m, x)))).ToList();
        Campo("Cosa dice il giocatore", r, nameof(r.Testo));
        Scelta("Prova di abilità", r, nameof(r.Prova), new[] { new Voce(null, "(nessuna)") }.Concat(Enum.GetValues<Abilita>().Select(a => new Voce(a, a.Nome()))), ricostruisci: true);
        if (r.Prova != null)
        {
            Campo("CD", r, nameof(r.Cd));
            Scelta("Se riesce, il personaggio risponde con…", r, nameof(r.SuccessoId), battute);
            Scelta("Se fallisce, il personaggio risponde con…", r, nameof(r.FallimentoId), battute);
        }
        else Scelta("Il personaggio risponde con…", r, nameof(r.SuccessoId), battute);
        Scelta("Compare solo se il giocatore ha con sé", r, nameof(r.RichiedeId), VociOggetti("(nessun oggetto)"));
        Campo("Costo in monete d'oro (0 = gratis)", r, nameof(r.Costo));
        var una = new CheckBox { Content = "Si può scegliere una volta sola", IsChecked = r.UnaVolta, Margin = new Thickness(0, 6, 0, 0) };
        una.IsCheckedChanged += (_, _) => { _doc.Istantanea(); r.UnaVolta = una.IsChecked == true; };
        ToolTip.SetTip(una, "Sparisce dall'elenco dopo essere stata scelta");
        box.Children.Add(una);
        if (r.SuccessoId != null)
            box.Children.Add(Bottone("→  Vai alla battuta di risposta", "Apre la battuta a cui porta questa risposta",
                () => Aggiorna(_m.Dialogo.FirstOrDefault(x => x.Id == r.SuccessoId))));
        _dove = _editor;
        _editor.Children.Add(cornice);
    }

    private void AggiornaAnteprima()
    {
        if (_corrente == null) { _anteprima.Text = ""; return; }
        var n = _corrente;
        var t = new System.Text.StringBuilder();
        t.AppendLine("> PARLA CON " + _m.Nome.ToUpperInvariant()).AppendLine();
        t.AppendLine(string.IsNullOrWhiteSpace(n.Testo) ? "(battuta vuota)" : n.Testo);
        switch (n.Effetto)
        {
            case EffettoDialogo.DaOggetto: t.AppendLine($"(Ricevi {Nome(n.OggettoId)}.)"); break;
            case EffettoDialogo.PrendeOggetto: t.AppendLine($"(Consegni {Nome(n.OggettoId)}.)"); break;
            case EffettoDialogo.DaMonete: t.AppendLine($"(Ricevi {n.Quantita} monete d'oro.)"); break;
            case EffettoDialogo.Attacca: t.AppendLine("— il personaggio attacca: inizia il combattimento —"); break;
            case EffettoDialogo.Fugge: t.AppendLine("— il personaggio se ne va —"); break;
            case EffettoDialogo.Vittoria: t.AppendLine("— l'avventura è vinta —"); break;
        }
        if (n.Effetto is EffettoDialogo.Fine or EffettoDialogo.Attacca or EffettoDialogo.Fugge or EffettoDialogo.Vittoria) { _anteprima.Text = t.ToString(); return; }
        var risposte = n.Risposte.Count > 0 ? n.Risposte : _m.Dialogo[0].Risposte;
        if (n.Risposte.Count == 0) t.AppendLine().AppendLine("(Cos'altro vuoi dire?)");
        t.AppendLine();
        int i = 1;
        foreach (var r in risposte)
        {
            t.Append($"  {i++}. {r.Testo}");
            if (r.Prova != null) t.Append($" [{r.Prova.Value.Nome()}]");
            if (r.Costo > 0) t.Append($" [{r.Costo} mo]");
            if (r.RichiedeId != null) t.Append($"   ← solo con {Nome(r.RichiedeId)}");
            if (r.UnaVolta) t.Append("   ← una volta");
            t.AppendLine();
        }
        t.AppendLine("  0. Congedati");
        _anteprima.Text = t.ToString();
    }

    private string Nome(string? id) => id != null && _doc.Avventura.TrovaEntita(id) is { } e ? e.Nome : "(nessun oggetto)";

    // ------------------------------------------------------------------

    private void Osserva(INotifyPropertyChanged o) { o.PropertyChanged -= Cambiato; o.PropertyChanged += Cambiato; }

    private void Cambiato(object? s, PropertyChangedEventArgs e)
    {
        if (s != null) _doc.ValoreCambiato(s, e);
        if (e.PropertyName == nameof(NodoDialogo.Testo) && s is NodoDialogo)
            foreach (var o in _battute.Items)
                if (o is ListBoxItem { Tag: NodoDialogo n, Content: TextBlock tb }) tb.Text = Etichetta(n);
        AggiornaAnteprima();
    }

    private static Control Pannello(string titolo, Control contenuto)
    {
        var dp = new DockPanel();
        var testa = Tema.Intestazione(new TextBlock { Text = titolo });
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return Tema.Cornice(dp);
    }

    private static Button Bottone(string testo, string suggerimento, Action azione)
    {
        var b = new Button { Content = testo, Margin = new Thickness(2) };
        ToolTip.SetTip(b, suggerimento);
        b.Click += (_, _) => azione();
        return b;
    }

    private void Metti(Control c) => (_dove ?? _editor).Children.Add(c);

    private void Sezione(string t) => Metti(new TextBlock { Text = t, FontFamily = Tema.Titoli, FontSize = 13.5, FontWeight = FontWeight.Bold, Foreground = Tema.Rosso, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 14, 0, 2) });
    private void Nota(string t) => Metti(new TextBlock { Text = t, TextWrapping = TextWrapping.Wrap, FontStyle = FontStyle.Italic, FontSize = 11.5, Foreground = Tema.Nota, Margin = new Thickness(0, 3, 0, 0) });
    private void Etichetta(string t)
    {
        var tb = new TextBlock { Text = t, FontSize = 12, FontStyle = FontStyle.Italic, Foreground = Tema.Nota, Margin = new Thickness(0, 7, 0, 2), TextWrapping = TextWrapping.Wrap };
        ToolTip.SetTip(tb, t);
        Metti(tb);
    }

    private static PropertyInfo Prop(object o, string p) => o.GetType().GetProperty(p)!;

    private void Campo(string etichetta, object fonte, string prop, int righe = 1)
    {
        Etichetta(etichetta);
        var pi = Prop(fonte, prop);
        var numero = pi.PropertyType == typeof(int);
        var tb = new TextBox { Text = pi.GetValue(fonte)?.ToString() ?? "" };
        if (righe > 1) { tb.AcceptsReturn = true; tb.TextWrapping = TextWrapping.Wrap; tb.MinHeight = 20 * righe; }
        if (numero) { tb.Width = 80; tb.HorizontalAlignment = HorizontalAlignment.Left; tb.HorizontalContentAlignment = HorizontalAlignment.Right; }
        ToolTip.SetTip(tb, etichetta);
        tb.GotFocus += (_, _) => _doc.Istantanea();
        tb.PropertyChanged += (_, e) =>
        {
            if (e.Property != TextBox.TextProperty) return;
            if (numero) { if (int.TryParse(tb.Text, out var v) && !Equals(pi.GetValue(fonte), v)) pi.SetValue(fonte, v); }
            else if ((string?)pi.GetValue(fonte) != tb.Text) pi.SetValue(fonte, tb.Text ?? "");
        };
        Metti(tb);
    }

    private void Scelta(string etichetta, object fonte, string prop, IEnumerable<Voce> voci, bool ricostruisci = false)
    {
        Etichetta(etichetta);
        var pi = Prop(fonte, prop);
        var lista = voci.ToList();
        var cb = new ComboBox { ItemsSource = lista.Select(v => v.Testo).ToList(), HorizontalAlignment = HorizontalAlignment.Stretch,
                                SelectedIndex = lista.FindIndex(v => Equals(v.Valore, pi.GetValue(fonte))) };
        void Tip() => ToolTip.SetTip(cb, cb.SelectedIndex >= 0 ? $"{etichetta}\n\nScelta attuale: {lista[cb.SelectedIndex].Testo}" : etichetta);
        Tip();
        cb.SelectionChanged += (_, _) =>
        {
            Tip();
            if (cb.SelectedIndex < 0) return;
            var v = lista[cb.SelectedIndex].Valore;
            if (Equals(pi.GetValue(fonte), v)) return;
            _doc.Istantanea();
            pi.SetValue(fonte, v);
            if (ricostruisci) Dispatcher.UIThread.Post(MostraBattuta);
        };
        Metti(cb);
    }

    private IEnumerable<Voce> VociOggetti(string nessuno) =>
        new[] { new Voce(null, nessuno) }.Concat(_doc.Avventura.TutteLeEntita().OfType<Oggetto>()
            .Where(o => o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Meccanismo or TipoOggetto.Fulcro or TipoOggetto.Forziere))
            .Select(o => new Voce(o.Id, $"{Simboli.Simbolo(o)}  {o.Nome}")));
}
