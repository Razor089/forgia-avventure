! ==========================================================================
!  dnd_scena.h  -  Dettagli della scena
!
!  Se il giocatore nomina qualcosa che il parser non trova ("esamina le
!  torce") ma la parola compare nella descrizione della stanza o di un oggetto
!  presente, non rispondiamo "Non vedi niente del genere": la cosa c'è, è solo
!  un dettaglio dell'ambiente. Funziona per qualunque avventura, senza
!  bisogno di creare un oggetto per ogni parola; per i dettagli che meritano
!  una descrizione propria si usano oggetti "scenery" (Forgia li genera dai
!  "Dettagli della scena" della stanza).
! ==========================================================================

Constant SCENA_BUF 4000;
Array scena_testo -> SCENA_BUF;
Global scena_len = 0;

[ ScenaAggiungi obj prop  spazio n;
    if (obj == 0 || ~~(obj provides prop)) return;
    if (obj.prop == 0 or NULL) return;
    spazio = SCENA_BUF - scena_len - 2;
    if (spazio < 16) return;
    n = PrintAnyToArray(scena_testo + scena_len, spazio, obj, prop);
    if (n > spazio) n = spazio;
    scena_len = scena_len + n;
    scena_testo->scena_len = ' ';
    scena_len++;
];

[ ScenaLettera c; return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c >= 192; ];
[ ScenaMinuscola c; return glk($00A0, c); ];   ! glk_char_to_lower

! Parole troppo comuni per indicare un dettaglio
[ ScenaVuota w;
    switch (w) {
      'della', 'delle', 'dello', 'degli', 'dalla', 'dalle', 'dallo', 'dagli',
      'nella', 'nelle', 'nello', 'negli', 'sulla', 'sulle', 'sullo', 'sugli',
      'sotto', 'sopra', 'dentro', 'fuori', 'contro', 'verso', 'tutto', 'tutti':
        rtrue;
      'tutte', 'quello', 'quella', 'quelli', 'quelle', 'questo', 'questa',
      'questi', 'queste', 'ancora', 'anche', 'molto', 'poco', 'loro':
        rtrue;
    }
    rfalse;
];

! La parola i-esima del comando (posizione pos, lunghezza la nel buffer)
! compare nel testo della scena? Si confronta il prefisso comune, così
! "torcia" riconosce "torce" e "affresco" riconosce "affreschi".
[ ScenaContiene pos la  i j ld comune c1 c2;
    i = 0;
    while (i < scena_len) {
        while (i < scena_len && ~~ScenaLettera(scena_testo->i)) i++;
        j = i;
        while (j < scena_len && ScenaLettera(scena_testo->j)) j++;
        ld = j - i;
        if (ld >= 4) {
            comune = 0;
            while (comune < ld && comune < la) {
                c1 = ScenaMinuscola(scena_testo->(i + comune));
                c2 = ScenaMinuscola(buffer->(pos + comune));
                if (c1 ~= c2) break;
                comune++;
            }
            if (comune >= 4 && (comune >= la - 1 || comune >= ld - 1)) rtrue;
        }
        i = j;
    }
    rfalse;
];

[ ScenaCostruisci  o;
    scena_len = 0;
    ScenaAggiungi(location, description);
    objectloop (o in location)
        if (o ~= player && o hasnt concealed && o provides description && metaclass(o.description) == String)
            ScenaAggiungi(o, description);
];

! La parola nomina qualcosa che il giocatore vede? Allora non è lei la cosa che manca
! ("dai il vino a Mapes": Mapes c'è, e la sua descrizione dice "Mapes"; manca il vino)
[ ScenaNominaVisibile w  o;
    objectloop (o provides name)
        if (WordInProperty(w, o, name) && TestScope(o, player)) rtrue;
    rfalse;
];

! Restituisce la posizione nel buffer della parola del comando che è un
! dettaglio della scena (0 se nessuna); in scena_la la sua lunghezza.
Global scena_la = 0;
Global scena_w = 0;    ! la sua voce del dizionario (0 se non c'è)
[ ScenaParolaDelComando  n i w pos la;
    n = parse-->0;
    for (i = 2 : i <= n : i++) {
        w = parse-->(i*3 - 2);
        la = parse-->(i*3 - 1);
        pos = parse-->(i*3);
        if (la < 4) continue;
        if (w && ScenaVuota(w)) continue;
        if (w && ScenaNominaVisibile(w)) continue;
        if (ScenaContiene(pos, la)) { scena_la = la; scena_w = w; return pos; }
    }
    return 0;
];

[ ParserError pe;
    if (pe == VERB_PE) return ErroreVerbo();
    if (pe ~= CANTSEE_PE) rfalse;
    if (ErroreScena()) rtrue;
    if (refuso_parola == 0) rfalse;
    print "Non vedi nulla del genere. Intendevi «", (address) refuso_parola, "»?^";
    rtrue;
];

! Il dettaglio è una cosa che un mostro ha con sé ("un goblin che stringe un lume")? Dillo, invece di darla
! per arredo. Una chiave solo se ne parla la descrizione del mostro: "chiusa a chiave" non deve svelarla.
#Ifdef Mostro;
[ ScenaAddosso  m k;
    if (scena_w == 0) rfalse;
    objectloop (m ofclass Mostro) if (m in location && m hasnt concealed)
        objectloop (k in m) if (k provides name && WordInProperty(scena_w, k, name)) {
            if (k ofclass Chiave) {
                scena_len = 0;
                if (metaclass(m.description) == String) ScenaAggiungi(m, description);
                if (ScenaParolaDelComando() == 0) rfalse;
            }
            print (The) m;
            if (m has pluralname) print " hanno"; else print " ha";
            print " con sé ", (the) k;
            if (action_to_be == ##Take or ##Remove) print ": non basta allungare la mano";
            print ".^";
            rtrue;
        }
    rfalse;
];
#Ifnot;   ! avventure classiche: niente mostri, e ciò che portano i personaggi si vede
[ ScenaAddosso; rfalse; ];
#Endif;

! "Non vedi nulla del genere", ma la descrizione della stanza ne parla
[ ErroreScena  pos;
    if (location == thedark || location == 0) rfalse;
    ScenaCostruisci();
    if (scena_len == 0) rfalse;
    pos = ScenaParolaDelComando();
    if (pos == 0) rfalse;
    if (ScenaAddosso()) rtrue;
    switch (action_to_be) {
      ##Examine, ##Search, ##LookUnder, ##Smell, ##Listen:
        "Guardi meglio, ma non noti niente di utile: fa solo parte dell'ambiente.";
      ##Take, ##Remove, ##Pull, ##Push, ##PushDir, ##Turn:
        "Non è qualcosa che puoi prendere o spostare: fa parte dell'ambiente.";
      ##Attack, ##Fight:
        "Non serve a niente prendersela con l'ambiente.";
      ##Open, ##Close, ##Unlock, ##Lock:
        "Non c'è niente da aprire o chiudere, lì: fa solo parte dell'ambiente.";
      default:
        "È solo un dettaglio dell'ambiente: non c'è niente di utile da fare.";
    }
];
