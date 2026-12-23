using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>I pannelli Proprietà delle avventure classiche: avventura, stanza, uscita, cose, personaggi e reazioni.</summary>
public sealed partial class EditorProprieta
{
    /// <summary>Reazioni e argomenti aperti nel pannello (restano aperti quando il pannello si ricostruisce).</summary>
    private readonly HashSet<object> _vociAperte = new();

    /// <summary>Apre una reazione o un argomento (per le schermate del manuale).</summary>
    public void ApriVoce(object voce) => _vociAperte.Add(voce);

    private static IEnumerable<Voce> V(IEnumerable<(string? Id, string Testo)> voci) => voci.Select(v => new Voce(v.Id, v.Testo));

    private void MostraAvventuraClassica(Avventura a)
    {
        Osserva(a); Osserva(a.Vittoria);
        Titolo("📜  Avventura classica");
        Testo("Titolo", a, nameof(a.Titolo));
        Testo("Sottotitolo", a, nameof(a.Sottotitolo));
        Testo("Autore", a, nameof(a.Autore));
        Riferimento("Stanza iniziale", a, nameof(a.StanzaInizialeId), a.Stanze.Select(s => new Voce(s.Id, s.Nome)));
        Spunta("Elenca le uscite in fondo a ogni descrizione", a, nameof(a.MostraUscite));

        Sezione("Testi");
        Testo("Introduzione (all'inizio, prima della prima stanza)", a, nameof(a.Introduzione), righe: 5);
        Testo("Epilogo (quando il giocatore vince)", a, nameof(a.Epilogo), righe: 4);

        Sezione("Vittoria e punteggio");
        Scelta("Il giocatore vince quando…", a.Vittoria, nameof(CondizioneVittoria.Tipo), ModuloClassico.Vittorie.Select(v => new Voce(v.Valore, v.Testo)));
        if (a.Vittoria.Tipo == TipoVittoria.RaggiungereStanza)
            Riferimento("Stanza da raggiungere", a.Vittoria, nameof(CondizioneVittoria.BersaglioId), a.Stanze.Select(s => new Voce(s.Id, s.Nome)));
        else if (a.Vittoria.Tipo == TipoVittoria.PrendereOggetto)
            Riferimento("Cosa da prendere", a.Vittoria, nameof(CondizioneVittoria.BersaglioId), V(ModuloClassico.Cose(a)));
        if (a.Vittoria.Tipo == TipoVittoria.DaUnaReazione)
            Nota("Nella reazione che chiude l'avventura scegli «il giocatore vince» in «E poi».");
        Nota(ModuloClassico.NotaPunteggio(a));

        Sezione("Avanzate");
        Testo("Codice Inform aggiunto in fondo al gioco (routine, oggetti, grammatica: per esperti)", a, nameof(a.CodiceAggiuntivo), righe: 4);
        FineSezioni();
        Nota("Un'avventura classica non ha dadi né combattimenti: il giocatore esplora, esamina, usa le cose e parla con i personaggi. " +
             "Gli enigmi si costruiscono con le reazioni di cose, personaggi e stanze.");
    }

    private void MostraStanzaClassica(Stanza s)
    {
        Osserva(s);
        Titolo("▢  Stanza");
        Nome("Nome", s, nameof(s.Nome));
        Testo("Descrizione", s, nameof(s.Descrizione), righe: 6);
        Nota("Descrivi ciò che il giocatore vede. Le cose citate qui vanno aggiunte come dettagli della scena o come cose «di scenario».");
        Testo("Testo del primo ingresso (facoltativo)", s, nameof(s.TestoPrimoIngresso), righe: 3);
        Spunta("Buia: serve una fonte di luce accesa", s, nameof(s.Buia));
        Numeri(("Punti la prima volta che ci entra", s, nameof(s.Punti)));

        SezioneDettagli(s);
        SezioneReazioni(s);
        SezioneTestiDopo(s);

        Sezione("Avanzate");
        Testo("Uscite bloccate: una per riga, «sud: Il mare è troppo agitato.»", s, nameof(s.UsciteBloccate), righe: 2);
        Testo("Codice Inform aggiuntivo (proprietà della stanza, per esperti)", s, nameof(s.CodiceAggiuntivo), righe: 3);

        SezioneUscite(s);
        Sezione("Contenuto");
        var aggiungi = Pulsante("✚  Aggiungi una cosa o un personaggio…", null);
        aggiungi.Click += (_, _) => ApriMenuAggiungi(aggiungi, s);
        foreach (var e in s.Contenuto.SelectMany(x => x.ConDiscendenti()))
        {
            var en = e;
            Pulsante($"{Icone.Simbolo(en)}  {en.Nome}", () => _doc.Selezione = en).HorizontalContentAlignment = HorizontalAlignment.Left;
        }
        if (_doc.Avventura.StanzaInizialeId != s.Id)
            Pulsante("★  Fai partire l'avventura da qui", () => _azioni.ImpostaIniziale(s));
    }

    private void MostraCollegamentoClassico(Collegamento c)
    {
        Osserva(c);
        var a = _doc.Avventura;
        var da = a.TrovaStanza(c.DaStanzaId); var verso = a.TrovaStanza(c.AStanzaId);
        Titolo("⇄  Uscita");
        Nota($"Da «{da?.Nome}» a «{verso?.Nome}».");
        Scelta("Direzione (da «" + da?.Nome + "»)", c, nameof(c.Direzione), DirezioniUtil.Tutte.Select(d => new Voce(d, d.Nome())));
        Spunta("Solo andata (non si può tornare indietro)", c, nameof(c.SoloAndata));
        Spunta("Bloccata: si apre solo con una reazione", c, nameof(c.Bloccata));
        if (c.Bloccata)
        {
            Testo("Cosa dice il gioco finché è bloccata", c, nameof(c.TestoBloccata), righe: 2);
            Nota("Scegli questa uscita in «Apre l'uscita» di una reazione: per esempio quando il giocatore dà la lettera al guardiano.");
        }

        Sezione("Porta");
        var haPorta = new CheckBox { Content = "C'è una porta", IsChecked = c.Porta != null };
        haPorta.Click += (_, _) => _azioni.ImpostaPorta(c, haPorta.IsChecked == true);
        _dove.Children.Add(haPorta);
        if (c.Porta is { } p)
        {
            Osserva(p);
            Testo("Nome della porta", p, nameof(p.Nome));
            Scelta("Genere", p, nameof(p.Genere), Generi);
            Testo("Descrizione (facoltativa)", p, nameof(p.Descrizione), righe: 2);
            Spunta("Aperta all'inizio", p, nameof(p.Aperta));
            Spunta("Chiusa a chiave", p, nameof(p.ChiusaAChiave));
            Riferimento("Chiave che la apre", p, nameof(p.ChiaveId), V(ModuloClassico.Cose(a)), nessuna: "(nessuna)");
        }
        FineSezioni();
        Pulsante("✖  Elimina questa uscita", () => _azioni.Elimina(c));
    }

    private void MostraCosa(Cosa c)
    {
        Nota($"Tipo di partenza: {NomiCosa.Nome(c.Tipo)}. Le caselle qui sotto decidono come si comporta.");
        Numeri(("Punti quando la prende", c, nameof(c.Punti)));

        Sezione("Nella stanza");
        Testo("Come appare nella stanza (facoltativo: «Sul tavolo c'è una lampada.»)", c, nameof(c.DescrizioneIniziale), righe: 2);
        Spunta("Nascosta: non compare nell'elenco della stanza", c, nameof(c.Nascosta));
        Spunta("All'inizio non c'è: la fa comparire una reazione", c, nameof(c.Assente));

        Sezione("Come si comporta");
        Spunta("Fissa: non si può prendere", c, nameof(c.Fissa));
        if (c.Fissa) Testo("Cosa risponde se si prova a prenderla", c, nameof(c.TestoFissa));
        Spunta("Scenario: fa parte della stanza (non elencata, non si prende)", c, nameof(c.Scenario));
        Spunta("Contenitore: ci si mettono le cose dentro", c, nameof(c.Contenitore));
        Spunta("Ripiano: ci si appoggiano le cose sopra", c, nameof(c.Ripiano));
        Spunta("Si apre e si chiude", c, nameof(c.Apribile));
        if (c.Apribile)
        {
            Spunta("Aperta all'inizio", c, nameof(c.Aperta));
            Spunta("Chiusa a chiave", c, nameof(c.ChiusaAChiave));
            if (c.ChiusaAChiave) Riferimento("Chiave che la apre", c, nameof(c.ChiaveId), V(ModuloClassico.Cose(_doc.Avventura).Where(x => x.Id != c.Id)), nessuna: "(nessuna)");
        }
        if (c.Contenitore) Spunta("Trasparente: si vede cosa c'è dentro anche da chiusa", c, nameof(c.Trasparente));
        Spunta("Ci si può entrare o salire sopra", c, nameof(c.Entrabile));
        Spunta("Fa luce", c, nameof(c.Luce));
        Spunta("Si accende e si spegne", c, nameof(c.Accendibile));
        if (c.Accendibile) Spunta("Accesa all'inizio", c, nameof(c.Accesa));
        if (c.Luce && c.Accendibile) Nota("Fa luce solo quando è accesa.");
        Spunta("Si può indossare", c, nameof(c.Indossabile));
        Spunta("Si può mangiare", c, nameof(c.Commestibile));
        if (c.Commestibile) Testo("Cosa si prova a mangiarla (facoltativo)", c, nameof(c.TestoMangia));
        Spunta("Si può bere", c, nameof(c.Bevibile));

        if (c.PuoContenere)
        {
            Sezione(c.Ripiano ? "Sopra" : "Dentro");
            var aggiungi = Pulsante(c.Ripiano ? "✚  Metti sopra una cosa…" : "✚  Metti dentro una cosa…", null);
            aggiungi.Click += (_, _) => ApriMenuAggiungi(aggiungi, c);
            foreach (var x in c.Contenuto)
            {
                var xx = x;
                Pulsante($"{Icone.Simbolo(xx)}  {xx.Nome}", () => _doc.Selezione = xx).HorizontalContentAlignment = HorizontalAlignment.Left;
            }
        }
        SezioneReazioni(c);
        SezioneTestiDopo(c);
        Sezione("Avanzate");
        Testo("Codice Inform aggiuntivo (proprietà dell'oggetto, per esperti)", c, nameof(c.CodiceAggiuntivo), righe: 3);
        FondoEntita(c);
    }

    private void MostraPersona(Persona p)
    {
        Testo("Come appare nella stanza (facoltativo: «Il guardiano russa sulla branda.»)", p, nameof(p.DescrizioneIniziale), righe: 2);

        Sezione("Conversazione");
        Testo("Quando il giocatore gli parla (PARLA CON …)", p, nameof(p.Saluto), righe: 2);
        Testo("Risposta alle domande che non conosce", p, nameof(p.RispostaGenerica), righe: 2);
        Nota("Il giocatore fa domande con CHIEDI A … DI …, oppure DOMANDA A … DEL …. Ogni argomento ha le sue parole.");
        foreach (var x in p.Argomenti.ToList())
        {
            Osserva(x);
            var sezione = _dove;
            _dove = GruppoVoce(x, () => string.IsNullOrWhiteSpace(x.Parole) ? "(nuovo argomento)" : "su «" + x.Parole + "»");
            Testo("Parole (separate da virgole): «faro, lanterna, luce»", x, nameof(x.Parole));
            Testo("Risposta", x, nameof(x.Risposta), righe: 3);
            Numeri(("Punti la prima volta", x, nameof(x.Punti)));
            var xx = x;
            Pulsante("✖  Elimina questo argomento", () => { _doc.Modifica(() => p.Argomenti.Remove(xx)); Mostra(); });
            _dove = sezione;
        }
        Pulsante("✚  Aggiungi un argomento", () =>
        {
            var x = new Argomento();
            _vociAperte.Add(x);
            _doc.Modifica(() => p.Argomenti.Add(x));
            Mostra();
        });

        Sezione("Cose che porta con sé");
        var aggiungi = Pulsante("✚  Dagli una cosa…", null);
        aggiungi.Click += (_, _) => ApriMenuAggiungi(aggiungi, p);
        foreach (var x in p.Contenuto)
        {
            var xx = x;
            Pulsante($"{Icone.Simbolo(xx)}  {xx.Nome}", () => _doc.Selezione = xx).HorizontalContentAlignment = HorizontalAlignment.Left;
        }
        Nota("Le cose che porta si vedono ma non si possono prendere: falle dare al giocatore con una reazione.");

        SezioneReazioni(p);
        SezioneTestiDopo(p);
        Sezione("Avanzate");
        Testo("Codice Inform aggiuntivo (proprietà del personaggio, per esperti)", p, nameof(p.CodiceAggiuntivo), righe: 3);
        FondoEntita(p);
    }

    /// <summary>Le reazioni: «quando il giocatore fa questo, succede quello».</summary>
    private void SezioneReazioni(object proprietario)
    {
        var a = _doc.Avventura;
        var reazioni = ModuloClassico.Reazioni(proprietario);
        Sezione($"Reazioni ({reazioni.Count})", "Reazioni");
        Nota(proprietario switch
        {
            Stanza => "Cosa succede quando il giocatore fa qualcosa in questa stanza, senza nominare un oggetto (SALTA, ASCOLTA, PREGA…).",
            Persona => "Cosa succede quando il giocatore dà o mostra qualcosa al personaggio, lo esamina, lo sveglia…",
            _ => "Cosa succede quando il giocatore fa qualcosa con questa cosa: è così che si costruiscono gli enigmi.",
        });
        foreach (var r in reazioni.ToList())
        {
            Osserva(r);
            var sezione = _dove;
            _dove = GruppoVoce(r, () => ModuloClassico.Titolo(a, r));
            // la reazione corta: azione, risposta e solo le condizioni e gli effetti usati
            Scelta("Quando il giocatore vuole…", r, nameof(r.Azione), ModuloClassico.Azioni(proprietario).Select(x => new Voce(x, ModuloClassico.NomeAzione(x))));
            if (r.Azione == AzioneReazione.Personalizzata)
            {
                Testo("Parole del comando nuovo, separate da virgole: «suona, rintocca»", r, nameof(r.Verbo));
                Nota("Il giocatore potrà scriverle da sole o seguite dal nome: SUONA, SUONA LA CAMPANA.");
            }
            if (r.Azione == AzioneReazione.Dire)
            {
                Testo("Le parole da dire (più frasi giuste? separale con una virgola): «apriti sesamo, sesamo»", r, nameof(r.Verbo));
                Nota(proprietario is Persona
                    ? "Il giocatore le dice al personaggio: DI' APRITI SESAMO AL GUARDIANO, oppure DI' APRITI SESAMO davanti a lui. Maiuscole, virgolette, articoli e punteggiatura non contano."
                    : "Il giocatore può scriverle da sole (APRITI SESAMO) o con DI', DIGITA, PRONUNCIA (DI' APRITI SESAMO, DIGITA 4721). Maiuscole, virgolette, articoli e punteggiatura non contano.");
            }
            if (ModuloClassico.EtichettaCon(r.Azione) is { } et)
            {
                Riferimento(et, r, nameof(r.ConId), V(ModuloClassico.Cose(a)), nessuna: "(una qualsiasi)");
                Spunta("Poi quella cosa sparisce (biscotti mangiati, moneta spesa)", r, nameof(r.ConsumaCon));
            }
            CampiReazione(a, r, condizioni: true);
            if (r.RichiedeId != null || r.DopoId != null)
                Testo("Altrimenti il gioco risponde (vuoto = risposta normale)", r, nameof(r.TestoSeManca), righe: 2);
            Testo("Il gioco risponde", r, nameof(r.Testo), righe: 3);
            CampiReazione(a, r, condizioni: false);
            Spunta("Succede una volta sola", r, nameof(r.UnaVolta));
            var rr = r;
            var effetto = Pulsante("✚  Aggiungi un effetto o una condizione…", null);
            effetto.Click += (_, _) => MenuCampi(effetto, rr);
            Pulsante("✖  Elimina questa reazione", () => { _doc.Modifica(() => reazioni.Remove(rr)); Mostra(); });
            _dove = sezione;
        }
        var nuova = Pulsante("✚  Aggiungi una reazione…", null);
        nuova.Click += (_, _) =>
        {
            void Aggiungi(Reazione r, params string[] campi)
            {
                _vociAperte.Add(r);
                foreach (var c in campi) _campiAperti.Add((r.Id, c));
                _doc.Modifica(() => reazioni.Add(r));
                Mostra();
            }
            var voci = new List<object> { Azioni.Voce("Reazione vuota", () => Aggiungi(ModuloClassico.NuovaReazione(proprietario))), new Separator() };
            foreach (var m in ModuloClassico.Modelli(proprietario))
            {
                var mi = Azioni.Voce(m.Nome, () => Aggiungi(m.Crea(), m.DaCompletare));
                mi.ToolTip = m.Spiegazione;
                voci.Add(mi);
            }
            ApriMenu(nuova, voci);
        };
    }

    /// <summary>Le condizioni e gli effetti aggiunti a una reazione (id) ma non ancora scelti.</summary>
    private readonly HashSet<(string Reazione, string Campo)> _campiAperti = new();

    /// <summary>I campi facoltativi della reazione: solo quelli usati o appena aggiunti, ognuno con la sua ✖.</summary>
    private void CampiReazione(Avventura a, Reazione r, bool condizioni)
    {
        foreach (var campo in ModuloClassico.Campi.Where(c => c.Condizione == condizioni))
        {
            var chiave = (r.Id, campo.Proprieta);
            if (campo.Usato(r)) _campiAperti.Add(chiave);   // scegliere «(niente)» non lo fa sparire sotto il mouse
            else if (!_campiAperti.Contains(chiave)) continue;
            var c = campo;
            Etichetta(c.Etichetta, "✖ togli", "Toglie questa voce dalla reazione", () =>
            {
                _campiAperti.Remove(chiave);
                if (c.Usato(r)) _doc.Modifica(() => c.Togli(r));
                Mostra();
            });
            if (c.Voci != null) Riferimento("", r, c.Proprieta, V(c.Voci(a, r)), nessuna: "(scegli)");
            else if (c.Proprieta == nameof(Reazione.Punti)) Numeri(("", r, c.Proprieta));
            else if (c.Proprieta == nameof(Reazione.Fine)) Scelta("", r, c.Proprieta, ModuloClassico.Fini.Select(f => new Voce(f.Valore, f.Testo)));
            // Prosegue: basta l'etichetta, c'è o non c'è
        }
    }

    private void MenuCampi(Button origine, Reazione r)
    {
        var voci = new List<object>();
        foreach (var gruppo in new[] { true, false })
        {
            voci.Add(new MenuItem { Header = gruppo ? "Solo se…" : "Allora…", IsEnabled = false });
            foreach (var campo in ModuloClassico.Campi.Where(c => c.Condizione == gruppo && !_campiAperti.Contains((r.Id, c.Proprieta))))
            {
                var c = campo;
                voci.Add(Azioni.Voce(c.Menu, () =>
                {
                    _campiAperti.Add((r.Id, c.Proprieta));
                    if (c.Proprieta == nameof(Reazione.Prosegue)) _doc.Modifica(() => r.Prosegue = true);
                    Mostra();
                }));
            }
            if (gruppo) voci.Add(new Separator());
        }
        ApriMenu(origine, voci);
    }

    /// <summary>«Testi che cambiano»: dopo una reazione o un argomento la descrizione diventa un'altra.</summary>
    private void SezioneTestiDopo(object proprietario)
    {
        var a = _doc.Avventura;
        var testi = ModuloClassico.TestiDopo(proprietario);
        Sezione($"Testi che cambiano ({testi.Count})", "TestiDopo", aperta: testi.Count > 0);
        Nota("Dopo che è successo qualcosa, la descrizione diventa un'altra: la gazza senza più l'anello nel becco. Se ne sono successe più d'una, vale l'ultima dell'elenco.");
        foreach (var t in testi.ToList())
        {
            Osserva(t);
            var sezione = _dove;
            _dove = GruppoVoce(t, () => ModuloClassico.Titolo(a, t));
            Riferimento("Dopo che è successo", t, nameof(t.DopoId), V(ModuloClassico.Precedenti(a, null)), nessuna: "(scegli)");
            Testo("La descrizione diventa (vuoto = resta quella di prima)", t, nameof(t.Descrizione), righe: 3);
            if (proprietario is not Stanza)
                Testo("Nella stanza appare così (vuoto = resta come prima)", t, nameof(t.DescrizioneIniziale), righe: 2);
            var tt = t;
            Pulsante("✖  Elimina questo testo", () => { _doc.Modifica(() => testi.Remove(tt)); Mostra(); });
            _dove = sezione;
        }
        Pulsante("✚  Aggiungi un testo che cambia", () =>
        {
            var t = ModuloClassico.NuovoTestoDopo(proprietario);
            _vociAperte.Add(t);
            _doc.Modifica(() => testi.Add(t));
            Mostra();
        });
    }

    private static void ApriMenu(Button origine, IEnumerable<object> voci)
    {
        var menu = new ContextMenu { PlacementTarget = origine, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        foreach (var v in voci) menu.Items.Add(v);
        menu.IsOpen = true;
    }

    /// <summary>Sottosezione richiudibile di una reazione o di un argomento: il titolo segue i valori mentre si scrive.</summary>
    private StackPanel GruppoVoce(INotifyPropertyChanged o, Func<string> titolo)
    {
        var testa = new TextBlock { Text = titolo(), FontWeight = FontWeights.SemiBold, Foreground = (Brush)FindResource("Inchiostro"), TextTrimming = TextTrimming.CharacterEllipsis };
        PropertyChangedEventHandler h = (_, _) => testa.Text = titolo();
        o.PropertyChanged += h;
        _pulizia += () => o.PropertyChanged -= h;
        return Gruppo(testa, _vociAperte.Contains(o), aperto => { if (aperto) _vociAperte.Add(o); else _vociAperte.Remove(o); });
    }
}
