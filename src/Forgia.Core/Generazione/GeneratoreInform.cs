using System.Text;
using Forgia.Core.Modello;
using static Forgia.Core.Generazione.TestoInform;

namespace Forgia.Core.Generazione;

/// <summary>Risultato della generazione: il sorgente .inf e la mappa riga → elemento del modello.</summary>
public sealed class CodiceGenerato
{
    public string Testo { get; init; } = "";
    /// <summary>Per ogni elemento (stanza, porta, entità) la riga (1-based) in cui inizia la sua definizione.</summary>
    public IReadOnlyList<(int Riga, string Id, string Nome)> Segnaposti { get; init; } = Array.Empty<(int, string, string)>();

    /// <summary>L'elemento del modello definito nella riga indicata (o subito sopra).</summary>
    public (string Id, string Nome)? ElementoAllaRiga(int riga)
    {
        (string, string)? trovato = null;
        foreach (var s in Segnaposti)
        {
            if (s.Riga > riga) break;
            trovato = (s.Id, s.Nome);
        }
        return trovato;
    }
}

/// <summary>Traduce un'<see cref="Avventura"/> in un sorgente Inform 6 che usa il motore D&amp;D (dnd_motore.h).</summary>
public sealed class GeneratoreInform
{
    private readonly Avventura _a;
    private readonly StringBuilder _sb = new();
    private readonly List<(int, string, string)> _segnaposti = new();
    private readonly HashSet<string> _usati = new();
    private readonly Dictionary<string, string> _ident = new(); // id modello → identificatore Inform
    private int _righe = 1;

    private readonly Dictionary<string, int> _gemelli;
    private GeneratoreInform(Avventura a) { _a = a; _gemelli = Gemelli.Numeri(a); }

    public static CodiceGenerato Genera(Avventura a) => a.Classica ? GeneratoreClassico.Genera(a) : new GeneratoreInform(a).Esegui();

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

    private string Id(string id) => _ident.TryGetValue(id, out var x) ? x : "nothing";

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
        R("!  OGGETTI, MOSTRI E TRAPPOLE");
        R("! ==========================================================================");
        foreach (var s in _a.Stanze)
            foreach (var e in s.Contenuto) ScriviEntita(e, Id(s.Id));

        var conDialogo = _a.TutteLeEntita().OfType<Mostro>().Where(m => m.Dialogo.Count > 0).ToList();
        if (conDialogo.Count > 0)
        {
            R("! ==========================================================================");
            R("!  DIALOGHI");
            R("! ==========================================================================");
            foreach (var m in conDialogo) ScriviDialogo(m);
        }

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
        foreach (var e in _a.TutteLeEntita())
        {
            var pref = e switch { Personaggio => "pg", Mostro => "mo", Trappola => "tr", _ => "og" };
            _ident[e.Id] = Identificatore(pref, e.Nome, _usati);
            if (e is Mostro md)
            {
                int n = 1;
                foreach (var nodo in md.Dialogo) _ident[nodo.Id] = $"dl_{_ident[e.Id]}_{n++}";
            }
        }
        foreach (var s in _a.Stanze)
            foreach (var d in s.Dettagli) _ident[d.Id] = Identificatore("dt", PrimaParola(d.Parole), _usati);
    }

    private void Intestazione()
    {
        R("!% -G");
        R("!% -Cu");
        R("!% $DICT_WORD_SIZE=12");
        R("!% +language_name=forgialingua");
        R("! ==========================================================================");
        R($"!  {_a.Titolo.ToUpperInvariant()}");
        R("!  File generato da Forgia - non modificarlo a mano: le modifiche andrebbero perse.");
        R("! ==========================================================================");
        R();
        R($"Constant Story {Virgolettata(_a.Titolo.ToUpperInvariant())};");
        var headline = "^" + Stringa(_a.Sottotitolo) + (string.IsNullOrWhiteSpace(_a.Autore) ? "" : "^di " + Stringa(_a.Autore)) + "^";
        R($"Constant Headline \"{headline}\";");
        R("Release 1;");
        R($"Serial \"{DateTime.Now:yyMMdd}\";");
        R();
        R("Constant MAX_SCORE = 0;");
        R("Constant NO_SCORE;");
        R("Constant MANUAL_PRONOUNS;");
        R();
        R("Replace DrawStatusLine;");
        R();
        R("Include \"parser\";");
        R("Include \"verblib\";");
        R();
        if (_a.LivelloIniziale > 1) R($"Constant LIVELLO_INIZIALE = {_a.LivelloIniziale};");
        if (_a.Avanzamento != Avanzamento.Traguardi) R($"Constant AVANZAMENTO = {(int)_a.Avanzamento};");
        if (!_a.SoglieTraguardi.SequenceEqual(new[] { 2, 4, 7, 10, 13 }))
            for (int l = 2; l <= 6; l++) R($"Constant TRAG_L{l} = {_a.SoglieTraguardi[l - 2]};");
        R("Include \"dnd_motore.h\";");
        R();
    }

    private void ScriviStanza(Stanza s)
    {
        Segna(s.Id, s.Nome);
        R($"Stanza {Id(s.Id)} {Virgolettata(s.Nome)}");
        var parti = new List<string>();

        // Uscita che si apre risolvendo l'enigma dei meccanismi della stanza
        var enigma = s.EnigmaUscitaId == null ? null : _a.UsciteDi(s).FirstOrDefault(c => c.Id == s.EnigmaUscitaId);
        bool haMeccanismi = s.Contenuto.OfType<Oggetto>().Any(o => o.Tipo == TipoOggetto.Meccanismo);

        string ElencoUscite(bool conEnigma)
        {
            var uscite = _a.UsciteDi(s)
                .Where(c => conEnigma || c != enigma)
                .Select(c => (Dir: Modello.Avventura.DirezioneDa(c, s), c.Porta))
                .OrderBy(u => u.Dir)
                .Select(u => u.Dir.Nome() + (u.Porta != null ? $" ({Stringa(u.Porta.Nome)})" : ""))
                .ToList();
            return uscite.Count > 0 ? "Uscite: " + string.Join(", ", uscite) + "." : "";
        }
        var coda = "";
        if (s.Sicura) coda = "(Questo è un luogo sicuro: puoi fare un RIPOSO LUNGO.)";

        if (enigma == null && string.IsNullOrWhiteSpace(s.EnigmaDopo))
        {
            var desc = Stringa(s.Descrizione);
            var usc = _a.MostraUscite ? ElencoUscite(true) : "";
            if (usc.Length > 0) desc += (desc.Length > 0 ? "^^" : "") + usc;
            if (coda.Length > 0) desc += (desc.Length > 0 ? "^^" : "") + coda;
            parti.Add($"description \"{desc}\"");
        }
        else
        {
            // descrizione che cambia quando l'enigma è risolto
            var r = new List<string> { $"print \"{Stringa(s.Descrizione)}\";" };
            if (!string.IsNullOrWhiteSpace(s.EnigmaDopo)) r.Add($"if (self.enigma_risolto) print \" {Stringa(s.EnigmaDopo)}\";");
            if (_a.MostraUscite)
            {
                var chiuse = ElencoUscite(false); var aperte = ElencoUscite(true);
                if (chiuse == aperte) { if (aperte.Length > 0) r.Add($"print \"^^{aperte}\";"); }
                else r.Add($"if (self.enigma_risolto) print \"^^{aperte}\"; else print \"^^{chiuse}\";");
            }
            if (coda.Length > 0) r.Add($"print \"^^{coda}\";");
            r.Add("new_line; rtrue;");
            parti.Add("description [;\n           " + string.Join("\n           ", r) + "\n       ]");
        }
        if (s.Traguardi != 1) parti.Add($"traguardi {s.Traguardi}");
        if (s.SaleDiLivello != LivelloStanza.Mai) parti.Add($"livello_su {(s.SaleDiLivello == LivelloStanza.AllArrivo ? 1 : 2)}");
        if (!string.IsNullOrWhiteSpace(s.TestoSuperata)) parti.Add($"testo_superata {Virgolettata(s.TestoSuperata)}");
        if (haMeccanismi)
        {
            if (!string.IsNullOrWhiteSpace(s.EnigmaRisolto)) parti.Add($"enigma_fine {Virgolettata(s.EnigmaRisolto)}");
            if (!string.IsNullOrWhiteSpace(s.EnigmaErrore)) parti.Add($"enigma_err {Virgolettata(s.EnigmaErrore)}");
        }

        var direzioniUsate = new HashSet<Direzione>();
        foreach (var c in _a.UsciteDi(s))
        {
            var dir = Modello.Avventura.DirezioneDa(c, s);
            direzioniUsate.Add(dir);
            var dest = c.Porta != null ? Id(c.Porta.Id) : Id(Modello.Avventura.AltroCapo(c, s));
            if (c == enigma)
            {
                var chiusa = string.IsNullOrWhiteSpace(s.EnigmaChiusa) ? "Il passaggio è bloccato." : s.EnigmaChiusa;
                parti.Add($"{dir.ProprietaInform()} [; if (self.enigma_risolto) return {dest}; {Virgolettata(chiusa)}; ]");
            }
            else if (s.UscitaSorvegliata == dir)
                parti.Add($"{dir.ProprietaInform()} [; return UscitaSorvegliata(self, {dest}, {s.CdSorvegliata}); ]");
            else parti.Add($"{dir.ProprietaInform()} {dest}");
        }
        foreach (var (dir, msg) in UsciteBloccate(s))
            if (direzioniUsate.Add(dir)) parti.Add($"{dir.ProprietaInform()} [; {Virgolettata(msg)}; ]");

        // Mano magica: recupera il premio di una prova
        var mano = s.Contenuto.OfType<Oggetto>().FirstOrDefault(o => o.ProvaManoMagica && o.ProvaPremioId != null && _ident.ContainsKey(o.ProvaPremioId));
        if (mano != null) parti.Add($"magehand [; return ManoMagicaPremio({Id(mano.Id)}, {Id(mano.ProvaPremioId!)}); ]");

        var arrivo = new List<string>();
        if (!string.IsNullOrWhiteSpace(s.TestoPrimoIngresso))
            arrivo.Add($"if (self.visto == 0) {{ self.visto = 1; print \"^{Stringa(s.TestoPrimoIngresso)}^\"; }}");
        if (s.IndizioCd > 0 && !string.IsNullOrWhiteSpace(s.IndizioTesto))
            arrivo.Add($"IndizioPercezione(self, {s.IndizioCd}, {Virgolettata(s.IndizioTesto)});");
        if (_a.Vittoria.Tipo == TipoVittoria.RaggiungereStanza && _a.Vittoria.BersaglioId == s.Id)
            arrivo.Add("Victory(); return;");
        if (arrivo.Count > 0)
        {
            if (!string.IsNullOrWhiteSpace(s.TestoPrimoIngresso)) parti.Add("visto 0");
            parti.Add("arrival [;\n           " + string.Join("\n           ", arrivo) + "\n           ArrivalStealth();\n       ]");
        }
        if (!string.IsNullOrWhiteSpace(s.CodiceAggiuntivo)) parti.Add(s.CodiceAggiuntivo.Trim().TrimEnd(','));

        R("  with " + string.Join(",\n       ", parti));
        var attr = new List<string>();
        if (s.Sicura) attr.Add("sicuro");
        if (s.Buia) attr.Add("~light");
        R(attr.Count > 0 ? $"  has  {string.Join(' ', attr)};" : "  ;");
        R();
    }

    /// <summary>Le righe «direzione: messaggio» del campo Uscite bloccate.</summary>
    public static IEnumerable<(Direzione Dir, string Messaggio)> UsciteBloccate(Stanza s)
    {
        foreach (var riga in (s.UsciteBloccate ?? "").Split('\n'))
        {
            var i = riga.IndexOf(':');
            if (i <= 0) continue;
            var nome = riga[..i].Trim().ToLowerInvariant();
            var msg = riga[(i + 1)..].Trim();
            var d = DirezioniUtil.Tutte.Where(x => SenzaAccenti(x.Nome()) == SenzaAccenti(nome) || x.ProprietaInform().StartsWith(nome + "_")).Cast<Direzione?>().FirstOrDefault();
            if (d != null && msg.Length > 0) yield return (d.Value, msg);
        }
    }

    private void ScriviPorta(Collegamento c)
    {
        var p = c.Porta!;
        Segna(p.Id, p.Nome);
        var a = Id(c.DaStanzaId); var b = Id(c.AStanzaId);
        var parti = new List<string>
        {
            "name " + string.Join(' ', ParoleDizionario(p.Nome, "porta").Select(ParolaInform)),
        };
        if (!string.IsNullOrWhiteSpace(p.Descrizione))
            parti.Add($"description [; print {Virgolettata(p.Descrizione)}; if (self has locked) \" È chiusa a chiave.\"; if (self has open) \" È aperta.\"; new_line; rtrue; ]");
        parti.Add(c.SoloAndata ? $"found_in {a}" : $"found_in {a} {b}");
        parti.Add($"lato_a {a}, dir_a {c.Direzione.ProprietaInform()}, dir_b {c.Direzione.Opposta().ProprietaInform()}");
        if (c.SoloAndata) parti.Add($"door_to {b}");
        if (p.ChiaveId != null && _ident.ContainsKey(p.ChiaveId)) parti.Add($"with_key {Id(p.ChiaveId)}");
        parti.Add($"cd_scasso {p.CdScasso}, cd_sfondare {p.CdSfondare}");
        R($"Porta {Id(p.Id)} {Virgolettata(p.Nome)}");
        R("  with " + string.Join(",\n       ", parti));
        var attr = new List<string> { p.Genere == Genere.Femminile ? "female" : "~female" };
        if (p.ChiusaAChiave) attr.Add("locked");
        R($"  has  {string.Join(' ', attr)};");
        R();
    }

    private static string SenzaAccenti(string t) =>
        new string(t.Normalize(System.Text.NormalizationForm.FormD).Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray()).ToLowerInvariant().Trim();

    private void ScriviEntita(Entita e, string genitore)
    {
        switch (e)
        {
            case Mostro m:
                // un mostro in riserva non è nella stanza finché qualcuno non lo evoca
                ScriviMostro(m, m.InRiserva ? "" : genitore);
                foreach (var b in m.Bottino) ScriviEntita(b, Id(m.Id));
                break;
            case Trappola t: ScriviTrappola(t, genitore); break;
            case Oggetto o:
                ScriviOggetto(o, genitore);
                // il premio di una prova resta nascosto finché non si riesce
                foreach (var f in o.Contenuto) ScriviEntita(f, f.Id == o.ProvaPremioId && o.ProvaAzione != AzioneProva.Nessuna ? "" : Id(o.Id));
                break;
        }
    }

    private static List<string> AttributiNome(Entita e, bool femminileDiClasse = false)
    {
        var attr = new List<string>();
        if (e.Genere == Genere.Femminile) attr.Add("female");
        else if (femminileDiClasse) attr.Add("~female");
        if (e.Plurale) attr.Add("pluralname");
        if (e.NomeProprio) attr.Add("proper");
        return attr;
    }

    private void Scrivi(string classe, Entita e, string genitore, List<string> parti, List<string> attr, string anche = "")
    {
        Segna(e.Id, e.Nome);
        var nomi = ParoleDizionario(e.Nome, e.Sinonimi);
        parti.Insert(0, "name " + string.Join(' ', nomi.Select(ParolaInform)));
        R($"{classe} {Id(e.Id)} {Virgolettata(e.Nome)} {genitore}");
        R("  with " + string.Join(",\n       ", parti));
        if (anche.Length > 0) R("  class " + anche);
        R(attr.Count > 0 ? $"  has  {string.Join(' ', attr)};" : "  ;");
        R();
    }

    private void ScriviOggetto(Oggetto o, string genitore)
    {
        var parti = new List<string>();
        // Armi e armature hanno una descrizione automatica con le statistiche
        if (!string.IsNullOrWhiteSpace(o.Descrizione) && o.Tipo is not (TipoOggetto.Arma or TipoOggetto.Armatura or TipoOggetto.Monete))
            parti.Add($"description {Virgolettata(o.Descrizione)}");
        // Le classi Monete e AcquaSanta sono femminili, Monete anche plurale: il nome scelto ha la precedenza
        bool classeFemminile = o.Tipo is TipoOggetto.Monete or TipoOggetto.AcquaSanta;
        var attr = AttributiNome(o, classeFemminile);
        if (o.Tipo == TipoOggetto.Monete && !o.Plurale) attr.Add("~pluralname");
        string classe = "Object";

        switch (o.Tipo)
        {
            case TipoOggetto.Scenario: attr.Add("scenery"); break;
            case TipoOggetto.Arma:
                classe = "Arma";
                parti.Add($"dmg_n {o.DanniN}, dmg_d {o.DanniD}, dmg_t {TipoDannoInform(o.TipoDanno)}, wprops {o.Proprieta}, mastery {o.Padronanza}");
                if (o.VersatileD > 0) parti.Add($"vers_d {o.VersatileD}");
                if (o.Quantita > 0) parti.Add($"quanti {o.Quantita}, quanti_max {o.Quantita}");
                break;
            case TipoOggetto.Armatura:
                classe = "Armatura";
                parti.Add($"ca_base {o.CaBase}, ca_dexmax ({o.CaDesMax}), ca_tipo {o.CaTipo}");
                break;
            case TipoOggetto.Pozione:
                classe = "Pozione";
                parti.Add(o.Superiore ? "heal_n 4, heal_d 4, heal_b 4" : "heal_n 2, heal_d 4, heal_b 2");
                break;
            case TipoOggetto.Chiave: classe = "Chiave"; break;
            case TipoOggetto.PiedeDiPorco: classe = "PiedeDiPorco"; break;
            case TipoOggetto.Scudo: classe = "Scudo"; break;
            case TipoOggetto.Monete: classe = "Monete"; parti.Add($"valore {o.Valore}"); break;
            case TipoOggetto.AcquaSanta: classe = "AcquaSanta"; break;
            case TipoOggetto.FuocoAlchimista: classe = "FuocoAlchimista"; break;
            case TipoOggetto.Forziere:
                classe = "Forziere";
                parti.Add($"cd_scasso {o.CdScasso}");
                if (o.ChiaveId != null && _ident.ContainsKey(o.ChiaveId)) parti.Add($"with_key {Id(o.ChiaveId)}");
                attr.Add("lockable");
                if (o.ChiusoAChiave) attr.Add("locked");
                break;
        }
        bool vinceQui = _a.Vittoria.Tipo == TipoVittoria.PrendereOggetto && _a.Vittoria.BersaglioId == o.Id && o.Tipo != TipoOggetto.Monete;
        var dopoPresa = new List<string>();
        if (o.SaleDiLivello && o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Monete or TipoOggetto.Forziere))
        {
            parti.Add("livello_su 1");
            dopoPresa.Add("if (self.livello_su) { self.livello_su = 0; SaliDiLivello(); }");
        }
        if (vinceQui) dopoPresa.Add("Victory(); rtrue;");
        // alla_presa vale sia per PRENDI sia quando l'oggetto viene consegnato in un dialogo
        if (dopoPresa.Count > 0)
        {
            parti.Add("alla_presa [; " + string.Join(" ", dopoPresa) + " rfalse; ]");
            parti.Add("after [; Take: return self.alla_presa(); ]");
        }

        // Meccanismi e fulcri
        if (o.Tipo == TipoOggetto.Meccanismo)
        {
            classe = "Meccanismo";
            parti.Add($"ordine {o.Ordine}");
            if (!string.IsNullOrWhiteSpace(o.TestoAttivazione)) parti.Add($"testo_ok {Virgolettata(o.TestoAttivazione)}");
        }
        if (o.Tipo == TipoOggetto.Fulcro)
        {
            classe = "Fulcro";
            parti.Add($"f_ca {o.FulcroCa}, f_pf {o.FulcroPf}, f_cd {o.FulcroCd}, f_nonmorti {B(o.FulcroNonMorti)}");
            if (!string.IsNullOrWhiteSpace(o.FulcroTesto)) parti.Add($"f_testo {Virgolettata(o.FulcroTesto)}");
            if (o.FulcroLegatoId != null && _ident.ContainsKey(o.FulcroLegatoId)) parti.Add($"f_legato {Id(o.FulcroLegatoId)}");
            if (!string.IsNullOrWhiteSpace(o.FulcroTestoLegato)) parti.Add($"f_testo_legato {Virgolettata(o.FulcroTestoLegato)}");
        }

        // Prima di prendere/usare: oggetti custoditi e prove di abilità
        var prima = new List<string>();
        if (o.CustoditoDaId != null && _ident.ContainsKey(o.CustoditoDaId))
        {
            var testo = string.IsNullOrWhiteSpace(o.TestoCustodito) ? "Qualcuno te lo impedisce: prima devi sconfiggerlo!" : o.TestoCustodito;
            prima.Add($"Take: if ({Id(o.CustoditoDaId)} in location && {Id(o.CustoditoDaId)}.mhp > 0) {Virgolettata(testo)};");
        }
        string? chiamataProva = null;
        if (o.ProvaAzione != AzioneProva.Nessuna)
        {
            parti.Add("pr_fatta 0");
            var premio = o.ProvaPremioId != null && _ident.ContainsKey(o.ProvaPremioId) ? Id(o.ProvaPremioId) : "0";
            var ab2 = o.ProvaAbilita2.HasValue ? ((int)o.ProvaAbilita2.Value).ToString() : "(-1)";
            chiamataProva = $"ProvaOggetto(self, {(int)o.ProvaAbilita}, {ab2}, {o.ProvaCd}, {StringaOZero(o.ProvaSuccesso)}, {StringaOZero(o.ProvaFallimento)}, " +
                            $"{premio}, {B(o.ProvaPremioSempre)}, {o.ProvaDanniN}, {o.ProvaDanniD}, {B(o.ProvaAzione == AzioneProva.Esaminare)});";
            if (o.ProvaAzione == AzioneProva.Raccogliere) prima.Add($"Take, Search, Pull, Push: {chiamataProva} rtrue;");
            if (o.ProvaAzione == AzioneProva.Calarsi) prima.Add($"Enter, Climb: {chiamataProva} rtrue;");
        }
        if (prima.Count > 0) parti.Add("before [;\n         " + string.Join("\n         ", prima) + "\n       ]");

        // Descrizione con prova di conoscenza o Ispirazione alla prima lettura
        bool provaLettura = o.ProvaAzione == AzioneProva.Esaminare;
        if (provaLettura || o.DaIspirazione)
        {
            parti.RemoveAll(x => x.StartsWith("description "));
            var corpo = new List<string> { $"print \"{Stringa(o.Descrizione)}\"; new_line;" };
            if (provaLettura) corpo.Add($"if (self.pr_fatta == 0) {{ new_line; {chiamataProva} }}");
            if (o.DaIspirazione) { parti.Add("isp_fatta 0"); corpo.Add($"DaIspirazione(self, {StringaOZero(o.TestoIspirazione)});"); }
            corpo.Add("rtrue;");
            parti.Add("description [;\n           " + string.Join("\n           ", corpo) + "\n       ]");
        }
        // Distruzione: prova di Forza (Atletica) con un solo tentativo (RompiOggetto nel motore)
        if (o.Distruttibile && Oggetto.PuoEssereDistruttibile(o.Tipo))
        {
            parti.Add($"cd_rompere {Math.Max(1, o.CdRompere)}, rompi_tentato 0, rompi_rumore {B(o.RompereFaRumore)}");
            if (!string.IsNullOrWhiteSpace(o.TestoDistrutto)) parti.Add($"testo_rotto {Virgolettata(o.TestoDistrutto)}");
            if (o.ProvaAzione != AzioneProva.Nessuna && o.ProvaPremioId != null && _ident.ContainsKey(o.ProvaPremioId))
                parti.Add($"rompi_premio {Id(o.ProvaPremioId)}");
        }
        // Se il contenitore va in pezzi: i fragili si rompono al 50%, gli importanti mai
        if (o.Fragile)
        {
            if (!string.IsNullOrWhiteSpace(o.TestoFrantumi)) parti.Add($"frantumi {Virgolettata(o.TestoFrantumi)}");
            else if (!Oggetto.FragileDiSerie(o.Tipo)) parti.Add("frantumi 1");
            if (ImportanteEffettivo(o)) parti.Add("importante 1");
        }
        else if (Oggetto.FragileDiSerie(o.Tipo)) parti.Add("frantumi 0");
        // chi porta un oggetto importante e se ne va (l'eroe è sconfitto ma vivo) lo lascia cadere: le chiavi il motore le conosce già
        if (!o.Fragile && o.Tipo != TipoOggetto.Chiave && ImportanteEffettivo(o)) parti.Add("importante 1");
        if (!string.IsNullOrWhiteSpace(o.CodiceAggiuntivo)) parti.Add(o.CodiceAggiuntivo.Trim().TrimEnd(','));
        bool magico = o.Scheda != null && Oggetto.PuoAvereScheda(o.Tipo);
        if (magico) ScriviScheda(o, o.Scheda!, parti, attr);
        Scrivi(classe, o, genitore, parti, attr, magico ? "Magico" : "");
    }

    /// <summary>La scheda dell'oggetto nelle proprietà mg_* della classe Magico (dnd_magici.h): si scrive solo ciò che serve.</summary>
    private static void ScriviScheda(Oggetto o, SchedaMagica m, List<string> parti, List<string> attr)
    {
        var p = new List<string> { $"mg_rar {(int)m.Rarita}", $"mg_tipo {Virgolettata(Catalogo.SchedeOggetti.Tipo(o))}" };
        void Se(string nome, int valore) { if (valore != 0) p.Add($"{nome} {(valore < 0 ? $"({valore})" : valore.ToString())}"); }
        void SeVero(string nome, bool valore) { if (valore) p.Add(nome + " 1"); }
        // armi e armature hanno la descrizione con le statistiche: quella dell'autore si legge nella scheda
        var testo = Catalogo.SchedeOggetti.Testo(o);
        if (o.Tipo is TipoOggetto.Arma or TipoOggetto.Armatura && !string.IsNullOrWhiteSpace(o.Descrizione))
            testo = testo.Length > 0 ? o.Descrizione.Trim() + "\n" + testo : o.Descrizione.Trim();
        if (testo.Length > 0) parti.Add($"mg_testo {Virgolettata(testo)}");
        SeVero("mg_sint", m.Sintonia);
        if (m.Sintonia) Se("mg_cl", m.Classi);
        if (o.Tipo == TipoOggetto.Arma)
        {
            Se("mg_bonus", m.BonusArma);
            if (m.DannoExtraN > 0) { p.Add($"mg_dn {m.DannoExtraN}, mg_dd {m.DannoExtraD}, mg_dt {TipoDannoInform(m.DannoExtraTipo)}"); SeVero("mg_solo", m.SoloNonMorti); }
        }
        Se("mg_ca", m.BonusCa); Se("mg_ts", m.BonusTiriSalvezza); Se("mg_prb", m.BonusProve); Se("mg_inc", m.BonusIncantesimi); Se("mg_icd", m.BonusCd); Se("mg_vel", m.BonusVelocita);
        SeVero("mg_nudo", m.SoloSenzaArmatura);
        if (m.Caratteristica is { } c) p.Add($"mg_car {(int)c + 1}, mg_val {m.Punteggio}");
        Se("mg_prova", m.VantaggioAbilita); Se("mg_resist", m.Resistenze);
        SeVero("mg_iniz", m.VantaggioIniziativa); SeVero("mg_nocrit", m.NienteCritici); SeVero("mg_luce", m.FaLuce);
        bool lancia = m.Effetto == EffettoMagico.Incantesimo;
        if (m.Effetto != EffettoMagico.Nessuno && (!lancia || Catalogo.SchedeOggetti.Incantesimo(m.Incantesimo) != null))
        {
            p.Add($"mg_eff {(int)m.Effetto}");
            if (lancia) { p.Add("mg_magia " + m.Incantesimo); Se("mg_liv", m.LivelloIncantesimo); }
            else p.Add($"mg_n {m.Dadi}, mg_d {Math.Max(1, m.Facce)}, mg_k {(m.Piu < 0 ? $"({m.Piu})" : m.Piu)}, mg_t {TipoDannoInform(m.TipoDanno)}");
            if (m.TiroSalvezza is { } ts && !lancia) p.Add($"mg_tsa {(int)ts + 1}");
            Se("mg_cd", m.CdEffetto);
            if (!string.IsNullOrWhiteSpace(m.Frase)) parti.Add($"mg_frase {Virgolettata(m.Frase)}");
            bool consuma = m.SiConsuma || m.Effetto == EffettoMagico.FinoAlRiposo; // i bonus temporanei passano dall'oggetto al personaggio
            SeVero("mg_cons", consuma); SeVero("mg_azb", m.AzioneBonus);
            if (m.Cariche > 0 && !consuma) p.Add($"cariche {m.Cariche}, cariche_max {m.Cariche}, mg_ric {(int)m.Ricarica}");
        }
        parti.Add(string.Join(", ", p));
        if (m.SiIndossa && o.Tipo == TipoOggetto.Meraviglioso) attr.Add("clothing");
    }

    /// <summary>
    /// Importante per scelta dell'autore o perché senza di lui l'avventura si blocca: l'oggetto della vittoria,
    /// una chiave usata da porte o forzieri, un oggetto chiesto in un dialogo o che fa salire di livello.
    /// </summary>
    private bool ImportanteEffettivo(Oggetto o) =>
        o.Importante || o.Tipo == TipoOggetto.Chiave || o.SaleDiLivello
        || (_a.Vittoria.Tipo == TipoVittoria.PrendereOggetto && _a.Vittoria.BersaglioId == o.Id)
        || _a.Collegamenti.Any(c => c.Porta?.ChiaveId == o.Id)
        || _a.TutteLeEntita().OfType<Mostro>().Any(m => m.Dialogo.Any(n => n.Risposte.Any(r => r.RichiedeId == o.Id)))
        || _a.TutteLeEntita().OfType<Oggetto>().Any(x => x.ChiaveId == o.Id);

    private void ScriviMostro(Mostro m, string genitore)
    {
        var p = new List<string>();
        // il motore chiede sempre una descrizione quando si esamina un mostro
        p.Add($"description {Virgolettata(string.IsNullOrWhiteSpace(m.Descrizione) ? TestoInform.Maiuscola(m.Nome) + "." : m.Descrizione)}");
        p.Add($"mhp {m.PuntiFerita}, mmaxhp {m.PuntiFerita}, mac {m.ClasseArmatura}, mspeed {m.Velocita}, mdist {m.Distanza}, mpp {m.PercezionePassiva}, minit ({m.Iniziativa}), mcr {m.GradoSfida}");
        p.Add($"msaves ({m.TsForza}) ({m.TsDestrezza}) ({m.TsCostituzione}) ({m.TsIntelligenza}) ({m.TsSaggezza}) ({m.TsCarisma})");
        if (m.Resistenze != 0 || m.Vulnerabilita != 0 || m.Immunita != 0) p.Add($"mres {m.Resistenze}, mvul {m.Vulnerabilita}, mimm {m.Immunita}");
        p.Add($"att_name {Virgolettata(m.NomeAttacco)}, att_bonus {m.BonusAttacco}, att_n {m.DanniN}, att_d {m.DanniD}, att_dmg {m.BonusDanni}, att_type {TipoDannoInform(m.TipoDanno)}");
        if (m.NumeroAttacchi > 1) p.Add($"matt_count {m.NumeroAttacchi}");
        if (!string.IsNullOrWhiteSpace(m.NomeAttaccoDistanza))
            p.Add($"r_name {Virgolettata(m.NomeAttaccoDistanza)}, r_bonus {m.BonusDistanza}, r_n {m.DanniDistanzaN}, r_d {m.DanniDistanzaD}, r_dmg {m.BonusDanniDistanza}, r_type {TipoDannoInform(m.TipoDannoDistanza)}");
        if (m.FugaAgile || m.Morale || m.TempraNonMorta) p.Add($"mfuga_agile {B(m.FugaAgile)}, mmorale {B(m.Morale)}, mfortitude {B(m.TempraNonMorta)}");
        if (!string.IsNullOrWhiteSpace(m.Resti)) p.Add($"mresti {Virgolettata(m.Resti)}");
        if (m.SaleDiLivello) p.Add("livello_su 1");
        if (_gemelli.TryGetValue(m.Id, out var numero)) p.Add($"mnum {numero}");
        if (m.Dialogo.Count > 0) p.Add($"dialogo {Id(m.Dialogo[0].Id)}");

        void Testo(string prop, string t) { if (!string.IsNullOrWhiteSpace(t)) p.Add($"{prop} {Virgolettata(t)}"); }
        if (m.Comportamento is Comportamento.Guardingo or Comportamento.Pacifico)
        {
            Testo("soc_saluto", m.Saluto); Testo("soc_ira", m.Ira); Testo("soc_info", m.Informazioni);
            Testo("soc_fuga", m.Fuga); Testo("soc_parla", m.Parla);
            p.Add($"soc_cd_intim {m.CdIntimidire}, soc_cd_pers {m.CdPersuadere}, soc_cd_ingan {m.CdIngannare}, soc_prezzo {m.Prezzo}");
        }

        bool vittoria = _a.Vittoria.Tipo == TipoVittoria.SconfiggereMostro && _a.Vittoria.BersaglioId == m.Id;
        if (vittoria) p.Add("finale 1");
        if (!string.IsNullOrWhiteSpace(m.TestoMorte) || vittoria)
        {
            var corpo = string.IsNullOrWhiteSpace(m.TestoMorte) ? "" : $"print \"^{Stringa(m.TestoMorte)}\"; ";
            if (vittoria) corpo += "Victory(); ";
            p.Add($"mdeath [; {corpo}]");
        }
        if (!string.IsNullOrWhiteSpace(m.Grido)) p.Add($"grido {Virgolettata(m.Grido)}, grido_fatto 0");

        // Abilità speciali: diventano la routine mturn del mostro
        var turno = new List<string>();
        if (!string.IsNullOrWhiteSpace(m.Sfida))
        {
            p.Add("ab_sfida 0");
            turno.Add($"if (self.ab_sfida == 0 && self.mdist > 5) {{ self.ab_sfida = 1; print {Virgolettata(m.Sfida)}; new_line; rtrue; }}");
        }
        var evocati = m.EvocaIds.Where(_ident.ContainsKey).Distinct().ToList();
        if (evocati.Count > 0)
        {
            p.Add("ab_evoca 0");
            var fulcro = m.EvocaFulcroId != null && _ident.ContainsKey(m.EvocaFulcroId) ? Id(m.EvocaFulcroId) : "0";
            if (evocati.Count == 1)
                turno.Add($"if (self.ab_evoca == 0 && {Id(evocati[0])} notin location && FulcroIntegro({fulcro})) {{ self.ab_evoca = 1; AbEvoca(self, {Id(evocati[0])}, {StringaOZero(m.EvocaTesto)}); rtrue; }}");
            else
            {
                // più mostri, tutti nello stesso turno: un testo solo, poi ognuno entra nel combattimento come in AbEvoca
                var fuori = string.Join(" || ", evocati.Select(e => $"{Id(e)} notin location"));
                var testo = string.IsNullOrWhiteSpace(m.EvocaTesto) ? $"evoca i suoi servitori: ne compaiono {evocati.Count}!" : m.EvocaTesto;
                var entrano = string.Concat(evocati.Select(e =>
                    $" if ({Id(e)} notin location) {{ move {Id(e)} to location; give {Id(e)} ostile ~ignaro ~dormiente; {Id(e)}.mdist = 20; AddToInitiative({Id(e)}); }}"));
                turno.Add($"if (self.ab_evoca == 0 && ({fuori}) && FulcroIntegro({fulcro})) {{ self.ab_evoca = 1; print {Virgolettata(testo)}; new_line;{entrano} rtrue; }}");
            }
        }
        if (m.RitirataUsi > 0)
        {
            p.Add("ab_rit 0");
            turno.Add($"if (self.mdist <= 5) {{ if (self.ab_rit < {m.RitirataUsi} && random(3) == 1) {{ self.ab_rit++; AbRitirata(self, {StringaOZero(m.RitirataTesto)}); rtrue; }} rfalse; }}");
        }
        if (m.IncantesimoUsi > 0)
        {
            p.Add("ab_inc 0");
            turno.Add($"if (self.ab_inc < {m.IncantesimoUsi}) {{ self.ab_inc++; AbIncantesimo(self, {StringaOZero(m.IncantesimoTesto)}, {CarInform(m.IncantesimoTs)}, {m.IncantesimoCd}, " +
                      $"{m.IncantesimoDanniN}, {m.IncantesimoDanniD}, {TipoDannoInform(m.IncantesimoTipo)}, {B(m.IncantesimoAvvelena)}); rtrue; }}");
        }
        if (turno.Count > 0) p.Add("mturn [;\n           " + string.Join("\n           ", turno) + "\n           rfalse;\n       ]");
        if (!string.IsNullOrWhiteSpace(m.CodiceAggiuntivo)) p.Add(m.CodiceAggiuntivo.Trim().TrimEnd(','));

        var attr = AttributiNome(m);
        attr.Add(m.Comportamento switch
        {
            Comportamento.Ostile => "ostile",
            Comportamento.Guardingo => "guardingo",
            Comportamento.Dormiente => "dormiente",
            _ => "pacifico"
        });
        if (m.NonMorto) attr.Add("nonmorto");
        if (m.Umanoide) attr.Add("umanoide");
        if (m.Inorganico) attr.Add("inorganico");
        Scrivi("Mostro", m, genitore, p, attr);
    }

    private static string PrimaParola(string parole) =>
        (parole ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault() ?? "dettaglio";

    /// <summary>Un dettaglio della scena: oggetto "scenery" con le sue parole e la sua descrizione.</summary>
    private void ScriviDettaglio(DettaglioScena d, string stanza)
    {
        var parole = d.Parole.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var (nome, femminile, plurale) = GenereDettaglio(parole);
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

    private static readonly HashSet<string> FemminiliInE = new(StringComparer.OrdinalIgnoreCase)
    {
        "gente", "cassaforte", "trave", "torre", "siepe", "pelle", "chiave", "nave", "notte", "parte", "parete", "fonte",
        "voce", "croce", "luce", "neve", "rete", "morte", "arte", "classe", "legge", "lente", "carne", "polvere", "cenere",
        "nube", "valle", "madre", "fede", "mente", "sorte", "ape", "fame", "sete", "febbre", "botte", "radice", "foce",
        "lapide", "base", "fronte", "mole", "quercia", "serpe", "tigre", "volpe", "sorgente", "corrente", "chiave"
    };
    private static readonly HashSet<string> MaschiliInE = new(StringComparer.OrdinalIgnoreCase)
    {
        "fiume", "ponte", "pane", "sole", "mare", "fiore", "cuore", "nome", "monte", "dente", "piede", "cane", "sangue",
        "colle", "padre", "latte", "miele", "sale", "re", "verme", "vate", "pesce", "seme", "baule", "orefice", "carcere"
    };
    private static readonly HashSet<string> MaschiliInA = new(StringComparer.OrdinalIgnoreCase)
    {
        "problema", "sistema", "tema", "clima", "pianeta", "poeta", "programma", "dramma", "schema", "panorama", "diadema",
        "emblema", "enigma", "stemma", "teorema", "pigiama", "papa", "profeta", "monarca", "patriarca", "cinema", "vaglia"
    };

    /// <summary>
    /// Genere e numero di un dettaglio della stanza, dal primo nome: un articolo scritto dall'autore ("le sagome",
    /// "la trave") decide; altrimenti la desinenza, con le eccezioni più comuni ("la cassaforte", "le torri", "la mano").
    /// </summary>
    public static (string Nome, bool Femminile, bool Plurale) GenereDettaglio(string[] parole)
    {
        var nome = parole.FirstOrDefault() ?? "dettaglio";
        var art = System.Text.RegularExpressions.Regex.Match(nome, @"^(?:(il|lo|la|i|gli|le)\s+|(l')\s*)(.+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (art.Success)
        {
            var a = (art.Groups[1].Success ? art.Groups[1].Value : art.Groups[2].Value).ToLowerInvariant();
            var resto = art.Groups[3].Value.Trim();
            bool fem = a is "la" or "le" || (a == "l'" && Genere1(resto, parole).Femminile);
            bool plu = a is "i" or "gli" or "le";
            return (resto, fem, plu);
        }
        var g = Genere1(nome, parole);
        return (nome, g.Femminile, g.Plurale);
    }

    /// <summary>Genere e numero di una parola, solo quando la desinenza o gli elenchi li rendono sicuri; altrimenti null.</summary>
    internal static (bool Femminile, bool Plurale)? GenereSicuro(string parola)
    {
        var w = parola.ToLowerInvariant();
        bool nota = w[^1] is 'a' or 'o' or 'i' || FemminiliInE.Contains(w) || MaschiliInE.Contains(w) || w.EndsWith("zione") || w.EndsWith("sione");
        return nota ? Genere1(w, Array.Empty<string>()) : null;
    }

    private static (bool Femminile, bool Plurale) Genere1(string nome, string[] parole)
    {
        var w = nome.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToLowerInvariant() ?? "";
        if (w.Length < 2) return (false, false);
        var radice = w[..^1];
        bool InElenco(string s) => parole.Any(p => string.Equals(p.Trim(), s, StringComparison.OrdinalIgnoreCase));
        switch (w[^1])
        {
            case 'a': return (!MaschiliInA.Contains(w), false);
            case 'o': return (w is "mano" or "radio" or "foto" or "eco" or "moto" or "auto", false);
            case 'i':
                if (FemminiliInE.Contains(radice + "e")) return (true, true);
                return (false, true);
            case 'e':
                if (FemminiliInE.Contains(w) || w.EndsWith("zione") || w.EndsWith("sione") || w.EndsWith("gione") || w.EndsWith("tudine")) return (true, false);
                if (MaschiliInE.Contains(w)) return (false, false);
                if (w.EndsWith("che") || w.EndsWith("ghe") || InElenco(radice + "a")) return (true, true);
                if (w.EndsWith("iere") || w.EndsWith("ere") || w.EndsWith("ore") || w.EndsWith("ale") || w.EndsWith("ile")
                    || w.EndsWith("are") || w.EndsWith("one") || w.EndsWith("ume") || w.EndsWith("ante") || w.EndsWith("ente")
                    || w.EndsWith("onte")) return (false, false);
                return (true, true);
            default: return (false, false);
        }
    }

    /// <summary>La conversazione di un mostro o PNG: un NodoDialogo per battuta, con le risposte come figli.</summary>
    private void ScriviDialogo(Mostro m)
    {
        Segna(m.Id, "dialogo di " + m.Nome);
        string Nodo(string? id) => id != null && _ident.ContainsKey(id) && m.Dialogo.Any(n => n.Id == id) ? Id(id) : "0";
        foreach (var n in m.Dialogo)
        {
            var obj = n.Effetto switch
            {
                EffettoDialogo.AprePassaggio => n.OggettoId != null && _ident.ContainsKey(n.OggettoId) ? Id(n.OggettoId) : "0",
                EffettoDialogo.DaOggetto or EffettoDialogo.PrendeOggetto => n.OggettoId != null && _ident.ContainsKey(n.OggettoId) ? Id(n.OggettoId) : "0",
                _ => "0",
            };
            R($"NodoDialogo {Id(n.Id)} \"(battuta)\"");
            R($"  with testo {StringaOZero(n.Testo)}, effetto {(int)n.Effetto}, effetto_ogg {obj}, effetto_n {n.Quantita};");
            foreach (var r in n.Risposte)
            {
                var richiede = r.RichiedeId != null && _ident.ContainsKey(r.RichiedeId) ? Id(r.RichiedeId) : "0";
                R("Battuta -> \"(risposta)\"");
                R($"  with testo {StringaOZero(string.IsNullOrWhiteSpace(r.Testo) ? "..." : r.Testo)}, prova {(r.Prova.HasValue ? ((int)r.Prova.Value).ToString() : "(-1)")}, cd {r.Cd},");
                R($"       verso {Nodo(r.SuccessoId)}, verso_ko {Nodo(r.FallimentoId)}, richiede {richiede}, costo {r.Costo}, una_volta {B(r.UnaVolta)};");
            }
            R();
        }
    }

    private void ScriviTrappola(Trappola t, string genitore)
    {
        var p = new List<string>
        {
            $"trap_dir {t.Direzione.ProprietaInform()}, cd_perc {t.CdPercezione}, cd_disinnesco {t.CdDisinnesco}, cd_ts {t.CdTiroSalvezza}, ts_car {CarInform(t.TiroSalvezza)}",
            $"dmg_n {t.DanniN}, dmg_d {t.DanniD}, dmg_t {TipoDannoInform(t.TipoDanno)}, cd_veleno {t.CdVeleno}",
        };
        if (!string.IsNullOrWhiteSpace(t.TestoTrovata)) p.Add($"testo_trovata {Virgolettata(t.TestoTrovata)}");
        if (!string.IsNullOrWhiteSpace(t.TestoScatto)) p.Add($"testo_scatto {Virgolettata(t.TestoScatto)}");
        if (!string.IsNullOrWhiteSpace(t.Descrizione)) p.Add($"testo_esame {Virgolettata(t.Descrizione)}");
        Scrivi("Trappola", t, genitore, p, AttributiNome(t, femminileDiClasse: true));
    }

    private void Finale()
    {
        R("! ==========================================================================");
        R("!  INIZIO E FINE");
        R("! ==========================================================================");
        R("[ Epilogo;");
        if (!string.IsNullOrWhiteSpace(_a.Epilogo)) R($"    print \"^^{Stringa(_a.Epilogo)}^\";");
        R("];");
        R();
        var inizio = _a.TrovaStanza(_a.StanzaInizialeId) ?? _a.Stanze.FirstOrDefault();
        R("[ Initialise;");
        R($"    location = {(inizio != null ? Id(inizio.Id) : "thedark")};");
        R("    lookmode = 2;");
        R($"    print \"^^^{Stringa(_a.Titolo.ToUpperInvariant())}^^\";");
        if (!string.IsNullOrWhiteSpace(_a.Introduzione)) R($"    print \"{Stringa(_a.Introduzione)}^\";");
        R("    CharacterCreation();");
        foreach (var id in _a.InTascaPerProva.Where(x => _a.TrovaEntita(x) is Oggetto)) R($"    move {Id(id)} to player;   ! partita di prova");
        if (!string.IsNullOrWhiteSpace(_a.TestoInizio)) R($"    print \"^^{Stringa(_a.TestoInizio)}^\";");
        R("];");
        R();
        R("Include \"forgialinguag\";");
        R("Include \"dnd_grammar.h\";");
        if (!string.IsNullOrWhiteSpace(_a.CodiceAggiuntivo))
        {
            R();
            R("! ==========================================================================");
            R("!  CODICE AGGIUNTIVO DELL'AUTORE");
            R("! ==========================================================================");
            R(_a.CodiceAggiuntivo.Trim());
        }
    }

    private static string StringaOZero(string? t) => string.IsNullOrWhiteSpace(t) ? "0" : Virgolettata(t);

    private static int B(bool b) => b ? 1 : 0;

    public static string TipoDannoInform(TipoDanno t) => t switch
    {
        TipoDanno.Tagliente => "DT_TAGLIENTE", TipoDanno.Perforante => "DT_PERFORANTE", TipoDanno.Contundente => "DT_CONTUNDENTE",
        TipoDanno.Fuoco => "DT_FUOCO", TipoDanno.Freddo => "DT_FREDDO", TipoDanno.Radiante => "DT_RADIANTE",
        TipoDanno.Necrotico => "DT_NECROTICO", TipoDanno.Forza => "DT_FORZA", TipoDanno.Veleno => "DT_VELENO",
        TipoDanno.Tuono => "DT_TUONO", TipoDanno.Acido => "DT_ACIDO", TipoDanno.Fulmine => "DT_FULMINE", _ => "DT_PSICHICO"
    };

    private static string CarInform(Caratteristica c) => c switch
    {
        Caratteristica.Forza => "FOR", Caratteristica.Destrezza => "DES", Caratteristica.Costituzione => "COS",
        Caratteristica.Intelligenza => "INT", Caratteristica.Saggezza => "SAG", _ => "CAR"
    };
}
