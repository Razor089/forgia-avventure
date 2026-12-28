! ==========================================================================
!  dnd_magici.h  -  Oggetti magici (e oggetti personalizzati) con la loro scheda: sintonia,
!                   bonus passivi, cariche ed effetti da attivare con USA
!
!  Un oggetto diventa magico aggiungendo «class Magico» e le proprietà mg_* (dichiarate in
!  dnd_core.h). Si combina con le altre classi: Arma ... class Magico, Armatura ... class Magico.
!  I bonus valgono quando l'oggetto è in uso: indossato, impugnato oppure, se non si indossa e
!  non è un'arma, semplicemente portato con sé.
! ==========================================================================

Constant MGE_CURA = 1;     Constant MGE_TEMP = 2;   Constant MGE_MAGIA = 3;  Constant MGE_DANNO = 4;
Constant MGE_AREA = 5;     Constant MGE_TESTO = 6;  Constant MGE_DURATA = 7; Constant MGE_VELENO = 8;
Constant SINTONIE_MAX = 3;
Constant CL_INCANTATORI = 996;   ! tutte le classi che lanciano incantesimi

Object mg_attivi "effetti in corso";    ! pozioni e simili: i loro bonus durano fino al prossimo riposo
Global mg_trovati = 0;     ! 0 = da controllare, 1 = nell'avventura non ce ne sono, 2 = ce ne sono
Global mg_pf_cos = 0;      ! PF massimi dovuti a una Costituzione magica

Class Magico
  with mg_rar 1, mg_tipo 0, mg_testo 0, mg_sint 0, mg_cl 0, mg_on 0, mg_nudo 0,
       mg_bonus 0, mg_dn 0, mg_dd 6, mg_dt DT_FUOCO, mg_solo 0,
       mg_ca 0, mg_ts 0, mg_resist 0, mg_prova 0, mg_car 0, mg_val 0, mg_inc 0, mg_icd 0, mg_prb 0, mg_vel 0,
       mg_luce 0, mg_nocrit 0, mg_iniz 0,
       mg_eff 0, mg_n 0, mg_d 4, mg_k 0, mg_t DT_FUOCO, mg_cd 0, mg_tsa 0, mg_magia 0, mg_liv 0, mg_frase 0,
       mg_cons 0, mg_azb 0, mg_ric 0, cariche 0, cariche_max 0,
       usa [; return UsaMagico(self, 0); ],
       before [;
         Drink, Eat: if (self.mg_cons && self.mg_eff) return UsaMagico(self, 0);
       ],
       after [;
         Examine: SchedaMagica(self); rfalse;
         Wear: if (self.mg_sint && self.mg_on == 0)
                   print "(La sua magia si risveglia solo entrando in sintonia: SINTONIZZATI CON ", (the) self, ".)^";
               rfalse;
         Drop: if (self.mg_on) { self.mg_on = 0; print "(Perdi la sintonia con ", (the) self, ".)^"; }
               rfalse;
       ];

[ CiSonoMagici  o;
    if (mg_trovati == 0) {
        mg_trovati = 1;
        objectloop (o ofclass Magico) { mg_trovati = 2; break; }
    }
    return mg_trovati == 2;
];

! L'oggetto sta dando i suoi bonus passivi?
[ MagicoAttivo o  a;
    if (o in mg_attivi) rtrue;
    if (o notin player) rfalse;
    if (o.mg_eff == MGE_DURATA) rfalse;
    if (o.mg_sint && o.mg_on == 0) rfalse;
    if (o ofclass Arma) { if (o == arma_impugnata) rtrue; rfalse; }
    if (o has clothing && o hasnt worn) rfalse;
    if (o.mg_nudo) {
        if (ScudoImbracciato()) rfalse;
        objectloop (a in player) if (a ofclass Armatura && a has worn) rfalse;
    }
    rtrue;
];

[ MagicoSomma p  o n;
    if (CiSonoMagici() == 0) return 0;
    objectloop (o in player) if (o ofclass Magico) { if (MagicoAttivo(o)) n = n + o.p; }
    objectloop (o in mg_attivi) n = n + o.p;
    return n;
];
[ MagicoMaschera p  o n;
    if (CiSonoMagici() == 0) return 0;
    objectloop (o in player) if (o ofclass Magico) { if (MagicoAttivo(o)) n = n | o.p; }
    objectloop (o in mg_attivi) n = n | o.p;
    return n;
];
[ BonusMagicoCA;  return MagicoSomma(mg_ca); ];
[ BonusMagicoTS;  return MagicoSomma(mg_ts); ];
[ BonusMagicoInc; return MagicoSomma(mg_inc); ];
[ BonusMagicoCD;  return MagicoSomma(mg_icd); ];
[ BonusMagicoProve; return MagicoSomma(mg_prb); ];
[ BonusMagicoVel; return MagicoSomma(mg_vel); ];
[ NienteCritici;  return MagicoSomma(mg_nocrit) > 0; ];
[ IniziativaMagica; return MagicoSomma(mg_iniz) > 0; ];
[ ProvaMagica s; if (CiSonoMagici() == 0) rfalse; if (MagicoMaschera(mg_prova) & PowerOfTwo(s)) rtrue; rfalse; ];
[ ResisteMagico t; if (CiSonoMagici() == 0) rfalse; if (MagicoMaschera(mg_resist) & PowerOfTwo(t)) rtrue; rfalse; ];

! Punteggio di caratteristica, contando gli oggetti che lo portano a un valore fisso
[ Punteggio a  s o;
    s = abil-->a;
    if (CiSonoMagici() == 0) return s;
    objectloop (o in player) if (o ofclass Magico && o.mg_car == a + 1 && o.mg_val > s) { if (MagicoAttivo(o)) s = o.mg_val; }
    objectloop (o in mg_attivi) if (o.mg_car == a + 1 && o.mg_val > s) s = o.mg_val;
    return s;
];

! Bonus a colpire e ai danni di un'arma: infusione dell'artefice o magia propria (non si sommano)
[ BonusArma w  b;
    if (w == 0) return 0;
    if (w ofclass Magico) { if (w.mg_sint == 0 || w.mg_on) b = w.mg_bonus; }
    if (w has infusa && b < 1) b = 1;
    return b;
];
[ ArmaMagica w; if (w has infusa || w ofclass Magico) rtrue; rfalse; ];

! Danni extra dell'arma magica, dopo un colpo a segno
[ DannoMagico tgt crit w  n;
    if (w == 0 || tgt.mhp <= 0) return;
    if (~~(w ofclass Magico)) return;
    if (w.mg_dn == 0 || (w.mg_sint && w.mg_on == 0)) return;
    if (w.mg_solo && tgt hasnt nonmorto) return;
    new_line; print (The) w, ": ";
    n = TiraMostra(w.mg_dn * (1 + crit), w.mg_dd, 0);
    DamageMonster(tgt, n, w.mg_dt, crit);
];

! A ogni comando: PF massimi legati alla Costituzione e oggetti che fanno luce
[ AggiornaMagici  d o;
    if (CiSonoMagici() == 0 || p_class == 0) return;
    d = (AbilMod(COS) - ModBase(COS)) * p_level;
    if (d ~= mg_pf_cos) {
        p_maxhp = p_maxhp + d - mg_pf_cos;
        if (d > mg_pf_cos && p_hp > 0) p_hp = p_hp + d - mg_pf_cos;
        if (p_hp > p_maxhp) p_hp = p_maxhp;
        mg_pf_cos = d;
    }
    objectloop (o in player) if (o ofclass Magico && o.mg_luce) { if (MagicoAttivo(o)) give o light; else give o ~light; }
];

! --- Sintonia ------------------------------------------------------------
[ ContaSintonie  o n; objectloop (o in player) if (o ofclass Magico && o.mg_on) n++; return n; ];

[ StampaClassi m  c n;
    if (m == CL_INCANTATORI) { print "un incantatore"; return; }
    for (c = 1 : c <= 10 : c++) if (m & PowerOfTwo(c)) {
        if (n) print ", ";
        print (PrintClassName) c; n++;
    }
];

[ SintonizzaSub;
    if (~~(noun ofclass Magico)) print_ret (The) noun, " non ha una magia con cui entrare in sintonia.";
    if (noun.mg_sint == 0) print_ret (The) noun, " non richiede sintonia: funziona e basta.";
    if (noun notin player) "Prima devi averl", (genderandnumber) noun, " con te.";
    if (noun.mg_on) "Sei già in sintonia con ", (the) noun, ".";
    if (in_combat || HostilesHere()) "Serve un'ora di calma: non con dei nemici attorno.";
    if (noun.mg_cl && (noun.mg_cl & PowerOfTwo(p_class)) == 0) {
        print (The) noun, " resta inerte. Può entrarci in sintonia solo: "; StampaClassi(noun.mg_cl); ".";
    }
    if (ContaSintonie() >= SINTONIE_MAX)
        "Sei già in sintonia con ", SINTONIE_MAX, " oggetti, il massimo. DESINTONIZZATI DA uno di loro. (SINTONIA per l'elenco.)";
    noun.mg_on = 1;
    print "Passi un'ora a studiare ", (the) noun, " finché ne senti la magia rispondere. Ora siete in sintonia (",
          ContaSintonie(), "/", SINTONIE_MAX, ").^";
    if (noun has clothing && noun hasnt worn) print "(Per usarl", (genderandnumber) noun, " devi anche indossarl", (genderandnumber) noun, ".)^";
    AggiornaMagici();
];

[ DesintonizzaSub;
    if (~~(noun ofclass Magico)) "Non siete in sintonia.";
    if (noun.mg_on == 0) "Non siete in sintonia.";
    noun.mg_on = 0; AggiornaMagici();
    "Lasci andare il legame con ", (the) noun, ".";
];

[ SintoniaSub  o n;
    objectloop (o in player) if (o ofclass Magico && o.mg_on) { if (n) print ", "; else print "Sei in sintonia con: "; print (the) o; n++; }
    if (n == 0) "Non sei in sintonia con nessun oggetto. (SINTONIZZATI CON <oggetto>, al massimo ", SINTONIE_MAX, ".)";
    " (", n, "/", SINTONIE_MAX, ").";
];

! --- Scheda dell'oggetto ---------------------------------------------------
[ NomeRarita r;
    switch (r) {
      1: print "comune"; 2: print "non comune"; 3: print "raro"; 4: print "molto raro"; 5: print "leggendario";
      6: print "artefatto"; default: print "speciale";
    }
];

[ SchedaMagica o;
    print "^[Oggetto ";
    if (o.mg_rar == 0) print "speciale"; else print "magico, ", (NomeRarita) o.mg_rar;
    if (o.mg_tipo) print " - ", (string) o.mg_tipo;
    if (o.mg_sint) {
        print " - richiede sintonia";
        if (o.mg_cl) { print " ("; StampaClassi(o.mg_cl); print ")"; }
    }
    print "]^";
    if (o.mg_testo) print (string) o.mg_testo, "^";
    if (o.cariche_max) print "Cariche: ", o.cariche, "/", o.cariche_max, ".^";
    if (o.mg_sint) {
        if (o.mg_on) print "(Siete in sintonia.)^";
        else print "(Non siete in sintonia: SINTONIZZATI CON ", (the) o, ".)^";
    }
    if (o.mg_eff && o in player) { if (o.mg_cons && o.mg_azb) print "(USA o BEVI ", (the) o, ".)^"; else print "(USA ", (the) o, ".)^"; }
];

[ SchedaMagici  o n;
    if (CiSonoMagici() == 0) return;
    objectloop (o in player) if (o ofclass Magico) {
        if (n) print ", "; else print "^Oggetti magici: ";
        print (name) o; n++;
        if (o.cariche_max) print " [", o.cariche, "/", o.cariche_max, "]";
        if (o.mg_on) print " (in sintonia)"; else if (o.mg_sint) print " (senza sintonia)";
    }
    if (n) print ".";
];

! --- Attivazione (USA, BEVI, LANCIA ... CONTRO) ---------------------------
[ UsaMagico o tgt  sp l n serve;
    if (o notin player) "Prima devi prenderl", (genderandnumber) o, ".";
    if (o.mg_eff == 0) print_ret (The) o, " non va attivat", (genderandnumber) o, ": i suoi effetti valgono finché l", (genderandnumber) o, " usi.";
    if (o.mg_sint && o.mg_on == 0) "Non succede niente: prima devi SINTONIZZARTI CON ", (the) o, ".";
    if (o has clothing && o hasnt worn) "Prima devi indossarl", (genderandnumber) o, ".";
    if (o ofclass Arma && o ~= arma_impugnata) "Prima devi impugnarl", (genderandnumber) o, ".";
    if (o.cariche_max && o.cariche == 0) {
        print (The) o, " non ha più cariche";
        if (o.mg_ric) ": si ricarica con un riposo lungo.";
        ".";
    }
    if (o.mg_eff == MGE_CURA && p_hp >= p_maxhp) "Non sei ferito: meglio conservarl", (genderandnumber) o, ".";
    if (o.mg_eff == MGE_VELENO && (p_cond & PC_AVVELENATO) == 0 && p_hp >= p_maxhp) "Stai bene: meglio conservarl", (genderandnumber) o, ".";
    if (~~CanAct()) rtrue;
    ! bersaglio
    sp = o.mg_magia;
    if (o.mg_eff == MGE_DANNO or MGE_AREA) serve = 1;
    if (o.mg_eff == MGE_MAGIA) {
        if (sp == 0) "Non succede niente.";
        if (p_cond & PC_IRA) "Non puoi lanciare incantesimi mentre sei in ira.";
        if (sp.sp_target == TG_NEMICO) serve = 1;
        if (sp.sp_target == TG_OPZ && tgt ofclass Mostro) serve = 1;
    }
    if (serve) {
        if (~~(tgt ofclass Mostro)) tgt = FirstHostile();
        if (tgt == 0) "Non c'è nessun bersaglio valido.";
        if (tgt has morto) "È già morto.";
        if (~~Provoke(tgt)) "Non hai motivo di farlo.";
        if (~~EnsureCombat()) rtrue;
        if (tgt notin location || tgt.mhp <= 0) { AfterCombatCommand(); rtrue; }
        if (o.mg_eff == MGE_MAGIA && sp.sp_gittata && tgt.mdist > sp.sp_gittata)
            print_ret (The) tgt, " è troppo lontan", (genderandnumber) tgt, ": ", (name) sp, " arriva a ", (Metri) sp.sp_gittata, " metri.";
    } else tgt = 0;
    if (o.mg_eff == MGE_MAGIA) {
        if (sp.prima) { if (~~sp.prima(tgt)) rtrue; }
        if (sp.sp_contatto && in_combat && tgt) {
            if (t_action == 0) { if (~~UseAction()) rtrue; }
            if (~~MoveToTarget(tgt)) rtrue;
        }
    }
    if (o.mg_azb) { if (~~UseBonusAction()) rtrue; } else { if (~~UseAction()) rtrue; }
    ! consumo
    if (o.mg_cons) { if (o.mg_eff == MGE_DURATA) move o to mg_attivi; else remove o; o.mg_on = 0; }
    else if (o.cariche_max) o.cariche--;
    if (tgt) { FineSantuario(); give tgt ~ignaro; t_attacked = 1; }
    if (o.mg_frase) print (string) o.mg_frase, " ";
    else if (o.mg_eff ~= MGE_MAGIA) print "Usi ", (the) o, ". ";
    switch (o.mg_eff) {
      MGE_CURA: HealPlayer(TiraMostra(o.mg_n, o.mg_d, o.mg_k)); print "Ora hai ", (PrintHP) 0, ".^";
      MGE_VELENO:
        if (p_cond & PC_AVVELENATO) { p_cond = p_cond & (~PC_AVVELENATO); print "Il veleno si dissolve. "; }
        if (o.mg_n) { HealPlayer(TiraMostra(o.mg_n, o.mg_d, o.mg_k)); print "Ora hai ", (PrintHP) 0, "."; }
        new_line;
      MGE_TEMP: n = TiraMostra(o.mg_n, o.mg_d, o.mg_k); if (n > p_temphp) p_temphp = n; print "Ora hai ", (PrintHP) 0, ".^";
      MGE_DANNO: ColpoMagico(o, tgt); new_line;
      MGE_AREA:
        new_line;
        objectloop (tgt ofclass Mostro)
            if (tgt in location && tgt has ostile && tgt.mhp > 0) { give tgt ~ignaro; ColpoMagico(o, tgt); new_line; if (deadflag) rtrue; }
      MGE_DURATA: print "L'effetto durerà fino al prossimo riposo.^"; AggiornaMagici();
      MGE_TESTO: new_line;
      MGE_MAGIA:
        l = o.mg_liv; if (l < sp.sp_lvl) l = sp.sp_lvl;
        if (sp.sp_conc) { if (sp.sp_area) StartConcentration(sp, 0); else StartConcentration(sp, tgt); }
        print (The) o, " sprigiona ", (name) sp;
        if (l > sp.sp_lvl && sp.sp_lvl > 0) print " al ", l, "° livello";
        print ". ";
        bonus_inc = 0; bonus_inc_once = 0;
        mg_cd_ora = o.mg_cd;
        sp.cast(tgt, l);
        mg_cd_ora = 0;
        if (sp ~= sp_invisibile && tgt) FineInvisibilita();
    }
    if (o.mg_eff == MGE_DANNO or MGE_AREA) FineInvisibilita();
    if (o.mg_cons == 0 && o.cariche_max) print "(Cariche rimaste: ", o.cariche, ".)^";
    AfterCombatCommand();
    rtrue;
];

! Danni a un bersaglio; con il tiro salvezza riuscito, metà
[ ColpoMagico o m  n;
    n = TiraMostra(o.mg_n, o.mg_d, o.mg_k);
    if (o.mg_tsa) { if (MonsterSave(m, o.mg_tsa - 1, CdMagico(o), 0)) n = n / 2; }
    DamageMonster(m, n, o.mg_t, 0);
];
[ CdMagico o; if (o.mg_cd) return o.mg_cd; return SpellDC(); ];

! Riposi: gli effetti temporanei finiscono, con quello lungo tornano le cariche
[ FineEffettiMagici  o nxt n;
    if (CiSonoMagici() == 0) return;
    for (o = child(mg_attivi) : o : o = nxt) { nxt = sibling(o); remove o; n++; }
    if (n) print "(Gli effetti magici temporanei svaniscono.)^";
    AggiornaMagici();
];
[ RicaricaMagici  o n;
    if (CiSonoMagici() == 0) return;
    objectloop (o ofclass Magico) if (parent(o) && o.cariche < o.cariche_max && o.mg_ric) {
        if (o.mg_ric == 1 || o.cariche_max < 3) o.cariche = o.cariche_max;
        else {
            n = o.cariche + random(o.cariche_max - 1) + 1;
            if (n > o.cariche_max) n = o.cariche_max;
            o.cariche = n;
        }
    }
];

[ PuoUsareBonus o;
    if (o ofclass Magico && o.mg_eff && o.mg_azb) {
        if (o.mg_sint && o.mg_on == 0) rfalse;
        if (o.cariche_max && o.cariche == 0) rfalse;
        if (o has clothing && o hasnt worn) rfalse;
        if (o ofclass Arma && o ~= arma_impugnata) rfalse;
        if (o.mg_eff == MGE_CURA && p_hp >= p_maxhp) rfalse;
        if (o.mg_eff == MGE_VELENO && (p_cond & PC_AVVELENATO) == 0) rfalse;
        rtrue;
    }
    rfalse;
];
[ BonusMagici  o; if (CiSonoMagici() == 0) rfalse; objectloop (o in player) if (PuoUsareBonus(o)) rtrue; rfalse; ];

! --- Voci di INFO ----------------------------------------------------------
VoceInfo "Sintonia" Enciclopedia with name 'sintonia' 'sintonizzati' 'sintonizza',
  testo "alcuni oggetti magici funzionano solo dopo un'ora passata a legarsi a loro: SINTONIZZATI CON <oggetto>, lontano dai nemici. Al massimo tre alla volta; DESINTONIZZATI DA <oggetto> ne libera uno. Posare l'oggetto spezza il legame. SINTONIA elenca i tuoi.";
VoceInfo "Oggetti magici" Enciclopedia with name 'oggetti' 'magici' 'oggetto' 'rarità',
  testo "ESAMINA un oggetto magico per leggerne la scheda: rarità (comune, non comune, raro, molto raro, leggendario), sintonia, effetti e cariche. I bonus di armi, armature e oggetti da indossare valgono finché li usi; bacchette, pozioni e pergamene si attivano con USA <oggetto> [CONTRO <nemico>]. Molte cariche tornano con un riposo lungo.";
