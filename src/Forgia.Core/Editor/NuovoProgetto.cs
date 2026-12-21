using Forgia.Core.Catalogo;
using Forgia.Core.Modello;

namespace Forgia.Core.Editor;

/// <summary>
/// I modelli e gli esempi della finestra «Nuovo progetto», come quella di Visual Studio: all'avvio e con File → Nuova
/// si sceglie se creare un'avventura con le regole della quinta edizione o un'avventura classica. Condivisi da Windows e Mac.
/// </summary>
public static class NuovoProgetto
{
    public static readonly (string Simbolo, string Titolo, string Descrizione, Func<Avventura> Crea, string Messaggio)[] Modelli =
    {
        ("⚔", "Avventura con le regole della quinta edizione",
         "Combattimenti, mostri del bestiario, incantesimi, prove di caratteristica, livelli e tesori. Il giocatore crea il suo personaggio all'inizio.",
         Catalogo.Esempi.NuovaVuota, "Nuova avventura con le regole della quinta edizione. Trascina stanze, mostri e oggetti sulla mappa."),
        ("✎", "Avventura classica",
         "Un'avventura testuale tradizionale, senza dadi né combattimenti: stanze, cose da esaminare e da usare, personaggi con cui parlare, enigmi e punteggio.",
         Catalogo.Esempi.NuovaClassica, "Nuova avventura classica. Aggiungi stanze, cose e personaggi, poi dai alle cose le loro reazioni."),
    };

    public static readonly (string Titolo, string Tipo, Func<Avventura> Crea)[] Esempi =
    {
        ("Il Faro di Capo Nebbia", "classica · breve", Catalogo.Esempi.FaroDiCapoNebbia),
        ("L'orologio di Valdombra (il tutorial classico)", "classica · breve", Catalogo.Esempi.OrologioDiValdombra),
        ("La campana dei sette venti", "classica · grande", Catalogo.Esempi.CampanaDeiSetteVenti),
        ("La Cripta del Bosco", "quinta edizione · breve", Catalogo.Esempi.CriptaDelBosco),
        ("Il Mulino dei Lupi (il tutorial)", "quinta edizione · breve", Catalogo.Esempi.MulinoDeiLupi),
        ("Le Segrete di Rocca Corvina", "quinta edizione · media", Catalogo.Esempi.RoccaCorvina),
        ("La Sesta Lama", "quinta edizione · grande", Catalogo.Esempi.SestaLama),
    };

    public static string MessaggioEsempio(string titolo) => $"Caricato l'esempio «{titolo}». Premi F5 per giocarlo.";
}
