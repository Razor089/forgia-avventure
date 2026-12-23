! ==========================================================================
!  forgia_classica.h  -  Supporto per le avventure classiche di Forgia
!  (Inform 6.12 + Forgia Lingua, Glulx; senza le regole della quinta edizione)
!
!  Da includere dopo "parser" e "verblib". Il gioco deve:
!    - dichiarare l'array f_reaz (un byte per reazione e argomento) e
!      l'array f_uscita (un byte per uscita bloccata) prima degli oggetti;
!    - definire Epilogo() (il testo della vittoria) e Initialise;
!    - includere "forgialinguag" e poi "forgia_classicag.h" alla fine.
!  Con la costante VITTORIA_PUNTI si vince raggiungendo MAX_SCORE.
!
!  Dal motore D&D riusa soltanto il filtro italiano dei comandi
!  (dnd_parser.h) e i dettagli della scena (dnd_scena.h), che non
!  dipendono dalle regole.
! ==========================================================================

! dnd_parser.h nomina le trappole del motore D&D: qui non ce ne sono
Class Trappola with trovata 0;

Include "dnd_parser.h";
Include "dnd_scena.h";

Global uscite_n = 0;

! dnd_scena.h nomina l'azione del motore D&D: qui non c'è
[ FightSub; <<Attack noun>>; ];

! --- Punti e finali --------------------------------------------------------

[ Guadagna n;
    if (n <= 0) return;
    score = score + n;
    #Ifdef VITTORIA_PUNTI;
    if (score >= MAX_SCORE && deadflag == 0) Vinci();
    #Endif;
];

[ Vinci;
    if (deadflag) return;
    Epilogo();
    deadflag = 2;
];

[ Muori; if (deadflag == 0) deadflag = 1; ];

! --- Effetti delle reazioni -------------------------------------------------

! La reazione k può avvenire? (una_volta: solo la prima volta; richiede: una
! cosa che il giocatore deve avere con sé; dopo: la reazione che deve essere
! già avvenuta)
[ ReazPronta k una_volta richiede dopo;
    if (una_volta && f_reaz->k) rfalse;
    if (richiede && IndirectlyContains(player, richiede) == 0) rfalse;
    if (dopo && f_reaz->dopo == 0) rfalse;
    rtrue;
];

! La reazione k non avviene solo perché manca la cosa richiesta o la
! reazione precedente
[ ReazManca k una_volta richiede dopo;
    if (una_volta && f_reaz->k) rfalse;
    if (richiede && IndirectlyContains(player, richiede) == 0) rtrue;
    if (dopo && f_reaz->dopo == 0) rtrue;
    rfalse;
];

! Segna la reazione (o l'argomento) k come avvenuta: i punti si danno una volta sola
[ ReazFatta k p;
    if (f_reaz->k) return;
    f_reaz->k = 1;
    Guadagna(p);
];

[ Appare o;
    if (o == 0) return;
    move o to real_location;
    give o ~concealed;
];

[ DaAlGiocatore o;
    if (o == 0) return;
    move o to player;
    give o ~concealed;
    ! averla in mano vale come prenderla: punti (una volta) ed eventuale vittoria
    if (o provides presa && o.presa == 0) {
        o.presa = 1;
        Guadagna(o.punti);
        if (o.vittoria) Vinci();
    }
];

[ Sparisce o;
    if (o == 0) return;
    if (o == player) return;
    remove o;
];

[ ApriUscita k; f_uscita->k = 1; ];

[ PortaIn r; if (r) PlayerTo(r); ];

! --- Elenco delle uscite in fondo alla descrizione -------------------------

[ Uscita str;
    if (uscite_n == 0) print "^^Uscite: "; else print ", ";
    uscite_n++;
    print (string) str;
];

! --- Stanze ----------------------------------------------------------------

Class Luogo
  with punti 0,
       arrivato 0,
       primo 0,
       vittoria 0,
       before [ p x;
           Go:
               ! verso una porta chiusa: «Il portone è chiuso (a chiave).»
               if (noun == 0 || noun notin compass) rfalse;
               p = noun.door_dir;
               if (p == 0) rfalse;
               x = real_location.&p;
               if (x == 0) rfalse;
               x = x-->0;
               if (metaclass(x) ~= Object || x hasnt door || x has open) rfalse;
               print (The) x, " ", (isorare) x, " chius", (genderandnumber) x;
               if (x has locked) print " a chiave";
               ".";
       ]
  has  light;

! In fondo alla descrizione: la prima volta, il testo del primo ingresso, i
! punti e (se la stanza è l'obiettivo) la vittoria.
[ ArrivoLuogo r;
    if (r.arrivato) return;
    r.arrivato = 1;
    if (r.primo) { new_line; PrintOrRun(r, primo); }
    Guadagna(r.punti);
    if (r.vittoria) Vinci();
];

! --- Porte -----------------------------------------------------------------

Class Porta
  with parse_name [; return ParseNoun(self); ],
       lato_a 0,
       lato_b 0,
       dir_a 0,
       dir_b 0,
       door_to [;
           if (real_location == self.lato_a) return self.lato_b;
           return self.lato_a;
       ],
       door_dir [;
           if (real_location == self.lato_a) return self.dir_a;
           return self.dir_b;
       ],
       ! la libreria risponde «Apri la porta.»: che si apra davvero
       after [; Unlock: give self open; ]
  has  scenery door static openable;

! --- Nomi con preposizioni: «corpo di Jafar», «tanica della squadra» --------
! (come ParseNoun di dnd_core.h, che le avventure classiche non includono)
#Ifndef ParseNoun;
[ ParseNoun obj  w n f start;
    if (obj.#name == 0) return -1;
    start = wn;
    for (::) {
        w = NextWord();
        if (w ~= 0 && WordInProperty(w, obj, name)) { n = n + f + 1; f = 0; continue; }
        ! in CHIEDI A KYNES DI LIET il «di» separa la persona dall'argomento
        if (action_to_be == ##Ask or ##AskTo or ##Tell) break;
        if (n > 0 && w == 'di' or 'da' or 'dello' or 'della' or 'dei' or 'degli' or 'con' or 'col'
            or 'il' or 'lo' or 'la' or 'l^' or 'le' or 'gli' or 'sulle' or 'd^') { f++; continue; }
        if (n > 0 && w == 'a//' or 'ad' or 'al' or 'allo' or 'alla' or 'all^' or 'ai' or 'agli' or 'alle'
            or 'del' or 'delle' or 'dell^' or 'dal' or 'dallo' or 'dalla' or 'dall^' or 'dalle') { f++; continue; }
        break;
    }
    if (n < 2) { wn = start; return -1; }
    wn = start + n;
    return n;
];
#Endif;

! --- Cose ------------------------------------------------------------------

Class Cosa
  with parse_name [; return ParseNoun(self); ],
       punti 0,
       presa 0,
       vittoria 0,
       fonte_luce 0,
       bevibile 0,
       usa_su 0,
       testo_fissa 0,
       testo_mangia 0,
       before [ fissa;
           Take, Remove:
               fissa = (self has static || self has scenery);
               if (fissa && self.testo_fissa ~= 0) { PrintOrRun(self, testo_fissa); rtrue; }
           Drink:
               if (self.bevibile) {
                   remove self;
                   if (self.testo_mangia) { PrintOrRun(self, testo_mangia); rtrue; }
                   print "Bevi ", (the) self, ".^";
                   rtrue;
               }
       ],
       after [;
           Take:
               if (self.presa == 0) {
                   self.presa = 1;
                   Guadagna(self.punti);
                   if (self.vittoria) Vinci();
               }
           Eat:
               if (self.testo_mangia) { PrintOrRun(self, testo_mangia); rtrue; }
           Unlock:
               if (self has openable) give self open;
           SwitchOn:
               if (self.fonte_luce) give self light;
           SwitchOff:
               if (self.fonte_luce) give self ~light;
       ];

! --- Personaggi ------------------------------------------------------------

! L'argomento di CHIEDI/PARLA DI contiene una di queste parole?
[ ParlaDi a b c d e f g  i w;
    wn = consult_from;
    for (i = 0 : i < consult_words : i++) {
        w = NextWord();
        if (w == 0) continue;
        if (w == a or b or c or d) rtrue;
        if (w == e or f or g) rtrue;
    }
    rfalse;
];

Class Persona
  with parse_name [; return ParseNoun(self); ],
       saluto 0,
       risposta 0,
       life [;
           Tell:
               if (consult_words == 0) {
                   if (self.saluto) { PrintOrRun(self, saluto); rtrue; }
                   print_ret (The) self, " ti guarda, in attesa che tu dica qualcosa. (Prova con CHIEDI A ", (the) self, " DI qualcosa.)";
               }
               if (self.risposta) { PrintOrRun(self, risposta); rtrue; }
           Ask, Answer:
               if (self.risposta) { PrintOrRun(self, risposta); rtrue; }
       ]
  has  animate transparent;   ! le cose che porta si vedono (prenderle: «Dubito che sarebbe d'accordo»)

! --- USA e SEGUI ------------------------------------------------------------

! USA X: prova le reazioni che vogliono X come «altra cosa» (usa_su: coppie
! oggetto, azione) con un oggetto in vista; poi l'uso naturale della cosa.
[ UsaVerso x o a;
    if (a == ##Insert or ##PutOn or ##ThrowAt or ##Give or ##Show) <(a) x o>;
    else <(a) o x>;
];

[ UsaCerca x bersaglio  i n o a;
    if (x == 0 || ~~(x provides usa_su)) rfalse;
    n = x.#usa_su / WORDSIZE;
    for (i = 0 : i + 1 < n : i = i + 2) {
        o = x.&usa_su-->i; a = x.&usa_su-->(i + 1);
        if (o == 0) continue;
        if (o == x) { <(a) x>; rtrue; }     ! un comando nuovo della cosa stessa
        if (bersaglio && (o ~= bersaglio || a == ##UseOn)) continue;
        if (TestScope(o)) { UsaVerso(x, o, a); rtrue; }
    }
    rfalse;
];

[ UseSub  o;
    if (UsaCerca(noun, 0)) rtrue;
    objectloop (o has lockable && o has locked && o provides with_key && o.with_key == noun)
        if (TestScope(o)) <<Unlock o noun>>;
    if (noun has switchable && noun hasnt on) <<SwitchOn noun>>;
    if (noun has edible) <<Eat noun>>;
    if (noun provides bevibile && noun.bevibile) <<Drink noun>>;
    if (noun has clothing && noun hasnt worn) <<Wear noun>>;
    if (noun has openable && noun hasnt open && noun hasnt locked) <<Open noun>>;
    print "Come vuoi usare ", (the) noun, "? Prova con un verbo più preciso (APRI, ACCENDI, METTI... NEL..., DAI... A...) ";
    "oppure con USA ... SU qualcosa.";
];

! USA X SU Y (la grammatica scambia gli oggetti: noun è Y, second è X)
[ UseOnSub;
    if (UsaCerca(second, noun)) rtrue;
    if (noun has container) <<Insert second noun>>;
    if (noun has supporter) <<PutOn second noun>>;
    if (noun has lockable && noun has locked) <<Unlock noun second>>;
    if (noun has animate) <<Show second noun>>;
    "Non succede niente.";
];

! METTI X SU Y / METTI X IN Y quando l'autore ha scritto la reazione «usare X su Y»:
! per il giocatore sono la stessa cosa (METTI LA RESINA SULLA CREPA = USA LA RESINA SULLA CREPA).
[ GamePreRoutine  i n;
    if ((action == ##PutOn or ##Insert) && noun && second && noun provides usa_su) {
        n = noun.#usa_su / WORDSIZE;
        for (i = 0 : i + 1 < n : i = i + 2)
            if (noun.&usa_su-->i == second && noun.&usa_su-->(i + 1) == ##UseOn) <<UseOn second noun>>;
    }
    rfalse;
];

[ SeguiSub;
    if (noun has animate) print_ret (The) noun, " non va da nessuna parte: è qui con te.";
    "Per muoverti indica una direzione: NORD, SUD, EST, OVEST, SU, GIÙ.";
];

! --- DI' «parola»: parole d'ordine e frasi da pronunciare ---------------
! Le reazioni «dire una parola» confrontano le parole del comando con un
! array (n, parola1 … parolaN) scritto dal gioco. Si salta ciò che non conta:
! virgolette, punteggiatura, articoli e preposizioni (come nelle frasi
! dell'autore, da cui il generatore le toglie).

Property individual parole_dette;
Global frase_da = 0;
Global frase_n = 0;

Array fr_vuote table
    'di//' 'del' 'della' 'dello' 'dei' 'degli' 'delle' 'da' 'dal' 'dalla' 'dallo' 'dai' 'dagli' 'dalle'
    'il' 'lo' 'la' 'i//' 'gli' 'le' 'l//' 'l^' 'un' 'uno' 'una' 'un^' 'e//' 'ed' 'con' 'in' 'nel' 'nella'
    'a//' 'al' 'alla' 'allo' 'ai' 'agli' 'alle' 'per' 'su' 'sul' 'sulla' 'd//' 'd^' 'dell^' 'all^' 'nell^' 'sull^' 'o//';

[ FraseSalta i  w c j;
    if (WordLength(i) == 1) {
        c = WordAddress(i)->0;
        if (c == 34 or 39 or 33 or 44 or 63 or 58 or 59 or 171 or 187) rtrue;
    }
    w = WordValue(i);
    if (w == 0) rfalse;
    for (j = 1 : j <= fr_vuote-->0 : j++) if (fr_vuote-->j == w) rtrue;
    rfalse;
];

[ FraseUguale arr da n  i j w;
    for (i = da : i < da + n : i++) {
        if (FraseSalta(i)) continue;
        j++;
        if (j > arr-->0) rfalse;
        w = WordValue(i);
        if (w == 'nov') w = 'no';     ! il parser legge NO come «nordovest»: qui è la risposta
        if (w ~= arr-->j) rfalse;
    }
    return j == arr-->0;
];

! Dove comincia e quanto è lunga la frase: dopo DI', DIGITA…, oppure dalla
! prima parola (APRITI SESAMO); finisce dove finisce il comando.
[ FraseCalcola  i n w;
    i = verb_wordnum;
    w = WordValue(i);
    if (w == 'rispondi' or 'di//' or 'dici' or 'dì' or 'di^' or 'grida' or 'urla'
        or 'digita' or 'componi' or 'pronuncia' or 'sussurra' or 'recita') i++;
    frase_da = i;
    n = NumberWords();
    for ( : i <= n : i++) {
        w = WordValue(i);
        if (w == './/' or THEN1__WD or THEN2__WD or THEN3__WD) break;
    }
    frase_n = i - frase_da;
];

! Token della grammatica: DI' seguito da parole senza «a qualcuno» (DI' APRITI
! SESAMO). Se c'è «a», «al», «alla»… la frase è rivolta a un personaggio e la
! riga di Answer la prende; così la libreria non sceglie da sola «(a te)».
[ FraseLibera  w n;
    while (true) {
        w = NextWordStopped();
        if (w == -1 or THEN1__WD or THEN2__WD or THEN3__WD || w == './/') { wn--; break; }
        if (w == 'a//' or 'ad' or 'al' or 'allo' or 'all^' or 'alla' or 'ai' or 'agli' or 'alle') return GPR_FAIL;
        n++;
    }
    if (n == 0) return GPR_FAIL;
    return GPR_PREPOSITION;
];

! Vero se il giocatore ha detto la frase arr (anche rivolto a un personaggio).
[ FraseDetta arr;
    if (action == ##Answer) return FraseUguale(arr, consult_from, consult_words);
    FraseCalcola();
    return FraseUguale(arr, frase_da, frase_n);
];

! DI' qualcosa senza dire a chi: prima la stanza (le sue reazioni, in before),
! poi i personaggi presenti che aspettano una parola.
[ ParolaSub  o a s r;
    FraseCalcola();
    if (frase_n == 0) "Che cosa vuoi dire? Per esempio: DI' CIAO.";
    objectloop (o in location) {
        if (~~(o provides parole_dette)) continue;
        a = action; s = sw__var; action = ##Answer; sw__var = ##Answer;
        consult_from = frase_da; consult_words = frase_n; second = o;
        r = RunLife(o, ##Answer);
        action = a; sw__var = s;
        if (r) rtrue;
    }
    "Le tue parole si perdono nel silenzio. Non succede niente.";
];

! --- Aiuto ----------------------------------------------------------------

[ AiutoSub;
    print "Scrivi che cosa vuoi fare, cominciando con un verbo: ESAMINA LA PORTA, PRENDI LA LAMPADA,
           APRI IL BAULE, METTI LA MONETA NELLA FESSURA, ACCENDI LA LAMPADA.^
           Per muoverti: NORD, SUD, EST, OVEST (o N, S, E, O), SU, GIÙ, ENTRA, ESCI.^
           Con le persone: PARLA CON IL GUARDIANO, CHIEDI AL GUARDIANO DEL FARO, DAI IL PANE AL CANE, MOSTRA LA LETTERA AL CAPITANO.^
           Per servirti di una cosa: USA LA CHIAVE, USA LA CORDA SUL PALO.^
           Altri comandi utili: GUARDA (o G), INVENTARIO (o I), CERCA, ASCOLTA, ASPETTA, PUNTI,
           SALVA, CARICA, ANNULLA, RICOMINCIA, FINE.^";
];
