! ==============================================================================
!   FORGIA LINGUA  -  File di definizione della lingua italiana
!
!   Per la libreria Inform 6.12 (Glulx e Z-machine), sorgente UTF-8: compilare con -Cu.
!   Si sceglie con l'opzione del compilatore  +language_name=forgialingua
!   e si completa con la grammatica:  Include "forgialinguag";  dopo "verblib".
!
!   Copyright (c) 2026 Cosimo Davide Viggiano.  Licenza MIT (vedi LICENZA.txt).
!
!   Scritta da zero; segue l'interfaccia dei file di lingua della libreria
!   Inform (english.h).  Racconto in seconda persona al presente.
! ==============================================================================

System_file;

#Ifndef LIBRARY_FORGIALINGUA;

Replace Locale FL_LocaleInglese;   ! ridefinita in forgialinguag.h

Constant LanguageVersion   = "Forgia Lingua 1.0";
Constant LanguageSerial    = "261211";
Constant LanguageCopyright = "(c) 2026 Cosimo Davide Viggiano";

#Ifdef TARGET_ZCODE;
Zcharacter '@`a';  Zcharacter '@`e';  Zcharacter '@'e';  Zcharacter '@`i';
Zcharacter '@`o';  Zcharacter '@`u';  Zcharacter '@`E';  Zcharacter '@`A';
#Endif;

! ------------------------------------------------------------------------------
!   Parte I.   Bussola
! ------------------------------------------------------------------------------

Class   CompassDirection
  with  number 0,
        description [;
            if (location provides compass_look && location.compass_look(self)) rtrue;
            if (self.compass_look()) rtrue;
            L__M(##Look, 7, self);
        ],
        compass_look false,
        parse_name [; return -1; ]
  has   scenery;

Object Compass "bussola" has concealed female;

#Ifndef WITHOUT_DIRECTIONS;
CompassDirection -> n_obj  "nord"      with door_dir n_to,  name 'n//' 'nord' 'settentrione';
CompassDirection -> s_obj  "sud"       with door_dir s_to,  name 's//' 'sud' 'meridione';
CompassDirection -> e_obj  "est"       with door_dir e_to,  name 'e//' 'est' 'oriente' 'levante';
CompassDirection -> w_obj  "ovest"     with door_dir w_to,  name 'o//' 'ovest' 'occidente' 'ponente' 'w//';
CompassDirection -> ne_obj "nordest"   with door_dir ne_to, name 'ne' 'nordest' 'nord-est';
CompassDirection -> nw_obj "nordovest" with door_dir nw_to, name 'no' 'nordovest' 'nord-ovest' 'nov' 'nw';
CompassDirection -> se_obj "sudest"    with door_dir se_to, name 'se' 'sudest' 'sud-est';
CompassDirection -> sw_obj "sudovest"  with door_dir sw_to, name 'so' 'sudovest' 'sud-ovest' 'sw';
CompassDirection -> u_obj  "alto"      with door_dir u_to,  name 'su' 'sopra' 'alto' 'a//' 'u//' 'soffitto' 'cielo';
CompassDirection -> d_obj  "basso"     with door_dir d_to,  name 'giù' 'giu' 'giu^' 'sotto' 'basso' 'b//' 'd//' 'pavimento' 'terra';
#Endif; ! WITHOUT_DIRECTIONS

CompassDirection -> in_obj  "dentro" with door_dir in_to,  name 'dentro' 'interno';
CompassDirection -> out_obj "fuori"  with door_dir out_to, name 'fuori' 'esterno';

! ------------------------------------------------------------------------------
!   Parte II.   Vocabolario
! ------------------------------------------------------------------------------

Constant AGAIN1__WD     = 'ancora';
Constant AGAIN2__WD     = 'rifai';
Constant AGAIN3__WD     = 'ripeti';
Constant OOPS1__WD      = 'oops';
Constant OOPS2__WD      = 'ops';
Constant OOPS3__WD      = 'correggi';
Constant UNDO1__WD      = 'annulla';
Constant UNDO2__WD      = 'annullare';
Constant UNDO3__WD      = 'undo';

Constant ALL1__WD       = 'tutto';
Constant ALL2__WD       = 'tutti';
Constant ALL3__WD       = 'ogni';
Constant ALL4__WD       = 'ognuno';
Constant ALL5__WD       = 'entrambi';
Constant AND1__WD       = 'e//';
Constant AND2__WD       = 'ed';
Constant AND3__WD       = 'e//';
Constant BUT1__WD       = 'tranne';
Constant BUT2__WD       = 'eccetto';
Constant BUT3__WD       = 'salvo';
Constant ME1__WD        = 'me';
Constant ME2__WD        = 'stesso';
Constant ME3__WD        = 'stessa';
Constant OF1__WD        = 'di';
Constant OF2__WD        = 'dei';
Constant OF3__WD        = 'degli';
Constant OF4__WD        = 'delle';
Constant OTHER1__WD     = 'altro';
Constant OTHER2__WD     = 'altra';
Constant OTHER3__WD     = 'altri';
Constant THEN1__WD      = 'poi';
Constant THEN2__WD      = 'quindi';
Constant THEN3__WD      = 'dopo';

Constant NO1__WD        = 'n//';
Constant NO2__WD        = 'no';
Constant NO3__WD        = 'nò';
Constant YES1__WD       = 's//';
Constant YES2__WD       = 'si';
Constant YES3__WD       = 'sì';

Constant AMUSING__WD    = 'curiosità';
Constant FULLSCORE1__WD = 'dettagli';
Constant FULLSCORE2__WD = 'completo';
Constant QUIT1__WD      = 'fine';
Constant QUIT2__WD      = 'esci';
Constant RESTART__WD    = 'ricomincia';
Constant RESTORE__WD    = 'carica';

! I pronomi personali; i clitici attaccati al verbo ("prendila") diventano
! queste parole già nel filtro dei comandi.
Array LanguagePronouns table

  ! parola       GNA possibili                   collegato
  !             a     i
  !             s  p  s  p
  !             mfnmfnmfnmfn

    'esso'    $$101000101000                    NULL
    'essa'    $$010000010000                    NULL
    'essi'    $$000101000101                    NULL
    'esse'    $$000010000010                    NULL
    'lui'     $$101000000000                    NULL
    'lei'     $$010000000000                    NULL
    'loro'    $$000111000000                    NULL;

Array LanguageDescriptors table

  ! parola       GNA possibili   tipo            collegato
  !             a     i
  !             s  p  s  p
  !             mfnmfnmfnmfn

    'mio'     $$101000101000    POSSESS_PK      0
    'mia'     $$010000010000    POSSESS_PK      0
    'miei'    $$000101000101    POSSESS_PK      0
    'mie'     $$000010000010    POSSESS_PK      0
    'questo'  $$101000101000    POSSESS_PK      0
    'questa'  $$010000010000    POSSESS_PK      0
    'questi'  $$000101000101    POSSESS_PK      0
    'queste'  $$000010000010    POSSESS_PK      0
    'quest^'  $$111000111000    POSSESS_PK      0
    'quello'  $$101000101000    POSSESS_PK      1
    'quella'  $$010000010000    POSSESS_PK      1
    'quell^'  $$111000111000    POSSESS_PK      1
    'quel'    $$101000101000    POSSESS_PK      1
    'quelli'  $$000101000101    POSSESS_PK      1
    'quegli'  $$000101000101    POSSESS_PK      1
    'quei'    $$000101000101    POSSESS_PK      1
    'quelle'  $$000010000010    POSSESS_PK      1
    'suo'     $$101000101000    POSSESS_PK      'lui'
    'sua'     $$010000010000    POSSESS_PK      'lei'
    'suoi'    $$000101000101    POSSESS_PK      'lui'
    'sue'     $$000010000010    POSSESS_PK      'lei'
    'loro'    $$111111111111    POSSESS_PK      'loro'
    'il'      $$101000101000    DEFART_PK       NULL
    'lo'      $$101000101000    DEFART_PK       NULL
    'la'      $$010000010000    DEFART_PK       NULL
    'l^'      $$111000111000    DEFART_PK       NULL
    'i//'     $$000101000101    DEFART_PK       NULL
    'gli'     $$000101000101    DEFART_PK       NULL
    'le'      $$000010000010    DEFART_PK       NULL
    'un'      $$101000101000    INDEFART_PK     NULL
    'uno'     $$101000101000    INDEFART_PK     NULL
    'una'     $$010000010000    INDEFART_PK     NULL
    'un^'     $$010000010000    INDEFART_PK     NULL
    'dei'     $$000101000101    INDEFART_PK     NULL
    'degli'   $$000101000101    INDEFART_PK     NULL
    'delle'   $$000010000010    INDEFART_PK     NULL
    'alcuni'  $$000101000101    INDEFART_PK     NULL
    'alcune'  $$000010000010    INDEFART_PK     NULL
    'acceso'  $$101000101000    light           NULL
    'accesa'  $$010000010000    light           NULL
    'accesi'  $$000101000101    light           NULL
    'accese'  $$000010000010    light           NULL
    'spento'  $$101000101000    (-light)        NULL
    'spenta'  $$010000010000    (-light)        NULL
    'spenti'  $$000101000101    (-light)        NULL
    'spente'  $$000010000010    (-light)        NULL;

! I numeri più comuni; tutti gli altri ("trentadue", "centoventi") li legge
! l'estensione dei numeri in forgialinguag.h.
Array LanguageNumbers table
    'uno' 1 'un' 1 'una' 1 'due' 2 'tre' 3 'quattro' 4 'cinque' 5
    'sei' 6 'sette' 7 'otto' 8 'nove' 9 'dieci' 10
    'undici' 11 'dodici' 12 'tredici' 13 'quattordici' 14 'quindici' 15
    'sedici' 16 'diciassette' 17 'diciotto' 18 'diciannove' 19 'venti' 20;

! ------------------------------------------------------------------------------
!   Parte III.   Traduzione del comando
! ------------------------------------------------------------------------------
!   Prima che il parser legga la frase:
!     - stacca la parola che segue un apostrofo ("l'ascia" -> "l' ascia");
!     - divide il verbo dal pronome attaccato, ma solo se la parola intera
!       non esiste e il resto è un verbo noto: "prendila" -> "prendi essa",
!       "dagli" -> "dai a lui", "daglielo" -> "dai esso a lui".
!   Non tocca le parole che conosce già: una frase già riscritta resta uguale.
! ------------------------------------------------------------------------------

Array fl_parola -> 40;          ! copia minuscola della parola in esame
Array fl_prova  -> 40;          ! radice da cercare nel dizionario

[ FL_Lettera c;
    return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= 192 && c <= 255);
];

[ FL_Minuscola c;
    if (c >= 'A' && c <= 'Z') return c + 32;
    if (c >= 192 && c <= 222 && c ~= 215) return c + 32;
    return c;
];

! Cerca nel dizionario i primi n caratteri di fl_prova; 0 se non c'è.
[ FL_Cerca n;
    if (n < 1) return 0;
    return DictionaryLookup(fl_prova, n);
];

[ FL_EVerbo w;
    if (w == 0) rfalse;
    if ((w->#dict_par1) & DICT_VERB) rtrue;
    rfalse;
];

! Radice verbale per i primi n caratteri di fl_parola; prova anche le forme
! con la consonante raddoppiata ("dallo" -> "da", "fallo" -> "fa").
Global fl_radice_len;     ! lunghezza della radice trovata da FL_Radice

[ FL_Radice n  j w;
    if (n < 1) return 0;
    for (j = 0 : j < n : j++) fl_prova->j = fl_parola->j;
    w = FL_Cerca(n); fl_radice_len = n;
    if (FL_EVerbo(w)) return w;
    ! "dallo" = da + llo: la prima lettera del pronome raddoppiata
    if (n >= 2 && fl_parola->(n - 1) == fl_parola->n) {
        w = FL_Cerca(n - 1); fl_radice_len = n - 1;
        if (FL_EVerbo(w)) return w;
    }
    return 0;
];

! Clitico finale della parola lunga n: restituisce la lunghezza del suffisso
! (0 se non c'è) e mette in fl_tipoclitico il codice del pronome.
Global fl_tipoclitico = 0;
Constant FLC_LO 1;  Constant FLC_LA 2;  Constant FLC_LI 3;  Constant FLC_LE 4;
Constant FLC_GLI 5; Constant FLC_GLIELO 6; Constant FLC_GLIELA 7;
Constant FLC_GLIELI 8; Constant FLC_GLIELE 9;

[ FL_Finisce n s  k j;
    k = s->0;   ! stringa di prova: lunghezza nel primo byte
    if (n <= k) rfalse;
    for (j = 0 : j < k : j++) if (fl_parola->(n - k + j) ~= s->(j + 1)) rfalse;
    rtrue;
];

Array fls_glielo -> 6 'g' 'l' 'i' 'e' 'l' 'o';
Array fls_gliela -> 6 'g' 'l' 'i' 'e' 'l' 'a';
Array fls_glieli -> 6 'g' 'l' 'i' 'e' 'l' 'i';
Array fls_gliele -> 6 'g' 'l' 'i' 'e' 'l' 'e';
Array fls_gli    -> 3 'g' 'l' 'i';
Array fls_lo     -> 2 'l' 'o';
Array fls_la     -> 2 'l' 'a';
Array fls_li     -> 2 'l' 'i';
Array fls_le     -> 2 'l' 'e';

[ FL_Clitico n;
    fl_tipoclitico = 0;
    if (FL_Finisce(n, fls_glielo)) { fl_tipoclitico = FLC_GLIELO; return 6; }
    if (FL_Finisce(n, fls_gliela)) { fl_tipoclitico = FLC_GLIELA; return 6; }
    if (FL_Finisce(n, fls_glieli)) { fl_tipoclitico = FLC_GLIELI; return 6; }
    if (FL_Finisce(n, fls_gliele)) { fl_tipoclitico = FLC_GLIELE; return 6; }
    if (FL_Finisce(n, fls_gli))    { fl_tipoclitico = FLC_GLI;    return 3; }
    if (FL_Finisce(n, fls_lo))     { fl_tipoclitico = FLC_LO;     return 2; }
    if (FL_Finisce(n, fls_la))     { fl_tipoclitico = FLC_LA;     return 2; }
    if (FL_Finisce(n, fls_li))     { fl_tipoclitico = FLC_LI;     return 2; }
    if (FL_Finisce(n, fls_le))     { fl_tipoclitico = FLC_LE;     return 2; }
    return 0;
];

Array fl_nuovo -> 64;
Global fl_nuovo_len;

[ FL_Aggiungi s  j k;
    k = s->0;
    for (j = 1 : j <= k : j++) {
        if (fl_nuovo_len >= 63) return;
        fl_nuovo->fl_nuovo_len = s->j; fl_nuovo_len++;
    }
];

Array fla_esso   -> 5 ' ' 'e' 's' 's' 'o';
Array fla_essa   -> 5 ' ' 'e' 's' 's' 'a';
Array fla_essi   -> 5 ' ' 'e' 's' 's' 'i';
Array fla_esse   -> 5 ' ' 'e' 's' 's' 'e';
Array fla_alui   -> 6 ' ' 'a' ' ' 'l' 'u' 'i';

! Sostituisce nel buffer i caratteri [pos, pos+len) con fl_nuovo.
[ FL_Sostituisci pos len  d n j;
    n = GetKeyBufLength() + WORDSIZE;
    d = fl_nuovo_len - len;
    if (d > 0 && n + d >= INPUT_BUFFER_LEN) rfalse;
    if (d > 0) for (j = n - 1 : j >= pos + len : j--) buffer->(j + d) = buffer->j;
    if (d < 0) for (j = pos + len : j < n : j++) buffer->(j + d) = buffer->j;
    for (j = 0 : j < fl_nuovo_len : j++) buffer->(pos + j) = fl_nuovo->j;
    SetKeyBufLength(GetKeyBufLength() + d);
    Tokenise__(buffer, parse);
    rtrue;
];

! Verbo con pronome attaccato, nella parola i-esima.
[ FL_Clitici i solo_ignote  at len n s w j;
    ! un verbo noto non si tocca; "dallo", "dalla" sono anche preposizioni
    ! articolate, ma a inizio comando possono solo essere "da" + pronome
    if (FL_EVerbo(WordValue(i))) rfalse;
    if (solo_ignote && FL_ENome(WordValue(i))) rfalse;
    at = WordAddress(i); len = WordLength(i);
    if (len < 4 || len > 38) rfalse;
    for (j = 0 : j < len : j++) fl_parola->j = FL_Minuscola(at->j);
    s = FL_Clitico(len);
    if (s == 0) rfalse;
    n = len - s;
    w = FL_Radice(n);
    if (w == 0) rfalse;
    ! la radice esatta trovata: si riscrive "radice + pronome"
    fl_nuovo_len = 0;
    for (j = 0 : j < fl_radice_len : j++) { fl_nuovo->fl_nuovo_len = fl_parola->j; fl_nuovo_len++; }
    switch (fl_tipoclitico) {
      FLC_LO:     FL_Aggiungi(fla_esso);
      FLC_LA:     FL_Aggiungi(fla_essa);
      FLC_LI:     FL_Aggiungi(fla_essi);
      FLC_LE:     FL_Aggiungi(fla_esse);
      FLC_GLI:    FL_Aggiungi(fla_alui);
      FLC_GLIELO: FL_Aggiungi(fla_esso); FL_Aggiungi(fla_alui);
      FLC_GLIELA: FL_Aggiungi(fla_essa); FL_Aggiungi(fla_alui);
      FLC_GLIELI: FL_Aggiungi(fla_essi); FL_Aggiungi(fla_alui);
      FLC_GLIELE: FL_Aggiungi(fla_esse); FL_Aggiungi(fla_alui);
    }
    return FL_Sostituisci(at - buffer, len);
];

! Vero se w è un verbo e non è il nome di nessun oggetto ("lancia" può
! essere anche un'arma). Il flag DICT_NOUN non basta: il compilatore lo dà
! a ogni parola citata nel codice.
[ FL_SoloVerbo w  f o;
    if (w == 0) rfalse;
    f = w->#dict_par1;
    if ((f & DICT_VERB) == 0) rfalse;
    if (FL_ENome(w)) rfalse;
    ! "i" è anche l'articolo: "prendi gli elmi, i dardi"
    for (o = 1 : o <= LanguageDescriptors-->0 : o = o + 4)
        if (LanguageDescriptors-->o == w) rfalse;
    rtrue;
];

[ FL_ENome w  o;
    objectloop (o provides name) if (WordInProperty(w, o, name)) rtrue;
    rfalse;
];

! Sostituisce la parola i ("e", "ed", ",") con un punto.
[ FL_Punto i  at j;
    at = WordAddress(i);
    at->0 = '.';
    for (j = 1 : j < WordLength(i) : j++) at->j = ' ';
];

[ LanguageToInformese  i n c p w sep;
    ! 1. spazio dopo l'apostrofo che precede una lettera
    for (i = WORDSIZE : i < WORDSIZE + GetKeyBufLength() : i++) {
        c = buffer->i;
        if (c == 39 && i + 1 < WORDSIZE + GetKeyBufLength() && FL_Lettera(buffer->(i + 1))) {
            if (GetKeyBufLength() + WORDSIZE + 1 < INPUT_BUFFER_LEN) LTI_Insert(i + 1, ' ');
        }
    }
    Tokenise__(buffer, parse);
    ! 2. pronomi attaccati al verbo, all'inizio di ogni comando
    !    ("prendi la lanterna e accendila": dopo "e" mai i nomi degli oggetti)
    n = NumberWords(); p = 1;
    for (i = 1 : i <= n : i++) {
        c = WordValue(i);
        if (p) { if (FL_Clitici(i, p == 2)) n = NumberWords(); }
        p = 0;
        if (c == ',//' or './/' or THEN1__WD or THEN2__WD or THEN3__WD) p = 1;
        if (c == AND1__WD or AND2__WD) p = 2;
    }
    ! 3. "e" e virgola davanti a un verbo (che non sia anche un nome) separano
    !    due comandi: "prendi la lanterna e accendila", "spegnila, posala".
    !    La virgola dopo il primo nome resta: "Tobia, prendi la mela".
    !    Prima di "poi" la virgola è superflua: "apri la porta, poi entra".
    n = NumberWords(); p = 1;
    for (i = 1 : i < n : i++) {
        c = WordValue(i); w = WordValue(i + 1);
        sep = false;
        if (c == AND1__WD or AND2__WD) sep = true;
        if (c == ',//') {
            if (w == THEN1__WD or THEN2__WD or THEN3__WD) {
                WordAddress(i)->0 = ' '; continue;
            }
            if (FL_EVerbo(WordValue(p))) sep = true;
        }
        if (sep) { if (FL_SoloVerbo(w)) FL_Punto(i); }
        if (c == ',//' or './/' or THEN1__WD or THEN2__WD or THEN3__WD) p = i + 1;
    }
    Tokenise__(buffer, parse);
];

! ------------------------------------------------------------------------------
!   Parte IV.   Stampa: articoli
! ------------------------------------------------------------------------------

Constant LanguageAnimateGender   = male;
Constant LanguageInanimateGender = male;

! Tre forme, decise dall'inizio del nome:
!   0  vocale (o h + vocale):              l'arco, l'hotel, un'ascia, gli elmi
!   1  s impura, z, x, y, gn, ps, pn, pt,
!      i + vocale:                         lo scudo, lo zaino, lo gnomo, lo iodio
!   2  tutte le altre consonanti:          il pugnale, la spada, i dardi
Constant LanguageContractionForms = 3;

[ FL_Vocale c;
    c = FL_Minuscola(c);
    if (c == 'a' or 'e' or 'i' or 'o' or 'u') rtrue;
    if (c >= 224 && c <= 252 && c ~= 231 or 241 or 247 or 248) rtrue;  ! vocali accentate
    rfalse;
];

[ LanguageContraction text  c0 c1;
    c0 = FL_Minuscola(text->0); c1 = FL_Minuscola(text->1);
    if (c0 == 'i' && FL_Vocale(c1) && c1 ~= 'i') return 1;  ! lo iodio, lo iato
    if (FL_Vocale(c0)) return 0;
    switch (c0) {
      'h':          if (FL_Vocale(c1)) return 0; return 2;
      'z', 'x', 'y': return 1;
      's':          if (FL_Vocale(c1)) return 2; return 1;
      'g':          if (c1 == 'n') return 1; return 2;
      'p':          if (c1 == 'n' or 's' or 't') return 1; return 2;
    }
    return 2;
];

Array LanguageArticles -->
 !   forma 0 (vocale)         forma 1 (lo)              forma 2 (consonante)
 !   Cdef  Def    Indef       Cdef   Def    Indef       Cdef  Def    Indef
     "L'"  "l'"   "un "       "Lo "  "lo "  "uno "      "Il " "il "  "un "      ! maschile singolare
     "L'"  "l'"   "un'"       "La "  "la "  "una "      "La " "la "  "una "     ! femminile singolare
     "Gli " "gli " "degli "   "Gli " "gli " "degli "    "I "  "i "   "dei "     ! maschile plurale
     "Le " "le "  "delle "    "Le "  "le "  "delle "    "Le " "le "  "delle ";  ! femminile plurale

                   !             a           i
                   !             s     p     s     p
                   !             m f n m f n m f n m f n
Array LanguageGNAsToArticles --> 0 1 0 2 3 2 0 1 0 2 3 2;

! Insieme di articoli (0-3) e forma (0-2) per l'oggetto o.
Global fl_forma = 0;
[ FL_Articolo o  i;
    i = LanguageGNAsToArticles-->(GetGNAOfObject(o));
    #Ifdef TARGET_ZCODE;
    StorageForShortName-->0 = SHORTNAMEBUF_LEN;
    @output_stream 3 StorageForShortName;
    print (PSN__) o;
    @output_stream -3;
    fl_forma = LanguageContraction(StorageForShortName + 2);
    #Ifnot;
    PrintAnyToArray(StorageForShortName, SHORTNAMEBUF_LEN, PSN__, o);
    fl_forma = LanguageContraction(StorageForShortName);
    #Endif;
    return i;
];

! ------------------------------------------------------------------------------
!   Preposizioni articolate:  (del) o, (al) o, (dal) o, (nel) o, (sul) o
!   "della spada", "all'arco", "dagli gnomi", "nel baule", "sulle scale".
!   Con un nome proprio: "di Tobia"; con il giocatore: "di te", "su di te".
! ------------------------------------------------------------------------------

Constant FLP_DI 1;  Constant FLP_A 2;  Constant FLP_DA 3;
Constant FLP_IN 4;  Constant FLP_SU 5; Constant FLP_CON 6;

[ FL_Prep p maiuscola;
    if (maiuscola) {
        switch (p) {
          FLP_DI: print "Di"; FLP_A: print "A"; FLP_DA: print "Da";
          FLP_IN: print "In"; FLP_SU: print "Su"; FLP_CON: print "Con";
        }
        return;
    }
    switch (p) {
      FLP_DI: print "di"; FLP_A: print "a"; FLP_DA: print "da";
      FLP_IN: print "in"; FLP_SU: print "su"; FLP_CON: print "con";
    }
];

[ FL_PrepArt o p maiuscola  i;
    if (o == player) {
        if (p == FLP_SU) { FL_Prep(p, maiuscola); print " di te"; return; }
        FL_Prep(p, maiuscola); print " te"; return;
    }
    if (o has proper || o provides articles || p == FLP_CON) {
        FL_Prep(p, maiuscola); print " ";
        if (o has proper) print (PSN__) o; else print (the) o;
        return;
    }
    i = FL_Articolo(o);
    if (maiuscola) {
        switch (p) {
          FLP_DI: print "De"; FLP_A: print "A"; FLP_DA: print "Da";
          FLP_IN: print "Ne"; FLP_SU: print "Su";
        }
    } else {
        switch (p) {
          FLP_DI: print "de"; FLP_A: print "a"; FLP_DA: print "da";
          FLP_IN: print "ne"; FLP_SU: print "su";
        }
    }
    switch (i) {
      0: switch (fl_forma) { 0: print "ll'"; 1: print "llo "; default: print "l "; }
      1: if (fl_forma == 0) print "ll'"; else print "lla ";
      2: if (fl_forma == 2) print "i "; else print "gli ";
      3: print "lle ";
    }
    print (PSN__) o;
];

[ Del o; FL_PrepArt(o, FLP_DI); ];
[ Al o;  FL_PrepArt(o, FLP_A);  ];
[ Dal o; FL_PrepArt(o, FLP_DA); ];
[ Nel o; FL_PrepArt(o, FLP_IN); ];
[ Sul o; FL_PrepArt(o, FLP_SU); ];
[ Col o; FL_PrepArt(o, FLP_CON); ];
[ CDel o; FL_PrepArt(o, FLP_DI, true); ];
[ CAl o;  FL_PrepArt(o, FLP_A, true);  ];
[ CDal o; FL_PrepArt(o, FLP_DA, true); ];
[ CNel o; FL_PrepArt(o, FLP_IN, true); ];
[ CSul o; FL_PrepArt(o, FLP_SU, true); ];

! Nomi compatibili con i giochi scritti per altre librerie italiane
[ ArtDi o; FL_PrepArt(o, FLP_DI); ];
[ ArtA o;  FL_PrepArt(o, FLP_A);  ];
[ ArtDa o; FL_PrepArt(o, FLP_DA); ];
[ ArtIn o; FL_PrepArt(o, FLP_IN); ];
[ ArtSu o; FL_PrepArt(o, FLP_SU); ];

! ------------------------------------------------------------------------------
!   Parte V.   Direzioni, numeri, ore
! ------------------------------------------------------------------------------

[ LanguageDirection d;
    switch (d) {
      n_to:    print "nord";
      s_to:    print "sud";
      e_to:    print "est";
      w_to:    print "ovest";
      ne_to:   print "nordest";
      nw_to:   print "nordovest";
      se_to:   print "sudest";
      sw_to:   print "sudovest";
      u_to:    print "in alto";
      d_to:    print "in basso";
      in_to:   print "dentro";
      out_to:  print "fuori";
      default: return RunTimeError(9, d);
    }
];

! I numeri in lettere: "ventuno", "ventitré", "centottanta", "milletré",
! "duemilacinquecento", "un milione duecentomila".
[ FL_Unita n;
    switch (n) {
      1: print "uno";       2: print "due";       3: print "tre";
      4: print "quattro";   5: print "cinque";    6: print "sei";
      7: print "sette";     8: print "otto";      9: print "nove";
      10: print "dieci";    11: print "undici";   12: print "dodici";
      13: print "tredici";  14: print "quattordici"; 15: print "quindici";
      16: print "sedici";   17: print "diciassette"; 18: print "diciotto";
      19: print "diciannove";
    }
];

! n da 1 a 99; composto: il numero intero è più lungo (accento su "tré");
! finale: è l'ultima parte del numero.
[ FL_Decine n composto finale  u;
    if (n < 20) {
        if (n == 3 && composto && finale) print "tré"; else FL_Unita(n);
        return;
    }
    u = n % 10;
    switch (n / 10) {
      2: print "vent"; 3: print "trent"; 4: print "quarant"; 5: print "cinquant";
      6: print "sessant"; 7: print "settant"; 8: print "ottant"; 9: print "novant";
    }
    if (u ~= 1 && u ~= 8) { if (n / 10 == 2) print "i"; else print "a"; }
    if (u == 3 && finale) print "tré";
    else if (u) FL_Unita(u);
];

! n da 1 a 999
[ FL_Centinaia n composto finale  c r;
    c = n / 100; r = n % 100;
    if (c) {
        if (c > 1) FL_Unita(c);
        print "cent";
        if (r == 0) { print "o"; return; }
        if (~~(r == 8 || (r >= 80 && r <= 89))) print "o";
        composto = true;
    }
    FL_Decine(r, composto, finale);
];

[ FL_Numero n composto  m r;
    if (n >= 1000000000) {
        m = n / 1000000000; r = n % 1000000000;
        if (m == 1) print "un miliardo";
        else { FL_Centinaia(m, false, false); print " miliardi"; }
        if (r) { print " "; FL_Numero(r, true); }
        return;
    }
    if (n >= 1000000) {
        m = n / 1000000; r = n % 1000000;
        if (m == 1) print "un milione";
        else { FL_Centinaia(m, false, false); print " milioni"; }
        if (r) { print " "; FL_Numero(r, true); }
        return;
    }
    if (n >= 1000) {
        m = n / 1000; r = n % 1000;
        if (m == 1) print "mille";
        else { FL_Centinaia(m, false, false); print "mila"; }
        if (r) FL_Centinaia(r, true, true);
        return;
    }
    FL_Centinaia(n, composto, true);
];

[ LanguageNumber n;
    if (n == 0) { print "zero"; rfalse; }
    if (n < 0) { print "meno "; n = -n; }
    FL_Numero(n, false);
];

[ LanguageTimeOfDay hours mins;
    hours = hours % 24;
    print hours, ":", mins / 10, mins % 10;
];

! ------------------------------------------------------------------------------
!   Parte VI.   Verbi: l'infinito per le domande del parser
!   ("Cosa vuoi prendere?", "Su cosa vuoi mettere la mela?")
! ------------------------------------------------------------------------------

Array FL_Infiniti -->
    'prendi' "prendere"  'afferra' "afferrare"  'raccogli' "raccogliere"
    'trasporta' "trasportare"  'togli' "togliere"  'rimuovi' "rimuovere"
    'lascia' "lasciare"  'posa' "posare"  'abbandona' "abbandonare"
    'metti' "mettere"  'inserisci' "inserire"  'infila' "infilare"
    'esamina' "esaminare"  'x//' "esaminare"  'descrivi' "descrivere"
    'guarda' "guardare"  'l//' "guardare"  'g//' "guardare"  'vedi' "vedere"
    'leggi' "leggere"  'cerca' "cercare"  'fruga' "frugare"  'trova' "trovare"
    'apri' "aprire"  'chiudi' "chiudere"  'sblocca' "sbloccare"
    'scassina' "scassinare"  'blocca' "bloccare"  'serra' "serrare"
    'accendi' "accendere"  'spegni' "spegnere"  'attiva' "attivare"
    'disattiva' "disattivare"  'indossa' "indossare"  'veste' "vestire"
    'mangia' "mangiare"  'bevi' "bere"  'assaggia' "assaggiare"
    'annusa' "annusare"  'odora' "odorare"  'ascolta' "ascoltare"
    'senti' "sentire"  'tocca' "toccare"  'spingi' "spingere"
    'premi' "premere"  'muovi' "muovere"  'sposta' "spostare"
    'tira' "tirare"  'trascina' "trascinare"  'gira' "girare"
    'ruota' "ruotare"  'attacca' "attaccare"  'colpisci' "colpire"
    'rompi' "rompere"  'uccidi' "uccidere"  'combatti' "combattere"
    'taglia' "tagliare"  'scava' "scavare"  'brucia' "bruciare"
    'lega' "legare"  'annoda' "annodare"  'pulisci' "pulire"
    'strofina' "strofinare"  'riempi' "riempire"  'svuota' "svuotare"
    'versa' "versare"  'lancia' "lanciare"  'dai' "dare"  'da' "dare"
    'offri' "offrire"  'paga' "pagare"  'mostra' "mostrare"
    'chiedi' "chiedere"  'domanda' "domandare"  'parla' "parlare"
    'rispondi' "rispondere"  'di//' "dire"  'dici' "dire"  'dì' "dire"
    'saluta' "salutare"  'bacia' "baciare"  'abbraccia' "abbracciare"
    'sveglia' "svegliare"  'svegliati' "svegliarti"  'entra' "entrare"
    'esci' "uscire"  'vai' "andare"  'va' "andare"  'cammina' "camminare"
    'corri' "correre"  'sali' "salire"  'scendi' "scendere"
    'arrampicati' "arrampicarti"  'scala' "scalare"  'siediti' "sederti"
    'siedi' "sederti"  'sdraiati' "sdraiarti"  'alzati' "alzarti"
    'salta' "saltare"  'nuota' "nuotare"  'agita' "agitare"
    'scuoti' "scuotere"  'imposta' "impostare"  'regola' "regolare"
    'consulta' "consultare"  'compra' "comprare"  'acquista' "acquistare"
    'soffia' "soffiare"  'schiaccia' "schiacciare"  'spremi' "spremere"
    'trasferisci' "trasferire"  'fai' "fare"  'fa' "fare"
    'aspetta' "aspettare"  'z//' "aspettare"  'attendi' "attendere"
    'dormi' "dormire"  'canta' "cantare"  'prega' "pregare"
    'pensa' "pensare"  'inventario' "fare l'inventario"
    'i//' "fare l'inventario"  'inv' "fare l'inventario"
    0;

! Infinito di un verbo sconosciuto alla tabella: -a -> -are, -isci -> -ire,
! -i -> -ere (la forma più frequente).
Array fl_verbo -> 40;
[ FL_InfinitoRegolare w  n j;
    n = PrintAnyToArray(fl_verbo, 40, w);
    if (n < 2 || n > 38) { print (address) w; return; }
    if (fl_verbo->(n - 1) == 'a') {
        for (j = 0 : j < n - 1 : j++) print (char) fl_verbo->j;
        print "are"; return;
    }
    if (n > 4 && fl_verbo->(n - 4) == 'i' && fl_verbo->(n - 3) == 's'
              && fl_verbo->(n - 2) == 'c' && fl_verbo->(n - 1) == 'i') {
        for (j = 0 : j < n - 4 : j++) print (char) fl_verbo->j;
        print "ire"; return;
    }
    ! riflessivi: "tuffati" -> "tuffarti", "calati" -> "calarti"
    if (n > 4 && fl_verbo->(n - 3) == 'a' && fl_verbo->(n - 2) == 't' && fl_verbo->(n - 1) == 'i') {
        for (j = 0 : j < n - 3 : j++) print (char) fl_verbo->j;
        print "arti"; return;
    }
    if (fl_verbo->(n - 1) == 'i') {
        for (j = 0 : j < n - 1 : j++) print (char) fl_verbo->j;
        print "ere"; return;
    }
    print (address) w;
];

[ LanguageVerb w  i;
    for (i = 0 : FL_Infiniti-->i : i = i + 2)
        if (FL_Infiniti-->i == w) { print (string) FL_Infiniti-->(i + 1); rtrue; }
    rfalse;
];

[ FL_Infinito w;
    if (PrintVerb(w)) return;
    if (LanguageVerb(w)) return;
    if (LibraryExtensions.RunWhile(ext_printverb, false, w)) return;
    FL_InfinitoRegolare(w);
];

#Ifdef DEBUG;
[ LanguageVerbIsDebugging w;
    if (w == 'purloin' or 'tree' or 'abstract' or 'gonear' or 'scope' or 'showobj')
        rtrue;
    rfalse;
];
#Endif;

[ LanguageVerbLikesAdverb w;
    if (w == 'vai' or 'va' or 'cammina' or 'corri' or 'guarda' or 'spingi' or 'l//')
        rtrue;
    rfalse;
];

[ LanguageVerbMayBeName w;
    if (w == 'breve' or 'lungo' or 'normale' or 'completo' or 'esteso' or 'corto')
        rtrue;
    rfalse;
];

! ------------------------------------------------------------------------------
!   Il comando ricostruito, per le domande e gli errori del parser:
!   "mettere la mela nella scatola", "dare la spada a Tobia".
! ------------------------------------------------------------------------------

! Preposizione semplice di una parola della grammatica (0 se non lo è)
[ FL_PrepBase w;
    switch (w) {
      'di', 'del', 'dello', 'della', 'dell^', 'dei', 'degli', 'delle', 'd^':
          return FLP_DI;
      'a//', 'ad', 'al', 'allo', 'alla', 'all^', 'ai', 'agli', 'alle':
          return FLP_A;
      'da', 'dal', 'dallo', 'dalla', 'dall^', 'dai', 'dagli', 'dalle':
          return FLP_DA;
      'in', 'nel', 'nello', 'nella', 'nell^', 'nei', 'negli', 'nelle':
          return FLP_IN;
      'su', 'sul', 'sullo', 'sulla', 'sull^', 'sui', 'sugli', 'sulle':
          return FLP_SU;
      'con', 'col':
          return FLP_CON;
    }
    return 0;
];

! Vera preposizione (semplice, articolata o di luogo)
[ FL_EPrep w;
    if (FL_PrepBase(w)) rtrue;
    if (w == 'dentro' or 'sopra' or 'sotto' or 'verso' or 'contro' or 'tra' or 'fra'
          or 'attraverso' or 'circa' or 'per' or 'dietro' or 'davanti' or 'oltre')
        rtrue;
    rfalse;
];

[ FL_StampaPrep w maiuscola  p;
    p = FL_PrepBase(w);
    if (p) { FL_Prep(p, maiuscola); return; }
    if (maiuscola) {
        PrintToBuffer(fl_verbo, 40, w);
        PrintFromBuffer(fl_verbo, true, false);
        return;
    }
    print (address) w;
];

[ FL_PrepOggetto w o  p;
    p = FL_PrepBase(w);
    if (p) { FL_PrepArt(o, p); return; }
    print (address) w, " ";
    if (o == player) print "te"; else print (the) o;
];

! Ultima preposizione del comando, se il comando finisce con essa
[ FL_PrepFinale  k i;
    for (k = pcount - 1 : k >= 1 : k--) {
        i = pattern-->k;
        if (i == PATTERN_NULL) continue;
        if (i >= REPARSE_CODE && FL_EPrep(No__Dword(i - REPARSE_CODE)))
            return No__Dword(i - REPARSE_CODE);
        return 0;
    }
    return 0;
];

[ LanguageCommand from  i k w sp;
    if (from == 0) { FL_Infinito(verb_word); from = 1; sp = true; }
    w = 0;
    for (k = from : k < pcount : k++) {
        i = pattern-->k;
        if (i == PATTERN_NULL) continue;
        if (i >= REPARSE_CODE) {
            i = No__Dword(i - REPARSE_CODE);
            if (FL_EPrep(i)) { w = i; continue; }
            if (sp) print " ";
            print (address) i; sp = true; continue;
        }
        if (sp) print " ";
        if (i == 0)      { if (w) { FL_StampaPrep(w); print " "; } print (string) THOSET__TX; }
        else if (i == 1) { if (w) { FL_StampaPrep(w); print " "; } print (string) THAT__TX; }
        else if (i in Compass && LanguageVerbLikesAdverb(verb_word)) {
            if (w) { FL_StampaPrep(w); print " "; }
            LanguageDirection(i.door_dir);
        }
        else if (w) FL_PrepOggetto(w, i);
        else if (i == player) print "te";
        else print (the) i;
        w = 0; sp = true;
    }
];

! ------------------------------------------------------------------------------
!   Parte VII.   Testi fissi
! ------------------------------------------------------------------------------

Constant NKEY__TX       = "S = seguente";
Constant PKEY__TX       = "P = precedente";
Constant QKEY1__TX      = "  R = torna al gioco";
Constant QKEY2__TX      = "R = menu precedente";
Constant RKEY__TX       = "INVIO = leggi";

Constant NKEY1__KY      = 'S';
Constant NKEY2__KY      = 's';
Constant PKEY1__KY      = 'P';
Constant PKEY2__KY      = 'p';
Constant QKEY1__KY      = 'R';
Constant QKEY2__KY      = 'r';

Constant SCORE__TX      = "Punti: ";
Constant MOVES__TX      = "Mosse: ";
Constant TIME__TX       = "Ora: ";
Constant SCORE_S__TX    = "P: ";
Constant MOVES_S__TX    = "M: ";
Constant TIME_S__TX     = "O: ";
Constant CANTGO__TX     = "Non puoi andare da quella parte.";
Constant FORMER__TX     = "quello che eri";
Constant MYFORMER__TX   = "quello che ero";
Constant YOURSELF__TX   = "te stesso";
Constant MYSELF__TX     = "me stesso";
Constant YOU__TX        = "Tu";
Constant DARKNESS__TX   = "Oscurità";

Constant THOSET__TX     = "quelle cose";
Constant THAT__TX       = "quello";
Constant THE__TX        = "il";
Constant OR__TX         = " o ";
Constant NOTHING__TX    = "niente";
Constant IS__TX         = " c'è";
Constant ARE__TX        = " ci sono";
Constant IS2__TX        = "c'è ";
Constant ARE2__TX       = "ci sono ";
Constant WAS__TX        = " c'era";
Constant WERE__TX       = " c'erano";
Constant WAS2__TX       = "c'era ";
Constant WERE2__TX      = "c'erano ";
Constant AND__TX        = " e ";
Constant WHOM__TX       = "";
Constant WHICH__TX      = "";
Constant COMMA__TX      = ", ";
Constant COLON__TX      = ":";

! Per EnterSub(): le parole dei verbi "stai", "siediti", "sdraiati"
Constant STAND__TX      = 'stai';
Constant SIT__TX        = 'siediti';
Constant LIE__TX        = 'sdraiati';

Constant LIBERROR__TX   = "Errore della libreria ";
Constant TERP__TX       = "Interprete ";
Constant VER__TX        = "Versione ";
Constant STDTERP__TX    = "Interprete standard ";
Constant TERPVER__TX    = "Versione dell'interprete ";
Constant LIBSER__TX     = "Numero di serie della libreria ";
Constant VM__TX         = "Macchina virtuale ";
Constant RELEASE__TX    = "Versione ";
Constant SERNUM__TX     = "Numero di serie ";
Constant INFORMV__TX    = "Inform v";
Constant LIBRARYV__TX   = " Libreria v";

! ------------------------------------------------------------------------------
!   Parte VIII.   Accordi: genere e numero
! ------------------------------------------------------------------------------

! (genderandnumber) o: finale per aggettivi e participi: o, a, i, e
[ GenderAndNumber o;
    if (o has pluralname) { if (o has female) print "e"; else print "i"; return; }
    if (o has female) print "a"; else print "o";
];

! (isorare) o: è, sono (sei, se è il giocatore)
[ IsOrAre o;
    if (o == player) { print "sei"; return; }
    if (o has pluralname) print "sono"; else print "è";
];
[ CIsOrAre o;
    if (o == player) { print "Sei"; return; }
    if (o has pluralname) print "Sono"; else print "È";
];

! (itorthem) o: pronome oggetto: lo, la, li, le (te, per il giocatore)
[ ItOrThem o;
    if (o == player) { print "te"; return; }
    if (o has pluralname) { if (o has female) print "le"; else print "li"; return; }
    if (o has female) print "la"; else print "lo";
];
[ CItOrThem o;
    if (o == player) { print "Te"; return; }
    if (o has pluralname) { if (o has female) print "Le"; else print "Li"; return; }
    if (o has female) print "La"; else print "Lo";
];

! (thatorthose) o: quello, quella, quelli, quelle (te, per il giocatore)
[ ThatOrThose o;
    if (o == player) { print "te"; return; }
    if (o has pluralname) { if (o has female) print "quelle"; else print "quelli"; return; }
    if (o has female) print "quella"; else print "quello";
];
[ CThatOrThose o;
    if (o == player) { print "Tu"; return; }
    if (o has pluralname) { if (o has female) print "Quelle"; else print "Quelli"; return; }
    if (o has female) print "Quella"; else print "Quello";
];

! (possessive) o: suo/sua/suoi/sue non bastano senza il nome: si usa "di"
[ Possessive o caps;
    if (o == player) { if (caps) print "Tuo"; else print "tuo"; return; }
    if (caps) print "Di "; else print "di ";
    if (o has proper) print (PSN__) o; else print (the) o;
];
[ PossessiveCaps o; Possessive(o, true); ];

[ nop x; x = x; ];

! Il racconto è al presente; Tense stampa la forma passata solo se il gioco
! imposta player.narrative_tense = PAST_TENSE.
[ Tense present past;
    if (player provides narrative_tense && player.narrative_tense == PAST_TENSE) {
        if (past == false) return;
        print (string) past;
    }
    else print (string) present;
];

! Chi compie l'azione: "Prendi..." se sei tu, "Tobia prende..." se è un altro.
! tu e lui sono le due forme del verbo, già con la maiuscola per il giocatore.
[ FL_Chi a tu lui loro;
    if (a == player) { print (string) tu; return; }
    print (The) a, " ";
    if (a has pluralname && loro) print (string) loro; else print (string) lui;
];

! Soggetto e "è": "La porta è", "Le chiavi sono", "Sei"
[ FL_E o;
    if (o == player) { print "Sei"; return; }
    print (The) o, " ", (isorare) o;
];
! Lo stesso a metà frase
[ FL_Ee o;
    if (o == player) { print "sei"; return; }
    print (the) o, " ", (isorare) o;
];

[ SupportObj o s1 s2;
    if (o has supporter) print (string) s1; else print (string) s2;
];

[ DecideAgainst;
    if (actor == player) "Decidi che non è una buona idea.";
    print_ret (The) actor, " decide che non è una buona idea.";
];

#Ifdef TARGET_ZCODE;
[ LowerCase c;
   switch (c) {
     'A' to 'Z':                            c = c + 32;
     202, 204, 212, 214, 221:               c--;
     217, 218:                              c = c - 2;
     158 to 160, 167, 168, 208 to 210:      c = c - 3;
     186 to 190, 196 to 200:                c = c - 5 ;
     175 to 180:                            c = c - 6;
   }
   return c;
];
[ UpperCase c;
   switch (c) {
     'a' to 'z':                            c = c - 32;
     201, 203, 211, 213, 220:               c++;
     215, 216:                              c = c + 2;
     155 to 157, 164, 165, 205 to 207:      c = c + 3;
     181 to 185, 191 to 195:                c = c + 5 ;
     169 to 174:                            c = c + 6;
   }
   return c;
];
#Ifnot; ! TARGET_GLULX
[ LowerCase c; return glk_char_to_lower(c); ];
[ UpperCase c; return glk_char_to_upper(c); ];
#Endif; ! TARGET_

! ------------------------------------------------------------------------------
!   Parte IX.   Messaggi della libreria
! ------------------------------------------------------------------------------

[ FL_NonPuoi a;
    if (a == player) print "Non puoi"; else print (The) a, " non può";
];

[ LanguageLM n x1 x2  w;
  Answer, Ask:
            "Nessuna risposta.";
  Attack:   "La violenza non è la risposta, questa volta.";
  Blow:     FL_NonPuoi(actor); " soffiare ", (thatorthose) x1, " in modo utile.";
  Burn: switch (n) {
        1:  "Un gesto pericoloso, e non servirebbe a niente.";
        2:  DecideAgainst();
    }
  Buy:      "Qui non c'è niente in vendita.";
  Climb: switch (n) {
        1:  "Arrampicarti ", (sul) x1, " non servirebbe a molto.";
        2:  DecideAgainst();
    }
  Close: switch (n) {
        1:  FL_E(x1); " qualcosa che non si può chiudere.";
        2:  FL_E(x1); " già chius", (genderandnumber) x1, ".";
        3:  FL_Chi(actor, "Chiudi", "chiude", "chiudono"); " ", (the) x1, ".";
        4:  "(prima chiudi ", (the) x1, ")";
    }
  CommandsOff: switch (n) {
        1: "[Registrazione dei comandi interrotta.]";
        #Ifdef TARGET_GLULX;
        2: "[La registrazione dei comandi è già spenta.]";
        #Endif;
    }
  CommandsOn: switch (n) {
        1: "[Registrazione dei comandi avviata.]";
        #Ifdef TARGET_GLULX;
        2: "[I comandi si stanno già rileggendo.]";
        3: "[La registrazione dei comandi è già attiva.]";
        4: "[Non è stato possibile registrare i comandi.]";
        #Endif;
    }
  CommandsRead: switch (n) {
        1: "[Rilettura dei comandi.]";
        #Ifdef TARGET_GLULX;
        2: "[I comandi si stanno già rileggendo.]";
        3: "[Rilettura impossibile: è attiva la registrazione.]";
        4: "[Rilettura dei comandi non riuscita.]";
        5: "[Rilettura dei comandi finita.]";
        #Endif;
    }
  Consult:  if (actor == player) print "Non trovi"; else print (The) actor, " non trova";
            print " niente di interessante ";
            if (x1 == player) "in te stesso.";
            print_ret (nel) x1, ".";
  Cut: switch (n) {
        1:  "Tagliar", (itorthem) x1, " non servirebbe a molto.";
        2:  DecideAgainst();
    }
  Dig:      "Scavare qui non servirebbe a niente.";
  Disrobe: switch (n) {
        1:  if (actor == player) print "Non indossi"; else print (The) actor, " non indossa";
            " ", (the) x1, ".";
        2:  FL_Chi(actor, "Ti togli", "si toglie", "si tolgono"); " ", (the) x1, ".";
        3:  "(prima ti togli ", (the) x1, ")";
        4:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            " prima toglierti ", (the) noun, ".";
    }
  Drink:    "Qui non c'è niente di adatto da bere.";
  Drop: switch (n) {
        1:  FL_E(x1); " già qui.";
        2:  if (actor == player) print "Non hai"; else print (The) actor, " non ha";
            " ", (the) x1, ".";
        3:  "Posat", (genderandnumber) x1, ".";
        4:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            " prima prendere ", (the) x1, " ", (dal) x2, ".";
    }
  Eat: switch (n) {
        1:  FL_E(x1); print " chiaramente immangiabil";
            if (x1 has pluralname) "i."; "e.";
        2:  FL_Chi(actor, "Mangi", "mangia", "mangiano"); print " ", (the) x1;
            if (actor == player) ". Non male."; ".";
    }
  EmptyT: switch (n) {
        1:  FL_E(x1); " qualcosa che non può contenere niente.";
        2:  FL_E(x1); " chius", (genderandnumber) x1, ".";
        3:  FL_E(x1); " già vuot", (genderandnumber) x1, ".";
        4:  "Così non si svuoterebbe niente.";
    }
  Enter: switch (n) {
        1:  print "Ma "; FL_Ee(actor);
            " già ", (nop) FL_SuIn(x1), ".";
        2:  FL_E(x1);
            switch (x2) {
              'stai':     " un posto su cui non si può stare in piedi.";
              'siediti':  " un posto su cui non ci si può sedere.";
              'sdraiati': " un posto su cui non ci si può sdraiare.";
              default:    " un posto in cui non si può entrare.";
            }
        3:  FL_NonPuoi(actor); " entrare ", (nel) x1, ": ", (isorare) x1, " chius",
            (genderandnumber) x1, ".";
        4:  if (actor == player) print "Puoi"; else print (The) actor, " può";
            " entrare solo in qualcosa che sta in piedi da sé.";
        5:  if (actor == player) print "Sali"; else print (The) actor, " sale";
            if (x1 has supporter) " ", (sul) x1, ".";
            if (actor == player) print "Entri"; else print (The) actor, " entra";
            " ", (nel) x1, ".";
        6:  if (x1 has supporter) "(scendi ", (dal) x1, ")";
            "(esci ", (dal) x1, ")";
        7:  if (x1 has supporter) "(sali ", (sul) x1, ")";
            "(entri ", (nel) x1, ")";
    }
  Examine: switch (n) {
        1:  "È buio: non vedi niente.";
        2:  if (actor == player) print "Non noti"; else print (The) actor, " non nota";
            " niente di particolare.";
        3:  FL_E(x1); print " ";
            if (x1 has on) print "acces"; else print "spent";
            print_ret (genderandnumber) x1, ".";
    }
  Exit: switch (n) {
        1:  print "Ma "; if (actor == player) print "non sei"; else print (the) actor, " non è";
            " dentro niente, ora.";
        2:  FL_NonPuoi(actor); " uscire ", (dal) x1, ": ", (isorare) x1, " chius",
            (genderandnumber) x1, ".";
        3:  if (x1 has supporter) {
                if (actor == player) print "Scendi"; else print (The) actor, " scende";
            } else {
                if (actor == player) print "Esci"; else print (The) actor, " esce";
            }
            " ", (dal) x1, ".";
        4:  if (actor == player) print "Non sei"; else print (The) actor, " non è";
            " ", (nop) FL_SuIn(x1), ".";
        5:  if (x1 has supporter) "(prima scendi ", (dal) x1, ")";
            "(prima esci ", (dal) x1, ")";
        6:  FL_Chi(actor, "Ti alzi", "si alza", "si alzano"); ".";
    }
  Fill: switch (n) {
        1:  "Non c'è niente di adatto con cui riempire ", (the) x1, ".";
        2:  "Non avrebbe senso riempire ", (the) x1, " con ", (the) x2, ".";
    }
  FullScore: switch (n) {
        1:  if (deadflag) print "Il punteggio è stato"; else print "Il punteggio è";
            " così composto:^";
        2:  "oggetti trovati";
        3:  "luoghi visitati";
        4:  print "totale (su ", MAX_SCORE; ")";
    }
  GetOff:   print "Ma "; if (actor == player) print "non sei"; else print (the) actor, " non è";
            " ", (sul) x1, ", ora.";
  Give: switch (n) {
        1:  if (actor == player) print "Non hai"; else print (The) actor, " non ha";
            " ", (the) x1, ".";
        2:  if (actor == player) print "Ti passi"; else print (The) actor, " si passa";
            " ", (the) x1, " da una mano all'altra, ma non ottieni granché.";
        3:  print (The) x1, " non ";
            if (x1 has pluralname) print "sembrano"; else print "sembra";
            " interessat", (genderandnumber) x1, ".";
        4:  FL_Chi(actor, "Consegni", "consegna", "consegnano"); " ", (the) x1, ".";
    }
  Go: switch (n) {
        1:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            if (x1 has supporter) " prima scendere ", (dal) x1, ".";
            " prima uscire ", (dal) x1, ".";
        2:  print_ret (string) CANTGO__TX;
        3:  FL_NonPuoi(actor); " salire su ", (the) x1, ".";
        4:  FL_NonPuoi(actor); " scendere per ", (the) x1, ".";
        5:  FL_NonPuoi(actor); ": ", (the) x1, " ", (isorare) x1, " in mezzo.";
        6:  FL_NonPuoi(actor); print ": ", (the) x1, " non ";
            if (x1 has pluralname) "portano da nessuna parte."; "porta da nessuna parte.";
        7:  FL_Chi(actor, "Te ne vai", "se ne va", "se ne vanno"); ".";
    }
  Insert: switch (n) {
        1:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            " avere in mano ", (the) x1, " per metter", (itorthem) x1, " dentro qualcosa.";
        2:  FL_E(x1); " qualcosa che non può contenere niente.";
        3:  FL_E(x1); " chius", (genderandnumber) x1, ".";
        4:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            " prima toglierti ", (the) x1, ".";
        5:  FL_NonPuoi(actor); " mettere una cosa dentro se stessa.";
        6:  "(prima ti togli ", (the) x1, ")";
        7:  "Non c'è più posto ", (nel) x1, ".";
        8:  "Fatto.";
        9:  FL_Chi(actor, "Metti", "mette", "mettono"); " ", (the) x1, " ", (nel) x2, ".";
    }
  Inv: switch (n) {
        1:  if (actor == player) "Non hai niente con te.";
            print_ret (The) actor, " non ha niente con sé.";
        2:  if (actor == player) print "Hai con te"; else print (The) actor, " ha con sé";
        3:  ":";
        4:  ".";
    }
  Jump:     FL_Chi(actor, "Salti", "salta", "saltano"); " sul posto, senza risultato.";
  JumpIn: switch (n) {
        1:  "Saltare ", (nel) x1, " non servirebbe a niente.";
        2:  DecideAgainst();
    }
  JumpOn: switch (n) {
        1:  "Saltare ", (sul) x1, " non servirebbe a niente.";
        2:  DecideAgainst();
    }
  JumpOver: switch (n) {
        1:  "Saltare oltre ", (the) x1, " non servirebbe a niente.";
        2:  DecideAgainst();
    }
  Kiss:     "Concentrati sull'avventura.";
  Listen:   if (actor == player) "Non senti niente di strano.";
            print_ret (The) actor, " non sente niente di strano.";
  ListMiscellany: switch (n) {
        1:  print " (acces", (genderandnumber) x1, ")";
        2:  print " (chius", (genderandnumber) x1, ")";
        3:  print " (chius", (genderandnumber) x1, " e acces", (genderandnumber) x1, ")";
        4:  print " (vuot", (genderandnumber) x1, ")";
        5:  print " (vuot", (genderandnumber) x1, " e acces", (genderandnumber) x1, ")";
        6:  print " (chius", (genderandnumber) x1, " e vuot", (genderandnumber) x1, ")";
        7:  print " (chius", (genderandnumber) x1, ", vuot", (genderandnumber) x1, " e acces", (genderandnumber) x1, ")";
        8:  print " (acces", (genderandnumber) x1, " e indossat", (genderandnumber) x1;
        9:  print " (acces", (genderandnumber) x1;
        10: print " (indossat", (genderandnumber) x1;
        11: print " (";
        12: print "apert", (genderandnumber) x1;
        13: print "apert", (genderandnumber) x1, " ma vuot", (genderandnumber) x1;
        14: print "chius", (genderandnumber) x1;
        15: print "chius", (genderandnumber) x1, " a chiave";
        16: print " e vuot", (genderandnumber) x1;
        17: print " (vuot", (genderandnumber) x1, ")";
        18: print " che contiene ";
        19: print " (su cui ";
        20: print ", su cui ";
        21: print " (in cui ";
        22: print ", in cui ";
    }
  LMode1:   print (string) Story, " ora è in modalità ";
            if (initial_lookmode == 1) print "normale, ";
            "~breve~: descrive per intero solo i luoghi nuovi.";
  LMode2:   print (string) Story, " ora è in modalità ";
            if (initial_lookmode ~= 1 or 3) print "normale, ";
            "~estesa~: descrive sempre per intero i luoghi, anche quelli già visitati.";
  LMode3:   print (string) Story, " ora è in modalità ";
            if (initial_lookmode == 3) print "normale, ";
            "~brevissima~: descrive i luoghi solo per nome, anche quelli nuovi.";
  Lock: switch (n) {
        1:  FL_E(x1); " qualcosa che non si può chiudere a chiave.";
        2:  FL_E(x1); " già chius", (genderandnumber) x1, " a chiave.";
        3:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            " prima chiudere ", (the) x1, ".";
        4:  print (The) x1, " non ";
            if (x1 has pluralname) print "sembrano entrare"; else print "sembra entrare";
            " nella serratura.";
        5:  FL_Chi(actor, "Chiudi a chiave", "chiude a chiave", "chiudono a chiave");
            " ", (the) x1, ".";
    }
  Look: switch (n) {
        1:  print " (", (sul) x1, ")";
        2:  print " (", (nel) x1, ")";
        3:  print " (come ", (object) x1, ")";
        4:  print "^", (CSul) x1;
            WriteListFrom(child(x1),
              ENGLISH_BIT+RECURSE_BIT+PARTINV_BIT+TERSE_BIT+CONCEAL_BIT+ISARE_BIT);
            ".";
        5, 6:
            if (x1 ~= location) {
                if (x1 has supporter) print "^", (CSul) x1; else print "^", (CNel) x1;
                if (actor == player) print " puoi"; else print " ", (the) actor, " può";
                if (n == 5) print " anche";
                print " vedere ";
                WriteListFrom(child(x1),
                  ENGLISH_BIT+RECURSE_BIT+PARTINV_BIT+TERSE_BIT+CONCEAL_BIT+WORKFLAG_BIT);
                ".";
            }
            new_line;
            if (actor == player) print "Qui puoi"; else print "Qui ", (the) actor, " può";
            if (n == 5) print " anche";
            print " vedere ";
            WriteListFrom(child(x1),
              ENGLISH_BIT+RECURSE_BIT+PARTINV_BIT+TERSE_BIT+CONCEAL_BIT+WORKFLAG_BIT);
            ".";
        7:  "Da quella parte non vedi niente di particolare.";
    }
  LookUnder: switch (n) {
        1:  "Ma è buio.";
        2:  if (actor == player) "Non trovi niente di interessante.";
            print_ret (The) actor, " non trova niente di interessante.";
    }
  Mild:     "Già.";
  Miscellany: switch (n) {
        1:  "(considero solo i primi sedici oggetti)^";
        2:  "Non c'è niente da fare.";
        3:  print " Sei mort", (genderandnumber) player, " ";
        4:  print " Hai vinto ";
        ! Le parole in maiuscolo sono quelle che AfterGameOver riconosce (RESTART__WD, RESTORE__WD...)
        5:  print "^Scrivi RICOMINCIA per una nuova partita, CARICA per riprendere una partita salvata";
            #Ifdef DEATH_MENTION_UNDO;
            if (undo_flag ~= 0) print ", ANNULLA per tornare indietro di una mossa";
            #Endif;
            if (TASKS_PROVIDED == 0) print ", COMPLETO per il punteggio completo";
            if (deadflag == 2 && AMUSING_PROVIDED == 0)
                print ", CURIOSITÀ per qualche curiosità";
            print " o ESCI per uscire.";
        6:  "[Il tuo interprete non permette di annullare le mosse. Mi dispiace!]";
            #Ifdef TARGET_ZCODE;
        7:  "[Annullamento non riuscito: non tutti gli interpreti lo permettono.]";
            #Ifnot;
        7:  "[Non puoi annullare altre mosse.]";
            #Endif;
        8:  "Scrivi una delle parole in maiuscolo qui sopra.";
        9:  "^Ora è buio pesto.";
        10: "Prego?";
        11: "[Non c'è ancora niente da annullare.]";
        12: "[Non puoi annullare due volte di seguito.]";
        13: "[Mossa precedente annullata.]";
        14: "Mi dispiace, questo non si può correggere.";
        15: "Figurati.";
        16: "~Oops~ corregge una sola parola.";
        17: "È buio pesto e non vedi niente.";
        18: print "te stesso";
        19: "Sempre lo stesso aspetto.";
        20: "Per ripetere un comando come ~Tobia, salta~ scrivi solo ~ancora~, non ~Tobia, ancora~.";
        21: "Non c'è niente da ripetere.";
        22: "Non puoi cominciare con una virgola.";
        23: "Sembra che tu voglia parlare con qualcuno, ma non capisco con chi.";
        24: "Non puoi parlare con ", (the) x1, ".";
        25: "Per parlare con qualcuno prova ~Tobia, ciao~ o qualcosa di simile.";
        26: "(prima prendi ", (the) x1, ")";
        27: "Non ho capito la frase.";
        28: print "Ho capito soltanto che vuoi ";
        29: "Non ho capito il numero.";
        30: "Non vedi nulla del genere.";
        31: "Sembra che manchi qualcosa nel comando.";
        32: "Non ce l'hai in mano.";
        33: "Con quel verbo non puoi indicare più oggetti.";
        34: "Puoi indicare più oggetti una volta sola per comando.";
        35: "Non so bene a cosa si riferisca ~", (address) x1, "~.";
        36: "Hai escluso qualcosa che comunque non era compreso.";
        37: "Puoi farlo solo con qualcosa di vivo.";
        38: "Non conosco questo verbo.";
        39: "Non serve nominarlo in questa avventura.";
        40: "Ora non vedi ~", (address) x1, "~ (", (the) x2, ").";
        41: "Non ho capito come finisce la frase.";
        42: if (x1 == 0) "Non ce n'è nessuno disponibile.";
            if (x1 == 1) "Ce n'è solo uno disponibile.";
            "Ce ne sono solo ", (number) x1, " disponibili.";
        43: "Non c'è niente da fare.";
        44: print "Non c'è niente da "; FL_Infinito(x1); ".";
        45: print "Chi intendi: ";
        46: print "Quale intendi: ";
        47: "Qui puoi indicare una cosa sola: quale?";
        48, 49:
            w = FL_PrepFinale();
            if (w) { FL_StampaPrep(w, true); print " "; if (n == 48) print "chi"; else print "cosa"; }
            else { if (n == 48) print "Chi"; else print "Cosa"; }
            if (x1 ~= player && x1 ~= nothing) {
                print " deve "; PrintCommand(); print ", ", (the) x1; "?";
            }
            print " vuoi "; PrintCommand(); "?";
        50: print "Il punteggio è appena ";
            if (x1 > 0) print "salito"; else { x1 = -x1; print "sceso"; }
            if (x1 == 1) print " di un punto";
            else print " di ", (number) x1, " punti";
        51: "(È successo qualcosa di importante: gli altri comandi della riga sono stati annullati.)";
        52: "^Scrivi un numero da 1 a ", x1, ", 0 per rivedere l'elenco, oppure premi INVIO.";
        53: "^[Premi SPAZIO.]";
        54: "[Commento registrato.]";
        55: "[Commento NON registrato.]";
        56: ".";
        57: "?";
        58: "(prima prendi ", (the) x1, " ", (dal) x2, ")";
        59: "Devi essere più preciso.";
        60: print (The) x1, " fa notare che ";
    }
  No, Yes:  "Era una domanda retorica.";
  NotifyOff: "Avviso del punteggio disattivato.";
  NotifyOn: "Avviso del punteggio attivato.";
  Objects: switch (n) {
        1:  if (actor == player) print "Oggetti che hai maneggiato:^";
            else print "Oggetti maneggiati:^";
        2:  "Non hai maneggiato niente.";
        3:  print "   (indossat", (genderandnumber) x1, ")";
        4:  print "   (con te)";
        5:  print "   (dat", (genderandnumber) x1, " via)";
        6:  print "   (", (nel) x1, ")";
        7:  print "   (", (nel) x1, ")";
        8:  print "   (dentro ", (the) x1, ")";
        9:  print "   (", (sul) x1, ")";
        10: print "   (pers", (genderandnumber) x1, ")";
    }
  Open: switch (n) {
        1:  FL_E(x1); " qualcosa che non si può aprire.";
        2:  print (The) x1, " ";
            if (x1 has pluralname) print "sembrano"; else print "sembra";
            " chius", (genderandnumber) x1, " a chiave.";
        3:  FL_E(x1); " già apert", (genderandnumber) x1, ".";
        4:  FL_Chi(actor, "Apri", "apre", "aprono"); print " ", (the) x1, " e trovi ";
            if (WriteListFrom(child(x1), ENGLISH_BIT+TERSE_BIT+CONCEAL_BIT) == 0) "niente.";
            ".";
        5:  FL_Chi(actor, "Apri", "apre", "aprono"); " ", (the) x1, ".";
        6:  "(prima apri ", (the) x1, ")";
    }
  Order:    print_ret (The) x1, " ha di meglio da fare.";
  Places: switch (n) {
        1:  print "Luoghi visitati: ";
        2:  ".";
        3:  "Non hai visitato nessun luogo.";
    }
  Pray:     "Dalla preghiera non viene niente di concreto.";
  Prompt:   print "^>";
  Pronouns: switch (n) {
        1:  print "In questo momento ";
        2:  print "indica ";
        3:  print "non indica niente";
        4:  "il gioco non conosce nessun pronome.";
        5:  ".";
    }
  Pull, Push, Turn: switch (n) {
        1:  "Punirti così non aiuterebbe.";
        2:  FL_E(x1); " fissat", (genderandnumber) x1, " sul posto.";
        3:  "Non ci riesci.";
        4:  "Non succede niente di evidente.";
        5:  "Non sarebbe gentile.";
        6:  DecideAgainst();
    }
  PushDir: switch (n) {
        1:  "Non servirebbe a niente.";
        2:  "Questa non è una direzione.";
        3:  "Da quella parte non si può.";
    }
  PutOn: switch (n) {
        1:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            " avere in mano ", (the) x1, " per metter", (itorthem) x1, " sopra qualcosa.";
        2:  FL_NonPuoi(actor); " mettere una cosa sopra se stessa.";
        3:  "Mettere oggetti ", (sul) x1, " non servirebbe a niente.";
        4:  "Ti manca la destrezza.";
        5:  "(prima ti togli ", (the) x1, ")";
        6:  "Non c'è più posto ", (sul) x1, ".";
        7:  "Fatto.";
        8:  FL_Chi(actor, "Metti", "mette", "mettono"); " ", (the) x1, " ", (sul) x2, ".";
    }
  Quit: switch (n) {
        1:  print "Rispondi sì o no.";
        2:  print "Vuoi davvero uscire? ";
    }
  Remove: switch (n) {
        1:  FL_E(x1); " chius", (genderandnumber) x1, ", purtroppo.";
        2:  print "Ma "; FL_Ee(x1); " già lì.";
        3:  "Pres", (genderandnumber) x1, ".";
        4:  print "Ma "; print (the) x1, " non ", (isorare) x1, " né dentro né sopra niente.";
            new_line; rtrue;
    }
  Restart: switch (n) {
        1:  print "Vuoi davvero ricominciare? ";
        2:  "Non riuscito.";
    }
  Restore: switch (n) {
        1:  "Caricamento non riuscito.";
        2:  "Partita caricata.";
    }
  Rub: switch (n) {
        1:  "Così non ottieni niente.";
        2:  DecideAgainst();
    }
  RunTimeError: print "** ";
        switch (n) {
        1:  print "Preposizione non trovata (non dovrebbe succedere)";
        2:  print "Valore della proprietà non routine né stringa: ~", (property) x2,
                "~ di ~", (name) x1, "~ (", x1, ")";
        3:  print "Elemento dell'elenco non routine né stringa: ~",
                (property) x2, "~ di ~", (name) x1, "~ (", x1, ")";
        4:  print "Troppi timer o daemon attivi insieme: il limite è la costante
                MAX_TIMERS (ora ", MAX_TIMERS, ") e va alzato";
        5:  print "L'oggetto ~", (name) x1, "~ non ha la proprietà ~", (property) x2, "~";
        7:  print "L'oggetto ~", (name) x1, "~ può fare da giocatore solo se ha la
                proprietà ~number~";
        8:  print "Elemento a caso da una tabella vuota";
        9:  print x1, " non è un numero di direzione valido";
        10: print "Il giocatore è fuori dall'albero degli oggetti";
        11: print "Il luogo ~", (name) x1, "~ non ha la proprietà ~", (property) x2, "~";
        12: print "SetPronoun con un pronome che non esiste";
        13: print "Un token 'topic' può essere seguito solo da una preposizione";
        14: print "Superato il limite del buffer (", x1, ") con '@@64output_stream 3' ",
                (string) x2;
        15: print "LoopWithinObject interrotto: l'oggetto ~", (name) x1,
                "~ è stato spostato durante il ciclo.";
        16: print "narrative_voice non valida: ", x1, ".";
        default: print "(senza spiegazione)";
        }
        print " **";
  Save: switch (n) {
        1:  "Salvataggio non riuscito.";
        2:  "Partita salvata.";
    }
  Score: switch (n) {
        1:  if (deadflag) print "In questa partita hai fatto "; else print "Finora hai fatto ";
            print score, " punt"; if (score == 1) print "o"; else print "i";
            print " su ", MAX_SCORE, ", in ", turns, " moss";
            if (turns == 1) print "a"; else print "e";
            return;
        2:  "In questa avventura non ci sono punti.";
    }
  ScriptOff: switch (n) {
        1:  "La trascrizione è già spenta.";
        2:  "^Fine della trascrizione.";
        3:  "Non è stato possibile chiudere la trascrizione.";
    }
  ScriptOn: switch (n) {
        1:  "La trascrizione è già attiva.";
        2:  print "Inizio della trascrizione di"; VersionSub();
        3:  "Non è stato possibile avviare la trascrizione.";
    }
  Search: switch (n) {
        1:  "Ma è buio.";
        2:  "Non c'è niente ", (sul) x1, ".";
        3:  print (CSul) x1;
            WriteListFrom(child(x1), ENGLISH_BIT+TERSE_BIT+CONCEAL_BIT+ISARE_BIT);
            ".";
        4:  if (actor == player) "Non trovi niente di interessante.";
            print_ret (The) actor, " non trova niente di interessante.";
        5:  FL_NonPuoi(actor); " vedere dentro: ", (the) x1, " ", (isorare) x1,
            " chius", (genderandnumber) x1, ".";
        6:  FL_E(x1); " vuot", (genderandnumber) x1, ".";
        7:  print (CNel) x1;
            WriteListFrom(child(x1), ENGLISH_BIT+TERSE_BIT+CONCEAL_BIT+ISARE_BIT);
            ".";
    }
  Set:      FL_NonPuoi(actor); " regolare ", (thatorthose) x1, ".";
  SetTo:    FL_NonPuoi(actor); " impostare ", (thatorthose) x1, " su un valore.";
  Show: switch (n) {
        1:  if (actor == player) print "Non hai"; else print (The) actor, " non ha";
            " ", (the) x1, ".";
        2:  print (The) x1, " non ";
            if (x1 has pluralname) print "sembrano"; else print "sembra";
            " colpit", (genderandnumber) x1, ".";
    }
  Sing:     "Canti in modo terribile.";
  Sleep:    if (actor == player) "Non hai particolarmente sonno.";
            print_ret (The) actor, " non ha particolarmente sonno.";
  Smell: switch (n) {
        1:  if (actor == player) "Non senti odori strani.";
            print_ret (The) actor, " non sente odori strani.";
        2:  DecideAgainst();
    }
  Sorry:    "Non serve scusarti.";
  Squeeze: switch (n) {
        1:  DecideAgainst();
        2:  "Così non ottieni niente.";
    }
  Strong:   "Un vero avventuriero non usa certe parole.";
  Swim:     "Non c'è abbastanza acqua per nuotare.";
  Swing:    "Qui non c'è niente di adatto da far oscillare.";
  SwitchOff: switch (n) {
        1:  FL_E(x1); " qualcosa che non si può spegnere.";
        2:  FL_E(x1); " già spent", (genderandnumber) x1, ".";
        3:  FL_Chi(actor, "Spegni", "spegne", "spengono"); " ", (the) x1, ".";
    }
  SwitchOn: switch (n) {
        1:  FL_E(x1); " qualcosa che non si può accendere.";
        2:  FL_E(x1); " già acces", (genderandnumber) x1, ".";
        3:  FL_Chi(actor, "Accendi", "accende", "accendono"); " ", (the) x1, ".";
    }
  Take: switch (n) {
        1:  if (x1 == 0) x1 = noun;
            "Pres", (genderandnumber) x1, ".";
        2:  "Sei sempre padrone di te stesso.";
        3:  "Dubito che ", (the) x1, " sarebbe d'accordo.";
        4:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            if (x1 has supporter) " prima scendere ", (dal) x1, ".";
            " prima uscire ", (dal) x1, ".";
        5:  if (actor == player) print "Hai già"; else print (The) actor, " ha già";
            " ", (the) x1, ".";
        6:  print (The) x2, " ";
            if (x2 has pluralname) print "sembrano"; else print "sembra";
            " appartenere ", (al) x1, ".";
        7:  print (The) x2, " ";
            if (x2 has pluralname) print "sembrano"; else print "sembra";
            " far parte ", (del) x1, ".";
        8:  FL_E(x1); " fuori portata.";
        9:  FL_E(x1); " chius", (genderandnumber) x1, ".";
        10: print (The) x1, " non "; if (x1 has pluralname) print "sono"; else print "è";
            " certo qualcosa da portarsi dietro.";
        11: FL_E(x1); " fissat", (genderandnumber) x1, " sul posto.";
        12: if (actor == player) "Hai già le mani piene.";
            print_ret (The) actor, " ha già le mani piene.";
        13: "(metti ", (the) x1, " ", (nel) x2, " per fare posto)";
    }
  Taste: switch (n) {
        1:  if (actor == player) "Non senti sapori strani.";
            print_ret (The) actor, " non sente sapori strani.";
        2:  DecideAgainst();
    }
  Tell: switch (n) {
        1:  FL_Chi(actor, "Parli", "parla", "parlano"); " un po' da solo.";
        2:  "Nessuna reazione.";
    }
  Think:    "Ottima idea.";
  ThrowAt: switch (n) {
        1:  "Inutile.";
        2:  "Al momento decisivo ti manca il coraggio.";
    }
  Tie: switch (n) {
        1:  "Così non otterresti niente.";
        2:  DecideAgainst();
    }
  Touch: switch (n) {
        1:  DecideAgainst();
        2:  if (actor == player) "Non senti niente di strano al tatto.";
            print_ret (The) actor, " non sente niente di strano al tatto.";
        3:  "Non servirebbe a niente.";
    }
  Transfer: switch (n) {
        1:  if (actor == player) print "Hai ancora in mano"; else print (The) actor, " ha ancora in mano";
            " ", (the) x1, ".";
    }
  Unlock: switch (n) {
        1:  FL_E(x1); " qualcosa che non si può aprire con una chiave.";
        2:  FL_E(x1); " già apert", (genderandnumber) x1, ".";
        3:  print (The) x1, " non ";
            if (x1 has pluralname) print "sembrano entrare"; else print "sembra entrare";
            " nella serratura.";
        4:  FL_Chi(actor, "Apri", "apre", "aprono"); " ", (the) x1, ".";
        5:  "(prima apri ", (the) x1, " con la chiave)";
    }
  VagueGo:  "Devi dire in quale direzione andare.";
  Verify: switch (n) {
        1:  "Il file del gioco è integro.";
        2:  "Il file del gioco non risulta integro: potrebbe essere danneggiato.";
    }
  Wait:     "Il tempo passa.";
  Wake:     "La terribile verità è che questo non è un sogno.";
  WakeOther: "Non sembra necessario.";
  Wave: switch (n) {
        1:  print "Ma non hai ", (the) x1; ".";
        2:  print "Sembri ridicol", (genderandnumber) player, " ad agitare ", (the) x1;
            if (x2) " verso ", (the) x2, ".";
            ".";
        3:  DecideAgainst();
    }
  WaveHands:
            FL_Chi(actor, "Saluti con la mano", "saluta con la mano", "salutano con la mano");
            switch (n) {
              2: print " ", (the) x1;
            }
            ", sentendoti un po' sciocc", (genderandnumber) player, ".";
  Wear: switch (n) {
        1:  FL_NonPuoi(actor); " indossar", (itorthem) x1, ".";
        2:  if (actor == player) print "Non hai"; else print (The) actor, " non ha";
            " in mano ", (the) x1, ".";
        3:  if (actor == player) print "Indossi già"; else print (The) actor, " indossa già";
            " ", (the) x1, ".";
        4:  FL_Chi(actor, "Indossi", "indossa", "indossano"); " ", (the) x1, ".";
        5:  if (actor == player) print "Devi"; else print (The) actor, " deve";
            " prima prendere ", (the) x1, " ", (dal) x2, ".";
    }
];

! "sul tavolo" o "nel baule", secondo il tipo di contenitore
[ FL_SuIn o;
    if (o has supporter) print (sul) o; else print (nel) o;
];
! "sul tavolo" per gli oggetti, "su di te" per il giocatore
[ FL_Su o;
    if (o == player) { print "in te"; return; }
    print (sul) o;
];

Constant LIBRARY_FORGIALINGUA;
#Endif; ! LIBRARY_FORGIALINGUA

! ==============================================================================
