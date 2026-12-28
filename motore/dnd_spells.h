! ==========================================================================
!  dnd_spells.h  -  Incantesimi, slot, concentrazione
! ==========================================================================

Attribute conosciuto;

Constant TM_AZIONE = 0; Constant TM_BONUS = 1; Constant TM_REAZIONE = 2; Constant TM_SPECIALE = 3;
Constant TG_NESSUNO = 0; Constant TG_NEMICO = 1;
Constant TG_OPZ = 2;    ! su di te, oppure CONTRO un nemico

Global feat_spell = 0;   ! incantesimo gratuito del talento Iniziato alla magia

Object Grimorio "grimorio";

Class Incantesimo
  with sp_lvl 0, sp_time TM_AZIONE, sp_target TG_NESSUNO, sp_conc 0, sp_contatto 0,    ! contatto: 1 a contatto, 2 attacco con l'arma impugnata
       sp_gittata 0,    ! in piedi (5 = 1,5 metri); 0 = nessun limite
       sp_rituale 0,    ! fuori dal combattimento non consuma slot
       sp_area 0,       ! la concentrazione non finisce se muore il primo bersaglio
       prima 0,         ! controllo prima di spendere slot e azione: false = non si lancia
       sp_desc "",
       cast 0,
       description [; print (name) self, ": "; print (string) self.sp_desc; new_line; rtrue; ],
  has  proper;

! --- Slot --------------------------------------------------------------
[ SlotAvailable minl  l;
    for (l = minl : l <= 3 : l++) if (slot_cur-->l > 0) rtrue;
    rfalse;
];

[ LowestSlot  l;
    for (l = 1 : l <= 3 : l++) if (slot_cur-->l > 0) return l;
    return 0;
];

[ SpendSlot l; if (l >= 1 && l <= 3 && slot_cur-->l > 0) slot_cur-->l = slot_cur-->l - 1; ];

[ PrintSlots  l;
    if (p_class == CL_WARLOCK) {    ! Magia del patto: tutti gli slot sono dello stesso livello
        for (l = 1 : l <= 3 : l++) if (slot_max-->l) print l, "° livello: ", slot_cur-->l, "/", slot_max-->l, " (tornano con un riposo breve)";
        return;
    }
    if (slot_max-->1 == 0) { print "nessuno"; return; }
    print "1° livello: ", slot_cur-->1, "/", slot_max-->1;
    if (slot_max-->2) print ", 2° livello: ", slot_cur-->2, "/", slot_max-->2;
    if (slot_max-->3) print ", 3° livello: ", slot_cur-->3, "/", slot_max-->3;
];

! --- Scope per il comando LANCIA ------------------------------------
[ SpellScope o;
    switch (scope_stage) {
      1: rfalse;
      2: objectloop (o ofclass Incantesimo) if (o has conosciuto) PlaceInScope(o);
         rtrue;
      3: "Non conosci un incantesimo con quel nome, e non porti con te niente del genere da lanciare. (Scrivi INCANTESIMI o INVENTARIO.)";
    }
];

[ CastSub sp tgt lvl free l;
    sp = noun; tgt = second;
    if (~~(sp ofclass Incantesimo)) "Non è un incantesimo che conosci.";
    if (p_cond & PC_IRA) "Non puoi lanciare incantesimi mentre sei in ira.";
    if (~~CanAct()) rtrue;
    if (sp.sp_time == TM_REAZIONE) {
        if (sp == sp_caduta) "Si lancia come reazione: quando cadi in una fossa o in una botola, il gioco ti chiederà se usarlo.";
        if (sp == sp_assorbi) "Si lancia come reazione: quando subisci danni da acido, freddo, fuoco, fulmine o tuono, il gioco ti chiederà se usarlo.";
        if (sp == sp_intimorire) "Si lancia come reazione: quando un nemico ti ferisce, il gioco ti chiederà se usarlo.";
        "Si lancia come reazione: quando un attacco sta per colpirti, il gioco ti chiederà se usarlo.";
    }
    if (sp == sp_intrappolante) "Si lancia dopo aver colpito con un'arma: se non ti stai già concentrando, il gioco ti chiederà se usarlo.";
    if (sp.sp_time == TM_SPECIALE)
        "Si usa dopo aver colpito con un'arma da mischia: il gioco ti chiederà se usarla.";
    lvl = 0;
    if (sp.sp_lvl > 0) {
        if (sp == feat_spell && feat_free_spell) free = 1;
        else if (BenedizioneGuerra(sp)) free = 2;
        else if (sp.sp_rituale && in_combat == 0) free = 3;
        else if (GratisClassi(sp)) free = GratisClassi(sp);
        else {
            if (upcast_next >= sp.sp_lvl && slot_cur-->upcast_next > 0) lvl = upcast_next;
            else {
                for (l = sp.sp_lvl : l <= 3 : l++) if (slot_cur-->l > 0) { lvl = l; break; }
            }
            if (lvl == 0) "Non hai slot incantesimo di livello sufficiente. (Riposa per recuperarli.)";
        }
    }
    if (sp.sp_target == TG_OPZ && ~~(tgt ofclass Mostro)) tgt = 0;
    if (sp.sp_target == TG_NEMICO || (sp.sp_target == TG_OPZ && tgt)) {
        if (tgt == 0 || tgt == player) tgt = FirstHostile();
        if (tgt == 0) "Non c'è nessun bersaglio valido.";
        if (~~(tgt ofclass Mostro)) "Non è un bersaglio valido per questo incantesimo.";
        if (tgt has morto) "È già morto.";
        if (~~Provoke(tgt)) "Non hai motivo di farlo.";
        if (~~EnsureCombat()) rtrue;
        if (tgt notin location || tgt.mhp <= 0) { AfterCombatCommand(); rtrue; }
        if (sp.sp_gittata && tgt.mdist > sp.sp_gittata)
            print_ret (The) tgt, " è troppo lontan", (genderandnumber) tgt, ": ", (name) sp, " arriva a ", (Metri) sp.sp_gittata, " metri.";
    }
    if (sp.prima) { if (~~sp.prima(tgt)) rtrue; }
    ! incantesimi a contatto: prima si raggiunge il bersaglio (senza spendere l'azione se non ci si arriva)
    if (sp.sp_contatto && in_combat && tgt) {
        if (t_action == 0) { if (~~UseAction()) rtrue; }
        l = 0; if (sp.sp_contatto == 1) l = OmuncoloIncanala(tgt);
        if (l == 0) { if (~~MoveToTarget(tgt)) rtrue; }
    }
    if (in_combat) {
        if (sp.sp_time == TM_BONUS) { if (~~UseBonusAction()) rtrue; }
        else { if (~~UseAction()) rtrue; }
    }
    if (free == 2) { cd_left--; lvl = sp.sp_lvl; print "(Benedizione del dio della guerra) "; }
    else if (free == 3) { lvl = sp.sp_lvl; print "(Rituale: non consuma slot) "; }
    else if (free > 3) { lvl = sp.sp_lvl; PagaGratis(sp, free); }
    else if (free) { feat_free_spell = 0; lvl = sp.sp_lvl; print "(Lancio gratuito del talento) "; }
    else if (lvl) SpendSlot(lvl);
    upcast_next = 0;
    if (sp.sp_conc && free ~= 2 && free ~= 5) {
        if (sp.sp_area) StartConcentration(sp, 0); else StartConcentration(sp, tgt);
    }
    if (tgt ofclass Mostro) FineSantuario();
    print "Lanci ", (name) sp;
    if (lvl > sp.sp_lvl && sp.sp_lvl > 0) print " al ", lvl, "° livello";
    print ". ";
    PreparaBonusIncantesimo(sp);
    sp.cast(tgt, lvl);
    if (sp ~= sp_invisibile) FineInvisibilita();
    DopoIncantesimoSub(sp, lvl);
    AfterCombatCommand();
];

[ UpcastSub;
    if (noun < 1 || noun > 3) "Puoi scegliere slot dal 1° al 3° livello.";
    if (slot_cur-->noun == 0) "Non hai slot di quel livello.";
    upcast_next = noun;
    "Il prossimo incantesimo userà uno slot di ", noun, "° livello (se possibile).";
];

! Attacco con incantesimo. ranged: 1 a distanza, 0 a contatto
[ SpellAttack tgt n d t ranged  adv r tot hit crit dmg;
    hit = SpellAttackBonus();
    adv = 0;
    if (p_cond & PC_NASCOSTO) { adv++; p_cond = p_cond & (~PC_NASCOSTO); }
    if (tgt has ignaro) adv++;
    if (tgt.trac_t) { adv++; tgt.trac_t = 0; }
    adv = adv + AdvClassi(tgt); t = TipoIncClassi(tgt, t);
    if (tgt.mcond & (MC_PRIVOSENSI | MC_PARALIZZATO | MC_ACCECATO | MC_LUMIN | MC_TRATTENUTO)) adv++;
    if (p_cond & PC_INVISIBILE) adv++;
    ! a terra: vantaggio entro 1,5 metri, svantaggio da più lontano
    if (tgt.mcond & MC_PRONO) { if (tgt.mdist <= 5) adv++; else adv--; }
    if (ranged && AnyEngagedActive()) adv--;
    if (p_cond & PC_PRONO) adv--;
    if (p_cond & PC_AVVELENATO) adv--;
    if (adv > 1) adv = 1; if (adv < -1) adv = -1;
    give tgt ~ignaro;
    t_attacked = 1;
    print " ";
    r = D20PlayerAdv(adv);
    tot = r + hit;
    print " ", (PrintSigned) hit;
    if (p_cond & PC_BENEDETTO) { dmg = random(4); print " +", dmg, " (Benedizione)"; tot = tot + dmg; }
    print " = ", tot, " contro CA ", tgt.mac;
    if (r == 20) crit = 1;
    if (r == 1 || (tot < tgt.mac && crit == 0)) {
        if (r ~= 1 && OfferRerollAttack()) {
            r = D20PlayerAdv(adv); tot = r + hit; print " ", (PrintSigned) hit, " = ", tot;
            if (r == 20) crit = 1;
        }
    }
    if (r == 1 || (tot < tgt.mac && crit == 0)) {
        if (r == 1) print ": 1 naturale, mancato automatico!"; else print ": mancato!";
        if (p_class == CL_MAGO && p_sub == 1 && p_level >= 3 && d > 0 && n <= 2) {
            dmg = TiraMostra(n, d, 0) / 2;
            if (dmg > 0) { print " (Trucchetto potente) "; DamageMonster(tgt, dmg, t, 0); }
        }
        new_line; rfalse;
    }
    if (crit) { print ": CRITICO! "; n = n * 2; } else print ": colpito! ";
    dmg = TiraMostra(n, d, bonus_inc);
    if (bonus_inc_once) bonus_inc = 0;
    DamageMonster(tgt, dmg, t, crit);
    DannoMarca(tgt, crit);
    new_line;
    rtrue;
];

[ CantripDice; if (p_level >= 5) return 2; return 1; ];

[ HealBonusLife lvl;
    if (p_class == CL_CHIERICO && p_sub == 1 && p_level >= 6) return 4 + 2 * lvl;
    if (p_class == CL_CHIERICO && p_sub == 1 && p_level >= 3) return 2 + lvl;
    if (p_class == CL_ARTEFICE && p_sub == 2 && p_level >= 5) return AbilMod(INT);
    return 0;
];

[ CloseEnemies tgt range  o n;
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0 && o.mdist <= range) n++;
    return n;
];

! ========================= TRUCCHETTI =============================
Incantesimo sp_dardofuoco "Dardo di fuoco" Grimorio
  with name 'dardo' 'di' 'fuoco',
       sp_target TG_NEMICO,
       sp_desc "trucchetto, azione. Attacco con incantesimo a distanza: 1d10 danni da fuoco.",
       cast [ tgt;
           print "Un granello di fuoco sfreccia verso ", (the) tgt, ":";
           SpellAttack(tgt, CantripDice(), 10, DT_FUOCO, 1);
       ];

Incantesimo sp_raggiogelo "Raggio di gelo" Grimorio
  with name 'raggio' 'di' 'gelo',
       sp_target TG_NEMICO,
       sp_desc "trucchetto, azione. Attacco a distanza: 1d8 danni da freddo e la velocità del bersaglio cala di 3 metri.",
       cast [ tgt;
           print "Un raggio azzurrino colpisce ", (the) tgt, ":";
           if (SpellAttack(tgt, CantripDice(), 8, DT_FREDDO, 1) && tgt.mhp > 0) tgt.mcond = tgt.mcond | MC_RALLENTATO;
       ];

Incantesimo sp_spruzzo "Spruzzo velenoso" Grimorio
  with name 'spruzzo' 'velenoso',
       sp_target TG_NEMICO,
       sp_desc "trucchetto, azione. Attacco a distanza: 1d12 danni da veleno.",
       cast [ tgt;
           print "Una nube di gas tossico investe ", (the) tgt, ":";
           SpellAttack(tgt, CantripDice(), 12, DT_VELENO, 1);
       ];

Incantesimo sp_stretta "Stretta folgorante" Grimorio
  with name 'stretta' 'folgorante',
       sp_target TG_NEMICO, sp_contatto 1,
       sp_desc "trucchetto, azione, a contatto. Attacco con incantesimo in mischia: 1d8 danni da fulmine, e fino al suo prossimo turno il bersaglio non può farti attacchi di opportunità (puoi allontanarti senza pericolo).",
       cast [ tgt;
           print "Scintille azzurre ti corrono tra le dita mentre afferri ", (the) tgt, ":";
           if (SpellAttack(tgt, CantripDice(), 8, DT_FULMINE, 0) && tgt.mhp > 0) {
               scosso = tgt;
               print "(", (The) tgt, " è intorpidit", (genderandnumber) tgt, ": se ti allontani non potrà colpirti.)^";
           }
       ];

Incantesimo sp_fiammasacra "Fiamma sacra" Grimorio
  with name 'fiamma' 'sacra',
       sp_target TG_NEMICO,
       sp_desc "trucchetto, azione. Il bersaglio effettua un TS su Destrezza o subisce 1d8 danni radianti.",
       cast [ tgt  n;
           print "Una fiamma radiosa discende su ", (the) tgt, ". ";
           t_attacked = 1; give tgt ~ignaro;
           if (MonsterSave(tgt, DES, SpellDC(), 0)) { print "La evita.^"; return; }
           n = TiraMostra(CantripDice(), 8, 0);
           DamageMonster(tgt, n, DT_RADIANTE, 0);
           new_line;
       ];

Incantesimo sp_luce "Luce" Grimorio
  with name 'luce',
       sp_desc "trucchetto, azione. Fa brillare un oggetto che porti come una torcia (dura fino al prossimo riposo).",
       cast [;
           light_spell = 1; give player light;
           "La punta del tuo simbolo (o della tua arma) si accende di una luce bianca e ferma.";
       ];

Incantesimo sp_guida "Guida" Grimorio
  with name 'guida',
       sp_desc "trucchetto, azione. Alla tua prossima prova di abilità aggiungi 1d4.",
       cast [; guida_bonus = 1; "Una sensazione di certezza ti guida: la tua prossima prova riceverà +1d4."; ];

Incantesimo sp_manomagica "Mano magica" Grimorio
  with name 'mano' 'magica',
       sp_desc "trucchetto, azione. Una mano spettrale manipola oggetti fino a 9 metri di distanza.",
       cast [;
           if (location provides magehand) { location.magehand(); rtrue; }
           "Una mano spettrale e luminosa fluttua davanti a te, in attesa... ma qui non c'è niente di
            utile da afferrare. Svanisce.";
       ];

! ========================= 1° LIVELLO =============================
Incantesimo sp_dardoinc "Dardo incantato" Grimorio
  with name 'dardo' 'incantato' 'dardi',
       sp_lvl 1, sp_target TG_NEMICO,
       sp_desc "1° livello, azione. Tre dardi di forza che colpiscono sempre: 1d4+1 danni da forza ciascuno (+1 dardo per livello di slot superiore).",
       cast [ tgt lvl  k n i;
           k = lvl + 2; t_attacked = 1; give tgt ~ignaro;
           print k, " dardi di energia scintillante colpiscono ", (the) tgt, " infallibilmente! ";
           n = TiraMostra(k, 4, k + bonus_inc);
           i = 0;
           DamageMonster(tgt, n, DT_FORZA, 0);
           new_line;
       ];

Incantesimo sp_scudo "Scudo" Grimorio
  with name 'scudo',
       sp_lvl 1, sp_time TM_REAZIONE,
       sp_desc "1° livello, reazione. Quando vieni colpito, +5 alla CA fino all'inizio del tuo turno.",
       cast [; rtrue; ];

Incantesimo sp_manibruc "Mani brucianti" Grimorio
  with name 'mani' 'brucianti',
       sp_lvl 1, sp_target TG_NEMICO,
       sp_desc "1° livello, azione. Cono di 4,5 metri: TS su Destrezza, 3d6 danni da fuoco (metà se riuscito); +1d6 per livello superiore.",
       cast [ tgt lvl  o n cnt;
           tgt = 0;
           print "Un ventaglio di fiamme ti erompe dalle dita!^";
           t_attacked = 1;
           objectloop (o ofclass Mostro)
               if (o in location && o has ostile && o.mhp > 0 && o.mdist <= 15) {
                   cnt++; give o ~ignaro;
                   n = TiraMostra(2 + lvl, 6, bonus_inc);
                   if (MonsterSave(o, DES, SpellDC(), 0)) n = n / 2;
                   DamageMonster(o, n, DT_FUOCO, 0);
                   new_line;
               }
           if (cnt == 0) "Ma nessun nemico è abbastanza vicino (entro 4,5 metri).";
       ];

Incantesimo sp_sonno "Sonno" Grimorio
  with name 'sonno',
       sp_lvl 1, sp_target TG_NEMICO, sp_conc 1,
       sp_desc "1° livello, azione, concentrazione. Le creature vicine al bersaglio effettuano un TS su Saggezza: se lo falliscono sono incapacitate e poi cadono addormentate. I non morti non ne sono influenzati.",
       cast [ tgt  o cnt d;
           print "Una polvere dorata cala attorno ", (arta) tgt, "...^";
           t_attacked = 1;
           objectloop (o ofclass Mostro)
               if (o in location && o has ostile && o.mhp > 0 && cnt < 4) {
                   d = o.mdist - tgt.mdist; if (d < 0) d = -d;
                   if (d <= 10) {
                       cnt++; give o ~ignaro;
                       if (o has nonmorto) { print (The) o, " non dorme: è un non morto.^"; continue; }
                       if (MonsterSave(o, SAG, SpellDC(), 0)) print (The) o, " resiste.^";
                       else {
                           o.mcond = o.mcond | MC_INCAPACITATO; o.sleep_dc = SpellDC();
                           print (The) o, " barcolla, intorpidito!^";
                       }
                   }
               }
       ];

Incantesimo sp_armagica "Armatura magica" Grimorio
  with name 'armatura' 'magica',
       sp_lvl 1,
       sp_desc "1° livello, azione. Se non indossi armature la tua CA diventa 13 + Destrezza fino al prossimo riposo lungo.",
       cast [  o;
           objectloop (o in player) if (o ofclass Armatura && o has worn) {
               if (Supplica(SU_OMBRE)) "L'incantesimo svanisce: indossi già un'armatura. Toglila e riprova.";
               slot_cur-->1 = slot_cur-->1 + 1;
               "L'incantesimo svanisce: indossi già un'armatura. (Lo slot non viene consumato.)";
           }
           p_cond = p_cond | PC_ARMAGICA;
           "Una forza invisibile ti avvolge come una corazza. CA ora: ", PlayerAC(), ".";
       ];

Incantesimo sp_ondaton "Onda tonante" Grimorio
  with name 'onda' 'tonante',
       sp_lvl 1, sp_target TG_NEMICO,
       sp_desc "1° livello, azione. Cubo di 4,5 metri: TS su Costituzione, 2d8 danni da tuono e spinta di 3 metri (metà danni e nessuna spinta se riuscito).",
       cast [ tgt lvl  o n cnt;
           tgt = 0;
           print "Un'onda di forza tonante esplode da te con un boato!^";
           t_attacked = 1;
           objectloop (o ofclass Mostro)
               if (o in location && o has ostile && o.mhp > 0 && o.mdist <= 15) {
                   cnt++; give o ~ignaro;
                   n = TiraMostra(1 + lvl, 8, bonus_inc);
                   if (MonsterSave(o, COS, SpellDC(), 0)) n = n / 2;
                   else { o.mdist = o.mdist + 10; print (The) o, " viene scagliat", (genderandnumber) o, " indietro! "; }
                   DamageMonster(o, n, DT_TUONO, 0);
                   new_line;
               }
           if (cnt == 0) "Ma nessun nemico è abbastanza vicino.";
       ];

Incantesimo sp_unto "Unto" Grimorio
  with name 'unto',
       sp_lvl 1, sp_target TG_NEMICO,
       sp_desc "1° livello, azione. Il pavimento attorno al bersaglio diventa scivoloso per un minuto: TS su Destrezza o le creature cadono prone, e chi finisce il turno nell'unto ripete il TS. Chi è a terra subisce attacchi con vantaggio da vicino (con svantaggio da lontano).",
       cast [ tgt  o d;
           print "Una pozza di grasso viscido si allarga sotto ", (the) tgt, "!^";
           t_attacked = 1;
           objectloop (o ofclass Mostro)
               if (o in location && o has ostile && o.mhp > 0) {
                   d = o.mdist - tgt.mdist; if (d < 0) d = -d;
                   if (d <= 5) {
                       give o ~ignaro;
                       if (MonsterSave(o, DES, SpellDC(), 0)) print (The) o, " mantiene l'equilibrio.^";
                       else { o.mcond = o.mcond | MC_PRONO; print (The) o, " scivola e cade a terra!^"; }
                   }
               }
           ! l'area resta scivolosa per un minuto (10 round)
           unto_fine = combat_round + 10; unto_centro = tgt.mdist;
       ];

Incantesimo sp_curaferite "Cura ferite" Grimorio
  with name 'cura' 'ferite',
       sp_lvl 1,
       sp_desc "1° livello, azione. Recuperi 2d8 + modificatore da incantatore PF (+2d8 per livello superiore).",
       cast [ tgt lvl  n;
           tgt = 0;
           n = TiraMostra(2 * lvl, 8, AbilMod(SpellAbility()) + HealBonusLife(lvl));
           if (n < 1) n = 1;
           HealPlayer(n);
           print "Un'energia calda richiude le tue ferite: +", n, " PF (", (PrintHP) 0, ").^";
       ];

Incantesimo sp_parola "Parola guaritrice" Grimorio
  with name 'parola' 'guaritrice',
       sp_lvl 1, sp_time TM_BONUS,
       sp_desc "1° livello, azione bonus. Recuperi 2d4 + modificatore di Saggezza PF (+2d4 per livello superiore).",
       cast [ tgt lvl  n;
           tgt = 0;
           n = TiraMostra(2 * lvl, 4, AbilMod(SpellAbility()) + HealBonusLife(lvl));
           if (n < 1) n = 1;
           HealPlayer(n);
           print "Pronunci una parola di potere e le ferite si rimarginano: +", n, " PF (", (PrintHP) 0, ").^";
       ];

Incantesimo sp_dardotrac "Dardo tracciante" Grimorio
  with name 'dardo' 'tracciante',
       sp_lvl 1, sp_target TG_NEMICO,
       sp_desc "1° livello, azione. Attacco a distanza: 4d6 danni radianti (+1d6 per livello superiore); il prossimo attacco contro il bersaglio ha vantaggio.",
       cast [ tgt lvl;
           print "Un lampo di luce sacra saetta verso ", (the) tgt, ":";
           if (SpellAttack(tgt, 3 + lvl, 6, DT_RADIANTE, 1) && tgt.mhp > 0) tgt.trac_t = 2;
       ];

Incantesimo sp_benedizione "Benedizione" Grimorio
  with name 'benedizione',
       sp_lvl 1, sp_conc 1,
       sp_desc "1° livello, azione, concentrazione. Aggiungi 1d4 ai tiri per colpire e ai tiri salvezza.",
       cast [; p_cond = p_cond | PC_BENEDETTO; "Senti la benedizione del tuo dio posarsi su di te."; ];

Incantesimo sp_scudofede "Scudo della fede" Grimorio
  with name 'scudo' 'della' 'fede',
       sp_lvl 1, sp_time TM_BONUS, sp_conc 1,
       sp_desc "1° livello, azione bonus, concentrazione. +2 alla CA.",
       cast [; p_cond = p_cond | PC_SCUDOFEDE; "Un campo scintillante ti circonda. CA ora: ", PlayerAC(), "."; ];

Incantesimo sp_favore "Favore divino" Grimorio
  with name 'favore' 'divino',
       sp_lvl 1, sp_time TM_BONUS,
       sp_desc "1° livello, azione bonus. Per tutto il combattimento i tuoi attacchi con le armi infliggono 1d4 danni radianti extra.",
       cast [; p_cond = p_cond | PC_FAVORE; "La tua arma pulsa di energia divina."; ];

Incantesimo sp_punizione "Punizione divina" Grimorio
  with name 'punizione' 'divina',
       sp_lvl 1, sp_time TM_SPECIALE,
       sp_desc "1° livello, azione bonus dopo aver colpito in mischia: +2d8 danni radianti (+1d8 per livello superiore, +1d8 contro non morti).",
       cast [; rtrue; ];

Incantesimo sp_falsavita "Falsa vita" Grimorio
  with name 'falsa' 'vita',
       sp_lvl 1,
       sp_desc "1° livello, azione. Ottieni 2d4+4 punti ferita temporanei (+5 per livello superiore).",
       cast [ tgt lvl  n;
           tgt = 0;
           if (Supplica(SU_VIGORE)) n = 12 + 5 * (lvl - 1);    ! Vigore immondo: sempre il massimo
           else n = TiraMostra(2, 4, 4 + 5 * (lvl - 1));
           if (n > p_temphp) p_temphp = n;
           "Un'energia necromantica ti riempie di falsa vitalità: ", p_temphp, " PF temporanei.";
       ];

Incantesimo sp_assorbi "Assorbire elementi" Grimorio
  with name 'assorbire' 'assorbi' 'elementi',
       sp_lvl 1, sp_time TM_REAZIONE,
       sp_desc "1° livello, reazione quando subisci danni da acido, freddo, fuoco, fulmine o tuono. Catturi parte dell'energia: hai resistenza a quel tipo di danni (già contro il colpo che ti ha fatto scattare) e il tuo primo colpo in mischia entro la fine del tuo prossimo turno infligge 1d6 danni extra dello stesso tipo (+1d6 per livello di slot superiore).",
       cast [; rtrue; ];

Incantesimo sp_catapulta "Catapulta" Grimorio
  with name 'catapulta',
       sp_lvl 1, sp_target TG_NEMICO,
       sp_desc "1° livello, azione. Scagli con la magia un sasso o un rottame contro un nemico: TS su Destrezza o 3d8 danni contundenti (+1d8 per livello di slot superiore); se lo supera, lo schiva del tutto.",
       cast [ tgt lvl  n;
           t_attacked = 1; give tgt ~ignaro;
           print "Un pezzo di ferraglia si stacca dal pavimento e schizza contro ", (the) tgt, ". ";
           if (MonsterSave(tgt, DES, SpellDC(), 0)) { print (The) tgt, " lo schiva.^"; return; }
           n = TiraMostra(2 + lvl, 8, bonus_inc);
           DamageMonster(tgt, n, DT_CONTUNDENTE, 0);
           new_line;
       ];

Incantesimo sp_infermita "Raggio di infermità" Grimorio
  with name 'raggio' 'di' 'infermita' 'infermità',
       sp_lvl 1, sp_target TG_NEMICO,
       sp_desc "1° livello, azione. Attacco con incantesimo a distanza: 2d8 danni da veleno (+1d8 per livello di slot superiore). Se colpisce, il bersaglio effettua un TS su Costituzione o resta avvelenato (svantaggio ai suoi attacchi) fino alla fine del tuo prossimo turno.",
       cast [ tgt lvl;
           print "Un raggio verdastro e nauseante raggiunge ", (the) tgt, ":";
           if (SpellAttack(tgt, 1 + lvl, 8, DT_VELENO, 1) && tgt.mhp > 0 && tgt hasnt morto) {
               if (tgt.mimm & PowerOfTwo(DT_VELENO)) return;
               if (~~MonsterSave(tgt, COS, SpellDC(), 0)) {
                   if (infermo_m && infermo_m ~= tgt) infermo_m.mcond = infermo_m.mcond & (~MC_AVVELENATO);
                   tgt.mcond = tgt.mcond | MC_AVVELENATO; infermo_m = tgt; infermo_t = 2;
                   print (The) tgt, " barcolla, nausead", (genderandnumber) tgt, ": è avvelenat", (genderandnumber) tgt, ".^";
               }
           }
       ];

Incantesimo sp_eroismo "Eroismo" Grimorio
  with name 'eroismo',
       sp_lvl 1, sp_conc 1,
       sp_desc "1° livello, azione, concentrazione. Un coraggio ostinato ti riempie: non puoi essere spaventato e all'inizio di ogni tuo turno ottieni punti ferita temporanei pari al modificatore della tua caratteristica da incantatore.",
       cast [  n;
           n = AbilMod(SpellAbility()); if (n < 1) n = 1;
           if (n > p_temphp) p_temphp = n;
           "Il cuore ti batte forte e la paura svanisce: ", p_temphp, " PF temporanei, e ne ottieni di nuovi all'inizio di ogni tuo turno.";
       ];

Incantesimo sp_protmale "Protezione dal bene e dal male" Grimorio
  with name 'protezione' 'dal' 'bene' 'male',
       sp_lvl 1, sp_conc 1,
       sp_desc "1° livello, azione, concentrazione. Non morti e immondi hanno svantaggio ai tiri per colpire contro di te.",
       cast [; p_cond = p_cond | PC_PROTMALE; "Un cerchio di simboli argentei ti protegge dalle creature innaturali."; ];

! ========================= 2° LIVELLO =============================
Incantesimo sp_raggiorov "Raggio rovente" Grimorio
  with name 'raggio' 'rovente',
       sp_lvl 2, sp_target TG_NEMICO,
       sp_desc "2° livello, azione. Tre raggi di fuoco: attacco a distanza ciascuno, 2d6 danni da fuoco.",
       cast [ tgt lvl  i k;
           k = lvl + 1;
           for (i = 0 : i < k : i++) {
               if (tgt.mhp <= 0 || tgt notin location) { tgt = FirstHostile(); if (tgt == 0) return; }
               print "^Raggio ", i + 1, " contro ", (the) tgt, ":";
               SpellAttack(tgt, 2, 6, DT_FUOCO, 1);
           }
       ];

Incantesimo sp_sfocatura "Sfocatura" Grimorio
  with name 'sfocatura',
       sp_lvl 2, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Il tuo corpo diventa sfocato e ondeggiante: gli attacchi contro di te hanno svantaggio.",
       cast [; p_cond = p_cond | PC_SFOCATO; "I tuoi contorni tremolano e si confondono con l'aria."; ];

Incantesimo sp_immagini "Immagine speculare" Grimorio
  with name 'immagine' 'immagini' 'speculare' 'speculari',
       sp_lvl 2,
       sp_desc "2° livello, azione. Tre duplicati illusori ti circondano per un minuto. Quando un attacco ti colpisce tiri un d6 per ogni duplicato: con 3 o più colpisce un duplicato, che svanisce.",
       cast [; immagini = 3; "Tre copie illusorie di te stesso si staccano dal tuo corpo e si muovono come te."; ];

Incantesimo sp_frantumare "Frantumare" Grimorio
  with name 'frantumare' 'frantumazione',
       sp_lvl 2, sp_target TG_NEMICO,
       sp_desc "2° livello, azione. Un fragore assordante esplode attorno al bersaglio (raggio di 3 metri): TS su Costituzione, 3d8 danni da tuono (metà se riuscito). Chi è fatto di pietra, metallo o cristallo ha svantaggio al TS.",
       cast [ tgt lvl  o d n k;
           print "Un fragore lacerante esplode attorno ", (arta) tgt, "!^";
           t_attacked = 1;
           objectloop (o ofclass Mostro)
               if (o in location && o has ostile && o.mhp > 0) {
                   d = o.mdist - tgt.mdist; if (d < 0) d = -d;
                   if (d <= 10) {
                       give o ~ignaro;
                       n = TiraMostra(1 + lvl, 8, bonus_inc);
                       k = 0; if (o has inorganico) k = -1;
                       if (MonsterSave(o, COS, SpellDC(), k)) n = n / 2;
                       DamageMonster(o, n, DT_TUONO, 0);
                       new_line;
                   }
               }
       ];

Incantesimo sp_freccia "Freccia acida di Melf" Grimorio
  with name 'freccia' 'acida' 'melf',
       sp_lvl 2, sp_target TG_NEMICO,
       sp_desc "2° livello, azione. Attacco con incantesimo a distanza: 4d4 danni da acido subito e altri 2d4 alla fine del prossimo turno del bersaglio. Se manca, l'acido lo schizza comunque per metà dei danni iniziali. +1d4 a entrambi per livello di slot superiore.",
       cast [ tgt lvl  k n;
           k = lvl - 2;
           print "Una freccia verde e sfrigolante parte verso ", (the) tgt, ":";
           if (SpellAttack(tgt, 4 + k, 4, DT_ACIDO, 1)) {
               if (tgt.mhp > 0 && tgt hasnt morto) {
                   acida_m = tgt; acida_n = 2 + k;
                   print "(L'acido continua a corrodere: altri danni alla fine del suo prossimo turno.)^";
               }
               return;
           }
           if (tgt.mhp <= 0) return;
           print "Gli schizzi d'acido raggiungono comunque ", (the) tgt, ": ";
           n = TiraMostra(4 + k, 4, bonus_inc) / 2;
           print "(metà) ";
           DamageMonster(tgt, n, DT_ACIDO, 0);
           new_line;
       ];

Incantesimo sp_sfera "Sfera infuocata" Grimorio
  with name 'sfera' 'infuocata',
       sp_lvl 2, sp_target TG_NEMICO, sp_conc 1, sp_area 1,
       sp_desc "2° livello, azione, concentrazione. Evochi una sfera di fiamme del diametro di 1,5 metri che investe un nemico: TS su Destrezza, 2d6 danni da fuoco (metà se riuscito; +1d6 per livello di slot superiore). Nei turni seguenti la scagli di nuovo con l'azione bonus (SFERA); se a fine turno non hai usato l'azione bonus, investe da sola il nemico più vicino.",
       cast [ tgt lvl;
           sfera_on = lvl;
           print "Una palla di fuoco crepitante prende forma e rotola contro ", (the) tgt, ". ";
           SferaColpisce(tgt);
       ];

[ SferaColpisce tgt  n b;
    t_attacked = 1; give tgt ~ignaro;
    if (p_class == CL_ARTEFICE && p_sub == 2 && p_level >= 5) b = AbilMod(INT);    ! Sapiente alchimista
    if (b < 0) b = 0;
    n = TiraMostra(sfera_on, 6, b);
    if (MonsterSave(tgt, DES, SpellDC(), 0)) n = n / 2;
    DamageMonster(tgt, n, DT_FUOCO, 0);
    new_line;
];

Incantesimo sp_marchiante "Punizione marchiante" Grimorio
  with name 'punizione' 'marchiante',
       sp_lvl 2, sp_time TM_BONUS, sp_conc 1,
       sp_desc "2° livello, azione bonus, concentrazione. Il tuo prossimo colpo con un'arma (anche i guanti tonanti o il lanciatore di fulmini) infligge 2d6 danni radianti extra (+1d6 per livello di slot superiore) e lascia sul bersaglio un marchio di luce.",
       cast [ tgt lvl;
           tgt = 0; marchio_n = lvl;
           "La tua arma si accende di una luce bianca, pronta a marchiare il prossimo nemico che colpirai.";
       ];

Incantesimo sp_armaspirit "Arma spirituale" Grimorio
  with name 'arma' 'spirituale',
       sp_lvl 2, sp_time TM_BONUS, sp_target TG_NEMICO, sp_conc 1,
       sp_desc "2° livello, azione bonus, concentrazione. Un'arma spettrale attacca (1d8 + Saggezza danni da forza) e continua a farlo ogni turno con la tua azione bonus.",
       cast [ tgt;
           spirit_weapon = 1;
           print "Un martello spettrale si materializza accanto ", (arta) tgt, ".^";
           SpiritWeaponAttack(tgt);
       ];

[ SpiritWeaponAttack tgt;
    print "L'arma spirituale colpisce ", (the) tgt, ":";
    if (SpellAttack(tgt, 1, 8, DT_FORZA, 0) && tgt.mhp > 0) {
        print "(+", AbilMod(SAG), " Saggezza) ";
        DamageMonster(tgt, AbilMod(SAG), DT_FORZA, 0);
        new_line;
    }
];

Incantesimo sp_blocca "Blocca persone" Grimorio
  with name 'blocca' 'persone' 'persona',
       sp_lvl 2, sp_target TG_NEMICO, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Un umanoide effettua un TS su Saggezza o resta paralizzato (ripete il TS alla fine di ogni suo turno).",
       cast [ tgt;
           t_attacked = 1; give tgt ~ignaro;
           if (tgt hasnt umanoide) { EndConcentration(1); "L'incantesimo non ha effetto: ", (the) tgt, " non è un umanoide."; }
           if (MonsterSave(tgt, SAG, SpellDC(), 0)) { EndConcentration(1); print (The) tgt, " resiste all'incantesimo.^"; return; }
           tgt.mcond = tgt.mcond | MC_PARALIZZATO; tgt.hold_dc = SpellDC();
           print (The) tgt, " si irrigidisce, paralizzato!^";
       ];

Incantesimo sp_aiuto "Aiuto" Grimorio
  with name 'aiuto',
       sp_lvl 2,
       sp_desc "2° livello, azione. I tuoi PF massimi e attuali aumentano di 5 fino al prossimo riposo lungo.",
       cast [;
           if (aid_bonus) { "Sei già sotto l'effetto di Aiuto."; }
           aid_bonus = 5; p_maxhp = p_maxhp + 5; p_hp = p_hp + 5;
           "Ti senti rinvigorito: ", (PrintHP) 0, ".";
       ];

Incantesimo sp_ristorare "Ristorare inferiore" Grimorio
  with name 'ristorare' 'inferiore',
       sp_lvl 2, sp_time TM_BONUS,
       sp_desc "2° livello, azione bonus. Pone fine alla condizione avvelenato.",
       cast [;
           p_cond = p_cond & (~PC_AVVELENATO);
           "Una luce purificatrice scaccia ogni veleno dal tuo corpo.";
       ];

! --- Elenco degli incantesimi ----------------------------------------
[ SpellListSub  o n;
    if ((~~IsCaster()) && feat_spell == 0) "Non conosci incantesimi.";
    print "^INCANTESIMI^Slot: "; PrintSlots();
    print ". CD dei TS ", SpellDC(), ", attacco con incantesimo ", (PrintSigned) SpellAttackBonus(), ".^";
    if (feat_spell) {
        print "Talento: ", (name) feat_spell, " gratuito ";
        if (feat_free_spell) print "(disponibile)"; else print "(già usato)";
        new_line;
    }
    if (conc_spell) print "Concentrazione: ", (name) conc_spell, "^";
    print "^Trucchetti:^";
    objectloop (o ofclass Incantesimo) if (o has conosciuto && o.sp_lvl == 0) { print "  ", (name) o, " - "; print (string) o.sp_desc; new_line; n++; }
    print "1° livello:^";
    objectloop (o ofclass Incantesimo) if (o has conosciuto && o.sp_lvl == 1) { print "  ", (name) o, " - "; print (string) o.sp_desc; new_line; }
    if (slot_max-->2 > 0 || slot_max-->3 > 0) {
        print "2° livello:^";
        objectloop (o ofclass Incantesimo) if (o has conosciuto && o.sp_lvl == 2) { print "  ", (name) o, " - "; print (string) o.sp_desc; new_line; }
    }
    if (slot_max-->3 > 0) {
        print "3° livello:^";
        objectloop (o ofclass Incantesimo) if (o has conosciuto && o.sp_lvl == 3) { print "  ", (name) o, " - "; print (string) o.sp_desc; new_line; }
    }
    print "^Uso: LANCIA <incantesimo> [CONTRO <bersaglio>]. Per usare uno slot più alto: SLOT 2 (o 3), poi LANCIA.^";
];

! --- Assegnazione degli incantesimi per classe e livello -------------

