using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>Le operazioni di modifica dell'avventura, condivise da mappa, albero, casella strumenti e menu.</summary>
public sealed class Azioni
{
    private readonly Documento _doc;
    public Azioni(Documento doc) => _doc = doc;
    private Avventura A => _doc.Avventura;

    public Stanza NuovaStanza(double x, double y, string nome = "Nuova stanza")
    {
        var s = new Stanza { Nome = NomeLibero(nome), X = x, Y = y };
        _doc.Modifica(() =>
        {
            A.Stanze.Add(s);
            A.StanzaInizialeId ??= s.Id;
        });
        _doc.Selezione = s;
        return s;
    }

    /// <summary>Crea una stanza nella direzione indicata e la collega.</summary>
    public Stanza NuovaStanzaVerso(Stanza da, Direzione d)
    {
        const double passo = 260;
        var (dx, dy) = d switch
        {
            Direzione.Nord => (0.0, -passo * 0.7), Direzione.Sud => (0.0, passo * 0.7),
            Direzione.Est => (passo, 0.0), Direzione.Ovest => (-passo, 0.0),
            Direzione.NordEst => (passo, -passo * 0.7), Direzione.NordOvest => (-passo, -passo * 0.7),
            Direzione.SudEst => (passo, passo * 0.7), Direzione.SudOvest => (-passo, passo * 0.7),
            Direzione.Su => (passo * 0.5, -passo * 0.9), _ => (passo * 0.5, passo * 0.9)
        };
        var s = new Stanza { Nome = NomeLibero("Nuova stanza"), X = da.X + dx, Y = da.Y + dy };
        _doc.Modifica(() =>
        {
            A.Stanze.Add(s);
            A.Collegamenti.Add(new Collegamento { DaStanzaId = da.Id, AStanzaId = s.Id, Direzione = d });
        });
        _doc.Selezione = s;
        return s;
    }

    public Collegamento? Collega(Stanza da, Stanza verso, Direzione? scelta = null)
    {
        if (da == verso) return null;
        if (A.Collegamenti.Any(c => (c.DaStanzaId == da.Id && c.AStanzaId == verso.Id) || (c.DaStanzaId == verso.Id && c.AStanzaId == da.Id)))
            return null;
        var d = scelta ?? DirezioneLibera(da, verso);
        var c = new Collegamento { DaStanzaId = da.Id, AStanzaId = verso.Id, Direzione = d };
        _doc.Modifica(() => A.Collegamenti.Add(c));
        _doc.Selezione = c;
        return c;
    }

    /// <summary>La direzione suggerita dalla posizione dei blocchi; se è già usata, la più vicina libera.</summary>
    private Direzione DirezioneLibera(Stanza da, Stanza verso)
    {
        var usate = A.UsciteDi(da).Select(c => Avventura.DirezioneDa(c, da))
            .Concat(A.UsciteDi(verso).Select(c => Avventura.DirezioneDa(c, verso).Opposta())).ToHashSet();
        var base_ = DirezioniUtil.DaVettore(verso.X - da.X, verso.Y - da.Y);
        Direzione[] giro = { Direzione.Nord, Direzione.NordEst, Direzione.Est, Direzione.SudEst, Direzione.Sud, Direzione.SudOvest, Direzione.Ovest, Direzione.NordOvest };
        int i = Array.IndexOf(giro, base_);
        foreach (var off in new[] { 0, 1, -1, 2, -2, 3, -3, 4 })
        {
            var d = giro[(i + off + 8) % 8];
            if (!usate.Contains(d)) return d;
        }
        return usate.Contains(Direzione.Su) ? Direzione.Giu : Direzione.Su;
    }

    /// <summary>Aggiunge un'entità a una stanza, a un forziere o all'equipaggiamento di un mostro.</summary>
    public void Aggiungi(object contenitore, Entita e)
    {
        _doc.Modifica(() =>
        {
            switch (contenitore)
            {
                case Stanza s: s.Contenuto.Add(e); s.Espansa = true; break;
                case Oggetto { Tipo: TipoOggetto.Forziere } f when e is Oggetto o: f.Contenuto.Add(o); break;
                case Mostro m when e is Oggetto o: m.Bottino.Add(o); break;
            }
            if (e is Trappola t && contenitore is Stanza st)
            {
                var uscita = A.UsciteDi(st).Select(c => Avventura.DirezioneDa(c, st)).Cast<Direzione?>().FirstOrDefault();
                if (uscita != null) t.Direzione = uscita.Value;
            }
        });
        _doc.Selezione = e;
    }

    public void Elimina(object? sel)
    {
        switch (sel)
        {
            case Stanza s: _doc.Modifica(() => A.RimuoviStanza(s)); break;
            case Collegamento c: _doc.Modifica(() => A.Collegamenti.Remove(c)); break;
            case Entita e: _doc.Modifica(() => A.RimuoviEntita(e)); break;
            default: return;
        }
        _doc.Selezione = null;
    }

    public void Duplica(object? sel)
    {
        if (sel is not Entita e) return;
        var contenitore = A.Contenitore(e);
        if (contenitore == null) return;
        var json = System.Text.Json.JsonSerializer.Serialize<Entita>(e, OpzioniCopia);
        var copia = System.Text.Json.JsonSerializer.Deserialize<Entita>(json, OpzioniCopia)!;
        foreach (var x in copia.ConDiscendenti()) x.Id = NuovoId.Genera("en");
        Aggiungi(contenitore, copia);
    }

    private static readonly System.Text.Json.JsonSerializerOptions OpzioniCopia = new()
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public void ImpostaIniziale(Stanza s) => _doc.Modifica(() => A.StanzaInizialeId = s.Id);

    public void ImpostaPorta(Collegamento c, bool presente) =>
        _doc.Modifica(() => c.Porta = presente ? new Porta() : null);

    private string NomeLibero(string nome)
    {
        if (A.Stanze.All(s => s.Nome != nome)) return nome;
        for (int i = 2; ; i++) if (A.Stanze.All(s => s.Nome != $"{nome} {i}")) return $"{nome} {i}";
    }

    // ------------------------------------------------------------------
    //  Menu "Aggiungi ▸" riutilizzabile
    // ------------------------------------------------------------------

    /// <summary>Le voci per aggiungere mostri, oggetti e trappole a un contenitore.</summary>
    public IEnumerable<object> VociAggiungi(object contenitore)
    {
        bool stanza = contenitore is Stanza;
        if (stanza)
        {
            var mostri = Voce("☠  Mostro", null);
            foreach (var m in Catalogo.Mostri)
            {
                var chiave = m.Chiave;
                mostri.Items.Add(Voce($"{Maiuscola(m.Nome)}  (GS {m.GradoSfidaTesto})", () => Aggiungi(contenitore, Catalogo.CreaMostro(chiave))));
            }
            yield return mostri;
        }

        var armi = Voce("⚔  Arma", null);
        foreach (var w in Catalogo.Armi)
        {
            var k = w.Chiave;
            armi.Items.Add(Voce(Maiuscola(w.Nome), () => Aggiungi(contenitore, Catalogo.CreaArma(k))));
        }
        yield return armi;

        var armature = Voce("⛨  Armatura", null);
        foreach (var w in Catalogo.Armature)
        {
            var k = w.Chiave;
            armature.Items.Add(Voce($"{Maiuscola(w.Nome)}  (CA {w.CaBase})", () => Aggiungi(contenitore, Catalogo.CreaArmatura(k))));
        }
        yield return armature;

        foreach (var t in new[] { TipoOggetto.Generico, TipoOggetto.Pozione, TipoOggetto.Chiave, TipoOggetto.Monete,
                                  TipoOggetto.AcquaSanta, TipoOggetto.FuocoAlchimista })
        {
            var tipo = t;
            yield return Voce($"{Icone.Simbolo(tipo)}  {Icone.NomeTipo(tipo)}", () => Aggiungi(contenitore, Catalogo.CreaOggetto(tipo)));
        }
        if (stanza)
        {
            yield return Voce($"{Icone.Simbolo(TipoOggetto.Forziere)}  Forziere", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Forziere)));
            yield return Voce($"{Icone.Simbolo(TipoOggetto.Scenario)}  Elemento di scena", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Scenario)));
            yield return Voce("⚠  Trappola", () => Aggiungi(contenitore, Catalogo.CreaTrappola()));
        }
    }

    public static MenuItem Voce(string testo, Action? azione)
    {
        var mi = new MenuItem { Header = testo };
        if (azione != null) mi.Click += (_, _) => azione();
        return mi;
    }

    public static string Maiuscola(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];
}

/// <summary>Simboli e colori delle categorie.</summary>
public static class Icone
{
    public static string Simbolo(Entita e) => e switch
    {
        Mostro => "☠", Trappola => "⚠", Oggetto o => Simbolo(o.Tipo), _ => "◆"
    };

    public static string Simbolo(TipoOggetto t) => t switch
    {
        TipoOggetto.Arma => "⚔", TipoOggetto.Armatura => "⛨", TipoOggetto.Pozione => "⚗", TipoOggetto.Chiave => "⚷",
        TipoOggetto.Monete => "⛀", TipoOggetto.AcquaSanta => "✚", TipoOggetto.FuocoAlchimista => "♨",
        TipoOggetto.Forziere => "▣", TipoOggetto.Scenario => "⌂", _ => "◆"
    };

    public static string NomeTipo(TipoOggetto t) => t switch
    {
        TipoOggetto.Generico => "Oggetto", TipoOggetto.Pozione => "Pozione di guarigione", TipoOggetto.Chiave => "Chiave",
        TipoOggetto.Monete => "Monete d'oro", TipoOggetto.AcquaSanta => "Acqua santa", TipoOggetto.FuocoAlchimista => "Fuoco dell'alchimista",
        TipoOggetto.Forziere => "Forziere", TipoOggetto.Scenario => "Elemento di scena", TipoOggetto.Arma => "Arma",
        TipoOggetto.Armatura => "Armatura", _ => t.ToString()
    };

    public static Brush Colore(Entita e) => e switch
    {
        Mostro m => m.Comportamento switch
        {
            Comportamento.Pacifico => Pennello(0x2E, 0x6B, 0x3A),
            Comportamento.Guardingo => Pennello(0xA0, 0x62, 0x10),
            Comportamento.Dormiente => Pennello(0x55, 0x4A, 0x6E),
            _ => Pennello(0x8E, 0x1B, 0x1B)
        },
        Trappola => Pennello(0x6A, 0x2C, 0x70),
        Oggetto { Tipo: TipoOggetto.Arma or TipoOggetto.Armatura } => Pennello(0x4A, 0x55, 0x62),
        Oggetto { Tipo: TipoOggetto.Chiave or TipoOggetto.Monete } => Pennello(0x8A, 0x6A, 0x12),
        _ => Pennello(0x6B, 0x4A, 0x2B)
    };

    public static SolidColorBrush Pennello(byte r, byte g, byte b)
    {
        var p = new SolidColorBrush(Color.FromRgb(r, g, b));
        p.Freeze();
        return p;
    }
}
