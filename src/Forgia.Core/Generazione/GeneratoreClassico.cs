using System.Text;
using Forgia.Core.Modello;
using static Forgia.Core.Generazione.TestoInform;

namespace Forgia.Core.Generazione;

/// <summary>
/// Traduce un'<see cref="Avventura"/> classica in un sorgente Inform 6 che usa soltanto la libreria 6.12,
/// Forgia Lingua e il piccolo supporto forgia_classica.h (stanze, porte, cose, personaggi, reazioni e punti).
/// </summary>
public sealed class GeneratoreClassico
{
    private readonly Avventura _a;
    private readonly StringBuilder _sb = new();
    private readonly List<(int, string, string)> _segnaposti = new();
    private readonly HashSet<string> _usati = new();
    private readonly Dictionary<string, string> _ident = new();
    /// <summary>Numero (da 1) di ogni reazione e di ogni argomento nell'array f_reaz.</summary>
    private readonly Dictionary<string, int> _flag = new();
    /// <summary>Numero (da 1) di ogni uscita bloccata nell'array f_uscita.</summary>
    private readonly Dictionary<string, int> _uscite = new();
    /// <summary>Parola del comando nuovo → nome dell'azione Inform.</summary>
    private readonly Dictionary<string, string> _verbi = new();
    /// <summary>Reazione «dire una parola» → array Inform delle sue frasi.</summary>
    private readonly Dictionary<string, List<string>> _frasi = new();
    private int _righe = 1;

    private GeneratoreClassico(Avventura a) => _a = a;

    public static CodiceGenerato Genera(Avventura a) => new GeneratoreClassico(a).Esegui();

    private void R(string riga = "")
    {
        _sb.Append(riga).Append('\n');
        _righe += 1 + riga.Count(c => c == '\n');
    }

    private void Segna(string id, string nome)
    {
        R($"! [forgia:{id}] {nome.Replace('\n', ' ')}");
        _segnaposti.Add((_righe, id, nome));
    }

    private string Id(string? id) => id != null && _ident.TryGetValue(id, out var x) ? x : "0";
    private bool Esiste(string? id) => id != null && _ident.ContainsKey(id);

    /// <summary>Punteggio massimo: cose, stanze, argomenti e reazioni (ognuno vale una volta sola).</summary>
    public static int PunteggioMassimo(Avventura a) =>
        a.Stanze.Sum(s => s.Punti + s.Reazioni.Sum(r => r.Punti))
        + a.TutteLeEntita().Sum(e => e switch
        {
            Cosa c => c.Punti + c.Reazioni.Sum(r => r.Punti),
            Persona p => p.Reazioni.Sum(r => r.Punti) + p.Argomenti.Sum(x => x.Punti),
            _ => 0,
        });

    /// <summary>Tutte le reazioni dell'avventura, con chi le possiede.</summary>
    public static IEnumerable<(object Proprietario, Reazione R)> TutteLeReazioni(Avventura a) =>
        a.Stanze.SelectMany(s => s.Reazioni.Select(r => ((object)s, r)))
         .Concat(a.TutteLeEntita().SelectMany(e => e switch
         {
             Cosa c => c.Reazioni.Select(r => ((object)c, r)),
             Persona p => p.Reazioni.Select(r => ((object)p, r)),
             _ => Enumerable.Empty<(object, Reazione)>(),
         }));

    /// <summary>Le parole di un comando nuovo, in minuscolo e senza doppioni.</summary>
    public static List<string> ParoleVerbo(string? testo) =>
        (testo ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => p.ToLowerInvariant()).Where(p => p.All(char.IsLetter)).Distinct().ToList();

    /// <summary>
    /// Le frasi di una reazione «dire una parola»: separate da virgole, in minuscolo, senza articoli, preposizioni e
    /// punteggiatura («Apriti, Sesamo!» = apriti sesamo). Le frasi rimaste vuote si scartano.
    /// </summary>
    public static List<List<string>> FrasiDire(string? testo)
    {
        var frasi = new List<List<string>>();
        foreach (var f in (testo ?? "").Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var parole = new List<string>();
            var sb = new StringBuilder();
            foreach (var c in f.ToLowerInvariant() + " ")
            {
                if (char.IsLetterOrDigit(c)) { sb.Append(c); continue; }
                if (sb.Length > 0) { var w = sb.ToString(); sb.Clear(); if (!Vuota(w)) parole.Add(w); }
            }
            if (parole.Count > 0 && !frasi.Any(x => x.SequenceEqual(parole))) frasi.Add(parole);
        }
        return frasi;
    }

    private CodiceGenerato Esegui()
    {
        AssegnaIdentificatori();
        Intestazione();

        R("! ==========================================================================");
        R("!  STANZE");
        R("! ==========================================================================");
        foreach (var s in _a.Stanze) ScriviStanza(s);

        var porte = _a.Collegamenti.Where(c => c.Porta != null).ToList();
        if (porte.Count > 0)
        {
            R("! ==========================================================================");
            R("!  PORTE");
            R("! ==========================================================================");
            foreach (var c in porte) ScriviPorta(c);
        }

        R("! ==========================================================================");
        R("!  COSE E PERSONAGGI");
        R("! ==========================================================================");
        foreach (var s in _a.Stanze)
            foreach (var e in s.Contenuto) ScriviEntita(e, Id(s.Id));

        var dettagli = _a.Stanze.Where(s => s.Dettagli.Any(d => !string.IsNullOrWhiteSpace(d.Parole))).ToList();
        if (dettagli.Count > 0)
        {
            R("! ==========================================================================");
            R("!  DETTAGLI DELLA SCENA");
            R("! ==========================================================================");
            foreach (var s in dettagli)
                foreach (var d in s.Dettagli.Where(d => !string.IsNullOrWhiteSpace(d.Parole))) ScriviDettaglio(d, Id(s.Id));
        }

        Finale();
        return new CodiceGenerato { Testo = _sb.ToString(), Segnaposti = _segnaposti };
    }

    private void AssegnaIdentificatori()
    {
        foreach (var s in _a.Stanze) _ident[s.Id] = Identificatore("st", s.Nome, _usati);
        foreach (var c in _a.Collegamenti.Where(c => c.Porta != null)) _ident[c.Porta!.Id] = Identificatore("po", c.Porta!.Nome, _usati);
        foreach (var e in _a.TutteLeEntita().Where(e => e is Cosa or Persona))
            _ident[e.Id] = Identificatore(e is Persona ? "pe" : "co", e.Nome, _usati);
        foreach (var s in _a.Stanze)
            foreach (var d in s.Dettagli) _ident[d.Id] = Identificatore("dt", PrimaParola(d.Parole), _usati);

        int n = 1;
        foreach (var (_, r) in TutteLeReazioni(_a)) _flag[r.Id] = n++;
        foreach (var p in _a.TutteLeEntita().OfType<Persona>())
            foreach (var x in p.Argomenti) _flag[x.Id] = n++;
        int u = 1;
        foreach (var c in _a.Collegamenti.Where(c => c.Bloccata)) _uscite[c.Id] = u++;

        foreach (var (_, r) in TutteLeReazioni(_a).Where(x => x.R.Azione == AzioneReazione.Personalizzata))
        {
            var parole = ParoleVerbo(r.Verbo);
            if (parole.Count == 0) continue;
            var azione = parole.Select(p => _verbi.GetValueOrDefault(p)).FirstOrDefault(x => x != null)
                         ?? "Fv_" + Identificatore("", parole[0], _usati).TrimStart('_');
            foreach (var p in parole) _verbi.TryAdd(p, azione);
        }
    }

    /// <summary>
    /// Le reazioni che vogliono questa cosa come «altra cosa» (APRI … CON, METTI … NEL, MOSTRA … A…): coppie oggetto e azione
    /// per USA, che le prova con il primo oggetto in vista («usa la tanica sulla lanterna» = «metti la tanica nella lanterna»);
    /// in fondo i comandi nuovi della cosa stessa.
    /// </summary>
    private List<string> UsiDi(Cosa c)
    {
        var usi = new List<(int Ordine, string Voce)>();
        foreach (var (prop, r) in TutteLeReazioni(_a))
        {
            // un comando nuovo della cosa stessa: «usa il martellatore» = «pianta il martellatore»
            if (prop == c && r.Azione == AzioneReazione.Personalizzata && ParoleVerbo(r.Verbo) is [var p0, ..]
                && _verbi.GetValueOrDefault(p0) is { } fv && !usi.Any(u => u.Voce.EndsWith("##" + fv)))
            {
                usi.Add((2, $"{Id(c.Id)} ##{fv}"));
                continue;
            }
            if (r.ConId != c.Id || prop is not (Cosa or Persona) || prop is Cosa { Id: var pid } && pid == c.Id) continue;
            if (r.Azione.Uso() is not (UsoAzione.ConStrumento or UsoAzione.Ricevere or UsoAzione.APersonaggio)) continue;
            var azione = r.Azione.AzioneInform();
            if (azione.Length == 0) continue;
            var voce = $"{Id(((Entita)prop).Id)} ##{azione}";
            if (!usi.Any(u => u.Voce == voce)) usi.Add((r.Azione == AzioneReazione.Dare ? 1 : 0, voce));
        }
        return usi.OrderBy(u => u.Ordine).Select(u => u.Voce).ToList();
    }

    private static string PrimaParola(string parole) =>
        parole.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault() ?? "dettaglio";

    private void Intestazione()
    {
        R("!% -G");
        R("!% -Cu");
        R("!% $DICT_WORD_SIZE=12");
        R("!% +language_name=forgialingua");
        R("! ==========================================================================");
        R($"!  {_a.Titolo.ToUpperInvariant()}");
        R("!  Avventura classica generata da Forgia - non modificarla a mano: le modifiche andrebbero perse.");
        R("! ==========================================================================");
        R();
        R($"Constant Story {Virgolettata(_a.Titolo.ToUpperInvariant())};");
        var headline = "^" + Stringa(_a.Sottotitolo) + (string.IsNullOrWhiteSpace(_a.Autore) ? "" : "^di " + Stringa(_a.Autore)) + "^";
        R($"Constant Headline \"{headline}\";");
        R("Release 1;");
        R($"Serial \"{DateTime.Now:yyMMdd}\";");
        R();
        int max = PunteggioMassimo(_a);
        if (max > 0) R($"Constant MAX_SCORE = {max};");
        else { R("Constant MAX_SCORE = 0;"); R("Constant NO_SCORE;"); }
        if (_a.Vittoria.Tipo == TipoVittoria.PunteggioMassimo && max > 0) R("Constant VITTORIA_PUNTI;");
        R("Constant MANUAL_PRONOUNS;");
        R("Constant DEATH_MENTION_UNDO;");
        R();
        R("Include \"parser\";");
        R("Include \"verblib\";");
        R();
        R($"Array f_reaz -> {_flag.Count + 1};");
        R($"Array f_uscita -> {_uscite.Count + 1};");
        foreach (var (_, r) in TutteLeReazioni(_a).Where(x => x.R.Azione == AzioneReazione.Dire))
        {
            var nomi = new List<string>();
            foreach (var (frase, i) in FrasiDire(r.Verbo).Select((f, i) => (f, i)))
            {
                var nome = $"fr_{_flag[r.Id]}_{i + 1}";
                R($"Array {nome} --> {frase.Count} {string.Join(' ', frase.Select(ParolaInform))};");
                nomi.Add(nome);
            }
            _frasi[r.Id] = nomi;
        }
        R("Include \"forgia_classica.h\";");
        R();
    }

    // ------------------------------------------------------------------
    //  Stanze
    // ------------------------------------------------------------------

    private void ScriviStanza(Stanza s)
    {
        Segna(s.Id, s.Nome);
        R($"Luogo {Id(s.Id)} {Virgolettata(s.Nome)}");
        var parti = new List<string>();

        // i testi che cambiano: vale l'ultimo già avvenuto, quindi si provano dal fondo
        var descr = Dopo(s.TestiDopo, t => t.Descrizione)
            .Select(t => $"if (f_reaz->{t.Flag}) print \"{Stringa(t.Testo)}\"; else").Append($"print \"{Stringa(s.Descrizione)}\";").ToList();
        if (_a.MostraUscite)
        {
            var uscite = _a.UsciteDi(s).Select(c => (C: c, Dir: Avventura.DirezioneDa(c, s))).OrderBy(u => u.Dir).ToList();
            if (uscite.Count > 0)
            {
                descr.Add("uscite_n = 0;");
                foreach (var (c, dir) in uscite)
                {
                    var voce = $"Uscita(\"{dir.Nome()}{(c.Porta != null ? $" ({Stringa(c.Porta.Nome)})" : "")}\");";
                    descr.Add(c.Bloccata ? $"if (f_uscita->{_uscite[c.Id]}) {voce}" : voce);
                }
                descr.Add("if (uscite_n) print \".\";");
            }
        }
        descr.Add("new_line;");
        descr.Add("ArrivoLuogo(self);");
        descr.Add("rtrue;");
        parti.Add("description [;\n           " + string.Join("\n           ", descr) + "\n       ]");
        if (!string.IsNullOrWhiteSpace(s.TestoPrimoIngresso)) parti.Add($"primo {Virgolettata(s.TestoPrimoIngresso)}");
        if (s.Punti > 0) parti.Add($"punti {s.Punti}");
        if (_a.Vittoria.Tipo == TipoVittoria.RaggiungereStanza && _a.Vittoria.BersaglioId == s.Id) parti.Add("vittoria 1");

        var usate = new HashSet<Direzione>();
        foreach (var c in _a.UsciteDi(s))
        {
            var dir = Avventura.DirezioneDa(c, s);
            usate.Add(dir);
            var dest = c.Porta != null ? Id(c.Porta.Id) : Id(Avventura.AltroCapo(c, s));
            if (c.Bloccata)
            {
                var msg = string.IsNullOrWhiteSpace(c.TestoBloccata) ? "Da quella parte non si passa." : c.TestoBloccata;
                parti.Add($"{dir.ProprietaInform()} [; if (f_uscita->{_uscite[c.Id]}) return {dest}; {Virgolettata(msg)}; ]");
            }
            else parti.Add($"{dir.ProprietaInform()} {dest}");
        }
        foreach (var (dir, msg) in GeneratoreInform.UsciteBloccate(s))
            if (usate.Add(dir)) parti.Add($"{dir.ProprietaInform()} {Virgolettata(msg)}");

        var before = CasiReazioni(s.Reazioni, s, persona: false, vita: false);
        if (before.Count > 0) parti.Add(Routine("before", before));
        if (!string.IsNullOrWhiteSpace(s.CodiceAggiuntivo)) parti.Add(s.CodiceAggiuntivo.Trim().TrimEnd(','));

        R("  with " + string.Join(",\n       ", parti));
        R(s.Buia ? "  has  ~light;" : "  ;");
        R();
    }

    private void ScriviPorta(Collegamento c)
    {
        var p = c.Porta!;
        Segna(p.Id, p.Nome);
        var a = Id(c.DaStanzaId); var b = Id(c.AStanzaId);
        var parti = new List<string> { "name " + string.Join(' ', ParoleDizionario(p.Nome, "porta").Select(ParolaInform)) };
        if (!string.IsNullOrWhiteSpace(p.Descrizione))
            parti.Add($"description [; print {Virgolettata(p.Descrizione)}; if (self has open) print \" È apert\", (genderandnumber) self; else print \" È chius\", (genderandnumber) self; if (self has locked) print \" a chiave\"; \".\"; ]");
        parti.Add(c.SoloAndata ? $"found_in {a}" : $"found_in {a} {b}");
        parti.Add($"lato_a {a}, lato_b {b}, dir_a {c.Direzione.ProprietaInform()}, dir_b {c.Direzione.Opposta().ProprietaInform()}");
        if (Esiste(p.ChiaveId)) parti.Add($"with_key {Id(p.ChiaveId)}");
        R($"Porta {Id(p.Id)} {Virgolettata(p.Nome)}");
        R("  with " + string.Join(",\n       ", parti));
        var attr = new List<string> { p.Genere == Genere.Femminile ? "female" : "~female" };
        if (p.Aperta && !p.ChiusaAChiave) attr.Add("open");
        if (p.ChiusaAChiave || Esiste(p.ChiaveId)) attr.Add("lockable");
        if (p.ChiusaAChiave) attr.Add("locked");
        R($"  has  {string.Join(' ', attr)};");
        R();
    }

    // ------------------------------------------------------------------
    //  Cose e personaggi
    // ------------------------------------------------------------------

    private void ScriviEntita(Entita e, string genitore)
    {
        switch (e)
        {
            case Cosa c:
                ScriviCosa(c, c.Assente ? "" : genitore);
                foreach (var f in c.Contenuto) ScriviEntita(f, Id(c.Id));
                break;
            case Persona p:
                ScriviPersona(p, genitore);
                foreach (var f in p.Contenuto) ScriviEntita(f, Id(p.Id));
                break;
        }
    }

    private static List<string> AttributiNome(Entita e)
    {
        var attr = new List<string>();
        if (e.Genere == Genere.Femminile) attr.Add("female");
        if (e.Plurale) attr.Add("pluralname");
        if (e.NomeProprio) attr.Add("proper");
        return attr;
    }

    /// <summary>I testi che cambiano già utilizzabili, dal più importante (l'ultimo dell'elenco), con il numero in f_reaz.</summary>
    private List<(int Flag, string Testo)> Dopo(IEnumerable<TestoDopo> testi, Func<TestoDopo, string> quale) =>
        testi.Where(t => t.DopoId != null && _flag.ContainsKey(t.DopoId) && !string.IsNullOrWhiteSpace(quale(t)))
             .Select(t => (_flag[t.DopoId!], quale(t))).Reverse().ToList();

    /// <summary>description e initial: stringhe semplici, oppure routine quando il testo cambia dopo una reazione.</summary>
    private void ScriviDescrizioni(List<string> parti, string descrizione, string iniziale, IEnumerable<TestoDopo> testi, bool conIniziale)
    {
        void Una(string proprieta, string testo, List<(int Flag, string Testo)> dopo, string seVuoto)
        {
            bool vuoto = string.IsNullOrWhiteSpace(testo);
            if (dopo.Count == 0) { if (!vuoto) parti.Add($"{proprieta} {Virgolettata(testo)}"); return; }
            parti.Add($"{proprieta} [;\n           " + string.Join("\n           ", dopo.Select(d => $"if (f_reaz->{d.Flag}) {Virgolettata(d.Testo)};"))
                      + "\n           " + (vuoto ? seVuoto : Virgolettata(testo) + ";") + "\n       ]");
        }
        Una("description", descrizione, Dopo(testi, t => t.Descrizione), "L__M(##Examine, 2, self); rtrue;");
        if (conIniziale) Una("initial", iniziale, Dopo(testi, t => t.DescrizioneIniziale), "\"Qui c'è \", (a) self, \".\";");
    }

    private void ScriviCosa(Cosa c, string genitore)
    {
        Segna(c.Id, c.Nome);
        var parti = new List<string> { "name " + string.Join(' ', ParoleDizionario(c.Nome, c.Sinonimi).Select(ParolaInform)) };
        ScriviDescrizioni(parti, c.Descrizione, c.Scenario ? "" : c.DescrizioneIniziale, c.TestiDopo, conIniziale: !c.Scenario);
        if (c.Punti > 0) parti.Add($"punti {c.Punti}");
        if (_a.Vittoria.Tipo == TipoVittoria.PrendereOggetto && _a.Vittoria.BersaglioId == c.Id) parti.Add("vittoria 1");
        if (c.Luce && c.Accendibile) parti.Add("fonte_luce 1");
        if (c.Bevibile) parti.Add("bevibile 1");
        if ((c.Fissa || c.Scenario) && !string.IsNullOrWhiteSpace(c.TestoFissa)) parti.Add($"testo_fissa {Virgolettata(c.TestoFissa)}");
        if ((c.Commestibile || c.Bevibile) && !string.IsNullOrWhiteSpace(c.TestoMangia)) parti.Add($"testo_mangia {Virgolettata(c.TestoMangia)}");
        if (Esiste(c.ChiaveId)) parti.Add($"with_key {Id(c.ChiaveId)}");
        var usi = UsiDi(c);
        if (usi.Count > 0) parti.Add("usa_su " + string.Join(' ', usi));
        var before = CasiReazioni(c.Reazioni, c, persona: false, vita: false);
        if (before.Count > 0) parti.Add(Routine("before", before));
        if (!string.IsNullOrWhiteSpace(c.CodiceAggiuntivo)) parti.Add(c.CodiceAggiuntivo.Trim().TrimEnd(','));

        var attr = AttributiNome(c);
        if (c.Scenario) attr.Add("scenery");
        else if (c.Fissa) attr.Add("static");
        if (c.Nascosta) attr.Add("concealed");
        if (c.Contenitore) attr.Add("container");
        else if (c.Ripiano) attr.Add("supporter");
        if (c.Contenitore)
        {
            if (c.Apribile) attr.Add("openable");
            if (!c.Apribile || (c.Aperta && !c.ChiusaAChiave)) attr.Add("open");
            if (c.Trasparente) attr.Add("transparent");
        }
        if (c.Apribile && (c.ChiusaAChiave || Esiste(c.ChiaveId))) attr.Add("lockable");
        if (c.Apribile && c.ChiusaAChiave) attr.Add("locked");
        if (c.Entrabile) attr.Add("enterable");
        if (c.Accendibile) attr.Add("switchable");
        if (c.Accendibile && c.Accesa) attr.Add("on");
        if (c.Luce && (!c.Accendibile || c.Accesa)) attr.Add("light");
        if (c.Indossabile) attr.Add("clothing");
        if (c.Commestibile) attr.Add("edible");

        R($"Cosa {Id(c.Id)} {Virgolettata(c.Nome)} {genitore}".TrimEnd());
        R("  with " + string.Join(",\n       ", parti));
        R(attr.Count > 0 ? $"  has  {string.Join(' ', attr)};" : "  ;");
        R();
    }

    private void ScriviPersona(Persona p, string genitore)
    {
        Segna(p.Id, p.Nome);
        var parti = new List<string> { "name " + string.Join(' ', ParoleDizionario(p.Nome, p.Sinonimi).Select(ParolaInform)) };
        ScriviDescrizioni(parti, p.Descrizione, p.DescrizioneIniziale, p.TestiDopo, conIniziale: true);
        if (!string.IsNullOrWhiteSpace(p.Saluto)) parti.Add($"saluto {Virgolettata(p.Saluto)}");
        if (!string.IsNullOrWhiteSpace(p.RispostaGenerica)) parti.Add($"risposta {Virgolettata(p.RispostaGenerica)}");

        var vita = CasiReazioni(p.Reazioni, p, persona: true, vita: true);
        var argomenti = p.Argomenti.Where(x => ParoleDizionario(x.Parole.Replace(',', ' ')).Count > 0).ToList();
        if (argomenti.Count > 0)
        {
            var corpo = new List<string> { "if (consult_words == 0) rfalse;" };
            foreach (var x in argomenti)
            {
                var parole = ParoleDizionario(x.Parole.Replace(',', ' ')).Take(7).Select(ParolaInform);
                corpo.Add($"if (ParlaDi({string.Join(", ", parole)})) {{ print {Virgolettata(x.Risposta)}; new_line; ReazFatta({_flag[x.Id]}, {x.Punti}); rtrue; }}");
            }
            // le parole d'ordine prima degli argomenti: un caso solo per Answer
            var dire = vita.FindIndex(g => g.Etichetta == "Answer");
            if (dire >= 0) { corpo.InsertRange(1, vita[dire].Corpo); vita.RemoveAt(dire); }
            vita.Insert(0, ("Ask, Tell, Answer", corpo));
        }
        if (p.Reazioni.Any(r => r.Azione == AzioneReazione.Dire)) parti.Add("parole_dette 1");
        if (vita.Count > 0) parti.Add(Routine("life", vita));
        var before = CasiReazioni(p.Reazioni, p, persona: true, vita: false);
        if (before.Count > 0) parti.Add(Routine("before", before));
        if (!string.IsNullOrWhiteSpace(p.CodiceAggiuntivo)) parti.Add(p.CodiceAggiuntivo.Trim().TrimEnd(','));

        var attr = AttributiNome(p);
        R($"Persona {Id(p.Id)} {Virgolettata(p.Nome)} {genitore}".TrimEnd());
        R("  with " + string.Join(",\n       ", parti));
        R(attr.Count > 0 ? $"  has  {string.Join(' ', attr)};" : "  ;");
        R();
    }

    private void ScriviDettaglio(DettaglioScena d, string stanza)
    {
        var parole = d.Parole.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var (nome, femminile, plurale) = GeneratoreInform.GenereDettaglio(parole);
        if (parole.Length > 0) parole[0] = nome;
        Segna(d.Id, "dettaglio: " + nome);
        var nomi = ParoleDizionario(string.Join(' ', parole), "");
        var descr = string.IsNullOrWhiteSpace(d.Descrizione) ? "Niente di particolare." : d.Descrizione;
        R($"Object {Id(d.Id)} {Virgolettata(nome)} {stanza}");
        R($"  with name {string.Join(' ', nomi.Select(ParolaInform))},");
        R($"       description {Virgolettata(descr)}");
        R($"  has  scenery{(femminile ? " female" : "")}{(plurale ? " pluralname" : "")};");
        R();
    }

    // ------------------------------------------------------------------
    //  Reazioni
    // ------------------------------------------------------------------

    private static string Routine(string nome, List<(string Etichetta, List<string> Corpo)> casi) =>
        nome + " [;\n" + string.Join("\n", casi.Select(c => "           " + c.Etichetta + ":\n               " + string.Join("\n               ", c.Corpo))) + "\n       ]";

    /// <summary>
    /// I casi di before (o di life, per i personaggi) con le reazioni, raggruppate per azione Inform:
    /// un'azione con più reazioni (METTI la moneta o la chiave nella fessura) ha un caso solo.
    /// </summary>
    private List<(string Etichetta, List<string> Corpo)> CasiReazioni(IEnumerable<Reazione> reazioni, object proprietario, bool persona, bool vita)
    {
        var gruppi = new List<(string Etichetta, List<string> Corpo)>();
        foreach (var r in reazioni)
        {
            var uso = r.Azione.Uso();
            // per i personaggi DAI, MOSTRA, BACIA, SVEGLIA e ATTACCA passano dalla proprietà life
            bool diVita = persona && r.Azione is AzioneReazione.Dare or AzioneReazione.Mostrare or AzioneReazione.Baciare
                or AzioneReazione.Svegliare or AzioneReazione.Attaccare or AzioneReazione.Dire;
            if (diVita != vita) continue;

            string etichetta;
            string? condizione = null;
            if (r.Azione == AzioneReazione.Personalizzata)
            {
                var parole = ParoleVerbo(r.Verbo);
                if (parole.Count == 0) continue;
                etichetta = _verbi[parole[0]];
            }
            else if (r.Azione == AzioneReazione.Dire)
            {
                // DI' … A personaggio è Answer (nella life, insieme agli argomenti); nella stanza è Parola
                if (!_frasi.TryGetValue(r.Id, out var frasi) || frasi.Count == 0) continue;
                etichetta = persona ? "Answer" : "Parola";
                condizione = (persona ? "action == ##Answer && " : "") + "(" + string.Join(" || ", frasi.Select(f => $"FraseDetta({f})")) + ")";
            }
            else
            {
                etichetta = uso switch
                {
                    UsoAzione.Ricevere => r.Azione == AzioneReazione.LanciareContro ? "ThrownAt" : "Receive",
                    _ => r.Azione.AzioneInform(),
                };
                if (etichetta.Length == 0) continue;
                if (uso == UsoAzione.Ricevere && r.Azione != AzioneReazione.LanciareContro)
                    condizione = $"receive_action == ##{r.Azione.AzioneInform()}";
            }
            var altra = Esiste(r.ConId) ? Id(r.ConId) : null;
            switch (uso)
            {
                case UsoAzione.ConStrumento when altra != null: condizione = Unisci(condizione, $"second == {altra}"); break;
                case UsoAzione.Ricevere when altra != null:
                case UsoAzione.APersonaggio when altra != null: condizione = Unisci(condizione, $"noun == {altra}"); break;
                case UsoAzione.Stanza when r.Azione != AzioneReazione.Dire: condizione = r.Azione is AzioneReazione.AscoltareIntorno or AzioneReazione.AnnusareIntorno ? "noun == 0 or location" : null; break;
            }
            if (proprietario is Stanza && r.Azione == AzioneReazione.Personalizzata) condizione = "noun == 0";

            var corpo = CorpoReazione(r, persona && r.Azione == AzioneReazione.Dare);
            var righe = new List<string>();
            int k = _flag[r.Id];
            var richiede = Esiste(r.RichiedeId) ? Id(r.RichiedeId) : "0";
            var dopo = r.DopoId != null && _flag.TryGetValue(r.DopoId, out var kd) ? kd : 0;
            var pronta = $"ReazPronta({k}, {B(r.UnaVolta)}, {richiede}, {dopo})";
            righe.Add(condizione == null ? $"if ({pronta}) {{" : $"if ({condizione}) if ({pronta}) {{");
            righe.AddRange(corpo.Select(x => "    " + x));
            righe.Add("}");
            if ((richiede != "0" || dopo != 0) && !string.IsNullOrWhiteSpace(r.TestoSeManca))
            {
                var manca = $"ReazManca({k}, {B(r.UnaVolta)}, {richiede}, {dopo})";
                righe.Add(condizione == null ? $"if ({manca}) {Virgolettata(r.TestoSeManca)};" : $"if ({condizione}) if ({manca}) {Virgolettata(r.TestoSeManca)};");
            }

            var gruppo = gruppi.FindIndex(g => g.Etichetta == etichetta);
            if (gruppo < 0) gruppi.Add((etichetta, righe));
            else gruppi[gruppo].Corpo.AddRange(righe);
        }
        return gruppi;
    }

    private static string? Unisci(string? a, string b) => a == null ? b : $"{a} && {b}";

    private List<string> CorpoReazione(Reazione r, bool accettaDono)
    {
        var c = new List<string>();
        // ESAMINA che prosegue: prima la descrizione, poi il testo della reazione (che la commenta)
        bool dopoDescrizione = r.Azione == AzioneReazione.Esaminare && r.Prosegue && r.Fine == FineReazione.Nessuna;
        if (dopoDescrizione) c.Add("ExamineSub();");
        if (!string.IsNullOrWhiteSpace(r.Testo)) c.Add($"print \"{Stringa(r.Testo)}^\";");
        // la cosa data, messa o usata: second in APRI … CON, noun in DAI, MOSTRA, METTI e LANCIA
        var usata = r.ConsumaCon ? r.Azione.Uso() switch { UsoAzione.ConStrumento => "second", UsoAzione.Ricevere or UsoAzione.APersonaggio => "noun", _ => null } : null;
        if (usata != null) c.Add($"Sparisce({usata});");
        else if (accettaDono) c.Add("move noun to self;");
        c.Add($"ReazFatta({_flag[r.Id]}, {r.Punti});");
        if (Esiste(r.FaSparireId)) c.Add($"Sparisce({Id(r.FaSparireId)});");
        if (Esiste(r.FaApparireId)) c.Add($"Appare({Id(r.FaApparireId)});");
        if (Esiste(r.DaAlGiocatoreId)) c.Add($"DaAlGiocatore({Id(r.DaAlGiocatoreId)});");
        if (r.ApreUscitaId != null && _uscite.TryGetValue(r.ApreUscitaId, out var u)) c.Add($"ApriUscita({u});");
        if (Esiste(r.PortaInId)) c.Add($"PortaIn({Id(r.PortaInId)});");
        if (r.Fine == FineReazione.Vittoria) c.Add("Vinci();");
        if (r.Fine == FineReazione.Morte) c.Add("Muori();");
        // la cosa consumata non c'è più: l'azione della libreria non può proseguire
        c.Add(r.Prosegue && usata == null && r.Fine == FineReazione.Nessuna && !dopoDescrizione ? "rfalse;" : "rtrue;");
        return c;
    }

    private static int B(bool b) => b ? 1 : 0;

    // ------------------------------------------------------------------
    //  Inizio, fine e comandi nuovi
    // ------------------------------------------------------------------

    private void Finale()
    {
        R("! ==========================================================================");
        R("!  INIZIO E FINE");
        R("! ==========================================================================");
        R("[ Epilogo;");
        if (!string.IsNullOrWhiteSpace(_a.Epilogo)) R($"    print \"^{Stringa(_a.Epilogo)}^\";");
        R("];");
        R();
        var inizio = _a.TrovaStanza(_a.StanzaInizialeId) ?? _a.Stanze.FirstOrDefault();
        R("[ Initialise;");
        R($"    location = {(inizio != null ? Id(inizio.Id) : "thedark")};");
        R("    lookmode = 2;");
        R($"    print \"^^^{Stringa(_a.Titolo.ToUpperInvariant())}^^\";");
        if (!string.IsNullOrWhiteSpace(_a.Introduzione)) R($"    print \"{Stringa(_a.Introduzione)}^\";");
        if (!string.IsNullOrWhiteSpace(_a.TestoInizio)) R($"    print \"^{Stringa(_a.TestoInizio)}^\";");
        foreach (var id in _a.InTascaPerProva.Where(Esiste)) R($"    move {Id(id)} to player;   ! partita di prova");
        R("];");
        R();
        R("Include \"forgialinguag\";");
        R("Include \"forgia_classicag.h\";");

        // le parole d'ordine si possono scrivere anche da sole (APRITI SESAMO): la prima parola diventa un verbo
        var primeParole = TutteLeReazioni(_a).Where(x => x.R.Azione == AzioneReazione.Dire)
            .SelectMany(x => FrasiDire(x.R.Verbo)).Select(f => f[0])
            .Where(w => !Validazione.VerbiLibreria.Parole.Contains(w) && !_verbi.ContainsKey(w)).Distinct().ToList();
        if (primeParole.Count > 0)
        {
            R();
            R("! Parole d'ordine scritte da sole");
            R($"Verb {string.Join(' ', primeParole.Select(ParolaInform))}");
            R("    *                                           -> Parola");
            R("    * topic                                     -> Parola;");
        }

        var azioni = _verbi.GroupBy(v => v.Value).ToList();
        if (azioni.Count > 0)
        {
            R();
            R("! ==========================================================================");
            R("!  COMANDI NUOVI");
            R("! ==========================================================================");
            var reazioni = TutteLeReazioni(_a).Where(x => x.R.Azione == AzioneReazione.Personalizzata).ToList();
            foreach (var g in azioni)
            {
                var azione = g.Key;
                var parole = g.Select(x => x.Key).ToList();
                bool conOggetto = reazioni.Any(x => x.Proprietario is not Stanza && ParoleVerbo(x.R.Verbo).Any(parole.Contains));
                bool senza = reazioni.Any(x => x.Proprietario is Stanza && ParoleVerbo(x.R.Verbo).Any(parole.Contains));
                R($"[ {azione}Sub; \"Non succede niente.\"; ];");
                var righe = new List<string>();
                if (conOggetto) righe.Add($"    * noun -> {azione}");
                if (senza || !conOggetto) righe.Add($"    * -> {azione}");
                R($"Verb {string.Join(' ', parole.Select(ParolaInform))}");
                R(string.Join("\n", righe) + ";");
            }
        }

        if (!string.IsNullOrWhiteSpace(_a.CodiceAggiuntivo))
        {
            R();
            R("! ==========================================================================");
            R("!  CODICE AGGIUNTIVO DELL'AUTORE");
            R("! ==========================================================================");
            R(_a.CodiceAggiuntivo.Trim());
        }
    }
}
