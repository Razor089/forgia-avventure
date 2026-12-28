! ==========================================================================
!  dnd_mondo.h  -  Kit generico per costruire avventure con il motore D&D:
!                  stanze, porte, trappole, PNG guardinghi, mostri dormienti,
!                  equipaggiamento, tesori, oggetti speciali, vittoria
! ==========================================================================


! ==================================================================
!  STANZE
! ==================================================================
Class Stanza
  with cant_go "Non puoi andare da quella parte.",
       done 0, traguardi 1, livello_su 0,
       testo_superata 0, enigma_passo 0, enigma_risolto 0, enigma_fine 0, enigma_err 0, indizio_fatto 0,
       cleared [; if (self.done == 0) { self.done = 1; StanzaSuperata(self); } ],
  has  light;

! ==================================================================
!  Prova di Furtività all'arrivo in un luogo con nemici o guardinghi
! ==================================================================
[ StealthArmorAdv  o;
    objectloop (o in player) if (o ofclass Armatura && o has worn && (o.ca_tipo == 3 || o == corazza_scaglie)) return -1;
    return 0;
];

[ Watchful o; if (o in location && o.mhp > 0 && (o has ostile || o has guardingo) && o hasnt dormiente) rtrue; rfalse; ];

[ ArrivalStealth  o best tot adv n;
    objectloop (o ofclass Mostro) if (Watchful(o)) { n++; if (o.mpp > best) best = o.mpp; }
    if (n == 0) return;
    if (sneaking == 0 && (p_cond & PC_INVISIBILE) == 0) {
        objectloop (o ofclass Mostro) if (Watchful(o)) give o ~ignaro;
        return;
    }
    adv = StealthArmorAdv();
    print "^Avanzi furtivamente... ";
    tot = CheckRoll(SK_FURTIVITA, adv);
    if (tot >= best) {
        objectloop (o ofclass Mostro) if (Watchful(o)) give o ignaro;
        print " Nessuno si è accorto di te! Puoi attaccare con il vantaggio della sorpresa";
        if (WaryHere()) print ", farti avanti e parlare (INTIMIDISCI, PERSUADI, INGANNA, PAGA)";
        print ", oppure proseguire.^";
    } else {
        objectloop (o ofclass Mostro) if (Watchful(o)) give o ~ignaro;
        print " Un rumore ti tradisce: ti hanno visto!^";
    }
];

! ==================================================================
!  MOSTRI DORMIENTI (si animano se provocati o dopo un po')
! ==================================================================
[ DormantHere  o; objectloop (o ofclass Mostro) if (o in location && o has dormiente && o.mhp > 0) rtrue; rfalse; ];

! surprised = 1: il PG li coglie di sorpresa (restano "ignari")
[ WakeDormant surprised  o;
    objectloop (o ofclass Mostro)
        if (o in location && o has dormiente) {
            give o ~dormiente ostile;
            if (surprised) give o ignaro; else give o ~ignaro;
        }
    if (location provides on_wake) location.on_wake(surprised);
    else if (surprised == 0) print "^Con uno scricchiolio sinistro, ciò che sembrava immobile si anima e ti attacca!^";
];

! ==================================================================
!  CREATURE GUARDINGHE (si può parlare, intimidire, persuadere...)
!  Proprietà dei mostri: soc_saluto, soc_ira, soc_info, soc_fuga,
!  soc_parla, soc_cd_intim, soc_cd_pers, soc_cd_ingan, soc_prezzo
! ==================================================================
[ WaryHere  o; objectloop (o ofclass Mostro) if (o in location && o has guardingo) return o; return 0; ];

[ SocialTarget  o;
    if (noun ofclass Mostro && (noun has guardingo || noun has pacifico)) return noun;
    o = WaryHere(); if (o) return o;
    objectloop (o ofclass Mostro) if (o in location && o has pacifico) return o;
    return 0;
];

[ RevealToWary  o n;
    objectloop (o ofclass Mostro) if (o in location && o has guardingo && o has ignaro) { give o ~ignaro; n++; }
    if (n) print "Esci dall'ombra e ti fai vedere! ";
];

[ SocialResolved;
    if (location ofclass Stanza && location.done == 0) { location.done = 1; StanzaSuperata(location); }
];

! how: 1 = intimiditi (fuggono), 2 = persuasi/pagati, 3 = ingannati
[ WaryPacified m how  o nxt drop;
    if (how == 1) {
        if (m.soc_fuga) { new_line; print (string) m.soc_fuga; new_line; }
        else print "^Si guardano, impallidiscono e se la danno a gambe!^";
        objectloop (o ofclass Mostro)
            if (o in location && o has guardingo) {
                while (child(o)) { nxt = child(o); move nxt to location; drop = 1; }
                give o ~guardingo ~ostile; remove o;
            }
        if (drop) print "(Nella fuga hanno lasciato cadere qualcosa.)^";
    } else {
        if (m.soc_info) { new_line; print (string) m.soc_info; new_line; }
        else print "^Si calmano e ti lasciano passare.^";
        objectloop (o ofclass Mostro)
            if (o in location && o has guardingo) { give o ~guardingo ~ostile ~ignaro pacifico; }
    }
    SocialResolved();
];

[ WaryAngry m;
    if (m.soc_ira) { new_line; print (string) m.soc_ira; new_line; }
    MakeGroupHostile(m);
];

[ SocialTalk m;
    if (m == 0) m = SocialTarget();
    if (m == 0) rfalse;
    if (m has guardingo) {
        RevealToWary();
        print "~Parla in fretta!~ (Prova con INTIMIDISCI, PERSUADI, INGANNA";
        if (m.soc_prezzo) print " o PAGA";
        ".)";
    }
    if (m has pacifico) {
        if (m.soc_parla) { print (string) m.soc_parla; new_line; rtrue; }
        if (m.soc_info) { print (string) m.soc_info; new_line; rtrue; }
        print_ret (The) m, " non ha altro da dirti.";
    }
    rfalse;
];

[ IntimidateSub;
    noun = SocialTarget();
    if (noun == 0) "Con chi?";
    if (in_combat) "Non è il momento delle parole!";
    if (noun has guardingo) {
        RevealToWary();
        print "Ti pianti davanti a loro e li fissi negli occhi. ";
        if (SkillCheck(SK_INTIMIDIRE, noun.soc_cd_intim, (p_cond & PC_IRA) ~= 0 || p_class == CL_BARBARO)) { WaryPacified(noun, 1); rtrue; }
        print "~Ah! Ci vuole ben altro!~^"; WaryAngry(noun); rtrue;
    }
    print_ret (The) noun, " non sembra disposto ad ascoltarti.";
];

[ PersuadeSub;
    noun = SocialTarget();
    if (noun == 0) "Con chi?";
    if (in_combat) "Non è il momento delle parole!";
    if (noun has guardingo) {
        RevealToWary();
        print "Alzi le mani in segno di pace e proponi di parlarne. ";
        if (SkillCheck(SK_PERSUASIONE, noun.soc_cd_pers, 0)) { WaryPacified(noun, 2); rtrue; }
        print "~Bella storia. Ma non ci convinci.~^"; WaryAngry(noun); rtrue;
    }
    print_ret (The) noun, " non sembra disposto ad ascoltarti.";
];

[ DeceiveSub;
    noun = SocialTarget();
    if (noun == 0) "Con chi?";
    if (in_combat) "Non è il momento delle parole!";
    if (noun has guardingo) {
        RevealToWary();
        print "Racconti una storia convincente, con l'aria di chi ha fretta. ";
        if (SkillCheck(SK_INGANNO, noun.soc_cd_ingan, 0)) { WaryPacified(noun, 3); rtrue; }
        print "~Bugiardo!~^"; WaryAngry(noun); rtrue;
    }
    print_ret (The) noun, " non sembra disposto ad ascoltarti.";
];

[ BribeWary  m;
    m = WaryHere();
    if (m == 0) rfalse;
    RevealToWary();
    if (m.soc_prezzo == 0) print_ret (The) m, " non sembra interessat", (genderandnumber) m, " al denaro.";
    if (p_gold < m.soc_prezzo) "~Tutto qui? Non basta!~ (Servono almeno ", m.soc_prezzo, " monete d'oro.)";
    p_gold = p_gold - m.soc_prezzo;
    print "Fai tintinnare ", m.soc_prezzo, " monete d'oro. Gli occhi si illuminano.^";
    WaryPacified(m, 2);
    rtrue;
];

! Chiamato a ogni turno: le creature guardinghe perdono la pazienza
[ WaryTick  m;
    m = WaryHere();
    if (m == 0 || in_combat || m has ignaro) return;
    if (turns_in_room >= 2) WaryAngry(m);
];

[ WaryGreeting  m o;
    m = WaryHere();
    objectloop (o ofclass Mostro) if (o in location && o has guardingo && o.soc_saluto) { m = o; break; }
    if (m == 0 || m has ignaro) return;
    if (m.soc_saluto) { new_line; print (string) m.soc_saluto; new_line; }
    print "(Puoi PARLARE, INTIMIDIRE, PERSUADERE, INGANNARE";
    if (m.soc_prezzo) print ", PAGARE";
    print "... oppure ATTACCARE.)^";
];

! ==================================================================
!  PORTE (tra due stanze, eventualmente chiuse a chiave)
!  found_in A B, lato_a A, dir_a e_to, dir_b w_to, with_key chiave
! ==================================================================
Class Porta
  with lato_a 0, dir_a 0, dir_b 0, cd_scasso 15, cd_sfondare 17,
       door_to [; if (location == self.lato_a) return (self.&found_in)-->1; return self.lato_a; ],
       door_dir [; if (location == self.lato_a) return self.dir_a; return self.dir_b; ],
       description [;
           print (The) self;
           if (self has open) " è aperta.";
           if (self has locked) " è chiusa a chiave.";
           " è chiusa.";
       ],
       before [;
         Attack:
           if (self hasnt locked) { if (self hasnt open) { give self open; "La spalanchi con una spinta."; } "È già aperta."; }
           if (HaLeva()) print "Infili il piede di porco tra la porta e lo stipite e fai leva. ";
           else print "Prendi la rincorsa e ti scagli contro ", (the) self, ". ";
           if (SkillCheck(SK_ATLETICA, self.cd_sfondare, HaLeva())) { give self ~locked open; "Si spalanca con uno schianto!"; }
           print "Rimbalzi indietro con una spalla dolorante. ";
           PlayerTakeDamage(1, DT_CONTUNDENTE); new_line; rtrue;
         Unlock:
           if (self hasnt locked) { if (self hasnt open) { give self open; "Non era chiusa a chiave: la apri."; } "È già aperta."; }
           if (second ~= 0 && second == self.with_key) {
               give self ~locked open;
               print "Infili ", (the) second, " nella serratura: gira con uno scatto. ", (The) self, " si apre.^"; rtrue;
           }
           if (second ofclass PiedeDiPorco) <<Attack self>>;
           if (second == strumenti_scasso) {
               print "Armeggi con i grimaldelli nella serratura... ";
               if (SkillCheck(SK_RAPIDITA, self.cd_scasso, 0)) { give self ~locked open; "Clic! La serratura cede e la porta si apre."; }
               "La serratura resiste. Puoi riprovare.";
           }
           if (second ofclass Chiave) "La chiave non entra nella serratura.";
       ],
  has  scenery door openable lockable female;

! ==================================================================
!  TRAPPOLE (proteggono un'uscita della stanza)
! ==================================================================
Class Trappola
  with name 'trappola' 'piastra' 'lastra' 'meccanismo',
       trap_dir 0, cd_perc 13, cd_disinnesco 13, cd_ts 13, ts_car DES,
       dmg_n 2, dmg_d 4, dmg_t DT_PERFORANTE, cd_veleno 0,
       trovata 0, risolta 0,
       testo_trovata "Ti fermi di colpo: una lastra del pavimento è leggermente sollevata. Una trappola!",
       testo_scatto "Senti un clic sotto i piedi: la trappola scatta!",
       description [;
           if (self.risolta) "La trappola non è più un pericolo.";
           if (self.trovata) {
               if (self provides testo_esame && self.testo_esame ~= 0) { print (string) self.testo_esame, " "; }
               "Un meccanismo nascosto: puoi DISINNESCARLO o provare a SCAVALCARLO proseguendo.";
           }
           print "Esamini con attenzione... ";
           if (SkillCheck(SK_INDAGARE, self.cd_perc, 0)) { self.trovata = 1; new_line; print (string) self.testo_trovata; new_line; rtrue; }
           "Non noti nulla di strano.";
       ],
       before [; Search: <<Examine self>>; ],
  has  scenery concealed female;

[ TrapHere  t; objectloop (t ofclass Trappola) if (t in location && t.risolta == 0) return t; return 0; ];

[ TrapArrival  t;
    objectloop (t ofclass Trappola)
        if (t in location && t.risolta == 0 && t.trovata == 0 && PassivePerception() >= t.cd_perc) {
            t.trovata = 1;
            print "^(Percezione passiva) "; print (string) t.testo_trovata; new_line;
        }
];

! Ritorna true se il PG può proseguire
[ PassTrap t  n;
    if (t.trovata) {
        if (conc_spell == sp_ragno) { t.risolta = 1; print "Cammini lungo la parete e ti lasci la trappola alle spalle.^"; AddTriumph(); rtrue; }
        print "Scavalchi con cautela il meccanismo. ";
        if (SkillCheck(SK_ACROBAZIA, 10, salto_on)) { t.risolta = 1; AddTriumph(); rtrue; }
        print "Perdi l'equilibrio! ";
    }
    print (string) t.testo_scatto; new_line;
    t.risolta = 1;
    if (PlayerSave(t.ts_car, t.cd_ts, 0, 0)) print "Ti scansi appena in tempo.^";
    else if (CadutaMorbida(t) == 0) {
        n = TiraMostra(t.dmg_n, t.dmg_d, 0);
        n = CadutaLenta(t, n);
        PlayerTakeDamage(n, t.dmg_t); new_line;
        if (deadflag) rtrue;
        if (t.cd_veleno && p_hp > 0 && (~~PlayerSave(COS, t.cd_veleno, 0, DT_VELENO))) {
            p_cond = p_cond | PC_AVVELENATO;
            print "Sei AVVELENATO fino al prossimo riposo.^";
        }
    }
    AddTriumph();
    rtrue;
];

[ SearchTrapsSub  t;
    t = TrapHere();
    if (t && t.trovata == 0) <<Examine t>>;
    if (t) "Hai già individuato la trappola.";
    print "Ti guardi attorno con attenzione... ";
    if (SkillCheck(SK_PERCEZIONE, 10, 0, 1)) "Non trovi trappole, qui.";
    "Non noti nulla di sospetto.";
];

[ DisarmSub  t;
    t = TrapHere();
    if (t == 0) "Non vedi trappole da disinnescare.";
    if (t.trovata == 0) "Non hai individuato nessuna trappola. (Prova a CERCARE TRAPPOLE.)";
    print "Cerchi di bloccare il meccanismo. ";
    if (SkillCheck(SK_RAPIDITA, t.cd_disinnesco, -(strumenti_scasso notin player))) {
        t.risolta = 1; print "Il meccanismo si blocca con un clic sommesso. Trappola disinnescata!^";
        AddTriumph(); rtrue;
    }
    "Il meccanismo resiste. Puoi riprovare o passare oltre con cautela.";
];

[ DirObject prop  o;
    objectloop (o in compass) if (o.door_dir == prop) return o;
    return 0;
];

[ TrapJumpSub  t;
    t = TrapHere();
    if (t && t.trap_dir) <<Go (DirObject(t.trap_dir))>>;
    "Non c'è niente da scavalcare.";
];

! ==================================================================
!  TESORI E OGGETTI SPECIALI
! ==================================================================
Class Monete
  with name 'monete' 'moneta' 'oro' 'manciata',
       valore 1,
       description [; "Monete: ", self.valore, " mo."; ],
       before [; Take, Remove: remove self; p_gold = p_gold + self.valore; "Intaschi ", self.valore, " monete d'oro."; ]
  has  female pluralname;

Class AcquaSanta
  with name 'acqua' 'santa' 'fiala' 'fiale' 'santo',
       plural "fiale di acqua santa",
       frantumi "La fiala di acqua santa si infrange e l'acqua si disperde tra le schegge.",
       description "Una fiala di acqua santa. Lanciala contro un non morto (LANCIA ACQUA SANTA CONTRO ...):
           deve superare un TS su Destrezza o subire 2d8 danni radianti.",
       lancio_speciale [ tgt n;
           remove self;
           print "Scagli la fiala di acqua santa contro ", (the) tgt, ". ";
           t_attacked = 1;
           if (tgt hasnt nonmorto) { print "Si infrange innocua: ", (the) tgt, " non è un non morto.^"; return; }
           if (MonsterSave(tgt, DES, 8 + AbilMod(DES) + ProfBonus(), 0)) { print "La schiva!^"; return; }
           n = TiraMostra(2, 8, 0);
           print "L'acqua sfrigola sulla carne morta! ";
           DamageMonster(tgt, n, DT_RADIANTE, 0); new_line;
       ],
  has  female;

Class FuocoAlchimista
  with name 'fuoco' 'alchimista' 'ampolla' 'bomba',
       frantumi "L'ampolla di fuoco dell'alchimista si rompe: il liquido sfrigola e divampa per un istante, poi si spegne.",
       description "Un'ampolla di liquido che prende fuoco a contatto con l'aria. Lanciala contro un nemico:
           se fallisce un TS su Destrezza subisce 1d4 danni da fuoco e continua a bruciare.",
       lancio_speciale [ tgt;
           remove self;
           print "Scagli l'ampolla contro ", (the) tgt, "! ";
           t_attacked = 1;
           if (MonsterSave(tgt, DES, 8 + AbilMod(DES) + ProfBonus(), 0)) { print "Si scansa e l'ampolla si infrange contro il muro.^"; return; }
           tgt.mcond = tgt.mcond | MC_INFIAMMATO;
           print "Prende fuoco! ";
           DamageMonster(tgt, random(4), DT_FUOCO, 0); new_line;
       ];

! Contenitore apribile, eventualmente chiuso a chiave (forziere, cassa...)
Class Forziere
  with cd_scasso 13,
       before [;
         ! Con la chiave giusta in tasca si apre da solo, come le porte
         Open: if (self has locked && self provides with_key && self.with_key ~= 0 && self.with_key in player) {
               give self ~locked; print "(con ", (the) self.with_key, ")^"; rfalse;
           }
         Unlock:
           if (second ofclass PiedeDiPorco && self provides cd_rompere && self.cd_rompere > 0) return RompiOggetto(self);
           if (self hasnt locked) "Non è chiuso a chiave.";
           if (second ~= 0 && second == self.with_key) { give self ~locked open; "Giri la chiave e apri ", (the) self, "."; }
           if (second == strumenti_scasso) {
               print "Armeggi con la serratura... ";
               if (SkillCheck(SK_RAPIDITA, self.cd_scasso, 0)) { give self ~locked open; "Clic! Si apre."; }
               "Non cede. Puoi riprovare.";
           }
         Attack: if (self has locked) "È troppo robusto per forzarlo così. Serve la chiave o gli strumenti da scasso.";
       ],
  has  container openable static;

! ==================================================================
!  PIEDE DI PORCO (PHB 2024: vantaggio alle prove di Forza dove si può fare leva)
! ==================================================================
Class PiedeDiPorco
  with name 'piede' 'porco' 'leva' 'palanchino' 'piedediporco',
       description "Una sbarra di ferro con un'estremità piatta e ricurva. Dove si può fare leva ti dà vantaggio
           alle prove di Forza: FORZA un forziere, SFONDA una porta.";

[ HaLeva  o; objectloop (o in player) if (o ofclass PiedeDiPorco) rtrue; rfalse; ];

! ==================================================================
!  OGGETTI DISTRUTTIBILI
!  ROMPI, SPEZZA, SFONDA, FORZA <oggetto> (o APRI <oggetto> CON IL PIEDE DI PORCO): una prova di Forza
!  (Atletica) contro cd_rompere, con vantaggio se si ha il piede di porco o si è in ira. Un solo tentativo.
!  Se riesce l'oggetto sparisce e il contenuto cade a terra: gli oggetti "importante" restano integri,
!  quelli con "frantumi" (fragili) hanno il 50% di probabilità di rompersi.
!  Con rompi_rumore il fracasso sveglia i dormienti della stanza.
! ==================================================================
Array rottami --> 16;

[ RompiOggetto o  x y n i f;
    if (o provides rompi_tentato && o.rompi_tentato) { print "Ci hai già provato: "; print_ret (the) o, " ha retto e da solo non ce la farai."; }
    if (in_combat && ~~UseAction()) rtrue;
    if (o provides rompi_tentato) o.rompi_tentato = 1;
    if (HaLeva()) print "Infili il piede di porco e fai leva con tutto il peso... ";
    else print "Ti accanisci contro ", (the) o, " con tutta la forza che hai... ";
    if (SkillCheck(SK_ATLETICA, o.cd_rompere, HaLeva())) {
        if (o provides testo_rotto && o.testo_rotto) { print (string) o.testo_rotto; new_line; }
        else print "Con uno schianto, ", (the) o, " va in pezzi!^";
        x = child(o);
        while (x) {
            y = sibling(x);
            f = 0;
            if (x provides frantumi) f = x.frantumi;
            if (x provides importante && x.importante) f = 0;
            if (f && random(2) == 1) {
                if (x.frantumi == 1) { print (The) x; if (x has pluralname) print " vanno"; else print " va"; print " in pezzi.^"; }
                else { print (string) x.frantumi; new_line; }
                remove x;
            } else {
                move x to location;
                if (n < 16) { rottami-->n = x; n++; }
            }
            x = y;
        }
        if (o provides rompi_premio && o.rompi_premio && parent(o.rompi_premio) == 0) {
            move o.rompi_premio to location;
            if (n < 16) { rottami-->n = o.rompi_premio; n++; }
        }
        remove o;
        if (n) {
            print "Tra i rottami trovi ";
            for (i = 0 : i < n : i++) {
                if (i) { if (i == n - 1) print " e "; else print ", "; }
                print (a) rottami-->i;
            }
            print ".^";
        }
    } else {
        print "Non cede: ", (the) o, " ha retto. Da solo non ce la farai.^";
    }
    if (o provides rompi_rumore && o.rompi_rumore && in_combat == 0 && DormantHere()) {
        print "^Il fracasso rimbomba tutto intorno...^";
        WakeDormant(0); StartCombat();
    }
    rtrue;
];

[ AddToInitiative m  i;
    if (init_count >= INIT_MAX) return;
    for (i = init_count : i > cur_turn + 1 : i--) { init_list-->i = init_list-->(i-1); init_vals-->i = init_vals-->(i-1); }
    init_list-->(cur_turn + 1) = m; init_vals-->(cur_turn + 1) = 0;
    init_count++;
];

[ KillQuiet m;
    m.mhp = 0;
    give m ~ostile ~animate morto container open;
    m.mcond = 0;
];

! ==================================================================
!  VITTORIA (il gioco può definire Epilogo per il testo finale)
! ==================================================================
[ Victory;
    Epilogo();
    print "^Il viaggio di "; PrintPCName(); print ", ", (PrintSpeciesName) p_species, " ", (PrintClassName) p_class,
          " di ", p_level, "° livello, si chiude con ", p_trionfi, " traguardi raggiunti e ", p_gold, " monete d'oro.^";
    deadflag = 2;
];

! ==================================================================
!  EQUIPAGGIAMENTO DEL PERSONAGGIO (fuori scena all'inizio)
! ==================================================================
Arma spada_lunga "spada lunga"
  with name 'spada' 'lunga',
       dmg_n 1, dmg_d 8, dmg_t DT_TAGLIENTE, wprops WP_VERSATILE | WP_GUERRA, vers_d 10, mastery MA_PROSC
  has  female;

Arma ascia_bipenne "ascia bipenne"
  with name 'ascia' 'bipenne',
       dmg_n 1, dmg_d 12, dmg_t DT_TAGLIENTE, wprops WP_PESANTE | WP_DUEMANI | WP_GUERRA, mastery MA_DOPPIO
  has  female;

Arma asce_lancio "asce da lancio"
  with name 'asce' 'ascia' 'accetta' 'accette' 'lancio',
       dmg_n 1, dmg_d 6, dmg_t DT_TAGLIENTE, wprops WP_LEGGERA | WP_LANCIO, mastery MA_VESSAZIONE,
       quanti 4, quanti_max 4
  has  female pluralname;

Arma spada_corta "spada corta"
  with name 'spada' 'corta',
       dmg_n 1, dmg_d 6, dmg_t DT_PERFORANTE, wprops WP_ACCURATA | WP_LEGGERA | WP_GUERRA, mastery MA_VESSAZIONE
  has  female;

Arma pugnale "pugnale"
  with name 'pugnale',
       dmg_n 1, dmg_d 4, dmg_t DT_PERFORANTE, wprops WP_ACCURATA | WP_LEGGERA | WP_LANCIO, mastery MA_GRAFFIO,
       quanti 1, quanti_max 1;

Arma arco_corto "arco corto"
  with name 'arco' 'corto',
       dmg_n 1, dmg_d 6, dmg_t DT_PERFORANTE, wprops WP_DISTANZA | WP_DUEMANI, mastery MA_VESSAZIONE;

Arma mazza "mazza"
  with name 'mazza',
       dmg_n 1, dmg_d 6, dmg_t DT_CONTUNDENTE, wprops 0, mastery MA_PROSC
  has  female;

Arma bastone "bastone ferrato"
  with name 'bastone' 'ferrato',
       dmg_n 1, dmg_d 6, dmg_t DT_CONTUNDENTE, wprops WP_VERSATILE, vers_d 8, mastery MA_ROVESC;

Arma balestra "balestra leggera"
  with name 'balestra' 'leggera',
       dmg_n 1, dmg_d 8, dmg_t DT_PERFORANTE, wprops WP_DISTANZA | WP_DUEMANI, mastery MA_LENTEZZA
  has  female;

Arma giavellotti "giavellotti"
  with name 'giavellotti' 'giavellotto',
       dmg_n 1, dmg_d 6, dmg_t DT_PERFORANTE, wprops WP_LANCIO, mastery MA_LENTEZZA,
       quanti 4, quanti_max 4
  has  pluralname;

Arma martello "martello da guerra"
  with name 'martello' 'guerra',
       dmg_n 1, dmg_d 8, dmg_t DT_CONTUNDENTE, wprops WP_VERSATILE | WP_GUERRA, vers_d 10, mastery MA_SPINTA;

Arma scimitarra "scimitarra"
  with name 'scimitarra',
       dmg_n 1, dmg_d 6, dmg_t DT_TAGLIENTE, wprops WP_ACCURATA | WP_LEGGERA | WP_GUERRA, mastery MA_GRAFFIO
  has  female;

Armatura cuoio "armatura di cuoio"
  with name 'armatura' 'cuoio', ca_base 11, ca_dexmax (-1), ca_tipo 1
  has  female;

Armatura giaco_maglia "giaco di maglia"
  with name 'giaco' 'maglia' 'armatura', ca_base 13, ca_dexmax 2, ca_tipo 2;

Armatura corazza_scaglie "corazza di scaglie"
  with name 'corazza' 'scaglie' 'armatura', ca_base 14, ca_dexmax 2, ca_tipo 2
  has  female;

Armatura cotta_maglia "cotta di maglia"
  with name 'cotta' 'maglia' 'armatura', ca_base 16, ca_dexmax 0, ca_tipo 3
  has  female;

Object fiaccola "fiaccola"
  with name 'fiaccola' 'torcia',
       description [; if (self has light) "Una fiaccola accesa, che scoppietta."; "Una fiaccola spenta. (ACCENDI FIACCOLA)"; ],
       after [;
         SwitchOn: give self light; "Accendi la fiaccola: una luce calda e tremolante ti circonda.";
         SwitchOff: give self ~light; "Spegni la fiaccola.";
       ]
  has  female switchable;

Pozione pozione1 "pozione di guarigione"
  with name 'pozione' 'guarigione' 'rossa',
       description "Una fiala di liquido rosso. Ti fa recuperare 2d4+2 punti ferita (berla è un'azione bonus)."
  has  female;

Object simbolo_sacro "simbolo sacro"
  with name 'simbolo' 'sacro',
       description "Il simbolo del tuo dio, consumato dalle preghiere: ti serve per lanciare i tuoi incantesimi.";

Object libro_incantesimi "libro degli incantesimi"
  with name 'libro' 'incantesimi',
       description "Il tuo libro degli incantesimi, fitto di formule e diagrammi. (Scrivi INCANTESIMI.)";

Object strumenti_scasso "strumenti da scasso"
  with name 'strumenti' 'scasso' 'grimaldelli' 'grimaldello',
       description "Grimaldelli, uno specchietto e una lima sottile."
  has  pluralname;

Object strumenti_inventore "strumenti da inventore"
  with name 'strumenti' 'inventore' 'attrezzi',
       description "Pinze, ingranaggi e un focus arcano incastonato in un guanto di rame: il tuo laboratorio portatile."
  has  pluralname;
