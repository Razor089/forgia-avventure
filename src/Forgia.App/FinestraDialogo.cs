using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>
/// Editor della conversazione di un mostro o PNG: a sinistra le battute del personaggio
/// (la prima apre il dialogo), a destra la battuta scelta con le risposte del giocatore,
/// in basso l'anteprima di come apparirà nel gioco.
/// </summary>
public sealed class FinestraDialogo : Window
{
    private readonly Documento _doc;
    private readonly Mostro _m;
    private readonly ListBox _battute = new() { Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
    private readonly StackPanel _editor = new() { Margin = new Thickness(10, 6, 14, 10) };
    private readonly TextBlock _anteprima = new() { TextWrapping = TextWrapping.Wrap, FontFamily = new FontFamily("Cascadia Mono, Consolas"), FontSize = 12.5, Margin = new Thickness(10, 6, 10, 8) };
    private NodoDialogo? _corrente;
    private bool _ricostruendo;

    public FinestraDialogo(Documento doc, Mostro m)
    {
        _doc = doc; _m = m;
        Title = $"Dialogo di {m.Nome}";
        Width = 1100; Height = 760; MinWidth = 760; MinHeight = 520;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Owner = Application.Current.MainWindow;
        Background = (Brush)FindResource("TexCuoio");
        FontFamily = (FontFamily)FindResource("FontTesto");
        _anteprima.Foreground = (Brush)FindResource("Inchiostro");

        if (_m.Dialogo.Count == 0)
            _doc.Modifica(() => Operazioni.NuovaBattuta(_m, $"\"Salve, viandante.\""));

        var griglia = new Grid { Margin = new Thickness(6) };
        griglia.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) });
        griglia.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
        griglia.ColumnDefinitions.Add(new ColumnDefinition());
        griglia.RowDefinitions.Add(new RowDefinition());
        griglia.RowDefinitions.Add(new RowDefinition { Height = new GridLength(5) });
        griglia.RowDefinitions.Add(new RowDefinition { Height = new GridLength(200) });

        // --- elenco delle battute ---
        var sinistra = new DockPanel();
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
            _doc.Modifica(() => Operazioni.EliminaBattuta(_m, _corrente));
            Aggiorna(_m.Dialogo[Math.Max(0, i - 1)]);
        }));
        comandi.Children.Add(Bottone("▲  Su", "Sposta in su la battuta (la prima apre la conversazione)", () => Sposta(-1)));
        comandi.Children.Add(Bottone("▼  Giù", "Sposta in giù la battuta", () => Sposta(1)));
        DockPanel.SetDock(comandi, Dock.Bottom);
        sinistra.Children.Add(comandi);
        var spiega = new TextBlock
        {
            Text = "La prima battuta apre la conversazione. Una battuta senza risposte riporta alle domande della prima.",
            TextWrapping = TextWrapping.Wrap, FontStyle = FontStyles.Italic, FontSize = 11.5, Margin = new Thickness(8, 6, 8, 4),
            Foreground = (Brush)FindResource("NotaTesto"),
        };
        DockPanel.SetDock(spiega, Dock.Top);
        sinistra.Children.Add(spiega);
        ScrollViewer.SetHorizontalScrollBarVisibility(_battute, ScrollBarVisibility.Disabled); // i testi lunghi vanno a capo
        sinistra.Children.Add(_battute);
        _battute.SelectionChanged += (_, _) =>
        {
            if (_ricostruendo) return;
            if (_battute.SelectedItem is ListBoxItem { Tag: NodoDialogo n }) { _corrente = n; MostraBattuta(); }
        };
        var pSx = Pannello("Battute del personaggio", sinistra);
        griglia.Children.Add(pSx);

        // --- battuta scelta ---
        var pDx = Pannello("Battuta e risposte", new ScrollViewer { Content = _editor, VerticalScrollBarVisibility = ScrollBarVisibility.Visible, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        Grid.SetColumn(pDx, 2);
        griglia.Children.Add(pDx);

        // --- anteprima ---
        var pAnt = Pannello("Anteprima nel gioco", new ScrollViewer { Content = _anteprima });
        Grid.SetRow(pAnt, 2); Grid.SetColumnSpan(pAnt, 3);
        griglia.Children.Add(pAnt);
        var split = new GridSplitter { Height = 5, HorizontalAlignment = HorizontalAlignment.Stretch, ResizeDirection = GridResizeDirection.Rows };
        Grid.SetRow(split, 1); Grid.SetColumnSpan(split, 3);
        griglia.Children.Add(split);
        var splitV = new GridSplitter { Width = 5, HorizontalAlignment = HorizontalAlignment.Stretch };
        Grid.SetColumn(splitV, 1);
        griglia.Children.Add(splitV);

        var fondo = new DockPanel { Margin = new Thickness(8, 0, 8, 8), LastChildFill = false };
        var chiudi = new Button { Content = "Chiudi", IsCancel = true, IsDefault = true, MinWidth = 100, ToolTip = "Chiude l'editor: le modifiche sono già nell'avventura" };
        chiudi.Click += (_, _) => Close();
        DockPanel.SetDock(chiudi, Dock.Right);
        fondo.Children.Add(chiudi);
        fondo.Children.Add(new TextBlock
        {
            Text = "Nel gioco: PARLA CON <nome>. Il giocatore sceglie con un numero, 0 per congedarsi.",
            Foreground = (Brush)FindResource("OroChiaro"), VerticalAlignment = VerticalAlignment.Center, FontStyle = FontStyles.Italic,
        });
        var radice = new DockPanel();
        DockPanel.SetDock(fondo, Dock.Bottom);
        radice.Children.Add(fondo);
        radice.Children.Add(griglia);
        Content = radice;

        Aggiorna(_m.Dialogo[0]);
    }

    // ------------------------------------------------------------------
    //  Elenco e battuta scelta
    // ------------------------------------------------------------------

    private void Aggiorna(NodoDialogo? scegli)
    {
        _ricostruendo = true;
        _battute.Items.Clear();
        foreach (var n in _m.Dialogo)
        {
            var testo = Operazioni.Etichetta(_m, n) + (n == _m.Dialogo[0] ? "   (apertura)" : "");
            _battute.Items.Add(new ListBoxItem
            {
                Content = new TextBlock { Text = testo, TextWrapping = TextWrapping.Wrap },
                Tag = n, ToolTip = string.IsNullOrWhiteSpace(n.Testo) ? "Battuta vuota" : n.Testo,
            });
        }
        _corrente = scegli ?? _m.Dialogo.FirstOrDefault();
        foreach (ListBoxItem li in _battute.Items) if (li.Tag == _corrente) _battute.SelectedItem = li;
        _ricostruendo = false;
        MostraBattuta();
    }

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
        var n = _corrente;
        if (n == null) return;
        Osserva(n);

        Sezione($"Battuta {_m.Dialogo.IndexOf(n) + 1}" + (n == _m.Dialogo[0] ? " · apre la conversazione" : ""));
        Campo("Cosa dice il personaggio (scrivi anche le virgolette)", n, nameof(n.Testo), righe: 4);
        Scelta("Poi…", n, nameof(n.Effetto), new[]
        {
            new Voce(EffettoDialogo.Nessuno, "niente: il giocatore risponde"),
            new Voce(EffettoDialogo.Fine, "la conversazione finisce"),
            new Voce(EffettoDialogo.DaOggetto, "dà un oggetto al giocatore"),
            new Voce(EffettoDialogo.PrendeOggetto, "si prende un oggetto dal giocatore"),
            new Voce(EffettoDialogo.DaMonete, "dà monete d'oro"),
            new Voce(EffettoDialogo.Pacifica, "si calma e lascia passare"),
            new Voce(EffettoDialogo.Attacca, "attacca (fine della conversazione)"),
            new Voce(EffettoDialogo.Fugge, "se ne va (fine della conversazione)"),
            new Voce(EffettoDialogo.AprePassaggio, "apre il passaggio di un enigma"),
            new Voce(EffettoDialogo.Traguardi, "dà traguardi (avanzamento)"),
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
                ? "La conversazione finisce qui."
                : "Nessuna risposta: dopo questa battuta si torna alle domande della prima.");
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
            NodoDialogo? nuova = null;
            _doc.Modifica(() =>
            {
                nuova = Operazioni.NuovaBattuta(_m);
                n.Risposte.Add(new RispostaDialogo { Testo = "…", SuccessoId = nuova.Id });
            });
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
            Style = (Style)FindResource("VoceStrumenti"), Cursor = null, Padding = new Thickness(10, 6, 10, 8), Margin = new Thickness(0, 6, 0, 2),
            Child = box,
        };
        var testa = new DockPanel();
        var elimina = Bottone("✖", "Elimina questa risposta", () => { _doc.Modifica(() => n.Risposte.Remove(r)); MostraBattuta(); });
        elimina.MinWidth = 0; elimina.Padding = new Thickness(8, 1, 8, 2);
        DockPanel.SetDock(elimina, Dock.Right);
        testa.Children.Add(elimina);
        testa.Children.Add(new TextBlock { Text = $"Risposta {k}", FontFamily = (FontFamily)FindResource("FontTitoli"), FontWeight = FontWeights.Bold, Foreground = (Brush)FindResource("Rosso"), VerticalAlignment = VerticalAlignment.Center });
        box.Children.Add(testa);

        var vecchio = _editor;
        // i campi della risposta vanno nel riquadro
        Aggiungi = el => box.Children.Add(el);
        Campo("Cosa dice il giocatore", r, nameof(r.Testo));
        var battute = new[] { new Voce(null, "(torna alle domande)") }.Concat(_m.Dialogo.Select(x => new Voce(x.Id, Operazioni.Etichetta(_m, x)))).ToList();
        Scelta("Prova di abilità", r, nameof(r.Prova), new[] { new Voce(null, "(nessuna)") }.Concat(
            Enum.GetValues<Abilita>().Select(a => new Voce(a, a.Nome()))), ricostruisci: true);
        if (r.Prova != null)
        {
            Campo("CD", r, nameof(r.Cd));
            Scelta("Se riesce, il personaggio risponde con…", r, nameof(r.SuccessoId), battute);
            Scelta("Se fallisce, il personaggio risponde con…", r, nameof(r.FallimentoId), battute);
        }
        else Scelta("Il personaggio risponde con…", r, nameof(r.SuccessoId), battute);
        Scelta("Compare solo se il giocatore ha con sé", r, nameof(r.RichiedeId), VociOggetti("(nessun oggetto)"));
        Campo("Costo in monete d'oro (0 = gratis)", r, nameof(r.Costo));
        var una = new CheckBox { Content = "Si può scegliere una volta sola", Margin = new Thickness(0, 6, 0, 0) };
        una.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(r.UnaVolta)) { Source = r, Mode = BindingMode.TwoWay });
        una.PreviewMouseLeftButtonDown += (_, _) => _doc.Istantanea();
        box.Children.Add(una);
        if (r.SuccessoId != null)
            box.Children.Add(Bottone("→  Vai alla battuta di risposta", "Apre la battuta a cui porta questa risposta", () =>
                Aggiorna(_m.Dialogo.FirstOrDefault(x => x.Id == r.SuccessoId))));
        Aggiungi = null;
        vecchio.Children.Add(cornice);
    }

    // ------------------------------------------------------------------
    //  Anteprima: come la vedrà il giocatore
    // ------------------------------------------------------------------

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
    //  Piccoli componenti
    // ------------------------------------------------------------------

    private Action<UIElement>? Aggiungi;
    private void Metti(UIElement el) { if (Aggiungi != null) Aggiungi(el); else _editor.Children.Add(el); }

    private void Osserva(INotifyPropertyChanged o)
    {
        o.PropertyChanged -= Cambiato;
        o.PropertyChanged += Cambiato;
    }

    private void Cambiato(object? s, PropertyChangedEventArgs e)
    {
        if (s != null) _doc.ValoreCambiato(s, e);
        if (e.PropertyName == nameof(NodoDialogo.Testo) && s is NodoDialogo)
            foreach (ListBoxItem li in _battute.Items)
                if (li.Tag is NodoDialogo n && li.Content is TextBlock tb)
                    tb.Text = Operazioni.Etichetta(_m, n) + (n == _m.Dialogo[0] ? "   (apertura)" : "");
        AggiornaAnteprima();
    }

    private ContentControl Pannello(string titolo, UIElement contenuto)
    {
        var dp = new DockPanel();
        var testa = new ContentControl { Style = (Style)FindResource("IntestazionePannello"), Content = new ContentControl { Content = titolo, Style = (Style)FindResource("TitoloPannello") } };
        DockPanel.SetDock(testa, Dock.Top);
        dp.Children.Add(testa);
        dp.Children.Add(contenuto);
        return new ContentControl { Style = (Style)FindResource("CornicePannello"), Content = dp };
    }

    private Button Bottone(string testo, string suggerimento, Action azione)
    {
        var b = new Button { Content = testo, ToolTip = suggerimento, Margin = new Thickness(2), MinWidth = 0 };
        b.Click += (_, _) => azione();
        return b;
    }

    private void Sezione(string testo) => Metti(new TextBlock { Text = testo, Style = (Style)FindResource("SezioneProprieta") });

    private void Nota(string testo) => Metti(new TextBlock
    {
        Text = testo, TextWrapping = TextWrapping.Wrap, FontStyle = FontStyles.Italic, FontSize = 11.5,
        Foreground = (Brush)FindResource("NotaTesto"), Margin = new Thickness(0, 3, 0, 0),
    });

    private void Etichetta(string testo) => Metti(new TextBlock { Text = testo, Style = (Style)FindResource("EtichettaCampo"), ToolTip = testo });

    private void Campo(string etichetta, object fonte, string prop, int righe = 1)
    {
        Etichetta(etichetta);
        var tb = new TextBox { ToolTip = etichetta };
        if (righe > 1)
        {
            tb.AcceptsReturn = true; tb.TextWrapping = TextWrapping.Wrap; tb.MinHeight = 20 * righe;
            SpellCheck.SetIsEnabled(tb, true);
            tb.Language = System.Windows.Markup.XmlLanguage.GetLanguage("it-IT");
        }
        else if (prop is nameof(RispostaDialogo.Cd) or nameof(RispostaDialogo.Costo) or nameof(NodoDialogo.Quantita))
        {
            tb.Width = 80; tb.HorizontalAlignment = HorizontalAlignment.Left; tb.HorizontalContentAlignment = HorizontalAlignment.Right;
        }
        tb.SetBinding(TextBox.TextProperty, new Binding(prop) { Source = fonte, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        tb.GotKeyboardFocus += (_, _) => _doc.Istantanea();
        Metti(tb);
    }

    private void Scelta(string etichetta, object fonte, string prop, IEnumerable<Voce> voci, bool ricostruisci = false)
    {
        Etichetta(etichetta);
        var lista = voci.ToList();
        var cb = new ComboBox { ItemsSource = lista, DisplayMemberPath = nameof(Voce.Testo), SelectedValuePath = nameof(Voce.Valore) };
        cb.SetBinding(Selector.SelectedValueProperty, new Binding(prop) { Source = fonte, Mode = BindingMode.TwoWay });
        cb.DropDownOpened += (_, _) => _doc.Istantanea();
        cb.ToolTip = etichetta;
        cb.ToolTipOpening += (_, _) => cb.ToolTip = cb.SelectedItem is Voce v ? $"{etichetta}\n\nScelta attuale: {v.Testo}" : etichetta;
        if (ricostruisci) cb.SelectionChanged += (_, _) => { if (cb.IsDropDownOpen || cb.IsKeyboardFocusWithin) Dispatcher.BeginInvoke(new Action(MostraBattuta)); };
        Metti(cb);
    }

    private IEnumerable<Voce> VociOggetti(string nessuno) =>
        new[] { new Voce(null, nessuno) }.Concat(_doc.Avventura.TutteLeEntita().OfType<Oggetto>()
            .Where(o => o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Meccanismo or TipoOggetto.Fulcro or TipoOggetto.Forziere))
            .Select(o => new Voce(o.Id, $"{Icone.Simbolo(o)}  {o.Nome}")));
}
