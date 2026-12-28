using Forgia.Core.Mappe;
using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>
/// Il trascinamento di arredi e segnalini sulla mappa da tavolo, uguale per Windows e Mac: le interfacce passano la posizione
/// del mouse in quadretti. Premere e basta non cambia nulla: si modifica solo quando qualcosa si sposta davvero.
/// </summary>
public sealed class ManoMappa
{
    private readonly Documento _doc;
    private readonly Operazioni _op;
    private readonly Func<Stanza> _stanza;
    private Arredo? _arredo, _presoArredo;
    private Entita? _segnalino, _presoSegnalino;
    private bool _copia;
    private double _x, _y;
    private (int X, int Y) _origine;
    private (int L, int A) _limiti;

    public ManoMappa(Documento doc, Operazioni op, Func<Stanza> stanza) { _doc = doc; _op = op; _stanza = stanza; }

    /// <summary>Il riquadro di ciò che si sta spostando (null finché non si muove).</summary>
    public (int X, int Y, int L, int A)? Trascinato =>
        _arredo is { } a ? (a.X, a.Y, a.Larghezza, a.Altezza) : _segnalino is { MappaX: { } x, MappaY: { } y } ? (x, y, 1, 1) : null;

    /// <summary>Ciò che si vede nel punto indicato: prima i segnalini, che stanno sopra, poi gli arredi (i tappeti per ultimi).</summary>
    public static (Segnalino? Segnalino, Arredo? Arredo) In(Pianta p, double x, double y)
    {
        var s = p.Segnalini.LastOrDefault(s => (int)Math.Floor(x) == s.X && (int)Math.Floor(y) == s.Y);
        if (s != null) return (s, null);
        return (null, p.Arredi.OrderBy(a => a.Tipo == TipoArredo.Tappeto ? 0 : 1)
            .LastOrDefault(a => x >= a.X && x < a.X + a.Larghezza && y >= a.Y && y < a.Y + a.Altezza));
    }

    /// <summary>Premuto in un punto; con <paramref name="copia"/> si trascina un duplicato dell'arredo.</summary>
    public void Premi(Pianta p, double x, double y, bool copia)
    {
        (_arredo, _segnalino) = (null, null);
        var (s, a) = In(p, x, y);
        _presoSegnalino = s?.Elemento; _presoArredo = a;
        _copia = copia; _x = x; _y = y;
        _limiti = (p.Larghezza, p.Altezza);
        _origine = s != null ? (s.X, s.Y) : a != null ? (a.X, a.Y) : (0, 0);
    }

    /// <summary>Vero se la mappa è cambiata e va ridisegnata.</summary>
    public bool Muovi(double x, double y)
    {
        if (_presoArredo == null && _presoSegnalino == null) return false;
        int nx = _origine.X + (int)Math.Round(x - _x), ny = _origine.Y + (int)Math.Round(y - _y);
        if (Trascinato == null)
        {
            if (nx == _origine.X && ny == _origine.Y) return false;
            var s = _stanza();
            _doc.Istantanea();
            if (_presoSegnalino != null)
            {
                _op.FissaSegnalini(s); // gli altri restano dove si vedono
                _segnalino = s.Contenuto.FirstOrDefault(e => e.Id == _presoSegnalino.Id);
                if (_segnalino?.MappaX == null) { _presoSegnalino = _segnalino = null; return false; }
            }
            else
            {
                var vero = _op.ArredoModificabile(s, _presoArredo!);
                if (vero == null) { _presoArredo = null; return true; } // le scale delle uscite su e giù non si spostano
                if (_copia) { vero = vero.Copia(); s.Arredi.Add(vero); }
                _arredo = vero;
            }
        }
        var t = Trascinato!.Value;
        nx = Math.Clamp(nx, 0, Math.Max(0, _limiti.L - t.L));
        ny = Math.Clamp(ny, 0, Math.Max(0, _limiti.A - t.A));
        if (nx == t.X && ny == t.Y) return false;
        if (_segnalino != null) { _segnalino.MappaX = nx; _segnalino.MappaY = ny; }
        else { _arredo!.X = nx; _arredo.Y = ny; }
        return true;
    }

    /// <summary>Vero se qualcosa è stato spostato o copiato.</summary>
    public bool Rilascia()
    {
        bool spostato = Trascinato != null;
        (_arredo, _segnalino, _presoArredo, _presoSegnalino) = (null, null, null, null);
        if (spostato) _doc.ValoreCambiato(_stanza(), new System.ComponentModel.PropertyChangedEventArgs(nameof(Stanza.Arredi)));
        return spostato;
    }
}
