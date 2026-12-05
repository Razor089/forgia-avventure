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

    private GeneratoreInform(Avventura a) => _a = a;

    public static CodiceGenerato Genera(Avventura a) => new GeneratoreInform(a).Esegui();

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

        Finale();
        return new CodiceGenerato { Testo = _sb.ToString(), Segnaposti = _segnaposti };
    }

    private void AssegnaIdentificatori()
    {
        foreach (var s in _a.Stanze) _ident[s.Id] = Identificatore("st", s.Nome, _usati);
        foreach (var c in _a.Collegamenti.Where(c => c.Porta != null)) _ident[c.Porta!.Id] = Identificatore("po", c.Porta!.Nome, _usati);
        foreach (var e in _a.TutteLeEntita())
        {
            var pref = e switch { Mostro => "mo", Trappola => "tr", _ => "og" };
            _ident[e.Id] = Identificatore(pref, e.Nome, _usati);
        }
    }

    private void Intestazione()
    {
        R("!% -G");
        R("!% -Cu");
        R("!% $DICT_WORD_SIZE=12");
        R("!% +language_name=italian");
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
        R("Include \"Parser\";");
        R("Include \"VerbLib\";");
        R("Include \"Replace\";");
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

        var desc = Stringa(s.Descrizione);
        if (_a.MostraUscite)
        {
            var uscite = _a.UsciteDi(s)
                .Select(c => (Dir: Modello.Avventura.DirezioneDa(c, s), c.Porta))
                .OrderBy(u => u.Dir)
                .Select(u => u.Dir.Nome() + (u.Porta != null ? $" ({Stringa(u.Porta.Nome)})" : ""))
                .ToList();
            if (uscite.Count > 0) desc += (desc.Length > 0 ? "^^" : "") + "Uscite: " + string.Join(", ", uscite) + ".";
        }
        if (s.Sicura) desc += (desc.Length > 0 ? "^^" : "") + "(Questo è un luogo sicuro: puoi fare un RIPOSO LUNGO.)";
        parti.Add($"description \"{desc}\"");
        if (s.Traguardi != 1) parti.Add($"traguardi {s.Traguardi}");
        if (s.SaleDiLivello != LivelloStanza.Mai) parti.Add($"livello_su {(s.SaleDiLivello == LivelloStanza.AllArrivo ? 1 : 2)}");

        foreach (var c in _a.UsciteDi(s))
        {
            var dir = Modello.Avventura.DirezioneDa(c, s);
            var dest = c.Porta != null ? Id(c.Porta.Id) : Id(Modello.Avventura.AltroCapo(c, s));
            parti.Add($"{dir.ProprietaInform()} {dest}");
        }

        var arrivo = new List<string>();
        if (!string.IsNullOrWhiteSpace(s.TestoPrimoIngresso))
            arrivo.Add($"if (self.visto == 0) {{ self.visto = 1; print \"^{Stringa(s.TestoPrimoIngresso)}^\"; }}");
        if (_a.Vittoria.Tipo == TipoVittoria.RaggiungereStanza && _a.Vittoria.BersaglioId == s.Id)
            arrivo.Add("Victory(); return;");
        if (arrivo.Count > 0)
        {
            if (!string.IsNullOrWhiteSpace(s.TestoPrimoIngresso)) parti.Add("visto 0");
            parti.Add("arrival [;\n           " + string.Join("\n           ", arrivo) + "\n           ArrivalStealth();\n       ]");
        }

        R("  with " + string.Join(",\n       ", parti));
        var attr = new List<string>();
        if (s.Sicura) attr.Add("sicuro");
        if (s.Buia) attr.Add("~light");
        R(attr.Count > 0 ? $"  has  {string.Join(' ', attr)};" : "  ;");
        R();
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

    private void ScriviEntita(Entita e, string genitore)
    {
        switch (e)
        {
            case Mostro m: ScriviMostro(m, genitore); foreach (var b in m.Bottino) ScriviEntita(b, Id(m.Id)); break;
            case Trappola t: ScriviTrappola(t, genitore); break;
            case Oggetto o: ScriviOggetto(o, genitore); foreach (var f in o.Contenuto) ScriviEntita(f, Id(o.Id)); break;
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

    private void Scrivi(string classe, Entita e, string genitore, List<string> parti, List<string> attr)
    {
        Segna(e.Id, e.Nome);
        var nomi = ParoleDizionario(e.Nome, e.Sinonimi);
        parti.Insert(0, "name " + string.Join(' ', nomi.Select(ParolaInform)));
        R($"{classe} {Id(e.Id)} {Virgolettata(e.Nome)} {genitore}");
        R("  with " + string.Join(",\n       ", parti));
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
        if (o.SaleDiLivello && o.Tipo is not (TipoOggetto.Scenario or TipoOggetto.Monete or TipoOggetto.Forziere))
        {
            parti.Add("livello_su 1");
            parti.Add("after [; Take: if (self.livello_su) { self.livello_su = 0; SaliDiLivello(); }" + (vinceQui ? " Victory(); rtrue;" : "") + " ]");
        }
        else if (vinceQui) parti.Add("after [; Take: Victory(); rtrue; ]");
        Scrivi(classe, o, genitore, parti, attr);
    }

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

        void Testo(string prop, string t) { if (!string.IsNullOrWhiteSpace(t)) p.Add($"{prop} {Virgolettata(t)}"); }
        if (m.Comportamento is Comportamento.Guardingo or Comportamento.Pacifico)
        {
            Testo("soc_saluto", m.Saluto); Testo("soc_ira", m.Ira); Testo("soc_info", m.Informazioni);
            Testo("soc_fuga", m.Fuga); Testo("soc_parla", m.Parla);
            p.Add($"soc_cd_intim {m.CdIntimidire}, soc_cd_pers {m.CdPersuadere}, soc_cd_ingan {m.CdIngannare}, soc_prezzo {m.Prezzo}");
        }

        bool vittoria = _a.Vittoria.Tipo == TipoVittoria.SconfiggereMostro && _a.Vittoria.BersaglioId == m.Id;
        if (!string.IsNullOrWhiteSpace(m.TestoMorte) || vittoria)
        {
            var corpo = string.IsNullOrWhiteSpace(m.TestoMorte) ? "" : $"print \"^{Stringa(m.TestoMorte)}\"; ";
            if (vittoria) corpo += "Victory(); ";
            p.Add($"mdeath [; {corpo}]");
        }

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
        Scrivi("Mostro", m, genitore, p, attr);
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
        if (!string.IsNullOrWhiteSpace(_a.TestoInizio)) R($"    print \"^^{Stringa(_a.TestoInizio)}^\";");
        R("];");
        R();
        R("Include \"ItalianG\";");
        R("Include \"dnd_grammar.h\";");
    }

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
