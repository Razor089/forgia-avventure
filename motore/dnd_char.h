! ==========================================================================
!  dnd_char.h  -  Creazione del personaggio, avanzamento, scheda, riposi
! ==========================================================================

Array chosen --> 6;    ! appoggio per le scelte dei menu

! --- Input ------------------------------------------------------------
[ ReadLine;
    KeyboardPrimitive(buffer2, parse2);
    return buffer2-->0;
];

[ ReadNumber lo hi  len i c n got;
    for (::) {
        print "^> ";
        len = ReadLine();
        n = 0; got = 0;
        for (i = 0 : i < len : i++) {
            c = buffer2->(WORDSIZE + i);
            if (c >= '0' && c <= '9') { n = n * 10 + (c - '0'); got = 1; }
            else if (got) break;
        }
        if (got && n >= lo && n <= hi) return n;
        print "Scrivi un numero da ", lo, " a ", hi, ".";
    }
];

[ ReadName  len i c j;
    for (::) {
        print "^> ";
        len = ReadLine();
        j = 0;
        for (i = 0 : i < len && j < 30 : i++) {
            c = buffer2->(WORDSIZE + i);
            if (j == 0 && c == ' ') continue;
            j++; pc_name->j = c;
        }
        while (j > 0 && pc_name->j == ' ') j--;
        pc_name->0 = j;
        if (j > 0) {
            c = pc_name->1;
            if (c >= 'a' && c <= 'z') pc_name->1 = c - 32;
            return;
        }
        print "Il tuo eroe ha bisogno di un nome.";
    }
];

! --- Dati di classe ---------------------------------------------------
[ ClassSkillList c i;
    ! ritorna l'i-esima abilità della lista della classe c, -1 se finita
    switch (c) {
      CL_BARBARO:
        switch (i) { 0: return SK_ADDESTRARE; 1: return SK_ATLETICA; 2: return SK_INTIMIDIRE;
                     3: return SK_NATURA; 4: return SK_PERCEZIONE; 5: return SK_SOPRAVVIVENZA; }
      CL_CHIERICO:
        switch (i) { 0: return SK_STORIA; 1: return SK_INTUIZIONE; 2: return SK_MEDICINA;
                     3: return SK_PERSUASIONE; 4: return SK_RELIGIONE; }
      CL_GUERRIERO:
        switch (i) { 0: return SK_ACROBAZIA; 1: return SK_ADDESTRARE; 2: return SK_ATLETICA;
                     3: return SK_STORIA; 4: return SK_INTUIZIONE; 5: return SK_INTIMIDIRE;
                     6: return SK_PERCEZIONE; 7: return SK_PERSUASIONE; 8: return SK_SOPRAVVIVENZA; }
      CL_LADRO:
        switch (i) { 0: return SK_ACROBAZIA; 1: return SK_ATLETICA; 2: return SK_FURTIVITA;
                     3: return SK_INDAGARE; 4: return SK_INGANNO; 5: return SK_INTIMIDIRE;
                     6: return SK_INTRATTENERE; 7: return SK_INTUIZIONE; 8: return SK_PERCEZIONE;
                     9: return SK_PERSUASIONE; 10: return SK_RAPIDITA; }
      CL_MAGO:
        switch (i) { 0: return SK_ARCANO; 1: return SK_STORIA; 2: return SK_INDAGARE;
                     3: return SK_INTUIZIONE; 4: return SK_MEDICINA; 5: return SK_NATURA;
                     6: return SK_RELIGIONE; }
      CL_PALADINO:
        switch (i) { 0: return SK_ATLETICA; 1: return SK_INTUIZIONE; 2: return SK_INTIMIDIRE;
                     3: return SK_MEDICINA; 4: return SK_PERSUASIONE; 5: return SK_RELIGIONE; }
      CL_ARTEFICE:
        switch (i) { 0: return SK_ARCANO; 1: return SK_STORIA; 2: return SK_INDAGARE;
                     3: return SK_MEDICINA; 4: return SK_NATURA; 5: return SK_PERCEZIONE;
                     6: return SK_RAPIDITA; }
    }
    return -1;
];

[ ClassSkillCount; if (p_class == CL_LADRO) return 4; return 2; ];

[ RecommendedArray c;
    ! FOR DES COS INT SAG CAR
    switch (c) {
      CL_BARBARO:   SetAbil(15, 13, 14, 8, 12, 10);
      CL_CHIERICO:  SetAbil(14, 8, 13, 10, 15, 12);
      CL_GUERRIERO: SetAbil(15, 14, 13, 8, 10, 12);
      CL_LADRO:     SetAbil(8, 15, 13, 12, 14, 10);
      CL_MAGO:      SetAbil(8, 14, 13, 15, 12, 10);
      CL_PALADINO:  SetAbil(15, 10, 13, 8, 12, 14);
      CL_ARTEFICE:  SetAbil(8, 14, 13, 15, 12, 10);
    }
];

[ SetAbil a b c d e f;
    abil-->FOR = a; abil-->DES = b; abil-->COS = c; abil-->INT = d; abil-->SAG = e; abil-->CAR = f;
];

[ RecommendedBg c;
    switch (c) {
      CL_BARBARO, CL_GUERRIERO: return BG_SOLDATO;
      CL_CHIERICO: return BG_ACCOLITO;
      CL_LADRO: return BG_CRIMINALE;
      CL_MAGO, CL_ARTEFICE: return BG_SAGGIO;
      CL_PALADINO: return BG_CONTADINO;
    }
];

[ BgAbil b i;   ! le tre caratteristiche del background
    switch (b) {
      BG_ACCOLITO:  switch (i) { 0: return INT; 1: return SAG; 2: return CAR; }
      BG_CONTADINO: switch (i) { 0: return FOR; 1: return COS; 2: return SAG; }
      BG_CRIMINALE: switch (i) { 0: return DES; 1: return COS; 2: return INT; }
      BG_SAGGIO:    switch (i) { 0: return COS; 1: return INT; 2: return SAG; }
      BG_SOLDATO:   switch (i) { 0: return FOR; 1: return DES; 2: return COS; }
    }
];

[ BgFeat b;
    switch (b) {
      BG_ACCOLITO: return FT_INIZ_CHIERICO; BG_CONTADINO: return FT_ROBUSTO;
      BG_CRIMINALE: return FT_ALLERTA; BG_SAGGIO: return FT_INIZ_MAGO; BG_SOLDATO: return FT_AGGRESSORE;
    }
];

[ BgSkills b;
    switch (b) {
      BG_ACCOLITO:  skprof-->SK_INTUIZIONE = 1; skprof-->SK_RELIGIONE = 1;
      BG_CONTADINO: skprof-->SK_ADDESTRARE = 1; skprof-->SK_NATURA = 1;
      BG_CRIMINALE: skprof-->SK_FURTIVITA = 1; skprof-->SK_RAPIDITA = 1;
      BG_SAGGIO:    skprof-->SK_ARCANO = 1; skprof-->SK_STORIA = 1;
      BG_SOLDATO:   skprof-->SK_ATLETICA = 1; skprof-->SK_INTIMIDIRE = 1;
    }
];

! Migliore caratteristica (tra quelle del background) per la classe
[ BestBgAbil c b skip  i a best bs pri;
    best = -1; bs = -100;
    for (i = 0 : i < 3 : i++) {
        a = BgAbil(b, i);
        if (a == skip) continue;
        pri = abil-->a;
        if (a == PrimaryAbil(c)) pri = pri + 50;
        if (a == COS) pri = pri + 5;
        if (pri > bs) { bs = pri; best = a; }
    }
    return best;
];

[ PrimaryAbil c;
    switch (c) {
      CL_BARBARO, CL_GUERRIERO, CL_PALADINO: return FOR;
      CL_LADRO: return DES;
      CL_MAGO, CL_ARTEFICE: return INT;
      CL_CHIERICO: return SAG;
    }
];

! --- Creazione del personaggio -----------------------------------------
[ CharacterCreation  i n a quick sk cnt v;
    print "^^Prima di partire, crea il tuo eroe secondo le regole di D&D 2024.^";
    print "^Come si chiama il tuo eroe?";
    ReadName();

    print "^^SPECIE^1) Umano - Intraprendente (Ispirazione eroica a ogni riposo lungo), Abile (un'abilità in più), Versatile (un talento d'origine in più)^2) Elfo - Scurovisione, Sensi acuti (Percezione), Retaggio fatato, Trance^3) Nano - Scurovisione, Resilienza nanica (resistenza al veleno), Robustezza nanica (+1 PF per livello)^4) Halfling - Fortuna halfling (ritiri gli 1 sul d20), Coraggioso, Furtività naturale^5) Dragonide - Arma a soffio, resistenza al danno del tuo antenato, Scurovisione^6) Orco - Scurovisione, Tenacia implacabile, Impeto di adrenalina^";
    p_species = ReadNumber(1, 6);

    print "^CLASSE^1) Barbaro - Ira, Difesa senza armatura, Attacco irruento (Dado vita d12)^2) Chierico - Incantesimi divini di cura e protezione, Incanalare divinità (d8)^3) Guerriero - Stile di combattimento, Recuperare energie, Azione impetuosa (d10)^4) Ladro - Attacco furtivo, Maestria, Azione scaltra (d8)^5) Mago - Incantesimi arcani, Recupero arcano (d6)^6) Paladino - Imposizione delle mani, Punizione divina, Arma sacra (d10)^7) Artefice - Incantesimi da inventore, Infusioni, Cannone occulto (d8)^";
    p_class = ReadNumber(1, 7);

    print "^Vuoi una creazione RAPIDA (scelte consigliate per la classe) o COMPLETA (scegli tutto tu)?^1) Rapida^2) Completa^";
    quick = (ReadNumber(1, 2) == 1);

    ! --- Background
    if (quick) p_bg = RecommendedBg(p_class);
    else {
        print "^BACKGROUND (dà +2/+1 a due caratteristiche, un talento d'origine e due abilità)^1) Accolito - INT/SAG/CAR; Iniziato alla Magia (chierico); Intuizione, Religione^2) Contadino - FOR/COS/SAG; Robusto; Addestrare Animali, Natura^3) Criminale - DES/COS/INT; Allerta; Furtività, Rapidità di Mano^4) Saggio - COS/INT/SAG; Iniziato alla Magia (mago); Arcano, Storia^5) Soldato - FOR/DES/COS; Aggressore Selvaggio; Atletica, Intimidire^";
        print "(Consigliato per la tua classe: ", RecommendedBg(p_class), ")";
        p_bg = ReadNumber(1, 5);
    }
    p_feat = BgFeat(p_bg);

    ! --- Punteggi di caratteristica
    if (quick) RecommendedArray(p_class);
    else {
        print "^PUNTEGGI DI CARATTERISTICA - Schieramento standard: 15, 14, 13, 12, 10, 8.^";
        for (i = 0 : i < 6 : i++) chosen-->i = 0;
        for (n = 0 : n < 6 : n++) {
            switch (n) { 0: v = 15; 1: v = 14; 2: v = 13; 3: v = 12; 4: v = 10; 5: v = 8; }
            if (n == 5) {
                for (a = 0 : a < 6 : a++) if (chosen-->a == 0) { abil-->a = v; chosen-->a = 1; }
                break;
            }
            print "^A quale caratteristica assegni ", v, "?^";
            for (a = 0 : a < 6 : a++) if (chosen-->a == 0) print "  ", a + 1, ") ", (PrintAbilName) a, "^";
            for (::) {
                a = ReadNumber(1, 6) - 1;
                if (chosen-->a == 0) break;
                print "Quella caratteristica ha già un punteggio.";
            }
            abil-->a = v; chosen-->a = 1;
        }
    }
    ! --- Incremento dal background (+2 / +1)
    if (quick) {
        a = BestBgAbil(p_class, p_bg, -1);
        abil-->a = abil-->a + 2;
        n = BestBgAbil(p_class, p_bg, a);
        abil-->n = abil-->n + 1;
    } else {
        print "^Il background ti concede +2 a una caratteristica e +1 a un'altra.^Quale riceve +2?^";
        for (i = 0 : i < 3 : i++) print "  ", i + 1, ") ", (PrintAbilName) BgAbil(p_bg, i), " (", abil-->(BgAbil(p_bg, i)), ")^";
        i = ReadNumber(1, 3) - 1; a = BgAbil(p_bg, i);
        abil-->a = abil-->a + 2;
        print "^Quale riceve +1?^";
        for (i = 0 : i < 3 : i++) if (BgAbil(p_bg, i) ~= a) print "  ", i + 1, ") ", (PrintAbilName) BgAbil(p_bg, i), "^";
        for (::) { i = ReadNumber(1, 3) - 1; if (BgAbil(p_bg, i) ~= a) break; print "Scegline un'altra."; }
        abil-->(BgAbil(p_bg, i)) = abil-->(BgAbil(p_bg, i)) + 1;
    }

    ! --- Competenze
    for (i = 0 : i < NUM_SKILLS : i++) skprof-->i = 0;
    for (i = 0 : i < 6 : i++) sprof-->i = 0;
    BgSkills(p_bg);
    if (p_species == SP_ELFO) skprof-->SK_PERCEZIONE = 1;
    if (p_species == SP_HALFLING) skprof-->SK_FURTIVITA = 1;
    switch (p_class) {
      CL_BARBARO, CL_GUERRIERO: sprof-->FOR = 1; sprof-->COS = 1;
      CL_CHIERICO, CL_PALADINO: sprof-->SAG = 1; sprof-->CAR = 1;
      CL_LADRO: sprof-->DES = 1; sprof-->INT = 1;
      CL_MAGO: sprof-->INT = 1; sprof-->SAG = 1;
      CL_ARTEFICE: sprof-->COS = 1; sprof-->INT = 1;
    }
    cnt = ClassSkillCount();
    if (p_species == SP_UMANO) cnt++;
    print "^ABILITÀ - Puoi scegliere ", cnt, " competenze";
    if (p_species == SP_UMANO) print " (una è il bonus dell'umano)";
    print ".";
    for (n = 0 : n < cnt : n++) {
        if (quick) { AutoSkill(); continue; }
        print "^Scegli una competenza:^";
        for (i = 0 : ClassSkillList(p_class, i) ~= -1 : i++) {
            sk = ClassSkillList(p_class, i);
            if (skprof-->sk == 0) print "  ", i + 1, ") ", (PrintSkillName) sk, " (", (PrintAbilShort) sk_abil-->sk, ")^";
        }
        for (::) {
            v = ReadNumber(1, i) - 1;
            sk = ClassSkillList(p_class, v);
            if (skprof-->sk == 0) break;
            print "Hai già quella competenza.";
        }
        skprof-->sk = 1;
    }
    if (quick) print " Scelte automaticamente.^";

    ! --- Scelte specifiche
    if (p_species == SP_UMANO) {
        if (quick) { p_feat2 = FT_ALLERTA; if (p_feat == FT_ALLERTA) p_feat2 = FT_ROBUSTO; }
        else {
            print "^Come umano ottieni un secondo talento d'origine:^1) Aggressore Selvaggio (una volta per turno tiri due volte i danni dell'arma)^2) Allerta (+competenza all'iniziativa)^3) Robusto (+2 PF per livello)^4) Iniziato alla Magia (chierico)^5) Iniziato alla Magia (mago)^";
            for (::) { p_feat2 = ReadNumber(1, 5); if (p_feat2 ~= p_feat) break; print "Hai già quel talento dal background."; }
        }
    }
    if (p_species == SP_DRAGONIDE) {
        if (quick) p_dragon = DT_FUOCO;
        else {
            print "^Il tuo antenato draconico:^1) Rosso (fuoco)^2) Blu (fulmine)^3) Bianco (freddo)^4) Nero (acido)^5) Verde (veleno)^";
            switch (ReadNumber(1, 5)) { 1: p_dragon = DT_FUOCO; 2: p_dragon = DT_FULMINE; 3: p_dragon = DT_FREDDO;
                                        4: p_dragon = DT_ACIDO; 5: p_dragon = DT_VELENO; }
        }
    }
    if (p_class == CL_GUERRIERO) {
        if (quick) p_style = ST_DIFESA;
        else {
            print "^STILE DI COMBATTIMENTO:^1) Difesa (+1 CA con armatura)^2) Duellare (+2 danni con arma a una mano)^3) Tiro (+2 ai tiri per colpire a distanza)^4) Combattere con Armi Grandi (1 e 2 sui dadi danno contano come 3)^";
            p_style = ReadNumber(1, 4);
        }
    }
    if (p_class == CL_CHIERICO) {
        if (quick) p_order = 1;
        else {
            print "^ORDINE DIVINO:^1) Protettore (armi da guerra e armature pesanti)^2) Taumaturgo (bonus a Arcano e Religione pari alla Saggezza)^";
            p_order = ReadNumber(1, 2);
        }
    }
    if (p_class == CL_LADRO) {
        ! Maestria: Furtività e Rapidità di mano (o le prime due competenze)
        if (skprof-->SK_FURTIVITA) skprof-->SK_FURTIVITA = 2;
        if (skprof-->SK_RAPIDITA) skprof-->SK_RAPIDITA = 2;
        if (skprof-->SK_FURTIVITA ~= 2) skprof-->SK_FURTIVITA = 2;
        if (skprof-->SK_RAPIDITA ~= 2) skprof-->SK_RAPIDITA = 2;
        print "^Maestria: raddoppi la competenza in Furtività e Rapidità di Mano.^";
    }
    FinishCharacter();
];

[ AutoSkill  i sk best bs v;
    best = -1; bs = -100;
    for (i = 0 : ClassSkillList(p_class, i) ~= -1 : i++) {
        sk = ClassSkillList(p_class, i);
        if (skprof-->sk) continue;
        v = abil-->(sk_abil-->sk);
        if (sk == SK_PERCEZIONE) v = v + 3;
        if (sk == SK_ATLETICA or SK_FURTIVITA or SK_RELIGIONE or SK_ARCANO) v = v + 2;
        if (v > bs) { bs = v; best = sk; }
    }
    if (best == -1) {
        for (i = 0 : i < NUM_SKILLS : i++) if (skprof-->i == 0) { best = i; break; }
    }
    skprof-->best = 1;
];

[ HPPerLevel  h;
    h = HitDie() / 2 + 1 + AbilMod(COS);
    if (p_species == SP_NANO) h++;
    if (p_feat == FT_ROBUSTO || p_feat2 == FT_ROBUSTO) h = h + 2;
    if (h < 1) h = 1;
    return h;
];

[ FinishCharacter  w;
    p_level = 1;
    p_maxhp = HitDie() + AbilMod(COS);
    if (p_species == SP_NANO) p_maxhp++;
    if (p_feat == FT_ROBUSTO || p_feat2 == FT_ROBUSTO) p_maxhp = p_maxhp + 2;
    p_hp = p_maxhp; p_hd = 1;
    if (p_species == SP_UMANO) p_inspiration = 1;
    if (p_species == SP_ELFO or SP_NANO or SP_DRAGONIDE or SP_ORCO) give player light;
    ! Equipaggiamento
    move fiaccola to player; move pozione1 to player;
    switch (p_class) {
      CL_BARBARO:
        move ascia_bipenne to player; move asce_lancio to player; w = ascia_bipenne;
        give ascia_bipenne padroneggiata; give asce_lancio padroneggiata; p_gold = 15;
      CL_CHIERICO:
        move mazza to player; move scudo_obj to player; give scudo_obj worn; w = mazza;
        if (p_order == 1) { move cotta_maglia to player; give cotta_maglia worn; }
        else { move giaco_maglia to player; give giaco_maglia worn; }
        move simbolo_sacro to player; p_gold = 7;
      CL_GUERRIERO:
        move cotta_maglia to player; give cotta_maglia worn;
        move spada_lunga to player; move arco_corto to player; move giavellotti to player;
        give arco_corto padroneggiata; give giavellotti padroneggiata;
        if (p_style == ST_ARMIGRANDI) { move ascia_bipenne to player; w = ascia_bipenne; give ascia_bipenne padroneggiata; }
        else { move scudo_obj to player; give scudo_obj worn; w = spada_lunga; give spada_lunga padroneggiata; }
        if (p_style == ST_TIRO) w = arco_corto;
        p_gold = 4;
      CL_LADRO:
        move cuoio to player; give cuoio worn; move spada_corta to player; move pugnale to player;
        move arco_corto to player; move strumenti_scasso to player; w = spada_corta;
        give spada_corta padroneggiata; give arco_corto padroneggiata; p_gold = 8;
      CL_MAGO:
        move bastone to player; move pugnale to player; move libro_incantesimi to player; w = bastone; p_gold = 5;
      CL_PALADINO:
        move cotta_maglia to player; give cotta_maglia worn; move spada_lunga to player;
        move scudo_obj to player; give scudo_obj worn; move giavellotti to player; move simbolo_sacro to player;
        w = spada_lunga; give spada_lunga padroneggiata; give giavellotti padroneggiata; p_gold = 9;
      CL_ARTEFICE:
        move corazza_scaglie to player; give corazza_scaglie worn; move balestra to player; move mazza to player;
        move strumenti_scasso to player; move strumenti_inventore to player; w = balestra; p_gold = 10;
    }
    arma_impugnata = w;
    LearnSpells();
    SetSlots();
    FullRestore();
    print "^^Ecco il tuo eroe:^";
    SheetSub();
    print "^(Scrivi AIUTO in qualsiasi momento per l'elenco dei comandi e delle regole.)^";
];

! Ripristina tutte le risorse (riposo lungo)
[ FullRestore;
    p_hp = p_maxhp; p_hd = p_level; p_temphp = 0;
    slot_cur-->1 = slot_max-->1; slot_cur-->2 = slot_max-->2;
    if (p_level >= 3) rage_left = 3; else rage_left = 2;
    sw_left = 2; if (p_level >= 2) surge_left = 1;
    if (p_class == CL_CHIERICO && p_level >= 2) cd_left = 2;
    if (p_class == CL_PALADINO && p_level >= 3) cd_left = 2;
    loh_pool = 5 * p_level;
    if (p_class == CL_PALADINO && p_level >= 2) smite_free = 1;
    arcrec_used = 0;
    breath_left = ProfBonus(); adren_left = ProfBonus();
    relentless_used = 0;
    if (feat_spell) feat_free_spell = 1;
    if (p_class == CL_ARTEFICE && p_level >= 3) cannon_free = 1;
    short_rests = 2;
    if (p_species == SP_UMANO) p_inspiration = 1;
    p_cond = p_cond & (~PC_AVVELENATO);
];

! --- Avanzamento (traguardi) ------------------------------------------
[ AddTriumph;
    p_trionfi++;
    if (p_level == 1 && p_trionfi >= 2) LevelUp();
    else if (p_level == 2 && p_trionfi >= 4) LevelUp();
];

[ LevelUp  h i sk;
    p_level++;
    h = HPPerLevel();
    p_maxhp = p_maxhp + h; p_hp = p_hp + h; p_hd++;
    print "^^****************************************^";
    print "*  SALI AL ", p_level, "° LIVELLO!  (+", h, " PF massimi) *^";
    print "****************************************^";
    switch (p_class) {
      CL_BARBARO:
        if (p_level == 2) print "Ottieni Attacco irruento (scrivi IRRUENTO prima di attaccare) e Percezione del pericolo
             (vantaggio ai TS su Destrezza).^";
        if (p_level == 3) {
            rage_left++;
            print "Ottieni una terza ira e la sottoclasse: ", (PrintSubclassName) 0, ". Frenesia: quando attacchi
                 irruentemente mentre sei in ira, il primo colpo del turno infligge 2d6 danni extra.^";
            print "Conoscenza primordiale: ottieni una competenza in più.^";
            AutoSkill();
        }
      CL_CHIERICO:
        if (p_level == 2) { cd_left = 2; print "Ottieni Incanalare divinità (2 usi): SCINTILLA DIVINA (cura o danni) e SCACCIA NON MORTI.^"; }
        if (p_level == 3) print "Ottieni la sottoclasse ", (PrintSubclassName) 0, ": Discepolo della vita (le tue cure
             guariscono 2 + livello dello slot PF in più) e PRESERVA VITA. Impari incantesimi di 2° livello:
             Arma spirituale, Aiuto, Blocca persone, Ristorare inferiore.^";
      CL_GUERRIERO:
        if (p_level == 2) { surge_left = 1; print "Ottieni Azione impetuosa (AZIONE IMPETUOSA: un'azione extra una volta per riposo) e
             Mente tattica (puoi spendere Recuperare energie per ritentare una prova fallita).^"; }
        if (p_level == 3) print "Ottieni la sottoclasse ", (PrintSubclassName) 0, ": Critico migliorato (critico con 19 o 20)
             e Atleta notevole (vantaggio a iniziativa e Atletica).^";
      CL_LADRO:
        if (p_level == 2) print "Ottieni Azione scaltra: NASCONDITI, DISIMPEGNATI e SCATTA come azione bonus.^";
        if (p_level == 3) print "L'Attacco furtivo sale a 2d6. Ottieni Mira stabile (MIRA: vantaggio al prossimo attacco)
             e la sottoclasse ", (PrintSubclassName) 0, " (Mani veloci, Lavoro al secondo piano).^";
      CL_MAGO:
        if (p_level == 2) {
            print "Diventi uno Studioso: ottieni Maestria in ";
            if (skprof-->SK_ARCANO) { skprof-->SK_ARCANO = 2; print "Arcano"; }
            else if (skprof-->SK_STORIA) { skprof-->SK_STORIA = 2; print "Storia"; }
            else { skprof-->SK_INDAGARE = 2; print "Indagare"; }
            print ".^";
        }
        if (p_level == 3) print "Ottieni la sottoclasse ", (PrintSubclassName) 0, ": Trucchetto potente (i trucchetti
             che mancano infliggono comunque metà danni). Impari Raggio rovente e Blocca persone.^";
      CL_PALADINO:
        if (p_level == 2) {
            smite_free = 1;
            print "Ottieni Punizione del paladino (una Punizione divina gratuita per riposo lungo) e uno stile di combattimento:^1) Difesa (+1 CA)^2) Duellare (+2 danni con arma a una mano)^3) Combattere con Armi Grandi^";
            i = ReadNumber(1, 3);
            switch (i) { 1: p_style = ST_DIFESA; 2: p_style = ST_DUELLARE; 3: p_style = ST_ARMIGRANDI; }
        }
        if (p_level == 3) { cd_left = 2; print "Ottieni Incanalare divinità (2 usi): SENSO DIVINO e la sottoclasse ",
             (PrintSubclassName) 0, ": ARMA SACRA (+Carisma ai tiri per colpire). Impari Protezione dal bene e dal male.^"; }
      CL_ARTEFICE:
        if (p_level == 2) {
            print "Ottieni Infondere negli oggetti. Scegli un'infusione:^1) Arma potenziata (+1 a colpire e ai danni con ",
                  (the) arma_impugnata, ")^2) Difesa potenziata (+1 alla CA)^";
            infuse_choice = ReadNumber(1, 2);
            if (infuse_choice == 1 && arma_impugnata) give arma_impugnata infusa;
        }
        if (p_level == 3) {
            print "Ottieni la sottoclasse ", (PrintSubclassName) 0, " e il Cannone occulto. Scegli la sua forma:^1) Lanciafiamme (2d8 fuoco ai nemici vicini)^2) Balista di forza (attacco 2d8 forza)^3) Protettore (PF temporanei)^";
            cannon_type = ReadNumber(1, 3); cannon_free = 1;
            print "Usa CREA CANNONE (azione) e poi SPARA (azione bonus). Impari anche Scudo e Onda tonante.^";
        }
    }
    sk = 0;
    SetSlots();
    for (i = 1 : i <= 2 : i++) { slot_cur-->i = slot_max-->i; }
    LearnSpells();
    if (p_class == CL_PALADINO) loh_pool = 5 * p_level;
    print "(Scrivi SCHEDA per vedere il personaggio aggiornato.)^";
];

! --- Scheda del personaggio ---------------------------------------------
[ SheetSub  i o n;
    print "^============================================^";
    PrintPCName(); print " - ", (PrintSpeciesName) p_species, " ", (PrintClassName) p_class, " di ", p_level, "° livello";
    if (p_level >= 3) print " (", (PrintSubclassName) 0, ")";
    print "^Background: ", (PrintBgName) p_bg, ". Talento d'origine: ", (PrintFeatName) p_feat;
    if (p_feat2) print ", ", (PrintFeatName) p_feat2;
    print "^============================================^";
    for (i = 0 : i < 6 : i++) {
        print (PrintAbilShort) i, " ", abil-->i, " (", (PrintSigned) AbilMod(i), ")";
        if (i < 5) print "   ";
    }
    print "^", (PrintHP) 0, "   CA ", PlayerAC(), "   Iniziativa ", (PrintSigned) InitBonus(),
          "   Bonus di competenza +", ProfBonus(), "   Dadi vita ", p_hd, "d", HitDie(),
          "   Percezione passiva ", PassivePerception();
    print "^Tiri salvezza: ";
    for (i = 0 : i < 6 : i++) { print (PrintAbilShort) i, " ", (PrintSigned) SaveBonus(i); if (sprof-->i) print "*"; if (i < 5) print ", "; }
    print "^Abilità con competenza: ";
    n = 0;
    for (i = 0 : i < NUM_SKILLS : i++)
        if (skprof-->i) { if (n) print ", "; print (PrintSkillName) i, " ", (PrintSigned) SkillBonus(i); if (skprof-->i == 2) print " (maestria)"; n++; }
    print "^Arma impugnata: ";
    if (arma_impugnata) {
        o = arma_impugnata;
        print (name) o, " (", (PrintSigned) (AbilMod(WeaponAbility(o)) + ProfBonus() * IsProficientWeapon(o) + (o has infusa)),
              " a colpire, ", o.dmg_n, "d";
        if ((o.wprops & WP_VERSATILE) && UsingTwoHands(o)) print o.vers_d; else print o.dmg_d;
        print (PrintSigned) (AbilMod(WeaponAbility(o)) + (o has infusa)), " ", (PrintDmgType) o.dmg_t, ")";
    } else print "nessuna (colpo senz'armi)";
    if (MasterySlots()) {
        print "^Padronanza d'armi (", MasterySlots(), "): ";
        n = 0;
        objectloop (o ofclass Arma) if (o has padroneggiata) { if (n) print ", "; print (name) o, " - ", (PrintMasteryName) o.mastery; n++; }
    }
    if (p_style) print "^Stile di combattimento: ", (PrintStyleName) p_style;
    print "^^Privilegi e risorse:^";
    switch (p_class) {
      CL_BARBARO: print "  Ira: ", rage_left, " usi (IRA). Difesa senza armatura.";
                  if (p_level >= 2) print " Attacco irruento (IRRUENTO). Percezione del pericolo.";
                  if (p_level >= 3) print " Frenesia.";
      CL_CHIERICO: print "  Ordine divino: "; if (p_order == 1) print "Protettore."; else print "Taumaturgo.";
                  if (p_level >= 2) print " Incanalare divinità: ", cd_left, " usi (SCINTILLA DIVINA, SCACCIA NON MORTI";
                  if (p_level >= 3) print ", PRESERVA VITA"; if (p_level >= 2) print ").";
      CL_GUERRIERO: print "  Recuperare energie: ", sw_left, " usi (RECUPERA ENERGIE).";
                  if (p_level >= 2) print " Azione impetuosa: ", surge_left, " (AZIONE IMPETUOSA). Mente tattica.";
                  if (p_level >= 3) print " Critico migliorato (19-20). Atleta notevole.";
      CL_LADRO:   print "  Attacco furtivo: "; if (p_level >= 3) print "2d6."; else print "1d6.";
                  if (p_level >= 2) print " Azione scaltra."; if (p_level >= 3) print " Mira stabile (MIRA).";
      CL_MAGO:    print "  Recupero arcano: "; if (arcrec_used) print "usato."; else print "disponibile (durante un riposo breve).";
      CL_PALADINO: print "  Imposizione delle mani: ", loh_pool, " PF (IMPONI LE MANI).";
                  if (p_level >= 2) { print " Punizione gratuita: "; if (smite_free) print "sì."; else print "usata."; }
                  if (p_level >= 3) print " Incanalare divinità: ", cd_left, " usi (ARMA SACRA, SENSO DIVINO).";
      CL_ARTEFICE: print "  Strumenti da inventore.";
                  if (infuse_choice == 1) print " Infusione: Arma potenziata."; if (infuse_choice == 2) print " Infusione: Difesa potenziata.";
                  if (p_level >= 3) { print " Cannone occulto ("; switch (cannon_type) { 1: print "Lanciafiamme"; 2: print "Balista"; 3: print "Protettore"; }
                      print "): "; if (cannon_hp) print "attivo."; else if (cannon_free) print "creazione gratuita disponibile."; else print "richiede uno slot."; }
    }
    print "^  Specie: ";
    switch (p_species) {
      SP_UMANO: print "Ispirazione eroica "; if (p_inspiration) print "(disponibile)."; else print "(usata).";
      SP_ELFO: print "Scurovisione, Sensi acuti, Retaggio fatato.";
      SP_NANO: print "Scurovisione, resistenza al veleno, Robustezza nanica.";
      SP_HALFLING: print "Fortuna halfling, Coraggioso, Furtività naturale.";
      SP_DRAGONIDE: print "Arma a soffio ", (PrintDmgType) p_dragon, ": ", breath_left, " usi (SOFFIA). Resistenza al danno.";
      SP_ORCO: print "Impeto di adrenalina: ", adren_left, " usi (SCATTA). Tenacia implacabile: "; if (relentless_used) print "usata."; else print "pronta.";
    }
    if (IsCaster() || feat_spell) { print "^  Slot incantesimo: "; PrintSlots(); print " (INCANTESIMI per l'elenco)."; }
    print "^Traguardi raggiunti: ", p_trionfi, ". Riposi brevi disponibili: ", short_rests, ". Oro: ", p_gold, " mo.^";
    PrintPlayerConds();
];

[ PrintPlayerConds  n;
    if (p_cond == 0 && sneaking == 0) return;
    print "Condizioni ed effetti: ";
    if (p_cond & PC_PRONO) { print "prono "; n++; }
    if (p_cond & PC_AVVELENATO) { print "avvelenato "; n++; }
    if (p_cond & PC_PRIVOSENSI) { print "privo di sensi "; n++; }
    if (p_cond & PC_IRA) { print "in ira "; n++; }
    if (p_cond & PC_BENEDETTO) { print "benedetto "; n++; }
    if (p_cond & PC_SCUDOFEDE) { print "scudo della fede "; n++; }
    if (p_cond & PC_ARMAGICA) { print "armatura magica "; n++; }
    if (p_cond & PC_PROTMALE) { print "protezione dal male "; n++; }
    if (p_cond & PC_ARMASACRA) { print "arma sacra "; n++; }
    if (p_cond & PC_FAVORE) { print "favore divino "; n++; }
    if (sneaking) { print "furtivo "; n++; }
    new_line;
];

[ ConditionsSub; PrintPlayerConds(); if (p_cond == 0 && sneaking == 0) "Nessuna condizione particolare."; ];

! --- Riposi --------------------------------------------------------
[ ShortRestSub  n r tot l;
    if (in_combat || HostilesHere()) "Non puoi riposare con dei nemici attorno!";
    if (short_rests == 0) "Hai già fatto due riposi brevi: ti serve un riposo lungo (in un luogo sicuro).";
    short_rests--;
    print "Ti siedi con la schiena al muro e riposi per un'ora (riposo breve).^";
    while (p_hp < p_maxhp && p_hd > 0) {
        r = random(HitDie()) + AbilMod(COS); if (r < 1) r = 1;
        p_hd--; tot = tot + r; HealPlayer(r); n++;
    }
    if (n) print "Spendi ", n, " Dadi vita e recuperi ", tot, " PF. ";
    print (PrintHP) 0, ". ";
    if (p_class == CL_BARBARO) { if (p_level >= 3) n = 3; else n = 2; if (rage_left < n) { rage_left++; print "Recuperi un uso di Ira. "; } }
    if (p_class == CL_GUERRIERO) { if (sw_left < 2) { sw_left++; print "Recuperi un uso di Recuperare energie. "; }
                                   if (p_level >= 2) surge_left = 1; }
    if (p_class == CL_CHIERICO && p_level >= 2 && cd_left < 2) { cd_left++; print "Recuperi un uso di Incanalare divinità. "; }
    if (p_class == CL_PALADINO && p_level >= 3 && cd_left < 2) { cd_left++; print "Recuperi un uso di Incanalare divinità. "; }
    if (p_species == SP_ORCO) adren_left = ProfBonus();
    if (p_class == CL_MAGO && arcrec_used == 0) {
        l = (p_level + 1) / 2;
        if (slot_cur-->1 < slot_max-->1) {
            arcrec_used = 1;
            while (l > 0 && slot_cur-->1 < slot_max-->1) { slot_cur-->1 = slot_cur-->1 + 1; l--; }
            print "Recupero arcano: studi il tuo libro e recuperi degli slot incantesimo. ";
        }
    }
    if (p_cond & PC_AVVELENATO) { p_cond = p_cond & (~PC_AVVELENATO); print "Il veleno ha fatto il suo corso: non sei più avvelenato. "; }
    print "^Slot incantesimo: "; PrintSlots(); new_line;
    if (light_spell) { light_spell = 0; if (~~(p_species == SP_ELFO or SP_NANO or SP_DRAGONIDE or SP_ORCO)) give player ~light; }
];

[ LongRestSub;
    if (in_combat || HostilesHere()) "Non puoi riposare con dei nemici attorno!";
    if (location hasnt sicuro) "Questo luogo non è abbastanza sicuro per dormire otto ore. Cerca un posto tranquillo.";
    if (long_rest_done >= LONG_RESTS_MAX) "Hai già riposato abbastanza: il tempo stringe. Puoi ancora fare riposi brevi.";
    long_rest_done++;
    if (aid_bonus) { p_maxhp = p_maxhp - aid_bonus; aid_bonus = 0; }
    p_cond = 0;
    if (conc_spell) EndConcentration(1);
    FullRestore();
    print "Ti accampi alla meglio e dormi per otto ore (riposo lungo). Recuperi tutti i punti ferita, i
           Dadi vita, gli slot incantesimo e gli usi dei privilegi.^", (PrintHP) 0, ".";
    if (p_species == SP_UMANO) print " Ottieni l'Ispirazione eroica.";
    if (MasterySlots()) { mastery_swap = 1; print "^Dopo il riposo puoi cambiare un'arma padroneggiata: PADRONEGGIA <arma>."; }
    new_line;
];

[ MasterSub  o;
    if (MasterySlots() == 0) "La tua classe non possiede Padronanza d'armi.";
    if (~~(noun ofclass Arma)) "Non è un'arma.";
    if (noun has padroneggiata) "Padroneggi già ", (the) noun, ".";
    if (CountMastered() < MasterySlots()) { give noun padroneggiata; "Ora padroneggi ", (the) noun, " (", (PrintMasteryName) noun.mastery, ")."; }
    if (mastery_swap == 0) "Puoi cambiare le armi padroneggiate solo dopo un riposo lungo.";
    print "Quale arma smetti di padroneggiare?^";
    objectloop (o ofclass Arma) if (o has padroneggiata) {
        print "  ", (name) o, "? ";
        if (YesOrNo()) {
            give o ~padroneggiata; give noun padroneggiata; mastery_swap = 0;
            "Ti eserciti con ", (the) noun, ": ora ne padroneggi la proprietà ", (PrintMasteryName) noun.mastery, ".";
        }
    }
    "Nessun cambiamento.";
];
