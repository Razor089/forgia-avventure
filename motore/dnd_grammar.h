! ==========================================================================
!  dnd_grammar.h  -  Verbi del motore D&D (includere dopo "ItalianG")
! ==========================================================================
! ==========================================================================
Extend 'attacca' replace
    *                                   -> Fight
    * noun                              -> Fight
    * noun 'con'/'col' held             -> Fight;

Extend 'lancia' first
    * scope=SpellScope                  -> Cast
    * scope=SpellScope 'contro'/'su'/'sul'/'sulla'/'sullo'/'a'/'al'/'allo'/'alla'/'verso' noun -> Cast
    * held 'contro'/'su'/'sul'/'sulla'/'sullo'/'sull^'/'addosso'/'verso'/'a'/'ad'/'al'/'allo'/'alla'/'all^'/'ai'/'agli' creature -> ThrowAt;

Extend only 'versa' first
    * held 'contro'/'su'/'sul'/'sulla'/'sullo'/'sull^'/'addosso'/'a'/'al'/'allo'/'alla'/'all^' creature -> ThrowAt;

Verb 'scaglia' 'getta' 'spruzza'
    * held 'contro'/'su'/'sul'/'sulla'/'sullo'/'sull^'/'addosso'/'verso'/'a'/'ad'/'al'/'allo'/'alla'/'all^'/'ai'/'agli' creature -> ThrowAt
    * held                              -> Drop;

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
Extend only 'scassina' first
    * noun                              -> PickLock;
Extend 'cerca' first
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
Verb 'usa' 'applica' 'adopera'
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
Verb 'presagio' 'presagi'               * -> Presagio * number -> Presagio;
Verb 'illusione'                        * -> Illusione * noun -> Illusione;
Verb 'campo'                            * -> Campo * 'difensivo' -> Campo;
Extend 'prega' first                    * -> Prega;
Verb 'rinfodera' 'disarmati'           * -> Sheathe * held -> Sheathe;
Verb 'info' 'spiega' 'spiegami'           * -> InfoList * 'su'/'sul'/'sulla'/'sullo'/'sui'/'sugli'/'sulle' topic -> Info * topic -> Info;
