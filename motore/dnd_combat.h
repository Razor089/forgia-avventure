! ==========================================================================
!  dnd_combat.h  -  Mostri, iniziativa, turni, attacchi, danni, condizioni
! ==========================================================================

Constant MC_PRONO = 1;        Constant MC_AVVELENATO = 2; Constant MC_INCAPACITATO = 4;
Constant MC_PRIVOSENSI = 8;   Constant MC_PARALIZZATO = 16; Constant MC_SCACCIATO = 32;
Constant MC_PROSC = 64;       Constant MC_RALLENTATO = 128; Constant MC_INFIAMMATO = 256;
Constant MC_ACCECATO = 512; Constant MC_LUMIN = 1024;     Constant MC_ACIDO = 2048;
Constant MC_TRATTENUTO = 4096; Constant MC_LEVITATO = 8192; Constant MC_SPAVENTATO = 16384; Constant MC_RIDOTTO = 32768;
Constant MC_STORDITO = 65536;    ! Colpo stordente del monaco

Constant B_TAGL = 2; Constant B_PERF = 4; Constant B_CONT = 8; Constant B_FUOCO = 16;
Constant B_FREDDO = 32; Constant B_RAD = 64; Constant B_NECRO = 128; Constant B_FORZA = 256;
Constant B_VELENO = 512; Constant B_TUONO = 1024;

Attribute ostile;
Attribute nonmorto;
Attribute umanoide;
Attribute ignaro;     ! non si è accorto del PG
Attribute guardingo;  ! non ancora ostile: si può parlare
Attribute inorganico; ! pietra, metallo, cristallo: svantaggio al TS contro Frantumare
Attribute morto;      ! sconfitto: resta come cadavere perquisibile

Constant INIT_MAX 32;       ! posti nell'ordine di iniziativa, eroe compreso
Array init_list --> INIT_MAX;

! --------------------------------------------------------------------------
!  Mostri con lo stesso nome ("gemelli"): ognuno ha un numero (mnum) stabile,
!  assegnato da chi scrive l'avventura (Forgia lo fa da sé). Il numero compare
!  nel nome ("lo scheletro arciere (2)") e il giocatore può usarlo:
!  ATTACCA SCHELETRO 2, ATTACCA IL SECONDO SCHELETRO, ATTACCA SCHELETRO NUMERO 2.
!  Se il comando resta ambiguo, il parser preferisce l'ultimo bersaglio colpito,
!  poi i mostri in mischia; altrimenti chiede "quale intendi" con i numeri.
! --------------------------------------------------------------------------
Global ultimo_bersaglio = 0;
Global gemello_numerato = 0;   ! l'ultimo NomeGemello ha riconosciuto il numero

[ OrdinaleDi w;
    switch (w) {
      'primo', 'prima': return 1;
      'secondo', 'seconda': return 2;
      'terzo', 'terza': return 3;
      'quarto', 'quarta': return 4;
      'quinto', 'quinta': return 5;
      'sesto', 'sesta': return 6;
      'settimo', 'settima': return 7;
      'ottavo', 'ottava': return 8;
      'nono', 'nona': return 9;
      'decimo', 'decima': return 10;
    }
    return 0;
];

! Riconosce le parole del nome più il numero del gemello (cifra, numero in
! lettere o ordinale), in qualunque ordine: "scheletro 2", "secondo scheletro".
[ NomeGemello obj  w n num ok numero;
    gemello_numerato = 0;
    for (::) {
        w = NextWordStopped();
        if (w == -1) break;
        ok = 0;
        if (WordInProperty(w, obj, name)) ok = 1;
        else if (w == 'numero' or 'num' or 'nr') ok = 1;
        else if (numero == 0 && OrdinaleDi(w) == obj.mnum) { ok = 1; numero = 1; }
        else if (numero == 0) {
            wn--; num = TryNumber(wn); wn++;
            if (num == obj.mnum) { ok = 1; numero = 1; }
        }
        if (ok == 0) break;
        n++;
    }
    gemello_numerato = numero;
    return n;
];
Array init_vals --> INIT_MAX;

Class Mostro
  with name 'corpo' 'cadavere' 'resti',
       mhp 10, mmaxhp 10, mac 12, mspeed 30, mdist 30, mpp 10, mcr 0,
       msaves 0 0 0 0 0 0,
       mres 0, mvul 0, mimm 0,
       att_name "colpo", att_bonus 3, att_n 1, att_d 6, att_dmg 1, att_type DT_CONTUNDENTE,
       matt_count 1,
       r_name 0, r_bonus 0, r_n 1, r_d 6, r_dmg 0, r_type DT_PERFORANTE,
       mcond 0, vex_t 0, trac_t 0, hold_dc 0, sleep_dc 0, minit 0,
       mturn 0, mdeath 0, mfortitude 0, mused 0, mresti 0,
       mfuga_agile 0, mmorale 0, mnum 0, mcieco 0,
       short_name [;
           if (self.mnum == 0) rfalse;
           print (object) self, " (", self.mnum, ")";
           rtrue;
       ],
       parse_name [ n;
           ! gemelli distinguibili: il parser chiede "quale intendi" invece di sceglierne uno a caso
           if (parser_action == ##TheSame) {
               if (parser_one ofclass Mostro && parser_two ofclass Mostro && parser_one.mnum ~= parser_two.mnum) return -2;
               return -1;
           }
           if (self.mnum == 0) return -1;
           n = NomeGemello(self);
           ! "attacca lo scheletro": i gemelli già sconfitti non sono candidati
           ! (lo sono solo se il giocatore ne scrive il numero)
           if (self has morto && action_to_be == ##Fight or ##Attack && gemello_numerato == 0) return 0;
           return n;
       ],
       soc_saluto 0, soc_ira 0, soc_info 0, soc_fuga 0, soc_parla 0,
       soc_cd_intim 13, soc_cd_pers 15, soc_cd_ingan 13, soc_prezzo 0,
       describe [;
           if (self has morto) {
               new_line; print (The) self, " ";
               if (self.mresti) print (string) self.mresti; else print "giace a terra, priv", (genderandnumber) self, " di vita";
               if (child(self)) print ". Addosso ha ancora qualcosa (puoi PERQUISIRE il corpo)";
               ".";
           }
           if (self has guardingo) rfalse;
           if (self has dormiente) { new_line; print (The) self, " è immobile e non dà segni di vita.^"; rtrue; }
           if (self has pacifico) { new_line; print (The) self, " è qui.^"; rtrue; }
           if (self has ignaro && location ~= last_room) rtrue;
           new_line; print (The) self;
           if (self.mcond & MC_PRIVOSENSI) print " giace a terra, profondamente addormentat", (genderandnumber) self;
           else if (self.mcond & MC_PARALIZZATO) print " è immobile, paralizzat", (genderandnumber) self;
           else if (self.mcond & MC_PRONO) print " è a terra, pron", (genderandnumber) self;
           else if (self has ignaro) print " non si è accort", (genderandnumber) self, " di te";
           else print " è qui, pront", (genderandnumber) self, " a combattere";
           print " (", (MonsterHealth) self;
           if (in_combat) print ", ", (MonsterRange) self;
           print ").^";
           rtrue;
       ],
       before [;
         Attack:
           if (self has morto) "Non c'è più bisogno di infierire.";
           <<Fight self second>>;
         Search:
           if (self hasnt morto) "Non ti lascerebbe mai perquisirl", (genderandnumber) self, "!";
           return LootCorpse(self);
         Examine:
           if (self has morto) {
               print (The) self, " ";
               if (self.mresti) print (string) self.mresti; else print "giace a terra, priv", (genderandnumber) self, " di vita";
               if (child(self)) { print ". Addosso vedi: "; WriteListFrom(child(self), ENGLISH_BIT); ". (Scrivi PERQUISISCI per prendere tutto.)"; }
               ". Non ha addosso niente di utile.";
           }
           ! un personaggio pacifico si descrive e basta: niente CA né ferite
           if (self has pacifico && self.mhp == self.mmaxhp) {
               self.description();
               if (HaDialogo(self)) print " (Puoi PARLARE con ", (the) self, ".)";
               new_line; rtrue;
           }
           print (The) self, ": ";
           self.description();
           print " È ", (MonsterHealth) self, ". CA ", self.mac;
           if (in_combat) print "; ", (MonsterRange) self;
           PrintMonsterConds(self);
           if (self has nonmorto) print ". È una creatura non morta";
           ".";
         Take, Pull, Push:
           if (self has morto) "Meglio lasciarlo dov'è. (Puoi PERQUISIRLO.)";
           "Non è il caso.";
         Tell, Ask, Answer, Order:
           if (SocialTalk(self)) rtrue;
           if (self has ostile) print_ret (The) self, " non ha nessuna intenzione di conversare.";
           print_ret (The) self, " non ha niente da dirti.";
       ],
       life [;
         ! DAI L'OCCHIO A DODICI, MOSTRA IL GETTONE A SKARN: come la battuta che richiede l'oggetto
         Give, Show: if (DialogoConOggetto(self, noun)) rtrue;
       ],
  has  animate;

[ MonsterHealth m  pc;
    pc = (m.mhp * 100) / m.mmaxhp;
    if (pc >= 100) { print "illes", (genderandnumber) m; return; }
    if (pc > 60) { print "ferit", (genderandnumber) m, " leggermente"; return; }
    if (pc > 25) { print "ferit", (genderandnumber) m; return; }
    print "gravemente ferit", (genderandnumber) m;
];

[ MonsterRange m;
    if (m.mdist <= 5) print "in mischia con te";
    else print "a ", m.mdist / 5 * 3 / 2, " metri";
];

[ PrintMonsterConds m;
    if (m.mcond & MC_PRONO) print ", pron", (genderandnumber) m;
    if (m.mcond & MC_AVVELENATO) print ", avvelenat", (genderandnumber) m;
    if (m.mcond & MC_INCAPACITATO) print ", incapacitat", (genderandnumber) m, " (intorpidit", (genderandnumber) m, " dal sonno)";
    if (m.mcond & MC_PRIVOSENSI) print ", priv", (genderandnumber) m, " di sensi";
    if (m.mcond & MC_PARALIZZATO) print ", paralizzat", (genderandnumber) m;
    if (m.mcond & MC_SCACCIATO) print ", spaventat", (genderandnumber) m, " (scacciat", (genderandnumber) m, ")";
    if (m.mcond & MC_PROSC) print ", indebolit", (genderandnumber) m, " (Prosciugamento)";
    if (m.mcond & MC_RALLENTATO) print ", rallentat", (genderandnumber) m;
    if (m.mcond & MC_INFIAMMATO) print ", in fiamme";
    if (m.mcond & MC_ACCECATO) print ", accecat", (genderandnumber) m;
    if (m.mcond & MC_LUMIN) print ", avvolt", (genderandnumber) m, " di luce";
    if (m.mcond & MC_ACIDO) print ", copert", (genderandnumber) m, " d'acido";
    if (m.mcond & MC_TRATTENUTO) print ", trattenut", (genderandnumber) m;
    if (m.mcond & MC_LEVITATO) print ", a mezz'aria";
    if (m.mcond & MC_SPAVENTATO) print ", spaventat", (genderandnumber) m;
    if (m.mcond & MC_RIDOTTO) print ", rimpicciolit", (genderandnumber) m;
    if (m.mcond & MC_STORDITO) print ", stordit", (genderandnumber) m;
    if (m == risata_m && conc_spell == sp_risata) print ", in preda alle risate";
    if (m == marca_m) { if (conc_spell == sp_sortilegio) print ", maledett", (genderandnumber) m; else print ", marchiat", (genderandnumber) m; }
    if (m.vex_t) print ", vessat", (genderandnumber) m;
    if (m.trac_t) print ", segnat", (genderandnumber) m, " dalla luce";
];

[ MonsterDisabled m;
    if (m.mcond & (MC_INCAPACITATO | MC_PRIVOSENSI | MC_PARALIZZATO | MC_SCACCIATO | MC_STORDITO)) rtrue;
    if (m == risata_m && conc_spell == sp_risata) rtrue;
    rfalse;
];

! --- Ricerca mostri ----------------------------------------------------
[ HostilesHere  o n;
    objectloop (o ofclass Mostro) if (o in location && o has ostile && o.mhp > 0) n++;
    return n;
];

[ ActiveHostilesHere  o n;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0 && o hasnt ignaro) n++;
    return n;
];

[ AnyEngagedActive  o;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mdist <= 5 && (~~MonsterDisabled(o))) rtrue;
    rfalse;
];

[ FirstHostile  o best;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0) {
            if (best == 0) best = o;
            else if (o.mdist < best.mdist) best = o;
            else if (o.mdist == best.mdist && o.mhp < best.mhp) best = o;
        }
    return best;
];

! Preferenze del parser: mostri vivi, vicini e più feriti
[ ChooseObjects obj code;
    if (code < 2) rfalse;
    if (action_to_be == ##Take or ##Remove) { if (obj in player) return 1; return 3; }
    ! "posa tutto": nessuna preferenza, altrimenti conterebbero solo i mostri presenti
    if (indef_mode && indef_wanted == 100) return 0;
    if (obj ofclass Mostro && obj.mhp > 0) {
        if (obj == ultimo_bersaglio) return 4;
        if (obj.mdist <= 5) return 3;
        return 2;
    }
    return 0;
];

! --- Danni ai mostri ---------------------------------------------------
[ DamageMonster m n t crit  bit;
    bit = 1;
    if (t > 0) bit = 1 * PowerOfTwo(t);
    if (m.mimm & bit) { print (The) m, " è immune ai danni ", (PrintDmgType) t, "! "; return 0; }
    if (m.mres & bit) { n = n / 2; print "(resistenza) "; }
    if (m.mvul & bit) { n = n * 2; print "(vulnerabilità!) "; }
    if (n < 0) n = 0;
    print (The) m, " subisce "; PrintDanni(n, t); print ". ";
    m.mhp = m.mhp - n;
    if (m.mcond & MC_PRIVOSENSI) { m.mcond = m.mcond & (~MC_PRIVOSENSI) & (~MC_INCAPACITATO); print "Si risveglia di soprassalto! "; }
    if (m.mcond & MC_INCAPACITATO) { m.mcond = m.mcond & (~MC_INCAPACITATO); }
    if (m.mcond & MC_SCACCIATO) { m.mcond = m.mcond & (~MC_SCACCIATO); print "Il dolore spezza il terrore che l'aveva scacciato. "; }
    if (m.mhp <= 0) {
        if (m.mfortitude && t ~= DT_RADIANTE && crit == 0) {
            if (MonsterSaveQuiet(m, COS, 5 + n)) {
                m.mhp = 1;
                print "Con uno spasmo innaturale, ", (the) m, " resta in piedi (Tenacia dei non morti)! ";
                return n;
            }
        }
        m.mhp = 0;
        KillMonster(m);
    }
    if (risata_m == m) DannoRisata(m);
    return n;
];

[ PowerOfTwo t  r i; r = 1; for (i = 0 : i < t : i++) r = r * 2; return r; ];

[ KillMonster m;
    if (m.livello_su) { m.livello_su = 0; SaliDiLivello(); }
    if (m.mdeath) m.mdeath();
    else print "^", (The) m, " crolla a terra, sconfitt", (genderandnumber) m, "!";
    new_line;
    FulcriDelMostro(m);
    give m ~ostile ~animate ~guardingo ~ignaro;
    give m morto container open;
    m.mcond = 0; m.vex_t = 0; m.trac_t = 0;
    if (conc_spell && conc_target == m) EndConcentration(1);
    MorteClassi(m);
];

Array bottino_presa --> 8;
[ LootCorpse m  o nxt n presi i;
    if (child(m) == 0) "Perquisisci ", (the) m, ", ma non trovi niente di utile.";
    print "Perquisisci ", (the) m, ":^";
    o = child(m);
    while (o) {
        nxt = sibling(o);
        if (o ofclass Monete) { p_gold = p_gold + o.valore; print "  ", o.valore, " monete d'oro";
            new_line; remove o; }
        else {
            move o to player; print "  ", (a) o, "^";
            if (o provides alla_presa && presi < 8) bottino_presa-->(presi++) = o;
        }
        n++;
        o = nxt;
    }
    print "Hai preso tutto. Oro: ", p_gold, " mo.^";
    ! oggetti che fanno salire di livello o vincere: vale anche se li si trova addosso a un corpo
    for (i = 0 : i < presi && deadflag == 0 : i++) { o = bottino_presa-->i; o.alla_presa(); }
    rtrue;
];

[ MonsterSaveQuiet m a dc  r;
    if ((m.mcond & (MC_PRIVOSENSI|MC_PARALIZZATO|MC_STORDITO)) && (a == FOR || a == DES)) rfalse;
    r = random(20) + m.&msaves-->a;
    return (r >= dc);
];

[ MonsterSave m a dc adv  r b;
    if ((m.mcond & (MC_PRIVOSENSI|MC_PARALIZZATO|MC_STORDITO)) && (a == FOR || a == DES)) {
        print "[", (The) m, " fallisce automaticamente il TS su ", (PrintAbilName) a, "] ";
        rfalse;
    }
    if (a == DES && (m.mcond & MC_RALLENTATO)) adv--;
    if (a == DES && (m.mcond & MC_TRATTENUTO)) adv--;
    if (a == FOR && (m.mcond & MC_RIDOTTO)) adv--;
    b = m.&msaves-->a;
    r = D20Mon(adv);
    print "[TS ", (PrintAbilShort) a, " ", (del) m, ": d20 (", r, ") ", (PrintSigned) b, " = ", r + b, " contro CD ", dc, ": ";
    if (r + b >= dc) { print "riuscito] "; rtrue; }
    print "fallito] "; rfalse;
];

! --- Danni al PG ------------------------------------------------------
[ PlayerResists t;
    if ((p_cond & PC_IRA) && (t == DT_TAGLIENTE or DT_PERFORANTE or DT_CONTUNDENTE)) rtrue;
    if (p_species == SP_NANO && t == DT_VELENO) rtrue;
    if (ResisteSottoclasse(t)) rtrue;
    if (ResisteMagico(t)) rtrue;
    if ((infusioni & IN_RESIST) && t == inf_resist) rtrue;    ! Armatura resistente
    if (veleno_prot && t == DT_VELENO) rtrue;    ! Protezione dai veleni
    if (p_species == SP_DRAGONIDE && t == p_dragon) rtrue;
    rfalse;
];

[ PlayerTakeDamage n t  over;
    if (n <= 0) return;
    if (PlayerResists(t)) { n = n / 2; print "(resisti) "; }
    else if (AssorbireElementi(t)) { n = n / 2; print "(resisti) "; }
    if (p_hp == 0) {
        print "Subisci danni mentre sei a terra: un fallimento nei tiri contro la morte! ";
        ds_fail++; CheckDeathSaves(); return;
    }
    n = RiduzioneDanniSub(n);
    if (n <= 0) { print "Non subisci danni. "; return; }
    if (p_temphp) {
        if (p_temphp >= n) { p_temphp = p_temphp - n; print "I punti ferita temporanei assorbono il colpo. "; return; }
        n = n - p_temphp; p_temphp = 0;
    }
    print "Subisci "; PrintDanni(n, t); print ". ";
    p_hp = p_hp - n;
    if (p_hp <= 0) {
        over = -p_hp;
        p_hp = 0;
        if (over >= p_maxhp) {
            print "^^Il colpo è così devastante da ucciderti sul colpo.^";
            deadflag = 1; return;
        }
        if (p_species == SP_ORCO && relentless_used == 0) {
            relentless_used = 1; p_hp = 1;
            print "^Tenacia implacabile! Invece di crollare resti in piedi con 1 PF.^";
            return;
        }
        print "^^*** Crolli a terra, privo di sensi! ***^";
        p_cond = p_cond | PC_PRIVOSENSI | PC_PRONO;
        p_cond = p_cond & (~PC_IRA);
        ds_succ = 0; ds_fail = 0;
        if (conc_spell) EndConcentration(0);
        if (in_combat == 0) OutOfCombatDown();
        return;
    }
    print "(", (PrintHP) 0, ") ";
    if (conc_spell) {
        over = n / 2; if (over < 10) over = 10;
        print "^Devi mantenere la concentrazione su ", (name) conc_spell, ": ";
        if (~~PlayerSave(COS, over, Supplica(SU_MENTE), 0)) { if (conc_spell) { if (~~MenteAcuta()) EndConcentration(0); } }
    }
];

[ OutOfCombatDown;
    while (deadflag == 0 && p_hp == 0 && (p_cond & PC_STABILE) == 0) DeathSave();
    if (deadflag) return;
    if (p_hp == 0) {
        print "^Dopo un tempo che ti sembra infinito riprendi i sensi, dolorante, con 1 punto ferita.^";
        p_hp = 1;
    }
    p_cond = p_cond & (~PC_PRIVOSENSI) & (~PC_STABILE) & (~PC_PRONO);
    ds_succ = 0; ds_fail = 0;
];

[ CheckDeathSaves;
    if (ds_fail >= 3) {
        print "^^Il tuo cuore si ferma. La tua avventura finisce qui.^";
        deadflag = 1; rtrue;
    }
    if (ds_succ >= 3) {
        p_cond = p_cond | PC_STABILE;
        print "^Sei stabile: non morirai, ma resti privo di sensi.^";
        rtrue;
    }
    rfalse;
];

[ DeathSave  r;
    if (p_cond & PC_STABILE) return;
    print "^[Tiro salvezza contro la morte: ";
    r = D20Player();
    print "d20 (", r, ")] ";
    if (r == 20) {
        print "Venti naturale! Una scintilla di volontà ti riporta in piedi con 1 PF!^";
        p_hp = 1; p_cond = p_cond & (~PC_PRIVOSENSI) & (~PC_STABILE);
        ds_succ = 0; ds_fail = 0;
        return;
    }
    if (r == 1) { ds_fail = ds_fail + 2; print "Uno naturale: due fallimenti."; }
    else if (r >= 10) { ds_succ++; print "Successo."; }
    else { ds_fail++; print "Fallimento."; }
    print " (Successi ", ds_succ, ", fallimenti ", ds_fail, ")^";
    CheckDeathSaves();
];

! --- Concentrazione ----------------------------------------------------

[ StartConcentration sp tgt;
    if (conc_spell) { print "(Smetti di concentrarti su ", (name) conc_spell, ".) "; EndConcentration(1); }
    conc_spell = sp; conc_target = tgt;
];

[ EndConcentration quiet  o s;
    if (conc_spell == 0) return;
    if (~~quiet) print "^Perdi la concentrazione su ", (name) conc_spell, ". ";
    switch (conc_spell) {
      sp_benedizione: p_cond = p_cond & (~PC_BENEDETTO);
      sp_scudofede:   p_cond = p_cond & (~PC_SCUDOFEDE);
      sp_sfocatura:   p_cond = p_cond & (~PC_SFOCATO);
      sp_protmale:    p_cond = p_cond & (~PC_PROTMALE);
      sp_armaspirit:  spirit_weapon = 0;
      sp_sfera:       sfera_on = 0;
      sp_marchiante:  marchio_n = 0;
      sp_sonno:       objectloop (o ofclass Mostro) o.mcond = o.mcond & (~MC_PRIVOSENSI) & (~MC_INCAPACITATO);
      sp_blocca:      if (conc_target ofclass Mostro) conc_target.mcond = conc_target.mcond & (~MC_PARALIZZATO);
    }
    s = conc_spell; conc_spell = 0; conc_target = 0;
    FineConcArtefice(s); FineConcClassi(s);
];

! --- Iniziativa e turni ------------------------------------------------
[ InitBonus  b;
    b = AbilMod(DES);
    if (p_feat == FT_ALLERTA || p_feat2 == FT_ALLERTA) b = b + ProfBonus();
    if (p_class == CL_RANGER && p_sub == 3 && p_level >= 3) b = b + AbilMod(SAG);    ! Imboscata terrificante
    return b;
];

[ StartCombat  o i j t adv r;
    if (in_combat) return;
    in_combat = 1; combat_round = 1; init_count = 0;
    infondi_ok = 0; cambio_modello = 0;
    print "^=== COMBATTIMENTO! Tiro per l'iniziativa ===^";
    adv = 0;
    if (VantaggioIniziativa() || IniziativaMagica()) adv = 1;    ! Atleta notevole, Assassino
    print "Tu: ";
    r = D20PlayerAdv(adv);
    t = r + InitBonus();
    print " ", (PrintSigned) InitBonus(), " = ", t, "^";
    init_list-->0 = player; init_vals-->0 = t * 2 + 1; init_count = 1;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0 && init_count < INIT_MAX) {
            if (o has ignaro) r = D20Mon(-1); else r = D20Mon(0);
            t = r + o.minit;
            print (The) o, ": ", t;
            if (o has ignaro) print " (sorpreso: svantaggio)";
            new_line;
            give o ~ignaro; give o ~guardingo;
            init_list-->init_count = o; init_vals-->init_count = t * 2;
            init_count++;
        }
    ! ordinamento (insertion sort, decrescente)
    for (i = 1 : i < init_count : i++) {
        o = init_list-->i; t = init_vals-->i; j = i - 1;
        while (j >= 0 && init_vals-->j < t) {
            init_list-->(j+1) = init_list-->j; init_vals-->(j+1) = init_vals-->j; j--;
        }
        init_list-->(j+1) = o; init_vals-->(j+1) = t;
    }
    print "Ordine: ";
    for (i = 0 : i < init_count : i++) {
        if (i) print ", ";
        if (init_list-->i == player) print "TU"; else print (name) init_list-->i;
    }
    new_line;
    InizioCombattimentoClassi();
    cur_turn = -1;
    RunUntilPlayer();
];

! resa: l'eroe è stato battuto e lasciato per morto; la stanza non conta come superata (niente traguardi)
[ EndCombat resa  o;
    in_combat = 0;
    print "^=== Il combattimento è finito. ===^";
    while (livelli_in_attesa > 0) { livelli_in_attesa--; SaliDiLivello(); }
    p_cond = p_cond & (~PC_SCHIVATA) & (~PC_IRRUENTO) & (~PC_DISIMPEGNO) & (~PC_SCUDO) & (~PC_MIRA) & (~PC_NASCOSTO);
    if (p_cond & PC_IRA) { p_cond = p_cond & (~PC_IRA); print "La tua ira si placa.^"; }
    if (conc_spell) { if (DuraOltre(conc_spell) == 0) { print "Lasci svanire ", (name) conc_spell, ".^"; EndConcentration(1); } }
    p_cond = p_cond & (~PC_FAVORE) & (~PC_ARMASACRA);
    spirit_weapon = 0; cannon_hp = 0; vow_tgt = 0; duplicity_t = 0; unto_fine = 0; immagini = 0; AzzeraArtefice(); AzzeraClassi();
    if (p_cond & PC_PRONO) p_cond = p_cond & (~PC_PRONO);
    objectloop (o ofclass Mostro) { o.mcond = 0; o.vex_t = 0; o.trac_t = 0; }
    objectloop (o ofclass Arma)
        if (o provides quanti && (o in location || (o in player && o.quanti < o.quanti_max))) {
            if (o in location) move o to player;
            if (o.quanti < o.quanti_max) print "Recuperi ", (the) o, " che avevi lanciato.^";
            o.quanti = o.quanti_max;
        }
    if (resa == 0 && location provides cleared) location.cleared();
];

! Unto: chi finisce il turno nell'area ripete il TS su Destrezza o cade prono
[ FineTurnoUnto m  d;
    if (unto_fine == 0 || combat_round > unto_fine) rfalse;
    if (deadflag || m notin location || m.mhp <= 0) rfalse;
    if (m.mcond & MC_PRONO) rfalse;
    d = m.mdist - unto_centro; if (d < 0) d = -d;
    if (d > 5) rfalse;
    print "> ", (The) m, " è ancora sull'unto. ";
    if (MonsterSave(m, DES, SpellDC(), 0)) "Resta in piedi.";
    m.mcond = m.mcond | MC_PRONO;
    print_ret (The) m, " scivola e cade a terra!";
];

! Esegue i turni dei mostri fino al turno del giocatore
[ RunUntilPlayer  o guard;
    for (guard = 0 : guard < 200 : guard++) {
        if (deadflag || in_combat == 0) return;
        if (ActiveHostilesHere() == 0) { EndCombat(); return; }
        cur_turn++;
        if (cur_turn >= init_count) {
            cur_turn = 0; combat_round++;
        }
        o = init_list-->cur_turn;
        if (o == player) {
            if (StartPlayerTurn()) return;
            continue;
        }
        if (o ofclass Mostro && o in location && o.mhp > 0 && o has ostile) { MonsterTurn(o); FineTurnoUnto(o); FineTurnoArtefice(o); }
    }
];

! Ritorna true se il giocatore deve agire (attende input)
[ StartPlayerTurn  o;
    t_action = 1; t_bonus = 1; t_reaction = 1; t_move = 30;
    if (Infiltrato()) t_move = 35;    ! Passi potenziati
    if (passo_on) t_move = t_move + 10;    ! Passo veloce
    t_move = t_move + VelocitaClassi() + BonusMagicoVel(); InizioTurnoClassi();
    t_mosso = 0; roboante_m = 0;
    t_attacked = 0; t_sneak = 0; t_savage = 0; t_cleave = 0; t_frenzy = 0; t_cannon = 0;
    t_fulmine = 0; scosso = 0; assorbi_res = 0;
    p_cond = p_cond & (~PC_SCHIVATA) & (~PC_IRRUENTO) & (~PC_DISIMPEGNO) & (~PC_SCUDO) & (~PC_MIRA);
    objectloop (o ofclass Mostro) {
        o.mcond = o.mcond & (~MC_PROSC) & (~MC_RALLENTATO) & (~MC_STORDITO);
    }
    if (p_hp == 0) {
        print "^--- Round ", combat_round, " ---";
        DeathSave();
        if (deadflag) rfalse;
        if (p_hp > 0) { print "Sei di nuovo cosciente, ma a terra.^"; }
        else {
            if (p_cond & PC_STABILE) { StabilizedDefeat(); rfalse; }
            rfalse;
        }
    }
    if (p_cond & PC_PRONO) {
        p_cond = p_cond & (~PC_PRONO); t_move = 15;
        print "^(Ti rialzi da terra, spendendo metà del movimento.)";
    }
    InizioTurnoSub();
    if (ActiveHostilesHere() == 0) { EndCombat(); rfalse; }
    print "^^--- Round ", combat_round, ": è il tuo turno. ", (PrintHP) 0, ", CA ", PlayerAC();
    if (p_cond & PC_IRA) print ", in IRA";
    if (p_cond & PC_AVVELENATO) print ", AVVELENATO";
    if (p_cond & PC_NASCOSTO) print ", nascosto";
    if (conc_spell) print ", concentrato su ", (name) conc_spell;
    print " ---^Nemici: ";
    PrintEnemyList();
    rtrue;
];

[ PrintEnemyList  o n;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0) {
            if (n) print "; ";
            print (name) o, " (", (MonsterHealth) o, ", ", (MonsterRange) o;
            PrintMonsterConds(o);
            print ")";
            n++;
        }
    if (n == 0) print "nessuno";
    new_line;
];

! Il PG è stabile ma a terra: un boss lo uccide; gli altri lo credono morto e se ne vanno, lasciando cadere
! le chiavi e gli oggetti importanti (senza, l'avventura non si potrebbe più finire)
[ StabilizedDefeat  o boss k prossimo cade;
    objectloop (o ofclass Mostro) if (o in location && o has ostile && o.mhp > 0) {
        if (o.mcr >= 2) boss = o;
        if (o provides finale && o.finale) boss = o;
    }
    if (boss) {
        if (boss provides testo_sconfitta) print "^", (string) boss.testo_sconfitta, "^";
        else print "^Mentre giaci inerme, ", (the) boss, " si china su di te per l'ultima volta.^";
        deadflag = 1; return;
    }
    print "^I tuoi avversari ti credono morto. Ti frugano nelle tasche, ridacchiando, poi se ne vanno.
           Riprendi i sensi un'ora dopo con 1 punto ferita, dolorante e con la borsa più leggera.^";
    objectloop (o ofclass Mostro) if (o in location && o has ostile) {
        for (k = child(o) : k : k = prossimo) {
            prossimo = sibling(k);
            cade = 0;
            if (k ofclass Chiave) cade = 1;
            if (k provides importante && k.importante) cade = 1;
            if (cade) {
                move k to location;
                print "Nella fretta, ", (the) o, " lascia cadere ", (a) k, ".^";
            }
        }
        give o ~ostile; remove o;
    }
    p_hp = 1; p_cond = p_cond & (~PC_PRIVOSENSI) & (~PC_STABILE) & (~PC_PRONO);
    ds_succ = 0; ds_fail = 0; p_gold = p_gold / 2;
    EndCombat(1);
];

[ EndPlayerTurn  o;
    if (in_combat == 0) return;
    ! Arma spirituale: attacca da sola se non hai usato l'azione bonus
    if (spirit_weapon && t_bonus) {
        o = FirstHostile();
        if (o) { t_bonus = 0; SpiritWeaponAttack(o); }
    }
    FineTurnoPGArtefice();
    FineTurnoSub(); FineTurnoClassi();
    ! Ira: termina se non è stata prolungata
    if (p_cond & PC_IRA) {
        if (rage_ext == 0) { p_cond = p_cond & (~PC_IRA); print "^La tua ira si esaurisce: in questo turno non hai attaccato.^"; }
    }
    rage_ext = 0;
    if (poison_t) {
        poison_t--;
        if (poison_t == 0) { p_cond = p_cond & (~PC_AVVELENATO); print "^L'effetto del veleno svanisce.^"; }
    }
    objectloop (o ofclass Mostro) {
        if (o.vex_t) o.vex_t--;
        if (o.trac_t) o.trac_t--;
    }
    if (ActiveHostilesHere() == 0) { EndCombat(); return; }
    print "^";
    RunUntilPlayer();
];

! --- Economia delle azioni ---------------------------------------------
[ CanAct;
    if (p_hp == 0) { print "Sei privo di sensi.^"; rfalse; }
    rtrue;
];

! Inizia il combattimento se ci sono nemici e non è ancora iniziato.
[ EnsureCombat  surpr;
    if (in_combat) rtrue;
    if (HostilesHere() == 0) rtrue;
    surpr = (ActiveHostilesHere() == 0);
    StartCombat();
    if (surpr && p_hp > 0 && in_combat) {
        p_cond = p_cond | PC_NASCOSTO;
        print "(Colpisci da nascosto: il tuo primo attacco ha vantaggio.)^";
    }
    if (deadflag || p_hp == 0) rfalse;
    if (in_combat == 0) rfalse;
    rtrue;
];

[ UseAction;
    if (~~in_combat) rtrue;
    if (~~CanAct()) rfalse;
    if (t_action == 0) {
        print "Hai già usato la tua azione in questo turno";
        if (HasBonusOption()) print ": puoi ancora usare l'azione bonus, oppure scrivi PASSA";
        print ".^";
        rfalse;
    }
    t_action--;
    rtrue;
];

[ UseBonusAction;
    if (~~in_combat) rtrue;
    if (~~CanAct()) rfalse;
    if (t_bonus == 0) { print "Hai già usato l'azione bonus in questo turno.^"; rfalse; }
    t_bonus = 0;
    rtrue;
];

[ HasBonusOption  o;
    if (roboante_m && roboante_m.mhp > 0 && t_move >= 15 && AnyEngagedActive()) rtrue;    ! può ancora arretrare
    if (t_bonus == 0) rfalse;
    if (p_class == CL_BARBARO && (p_cond & PC_IRA) == 0 && rage_left > 0) rtrue;
    if (p_class == CL_GUERRIERO && sw_left > 0 && p_hp < p_maxhp) rtrue;
    if (p_class == CL_LADRO && p_level >= 2) rtrue;
    if (p_class == CL_PALADINO && loh_pool > 0 && p_hp < p_maxhp) rtrue;
    if (p_class == CL_CHIERICO && sp_parola has conosciuto && SlotAvailable(1) && p_hp < p_maxhp) rtrue;
    if (HaBonusSub()) rtrue;
    if (p_class == CL_ARTEFICE && cannon_hp > 0 && t_cannon == 0) rtrue;
    if (p_species == SP_ORCO && adren_left > 0) rfalse;
    objectloop (o in player) if (o ofclass Pozione && p_hp < p_maxhp) rtrue;
    rfalse;
];

! Elenca le azioni bonus del personaggio. now = 1: solo quelle usabili adesso
[ BonusItem txt now ok n;
    if (now && ok == 0) return n;
    if (n) print ", ";
    print (string) txt;
    if (now == 0 && ok == 0) print " (non ora)";
    return n + 1;
];

[ PrintBonusOptions now  n o pot;
    objectloop (o in player) if (o ofclass Pozione) pot = 1;
    n = BonusItem("BEVI <pozione>", now, pot && p_hp < p_maxhp, n);
    switch (p_class) {
      CL_BARBARO:
        n = BonusItem("IRA", now, rage_left > 0 && (p_cond & PC_IRA) == 0, n);
      CL_GUERRIERO:
        n = BonusItem("RECUPERA ENERGIE", now, sw_left > 0 && p_hp < p_maxhp, n);
      CL_LADRO:
        if (p_level >= 2) {
            n = BonusItem("NASCONDITI", now, AnyEngagedActive() == 0, n);
            n = BonusItem("DISIMPEGNATI", now, 1, n);
            n = BonusItem("SCATTA", now, 1, n);
        }
        if (p_level >= 3) n = BonusItem("MIRA (prima di attaccare)", now, t_attacked == 0, n);
      CL_PALADINO:
        n = BonusItem("IMPONI LE MANI", now, loh_pool > 0 && p_hp < p_maxhp, n);
        if (now == 0) { if (n) print ", "; print "Punizione divina (ti viene chiesta quando colpisci)"; n++; }
      CL_ARTEFICE:
        if (p_level >= 3 && p_sub == 1) n = BonusItem("SPARA (cannone occulto)", now, cannon_hp > 0 && t_cannon == 0, n);
    }
    n = OpzioniBonusSub(now, n);
    objectloop (o ofclass Incantesimo)
        if (o has conosciuto && o.sp_time == TM_BONUS) {
            if (now == 0 || (BonusPronto(o) && (p_cond & PC_IRA) == 0)) {
                if (n) print ", ";
                print "LANCIA ", (name) o; n++;
                if (now == 0 && SlotAvailable(o.sp_lvl) == 0 && GratisClassi(o) == 0) print " (senza slot)";
            }
        }
    if (spirit_weapon) { if (n) print ", "; print "l'Arma spirituale attacca da sola se non usi l'azione bonus"; n++; }
    if (p_species == SP_ORCO) n = BonusItem("SCATTA (Impeto di adrenalina)", now, adren_left > 0, n);
    if (n == 0) print "nessuna";
];

[ BonusListSub;
    print "Le tue azioni bonus: "; PrintBonusOptions(0); print ".^";
    if (in_combat) { if (t_bonus) "In questo turno l'azione bonus è ancora disponibile."; "In questo turno hai già usato l'azione bonus."; }
];

! Da chiamare alla fine di ogni comando di combattimento
[ AfterCombatCommand;
    if (deadflag) return;
    if (~~in_combat) return;
    if (ActiveHostilesHere() == 0) { EndCombat(); return; }
    if (t_action > 0) return;
    if (HasBonusOption()) {
        print "^(Ti resta l'azione bonus: ";
        PrintBonusOptions(1);
        print ". Oppure PASSA.)^";
        return;
    }
    EndPlayerTurn();
];

! --- Turno dei mostri --------------------------------------------------
[ MonsterTurn m  r;
    print "^> ", (The) m, ": ";
    if (InizioTurnoMostroArtefice(m)) return;
    if (InizioTurnoMostroClassi(m)) return;
    if (m.mcond & MC_INFIAMMATO) {
        print "brucia! ";
        DamageMonster(m, random(4), DT_FUOCO, 0);
        if (m.mhp <= 0) return;
        if (m hasnt nonmorto && random(2) == 1) {
            m.mcond = m.mcond & (~MC_INFIAMMATO);
            print "Si rotola per terra e spegne le fiamme, perdendo il turno.^"; return;
        }
    }
    if (m.mcond & MC_PRIVOSENSI) { print "dorme profondamente.^"; return; }
    if (m.mcond & MC_PARALIZZATO) {
        print "è paralizzato e lotta contro l'incantesimo... ";
        if (MonsterSave(m, SAG, m.hold_dc, 0)) {
            m.mcond = m.mcond & (~MC_PARALIZZATO);
            print "e si libera!^";
            if (conc_spell == sp_blocca) { conc_spell = 0; conc_target = 0; }
        } else print "senza riuscirci.^";
        return;
    }
    if (m.mcond & MC_INCAPACITATO) {
        print "barcolla, intorpidit", (genderandnumber) m, " dal sonno magico... ";
        if (MonsterSave(m, SAG, m.sleep_dc, 0)) {
            m.mcond = m.mcond & (~MC_INCAPACITATO);
            print "e si scuote di dosso il torpore!^";
        } else {
            m.mcond = (m.mcond & (~MC_INCAPACITATO)) | MC_PRIVOSENSI | MC_PRONO;
            print "e crolla addormentat", (genderandnumber) m, "!^";
        }
        return;
    }
    if (m.mcond & MC_SCACCIATO) {
        print "fugge terrorizzat", (genderandnumber) m, " dalla tua presenza divina.^";
        if (m.mdist < 30) m.mdist = 30;
        return;
    }
    if (p_hp == 0) {
        print "ti osserva mentre giaci a terra, convint", (genderandnumber) m, " di averti finito.^";
        return;
    }
    if (m.mcond & MC_PRONO) {
        m.mcond = m.mcond & (~MC_PRONO);
        if (m.mspeed < 30 && m.mdist > 5) { print "si rialza, ma è troppo lontan", (genderandnumber) m, " per raggiungerti.^"; return; }
        print "si rialza, ";
    }
    if (LottaRagnatela(m)) return;
    if (m.mturn) { r = m.mturn(); if (r) return; }
    DefaultMonsterAI(m);
];

[ MonsterSpeed m  s;
    s = m.mspeed;
    if (m.mcond & MC_RALLENTATO) s = s - 10;
    if (m.mcond & (MC_TRATTENUTO | MC_LEVITATO)) s = 0;
    if (InSpine(m)) s = s / 2;    ! Crescita di spine: terreno difficile
    return s;
];

[ Approach m;
    if (m.mdist <= 5) rtrue;
    if (MovimentoImpedito(m)) rfalse;
    if (SpineMovimento(m)) rfalse;
    if (MonsterSpeed(m) + 5 >= m.mdist) {
        m.mdist = 5;
        print "si avvicina e ti affronta, poi ";
        rtrue;
    }
    m.mdist = m.mdist - MonsterSpeed(m);
    print "avanza verso di te (ora ", (MonsterRange) m, ").^";
    rfalse;
];

! Creature con morale basso: l'ultima rimasta fugge quando è quasi morta
[ AlliesStanding m  o n;
    objectloop (o ofclass Mostro) if (o in location && o has ostile && o.mhp > 0 && o ~= m) n++;
    return n;
];

[ DefaultMonsterAI m  i;
    if (m.mmorale && m.mhp <= 3 && AlliesStanding(m) == 0) {
        print "getta l'arma e fugge urlando nel buio";
        if (child(m)) { print ", perdendo per strada qualcosa"; while (child(m)) move child(m) to location; }
        print "!^";
        give m ~ostile; remove m;
        return;
    }
    if (m.mfuga_agile && m.mdist <= 5 && m.mhp * 2 < m.mmaxhp && m.r_bonus && MonsterSpeed(m) > 0) {
        print "salta indietro con un balzo (Fuga agile: si disimpegna come azione bonus), poi ";
        m.mdist = 30;
        MonsterRanged(m);
        return;
    }
    if (m.mdist > 5 && m.r_bonus) {
        MonsterRanged(m);
        return;
    }
    if (~~Approach(m)) return;
    for (i = 0 : i < m.matt_count : i++) {
        if (deadflag || p_hp == 0) return;
        MonsterMelee(m);
    }
];

[ MonsterMelee m;
    MonsterAttack(m, m.att_name, m.att_bonus, m.att_n, m.att_d, m.att_dmg, m.att_type, 0);
];

[ MonsterRanged m;
    MonsterAttack(m, m.r_name, m.r_bonus, m.r_n, m.r_d, m.r_dmg, m.r_type, 1);
];

! Attacco di un mostro contro il PG
[ MonsterAttack m aname bonus n d db t ranged  adv r tot ac crit dmg k j;
    if (AttaccoImpedito(m, ranged)) return;
    if (ranged == 0 && m.mdist > 5) m.mdist = 5;
    adv = 0;
    if (p_cond & PC_SCHIVATA) adv--;
    if (p_cond & PC_IRRUENTO) adv++;
    if (p_cond & PC_PRONO) { if (m.mdist <= 5) adv++; else adv--; }
    if (p_cond & PC_SFOCATO) adv--;
    if (p_cond & PC_NASCOSTO) { adv--; p_cond = p_cond & (~PC_NASCOSTO); print "(ti individua) "; }
    if (m.mcond & (MC_AVVELENATO | MC_PRONO)) adv--;
    if (m.mcond & MC_PROSC) { adv--; m.mcond = m.mcond & (~MC_PROSC); }
    if (m.mcond & MC_ACCECATO) adv--;
    if (m.mcond & (MC_TRATTENUTO | MC_SPAVENTATO)) adv--;
    if (p_cond & PC_INVISIBILE) adv--;
    if ((p_cond & PC_PROTMALE) && m has nonmorto) adv--;
    adv = adv + AdvMostroClassi(m);
    if (BaglioreProtettivo(m)) adv--;
    if (adv > 1) adv = 1; if (adv < -1) adv = -1;
    r = D20Mon(adv);
    tot = r + bonus;
    ac = PlayerAC();
    print "attacca con ", (string) aname, ": d20";
    if (adv > 0) print " con vantaggio"; if (adv < 0) print " con svantaggio";
    print " (", r, ") ", (PrintSigned) bonus, " = ", tot, " contro la tua CA ", ac;
    if (r == 1) { print ": 1 naturale, mancato automatico!^"; return; }
    if (r == 20) crit = 1;
    if (tot < ac && crit == 0) { print ": mancato!^"; return; }
    ! Reazione: Scudo
    if (crit == 0 && t_reaction && (p_cond & PC_SCUDO) == 0 && sp_scudo has conosciuto
        && tot < ac + 5 && SlotAvailable(1)) {
        print ".^[Il colpo sta per raggiungerti. Usi la reazione per lanciare Scudo (+5 CA)? (sì/no)] ";
        if (YesOrNo()) {
            SpendSlot(1); t_reaction = 0; p_cond = p_cond | PC_SCUDO;
            print "Una barriera di forza scintillante devia il colpo! (CA ", PlayerAC(), ") Mancato!^";
            return;
        }
    }
    ! Immagine speculare: per ogni immagine un d6, con 3 o più il colpo prende un'immagine
    if (immagini > 0) {
        for (k = 0 : k < immagini : k++) if (random(6) >= 3) j = 1;
        if (j) {
            immagini--;
            print ": colpisce una delle tue immagini illusorie, che svanisce! ";
            if (immagini == 1) "(Ne resta una.)";
            if (immagini) "(Ne restano ", immagini, ".)";
            "(Era l'ultima.)";
        }
    }
    if (crit) { if (NienteCritici()) { crit = 0; print " (la tua protezione magica smorza il colpo critico)"; } }
    if (crit) print ": COLPO CRITICO! "; else print ": colpito! ";
    if (crit) n = n * 2;
    print "Danni: "; dmg = TiraMostra(n, d, db);
    if (m.mcond & MC_RIDOTTO) { k = random(4); dmg = dmg - k; if (dmg < 1) dmg = 1; print "(-", k, ": è rimpicciolit", (genderandnumber) m, ") "; }
    dmg_attack = 1; dmg_da = m; dmg_tipo = t; dmg_subito = p_hp + p_temphp;
    PlayerTakeDamage(dmg, t);
    dmg_attack = 0; dmg_subito = dmg_subito - p_hp - p_temphp;
    new_line;
    ReazioniInfusioni(m, ranged);
    ReazioniClassi(m);
];

! Attacco di opportunità dei mostri in mischia quando ti allontani
[ OpportunityAttacks  o;
    if (p_cond & (PC_DISIMPEGNO | PC_INVISIBILE)) rfalse;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mdist <= 5 && (~~MonsterDisabled(o)) && o.mhp > 0 && o ~= scosso) {
            print "^> ", (The) o, " ti colpisce mentre ti allontani (attacco di opportunità): ";
            MonsterMelee(o);
            if (deadflag || p_hp == 0) rtrue;
        }
    rfalse;
];
