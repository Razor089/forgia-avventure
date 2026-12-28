namespace Forgia.Core.Modello;

public enum Direzione { Nord, Sud, Est, Ovest, NordEst, NordOvest, SudEst, SudOvest, Su, Giu }

public enum Genere { Maschile, Femminile }

/// <summary>Tipi di danno nell'ordine delle costanti DT_* del motore (DT_TAGLIENTE = 1).</summary>
public enum TipoDanno { Tagliente = 1, Perforante, Contundente, Fuoco, Freddo, Radiante, Necrotico, Forza, Veleno, Tuono, Acido, Fulmine, Psichico }

/// <summary>Caratteristiche nell'ordine delle costanti del motore (FOR = 0).</summary>
public enum Caratteristica { Forza, Destrezza, Costituzione, Intelligenza, Saggezza, Carisma }

public enum Comportamento
{
    /// <summary>Attacca appena vede il personaggio.</summary>
    Ostile,
    /// <summary>Non attacca subito: si può parlare, intimidire, persuadere, ingannare o pagare.</summary>
    Guardingo,
    /// <summary>Immobile finché il personaggio non si trattiene troppo o lo provoca (scheletri nelle nicchie...).</summary>
    Dormiente,
    /// <summary>Creatura amichevole con cui si può parlare.</summary>
    Pacifico
}

public enum TipoOggetto
{
    Generico, Scenario, Arma, Armatura, Pozione, Chiave, Monete, AcquaSanta, FuocoAlchimista, Forziere,
    /// <summary>Leva, statua, pulsante: fa parte di un enigma a sequenza della stanza.</summary>
    Meccanismo,
    /// <summary>Sigillo, idolo, cristallo: si spezza colpendolo o con una prova; indebolisce un mostro legato.</summary>
    Fulcro,
    /// <summary>Piede di porco: vantaggio alle prove di Forza dove si può fare leva (PHB 2024).</summary>
    PiedeDiPorco,
    /// <summary>Scudo: +2 alla CA quando è imbracciato.</summary>
    Scudo,
    /// <summary>Oggetto personalizzato o meraviglioso: anello, mantello, bacchetta, trofeo… quello che fa lo dice la sua scheda.</summary>
    Meraviglioso
}

/// <summary>Abilità nell'ordine delle costanti SK_* del motore.</summary>
public enum Abilita
{
    Acrobazia, AddestrareAnimali, Arcano, Atletica, Furtivita, Indagare, Inganno, Intimidire, Intrattenere,
    Intuizione, Medicina, Natura, Percezione, Persuasione, RapiditaDiMano, Religione, Sopravvivenza, Storia
}

public static class AbilitaNomi
{
    public static string Nome(this Abilita a) => a switch
    {
        Abilita.AddestrareAnimali => "Addestrare animali", Abilita.Furtivita => "Furtività", Abilita.RapiditaDiMano => "Rapidità di mano",
        _ => a.ToString()
    };
}

/// <summary>Con quale azione il giocatore tenta la prova di abilità su un oggetto.</summary>
public enum AzioneProva { Nessuna, Raccogliere, Calarsi, Esaminare }

public enum TipoVittoria
{
    PrendereOggetto, SconfiggereMostro, RaggiungereStanza,
    /// <summary>Avventure classiche: raggiungere il punteggio massimo.</summary>
    PunteggioMassimo,
    /// <summary>Avventure classiche: la vittoria la decide una reazione.</summary>
    DaUnaReazione,
}

/// <summary>Come sale di livello l'eroe (costante AVANZAMENTO del motore).</summary>
public enum Avanzamento { Traguardi, Tappe, Fisso }

/// <summary>Quando una stanza fa salire di livello (proprietà livello_su del motore).</summary>
public enum LivelloStanza { Mai, AllArrivo, QuandoSuperata }

public static class DirezioniUtil
{
    public static readonly Direzione[] Tutte = Enum.GetValues<Direzione>();

    public static Direzione Opposta(this Direzione d) => d switch
    {
        Direzione.Nord => Direzione.Sud, Direzione.Sud => Direzione.Nord,
        Direzione.Est => Direzione.Ovest, Direzione.Ovest => Direzione.Est,
        Direzione.NordEst => Direzione.SudOvest, Direzione.SudOvest => Direzione.NordEst,
        Direzione.NordOvest => Direzione.SudEst, Direzione.SudEst => Direzione.NordOvest,
        Direzione.Su => Direzione.Giu, _ => Direzione.Su
    };

    /// <summary>Nome italiano minuscolo ("nord", "su", "giù").</summary>
    public static string Nome(this Direzione d) => d switch
    {
        Direzione.NordEst => "nord-est", Direzione.NordOvest => "nord-ovest",
        Direzione.SudEst => "sud-est", Direzione.SudOvest => "sud-ovest",
        Direzione.Giu => "giù", _ => d.ToString().ToLowerInvariant()
    };

    /// <summary>Proprietà Inform della direzione (n_to, ne_to, u_to...).</summary>
    public static string ProprietaInform(this Direzione d) => d switch
    {
        Direzione.Nord => "n_to", Direzione.Sud => "s_to", Direzione.Est => "e_to", Direzione.Ovest => "w_to",
        Direzione.NordEst => "ne_to", Direzione.NordOvest => "nw_to", Direzione.SudEst => "se_to",
        Direzione.SudOvest => "sw_to", Direzione.Su => "u_to", _ => "d_to"
    };

    /// <summary>Direzione suggerita dalla posizione relativa di due blocchi sulla mappa (y verso il basso).</summary>
    public static Direzione DaVettore(double dx, double dy)
    {
        var angolo = Math.Atan2(-dy, dx) * 180 / Math.PI; // 0 = est, 90 = nord
        if (angolo < 0) angolo += 360;
        int settore = (int)Math.Round(angolo / 45) % 8;
        return settore switch
        {
            0 => Direzione.Est, 1 => Direzione.NordEst, 2 => Direzione.Nord, 3 => Direzione.NordOvest,
            4 => Direzione.Ovest, 5 => Direzione.SudOvest, 6 => Direzione.Sud, _ => Direzione.SudEst
        };
    }
}
