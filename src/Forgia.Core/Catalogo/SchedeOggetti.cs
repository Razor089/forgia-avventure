using System.Text;
using Forgia.Core.Modello;

namespace Forgia.Core.Catalogo;

/// <summary>Un incantesimo che un oggetto può lanciare: l'oggetto Inform del motore, il nome, il livello e se vuole un bersaglio.</summary>
public sealed record IncantesimoOggetto(string Chiave, string Nome, int Livello, bool Bersaglio);

/// <summary>
/// Le parole della scheda di un oggetto: rarità, riga del tipo e testo delle regole scritto dalle impostazioni.
/// Le usano il gioco generato, il pannello Proprietà e le carte da stampare, che così dicono sempre la stessa cosa.
/// </summary>
public static class SchedeOggetti
{
    /// <summary>Gli incantesimi del motore, tolti quelli che si lanciano come reazione o insieme a un colpo (le verifiche controllano l'elenco).</summary>
    public static readonly IReadOnlyList<IncantesimoOggetto> Incantesimi = new IncantesimoOggetto[]
    {
        new("sp_dardofuoco", "Dardo di fuoco", 0, true),
        new("sp_raggiogelo", "Raggio di gelo", 0, true),
        new("sp_spruzzo", "Spruzzo velenoso", 0, true),
        new("sp_stretta", "Stretta folgorante", 0, true),
        new("sp_fiammasacra", "Fiamma sacra", 0, true),
        new("sp_luce", "Luce", 0, false),
        new("sp_guida", "Guida", 0, false),
        new("sp_manomagica", "Mano magica", 0, false),
        new("sp_dardoinc", "Dardo incantato", 1, true),
        new("sp_manibruc", "Mani brucianti", 1, true),
        new("sp_sonno", "Sonno", 1, true),
        new("sp_armagica", "Armatura magica", 1, false),
        new("sp_ondaton", "Onda tonante", 1, true),
        new("sp_unto", "Unto", 1, true),
        new("sp_curaferite", "Cura ferite", 1, false),
        new("sp_parola", "Parola guaritrice", 1, false),
        new("sp_dardotrac", "Dardo tracciante", 1, true),
        new("sp_benedizione", "Benedizione", 1, false),
        new("sp_scudofede", "Scudo della fede", 1, false),
        new("sp_favore", "Favore divino", 1, false),
        new("sp_falsavita", "Falsa vita", 1, false),
        new("sp_catapulta", "Catapulta", 1, true),
        new("sp_infermita", "Raggio di infermità", 1, true),
        new("sp_eroismo", "Eroismo", 1, false),
        new("sp_protmale", "Protezione dal bene e dal male", 1, false),
        new("sp_raggiorov", "Raggio rovente", 2, true),
        new("sp_sfocatura", "Sfocatura", 2, false),
        new("sp_immagini", "Immagine speculare", 2, false),
        new("sp_frantumare", "Frantumare", 2, true),
        new("sp_freccia", "Freccia acida di Melf", 2, true),
        new("sp_sfera", "Sfera infuocata", 2, true),
        new("sp_marchiante", "Punizione marchiante", 2, false),
        new("sp_armaspirit", "Arma spirituale", 2, true),
        new("sp_blocca", "Blocca persone", 2, true),
        new("sp_aiuto", "Aiuto", 2, false),
        new("sp_ristorare", "Ristorare inferiore", 2, false),
        new("sp_passo", "Passo velato", 2, false),
        new("sp_armamagica", "Arma magica", 2, false),
        new("sp_palla", "Palla di fuoco", 3, true),
        new("sp_fulmine", "Fulmine", 3, true),
        new("sp_spiriti", "Spiriti guardiani", 3, false),
        new("sp_falo", "Creare falò", 0, true),
        new("sp_fiotto", "Fiotto acido", 0, true),
        new("sp_frusta", "Frusta di spine", 0, true),
        new("sp_lenza", "Lenza elettrizzante", 0, true),
        new("sp_lucidanz", "Luci danzanti", 0, false),
        new("sp_messaggio", "Messaggio", 0, false),
        new("sp_morsa", "Morsa del gelo", 0, true),
        new("sp_pietra", "Pietra magica", 0, false),
        new("sp_prestidig", "Prestidigitazione", 0, false),
        new("sp_resistenza", "Resistenza", 0, false),
        new("sp_riparare", "Riparare", 0, false),
        new("sp_rombo", "Rombo di tuono", 0, true),
        new("sp_morenti", "Salvare i morenti", 0, false),
        new("sp_turbine", "Turbine di spade", 0, true),
        new("sp_allarme", "Allarme", 1, false),
        new("sp_camuffare", "Camuffare se stesso", 1, false),
        new("sp_identificare", "Identificare", 1, false),
        new("sp_individuazione", "Individuazione del magico", 1, false),
        new("sp_luminescenza", "Luminescenza", 1, true),
        new("sp_miscela", "Miscela caustica di Tasha", 1, true),
        new("sp_passoveloce", "Passo veloce", 1, false),
        new("sp_purificare", "Purificare cibo e bevande", 1, false),
        new("sp_ritirata", "Ritirata rapida", 1, false),
        new("sp_saltare", "Saltare", 1, false),
        new("sp_santuario", "Santuario", 1, false),
        new("sp_trabocchetto", "Trabocchetto", 1, false),
        new("sp_alterare", "Alterare se stesso", 2, false),
        new("sp_bocca", "Bocca magica", 2, false),
        new("sp_fiammaper", "Fiamma perenne", 2, false),
        new("sp_ingrandire", "Ingrandire/Ridurre", 2, false),
        new("sp_invisibile", "Invisibilità", 2, false),
        new("sp_levitazione", "Levitazione", 2, false),
        new("sp_ragno", "Movimenti del ragno", 2, false),
        new("sp_pirotecnica", "Pirotecnica", 2, true),
        new("sp_potenziare", "Potenziare caratteristica", 2, false),
        new("sp_protveleni", "Protezione dai veleni", 2, false),
        new("sp_ragnatela", "Ragnatela", 2, true),
        new("sp_metallo", "Riscaldare il metallo", 2, true),
        new("sp_scrivere", "Scrivere nel cielo", 2, false),
        new("sp_scurovisione", "Scurovisione", 2, false),
        new("sp_serratura", "Serratura arcana", 2, false),
        new("sp_truccocorda", "Trucco della corda", 2, false),
        new("sp_vedereinv", "Vedere invisibilità", 2, false),
        new("sp_deflagra", "Deflagrazione occulta", 0, true),
        new("sp_toccogelido", "Tocco gelido", 0, true),
        new("sp_marchio", "Marchio del cacciatore", 1, true),
        new("sp_sortilegio", "Sortilegio", 1, true),
        new("sp_bacche", "Bacche benefiche", 1, false),
        new("sp_charme", "Charme su persone", 1, false),
        new("sp_sussurri", "Sussurri dissonanti", 1, true),
        new("sp_risata", "Risata incontenibile di Tasha", 1, true),
        new("sp_oscurita", "Oscurità", 2, false),
        new("sp_traccia", "Passare senza tracce", 2, false),
        new("sp_spine", "Crescita di spine", 2, true),
        new("sp_vampiro", "Tocco del vampiro", 3, true),
    }.OrderBy(x => x.Livello).ThenBy(x => x.Nome, StringComparer.CurrentCulture).ToList();

    public static IncantesimoOggetto? Incantesimo(string? chiave) => Incantesimi.FirstOrDefault(x => x.Chiave == chiave);

    public static string Nome(this Rarita r, bool femminile = false) => r switch
    {
        Rarita.Comune => "comune", Rarita.NonComune => "non comune", Rarita.Raro => femminile ? "rara" : "raro",
        Rarita.MoltoRaro => femminile ? "molto rara" : "molto raro", Rarita.Leggendario => femminile ? "leggendaria" : "leggendario",
        Rarita.Artefatto => "artefatto", _ => "speciale",
    };

    /// <summary>«da fuoco», «taglienti», «radianti»: come si scrive dopo «danni».</summary>
    public static string Danni(this TipoDanno t) => t switch
    {
        TipoDanno.Tagliente => "taglienti", TipoDanno.Perforante => "perforanti", TipoDanno.Contundente => "contundenti",
        TipoDanno.Radiante => "radianti", TipoDanno.Necrotico => "necrotici", TipoDanno.Psichico => "psichici",
        _ => "da " + t.ToString().ToLowerInvariant(),
    };

    /// <summary>La riga del tipo: «Arma (spada lunga)», «Anello»…</summary>
    public static string Tipo(Oggetto o)
    {
        if (!string.IsNullOrWhiteSpace(o.Scheda?.Tipo)) return o.Scheda.Tipo.Trim();
        switch (o.Tipo)
        {
            case TipoOggetto.Arma:
                var a = Catalogo.Armi.FirstOrDefault(x => x.Chiave == o.Modello);
                return a == null ? "Arma" : $"Arma ({a.Nome})";
            case TipoOggetto.Armatura:
                return o.CaTipo switch { 1 => "Armatura leggera", 2 => "Armatura media", _ => "Armatura pesante" };
            case TipoOggetto.Scudo: return "Armatura (scudo)";
            case TipoOggetto.Meraviglioso: return o.Scheda is { Rarita: Rarita.Speciale } or null ? "Oggetto" : "Oggetto meraviglioso";
            case TipoOggetto.Pozione: return "Pozione";
            case TipoOggetto.AcquaSanta or TipoOggetto.FuocoAlchimista or TipoOggetto.PiedeDiPorco: return "Equipaggiamento";
            default: return o.Categoria;
        }
    }

    /// <summary>«barbaro o guerriero»; «un incantatore» quando ci sono tutte le classi che lanciano incantesimi.</summary>
    public static string Classi(int maschera)
    {
        if (maschera == SchedaMagica.Incantatori) return "un incantatore";
        var nomi = SchedaMagica.NomiClassi.Where(c => (maschera & c.Bit) != 0).Select(c => c.Nome).ToList();
        return Elenco(nomi, "o");
    }

    private static string Elenco(IReadOnlyList<string> v, string fine) =>
        v.Count switch { 0 => "", 1 => v[0], _ => string.Join(", ", v.Take(v.Count - 1)) + $" {fine} " + v[^1] };

    private static string Dadi(int n, int d, int k) =>
        n <= 0 || d <= 0 ? Math.Max(0, k).ToString() : $"{n}d{d}" + (k > 0 ? $"+{k}" : k < 0 ? k.ToString() : "");

    private static string Segno(int n) => n >= 0 ? "+" + n : n.ToString();

    /// <summary>Le statistiche di base di armi, armature e scudi («1d8 danni taglienti, versatile 1d10»).</summary>
    public static string Statistiche(Oggetto o)
    {
        switch (o.Tipo)
        {
            case TipoOggetto.Arma:
                var p = new List<string>();
                void Se(int bit, string nome) { if ((o.Proprieta & bit) != 0) p.Add(nome); }
                Se(Wp.Accurata, "accurata"); Se(Wp.Leggera, "leggera"); Se(Wp.Pesante, "pesante"); Se(Wp.DueMani, "a due mani");
                if ((o.Proprieta & Wp.Versatile) != 0) p.Add(o.VersatileD > 0 ? $"versatile (1d{o.VersatileD})" : "versatile");
                Se(Wp.Lancio, "da lancio"); Se(Wp.Distanza, "a distanza");
                var s = $"{o.DanniN}d{o.DanniD} danni {o.TipoDanno.Danni()}";
                if (p.Count > 0) s += "; " + string.Join(", ", p);
                if (o.Padronanza > 0 && o.Padronanza < Padronanze.Nomi.Length) s += $". Padronanza: {Padronanze.Nomi[o.Padronanza].ToLowerInvariant()}";
                return s + ".";
            case TipoOggetto.Armatura:
                return $"CA {o.CaBase}" + (o.CaDesMax < 0 ? " + modificatore di Destrezza" : o.CaDesMax > 0 ? $" + modificatore di Destrezza (massimo {o.CaDesMax})" : "") + ".";
            case TipoOggetto.Scudo: return "+2 alla CA quando lo imbracci.";
            case TipoOggetto.Pozione: return $"Azione bonus: recuperi {(o.Superiore ? "4d4+4" : "2d4+2")} punti ferita.";
            case TipoOggetto.AcquaSanta: return "Si lancia contro un non morto (azione): 2d8 danni radianti se fallisce il tiro salvezza su Destrezza.";
            case TipoOggetto.FuocoAlchimista: return "Si lancia contro un nemico (azione): 1d4 danni da fuoco, e il bersaglio continua a bruciare.";
            case TipoOggetto.PiedeDiPorco: return "Vantaggio alle prove di Forza dove si può fare leva.";
            case TipoOggetto.Monete: return $"{o.Valore} monete d'oro.";
            default: return "";
        }
    }

    /// <summary>Cosa fa l'oggetto: il testo scritto dall'autore o, se manca, quello ricavato dalle impostazioni della scheda.</summary>
    public static string Testo(Oggetto o) => string.IsNullOrWhiteSpace(o.Scheda?.Testo) ? TestoAutomatico(o) : o.Scheda.Testo.Trim();

    public static string TestoAutomatico(Oggetto o)
    {
        if (o.Scheda is not { } m) return "";
        string lo = o.Plurale ? (o.Genere == Genere.Femminile ? "le" : "li") : o.Genere == Genere.Femminile ? "la" : "lo";
        var frasi = new List<string>();
        if (o.Tipo == TipoOggetto.Arma)
        {
            if (m.BonusArma != 0) frasi.Add($"{Segno(m.BonusArma)} ai tiri per colpire e ai danni con quest'arma.");
            if (m.DannoExtraN > 0)
                frasi.Add($"Ogni colpo a segno infligge {m.DannoExtraN}d{m.DannoExtraD} danni {m.DannoExtraTipo.Danni()} in più{(m.SoloNonMorti ? " ai non morti" : "")}.");
        }
        var bonus = new List<string>();
        if (m.BonusCa != 0) bonus.Add($"{Segno(m.BonusCa)} alla CA");
        if (m.BonusTiriSalvezza != 0) bonus.Add($"{Segno(m.BonusTiriSalvezza)} ai tiri salvezza");
        if (m.BonusProve != 0) bonus.Add($"{Segno(m.BonusProve)} alle prove di caratteristica");
        if (m.BonusIncantesimi != 0) bonus.Add($"{Segno(m.BonusIncantesimi)} ai tiri per colpire degli incantesimi");
        if (m.BonusCd != 0) bonus.Add($"{Segno(m.BonusCd)} alla CD dei tuoi incantesimi");
        if (m.BonusVelocita != 0) bonus.Add($"{Segno(m.BonusVelocita * 3 / 10)} metri di velocità");
        var ab = Enum.GetValues<Abilita>().Where(a => (m.VantaggioAbilita & 1 << (int)a) != 0).Select(a => a.Nome()).ToList();
        if (ab.Count > 0) bonus.Add("vantaggio alle prove di " + Elenco(ab, "e"));
        if (m.VantaggioIniziativa) bonus.Add("vantaggio ai tiri per l'iniziativa");
        var res = Enum.GetValues<TipoDanno>().Where(t => (m.Resistenze & 1 << (int)t) != 0).Select(t => t.Danni()).ToList();
        if (res.Count > 0) bonus.Add("resistenza ai danni " + Elenco(res, "e"));
        var stati = new List<string>();
        if (bonus.Count > 0) stati.Add("hai " + Elenco(bonus, "e"));
        if (m.Caratteristica is { } c) stati.Add($"il tuo punteggio di {c} è {m.Punteggio} (nessun effetto se è già pari o superiore)");
        if (m.NienteCritici) stati.Add("i colpi critici contro di te diventano colpi normali");
        if (m.FaLuce) stati.Add("fa luce intorno a te");
        if (stati.Count > 0)
        {
            string quando = m.Effetto == EffettoMagico.FinoAlRiposo ? $"{(m.AzioneBonus ? "Azione bonus" : "Azione")}: fino al prossimo riposo"
                : o.Tipo == TipoOggetto.Arma ? $"Mentre {lo} impugni," : o.Tipo == TipoOggetto.Scudo ? $"Mentre {lo} imbracci,"
                : o.Tipo == TipoOggetto.Armatura || m.SiIndossa ? $"Mentre {lo} indossi" + (m.SoloSenzaArmatura ? " senza armatura né scudo," : ",")
                : $"Finché {lo} porti con te" + (m.SoloSenzaArmatura ? " senza armatura né scudo," : ",");
            if (stati.Count == 1 && stati[0] == "hai " + bonus.FirstOrDefault() && o.Tipo is TipoOggetto.Armatura or TipoOggetto.Scudo && m.BonusCa != 0 && bonus.Count == 1)
                frasi.Add($"{Segno(m.BonusCa)} alla CA, oltre a quella di base.");
            else frasi.Add($"{quando} {Elenco(stati, "e")}.");
            if (m.Effetto == EffettoMagico.FinoAlRiposo) frasi.Add("Si consuma.");
        }
        var e = Effetto(m);
        if (e.Length > 0) frasi.Add($"{(m.AzioneBonus ? "Azione bonus" : "Azione")}: {e}{(m.SiConsuma ? " Si consuma." : "")}");
        if (m.Cariche > 0)
            frasi.Add((m.Cariche == 1 ? "Una carica" : $"{m.Cariche} cariche") + m.Ricarica switch
            {
                RicaricaMagica.Mai => ": finite quelle, la magia si spegne.",
                RicaricaMagica.TutteConRiposoLungo => m.Cariche == 1 ? ": torna con un riposo lungo." : ": tornano tutte con un riposo lungo.",
                _ => m.Cariche < 3 ? ": tornano con un riposo lungo." : $": con un riposo lungo ne tornano 1d{m.Cariche - 1}+1.",
            });
        return string.Join(" ", frasi);
    }

    private static string Effetto(SchedaMagica m)
    {
        var dadi = Dadi(m.Dadi, m.Facce, m.Piu);
        var danno = $"{dadi} danni {m.TipoDanno.Danni()}" + (m.TiroSalvezza is { } ts
            ? $", dimezzati da un tiro salvezza su {ts} ({(m.CdEffetto > 0 ? "CD " + m.CdEffetto : "la CD dei tuoi incantesimi")})" : "");
        switch (m.Effetto)
        {
            case EffettoMagico.Cura: return $"recuperi {dadi} punti ferita.";
            case EffettoMagico.PuntiFeritaTemporanei: return $"ottieni {dadi} punti ferita temporanei.";
            case EffettoMagico.Antidoto: return "non sei più avvelenato" + (m.Dadi > 0 || m.Piu > 0 ? $" e recuperi {dadi} punti ferita." : ".");
            case EffettoMagico.Danno: return $"un nemico subisce {danno}.";
            case EffettoMagico.DannoATutti: return $"ogni nemico presente subisce {danno}.";
            case EffettoMagico.Incantesimo when Incantesimo(m.Incantesimo) is { } sp:
                return $"lanci {sp.Nome}" + (m.LivelloIncantesimo > sp.Livello && sp.Livello > 0 ? $" al {m.LivelloIncantesimo}° livello" : "")
                     + (m.CdEffetto > 0 && sp.Bersaglio ? $" (CD {m.CdEffetto})" : "") + ", senza usare slot.";
            default: return "";
        }
    }

    /// <summary>La riga sotto il nome: «Anello, raro (richiede sintonia)».</summary>
    public static string RigaTipo(Oggetto o)
    {
        var s = Tipo(o);
        if (o.Scheda is not { } m) return s;
        if (m.Rarita != Rarita.Speciale) s += ", " + m.Rarita.Nome(s.StartsWith("Arma") || s.StartsWith("Bacchetta") || s.StartsWith("Pozione") || s.StartsWith("Pergamena") || s.StartsWith("Verga"));
        if (m.Sintonia) s += m.Classi != 0 ? $" (richiede sintonia: {Classi(m.Classi)})" : " (richiede sintonia)";
        return s;
    }
}
