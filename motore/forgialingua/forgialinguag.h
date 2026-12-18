! ==============================================================================
!   FORGIA LINGUA  -  Grammatica italiana
!
!   Va inclusa dopo "verblib", al posto di "grammar":   Include "forgialinguag";
!
!   Copyright (c) 2026 Cosimo Davide Viggiano.  Licenza MIT (vedi LICENZA.txt).
! ==============================================================================

System_file;

#Ifdef      LIBRARY_STAGE;
#Iffalse    LIBRARY_STAGE >= AFTER_GRAMMAR;
#Iftrue     LIBRARY_STAGE == AFTER_VERBLIB;

! ------------------------------------------------------------------------------
!   Comandi di servizio
! ------------------------------------------------------------------------------

Verb meta 'breve' 'brief' 'normale' 'normal'
    *                                           -> LMode1;
Verb meta 'esteso' 'estesa' 'lungo' 'verbose' 'long'
    *                                           -> LMode2;
Verb meta 'brevissimo' 'superbrief' 'short' 'corto'
    *                                           -> LMode3;
Verb meta 'modalità' 'modalita'
    * 'breve'/'normale'                         -> LMode1
    * 'estesa'/'lunga'                          -> LMode2
    * 'brevissima'/'corta'                      -> LMode3;
Verb meta 'avvisi' 'notifica' 'notify'
    *                                           -> NotifyOn
    * 'si'/'sì'/'on'                            -> NotifyOn
    * 'no'/'off'                                -> NotifyOff;
Verb meta 'pronomi' 'pronouns' 'nouns'
    *                                           -> Pronouns;
Verb meta 'fine' 'basta' 'quit' 'q//' 'uscire'
    *                                           -> Quit;
Verb meta 'registra' 'recording'
    *                                           -> CommandsOn
    * 'si'/'sì'/'on'                            -> CommandsOn
    * 'no'/'off'                                -> CommandsOff;
Verb meta 'rileggi' 'replay'
    *                                           -> CommandsRead;
Verb meta 'ricomincia' 'riavvia' 'restart'
    *                                           -> Restart;
Verb meta 'carica' 'riprendi' 'restore' 'load'
    *                                           -> Restore;
Verb meta 'salva' 'save'
    *                                           -> Save;
Verb meta 'punteggio' 'punti' 'score'
    *                                           -> Score
    * 'completo'/'dettagliato'                  -> FullScore;
Verb meta 'dettagli' 'fullscore' 'full'
    *                                           -> FullScore;
Verb meta 'trascrizione' 'script' 'transcript'
    *                                           -> ScriptOn
    * 'si'/'sì'/'on'                            -> ScriptOn
    * 'no'/'off'                                -> ScriptOff;
Verb meta 'noscript' 'unscript'
    *                                           -> ScriptOff;
Verb meta 'verifica' 'verify'
    *                                           -> Verify;
Verb meta 'versione' 'version' 'crediti'
    *                                           -> Version;

#Ifndef NO_PLACES;
Verb meta 'oggetti' 'objects'
    *                                           -> Objects
    * 'esteso'                                  -> ObjectsTall
    * 'compatto'                                -> ObjectsWide;
Verb meta 'luoghi' 'posti' 'places'
    *                                           -> Places
    * 'esteso'                                  -> PlacesTall
    * 'compatto'                                -> PlacesWide;
#Endif; ! NO_PLACES

! Comandi di prova (solo con -D): restano in inglese come nella libreria
#Ifdef DEBUG;
Verb meta 'actions'
    *                                           -> ActionsOn
    * 'on'                                      -> ActionsOn
    * 'off'                                     -> ActionsOff;
Verb meta 'changes'
    *                                           -> ChangesOn
    * 'on'                                      -> ChangesOn
    * 'off'                                     -> ChangesOff;
Verb meta 'gonear'
    * anynumber                                 -> GoNear
    * noun                                      -> GoNear;
Verb meta 'goto'
    * anynumber                                 -> Goto;
Verb meta 'random'
    *                                           -> Predictable;
Verb meta 'routines' 'messages'
    *                                           -> RoutinesOn
    * 'on'                                      -> RoutinesOn
    * 'verbose'                                 -> RoutinesVerbose
    * 'off'                                     -> RoutinesOff;
Verb meta 'scope'
    *                                           -> Scope
    * anynumber                                 -> Scope
    * noun                                      -> Scope;
Verb meta 'showdict' 'dict'
    *                                           -> ShowDict
    * topic                                     -> ShowDict;
Verb meta 'showobj'
    *                                           -> ShowObj
    * anynumber                                 -> ShowObj
    * multi                                     -> ShowObj;
Verb meta 'showverb'
    * special                                   -> ShowVerb;
Verb meta 'timers' 'daemons'
    *                                           -> TimersOn
    * 'on'                                      -> TimersOn
    * 'off'                                     -> TimersOff;
Verb meta 'trace'
    *                                           -> TraceOn
    * number                                    -> TraceLevel
    * 'on'                                      -> TraceOn
    * 'off'                                     -> TraceOff;
Verb meta 'abstract'
    * anynumber 'to' anynumber                  -> XAbstract
    * noun 'to' noun                            -> XAbstract;
Verb meta 'purloin'
    * anynumber                                 -> XPurloin
    * multi                                     -> XPurloin;
Verb meta 'tree'
    *                                           -> XTree
    * anynumber                                 -> XTree
    * noun                                      -> XTree;
#Ifdef TARGET_GLULX;
Verb meta 'glklist'
    *                                           -> Glklist;
#Endif; ! TARGET_
#Endif; ! DEBUG

! ------------------------------------------------------------------------------
!   Filtri dei token
! ------------------------------------------------------------------------------

[ ADirection; if (noun in Compass) rtrue; rfalse; ];
[ NotPlayer; if (noun ~= player) rtrue; rfalse; ];
[ IsPlayer; if (noun == player) rtrue; rfalse; ];

! ------------------------------------------------------------------------------
!   I verbi del gioco
!   Le preposizioni compaiono in tutte le forme articolate: "metti la mela
!   nel/nello/nell'/nella/nei/negli/nelle ...".
! ------------------------------------------------------------------------------

Verb 'rispondi' 'di//' 'dici' 'dì' 'di^' 'grida' 'urla'
    * topic 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature   -> Answer
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature topic   -> Answer reverse;

Verb 'chiedi' 'domanda'
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature
      'di'/'del'/'dello'/'dell^'/'della'/'dei'/'degli'/'delle'/'su'/'sul'/'sullo'/
      'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'circa' topic                          -> Ask
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature noun     -> AskFor
    * noun 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature     -> AskFor reverse
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature 'di' topic -> AskTo
    * 'scusa'/'perdono'                                                         -> Sorry;

Verb 'rompi' 'colpisci' 'combatti' 'uccidi' 'lotta' 'sfonda' 'ammazza' 'picchia'
    * noun                                      -> Attack
    * noun 'con'/'col' held                     -> Attack;

Verb 'attacca'
    * noun                                      -> Attack
    * noun 'con'/'col' held                     -> Attack
    * noun 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' noun -> Tie;

Verb 'soffia'
    * held                                      -> Blow
    * 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' held -> Blow;

Verb 'impreca' 'bestemmia' 'maledici' 'accidenti' 'uffa'
    *                                           -> Mild
    * topic                                     -> Mild;

Verb 'merda' 'cavolo' 'dannazione'
    *                                           -> Strong;

Verb 'brucia' 'incendia'
    * noun                                      -> Burn
    * noun 'con'/'col' held                     -> Burn;

Verb 'compra' 'acquista'
    * noun                                      -> Buy;

Verb 'scala' 'sali' 'arrampicati' 'arrampica'
    * noun                                      -> Climb
    * 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra'/'per'/
      'lungo'/'a//'/'al'/'alla' noun            -> Climb;

Verb 'chiudi' 'copri' 'serra'
    * noun                                      -> Close
    * noun 'con'/'col' held                     -> Lock
    * noun 'a//' 'chiave'                       -> Lock
    * noun 'a//' 'chiave' 'con'/'col' held      -> Lock;

Verb 'blocca'
    * noun 'con'/'col' held                     -> Lock;

Verb 'consulta'
    * noun 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'circa'/
      'riguardo'/'a//'/'per' topic              -> Consult;

Verb 'taglia' 'affetta' 'sfronda' 'spacca' 'strappa'
    * noun                                      -> Cut
    * noun 'con'/'col' held                     -> Cut;

Verb 'scava'
    * noun                                      -> Dig
    * noun 'con'/'col' held                     -> Dig;

Verb 'bevi' 'trangugia' 'sorseggia'
    * noun                                      -> Drink;

Verb 'lascia' 'abbandona' 'posa'
    * multiheld                                 -> Drop
    * multiexcept 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' noun -> Insert
    * multiexcept 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> PutOn
    * multiheld 'a//' 'terra'                   -> Drop;

Verb 'lancia' 'tira'
    * noun                                      -> Pull
    * 'su' noun                                 -> Pull
    * held 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle'/'contro'/'verso'/
      'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'addosso' noun -> ThrowAt;

Verb 'mangia' 'divora'
    * noun                                      -> Eat;   ! niente presa implicita di armadi e altari

Verb 'svuota' 'versa' 'rovescia'
    * noun                                      -> Empty
    * noun 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> EmptyT
    * noun 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' noun -> EmptyT
    * noun 'a//' 'terra'                        -> Empty;

Verb 'entra' 'attraversa'
    *                                           -> GoIn
    * noun                                      -> Enter
    * 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'attraverso' noun -> Enter;

Verb 'esamina' 'x//' 'descrivi' 'controlla'
    * noun                                      -> Examine;

Verb 'esci' 'fuori' 'esterno'
    *                                           -> Exit
    * 'da'/'dal'/'dallo'/'dall^'/'dalla'/'dai'/'dagli'/'dalle'/'fuori' noun -> Exit
    * noun=ADirection                           -> Go
    * noun                                      -> Exit;

Verb 'riempi' 'colma'
    * noun                                      -> Fill
    * noun 'con'/'col'/'di'/'del'/'dello'/'dell^'/'della' noun -> Fill;

Verb 'dai' 'da' 'offri' 'porgi' 'paga' 'consegna'
    * held 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature -> Give
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature held -> Give reverse;

Verb 'vai' 'va' 'cammina' 'corri' 'avanza'
    *                                           -> VagueGo
    * noun=ADirection                           -> Go
    * 'a//'/'ad'/'verso'/'in'/'nel' noun=ADirection -> Go
    * 'fuori'/'via'                             -> Exit
    * 'dentro'                                  -> GoIn
    * 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'attraverso'/
      'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle'/'verso' noun -> Enter
    * 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> Climb
    * noun                                      -> Enter;

Verb 'in' 'dentro'
    *                                           -> GoIn;

Verb 'inserisci' 'infila'
    * multiexcept 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' noun -> Insert;

Verb 'inventario' 'inv' 'i//'
    *                                           -> Inv
    * 'esteso'                                  -> InvTall
    * 'compatto'                                -> InvWide;

Verb 'salta'
    *                                           -> Jump
    * 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> JumpOn
    * 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' noun -> JumpIn
    * 'oltre'/'al' 'di' 'la' noun               -> JumpOver
    * noun                                      -> JumpOver;

Verb 'bacia' 'abbraccia'
    * creature                                  -> Kiss;

Verb 'ascolta' 'senti'
    *                                           -> Listen
    * noun                                      -> Listen;

! L'esame va per ultimo: se nessuna riga riesce, il motore risponde in base
! all'azione dell'ultima provata ("fa solo parte dell'ambiente").
Verb 'guarda' 'l//' 'g//' 'vedi'
    *                                           -> Look
    * noun=ADirection                           -> Examine
    * 'a//'/'verso' noun=ADirection             -> Examine
    * 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'attraverso'/
      'tra'/'fra' noun                          -> Search
    * 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> Search
    * 'sotto' noun                              -> LookUnder
    * topic 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'su'/
      'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle' noun -> Consult
    * noun                                      -> Examine;

Verb 'apri' 'scopri'
    * noun                                      -> Open
    * noun 'con'/'col' held                     -> Unlock;

Verb 'sblocca' 'scassina'
    * noun 'con'/'col' held                     -> Unlock;

Verb 'sbuccia' 'pela'
    * noun                                      -> Take;

Verb 'prega'
    *                                           -> Pray;

Verb 'trascina' 'solleva' 'alza'
    * noun                                      -> Pull;

Verb 'spingi' 'premi' 'muovi'
    * noun                                      -> Push
    * noun noun=ADirection                      -> PushDir
    * noun 'a//'/'verso' noun=ADirection        -> PushDir;

Verb 'sposta' 'trasferisci'
    * noun                                      -> Push
    * noun noun=ADirection                      -> PushDir
    * noun 'a//'/'verso' noun=ADirection        -> PushDir
    * noun 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> Transfer
    * noun 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' noun -> Transfer;

Verb 'metti'
    * held                                      -> Wear
    * multiexcept 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' noun -> Insert
    * multiexcept 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> PutOn
    * 'giù'/'giu'/'giu^' multiheld              -> Drop
    * multiheld 'giù'/'giu'/'giu^'              -> Drop
    * multiheld 'a//' 'terra'                   -> Drop;

Verb 'leggi'
    * topic 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'su'/
      'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle' noun -> Consult
    * noun                                      -> Examine;

Verb 'togli' 'rimuovi'
    * worn                                      -> Disrobe
    * multi                                     -> Take
    * multiinside 'da'/'dal'/'dallo'/'dall^'/'dalla'/'dai'/'dagli'/'dalle' noun -> Remove;

Verb 'pulisci' 'strofina' 'spolvera' 'lucida' 'lustra'
    * noun                                      -> Rub;

Verb 'cerca' 'fruga' 'trova'
    * noun                                      -> Search
    * 'sotto' noun                              -> LookUnder
    * 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'tra'/'fra' noun -> Search
    * topic 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'tra'/'fra' noun -> Consult;

Verb 'imposta' 'regola'
    * noun                                      -> Set
    * noun 'a//'/'su'/'sul'/'sulla' special     -> SetTo;

Verb 'mostra' 'presenta'
    * held 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature -> Show
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature held -> Show reverse;

Verb 'canta' 'fischia'
    *                                           -> Sing;

! SIEDITI da solo: senza un posto su cui sedersi non si esce da niente
[ SiediSub; if (parent(player) ~= location) "Sei già sistemato."; "Qui non c'è niente su cui metterti comodo."; ];

Verb 'siedi' 'siediti' 'sdraiati' 'stenditi' 'stai'
    *                                           -> Siedi
    * 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> Enter
    * 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle' noun -> Enter
    * 'a//'/'al'/'alla' noun                    -> Enter;

Verb 'alzati'
    *                                           -> Exit;

Verb 'dormi' 'sonnecchia'
    *                                           -> Sleep;

Verb 'annusa' 'odora'
    *                                           -> Smell
    * noun                                      -> Smell;

Verb 'scusa' 'scusami' 'perdono' 'spiacente'
    *                                           -> Sorry;

Verb 'schiaccia' 'spremi' 'stringi'
    * noun                                      -> Squeeze;

Verb 'nuota' 'tuffati'
    *                                           -> Swim
    * 'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'dentro' noun -> Enter;

Verb 'calati' 'buttati' 'gettati'
    * 'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'dentro'/'giù'/'giu' noun -> Enter
    * 'giù'/'giu' 'in'/'nel'/'nello'/'nell^'/'nella'/'dentro' noun -> Enter
    * noun                                      -> Enter;

Verb 'aziona' 'avvia' 'abbassa' 'manovra'
    * noun                                      -> Push;

Verb 'dondola' 'oscilla'
    * noun                                      -> Swing
    * 'su'/'sul'/'sulla'/'a//'/'al'/'alla' noun -> Swing;

Verb 'scuoti' 'agita' 'sventola'
    * noun                                      -> Wave
    * noun 'verso'/'a//'/'al'/'alla' noun       -> Wave;

Verb 'accendi' 'attiva'
    * noun                                      -> SwitchOn;

Verb 'spegni' 'disattiva'
    * noun                                      -> SwitchOff;

Verb 'prendi' 'afferra' 'raccogli' 'trasporta'
    * multi                                     -> Take
    * multiinside 'da'/'dal'/'dallo'/'dall^'/'dalla'/'dai'/'dagli'/'dalle' noun -> Remove;

Verb 'assaggia' 'gusta' 'lecca'
    * noun                                      -> Taste;

Verb 'parla'
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle'/'con'/'col' creature
      'di'/'del'/'dello'/'dell^'/'della'/'dei'/'degli'/'delle'/'su'/'sul'/'sullo'/
      'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'circa' topic -> Tell
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle'/'con'/'col' creature -> Tell;

Verb 'racconta'
    * 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature topic -> Tell
    * topic 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature -> Tell reverse;

Verb 'pensa' 'medita' 'rifletti'
    *                                           -> Think;

Verb 'lega' 'annoda' 'allaccia' 'congiungi' 'unisci' 'fissa'
    * noun                                      -> Tie
    * noun 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' noun -> Tie
    * noun 'con'/'col' noun                     -> Tie;

Verb 'tocca' 'accarezza' 'palpa' 'tasta'
    * noun                                      -> Touch;

Verb 'gira' 'ruota' 'avvita' 'svita'
    * noun                                      -> Turn;

Verb 'saluta'
    *                                           -> WaveHands
    * creature                                  -> WaveHands;

Verb 'indossa' 'vestiti' 'veste'
    * held                                      -> Wear;

Verb 'si' 'sì' 'certo'
    *                                           -> Yes;

Verb 'aspetta' 'attendi' 'z//'
    *                                           -> Wait;

Verb 'sveglia' 'svegliati' 'risvegliati'
    *                                           -> Wake
    * creature                                  -> WakeOther;

Verb 'scendi'
    *                                           -> Exit
    * 'da'/'dal'/'dallo'/'dall^'/'dalla'/'dai'/'dagli'/'dalle'/'giù' noun -> Exit
    * noun=ADirection                           -> Go
    * noun                                      -> Exit;

Verb 'fai' 'fa'
    * 'inventario'                              -> Inv
    * 'vedere' held 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature -> Show
    * 'vedere' 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature held -> Show reverse
    * 'un^'/'una' 'pausa'                       -> Wait
    * 'un' 'salto'                              -> Jump;

! ------------------------------------------------------------------------------
!   Locale della libreria 6.12.8, senza il blocco aggiunto nella 6.12 che
!   elenca il contenuto dei contenitori di scenario (e lo faceva in inglese:
!   "On the table..."): svelerebbe gli oggetti che l'autore ha nascosto.
! ------------------------------------------------------------------------------

[ Locale descin text_without_ALSO text_with_ALSO
    o p num_objs must_print_ALSO;

    ! (la 6.12.8 qui elencava anche il contenuto dei contenitori di scenario:
    !  tolto, perché svelerebbe gli oggetti che l'autore ha nascosto)

    objectloop (o in descin)
	give o ~workflag;
    num_objs = 0;
    objectloop (o in descin) {
	if (o hasnt concealed && NotSupportingThePlayer(o)) {
#Ifndef MANUAL_PRONOUNS;
	    PronounNotice(o);
#Endif;
	    if (o hasnt scenery) {
		give o workflag;
		num_objs++;
		p = initial;
		if ((o has door or container) && o has open && o provides when_open) {
		    p = when_open;
		    jump Prop_Chosen;
		}
		if ((o has door or container) && o hasnt open && o provides when_closed) {
		    p = when_closed;
		    jump Prop_Chosen;
		}
		if (o has switchable && o has on && o provides when_on) {
		    p = when_on;
		    jump Prop_Chosen;
		}
		if (o has switchable && o hasnt on && o provides when_off)
		    p = when_off;
.Prop_Chosen;
		if (o.&describe && RunRoutines(o, describe)) {
		    must_print_ALSO = true;
		    give o ~workflag;
		    num_objs--;
		    continue;
		}
		if (o.p && (o hasnt moved || p ~= initial)) {
		    new_line;
		    PrintOrRun(o, p);
		    must_print_ALSO = true;
		    give o ~workflag;
		    num_objs--;
		    if (o has supporter && child(o))
			SayWhatsOn(o);
		}
	    }
	}
    }

    if (num_objs == 0)
	return 0;
    if (actor ~= player)
	give actor concealed;
    if (text_without_ALSO) {
	new_line;
	if (must_print_ALSO)
	    print (string) text_with_ALSO, " ";
	else
	    print (string) text_without_ALSO, " ";

	WriteListFrom(child(descin), ENGLISH_BIT+RECURSE_BIT+PARTINV_BIT+TERSE_BIT+CONCEAL_BIT+WORKFLAG_BIT);
    } else {
	if (must_print_ALSO)
	    L__M(##Look, 5, descin);
	else
	    L__M(##Look, 6, descin);
    }
    if (actor ~= player)
	give actor ~concealed;
    return num_objs;
];

! ------------------------------------------------------------------------------
!   Numeri scritti in lettere: "trentadue", "centoventi", "duemila"
! ------------------------------------------------------------------------------

Array fln_testo -> 64;
Global fln_len;
Global fln_pos;

[ FLN_Prendi s  k j;
    k = s->0;
    if (fln_pos + k > fln_len) rfalse;
    for (j = 0 : j < k : j++) if (fln_testo->(fln_pos + j) ~= s->(j + 1)) rfalse;
    fln_pos = fln_pos + k;
    rtrue;
];

Array fln_parole table
    "miliardi" 1000000000 "miliardo" 1000000000 "milioni" 1000000 "milione" 1000000
    "mila" 1000 "mille" 1000 "cento" 100 "cent" 100
    "novanta" 90 "novant" 90 "ottanta" 80 "ottant" 80 "settanta" 70 "settant" 70
    "sessanta" 60 "sessant" 60 "cinquanta" 50 "cinquant" 50 "quaranta" 40 "quarant" 40
    "trenta" 30 "trent" 30 "venti" 20 "vent" 20
    "diciannove" 19 "diciotto" 18 "diciassette" 17 "sedici" 16 "quindici" 15
    "quattordici" 14 "tredici" 13 "dodici" 12 "undici" 11 "dieci" 10
    "nove" 9 "otto" 8 "sette" 7 "sei" 6 "cinque" 5 "quattro" 4 "tre" 3 "due" 2
    "uno" 1 "un" 1;

Array fln_parola -> 16;

! Legge un numero italiano scritto in lettere; 0 se non lo è.
[ FLN_Leggi num len  j c totale gruppo v trovato i s k;
    if (len < 3 || len > 63) return 0;
    fln_len = 0;
    for (j = 0 : j < len : j++) {
        c = num->j;
        if (c >= 'A' && c <= 'Z') c = c + 32;
        if (c == 'è' or 'é' or 'È' or 'É') c = 'e';
        if (c == '-' or ' ') continue;
        fln_testo->fln_len = c; fln_len++;
    }
    fln_pos = 0; totale = 0; gruppo = 0;
    while (fln_pos < fln_len) {
        trovato = false;
        for (i = 1 : i <= fln_parole-->0 : i = i + 2) {
            s = fln_parole-->i;
            k = PrintAnyToArray(fln_parola + 1, 15, s);
            fln_parola->0 = k;
            if (FLN_Prendi(fln_parola)) { v = fln_parole-->(i + 1); trovato = true; break; }
        }
        if (~~trovato) return 0;
        ! "centottanta", "centotto": la o di cento cade davanti a otto/ottanta
        if (v == 100 && k == 5 && fln_pos + 1 < fln_len && fln_testo->fln_pos == 't'
            && fln_testo->(fln_pos + 1) == 't') fln_pos--;
        if (v == 100) { if (gruppo == 0) gruppo = 1; gruppo = gruppo * 100; continue; }
        if (v >= 1000) {
            if (gruppo == 0) gruppo = 1;
            totale = totale + gruppo * v; gruppo = 0; continue;
        }
        gruppo = gruppo + v;
    }
    return totale + gruppo;
];

Object  FL_Estensione LibraryExtensions
  with  ext_parsenumber [ num len; return FLN_Leggi(num, len); ];

! ------------------------------------------------------------------------------
!   Routine vuote che il gioco può definire
! ------------------------------------------------------------------------------

[ ConTopic w;
    consult_from = wn;
    do w = NextWordStopped();
    until (w == -1 || (w == 'a//' && action_to_be == ##Answer));
    wn--;
    consult_words = wn - consult_from;
    if (consult_words == 0) return -1;
    if (action_to_be == ##Answer or ##Ask or ##Tell) {
        w = wn; wn = consult_from; parsed_number = NextWord(); wn = w;
        return 1;
    }
    return 0;
];

Default Story          0;
Default Headline       0;
Default d_obj          NULL;
Default u_obj          NULL;

Stub AfterLife         0;
Stub AfterPrompt       0;
Stub Amusing           0;
Stub BeforeParsing     0;
Stub ChooseObjects     2;
Stub DarkToDark        0;
Stub DeathMessage      0;
Stub Epilogue          0;
Stub GamePostRoutine   0;
Stub GamePreRoutine    0;
Stub InScope           1;
Stub LookRoutine       0;
Stub NewRoom           0;
Stub ObjectDoesNotFit  2;
Stub ParseNumber       2;
Stub ParserError       1;
Stub PrintTaskName     1;
Stub PrintVerb         1;
Stub TimePasses        0;
Stub UnknownVerb       1;
Stub AfterSave         1;
Stub AfterRestore      1;

#Ifdef TARGET_GLULX;
Stub HandleGlkEvent    2;
Stub IdentifyGlkObject 4;
Stub InitGlkWindow     1;
#Endif; ! TARGET_GLULX

#Ifndef PrintRank;
[ PrintRank; "."; ];
#Endif;

#Ifndef ParseNoun;
[ ParseNoun obj; obj = obj; return -1; ];
#Endif;

#Ifdef INFIX;
Include "infix";
#Endif;

Undef LIBRARY_STAGE; Constant LIBRARY_STAGE = AFTER_GRAMMAR;

#Ifnot;
Message "Errore: 'verblib' va incluso prima di 'forgialinguag'.";
#Endif;

#Ifnot;
Message "Attenzione: 'forgialinguag' incluso due volte; la seconda viene ignorata.";
#Endif;

#Ifnot;
Message "Errore: Forgia Lingua richiede la libreria Inform 6.12.";
#Endif;

! ==============================================================================
