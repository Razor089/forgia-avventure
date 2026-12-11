! ==========================================================================
!  dnd_parser.h  -  Filtro italiano dei comandi
!
!  Riscrive la frase del giocatore prima che la legga il parser di Inform.
!  Prende il posto di LanguageToInformese di INFIT, che il gioco deve escludere con
!  "Replace LanguageToInformese;" prima di Include "Parser" (i file di INFIT
!  restano intatti). Nell'ordine:
!    1. pulizia: apostrofi e accenti (compresi quelli tipografici), "?", "!";
!    2. parole che la libreria vuole in un'altra forma (tutte -> tutto...);
!    3. verbo: prefissi di cortesia, infiniti, prima persona e pronomi
!       ("voglio prenderla", "la prendo", "prendila" -> "prendi essa");
!    4. avverbi superflui ("per favore", "bene"...);
!    5. azioni concatenate ("apri la porta e entra" -> due comandi);
!    6. errori di battitura: si correggono da soli solo se l'alternativa è
!       una e il comando non è rischioso; altrimenti la si suggerisce.
!  Il parser può richiamarlo più volte sulla stessa frase: dev'essere sempre
!  innocuo su una frase già riscritta.
! ==========================================================================

Constant PN_MAX 64;
Array pn_testo -> PN_MAX;          ! testo che sostituirà una parola
Global pn_len = 0;
Array pl_testo -> PN_MAX;          ! copia minuscola della parola in esame
Array pr_testo -> PN_MAX;          ! parola di prova
Global refuso_parola = 0;          ! suggerimento per una parola non capita
Global refuso_obj = 0;
Global refuso_dubbio = 0;
Global nv_cercata = 0;
Global nv_trovata = 0;
Global nv_len = 0;

! --- Parole del comando ------------------------------------------------
[ PParola i; if (i > parse-->0) return 0; return parse-->(i*3 - 2); ];   ! voce di dizionario (0 se ignota)
[ PLung i;   return parse-->(i*3 - 1); ];
[ PPos i;    return parse-->(i*3); ];
[ PCar i n  b; b = buffer; return b->(parse-->(i*3) + n); ];
[ PPunto i; return PLung(i) == 1 && PCar(i, 0) == '.'; ];
[ PVirgola i; return PLung(i) == 1 && PCar(i, 0) == ','; ];

[ PLettera c; return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c >= 192; ];
[ PVocale c; return c == 'a' or 'e' or 'i' or 'o' or 'u'; ];

! Sostituisce la parola i-esima con pn_testo e rilegge la frase
[ PSostituisci i  b pos len n d j;
    b = buffer; pos = PPos(i); len = PLung(i);
    n = b-->0 + WORDSIZE;
    d = pn_len - len;
    if (d > 0 && n + d >= INPUT_BUFFER_LEN) rfalse;    ! accorciare si può sempre
    if (d > 0) for (j = n - 1 : j >= pos + len : j--) b->(j + d) = b->j;
    if (d < 0) for (j = pos + len : j < n : j++) b->(j + d) = b->j;
    for (j = 0 : j < pn_len : j++) b->(pos + j) = pn_testo->j;
    b-->0 = b-->0 + d;
    Tokenise__(buffer, parse);
    rtrue;
];

[ PScrivi str; pn_len = PrintAnyToArray(pn_testo, PN_MAX, str); ];
[ PScriviVoce w;
    pn_len = 0;
    while (pn_len < DICT_WORD_SIZE && w->(pn_len + 1)) { pn_testo->pn_len = w->(pn_len + 1); pn_len++; }
];
[ PAccoda str; pn_len = pn_len + PrintAnyToArray(pn_testo + pn_len, PN_MAX - pn_len, str); ];
[ PCambia i str; PScrivi(str); return PSostituisci(i); ];
[ PCambiaVoce i w; PScriviVoce(w); return PSostituisci(i); ];
[ PTogli i; pn_len = 0; return PSostituisci(i); ];

! Copia la parola i-esima, minuscola, in pl_testo; restituisce la lunghezza
[ PCopia i  n j;
    n = PLung(i); if (n > 32) n = 32;
    for (j = 0 : j < n : j++) pl_testo->j = glk($00A0, PCar(i, j));
    return n;
];

! Cerca una parola (minuscola) nel dizionario del gioco
[ DizCerca a len  j res inizio n dim;
    if (len > DICT_WORD_SIZE) len = DICT_WORD_SIZE;
    for (j = 0 : j < len : j++) gg_tokenbuf->j = a->j;
    for (: j < DICT_WORD_SIZE : j++) gg_tokenbuf->j = 0;
    inizio = #dictionary_table + WORDSIZE;
    n = #dictionary_table-->0;
    dim = DICT_WORD_SIZE + 7;
    @binarysearch gg_tokenbuf DICT_WORD_SIZE inizio dim n 1 1 res;
    return res;
];

[ EVerbo w; if (w == 0) rfalse; return (w->#dict_par1) & 1; ];
[ StessoVerbo w v; return EVerbo(w) && EVerbo(v) && w->#dict_par2 == v->#dict_par2; ];

! --- Nomi delle cose presenti -------------------------------------------
[ NVisibile o;
    if (o has concealed) rfalse;
    if (o ofclass Trappola && o.trovata == 0) rfalse;
    return o.#name > 0;
];
[ NVProva o; if (NVisibile(o) && WordInProperty(nv_cercata, o, name)) nv_trovata = o; ];
[ NomeInVista w;
    if (w == 0) rfalse;
    nv_cercata = w; nv_trovata = 0;
    LoopOverScope(NVProva);
    return nv_trovata;
];

[ EDirezione w  o;
    if (w) objectloop (o in compass) if (WordInProperty(w, o, name)) rtrue;
    rfalse;
];

! La libreria fa puntare i pronomi anche alle direzioni: dopo "vai a nord",
! "attaccalo" attaccherebbe il nord. Qui tornano alla cosa di prima.
Array pronomi_prima --> 32;
[ SistemaPronomi  x v;
    for (x = 1 : x <= LanguagePronouns-->0 && x < 94 : x = x + 3) {
        v = LanguagePronouns-->(x + 2);
        if (v ~= NULL && v ~= 0) {
            if (v in compass) LanguagePronouns-->(x + 2) = pronomi_prima-->(x / 3);
            else pronomi_prima-->(x / 3) = v;
        }
        if (LanguagePronouns-->(x + 2) == 0) LanguagePronouns-->(x + 2) = NULL;
    }
];

! Verbi seguiti da testo libero: lì non si tocca niente
[ VerboLibero w;
    switch (w) {
      'di', 'di^', 'dì', 'dici', 'rispondi', 'chiedi', 'domanda', 'info', 'spiega', 'spiegami',
      'scaccia', 'consulta', 'impreca', 'bestemmia', 'maledici': rtrue;
    }
    rfalse;
];
! Verbi con incantesimi: i nomi non si correggono
[ VerboMagico w; return w == 'lancia' or 'incanta' or 'evoca' or 'slot'; ];

! Comandi che non si eseguono mai per un'interpretazione incerta
[ VerboRischioso w;
    if (w == 0) rfalse;
    if ((w->#dict_par1) & 2) rtrue;    ! salva, ricomincia, fine...
    if (StessoVerbo(w, 'attacca') || StessoVerbo(w, 'colpisci') || StessoVerbo(w, 'lancia')) rtrue;
    if (StessoVerbo(w, 'lascia') || StessoVerbo(w, 'scaglia') || StessoVerbo(w, 'versa')) rtrue;
    if (StessoVerbo(w, 'spezza') || StessoVerbo(w, 'taglia') || StessoVerbo(w, 'brucia')) rtrue;
    if (StessoVerbo(w, 'bevi') || StessoVerbo(w, 'mangia') || StessoVerbo(w, 'usa')) rtrue;
    if (StessoVerbo(w, 'dai') || StessoVerbo(w, 'paga') || StessoVerbo(w, 'corrompi')) rtrue;
    if (StessoVerbo(w, 'spingi') || StessoVerbo(w, 'spara') || StessoVerbo(w, 'incanta')) rtrue;
    if (StessoVerbo(w, 'intimidisci') || StessoVerbo(w, 'inganna') || StessoVerbo(w, 'soffia')) rtrue;
    rfalse;
];

! --- 1. Pulizia ---------------------------------------------------------
[ PulisciCaratteri  b i fine c prima dopo;
    b = buffer;
    if (b-->0 > INPUT_BUFFER_LEN - WORDSIZE) b-->0 = INPUT_BUFFER_LEN - WORDSIZE;
    for (i = WORDSIZE : i < WORDSIZE + b-->0 : i++) {
        fine = WORDSIZE + b-->0 - 1;
        c = b->i;
        prima = 0; dopo = 0;
        if (i > WORDSIZE) prima = PLettera(b->(i - 1));
        if (i < fine) dopo = PLettera(b->(i + 1));
        switch (c) {
          '?':                          ! così arriva l'apostrofo tipografico dei telefoni
            if (prima && dopo) b->i = 39; else b->i = ' ';
          180, 96:                      ! accento acuto o grave scritto da solo
            if (prima) b->i = 39; else b->i = ' ';
          '!', ':', '"', 171, 187, 191, 161: b->i = ' ';
          ';': b->i = '.';
        }
        if (b->i == 39 && dopo && b-->0 < INPUT_BUFFER_LEN - WORDSIZE - 1) LTI_Insert(i + 1, ' ');
    }
    Tokenise__(buffer, parse);
];

! Parola ignota: prova senza accenti, con l'accento finale, senza apostrofo
[ ProvaAccenti i  n j c;
    n = PCopia(i);
    if (n < 2 || n > 30) rfalse;
    if (pl_testo->(n - 1) == 39) n--;
    for (j = 0 : j < n : j++) {
        c = pl_testo->j;
        switch (c) {
          224, 225: c = 'a';
          232, 233: c = 'e';
          236, 237: c = 'i';
          242, 243: c = 'o';
          249, 250: c = 'u';
        }
        pn_testo->j = c;
    }
    pn_len = n;
    if (DizCerca(pn_testo, n)) return PSostituisci(i);
    c = pn_testo->(n - 1);
    switch (c) {
      'a': pn_testo->(n - 1) = 224;
      'e': pn_testo->(n - 1) = 233;
           if (DizCerca(pn_testo, n)) return PSostituisci(i);
           pn_testo->(n - 1) = 232;
      'i': pn_testo->(n - 1) = 236;
      'o': pn_testo->(n - 1) = 242;
      'u': pn_testo->(n - 1) = 249;
      default: rfalse;
    }
    if (DizCerca(pn_testo, n)) return PSostituisci(i);
    rfalse;
];

! --- 2. Forme che la libreria vuole diverse ------------------------------
[ FormeDellaLibreria  i w;
    for (i = 1 : i <= parse-->0 : i++) {
        w = PParola(i);
        if (w == 0) { ProvaAccenti(i); w = PParola(i); }
        switch (w) {
          'tutta', 'tutte': PCambia(i, "tutto");
          'ognuna': PCambia(i, "ognuno");
          'entrambe': PCambia(i, "entrambi");
          'del', 'd^': PCambia(i, "di");
          'dell^', 'delle': PCambia(i, "dello");
          'tranne', 'salvo', 'escluso', 'esclusa', 'esclusi', 'escluse', 'fuorché': PCambia(i, "eccetto");
          'annullare': PCambia(i, "annulla");
          'no': PCambia(i, "nov");       ! nord-ovest; alle domande sì/no risponde YesOrNo
          'me':
            if (PParola(i + 1) == 'stesso') { PTogli(i); i--; }
          'punteggio':
            if (PParola(i + 1) == 'completo') { PTogli(i); i--; }
        }
    }
];

! --- 3. Il verbo ----------------------------------------------------------
! Prova radice (n lettere di a) + desinenza: se è un verbo la scrive in pn_testo
[ ProvaVerbo a n c1 c2 c3 c4  j w;
    for (j = 0 : j < n : j++) pr_testo->j = a->j;
    if (c1) { pr_testo->n = c1; n++; }
    if (c2) { pr_testo->n = c2; n++; }
    if (c3) { pr_testo->n = c3; n++; }
    if (c4) { pr_testo->n = c4; n++; }
    w = DizCerca(pr_testo, n);
    if (EVerbo(w) == 0) rfalse;
    for (j = 0 : j < n : j++) pn_testo->j = pr_testo->j;
    pn_len = n;
    return w;
];

[ ProvaRadice a n  w;
    if (n < 2) rfalse;
    w = ProvaVerbo(a, n, 'a');            if (w) return w;
    w = ProvaVerbo(a, n, 'i');            if (w) return w;
    if (a->(n - 1) == 'i') { w = ProvaVerbo(a, n); if (w) return w; }
    w = ProvaVerbo(a, n, 'i', 's', 'c', 'i'); if (w) return w;
    w = ProvaVerbo(a, n, 'a', 't', 'i');  if (w) return w;
    return ProvaVerbo(a, n, 'i', 't', 'i');
];

[ Irregolare w;
    switch (w) {
      'vado', 'andare', 'andiamo':        return "vai";
      'esco':                             return "esci";
      'do', 'dare':                       return "da";
      'dico', 'dire':                     return "di";
      'bere':                             return "bevi";
      'tolgo', 'togliere':                return "togli";
      'raccolgo':                         return "raccogli";
      'spengo', 'spegnere':               return "spegni";
      'faccio', 'fare':                   return "fai";
      'sedere':                           return "siedi";
      'depongo', 'deporre':               return "deponi";
      'ripongo', 'riporre':               return "riponi";
    }
    rfalse;
];

! Riconosce una forma verbale (n lettere minuscole in a): restituisce la voce
! di dizionario dell'imperativo e lo scrive in pn_testo
[ FormaSemplice a n  w s c;
    w = DizCerca(a, n);
    if (EVerbo(w)) return ProvaVerbo(a, n);
    s = Irregolare(w);
    if (s) { PScrivi(s); return DizCerca(pn_testo, pn_len); }
    if (n < 4) rfalse;
    c = a->(n - 1);
    if (c == 'o') return ProvaRadice(a, n - 1);                ! prendo, colpisco
    if (c == 'e') { n--; if (n < 4) rfalse; c = a->(n - 1); }  ! prendere, prender(la)
    if (c ~= 'r') rfalse;
    if (PVocale(a->(n - 2)) == 0) rfalse;
    return ProvaRadice(a, n - 2);
];

[ VerboDativo w; return w == 'parla' or 'da' or 'dai' or 'di' or 'mostra' or 'offri' or 'chiedi' or 'rispondi' or 'domanda'; ];

[ RadiceDelPronome n  w;
    if (n < 2) rfalse;
    w = FormaSemplice(pl_testo, n);
    if (w) return w;
    ! imperativi brevi, che raddoppiano: da+lla, di+mmi, fa+llo, va+cci
    if (n == 3) return FormaSemplice(pl_testo, 2);
    rfalse;
];
[ PronomeOggetto c;
    switch (c) {
      'o': PAccoda(" esso");
      'a': PAccoda(" essa");
      'i': PAccoda(" essi");
      'e': PAccoda(" esse");
    }
];

! Con un pronome attaccato: "prendila", "prenderla", "dagliela", "dammi"
[ FormaConPronome n  w r c d;
    if (n < 4) rfalse;
    c = pl_testo->(n - 1);
    r = pl_testo->(n - 2);
    if (r == 'l' && c == 'o' or 'a' or 'i' or 'e') {
        ! doppio pronome: -glielo, -melo, -celo
        if (n > 6 && pl_testo->(n-3) == 'e' && pl_testo->(n-4) == 'i' && pl_testo->(n-5) == 'l' && pl_testo->(n-6) == 'g') {
            w = RadiceDelPronome(n - 6);
            if (w) { PAccoda(" a lui"); PronomeOggetto(c); return w; }
        }
        d = pl_testo->(n - 4);
        if (n > 5 && pl_testo->(n-3) == 'e' && d == 'm' or 'c' or 't') {
            w = RadiceDelPronome(n - 4);
            if (w) { if (d == 'm') PAccoda(" a me"); PronomeOggetto(c); return w; }
        }
        if (c == 'i' && pl_testo->(n-3) == 'g') {
            w = RadiceDelPronome(n - 3);
            if (w) { PAccoda(" a lui"); return w; }
        }
        w = RadiceDelPronome(n - 2);
        if (w == 0) rfalse;
        if (c == 'e' && VerboDativo(w)) PAccoda(" a lei"); else PronomeOggetto(c);
        return w;
    }
    d = 0;
    if (r == 'n' && c == 'e') d = 1;
    if (c == 'i' && r == 'm' or 't' or 'c' or 'v' or 's') d = 1;
    if (d == 0) rfalse;
    w = RadiceDelPronome(n - 2);
    if (w && r == 'm' && VerboDativo(w)) PAccoda(" a me");
    return w;
];

! Qualunque forma verbale della parola i-esima (testo in pn_testo)
[ FormaVerbo i  n w c;
    n = PCopia(i);
    if (n == 3 && pl_testo->1 == 'l') {       ! xlo = esaminalo, llo = guardalo
        c = pl_testo->0;
        if (c == 'x' or 'l') {
            if (c == 'x') PScrivi("esamina"); else PScrivi("guarda");
            PronomeOggetto(pl_testo->2);
            rtrue;
        }
    }
    if (n < 2) return EVerbo(PParola(i));
    w = FormaSemplice(pl_testo, n);
    if (w) return w;
    return FormaConPronome(n);
];

! "voglio", "provo a"...: quante parole togliere all'inizio
[ Prefisso i  n w s;
    n = parse-->0;
    if (i >= n) return 0;
    w = PParola(i); s = PParola(i + 1);
    switch (w) {
      'voglio', 'vorrei', 'puoi', 'potresti', 'posso', 'potrei', 'devo', 'dobbiamo', 'adesso', 'ora',
      'allora', 'poi', 'quindi', 'intanto', 'cortesemente', 'ok', 'bene', 'perfavore': return 1;
      'provo', 'prova', 'provare', 'cerco', 'cerca', 'tento', 'tenta', 'inizio', 'inizia', 'comincio', 'comincia':
        if (i + 1 < n && s == 'a' or 'ad' or 'di') return 2;
      'per':
        if (i + 1 < n && s == 'favore' or 'piacere' or 'cortesia') return 2;
    }
    return 0;
];

[ SistemaVerbo i  k w c j;
    for (k = Prefisso(i) : k > 0 : k = Prefisso(i)) {
        if (EVerbo(PParola(i)) && FormaVerbo(i + k) == 0) break;
        while (k > 0) { PTogli(i); k--; }
        if (parse-->0 > i && PVirgola(i)) PTogli(i);
    }
    ! pronome prima del verbo: "la prendo", "mi nascondo", "gli parlo"
    w = PParola(i);
    if (i < parse-->0 && w == 'lo' or 'la' or 'li' or 'le' or 'gli' or 'l^' or 'mi' or 'ti' or 'ci' or 'ne') {
        c = PCar(i, 1); j = PLung(i);
        if (w == 'mi' or 'ti' or 'ci' && EVerbo(PParola(i + 1))) { PTogli(i); return; }
        if (EVerbo(PParola(i + 1)) == 0 && FormaVerbo(i + 1)) {
            if (j == 3) PAccoda(" a lui");
            else if (w == 'l^') {           ! l'attacco: esso o essa, secondo l'ultima cosa nominata
                if (metaclass(noun) == Object && noun has female) PronomeOggetto('a'); else PronomeOggetto('o');
            }
            else if (w == 'lo' or 'la' or 'li' or 'le') PronomeOggetto(c);
            PSostituisci(i + 1);
            PTogli(i);
            return;
        }
    }
    if (EVerbo(w)) return;
    if (w && NomeInVista(w)) return;
    if (FormaVerbo(i)) PSostituisci(i);
];

! --- 4. Avverbi superflui --------------------------------------------------
[ TogliSuperflue i  w s;
    for (i++ : i <= parse-->0 : i++) {
        if (PPunto(i)) return;
        w = PParola(i);
        if (w == 0) continue;
        s = 0;
        switch (w) {
          'bene', 'meglio', 'subito', 'velocemente', 'rapidamente', 'lentamente', 'silenziosamente',
          'adesso', 'ora', 'perfavore', 'cortesemente', 'grazie', 'prego': s = 1;
          'attentamente': if (PParola(i - 1) ~= 'con') s = 1;
          'per':
            if (PParola(i + 1) == 'favore' or 'piacere' or 'cortesia') s = 2;
        }
        if (s == 0) continue;
        if (NomeInVista(w)) continue;
        while (s > 0) { PTogli(i); s--; }
        i--;
        if (i == parse-->0 && PVirgola(i)) { PTogli(i); return; }
    }
];

! --- 5. Azioni concatenate --------------------------------------------------
[ ComandoDa i  w;
    if (i > parse-->0) rfalse;
    w = PParola(i);
    if (w && NomeInVista(w)) rfalse;
    if (EDirezione(w)) return PLung(i) > 2 && i == parse-->0;
    if (EVerbo(w)) return PLung(i) > 1;
    if (w == 'lo' or 'la' or 'li' or 'le' or 'i//' or 'gli' or 'dalla' or 'dallo' or 'dalle' or 'dagli') rfalse;
    return FormaVerbo(i);
];
[ Concatena i  w c;
    for (i++ : i < parse-->0 : i++) {
        if (PPunto(i)) return;
        w = PParola(i);
        if (w == 'poi' or 'quindi' or 'infine' or 'allora') {
            PCambia(i, ".");
            c = PVirgola(i - 1);
            if (c || PParola(i - 1) == 'e//') PTogli(i - 1);
            return;
        }
        c = PVirgola(i);
        if (c || w == 'e//' or 'ed') {
            if (ComandoDa(i + 1)) { PCambia(i, "."); return; }
        }
    }
];

! --- 6. Errori di battitura --------------------------------------------------
[ UgualiDa a b n  j;
    for (j = 0 : j < n : j++) if (a->j ~= b->j) rfalse;
    rtrue;
];
! Le parole a (la lettere) e b (lb) differiscono per una lettera in più, in
! meno, diversa o per due lettere scambiate
[ UnaLettera a la b lb  j;
    if (la - lb > 1 || lb - la > 1) rfalse;
    while (j < la && j < lb && a->j == b->j) j++;
    if (la == lb) {
        if (UgualiDa(a + j + 1, b + j + 1, la - j - 1)) rtrue;
        if (j + 1 < la && a->j == b->(j + 1) && a->(j + 1) == b->j)
            return UgualiDa(a + j + 2, b + j + 2, la - j - 2);
        rfalse;
    }
    if (la > lb) return UgualiDa(a + j + 1, b + j, lb - j);
    return UgualiDa(a + j, b + j + 1, la - j);
];
[ VoceLung w  n; while (n < DICT_WORD_SIZE && w->(n + 1)) n++; return n; ];

! Il verbo del dizionario più simile a pl_testo; -1 se ce n'è più d'uno
[ VerboSimile n  i w tot dim trovato;
    tot = #dictionary_table-->0;
    dim = DICT_WORD_SIZE + 7;
    for (i = 0 : i < tot : i++) {
        w = #dictionary_table + WORDSIZE + i * dim;
        if (EVerbo(w) == 0 || w->1 ~= pl_testo->0) continue;
        if (UnaLettera(pl_testo, n, w + 1, VoceLung(w)) == 0) continue;
        if (trovato && StessoVerbo(w, trovato) == 0) return -1;
        trovato = w;
    }
    return trovato;
];
[ NomeSimileProva o  i w;
    if (NVisibile(o) == 0) return;
    for (i = 0 : i < o.#name / WORDSIZE : i++) {
        w = o.&name-->i;
        if (UnaLettera(pl_testo, nv_len, w + 1, VoceLung(w)) == 0) continue;
        if (refuso_parola && refuso_parola ~= w && refuso_obj ~= o) refuso_dubbio = 1;
        if (refuso_parola == 0) { refuso_parola = w; refuso_obj = o; }
    }
];
[ NomeSimile n  o;
    refuso_parola = 0; refuso_dubbio = 0; nv_len = n;
    objectloop (o in compass) NomeSimileProva(o);
    LoopOverScope(NomeSimileProva);
    if (refuso_dubbio) refuso_parola = 0;
    return refuso_parola;
];
[ SoloLettere n  j; for (j = 0 : j < n : j++) if (PLettera(pl_testo->j) == 0) rfalse; rtrue; ];
[ AvvisaRefuso w; print "(Ho letto «", (address) w, "».)^"; ];

[ CorreggiRefusi i  w v n;
    v = PParola(i);
    if (v == 0) {
        n = PCopia(i);
        if (n < 4 || n > DICT_WORD_SIZE || SoloLettere(n) == 0) return;
        w = VerboSimile(n);
        if (w == 0) {                     ! una direzione o il nome di qualcuno
            w = NomeSimile(n);
            refuso_parola = 0;
            if (w) { AvvisaRefuso(w); PCambiaVoce(i, w); }
            return;
        }
        if (w == -1) return;
        if (VerboRischioso(w)) { refuso_parola = w; return; }
        AvvisaRefuso(w);
        PCambiaVoce(i, w);
        v = w;
    }
    if (EVerbo(v) == 0 || VerboLibero(v) || VerboMagico(v)) return;
    for (i++ : i <= parse-->0 : i++) {
        if (PPunto(i)) return;
        if (PParola(i)) continue;
        n = PCopia(i);
        if (n < 5 || n > DICT_WORD_SIZE || SoloLettere(n) == 0) continue;
        w = NomeSimile(n);
        if (w == 0) continue;
        refuso_parola = 0;
        ScenaCostruisci();                ! la parola è giusta, se la stanza la nomina
        if (ScenaContiene(PPos(i), n)) continue;
        if (VerboRischioso(v)) { refuso_parola = w; return; }   ! solo un suggerimento
        AvvisaRefuso(w);
        PCambiaVoce(i, w);
    }
];

! --- Il filtro -----------------------------------------------------------
! È il punto d'ingresso BeforeParsing: la libreria non vede una LanguageToInformese
! definita dopo il parser.
[ BeforeParsing  i v;
    refuso_parola = 0;
    PulisciCaratteri();
    if (parse-->0 == 0) return;
    SistemaPronomi();
    FormeDellaLibreria();
    i = 1;
    ! "Tobia, prendi la spada": il comando comincia dopo la virgola
    if (EVerbo(PParola(1)) == 0 && parse-->0 > 2 && PVirgola(2)) {
        if (NomeInVista(PParola(1))) i = 3;
    }
    SistemaVerbo(i);
    v = PParola(i);
    if (VerboLibero(v) == 0) {
        TogliSuperflue(i);
        Concatena(i);
    }
    CorreggiRefusi(i);
    ! con 20 parole (il massimo) la libreria legge oltre la fine di parse
    if (parse-->0 >= MAX_BUFFER_WORDS) parse-->0 = MAX_BUFFER_WORDS - 1;
    #Ifdef PARSER_TEST;
    print "[";
    for (i = WORDSIZE : i < WORDSIZE + buffer-->0 : i++) print (char) buffer->i;
    print "]^";
    #Endif;
];

! Verbo sconosciuto: dire quale parola non si è capita
[ ErroreVerbo  w j;
    w = PParola(verb_wordnum);
    if (PLettera(PCar(verb_wordnum, 0)) == 0) rfalse;
    if (w && NomeInVista(w)) {
        print "Che cosa vuoi fare? Comincia con un verbo, per esempio ESAMINA.^";
        rtrue;
    }
    print "Non conosco il verbo «";
    for (j = 0 : j < PLung(verb_wordnum) : j++) print (char) PCar(verb_wordnum, j);
    print "».";
    if (refuso_parola) print " Intendevi «", (address) refuso_parola, "»?";
    else print " (AIUTO elenca i comandi.)";
    new_line;
    rtrue;
];
