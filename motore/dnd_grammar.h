! ==========================================================================
!  dnd_grammar.h  -  Verbi del motore D&D (includere dopo "forgialinguag")
! ==========================================================================
! ==========================================================================
Extend 'attacca' replace
    *                                   -> Fight
    * noun                              -> Fight
    * noun 'con'/'col' held             -> Fight;

Extend only 'lancia' first
    * scope=SpellScope                  -> Cast
    * scope=SpellScope 'contro'/'su'/'sul'/'sulla'/'sullo'/'a'/'al'/'allo'/'alla'/'verso' noun -> Cast
    * held 'contro'/'su'/'sul'/'sulla'/'sullo'/'sull^'/'addosso'/'verso'/'a'/'ad'/'al'/'allo'/'alla'/'all^'/'ai'/'agli' creature -> ThrowAt;

Extend only 'versa' first
    * noun                              -> Empty
    * held 'contro'/'su'/'sul'/'sulla'/'sullo'/'sull^'/'addosso'/'a'/'al'/'allo'/'alla'/'all^' creature -> ThrowAt;

Verb 'scaglia' 'getta' 'spruzza'
    * held                              -> Drop
    * held 'contro'/'su'/'sul'/'sulla'/'sullo'/'sull^'/'addosso'/'verso'/'a'/'ad'/'al'/'allo'/'alla'/'all^'/'ai'/'agli' creature -> ThrowAt;

Verb 'incanta' 'evoca'
    * scope=SpellScope                  -> Cast
    * scope=SpellScope 'contro'/'su'/'sul'/'sulla'/'sullo'/'a'/'al'/'allo'/'alla'/'verso' noun -> Cast;

Verb 'slot' * number -> Upcast;

Verb 'schivati' 'schiva' 'difenditi'    * -> Dodge;
Verb 'disimpegnati' 'disimpegno'        * -> Disengage;
Verb 'scatta' 'scatto'                  * -> Dash;
Verb 'nasconditi' 'furtivo' 'furtivamente' * -> Hide;
Verb 'scoperto' 'visibile'              * -> Unsneak;
Verb 'arretra' 'allontanati' 'indietreggia' 'ritirati' * -> Retreat;
Verb 'passa' 'p//'                      * -> Pass;
Verb 'impugna' 'brandisci' 'imbraccia'  * held -> Wield;

Extend only 'spingi' first
    * creature                          -> Shove;

Verb 'ira' 'infuriati'                  * -> Rage;
Verb 'irruento' 'irruenza'              * -> Reckless;
Verb 'recupera'                         * 'energie' -> SecondWind;
Verb 'azione'                           * 'impetuosa' -> ActionSurge;
Verb 'mira'                             * -> SteadyAim * 'stabile' -> SteadyAim;
Verb 'imponi'
    * 'le' 'mani'                       -> LayOnHands
    * 'mani'                            -> LayOnHands;
Extend 'soffia' first
    *                                   -> Breath
    * 'contro'/'su'/'verso'/'a'/'al'/'allo'/'alla' creature -> Breath;
Verb 'adrenalina'                       * -> Adrenaline;
Verb 'scintilla'
    * 'divina'                          -> DivineSpark
    * 'divina' 'su'/'contro'/'a'/'al'/'allo'/'alla' creature -> DivineSpark;
Verb 'scaccia'
    *                                   -> TurnUndead
    * topic                             -> TurnUndead;
Verb 'preserva'                         * 'vita' -> PreserveLife;
Verb 'arma'                             * 'sacra' -> SacredWeapon;
Verb 'senso'                            * 'divino' -> DivineSense;
Verb 'crea'                             * 'cannone' -> CannonCreate;
Verb 'spara'
    *                                   -> CannonFire
    * creature                          -> CannonFire
    * 'contro'/'a'/'al'/'allo'/'alla' creature -> CannonFire;

Verb meta 'scheda' 'personaggio' 'pg'   * -> Sheet;
Verb meta 'incantesimi' 'magie'         * -> SpellList;
Verb meta 'condizioni' 'stato'          * -> Conditions;
Verb meta 'bonus' 'azioni'              * -> BonusList;
Verb meta 'aiuto' 'regole' 'comandi' 'help' * -> Help;

Verb 'riposa' 'riposati' 'riposo'
    *                                   -> ShortRest
    * 'breve'                           -> ShortRest
    * 'lungo'                           -> LongRest;
Extend 'dormi' replace
    *                                   -> LongRest;

Verb 'intimidisci' 'minaccia' 'intimidire' 'intimidirli' 'intimidiscili' 'minacciali' 'minacciare'
    *                                   -> Intimidate
    * creature                          -> Intimidate;
Verb 'persuadi' 'convinci' 'persuadere' 'persuaderli' 'persuadili' 'convincere' 'convincerli' 'convincili'
    *                                   -> Persuade
    * creature                          -> Persuade;
Verb 'inganna' 'imbroglia' 'ingannare' 'ingannarli' 'ingannali' 'imbrogliali'
    *                                   -> Deceive
    * creature                          -> Deceive;
Verb 'pagare' 'pagarli' 'pagali' 'corrompi' 'corrompere' 'corromperli'
    *                                   -> Bribe
    * creature                          -> Bribe;
Verb 'parlare' 'parlargli' 'parlagli' 'parlaci'
    *                                   -> TalkTo
    * 'a'/'ad'/'al'/'allo'/'alla'/'ai'/'agli'/'alle'/'con'/'col' creature -> TalkTo;
Extend 'parla' first
    *                                   -> TalkTo
    * 'a'/'ad'/'al'/'allo'/'alla'/'ai'/'agli'/'alle'/'con'/'col' creature -> TalkTo
    * creature                          -> TalkTo;
Extend 'saluta' first
    *                                   -> TalkTo
    * creature                          -> TalkTo;
Verb 'conversa' 'chiacchiera'
    *                                   -> TalkTo
    * 'con'/'col' creature              -> TalkTo;
Extend only 'paga' first
    *                                   -> Bribe
    * creature                          -> Bribe
    * 'il'/'i' creature                 -> Bribe;
! (niente righe con più di tre parole fisse di seguito: mandano in loop il parser)
! DAI UNA MONETA A ZUGGA, DAI 5 MONETE A SKARN, OFFRI DEL DENARO ALL'ORCO
Extend 'dai' first
    * 'moneta'/'monete'/'oro'/'soldi'/'denaro'/'mo'/'soldo' 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature -> Bribe
    * 'una'/'delle'/'dei'/'le'/'l^'/'il'/'qualche'/'del'/'un'/'mie' 'moneta'/'monete'/'oro'/'soldi'/'denaro'/'mo'/'soldo' 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature -> Bribe
    * number 'moneta'/'monete'/'oro'/'soldi'/'denaro'/'mo'/'soldo' 'a//'/'ad'/'al'/'allo'/'all^'/'alla'/'ai'/'agli'/'alle' creature -> Bribe
    * 'moneta'/'monete'/'oro'/'soldi'/'denaro'/'mo'/'soldo' -> Bribe
    * 'una'/'delle'/'dei'/'le'/'l^'/'il'/'qualche'/'del'/'un'/'mie' 'moneta'/'monete'/'oro'/'soldi'/'denaro'/'mo'/'soldo' -> Bribe;
Extend only 'scassina' first
    * noun                              -> PickLock;
Extend 'cerca' first
    *                                   -> SearchTraps
    * 'trappole'/'trappola'             -> SearchTraps
    * 'le' 'trappole'                   -> SearchTraps;
Extend 'esamina' first
    * 'pavimento'/'lastre'/'pietre'     -> SearchTraps
    * 'il' 'pavimento'                  -> SearchTraps;
Verb 'disinnesca'                       * -> Disarm * noun -> Disarm;
Verb 'scavalca' 'aggira'                * noun -> TrapJump * -> TrapJump;
Verb 'padroneggia' 'esercitati'
    * held                              -> Master
    * 'con'/'col' held                  -> Master;
Extend 'scendi' first
    *                                   -> StairsDown
    * 'giu'                             -> StairsDown
    * 'scale'/'scala'/'gradini'/'scalinata' -> StairsDown
    * 'le'/'la'/'i'/'per'/'dalle'/'dalla' 'scale'/'scala'/'gradini'/'scalinata' -> StairsDown
    * 'nel'/'nello'/'nella'/'in'/'dentro' noun -> Enter
    * 'giu' 'nel'/'nello'/'nella'/'in' noun -> Enter;
Verb 'scendo' 'scendere'
    *                                   -> StairsDown
    * 'scale'/'scala'/'gradini'/'scalinata' -> StairsDown
    * 'le'/'la'/'i'/'per' 'scale'/'scala'/'gradini'/'scalinata' -> StairsDown
    * 'nel'/'nello'/'nella'/'in' noun   -> Enter;
Extend 'sali' first
    *                                   -> StairsUp
    * 'scale'/'scala'/'gradini'/'scalinata' -> StairsUp
    * 'le'/'la'/'i'/'per'/'sulle'/'sulla' 'scale'/'scala'/'gradini'/'scalinata' -> StairsUp;
Verb 'salgo' 'salire'
    *                                   -> StairsUp
    * 'scale'/'scala'/'gradini'/'scalinata' -> StairsUp
    * 'le'/'la'/'i'/'per' 'scale'/'scala'/'gradini'/'scalinata' -> StairsUp;
Verb 'perquisisci' 'saccheggia' 'depreda' 'spoglia' * noun -> Search;
! USA IL MANTICE: le cose fisse non si prendono prima di usarle
[ ENonPortabile; return noun has static or scenery or animate || noun ofclass Meccanismo; ];
Verb 'usa' 'applica' 'adopera'
    * noun=ENonPortabile                -> Use
    * held                              -> Use
    * held 'su'/'sul'/'sulla'/'sullo'/'sull^'/'con'/'col'/'per'/'contro'/'nella'/'nel'/'nello'/'nell^'/'in' noun -> UseOn;
Verb 'spezza' 'distruggi' 'frantuma' 'forza' 'scardina' 'sfascia'
    * noun                                                  -> BreakObj
    * noun 'con'/'col' held                                 -> BreakObj;

! Routine che il gioco può definire
Stub Epilogo 0;

! --- Sottoclassi -------------------------------------------------------
Verb 'voto' 'giura'                     * -> Voto * 'contro' noun -> Voto * noun -> Voto;
Verb 'collera'                          * -> Collera * 'della' 'natura' -> Collera;
Verb 'splendore'                        * -> Splendore * 'dell^' 'alba' -> Splendore;
Verb 'duplicita' 'duplicità' 'duplicato' * -> Duplicita;
Verb 'assalto'                          * -> Assalto * noun -> Assalto;
Verb 'raffica'                          * -> Raffica * 'di' 'colpi' -> Raffica * noun -> Raffica * 'contro' noun -> Raffica;
Verb 'difesa'                           * -> DifesaPaziente * 'paziente' -> DifesaPaziente;
Verb 'vento'                            * -> Vento;
Verb 'risana' 'risanati'                * -> Risana;
Verb 'ombra' 'ombre'                    * -> Ombra;
Verb 'balzo'                            * -> Balzo * noun -> Balzo * 'contro'/'verso' noun -> Balzo;
Verb 'elementi'                         * -> Elementi * 'elementale' -> Elementi;
Verb 'sintonia'
    *                                   -> Sintonia
    * 'elementale'                      -> Elementi
    * 'con'/'col'/'coi' held            -> Sintonizza;
Verb 'sintonizza' 'sintonizzati' 'sintonizzarsi'
    *                                   -> Sintonia
    * held                              -> Sintonizza
    * 'con'/'col'/'coi'/'a'/'al'/'alla'/'all^'/'ai'/'agli'/'alle' held -> Sintonizza;
Verb 'desintonizza'    ! vale anche DESINTONIZZATI: il dizionario guarda le prime 12 lettere
    * held                              -> Desintonizza
    * 'da'/'dal'/'dallo'/'dalla'/'dall^'/'dai'/'dagli'/'dalle' held -> Desintonizza;
Verb 'esplosione'                       * -> Esplosione * noun -> Esplosione * 'elementale' -> Esplosione * 'contro' noun -> Esplosione;
Verb 'bestia'                           * -> Bestia * noun -> Bestia * 'contro' noun -> Bestia;
Verb 'preda'                            * -> Preda;
Verb 'legame'                           * -> Legame * noun -> Legame * 'con' noun -> Legame;
Verb 'suppliche' 'supplica'             * -> Suppliche * 'occulte' -> Suppliche;
Verb 'scaltrezza'                       * -> Scaltrezza * 'magica' -> Scaltrezza;
Verb 'presagio' 'presagi'               * -> Presagio * number -> Presagio;
Verb 'illusione'                        * -> Illusione * noun -> Illusione;
Verb 'campo'                            * -> Campo * 'difensivo' -> Campo;
Verb 'modello'                          * -> Modello * 'guardiano' -> ModelloG * 'infiltrato' -> ModelloI;
Verb 'infondi'                          * -> Infondi * topic -> Infondi;
Verb 'infusioni'                        * -> Infusioni;
Verb 'suona'                            * noun -> Use;
Verb 'omuncolo'                         * -> Omuncolo * 'contro' noun -> Omuncolo * 'attacca' noun -> Omuncolo * noun -> Omuncolo;
Verb 'riscalda'                         * -> Riscalda * 'il' 'metallo' -> Riscalda * 'metallo' -> Riscalda;
Verb 'pietra' 'sassolino'               * -> Pietra * 'contro' noun -> Pietra * noun -> Pietra;
Verb 'sentiero'                         * -> Sentiero * 'tortuoso' -> Sentiero;
Verb 'ricarica'                         * -> Ricarica * 'anello'/'slot' -> Ricarica;
Verb 'sfera'                            * -> Sfera * 'contro' noun -> Sfera * noun -> Sfera;
Extend 'prega' first                    * -> Prega;
Verb 'rinfodera' 'disarmati'           * -> Sheathe * held -> Sheathe;
Verb 'info' 'spiega' 'spiegami'           * -> InfoList * 'su'/'sul'/'sulla'/'sullo'/'sui'/'sugli'/'sulle' topic -> Info * topic -> Info;

! --- Sinonimi e modi di dire ---------------------------------------------
Extend 'cerca' * noun                   -> Search;
Extend 'guarda' first * 'intorno'/'attorno'   -> Look * 'in' 'giro' -> Look;
Verb 'guardati'                         * 'intorno'/'attorno' -> Look * 'in' 'giro' -> Look;
Verb 'osserva' 'ispeziona' 'scruta' 'ammira' = 'guarda';
Verb 'perlustra' 'esplora' 'rovista'
    *                                   -> SearchTraps
    * noun                              -> Search;
Verb 'piglia' 'acchiappa' = 'prendi';
Verb 'deponi' 'appoggia' 'molla' = 'posa';
Verb 'spalanca' = 'apri';
Verb 'sfila' 'leva' 'togliti' 'sfilati' = 'togli';
Verb 'mettiti' 'infilati'
    * held                              -> Wear
    * 'al' 'riparo'                     -> Hide;
Verb 'riponi'
    * held                              -> Sheathe
    * multiexcept 'dentro'/'in'/'nel'/'nello'/'nell^'/'nella'/'negli'/'nelle'/'nei' noun -> Insert
    * multiexcept 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'sopra' noun -> PutOn;
Verb 'equipaggia' 'sfodera' 'sguaina' 'estrai'
    * held                              -> Wield;
Verb 'ferisci' 'aggredisci' 'assali' 'trafiggi' 'pugnala' 'affronta' = 'attacca';
Verb 'interroga'                        * creature -> TalkTo;
Verb 'prosegui' 'procedi' 'raggiungi' 'dirigiti' 'incamminati' 'spostati' = 'vai';
Verb 'torna' 'ritorna'
    *                                   -> VagueGo
    * 'indietro'                        -> VagueGo
    * noun=ADirection                   -> Go
    * 'a'/'ad'/'verso' noun=ADirection  -> Go;
Verb 'scappa' 'fuggi'
    *                                   -> Fuggi
    * 'via'                             -> Fuggi
    * noun=ADirection                   -> Go
    * 'a'/'ad'/'verso' noun=ADirection  -> Go;
Verb 'dove'                             * topic -> Look;
Verb 'cosa' 'che'
    * 'vedo'                            -> Look
    * 'ho'/'porto'                      -> Inv
    * 'posso' 'fare'                    -> Help
    * 'cosa' 'vedo'                     -> Look;
Verb meta 'chi'                         * 'sono' -> Sheet;

[ FuggiSub;
    print "Da che parte? ";
    if (in_combat) print "Scrivi una direzione per uscire dalla stanza, oppure ARRETRA per allontanarti dai nemici.^";
    else print "Scrivi una direzione.^";
];
