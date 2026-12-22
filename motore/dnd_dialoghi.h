! ==========================================================================
!  dnd_dialoghi.h  -  Conversazioni con PNG e mostri
!
!  Una conversazione è un piccolo grafo:
!    - NodoDialogo: ciò che dice il personaggio, più un effetto facoltativo
!      (dà un oggetto, si calma, attacca, fugge, apre un passaggio...);
!    - Battuta: una risposta del giocatore, figlia del nodo da cui parte.
!      Può richiedere una prova di abilità (con esito diverso se fallisce),
!      un oggetto, delle monete; può essere scelta una volta sola.
!  Il mostro o il PNG indica il primo nodo con la proprietà "dialogo".
!  Un nodo senza battute riporta alle domande del primo nodo.
!  PARLA CON <personaggio> apre la conversazione: si sceglie con un numero,
!  0 per congedarsi.
! ==========================================================================

Property individual dialogo;      ! mostro/PNG: primo NodoDialogo

Constant EFF_NESSUNO    0;
Constant EFF_FINE       1;   ! la conversazione finisce dopo questa battuta
Constant EFF_DA_OGGETTO 2;   ! consegna effetto_ogg al giocatore
Constant EFF_PRENDE     3;   ! si prende effetto_ogg dal giocatore (se ce l'ha)
Constant EFF_MONETE     4;   ! dà effetto_n monete d'oro
Constant EFF_PACIFICA   5;   ! le creature guardinghe si calmano e lasciano passare
Constant EFF_OSTILE     6;   ! attacca (con il suo gruppo)
Constant EFF_FUGGE      7;   ! se ne va (con il suo gruppo), lasciando ciò che portava
Constant EFF_PASSAGGIO  8;   ! apre il passaggio dell'enigma della stanza effetto_ogg
Constant EFF_TRAGUARDO  9;   ! effetto_n traguardi (avanzamento di livello)
Constant EFF_VITTORIA  10;   ! l'avventura è vinta

Class NodoDialogo
  with testo 0,
       effetto EFF_NESSUNO,
       effetto_ogg 0,
       effetto_n 0;

Class Battuta
  with testo 0,
       prova -1,        ! abilità SK_* oppure -1
       cd 10,
       verso 0,         ! nodo se la prova riesce (o se non c'è prova); 0 = torna alle domande
       verso_ko 0,      ! nodo se la prova fallisce; 0 = torna alle domande
       richiede 0,      ! oggetto da avere con sé perché la battuta compaia
       costo 0,         ! monete d'oro da pagare
       una_volta 0,     ! sparisce dopo essere stata scelta
       usata 0;

Array battute_vis --> 21;

[ BattutaDisponibile b;
    if (b.una_volta && b.usata) rfalse;
    if (b.richiede && b.richiede notin player) rfalse;
    rtrue;
];

! Applica l'effetto di un nodo. Restituisce true se la conversazione deve finire.
[ EffettoNodo m nodo  o;
    switch (nodo.effetto) {
      EFF_FINE: rtrue;
      EFF_DA_OGGETTO:
        o = nodo.effetto_ogg;
        if (o && o notin player) {
            move o to player; give o ~concealed; print "^(Ricevi ", (a) o, ".)^";
            if (o provides alla_presa) o.alla_presa();
            ! chi consegna qualcosa di sua volontà non attacca più per la troppa attesa (gli altri effetti restano possibili)
            if (m has guardingo) {
                objectloop (o ofclass Mostro)
                    if (o in location && o has guardingo && o.mhp > 0) give o ~guardingo ~ostile ~ignaro pacifico;
                SocialResolved();
            }
        }
      EFF_PRENDE:
        o = nodo.effetto_ogg;
        if (o && o in player) { move o to m; print "^(Consegni ", (the) o, ".)^"; }
      EFF_MONETE:
        p_gold = p_gold + nodo.effetto_n;
        print "^(Ricevi ", nodo.effetto_n, " monete d'oro.)^";
      EFF_PACIFICA:
        objectloop (o ofclass Mostro)
            if (o in location && (o == m || o has guardingo) && o.mhp > 0) give o ~guardingo ~ostile ~ignaro pacifico;
        SocialResolved();
      EFF_OSTILE:
        give m ~pacifico ~guardingo ~ignaro ostile;
        MakeGroupHostile(m);
        rtrue;
      EFF_FUGGE:
        if (m has guardingo) { WaryPacified(m, 1); rtrue; }
        while (child(m)) { o = child(m); move o to location; }
        give m ~pacifico ~ostile; remove m;
        SocialResolved();
        rtrue;
      EFF_PASSAGGIO:
        o = nodo.effetto_ogg; if (o == 0) o = location;
        if (o provides enigma_risolto) o.enigma_risolto = 1;
      EFF_TRAGUARDO:
        if (nodo.effetto_n > 0) AddTriumph(nodo.effetto_n); else AddTriumph(1);
      EFF_VITTORIA:
        Victory();
        rtrue;
    }
    rfalse;
];

! Una risposta del dialogo: il numero della battuta, oppure -1 se il giocatore
! ha scritto un comando (es. ESAMINA TAM): il dialogo si chiude e il comando
! torna al parser, che lo esegue al turno successivo (held_back_mode).
[ LeggiScelta hi  len i c n got;
    for (::) {
        print "^> ";
        len = ReadLine();
        i = 0;
        while (i < len && buffer2->(WORDSIZE + i) == ' ') i++;
        if (i == len) { print "Scrivi un numero da 0 a ", hi, ", oppure un comando per congedarti."; continue; }
        c = buffer2->(WORDSIZE + i);
        if (c < '0' || c > '9') {
            for (i = 0 : i < len : i++) buffer->(WORDSIZE + i) = buffer2->(WORDSIZE + i);
            buffer-->0 = len;
            held_back_mode = 1;
            return -1;
        }
        n = 0; got = 0;
        for (: i < len : i++) {
            c = buffer2->(WORDSIZE + i);
            if (c >= '0' && c <= '9') { n = n * 10 + (c - '0'); got = 1; }
            else break;
        }
        if (got && n <= hi) return n;
        print "Scrivi un numero da 0 a ", hi, ".";
    }
];

! La battuta del dialogo di m che richiede l'oggetto o (visita i nodi raggiungibili)
Array dlg_visti --> 41;
Global dlg_n;
[ DlgAggiungi v  i;
    if (v == 0 || dlg_n >= 40) return;
    for (i = 1 : i <= dlg_n : i++) if (dlg_visti-->i == v) return;
    dlg_n++; dlg_visti-->dlg_n = v;
];
[ CercaBattuta m o  i nodo b;
    dlg_n = 0; DlgAggiungi(m.dialogo);
    for (i = 1 : i <= dlg_n : i++) {
        nodo = dlg_visti-->i;
        objectloop (b in nodo)
            if (b ofclass Battuta) {
                if (b.richiede == o && BattutaDisponibile(b)) return b;
                DlgAggiungi(b.verso); DlgAggiungi(b.verso_ko);
            }
    }
    rfalse;
];
[ DialogoConOggetto m o  b;
    if (o == 0 || HaDialogo(m) == 0) rfalse;
    if (in_combat && m has ostile) rfalse;
    b = CercaBattuta(m, o);
    if (b == 0) rfalse;
    print "("; PrintOrRun(b, testo, 1); print ")^";
    AvviaDialogo(m, b);
    rtrue;
];

[ AvviaDialogo m primab  primo corrente dadire b n scelta esito;
    primo = m.dialogo;
    if (primo == 0) rfalse;
    if (in_combat && m has ostile) "Non è il momento delle parole!";
    if (m has guardingo) RevealToWary();
    corrente = primo; dadire = primo;
    if (primab) { b = primab; jump DaBattuta; }
    for (::) {
        if (dadire) {
            new_line;
            if (dadire.testo) PrintOrRun(dadire, testo, 1);
            new_line;
            if (EffettoNodo(m, dadire)) rtrue;
            if (deadflag) rtrue;
            corrente = dadire;
            if (child(corrente) == 0) { corrente = primo; print "^(Cos'altro vuoi dire?)^"; }
        }
        n = 0;
        objectloop (b in corrente)
            if (b ofclass Battuta && BattutaDisponibile(b) && n < 20) {
                n++; battute_vis-->n = b;
                print "^  ", n, ". ";
                PrintOrRun(b, testo, 1);
                if (b.prova >= 0) print " [", (PrintSkillName) b.prova, "]";
                if (b.costo) print " [", b.costo, " mo]";
            }
        if (n == 0 && corrente ~= primo) {
            corrente = primo;
            objectloop (b in corrente)
                if (b ofclass Battuta && BattutaDisponibile(b) && n < 20) {
                    n++; battute_vis-->n = b;
                    print "^  ", n, ". "; PrintOrRun(b, testo, 1);
                    if (b.prova >= 0) print " [", (PrintSkillName) b.prova, "]";
                    if (b.costo) print " [", b.costo, " mo]";
                }
        }
        print "^  0. Congedati^";
        scelta = LeggiScelta(n);
        if (scelta < 0) { print "(Ti congedi da ", (the) m, ".)^"; rtrue; }
        if (scelta == 0) { print "^Ti congedi da ", (the) m, ".^"; rtrue; }
        b = battute_vis-->scelta;
      .DaBattuta;
        dadire = 0;
        if (b.costo) {
            if (p_gold < b.costo) {
                print "^Non hai abbastanza monete: te ne servono ", b.costo, " e ne hai ", p_gold, ".^";
                continue;
            }
            p_gold = p_gold - b.costo;
            print "^(Paghi ", b.costo, " monete d'oro.)^";
        }
        if (b.una_volta) b.usata = 1;
        if (b.prova >= 0) {
            new_line;
            esito = SkillCheck(b.prova, b.cd, 0);
            if (esito) dadire = b.verso; else dadire = b.verso_ko;
        } else dadire = b.verso;
        if (dadire == 0) corrente = primo;
    }
];

[ HaDialogo m; return m ofclass Mostro && m provides dialogo && m.dialogo ~= 0 && m.mhp > 0 && m hasnt morto; ];
