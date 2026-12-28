! ==========================================================================
!  dnd_core.h  -  Nucleo regole D&D 5.5 (2024): dadi, caratteristiche,
!                 abilità, prove, tiri salvezza, stato del personaggio
! ==========================================================================

Attribute sicuro;      ! stanza dove si può fare un riposo lungo
Attribute dormiente;   ! mostro immobile finché non viene provocato
Attribute pacifico;    ! creatura non ostile con cui si può parlare

Default LONG_RESTS_MAX 1;

! Proprietà opzionali che le stanze e gli oggetti dei giochi possono definire
Property arrival;     ! routine chiamata quando il PG entra nella stanza
Property room_turn;   ! routine chiamata a ogni turno nella stanza
Property cleared;     ! routine chiamata quando un combattimento nella stanza finisce
Property on_wake;     ! routine chiamata quando i mostri dormienti si animano
Property magehand;    ! effetto dell'incantesimo Mano magica nella stanza
Property usa;         ! effetto del comando USA su un oggetto
Property spezza;      ! effetto del comando SPEZZA su un oggetto
! Oggetti distruttibili (ROMPI, SPEZZA, SFONDA, FORZA): vedi RompiOggetto in dnd_mondo.h
Property individual cd_rompere;    ! CD della prova di Forza (Atletica) per romperlo; 0 o assente = indistruttibile
Property individual testo_rotto;   ! cosa succede quando si rompe (stringa)
Property individual rompi_rumore;  ! 1: il fracasso sveglia i mostri dormienti della stanza
Property individual rompi_tentato; ! 1: il tentativo è già stato fatto (se ne fa uno solo)
Property individual rompi_premio;  ! premio nascosto di una prova, che cade a terra se l'oggetto si rompe prima
Property individual frantumi;      ! oggetto fragile: frase quando va in pezzi insieme al contenitore (0 = non fragile)
Property individual importante;    ! 1: non si rompe mai, nemmeno se è fragile
Property individual testo_esame;    ! trappola: descrizione scritta dall'autore, mostrata quando la si esamina dopo averla trovata
Property individual alla_presa;     ! oggetto: cosa succede quando il giocatore lo ottiene (vittoria, livello)
Property individual finale;        ! 1: mostro da sconfiggere per vincere: se stende il PG lo finisce, invece di andarsene per sempre
Property individual testo_sconfitta; ! mostro (GS 2 o più): la frase stampata quando sconfigge il PG e lo uccide
! Oggetti magici e personalizzati (classe Magico): vedi dnd_magici.h
Property individual mg_rar;    ! rarità: 1 comune ... 5 leggendario, 6 artefatto, 0 oggetto speciale non magico
Property individual mg_tipo;   ! che cos'è (stringa: "bacchetta", "anello"...)
Property individual mg_testo;  ! testo della scheda (stringa)
Property individual mg_sint;   ! 1: richiede sintonia
Property individual mg_cl;     ! classi che possono entrare in sintonia (1<<CL_*), 0 = tutte
Property individual mg_on;     ! 1: il PG è in sintonia
Property individual mg_nudo;   ! 1: i bonus valgono solo senza armatura e senza scudo
Property individual mg_bonus;  ! arma: bonus a colpire e ai danni
Property individual mg_dn;     ! arma: numero di dadi di danno extra
Property individual mg_dd;     ! arma: facce dei dadi di danno extra
Property individual mg_dt;     ! arma: tipo di danno extra
Property individual mg_solo;   ! arma: 1 = danno extra solo contro i non morti
Property individual mg_ca;     ! bonus alla CA
Property individual mg_ts;     ! bonus ai tiri salvezza
Property individual mg_resist; ! resistenze (1<<DT_*)
Property individual mg_prova;  ! vantaggio alle prove (1<<SK_*)
Property individual mg_car;    ! caratteristica portata a mg_val (FOR = 1 ... CAR = 6), 0 = nessuna
Property individual mg_val;    ! punteggio a cui arriva la caratteristica mg_car
Property individual mg_inc;    ! bonus ai tiri per colpire degli incantesimi
Property individual mg_icd;    ! bonus alla CD degli incantesimi
Property individual mg_prb;    ! bonus a tutte le prove
Property individual mg_vel;    ! velocità in più, in piedi
Property individual mg_luce;   ! 1: fa luce quando è in uso
Property individual mg_nocrit; ! 1: i critici contro il PG diventano colpi normali
Property individual mg_iniz;   ! 1: vantaggio all'iniziativa
Property individual mg_eff;    ! effetto quando si usa (MGE_*), 0 = nessuno
Property individual mg_n;      ! effetto: numero di dadi
Property individual mg_d;      ! effetto: facce dei dadi
Property individual mg_k;      ! effetto: bonus fisso
Property individual mg_t;      ! effetto: tipo di danno
Property individual mg_cd;     ! effetto: CD fissa, 0 = quella degli incantesimi del PG
Property individual mg_tsa;    ! effetto: tiro salvezza del bersaglio (FOR = 1 ... CAR = 6), 0 = nessuno
Property individual mg_magia;  ! effetto: incantesimo lanciato
Property individual mg_liv;    ! effetto: livello a cui è lanciato
Property individual mg_frase;  ! effetto: cosa si legge usandolo
Property individual mg_cons;   ! 1: si consuma
Property individual mg_azb;    ! 1: si usa con l'azione bonus
Property individual mg_ric;    ! cariche: 0 non tornano, 1 tutte col riposo lungo, 2 in parte
Property livello_su;   ! stanza: 1 all'arrivo, 2 quando è superata; mostro/oggetto: 1 = fa salire di livello
Property lancio_speciale; ! effetto quando l'oggetto viene lanciato contro un mostro

Class Chiave;

! --- Caratteristiche ------------------------------------------------------
Constant FOR = 0; Constant DES = 1; Constant COS = 2;
Constant INT = 3; Constant SAG = 4; Constant CAR = 5;

! --- Abilità (indice -> caratteristica in sk_abil) -----------------------
Constant SK_ACROBAZIA = 0;   Constant SK_ADDESTRARE = 1; Constant SK_ARCANO = 2;
Constant SK_ATLETICA = 3;    Constant SK_FURTIVITA = 4;  Constant SK_INDAGARE = 5;
Constant SK_INGANNO = 6;     Constant SK_INTIMIDIRE = 7; Constant SK_INTRATTENERE = 8;
Constant SK_INTUIZIONE = 9;  Constant SK_MEDICINA = 10;  Constant SK_NATURA = 11;
Constant SK_PERCEZIONE = 12; Constant SK_PERSUASIONE = 13; Constant SK_RAPIDITA = 14;
Constant SK_RELIGIONE = 15;  Constant SK_SOPRAVVIVENZA = 16; Constant SK_STORIA = 17;
Constant NUM_SKILLS = 18;

Array sk_abil --> DES SAG INT FOR DES INT CAR CAR CAR SAG SAG INT SAG CAR DES INT SAG INT;

! --- Classi, specie, background ------------------------------------------
Constant CL_BARBARO = 1; Constant CL_CHIERICO = 2; Constant CL_GUERRIERO = 3;
Constant CL_LADRO = 4;   Constant CL_MAGO = 5;     Constant CL_PALADINO = 6;
Constant CL_ARTEFICE = 7; Constant CL_RANGER = 8;  Constant CL_WARLOCK = 9;   Constant CL_MONACO = 10;

Constant SP_UMANO = 1; Constant SP_ELFO = 2; Constant SP_NANO = 3;
Constant SP_HALFLING = 4; Constant SP_DRAGONIDE = 5; Constant SP_ORCO = 6;

Constant BG_ACCOLITO = 1; Constant BG_CONTADINO = 2; Constant BG_CRIMINALE = 3;
Constant BG_SAGGIO = 4; Constant BG_SOLDATO = 5;

Constant FT_NESSUNO = 0; Constant FT_AGGRESSORE = 1; Constant FT_ALLERTA = 2;
Constant FT_ROBUSTO = 3; Constant FT_INIZ_CHIERICO = 4; Constant FT_INIZ_MAGO = 5;

Constant ST_NESSUNO = 0; Constant ST_DIFESA = 1; Constant ST_DUELLARE = 2;
Constant ST_TIRO = 3; Constant ST_ARMIGRANDI = 4;

! --- Tipi di danno --------------------------------------------------------
Constant DT_TAGLIENTE = 1; Constant DT_PERFORANTE = 2; Constant DT_CONTUNDENTE = 3;
Constant DT_FUOCO = 4; Constant DT_FREDDO = 5; Constant DT_RADIANTE = 6;
Constant DT_NECROTICO = 7; Constant DT_FORZA = 8; Constant DT_VELENO = 9;
Constant DT_TUONO = 10; Constant DT_ACIDO = 11; Constant DT_FULMINE = 12;
Constant DT_PSICHICO = 13;

! --- Condizioni / stati del personaggio (bit in p_cond) ------------------
Constant PC_PRONO = 1;        Constant PC_AVVELENATO = 2;  Constant PC_PRIVOSENSI = 4;
Constant PC_SCHIVATA = 8;     Constant PC_IRA = 16;        Constant PC_IRRUENTO = 32;
Constant PC_NASCOSTO = 64;    Constant PC_DISIMPEGNO = 128; Constant PC_SCUDO = 256;
Constant PC_SCUDOFEDE = 512;  Constant PC_BENEDETTO = 1024; Constant PC_ARMAGICA = 2048;
Constant PC_FAVORE = 4096;    Constant PC_PROTMALE = 8192; Constant PC_ARMASACRA = 16384;
Constant PC_MIRA = 32768;     Constant PC_STABILE = 65536; Constant PC_PARALIZZATO = 131072;
Constant PC_SFOCATO = 262144; Constant PC_INVISIBILE = 524288; Constant PC_INGRANDITO = 1048576;
Constant PC_LEVITA = 2097152;    Constant PC_SANTUARIO = 4194304;
! Unto: round in cui finisce (0 = nessuno) e distanza del centro dell'area; immagini illusorie di Immagine speculare
Global unto_fine = 0; Global unto_centro = 0; Global immagini = 0;
! Artefice (Calderone di Tasha): modello dell'armatura dell'Armaiolo, infusioni attive e cariche, effetti in corso
Constant IN_ARMA = 1;      Constant IN_DIFESA = 2;   Constant IN_FOCUS = 4;   Constant IN_MENTE = 8;
Constant IN_RIPETUTO = 16; Constant IN_RITORNO = 32; Constant IN_RESIST = 64; Constant IN_REPULS = 128;
Constant IN_SPLEND = 256;  Constant IN_ANELLO = 512;
Constant IN_FORZA = 1024;  Constant IN_SENTIERO = 2048; Constant IN_OMUNCOLO = 4096; Constant IN_REPLICA = 8192;
Global arm_modello = 1; Global cambio_modello = 0; Global infusioni = 0; Global infondi_ok = 0;
Global inf_arma = 0; Global inf_dist = 0; Global inf_lancio = 0; Global inf_splend = 0; Global inf_resist = 0;
Global car_mente = 0; Global car_repuls = 0; Global car_splend = 0; Global anello_usato = 0; Global trucchetti_art = 0;
Global t_fulmine = 0; Global scosso = 0;
Global assorbi_t = 0; Global assorbi_n = 0; Global assorbi_res = 0; Global marchio_n = 0; Global sfera_on = 0;
Global acida_m = 0; Global acida_n = 0; Global infermo_m = 0; Global infermo_t = 0;
! Incantesimi e oggetti di dnd_artefice.h
Global falo_m = 0; Global falo_d = 0; Global roboante_m = 0; Global lama_tipo = 0; Global pietre = 0;
Global luci_danz = 0; Global scuro_on = 0; Global fiamma_perm = 0; Global camuffato = 0; Global passo_on = 0; Global salto_on = 0;
Global potenz_ab = 0;    ! caratteristica potenziata + 1
Global alterato = 0;     ! Alterare se stesso: 1 aspetto, 2 artigli, 3 acquatico
Global veleno_prot = 0; Global corda_in = 0; Global snare_in = 0; Global snare_m = 0; Global caustica_n = 0; Global metallo_n = 0;
Global metallo_ora = 0;  ! già scaldato in questo turno
Global ripeti_tiro = 0;  ! 1 mentre si ritira un dado: i bonus già spesi (Guida, Resistenza, forza magica) restano
Global extra_tiro = 0; Global forza_tiro = 0;
Global mg_cd_ora = 0;    ! CD fissa mentre un oggetto magico lancia un incantesimo
Global car_forza = 0; Global om_reazione = 0; Global t_mosso = 0;

! --- Personaggio ----------------------------------------------------------
Array pc_name -> 32;           ! nome del PG (byte 0 = lunghezza)
Array abil --> 6;              ! punteggi di caratteristica
Array sprof --> 6;             ! competenza nei tiri salvezza (0/1)
Array skprof --> NUM_SKILLS;   ! 0 = nessuna, 1 = competenza, 2 = maestria
Default LIVELLO_INIZIALE 1;   ! l'avventura può far partire l'eroe a un livello più alto (max 6)
Array slot_max --> 4;          ! slot incantesimo massimi per livello (1..3)
Array slot_cur --> 4;          ! slot incantesimo rimasti

Global p_class = 0;    Global p_species = 0;  Global p_bg = 0;
Global p_feat = 0;     Global p_feat2 = 0;    Global p_style = 0;
Global p_level = 1;    Global p_hp = 1;       Global p_maxhp = 1;
Global p_temphp = 0;   Global p_hd = 1;       Global p_cond = 0;
Global p_order = 0;    ! chierico: 1 = Protettore, 2 = Taumaturgo
Global p_dragon = DT_FUOCO;
Global p_inspiration = 0;
Global p_trionfi = 0;
Global p_gold = 15;

! Risorse dei privilegi
Global rage_left = 0;    Global sw_left = 0;      Global surge_left = 0;
Global cd_left = 0;      Global loh_pool = 0;     Global smite_free = 0;
Global arcrec_used = 0;  Global breath_left = 0;  Global adren_left = 0;
Global relentless_used = 0; Global feat_free_spell = 0; Global cannon_free = 0;
Global short_rests = 0;  Global long_rest_done = 0; Global guida_bonus = 0;
Global aid_bonus = 0;    Global cannon_type = 0;
Global cannon_hp = 0;    Global light_spell = 0; Global sneaking = 0;
Global ds_succ = 0;      Global ds_fail = 0;      Global conc_spell = 0;
Global favore_dmg = 0;
! Sottoclassi (dnd_sottoclassi.h)
Global p_sub = 0;       Global sub_dice = 0;    Global sub_uses = 0;   Global wild_aspect = 0;
Global ward_hp = 0;     Global ward_made = 0;   Global portent1 = 0;   Global portent2 = 0;
Global portent_next = 0; Global vow_tgt = 0;    Global duplicity_t = 0; Global focus_used = 0;
Global expert_div = 0;  Global t_fury = 0;      Global t_psi = 0;      Global t_assassin = 0;
Global dmg_attack = 0;  Global bonus_inc = 0;   Global bonus_inc_once = 0; Global seconda_lama = 0;
Global elisir_ca = 0;   Global elisir_rimasti = 0; Global livelli_in_attesa = 0;
! Ranger, warlock e monaco (dnd_classi.h)
Global preda_tipo = 1;  Global preda_ok = 1;    Global marca_m = 0;    Global marca_free = 0;
Global t_orda = 0;      Global t_colosso = 0;   Global t_terribile = 0; Global t_fatato = 0;
Global bestia_carica = 0; Global spine_c = 0;   Global intr_m = 0;     Global intr_n = 0;
Global suppliche = 0;   Global scaltr_ok = 0;   Global legame_ok = 0;  Global legame_m = 0;
Global t_punocc = 0;    Global risata_m = 0;    Global ki_left = 0;    Global metab_ok = 0;
Global elementi_on = 0; Global raffica_on = 0;  Global t_stordente = 0; Global t_dolore = 0; Global t_spinta = 0;
Global dmg_da = 0; Global dmg_tipo = 0; Global dmg_subito = 0;    ! l'ultimo attacco subito: da chi, tipo e PF persi
! Stato del combattimento
Global in_combat = 0;   Global combat_round = 0; Global cur_turn = 0; Global init_count = 0;
Global t_action = 0;    Global t_bonus = 0;      Global t_reaction = 0; Global t_move = 0;
Global t_attacked = 0;  Global t_sneak = 0;      Global t_savage = 0;   Global t_cleave = 0;
Global t_frenzy = 0;    Global rage_ext = 0;     Global t_cannon = 0;   Global spirit_weapon = 0;
Global conc_target = 0; Global poison_t = 0; Global last_room = 0; Global turns_in_room = 0;   Global upcast_next = 0;  Global mastery_swap = 0;

! --- Riconoscimento dei nomi composti -----------------------------------
! Permette "martello da guerra", "fiala di acqua santa", "statua del santo
! con la lanterna": le parole di collegamento contano solo se seguite da
! un'altra parola del nome dell'oggetto.
[ ParseNoun obj  w n f start;
    if (obj.#name == 0) return -1;
    start = wn;
    for (::) {
        w = NextWord();
        if (w ~= 0 && WordInProperty(w, obj, name)) { n = n + f + 1; f = 0; continue; }
        ! in CHIEDI A KYNES DI LIET il «di» separa la persona dall'argomento
        if (action_to_be == ##Ask or ##AskTo or ##Tell) break;
        if (n > 0 && w == 'di' or 'da' or 'dello' or 'della' or 'dei' or 'degli' or 'con' or 'col'
            or 'il' or 'lo' or 'la' or 'l^' or 'le' or 'gli' or 'sulle' or 'd^') { f++; continue; }
        ! "chiave a martello", "statua del santo", "spada dal manico d'osso"
        if (n > 0 && w == 'a//' or 'ad' or 'al' or 'allo' or 'alla' or 'all^' or 'ai' or 'agli' or 'alle'
            or 'del' or 'delle' or 'dell^' or 'dal' or 'dallo' or 'dalla' or 'dall^' or 'dalle') { f++; continue; }
        break;
    }
    if (n < 2) { wn = start; return -1; }
    wn = start + n;
    return n;
];

! --- Utilità per il testo ---------------------------------------------
[ PrintAbilName a;
    switch (a) {
      FOR: print "Forza";        DES: print "Destrezza";  COS: print "Costituzione";
      INT: print "Intelligenza"; SAG: print "Saggezza";   CAR: print "Carisma";
    }
];

[ PrintAbilShort a;
    switch (a) {
      FOR: print "FOR"; DES: print "DES"; COS: print "COS";
      INT: print "INT"; SAG: print "SAG"; CAR: print "CAR";
    }
];

[ PrintSkillName s;
    switch (s) {
      SK_ACROBAZIA: print "Acrobazia";       SK_ADDESTRARE: print "Addestrare Animali";
      SK_ARCANO: print "Arcano";             SK_ATLETICA: print "Atletica";
      SK_FURTIVITA: print "Furtività";       SK_INDAGARE: print "Indagare";
      SK_INGANNO: print "Inganno";           SK_INTIMIDIRE: print "Intimidire";
      SK_INTRATTENERE: print "Intrattenere"; SK_INTUIZIONE: print "Intuizione";
      SK_MEDICINA: print "Medicina";         SK_NATURA: print "Natura";
      SK_PERCEZIONE: print "Percezione";     SK_PERSUASIONE: print "Persuasione";
      SK_RAPIDITA: print "Rapidità di Mano"; SK_RELIGIONE: print "Religione";
      SK_SOPRAVVIVENZA: print "Sopravvivenza"; SK_STORIA: print "Storia";
    }
];

[ PrintClassName c;
    switch (c) {
      CL_BARBARO: print "Barbaro";    CL_CHIERICO: print "Chierico";
      CL_GUERRIERO: print "Guerriero"; CL_LADRO: print "Ladro";
      CL_MAGO: print "Mago";          CL_PALADINO: print "Paladino";
      CL_ARTEFICE: print "Artefice";
      CL_RANGER: print "Ranger"; CL_WARLOCK: print "Warlock"; CL_MONACO: print "Monaco";
    }
];


[ PrintSpeciesName s;
    switch (s) {
      SP_UMANO: print "Umano"; SP_ELFO: print "Elfo"; SP_NANO: print "Nano";
      SP_HALFLING: print "Halfling"; SP_DRAGONIDE: print "Dragonide"; SP_ORCO: print "Orco";
    }
];

[ PrintBgName b;
    switch (b) {
      BG_ACCOLITO: print "Accolito"; BG_CONTADINO: print "Contadino";
      BG_CRIMINALE: print "Criminale"; BG_SAGGIO: print "Saggio"; BG_SOLDATO: print "Soldato";
    }
];

[ PrintFeatName f;
    switch (f) {
      FT_AGGRESSORE: print "Aggressore Selvaggio"; FT_ALLERTA: print "Allerta";
      FT_ROBUSTO: print "Robusto"; FT_INIZ_CHIERICO: print "Iniziato alla Magia (chierico)";
      FT_INIZ_MAGO: print "Iniziato alla Magia (mago)";
      default: print "nessuno";
    }
];

[ PrintStyleName s;
    switch (s) {
      ST_DIFESA: print "Difesa"; ST_DUELLARE: print "Duellare";
      ST_TIRO: print "Tiro"; ST_ARMIGRANDI: print "Combattere con Armi Grandi";
      default: print "nessuno";
    }
];

[ PrintDmgType t;
    switch (t) {
      DT_TAGLIENTE: print "taglienti"; DT_PERFORANTE: print "perforanti";
      DT_CONTUNDENTE: print "contundenti"; DT_FUOCO: print "da fuoco";
      DT_FREDDO: print "da freddo"; DT_RADIANTE: print "radianti";
      DT_NECROTICO: print "necrotici"; DT_FORZA: print "da forza";
      DT_VELENO: print "da veleno"; DT_TUONO: print "da tuono";
      DT_ACIDO: print "da acido"; DT_FULMINE: print "da fulmine";
      DT_PSICHICO: print "psichici";
    }
];

! "1 danno tagliente", "5 danni taglienti"
[ PrintDanni n t;
    print n;
    if (n ~= 1) { print " danni ", (PrintDmgType) t; return; }
    print " danno ";
    switch (t) {
      DT_TAGLIENTE: print "tagliente"; DT_PERFORANTE: print "perforante";
      DT_CONTUNDENTE: print "contundente"; DT_RADIANTE: print "radiante";
      DT_NECROTICO: print "necrotico"; DT_PSICHICO: print "psichico";
      default: print (PrintDmgType) t;
    }
];

[ PrintSigned n; if (n >= 0) print "+"; print n; ];

[ PrintPCName i;
    for (i = 1 : i <= pc_name->0 : i++) print (char) pc_name->i;
];

! --- Dadi ---------------------------------------------------------------
[ Roll n d  i t;
    for (i = 0 : i < n : i++) t = t + random(d);
    return t;
];

! Come Roll, ma con Combattere con Armi Grandi (1 e 2 contano come 3)
[ RollGWF n d  i t r;
    for (i = 0 : i < n : i++) { r = random(d); if (r < 3) r = 3; t = t + r; }
    return t;
];

! Ritira gli 1 con la Fortuna halfling
[ D20Player  r;
    if (portent_next) { r = portent_next; portent_next = 0; print "(Presagio) "; return r; }
    r = random(20);
    if (r == 1 && p_species == SP_HALFLING) {
        print "(Fortuna halfling: ritiri l'1) ";
        r = random(20);
    }
    return r;
];

! adv > 0 vantaggio, < 0 svantaggio, 0 normale. Stampa i dadi.
[ D20PlayerAdv adv  a b;
    if (portent_next) { a = portent_next; portent_next = 0; print "d20 (presagio: ", a, ")"; return a; }
    a = D20Player();
    if (adv == 0) { print "d20 (", a, ")"; return a; }
    b = D20Player();
    if (adv > 0) { print "d20 con vantaggio (", a, ", ", b, ")"; if (b > a) return b; return a; }
    print "d20 con svantaggio (", a, ", ", b, ")"; if (b < a) return b; return a;
];

[ D20Mon adv  a b;
    a = random(20);
    if (adv == 0) return a;
    b = random(20);
    if (adv > 0) { if (b > a) return b; return a; }
    if (b < a) return b; return a;
];

! --- Valori derivati ------------------------------------------------------
[ AbilMod a; return ModPunteggio(Punteggio(a)); ];
[ ModBase a; return ModPunteggio(abil-->a); ];    ! senza contare gli oggetti magici
[ ModPunteggio s;
    if (s >= 10) return (s - 10) / 2;
    return -((11 - s) / 2);
];


[ SaveBonus a  b;
    b = AbilMod(a);
    if (sprof-->a) b = b + ProfBonus();
    b = b + SaveBonusSottoclasse(a) + BonusMagicoTS();
    return b;
];


[ SkillBonus s  b;
    b = AbilMod(sk_abil-->s);
    if (skprof-->s == 1) b = b + ProfBonus();
    if (skprof-->s == 2) b = b + 2*ProfBonus();
    ! Taumaturgo: bonus pari al mod. Saggezza a Arcano e Religione (min +1)
    if (p_order == 2 && (s == SK_ARCANO || s == SK_RELIGIONE)) {
        if (AbilMod(SAG) > 1) b = b + AbilMod(SAG); else b = b + 1;
    }
    ! Viandante fatato: Fascino ultraterreno
    if (p_class == CL_RANGER && p_sub == 4 && p_level >= 3 && sk_abil-->s == CAR) b = b + WisMod1();
    return b + BonusMagicoProve();
];

[ PassivePerception; return 10 + SkillBonus(SK_PERCEZIONE); ];

[ HitDie;
    switch (p_class) {
      CL_BARBARO: return 12;
      CL_GUERRIERO, CL_PALADINO, CL_RANGER: return 10;
      CL_MAGO: return 6;
      default: return 8;
    }
];

[ SpellAbility;
    switch (p_class) {
      CL_CHIERICO, CL_RANGER, CL_MONACO: return SAG;
      CL_MAGO, CL_ARTEFICE, CL_GUERRIERO, CL_LADRO: return INT;
      CL_PALADINO, CL_WARLOCK: return CAR;
    }
    ! Iniziato alla magia: usa la migliore tra INT, SAG, CAR
    if (AbilMod(INT) >= AbilMod(SAG) && AbilMod(INT) >= AbilMod(CAR)) return INT;
    if (AbilMod(SAG) >= AbilMod(CAR)) return SAG;
    return CAR;
];

[ SpellDC; if (mg_cd_ora) return mg_cd_ora; return 8 + ProfBonus() + AbilMod(SpellAbility()) + BonusMagicoCD(); ];
[ SpellAttackBonus  b;
    if (mg_cd_ora) return mg_cd_ora - 8;
    b = ProfBonus() + AbilMod(SpellAbility()) + BonusMagicoInc();
    if (infusioni & IN_FOCUS) b++;    ! Focus arcano migliorato
    return b;
];

[ IsCaster;
    if (p_class == CL_CHIERICO or CL_MAGO or CL_PALADINO or CL_ARTEFICE or CL_RANGER or CL_WARLOCK) rtrue;
    if ((p_class == CL_GUERRIERO or CL_LADRO) && p_sub == 3 && p_level >= 3) rtrue;
    rfalse;
];

! --- Ispirazione eroica e Mente tattica -------------------------------
[ OfferReroll  ;
    if (p_inspiration == 0) rfalse;
    print "^[Hai l'Ispirazione eroica. Vuoi ritirare il dado? (sì/no)] ";
    if (YesOrNo()) { p_inspiration = 0; rtrue; }
    rfalse;
];

! --- Prova di abilità del PG ---------------------------------------------
! Ritorna il totale ottenuto; stampa tutto. adv: vantaggio/svantaggio.
[ CheckRoll s adv  r tot b;
    b = SkillBonus(s);
    if (p_cond & PC_AVVELENATO) adv--;
    if ((p_cond & PC_IRA) && sk_abil-->s == FOR) adv++;
    if (s == SK_ATLETICA && p_class == CL_GUERRIERO && p_level >= 3 && p_sub == 1) adv++;
    if (s == SK_ATLETICA && p_class == CL_PALADINO && p_level >= 3 && p_sub == 2) adv++;
    if (s == SK_FURTIVITA && p_class == CL_CHIERICO && p_level >= 3 && p_sub == 3) adv++;
    if (s == SK_FURTIVITA && Infiltrato()) adv++;    ! Campo di attenuazione
    adv = adv + VantaggioProva(s);
    b = b + BonusOggetti(s);
    if (sk_abil-->s == FOR) b = b + BonusForzaMagica();
    if (adv > 1) adv = 1; if (adv < -1) adv = -1;
    print "[Prova di ", (PrintSkillName) s, ": ";
    r = D20PlayerAdv(adv);
    tot = r + b;
    print " ", (PrintSigned) b;
    if (ripeti_tiro == 0) extra_tiro = 0;
    if (guida_bonus) { extra_tiro = random(4); guida_bonus = 0; }
    if (extra_tiro) { print " +", extra_tiro, " (Guida)"; tot = tot + extra_tiro; }
    print " = ", tot, "]";
    return tot;
];

[ SkillCheck s dc adv lore  tot extra;
    tot = CheckRoll(s, adv);
    if (tot >= dc) { print " Successo!^"; rtrue; }
    print " Fallimento.";
    if (lore) { new_line; rfalse; }
    if (OfferReroll()) { new_line; ripeti_tiro = 1; tot = CheckRoll(s, adv); ripeti_tiro = 0; if (tot >= dc) { print " Successo!^"; rtrue; } print " Fallimento."; }
    if (p_class == CL_GUERRIERO && p_level >= 2 && sw_left > 0) {
        print "^[Mente tattica: spendere un uso di Recuperare energie per aggiungere 1d10? (sì/no)] ";
        if (YesOrNo()) {
            extra = random(10);
            print "Aggiungi ", extra, ": totale ", tot + extra;
            if (tot + extra >= dc) { sw_left--; print ". Successo!^"; rtrue; }
            print ". Ancora un fallimento (l'uso non viene consumato).";
        }
    }
    if (FortunaOscuro(tot, dc)) { print "Successo!^"; rtrue; }
    new_line; rfalse;
];

! --- Tiro salvezza del PG ---------------------------------------------
! kind: 0 normale, DT_VELENO per effetti di veleno
[ SaveRoll a adv kind  r b tot;
    b = SaveBonus(a);
    if ((p_cond & PC_IRA) && a == FOR) adv++;
    if (a == DES && p_class == CL_BARBARO && p_level >= 2 && (p_cond & PC_PRIVOSENSI) == 0) adv++;
    if (a == DES && (p_cond & PC_SCHIVATA)) adv++;
    if (kind == DT_VELENO && p_species == SP_NANO) adv++;
    if (kind == DT_VELENO && veleno_prot) adv++;
    if (a == FOR && (p_cond & PC_INGRANDITO)) adv++;
    if (a == FOR) b = b + BonusForzaMagica();
    if (adv > 1) adv = 1; if (adv < -1) adv = -1;
    print "[Tiro salvezza su ", (PrintAbilName) a, ": ";
    r = D20PlayerAdv(adv);
    tot = r + b;
    print " ", (PrintSigned) b;
    if (p_cond & PC_BENEDETTO) { r = random(4); print " +", r, " (Benedizione)"; tot = tot + r; }
    if (ripeti_tiro == 0) extra_tiro = 0;
    if (conc_spell == sp_resistenza) { extra_tiro = random(4); EndConcentration(1); }
    if (extra_tiro) { print " +", extra_tiro, " (Resistenza)"; tot = tot + extra_tiro; }
    print " = ", tot, "]";
    return tot;
];

[ PlayerSave a dc adv kind  tot;
    if ((p_cond & PC_PRIVOSENSI) && (a == FOR || a == DES)) {
        print "[Tiro salvezza su ", (PrintAbilName) a, ": fallito automaticamente perché sei privo di sensi]^";
        rfalse;
    }
    tot = SaveRoll(a, adv, kind);
    print " contro CD ", dc;
    if (tot >= dc) { print ": riuscito!^"; rtrue; }
    print ": fallito.";
    if (OfferReroll()) { new_line; ripeti_tiro = 1; tot = SaveRoll(a, adv, kind); ripeti_tiro = 0; print " contro CD ", dc; if (tot >= dc) { print ": riuscito!^"; rtrue; } print ": fallito."; }
    if (RitentaTiroSalvezza()) { new_line; ripeti_tiro = 1; tot = SaveRoll(a, adv, kind) + 2; ripeti_tiro = 0; print " +2 = ", tot, " contro CD ", dc; if (tot >= dc) { print ": riuscito!^"; rtrue; } print ": fallito."; }
    if (FortunaOscuro(tot, dc)) { print "Riuscito!^"; rtrue; }
    new_line; rfalse;
];

! --- Classe Armatura -----------------------------------------------------
[ PlayerAC  ac dx arm o;
    dx = AbilMod(DES);
    arm = 0;
    objectloop (o in player) if (o ofclass Armatura && o has worn) arm = o;
    if (arm) {
        ac = arm.ca_base;
        if (arm.ca_dexmax == 0) dx = 0;
        if (arm.ca_dexmax > 0 && dx > arm.ca_dexmax) dx = arm.ca_dexmax;
        ac = ac + dx;
        if (p_style == ST_DIFESA) ac++;
    } else {
        ac = 10 + dx;
        ! armatura arcana dell'Armaiolo senza un'armatura vera sotto: come una corazza (14 + Des max 2)
        if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) {
            if (dx > 2) ac = 16; else ac = 14 + dx;
        }
        if (p_class == CL_BARBARO) ac = 10 + dx + AbilMod(COS);
        if (MonacoLibero()) ac = 10 + dx + AbilMod(SAG);
        if ((p_cond & PC_ARMAGICA) && 13 + dx > ac) ac = 13 + dx;
    }
    if (ScudoImbracciato()) {
        ac = ac + 2;
        if (infusioni & IN_REPULS) ac++;    ! Scudo della repulsione
    }
    ! Difesa migliorata: un'armatura (anche quella arcana dell'Armaiolo) o uno scudo infuso
    o = arm; if (ScudoImbracciato()) o = 1;
    if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) o = 1;
    if ((infusioni & IN_DIFESA) && o) ac++;
    if (p_cond & PC_SCUDO) ac = ac + 5;
    ac = ac + BonusMagicoCA();
    if (elisir_ca) ac++;
    if (p_cond & PC_SCUDOFEDE) ac = ac + 2;
    return ac;
];

! --- Punti ferita --------------------------------------------------------
[ HealPlayer n;
    if (p_hp == 0 && n > 0) {
        p_cond = p_cond & (~PC_PRIVOSENSI) & (~PC_STABILE);
        ds_succ = 0; ds_fail = 0;
        print "Riprendi conoscenza! ";
    }
    p_hp = p_hp + n;
    if (p_hp > p_maxhp) p_hp = p_maxhp;
];

[ PrintHP;
    print "PF ", p_hp, "/", p_maxhp;
    if (p_temphp) print " (+", p_temphp, " temporanei)";
];

! --- Dadi mostrati ---------------------------------------------------------
! I dadi tirati restano in dadi_mem dalla posizione base, per poterli mostrare.
Array dadi_mem --> 64;
[ TiraDadi n d gwf base  i r t;
    for (i = 0 : i < n && base + i < 64 : i++) {
        r = random(d); if (gwf && r < 3) r = 3;
        dadi_mem-->(base + i) = r; t = t + r;
    }
    return t;
];
[ CopiaDadi da a n  i; for (i = 0 : i < n : i++) dadi_mem-->(a + i) = dadi_mem-->(da + i); ];
[ MostraDadi n d base  i;
    print n, "d", d, " (";
    for (i = 0 : i < n && base + i < 64 : i++) { if (i) print "+"; print dadi_mem-->(base + i); }
    print ")";
];
! Tira e stampa "[NdD (a+b) +k = t] ", restituisce il totale. Usata per incantesimi, mostri e trappole.
[ TiraMostra n d k  t;
    t = TiraDadi(n, d, 0, 48);
    print "["; MostraDadi(n, d, 48);
    if (k) print " ", (PrintSigned) k;
    t = t + k;
    if (k || n > 1) print " = ", t;
    print "] ";
    return t;
];
