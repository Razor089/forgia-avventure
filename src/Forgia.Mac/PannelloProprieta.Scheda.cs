using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Forgia.Core.Catalogo;
using Forgia.Core.Editor;
using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.Mac;

/// <summary>La scheda degli oggetti magici e personalizzati: carta in anteprima, sintonia, bonus ed effetto.</summary>
public sealed partial class PannelloProprieta
{
    /// <summary>Chiede la finestra delle carte con questo oggetto già scelto.</summary>
    public event Action<Oggetto>? CartaRichiesta;
    /// <summary>Vero nella finestra «I miei oggetti»: lì l'oggetto è già salvato.</summary>
    public bool NeiMieiOggetti { get; init; }

    private static readonly Voce[] VociCaratteristiche = Enum.GetValues<Caratteristica>().Select(c => new Voce(c, c.ToString())).ToArray();

    private void MostraScheda(Oggetto o)
    {
        if (!Oggetto.PuoAvereScheda(o.Tipo)) return;
        if (o.Scheda is not { } s)
        {
            Sezione("Scheda magica");
            Nota("Aggiungi una scheda per dargli bonus, danni in più, un incantesimo o delle cariche, e per stamparne la carta.");
            Pulsante("✦  Rendilo magico", () => _doc.Modifica(() => o.Scheda = OggettiMagici.SchedaDiPartenza(o.Tipo)));
            FineSezioni();
            return;
        }
        Osserva(s);
        bool mio = o.Tipo == TipoOggetto.Meraviglioso;

        Sezione("Scheda e carta");
        _dove.Children.Add(new AnteprimaCarta(o, s));
        Pulsante("🖨  Stampa le carte (PDF)…", () => CartaRichiesta?.Invoke(o));
        if (!NeiMieiOggetti) Pulsante("★  Salva tra i miei oggetti", () => Operazioni.SalvaTraIMieiOggetti(o));
        Scelta("Rarità", s, nameof(s.Rarita), Enum.GetValues<Rarita>().Select(r => new Voce(r, r == Rarita.Speciale ? "speciale (non magico)" : r.Nome().ToLowerInvariant())));
        Testo("Tipo sulla carta (vuoto = lo sceglie Forgia)", s, nameof(s.Tipo));
        Scelta("Disegno sulla carta", s, nameof(s.Emblema), Enum.GetValues<Emblema>().Select(e => new Voce(e, e.ToString().ToLowerInvariant())));
        Testo("Cosa fa (vuoto = Forgia lo scrive dalle impostazioni qui sotto)", s, nameof(s.Testo), 3);
        if (mio) Spunta("Va indossato per funzionare (altrimenti basta averlo)", s, nameof(s.SiIndossa));
        Spunta("Richiede sintonia (al massimo tre oggetti alla volta)", s, nameof(s.Sintonia));
        if (s.Sintonia)
        {
            Etichetta("Solo per queste classi (nessuna = tutte)");
            var classi = new WrapPanel();
            foreach (var (bit, nome) in SchedaMagica.NomiClassi) classi.Children.Add(Bit(nome, () => s.Classi, v => s.Classi = v, bit));
            _dove.Children.Add(classi);
        }
        if (o.Tipo != TipoOggetto.Meraviglioso) Pulsante("✖  Togli la scheda magica", () => _doc.Modifica(() => o.Scheda = null));

        Sezione("Bonus finché è in uso");
        if (o.Tipo == TipoOggetto.Arma)
        {
            Numeri(("Colpire e danni", s, nameof(s.BonusArma)), ("Danni in più: dadi", s, nameof(s.DannoExtraN)), ("facce", s, nameof(s.DannoExtraD)));
            Scelta("Tipo dei danni in più", s, nameof(s.DannoExtraTipo), TipiDanno);
            Spunta("I danni in più solo contro i non morti", s, nameof(s.SoloNonMorti));
        }
        Numeri(("CA", s, nameof(s.BonusCa)), ("Tiri salvezza", s, nameof(s.BonusTiriSalvezza)), ("Prove di abilità", s, nameof(s.BonusProve)));
        Numeri(("Colpire con incantesimi", s, nameof(s.BonusIncantesimi)), ("CD incantesimi", s, nameof(s.BonusCd)), ("Velocità (piedi)", s, nameof(s.BonusVelocita)));
        if (mio) Spunta("Solo senza armatura né scudo", s, nameof(s.SoloSenzaArmatura));
        Scelta("Porta una caratteristica a un valore fisso", s, nameof(s.Caratteristica), VociCaratteristiche, "(nessuna)");
        if (s.Caratteristica != null) Numeri(("Punteggio", s, nameof(s.Punteggio)));
        Spunta("Vantaggio all'iniziativa", s, nameof(s.VantaggioIniziativa));
        Spunta("Annulla i colpi critici subiti", s, nameof(s.NienteCritici));
        Spunta("Fa luce nelle stanze buie", s, nameof(s.FaLuce));
        Etichetta("Vantaggio alle prove di");
        var abilita = new WrapPanel();
        foreach (var a in Enum.GetValues<Abilita>()) abilita.Children.Add(Bit(a.Nome(), () => s.VantaggioAbilita, v => s.VantaggioAbilita = v, 1 << (int)a));
        _dove.Children.Add(abilita);
        Etichetta("Resistenza ai danni (dimezzati)");
        var resistenze = new WrapPanel();
        foreach (var t in Enum.GetValues<TipoDanno>()) resistenze.Children.Add(Bit(t.ToString().ToLowerInvariant(), () => s.Resistenze, v => s.Resistenze = v, 1 << (int)t));
        _dove.Children.Add(resistenze);

        Sezione("Quando si usa (USA, BEVI)");
        Scelta("Effetto", s, nameof(s.Effetto), new[]
        {
            new Voce(EffettoMagico.Nessuno, "nessuno: funziona da solo"), new Voce(EffettoMagico.Cura, "cura punti ferita"),
            new Voce(EffettoMagico.PuntiFeritaTemporanei, "dà punti ferita temporanei"), new Voce(EffettoMagico.Incantesimo, "lancia un incantesimo"),
            new Voce(EffettoMagico.Danno, "danneggia un nemico"), new Voce(EffettoMagico.DannoATutti, "danneggia tutti i nemici"),
            new Voce(EffettoMagico.FinoAlRiposo, "attiva i bonus qui sopra fino al riposo"), new Voce(EffettoMagico.Antidoto, "toglie il veleno"),
            new Voce(EffettoMagico.Racconto, "solo una frase (oggetto di scena)"),
        });
        if (s.Effetto != EffettoMagico.Nessuno)
        {
            if (s.Effetto is EffettoMagico.Cura or EffettoMagico.PuntiFeritaTemporanei or EffettoMagico.Danno or EffettoMagico.DannoATutti)
                Numeri(("Dadi", s, nameof(s.Dadi)), ("Facce", s, nameof(s.Facce)), ("Più", s, nameof(s.Piu)));
            if (s.Effetto is EffettoMagico.Danno or EffettoMagico.DannoATutti)
            {
                Scelta("Tipo di danno", s, nameof(s.TipoDanno), TipiDanno);
                Scelta("Tiro salvezza per dimezzare", s, nameof(s.TiroSalvezza), VociCaratteristiche, "(nessuno)");
                Numeri(("CD (0 = del personaggio)", s, nameof(s.CdEffetto)));
            }
            if (s.Effetto == EffettoMagico.Incantesimo)
            {
                Scelta("Incantesimo", s, nameof(s.Incantesimo), SchedeOggetti.Incantesimi.Select(i => new Voce(i.Chiave, $"{i.Nome}  ({(i.Livello == 0 ? "trucchetto" : i.Livello + "° livello")})")), "(scegli)");
                Numeri(("Livello (0 = base)", s, nameof(s.LivelloIncantesimo)), ("CD (0 = del personaggio)", s, nameof(s.CdEffetto)));
            }
            Testo("Cosa legge il giocatore quando lo usa (facoltativo)", s, nameof(s.Frase), 2);
            Spunta("Si usa con un'azione bonus", s, nameof(s.AzioneBonus));
            if (s.Effetto != EffettoMagico.FinoAlRiposo)
            {
                Spunta("Si consuma: sparisce dopo l'uso", s, nameof(s.SiConsuma));
                if (!s.SiConsuma)
                {
                    Numeri(("Cariche (0 = sempre)", s, nameof(s.Cariche)));
                    Scelta("Le cariche tornano", s, nameof(s.Ricarica), new[] { new Voce(RicaricaMagica.TutteConRiposoLungo, "tutte con un riposo lungo"), new Voce(RicaricaMagica.AlcuneConRiposoLungo, "in parte con un riposo lungo"), new Voce(RicaricaMagica.Mai, "mai") });
                }
            }
            else Nota("Si consuma quando lo si usa, come una pozione.");
        }
        FineSezioni();
    }
}

/// <summary>La carta come uscirà nel PDF, ridisegnata a ogni modifica dell'oggetto.</summary>
public sealed class AnteprimaCarta : Control
{
    private const double Scala = 3.6;
    private readonly Oggetto _o;
    private readonly SchedaMagica _s;

    public AnteprimaCarta(Oggetto o, SchedaMagica s)
    {
        _o = o; _s = s;
        Width = Carte.Larghezza * Scala; Height = Carte.Altezza * Scala;
        Margin = new Thickness(0, 6); HorizontalAlignment = HorizontalAlignment.Center;
        ToolTip.SetTip(this, "La carta che si stampa per il tavolo (63 × 88 mm)");
    }

    private void Cambia(object? _, PropertyChangedEventArgs e) => InvalidateVisual();

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _o.PropertyChanged += Cambia; _s.PropertyChanged += Cambia; }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { base.OnDetachedFromVisualTree(e); _o.PropertyChanged -= Cambia; _s.PropertyChanged -= Cambia; }

    public override void Render(DrawingContext dc) => Carte.Disegna(new TelaAvalonia(dc, Scala, 0, 0) { TestoMinimo = 1.5 }, _o, "");
}
