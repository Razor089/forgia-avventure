using System.ComponentModel;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>Il pannello "Proprietà" in versione Avalonia: stesso contenuto dell'editor Windows.</summary>
public sealed partial class PannelloProprieta : ScrollViewer
{
    /// <summary>Usa lo stile di ScrollViewer: senza, Avalonia cerca uno stile per PannelloProprieta, non lo trova
    /// e il pannello resta senza barra e senza scorrimento.</summary>
    protected override Type StyleKeyOverride => typeof(ScrollViewer);

    private sealed record Voce(object? Valore, string Testo);

    private readonly Documento _doc;
    private readonly AzioniMac _azioni;
    private readonly Window _finestra;
    private StackPanel _p = new();
    private readonly List<INotifyPropertyChanged> _osservati = new();
    private bool _pianificato;
    // Sezioni richiudibili: le aggiunte vanno in _dove (il corpo della sezione aperta per ultima).
    // Lo stato aperto/chiuso si ricorda finché Forgia è aperta.
    private StackPanel _dove;
    private readonly Dictionary<string, bool> _sezioni = new();
    private readonly HashSet<DettaglioScena> _dettagliAperti = new();
    private Action? _pulizia;

    public event Action<Stanza?>? MappeRichieste;

    public PannelloProprieta(Documento doc, AzioniMac azioni, Window finestra)
    {
        _doc = doc; _azioni = azioni; _finestra = finestra;
        _dove = _p;
        HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled;
        // Sempre visibile: la barra che compare e scompare cambierebbe la larghezza del contenuto
        VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Visible;
        AllowAutoHide = false;
        _doc.SelezioneCambiata += Mostra;
        _doc.StrutturaCambiata += Pianifica;
    }

    private void Pianifica()
    {
        if (_pianificato) return;
        _pianificato = true;
        Avalonia.Threading.Dispatcher.UIThread.Post(() => { _pianificato = false; Mostra(); }, Avalonia.Threading.DispatcherPriority.Background);
    }

    /// <summary>Nelle finestre senza un'avventura: il messaggio da mostrare quando non è selezionato niente.</summary>
    public string? SenzaSelezione { get; init; }

    public void Mostra()
    {
        foreach (var o in _osservati) o.PropertyChanged -= Cambiato;
        _osservati.Clear();
        _pulizia?.Invoke();
        _pulizia = null;
        _p = new StackPanel { Margin = new Thickness(10, 4, 14, 16) };
        FineSezioni();
        bool classica = _doc.Avventura.Classica;
        switch (_doc.Selezione)
        {
            case Stanza s when classica: MostraStanzaClassica(s); break;
            case Collegamento c when classica: MostraCollegamentoClassico(c); break;
            case Cosa c: MostraEntita(c); MostraCosa(c); break;
            case Persona p: MostraEntita(p); MostraPersona(p); break;
            case null when SenzaSelezione != null: Nota(SenzaSelezione); break;
            case null when classica: MostraAvventuraClassica(_doc.Avventura); break;
            case Stanza s: MostraStanza(s); break;
            case Collegamento c: MostraCollegamento(c); break;
            case Mostro m: MostraEntita(m); MostraMostro(m); break;
            case Oggetto o: MostraEntita(o); MostraOggetto(o); break;
            case Trappola t: MostraEntita(t); MostraTrappola(t); break;
            default: MostraAvventura(_doc.Avventura); break;
        }
        if (_doc.Selezione is Stanza or Collegamento or Entita) SezioneUsatoDa(_doc.Selezione);
        SuggerimentiMancanti(_p);
        // un elemento diverso si guarda dall'inizio; la stessa selezione ricostruita resta dov'era
        // (cambiando il contenuto Avalonia torna in cima: la posizione si rimette quando il nuovo è misurato)
        var posizione = ReferenceEquals(_doc.Selezione, _ultimaSelezione) ? Offset : default;
        Content = _p;
        if (posizione != default) UpdateLayout();
        Offset = posizione;
        _ultimaSelezione = _doc.Selezione;
        if (_doc.DaNominare != null && ReferenceEquals(_doc.DaNominare, _doc.Selezione))
            Avalonia.Threading.Dispatcher.UIThread.Post(NominaNuovo, Avalonia.Threading.DispatcherPriority.ContextIdle);
    }

    /// <summary>L'elemento appena creato: cursore sul nome provvisorio, già selezionato, così basta scrivere quello giusto.
    /// Si fa a pannello fermo, dopo la ricostruzione che segue la modifica.</summary>
    private void NominaNuovo()
    {
        if (_doc.DaNominare == null || !ReferenceEquals(_doc.DaNominare, _doc.Selezione) || _campoNome is not { IsLoaded: true } campo) return;
        var nuovo = _doc.DaNominare as Entita;
        _doc.DaNominare = null;
        campo.Focus();
        campo.SelectAll();
        if (nuovo == null) return;
        // finché si scrive il nome, genere, plurale e nome proprio lo seguono
        var partenza = nuovo.Nome;
        bool scrive = true;
        campo.LostFocus += (_, _) => scrive = false;
        campo.TextChanged += (_, _) =>
        {
            if (!scrive || nuovo.Nome == partenza) return;
            NomeNuovo.Indovina(nuovo);
            _mostraGenere?.Invoke();
        };
    }

    /// <summary>La casella del nome dell'elemento mostrato. Esc la lascia, per tornare alle scorciatoie della mappa.</summary>
    private TextBox? _campoNome;
    /// <summary>Riporta nelle caselle genere, plurale e nome proprio cambiati dal nome.</summary>
    private Action? _mostraGenere;

    private void Nome(string etichetta, object fonte, string prop)
    {
        var campo = _campoNome = Testo(etichetta, fonte, prop);
        campo.KeyDown += (_, e) => { if (e.Key == Avalonia.Input.Key.Escape) { Focusable = true; Focus(); e.Handled = true; } };
    }

    private object? _ultimaSelezione;

    /// <summary>Etichetta completa più la descrizione della proprietà presa dal modello.</summary>
    private static string Suggerimento(string etichetta, object fonte, string prop)
    {
        var d = Descrizioni.Di(fonte, prop);
        return d == null || d == etichetta ? etichetta : etichetta + "\n\n" + d;
    }

    /// <summary>Dà un suggerimento ai controlli che non ne hanno (pulsanti, caselle senza proprietà legata).</summary>
    private static void SuggerimentiMancanti(Control radice)
    {
        foreach (var c in radice.GetLogicalDescendants().OfType<Control>())
        {
            if (ToolTip.GetTip(c) != null) continue;
            var testo = c switch
            {
                CheckBox { Content: string t } => t,
                Button { Content: string t } => t,
                Expander { Header: string t } => t,
                TextBlock { Text: { Length: > 0 } t } tb when tb.TextWrapping == TextWrapping.Wrap && tb.FontStyle != FontStyle.Italic => t,
                _ => null,
            };
            if (testo != null) ToolTip.SetTip(c, testo);
        }
    }

    private void Osserva(INotifyPropertyChanged o) { o.PropertyChanged += Cambiato; _osservati.Add(o); }

    private void Cambiato(object? sender, PropertyChangedEventArgs e)
    {
        if (sender != null) _doc.ValoreCambiato(sender, e);
        if (e.PropertyName is nameof(Mostro.Comportamento) or nameof(CondizioneVittoria.Tipo) or nameof(Avventura.Avanzamento) or nameof(Oggetto.ProvaAzione)
            or nameof(Oggetto.DaIspirazione) or nameof(Oggetto.CustoditoDaId) or nameof(Mostro.EvocaIds) or nameof(Mostro.IncantesimoUsi) or nameof(Mostro.RitirataUsi) or nameof(Stanza.EnigmaUscitaId)
            or nameof(Oggetto.Distruttibile) or nameof(Oggetto.Fragile)
            or nameof(SchedaMagica.Effetto) or nameof(SchedaMagica.Sintonia) or nameof(SchedaMagica.Caratteristica) or nameof(SchedaMagica.SiConsuma)
            or nameof(Reazione.Azione) or nameof(Reazione.RichiedeId) or nameof(Reazione.DopoId) or nameof(Collegamento.Bloccata)
            or nameof(Cosa.Fissa) or nameof(Cosa.Apribile) or nameof(Cosa.ChiusaAChiave) or nameof(Cosa.Contenitore) or nameof(Cosa.Ripiano)
            or nameof(Cosa.Accendibile) or nameof(Cosa.Luce) or nameof(Cosa.Commestibile)) Pianifica();
    }

    // ==================================================================

    private void MostraAvventura(Avventura a)
    {
        Osserva(a); Osserva(a.Vittoria);
        Titolo("📜  Avventura");
        Testo("Titolo", a, nameof(a.Titolo));
        Testo("Sottotitolo", a, nameof(a.Sottotitolo));
        Testo("Autore", a, nameof(a.Autore));
        Scelta("Stanza iniziale", a, nameof(a.StanzaInizialeId), a.Stanze.Select(s => new Voce(s.Id, s.Nome)));
        Spunta("Elenca le uscite in fondo a ogni descrizione", a, nameof(a.MostraUscite));
        Scelta("Livello iniziale dell'eroe", a, nameof(a.LivelloIniziale), new[] { new Voce(1, "1°"), new Voce(2, "2°"), new Voce(3, "3° (con sottoclasse)"), new Voce(4, "4°"), new Voce(5, "5° (Attacco extra, incantesimi di 3° livello)"), new Voce(6, "6°") });
        Sezione("Testi");
        Testo("Introduzione (prima della creazione del personaggio)", a, nameof(a.Introduzione), 5);
        Testo("Inizio (dopo la creazione del personaggio)", a, nameof(a.TestoInizio), 3);
        Testo("Epilogo (quando il giocatore vince)", a, nameof(a.Epilogo), 4);

        Sezione("Vittoria");
        Scelta("Il giocatore vince quando…", a.Vittoria, nameof(CondizioneVittoria.Tipo), new[]
        {
            new Voce(TipoVittoria.PrendereOggetto, "prende un oggetto"), new Voce(TipoVittoria.SconfiggereMostro, "sconfigge un mostro"),
            new Voce(TipoVittoria.RaggiungereStanza, "raggiunge una stanza"),
        });
        IEnumerable<Voce> bersagli = a.Vittoria.Tipo switch
        {
            TipoVittoria.RaggiungereStanza => a.Stanze.Select(s => new Voce(s.Id, s.Nome)),
            TipoVittoria.SconfiggereMostro => a.TutteLeEntita().OfType<Mostro>().Select(m => new Voce(m.Id, $"{m.Nome}  ({NomeStanza(m)})")),
            _ => a.TutteLeEntita().OfType<Oggetto>().Where(o => o.Tipo is not (TipoOggetto.Monete or TipoOggetto.Scenario or TipoOggetto.Forziere))
                    .Select(o => new Voce(o.Id, $"{o.Nome}  ({NomeStanza(o)})")),
        };
        Scelta("Obiettivo", a.Vittoria, nameof(CondizioneVittoria.BersaglioId), bersagli);

        Sezione("Avanzamento di livello");
        Scelta("L'eroe sale di livello…", a, nameof(a.Avanzamento), new[] { new Voce(Avanzamento.Traguardi, "a traguardi (stanze superate, trappole, incontri risolti)"), new Voce(Avanzamento.Tappe, "a tappe (solo nei punti che scegli tu)"), new Voce(Avanzamento.Fisso, "livello fisso (l'eroe non sale mai)") });
        if (a.Avanzamento == Avanzamento.Traguardi)
        {
            Numeri(("2°", a, nameof(a.Traguardi2)), ("3°", a, nameof(a.Traguardi3)), ("4°", a, nameof(a.Traguardi4)), ("5°", a, nameof(a.Traguardi5)), ("6°", a, nameof(a.Traguardi6)));
            Nota("Traguardi necessari per ogni livello. Ogni stanza superata (combattimento vinto o incontro risolto con le parole) dà i traguardi scritti nella stanza, di solito 1; ogni trappola superata ne dà 1.");
        }
        if (a.Avanzamento != Avanzamento.Fisso)
            Nota("Tappe: una stanza, un mostro o un oggetto possono far salire subito di livello (proprietà «Sale di livello»). Valgono in entrambe le modalità.");

        Sezione("Avanzate");
        Testo("Codice Inform aggiunto in fondo al gioco (routine, oggetti, grammatica: per esperti)", a, nameof(a.CodiceAggiuntivo), 4);
        FineSezioni();
        Nota("Suggerimento: clicca un punto vuoto della mappa per tornare a queste impostazioni.");
    }

    private string NomeStanza(Entita e) => _azioni.StanzaDi(e)?.Nome ?? "?";

    private void MostraStanza(Stanza s)
    {
        Osserva(s);
        Titolo("▢  Stanza");
        Nome("Nome", s, nameof(s.Nome));
        Testo("Descrizione", s, nameof(s.Descrizione), 6);
        Nota("Descrivi ciò che il personaggio vede. Gli elementi di scena vanno citati qui; mostri e oggetti vengono elencati da soli.");
        Testo("Testo del primo ingresso (facoltativo)", s, nameof(s.TestoPrimoIngresso), 3);
        Spunta("Luogo sicuro: si può fare un riposo lungo", s, nameof(s.Sicura));
        Spunta("Buia: serve una fonte di luce (la fiaccola)", s, nameof(s.Buia));

        Sezione("Avanzamento");
        Numeri(("Traguardi quando è superata", s, nameof(s.Traguardi)));
        Scelta("Fa salire di livello", s, nameof(s.SaleDiLivello), new[] { new Voce(LivelloStanza.Mai, "no"), new Voce(LivelloStanza.AllArrivo, "appena l'eroe entra"), new Voce(LivelloStanza.QuandoSuperata, "quando è superata") });

        Sezione("Elementi speciali");
        Testo("Testo quando la stanza è superata (facoltativo)", s, nameof(s.TestoSuperata), 2);
        Testo("Uscite bloccate: una per riga, «sud: Non puoi tornare indietro.»", s, nameof(s.UsciteBloccate), 2);
        Numeri(("Indizio: Percezione passiva (0 = no)", s, nameof(s.IndizioCd)));
        Testo("Indizio sui mostri dormienti (chi ha la Percezione passiva sufficiente lo legge entrando)", s, nameof(s.IndizioTesto), 2);
        Scelta("Uscita sorvegliata dai mostri dormienti (si passa solo di soppiatto)", s, nameof(s.UscitaSorvegliata), _doc.Avventura.UsciteDi(s).Select(c => new Voce(Avventura.DirezioneDa(c, s), Avventura.DirezioneDa(c, s).Nome())), "(nessuna)");
        Numeri(("CD Furtività per passare", s, nameof(s.CdSorvegliata)));
        if (s.EnigmaUscitaId != null || s.Contenuto.OfType<Oggetto>().Any(o => o.Tipo == TipoOggetto.Meccanismo))
        {
            Sezione("Enigma dei meccanismi");
            Nota("I meccanismi ⚙ della stanza vanno attivati nell'ordine scritto in ciascuno. Risolto l'enigma, si apre l'uscita scelta qui.");
            Scelta("Uscita che si apre", s, nameof(s.EnigmaUscitaId), _doc.Avventura.UsciteDi(s).Select(c => new Voce(c.Id, Avventura.DirezioneDa(c, s).Nome() + " → " + _doc.Avventura.TrovaStanza(Avventura.AltroCapo(c, s))?.Nome)), "(nessuna)");
            Testo("Se si prova a passare prima", s, nameof(s.EnigmaChiusa), 2);
            Testo("Quando l'enigma è risolto", s, nameof(s.EnigmaRisolto), 2);
            Testo("Se si sbaglia l'ordine (tutto torna come prima)", s, nameof(s.EnigmaErrore), 2);
            Testo("Frase aggiunta alla descrizione dopo la soluzione", s, nameof(s.EnigmaDopo), 2);
        }
        SezioneDettagli(s);

        Sezione("Avanzate");
        Testo("Codice Inform aggiuntivo (proprietà della stanza, per esperti)", s, nameof(s.CodiceAggiuntivo), 3);

        SezioneUscite(s);
        Sezione("Contenuto");
        var aggiungi = Pulsante("✚  Aggiungi mostro, oggetto o trappola…", null);
        aggiungi.Click += (_, _) => ApriMenu(aggiungi, _azioni.VociAggiungi(s));
        foreach (var e in s.Contenuto.SelectMany(x => x.ConDiscendenti()))
        {
            var en = e;
            Pulsante($"{Simboli.Simbolo(en)}  {en.Nome}", () => _doc.Selezione = en);
        }
        if (_doc.Avventura.StanzaInizialeId != s.Id) Pulsante("★  Fai partire l'avventura da qui", () => _azioni.ImpostaIniziale(s));

        Sezione("Mappa da tavolo");
        var anteprima = new AnteprimaMappa(_doc, _azioni, s, _finestra) { Margin = new Thickness(0, 4, 0, 2) };
        _dove.Children.Add(anteprima);
        void SchermoIntero() => _ = new FinestraMappa(_doc, _azioni, s, _finestra, anteprima.Segnalini).ShowDialog(_finestra);
        anteprima.Cliccata += SchermoIntero;
        Pulsante("⛶  Vedi la mappa a schermo intero", SchermoIntero);
        PropertyChangedEventHandler h = (_, e) =>
        {
            if (e.PropertyName is nameof(Stanza.Descrizione) or nameof(Stanza.Nome) or nameof(Stanza.LarghezzaMappa) or nameof(Stanza.AltezzaMappa) or nameof(Stanza.Ambiente))
                anteprima.Aggiorna();
        };
        s.PropertyChanged += h;
        _pulizia += () => s.PropertyChanged -= h;
        Nota(s.Arredi.Count == 0
            ? "Gli arredi sono ricavati dalla descrizione (tavoli, colonne, altari, alberi…) e si aggiornano mentre scrivi. Trascinane uno o aggiungine altri per sistemarli a mano; si spostano anche i segnalini dei mostri."
            : "Arredi sistemati a mano: trascinali per spostarli (con ⌥ li duplichi), tasto destro per ruotarli, duplicarli o toglierli.");
        Numeri(("Larghezza (quadretti)", s, nameof(s.LarghezzaMappa)), ("Profondità (quadretti)", s, nameof(s.AltezzaMappa)));
        Nota("0 = automatica. Un quadretto = 1,5 m.");
        Scelta("Ambiente", s, nameof(s.Ambiente), new[]
        {
            new Voce(Ambiente.Automatico, "automatico (dalla descrizione)"), new Voce(Ambiente.Pietra, "pietra (dungeon)"),
            new Voce(Ambiente.Legno, "legno"), new Voce(Ambiente.Grotta, "grotta"), new Voce(Ambiente.Esterno, "all'aperto"),
        });
        var segn = new CheckBox { Content = "Mostra i segnalini di mostri e oggetti", IsChecked = true, Margin = new Thickness(0, 6, 0, 0) };
        segn.IsCheckedChanged += (_, _) => { anteprima.Segnalini = segn.IsChecked == true; anteprima.Aggiorna(); };
        _dove.Children.Add(segn);
        var arredo = Pulsante("✚  Aggiungi un arredo…", null);
        arredo.Click += (_, _) =>
            ApriMenu(arredo, AnteprimaMappa.VociNuovoArredo(_azioni, s, _finestra));
        if (s.Arredi.Count > 0) Pulsante("↺  Torna agli arredi automatici", () => _doc.Modifica(() => s.Arredi.Clear()));
        if (s.Contenuto.Any(e => e.MappaX != null)) Pulsante("↺  Rimetti i segnalini dove li mette Forgia", () => _azioni.LiberaSegnalini(s));
        Pulsante("🖨  Anteprima di stampa e PDF…", () => MappeRichieste?.Invoke(s));
    }

    private void SezioneDettagli(Stanza s)
    {
        Sezione("Dettagli della scena");
        Nota("Le cose citate nella descrizione che il giocatore potrebbe voler esaminare. Senza dettaglio rispondono comunque " +
             "«fa solo parte dell'ambiente»; con un dettaglio ricevono una descrizione tutta loro.");
        foreach (var d in s.Dettagli.ToList())
        {
            Osserva(d);
            var sezione = _dove;
            _dove = GruppoDettaglio(d);
            Testo("Parole (separate da virgole): «affresco, affreschi, dipinto»", d, nameof(d.Parole));
            Testo("Cosa vede il giocatore", d, nameof(d.Descrizione), 2);
            var dd = d;
            Pulsante("✖  Elimina questo dettaglio", () => { _doc.Modifica(() => s.Dettagli.Remove(dd)); Mostra(); });
            _dove = sezione;
        }
        ToolTip.SetTip(Pulsante("✚  Aggiungi un dettaglio", () => NuovoDettaglio(s)),
            "Un elemento della descrizione con una descrizione propria (ESAMINA)");
    }

    private void SezioneUscite(Stanza s)
    {
        Sezione("Uscite");
        var uscite = _doc.Avventura.UsciteDi(s).ToList();
        if (uscite.Count == 0) Nota("Nessuna uscita: trascina ⊕ dalla stanza a un'altra, oppure tasto destro → Nuova stanza collegata.");
        foreach (var c in uscite)
        {
            var dest = _doc.Avventura.TrovaStanza(Avventura.AltroCapo(c, s));
            Pulsante($"{Avventura.DirezioneDa(c, s).Nome()}  →  {dest?.Nome}{(c.Porta != null ? "  (" + c.Porta.Nome + ")" : "")}", () => _doc.Selezione = c);
        }
    }

    private void MostraCollegamento(Collegamento c)
    {
        Osserva(c);
        var a = _doc.Avventura;
        var da = a.TrovaStanza(c.DaStanzaId); var verso = a.TrovaStanza(c.AStanzaId);
        Titolo("⇄  Uscita");
        Nota($"Da «{da?.Nome}» a «{verso?.Nome}».");
        Scelta($"Direzione (da «{da?.Nome}»)", c, nameof(c.Direzione), DirezioniUtil.Tutte.Select(d => new Voce(d, d.Nome())));
        Spunta("Solo andata (non si può tornare indietro)", c, nameof(c.SoloAndata));
        Sezione("Porta");
        var haPorta = new CheckBox { Content = "C'è una porta", IsChecked = c.Porta != null };
        haPorta.IsCheckedChanged += (_, _) => { if ((haPorta.IsChecked == true) != (c.Porta != null)) _azioni.ImpostaPorta(c, haPorta.IsChecked == true); };
        _dove.Children.Add(haPorta);
        if (c.Porta is { } p)
        {
            Osserva(p);
            Testo("Nome della porta", p, nameof(p.Nome));
            Scelta("Genere", p, nameof(p.Genere), Generi);
            Testo("Descrizione (facoltativa)", p, nameof(p.Descrizione), 2);
            Spunta("Chiusa a chiave", p, nameof(p.ChiusaAChiave));
            Scelta("Chiave che la apre", p, nameof(p.ChiaveId), Chiavi(), "(nessuna)");
            Numeri(("CD scassinare", p, nameof(p.CdScasso)), ("CD sfondare", p, nameof(p.CdSfondare)));
            Nota("Senza chiave la porta si può scassinare (Rapidità di mano) o sfondare (Atletica).");
        }
        FineSezioni();
        Pulsante("✖  Elimina questa uscita", () => _azioni.Elimina(c));
    }

    private void MostraEntita(Entita e)
    {
        Osserva(e);
        Titolo($"{Simboli.Simbolo(e)}  {e.Categoria}");
        Nome("Nome (senza articolo)", e, nameof(e.Nome));
        var genere = Scelta("Genere", e, nameof(e.Genere), Generi);
        var plurale = Spunta("Plurale", e, nameof(e.Plurale));
        var proprio = Spunta("Nome proprio", e, nameof(e.NomeProprio));
        _mostraGenere = () => { genere.SelectedIndex = Array.FindIndex(Generi, g => Equals(g.Valore, e.Genere)); plurale.IsChecked = e.Plurale; proprio.IsChecked = e.NomeProprio; };
        Testo("Altre parole per indicarlo (sinonimi)", e, nameof(e.Sinonimi));
        if (e is not Oggetto { Tipo: TipoOggetto.Arma or TipoOggetto.Armatura or TipoOggetto.Monete } || e is Oggetto { Scheda: not null })
            Testo("Descrizione (quando lo si esamina)", e, nameof(e.Descrizione), 3);
    }

    private void MostraOggetto(Oggetto o)
    {
        switch (o.Tipo)
        {
            case TipoOggetto.Arma:
                Sezione("Statistiche dell'arma");
                Numeri(("Dadi", o, nameof(o.DanniN)), ("Facce", o, nameof(o.DanniD)), ("Versatile", o, nameof(o.VersatileD)), ("Quantità", o, nameof(o.Quantita)));
                Scelta("Tipo di danno", o, nameof(o.TipoDanno), TipiDanno);
                Scelta("Padronanza", o, nameof(o.Padronanza), Padronanze.Nomi.Select((n, i) => new Voce(i, n)));
                Etichetta("Proprietà");
                var w = new WrapPanel();
                foreach (var (bit, nome) in new[] { (Wp.Guerra, "da guerra"), (Wp.Accurata, "accurata"), (Wp.Leggera, "leggera"), (Wp.Pesante, "pesante"),
                                                    (Wp.DueMani, "a due mani"), (Wp.Versatile, "versatile"), (Wp.Lancio, "da lancio"), (Wp.Distanza, "a distanza") })
                    w.Children.Add(Bit(nome, () => o.Proprieta, v => o.Proprieta = v, bit));
                _dove.Children.Add(w);
                break;
            case TipoOggetto.Armatura:
                Sezione("Statistiche dell'armatura");
                Numeri(("CA base", o, nameof(o.CaBase)), ("Max Destrezza", o, nameof(o.CaDesMax)));
                Scelta("Categoria", o, nameof(o.CaTipo), new[] { new Voce(1, "leggera"), new Voce(2, "media"), new Voce(3, "pesante") });
                Nota("Max Destrezza: -1 = tutto il modificatore, 0 = niente, 2 = al massimo +2.");
                break;
            case TipoOggetto.Pozione: Spunta("Pozione superiore (4d4+4 invece di 2d4+2)", o, nameof(o.Superiore)); break;
            case TipoOggetto.Monete: Numeri(("Monete d'oro", o, nameof(o.Valore))); break;
            case TipoOggetto.Forziere:
                Sezione("Serratura");
                Spunta("Chiuso a chiave", o, nameof(o.ChiusoAChiave));
                Scelta("Chiave che lo apre", o, nameof(o.ChiaveId), Chiavi(), "(nessuna)");
                Numeri(("CD scassinare", o, nameof(o.CdScasso)));
                var dentro = Pulsante("✚  Metti un oggetto dentro…", null);
                dentro.Click += (_, _) => ApriMenu(dentro, _azioni.VociAggiungi(o));
                break;
            case TipoOggetto.Scenario: Nota("Gli elementi di scena non vengono elencati: citali nella descrizione della stanza."); break;
            case TipoOggetto.AcquaSanta: Nota("Si lancia contro un non morto: 2d8 danni radianti se fallisce un TS su Destrezza."); break;
            case TipoOggetto.FuocoAlchimista: Nota("Si lancia contro un nemico: 1d4 danni da fuoco e continua a bruciare."); break;
            case TipoOggetto.Chiave: Nota("Per usarla, sceglila come chiave di una porta o di un forziere."); break;
            case TipoOggetto.Scudo: Nota("+2 alla CA quando il giocatore lo imbraccia (IMBRACCIA LO SCUDO). Maghi e ladri non hanno competenza negli scudi."); break;
            case TipoOggetto.PiedeDiPorco: Nota("Dà vantaggio alle prove di Forza dove si può fare leva: forzare un forziere o un mobile distruttibile, sfondare una porta."); break;
        }
        FineSezioni();
        MostraScheda(o);
        if (o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Monete or TipoOggetto.Forziere or TipoOggetto.PiedeDiPorco))
            Spunta("Prenderlo fa salire di livello (tappa)", o, nameof(o.SaleDiLivello));
        if (Oggetto.PuoEssereDistruttibile(o.Tipo))
        {
            Sezione("Distruzione (ROMPI, FORZA)");
            Spunta("Si può distruggere con la forza", o, nameof(o.Distruttibile));
            if (o.Distruttibile)
            {
                Numeri(("CD della prova di Forza (Atletica)", o, nameof(o.CdRompere)));
                Testo("Quando va in pezzi (facoltativo)", o, nameof(o.TestoDistrutto), 2);
                Spunta("Il fracasso sveglia i mostri dormienti della stanza", o, nameof(o.RompereFaRumore));
                Nota("Un solo tentativo: prova di Forza (Atletica) contro la CD, con vantaggio se il personaggio ha un piede di porco o è in ira. " +
                     "CD 10 facile, 15 media (un forziere di legno), 20 difficile (rinforzato in ferro), 25 molto difficile. " +
                     "Se riesce, il contenuto cade a terra: gli oggetti fragili hanno il 50% di probabilità di rompersi, quelli importanti mai.");
            }
        }
        var contenitore = _doc.Avventura.TutteLeEntita().OfType<Oggetto>().FirstOrDefault(x => x.Contenuto.Contains(o));
        if (contenitore is { Distruttibile: true } && o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Forziere))
        {
            Sezione("Se il contenitore va in pezzi");
            Spunta("Fragile: 50% di probabilità di rompersi", o, nameof(o.Fragile));
            if (o.Fragile) Testo("Quando si rompe (vuoto = frase di serie)", o, nameof(o.TestoFrantumi), 2);
            Spunta("Importante: non si rompe mai", o, nameof(o.Importante));
            Nota("Le pozioni, l'acqua santa e il fuoco dell'alchimista sono fragili di serie. Le chiavi, l'oggetto della vittoria e quelli che fanno salire di livello sono sempre protetti.");
        }

        if (o.Tipo == TipoOggetto.Meccanismo)
        {
            Sezione("Meccanismo");
            Numeri(("Ordine nella sequenza", o, nameof(o.Ordine)));
            Testo("Quando lo attivi al momento giusto", o, nameof(o.TestoAttivazione), 2);
            Nota("Il giocatore lo attiva con PREMI, SPINGI, TIRA, GIRA o USA. Testi e uscita dell'enigma si impostano nella stanza.");
        }
        if (o.Tipo == TipoOggetto.Fulcro)
        {
            Sezione("Fulcro magico");
            Numeri(("CA", o, nameof(o.FulcroCa)), ("PF", o, nameof(o.FulcroPf)), ("CD Arcano/Atletica", o, nameof(o.FulcroCd)));
            Testo("Quando si spezza", o, nameof(o.FulcroTesto), 2);
            Spunta("Spezzandolo, i non morti della stanza crollano", o, nameof(o.FulcroNonMorti));
            Scelta("Mostro legato", o, nameof(o.FulcroLegatoId), _doc.Avventura.TutteLeEntita().OfType<Mostro>().Select(m => new Voce(m.Id, m.Nome)), "(nessuno)");
            Testo("Cosa succede al mostro legato", o, nameof(o.FulcroTestoLegato), 2);
            Nota("Si spezza colpendolo (CA e PF) o con una prova di Arcano o Atletica. Il mostro legato dimezza i dadi del suo attacco a distanza (e non evoca più, se la sua evocazione dipende dal fulcro); se muore, il fulcro si spezza da solo.");
        }
        Sezione("Prova di abilità");
        Scelta("Il giocatore tenta una prova quando…", o, nameof(o.ProvaAzione), new[] { new Voce(AzioneProva.Nessuna, "nessuna prova"), new Voce(AzioneProva.Raccogliere, "lo raccoglie o lo fruga (PRENDI, CERCA, RACCOGLI)"), new Voce(AzioneProva.Calarsi, "ci entra o ci scende (SCENDI NEL…, ARRAMPICATI)"), new Voce(AzioneProva.Esaminare, "lo esamina o lo legge (prova di conoscenza)") });
        if (o.ProvaAzione != AzioneProva.Nessuna)
        {
            Scelta("Abilità", o, nameof(o.ProvaAbilita), VociAbilita);
            Scelta("oppure (si usa la migliore delle due)", o, nameof(o.ProvaAbilita2), VociAbilita, "(nessuna)");
            Numeri(("CD", o, nameof(o.ProvaCd)), ("Danni se fallisce: dadi", o, nameof(o.ProvaDanniN)), ("facce", o, nameof(o.ProvaDanniD)));
            Testo("Se riesce", o, nameof(o.ProvaSuccesso), 2);
            Testo("Se fallisce", o, nameof(o.ProvaFallimento), 2);
            Scelta("Premio (un oggetto messo dentro)", o, nameof(o.ProvaPremioId), o.Contenuto.Select(x => new Voce(x.Id, x.Nome)), "(nessuno)");
            var premioBtn = Pulsante("✚  Metti dentro il premio…", null); premioBtn.Click += (_, _) => ApriMenu(premioBtn, _azioni.VociAggiungi(o));
            Spunta("Il premio si ottiene anche fallendo", o, nameof(o.ProvaPremioSempre));
            Spunta("Anche l'incantesimo Mano magica fa ottenere il premio", o, nameof(o.ProvaManoMagica));
            Nota("La prova si tenta una volta sola. Il premio resta nascosto finché il giocatore non lo ottiene.");
        }
        Sezione("Altro");
        Spunta("Esaminarlo la prima volta dà l'Ispirazione eroica", o, nameof(o.DaIspirazione));
        if (o.DaIspirazione) Testo("Testo dell'Ispirazione", o, nameof(o.TestoIspirazione), 2);
        Scelta("Non si può prendere finché è vivo", o, nameof(o.CustoditoDaId), _doc.Avventura.TutteLeEntita().OfType<Mostro>().Select(m => new Voce(m.Id, m.Nome)), "(nessuno)");
        if (o.CustoditoDaId != null) Testo("Cosa succede se ci provi", o, nameof(o.TestoCustodito), 2);
        Testo("Codice Inform aggiuntivo (proprietà dell'oggetto, per esperti)", o, nameof(o.CodiceAggiuntivo), 3);
        Fondo(o);
    }

    private void MostraMostro(Mostro m)
    {
        Sezione("Comportamento");
        Scelta("Quando vede il personaggio…", m, nameof(m.Comportamento), new[]
        {
            new Voce(Comportamento.Ostile, "attacca subito (ostile)"), new Voce(Comportamento.Guardingo, "si può trattare (guardingo)"),
            new Voce(Comportamento.Dormiente, "resta immobile finché non lo provochi (dormiente)"), new Voce(Comportamento.Pacifico, "è amichevole (pacifico)"),
        });
        Testo("Grido quando ti vede (facoltativo)", m, nameof(m.Grido), 2);
        Sezione("Conversazione (PARLA CON)");
        if (m.Dialogo.Count == 0)
        {
            Nota("Un dialogo a scelta multipla: il personaggio dice qualcosa, il giocatore sceglie una risposta (anche con prove di abilità), " +
                 "e le battute possono dare oggetti, calmare, far attaccare, aprire passaggi o far vincere.");
            ToolTip.SetTip(Pulsante("💬  Crea un dialogo…", () => ApriDialogo(m)), "Apre l'editor del dialogo con una prima battuta da completare");
        }
        else
        {
            Nota($"{m.Dialogo.Count} battute, {m.Dialogo.Sum(n => n.Risposte.Count)} risposte. Apertura: «{Operazioni.Etichetta(m, m.Dialogo[0])[3..]}»");
            ToolTip.SetTip(Pulsante("💬  Modifica il dialogo…", () => ApriDialogo(m)), "Apre l'editor delle battute e delle risposte");
            ToolTip.SetTip(Pulsante("✖  Elimina il dialogo", () => { _doc.Modifica(() => m.Dialogo.Clear()); Mostra(); }), "Toglie tutta la conversazione (si può annullare)");
        }
        if (m.Dialogo.Count > 0 && m.Comportamento is Comportamento.Ostile or Comportamento.Dormiente)
            Nota("Attenzione: con questo comportamento non si potrà parlarci. Scegli «guardingo» o «pacifico».");
        if (m.Comportamento is Comportamento.Guardingo or Comportamento.Pacifico)
        {
            Sezione("Reazioni semplici");
            if (m.Dialogo.Count > 0) Nota("Con un dialogo, PARLA apre la conversazione; questi testi valgono per INTIMIDISCI, PERSUADI, INGANNA e PAGA.");
            if (m.Comportamento == Comportamento.Guardingo)
            {
                Testo("Saluto: cosa dice quando ti vede", m, nameof(m.Saluto), 2);
                Testo("Se le parole falliscono (poi attacca)", m, nameof(m.Ira), 2);
                Testo("Se lo convinci o lo paghi: cosa ti racconta", m, nameof(m.Informazioni), 3);
                Testo("Se lo intimidisci: come fugge", m, nameof(m.Fuga), 2);
            }
            Testo("Se gli riparli dopo", m, nameof(m.Parla), 2);
            if (m.Comportamento == Comportamento.Guardingo)
                Numeri(("CD Intimidire", m, nameof(m.CdIntimidire)), ("CD Persuadere", m, nameof(m.CdPersuadere)),
                       ("CD Ingannare", m, nameof(m.CdIngannare)), ("Prezzo (mo)", m, nameof(m.Prezzo)));
        }
        Sezione("Bottino");
        foreach (var o in m.Bottino)
        {
            var oo = o;
            Pulsante($"{Simboli.Simbolo(oo)}  {oo.Nome}", () => _doc.Selezione = oo);
        }
        var bottino = Pulsante("✚  Dagli un oggetto (si troverà perquisendolo)…", null);
        bottino.Click += (_, _) => ApriMenu(bottino, _azioni.VociAggiungi(m));

        // Le regole: chiuse all'inizio, il titolo riassume quello che c'è dentro
        Sezione("Statistiche", m, () => ModuloMostro.Statistiche(m), aperta: false);
        Numeri(("PF", m, nameof(m.PuntiFerita)), ("CA", m, nameof(m.ClasseArmatura)), ("Velocità", m, nameof(m.Velocita)),
               ("Distanza", m, nameof(m.Distanza)), ("Percezione", m, nameof(m.PercezionePassiva)), ("Iniziativa", m, nameof(m.Iniziativa)), ("GS", m, nameof(m.GradoSfida)));
        Etichetta("Modificatori ai tiri salvezza");
        Numeri(("FOR", m, nameof(m.TsForza)), ("DES", m, nameof(m.TsDestrezza)), ("COS", m, nameof(m.TsCostituzione)),
               ("INT", m, nameof(m.TsIntelligenza)), ("SAG", m, nameof(m.TsSaggezza)), ("CAR", m, nameof(m.TsCarisma)));
        Sezione("Mischia", m, () => ModuloMostro.Mischia(m), aperta: false);
        Testo("Con cosa attacca (con l'articolo: «la scimitarra»)", m, nameof(m.NomeAttacco));
        Numeri(("Bonus", m, nameof(m.BonusAttacco)), ("Dadi", m, nameof(m.DanniN)), ("Facce", m, nameof(m.DanniD)),
               ("+ Danni", m, nameof(m.BonusDanni)), ("Attacchi", m, nameof(m.NumeroAttacchi)));
        Scelta("Tipo di danno", m, nameof(m.TipoDanno), TipiDanno);
        Sezione("Distanza", m, () => ModuloMostro.Distanza(m), aperta: false);
        Testo("Con cosa (vuoto = nessuno)", m, nameof(m.NomeAttaccoDistanza));
        Numeri(("Bonus", m, nameof(m.BonusDistanza)), ("Dadi", m, nameof(m.DanniDistanzaN)), ("Facce", m, nameof(m.DanniDistanzaD)), ("+ Danni", m, nameof(m.BonusDanniDistanza)));
        Scelta("Tipo di danno", m, nameof(m.TipoDannoDistanza), TipiDanno);
        Sezione("Tratti, resistenze e immunità", "Tratti", aperta: false);
        Spunta("Non morto", m, nameof(m.NonMorto));
        Spunta("Umanoide", m, nameof(m.Umanoide));
        Spunta("Inorganico", m, nameof(m.Inorganico));
        Spunta("Fuga agile", m, nameof(m.FugaAgile));
        Spunta("Fugge se resta solo", m, nameof(m.Morale));
        Spunta("Tempra non morta", m, nameof(m.TempraNonMorta));
        foreach (var (titolo, get, set) in new (string, Func<int>, Action<int>)[]
        {
            ("Resistenze (danni dimezzati)", () => m.Resistenze, v => m.Resistenze = v),
            ("Vulnerabilità (danni raddoppiati)", () => m.Vulnerabilita, v => m.Vulnerabilita = v),
            ("Immunità (nessun danno)", () => m.Immunita, v => m.Immunita = v),
        })
        {
            Etichetta(titolo);
            var wp = new WrapPanel();
            foreach (var td in Enum.GetValues<TipoDanno>()) wp.Children.Add(Bit(td.ToString().ToLowerInvariant(), get, set, Catalogo.Bit(td)));
            _dove.Children.Add(wp);
        }
        Sezione("Morte");
        Testo("Cosa succede quando muore (facoltativo)", m, nameof(m.TestoMorte), 2);
        Testo("Come appare il corpo («giace a terra, privo di vita»)", m, nameof(m.Resti));
        Spunta("Sconfiggerlo fa salire di livello (tappa)", m, nameof(m.SaleDiLivello));

        Sezione("Speciali", m, () => ModuloMostro.Speciali(m), aperta: false);
        Spunta("In riserva: compare solo quando un altro mostro lo evoca", m, nameof(m.InRiserva));
        Testo("Sfida: al primo turno, se è lontano, fa questo e perde il turno", m, nameof(m.Sfida), 2);
        Evocati(m);
        if (m.EvocaIds.Count > 0)
        {
            Testo("Testo dell'evocazione", m, nameof(m.EvocaTesto), 2);
            Scelta("…solo finché è intatto il fulcro", m, nameof(m.EvocaFulcroId), _doc.Avventura.TutteLeEntita().OfType<Oggetto>().Where(x => x.Tipo == TipoOggetto.Fulcro).Select(x => new Voce(x.Id, x.Nome)), "(sempre)");
        }
        Numeri(("Incantesimo con TS: usi", m, nameof(m.IncantesimoUsi)), ("CD", m, nameof(m.IncantesimoCd)), ("Dadi", m, nameof(m.IncantesimoDanniN)), ("Facce", m, nameof(m.IncantesimoDanniD)));
        if (m.IncantesimoUsi > 0)
        {
            Scelta("Tiro salvezza su", m, nameof(m.IncantesimoTs), Enum.GetValues<Caratteristica>().Select(c => new Voce(c, c.ToString().ToLowerInvariant())));
            Scelta("Tipo di danno", m, nameof(m.IncantesimoTipo), TipiDanno);
            Spunta("Avvelena chi lo subisce", m, nameof(m.IncantesimoAvvelena));
            Testo("Testo dell'incantesimo", m, nameof(m.IncantesimoTesto), 2);
        }
        Numeri(("Ritirata magica dalla mischia: usi", m, nameof(m.RitirataUsi)));
        if (m.RitirataUsi > 0) Testo("Testo della ritirata", m, nameof(m.RitirataTesto), 2);
        Nota("Ogni turno il mostro prova, in quest'ordine: sfida, evocazione, ritirata (se è in mischia, una volta su tre), incantesimo; altrimenti attacca normalmente.");
        Testo("Codice Inform aggiuntivo (proprietà del mostro, per esperti)", m, nameof(m.CodiceAggiuntivo), 3);
        FineSezioni();
        Fondo(m);
    }

    private void MostraTrappola(Trappola t)
    {
        var stanza = _azioni.StanzaDi(t);
        Sezione("La trappola");
        var uscite = stanza == null ? DirezioniUtil.Tutte.ToList() : _doc.Avventura.UsciteDi(stanza).Select(c => Avventura.DirezioneDa(c, stanza)).ToList();
        if (!uscite.Contains(t.Direzione)) uscite.Add(t.Direzione);
        Scelta("Protegge l'uscita verso", t, nameof(t.Direzione), uscite.Select(d => new Voce(d, d.Nome())));
        Numeri(("CD scoprirla", t, nameof(t.CdPercezione)), ("CD disinnescarla", t, nameof(t.CdDisinnesco)), ("CD tiro salvezza", t, nameof(t.CdTiroSalvezza)));
        Scelta("Tiro salvezza su", t, nameof(t.TiroSalvezza), Enum.GetValues<Caratteristica>().Select(c => new Voce(c, c.ToString())));
        Numeri(("Dadi", t, nameof(t.DanniN)), ("Facce", t, nameof(t.DanniD)), ("CD veleno", t, nameof(t.CdVeleno)));
        Scelta("Tipo di danno", t, nameof(t.TipoDanno), TipiDanno);
        Testo("Quando viene scoperta", t, nameof(t.TestoTrovata), 2);
        Testo("Quando scatta", t, nameof(t.TestoScatto), 2);
        Fondo(t);
    }

    private void Fondo(Entita e)
    {
        FineSezioni();
        var riga = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 14, 0, 0) };
        var dup = new Button { Content = "⧉  Duplica" };
        dup.Click += (_, _) => _azioni.Duplica(e);
        var del = new Button { Content = "✖  Elimina" };
        del.Click += (_, _) => _azioni.Elimina(e);
        riga.Children.Add(dup); riga.Children.Add(del);
        _dove.Children.Add(riga);
    }

    private IEnumerable<Voce> Chiavi() => _doc.Avventura.TutteLeEntita().OfType<Oggetto>().Where(o => o.Tipo == TipoOggetto.Chiave)
        .Select(o => new Voce(o.Id, $"{o.Nome}  ({NomeStanza(o)})"));

    private static readonly Voce[] VociAbilita = Enum.GetValues<Abilita>().Select(x => new Voce(x, x.Nome())).ToArray();
    private static readonly Voce[] Generi = { new(Genere.Maschile, "maschile"), new(Genere.Femminile, "femminile") };
    private static readonly Voce[] TipiDanno = Enum.GetValues<TipoDanno>().Select(t => new Voce(t, t.ToString().ToLowerInvariant())).ToArray();

    private static void ApriMenu(Control origine, IEnumerable<Control> voci)
    {
        var menu = new ContextMenu();
        foreach (var v in voci) menu.Items.Add(v);
        menu.Open(origine);
    }

    // ==================================================================
    //  Mattoncini del modulo (lettura/scrittura via reflection)
    // ==================================================================

    private static PropertyInfo Prop(object o, string nome) => o.GetType().GetProperty(nome) ?? throw new ArgumentException(nome);

    private void Titolo(string t)
    {
        // titolo inciso: luce sotto, rosso scuro sopra
        var g = new Panel { Margin = new Thickness(0, 6, 0, 2) };
        ToolTip.SetTip(g, t);
        g.Children.Add(new TextBlock { Text = t, FontFamily = Tema.Titoli, FontSize = 19, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap,
                                       Foreground = Tema.TitoloProprietaOmbra, Margin = new Thickness(0, 1.2, 0, 0) });
        g.Children.Add(new TextBlock { Text = t, FontFamily = Tema.Titoli, FontSize = 19, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap, Foreground = Tema.TitoloProprieta });
        _dove.Children.Add(g);
        _dove.Children.Add(Fregio());
    }

    private void NuovoDettaglio(Stanza s)
    {
        var d = new DettaglioScena();
        _dettagliAperti.Add(d);
        _doc.Modifica(() => s.Dettagli.Add(d));
        Mostra();
    }

    /// <summary>Chiude la sezione corrente: quello che segue va in fondo al pannello, sempre visibile.</summary>
    private void FineSezioni() => _dove = _p;

    /// <summary>«Usato da»: chi richiama l'elemento (porte, reazioni, dialoghi, vittoria…); un clic porta lì.</summary>
    private void SezioneUsatoDa(object elemento)
    {
        var usi = Riferimenti.Di(_doc.Avventura, elemento);
        Sezione("Usato da");
        if (usi.Count == 0) { Nota("Nessun altro elemento lo richiama."); FineSezioni(); return; }
        foreach (var u in usi)
        {
            var uu = u;
            var nome = new TextBlock { Text = "• " + VisitaModello.NomeElemento(_doc.Avventura, u.Elemento), Foreground = Tema.Inchiostro, TextDecorations = TextDecorations.Underline, TextWrapping = TextWrapping.Wrap, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
            ToolTip.SetTip(nome, "Clic per andare all'elemento");
            nome.PointerReleased += (_, _) => _doc.Selezione = uu.Elemento;
            _dove.Children.Add(nome);
            _dove.Children.Add(new TextBlock { Text = "   " + u.Descrizione, Foreground = Tema.Nota, FontSize = 11.5, TextWrapping = TextWrapping.Wrap });
        }
        FineSezioni();
    }

    private static string TitoloDettaglio(DettaglioScena d) => string.IsNullOrWhiteSpace(d.Parole) ? "(nuovo dettaglio)" : d.Parole;

    /// <summary>Una sezione il cui titolo riassume i valori di <paramref name="fonte"/> e li segue mentre cambiano.</summary>
    private void Sezione(string chiave, INotifyPropertyChanged fonte, Func<string> titolo, bool aperta)
    {
        Sezione(titolo(), chiave, aperta);
        var testa = _testaSezione!;
        PropertyChangedEventHandler h = (_, _) => testa.Text = titolo();
        fonte.PropertyChanged += h;
        _pulizia += () => fonte.PropertyChanged -= h;
    }

    private TextBlock? _testaSezione;

    private void Sezione(string testo, string? nome = null, bool aperta = true)
    {
        var chiave = (_doc.Selezione?.GetType().Name ?? nameof(Avventura)) + "/" + (nome ?? testo);
        FineSezioni();
        _dove.Children.Add(new Border { Child = Fregio(), Margin = new Thickness(0, 8, 0, 0) }); // separatore del tema
        _testaSezione = new TextBlock { Text = testo, FontFamily = Tema.Titoli, FontSize = Tema.Pergamena ? 13.5 : 12.5, FontWeight = FontWeight.Bold, Foreground = Tema.Pergamena ? Tema.Rosso : Tema.Studio ? Tema.Risorsa("Accento") : Tema.Oro, TextWrapping = TextWrapping.Wrap };
        _dove = Gruppo(_testaSezione, _sezioni.GetValueOrDefault(chiave, aperta), ora => _sezioni[chiave] = ora);
    }

    /// <summary>Sottosezione di un dettaglio della scena: il titolo segue le parole mentre si scrive.</summary>
    private StackPanel GruppoDettaglio(DettaglioScena d)
    {
        var testa = new TextBlock { Text = TitoloDettaglio(d), FontWeight = FontWeight.SemiBold, Foreground = Tema.Inchiostro, TextTrimming = TextTrimming.CharacterEllipsis };
        PropertyChangedEventHandler h = (_, _) => testa.Text = TitoloDettaglio(d);
        d.PropertyChanged += h;
        _pulizia += () => d.PropertyChanged -= h;
        return Gruppo(testa, _dettagliAperti.Contains(d), aperto => { if (aperto) _dettagliAperti.Add(d); else _dettagliAperti.Remove(d); });
    }

    /// <summary>Aggiunge in _dove un gruppo richiudibile e restituisce il pannello del suo contenuto.</summary>
    private StackPanel Gruppo(TextBlock testa, bool aperto, Action<bool> cambiato)
    {
        var corpo = new StackPanel { Margin = new Thickness(6, 0, 2, 4) };
        var esp = new Expander { Header = testa, Content = corpo, IsExpanded = aperto, Margin = new Thickness(0, 8, 0, 0), HorizontalAlignment = HorizontalAlignment.Stretch };
        esp.PropertyChanged += (_, e) => { if (e.Property == Expander.IsExpandedProperty) cambiato(esp.IsExpanded); };
        _dove.Children.Add(esp);
        return corpo;
    }

    /// <summary>Divisore ornamentale: filo d'oro che sfuma ai lati con una losanga al centro.</summary>
    private static Control Fregio()
    {
        var g = new Panel { Height = 9, Margin = new Thickness(0, 1, 0, 3), IsHitTestVisible = false };
        var filo = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative) };
        var c = Tema.FregioFilo;
        filo.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, c.R, c.G, c.B), 0));
        filo.GradientStops.Add(new GradientStop(c, 0.25));
        filo.GradientStops.Add(new GradientStop(c, 0.75));
        filo.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, c.R, c.G, c.B), 1));
        g.Children.Add(new Border { Height = 1, Background = filo, VerticalAlignment = VerticalAlignment.Center });
        g.Children.Add(new Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse("M 0 4.5 L 4.5 0 L 9 4.5 L 4.5 9 Z"), Fill = Tema.Pergamena ? Tema.SmussoOro : Tema.Studio ? Tema.Risorsa("Spettro") : Tema.Risorsa("Accento"),
            Stroke = Tema.FregioBordo, StrokeThickness = 0.8, HorizontalAlignment = HorizontalAlignment.Center,
        });
        return g;
    }

    /// <summary>Un'etichetta con un piccolo comando a destra (ingrandire un testo, togliere un effetto).</summary>
    private void Etichetta(string testo, string simbolo, string suggerimento, Action azione)
    {
        var riga = new DockPanel();
        var b = new TextBlock { Text = simbolo, FontSize = 11.5, Foreground = Tema.Inchiostro, Margin = new Thickness(8, 6, 2, 2), VerticalAlignment = VerticalAlignment.Bottom, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
        ToolTip.SetTip(b, suggerimento);
        b.PointerReleased += (_, _) => azione();
        DockPanel.SetDock(b, Dock.Right);
        riga.Children.Add(b);
        var tb = new TextBlock { Text = testo, FontSize = 12, FontStyle = FontStyle.Italic, Foreground = Tema.Nota, Margin = new Thickness(0, 7, 0, 2), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Bottom };
        ToolTip.SetTip(tb, testo);
        riga.Children.Add(tb);
        _dove.Children.Add(riga);
    }

    private void Etichetta(string t)
    {
        if (t.Length == 0) return;
        var tb = new TextBlock { Text = t, FontSize = 12, FontStyle = FontStyle.Italic, Foreground = Tema.Nota, Margin = new Thickness(0, 7, 0, 2), TextWrapping = TextWrapping.Wrap };
        ToolTip.SetTip(tb, t);
        _dove.Children.Add(tb);
    }

    private void Nota(string t) => _dove.Children.Add(new TextBlock { Text = t, TextWrapping = TextWrapping.Wrap, FontStyle = FontStyle.Italic, FontSize = 11.5, Foreground = Tema.Nota, Margin = new Thickness(0, 3, 0, 0) });

    private TextBox Testo(string etichetta, object fonte, string prop, int righe = 1)
    {
        var pi = Prop(fonte, prop);
        var tb = new TextBox { Text = pi.GetValue(fonte) as string ?? "" };
        if (righe > 1) Etichetta(etichetta, "⤢ ingrandisci", "Scrivi in una finestra grande", () => Ingrandisci(etichetta, tb));
        else Etichetta(etichetta);
        if (righe > 1) { tb.AcceptsReturn = true; tb.TextWrapping = TextWrapping.Wrap; tb.MinHeight = 20 * righe; tb.MaxHeight = 170; }   // i testi lunghi scorrono dentro la casella
        tb.GotFocus += (_, _) => _doc.Istantanea();
        tb.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty && (string?)pi.GetValue(fonte) != tb.Text) pi.SetValue(fonte, tb.Text ?? ""); };
        ToolTip.SetTip(tb, Suggerimento(etichetta, fonte, prop));
        _dove.Children.Add(tb);
        return tb;
    }

    /// <summary>Apre il testo in una finestra grande; con OK torna nella casella (e si annulla con Ctrl+Z).</summary>
    private async void Ingrandisci(string etichetta, TextBox tb)
    {
        var f = new FinestraTesto(etichetta, tb.Text ?? "");
        await f.ShowDialog(_finestra);
        if (!f.Confermato || f.Testo == tb.Text) return;
        _doc.Istantanea();
        tb.Text = f.Testo;
    }

    private CheckBox Spunta(string testo, object fonte, string prop)
    {
        var pi = Prop(fonte, prop);
        var cb = new CheckBox { Content = testo, IsChecked = (bool)pi.GetValue(fonte)!, Margin = new Thickness(0, 4, 0, 0) };
        cb.IsCheckedChanged += (_, _) => { if (Equals(pi.GetValue(fonte), cb.IsChecked == true)) return; _doc.Istantanea(); pi.SetValue(fonte, cb.IsChecked == true); };
        ToolTip.SetTip(cb, Suggerimento(testo, fonte, prop));
        _dove.Children.Add(cb);
        return cb;
    }

    /// <summary>I mostri in riserva che il mostro evoca, tutti insieme: una casella per ciascuno.</summary>
    private void Evocati(Mostro m)
    {
        Etichetta("Evoca una volta, tutti insieme, i mostri in riserva");
        var riserva = _doc.Avventura.TutteLeEntita().OfType<Mostro>().Where(x => x.InRiserva && x != m).ToList();
        if (riserva.Count == 0)
        {
            Nota("Nessun mostro in riserva. Aggiungi il mostro da evocare e spunta «In riserva»; per evocarne più d'uno (un negromante con cinque scheletri) duplicalo.");
            return;
        }
        var sp = new StackPanel();
        foreach (var x in riserva)
        {
            var cb = new CheckBox { Content = Gemelli.NomeMostrato(_doc.Avventura, x), IsChecked = m.EvocaIds.Contains(x.Id), Margin = new Thickness(0, 2, 0, 0) };
            cb.IsCheckedChanged += (_, _) =>
            {
                _doc.Istantanea();
                var l = new List<string>(m.EvocaIds);
                if (cb.IsChecked == true) { if (!l.Contains(x.Id)) l.Add(x.Id); } else l.Remove(x.Id);
                m.EvocaIds = l;
            };
            sp.Children.Add(cb);
        }
        _dove.Children.Add(sp);

        // altre copie in un colpo: un pulsante per ogni tipo di mostro in riserva
        Etichetta("Aggiungi altre copie in riserva");
        var quante = new ComboBox { ItemsSource = Enumerable.Range(1, 10).ToList(), SelectedIndex = 0, Width = 70, Margin = new Thickness(0, 0, 8, 4) };
        var riga = new WrapPanel();
        riga.Children.Add(quante);
        foreach (var modello in riserva.DistinctBy(x => x.Nome))
        {
            var b = new Button { Content = $"✚  {modello.Nome}", Margin = new Thickness(0, 0, 6, 4) };
            ToolTip.SetTip(b, $"Aggiunge le copie di «{modello.Nome}», già in riserva ed evocate da «{m.Nome}»");
            b.Click += (_, _) => _azioni.AggiungiEvocati(m, modello, quante.SelectedIndex + 1);
            riga.Children.Add(b);
        }
        _dove.Children.Add(riga);
    }

    private CheckBox Bit(string testo, Func<int> get, Action<int> set, int bit)
    {
        var cb = new CheckBox { Content = testo, IsChecked = (get() & bit) != 0, Margin = new Thickness(0, 0, 10, 0) };
        cb.IsCheckedChanged += (_, _) => { _doc.Istantanea(); set(cb.IsChecked == true ? get() | bit : get() & ~bit); };
        return cb;
    }

    private ComboBox Scelta(string etichetta, object fonte, string prop, IEnumerable<Voce> voci, string? nessuna = null)
    {
        Etichetta(etichetta);
        var pi = Prop(fonte, prop);
        var lista = voci.ToList();
        if (nessuna != null) lista.Insert(0, new Voce(null, nessuna));
        var attuale = pi.GetValue(fonte);
        var mostrate = lista;   // con il filtro: le voci che corrispondono, più quella scelta
        var cb = new ComboBox { ItemsSource = lista.Select(v => v.Testo).ToList(), HorizontalAlignment = HorizontalAlignment.Stretch,
                                SelectedIndex = lista.FindIndex(v => Equals(v.Valore, attuale)) };
        if (lista.Count > 12)
        {
            var filtro = new TextBox { Watermark = "🔍  filtra l'elenco…", FontSize = 12, Margin = new Thickness(0, 2, 0, 2) };
            ToolTip.SetTip(filtro, "Scrivi per filtrare l'elenco qui sotto; Invio lo apre");
            filtro.PropertyChanged += (_, e) =>
            {
                if (e.Property != TextBox.TextProperty) return;
                var f = (filtro.Text ?? "").Trim();
                var ora = pi.GetValue(fonte);
                mostrate = lista.Where(v => Equals(v.Valore, ora) || Operazioni.Corrisponde(v.Testo, f)).ToList();
                cb.ItemsSource = mostrate.Select(v => v.Testo).ToList();
                cb.SelectedIndex = mostrate.FindIndex(v => Equals(v.Valore, ora));
            };
            filtro.KeyDown += (_, e) =>
            {
                if (e.Key == Avalonia.Input.Key.Enter) { cb.Focus(); cb.IsDropDownOpen = true; e.Handled = true; }
                else if (e.Key == Avalonia.Input.Key.Escape) { filtro.Text = ""; e.Handled = true; }
            };
            _dove.Children.Add(filtro);
        }
        cb.SelectionChanged += (_, _) =>
        {
            if (cb.SelectedIndex < 0 || cb.SelectedIndex >= mostrate.Count) return;
            var v = mostrate[cb.SelectedIndex].Valore;
            if (Equals(pi.GetValue(fonte), v)) return;
            _doc.Istantanea();
            pi.SetValue(fonte, v);
        };
        var base_ = Suggerimento(etichetta, fonte, prop);
        void Tip() => ToolTip.SetTip(cb, cb.SelectedIndex >= 0 && cb.SelectedIndex < mostrate.Count ? $"{base_}\n\nScelta attuale: {mostrate[cb.SelectedIndex].Testo}" : base_);
        Tip();
        cb.SelectionChanged += (_, _) => Tip();
        _dove.Children.Add(cb);
        return cb;
    }

    private void Numeri(params (string Etichetta, object Fonte, string Prop)[] campi)
    {
        var w = new WrapPanel();
        foreach (var (et, fonte, prop) in campi)
        {
            var pi = Prop(fonte, prop);
            var sp = new StackPanel { Margin = new Thickness(0, 0, 10, 0) };
            if (et.Length > 0) sp.Children.Add(new TextBlock { Text = et, FontSize = 12, FontStyle = FontStyle.Italic, Foreground = Tema.Nota, Margin = new Thickness(0, 6, 0, 1), TextWrapping = TextWrapping.Wrap, MaxWidth = 150 });
            var tb = new TextBox { Width = 78, Text = pi.GetValue(fonte)?.ToString() ?? "0", HorizontalContentAlignment = HorizontalAlignment.Right };
            ToolTip.SetTip(tb, Suggerimento(et, fonte, prop));
            tb.GotFocus += (_, _) => _doc.Istantanea();
            tb.PropertyChanged += (_, e) =>
            {
                if (e.Property != TextBox.TextProperty) return;
                if (int.TryParse(tb.Text, out var n) && !Equals(pi.GetValue(fonte), n)) pi.SetValue(fonte, n);
            };
            sp.Children.Add(tb);
            w.Children.Add(sp);
        }
        _dove.Children.Add(w);
    }

    private async void ApriDialogo(Mostro m)
    {
        await new FinestraDialogo(_doc, m).ShowDialog(_finestra);
        Mostra();
    }

    private Button Pulsante(string testo, Action? azione)
    {
        var b = new Button { Content = testo, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 3, 0, 0) };
        if (azione != null) b.Click += (_, _) => azione();
        _dove.Children.Add(b);
        return b;
    }
}
