using System.Windows.Controls;
using System.Windows.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Modello;

namespace Forgia.App;

/// <summary>Le operazioni di modifica dell'avventura, condivise da mappa, albero, casella strumenti e menu.</summary>
public sealed class Azioni : Operazioni
{
    public Azioni(Documento doc) : base(doc) { }

    // ------------------------------------------------------------------
    //  Menu "Aggiungi ▸" riutilizzabile
    // ------------------------------------------------------------------

    /// <summary>Le voci per aggiungere mostri, oggetti e trappole a un contenitore.</summary>
    public IEnumerable<object> VociAggiungi(object contenitore)
    {
        if (A.Classica)
        {
            if (contenitore is Stanza) yield return Voce("☺  Personaggio", () => Aggiungi(contenitore, Catalogo.CreaPersona()));
            foreach (var t in Enum.GetValues<TipoCosa>())
            {
                var tipo = t;
                if (contenitore is not Stanza && tipo is TipoCosa.Mobile or TipoCosa.Scenario) continue;
                yield return Voce($"{Simboli.Simbolo(tipo)}  {NomiCosa.Nome(tipo)}", () => Aggiungi(contenitore, Catalogo.CreaCosa(tipo)));
            }
            yield break;
        }
        bool stanza = contenitore is Stanza;
        if (stanza)
        {
            var mostri = Voce("☠  Mostro", null);
            var personali = Personale?.Modelli().ToList() ?? new();
            if (personali.Count > 0)
            {
                var miei = Voce("★  I miei mostri", null);
                foreach (var m in personali) { var mm = m; miei.Items.Add(Voce(Maiuscola(mm.Nome), () => Aggiungi(contenitore, Catalogo.CreaMostro(mm)))); }
                mostri.Items.Add(miei);
            }
            foreach (var (titolo, min, max) in Bestiario.Fasce)
            {
                var fascia = Voce(titolo, null);
                foreach (var m in Catalogo.Mostri.Where(m => m.GradoSfida >= min && m.GradoSfida <= max))
                {
                    var mm = m;
                    fascia.Items.Add(Voce($"{Maiuscola(mm.Nome)}  (GS {mm.GradoSfidaTesto})", () => Aggiungi(contenitore, Catalogo.CreaMostro(mm))));
                }
                mostri.Items.Add(fascia);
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

        var magici = Voce("✦  Oggetti magici", null);
        foreach (var (gruppo, voci) in GruppiMagici())
        {
            var g = Voce(gruppo, null);
            foreach (var (icona, nome, codice) in voci) g.Items.Add(Voce($"{icona}  {nome}", () => Aggiungi(contenitore, CreaDaCodice(codice)!)));
            magici.Items.Add(g);
        }
        yield return magici;

        foreach (var t in new[] { TipoOggetto.Generico, TipoOggetto.Meraviglioso, TipoOggetto.Pozione, TipoOggetto.Chiave, TipoOggetto.Monete,
                                  TipoOggetto.AcquaSanta, TipoOggetto.FuocoAlchimista, TipoOggetto.PiedeDiPorco, TipoOggetto.Scudo })
        {
            var tipo = t;
            yield return Voce($"{Icone.Simbolo(tipo)}  {Icone.NomeTipo(tipo)}", () => Aggiungi(contenitore, Catalogo.CreaOggetto(tipo)));
        }
        if (stanza)
        {
            yield return Voce($"{Icone.Simbolo(TipoOggetto.Forziere)}  Forziere", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Forziere)));
            yield return Voce($"{Icone.Simbolo(TipoOggetto.Scenario)}  Elemento di scena", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Scenario)));
            yield return Voce($"{Icone.Simbolo(TipoOggetto.Meccanismo)}  Meccanismo (enigma)", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Meccanismo)));
            yield return Voce($"{Icone.Simbolo(TipoOggetto.Fulcro)}  Fulcro magico (sigillo)", () => Aggiungi(contenitore, Catalogo.CreaOggetto(TipoOggetto.Fulcro)));
            yield return Voce("⚠  Trappola", () => Aggiungi(contenitore, Catalogo.CreaTrappola()));
        }
    }

    public static MenuItem Voce(string testo, Action? azione)
    {
        var mi = new MenuItem { Header = testo };
        if (azione != null) mi.Click += (_, _) => azione();
        return mi;
    }

}

/// <summary>Simboli e colori delle categorie.</summary>
public static class Icone
{
    public static string Simbolo(Entita e) => Simboli.Simbolo(e);
    public static string Simbolo(TipoOggetto t) => Simboli.Simbolo(t);
    public static string NomeTipo(TipoOggetto t) => Simboli.NomeTipo(t);
    public static string NomeTipo(Entita e) => e switch
    {
        Mostro => "Mostro", Trappola => "Trappola", Oggetto o => NomeTipo(o.Tipo), Persona => "Personaggio", Cosa c => NomiCosa.Nome(c.Tipo), _ => "Elemento",
    };

    public static Brush Colore(Entita e)
    {
        var (r, g, b) = Simboli.Colore(e);
        return Pennello(r, g, b);
    }

    public static SolidColorBrush Pennello(byte r, byte g, byte b)
    {
        var p = new SolidColorBrush(Color.FromRgb(r, g, b));
        p.Freeze();
        return p;
    }
}
