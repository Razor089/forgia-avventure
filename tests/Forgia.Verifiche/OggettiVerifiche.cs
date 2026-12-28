using Forgia.Core.Catalogo;
using Forgia.Core.Compilazione;
using Forgia.Core.Modello;
using Forgia.Core.Salvataggio;
using Forgia.Core.Validazione;

/// <summary>Oggetti magici, oggetti personalizzati e carte. Da sole: Forgia.Verifiche oggetti &lt;inform6&gt; &lt;motore&gt; &lt;uscita&gt;.</summary>
static class OggettiVerifiche
{
    public static async Task Esegui(Action<bool, string> verifica, CompilatoreInform comp, string motore, string uscita)
    {
        // Oggetti magici e personalizzati: tutto il catalogo in una stanza, giocato dall'interprete
        Console.WriteLine("Oggetti magici e carte");
        var cat = OggettiMagici.Tutti;
        verifica(cat.Count > 80 && cat.Select(m => m.Chiave).Distinct().Count() == cat.Count && cat.All(m => OggettiMagici.Gruppi.Contains(m.Gruppo)), $"catalogo: {cat.Count} oggetti con chiavi diverse");
        verifica(cat.All(m => m.Esempio.Descrizione.Length > 20 && SchedeOggetti.Testo(m.Esempio).Length > 10), "catalogo: ogni oggetto ha descrizione e testo delle regole");
        // l'elenco degli incantesimi dell'editor deve essere quello del motore
        var delMotore = new[] { "dnd_spells.h", "dnd_sottoclassi.h", "dnd_artefice.h", "dnd_classi.h" }.SelectMany(f =>
            System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(Path.Combine(motore, f)).Replace("\r", ""), @"^Incantesimo (\w+) ""([^""]+)"" Grimorio(.*?)(?=^\S)", System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.Multiline)
                .Where(m => !System.Text.RegularExpressions.Regex.IsMatch(m.Groups[3].Value, @"sp_time TM_(REAZIONE|SPECIALE)") && m.Groups[1].Value is not ("sp_roboante" or "sp_verdefiamma"))
                .Select(m => $"{m.Groups[1].Value}|{m.Groups[2].Value}|{(System.Text.RegularExpressions.Regex.Match(m.Groups[3].Value, @"sp_lvl (\d)") is { Success: true } l ? l.Groups[1].Value : "0")}|{m.Groups[3].Value.Contains("sp_target TG_NEMICO")}")).ToHashSet();
        var delEditor = SchedeOggetti.Incantesimi.Select(s => $"{s.Chiave}|{s.Nome}|{s.Livello}|{s.Bersaglio}").ToHashSet();
        var diversi = delMotore.Except(delEditor).Concat(delEditor.Except(delMotore)).ToList();
        foreach (var d in diversi) Console.WriteLine("       " + d);
        verifica(diversi.Count == 0, $"incantesimi per gli oggetti: gli stessi {delEditor.Count} del motore");
        var museo = new Avventura { Titolo = "Museo", LivelloIniziale = 5 };
        var sala = new Stanza { Nome = "Sala", Descrizione = "Una sala piena di teche.", Sicura = true };
        var fossa = new Stanza { Nome = "Fossa", Descrizione = "Una fossa di prova.", X = 300 };
        museo.Stanze.Add(sala); museo.Stanze.Add(fossa); museo.StanzaInizialeId = sala.Id;
        museo.Collegamenti.Add(new Collegamento { DaStanzaId = sala.Id, AStanzaId = fossa.Id, Direzione = Direzione.Est });
        foreach (var m in cat) sala.Contenuto.Add(m.Crea());
        var trofeo = OggettiMagici.NuovoPersonalizzato();
        trofeo.Nome = "dente di Zarok"; trofeo.Descrizione = "Un dente lungo un palmo."; trofeo.Scheda!.Testo = "Chi lo mostra a un orco ottiene rispetto.\nVale 50 monete."; trofeo.Scheda.Tipo = "Trofeo";
        trofeo.Scheda.VantaggioAbilita = 1 << (int)Abilita.Intimidire;
        var bestia = Catalogo.CreaMostro("ogre"); bestia.Bottino.Add(trofeo); fossa.Contenuto.Add(bestia);
        museo.Vittoria.Tipo = TipoVittoria.PrendereOggetto; museo.Vittoria.BersaglioId = trofeo.Id;
        foreach (var p in Validatore.Controlla(museo)) Console.WriteLine("   museo: " + p.Icona + " " + p.Messaggio);
        verifica(FileAvventura.Serializza(FileAvventura.Deserializza(FileAvventura.Serializza(museo))) == FileAvventura.Serializza(museo), "schede: salvataggio andata e ritorno");
        var rMuseo = await comp.CompilaAsync(museo, uscita);
        verifica(rMuseo.Riuscita, "avventura con tutti gli oggetti magici compila");
        if (rMuseo.PercorsoGioco != null)
        {
            var g = new InterpreteGlulx(File.ReadAllBytes(rMuseo.PercorsoGioco), 5);
            var tutto = new System.Text.StringBuilder();
            string C(string s)
            {
                var o = g.Comando(s); tutto.Append("[" + s + "]\n" + o);
                for (int n = 0; n < 25; n++)
                {
                    if (o[^Math.Min(220, o.Length)..].Contains("sì/no")) s = "si"; else if (o.EndsWith("> ") && !o.EndsWith("\n> ") || o.Contains("Scrivi un numero") || System.Text.RegularExpressions.Regex.IsMatch(o, @"\n\d+\) [^\n]+\s*\n> ?$")) s = "1"; else break;
                    o = g.Comando(s); tutto.Append("[" + s + "]\n" + o);
                }
                return o;
            }
            tutto.Append(g.Comando());
            foreach (var x in new[] { "Eroe", "3" }) tutto.Append(g.Comando(x));
            C("5");
            var muti = new List<string>();
            foreach (var o in sala.Contenuto.OfType<Oggetto>())
            {
                C("prendi " + o.Nome);
                var e = C("esamina " + o.Nome);
                if (!e.Contains(o.Scheda!.Rarita.Nome()) || !e.Contains(SchedeOggetti.Tipo(o)) || !System.Text.RegularExpressions.Regex.Replace(e, @"\s+", " ").Contains(SchedeOggetti.Testo(o)[..Math.Min(20, SchedeOggetti.Testo(o).Length)])) muti.Add(o.Nome);
            }
            foreach (var n in muti) Console.WriteLine("       senza scheda: " + n);
            verifica(muti.Count == 0, "oggetti magici: ESAMINA mostra la scheda di ognuno");
            C("sintonizzati con guanti del potere ogre"); C("indossa guanti del potere ogre");
            C("sintonizzati con bacchetta delle palle di fuoco"); C("indossa stivali elfici");
            verifica(C("scheda").Contains("FOR 19"), "guanti del potere ogre: Forza 19 nella scheda");
            verifica(C("usa bacchetta delle palle di fuoco").Contains("bersaglio"), "bacchetta: senza nemici non si spreca una carica");
            C("est"); C("usa bacchetta delle palle di fuoco contro ogre");
            for (int i = 0; i < 25 && !tutto.ToString().Contains("combattimento è finito"); i++) C(i % 2 == 0 ? "usa bacchetta delle palle di fuoco contro ogre" : "passa");
            verifica(tutto.ToString().Contains("sprigiona Palla di fuoco") && tutto.ToString().Contains("Cariche rimaste: "), "bacchetta: lancia la palla di fuoco e consuma le cariche");
            C("perquisisci ogre"); C("prendi dente");
            verifica(tutto.ToString().Contains("combattimento è finito") && (g.Finito || tutto.ToString().Contains("avventura")), "oggetto personalizzato: preso dal bottino, fa vincere");
            verifica(!tutto.ToString().Contains("[**") && !tutto.ToString().Contains("Programming error"), "oggetti magici: nessun errore di Inform");
            File.WriteAllText(Path.Combine(uscita, "museo.txt"), tutto.ToString());
        }
        var carte = Forgia.Core.Mappe.Carte.Componi(cat.Select(m => m.Esempio).Append(trofeo).Append(Catalogo.CreaOggetto(TipoOggetto.Pozione)), "Museo", dorsi: true);
        verifica(carte.Pagine.Count == 2 * ((cat.Count + 2 + 8) / 9), "carte: nove per foglio, con i dorsi");
        File.WriteAllBytes(Path.Combine(uscita, "carte.pdf"), carte.Salva());
    }
}
