! ==========================================================================
!  dnd_info.h  -  Comando INFO: spiega caratteristiche, abilità, regole,
!                 condizioni, privilegi, sottoclassi, specie, talenti,
!                 padronanze, incantesimi e l'equipaggiamento del PG
! ==========================================================================

Constant IC_ELENCO = 0;  Constant IC_CARATT = 1;  Constant IC_ABILITA = 2; Constant IC_REGOLE = 3;
Constant IC_COND = 4;    Constant IC_PRIV = 5;    Constant IC_SUB = 6;     Constant IC_SPECIE = 7;
Constant IC_TALENTI = 8; Constant IC_PADRON = 9;  Constant IC_STILI = 10;

Object Enciclopedia "enciclopedia";

! icat: categoria; icl/isub/ilv: classe, sottoclasse (0 = tutte) e livello da cui il PG lo possiede;
! isp: specie; ift: talento; elenco: per le voci-categoria, la categoria da elencare
Class VoceInfo
  with parse_name [; return ParseNoun(self); ],
       icat IC_REGOLE, icl 0, isub 0, ilv 1, isp 0, ift 0, elenco 0, possiede 0,
       testo 0,
  has  proper;

[ PossiedeVoce v;
    if (v.possiede) return v.possiede();
    if (v.icl) {
        if (v.icl ~= p_class || p_level < v.ilv) rfalse;
        if (v.isub && v.isub ~= p_sub) rfalse;
        rtrue;
    }
    if (v.isp) { if (v.isp == p_species) rtrue; rfalse; }
    if (v.ift) { if (p_feat == v.ift || p_feat2 == v.ift) rtrue; rfalse; }
    rfalse;
];

! Quante parole del comando compaiono nel nome dell'argomento
[ ParoleInfo o  i w n;
    for (i = 0 : i < consult_words : i++) {
        wn = consult_from + i; w = NextWord();
        if (w == 'di' or 'del' or 'della' or 'dello' or 'dei' or 'degli' or 'delle' or 'il' or 'lo' or 'la' or 'l^' or 'i' or 'gli' or 'le' or 'd^') continue;
        if (w && WordInProperty(w, o, name)) n++;
    }
    return n;
];

[ InfoCandidato o;
    if (o in Enciclopedia || o ofclass Incantesimo) rtrue;
    if (o in player && (o ofclass Arma or Armatura or Pozione)) rtrue;
    rfalse;
];

[ InfoSub  o m best n;
    objectloop (o) if (InfoCandidato(o)) { m = ParoleInfo(o); if (m > best) { best = m; n = 0; } if (m == best && m > 0) n++; }
    if (best == 0) "Non trovo quell'argomento. Scrivi INFO da solo per l'elenco degli argomenti.";
    if (n > 1) {
        print "Più argomenti corrispondono: ";
        m = 0;
        objectloop (o) if (InfoCandidato(o) && ParoleInfo(o) == best) { if (m) print ", "; print (name) o; m++; }
        ". Scrivi INFO con il nome completo.";
    }
    objectloop (o) if (InfoCandidato(o) && ParoleInfo(o) == best) { MostraInfo(o); rtrue; }
];

[ ElencaCategoria c  o n;
    objectloop (o in Enciclopedia)
        if (o.icat == c) {
            if (n) print ", ";
            print (name) o;
            if (PossiedeVoce(o)) print "*";
            n++;
        }
    print ".";
    if (c == IC_PRIV or IC_SUB or IC_SPECIE or IC_TALENTI) print " (* = lo possiedi)";
    new_line;
];

[ InfoListSub  o n;
    print "^Scrivi INFO seguito da un argomento: una caratteristica (INFO FORZA), un'abilità (INFO FURTIVITÀ),
           un privilegio (INFO IRA), un incantesimo (INFO PALLA DI FUOCO), un'arma che porti (INFO SPADA LUNGA),
           una condizione (INFO PRONO) o una regola (INFO VANTAGGIO).^^";
    print "Elenchi: INFO CARATTERISTICHE, INFO ABILITÀ, INFO REGOLE, INFO CONDIZIONI, INFO PRIVILEGI,
           INFO SOTTOCLASSI, INFO SPECIE, INFO TALENTI, INFO PADRONANZE, INFO STILI.^^";
    print "Il tuo personaggio: ";
    objectloop (o in Enciclopedia)
        if (PossiedeVoce(o)) { if (n) print ", "; print (name) o; n++; }
    if (n == 0) print "nessun privilegio particolare";
    print ".^";
];

[ MostraInfo noun;
    if (noun ofclass VoceInfo) {
        if (noun.icat == IC_ELENCO) { print "^", (name) noun, ": "; ElencaCategoria(noun.elenco); rtrue; }
        print "^", (name) noun;
        if (PossiedeVoce(noun)) print " (lo possiedi)";
        print ": ";
        if (noun.testo ofclass String) print (string) noun.testo; else indirect(noun.testo);
        new_line; rtrue;
    }
    if (noun ofclass Incantesimo) {
        print "^", (name) noun;
        if (noun has conosciuto) print " (lo conosci)";
        print ": "; print (string) noun.sp_desc; new_line;
        if (noun.sp_conc) print "Richiede concentrazione (scrivi INFO CONCENTRAZIONE).^";
        rtrue;
    }
    <Examine noun>;
];

! --------------------------------------------------------------------------
!  Elenchi
! --------------------------------------------------------------------------
VoceInfo "Caratteristiche" Enciclopedia with name 'caratteristiche' 'caratteristica', icat IC_ELENCO, elenco IC_CARATT;
VoceInfo "Abilità" Enciclopedia with name 'abilita' 'abilità' 'competenze', icat IC_ELENCO, elenco IC_ABILITA;
VoceInfo "Regole" Enciclopedia with name 'regole' 'regola', icat IC_ELENCO, elenco IC_REGOLE;
VoceInfo "Condizioni" Enciclopedia with name 'condizioni' 'condizione', icat IC_ELENCO, elenco IC_COND;
VoceInfo "Privilegi di classe" Enciclopedia with name 'privilegi' 'privilegio' 'classe' 'classi', icat IC_ELENCO, elenco IC_PRIV;
VoceInfo "Sottoclassi" Enciclopedia with name 'sottoclassi' 'sottoclasse', icat IC_ELENCO, elenco IC_SUB;
VoceInfo "Specie" Enciclopedia with name 'specie' 'razza' 'razze' 'tratti', icat IC_ELENCO, elenco IC_SPECIE;
VoceInfo "Talenti" Enciclopedia with name 'talenti' 'talento', icat IC_ELENCO, elenco IC_TALENTI;
VoceInfo "Padronanze" Enciclopedia with name 'padronanze' 'padronanza', icat IC_ELENCO, elenco IC_PADRON;
VoceInfo "Stili di combattimento" Enciclopedia with name 'stili' 'stile', icat IC_ELENCO, elenco IC_STILI;

! --------------------------------------------------------------------------
!  Caratteristiche
! --------------------------------------------------------------------------
VoceInfo "Forza" Enciclopedia with name 'forza' 'for', icat IC_CARATT,
  testo "potenza fisica. Si somma ai tiri per colpire e ai danni con le armi da mischia (non accurate), alle prove di Atletica e ai tiri salvezza su Forza (resistere a spinte e prese). Le armi pesanti danno svantaggio con Forza inferiore a 13.";
VoceInfo "Destrezza" Enciclopedia with name 'destrezza' 'des', icat IC_CARATT,
  testo "agilità e riflessi. Si somma all'iniziativa, alla CA (entro il limite dell'armatura), ai colpi con armi a distanza e accurate, ad Acrobazia, Furtività e Rapidità di mano, e ai tiri salvezza contro esplosioni e trappole.";
VoceInfo "Costituzione" Enciclopedia with name 'costituzione' 'cos', icat IC_CARATT,
  testo "resistenza fisica. Si somma ai punti ferita di ogni livello, ai Dadi vita spesi nel riposo breve e ai tiri salvezza su Costituzione, compresi quelli per mantenere la concentrazione.";
VoceInfo "Intelligenza" Enciclopedia with name 'intelligenza' 'int', icat IC_CARATT,
  testo "memoria e ragionamento. È la caratteristica da incantatore di mago, artefice, cavaliere mistico e mistificatore arcano; si somma ad Arcano, Indagare, Natura, Religione e Storia.";
VoceInfo "Saggezza" Enciclopedia with name 'saggezza' 'sag', icat IC_CARATT,
  testo "percezione e intuito. È la caratteristica da incantatore di chierico e ranger, e dà forza alle tecniche del monaco; si somma a Percezione (anche passiva), Intuizione, Medicina, Sopravvivenza e Addestrare animali, e ai tiri salvezza contro paura e ammaliamenti.";
VoceInfo "Carisma" Enciclopedia with name 'carisma' 'car', icat IC_CARATT,
  testo "forza di personalità. È la caratteristica da incantatore di paladino e warlock; si somma a Persuasione, Inganno, Intimidire e Intrattenere, cioè a gran parte delle prove con i PNG guardinghi.";

! --------------------------------------------------------------------------
!  Abilità
! --------------------------------------------------------------------------
VoceInfo "Acrobazia" Enciclopedia with name 'acrobazia' 'acrobazie', icat IC_ABILITA,
  testo "Destrezza. Equilibrio e agilità: serve per scavalcare una trappola già scoperta senza farla scattare.";
VoceInfo "Addestrare animali" Enciclopedia with name 'addestrare' 'animali', icat IC_ABILITA,
  testo "Saggezza. Calmare o capire un animale.";
VoceInfo "Arcano" Enciclopedia with name 'arcano', icat IC_ABILITA,
  testo "Intelligenza. Conoscenze su magia, rune, oggetti e creature magiche.";
VoceInfo "Atletica" Enciclopedia with name 'atletica', icat IC_ABILITA,
  testo "Forza. Arrampicarsi, nuotare, sfondare una porta (SFONDA) o buttare a terra un nemico (SPINGI).";
VoceInfo "Furtività" Enciclopedia with name 'furtivita' 'furtività' 'furtivo', icat IC_ABILITA,
  testo "Destrezza. Muoversi senza essere visti: con NASCONDITI fuori dal combattimento entri nelle stanze furtivamente, contro la Percezione passiva dei nemici. Le armature pesanti danno svantaggio.";
VoceInfo "Indagare" Enciclopedia with name 'indagare' 'indagine', icat IC_ABILITA,
  testo "Intelligenza. Cercare indizi e meccanismi: CERCA TRAPPOLE usa questa abilità.";
VoceInfo "Inganno" Enciclopedia with name 'inganno', icat IC_ABILITA,
  testo "Carisma. Mentire in modo convincente: INGANNA una creatura guardinga.";
VoceInfo "Intimidire" Enciclopedia with name 'intimidire' 'intimidazione', icat IC_ABILITA,
  testo "Carisma. Spaventare con minacce: INTIMIDISCI una creatura guardinga, che di solito fugge.";
VoceInfo "Intrattenere" Enciclopedia with name 'intrattenere', icat IC_ABILITA,
  testo "Carisma. Cantare, recitare, raccontare.";
VoceInfo "Intuizione" Enciclopedia with name 'intuizione', icat IC_ABILITA,
  testo "Saggezza. Capire le intenzioni di qualcuno.";
VoceInfo "Medicina" Enciclopedia with name 'medicina', icat IC_ABILITA,
  testo "Saggezza. Curare ferite e riconoscere malattie e veleni.";
VoceInfo "Natura" Enciclopedia with name 'natura', icat IC_ABILITA,
  testo "Intelligenza. Conoscenze su piante, animali e clima.";
VoceInfo "Percezione" Enciclopedia with name 'percezione', icat IC_ABILITA,
  testo "Saggezza. Notare ciò che è nascosto. La Percezione passiva (10 + bonus) scopre da sola le trappole e i nemici in agguato.";
VoceInfo "Persuasione" Enciclopedia with name 'persuasione', icat IC_ABILITA,
  testo "Carisma. Convincere con gentilezza: PERSUADI una creatura guardinga.";
VoceInfo "Rapidità di mano" Enciclopedia with name 'rapidita' 'rapidità' 'mano', icat IC_ABILITA,
  testo "Destrezza. Lavori di precisione con le mani: DISINNESCA una trappola, SCASSINA una serratura (con gli strumenti da scasso).";
VoceInfo "Religione" Enciclopedia with name 'religione', icat IC_ABILITA,
  testo "Intelligenza. Conoscenze su divinità, riti e non morti.";
VoceInfo "Sopravvivenza" Enciclopedia with name 'sopravvivenza', icat IC_ABILITA,
  testo "Saggezza. Seguire tracce e orientarsi.";
VoceInfo "Storia" Enciclopedia with name 'storia', icat IC_ABILITA,
  testo "Intelligenza. Conoscenze su eventi, regni e leggende.";

! --------------------------------------------------------------------------
!  Regole
! --------------------------------------------------------------------------
VoceInfo "Vantaggio e svantaggio" Enciclopedia with name 'vantaggio' 'svantaggio',
  testo "con il vantaggio tiri due d20 e tieni il più alto, con lo svantaggio il più basso. Se hai sia vantaggio sia svantaggio si annullano. Il gioco mostra sempre entrambi i dadi.";
VoceInfo "Tiro salvezza" Enciclopedia with name 'tiro' 'tiri' 'salvezza' 'ts',
  testo "d20 + modificatore della caratteristica (+ bonus di competenza se la tua classe ne è competente) contro una CD, per evitare o ridurre un effetto. Nella scheda le caratteristiche con l'asterisco sono quelle in cui sei competente.";
VoceInfo "Scudo (equipaggiamento)" Enciclopedia with name 'scudo',
  testo "imbracciato dà +2 alla CA, ma occupa una mano: niente armi a due mani né versatili a due mani.";
VoceInfo "Classe Armatura" Enciclopedia with name 'classe' 'armatura' 'ca' 'difesa',
  testo "quanto è difficile colpirti: un attacco ti colpisce se il suo totale è almeno pari alla tua CA. Dipende dall'armatura, dalla Destrezza, dallo scudo (+2) e da incantesimi come Scudo e Scudo della fede.";
VoceInfo "Bonus di competenza" Enciclopedia with name 'bonus' 'competenza',
  testo "+2 dal 1° al 4° livello, +3 dal 5°. Si somma agli attacchi con le armi in cui sei competente, agli incantesimi, alle abilità e ai tiri salvezza della tua classe. La Maestria lo raddoppia.";
VoceInfo "Punti ferita" Enciclopedia with name 'punti' 'ferita' 'pf',
  testo "la tua salute. A 0 PF cadi privo di sensi e fai tiri contro la morte. Salgono a ogni livello di dado vita della classe + Costituzione.";
VoceInfo "Punti ferita temporanei" Enciclopedia with name 'temporanei',
  testo "uno strato di PF in più che assorbe i danni per primo. Non si sommano: se ne ricevi altri tieni il valore più alto. Spariscono col riposo.";
VoceInfo "Tiri contro la morte" Enciclopedia with name 'tiri' 'contro' 'morte',
  testo "a 0 PF tiri un d20 all'inizio di ogni tuo turno: 10 o più è un successo, meno di 10 un fallimento. Tre successi ti stabilizzano, tre fallimenti ti uccidono. Un 20 naturale ti rimette in piedi con 1 PF, un 1 conta come due fallimenti.";
VoceInfo "Iniziativa" Enciclopedia with name 'iniziativa',
  testo "all'inizio del combattimento tutti tirano d20 + Destrezza: si agisce in ordine dal più alto. Chi viene colto di sorpresa tira con svantaggio.";
VoceInfo "Azioni nel turno" Enciclopedia with name 'azione' 'azioni' 'turno',
  testo "nel tuo turno hai un'azione (ATTACCA, LANCIA, SCHIVATI, SCATTA...), un'azione bonus (scrivi BONUS per vedere le tue), una reazione (usata fuori turno, il gioco te la propone) e 9 metri di movimento. PASSA chiude il turno.";
VoceInfo "Azione bonus" Enciclopedia with name 'azione' 'bonus',
  testo "una seconda azione, più rapida, in ogni tuo turno: solo privilegi e incantesimi che lo dicono espressamente (bere una pozione, Ira, Parola guaritrice...). Scrivi BONUS per vedere le tue.";
VoceInfo "Reazione" Enciclopedia with name 'reazione' 'reazioni',
  testo "un'azione istantanea, una per round, fuori dal tuo turno: incantesimo Scudo, Schivata prodigiosa, Bagliore protettivo, Campo protettivo. Il gioco te la propone con una domanda sì/no quando serve.";
VoceInfo "Attacco di opportunità" Enciclopedia with name 'attacco' 'attacchi' 'opportunita' 'opportunità',
  testo "se ti allontani da un nemico in mischia (ARRETRA o fuggendo) lui ti attacca gratis, a meno che tu non ti sia DISIMPEGNATO.";
VoceInfo "Colpo critico" Enciclopedia with name 'colpo' 'critico' 'critici',
  testo "un 20 naturale sul d20 colpisce sempre e raddoppia i dadi dei danni. Un 1 naturale manca sempre. I colpi in mischia contro un bersaglio privo di sensi o paralizzato sono critici automatici.";
VoceInfo "Concentrazione" Enciclopedia with name 'concentrazione',
  testo "alcuni incantesimi durano finché resti concentrato. Puoi mantenerne uno solo alla volta; quando subisci danni fai un TS su Costituzione (CD 10 o metà dei danni, se maggiore) o l'incantesimo finisce. Entrare in ira la interrompe.";
VoceInfo "Slot incantesimo" Enciclopedia with name 'slot' 'incantesimi' 'incantesimo',
  testo "ogni incantesimo di 1° livello o superiore consuma uno slot di quel livello o più alto (SLOT 2 o SLOT 3 prima di LANCIA per usarne uno superiore e potenziarlo). I trucchetti sono gratuiti. Gli slot tornano col riposo lungo (quelli del warlock anche con un riposo breve).";
VoceInfo "Trucchetti" Enciclopedia with name 'trucchetto' 'trucchetti',
  testo "incantesimi di livello 0, lanciabili senza limiti. Dal 5° livello i trucchetti che infliggono danni tirano due dadi.";
VoceInfo "Riposo breve" Enciclopedia with name 'riposo' 'breve' 'riposa',
  testo "un'ora di pausa (RIPOSA), al massimo due tra un riposo lungo e l'altro: spendi Dadi vita per recuperare PF e alcune risorse (Recuperare energie, Incanalare divinità, dadi di superiorità, Recupero arcano, punti concentrazione, slot del warlock...).";
VoceInfo "Riposo lungo" Enciclopedia with name 'riposo' 'lungo' 'dormire',
  testo "una notte di sonno, solo nei luoghi sicuri (RIPOSO LUNGO): torni al massimo dei PF, recuperi tutti gli slot, i Dadi vita e le risorse della classe.";
VoceInfo "Dadi vita" Enciclopedia with name 'dadi' 'dado' 'vita',
  testo "uno per livello, del tipo della tua classe (d6 mago, d8, d10, d12 barbaro). Nel riposo breve li spendi per curarti: ogni dado + Costituzione.";
VoceInfo "Traguardi e livelli" Enciclopedia with name 'traguardi' 'traguardo' 'livello' 'livelli' 'avanzamento',
  testo [; AiutoAvanzamento(); print " Il livello massimo è il 6°."; ];
VoceInfo "Furtività e sorpresa" Enciclopedia with name 'sorpresa' 'nascosto' 'nasconditi',
  testo "se entri furtivamente e nessuno ti nota, i nemici sono ignari: il tuo primo attacco ha vantaggio e loro tirano l'iniziativa con svantaggio. In combattimento NASCONDITI ti dà vantaggio al prossimo attacco se riesce.";
VoceInfo "Distanze" Enciclopedia with name 'distanza' 'distanze' 'movimento' 'mischia',
  testo "ogni nemico è a una certa distanza da te (in metri). Attaccando in mischia ti avvicini da solo spendendo movimento; gli attacchi a distanza contro chi ti sta in mischia hanno svantaggio.";

! --------------------------------------------------------------------------
!  Condizioni
! --------------------------------------------------------------------------
VoceInfo "Prono" Enciclopedia with name 'prono' 'prona' 'terra', icat IC_COND,
  testo "a terra. Chi è prono attacca con svantaggio; gli attacchi contro di lui hanno vantaggio se l'attaccante è entro 1,5 metri (anche un incantesimo a distanza), svantaggio da più lontano. Rialzarsi costa metà del movimento.";
VoceInfo "Avvelenato" Enciclopedia with name 'avvelenato' 'avvelenata' 'veleno', icat IC_COND,
  testo "svantaggio ai tiri per colpire e alle prove. Passa col riposo o quando l'effetto finisce.";
VoceInfo "Privo di sensi" Enciclopedia with name 'privo' 'sensi' 'svenuto', icat IC_COND,
  testo "a 0 PF: non puoi agire, fallisci i TS su Forza e Destrezza, gli attacchi contro di te hanno vantaggio e in mischia sono critici.";
VoceInfo "Paralizzato" Enciclopedia with name 'paralizzato' 'paralizzata' 'paralisi', icat IC_COND,
  testo "non può muoversi né agire; gli attacchi contro di lui hanno vantaggio e, in mischia, sono critici automatici.";
VoceInfo "Spaventato" Enciclopedia with name 'spaventato' 'spaventata' 'paura', icat IC_COND,
  testo "svantaggio al prossimo attacco (effetto di Prosciugamento, Minaccia, Collera della natura).";
VoceInfo "Rallentato" Enciclopedia with name 'rallentato' 'rallentata', icat IC_COND,
  testo "la velocità cala di 3 metri fino al suo prossimo turno.";
VoceInfo "Trattenuto" Enciclopedia with name 'trattenuto' 'trattenuta', icat IC_COND,
  testo "non può muoversi; i suoi attacchi e i suoi tiri salvezza su Destrezza hanno svantaggio, gli attacchi contro di lui hanno vantaggio.";
VoceInfo "Accecato" Enciclopedia with name 'accecato' 'accecata' 'cecita' 'cecità', icat IC_COND,
  testo "non vede: i suoi attacchi hanno svantaggio e gli attacchi contro di lui hanno vantaggio.";
VoceInfo "Invisibile" Enciclopedia with name 'invisibile', icat IC_COND,
  testo "chi è invisibile attacca con vantaggio, viene attaccato con svantaggio e non subisce attacchi di opportunità.";
VoceInfo "Incapacitato" Enciclopedia with name 'incapacitato' 'incapacitata', icat IC_COND,
  testo "non può compiere azioni né reazioni (per esempio addormentato da Sonno).";

! --------------------------------------------------------------------------
!  Padronanze d'armi e stili
! --------------------------------------------------------------------------
VoceInfo "Doppio fendente" Enciclopedia with name 'doppio' 'fendente', icat IC_PADRON,
  testo "una volta per turno, quando colpisci in mischia, puoi attaccare anche un secondo nemico vicino (senza modificatore ai danni).";
VoceInfo "Colpo di striscio" Enciclopedia with name 'striscio', icat IC_PADRON,
  testo "se manchi, il bersaglio subisce comunque danni pari al modificatore della caratteristica.";
VoceInfo "Graffio" Enciclopedia with name 'graffio', icat IC_PADRON,
  testo "serve per combattere con due armi, che questo gioco non prevede: non ha effetto.";
VoceInfo "Lentezza" Enciclopedia with name 'lentezza', icat IC_PADRON,
  testo "il bersaglio colpito perde 3 metri di velocità fino al tuo prossimo turno.";
VoceInfo "Prosciugamento" Enciclopedia with name 'prosciugamento', icat IC_PADRON,
  testo "il bersaglio colpito ha svantaggio al suo prossimo attacco.";
VoceInfo "Rovesciamento" Enciclopedia with name 'rovesciamento', icat IC_PADRON,
  testo "il bersaglio colpito fa un TS su Costituzione o cade prono.";
VoceInfo "Spinta" Enciclopedia with name 'spinta', icat IC_PADRON,
  testo "il bersaglio colpito viene allontanato di 3 metri.";
VoceInfo "Vessazione" Enciclopedia with name 'vessazione', icat IC_PADRON,
  testo "dopo aver colpito, il tuo prossimo attacco contro lo stesso bersaglio ha vantaggio.";
VoceInfo "Padronanza d'armi" Enciclopedia with name 'padronanza' 'padronanze' 'padroneggia', icat IC_PADRON,
  testo "barbari, guerrieri, paladini, ladri e ranger conoscono la proprietà speciale di alcune armi (la scheda le elenca). Dopo un riposo lungo puoi cambiarne una con PADRONEGGIA <arma>.";
VoceInfo "Difesa (stile)" Enciclopedia with name 'difesa' 'stile', icat IC_STILI, possiede [; return p_style == ST_DIFESA; ],
  testo "+1 alla CA quando indossi un'armatura.";
VoceInfo "Duellare" Enciclopedia with name 'duellare' 'stile', icat IC_STILI, possiede [; return p_style == ST_DUELLARE; ],
  testo "+2 ai danni con un'arma da mischia impugnata in una mano sola.";
VoceInfo "Combattere con armi grandi" Enciclopedia with name 'armi' 'grandi' 'stile', icat IC_STILI, possiede [; return p_style == ST_ARMIGRANDI; ],
  testo "con un'arma a due mani in mischia, gli 1 e i 2 sui dadi dei danni contano come 3.";
VoceInfo "Tiro" Enciclopedia with name 'tiro' 'stile', icat IC_STILI, possiede [; return p_style == ST_TIRO; ],
  testo "+2 ai tiri per colpire con le armi a distanza.";

! --------------------------------------------------------------------------
!  Privilegi di classe
! --------------------------------------------------------------------------
VoceInfo "Ira" Enciclopedia with name 'ira' 'infuriati', icat IC_PRIV, icl CL_BARBARO,
  testo "azione bonus (IRA), 2 usi (3 al 3° livello, 4 al 6°), si recuperano col riposo lungo e uno col breve. In ira: +2 ai danni con attacchi di Forza, resistenza ai danni contundenti, perforanti e taglienti, vantaggio alle prove e ai TS su Forza. Non puoi lanciare incantesimi. Finisce se in un tuo turno non attacchi.";
VoceInfo "Difesa senza armatura" Enciclopedia with name 'difesa' 'senza' 'armatura', icat IC_PRIV, icl CL_BARBARO,
  testo "senza armatura la tua CA è 10 + Destrezza + Costituzione (lo scudo si aggiunge).";
VoceInfo "Attacco irruento" Enciclopedia with name 'attacco' 'irruento', icat IC_PRIV, icl CL_BARBARO, ilv 2,
  testo "scrivi IRRUENTO prima del primo attacco del turno: i tuoi attacchi di Forza in mischia hanno vantaggio, ma fino al tuo prossimo turno anche quelli contro di te.";
VoceInfo "Percezione del pericolo" Enciclopedia with name 'percezione' 'pericolo', icat IC_PRIV, icl CL_BARBARO, ilv 2,
  testo "vantaggio ai tiri salvezza su Destrezza, se non sei privo di sensi.";
VoceInfo "Conoscenza primordiale" Enciclopedia with name 'conoscenza' 'primordiale', icat IC_PRIV, icl CL_BARBARO, ilv 3,
  testo "al 3° livello ottieni la competenza in un'abilità in più.";
VoceInfo "Movimento veloce" Enciclopedia with name 'movimento' 'veloce', icat IC_PRIV, icl CL_BARBARO, ilv 5,
  testo "la tua velocità aumenta di 3 metri (in questo gioco è solo descrittivo).";
VoceInfo "Attacco extra" Enciclopedia with name 'attacco' 'extra', icat IC_PRIV, ilv 5,
  possiede [; return AttacchiExtra() > 0; ],
  testo "dal 5° livello barbari, guerrieri, paladini, ranger, monaci, warlock con la supplica Lama assetata, artefici corazzati e fabbri da battaglia attaccano due volte con l'azione ATTACCA. Se il primo bersaglio cade, il secondo colpo va al nemico successivo.";
VoceInfo "Aumento dei punteggi di caratteristica" Enciclopedia with name 'aumento' 'punteggi' 'asi', icat IC_PRIV, possiede [; return p_level >= 4; ],
  testo "al 4° livello (e al 6° per il guerriero) +2 alla caratteristica principale della classe, fino a 20; oltre, il resto va alla Costituzione.";
VoceInfo "Recuperare energie" Enciclopedia with name 'recuperare' 'recupera' 'energie', icat IC_PRIV, icl CL_GUERRIERO,
  testo "azione bonus (RECUPERA ENERGIE): recuperi 1d10 + livello PF. 2 usi (3 dal 4° livello); uno torna col riposo breve, tutti col lungo.";
VoceInfo "Azione impetuosa" Enciclopedia with name 'azione' 'impetuosa', icat IC_PRIV, icl CL_GUERRIERO, ilv 2,
  testo "AZIONE IMPETUOSA: ottieni un'azione in più in questo turno. Un uso per riposo (breve o lungo).";
VoceInfo "Mente tattica" Enciclopedia with name 'mente' 'tattica', icat IC_PRIV, icl CL_GUERRIERO, ilv 2,
  testo "quando fallisci una prova di abilità puoi spendere un uso di Recuperare energie per aggiungere 1d10; se fallisci ancora, l'uso non si consuma. Il gioco te lo propone.";
VoceInfo "Spostamento tattico" Enciclopedia with name 'spostamento' 'tattico', icat IC_PRIV, icl CL_GUERRIERO, ilv 5,
  testo "quando usi Recuperare energie puoi muoverti senza provocare attacchi di opportunità (in questo gioco è solo descrittivo).";
VoceInfo "Attacco furtivo" Enciclopedia with name 'attacco' 'furtivo', icat IC_PRIV, icl CL_LADRO,
  testo "una volta per turno, se hai vantaggio e attacchi con un'arma accurata o a distanza (o con le lame psichiche), aggiungi 1d6 danni ogni due livelli (1d6 al 1°, 2d6 al 3°, 3d6 al 5°).";
VoceInfo "Maestria" Enciclopedia with name 'maestria', icat IC_PRIV, possiede [ i; for (i = 0 : i < NUM_SKILLS : i++) if (skprof-->i == 2) rtrue; rfalse; ],
  testo "raddoppi il bonus di competenza in alcune abilità (ladro al 1° e al 6° livello, mago studioso al 2°). La scheda le segna con (maestria).";
VoceInfo "Azione scaltra" Enciclopedia with name 'azione' 'scaltra', icat IC_PRIV, icl CL_LADRO, ilv 2,
  testo "NASCONDITI, DISIMPEGNATI e SCATTA ti costano solo l'azione bonus.";
VoceInfo "Mira stabile" Enciclopedia with name 'mira' 'stabile', icat IC_PRIV, icl CL_LADRO, ilv 3,
  testo "azione bonus (MIRA), prima di muoverti: il tuo prossimo attacco del turno ha vantaggio, ma resti fermo.";
VoceInfo "Schivata prodigiosa" Enciclopedia with name 'schivata' 'prodigiosa', icat IC_PRIV, icl CL_LADRO, ilv 5,
  testo "reazione: quando un attacco ti colpisce dimezzi i danni. Il gioco te la propone.";
VoceInfo "Recupero arcano" Enciclopedia with name 'recupero' 'arcano', icat IC_PRIV, icl CL_MAGO,
  testo "una volta per riposo lungo, durante un riposo breve, recuperi slot di 1° livello pari a metà del tuo livello (arrotondato per eccesso).";
VoceInfo "Studioso" Enciclopedia with name 'studioso', icat IC_PRIV, icl CL_MAGO, ilv 2,
  testo "al 2° livello ottieni Maestria in Arcano (o in Storia o Indagare).";
VoceInfo "Ordine divino" Enciclopedia with name 'ordine' 'divino' 'protettore' 'taumaturgo', icat IC_PRIV, icl CL_CHIERICO,
  testo "Protettore: competenza nelle armi da guerra e nelle armature pesanti. Taumaturgo: aggiungi la Saggezza (almeno +1) alle prove di Arcano e Religione.";
VoceInfo "Incanalare divinità" Enciclopedia with name 'incanalare' 'divinita' 'divinità', icat IC_PRIV, possiede [; return CDMax() > 0; ],
  testo "chierico dal 2° livello e paladino dal 3°: 2 usi (3 per il chierico dal 6°), uno torna col riposo breve. Alimenta SCINTILLA DIVINA, SCACCIA NON MORTI, SENSO DIVINO e i privilegi della sottoclasse.";
VoceInfo "Scintilla divina" Enciclopedia with name 'scintilla' 'divina', icat IC_PRIV, icl CL_CHIERICO, ilv 2,
  testo "azione, un uso di Incanalare divinità: ti curi di 1d8 + Saggezza, oppure (SCINTILLA DIVINA CONTRO un nemico) gli infliggi 1d8 + Saggezza danni radianti, dimezzati se supera un TS su Costituzione.";
VoceInfo "Scacciare non morti" Enciclopedia with name 'scacciare' 'scaccia' 'non' 'morti', icat IC_PRIV, icl CL_CHIERICO, ilv 2,
  testo "azione, un uso di Incanalare divinità (SCACCIA NON MORTI): i non morti che falliscono un TS su Saggezza fuggono terrorizzati. Dal 5° livello (Distruggere non morti) subiscono anche danni radianti.";
VoceInfo "Imposizione delle mani" Enciclopedia with name 'imposizione' 'imponi' 'mani', icat IC_PRIV, icl CL_PALADINO,
  testo "azione bonus (IMPONI LE MANI): attingi a una riserva di 5 PF per livello per curarti; 5 punti curano anche il veleno. La riserva torna col riposo lungo.";
VoceInfo "Punizione divina" Enciclopedia with name 'punizione' 'divina', icat IC_PRIV, icl CL_PALADINO,
  testo "quando colpisci in mischia puoi spendere uno slot e l'azione bonus: +2d8 danni radianti, +1d8 per livello di slot oltre il 1° e +1d8 contro i non morti. Dal 2° livello una punizione per riposo lungo è gratuita. Il gioco te la propone.";
VoceInfo "Senso divino" Enciclopedia with name 'senso' 'divino', icat IC_PRIV, icl CL_PALADINO, ilv 3,
  testo "SENSO DIVINO: percepisci se nella stanza ci sono non morti.";
VoceInfo "Aura di protezione" Enciclopedia with name 'aura' 'protezione', icat IC_PRIV, icl CL_PALADINO, ilv 6,
  testo "dal 6° livello aggiungi il modificatore di Carisma (almeno +1) a tutti i tuoi tiri salvezza.";
VoceInfo "Stile di combattimento" Enciclopedia with name 'stile' 'combattimento', icat IC_PRIV, possiede [; return p_style ~= 0; ],
  testo "guerriero al 1° livello, paladino e ranger al 2° scelgono uno stile: Difesa, Duellare, Combattere con armi grandi o Tiro (INFO STILI).";
VoceInfo "Infondere negli oggetti" Enciclopedia with name 'infondere' 'infusione' 'infusioni' 'infondi', icat IC_PRIV, icl CL_ARTEFICE, ilv 2,
  testo "dal 2° livello l'artefice rende magici due oggetti (tre dal 6°) con le sue infusioni, e può cambiarle alla fine di ogni riposo lungo (INFONDI; INFUSIONI per vederle). Arma migliorata: +1 a colpire e ai danni con un'arma. Difesa migliorata: +1 alla CA. Focus arcano migliorato: +1 ai tiri per colpire degli incantesimi. Mente acuta: 4 cariche per salvare la concentrazione con la reazione. Colpo ripetuto: +1 con un'arma a distanza. Ritorno dell'arma: +1 con un'arma da lancio che torna in mano. Armatura della forza magica: 6 cariche, e spendendone una aggiungi l'Intelligenza a una prova o a un TS su Forza. Servo omuncolo (INFO OMUNCOLO). Replicare un oggetto magico (INFO REPLICARE). Dal 6°: Stivali del sentiero tortuoso (SENTIERO, azione bonus: torni 4,5 metri indietro, dov'eri in questo turno), Armatura resistente (resistenza a un tipo di danno), Scudo della repulsione (+1 CA, respinge chi ti colpisce in mischia), Arma splendente (+1, acceca chi ti colpisce), Anello ricarica incantesimi (RICARICA: uno slot al giorno). Le cariche tornano (1d4, 1d6 per l'armatura della forza magica) dopo ogni riposo lungo.";
VoceInfo "Armatura della forza magica" Enciclopedia with name 'armatura' 'forza' 'magica', icat IC_PRIV, icl CL_ARTEFICE, ilv 2, possiede [; return (infusioni & IN_FORZA) ~= 0; ],
  testo "un'infusione per l'armatura che indossi: 6 cariche. Prima di una prova o di un tiro salvezza su Forza il gioco ti chiede se spenderne una per aggiungere il modificatore di Intelligenza. Un riposo lungo ne restituisce 1d6. (Nel gioco i nemici non ti buttano a terra: la reazione per restare in piedi non serve.)";
VoceInfo "Stivali del sentiero tortuoso" Enciclopedia with name 'stivali' 'sentiero' 'tortuoso', icat IC_PRIV, icl CL_ARTEFICE, ilv 6, possiede [; return (infusioni & IN_SENTIERO) ~= 0; ],
  testo "un'infusione del 6° livello. Dopo esserti mosso, con l'azione bonus (SENTIERO) ti teletrasporti fino a 4,5 metri, nel punto in cui eri in questo turno: colpisci in mischia e ti allontani senza attacchi di opportunità.";
VoceInfo "Servo omuncolo" Enciclopedia with name 'servo' 'omuncolo', icat IC_PRIV, icl CL_ARTEFICE, ilv 2, possiede [; return (infusioni & IN_OMUNCOLO) ~= 0; ],
  testo "una piccola creatura volante che ti segue ovunque. OMUNCOLO <nemico> (azione bonus): un colpo di forza a distanza con il tuo bonus di attacco degli incantesimi, 1d4 + competenza danni da forza; se a fine turno non hai usato l'azione bonus, lo fa da solo. Incanalare magia: una volta per round può portare al posto tuo un incantesimo a contatto contro un nemico lontano. In queste avventure i nemici non lo prendono di mira.";
VoceInfo "Replicare un oggetto magico" Enciclopedia with name 'replicare' 'replica' 'replicati', icat IC_PRIV, icl CL_ARTEFICE, ilv 2, possiede [; return (infusioni & IN_REPLICA) ~= 0; ],
  testo "un'infusione che puoi prendere più volte, ogni volta per un oggetto diverso. Dal 2° livello: bacchetta dei segreti, bacchetta di individuazione del magico, borsa conservante, copricapo del respirare sott'acqua, corda per scalare, giara alchemica, occhiali della notte, pietre parlanti. Dal 6°: anello del camminare sull'acqua, flauto incantatore, guanti ladreschi, lanterna della rivelazione, lenti dello charme, mantello della manta, mantello elfico, stivali elfici. ESAMINA l'oggetto per sapere che cosa fa, USALO se ha delle cariche. Quando cambi infusione, l'oggetto svanisce.";
VoceInfo "Ispirazione eroica" Enciclopedia with name 'ispirazione' 'eroica', icat IC_SPECIE, isp SP_UMANO,
  testo "quando sbagli un tiro puoi usarla per ritirare il dado; il gioco te lo propone. L'umano la recupera a ogni riposo lungo, e alcuni eventi dell'avventura la danno a tutti.";

! --------------------------------------------------------------------------
!  Specie
! --------------------------------------------------------------------------
VoceInfo "Scurovisione" Enciclopedia with name 'scurovisione', icat IC_SPECIE, possiede [; return p_species == SP_ELFO or SP_NANO or SP_DRAGONIDE or SP_ORCO; ],
  testo "elfi, nani, dragonidi e orchi vedono al buio: non hanno bisogno della fiaccola.";
VoceInfo "Sensi acuti" Enciclopedia with name 'sensi' 'acuti', icat IC_SPECIE, isp SP_ELFO,
  testo "competenza in Percezione.";
VoceInfo "Retaggio fatato" Enciclopedia with name 'retaggio' 'fatato' 'trance', icat IC_SPECIE, isp SP_ELFO,
  testo "vantaggio contro gli ammaliamenti; non hai bisogno di dormire (Trance).";
VoceInfo "Resilienza nanica" Enciclopedia with name 'resilienza' 'nanica', icat IC_SPECIE, isp SP_NANO,
  testo "resistenza ai danni da veleno e vantaggio ai tiri salvezza contro il veleno.";
VoceInfo "Robustezza nanica" Enciclopedia with name 'robustezza' 'nanica', icat IC_SPECIE, isp SP_NANO,
  testo "+1 PF massimo per livello.";
VoceInfo "Fortuna halfling" Enciclopedia with name 'fortuna' 'halfling', icat IC_SPECIE, isp SP_HALFLING,
  testo "quando tiri un 1 naturale sul d20 lo ritiri.";
VoceInfo "Coraggioso" Enciclopedia with name 'coraggioso', icat IC_SPECIE, isp SP_HALFLING,
  testo "vantaggio ai tiri salvezza contro la paura.";
VoceInfo "Furtività naturale" Enciclopedia with name 'furtivita' 'furtività' 'naturale', icat IC_SPECIE, isp SP_HALFLING,
  testo "puoi nasconderti anche dietro creature più grandi di te.";
VoceInfo "Arma a soffio" Enciclopedia with name 'arma' 'soffio' 'soffia', icat IC_SPECIE, isp SP_DRAGONIDE,
  testo "azione (SOFFIA): i nemici vicini fanno un TS su Destrezza (CD 8 + Costituzione + competenza) o subiscono danni del tipo del tuo antenato draconico, metà se lo superano. Usi pari al bonus di competenza; resisti anche a quel tipo di danno.";
VoceInfo "Tenacia implacabile" Enciclopedia with name 'tenacia' 'implacabile', icat IC_SPECIE, isp SP_ORCO,
  testo "una volta per riposo lungo, quando scendi a 0 PF senza morire sul colpo, resti in piedi con 1 PF.";
VoceInfo "Impeto di adrenalina" Enciclopedia with name 'impeto' 'adrenalina', icat IC_SPECIE, isp SP_ORCO,
  testo "SCATTA come azione bonus, ottenendo PF temporanei pari al bonus di competenza. Usi pari al bonus di competenza.";

! --------------------------------------------------------------------------
!  Talenti d'origine
! --------------------------------------------------------------------------
VoceInfo "Aggressore selvaggio" Enciclopedia with name 'aggressore' 'selvaggio', icat IC_TALENTI, ift FT_AGGRESSORE,
  testo "una volta per turno, quando colpisci con un'arma, tiri due volte i dadi dei danni e tieni il risultato migliore.";
VoceInfo "Allerta" Enciclopedia with name 'allerta', icat IC_TALENTI, ift FT_ALLERTA,
  testo "aggiungi il bonus di competenza all'iniziativa.";
VoceInfo "Robusto" Enciclopedia with name 'robusto', icat IC_TALENTI, ift FT_ROBUSTO,
  testo "+2 PF massimi per livello.";
VoceInfo "Iniziato alla magia (chierico)" Enciclopedia with name 'iniziato' 'magia' 'chierico', icat IC_TALENTI, ift FT_INIZ_CHIERICO,
  testo "conosci Fiamma sacra, Guida e Cura ferite; puoi lanciare Cura ferite una volta per riposo lungo senza slot.";
VoceInfo "Iniziato alla magia (mago)" Enciclopedia with name 'iniziato' 'magia' 'mago', icat IC_TALENTI, ift FT_INIZ_MAGO,
  testo "conosci Dardo di fuoco, Mano magica e Dardo incantato; puoi lanciare Dardo incantato una volta per riposo lungo senza slot.";

! --------------------------------------------------------------------------
!  Sottoclassi e loro privilegi
! --------------------------------------------------------------------------
VoceInfo "Cammino del Berserker" Enciclopedia with name 'cammino' 'berserker', icat IC_SUB, icl CL_BARBARO, isub 1, ilv 3,
  testo "Frenesia (3°): in ira, il primo colpo irruento con un attacco di Forza in ogni turno infligge 2d6 danni extra. Ira irrefrenabile (6°): in ira non puoi essere spaventato né affascinato.";
VoceInfo "Cammino del Cuore selvaggio" Enciclopedia with name 'cammino' 'cuore' 'selvaggio' 'orso' 'aquila', icat IC_SUB, icl CL_BARBARO, isub 2, ilv 3,
  testo "Ira della natura (3°): scegli uno spirito. Orso: in ira resisti a tutti i danni tranne quelli psichici. Aquila: in ira DISIMPEGNATI e SCATTA sono azioni bonus. Aspetto della natura (6°): solo descrittivo.";
VoceInfo "Cammino dell'Albero del mondo" Enciclopedia with name 'cammino' 'albero' 'mondo', icat IC_SUB, icl CL_BARBARO, isub 3, ilv 3,
  testo "Vitalità dell'albero (3°): quando entri in ira ottieni PF temporanei pari al tuo livello. Rami dell'albero (6°): all'inizio del tuo turno, in ira, usi la reazione per trascinare davanti a te il nemico più lontano (TS su Forza per evitarlo).";
VoceInfo "Cammino dello Zelota" Enciclopedia with name 'cammino' 'zelota' 'prega', icat IC_SUB, icl CL_BARBARO, isub 4, ilv 3,
  testo "Furia divina (3°): in ira il primo colpo di ogni turno infligge 1d6 + metà livello danni radianti. Guerriero degli dei (3°): 4d12 per curarti, azione bonus PREGA (scegli quanti dadi spendere), tornano col riposo lungo. Concentrazione fanatica (6°): una volta per ira ritiri un TS fallito con +2.";
VoceInfo "Dominio della Vita" Enciclopedia with name 'dominio' 'vita', icat IC_SUB, icl CL_CHIERICO, isub 1, ilv 3,
  testo "Discepolo della vita (3°): i tuoi incantesimi di cura guariscono 2 + livello dello slot PF in più. PRESERVA VITA (Incanalare divinità): ti riporta fino a metà dei PF. Guaritore benedetto (6°): le cure guariscono ancora di più.";
VoceInfo "Dominio della Luce" Enciclopedia with name 'dominio' 'luce' 'splendore', icat IC_SUB, icl CL_CHIERICO, isub 2, ilv 3,
  testo "SPLENDORE (3°, azione, Incanalare divinità): i nemici entro 9 metri subiscono 2d10 + livello danni radianti (TS su Costituzione per dimezzare). Bagliore protettivo (3°): reazione, svantaggio all'attacco di un nemico; usi pari alla Saggezza. Al 6° si ricarica anche col riposo breve e dà PF temporanei. Conosci anche Mani brucianti, Raggio rovente e Palla di fuoco.";
VoceInfo "Dominio dell'Inganno" Enciclopedia with name 'dominio' 'inganno' 'duplicita' 'duplicità', icat IC_SUB, icl CL_CHIERICO, isub 3, ilv 3,
  testo "Benedizione dell'ingannatore (3°): vantaggio alle prove di Furtività. DUPLICITÀ (3°, azione bonus, Incanalare divinità): un duplicato illusorio ti dà vantaggio a tutti gli attacchi per 10 round. Scambio dell'ingannatore (6°): creando il duplicato puoi allontanarti dai nemici senza attacchi di opportunità.";
VoceInfo "Dominio della Guerra" Enciclopedia with name 'dominio' 'guerra' 'assalto', icat IC_SUB, icl CL_CHIERICO, isub 4, ilv 3,
  testo "Sacerdote di guerra (3°): ASSALTO, un attacco con l'arma come azione bonus; usi pari alla Saggezza, tornano col riposo breve. Colpo guidato (3°): quando manchi di poco puoi spendere Incanalare divinità per +10. Benedizione del dio della guerra (6°): Scudo della fede e Arma spirituale con Incanalare divinità, senza slot e senza concentrazione. Conosci anche Arma magica.";
VoceInfo "Campione" Enciclopedia with name 'campione', icat IC_SUB, icl CL_GUERRIERO, isub 1, ilv 3,
  testo "Critico migliorato: colpo critico con 19 o 20. Atleta notevole: vantaggio all'iniziativa e alle prove di Atletica.";
VoceInfo "Maestro di battaglia" Enciclopedia with name 'maestro' 'battaglia' 'manovre' 'manovra', icat IC_SUB, icl CL_GUERRIERO, isub 2, ilv 3,
  testo "4 dadi di superiorità (d8), tornano col riposo breve. Quando manchi di poco puoi aggiungerne uno al tiro (Attacco di precisione); quando colpisci aggiungi il dado ai danni con una manovra: Sgambetto (TS su Forza o prono), Minaccia (TS su Saggezza o svantaggio al suo attacco), Spinta (TS su Forza o allontanato).";
VoceInfo "Cavaliere mistico" Enciclopedia with name 'cavaliere' 'mistico', icat IC_SUB, icl CL_GUERRIERO, isub 3, ilv 3,
  testo "lanci incantesimi da mago con l'Intelligenza: Dardo di fuoco, Raggio di gelo, Scudo, Dardo incantato, Onda tonante (e Mani brucianti dal 4°). Slot di 1° livello: 2 al 3°, 3 dal 4°.";
VoceInfo "Guerriero psionico" Enciclopedia with name 'guerriero' 'psionico' 'psionici', icat IC_SUB, icl CL_GUERRIERO, isub 4, ilv 3,
  testo "4 dadi psionici (d6), uno torna col riposo breve. Colpo psionico: quando colpisci, +1d6 + Intelligenza danni da forza. Campo protettivo: reazione, riduci i danni di un attacco di 1d6 + Intelligenza. Il gioco te li propone.";
VoceInfo "Furfante" Enciclopedia with name 'furfante', icat IC_SUB, icl CL_LADRO, isub 1, ilv 3,
  testo "Mani veloci e Lavoro al secondo piano: abilità di esplorazione (in questo gioco sono soprattutto descrittive).";
VoceInfo "Assassino" Enciclopedia with name 'assassino' 'assassinare', icat IC_SUB, icl CL_LADRO, isub 2, ilv 3,
  testo "Assassinare: vantaggio all'iniziativa e, nel primo round di combattimento, vantaggio agli attacchi e danni extra pari al tuo livello.";
VoceInfo "Mistificatore arcano" Enciclopedia with name 'mistificatore' 'arcano', icat IC_SUB, icl CL_LADRO, isub 3, ilv 3,
  testo "lanci incantesimi da mago con l'Intelligenza: Mano magica, Raggio di gelo, Sonno, Dardo incantato, Unto (e Armatura magica dal 4°). Slot di 1° livello: 2 al 3°, 3 dal 4°.";
VoceInfo "Lama dell'anima" Enciclopedia with name 'lama' 'anima' 'lame' 'psichiche' 'psichica' 'rinfodera', icat IC_SUB, icl CL_LADRO, isub 4, ilv 3,
  testo "Lame psichiche: senza armi in mano (RINFODERA) attacchi con una lama psichica, 1d6 danni psichici con Destrezza o Forza, valida per l'Attacco furtivo. Dopo averla usata, ASSALTO (azione bonus) colpisce con una seconda lama da 1d4. IMPUGNA un'arma per tornare a usarla.";
VoceInfo "Evocatore" Enciclopedia with name 'evocatore' 'potente', icat IC_SUB, icl CL_MAGO, isub 1, ilv 3,
  testo "Trucchetto potente (3°): i trucchetti d'attacco che mancano infliggono comunque metà danni. Evocazione potenziata (6°): aggiungi l'Intelligenza ai danni dei tuoi incantesimi di evocazione.";
VoceInfo "Abiuratore" Enciclopedia with name 'abiuratore' 'interdizione' 'scudo' 'arcano', icat IC_SUB, icl CL_MAGO, isub 2, ilv 3,
  testo "Interdizione arcana: la prima volta che lanci Scudo, Armatura magica o Protezione dal bene e dal male dopo un riposo lungo crei uno scudo arcano con 2 × livello + Intelligenza PF che assorbe i danni prima di te; le abiurazioni successive lo ricaricano (di più dal 6°).";
VoceInfo "Divinatore" Enciclopedia with name 'divinatore' 'presagio' 'presagi', icat IC_SUB, icl CL_MAGO, isub 3, ilv 3,
  testo "Presagio (3°): dopo ogni riposo lungo tiri due d20; PRESAGIO li mostra e PRESAGIO 1 o 2 sostituisce il tuo prossimo tiro di d20 con quel valore. Divinazione esperta (6°): una volta per riposo lungo, lanciando un incantesimo di 2° livello o superiore recuperi uno slot di 1°.";
VoceInfo "Illusionista" Enciclopedia with name 'illusionista' 'illusione' 'illusioni', icat IC_SUB, icl CL_MAGO, isub 4, ilv 3,
  testo "Illusioni migliorate (3°): ILLUSIONE <nemico>, azione bonus, lo distrae e il tuo prossimo attacco contro di lui ha vantaggio; usi pari all'Intelligenza. Creature fantasmatiche (6°): l'illusione infligge anche 1d8 + Intelligenza danni psichici.";
VoceInfo "Giuramento di Devozione" Enciclopedia with name 'giuramento' 'devozione' 'sacra', icat IC_SUB, icl CL_PALADINO, isub 1, ilv 3,
  testo "ARMA SACRA (azione, Incanalare divinità): fino alla fine del combattimento aggiungi il Carisma ai tiri per colpire. Conosci anche Protezione dal bene e dal male.";
VoceInfo "Giuramento di Gloria" Enciclopedia with name 'giuramento' 'gloria', icat IC_SUB, icl CL_PALADINO, isub 2, ilv 3,
  testo "Punizione ispiratrice: dopo una Punizione divina puoi spendere Incanalare divinità per ottenere 2d8 + livello PF temporanei. Atleta impareggiabile: vantaggio alle prove di Atletica. Conosci anche Dardo tracciante.";
VoceInfo "Giuramento degli Antichi" Enciclopedia with name 'giuramento' 'antichi' 'collera', icat IC_SUB, icl CL_PALADINO, isub 3, ilv 3,
  testo "COLLERA della natura (azione, Incanalare divinità): i nemici entro 4,5 metri che falliscono un TS su Forza restano intrappolati da rampicanti (rallentati e con svantaggio al loro prossimo attacco, mentre il tuo prossimo attacco contro di loro ha vantaggio).";
VoceInfo "Giuramento di Vendetta" Enciclopedia with name 'giuramento' 'vendetta' 'voto', icat IC_SUB, icl CL_PALADINO, isub 4, ilv 3,
  testo "VOTO <nemico> (azione bonus, Incanalare divinità): vantaggio a tutti i tuoi attacchi contro quel nemico fino alla fine del combattimento. Conosci anche Blocca persone.";
VoceInfo "Artigliere" Enciclopedia with name 'artigliere' 'cannone' 'occulto', icat IC_SUB, icl CL_ARTEFICE, isub 1, ilv 3,
  testo "Cannone occulto: CREA CANNONE (azione; gratuito una volta per riposo lungo, poi uno slot) e SPARA (azione bonus). Lanciafiamme: 2d8 fuoco ai nemici vicini (TS su Destrezza). Balista: attacco 2d8 forza che respinge. Protettore: 1d8 + Intelligenza PF temporanei. Incantesimi sempre pronti: Scudo e Onda tonante; al 5° Frantumare e Raggio rovente. Arma da fuoco arcana (5°): +1d8 ai danni dei tuoi incantesimi.";
VoceInfo "Alchimista" Enciclopedia with name 'alchimista' 'elisir', icat IC_SUB, icl CL_ARTEFICE, isub 2, ilv 3,
  testo "Elisir sperimentale: dopo ogni riposo lungo prepari un elisir (due dal 5°) con un effetto a caso: guarigione (2d4 + Intelligenza PF), resilienza (+1 CA) o audacia (Benedizione). BEVI ELISIR è un'azione bonus. Incantesimi sempre pronti: Parola guaritrice e Raggio di infermità; al 5° Freccia acida di Melf e Sfera infuocata. Sapiente alchimista (5°): +Intelligenza ai danni da fuoco, acido e veleno e alle cure dei tuoi incantesimi.";
VoceInfo "Armaiolo" Enciclopedia with name 'armaiolo' 'corazzato' 'armatura' 'arcana' 'modello' 'guardiano' 'infiltrato' 'guanti' 'tonanti' 'campo' 'lanciatore', icat IC_SUB, icl CL_ARTEFICE, isub 3, ilv 3,
  testo "Competenza nelle armature pesanti e negli strumenti da fabbro. L'armatura che indossi diventa arcana (senza armatura vera vale come una corazza: 14 + Destrezza fino a +2); senza armi in mano (RINFODERA) combatti con la sua arma speciale usando l'Intelligenza. Modello Guardiano: guanti tonanti (1d8 tuono in mischia) e CAMPO difensivo (azione bonus: PF temporanei pari al livello, usi pari al bonus di competenza). Modello Infiltrato: lanciatore di fulmini (1d6 fulmine a distanza, +1d6 una volta per turno), +1,5 metri di velocità e vantaggio alla Furtività. Cambi modello dopo un riposo (MODELLO GUARDIANO / MODELLO INFILTRATO). Incantesimi sempre pronti: Dardo incantato e Onda tonante; al 5° Immagine speculare e Frantumare, più l'Attacco extra.";
VoceInfo "Fabbro da battaglia" Enciclopedia with name 'fabbro' 'battaglia' 'difensore' 'acciaio', icat IC_SUB, icl CL_ARTEFICE, isub 4, ilv 3,
  testo "Pronto alla battaglia: competenza nelle armi da guerra, e con le armi magiche (infuse o incantate) puoi usare l'Intelligenza. Difensore d'acciaio: alla fine di ogni tuo turno attacca un nemico (competenza + Intelligenza a colpire, 1d8 + competenza danni da forza). Incantesimi sempre pronti: Eroismo e Scudo; al 5° Punizione marchiante, più l'Attacco extra.";
