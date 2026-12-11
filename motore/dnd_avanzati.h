! ==========================================================================
!  dnd_avanzati.h  -  Elementi avanzati per costruire avventure senza
!                     scrivere codice: enigmi a sequenza, fulcri magici da
!                     spezzare, prove di abilità sugli oggetti, abilità
!                     speciali dei mostri, uscite sorvegliate e altro.
!  Usati dall'editor Forgia; tutto è facoltativo.
! ==========================================================================

Property individual pr_fatta;     ! oggetto: la prova è già stata fatta
Property individual isp_fatta;    ! oggetto: ha già dato l'Ispirazione
Property individual grido;        ! mostro: cosa grida quando ti vede
Property individual grido_fatto;
Property individual f_integro;    ! fulcro: 1 finché non è spezzato

! --------------------------------------------------------------------------
!  Mostri che gridano quando ti vedono (dopo la prova di Furtività)
! --------------------------------------------------------------------------
[ GridaMostri  o;
    objectloop (o ofclass Mostro)
        if (o in location && o provides grido && o.grido && o.grido_fatto == 0 && o has ostile
            && o hasnt ignaro && o hasnt dormiente && o.mhp > 0) {
            o.grido_fatto = 1;
            new_line; print (string) o.grido; new_line;
        }
];

! --------------------------------------------------------------------------
!  Enigma a sequenza: i meccanismi della stanza vanno attivati in ordine
! --------------------------------------------------------------------------
Class Meccanismo
  with ordine 0,
       testo_ok 0,
       before [  st n o;
         Push, Touch, Turn, Pull, Use, SwitchOn:
           st = parent(self);
           if (st.enigma_risolto) "Non succede più nulla: il meccanismo ha già fatto il suo dovere.";
           objectloop (o in st) if (o ofclass Meccanismo) n++;
           if (self.ordine == st.enigma_passo + 1) {
               st.enigma_passo++;
               if (self.testo_ok) { print (string) self.testo_ok; new_line; }
               else print "Attivi ", (the) self, ": si sente uno scatto e resta in posizione.^";
               if (st.enigma_passo >= n) {
                   st.enigma_risolto = 1;
                   new_line;
                   if (st.enigma_fine) { print (string) st.enigma_fine; new_line; }
                   else print "Con un rombo profondo si apre un passaggio!^";
                   AddTriumph();
               }
               rtrue;
           }
           st.enigma_passo = 0;
           print "Attivi ", (the) self, ". ";
           if (st.enigma_err) { print (string) st.enigma_err; new_line; rtrue; }
           "Un clangore: tutto torna nella posizione iniziale.";
       ],
  has  scenery;

! --------------------------------------------------------------------------
!  Fulcro magico (un sigillo, un idolo, un cristallo): si spezza colpendolo
!  (CA e PF) o con una prova di Arcano o Atletica. Spezzandolo i non morti
!  della stanza possono crollare e il mostro legato si indebolisce.
!  Muore il mostro legato -> il fulcro si spezza da solo.
! --------------------------------------------------------------------------
Class Fulcro
  with f_integro 1, f_ca 12, f_pf 10, f_cd 14,
       f_testo 0,        ! quando si spezza
       f_legato 0,       ! mostro legato
       f_testo_legato 0, ! cosa succede al mostro legato
       f_nonmorti 1,     ! i non morti della stanza crollano
       description 0,
       before [;
         Attack: return SpezzaFulcro(self, 1);
         Rub, Push, Turn, Touch, Pull: return SpezzaFulcro(self, 2);
       ],
       spezza [; return SpezzaFulcro(self, 2); ],
  has  static;

[ SpezzaFulcro f how  ok w hit r tot dmg;
    if (f.f_integro == 0) print_ret (The) f, " è già spezzat", (genderandnumber) f, ".";
    if (HostilesHere()) { if (~~EnsureCombat()) rtrue; if (~~UseAction()) rtrue; }
    t_attacked = 1; if (p_cond & PC_IRA) rage_ext = 1;
    if (how == 1) {
        w = arma_impugnata;
        hit = AbilMod(WeaponAbility(w)) + ProfBonus();
        print "Colpisci ", (the) f, " (CA ", f.f_ca, "): ";
        r = D20PlayerAdv(0); tot = r + hit;
        print " ", (PrintSigned) hit, " = ", tot;
        if (r == 1 || (tot < f.f_ca && r ~= 20)) { print ": mancato!^"; AfterCombatCommand(); rtrue; }
        print ": colpito! Danni: ";
        if (w) dmg = TiraMostra(w.dmg_n, w.dmg_d, AbilMod(WeaponAbility(w))); else dmg = TiraMostra(1, 1, AbilMod(FOR));
        if (dmg < 1) dmg = 1;
        f.f_pf = f.f_pf - dmg;
        if (f.f_pf > 0) print "Si crepa, ma regge ancora.^";
        else ok = 1;
    } else {
        print "Cerchi di spezzare ", (the) f, " con la forza o con la conoscenza arcana. ";
        if (abil-->INT >= abil-->FOR) ok = SkillCheck(SK_ARCANO, f.f_cd, 0);
        else ok = SkillCheck(SK_ATLETICA, f.f_cd, 0);
    }
    if (ok) FulcroSpezzato(f);
    AfterCombatCommand();
    rtrue;
];

[ FulcroSpezzato f  o m;
    if (f.f_integro == 0) return;
    f.f_integro = 0;
    new_line;
    if (f.f_testo) { print (string) f.f_testo; new_line; }
    else print (The) f, " si spezza con un rumore di vetro!^";
    if (f.f_nonmorti)
        objectloop (o ofclass Mostro)
            if (o in parent(f) && o has nonmorto && o.mhp > 0 && o ~= f.f_legato) {
                print (The) o, " crolla a terra, privo della volontà che lo animava.^";
                KillQuiet(o);
            }
    m = f.f_legato;
    if (m && m.mhp > 0 && m hasnt morto) {
        if (m.r_n > 1) m.r_n = m.r_n / 2;
        if (f.f_testo_legato) { print (string) f.f_testo_legato; new_line; }
    }
];

[ FulcroIntegro f; if (f == 0) rtrue; return f.f_integro; ];

! Chiamata da KillMonster: il fulcro legato al mostro si spezza
[ FulcriDelMostro m  o;
    objectloop (o ofclass Fulcro) if (o.f_legato == m && o.f_integro) {
        o.f_legato = 0;
        FulcroSpezzato(o);
    }
];

! --------------------------------------------------------------------------
!  Prove di abilità sugli oggetti (raccogliere erbe, calarsi in un pozzo,
!  interpretare un'iscrizione). Restituisce true se riuscita.
!  ab2 >= 0: si usa la migliore tra le due abilità.
!  premio: oggetto che si ottiene; sempre: si ottiene anche fallendo
!  dn/dd: danni contundenti se si fallisce
! --------------------------------------------------------------------------
[ ProvaOggetto o ab1 ab2 cd ok ko premio sempre dn dd lore  s riuscita;
    if (o.pr_fatta) { if (lore == 0) print "Non c'è altro da fare, qui.^"; rfalse; }
    o.pr_fatta = 1;
    s = ab1;
    if (ab2 >= 0 && SkillBonus(ab2) > SkillBonus(ab1)) s = ab2;
    riuscita = SkillCheck(s, cd, 0, lore);
    if (riuscita) {
        if (ok) { print (string) ok; new_line; }
        if (premio) { move premio to player; print "(Ottieni ", (a) premio, ".)^"; }
        rtrue;
    }
    if (ko) { print (string) ko; new_line; }
    if (dn) PlayerTakeDamage(TiraMostra(dn, dd, 0), DT_CONTUNDENTE);
    if (sempre && premio && p_hp > 0) { move premio to player; print "^Recuperi comunque ", (the) premio, ".^"; }
    rfalse;
];

[ DaIspirazione o testo;
    if (o.isp_fatta) return;
    o.isp_fatta = 1; p_inspiration = 1;
    new_line;
    if (testo) { print (string) testo; print " "; }
    print "(Ottieni l'Ispirazione eroica.)^";
];

! --------------------------------------------------------------------------
!  Stanze: indizio con la Percezione passiva, uscita sorvegliata da
!  mostri dormienti, testo quando la stanza è superata
! --------------------------------------------------------------------------
[ IndizioPercezione st cd testo;
    if (st.indizio_fatto || DormantHere() == 0) return;
    if (PassivePerception() >= cd) {
        st.indizio_fatto = 1;
        print "^(Percezione passiva) "; print (string) testo; new_line;
    }
];

! Passare oltre dei mostri dormienti: furtivamente con una prova, altrimenti si svegliano
[ UscitaSorvegliata st dest cd;
    if (DormantHere() == 0) return dest;
    if (sneaking) {
        print "Scivoli lungo la parete, senza fare rumore... ";
        if (CheckRoll(SK_FURTIVITA, 0) >= cd) {
            print " Nessuno si muove.^";
            if (st.done == 0) { st.done = 1; StanzaSuperata(st); }
            return dest;
        }
        new_line;
    }
    WakeDormant(0); StartCombat();
    rtrue;
];

! --------------------------------------------------------------------------
!  Abilità speciali dei mostri (usate dentro mturn)
! --------------------------------------------------------------------------
[ AbEvoca m r testo;
    move r to location; give r ostile ~ignaro ~dormiente; r.mdist = 20;
    AddToInitiative(r);
    if (testo) print (string) testo; else print "evoca ", (a) r, "!";
    new_line;
    m = m;
];

[ AbIncantesimo m testo ab cd n d tipo avvelena  dmg;
    if (testo) print (string) testo; else print "lancia un incantesimo contro di te! ";
    print " ";
    if (PlayerSave(ab, cd, 0, (tipo == DT_VELENO) * DT_VELENO)) {
        print "Dimezzi l'effetto. "; dmg = TiraMostra(n, d, 0) / 2;
        PlayerTakeDamage(dmg, tipo);
    } else {
        PlayerTakeDamage(TiraMostra(n, d, 0), tipo);
        if (avvelena && p_hp > 0) { p_cond = p_cond | PC_AVVELENATO; poison_t = 2; print "Sei AVVELENATO fino alla fine del tuo prossimo turno!"; }
    }
    new_line;
    m = m;
];

[ AbRitirata m testo;
    if (testo) print (string) testo; else print "si allontana con un balzo magico. ";
    print " ";
    m.mdist = 30;
    if (m.r_name) { print "Poi "; MonsterRanged(m); } else new_line;
];

! Mano magica recupera il premio di una prova (per esempio dal fondo di un pozzo)
[ ManoMagicaPremio o premio testo;
    if (o.pr_fatta || premio == 0 || parent(premio)) "Una mano spettrale fruga attorno, ma non trova nulla di utile.";
    o.pr_fatta = 1;
    move premio to player;
    if (testo) { print (string) testo; new_line; rtrue; }
    "Una mano spettrale afferra ", (the) premio, " e te lo porta. Lo prendi al volo!";
];
