! ==========================================================================
!  dnd_actions.h  -  Azioni del PG: attacchi, azioni standard, privilegi
! ==========================================================================

[ WeaponAbility w;
    if (w == 0) {
        if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) return INT;
        if (p_class == CL_LADRO && p_sub == 4 && p_level >= 3 && AbilMod(DES) > AbilMod(FOR)) return DES;
        if (MonacoLibero()) { if (AbilMod(DES) > AbilMod(FOR)) return DES; }
        return FOR;
    }
    ! Fabbro da battaglia: l'Intelligenza con le armi magiche (infuse o incantate)
    if (p_class == CL_ARTEFICE && p_sub == 4 && p_level >= 3 && AbilMod(INT) > AbilMod(FOR) && AbilMod(INT) > AbilMod(DES)) { if (ArmaMagica(w)) return INT; }
    if (w.wprops & WP_DISTANZA) return DES;
    if (ArmaPatto(w)) { if (AbilMod(CAR) > AbilMod(FOR) && AbilMod(CAR) > AbilMod(DES)) return CAR; }
    if (AbilMod(DES) > AbilMod(FOR) && ArmaMonaco(w)) { if (MonacoLibero()) return DES; }
    if ((w.wprops & WP_ACCURATA) && AbilMod(DES) > AbilMod(FOR)) return DES;
    return FOR;
];

[ UsingTwoHands w;
    if (w == 0) rfalse;
    if (w.wprops & WP_DUEMANI) rtrue;
    if ((w.wprops & WP_VERSATILE) && ScudoImbracciato() == 0) rtrue;
    rfalse;
];

[ HasMasteryOn w;
    if (w == 0) rfalse;
    if (MasterySlots() == 0) rfalse;
    if (w has padroneggiata) rtrue;
    rfalse;
];

! Movimento verso un bersaglio per attaccarlo in mischia
[ MoveToTarget tgt  need o;
    if (tgt.mcond & MC_LEVITATO) { print (The) tgt, " è sospes", (genderandnumber) tgt, " a mezz'aria: non puoi raggiunger", (itorthem) tgt, " in mischia.^"; rfalse; }
    if (p_cond & PC_LEVITA) { print "Fluttui a mezz'aria: da qui puoi colpire solo a distanza.^"; rfalse; }
    if (tgt.mdist <= 5) rtrue;
    need = tgt.mdist - 5;
    if (t_move > 0 && (p_cond & (PC_DISIMPEGNO | PC_INVISIBILE)) == 0) {
        objectloop (o ofclass Mostro)
            if (o ~= tgt && o in location && o has ostile && o.mhp > 0 && o.mdist <= 5 && (~~MonsterDisabled(o)) && o ~= scosso) {
                print "^> ", (The) o, " ti colpisce mentre ti allontani (attacco di opportunità): ";
                MonsterMelee(o);
                if (deadflag || p_hp == 0) rfalse;
            }
    }
    objectloop (o ofclass Mostro)
        if (o ~= tgt && o in location && o has ostile && o.mdist <= 5) o.mdist = 5 + need;
    if (need > t_move) {
        if (t_move > 0) {
            tgt.mdist = tgt.mdist - t_move;
            print "Corri verso ", (the) tgt, " ma non riesci a raggiunger", (itorthem) tgt,
                  ": ora è a ", tgt.mdist / 5 * 3 / 2, " metri e hai esaurito il movimento.
                  Puoi SCATTARE (usa l'azione) per arrivarci, attaccare a distanza, o PASSARE.^";
            t_move = 0; t_mosso = 1;
            rfalse;
        }
        print (The) tgt, " è troppo lontan", (genderandnumber) tgt, " e hai esaurito il movimento. Puoi SCATTARE, attaccare a distanza o PASSARE.^";
        rfalse;
    }
    t_move = t_move - need; t_mosso = 1;
    tgt.mdist = 5;
    print "Ti lanci contro ", (the) tgt, ". ";
    rtrue;
];

[ FightSub  tgt w ranged i;
    tgt = noun;
    if (tgt == 0 || tgt == player) {
        ! senza bersaglio si continua con l'ultimo mostro attaccato, se è ancora qui
        if (ultimo_bersaglio && ultimo_bersaglio in location && ultimo_bersaglio.mhp > 0 && ultimo_bersaglio hasnt morto)
            tgt = ultimo_bersaglio;
        else tgt = FirstHostile();
    }
    if (tgt == 0) "Non c'è nessuno da attaccare, qui.";
    if (~~(tgt ofclass Mostro)) "Attaccare ", (the) tgt, " non servirebbe a nulla.";
    if (tgt has morto) "Non c'è più bisogno di infierire.";
    if (~~Provoke(tgt)) "Non hai motivo di attaccare ", (the) tgt, ".";
    w = second;
    if (w == 0) w = arma_impugnata;
    if (w && (~~(w ofclass Arma))) { print_ret (The) w, " non è un'arma."; }
    if (w && w notin player) "Non hai ", (the) w, ".";
    ultimo_bersaglio = tgt;
    if (~~EnsureCombat()) rtrue;
    if (tgt notin location || tgt.mhp <= 0) { AfterCombatCommand(); rtrue; }
    if (~~CanAct()) rtrue;
    if (t_action == 0) { if (~~UseAction()) rtrue; }
    ranged = 0;
    if (w && (w.wprops & WP_DISTANZA)) ranged = 1;
    if (w == 0 && Infiltrato()) ranged = 1;    ! Lanciatore di fulmini
    if (ranged == 0 && PortataElementi(w, tgt) == 0) { if (~~MoveToTarget(tgt)) rtrue; }
    t_action--;
    PlayerWeaponAttack(tgt, w, 0);
    for (i = AttacchiExtra() : i > 0 && deadflag == 0 && p_hp > 0 : i--) {
        if (tgt.mhp <= 0 || tgt notin location) {
            tgt = FirstHostile();
            if (tgt == 0) break;
            if (~~ranged) { if (tgt.mdist > 5 && tgt.mdist - 5 > t_move) break; MoveToTarget(tgt); }
        }
        print "^(Attacco extra) ";
        PlayerWeaponAttack(tgt, w, 0);
    }
    AttaccoOrda(tgt, w, ranged);    ! Cacciatore: Devastatore dell'orda
    AfterCombatCommand();
];

! Lancio di un'arma da lancio o di un oggetto speciale
[ ThrowAttack w tgt;
    if (~~(tgt ofclass Mostro)) rfalse;
    if (w ofclass Magico) { if (w.mg_eff && ~~(w ofclass Arma)) return UsaMagico(w, tgt); }
    if (tgt has morto) "È già morto.";
    if (~~Provoke(tgt)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (tgt notin location || tgt.mhp <= 0) { AfterCombatCommand(); rtrue; }
    if (~~UseAction()) rtrue;
    if (w provides lancio_speciale) { FineSantuario(); w.lancio_speciale(tgt); FineInvisibilita(); }
    else PlayerWeaponAttack(tgt, w, 1);
    AfterCombatCommand();
    rtrue;
];

[ PlayerWeaponAttack tgt w thrown  ab mod hit adv r tot crit melee n d dmg dmg2 two smite s ma b crt sn sn2 fr t;
    melee = 1;
    if (w && (w.wprops & WP_DISTANZA)) melee = 0;
    if (thrown) melee = 0;
    if (w == 0 && Infiltrato()) melee = 0;
    FineSantuario();
    ab = WeaponAbility(w);
    mod = AbilMod(ab);
    hit = mod;
    if (IsProficientWeapon(w)) hit = hit + ProfBonus();
    hit = hit + BonusArma(w);
    if (w == 0 && Artigli()) hit++;
    if (melee == 0 && p_style == ST_TIRO && w && (w.wprops & WP_DISTANZA)) hit = hit + 2;
    if (p_cond & PC_ARMASACRA) { b = AbilMod(CAR); if (b < 1) b = 1; hit = hit + b; }
    if (p_cond & PC_IRA) { rage_ext = 1; }
    t_attacked = 1;
    if (thrown && w provides quanti && w ~= inf_lancio) {    ! Ritorno dell'arma: torna in mano
        w.quanti--;
        if (w.quanti <= 0) { move w to location; if (arma_impugnata == w) arma_impugnata = 0; }
    }
    ! vantaggio / svantaggio
    adv = 0;
    if (p_cond & PC_NASCOSTO) { adv++; p_cond = p_cond & (~PC_NASCOSTO); }
    if (p_cond & PC_MIRA) { adv++; p_cond = p_cond & (~PC_MIRA); }
    if ((p_cond & PC_IRRUENTO) && melee && ab == FOR) adv++;
    if (tgt has ignaro) adv++;
    if (tgt.mcond & MC_PRONO) { if (tgt.mdist <= 5) adv++; else adv--; }
    if (tgt.mcond & (MC_PRIVOSENSI | MC_PARALIZZATO)) adv++;
    if (tgt.vex_t) { adv++; tgt.vex_t = 0; }
    if (tgt.trac_t) { adv++; tgt.trac_t = 0; }
    if (tgt.mcond & (MC_ACCECATO | MC_LUMIN | MC_TRATTENUTO)) adv++;
    if (p_cond & PC_INVISIBILE) { adv++; FineInvisibilita(); }
    adv = adv + AdvSottoclasse(tgt) + AdvClassi(tgt);
    if (p_cond & PC_PRONO) adv--;
    if (p_cond & PC_AVVELENATO) adv--;
    if (melee == 0 && AnyEngagedActive()) adv--;
    if (w && (w.wprops & WP_PESANTE)) {
        if (melee && abil-->FOR < 13) adv--;
        if (melee == 0 && abil-->DES < 13) adv--;
    }
    if (adv > 1) adv = 1; if (adv < -1) adv = -1;
    give tgt ~ignaro;
    print "Attacchi ", (the) tgt;
    if (w) { if (thrown) print " lanciando "; else print " con "; print (the) w; }
    else NomeArmaNaturale();
    print ": ";
    r = D20PlayerAdv(adv);
    tot = r + hit;
    print " ", (PrintSigned) hit;
    if (p_cond & PC_BENEDETTO) { b = random(4); print " +", b, " (Benedizione)"; tot = tot + b; }
    print " = ", tot, " contro CA ", tgt.mac;
    crt = CritRange();
    if (r >= crt) crit = 1;
    if (r == 1 || (tot < tgt.mac && crit == 0)) {
        if (crit == 0 && r ~= 1 && OfferRerollAttack()) {
            r = D20PlayerAdv(adv); tot = r + hit;
            print " ", (PrintSigned) hit, " = ", tot;
            if (r >= crt) crit = 1;
        }
    }
    if (r ~= 1 && tot < tgt.mac && crit == 0) {
        b = BonusMancato(tgt.mac - tot);
        if (b) { tot = tot + b; print " = ", tot; }
    }
    if (r == 1 || (tot < tgt.mac && crit == 0)) {
        if (r == 1) print ": 1 naturale, mancato automatico!^"; else print ": mancato!^";
        if (HasMasteryOn(w) && w.mastery == MA_STRISCIO && mod > 0) {
            print "(Colpo di striscio) La lama sfiora comunque il bersaglio: ";
            DamageMonster(tgt, mod, w.dmg_t, 0);
            new_line;
        }
        return;
    }
    if (melee && (tgt.mcond & (MC_PRIVOSENSI | MC_PARALIZZATO))) crit = 1;
    if (crit) print ": COLPO CRITICO!^"; else print ": colpito!^";
    ! --- danni: si tirano i dadi, si chiedono le scelte (Punizione divina, manovre), poi si mostra il calcolo
    if (w) { n = w.dmg_n; d = w.dmg_d; if ((w.wprops & WP_VERSATILE) && UsingTwoHands(w)) d = w.vers_d;
             if (n == 1 && d < DadoMarziale() && ArmaMonaco(w)) { if (MonacoLibero()) d = DadoMarziale(); } }
    else { d = ArmaNaturaleD(); if (seconda_lama) d = 4; n = (d > 0); }
    if (crit) n = n * 2;
    two = (p_style == ST_ARMIGRANDI && melee && UsingTwoHands(w));
    dmg = TiraDadi(n, d, two, 0);
    dmg2 = -1;
    if ((p_feat == FT_AGGRESSORE || p_feat2 == FT_AGGRESSORE) && t_savage == 0 && n > 0) {
        t_savage = 1;
        b = TiraDadi(n, d, two, 32);
        if (b > dmg) { CopiaDadi(32, 0, n); dmg2 = dmg; dmg = b; } else dmg2 = b;
    }
    if (n == 0) dmg = 1;
    dmg = dmg + mod;
    dmg = dmg + BonusArma(w);
    if (p_style == ST_DUELLARE && melee && w && (~~UsingTwoHands(w))) dmg = dmg + 2;
    if ((p_cond & PC_IRA) && ab == FOR) dmg = dmg + 2;
    ! Attacco furtivo
    sn = 0;
    if (p_class == CL_LADRO && t_sneak == 0 && adv > 0 && ((w && (w.wprops & (WP_ACCURATA | WP_DISTANZA))) || (w == 0 && n > 0))) {
        sn = SneakDice(); if (crit) sn = sn * 2;
        dmg = dmg + TiraDadi(sn, 6, 0, 8); t_sneak = 1;
    }
    ! Frenesia del berserker
    fr = 0;
    if (p_class == CL_BARBARO && p_sub == 1 && p_level >= 3 && (p_cond & PC_IRA) && (p_cond & PC_IRRUENTO) && t_frenzy == 0 && ab == FOR) {
        fr = 2; if (crit) fr = 4;
        dmg = dmg + TiraDadi(fr, 6, 0, 16); t_frenzy = 1;
    }
    ! Punizione divina: si sceglie subito dopo aver colpito, prima dei danni
    smite = 0;
    if (p_class == CL_PALADINO && melee && t_bonus && sp_punizione has conosciuto
        && (smite_free || SlotAvailable(1)) && dmg < tgt.mhp) {
        s = 1; if (smite_free == 0) s = LowestSlot();
        sn2 = 1 + s; if (tgt has nonmorto) sn2++;
        print "[Usi Punizione divina (azione bonus";
        if (smite_free) print ", gratuita"; else print ", consuma uno slot di ", s, "° livello";
        print "): +", sn2, "d8 danni radianti";
        if (crit) print ", raddoppiati dal critico";
        print "? (sì/no)] ";
        if (YesOrNo()) {
            t_bonus = 0;
            s = 1;
            if (smite_free) smite_free = 0;
            else { s = LowestSlot(); SpendSlot(s); }
            sn2 = 1 + s;
            if (tgt has nonmorto) sn2++;
            if (crit) sn2 = sn2 * 2;
            smite = TiraDadi(sn2, 8, 0, 40);
        }
    }
    PromptiDanniSub(tgt, crit, dmg);
    ! --- il calcolo dei danni
    print "Danni: ";
    if (n) {
        MostraDadi(n, d, 0);
        if (two) print " (armi grandi: 1 e 2 contano 3)";
        if (dmg2 >= 0) print " [Aggressore selvaggio: l'altro tiro faceva ", dmg2, "]";
    } else print "1 (colpo senz'armi)";
    if (mod) print " ", (PrintSigned) mod, " (", (PrintAbilName) ab, ")";
    if (BonusArma(w)) { print " +", BonusArma(w); if (w has infusa && BonusArma(w) == 1) print " (infusione)"; else print " (magia)"; }
    if (p_style == ST_DUELLARE && melee && w && (~~UsingTwoHands(w))) print " +2 (Duellare)";
    if ((p_cond & PC_IRA) && ab == FOR) print " +2 (ira)";
    if (sn) { print " + "; MostraDadi(sn, 6, 8); print " Attacco furtivo"; }
    if (fr) { print " + "; MostraDadi(fr, 6, 16); print " Frenesia"; }
    dmg = dmg + DanniExtraSub(tgt, crit, w, melee) + DanniExtraClassi(tgt, crit, w);
    if (dmg < 1) { dmg = 1; print " (minimo 1)"; }
    if (w) t = TipoDannoArma(w, tgt); else t = TipoArmaNaturale();
    print " = ", dmg, " ", (PrintDmgType) t, ".^";
    b = DamageMonster(tgt, dmg, t, crit);
    if (smite) {
        new_line;
        if (tgt.mhp > 0) {
            print "Punizione divina: la tua arma si accende di luce sacra! "; MostraDadi(sn2, 8, 40);
            print " = ", smite, " radianti. ";
            b = b + DamageMonster(tgt, smite, DT_RADIANTE, crit);
            if (deadflag == 0) print "(Totale del colpo: ", b, " danni.)";
            new_line;
            DopoPunizione();
        }
    }
    if (p_cond & PC_FAVORE && tgt.mhp > 0) {
        new_line; print "Favore divino: "; b = TiraDadi(1 + crit, 4, 0, 8); MostraDadi(1 + crit, 4, 8);
        print " = ", b, " radianti. "; DamageMonster(tgt, b, DT_RADIANTE, crit);
    }
    DanniSeparatiSub(tgt, crit, melee);
    DopoColpoClassi(tgt, crit, w);
    DannoMagico(tgt, crit, w);
    if (tgt.mhp > 0) new_line;
    ! --- padronanza
    if (HasMasteryOn(w) && tgt.mhp > 0) {
        ma = w.mastery;
        switch (ma) {
          MA_VESSAZIONE: tgt.vex_t = 2; print "(Vessazione: avrai vantaggio al prossimo attacco contro ", (the) tgt, ".)^";
          MA_PROSC: tgt.mcond = tgt.mcond | MC_PROSC; print "(Prosciugamento: ", (the) tgt, " avrà svantaggio al suo prossimo attacco.)^";
          MA_LENTEZZA: tgt.mcond = tgt.mcond | MC_RALLENTATO; print "(Lentezza: la velocità ", (artdi) tgt, " cala di 3 metri.)^";
          MA_ROVESC:
            print "(Rovesciamento) ";
            if (~~MonsterSave(tgt, COS, 8 + mod + ProfBonus(), 0)) {
                tgt.mcond = tgt.mcond | MC_PRONO; print (The) tgt, " cade a terra prono!^";
            } else new_line;
          MA_SPINTA:
            tgt.mdist = 15;
            print "(Spinta: scaraventi ", (the) tgt, " a 3 metri da te.)^";
        }
    }
    DopoColpoSub(tgt);
    TecnicheMonaco(tgt, w, crit);
    if (HasMasteryOn(w) && w.mastery == MA_DOPPIO && t_cleave == 0 && melee) CleaveAttack(tgt, w, mod);
];

[ OfferRerollAttack;
    if (p_inspiration == 0) rfalse;
    print "^[Mancato. Usi l'Ispirazione eroica per ritirare? (sì/no)] ";
    if (YesOrNo()) { p_inspiration = 0; print "Ritiri: "; rtrue; }
    rfalse;
];

[ CleaveAttack first w mod  o other r tot hit dmg;
    objectloop (o ofclass Mostro)
        if (o ~= first && o in location && o has ostile && o.mhp > 0 && o.mdist <= 5) other = o;
    if (other == 0) return;
    t_cleave = 1;
    hit = mod + ProfBonus() + BonusArma(w);
    print "(Doppio fendente) Il colpo prosegue verso ", (the) other, ": ";
    r = D20PlayerAdv(0); tot = r + hit;
    print " ", (PrintSigned) hit, " = ", tot, " contro CA ", other.mac;
    if (r == 1 || (tot < other.mac && r ~= 20)) { print ": mancato!^"; return; }
    print ": colpito! ";
    print "Danni: "; dmg = TiraDadi(w.dmg_n, w.dmg_d, 0, 0); MostraDadi(w.dmg_n, w.dmg_d, 0);
    if (p_cond & PC_IRA) { dmg = dmg + 2; print " +2 (ira)"; }
    if (dmg < 1) dmg = 1;
    print " = ", dmg, ". ";
    DamageMonster(other, dmg, w.dmg_t, 0);
    new_line;
];

! Rende ostile un bersaglio che il PG decide di attaccare. Le creature
! dormienti restano "ignare": il PG le coglie di sorpresa.
[ Provoke tgt;
    if (tgt has ostile) rtrue;
    if (tgt has guardingo) { give tgt ostile; MakeGroupHostile(tgt); rtrue; }
    if (tgt has pacifico) { give tgt ostile ~pacifico; MakeGroupHostile(tgt); rtrue; }
    if (tgt has dormiente) {
        print "Prima che possano reagire, li cogli di sorpresa!^";
        WakeDormant(1);
        rtrue;
    }
    rfalse;
];

[ MakeGroupHostile m  o;
    objectloop (o ofclass Mostro)
        if (o in location && o has guardingo) { give o ostile; give o ~guardingo; }
    give m ~guardingo;
];

! --- Azioni standard ---------------------------------------------------
[ DodgeSub;
    if (~~in_combat) "Non sei in combattimento.";
    if (~~UseAction()) rtrue;
    p_cond = p_cond | PC_SCHIVATA;
    print "Ti concentri sulla difesa (Schivata): fino al tuo prossimo turno gli attacchi contro di te
           hanno svantaggio e hai vantaggio ai TS su Destrezza.^";
    AfterCombatCommand();
];

[ DisengageSub;
    if (~~in_combat) "Non sei in combattimento.";
    if (~~CanAct()) rtrue;
    if (p_class == CL_LADRO && p_level >= 2 && t_bonus) { t_bonus = 0; print "(Azione scaltra) "; }
    else if (AquilaInIra() && t_bonus) { t_bonus = 0; print "(Spirito dell'aquila) "; }
    else if (p_class == CL_MONACO && p_level >= 2 && t_bonus) { t_bonus = 0; print "(Difesa paziente) "; }
    else if (~~UseAction()) rtrue;
    p_cond = p_cond | PC_DISIMPEGNO;
    print "Ti disimpegni: per il resto del turno puoi allontanarti senza subire attacchi di opportunità.^";
    AfterCombatCommand();
];

[ DashSub o;
    if (~~in_combat) "Non sei in combattimento: puoi muoverti liberamente.";
    if (~~CanAct()) rtrue;
    if (p_class == CL_LADRO && p_level >= 2 && t_bonus) { t_bonus = 0; print "(Azione scaltra) "; }
    else if (AquilaInIra() && t_bonus) { t_bonus = 0; print "(Spirito dell'aquila) "; }
    else if (p_class == CL_MONACO && p_level >= 2 && t_bonus) { t_bonus = 0; print "(Passo del vento) "; }
    else if (conc_spell == sp_ritirata && t_bonus) { t_bonus = 0; print "(Ritirata rapida) "; }
    else if (p_species == SP_ORCO && adren_left > 0 && t_bonus) { t_bonus = 0; adren_left--; p_temphp = ProfBonus();
        print "(Impeto di adrenalina: ottieni ", ProfBonus(), " PF temporanei) "; }
    else if (~~UseAction()) rtrue;
    t_move = t_move + 30 + VelocitaClassi();
    print "Scatti: il tuo movimento disponibile aumenta di ", (Metri) 30 + VelocitaClassi(), " metri.";
    o = FirstHostile();
    if (o && o.mdist > 5 && AnyEngagedActive() == 0) {
        if (o.mdist - 5 <= t_move) { t_move = t_move - (o.mdist - 5); o.mdist = 5; t_mosso = 1; print " Raggiungi ", (the) o, ": ora siete in mischia."; }
        else { o.mdist = o.mdist - t_move; t_move = 0; print " Ti avvicini ", (arta) o, " (ora a ", o.mdist / 5 * 3 / 2, " metri)."; }
    }
    new_line;
    AfterCombatCommand();
];

[ HideSub  tot o best;
    if (~~in_combat) {
        if (sneaking) "Ti stai già muovendo furtivamente.";
        sneaking = 1;
        "Procedi furtivamente, attento a ogni passo. (Quando entrerai in un luogo con dei nemici
         farai una prova di Furtività. Scrivi SCOPERTO per smettere.)";
    }
    if (~~CanAct()) rtrue;
    if (AnyEngagedActive()) "Non puoi nasconderti mentre un nemico ti sta addosso.";
    if (p_class == CL_LADRO && p_level >= 2 && t_bonus) { t_bonus = 0; print "(Azione scaltra) "; }
    else if (~~UseAction()) rtrue;
    best = 15;
    objectloop (o ofclass Mostro) if (o in location && o has ostile && o.mpp > best) best = o.mpp;
    tot = CheckRoll(SK_FURTIVITA, 0);
    if (tot >= best) {
        p_cond = p_cond | PC_NASCOSTO;
        print " Sparisci nell'ombra: il tuo prossimo attacco avrà vantaggio.^";
    } else print " Non trovi un nascondiglio adatto: ti vedono ancora (serviva ", best, ").^";
    AfterCombatCommand();
];

[ UnsneakSub; sneaking = 0; "Smetti di muoverti furtivamente."; ];

[ RetreatSub;
    if (~~in_combat) "Non c'è nessuno da cui allontanarsi.";
    if (~~CanAct()) rtrue;
    if (t_move < 15) "Non ti resta abbastanza movimento.";
    if (OpportunityAttacks()) rtrue;
    if (deadflag) rtrue;
    MoveAway(t_move);
    print "Arretri di ", t_move / 5 * 3 / 2, " metri, mettendo distanza tra te e i nemici.^";
    t_move = 0;
    AfterCombatCommand();
];

[ MoveAway feet  o;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile) o.mdist = o.mdist + feet;
];

[ ShoveSub;
    if (~~(noun ofclass Mostro)) rfalse;
    if (noun has morto) "È già morto.";
    if (~~Provoke(noun)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (~~CanAct()) rtrue;
    if (t_action == 0) { if (~~UseAction()) rtrue; }
    if (~~MoveToTarget(noun)) rtrue;
    t_action--; t_attacked = 1; if (p_cond & PC_IRA) rage_ext = 1;
    print "Cerchi di buttare a terra ", (the) noun, " con una spallata. ";
    if (~~MonsterSave(noun, DES, 8 + AbilMod(FOR) + ProfBonus(), 0)) {
        noun.mcond = noun.mcond | MC_PRONO;
        print (The) noun, " finisce a terra, prono!^";
    } else print (The) noun, " resta in piedi.^";
    AfterCombatCommand();
];

[ PassSub;
    if (~~in_combat) "Il tempo passa.";
    print "Concludi il tuo turno.^";
    EndPlayerTurn();
];

[ WieldSub;
    if (~~(noun ofclass Arma)) "Non è un'arma.";
    if (noun notin player) "Prima devi prenderl", (itorthem) noun, ".";
    if ((noun.wprops & WP_DUEMANI) && ScudoImbracciato())
        "Ti servono entrambe le mani: togli prima lo scudo.";
    arma_impugnata = noun;
    "Impugni ", (the) noun, ".";
];

! --- Privilegi di classe ---------------------------------------------
[ RageSub;
    if (p_class ~= CL_BARBARO) "Non sei un barbaro.";
    if (p_cond & PC_IRA) "Sei già in preda all'ira!";
    if (rage_left == 0) "Non hai più ire disponibili: devi riposare.";
    if (~~in_combat) "Non c'è nessun nemico contro cui sfogare l'ira.";
    if (~~UseBonusAction()) rtrue;
    rage_left--; rage_ext = 1;
    p_cond = p_cond | PC_IRA;
    if (conc_spell) EndConcentration(0);
    print "Un ruggito primordiale ti esplode dal petto: entri in IRA! (Resistenza ai danni contundenti,
           perforanti e taglienti; +2 ai danni con attacchi basati sulla Forza; vantaggio alle prove e ai TS
           su Forza.) Ire rimaste: ", rage_left, ".^";
    InizioIraSub();
    AfterCombatCommand();
];

[ RecklessSub;
    if (p_class ~= CL_BARBARO || p_level < 2) "Solo un barbaro di 2° livello può attaccare irruentemente.";
    if (~~in_combat) "Non sei in combattimento.";
    if (t_attacked) "Devi decidere di essere irruento prima del tuo primo attacco del turno.";
    p_cond = p_cond | PC_IRRUENTO;
    "Abbandoni ogni prudenza: in questo turno i tuoi attacchi in mischia basati sulla Forza hanno
     vantaggio, ma fino al tuo prossimo turno anche gli attacchi contro di te hanno vantaggio.";
];

[ SecondWindSub  h;
    if (p_class ~= CL_GUERRIERO) "Non sei un guerriero.";
    if (sw_left == 0) "Hai esaurito gli usi di Recuperare energie.";
    if (~~UseBonusAction()) rtrue;
    sw_left--;
    h = random(10) + p_level;
    HealPlayer(h);
    print "Stringi i denti e recuperi energie: +", h, " PF (", (PrintHP) 0, "). Usi rimasti: ", sw_left, ".^";
    AfterCombatCommand();
];

[ ActionSurgeSub;
    if (p_class ~= CL_GUERRIERO || p_level < 2) "Non possiedi Azione impetuosa.";
    if (surge_left == 0) "Hai già usato Azione impetuosa: devi riposare.";
    if (~~in_combat) "Non sei in combattimento.";
    surge_left--; t_action++;
    "Con uno sforzo sovrumano ti concedi un'azione in più in questo turno!";
];

[ SteadyAimSub;
    if (p_class ~= CL_LADRO || p_level < 3) "Solo un ladro di 3° livello può usare Mira stabile.";
    if (~~in_combat) "Non sei in combattimento.";
    if (~~UseBonusAction()) rtrue;
    p_cond = p_cond | PC_MIRA; t_move = 0;
    "Ti fermi e prendi la mira con calma: il tuo prossimo attacco in questo turno avrà vantaggio.";
];

[ LayOnHandsSub  n need;
    if (p_class ~= CL_PALADINO) "Non sei un paladino.";
    if (loh_pool == 0) "La tua riserva di Imposizione delle mani è esaurita.";
    if (p_cond & PC_AVVELENATO && loh_pool >= 5) {
        if (~~UseBonusAction()) rtrue;
        loh_pool = loh_pool - 5; p_cond = p_cond & (~PC_AVVELENATO);
        "Imponi le mani su te stesso e il veleno si dissolve. (Riserva: ", loh_pool, ")";
    }
    if (p_hp >= p_maxhp) "Non sei ferito.";
    need = p_maxhp - p_hp;
    n = need; if (noun ofclass Mostro) n = need;
    if (n > loh_pool) n = loh_pool;
    if (~~UseBonusAction()) rtrue;
    loh_pool = loh_pool - n;
    HealPlayer(n);
    print "Una luce calda scorre dalle tue mani: recuperi ", n, " PF (", (PrintHP) 0, "). Riserva rimasta: ", loh_pool, ".^";
    AfterCombatCommand();
];

[ BreathSub  o tgt n dc cnt;
    if (p_species ~= SP_DRAGONIDE) "Non sei un dragonide.";
    if (breath_left == 0) "Hai esaurito il tuo soffio: devi riposare.";
    if (HostilesHere() == 0) "Non c'è nessuno contro cui soffiare.";
    tgt = noun; if (~~(tgt ofclass Mostro)) tgt = FirstHostile();
    if (~~EnsureCombat()) rtrue;
    if (~~UseAction()) rtrue;
    breath_left--; t_attacked = 1;
    dc = 8 + AbilMod(COS) + ProfBonus();
    print "Spalanchi le fauci e sprigioni il tuo soffio ", (PrintDmgType) p_dragon, "!^";
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0 && (o == tgt || (o.mdist <= 15 && cnt < 2)) && o.mdist <= 30) {
            cnt++;
            n = TiraMostra(1, 10, 0);
            if (MonsterSave(o, DES, dc, 0)) n = n / 2;
            DamageMonster(o, n, p_dragon, 0);
            new_line;
        }
    AfterCombatCommand();
];

[ AdrenalineSub;
    if (p_species ~= SP_ORCO) "Non sei un orco.";
    <<Dash>>;
];

! --- Chierico: Incanalare divinità ---------------------------------------
[ DivineSparkSub  tgt n;
    if (p_class ~= CL_CHIERICO || p_level < 2) "Non puoi ancora incanalare la divinità.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    tgt = noun;
    if (tgt == 0 || tgt == player) {
        if (p_hp >= p_maxhp) "Non sei ferito. (Puoi scrivere SCINTILLA DIVINA CONTRO un nemico.)";
        if (~~UseAction()) rtrue;
        cd_left--;
        n = random(8) + AbilMod(SAG);
        HealPlayer(n);
        print "Una scintilla divina ti risana: +", n, " PF (", (PrintHP) 0, ").^";
        AfterCombatCommand(); rtrue;
    }
    if (~~(tgt ofclass Mostro)) "Non è un bersaglio valido.";
    if (~~Provoke(tgt)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseAction()) rtrue;
    cd_left--; t_attacked = 1;
    n = random(8) + AbilMod(SAG);
    print "Scagli una scintilla di energia divina contro ", (the) tgt, ". ";
    if (MonsterSave(tgt, COS, SpellDC(), 0)) n = n / 2;
    DamageMonster(tgt, n, DT_RADIANTE, 0);
    new_line;
    AfterCombatCommand();
];

[ TurnUndeadSub  o cnt;
    if (p_class ~= CL_CHIERICO || p_level < 2) "Non puoi ancora incanalare la divinità.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseAction()) rtrue;
    cd_left--;
    print "Sollevi il tuo simbolo sacro e una luce abbagliante invade la stanza!^";
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o has nonmorto && o.mhp > 0) {
            cnt++;
            if (~~MonsterSave(o, SAG, SpellDC(), 0)) {
                o.mcond = o.mcond | MC_SCACCIATO; o.mdist = 30;
                print (The) o, " è scacciato e fugge terrorizzato!";
                if (p_level >= 5) { print " "; DamageMonster(o, TiraMostra(WisMod1(), 8, 0), DT_RADIANTE, 0); }
                new_line;
            } else print (The) o, " resiste al potere divino.^";
        }
    if (cnt == 0) print "Ma qui non ci sono non morti da scacciare.^";
    AfterCombatCommand();
];

[ PreserveLifeSub  n;
    if (p_class ~= CL_CHIERICO || p_sub ~= 1 || p_level < 3) "Non possiedi Preservare la vita.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    if (p_hp * 2 >= p_maxhp) "Preservare la vita può riportarti al massimo a metà dei tuoi punti ferita.";
    if (~~UseAction()) rtrue;
    cd_left--;
    n = p_maxhp / 2 - p_hp;
    if (n > 5 * p_level) n = 5 * p_level;
    HealPlayer(n);
    print "Il potere della Vita scorre in te: recuperi ", n, " PF (", (PrintHP) 0, ").^";
    AfterCombatCommand();
];

[ SacredWeaponSub;
    if (p_class ~= CL_PALADINO || p_sub ~= 1 || p_level < 3) "Non possiedi Arma sacra.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    if (arma_impugnata == 0) "Non impugni un'arma.";
    if (in_combat && t_attacked) {}
    if (~~UseAction()) rtrue;
    cd_left--;
    p_cond = p_cond | PC_ARMASACRA;
    print "Pronunci il tuo giuramento: ", (the) arma_impugnata, " risplende di luce sacra.
           Aggiungi il tuo modificatore di Carisma ai tiri per colpire (non richiede azione).^";
];

[ DivineSenseSub  o n;
    if (p_class ~= CL_PALADINO || p_level < 3) "Non possiedi Senso divino.";
    objectloop (o ofclass Mostro) if (o in location && o has nonmorto) n++;
    if (n) "Un gelo innaturale ti attraversa: qui ci sono dei non morti.";
    "Non percepisci presenze celestiali, immonde o non morte qui intorno.";
];

! --- Artefice: Cannone occulto -------------------------------------
[ CannonCreateSub  s;
    if (p_class ~= CL_ARTEFICE || p_sub ~= 1 || p_level < 3) "Solo un artefice artigliere di 3° livello può creare un cannone occulto.";
    if (cannon_hp > 0) "Il tuo cannone occulto è già attivo.";
    if (cannon_free == 0) {
        if (~~SlotAvailable(1)) "Non hai slot incantesimo per creare un altro cannone.";
    }
    if (~~UseAction()) rtrue;
    if (cannon_free) cannon_free = 0; else { s = LowestSlot(); SpendSlot(s); }
    cannon_hp = 5 * p_level;
    print "Con un gesto e un'imprecazione assembli il tuo cannone occulto (";
    switch (cannon_type) { 1: print "Lanciafiamme"; 2: print "Balista di forza"; 3: print "Protettore"; }
    print ", ", cannon_hp, " PF, CA 18). Usa SPARA (azione bonus) per attivarlo.^";
    AfterCombatCommand();
];

[ CannonFireSub  o tgt n;
    if (cannon_hp == 0) "Non hai un cannone occulto attivo.";
    if (~~in_combat) "Non c'è nessun bersaglio.";
    if (t_cannon) "Hai già attivato il cannone in questo turno.";
    if (~~UseBonusAction()) rtrue;
    t_cannon = 1;
    switch (cannon_type) {
      1: print "Il cannone erutta un cono di fiamme!^";
         objectloop (o ofclass Mostro)
             if (o in location && o has ostile && o.mhp > 0 && o.mdist <= 15) {
                 n = TiraMostra(2, 8, 0);
                 if (MonsterSave(o, DES, SpellDC(), 0)) n = n / 2;
                 DamageMonster(o, n, DT_FUOCO, 0); new_line;
             }
      2: tgt = noun; if (~~(tgt ofclass Mostro)) tgt = FirstHostile();
         print "La balista scaglia un dardo di forza contro ", (the) tgt, ": ";
         SpellAttack(tgt, 2, 8, DT_FORZA, 0);
         if (tgt.mhp > 0 && tgt in location) { tgt.mdist = tgt.mdist + 5; }
      3: n = random(8) + AbilMod(INT); if (n < 1) n = 1;
         if (n > p_temphp) p_temphp = n;
         print "Il cannone emette un'onda di energia protettiva: hai ", p_temphp, " PF temporanei.^";
    }
    AfterCombatCommand();
];
