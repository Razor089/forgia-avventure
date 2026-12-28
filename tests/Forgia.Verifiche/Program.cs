// Verifiche automatiche di Forgia.Core (nessuna dipendenza esterna).
// Uso: Forgia.Verifiche [percorso-inform6 cartella-motore cartella-uscita]
using Forgia.Core.Aggiornamenti;
using Forgia.Core.Catalogo;
using Forgia.Core.Compilazione;
using Forgia.Core.Esportazione;
using Forgia.Core.Generazione;
using Forgia.Core.Modello;
using Forgia.Core.Salvataggio;
using Forgia.Core.Validazione;

// "gioca <file.ulx> <seme>": partita da riga di comando; ogni risposta del gioco termina con il carattere 0
if (args is ["gioca", var ulx, var seme])
{
    Console.OutputEncoding = Console.InputEncoding = new System.Text.UTF8Encoding(false);
    var partita = new InterpreteGlulx(File.ReadAllBytes(ulx), int.Parse(seme));
    Console.Write(partita.Comando() + "\0");
    while (!partita.Finito && Console.ReadLine() is { } riga) Console.Write(partita.Comando(riga) + "\0");
    return 0;
}

int falliti = 0, totali = 0;
void Verifica(bool cond, string nome)
{
    totali++;
    if (cond) Console.WriteLine($"  ok   {nome}");
    else { falliti++; Console.WriteLine($"  FAIL {nome}"); }
}

// "aggiorna-mac <zip> <versione> <cartella>": prova vera dello scambio dell'app su macOS (la usa la CI)
if (args is ["aggiorna-mac", var pacco, var numero, var campo])
{
    campo = Path.GetFullPath(campo);
    Directory.CreateDirectory(campo);
    var copia = Path.Combine(campo, "scaricato"); Directory.CreateDirectory(copia);
    var zipCopia = Path.Combine(copia, "Forgia.zip"); File.Copy(pacco, zipCopia, true);
    var pronta = await AggiornamentoMac.Prepara(zipCopia, new Version(numero));
    bool altra = false;
    try { await AggiornamentoMac.Prepara(zipCopia, new Version(9, 9, 9)); } catch (InvalidOperationException) { altra = true; }
    Verifica(altra, "rifiuta un'app di un'altra versione");
    pronta = await AggiornamentoMac.Prepara(zipCopia, new Version(numero));
    // la versione «vecchia»: una cartella con un file che dopo non deve esserci più
    var installata = Path.Combine(campo, "Applicazioni con spazi", "Forgia.app");
    Directory.CreateDirectory(Path.Combine(installata, "Contents")); File.WriteAllText(Path.Combine(installata, "Contents", "vecchia.txt"), "");
    var esito = Path.Combine(campo, "esito.txt");
    using var aperta = System.Diagnostics.Process.Start("/bin/sleep", "3")!;
    AggiornamentoMac.Avvia(pronta, installata, aperta.Id, esito, null);
    await Task.Delay(1000);
    Verifica(File.Exists(Path.Combine(installata, "Contents", "vecchia.txt")), "aspetta che Forgia si chiuda");
    await aperta.WaitForExitAsync();
    var eseguibileNuovo = Path.Combine(installata, "Contents", "MacOS", "Forgia");
    bool riaperta = false;
    for (int i = 0; i < 60 && !riaperta; i++)
    {
        await Task.Delay(1000);
        riaperta = System.Diagnostics.Process.GetProcessesByName("Forgia").Any(p => { try { return p.MainModule?.FileName?.EndsWith("Applicazioni con spazi/Forgia.app/Contents/MacOS/Forgia") == true; } catch { return false; } });
    }
    Verifica(File.Exists(eseguibileNuovo) && !File.Exists(Path.Combine(installata, "Contents", "vecchia.txt")), "l'app è stata sostituita");
    Verifica(!Directory.Exists(installata + ".precedente") && !File.Exists(esito), "nessun resto e nessun errore");
    Verifica(riaperta, "Forgia si è riaperta da sola");
    foreach (var p in System.Diagnostics.Process.GetProcessesByName("Forgia")) p.Kill();
    return falliti == 0 ? 0 : 1;
}

// "oggetti <inform6> <motore> <uscita>": solo le prove degli oggetti magici e delle carte
if (args is ["oggetti", var eseguibile, var mot, var usc0])
{
    await OggettiVerifiche.Esegui(Verifica, new CompilatoreInform(eseguibile, mot), mot, usc0);
    Console.WriteLine($"\n{totali - falliti}/{totali} verifiche superate.");
    return falliti == 0 ? 0 : 1;
}

Console.WriteLine("Testo Inform");
Verifica(TestoInform.Stringa("Disse \"ciao\"\nA capo\n\nParagrafo") == "Disse ~ciao~^A capo^^Paragrafo", "virgolette e a capo");
Verifica(TestoInform.Stringa("50% @ ~ ^") == "50% @@64 @@126 @@94", "caratteri speciali");
Verifica(string.Join(",", TestoInform.ParoleDizionario("Fuoco dell'alchimista", "ampolla")) == "fuoco,alchimista,ampolla", "parole di dizionario");
var usati = new HashSet<string>();
Verifica(TestoInform.Identificatore("st", "Sala delle Tombe!", usati) == "st_sala_delle_tombe", "identificatore");
Verifica(TestoInform.Identificatore("st", "Sala delle tombe", usati) == "st_sala_delle_tombe_2", "identificatore univoco");
Verifica(TestoInform.Identificatore("og", "Città è perduta", usati) == "og_citta_e_perduta", "identificatore senza accenti");

Console.WriteLine("Aggiornamenti");
static string Rel(string tag, bool bozza, params string[] file) =>
    $$"""{"tag_name":"{{tag}}","draft":{{(bozza ? "true" : "false")}},"prerelease":true,"assets":[{{string.Join(",", file.Select(f => $$"""{"name":"{{f}}","browser_download_url":"u/{{f}}"}"""))}}]}""";
var feed = "[" + string.Join(",", Rel("v0.19.0", true, "F-mac-arm64.zip"), Rel("v0.18.0", false), Rel("v0.9.0", false, "F-mac-arm64.zip"),
    Rel("v0.17.0", false, "F-mac-x64.zip", "G-mac-arm64.zip"), Rel("prova", false, "F-mac-arm64.zip")) + "]";
Verifica(ControlloVersione.Scegli(feed, new Version(0, 16, 0, 0), "-mac-arm64.zip") is { Indirizzo: "u/G-mac-arm64.zip" }, "sceglie la release più recente con il file giusto, non bozze né release senza allegati");
Verifica(ControlloVersione.Scegli(feed, new Version(0, 17, 0, 0), "-mac-arm64.zip") == null, "stessa versione: nessun aggiornamento");
Verifica(ControlloVersione.Scegli("""[{"tag_name":"v1.0.0","draft":false,"assets":[{"name":"F-mac-x64.zip","browser_download_url":"u","size":42,"digest":"sha256:ab12"}]}]""", new Version(0, 1), "-mac-x64.zip") is { Sha256: "ab12", Byte: 42 }, "aggiornamento: legge impronta e dimensione del file");
Verifica(AggiornamentoMac.Impedimento(null) != null && AggiornamentoMac.Impedimento("/private/var/folders/x/AppTranslocation/y/d/Forgia.app") != null
    && AggiornamentoMac.Impedimento("/Applications/Forgia.app") == null, "aggiornamento Mac: riconosce le copie che non possono sostituirsi");

Console.WriteLine("Direzioni");
Verifica(DirezioniUtil.DaVettore(0, -100) == Direzione.Nord, "sopra = nord");
Verifica(DirezioniUtil.DaVettore(100, 0) == Direzione.Est, "destra = est");
Verifica(DirezioniUtil.DaVettore(-100, 100) == Direzione.SudOvest, "basso-sinistra = sud-ovest");
Verifica(Direzione.Su.Opposta() == Direzione.Giu, "opposta di su");

Console.WriteLine("Esempio e salvataggio");
var esempio = Esempi.CriptaDelBosco();
var problemi = Validatore.Controlla(esempio);
foreach (var p in problemi) Console.WriteLine($"       {p.Icona} {p.Messaggio}");
Verifica(!problemi.Any(p => p.Gravita == Gravita.Errore), "l'esempio non ha errori");
var json = FileAvventura.Serializza(esempio);
var ricaricata = FileAvventura.Deserializza(json);
Verifica(FileAvventura.Serializza(ricaricata) == json, "JSON andata e ritorno");
esempio.LivelloIniziale = 4;
Verifica(FileAvventura.Deserializza(FileAvventura.Serializza(esempio)).LivelloIniziale == 4, "livello iniziale salvato");
esempio.LivelloIniziale = 1;
Verifica(ricaricata.TutteLeEntita().OfType<Mostro>().Count() == 6 && ricaricata.TutteLeEntita().OfType<Personaggio>().Count() == 1, "mostri e personaggi ricaricati");
Verifica(ricaricata.TrovaEntita(ricaricata.Vittoria.BersaglioId) is Oggetto, "bersaglio della vittoria ricaricato");

Console.WriteLine("Validazione");
var vuota = new Avventura();
Verifica(Validatore.Controlla(vuota).Any(p => p.Gravita == Gravita.Errore), "avventura vuota non valida");
var dup = Esempi.NuovaVuota();
var s2 = new Stanza { Nome = "B" }; var s3 = new Stanza { Nome = "C" };
dup.Stanze.Add(s2); dup.Stanze.Add(s3);
dup.Collegamenti.Add(new Collegamento { DaStanzaId = dup.Stanze[0].Id, AStanzaId = s2.Id, Direzione = Direzione.Nord });
dup.Collegamenti.Add(new Collegamento { DaStanzaId = dup.Stanze[0].Id, AStanzaId = s3.Id, Direzione = Direzione.Nord });
Verifica(Validatore.Controlla(dup).Any(p => p.Messaggio.Contains("più uscite")), "uscite duplicate");
// genere e numero dei dettagli della stanza: articolo dell'autore, desinenza, eccezioni
foreach (var (parole, f, pl) in new (string, bool, bool)[] {
    ("porta, orbita", true, false), ("catene, catena", true, true), ("sagome", true, true), ("cassaforte", true, false),
    ("torri, guglie", true, true), ("braciere", false, false), ("ingranaggi", false, true), ("mano", true, false),
    ("le sabbie", true, true), ("il problema", false, false), ("fiume, acqua", false, false), ("panche", true, true),
    ("lanterna, luce", true, false), ("lampade", true, true), ("l'altare", false, false), ("lingotti", false, true), ("letto", false, false) })
{
    var g = GeneratoreInform.GenereDettaglio(parole.Split(", "));
    Verifica(g.Femminile == f && g.Plurale == pl, $"dettaglio «{parole}»: {(f ? "femminile" : "maschile")} {(pl ? "plurale" : "singolare")}");
}

// bestiario: attacchi letti anche dal testo dell'SRD (prima il ratto gigante aveva un colpo generico +0 1d4)
var rattoSrd = Catalogo.CreaMostro("giant_rat");
Verifica(rattoSrd.NomeAttacco == "un morso" && rattoSrd.BonusAttacco == 5 && rattoSrd.DanniD == 4 && rattoSrd.BonusDanni == 3, "bestiario: ratto gigante, morso +5 1d4+3");
var ankheg = Catalogo.CreaMostro("ankheg");
Verifica(ankheg.NomeAttacco == "un morso" && ankheg.DanniN == 2 && ankheg.DanniD == 6, "bestiario: ankheg, morso 2d6");
Verifica(Catalogo.CreaMostro("animated_armor").Inorganico && !rattoSrd.Inorganico, "bestiario: i costrutti sono inorganici");

Console.WriteLine("Generazione");
var codice = GeneratoreInform.Genera(esempio);
Verifica(codice.Testo.Contains("Include \"dnd_motore.h\";"), "include del motore");
Verifica(codice.Testo.Contains("n_to st_ingresso_della_cript"), "uscita nord");
Verifica(codice.Testo.Contains("Porta po_porta_di_bronzo"), "porta");
Verifica(codice.Testo.Contains("has  ~light"), "stanza buia");
Verifica(codice.Testo.Contains("alla_presa [; Victory();") && codice.Testo.Contains("Take: return self.alla_presa();"), "vittoria sull'oggetto (anche se consegnato in un dialogo)");
Verifica(codice.ElementoAllaRiga(codice.Testo.Split('\n').ToList().FindIndex(r => r.StartsWith("Trappola")) + 1)?.Nome == "piastra a pressione", "mappa righe → elementi");

Console.WriteLine("Mappe da tavolo");
{
    var arr = Forgia.Core.Mappe.Riconoscitore.Arredi("Un lungo tavolo di quercia e tre panche. Sei colonne reggono la volta; due statue.");
    Verifica(arr.Any(x => x.Voce.Tipo == TipoArredo.Tavolo && x.Voce.L == 4), "riconosce il lungo tavolo");
    Verifica(arr.Any(x => x.Voce.Tipo == TipoArredo.Colonna && x.Quanti == 6), "conta sei colonne");
    Verifica(arr.Any(x => x.Voce.Tipo == TipoArredo.Statua && x.Quanti == 2), "conta due statue");
    foreach (var st in esempio.Stanze)
    {
        var pianta = Forgia.Core.Mappe.Pianta.Da(esempio, st);
        Verifica(pianta.Aperture.Count == esempio.UsciteDi(st).Count(), $"pianta «{st.Nome}» {pianta.Larghezza}x{pianta.Altezza}, {pianta.Arredi.Count} arredi");
    }
    // la descrizione detta quantità, posizioni e luogo; paragoni, negazioni, materiali e stanze vicine non contano
    List<(Forgia.Core.Mappe.VoceArredo Voce, int Quanti)> Leggi(string t) => Forgia.Core.Mappe.Riconoscitore.Arredi(t);
    bool Ha(string t, TipoArredo tipo) => Leggi(t).Any(x => x.Voce.Tipo == tipo);
    Verifica(!Ha("Un ponte che dondola, duro come un letto.", TipoArredo.Letto), "mappa: i paragoni non sono arredi");
    Verifica(!Ha("Non c'è nessun letto qui.", TipoArredo.Letto) && !Ha("Una cella senza letto.", TipoArredo.Letto), "mappa: le negazioni non sono arredi");
    Verifica(!Ha("Un tavolo di quercia.", TipoArredo.Albero) && Ha("Una catasta di casse.", TipoArredo.Cassa), "mappa: i materiali non sono arredi, le cataste sì");
    var pos = Leggi("Contro la parete nord c'è un armadio. In un angolo una botte, un pozzo al centro. In fondo, un altare.");
    var armadio = pos.Single(x => x.Voce.Tipo == TipoArredo.Armadio).Voce;
    Verifica(armadio is { Dove: Forgia.Core.Mappe.Collocazione.Parete, Verso: Direzione.Nord }, "mappa: «contro la parete nord»");
    Verifica(pos.Single(x => x.Voce.Tipo == TipoArredo.Botte).Voce.Dove == Forgia.Core.Mappe.Collocazione.Angolo
          && pos.Single(x => x.Voce.Tipo == TipoArredo.Pozzo).Voce.Dove == Forgia.Core.Mappe.Collocazione.Centro
          && pos.Single(x => x.Voce.Tipo == TipoArredo.Altare).Voce.Dove == Forgia.Core.Mappe.Collocazione.Fondo, "mappa: «in un angolo», «al centro», «in fondo»");
    Verifica(Leggi("Un'incudine e due leggii.").Count(x => x.Voce.Tipo == TipoArredo.Personalizzato) == 2, "mappa: incudine e leggio diventano arredi con il nome");
    Verifica(Forgia.Core.Mappe.Riconoscitore.Ambiente("Refettorio", "Una sala. A ovest torni al cortile.") == Ambiente.Pietra
          && Forgia.Core.Mappe.Riconoscitore.Ambiente("Guardaroba", "Una porticina dà sul cortile.") == Ambiente.Pietra
          && Forgia.Core.Mappe.Riconoscitore.Ambiente("Cortile", "") == Ambiente.Esterno, "mappa: l'ambiente non è quello della stanza accanto");
    Verifica(Forgia.Core.Mappe.Riconoscitore.Dimensioni("Sala", "Una sala di dodici metri per sei.", Ambiente.Pietra, false) == (8, 4), "mappa: misure scritte nella descrizione");
    Verifica(Forgia.Core.Mappe.Riconoscitore.Dimensioni("Cella", "Una cella con un grande affresco.", Ambiente.Pietra, false) == (5, 5), "mappa: «grande» vale per la stanza, non per ciò che contiene");
    // in tutti gli esempi: niente arredi sovrapposti o fuori, e tutte le uscite raggiungibili
    foreach (var av in new[] { Esempi.CriptaDelBosco(), Esempi.RoccaCorvina(), Esempi.MulinoDeiLupi(), Esempi.SestaLama() })
    {
        var male = new List<string>();
        foreach (var st in av.Stanze)
        {
            st.Arredi.Clear(); st.LarghezzaMappa = st.AltezzaMappa = 0;
            var p = Forgia.Core.Mappe.Pianta.Da(av, st);
            var solidi = p.Arredi.Where(a => a.Tipo != TipoArredo.Tappeto).ToList();
            bool fuori = p.Arredi.Any(a => a.X < 0 || a.Y < 0 || a.X + a.Larghezza > p.Larghezza || a.Y + a.Altezza > p.Altezza);
            bool sopra = solidi.Any(a => solidi.Any(b => a != b && a.X < b.X + b.Larghezza && b.X < a.X + a.Larghezza && a.Y < b.Y + b.Altezza && b.Y < a.Y + a.Altezza));
            var porte = p.Aperture.Where(x => x.Lato != null).Select(p.Ingresso).ToList();
            var visti = new HashSet<(int X, int Y)>(); var coda = new Queue<(int X, int Y)>();
            if (porte.Count > 0) { coda.Enqueue(porte[0]); visti.Add(porte[0]); }
            var passanti = new[] { TipoArredo.Ossa, TipoArredo.Ragnatela, TipoArredo.Scale, TipoArredo.Botola, TipoArredo.Nicchia };
            while (coda.TryDequeue(out var q))
                foreach (var v in new[] { (X: q.X + 1, q.Y), (X: q.X - 1, q.Y), (X: q.X, Y: q.Y + 1), (X: q.X, Y: q.Y - 1) })
                    if (v.X >= 0 && v.Y >= 0 && v.X < p.Larghezza && v.Y < p.Altezza && !solidi.Any(a => !passanti.Contains(a.Tipo) && v.X >= a.X && v.X < a.X + a.Larghezza && v.Y >= a.Y && v.Y < a.Y + a.Altezza) && visti.Add(v)) coda.Enqueue(v);
            if (fuori || sopra || porte.Any(x => !visti.Contains(x))) male.Add(st.Nome);
        }
        Verifica(male.Count == 0, $"mappe automatiche di «{av.Titolo}»: arredi a posto e uscite raggiungibili" + (male.Count > 0 ? " — no in: " + string.Join(", ", male) : ""));
    }
    // arredi personalizzati, duplicazione, segnalini spostati: tutto si salva e si annulla
    {
        var doc = new Forgia.Core.Editor.Documento(Esempi.RoccaCorvina());
        var op = new Forgia.Core.Editor.Operazioni(doc);
        Stanza St() => doc.Avventura.Stanze.First(s => s.Nome == "Refettorio");
        var prima = Forgia.Core.Salvataggio.FileAvventura.Serializza(doc.Avventura);
        var p0 = Forgia.Core.Mappe.Pianta.Da(doc.Avventura, St());
        var mio = op.AggiungiArredo(St(), new Arredo { Tipo = TipoArredo.Personalizzato, Nome = "organo", Sigla = "OR", Forma = FormaArredo.Ovale, Tinta = TintaArredo.Oro, Larghezza = 2 }, 0, 0);
        var copia = op.DuplicaArredo(St(), mio)!;
        Verifica(copia.Nome == "organo" && copia.Tinta == TintaArredo.Oro && (copia.X, copia.Y) != (mio.X, mio.Y)
              && !St().Arredi.Any(o => o != copia && o.Tipo != TipoArredo.Tappeto && Sopra(o, copia)), "arredo personalizzato duplicato in un posto libero");
        static bool Sopra(Arredo a, Arredo b) => a.X < b.X + b.Larghezza && b.X < a.X + a.Larghezza && a.Y < b.Y + b.Altezza && b.Y < a.Y + a.Altezza;
        Verifica(op.ArrediPersonalizzati().Count == 1, "arredo personalizzato riusabile dal menu");
        var riletta = Forgia.Core.Salvataggio.FileAvventura.Deserializza(Forgia.Core.Salvataggio.FileAvventura.Serializza(doc.Avventura));
        Verifica(riletta.Stanze.First(s => s.Nome == "Refettorio").Arredi.Count(x => x is { Nome: "organo", Forma: FormaArredo.Ovale, Tinta: TintaArredo.Oro, Sigla: "OR" }) == 2, "arredi personalizzati salvati e riletti");
        var p1 = Forgia.Core.Mappe.Pianta.Da(doc.Avventura, St());
        Verifica((p1.Larghezza, p1.Altezza) == (p0.Larghezza, p0.Altezza), "la stanza non cambia misura quando gli arredi diventano modificabili");
        doc.Annulla(); doc.Annulla();
        Verifica(Forgia.Core.Salvataggio.FileAvventura.Serializza(doc.Avventura) == prima, "arredi: annulla riporta tutto com'era");
        var mano = new Forgia.Core.Editor.ManoMappa(doc, op, St);
        var seg = p0.Segnalini.First(x => x.Mostro);
        mano.Premi(p0, seg.X + 0.5, seg.Y + 0.5, false); mano.Muovi(0.5, 0.5); mano.Rilascia();
        var p2 = Forgia.Core.Mappe.Pianta.Da(doc.Avventura, St());
        Verifica(p2.Segnalini.First(x => x.Elemento.Id == seg.Elemento.Id) is { X: 0, Y: 0 }
              && p2.Segnalini.Where(x => x.Elemento.Id != seg.Elemento.Id).All(x => p0.Segnalini.Any(y => y.Elemento.Id == x.Elemento.Id && (y.X, y.Y) == (x.X, x.Y))), "nemico spostato sulla mappa, gli altri fermi");
        op.Sposta(doc.Avventura.TrovaEntita(seg.Elemento.Id)!, doc.Avventura.Stanze.First(s => s.Nome != "Refettorio"));
        Verifica(doc.Avventura.TrovaEntita(seg.Elemento.Id)!.MappaX == null, "in un'altra stanza il segnalino torna automatico");
    }
    // l'anteprima di stampa ripete tutto il disegno del PDF
    var fogli = Forgia.Core.Mappe.EsportatoreMappe.Componi(esempio, esempio.Stanze, new Forgia.Core.Mappe.OpzioniStampa());
    var telaProva = new Forgia.Core.Mappe.TelaSvg(1, 0, 0);
    foreach (var pag in fogli.Pagine) pag.Disegna(telaProva);
    var provaSvg = telaProva.Documento(600, 850);
    Verifica(fogli.Pagine.Count == fogli.NumeroPagine && esempio.Stanze.All(s => provaSvg.Contains(s.Nome.Replace("&", "&amp;"))) && provaSvg.Contains("foglio 1 di"), $"anteprima di stampa: {fogli.Pagine.Count} pagine con titoli e disegno");
    var pdf = Forgia.Core.Mappe.EsportatoreMappe.Pdf(esempio, esempio.Stanze, new Forgia.Core.Mappe.OpzioniStampa());
    Verifica(pdf.Length > 1000 && System.Text.Encoding.ASCII.GetString(pdf, 0, 5) == "%PDF-", "PDF scala reale");
    var pdf2 = Forgia.Core.Mappe.EsportatoreMappe.Pdf(esempio, esempio.Stanze, new Forgia.Core.Mappe.OpzioniStampa { Modalita = Forgia.Core.Mappe.ModalitaStampa.UnFoglio });
    if (args.Length >= 3)
    {
        Directory.CreateDirectory(args[2]);
        File.WriteAllBytes(Path.Combine(args[2], "mappe_scala_reale.pdf"), pdf);
        File.WriteAllBytes(Path.Combine(args[2], "mappe_un_foglio.pdf"), pdf2);
        foreach (var st in esempio.Stanze)
            File.WriteAllText(Path.Combine(args[2], "mappa_" + Forgia.Core.Compilazione.CompilatoreInform.NomeFile(st.Nome) + ".svg"), Forgia.Core.Mappe.EsportatoreMappe.Svg(esempio, st));
    }
}

if (args.Length >= 3)
{
    Console.WriteLine("Compilazione con Inform 6");
    var comp = new CompilatoreInform(args[0], args[1]);
    var r = await comp.CompilaAsync(esempio, args[2]);
    foreach (var m in r.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
    Verifica(r.Riuscita, "l'esempio compila: " + r.PercorsoGioco);
    if (!r.Riuscita) Console.WriteLine(r.Output);

    // Un'avventura con tutto il catalogo, per verificare ogni modello
    Verifica(Catalogo.Mostri.Count > 300, $"bestiario SRD caricato ({Catalogo.Mostri.Count} mostri)");
    Verifica(Catalogo.Mostri.Where(m => m.Corrisponde("drago rosso")).Count() == 4, "ricerca «drago rosso»");
    Verifica(Catalogo.Mostri.Any(m => m.Corrisponde("owlbear")), "ricerca per nome inglese");
    var percorsoB = Path.Combine(args[2], "bestiario_prova.json");
    var best = BestiarioPersonale.Carica(percorsoB);
    best.Mostri.Clear();
    var mio = BestiarioPersonale.NuovoMostro(); mio.Nome = "bestia di prova";
    best.Mostri.Add(mio); best.Salva();
    Forgia.Core.Editor.Operazioni.Personale = BestiarioPersonale.Carica(percorsoB);
    Verifica(Forgia.Core.Editor.Operazioni.CercaMostri("bestia di prova").Count() == 1, "bestiario personale salvato e cercato");
    Verifica(Forgia.Core.Editor.Operazioni.CreaDaCodice("mostro:" + Forgia.Core.Editor.Operazioni.CercaMostri("bestia di prova").First().Chiave) is Mostro { Nome: "bestia di prova" }, "mostro personale aggiunto da codice");
    var cat = Esempi.NuovaVuota();
    cat.Titolo = "Catalogo";
    var st = cat.Stanze[0];
    foreach (var m in Catalogo.Mostri) { var x = Catalogo.CreaMostro(m.Chiave); x.Comportamento = Comportamento.Dormiente; st.Contenuto.Add(x); }
    foreach (var w in Catalogo.Armi) st.Contenuto.Add(Catalogo.CreaArma(w.Chiave));
    foreach (var w in Catalogo.Armature) st.Contenuto.Add(Catalogo.CreaArmatura(w.Chiave));
    foreach (var t in Enum.GetValues<TipoOggetto>()) st.Contenuto.Add(Catalogo.CreaOggetto(t));
    var fine = new Stanza { Nome = "Uscita" };
    cat.Stanze.Add(fine);
    cat.Collegamenti.Add(new Collegamento { DaStanzaId = st.Id, AStanzaId = fine.Id, Direzione = Direzione.Su, Porta = new Porta { Nome = "botola", Genere = Genere.Femminile } });
    cat.Vittoria.BersaglioId = fine.Id;
    var r2 = await comp.CompilaAsync(cat, args[2]);
    foreach (var m in r2.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
    foreach (var p in r2.Problemi.Where(p => p.Gravita == Gravita.Errore)) Console.WriteLine($"       {p.Messaggio}");
    Verifica(r2.Riuscita, "il catalogo compila");
    File.WriteAllText(Path.Combine(args[2], "cripta_del_bosco.forgia"), json);

    // Porta chiusa a chiave senza chiave, con due chiavi in tasca: niente «quale chiave vuoi usare?», si sfonda
    var aPorta = Esempi.NuovaVuota();
    aPorta.Titolo = "Prova porta";
    var sPorta1 = aPorta.Stanze[0];
    var sPorta2 = new Stanza { Nome = "Ripostiglio" };
    aPorta.Stanze.Add(sPorta2);
    foreach (var nomeChiave in new[] { "chiave rossa", "chiave verde" })
    { var ch = Catalogo.CreaOggetto(TipoOggetto.Chiave); ch.Nome = nomeChiave; ch.Sinonimi = nomeChiave; sPorta1.Contenuto.Add(ch); }
    aPorta.Collegamenti.Add(new Collegamento { DaStanzaId = sPorta1.Id, AStanzaId = sPorta2.Id, Direzione = Direzione.Est,
        Porta = new Porta { Nome = "grata", Genere = Genere.Femminile, ChiusaAChiave = true, CdScasso = 15, CdSfondare = 12 } });
    aPorta.Vittoria.BersaglioId = sPorta2.Id;
    var rPorta = await comp.CompilaAsync(aPorta, args[2]);
    Verifica(rPorta.Riuscita, "la prova della porta senza chiave compila");
    if (rPorta.Riuscita)
    {
        var gPorta = new InterpreteGlulx(File.ReadAllBytes(rPorta.PercorsoGioco!), 1);
        gPorta.Comando();
        foreach (var scelta in new[] { "Aldo", "1", "1", "1" }) gPorta.Comando(scelta);
        gPorta.Comando("prendi chiave rossa"); gPorta.Comando("prendi chiave verde");
        var risPorta = gPorta.Comando("est");
        Verifica(risPorta.Contains("nessuna delle tue chiavi") && risPorta.Contains("SFONDARLA") && !risPorta.Contains("Quale chiave") && !risPorta.Contains("Cerca la chiave"),
                 "porta senza chiave: con due chiavi in tasca si propone di sfondarla");
    }

    // Il parser: si gioca l'esempio. "~" separa i testi da trovare, nell'ordine, nella risposta
    Console.WriteLine("Comandi in italiano");
    var gioco = new InterpreteGlulx(File.ReadAllBytes(r.PercorsoGioco!), 1);
    gioco.Comando();
    foreach (var scelta in new[] { "Aldo", "1", "1", "1" }) gioco.Comando(scelta);
    foreach (var (frase, attesa) in new[]
    {
        ("esamina tobia", "boscaiolo robusto"),
        ("guardalo", "boscaiolo robusto"),
        ("xlo", "boscaiolo robusto"),
        ("osserva le querce", "Querce enormi"),
        ("osserva", "Uscite: nord"),
        ("guarda il sentiero", "parte dell'ambiente"),
        ("esamina tavoli", "Non vedi nulla"),
        ("voglio esaminare tobia", "boscaiolo robusto"),
        ("puoi esaminare tobia?", "boscaiolo robusto"),
        ("esaminarlo", "boscaiolo robusto"),
        ("esamino tobia", "boscaiolo robusto"),
        ("lo esamino", "boscaiolo robusto"),
        ("guarda bene tobia", "boscaiolo robusto"),
        ("guarda attentamente tobia", "boscaiolo robusto"),
        ("esamina tobia per favore", "boscaiolo robusto"),
        ("per favore, esamina tobia", "boscaiolo robusto"),
        ("posa la pozione", "Posata."),
        ("prendila", "Presa."),
        ("posala e prendila", "Posata.~Presa."),
        ("posa la pozione, poi prendila", "Posata.~Presa."),
        ("la poso", "Posata."),
        ("voglio prenderla", "Presa."),
        ("posa tutto tranne la fiaccola", "asce da lancio: Posate"),
        ("inventario", "una fiaccola"),
        ("prendi tutto", "pozione di guarigione: Presa"),
        ("esamina la pozione", "Una fiala"),          // due pozioni uguali: niente «quale intendi?»
        ("dagli la pozione", "Tobia non sembra interessato"),
        ("dagliela", "Tobia non sembra interessato"),
        ("mostrargli la pozione", "Tobia non sembra colpito"),
        ("tobia, vai a nord", "Tobia ha di meglio da fare"),
        ("chiedi a tobia della cripta", "Tobia non ha altro"),
        ("cerca", "Ti guardi attorno"),
        ("cerco trappole", "Ti guardi attorno"),
        ("guardati intorno", "Uscite: nord"),
        ("dove sono?", "Uscite: nord"),
        ("che cosa vedo", "Uscite: nord"),
        ("chi sono", "Barbaro"),
        ("esmina tobia", "Ho letto «esamina».~boscaiolo robusto"),
        ("esamina tobbia", "Ho letto «tobia».~boscaiolo robusto"),
        ("atacca tobia", "Intendevi «attacca»?"),
        ("attacca tobbia", "Intendevi «tobia»?"),
        ("bevi la poxione", "Intendevi «pozione»?"),
        ("lancia tobbia", "Non"),
        ("impugna l’ascia bipenne", "Impugni l'ascia bipenne"),
        ("equipaggia l'ascia bipenne", "Impugni l'ascia bipenne"),
        ("riponi l'ascia bipenne", "Rinfoderi"),
        ("equipaggia ascia", "Quale intendi"),
        ("guarda", "Uscite: nord"),
        ("di ciao a tobia", "Nessuna risposta"),
        ("gli parlo", "Sei venuto per la cripta"),
        ("0", "Ti congedi"),
        ("parlare con tobia", "Sei venuto per la cripta"),
        ("0", "Ti congedi"),
        ("accendo la fiaccola", "Accendi la fiaccola"),
        ("spegnila", "Spegni la fiaccola"),
        ("getta la fiaccola", "Posata."),
        ("raccoglila", "Presa."),
        ("scappa", "Da che parte?"),
        ("mi nascondo", "furtivamente"),
        ("scoperto", "Smetti di muoverti"),
        ("mettiti al riparo", "furtivamente"),
        ("scoperto", "Smetti di muoverti"),
        ("xyzzy", "Non conosco il verbo «xyzzy»"),
        ("norde", "Ho letto «nord».~Ingresso della cripta"),
        ("vai a sud e poi torna a nord", "Radura~Ingresso della cripta"),
        ("esamina il capo", "tagliagole"),
        ("ancora", "tagliagole"),
    })
    {
        var risposta = gioco.Comando(frase);
        int da = 0;
        bool bene = attesa.Split('~').All(x => (da = risposta.IndexOf(x, da, StringComparison.Ordinal)) >= 0);
        Verifica(bene, $"«{frase}»" + (bene ? "" : ": " + risposta.ReplaceLineEndings(" ")));
    }

    foreach (var lunga in new[] { "poi " + string.Join(" ", Enumerable.Repeat("l'ascia me", 30)), string.Concat(Enumerable.Repeat("prendi e ", 40)) })
        Verifica(Task.Run(() => gioco.Comando(lunga)).Wait(20000), "una frase lunghissima non blocca il gioco");

    // Varianti della condizione di vittoria
    var vMostro = FileAvventura.Deserializza(json);
    vMostro.Titolo = "Vittoria mostro";
    vMostro.Vittoria.Tipo = TipoVittoria.SconfiggereMostro;
    vMostro.Vittoria.BersaglioId = vMostro.TutteLeEntita().OfType<Mostro>().First(m => m.Modello == "ghoul").Id;
    Verifica((await comp.CompilaAsync(vMostro, args[2])).Riuscita, "vittoria sconfiggendo un mostro compila");
    var vStanza = FileAvventura.Deserializza(json);
    vStanza.Titolo = "Vittoria stanza";
    vStanza.Vittoria.Tipo = TipoVittoria.RaggiungereStanza;
    vStanza.Vittoria.BersaglioId = vStanza.Stanze.First(s => s.Nome == "Magazzino dei banditi").Id;
    Verifica((await comp.CompilaAsync(vStanza, args[2])).Riuscita, "vittoria raggiungendo una stanza compila");
    // Mostri gemelli: tre scheletri arcieri nella stessa stanza
    var vGem = Esempi.NuovaVuota();
    vGem.Titolo = "Gemelli"; vGem.LivelloIniziale = 6;
    for (int i = 0; i < 3; i++) { var sk = Catalogo.CreaMostro("skeleton"); sk.Nome = "scheletro arciere"; vGem.Stanze[0].Contenuto.Add(sk); }
    var unico = Catalogo.CreaMostro("skeleton"); unico.Nome = "scheletro monco"; vGem.Stanze[0].Contenuto.Add(unico);
    var numGem = Gemelli.Numeri(vGem);
    Verifica(numGem.Count == 3 && numGem.Values.OrderBy(x => x).SequenceEqual(new[] { 1, 2, 3 }) && !numGem.ContainsKey(unico.Id), "gemelli numerati 1-3, il mostro unico no");
    Verifica(GeneratoreInform.Genera(vGem).Testo.Contains("mnum 3"), "il generatore scrive mnum");
    vGem.Vittoria.Tipo = TipoVittoria.SconfiggereMostro; vGem.Vittoria.BersaglioId = unico.Id;
    Verifica((await comp.CompilaAsync(vGem, args[2])).Riuscita, "l'avventura con i gemelli compila");

    // PNG, dialoghi e dettagli della scena
    var loc = Esempi.NuovaVuota();
    loc.Titolo = "Locanda"; loc.LivelloIniziale = 3;
    var sala = loc.Stanze[0]; sala.Nome = "Sala della locanda";
    sala.Descrizione = "Travi annerite dal fumo, un camino scoppiettante e tavoli di quercia incisi da generazioni di avventori.";
    sala.Dettagli.Add(new DettaglioScena { Parole = "camino, fuoco, fiamme", Descrizione = "Nel camino arde un ceppo di quercia. Sulla mensola qualcuno ha inciso una runa." });
    var oste = Catalogo.CreaPersonaggio("commoner"); oste.Nome = "Bertoldo"; oste.NomeProprio = true; oste.Genere = Genere.Maschile;
    var chiave = Catalogo.CreaOggetto(TipoOggetto.Chiave); chiave.Nome = "chiave della cantina"; oste.Bottino.Add(chiave);
    var pozione = Catalogo.CreaOggetto(TipoOggetto.Pozione); oste.Bottino.Add(pozione);
    var n1 = new NodoDialogo { Testo = "\"Benvenuto, straniero! Che ti porto?\"" };
    var n2 = new NodoDialogo { Testo = "\"Dicono che in cantina si senta grattare, di notte. Io non ci scendo più.\"" };
    var n3 = new NodoDialogo { Testo = "\"Va bene, va bene: eccoti la chiave. Ma se succede qualcosa io non c'entro.\"", Effetto = EffettoDialogo.DaOggetto, OggettoId = chiave.Id };
    var n4 = new NodoDialogo { Testo = "\"La chiave? Scordatelo.\"" };
    var n5 = new NodoDialogo { Testo = "\"Ecco a te, rossa come il vino buono.\"", Effetto = EffettoDialogo.DaOggetto, OggettoId = pozione.Id };
    var n6 = new NodoDialogo { Testo = "\"Buona fortuna, allora.\"", Effetto = EffettoDialogo.Fine };
    n1.Risposte.Add(new RispostaDialogo { Testo = "Che si dice in giro?", SuccessoId = n2.Id, UnaVolta = true });
    n1.Risposte.Add(new RispostaDialogo { Testo = "Dammi la chiave della cantina.", Prova = Abilita.Persuasione, Cd = 5, SuccessoId = n3.Id, FallimentoId = n4.Id, UnaVolta = true });
    n1.Risposte.Add(new RispostaDialogo { Testo = "Vorrei una pozione.", Costo = 5, SuccessoId = n5.Id, UnaVolta = true });
    n1.Risposte.Add(new RispostaDialogo { Testo = "Devo andare.", SuccessoId = n6.Id });
    foreach (var n in new[] { n1, n2, n3, n4, n5, n6 }) oste.Dialogo.Add(n);
    sala.Contenuto.Add(oste);
    var monete = Catalogo.CreaOggetto(TipoOggetto.Monete); monete.Valore = 20; sala.Contenuto.Add(monete);
    loc.Vittoria.Tipo = TipoVittoria.PrendereOggetto; loc.Vittoria.BersaglioId = chiave.Id;
    var probLoc = Validatore.Controlla(loc);
    Verifica(!probLoc.Any(x => x.Gravita == Gravita.Errore), "la locanda non ha errori: " + string.Join("; ", probLoc.Select(x => x.Messaggio)));
    var codLoc = GeneratoreInform.Genera(loc).Testo;
    Verifica(codLoc.Contains("NodoDialogo") && codLoc.Contains("Battuta ->") && codLoc.Contains("dialogo dl_"), "il generatore scrive il dialogo");
    Verifica(codLoc.Contains("has  scenery;"), "il generatore scrive i dettagli della scena");
    Verifica((await comp.CompilaAsync(loc, args[2])).Riuscita, "la locanda con PNG e dialogo compila");
    var jsonLoc = FileAvventura.Serializza(loc);
    var loc2 = FileAvventura.Deserializza(jsonLoc);
    Verifica(loc2.TutteLeEntita().OfType<Personaggio>().Single().Dialogo.Count == 6 && loc2.Stanze[0].Dettagli.Count == 1, "PNG, dialogo e dettagli sopravvivono al salvataggio");
    var rotto = new NodoDialogo { Testo = "x" }; rotto.Risposte.Add(new RispostaDialogo { Testo = "y", SuccessoId = "nd-inesistente" });
    oste.Dialogo.Add(rotto);
    Verifica(Validatore.Controlla(loc).Any(x => x.Gravita == Gravita.Errore && x.Messaggio.Contains("non esiste più")), "il validatore segnala una risposta verso una battuta inesistente");
    oste.Dialogo.Remove(rotto);

    var rocca = Esempi.RoccaCorvina();
    var probRocca = Validatore.Controlla(rocca);
    foreach (var p in probRocca) Console.WriteLine($"       {p.Icona} {p.Messaggio}");
    Verifica(!probRocca.Any(p => p.Gravita == Gravita.Errore), "Rocca Corvina senza errori");
    var rRocca = await comp.CompilaAsync(rocca, args[2]);
    foreach (var m in rRocca.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
    Verifica(rRocca.Riuscita, "Rocca Corvina compila");
    if (rRocca.PercorsoGioco != null)
    {
        var html = EsportatoreGioco.Html(File.ReadAllBytes(rRocca.PercorsoGioco), "Le Segrete <di> Rocca", "rocca corvina.ulx");
        File.WriteAllText(Path.Combine(args[2], "rocca_corvina.html"), html);
        var m = System.Text.RegularExpressions.Regex.Match(html, "id=\"rocca_corvina.ulx\">([^<]+)</script>");
        byte[] storia = [];
        if (m.Success)
        {
            using var gz = new System.IO.Compression.GZipStream(new MemoryStream(Convert.FromBase64String(m.Groups[1].Value)), System.IO.Compression.CompressionMode.Decompress);
            using var o = new MemoryStream(); gz.CopyTo(o); storia = o.ToArray();
        }
        Verifica(storia.SequenceEqual(File.ReadAllBytes(rRocca.PercorsoGioco)), "HTML con interprete: gioco incorporato intatto");
        Verifica(!html.Contains("FORGIA-") && html.Contains("<title>Le Segrete &lt;di&gt; Rocca</title>") && html.Contains(@"\u003Cdi\u003E") && html.Contains("id=\"glulxe.wasm\""), "HTML con interprete: titolo, opzioni e Glulxe");
        Verifica(html.IndexOf("forgia-avviso") is > 0 and var pAvviso && pAvviso < html.IndexOf("jQuery v") && html.Contains("\"play_in_iframe\":1"), "HTML con interprete: si apre anche come file sui telefoni e nei riquadri");
        Verifica(html.Contains("--glkote-buffer-size: 16px") && !html.Contains("import(`data:") && !html.Contains("fetch(`data:") && html.Contains("window.forgiaGlulxe="), "HTML con interprete: niente caricamenti che Safari rifiuta");
        Verifica(EsportatoreGioco.Licenze.Contains("Parchment"), "HTML con interprete: licenze");
    }
    var codiceRocca = GeneratoreInform.Genera(rocca).Testo;
    foreach (var (pezzo, cosa) in new[] { ("Meccanismo og_statua", "enigma delle statue"), ("Fulcro og_sigillo_nero", "Sigillo Nero"), ("AbEvoca(self, mo_secondo_zombi", "evocazione di Malvo"),
                                          ("AbIncantesimo(self", "Raggio di infermità"), ("AbRitirata(self", "Passo nebbioso"), ("ProvaOggetto(self, 11, 10, 12", "raccolta delle erbe"),
                                          ("UscitaSorvegliata(self", "scheletri che sorvegliano"), ("IndizioPercezione(self, 12", "indizio in cripta"), ("grido \"Un goblin più grosso", "grido di Grisk"),
                                          ("ab_sfida", "sfida di Grisk"), ("DaIspirazione(self", "diario di Malvo"), ("if (self.enigma_risolto) return st_cripta_superiore", "scala dietro l'altare"),
                                          ("s_to [; \"Non puoi tornare", "uscita bloccata del sentiero"), ("magehand [; return ManoMagicaPremio(og_pozzo", "Mano magica nel pozzo") })
        Verifica(codiceRocca.Contains(pezzo), "Rocca Corvina: " + cosa);
    var vEnigma = Esempi.RoccaCorvina();
    vEnigma.Stanze.First(x => x.Nome.StartsWith("Navata")).Contenuto.OfType<Oggetto>().First(o => o.Tipo == TipoOggetto.Meccanismo).Ordine = 3;
    Verifica(Validatore.Controlla(vEnigma).Any(p => p.Gravita == Gravita.Errore && p.Messaggio.Contains("ordini")), "errore: ordini dei meccanismi sbagliati");
    File.WriteAllText(Path.Combine(args[2], "rocca_corvina.forgia"), FileAvventura.Serializza(rocca));
    // Un nome inesistente nel codice dell'autore: Inform lo segnala senza il nome del file e scrive comunque il gioco
    var vNome = Esempi.CriptaDelBosco(); vNome.Titolo = "nome inesistente";
    vNome.Stanze[0].CodiceAggiuntivo = "room_turn [; remove og_che_non_esiste; ]";
    var rNome = await comp.CompilaAsync(vNome, args[2]);
    Verifica(!rNome.Riuscita && rNome.Messaggi.Any(x => x.Gravita == Gravita.Errore && x.ElementoId == vNome.Stanze[0].Id), "errore del compilatore senza nome di file riconosciuto");
    // La Sesta Lama: l'avventura grande
    var sesta = Esempi.SestaLama();
    var probSesta = Validatore.Controlla(sesta);
    foreach (var p in probSesta) Console.WriteLine("   sesta lama: " + p.Icona + " " + p.Messaggio);
    Verifica(!probSesta.Any(), "La Sesta Lama: nessun errore né avviso");
    var rSesta = await comp.CompilaAsync(sesta, args[2]);
    foreach (var m in rSesta.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
    Verifica(rSesta.Riuscita, "La Sesta Lama compila");
    if (rSesta.PercorsoGioco != null) File.Copy(rSesta.PercorsoGioco, Path.Combine(args[2], "sesta_lama.ulx"), true);
    if (rSesta.PercorsoGioco != null)
    {
        // Il prologo, giocato: equipaggiamento sequestrato, dialogo che fa scoppiare lo scontro, forziere aperto con la chiave
        var partita = new InterpreteGlulx(File.ReadAllBytes(rSesta.PercorsoGioco), 1);
        partita.Comando();
        foreach (var scelta in new[] { "Aldo", "1", "3", "1" }) partita.Comando(scelta);
        Verifica(partita.Comando("inventario").Contains("Non hai niente con te"), "La Sesta Lama: si comincia senza equipaggiamento");
        Verifica(partita.Comando("infondi la spada").Contains("Solo un artefice"), "INFONDI capisce anche le parole che seguono");
        var pietra = partita.Comando("tira la pietra"); if (pietra.Contains("(sì/no)")) pietra = partita.Comando("no");   // l'Ispirazione eroica
        Verifica(pietra.Contains("chiave della cella"), "La Sesta Lama: la chiave sotto la pietra");
        partita.Comando("prendi scheggia"); partita.Comando("impugna scheggia");
        Verifica(partita.Comando("est").Contains("Corridoio delle celle"), "La Sesta Lama: la chiave apre la cella");
        partita.Comando("parla con Hobb");
        var rissa = partita.Comando("5");
        Verifica(rissa.Contains("COMBATTIMENTO"), "dialogo: l'effetto «Attacca» fa scoppiare lo scontro");
        for (int i = 0; i < 20 && !rissa.Contains("combattimento è finito"); i++) rissa = partita.Comando(rissa.Contains("sì/no") ? "no" : rissa.Contains("PASSA") ? "passa" : "attacca hobb");
        partita.Comando("perquisisci hobb");
        partita.Comando("parla con Tam");
        var uscita = partita.Comando("esamina tam");
        Verifica(uscita.Contains("Ti congedi da Tam") && uscita.Contains("gnomo"), "dialogo: un comando al posto del numero chiude la conversazione e viene eseguito");
        Verifica(partita.Comando("dai una moneta a tam").Contains("non vuole il tuo denaro"), "DAI UNA MONETA A ... si capisce");
        Verifica(partita.Comando("mangia la porta").Contains("immangiabile"), "MANGIA non prende prima la porta");
        partita.Comando("est");
        Verifica(partita.Comando("apri armadio").Contains("(con la chiave dei sequestri)"), "forziere: si apre da solo con la chiave giusta");
        Verifica(partita.Comando("prendi tutto dall'armadio").Contains("Intaschi"), "forziere: PRENDI TUTTO intasca le monete");
    }
    Verifica(sesta.Stanze.Count == 37, "La Sesta Lama: trentasette stanze");
    if (rSesta.PercorsoGioco != null)
    {
        // Le tre strade principali, dall'inizio alla fine: basta che una partita su nove vinca trovando tutti i testi attesi
        var giocoSesta = File.ReadAllBytes(rSesta.PercorsoGioco);
        foreach (var strada in new[] { "perdono", "vendetta", "treno" })
        {
            var passi = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "percorsi", $"sesta_lama_{strada}.txt")).Select(x => x.Trim()).Where(x => x != "" && !x.StartsWith('#')).ToArray();
            var esiti = (from c in new[] { 1, 3, 6 } from sm in new[] { 1, 2, 3 } select (c, seme: sm)).AsParallel().WithDegreeOfParallelism(4)
                .Select(x => new BotAvventura(giocoSesta, x.seme, x.c).Gioca(passi)).ToList();
            var vinta = esiti.Any(e => e.StartsWith("FINE") && !e.Contains("MANCA"));
            if (!vinta) foreach (var e in esiti) Console.WriteLine("       " + e);
            Verifica(vinta, $"La Sesta Lama: la strada «{strada}» si gioca fino alla fine");
        }
    }
    File.WriteAllText(Path.Combine(args[2], "la_sesta_lama.forgia"), FileAvventura.Serializza(sesta));
    // Il Mulino dei Lupi: l'avventura del tutorial del manuale
    var mulino = Esempi.MulinoDeiLupi();
    var probMulino = Validatore.Controlla(mulino);
    foreach (var p in probMulino) Console.WriteLine("   mulino: " + p.Icona + " " + p.Messaggio);
    Verifica(!probMulino.Any(), "Mulino dei Lupi: nessun errore né avviso");
    var rMulino = await comp.CompilaAsync(mulino, args[2]);
    Verifica(rMulino.Riuscita, "Mulino dei Lupi compila");
    File.WriteAllText(Path.Combine(args[2], "mulino_dei_lupi.forgia"), FileAvventura.Serializza(mulino));
    // con un quarto argomento (cartella dei modelli Lectrote veri) esporta il Mulino come app per i due sistemi
    if (args.Length >= 4 && rMulino.PercorsoGioco != null)
    {
        Console.WriteLine("App Lectrote dai modelli veri");
        foreach (var sis in new[] { SistemaApp.Windows, SistemaApp.Mac })
        {
            var mod = Path.Combine(args[3], EsportatoreLectrote.NomeFileModello(sis));
            var usc = Path.Combine(args[2], "mulino-" + sis.ToString().ToLowerInvariant() + ".zip");
            EsportatoreLectrote.Crea(sis, mod, File.ReadAllBytes(rMulino.PercorsoGioco),
                new InfoApp(mulino.Titolo, mulino.Sottotitolo, mulino.Autore), usc);
            using var z = System.IO.Compression.ZipFile.OpenRead(usc);
            Verifica(z.Entries.Count > 50 && z.Entries.Any(e => e.FullName.EndsWith("gioco/gioco.ulx") && e.Length == new FileInfo(rMulino.PercorsoGioco).Length),
                $"app {sis} del Mulino creata ({new FileInfo(usc).Length / 1048576} MB)");
        }
        // interprete di "Gioca" preparato dal modello del sistema su cui girano le verifiche
        if (InterpreteIncluso.SistemaCorrente is { } corrente)
        {
            var exe = InterpreteIncluso.Prepara(corrente, Path.Combine(args[3], EsportatoreLectrote.NomeFileModello(corrente)), Path.Combine(args[2], "dati"));
            Verifica(File.Exists(exe), "interprete incluso preparato: " + exe);
            var t0 = DateTime.UtcNow;
            Verifica(InterpreteIncluso.Prepara(corrente, Path.Combine(args[3], EsportatoreLectrote.NomeFileModello(corrente)), Path.Combine(args[2], "dati")) == exe
                     && DateTime.UtcNow - t0 < TimeSpan.FromSeconds(2), "interprete incluso: la seconda volta è già pronto");
            File.WriteAllLines(Path.Combine(args[2], "interprete.txt"), new[] { exe, rMulino.PercorsoGioco });
        }
    }
    await OggettiVerifiche.Esegui(Verifica, comp, args[1], args[2]);
    // oggetti distruttibili: piede di porco, fragile generico, importante, fragile di serie tolto
    var vRompi = FileAvventura.Deserializza(json);
    vRompi.Titolo = "Rompere";
    var radura = vRompi.Stanze.First(st => st.Id == vRompi.StanzaInizialeId);
    radura.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.PiedeDiPorco));
    radura.Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Scudo));
    var cassa = Catalogo.CreaOggetto(TipoOggetto.Forziere);
    cassa.Nome = "cassa"; cassa.Genere = Genere.Femminile; cassa.Sinonimi = "cassa"; cassa.ChiusoAChiave = true;
    cassa.Distruttibile = true; cassa.CdRompere = 12; cassa.RompereFaRumore = false;
    var vaso = Catalogo.CreaOggetto(TipoOggetto.Generico); vaso.Nome = "vaso"; vaso.Fragile = true;
    var vaso2 = Catalogo.CreaOggetto(TipoOggetto.Generico); vaso2.Nome = "anfora"; vaso2.Genere = Genere.Femminile; vaso2.Fragile = true; vaso2.Importante = true;
    var pozFerro = Catalogo.CreaOggetto(TipoOggetto.Pozione); pozFerro.Nome = "pozione in fiasca di ferro"; pozFerro.Fragile = false;
    var pozVetro = Catalogo.CreaOggetto(TipoOggetto.Pozione); pozVetro.Nome = "pozione blu"; pozVetro.TestoFrantumi = "La fiala blu si spacca e il liquido evapora.";
    foreach (var x in new[] { vaso, vaso2, pozFerro, pozVetro }) cassa.Contenuto.Add(x);
    radura.Contenuto.Add(cassa);
    var codRompi = GeneratoreInform.Genera(vRompi).Testo;
    Verifica(codRompi.Contains("PiedeDiPorco") && codRompi.Contains("cd_rompere 12, rompi_tentato 0, rompi_rumore 0"), "distruttibile e piede di porco nel codice");
    Verifica(codRompi.Contains("Scudo en_") || System.Text.RegularExpressions.Regex.IsMatch(codRompi, @"^Scudo \w+", System.Text.RegularExpressions.RegexOptions.Multiline), "scudo dell'editor nel codice");
    Verifica(codRompi.Contains("frantumi 1") && codRompi.Contains("importante 1") && codRompi.Contains("frantumi 0") && codRompi.Contains("frantumi \"La fiala blu"), "fragili, importanti e frasi nel codice");
    var rRompi = await comp.CompilaAsync(vRompi, args[2]);
    Verifica(rRompi.Riuscita, "avventura con oggetti distruttibili compila");
    var vTappe = FileAvventura.Deserializza(json);
    vTappe.Titolo = "Avanzamento a tappe";
    vTappe.Avanzamento = Avanzamento.Tappe;
    Verifica(Validatore.Controlla(vTappe).Any(p => p.Messaggio.Contains("a tappe")), "avviso: tappe senza punti di salita");
    vTappe.Stanze.First(s => s.Nome == "Sala delle tombe").SaleDiLivello = LivelloStanza.QuandoSuperata;
    vTappe.TutteLeEntita().OfType<Mostro>().First(m => m.Modello == "bandit").SaleDiLivello = true;
    var codiceTappe = GeneratoreInform.Genera(vTappe).Testo;
    Verifica(codiceTappe.Contains("Constant AVANZAMENTO = 1;") && codiceTappe.Contains("livello_su 2") && codiceTappe.Contains("livello_su 1"), "tappe nel codice");
    Verifica((await comp.CompilaAsync(vTappe, args[2])).Riuscita, "avventura a tappe compila");
    var vSoglie = FileAvventura.Deserializza(json);
    vSoglie.Traguardi3 = 1;
    Verifica(Validatore.Controlla(vSoglie).Any(p => p.Gravita == Gravita.Errore && p.Messaggio.Contains("soglie")), "errore: soglie non crescenti");
    var vLivello = FileAvventura.Deserializza(json);
    vLivello.Titolo = "Livello sei";
    vLivello.LivelloIniziale = 6;
    Verifica(GeneratoreInform.Genera(vLivello).Testo.Contains("Constant LIVELLO_INIZIALE = 6;"), "livello iniziale nel codice");
    Verifica((await comp.CompilaAsync(vLivello, args[2])).Riuscita, "avventura con eroe di 6° livello compila");
    var vTrappola = FileAvventura.Deserializza(json);
    var grata = Catalogo.CreaTrappola(); grata.Descrizione = "Una grata lucida.";
    vTrappola.Stanze[0].Contenuto.Add(grata);
    Verifica(GeneratoreInform.Genera(vTrappola).Testo.Contains("testo_esame \"Una grata lucida.\""), "descrizione della trappola nel codice");
}

Console.WriteLine("Operazioni dell'editor (sposta, collega, gioca da una stanza, ricerca)");
{
    var aE = new Avventura { Titolo = "Prova operazioni" };
    var sA = new Stanza { Nome = "Atrio", X = 0, Y = 0 };
    var sB = new Stanza { Nome = "Cortile", X = 300, Y = 0 };
    aE.Stanze.Add(sA); aE.Stanze.Add(sB); aE.StanzaInizialeId = sA.Id;
    var docE = new Forgia.Core.Editor.Documento(aE);
    var opE = new Forgia.Core.Editor.Operazioni(docE);
    var pozE = Catalogo.CreaOggetto(TipoOggetto.Pozione);
    opE.Aggiungi(sA, pozE);
    opE.Sposta(pozE, sB);
    Verifica(sB.Contenuto.Contains(pozE) && !sA.Contenuto.Contains(pozE), "Sposta: l'oggetto passa nell'altra stanza");
    docE.Annulla();
    Verifica(docE.Avventura.Stanze[0].Contenuto.Count == 1 && docE.Avventura.Stanze[1].Contenuto.Count == 0, "Sposta si annulla");
    aE = docE.Avventura; sA = aE.Stanze[0]; sB = aE.Stanze[1];
    var dirsE = opE.DirezioniPerCollegare(sA, sB);
    Verifica(dirsE.Select(d => d.Direzione).SequenceEqual(DirezioniUtil.Tutte) && dirsE.All(d => d.Libera) && dirsE.Single(d => d.Suggerita).Direzione == Direzione.Est,
        "direzioni per collegare: ordine fisso, tutte libere, est suggerita");
    opE.Collega(sA, sB, Direzione.Su);
    Verifica(aE.Collegamenti.Single().Direzione == Direzione.Su && opE.Collegate(sA, sB), "collega con la direzione scelta");
    dirsE = opE.DirezioniPerCollegare(sA, sB);
    Verifica(dirsE.Select(d => d.Direzione).SequenceEqual(DirezioniUtil.Tutte) && dirsE.Single(d => !d.Libera).Direzione == Direzione.Su,
        "la direzione usata resta al suo posto ma non è più libera");
    var copiaE = Forgia.Core.Editor.Operazioni.CopiaDaStanza(aE, sB);
    Verifica(copiaE.StanzaInizialeId == sB.Id && aE.StanzaInizialeId == sA.Id, "gioca da una stanza: copia che parte lì, originale intatto");
    Verifica(GeneratoreInform.Genera(copiaE).Testo.Contains("location = " ), "la copia si genera");
    Verifica(Forgia.Core.Editor.Operazioni.Corrisponde("Pozione di guarigione", "GUARIG") && Forgia.Core.Editor.Operazioni.Corrisponde("Città perduta", "citta per")
             && !Forgia.Core.Editor.Operazioni.Corrisponde("Spada lunga", "ascia"), "ricerca: maiuscole, accenti e più parole");
}

Console.WriteLine("Evocazione di più mostri");
{
    // il formato vecchio (un solo EvocaId) si legge ancora
    var vecchia = Esempi.RoccaCorvina();
    var malvo = vecchia.TutteLeEntita().OfType<Mostro>().First(m => m.EvocaIds.Count > 0);
    var jsonV = FileAvventura.Serializza(vecchia);
    Verifica(jsonV.Contains("\"EvocaIds\"") && !jsonV.Contains("\"EvocaId\""), "evocazione: si salva come elenco");
    var jsonVecchio = System.Text.RegularExpressions.Regex.Replace(jsonV, "\"EvocaIds\": \\[\\s*\"" + malvo.EvocaIds[0] + "\"\\s*\\]", "\"EvocaId\": \"" + malvo.EvocaIds[0] + "\"");
    var riletta = FileAvventura.Deserializza(jsonVecchio);
    Verifica(jsonVecchio.Contains("\"EvocaId\"") && riletta.TutteLeEntita().OfType<Mostro>().Single(m => m.Id == malvo.Id).EvocaIds.SequenceEqual(malvo.EvocaIds),
             "evocazione: un file con «EvocaId» (fino alla 0.28.1) si carica");

    // un negromante che rialza tre scheletri, tutti insieme
    var aN = Esempi.NuovaVuota(); aN.Titolo = "Prova evocazione";
    var cripta = aN.Stanze[0];
    var negro = new Mostro { Nome = "negromante", Sinonimi = "negromante", PuntiFerita = 80, ClasseArmatura = 10, BonusAttacco = 0, DanniN = 1, DanniD = 2, BonusDanni = 0,
                             GradoSfida = 2, Distanza = 5, EvocaTesto = "alza il bastone: dalle tombe si rialzano tre scheletri!" };
    cripta.Contenuto.Add(negro);
    var scheletri = Enumerable.Range(0, 3).Select(_ => { var x = Catalogo.CreaMostro("skeleton"); x.InRiserva = true; return x; }).ToList();
    var altrove = new Stanza { Nome = "Ossario" }; aN.Stanze.Add(altrove);
    cripta.Contenuto.Add(scheletri[0]); cripta.Contenuto.Add(scheletri[1]); altrove.Contenuto.Add(scheletri[2]);
    aN.Collegamenti.Add(new Collegamento { DaStanzaId = cripta.Id, AStanzaId = altrove.Id, Direzione = Direzione.Nord });
    aN.Vittoria.BersaglioId = altrove.Id;
    Verifica(Validatore.Controlla(aN).Count(p => p.Messaggio.Contains("nessun mostro lo evoca")) == 3, "evocazione: avviso per i mostri in riserva che nessuno evoca");
    negro.EvocaIds = scheletri.Select(x => x.Id).ToList();
    Verifica(!Validatore.Controlla(aN).Any(p => p.Messaggio.Contains("evoca")), "evocazione: tre scheletri in riserva, nessun avviso");
    Verifica(Forgia.Core.Editor.Riferimenti.Di(aN, scheletri[2]).Any(r => r.Elemento == negro && r.Descrizione.Contains("evoca")), "evocazione: «Usato da» trova chi evoca");
    var sfN = Forgia.Core.Editor.SfidaStanza.Di(cripta, aN)!;
    Verifica(sfN.Creature.Count == 4 && sfN.Pe == 450 + 3 * 50 && Forgia.Core.Editor.SfidaStanza.Di(altrove, aN) == null,
             "evocazione: il GS conta gli evocati nella stanza di chi li evoca, ovunque siano");
    var codN = GeneratoreInform.Genera(aN).Testo;
    Verifica(System.Text.RegularExpressions.Regex.Matches(codN, "AddToInitiative\\(mo_scheletro").Count == 3, "evocazione: il codice fa entrare i tre scheletri");
    var rN = await new CompilatoreInform(args[0], args[1]).CompilaAsync(aN, args[2]);
    if (!rN.Riuscita)
    {
        foreach (var m in rN.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
        foreach (var pr in rN.Problemi.Where(pr => pr.Gravita == Gravita.Errore)) Console.WriteLine($"       {pr.Messaggio}");
    }
    Verifica(rN.Riuscita, "evocazione di tre scheletri: compila");
    if (rN.Riuscita)
    {
        var gN = new InterpreteGlulx(File.ReadAllBytes(rN.PercorsoGioco!), 1);
        gN.Comando();
        var tuttoN = "";
        foreach (var scelta in new[] { "Aldo", "1", "1", "1" }) tuttoN += gN.Comando(scelta);
        for (int i = 0; i < 4 && !tuttoN.Contains("tre scheletri"); i++) { tuttoN += gN.Comando("attacca negromante"); tuttoN += gN.Comando("passa"); }
        var dopo = gN.Comando("guarda");
        Verifica(tuttoN.Contains("dalle tombe si rialzano tre scheletri") && System.Text.RegularExpressions.Regex.Matches(dopo, "scheletro.{0,5} è qui").Count == 3,
                 "evocazione: il negromante rialza gli scheletri in partita" + (tuttoN.Contains("tre scheletri") ? "" : "  (ho avuto: " + tuttoN[^Math.Min(400, tuttoN.Length)..].Replace("\n", " / ") + ")"));
    }
}

Console.WriteLine("Copie multiple, serrature, posti in iniziativa");
{
    var aC = Esempi.NuovaVuota(); aC.Titolo = "Prova copie";
    var sala = aC.Stanze[0];
    var capo = Catalogo.CreaMostro("bugbear_warrior"); var ossa = Catalogo.CreaMostro("skeleton"); ossa.InRiserva = true;
    sala.Contenuto.Add(capo); sala.Contenuto.Add(ossa);
    var docC = new Forgia.Core.Editor.Documento(aC); var opC = new Forgia.Core.Editor.Operazioni(docC);
    var copie = opC.Duplica(capo, 3);
    Verifica(copie.Count == 3 && sala.Contenuto.Count == 5 && copie.Select(x => x.Id).Append(capo.Id).Distinct().Count() == 4, "copie: tre copie con identificatori propri");
    docC.Annulla();
    Verifica(docC.Avventura.Stanze[0].Contenuto.Count == 2, "copie: si annullano in un colpo solo");
    aC = docC.Avventura; sala = aC.Stanze[0]; capo = (Mostro)sala.Contenuto[0]; ossa = (Mostro)sala.Contenuto[1];
    opC.AggiungiEvocati(capo, ossa, 4);
    Verifica(capo.EvocaIds.Count == 5 && sala.Contenuto.OfType<Mostro>().Count(x => x.InRiserva) == 5 && docC.Selezione == capo, "copie: quattro scheletri in più, in riserva ed evocati");

    // iniziativa: 14 ostili nella stessa stanza (prima ne entravano 11 e si scriveva fuori dall'elenco)
    aC.Titolo = "Prova iniziativa"; capo.EvocaIds = new(); sala.Contenuto.Clear();
    for (int i = 0; i < 14; i++) sala.Contenuto.Add(new Mostro { Nome = "ratto", Sinonimi = "ratto", PuntiFerita = 30, BonusAttacco = -20, DanniN = 1, DanniD = 1, BonusDanni = 0, Distanza = 1 });
    var fuori = new Stanza { Nome = "Fuori", Descrizione = "Fuori." }; aC.Stanze.Add(fuori);
    aC.Collegamenti.Add(new Collegamento { DaStanzaId = sala.Id, AStanzaId = fuori.Id, Direzione = Direzione.Nord });
    aC.Vittoria.Tipo = TipoVittoria.RaggiungereStanza; aC.Vittoria.BersaglioId = fuori.Id;
    Verifica(!Validatore.Controlla(aC).Any(p => p.Messaggio.Contains("ordine di iniziativa")), "iniziativa: 14 creature ci stanno");
    var rC = await new CompilatoreInform(args[0], args[1]).CompilaAsync(aC, args[2]);
    Verifica(rC.Riuscita, "iniziativa: compila");
    if (rC.Riuscita)
    {
        var gC = new InterpreteGlulx(File.ReadAllBytes(rC.PercorsoGioco!), 1);
        var tC = gC.Comando(); foreach (var x in new[] { "Aldo", "1", "1", "1" }) tC += gC.Comando(x);
        tC = gC.Comando("passa");   // il combattimento comincia alla fine del primo turno
        var ordine = System.Text.RegularExpressions.Regex.Match(tC, "Ordine: ([^\\r\\n]*)").Value;
        Verifica(ordine.Split(',').Length == 15 && ordine.Contains("TU"), $"iniziativa: tutti e 15 nell'ordine ({ordine.Split(',').Length})");
        Verifica(Enumerable.Range(1, 14).All(n => tC.Contains($"ratto ({n})")), "iniziativa: agiscono tutti e 14");
    }
    for (int i = 0; i < 20; i++) sala.Contenuto.Add(Catalogo.CreaMostro("skeleton"));
    Verifica(Validatore.Controlla(aC).Any(p => p.Messaggio.Contains("ordine di iniziativa")), "iniziativa: avviso oltre i 31 posti");

    // serrature: la chiave dietro la sua porta
    bool Chiave(Avventura a) => Validatore.Controlla(a).Any(p => p.Gravita == Gravita.Avviso && p.Messaggio.Contains("non si può raggiungere senza"));
    var aS = Esempi.NuovaVuota(); var sg1 = aS.Stanze[0]; var sg2 = new Stanza { Nome = "Cella" }; var sg3 = new Stanza { Nome = "Torre" }; aS.Stanze.Add(sg2); aS.Stanze.Add(sg3);
    var ch = Catalogo.CreaOggetto(TipoOggetto.Chiave); sg2.Contenuto.Add(ch);
    aS.Collegamenti.Add(new Collegamento { DaStanzaId = sg1.Id, AStanzaId = sg2.Id, Direzione = Direzione.Nord, Porta = new Porta { ChiusaAChiave = true, ChiaveId = ch.Id } });
    Verifica(Chiave(aS), "serrature: chiave dietro la sua porta (quinta edizione), avviso");
    aS.Collegamenti.Add(new Collegamento { DaStanzaId = sg1.Id, AStanzaId = sg3.Id, Direzione = Direzione.Est });
    aS.Collegamenti.Add(new Collegamento { DaStanzaId = sg3.Id, AStanzaId = sg2.Id, Direzione = Direzione.NordOvest });
    Verifica(!Chiave(aS), "serrature: c'è un'altra strada, nessun avviso");

    // classica: due chiavi che si bloccano a vicenda, poi una reazione che ne fa comparire una
    var aK = new Avventura { Tipo = TipoAvventura.Classica, Titolo = "Prova serrature" };
    var k0 = new Stanza { Nome = "Atrio" }; var kA = new Stanza { Nome = "Ala A" }; var kB = new Stanza { Nome = "Ala B" };
    aK.Stanze.Add(k0); aK.Stanze.Add(kA); aK.Stanze.Add(kB); aK.StanzaInizialeId = k0.Id;
    var chA = new Cosa { Nome = "chiave rossa" }; var chB = new Cosa { Nome = "chiave blu" }; kB.Contenuto.Add(chA); kA.Contenuto.Add(chB);
    aK.Collegamenti.Add(new Collegamento { DaStanzaId = k0.Id, AStanzaId = kA.Id, Direzione = Direzione.Est, Porta = new Porta { Nome = "porta rossa", ChiusaAChiave = true, ChiaveId = chA.Id } });
    aK.Collegamenti.Add(new Collegamento { DaStanzaId = k0.Id, AStanzaId = kB.Id, Direzione = Direzione.Ovest, Porta = new Porta { Nome = "porta blu", ChiusaAChiave = true, ChiaveId = chB.Id } });
    Verifica(Validatore.Controlla(aK).Count(p => p.Messaggio.Contains("resterebbe bloccato")) == 2, "serrature: due chiavi che si bloccano a vicenda (classica)");
    chA.Assente = true;
    k0.Reazioni.Add(new Reazione { Azione = AzioneReazione.Pregare, Testo = "Cade una chiave.", FaApparireId = chA.Id });
    Verifica(!Chiave(aK), "serrature: una reazione dà la chiave, nessun avviso");
    var passaggio = new Collegamento { DaStanzaId = k0.Id, AStanzaId = kA.Id, Direzione = Direzione.Nord, Bloccata = true };
    var sK2 = new Stanza { Nome = "Cripta" }; aK.Stanze.Add(sK2); passaggio.AStanzaId = sK2.Id; aK.Collegamenti.Add(passaggio);
    var leva = new Cosa { Nome = "leva" }; sK2.Contenuto.Add(leva); leva.Reazioni.Add(new Reazione { Azione = AzioneReazione.Tirare, Testo = "Clac.", ApreUscitaId = passaggio.Id });
    Verifica(Validatore.Controlla(aK).Any(p => p.Messaggio.Contains("la apre una reazione a cui manca qualcosa")), "serrature: la leva sta oltre il passaggio che apre");
}

Console.WriteLine("Grado sfida della stanza (Guida del DM 2024)");
{
    var sS = new Stanza { Nome = "Covo" };
    Verifica(Forgia.Core.Editor.SfidaStanza.Di(sS) == null, "sfida: stanza senza creature, nessun distintivo");
    sS.Contenuto.Add(Catalogo.CreaPersonaggio());
    var pacifico = Catalogo.CreaMostro("goblin_warrior"); pacifico.Comportamento = Comportamento.Pacifico; sS.Contenuto.Add(pacifico);
    Verifica(Forgia.Core.Editor.SfidaStanza.Di(sS) == null, "sfida: personaggi e creature pacifiche non contano");
    sS.Contenuto.Add(Catalogo.CreaMostro("goblin_warrior")); sS.Contenuto.Add(Catalogo.CreaMostro("goblin_warrior"));
    var sf = Forgia.Core.Editor.SfidaStanza.Di(sS)!;
    Verifica(sf.Creature.Count == 2 && sf.Pe == 100 && sf.Distintivo == "⚔ GS 1/2", "sfida: due goblin guerrieri (GS 1/4) valgono 100 PE, GS 1/2");
    Verifica(sf.DifficoltaPer(1) == Forgia.Core.Editor.DifficoltaScontro.Difficile && sf.DifficoltaPer(2) == Forgia.Core.Editor.DifficoltaScontro.Facile,
             "sfida: 100 PE sono difficili al 1° livello, facili al 2°");
    var sB = new Stanza { Nome = "Tana" }; sB.Contenuto.Add(Catalogo.CreaMostro("bugbear_warrior"));
    var sfB = Forgia.Core.Editor.SfidaStanza.Di(sB)!;
    Verifica(sfB.Pe == 200 && sfB.DifficoltaPer(1) == Forgia.Core.Editor.DifficoltaScontro.OltreDifficile
             && sfB.DifficoltaPer(2) == Forgia.Core.Editor.DifficoltaScontro.Difficile && sfB.DifficoltaPer(3) == Forgia.Core.Editor.DifficoltaScontro.Media,
             "sfida: bugbear guerriero (esempio 1 della Guida del DM, 200 PE)");
    var sK = new Stanza { Nome = "Ossario" };
    for (int i = 0; i < 6; i++) sK.Contenuto.Add(Catalogo.CreaMostro("skeleton"));
    var evocato = Catalogo.CreaMostro("ogre"); evocato.InRiserva = true; sK.Contenuto.Add(evocato);
    var sfK = Forgia.Core.Editor.SfidaStanza.Di(sK)!;
    Verifica(sfK.Pe == 6 * 50 + 450 && sfK.Distintivo == "⚔ GS 3" && sfK.Dettaglio(1).Contains("6 × scheletro") && sfK.Dettaglio(1).Contains("(evocato)")
             && sfK.Dettaglio(1).Contains("Più di due creature"), "sfida: sei scheletri e un ogre evocato, 750 PE, GS 3, con gli avvisi");
    var mio = new Mostro { Nome = "bestia", GradoSfida = 3 }; var sM = new Stanza(); sM.Contenuto.Add(mio);
    Verifica(Forgia.Core.Editor.SfidaStanza.Di(sM)!.Pe == 700, "sfida: creatura senza modello, GS dal campo (3 = 700 PE)");
}

Console.WriteLine("Usato da, cerca e sostituisci, copia di recupero, recenti");
{
    // «Usato da»: la chiave della porta e l'obiettivo della vittoria
    var aR = new Avventura { Titolo = "Prova riferimenti" };
    var sR1 = new Stanza { Nome = "Cella", Descrizione = "La cella di Malvo. MALVO dorme." };
    var sR2 = new Stanza { Nome = "Corridoio" };
    aR.Stanze.Add(sR1); aR.Stanze.Add(sR2); aR.StanzaInizialeId = sR1.Id;
    var chiaveR = Catalogo.CreaOggetto(TipoOggetto.Chiave); chiaveR.Nome = "chiave di Malvo";
    sR1.Contenuto.Add(chiaveR);
    aR.Collegamenti.Add(new Collegamento { DaStanzaId = sR1.Id, AStanzaId = sR2.Id, Direzione = Direzione.Nord, Porta = new Porta { ChiusaAChiave = true, ChiaveId = chiaveR.Id } });
    aR.Vittoria.BersaglioId = chiaveR.Id;
    var rifR = Forgia.Core.Editor.Riferimenti.Di(aR, chiaveR);
    Verifica(rifR.Count == 2 && rifR.Any(r => r.Elemento is Collegamento && r.Descrizione.Contains("chiave")) && rifR.Any(r => r.Elemento == null && r.Descrizione.Contains("vincere")),
             "usato da: la chiave è richiamata dalla porta e dalla vittoria");
    Verifica(Forgia.Core.Editor.Riferimenti.Di(aR, sR1).Any(r => r.Descrizione == "stanza iniziale") && Forgia.Core.Editor.Riferimenti.Di(aR, sR2).Count == 0,
             "usato da: la stanza iniziale sì, le uscite no");

    // Cerca e sostituisci: maiuscole come nell'originale, parola intera, codice escluso
    aR.CodiceAggiuntivo = "! Malvo";
    var trovR = Forgia.Core.Editor.CercaSostituisci.Cerca(aR, "malvo");
    Verifica(trovR.Count == 2 && trovR.Sum(o => o.Volte) == 3, "cerca: trova nome e descrizione, non il codice Inform");
    Verifica(Forgia.Core.Editor.CercaSostituisci.Cerca(aR, "malv", parolaIntera: true).Count == 0 && Forgia.Core.Editor.CercaSostituisci.Cerca(aR, "malvo", maiuscole: true).Count == 0,
             "cerca: parola intera e maiuscole");
    var docR = new Forgia.Core.Editor.Documento(aR);
    int fatteR = 0;
    docR.Modifica(() => fatteR = Forgia.Core.Editor.CercaSostituisci.Sostituisci(trovR, "malvo", "tharn"));
    Verifica(fatteR == 3 && sR1.Descrizione == "La cella di Tharn. THARN dorme." && chiaveR.Nome == "chiave di Tharn" && aR.CodiceAggiuntivo == "! Malvo",
             "sostituisci: «Tharn», «THARN», codice intatto");
    docR.Annulla();
    Verifica(docR.Avventura.Stanze[0].Descrizione.Contains("Malvo"), "sostituisci si annulla");

    // Copia di recupero: scritta solo se modificata, ritrovata se il processo non c'è più, cancellata al salvataggio
    var cartR = Path.Combine(Path.GetFullPath(args[2]), "recupero");
    if (Directory.Exists(cartR)) Directory.Delete(cartR, true);
    var recR = new Forgia.Core.Editor.Recupero(cartR);
    var docR2 = new Forgia.Core.Editor.Documento(aR);
    Verifica(!recR.Aggiorna(docR2), "recupero: niente copia senza modifiche");
    docR2.Modifica(() => sR2.Nome = "Corridoio buio");
    Verifica(recR.Aggiorna(docR2) && !recR.Aggiorna(docR2), "recupero: copia scritta una volta per modifica");
    Verifica(Forgia.Core.Editor.Recupero.Rimaste(cartR).Count == 0, "recupero: la copia di un Forgia aperto non è «rimasta»");
    var datiR = Directory.GetFiles(cartR, "*.json").Single();
    File.WriteAllText(datiR, File.ReadAllText(datiR).Replace($"\"Processo\":{Environment.ProcessId}", "\"Processo\":999999"));
    var rimR = Forgia.Core.Editor.Recupero.Rimaste(cartR);
    Verifica(rimR.Count == 1 && rimR[0].Titolo == "Prova riferimenti" && rimR[0].Carica().Stanze[1].Nome == "Corridoio buio", "recupero: la copia rimasta si ricarica");
    rimR[0].Cancella();
    docR2.Modifica(() => sR2.Nome = "Corridoio");
    recR.Aggiorna(docR2);
    docR2.Salva(Path.Combine(cartR, "salvata.forgia"));
    recR.Aggiorna(docR2);
    Verifica(Directory.GetFiles(cartR, "recupero-*").Length == 0, "recupero: dopo il salvataggio la copia sparisce");

    var recentiR = new List<string> { Path.GetFullPath("b.forgia"), Path.GetFullPath("a.forgia") };
    Forgia.Core.Editor.Recenti.Aggiungi(recentiR, "a.forgia");
    Verifica(recentiR.Count == 2 && recentiR[0] == Path.GetFullPath("a.forgia"), "recenti: in cima, senza doppioni");
}

Console.WriteLine("Forgia Lingua (tests/lingua/prova_lingua.inf)");
{
    // Il gioco di prova della lingua, compilato con la libreria 6.12 e Forgia Lingua soltanto (senza motore D&D)
    var motore = Path.GetFullPath(args[1]);
    var inf = Path.Combine(Path.GetDirectoryName(motore)!, "tests", "lingua", "prova_lingua.inf");
    var dir = Path.Combine(Path.GetFullPath(args[2]), "lingua");
    Directory.CreateDirectory(dir);
    foreach (var sotto in new[] { "inform612", "forgialingua" })
        foreach (var h in Directory.GetFiles(Path.Combine(motore, sotto), "*.h")) File.Copy(h, Path.Combine(dir, Path.GetFileName(h)), true);
    File.Copy(inf, Path.Combine(dir, "prova_lingua.inf"), true);
    var psi = new System.Diagnostics.ProcessStartInfo(Path.GetFullPath(args[0])) { WorkingDirectory = dir, RedirectStandardOutput = true, UseShellExecute = false };
    foreach (var a in new[] { "-G", "-Cu", "$DICT_WORD_SIZE=12", "+language_name=forgialingua", "+include_path=./", "prova_lingua.inf", "prova_lingua.ulx" }) psi.ArgumentList.Add(a);
    using (var p = System.Diagnostics.Process.Start(psi)!)
    {
        var uscita = p.StandardOutput.ReadToEnd(); p.WaitForExit();
        var errori = uscita.Contains("Error") || uscita.Contains("Warning");
        if (errori) Console.WriteLine(uscita);
        Verifica(!errori && File.Exists(Path.Combine(dir, "prova_lingua.ulx")), "la prova di lingua compila senza errori né avvisi");
    }
    if (File.Exists(Path.Combine(dir, "prova_lingua.ulx")))
    {
        var g = new InterpreteGlulx(File.ReadAllBytes(Path.Combine(dir, "prova_lingua.ulx")), 1);
        Verifica(g.Comando().Contains("uno zaino (vuoto), delle monete, degli elmi, dei dardi, uno iodio, un hotel di carta"), "articoli indeterminativi: uno zaino, degli elmi, uno iodio, un hotel");
        foreach (var (cmd, atteso) in new[]
        {
            ("nomina ascia", "Il: l'ascia. Un: un'ascia. Di: dell'ascia. A: all'ascia."),
            ("nomina gnomo", "Il: lo gnomo di pietra. Un: uno gnomo di pietra. Di: dello gnomo di pietra."),
            ("nomina iodio", "Il: lo iodio."),
            ("nomina hotel", "Il: l'hotel di carta."),
            ("nomina elmi", "Il: gli elmi. Un: degli elmi. Di: degli elmi. A: agli elmi. Da: dagli elmi. In: negli elmi. Su: sugli elmi."),
            ("nomina dardi", "Il: i dardi. Un: dei dardi. Di: dei dardi. A: ai dardi."),
            ("nomina monete", "Il: le monete. Un: delle monete."),
            ("nomina zaino", "Su: sullo zaino. Dello zaino; Lo zaino."),
            ("nomina tobia", "Il: Tobia. Un: Tobia. Di: di Tobia."),
            ("nomina me", "Di: di te. A: a te."),
            ("prendi la mela", "Presa."),
            ("posala", "Posata."),
            ("prendi l'ascia", "Presa."),
            ("mettila nello zaino", "Metti l'ascia nello zaino."),
            ("guarda nello zaino", "Nello zaino c'è un'ascia."),
            ("apri il baule", "Apri il baule e trovi uno scudo."),
            ("prendi lo scudo dal baule", "Preso."),
            ("dallo a tobia", "Tobia ringrazia per lo scudo."),
            ("prendi le monete e dalle a tobia", "Prese.\nTobia ringrazia per le monete."),
            ("prendi la lanterna e accendila", "Presa.\nAccendi la lanterna."),
            ("spegnila, poi posala", "Spegni la lanterna.\nPosata."),
            ("prendi gli elmi, i dardi e lo iodio", "elmi: Presi.\ndardi: Presi.\niodio: Preso."),
            ("indossa gli elmi", "Non puoi indossarli."),
            ("sali sul tavolo", "Arrampicarti sul tavolo non servirebbe a molto."),
            ("conta ventitré", "Il numero è ventitré (23)."),
            ("conta centottanta", "Il numero è centottanta (180)."),
            ("conta milletré", "Il numero è milletré (1003)."),
            ("conta duemilacinquecento", "Il numero è duemilacinquecento (2500)."),
            ("conta 38", "Il numero è trentotto (38)."),
            ("conta 103", "Il numero è centotré (103)."),
            ("imposta il numerario a 1999", "millenovecentonovantanove (1999)"),
            ("no", "Non puoi andare da quella parte."),
            ("xyzzy", "Non conosco questo verbo."),
            ("metti l'arco nel", "In cosa vuoi mettere l'arco?"),
            ("apri", "Cosa vuoi aprire?"),
        })
        {
            var r = g.Comando(cmd).Replace("\r", "");
            Verifica(r.Contains(atteso), $"lingua: «{cmd}» → {atteso.Replace("\n", " / ")}" + (r.Contains(atteso) ? "" : $"  (ho avuto: {r.Trim().Replace("\n", " / ")})"));
        }
    }
}

Console.WriteLine("Avventure classiche");
{
    var faro = Esempi.FaroDiCapoNebbia();
    var probFaro = Validatore.Controlla(faro);
    foreach (var p in probFaro) Console.WriteLine("   faro: " + p.Icona + " " + p.Messaggio);
    Verifica(!probFaro.Any(), "Il faro di Capo Nebbia: nessun errore né avviso");
    var jsonFaro = FileAvventura.Serializza(faro);
    var faro2 = FileAvventura.Deserializza(jsonFaro);
    Verifica(faro2.Classica && FileAvventura.Serializza(faro2) == jsonFaro, "avventura classica: JSON andata e ritorno");
    Verifica(faro2.TutteLeEntita().OfType<Persona>().Single().Argomenti.Count == 3 && faro2.TutteLeEntita().OfType<Cosa>().Any(c => c.Reazioni.Count == 3), "cose, personaggi, argomenti e reazioni ricaricati");
    Verifica(!FileAvventura.Deserializza(FileAvventura.Serializza(Esempi.CriptaDelBosco())).Classica, "le avventure di prima restano con le regole della quinta edizione");
    var codFaro = GeneratoreInform.Genera(faro).Testo;
    Verifica(codFaro.Contains("Include \"forgia_classica.h\";") && !codFaro.Contains("dnd_motore.h"), "il codice classico non usa il motore D&D");
    Verifica(codFaro.Contains($"Constant MAX_SCORE = {Forgia.Core.Generazione.GeneratoreClassico.PunteggioMassimo(faro)};"), "punteggio massimo");
    Verifica(Forgia.Core.Generazione.GeneratoreClassico.PunteggioMassimo(faro) == 56, "punteggio massimo del faro: 56");
    // l'elenco dei verbi della libreria usato dal validatore è aggiornato rispetto alla grammatica
    if (args.Length >= 2)
    {
        var gram = File.ReadAllText(Path.Combine(args[1], "forgialingua", "forgialinguag.h")) + File.ReadAllText(Path.Combine(args[1], "forgia_classicag.h"));
        var parole = System.Text.RegularExpressions.Regex.Matches(gram, @"^(?:Verb|Extend)(?:\s+meta|\s+only)?((?:\s+'[^']+')+)", System.Text.RegularExpressions.RegexOptions.Multiline)
            .SelectMany(m => System.Text.RegularExpressions.Regex.Matches(m.Groups[1].Value, "'([^']+)'").Select(x => x.Groups[1].Value.Split("//")[0].Replace('^', '\''))).ToHashSet();
        var mancanti = parole.Where(w => !Forgia.Core.Validazione.VerbiLibreria.Parole.Contains(w)).ToList();
        Verifica(mancanti.Count == 0 && parole.Count > 250, "elenco dei verbi della libreria aggiornato" + (mancanti.Count == 0 ? "" : ": mancano " + string.Join(", ", mancanti)));
    }
    // il validatore delle avventure classiche
    {
        var v = Esempi.FaroDiCapoNebbia();
        var campana = v.TutteLeEntita().OfType<Cosa>().First(c => c.Reazioni.Any(r => r.Azione == AzioneReazione.Personalizzata));
        campana.Reazioni[0].Verbo = "suona, prendi";
        Verifica(Validatore.Controlla(v).Any(p => p.Gravita == Gravita.Errore && p.Messaggio.Contains("«prendi» è già un comando")), "classica: errore per un comando nuovo che esiste già");
        Verifica(!Validatore.Controlla(Esempi.FaroDiCapoNebbia()).Any(p => p.Messaggio.Contains("non è suggerito")), "classica: SUONA è suggerito nei testi del faro");
        campana.Reazioni[0].Verbo = "rintocca";
        Verifica(Validatore.Controlla(v).Any(p => p.Gravita == Gravita.Avviso && p.Messaggio.Contains("«rintocca»") && p.Messaggio.Contains("non è suggerito")),
            "classica: avviso per un comando nuovo che nessun testo suggerisce");
        var v2 = Esempi.FaroDiCapoNebbia();
        foreach (var (_, r) in Forgia.Core.Generazione.GeneratoreClassico.TutteLeReazioni(v2)) r.Fine = FineReazione.Nessuna;
        Verifica(Validatore.Controlla(v2).Any(p => p.Gravita == Gravita.Errore && p.Messaggio.Contains("nessuna reazione fa vincere")), "classica: errore se nessuna reazione fa vincere");
        var v3 = Esempi.FaroDiCapoNebbia();
        foreach (var (_, r) in Forgia.Core.Generazione.GeneratoreClassico.TutteLeReazioni(v3)) r.ApreUscitaId = null;
        Verifica(Validatore.Controlla(v3).Any(p => p.Gravita == Gravita.Avviso && p.Messaggio.Contains("non la apre nessuna reazione")), "classica: avviso per un'uscita bloccata che nessuno apre");
        var v4 = Esempi.FaroDiCapoNebbia();
        v4.Stanze[0].Contenuto.Add(Catalogo.CreaOggetto(TipoOggetto.Pozione));
        Verifica(Validatore.Controlla(v4).Any(p => p.Gravita == Gravita.Errore && p.Messaggio.Contains("appartiene alle avventure con le regole")), "classica: errore per un oggetto della quinta edizione");
        var v5 = Esempi.FaroDiCapoNebbia();
        var lettera = v5.TutteLeEntita().OfType<Cosa>().First(c => c.Nome == "lettera");
        v5.RimuoviEntita(lettera);
        Verifica(Validatore.Controlla(v5).Any(p => p.Gravita == Gravita.Errore && p.Messaggio.Contains("non esiste più")), "classica: errore per una reazione che punta a una cosa eliminata");
        var v6 = Esempi.FaroDiCapoNebbia();
        var pozzo = new Stanza { Nome = "Pozzo", X = 900, Y = 900 };
        var isola = new Stanza { Nome = "Isola", X = 900, Y = 600 };
        v6.Stanze.Add(pozzo); v6.Stanze.Add(isola);
        v6.Stanze[0].Reazioni.Add(new Reazione { Azione = AzioneReazione.Pregare, Testo = "La terra si apre.", PortaInId = pozzo.Id });
        var pv6 = Validatore.Controlla(v6);
        Verifica(!pv6.Any(p => p.Messaggio.Contains("«Pozzo» non è raggiungibile")) && pv6.Any(p => p.Messaggio.Contains("«Isola» non è raggiungibile")),
            "classica: una stanza raggiunta da una reazione non è segnalata come irraggiungibile");
    }
    // la casella strumenti classica crea ogni cosa, e un'avventura con tutte le cose compila
    var tutteLeCose = Esempi.NuovaClassica();
    tutteLeCose.Titolo = "Tutte le cose";
    foreach (var (_, _, voci) in Forgia.Core.Editor.Operazioni.CasellaStrumentiClassica())
        foreach (var (_, _, cod) in voci.Where(x => x.Codice != "stanza"))
            if (Forgia.Core.Editor.Operazioni.CreaDaCodice(cod) is { } nuova) tutteLeCose.Stanze[0].Contenuto.Add(nuova);
    Verifica(tutteLeCose.Stanze[0].Contenuto.Count == Enum.GetValues<TipoCosa>().Length + 1, "casella strumenti classica: ogni voce crea il suo elemento");
    // una cosa data al giocatore da una reazione vale i suoi punti come se l'avesse presa
    var sasso = tutteLeCose.TutteLeEntita().OfType<Cosa>().First(c => c.Tipo == TipoCosa.Oggetto);
    sasso.Assente = true; sasso.Punti = 3;
    tutteLeCose.Stanze[0].Reazioni.Add(new Reazione { Azione = AzioneReazione.Pregare, Testo = "Un sasso ti cade in mano dal cielo.", DaAlGiocatoreId = sasso.Id });
    tutteLeCose.Stanze[0].Reazioni.Add(new Reazione { Azione = AzioneReazione.Cantare, Testo = "Canti a squarciagola.", Punti = 1 });
    // ESAMINA che prosegue: prima la descrizione, poi il testo della reazione
    tutteLeCose.TutteLeEntita().OfType<Cosa>().First(c => c.Tipo == TipoCosa.Scritto).Reazioni.Add(
        new Reazione { Azione = AzioneReazione.Esaminare, Prosegue = true, Testo = "Lo rileggi con calma." });
    tutteLeCose.Vittoria.Tipo = TipoVittoria.PrendereOggetto;
    tutteLeCose.Vittoria.BersaglioId = tutteLeCose.TutteLeEntita().OfType<Cosa>().First(c => c.Tipo == TipoCosa.Chiave).Id;
    Verifica(!Validatore.Controlla(tutteLeCose).Any(p => p.Gravita == Gravita.Errore), "avventura con tutte le cose: nessun errore");
    if (args.Length >= 3)
    {
        var rt = await new CompilatoreInform(args[0], args[1]).CompilaAsync(tutteLeCose, args[2]);
        foreach (var m in rt.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
        Verifica(rt.Riuscita, "avventura con tutte le cose: compila");
        if (rt.PercorsoGioco != null)
        {
            var g = new InterpreteGlulx(File.ReadAllBytes(rt.PercorsoGioco), 1);
            g.Comando();
            foreach (var (cmd, atteso) in new[]
            {
                ("prendi la chiave", "ESCI per uscire"),
                ("uscire", "parole in maiuscolo"),
            })
            {
                var risp = g.Comando(cmd).Replace("\r", "");
                Verifica(risp.Contains(atteso), $"classica: «{cmd}» → {atteso}" + (risp.Contains(atteso) ? "" : $"  (ho avuto: {risp.Trim().Replace("\n", " / ")})"));
            }
            var ricomincia = g.Comando("ricomincia");
            Verifica(!ricomincia.Contains("parole in maiuscolo"), "fine partita: RICOMINCIA, la parola indicata, è riconosciuta");
            var g3 = new InterpreteGlulx(File.ReadAllBytes(rt.PercorsoGioco), 1);
            g3.Comando();
            var lettura = g3.Comando("leggi il biglietto");
            Verifica(lettura.IndexOf("mezzanotte") >= 0 && lettura.IndexOf("mezzanotte") < lettura.IndexOf("Lo rileggi con calma."),
                "classica: ESAMINA che prosegue scrive prima la descrizione e poi la reazione");
            var g2 = new InterpreteGlulx(File.ReadAllBytes(rt.PercorsoGioco), 1);
            g2.Comando();
            foreach (var (cmd, atteso) in new[]
            {
                ("mangia la mela", "Croccante e dolce."),
                ("bevi dalla borraccia", "Bevi"),
                ("prendi il mantello", "Preso"),
                ("indossa il mantello", "Indossi"),
                ("prendi la lanterna", "Presa"),
                ("accendi la lanterna", "Accendi"),
                ("apri la scatola", "Apri"),
                ("prendi il tavolo", "troppo pesante"),
                ("entra nell'armadio", "armadio"),
                ("parla con il viandante", "Buongiorno a te."),
                ("chiedi al viandante del tempo", "Non saprei proprio."),
                ("leggi il biglietto", "mezzanotte"),
                ("prendi l'affresco", "Fa parte della parete."),
                ("prega", "salito di tre punti"),
                ("canta", "salito di un punto."),
            })
            {
                var risp = g2.Comando(cmd).Replace("\r", "");
                Verifica(risp.Contains(atteso), $"classica: «{cmd}» → {atteso}" + (risp.Contains(atteso) ? "" : $"  (ho avuto: {risp.Trim().Replace("\n", " / ")})"));
            }
        }
    }
    Verifica(Esempi.NuovaClassica().Classica && Validatore.Controlla(Esempi.NuovaClassica()).Count(p => p.Gravita == Gravita.Errore) == 1, "nuova avventura classica: manca solo il modo di vincere");
    if (args.Length >= 3)
    {
        var comp = new CompilatoreInform(args[0], args[1]);
        var rf = await comp.CompilaAsync(faro, args[2]);
        foreach (var m in rf.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
        foreach (var p in rf.Problemi.Where(p => p.Gravita == Gravita.Errore)) Console.WriteLine($"       {p.Messaggio}");
        Verifica(rf.Riuscita && !rf.Messaggi.Any(), "Il faro di Capo Nebbia compila senza errori né avvisi");
        if (!rf.Riuscita) Console.WriteLine(rf.Output);
        File.WriteAllText(Path.Combine(args[2], "faro_di_capo_nebbia.forgia"), jsonFaro);
        if (rf.PercorsoGioco != null)
        {
            var g = new InterpreteGlulx(File.ReadAllBytes(rf.PercorsoGioco), 1);
            var inizio = g.Comando();
            Verifica(inizio.Contains("Scogliera") && inizio.Contains("sirena di un peschereccio") && inizio.Contains("Uscite: nord (portone del faro)."), "classica: inizio, primo ingresso e uscite");
            foreach (var (cmd, atteso) in new[]
            {
                ("nord", "Il portone del faro è chiuso a chiave."),
                ("ascolta", "gabbiani"),
                ("esamina gli scogli", "schiuma bianca"),
                ("apri la cassetta", "lettera"),
                ("prendi la lettera", "Presa"),
                ("esamina la cassetta delle lettere", "latta rossa"),
                ("punti", "5 punti"),
                ("guarda sotto lo zerbino", "chiave d'ottone"),
                ("prendi lo zerbino", "inchiodato"),
                ("prendi la chiave", "Presa"),
                ("usa la chiave", "Apri"),
                ("esamina il portone", "serratura d'ottone. È aperto."),
                ("nord", "Ingresso del faro"),
                ("dai la marmellata al vecchio", "Non vedi nulla del genere"),
                ("siediti", "niente su cui metterti comodo"),
                ("su", "cancelletto"),
                ("parla con ettore", "Una lettera, per me?"),
                ("segui ettore", "è qui con te"),
                ("usa ettore", "Come vuoi usare"),
                ("chiedi a ettore del faro", "finito il petrolio"),
                ("chiedi a ettore della cantina", "Portati la lampada"),
                ("chiedi a ettore della marmellata", "Di questo non so niente"),
                ("usa la lettera", "diventerò nonno"),
                ("inventario", "fiammiferi"),
                ("prendi la lampada", "Presa"),
                ("giù", "buio"),
                ("su", "Ingresso del faro"),
                ("usa la lampada", "Accendi"),
                ("giù", "Cantina"),
                ("prendi la tanica", "Presa"),
                ("su", "Ingresso del faro"),
                ("su", "Sala della lanterna"),
                ("accendi la lanterna", "prima il serbatoio"),
                ("prendi la lanterna", "non è certo qualcosa da portarsi dietro"),
                ("usa la campana", "DONG"),
                ("metti la tanica nella lanterna", "Versi il petrolio"),   // METTI vale come la reazione «usarci sopra»
            })
            {
                var risp = g.Comando(cmd).Replace("\r", "");
                Verifica(risp.Contains(atteso), $"classica: «{cmd}» → {atteso}" + (risp.Contains(atteso) ? "" : $"  (ho avuto: {risp.Trim().Replace("\n", " / ")})"));
            }
            var fine = g.Comando("accendi la lanterna");
            Verifica(fine.Contains("fascio bianchissimo") && fine.Contains("Ettore ti stringe la mano") && fine.Contains("Hai vinto") && fine.Contains("56 punti su 56"),
                "classica: la lanterna accesa fa vincere, con l'epilogo e tutti i punti" + (fine.Contains("Hai vinto") ? "" : "  (ho avuto: " + fine.Trim().Replace("\n", " / ") + ")"));
            // la morte: saltare dalla scogliera
            var g2 = new InterpreteGlulx(File.ReadAllBytes(rf.PercorsoGioco), 1);
            g2.Comando();
            var salto = g2.Comando("salta");
            Verifica(salto.Contains("il mare ti accoglie") && salto.Contains("Sei mort"), "classica: una reazione può far morire");
        }
    }

    // L'orologio di Valdombra: l'avventura classica del tutorial, giocata fino ai due finali
    var valdombra = Esempi.OrologioDiValdombra();
    var probV = Validatore.Controlla(valdombra);
    foreach (var p in probV) Console.WriteLine("   valdombra: " + p.Icona + " " + p.Messaggio);
    Verifica(!probV.Any(), "L'orologio di Valdombra: nessun errore né avviso");
    if (args.Length >= 3)
    {
        File.WriteAllText(Path.Combine(args[2], "orologio_di_valdombra.forgia"), FileAvventura.Serializza(valdombra));
        var rv = await new CompilatoreInform(args[0], args[1]).CompilaAsync(valdombra, args[2]);
        foreach (var m in rv.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
        Verifica(rv.Riuscita && !rv.Messaggi.Any(), "L'orologio di Valdombra compila senza errori né avvisi");
        if (rv.PercorsoGioco != null)
        {
            int max = Forgia.Core.Generazione.GeneratoreClassico.PunteggioMassimo(valdombra);
            var percorso = new (string, string)[]
            {
                ("parla con marta", "sempre mezzanotte"),
                ("chiedi a marta dell'orologio", "l'allodola è l'alba"),
                ("chiedi a marta della cassa", "strada più corta"),
                ("prendi la lanterna", "Presa"),
                ("accendi la lanterna", "Accendi"),
                ("siediti sulla panca", "panca"),
                ("ovest", "Dal bosco, oltre i tetti"),
                ("ascolta", "Nessun ticchettio"),
                ("esamina il pozzo", "qualcosa luccica"),
                ("sudovest", "Senza il sole"),
                ("nord", "chiuso a chiave"),
                ("nordovest", "Stalla"),
                ("prendi la corda", "Presa"),
                ("prendi il mantello", "Preso"),
                ("indossa il mantello", "fa un po' meno paura"),
                ("cerca nel fieno", "sportello di legno"),
                ("sudest", "Piazza"),
                ("usa la corda sul pozzo", "risale vuota"),
                ("sud", "Fucina"),
                ("esamina gli attrezzi", "gancio di ferro"),
                ("prendi il gancio", "Preso"),
                ("prendi l'oliera", "Presa"),
                ("prendi l'incudine", "Pesa quanto un mulo"),
                ("lega il gancio alla corda", "rampino"),
                ("nord", "Piazza"),
                ("metti la corda nel pozzo", "il bilanciere"),
                ("prendi il medaglione", "Preso"),
                ("ovest", "Bottega di Iride"),
                ("esamina la tazza", "non l'ha mai bevuto"),
                ("guarda sotto il banco", "c'è una lettera"),
                ("prendi la lettera", "Presa"),
                ("apri la teca", "chiusa a chiave"),
                ("apri l'orologio da tasca", "chiavetta"),
                ("prendi la chiavetta", "Presa"),
                ("apri la teca con la chiavetta", "Apri"),
                ("guarda nella teca", "diario"),
                ("prendi il diario", "Preso"),
                ("leggi il diario", "se l'alba arrivasse prima del rintocco..."),
                ("entra nell'orologio a cassa", "fino alla stalla"),
                ("sudest", "Piazza"),
                ("sudest", "Forno di Bruno"),
                ("annusa", "fiorellini"),
                ("parla con bruno", "Le torri crollano"),
                ("chiedi a bruno del patto", "Ero malato"),
                ("mostra il diario a bruno", "Lo so che cosa c'è scritto"),
                ("dai la lettera a bruno", "La chiave della torre"),
                ("nordovest", "Piazza"),
                ("apri il portone con la chiave della torre", "Apri"),
                ("nord", "Base della torre"),
                ("su", "Sala degli ingranaggi"),
                ("su", "Una ruota dentata ferma"),
                ("metti il bilanciere sul perno", "prima bisognerebbe oliarli"),
                ("olia gli ingranaggi", "gira senza un lamento"),
                ("usa il bilanciere sul perno", "Tic. Tac."),
                ("su", "Dietro il quadrante"),
                ("parla con iride", "Non farlo ripartire"),
                ("chiedi a iride del patto", "Signore delle Ore"),
                ("chiedi a iride dell'alba", "sposti la lancetta"),
                ("mostra il medaglione a iride", "Ti porge la lancetta"),
                ("usa la lancetta", "Su quale figura"),
            };
            InterpreteGlulx Gioca(string nome)
            {
                var g = new InterpreteGlulx(File.ReadAllBytes(rv.PercorsoGioco), 1);
                Verifica(g.Comando().Contains("Locanda del Pendolo"), $"valdombra ({nome}): si parte dalla locanda");
                foreach (var (cmd, atteso) in percorso)
                {
                    var risp = g.Comando(cmd).Replace("\r", "");
                    if (!risp.Contains(atteso))
                        Verifica(false, $"valdombra ({nome}): «{cmd}» → {atteso}  (ho avuto: {risp.Trim().Replace("\n", " / ")})");
                }
                return g;
            }
            var migliore = Gioca("alba").Comando("metti la lancetta sull'allodola");
            Verifica(migliore.Contains("scaduto all'alba") && migliore.Contains("ricominciato a contare") && migliore.Contains("Hai vinto")
                     && migliore.Contains($"{max} punti su {max}"),
                $"valdombra: il finale migliore vale tutti i {max} punti" + (migliore.Contains("Hai vinto") ? "" : "  (ho avuto: " + migliore.Trim().Replace("\n", " / ") + ")"));
            var amaro = Gioca("luna").Comando("metti la lancetta sulla luna");
            Verifica(amaro.Contains("Al dodicesimo non c'è più") && amaro.Contains("Hai vinto") && !amaro.Contains($"{max} punti su {max}"),
                "valdombra: il finale amaro chiude il gioco senza tutti i punti");
        }
    }

    // La campana dei sette venti: l'avventura classica grande, giocata dall'inizio alla vittoria a pieno punteggio
    var setteVenti = Esempi.CampanaDeiSetteVenti();
    var probC = Validatore.Controlla(setteVenti);
    foreach (var p in probC) Console.WriteLine("   campana: " + p.Icona + " " + p.Messaggio);
    Verifica(!probC.Any(), "La campana dei sette venti: nessun errore né avviso");
    if (args.Length >= 3)
    {
        File.WriteAllText(Path.Combine(args[2], "campana_dei_sette_venti.forgia"), FileAvventura.Serializza(setteVenti));
        var rc = await new CompilatoreInform(args[0], args[1]).CompilaAsync(setteVenti, args[2]);
        foreach (var m in rc.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
        Verifica(rc.Riuscita && !rc.Messaggi.Any(), "La campana dei sette venti compila senza errori né avvisi");
        if (rc.PercorsoGioco != null)
        {
            int max = Forgia.Core.Generazione.GeneratoreClassico.PunteggioMassimo(setteVenti);
            var percorso = new (string, string)[]
            {
                ("ascolta", "Il vento. Le imposte. Il tuo"),
                ("prendi la carta", "Presa."),
                ("prendi il mantello", "Preso."),
                ("indossa il mantello", "Ti avvolgi nel mantello. Il"),
                ("leggi la carta", "La tua carta del passo, dise"),
                ("est", "Corridoio delle celle"),
                ("nord", "Cella di Tobia"),
                ("prendi la sciarpa", "Presa."),
                ("leggi il quaderno", "Il quaderno del campanaro: d"),
                ("sud", "Corridoio delle celle"),
                ("su", "Soffitta"),
                ("apri il baule", "Apri il baule e trovi una ba"),
                ("prendi la bambola", "Presa."),
                ("prendi l'asse", "Presa."),
                ("giu", "Corridoio delle celle"),
                ("giu", "Sala comune"),
                ("parla con nerina", "\"Ti sei alzato, finalmente.\""),
                ("chiedi a nerina di tobia", "\"Ieri sera ha suonato il ves"),
                ("chiedi a nerina dei salinari", "\"Portano il sale dalla pianu"),
                ("chiedi a nerina di brina", "\"La cagna di Tobia. Ha ritro"),
                ("chiedi a nerina del ghiaccio", "\"Il ghiaccio non si rompe, s"),
                ("pensa", "Metti in fila quello che sai"),
                ("pensa", "Il ghiaccio si scioglie col"),
                ("pensa", "La parola della cripta è il"),
                ("pensa", "Hai già pensato a tutto quel"),
                ("esamina bramante", "Un uomo sui cinquant'anni, b"),
                ("leggi il registro", "Il registro dell'ospizio, ap"),
                ("est", "Cucina"),
                ("parla con lisetta", "\"Non sto piangendo. È la cip"),
                ("prendi la caramella", "Presa."),
                ("dai la caramella a lisetta", "Lisetta scarta la caramella"),
                ("dai la bambola a lisetta", "\"ROSINA!\" Lisetta stringe la"),
                ("chiedi a lisetta della strofa", "\"Dal Lago Nero torna chi sa:"),
                ("est", "Dispensa"),
                ("prendi l'olio", "Presa."),
                ("giu", "Oscurità"),
                ("prendi la bottiglia", "Hai già la bottiglia d'olio."),
                ("annusa", "Muffa, vino, e sopra tutto u"),
                ("su", "Dispensa"),
                ("ovest", "Cucina"),
                ("ovest", "Sala comune"),
                ("ovest", "Biblioteca del priore"),
                ("parla con anselmo", "\"Ah, il cartografo! Venite,"),
                ("prendi il cannocchiale", "Fra' Anselmo ti guarda da so"),
                ("chiedi ad anselmo del cannocchiale", "\"Era del mio predecessore, c"),
                ("prendi il cannocchiale", "\"Prendetelo, prendetelo\" dic"),
                ("chiedi ad anselmo del libro", "Il frate arrossisce fino all"),
                ("chiedi ad anselmo dell'ostro", "\"Ostro, il vento del sud? I"),
                ("chiedi ad anselmo dei venti", "\"I sette venti del passo! L'"),
                ("est", "Sala comune"),
                ("sudovest", "Cappella dei viandanti"),
                ("esamina l'affresco", "L'affresco della volta: sett"),
                ("leggi l'iscrizione", "Sulla lastra, lettere scolpi"),
                ("giu", "La lastra di pietra non si m"),
                ("di' ostro", "Pronunci il nome: \"Ostro\". S"),
                ("giu", "Cripta dei campanari"),
                ("prendi la lanterna", "Presa."),
                ("prendi la corda", "Presa."),
                ("metti l'olio nella lanterna", "Riempi il serbatoio della la"),
                ("accendi la lanterna", "Lo stoppino beve l'olio, sfr"),
                ("su", "Cappella dei viandanti"),
                ("nordest", "Sala comune"),
                ("sud", "Cortile dell'ospizio"),
                ("est", "Stalla"),
                ("prendi il sacco", "Preso."),
                ("ovest", "Cortile dell'ospizio"),
                ("sud", "La porta del campanile è pri"),
                ("metti il sale sulla porta", "Spargi il sale grosso sulla"),
                ("ovest", "Canile"),
                ("dai la sciarpa a brina", "Brina affonda il muso nella"),
                ("est", "Cortile dell'ospizio"),
                ("nordest", "Fucina"),
                ("parla con ugo", "\"Che c'è?\" Ugo non smette di"),
                ("chiedi a ugo della notte", "Ugo smette di battere. Si gu"),
                ("prendi il martello", "Preso."),
                ("sudovest", "Cortile dell'ospizio"),
                ("sud", "Base del campanile"),
                ("su", "Cella campanaria"),
                ("esamina la tastiera", "Una tastiera di legno con se"),
                ("esamina le campane", "Sette campane in cerchio, da"),
                ("componi tramontana scirocco maestrale", "Abbassi le leve, ma il caril"),
                ("su", "Ballatoio"),
                ("scruta", "Punti il cannocchiale e aspe"),
                ("giu", "Cella campanaria"),
                ("giu", "Base del campanile"),
                ("nord", "Cortile dell'ospizio"),
                ("sudest", "Sentiero del passo"),
                ("est", "Croce dei dispersi"),
                ("nord", "Rifugio dei Salinari"),
                ("leggi il foglio", "Un foglio inchiodato alla pa"),
                ("sud", "Croce dei dispersi"),
                ("prega", "Raccogli una pietra dalla ne"),
                ("est", "Ponte del Diavolo"),
                ("salta", "Prendi la rincorsa e salti o"),
                ("undo", "Ponte del Diavolo"),
                ("metti l'asse sul buco", "Spingi l'asse di larice sopr"),
                ("est", "Imbocco della miniera"),
                ("est", "Galleria dei carrelli"),
                ("esamina il carrello", "Un carrello di ferro rovesci"),
                ("est", "Bivio delle tre gallerie"),
                ("ascolta", "Trattieni il respiro e ascol"),
                ("nord", "Orlo del pozzo"),
                ("lega la corda alla trave", "Passi la corda nella carruco"),
                ("giu", "Fondo del pozzo"),
                ("parla con tobia", "\"Il cartografo! Credevo che"),
                ("chiedi a tobia del battaglio", "\"Stanotte ho sentito un rumo"),
                ("chiedi a tobia del ghiaccio", "\"Quel ghiaccio è sottile com"),
                ("chiedi a tobia di bramante", "\"Il mercante, sì. Velluto ve"),
                ("chiedi a tobia del segnale", "\"Ogni strada di ritorno ha l"),
                ("su", "Orlo del pozzo"),
                ("sud", "Bivio delle tre gallerie"),
                ("sudest", "Galleria del vento"),
                ("esamina la parete", "Croci, nomi, date, cuori. E,"),
                ("nordovest", "Bivio delle tre gallerie"),
                ("est", "Sala del filone"),
                ("prendi la scaglia", "Presa."),
                ("ovest", "Bivio delle tre gallerie"),
                ("nord", "Orlo del pozzo"),
                ("est", "Lago di sotto"),
                ("est", "Al primo passo il ghiaccio f"),
                ("striscia", "Ti sdraii sul ghiaccio, a pa"),
                ("cerca nella sabbia", "Scavi nella sabbia con le ma"),
                ("prendi il battaglio", "Preso."),
                ("ovest", "Lago di sotto"),
                ("ovest", "Orlo del pozzo"),
                ("sud", "Bivio delle tre gallerie"),
                ("ovest", "Galleria dei carrelli"),
                ("ovest", "Imbocco della miniera"),
                ("ovest", "Ponte del Diavolo"),
                ("ovest", "Croce dei dispersi"),
                ("ovest", "Sentiero del passo"),
                ("nordovest", "Cortile dell'ospizio"),
                ("nordest", "Fucina"),
                ("mostra il battaglio a ugo", "Ugo prende il battaglio con"),
                ("sudovest", "Cortile dell'ospizio"),
                ("sud", "Base del campanile"),
                ("su", "Cella campanaria"),
                ("metti il battaglio nella campana", "Ti arrampichi sul castello d"),
                ("usa il martello sulla campana", "Tre colpi di martello, secch"),
                ("componi levante ponente grecale", "Le tue parole si perdono nel"),
                ("componi grecale levante ponente", "Grecale, Levante, Ponente: l"),
                ("giu", "Base del campanile"),
                ("nord", "Cortile dell'ospizio"),
                ("nord", "Sala comune"),
                ("su", "Corridoio delle celle"),
                ("apri la porta con la chiave lucida", "Apri la porta della cella di"),
                ("est", "Cella degli ospiti di riguar"),
                ("apri la valigia", "Apri la valigia e trovi una"),
                ("prendi la lettera", "Presa."),
                ("prendi la pagina", "Presa."),
                ("leggi la pagina", "Una pagina strappata dal Lib"),
                ("esamina gli stivali", "Stivali da città, di caprett"),
                ("ovest", "Corridoio delle celle"),
                ("nord", "Cella di Tobia"),
                ("prendi il quaderno", "Preso."),
                ("sud", "Corridoio delle celle"),
                ("giu", "Sala comune"),
                ("mostra la lettera a bramante", "Bramante impallidisce, poi s"),
                ("mostra la lettera a nerina", "Nerina legge la lettera una"),
                ("est", "Cucina"),
                ("est", "Dispensa"),
                ("giu", "Cantina"),
                ("prendi la bottiglia", "Presa."),
                ("su", "Dispensa"),
                ("ovest", "Cucina"),
                ("ovest", "Sala comune"),
                ("sud", "Cortile dell'ospizio"),
                ("sudest", "Sentiero del passo"),
                ("est", "Croce dei dispersi"),
                ("nord", "Rifugio dei Salinari"),
                ("esamina il foglio", "Un foglio inchiodato alla pa"),
                ("sud", "Croce dei dispersi"),
                ("ovest", "Sentiero del passo"),
                ("nordovest", "Cortile dell'ospizio"),
                ("sud", "Base del campanile"),
                ("su", "Cella campanaria"),
                ("punteggio", "Finora hai fatto 107 punti"),

            };
            var g = new InterpreteGlulx(File.ReadAllBytes(rc.PercorsoGioco), 1);
            Verifica(g.Comando().Contains("E stamattina la campana tace"), "campana: si parte dalla cella");
            int sbagli = 0;
            foreach (var (cmd, atteso) in percorso)
            {
                var risp = g.Comando(cmd).Replace("\r", "");
                if (!risp.Contains(atteso) && sbagli++ < 5)
                    Verifica(false, $"campana: «{cmd}» → {atteso}  (ho avuto: {risp.Trim().Replace("\n", " / ")})");
            }
            Verifica(sbagli == 0, $"campana: il percorso completo ({percorso.Length} comandi) dà le risposte attese");
            var fine = g.Comando("componi tramontana scirocco maestrale");
            Verifica(fine.Contains("una luce") && fine.Contains("Hai vinto") && fine.Contains($"{max} punti su {max}"),
                $"campana: la melodia del Lago Nero vince con tutti i {max} punti" + (fine.Contains("Hai vinto") ? "" : "  (ho avuto: " + fine.Trim().Replace("\n", " / ") + ")"));
        }
    }
}

// Sconfitto ma stabile: i nemici se ne vanno, però l'avventura si può ancora vincere
{
    var a = new Avventura { Titolo = "Resa" };
    var covo = new Stanza { Nome = "Covo", Descrizione = "Un covo." };
    var capo = Forgia.Core.Catalogo.Catalogo.CreaMostro(Forgia.Core.Catalogo.Catalogo.Mostri.First(m => m.Nome == "capo dei goblin"));
    a.Stanze.Add(covo); a.StanzaInizialeId = covo.Id; covo.Contenuto.Add(capo);
    Verifica(Validatore.Controlla(a).Any(p => p.Messaggio.Contains("descrizione del bestiario")), "testi di partenza: la scheda del bestiario letta dal giocatore");
    capo.Descrizione = "Un goblin grasso che stringe un lume.";
    covo.TestoSuperata = "Il covo è vostro.";
    var lume = new Oggetto { Nome = "lume", Descrizione = "Un lume." };
    var chiave = Forgia.Core.Catalogo.Catalogo.CreaOggetto(TipoOggetto.Chiave);
    capo.Bottino.Add(chiave); capo.Bottino.Add(lume);
    a.Vittoria.Tipo = TipoVittoria.PrendereOggetto; a.Vittoria.BersaglioId = lume.Id;
    var comp = new CompilatoreInform(args[0], args[1]);
    async Task<string> Perdi(string nome)
    {
        a.Titolo = nome;
        var r = await comp.CompilaAsync(a, args[2]);
        if (!r.Riuscita) return "non compila: " + r.Output;
        for (int seme = 1; seme <= 12; seme++)
        {
            var g = new InterpreteGlulx(File.ReadAllBytes(r.PercorsoGioco!), seme);
            g.Comando(); foreach (var c in new[] { "Nemo", "1", "3", "1" }) g.Comando(c);
            var testo = g.Comando("prendi lume") + g.Comando("prendi chiave");
            for (int k = 0; k < 30 && !testo.Contains("credono morto") && !testo.Contains("Mentre giaci inerme"); k++) testo += g.Comando("passa");
            if (testo.Contains("credono morto") || testo.Contains("Mentre giaci inerme")) return testo + g.Comando("prendi lume");
        }
        return "mai stabile";
    }
    var resa = await Perdi("Resa lume");
    Verifica(resa.Contains("credono morto") && resa.Contains("Hai vinto"), "sconfitto e stabile: l'oggetto della vittoria resta e si vince ancora");
    Verifica(resa.Contains("Il capo dei goblin ha con sé il lume: non basta allungare la mano.") && !resa.Contains("con sé la chiave"), "PRENDI una cosa che ha un nemico: dice chi ce l'ha, senza svelare la chiave");
    Verifica(!resa.Contains("Il covo è vostro"), "sconfitto e stabile: la stanza non conta come superata");
    Verifica(System.Text.RegularExpressions.Regex.Matches(resa, "lascia cadere").Count == 2, "sconfitto e stabile: cadono sia la chiave sia il lume");
    a.Vittoria.Tipo = TipoVittoria.SconfiggereMostro; a.Vittoria.BersaglioId = capo.Id;
    var fine = await Perdi("Resa capo");
    Verifica(fine.Contains("Mentre giaci inerme") && !fine.Contains("credono morto"), "il mostro della vittoria non se ne va: finisce l'eroe");
}

// Il nome di un elemento nuovo ne decide genere, plurale e nome proprio (solo se è sicuro); menu delle direzioni fisso
{
    foreach (var (nome, g, plurale, proprio) in new[] { ("sardina", Genere.Femminile, false, false), ("biscotti", Genere.Maschile, true, false), ("chiave di ferro", Genere.Femminile, false, false),
        ("Berto", Genere.Maschile, false, true), ("Luca", Genere.Maschile, false, true), ("Giovanni", Genere.Maschile, false, true), ("mano di gesso", Genere.Femminile, false, false), ("elisir", Genere.Maschile, false, false) })
    {
        var x = new Cosa { Nome = nome };
        Forgia.Core.Editor.NomeNuovo.Indovina(x);
        Verifica(x.Genere == g && x.Plurale == plurale && x.NomeProprio == proprio, $"nome nuovo: genere di «{nome}»");
    }
    var a = new Avventura { Tipo = TipoAvventura.Classica };
    var op = new Forgia.Core.Editor.Operazioni(new Forgia.Core.Editor.Documento(a));
    var casa = op.NuovaStanza(0, 0);
    op.NuovaStanzaVerso(casa, Direzione.Nord);
    var voci = op.DirezioniPerNuova(casa);
    Verifica(voci.Select(v => v.Direzione).SequenceEqual(DirezioniUtil.Tutte) && voci.Single(v => !v.Libera).Direzione == Direzione.Nord, "nuova stanza collegata: ordine fisso, nord già usata");
    var qui = op.DirezioniPerNuova(casa, (300, -10));
    var nuovaQui = op.NuovaStanzaVerso(casa, qui.Single(v => v.Suggerita).Direzione, (300, -10));
    Verifica(nuovaQui.X == 300 && nuovaQui.Y == -10 && a.UsciteDi(casa).Any(c => Avventura.DirezioneDa(c, casa) == Direzione.Est), "⊕ su un punto vuoto: stanza nuova lì, collegata a est");
    Verifica(op.DirezioniPerNuova(casa, (0, -300)).Single(v => v.Suggerita).Direzione != Direzione.Nord, "⊕ su un punto vuoto: non suggerisce una direzione già usata");
    var r = new Reazione();
    Verifica(Forgia.Core.Editor.ModuloClassico.NuovoTestoDopo(new Cosa { Reazioni = { r } }).DopoId == r.Id && Forgia.Core.Editor.ModuloClassico.NuovoTestoDopo(new Cosa { Reazioni = { r, new Reazione() } }).DopoId == null, "testo che cambia: legato all'unica reazione");
}

// Editor più facile: modelli di reazione, cosa consumata, testi che cambiano, testi di partenza, prova con eroe e cose scelti
{
    var a = new Avventura { Tipo = TipoAvventura.Classica, Titolo = "Scambi", MostraUscite = true };
    var doc = new Forgia.Core.Editor.Documento(a);
    var op = new Forgia.Core.Editor.Operazioni(doc);
    var bosco = op.NuovaStanza(0, 0);
    Verifica(ReferenceEquals(doc.DaNominare, bosco), "stanza nuova: il cursore va sul nome");
    Verifica(Validatore.Controlla(a).Any(p => p.Messaggio.Contains("«Nuova stanza» ha ancora il nome di partenza")), "testi di partenza: stanza senza nome proprio");
    bosco.Nome = "Radura"; bosco.Descrizione = "Una radura con un nido vuoto.";
    var gazza = Forgia.Core.Catalogo.Catalogo.CreaPersona();
    op.Aggiungi(bosco, gazza);
    Verifica(ReferenceEquals(doc.DaNominare, gazza), "personaggio nuovo: il cursore va sul nome");
    Verifica(Validatore.Controlla(a).Any(p => p.Messaggio.Contains("«viandante» è ancora l'esempio")), "testi di partenza: il viandante mai cambiato");
    gazza.Nome = "gazza"; gazza.Genere = Genere.Femminile;
    Verifica(Validatore.Controlla(a).Any(p => p.Messaggio.Contains("«gazza» saluta ancora con la frase di partenza")), "testi di partenza: il saluto mai cambiato");
    gazza.Saluto = "«Cra!»";
    Verifica(Validatore.Controlla(a).Any(p => p.Messaggio.Contains("«gazza» ha ancora la descrizione di partenza")), "testi di partenza: nome cambiato, descrizione no");
    gazza.Descrizione = "Una gazza con un anello nel becco."; gazza.DescrizioneIniziale = "Una gazza saltella con un anello nel becco.";
    var biscotto = new Cosa { Nome = "biscotto", Descrizione = "Un biscotto secco." };
    var bastone = new Cosa { Nome = "bastone", Descrizione = "Un bastone." };
    var anello = new Cosa { Nome = "anello", Descrizione = "Un anello d'oro." };
    var ceppo = new Cosa { Nome = "ceppo", Descrizione = "Un ceppo.", Fissa = true, Ripiano = true };
    op.Aggiungi(bosco, biscotto); op.Aggiungi(bosco, bastone); op.Aggiungi(bosco, ceppo); op.Aggiungi(gazza, anello);
    op.Aggiungi(bosco, Forgia.Core.Catalogo.Catalogo.CreaCosa(TipoCosa.Mobile));
    var sasso = Forgia.Core.Catalogo.Catalogo.CreaCosa(TipoCosa.Oggetto);
    op.Aggiungi(bosco, sasso);
    var avvisi = Validatore.Controlla(a);
    Verifica(avvisi.Any(p => p.Messaggio.Contains("«sasso» è ancora l'esempio")) && !avvisi.Any(p => p.Messaggio.Contains("«armadio»")), "testi di partenza: il sasso sì, l'armadio no");
    a.RimuoviEntita(sasso);
    foreach (var chi in new object[] { gazza, ceppo, bosco })
        foreach (var m in Forgia.Core.Editor.ModuloClassico.Modelli(chi))
        {
            var r0 = m.Crea();
            Verifica(Forgia.Core.Editor.ModuloClassico.Azioni(chi).Contains(r0.Azione) && m.DaCompletare.All(x => Forgia.Core.Editor.ModuloClassico.Campi.Any(c => c.Proprieta == x)), "modello di reazione: " + m.Nome);
        }
    foreach (var c in Forgia.Core.Editor.ModuloClassico.Campi)
    {
        var piena = new Reazione { RichiedeId = "x", DopoId = "x", Punti = 1, DaAlGiocatoreId = "x", FaApparireId = "x", FaSparireId = "x", ApreUscitaId = "x", PortaInId = "x", Prosegue = true, Fine = FineReazione.Morte };
        bool prima = c.Usato(piena); c.Togli(piena);
        if (!prima || c.Usato(piena) || c.Usato(new Reazione())) Verifica(false, "campo facoltativo: " + c.Proprieta);
    }
    var scambio = Forgia.Core.Editor.ModuloClassico.Modelli(gazza).First().Crea();
    gazza.Reazioni.Add(scambio);
    Verifica(Validatore.Controlla(a).Any(p => p.Messaggio.Contains("fa sparire qualsiasi cosa")), "cosa consumata: avviso se non si sceglie quale");
    scambio.ConId = biscotto.Id; scambio.DaAlGiocatoreId = anello.Id;
    gazza.TestiDopo.Add(new TestoDopo { DopoId = scambio.Id, Descrizione = "Una gazza con il becco pieno di briciole.", DescrizioneIniziale = "Una gazza sazia ti osserva." });
    bosco.TestiDopo.Add(new TestoDopo { DopoId = scambio.Id, Descrizione = "Una radura silenziosa, piena di briciole." });
    ceppo.TestiDopo.Add(new TestoDopo { DopoId = scambio.Id, DescrizioneIniziale = "Un ceppo coperto di briciole." });
    ceppo.Reazioni.Add(new Reazione { Azione = AzioneReazione.MettereSopra, ConId = anello.Id, ConsumaCon = true, Prosegue = true, Fine = FineReazione.Vittoria, Testo = "L'anello svanisce." });
    a.Vittoria.Tipo = TipoVittoria.DaUnaReazione;
    var probS = Validatore.Controlla(a);
    foreach (var p in probS) Console.WriteLine("   scambi: " + p.Icona + " " + p.Messaggio);
    Verifica(probS.Count == 0, "scambi: nessun errore né avviso");
    Verifica(FileAvventura.Serializza(FileAvventura.Deserializza(FileAvventura.Serializza(a))) == FileAvventura.Serializza(a), "scambi: JSON andata e ritorno");
    Verifica(Forgia.Core.Editor.Riferimenti.Di(a, biscotto).Count == 1, "scambi: il biscotto è usato dalla gazza");
    op.Duplica(gazza);
    var copiaG = a.TutteLeEntita().OfType<Persona>().Last();
    Verifica(copiaG != gazza && copiaG.TestiDopo[0].DopoId == copiaG.Reazioni[0].Id && copiaG.Reazioni[0].Id != scambio.Id, "duplica: i testi che cambiano seguono le reazioni della copia");
    a.RimuoviEntita(copiaG);
    var provaS = Forgia.Core.Editor.Operazioni.CopiaDaStanza(a, bosco, new Forgia.Core.Editor.OpzioniProva(1, new[] { bastone.Id, "manca" }));
    Verifica(provaS.InTascaPerProva.Count == 1 && a.InTascaPerProva.Count == 0 && !FileAvventura.Serializza(provaS).Contains("InTasca"), "prova: le cose in tasca solo nella copia, mai nel file");
    var cripta = Esempi.CriptaDelBosco();
    var opzioni = Forgia.Core.Editor.OpzioniProva.CoseDisponibili(cripta);
    Verifica(opzioni.Count > 0 && opzioni.All(x => x.Id != cripta.Vittoria.BersaglioId), "prova: elenco delle cose, senza quella che fa vincere");
    var provaD = Forgia.Core.Editor.Operazioni.CopiaDaStanza(cripta, cripta.Stanze[^1], new Forgia.Core.Editor.OpzioniProva(5, opzioni.Select(x => x.Id).ToList()));
    Verifica(provaD.LivelloIniziale == 5 && cripta.LivelloIniziale == 1, "prova: il livello cambia solo nella copia");
    if (args.Length >= 3)
    {
        provaD.Titolo = "Prova eroe"; provaS.Titolo = "Scambi";
        var rd = await new CompilatoreInform(args[0], args[1]).CompilaAsync(provaD, args[2]);
        foreach (var m in rd.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo}");
        Verifica(rd.Riuscita && !rd.Messaggi.Any(), "prova: compila con l'eroe di 5° livello e le cose in tasca");
        var rs = await new CompilatoreInform(args[0], args[1]).CompilaAsync(provaS, args[2]);
        foreach (var m in rs.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo}");
        Verifica(rs.Riuscita && !rs.Messaggi.Any(), "scambi: il gioco compila senza errori né avvisi");
        if (rs.PercorsoGioco != null)
        {
            var g = new InterpreteGlulx(File.ReadAllBytes(rs.PercorsoGioco), 1);
            var inizio = g.Comando();
            Verifica(inizio.Contains("nido vuoto") && inizio.Contains("saltella con un anello"), "testi che cambiano: all'inizio quelli di partenza");
            foreach (var (cmd, atteso) in new[]
            {
                ("inventario", "bastone"), ("esamina la gazza", "anello nel becco"), ("prendi il biscotto", ""), ("dai il biscotto alla gazza", "Proprio quello che cercavo"),
                ("inventario", "anello"), ("esamina la gazza", "becco pieno di briciole"), ("guarda", "radura silenziosa"), ("guarda", "gazza sazia"), ("guarda", "ceppo coperto di briciole"),
                ("esamina il biscotto", "Non vedi"), ("esamina il ceppo", "Un ceppo."), ("metti l'anello sul ceppo", "Hai vinto"),
            })
            {
                var risp = g.Comando(cmd).Replace("\r", "");
                Verifica(risp.Contains(atteso), $"scambi: «{cmd}» → {atteso}" + (risp.Contains(atteso) ? "" : $"  (ho avuto: {risp.Trim().Replace("\n", " / ")})"));
            }
        }
    }
}

// Avventure classiche: le parole d'ordine (reazione «dire una parola»), nella stanza, a un personaggio e da digitare
{
    Avventura ParoleDOrdine()
    {
        var a = new Avventura { Tipo = TipoAvventura.Classica, Titolo = "Parole d'ordine", MostraUscite = true };
        a.Vittoria.Tipo = TipoVittoria.DaUnaReazione;
        var grotta = new Stanza { Nome = "Davanti alla grotta", Descrizione = "Una parete di roccia liscia. Sopra è inciso: «Chi conosce la parola entri: apriti sesamo.» A est c'è il posto di guardia." };
        var tesoro = new Stanza { Nome = "Sala del tesoro", Descrizione = "Monete ovunque. Su una porta d'acciaio c'è un tastierino." };
        var guardia = new Stanza { Nome = "Posto di guardia", Descrizione = "Un casotto di legno. La strada prosegue a est." };
        var strada = new Stanza { Nome = "Strada", Descrizione = "La strada verso casa." };
        var caveau = new Stanza { Nome = "Caveau", Descrizione = "Il caveau." };
        foreach (var x in new[] { grotta, tesoro, guardia, strada, caveau }) a.Stanze.Add(x);
        a.StanzaInizialeId = grotta.Id;
        var c1 = new Collegamento { DaStanzaId = grotta.Id, AStanzaId = tesoro.Id, Direzione = Direzione.Nord, Bloccata = true, TestoBloccata = "La roccia è liscia e chiusa." };
        var c2 = new Collegamento { DaStanzaId = grotta.Id, AStanzaId = guardia.Id, Direzione = Direzione.Est };
        var c3 = new Collegamento { DaStanzaId = guardia.Id, AStanzaId = strada.Id, Direzione = Direzione.Est, Bloccata = true, TestoBloccata = "La guardia ti sbarra il passo." };
        var c4 = new Collegamento { DaStanzaId = tesoro.Id, AStanzaId = caveau.Id, Direzione = Direzione.Nord, Bloccata = true, TestoBloccata = "La porta d'acciaio è chiusa." };
        foreach (var c in new[] { c1, c2, c3, c4 }) a.Collegamenti.Add(c);
        grotta.Reazioni.Add(new Reazione { Azione = AzioneReazione.Dire, Verbo = "apriti sesamo, sesamo", ApreUscitaId = c1.Id, Punti = 2, Testo = "La roccia si spalanca con un boato." });
        tesoro.Contenuto.Add(new Cosa { Tipo = TipoCosa.Scritto, Nome = "biglietto", Descrizione = "C'è scritto: 4721." });
        tesoro.Reazioni.Add(new Reazione { Azione = AzioneReazione.Dire, Verbo = "4721", ApreUscitaId = c4.Id, Testo = "Il tastierino trilla: la porta d'acciaio si apre." });
        var g = new Persona { Nome = "guardia", Descrizione = "Una guardia annoiata.", Saluto = "«Parola d'ordine?»", RispostaGenerica = "«Non è la parola giusta.»" };
        g.Argomenti.Add(new Argomento { Parole = "parola, ordine", Risposta = "«La parola cambia ogni giorno. Oggi è corvo nero, ma non te lo dico.»" });
        g.Reazioni.Add(new Reazione { Azione = AzioneReazione.Dire, Verbo = "corvo nero", ApreUscitaId = c3.Id, Punti = 3, Testo = "«Passa pure.» La guardia si fa da parte." });
        g.Reazioni.Add(new Reazione { Azione = AzioneReazione.Dire, Verbo = "no, sì", UnaVolta = false, Testo = "«Una risposta sincera», dice la guardia." });
        guardia.Contenuto.Add(g);
        strada.Reazioni.Add(new Reazione { Azione = AzioneReazione.Aspettare, Fine = FineReazione.Vittoria, Testo = "Torni a casa." });
        caveau.Punti = 1;
        return a;
    }
    var pa = ParoleDOrdine();
    var probP = Validatore.Controlla(pa);
    foreach (var p in probP) Console.WriteLine("   parole: " + p.Icona + " " + p.Messaggio);
    Verifica(!probP.Any(p => p.Gravita == Gravita.Errore), "parole d'ordine: nessun errore");
    Verifica(Forgia.Core.Generazione.GeneratoreClassico.FrasiDire("«Apriti Sesamo!», sesamo; apriti il sesamo").Count == 2
             && Forgia.Core.Generazione.GeneratoreClassico.FrasiDire("Apriti il Sesamo")[0].SequenceEqual(new[] { "apriti", "sesamo" }), "parole d'ordine: frasi senza articoli né punteggiatura");
    pa.Stanze[1].Contenuto.Clear();
    Verifica(Validatore.Controlla(pa).Any(p => p.Messaggio.Contains("«4721»") && p.Messaggio.Contains("non compare in nessun testo")), "parole d'ordine: avviso se la parola non è scritta da nessuna parte");
    pa = ParoleDOrdine();
    if (args.Length >= 3)
    {
        var rp = await new CompilatoreInform(args[0], args[1]).CompilaAsync(pa, args[2]);
        foreach (var m in rp.Messaggi) Console.WriteLine($"       {m.Gravita} {m.File}:{m.Riga} {m.Testo} [{m.ElementoNome}]");
        Verifica(rp.Riuscita && !rp.Messaggi.Any(), "parole d'ordine: il gioco compila senza errori né avvisi");
        if (rp.PercorsoGioco != null)
        {
            void Prova(string nome, params (string Cmd, string Atteso)[] passi)
            {
                var gi = new InterpreteGlulx(File.ReadAllBytes(rp.PercorsoGioco), 1);
                gi.Comando();
                foreach (var (cmd, atteso) in passi)
                {
                    var risp = gi.Comando(cmd).Replace("\r", "");
                    Verifica(risp.Contains(atteso), $"parole d'ordine ({nome}): «{cmd}» → {atteso}" + (risp.Contains(atteso) ? "" : $"  (ho avuto: {risp.Trim().Replace("\n", " / ")})"));
                }
            }
            Prova("da sola", ("nord", "liscia e chiusa"), ("apriti pippo", "Non succede niente"), ("apriti sesamo", "si spalanca"), ("nord", "Sala del tesoro"));
            Prova("con di'", ("di' «Apriti, Sesamo!»", "si spalanca"), ("nord", "Sala del tesoro"));
            Prova("una parola", ("sesamo", "si spalanca"));
            Prova("dici", ("dici apriti il sesamo", "si spalanca"));
            Prova("sbagliata", ("di' abracadabra", "Non succede niente"), ("nord", "liscia e chiusa"));
            Prova("guardia", ("est", "Posto di guardia"), ("est", "sbarra il passo"), ("parla con la guardia", "Parola d'ordine?"),
                  ("di' gatto bianco alla guardia", "Non è la parola giusta"), ("chiedi alla guardia della parola", "corvo nero"),
                  ("di' corvo nero alla guardia", "Passa pure"), ("est", "Strada"), ("aspetta", "Hai vinto"));
            Prova("no non è nordovest", ("est", "Posto di guardia"), ("di' no alla guardia", "risposta sincera"), ("di' sì alla guardia", "risposta sincera"), ("di' no", "risposta sincera"));
            Prova("guardia senza nome", ("est", "Posto di guardia"), ("rispondi corvo nero", "Passa pure"));
            Prova("guardia da sola", ("est", "Posto di guardia"), ("corvo nero", "Passa pure"));
            Prova("tastierino", ("sesamo", "si spalanca"), ("nord", "tastierino"), ("digita 1234", "Non succede niente"), ("digita 4721", "trilla"),
                  ("nord", "Caveau"));
            Prova("tastierino da solo", ("sesamo", "si spalanca"), ("nord", "tastierino"), ("4721", "trilla"));
        }
    }
}

Console.WriteLine("App Lectrote (modelli di prova)");
{
    var dirProva = Path.Combine(Path.GetTempPath(), "forgia-lectrote-" + Environment.ProcessId);
    Directory.CreateDirectory(dirProva);
    void Voce(System.IO.Compression.ZipArchive z, string nome, string testo, int modo = 0x81A4)
    {
        var e = z.CreateEntry(nome);
        e.ExternalAttributes = modo << 16;
        using var w = new StreamWriter(e.Open());
        w.Write(testo);
    }
    var pkg = "{\"name\":\"forgia-avventura\",\"productName\":\"Avventura\",\"version\":\"1.0.0\",\"lectrotePackagedGame\":\"gioco/gioco.ulx\"}";
    var modWin = Path.Combine(dirProva, "win.zip");
    using (var z = System.IO.Compression.ZipFile.Open(modWin, System.IO.Compression.ZipArchiveMode.Create))
    {
        Voce(z, "Avventura-win32-x64/Avventura.exe", "MZ finto");
        Voce(z, "Avventura-win32-x64/LICENSE", "MIT");
        Voce(z, "Avventura-win32-x64/resources/app/package.json", pkg);
        Voce(z, "Avventura-win32-x64/resources/app/play.html", "<title>{{FORGIA-TITOLO}}</title>");
        Voce(z, "Avventura-win32-x64/resources/app/about.html", "<h1>{{FORGIA-TITOLO}}</h1><h3>{{FORGIA-AUTORE}}</h3>");
        Voce(z, "Avventura-win32-x64/resources/app/gioco/gioco.ulx", "Glul");
    }
    var modMac = Path.Combine(dirProva, "mac.zip");
    const string app = "Avventura-darwin-universal/Avventura.app/";
    using (var z = System.IO.Compression.ZipFile.Open(modMac, System.IO.Compression.ZipArchiveMode.Create))
    {
        Voce(z, app + "Contents/MacOS/Avventura", "eseguibile", 0x81ED);
        Voce(z, app + "Contents/Frameworks/Avventura Helper (GPU).app/Contents/MacOS/Avventura Helper (GPU)", "helper", 0x81ED);
        Voce(z, app + "Contents/Frameworks/Avventura Helper (GPU).app/Contents/Info.plist", "<key>CFBundleExecutable</key><string>Avventura Helper (GPU)</string><key>CFBundleIdentifier</key><string>io.github.razor089.forgia.avventura.helper.GPU</string>");
        Voce(z, app + "Contents/Frameworks/Electron Framework.framework/Electron Framework", "Versions/Current/Electron Framework", 0xA1FF);
        Voce(z, app + "Contents/Info.plist", "<plist><dict><key>CFBundleName</key>\n<string>Avventura</string><key>CFBundleDisplayName</key><string>Avventura</string><key>CFBundleIdentifier</key><string>io.github.razor089.forgia.avventura</string><key>CFBundleExecutable</key><string>Avventura</string></dict></plist>");
        Voce(z, app + "Contents/Resources/app/package.json", pkg);
        Voce(z, app + "Contents/Resources/app/play.html", "<title>{{FORGIA-TITOLO}}</title>");
        Voce(z, app + "Contents/Resources/app/about.html", "<h1>{{FORGIA-TITOLO}}</h1>");
        Voce(z, app + "Contents/Resources/app/gioco/gioco.ulx", "Glul");
    }
    var gioco = new byte[5000];
    new Random(7).NextBytes(gioco);
    var info = new InfoApp("La Cripta: d'Argento?", "Un'avventura", "Nemo");
    Verifica(EsportatoreLectrote.NomeApp(info.Titolo) == "La Cripta d'Argento" && EsportatoreLectrote.Slug("Città & Lupi!") == "citta-lupi", "nome e slug dell'app");
    var uscWin = Path.Combine(dirProva, "out-win.zip");
    EsportatoreLectrote.Crea(SistemaApp.Windows, modWin, gioco, info, uscWin);
    using (var z = System.IO.Compression.ZipFile.OpenRead(uscWin))
    {
        string T(string n) { using var r = new StreamReader(z.GetEntry(n)!.Open()); return r.ReadToEnd(); }
        Verifica(z.GetEntry("La Cripta d'Argento/La Cripta d'Argento.exe") != null && z.GetEntry("La Cripta d'Argento/LICENSE") != null, "Windows: cartella ed eseguibile rinominati");
        using var g = new MemoryStream(); z.GetEntry("La Cripta d'Argento/resources/app/gioco/gioco.ulx")!.Open().CopyTo(g);
        Verifica(g.ToArray().SequenceEqual(gioco), "Windows: gioco sostituito");
        Verifica(System.Text.Json.Nodes.JsonNode.Parse(T("La Cripta d'Argento/resources/app/package.json"))!["productName"]!.ToString() == "La Cripta d'Argento"
                 && T("La Cripta d'Argento/resources/app/package.json").Contains("forgia-la-cripta-d-argento"), "Windows: package.json aggiornato");
        Verifica(T("La Cripta d'Argento/resources/app/play.html").Contains("La Cripta: d&#39;Argento?") && T("La Cripta d'Argento/resources/app/about.html").Contains("di Nemo"), "Windows: titolo e autore nelle pagine");
        Verifica(T("La Cripta d'Argento/LEGGIMI.txt").Contains("Esegui comunque"), "Windows: LEGGIMI aggiunto");
    }
    var uscMac = Path.Combine(dirProva, "out-mac.zip");
    EsportatoreLectrote.Crea(SistemaApp.Mac, modMac, gioco, info, uscMac);
    using (var z = System.IO.Compression.ZipFile.OpenRead(uscMac))
    {
        const string a = "La Cripta d'Argento/La Cripta d'Argento.app/";
        string T(string n) { using var r = new StreamReader(z.GetEntry(n)!.Open()); return r.ReadToEnd(); }
        Verifica(z.GetEntry(a + "Contents/Frameworks/La Cripta d'Argento Helper (GPU).app/Contents/MacOS/La Cripta d'Argento Helper (GPU)") != null
                 && T(a + "Contents/Frameworks/La Cripta d'Argento Helper (GPU).app/Contents/Info.plist").Contains("<string>La Cripta d&apos;Argento Helper (GPU)</string>")
                 && T(a + "Contents/Frameworks/La Cripta d'Argento Helper (GPU).app/Contents/Info.plist").Contains("forgia.la-cripta-d-argento.helper.GPU"), "Mac: helper rinominati");
        Verifica(T(a + "Contents/Info.plist").Contains("<key>CFBundleExecutable</key><string>La Cripta d&apos;Argento</string>"), "Mac: eseguibile nell'Info.plist");
        Verifica(z.GetEntry(a + "Contents/MacOS/La Cripta d'Argento")?.ExternalAttributes is int ea1 && (uint)ea1 >> 16 == 0x81ED, "Mac: eseguibile con permessi conservati");
        Verifica(z.GetEntry(a + "Contents/Frameworks/Electron Framework.framework/Electron Framework")?.ExternalAttributes is int ea2 && (uint)ea2 >> 16 == 0xA1FF, "Mac: collegamento simbolico conservato");
        Verifica(T(a + "Contents/Info.plist").Contains("<string>La Cripta d&apos;Argento</string>") && T(a + "Contents/Info.plist").Contains("io.github.razor089.forgia.la-cripta-d-argento"), "Mac: Info.plist aggiornato");
        Verifica(z.GetEntry(a + "Contents/Resources/app/gioco/gioco.ulx")!.Length == gioco.Length, "Mac: gioco sostituito");
        Verifica(T("La Cripta d'Argento/LEGGIMI.txt").Contains("xattr -cr"), "Mac: LEGGIMI aggiunto");
    }
    // il campo "creato da" della directory centrale deve dire Unix (3), altrimenti il Mac ignora permessi e link
    var grezzo = File.ReadAllBytes(uscMac);
    var fattiDaUnix = 0; var vociCd = 0;
    for (var i = 0; i + 6 < grezzo.Length; i++)
        if (BitConverter.ToUInt32(grezzo, i) == 0x02014b50) { vociCd++; if (grezzo[i + 5] == 3) fattiDaUnix++; }
    // (il modello di prova creato su Windows è "fatto da Windows": il controllo vale solo altrove)
    Verifica(vociCd == 10 && (OperatingSystem.IsWindows() || fattiDaUnix == 10), "Mac: voci marcate come Unix");
    // adattamento dell'interprete di "Gioca" su un modello estratto finto
    var estratto = Path.Combine(dirProva, "estratto");
    var appDir = InterpreteIncluso.CartellaApp(SistemaApp.Windows, estratto);
    Directory.CreateDirectory(appDir);
    File.WriteAllText(Path.Combine(appDir, "package.json"), pkg);
    File.WriteAllText(Path.Combine(appDir, "play.html"), "<title>{{FORGIA-TITOLO}}</title> do_vm_autosave: true");
    File.WriteAllText(Path.Combine(appDir, "about.html"), "<h1>{{FORGIA-TITOLO}}</h1>{{FORGIA-AUTORE}}");
    InterpreteIncluso.Adatta(SistemaApp.Windows, estratto);
    Verifica(!File.ReadAllText(Path.Combine(appDir, "package.json")).Contains("lectrotePackagedGame"), "interprete: slegato dal gioco segnaposto");
    Verifica(File.ReadAllText(Path.Combine(appDir, "play.html")).Contains("do_vm_autosave: false") && !File.ReadAllText(Path.Combine(appDir, "about.html")).Contains("{{"), "interprete: autosalvataggio spento, segnaposto sostituiti");
    Directory.Delete(dirProva, true);
}

Console.WriteLine($"\n{totali - falliti}/{totali} verifiche superate.");
return falliti == 0 ? 0 : 1;
