! ==========================================================================
!  dnd_sottoclassi.h  -  Livelli dal 1° al 6°, sottoclassi (4 per classe),
!                        incantesimi di 2° e 3° livello aggiunti
!
!  Le meccaniche seguono le regole 2024, riscritte con parole nostre e
!  adattate a un eroe in solitaria: dove un privilegio riguarda gli alleati
!  o capacità che il motore non gestisce, la scheda lo dice esplicitamente.
! ==========================================================================

! --------------------------------------------------------------------------
!  Nomi e descrizioni delle sottoclassi
! --------------------------------------------------------------------------
[ NomeSottoclasse c s;
    switch (c) {
      CL_BARBARO: switch (s) { 1: print "Cammino del Berserker"; 2: print "Cammino del Cuore selvaggio";
                               3: print "Cammino dell'Albero del mondo"; 4: print "Cammino dello Zelota"; }
      CL_CHIERICO: switch (s) { 1: print "Dominio della Vita"; 2: print "Dominio della Luce";
                                3: print "Dominio dell'Inganno"; 4: print "Dominio della Guerra"; }
      CL_GUERRIERO: switch (s) { 1: print "Campione"; 2: print "Maestro di battaglia";
                                 3: print "Cavaliere mistico"; 4: print "Guerriero psionico"; }
      CL_LADRO: switch (s) { 1: print "Furfante"; 2: print "Assassino"; 3: print "Mistificatore arcano"; 4: print "Lama dell'anima"; }
      CL_MAGO: switch (s) { 1: print "Evocatore"; 2: print "Abiuratore"; 3: print "Divinatore"; 4: print "Illusionista"; }
      CL_PALADINO: switch (s) { 1: print "Giuramento di Devozione"; 2: print "Giuramento di Gloria";
                                3: print "Giuramento degli Antichi"; 4: print "Giuramento di Vendetta"; }
      CL_ARTEFICE: switch (s) { 1: print "Artigliere"; 2: print "Alchimista"; 3: print "Armaiolo"; 4: print "Fabbro da battaglia"; }
      CL_RANGER, CL_WARLOCK, CL_MONACO: NomeSottoclasseN(c, s);
    }
];

[ PrintSubclassName; if (p_sub == 0) NomeSottoclasse(p_class, 1); else NomeSottoclasse(p_class, p_sub); ];

[ DescrSottoclasse c s;
    switch (c) {
      CL_BARBARO: switch (s) {
        1: print "Frenesia: in ira, il primo colpo irruento del turno infligge 2d6 danni extra.";
        2: print "Ira della natura: in ira scegli l'orso (resistenza a quasi tutti i danni) o l'aquila (disimpegno e scatto come azione bonus).";
        3: print "Vitalità dell'albero: quando entri in ira ottieni PF temporanei pari al tuo livello; al 6° attiri a te i nemici lontani.";
        4: print "Furia divina: in ira il primo colpo di ogni turno infligge 1d6 + metà livello danni radianti; puoi pregare per curarti (d12).";
      }
      CL_CHIERICO: switch (s) {
        1: print "Le tue cure guariscono di più; PRESERVA VITA. Incantesimi: Aiuto, Benedizione, Ristorare inferiore.";
        2: print "SPLENDORE (luce dell'alba: danni radianti a tutti i nemici vicini) e Bagliore protettivo (svantaggio a un attacco nemico).";
        3: print "Benedizione dell'ingannatore (vantaggio alla Furtività) e DUPLICITÀ (un'illusione ti dà vantaggio agli attacchi).";
        4: print "Sacerdote di guerra (ASSALTO: attacco extra come azione bonus) e Colpo guidato (+10 a un attacco mancato).";
      }
      CL_GUERRIERO: switch (s) {
        1: print "Critico con 19 o 20; Atleta notevole (vantaggio all'iniziativa e ad Atletica).";
        2: print "4 dadi di superiorità (d8): manovre di precisione, sgambetto, minaccia e spinta.";
        3: print "Incantesimi da mago (Scudo, Dardo incantato, Onda tonante) con l'Intelligenza.";
        4: print "4 dadi psionici (d6): Colpo psionico (+danni da forza) e Campo protettivo (riduci i danni subiti).";
      }
      CL_LADRO: switch (s) {
        1: print "Mani veloci e Lavoro al secondo piano.";
        2: print "Assassinare: vantaggio all'iniziativa e nel primo round, con danni extra pari al tuo livello.";
        3: print "Incantesimi da mago (Sonno, Dardo incantato, Unto, Mano magica) con l'Intelligenza.";
        4: print "Lame psichiche: senza armi in mano (RINFODERA) colpisci con una lama psichica (1d6) e con ASSALTO una seconda (1d4).";
      }
      CL_MAGO: switch (s) {
        1: print "Trucchetto potente: i trucchetti che mancano infliggono comunque metà danni.";
        2: print "Interdizione arcana: lanciando un'abiurazione crei uno scudo che assorbe i danni.";
        3: print "Presagio: dopo ogni riposo lungo tiri due d20 e puoi usarli al posto di un tiro (PRESAGIO).";
        4: print "Illusioni migliorate: con ILLUSIONE distrai un nemico e il tuo prossimo attacco ha vantaggio.";
      }
      CL_PALADINO: switch (s) {
        1: print "ARMA SACRA (+Carisma ai tiri per colpire). Incantesimi: Protezione dal bene e dal male, Scudo della fede.";
        2: print "Punizione ispiratrice (PF temporanei dopo una Punizione divina) e Atleta impareggiabile.";
        3: print "COLLERA DELLA NATURA: i nemici vicini restano intrappolati da rampicanti spettrali.";
        4: print "VOTO di inimicizia: vantaggio agli attacchi contro un nemico scelto.";
      }
      CL_ARTEFICE: switch (s) {
        1: print "Cannone occulto (CREA CANNONE, SPARA). Incantesimi: Scudo, Onda tonante.";
        2: print "Elisir sperimentale dopo ogni riposo lungo. Incantesimi: Parola guaritrice, Raggio di infermità.";
        3: print "Armatura arcana anche pesante, a modello Guardiano (guanti tonanti e CAMPO difensivo) o Infiltrato (lanciatore di fulmini). Incantesimi: Dardo incantato, Onda tonante.";
        4: print "Pronto alla battaglia (armi da guerra; Intelligenza con le armi magiche) e il Difensore d'acciaio. Incantesimi: Eroismo, Scudo.";
      }
      CL_RANGER, CL_WARLOCK, CL_MONACO: DescrSottoclasseN(c, s);
    }
];

[ ScegliSottoclasse  i;
    print "^Scegli la tua sottoclasse:^";
    for (i = 1 : i <= 4 : i++) { print i, ") "; NomeSottoclasse(p_class, i); print ": "; DescrSottoclasse(p_class, i); new_line; }
    p_sub = ReadNumber(1, 4);
    print "^Diventi: "; NomeSottoclasse(p_class, p_sub); print ".^";
    if (p_class == CL_BARBARO && p_sub == 2) {
        print "Quale spirito animale ti guida quando sei in ira?^1) Orso - resistenza a tutti i danni tranne quelli psichici^2) Aquila - DISIMPEGNATI e SCATTA come azione bonus^";
        wild_aspect = ReadNumber(1, 2);
    }
    if (p_class == CL_ARTEFICE && p_sub == 1) {
        print "Scegli la forma del Cannone occulto:^1) Lanciafiamme (2d8 fuoco ai nemici vicini)^2) Balista di forza (attacco 2d8 forza)^3) Protettore (PF temporanei)^";
        cannon_type = ReadNumber(1, 3); cannon_free = 1;
        print "Usa CREA CANNONE (azione) e poi SPARA (azione bonus).^";
    }
    if (p_class == CL_ARTEFICE && p_sub == 3) {
        print "Ottieni competenza nelle armature pesanti e negli strumenti da fabbro. Scegli il modello dell'armatura arcana (potrai cambiarlo dopo un riposo con MODELLO):^1) Guardiano - guanti tonanti (1d8 tuono in mischia) e CAMPO difensivo (PF temporanei)^2) Infiltrato - lanciatore di fulmini (1d6 fulmine a distanza, +1d6 una volta per turno), +1,5 metri di velocità, vantaggio alla Furtività^";
        arm_modello = ReadNumber(1, 2);
        print "Senza armi in mano (RINFODERA) combatti con ";
        if (arm_modello == 2) print "il lanciatore di fulmini"; else print "i guanti tonanti";
        print ", usando l'Intelligenza.^";
    }
    RisorseSottoclasse();
    SceltaSottoclasseN();
];

! --------------------------------------------------------------------------
!  Avanzamento
! --------------------------------------------------------------------------
Default TRAG_L2 2;  Default TRAG_L3 4;  Default TRAG_L4 7;
Default TRAG_L5 10; Default TRAG_L6 13;
Constant LIVELLO_MAX = 6;

[ TraguardiPer l;
    switch (l) {
      1: return 0; 2: return TRAG_L2; 3: return TRAG_L3; 4: return TRAG_L4; 5: return TRAG_L5; }
    return TRAG_L6;
];

! Come si sale di livello (l'avventura può definire la costante prima di includere il motore):
!   0 = traguardi: ogni stanza superata, trappola o incontro risolto vale traguardi; si sale alle soglie TRAG_L2..TRAG_L6
!   1 = tappe: si sale solo nei punti scelti dall'autore (SaliDiLivello(), proprietà livello_su)
!   2 = livello fisso: l'eroe resta al LIVELLO_INIZIALE
! In tutti i casi le stanze, i mostri e gli oggetti con livello_su fanno salire di livello (tranne col livello fisso).
Default AVANZAMENTO 0;


[ AddTriumph n;
    if (n == 0) n = 1;
    p_trionfi = p_trionfi + n;
    if (AVANZAMENTO ~= 0) return;
    while (p_level + livelli_in_attesa < LIVELLO_MAX && p_trionfi >= TraguardiPer(p_level + livelli_in_attesa + 1)) {
        if (in_combat) livelli_in_attesa++; else LevelUp();
    }
];

! Fa salire subito di un livello (durante un combattimento, appena finisce)
[ SaliDiLivello;
    if (AVANZAMENTO == 2 || p_level + livelli_in_attesa >= LIVELLO_MAX) rfalse;
    if (in_combat) { livelli_in_attesa++; rtrue; }
    LevelUp();
    if (p_trionfi < TraguardiPer(p_level)) p_trionfi = TraguardiPer(p_level);
    rtrue;
];

[ StanzaSuperata st;
    if (st.testo_superata) { new_line; print (string) st.testo_superata; new_line; }
    if (st.traguardi) AddTriumph(st.traguardi);
    if (st.livello_su == 2) { st.livello_su = 0; SaliDiLivello(); }
];

[ StatoAvanzamento;
    if (AVANZAMENTO == 2) { print "Livello fisso per questa avventura."; return; }
    if (AVANZAMENTO == 1) { print "Sali di livello nei momenti chiave dell'avventura."; return; }
    print "Traguardi raggiunti: ", p_trionfi;
    if (p_level < LIVELLO_MAX) print " (", p_level + 1, "° livello a ", TraguardiPer(p_level + 1), ").";
    else print " (livello massimo).";
];

[ ProfBonus; if (p_level >= 5) return 3; return 2; ];

[ RageMax; if (p_level >= 6) return 4; if (p_level >= 3) return 3; return 2; ];
[ CDMax;
    if (p_class == CL_CHIERICO) { if (p_level >= 6) return 3; if (p_level >= 2) return 2; }
    if (p_class == CL_PALADINO && p_level >= 3) return 2;
    return 0;
];
[ SneakDice; return (p_level + 1) / 2; ];
[ AttacchiExtra;
    if (p_level < 5) return 0;
    if (p_class == CL_BARBARO or CL_GUERRIERO or CL_PALADINO or CL_RANGER or CL_MONACO) return 1;
    if (Supplica(SU_ASSETATA)) { if (ArmaPatto(arma_impugnata)) return 1; }
    if (p_class == CL_ARTEFICE && p_sub == 3 or 4) return 1;
    return 0;
];
[ WisMod1  m; m = AbilMod(SAG); if (m < 1) m = 1; return m; ];
[ IntMod1  m; m = AbilMod(INT); if (m < 1) m = 1; return m; ];

[ LevelUp  h i;
    p_level++;
    h = HPPerLevel();
    p_maxhp = p_maxhp + h; p_hp = p_hp + h; p_hd++;
    print "^^****************************************^";
    print "*  SALI AL ", p_level, "° LIVELLO!  (+", h, " PF massimi) *^";
    print "****************************************^";
    switch (p_level) {
      2: Livello2();
      3: Livello3();
      4: Livello4();
      5: Livello5();
      6: Livello6();
    }
    LivelloClassi(p_level);
    SetSlots();
    for (i = 1 : i <= 3 : i++) slot_cur-->i = slot_max-->i;
    LearnSpells();
    if (p_class == CL_PALADINO) loh_pool = 5 * p_level;
    if (rage_left < RageMax() && p_class == CL_BARBARO && p_level == 3 or 6) rage_left++;
    if (cd_left < CDMax()) cd_left = CDMax();
    print "(Scrivi SCHEDA per vedere il personaggio aggiornato.)^";
];

[ Livello2;
    switch (p_class) {
      CL_BARBARO: print "Ottieni Attacco irruento (scrivi IRRUENTO prima di attaccare) e Percezione del pericolo (vantaggio ai TS su Destrezza).^";
      CL_CHIERICO: cd_left = 2; print "Ottieni Incanalare divinità (2 usi): SCINTILLA DIVINA (cura o danni) e SCACCIA NON MORTI.^";
      CL_GUERRIERO: surge_left = 1; print "Ottieni Azione impetuosa (AZIONE IMPETUOSA: un'azione extra una volta per riposo) e Mente tattica (puoi spendere Recuperare energie per ritentare una prova fallita).^";
      CL_LADRO: print "Ottieni Azione scaltra: NASCONDITI, DISIMPEGNATI e SCATTA come azione bonus.^";
      CL_MAGO:
        print "Diventi uno Studioso: ottieni Maestria in ";
        if (skprof-->SK_ARCANO) { skprof-->SK_ARCANO = 2; print "Arcano"; }
        else if (skprof-->SK_STORIA) { skprof-->SK_STORIA = 2; print "Storia"; }
        else { skprof-->SK_INDAGARE = 2; print "Indagare"; }
        print ".^";
      CL_PALADINO:
        smite_free = 1;
        print "Ottieni Punizione del paladino (una Punizione divina gratuita per riposo lungo) e uno stile di combattimento:^1) Difesa (+1 CA)^2) Duellare (+2 danni con arma a una mano)^3) Combattere con Armi Grandi^";
        switch (ReadNumber(1, 3)) { 1: p_style = ST_DIFESA; 2: p_style = ST_DUELLARE; 3: p_style = ST_ARMIGRANDI; }
      CL_ARTEFICE:
        print "Ottieni Infondere negli oggetti: rendi magici due oggetti con le tue infusioni. Potrai cambiarle alla fine di ogni riposo lungo (INFONDI).^";
        ScegliInfusioni();
    }
];

[ Livello3;
    switch (p_class) {
      CL_BARBARO: print "Ottieni una terza ira. Conoscenza primordiale: ottieni una competenza in più.^"; AutoSkill();
      CL_CHIERICO: print "Impari incantesimi di 2° livello: Arma spirituale, Aiuto, Blocca persone, Ristorare inferiore.^";
      CL_LADRO: print "L'Attacco furtivo sale a 2d6. Ottieni Mira stabile (MIRA: vantaggio al prossimo attacco).^";
      CL_MAGO: print "Impari Raggio rovente, Blocca persone e Passo velato.^";
      CL_PALADINO: cd_left = 2; print "Ottieni Incanalare divinità (2 usi) con SENSO DIVINO.^";
    }
    ScegliSottoclasse();
    switch (p_class) {
      CL_GUERRIERO: if (p_sub == 3) print "Impari Dardo di fuoco, Raggio di gelo, Scudo, Dardo incantato e Onda tonante (slot da Cavaliere mistico).^";
      CL_LADRO: if (p_sub == 3) print "Impari Mano magica, Raggio di gelo, Sonno, Dardo incantato e Unto (slot da Mistificatore arcano).^";
      CL_MAGO: if (p_sub == 2) print "Il tuo scudo arcano si forma la prima volta che lanci Scudo, Armatura magica o Protezione dal bene e dal male dopo un riposo lungo.^";
               if (p_sub == 3) { print "I tuoi presagi: ", portent1, " e ", portent2, ". (PRESAGIO per usarli.)^"; }
      CL_ARTEFICE: if (p_sub == 2) print "Prepari il tuo primo elisir sperimentale: lo trovi nell'inventario.^";
    }
];

! Aumento dei punteggi di caratteristica: +2 alla caratteristica principale (massimo 20), il resto a Costituzione
[ AumentoCaratteristiche  a cmod1 i;
    a = PrimaryAbil(p_class);
    cmod1 = ModBase(COS);
    for (i = 0 : i < 2 : i++) {
        if (abil-->a < 20) { abil-->a = abil-->a + 1; continue; }
        if (abil-->COS < 20) abil-->COS = abil-->COS + 1;
    }
    print "Aumento dei punteggi di caratteristica: ", (PrintAbilName) a, " ", abil-->a;
    if (a ~= COS) print ", Costituzione ", abil-->COS;
    print ".^";
    if (ModBase(COS) > cmod1) {
        i = (ModBase(COS) - cmod1) * p_level;
        p_maxhp = p_maxhp + i; p_hp = p_hp + i;
        print "La Costituzione più alta ti dà ", i, " PF massimi in più.^";
    }
];

[ Livello4;
    AumentoCaratteristiche();
    switch (p_class) {
      CL_GUERRIERO: sw_left++; print "Recuperare energie ora ha 3 usi.^";
      CL_MAGO, CL_CHIERICO: print "Ottieni un altro slot di 2° livello.^";
    }
    if ((p_class == CL_GUERRIERO or CL_LADRO) && p_sub == 3) print "Ottieni un terzo slot incantesimo di 1° livello.^";
];

[ Livello5;
    print "Il tuo bonus di competenza sale a +3.^";
    switch (p_class) {
      CL_BARBARO: print "Ottieni Attacco extra (due attacchi con l'azione Attacco) e Movimento veloce.^";
      CL_GUERRIERO: print "Ottieni Attacco extra (due attacchi con l'azione Attacco) e Spostamento tattico.^";
      CL_PALADINO: print "Ottieni Attacco extra e incantesimi di 2° livello: Aiuto, Ristorare inferiore, Arma magica.^";
      CL_LADRO: print "L'Attacco furtivo sale a 3d6. Ottieni Schivata prodigiosa: quando un attacco ti colpisce puoi usare la reazione per dimezzare i danni.^";
      CL_CHIERICO: print "Ottieni Distruggere non morti (Scacciare non morti infligge anche danni radianti) e incantesimi di 3° livello: Spiriti guardiani.^";
      CL_MAGO: print "Impari incantesimi di 3° livello: Palla di fuoco e Fulmine.^";
      CL_ARTEFICE:
        print "Ottieni slot di 2° livello e impari gli incantesimi di 2° livello della tua lista: Ragnatela, Invisibilità, Riscaldare il metallo, Levitazione e molti altri (INCANTESIMI).^";
        switch (p_sub) {
          1: print "Arma da fuoco arcana: i tuoi incantesimi infliggono 1d8 danni extra a un bersaglio. Impari Frantumare e Raggio rovente.^";
          2: print "Sapiente alchimista: aggiungi l'Intelligenza ai danni da fuoco, acido e veleno e alle cure dei tuoi incantesimi. Ora prepari due elisir. Impari Freccia acida di Melf e Sfera infuocata.^";
          3: print "Ottieni Attacco extra. Impari Frantumare e Immagine speculare.^";
          4: print "Ottieni Attacco extra. Impari Punizione marchiante.^";
        }
    }
    if (p_class == CL_MAGO or CL_CHIERICO or CL_ARTEFICE or CL_WARLOCK) print "I tuoi trucchetti ora tirano due dadi di danno.^";
];

[ Livello6  i n;
    switch (p_class) {
      CL_BARBARO:
        print "Ottieni una quarta ira.^";
        switch (p_sub) {
          1: print "Ira irrefrenabile: in ira non puoi essere spaventato né affascinato.^";
          2: print "Aspetto della natura: ti muovi tra rovi e rocce senza rallentare (solo descrittivo).^";
          3: print "Rami dell'albero: all'inizio del tuo turno, in ira, con la reazione attiri a te un nemico lontano.^";
          4: print "Concentrazione fanatica: una volta per ira ritiri un tiro salvezza fallito con +2.^";
        }
      CL_GUERRIERO: print "Ottieni un altro "; AumentoCaratteristiche();
      CL_LADRO:
        print "Maestria: raddoppi il bonus di competenza in altre due abilità: ";
        for (i = 0 : i < NUM_SKILLS && n < 2 : i++)
            if (skprof-->i == 1) { skprof-->i = 2; if (n) print ", "; print (PrintSkillName) i; n++; }
        print ".^";
      CL_CHIERICO:
        print "Incanalare divinità sale a 3 usi.^";
        switch (p_sub) {
          1: print "Guaritore benedetto: le tue cure guariscono ancora di più.^";
          2: print "Bagliore migliorato: Bagliore protettivo si ricarica anche con un riposo breve e ti dà PF temporanei.^";
          3: print "Scambio dell'ingannatore: quando crei il duplicato puoi scambiarti di posto con lui e allontanarti dai nemici senza attacchi di opportunità.^";
          4: print "Benedizione del dio della guerra: puoi lanciare Scudo della fede o Arma spirituale spendendo Incanalare divinità invece di uno slot, e senza concentrazione.^";
        }
      CL_MAGO:
        switch (p_sub) {
          1: print "Evocazione potenziata: le tue evocazioni aggiungono l'Intelligenza ai danni (adattamento: Plasmare incantesimi protegge solo gli alleati).^";
          2: print "Interdizione proiettata: il tuo scudo arcano si ricarica di più a ogni abiurazione.^";
          3: print "Divinazione esperta: quando lanci un incantesimo di 2° livello o superiore recuperi uno slot di 1° livello (una volta per riposo lungo).^";
          4: print "Creature fantasmatiche: ILLUSIONE infligge anche 1d8 + Intelligenza danni psichici.^";
        }
      CL_PALADINO: print "Ottieni Aura di protezione: aggiungi il tuo modificatore di Carisma a tutti i tiri salvezza.^";
      CL_ARTEFICE:
        print "Ottieni Maestria negli strumenti (solo descrittivo) e puoi infondere un terzo oggetto: scegli la nuova infusione.^";
        NuovaInfusione();
    }
];

! --------------------------------------------------------------------------
!  Risorse (dopo un riposo lungo, e in parte dopo uno breve)
! --------------------------------------------------------------------------
[ RisorseSottoclasse;
    sub_dice = 0; sub_uses = 0; focus_used = 0; expert_div = 0;
    switch (p_class) {
      CL_GUERRIERO: if (p_sub == 2 or 4) sub_dice = 4;
      CL_BARBARO: if (p_sub == 4) sub_dice = 4;
      CL_CHIERICO: if (p_sub == 2 or 4) sub_uses = WisMod1();
      CL_MAGO:
        ward_hp = 0; ward_made = 0;
        if (p_sub == 3) { portent1 = random(20); portent2 = random(20); }
        if (p_sub == 4) sub_uses = IntMod1();
      CL_ARTEFICE:
        if (p_sub == 3) sub_uses = ProfBonus();
        if (p_sub == 2) PreparaElisir();
    }
    RisorseClassi();
];

! Artefice: cariche delle infusioni (1d4 all'alba, fino a 4), anello e permesso di cambiare infusioni e modello
[ RiposoLungoArtefice;
    if (p_class ~= CL_ARTEFICE) return;
    if (infusioni & IN_MENTE) { car_mente = car_mente + random(4); if (car_mente > 4) car_mente = 4; }
    if (infusioni & IN_REPULS) { car_repuls = car_repuls + random(4); if (car_repuls > 4) car_repuls = 4; }
    if (infusioni & IN_SPLEND) { car_splend = car_splend + random(4); if (car_splend > 4) car_splend = 4; }
    if (infusioni & IN_FORZA) { car_forza = car_forza + random(6); if (car_forza > 6) car_forza = 6; }
    RicaricaReplicati();
    anello_usato = 0;
    if (p_level >= 2) infondi_ok = 1;
    if (p_sub == 3) cambio_modello = 1;
];

[ RecuperoBreveSottoclasse;
    RiposoBreveClassi();
    if (p_class == CL_ARTEFICE && p_sub == 3) cambio_modello = 1;
    if (p_class == CL_GUERRIERO && p_sub == 2 && sub_dice < 4) { sub_dice = 4; print "Recuperi i dadi di superiorità. "; }
    if (p_class == CL_GUERRIERO && p_sub == 4 && sub_dice < 4) { sub_dice++; print "Recuperi un dado psionico. "; }
    if (p_class == CL_CHIERICO && p_sub == 4) sub_uses = WisMod1();
    if (p_class == CL_CHIERICO && p_sub == 2 && p_level >= 6) sub_uses = WisMod1();
];

[ FullRestore  i;
    p_hp = p_maxhp; p_hd = p_level; p_temphp = 0;
    for (i = 1 : i <= 3 : i++) slot_cur-->i = slot_max-->i;
    rage_left = RageMax();
    sw_left = 2; if (p_level >= 4) sw_left = 3;
    if (p_level >= 2) surge_left = 1;
    cd_left = CDMax();
    loh_pool = 5 * p_level;
    if (p_class == CL_PALADINO && p_level >= 2) smite_free = 1;
    arcrec_used = 0;
    breath_left = ProfBonus(); adren_left = ProfBonus();
    relentless_used = 0;
    if (feat_spell) feat_free_spell = 1;
    if (p_class == CL_ARTEFICE && p_level >= 3 && p_sub == 1) cannon_free = 1;
    RicaricaMagici();
    short_rests = 2;
    if (p_species == SP_UMANO) p_inspiration = 1;
    p_cond = p_cond & (~PC_AVVELENATO);
    if (p_level >= 3) RisorseSottoclasse();
    RiposoLungoArtefice(); RiposoLungoClassi();
];

! --------------------------------------------------------------------------
!  Slot e incantesimi conosciuti
! --------------------------------------------------------------------------
[ SetSlots  l;
    slot_max-->1 = 0; slot_max-->2 = 0; slot_max-->3 = 0;
    l = p_level;
    switch (p_class) {
      CL_MAGO, CL_CHIERICO:
        switch (l) {
          1: slot_max-->1 = 2;
          2: slot_max-->1 = 3;
          3: slot_max-->1 = 4; slot_max-->2 = 2;
          4: slot_max-->1 = 4; slot_max-->2 = 3;
          5: slot_max-->1 = 4; slot_max-->2 = 3; slot_max-->3 = 2;
          default: slot_max-->1 = 4; slot_max-->2 = 3; slot_max-->3 = 3;
        }
      CL_PALADINO, CL_ARTEFICE:
        switch (l) {
          1, 2: slot_max-->1 = 2;
          3, 4: slot_max-->1 = 3;
          default: slot_max-->1 = 4; slot_max-->2 = 2;
        }
      CL_GUERRIERO, CL_LADRO:
        if (p_sub == 3) { if (l == 3) slot_max-->1 = 2; if (l >= 4) slot_max-->1 = 3; }
    }
    SlotClassi(l);
];

[ LearnSpells;
    switch (p_class) {
      CL_MAGO:
        give sp_dardofuoco conosciuto; give sp_raggiogelo conosciuto; give sp_manomagica conosciuto;
        give sp_dardoinc conosciuto; give sp_scudo conosciuto; give sp_sonno conosciuto;
        give sp_manibruc conosciuto; give sp_armagica conosciuto; give sp_ondaton conosciuto;
        give sp_unto conosciuto;
        if (p_level >= 3) { give sp_raggiorov conosciuto; give sp_blocca conosciuto; give sp_passo conosciuto; }
        if (p_level >= 5) { give sp_palla conosciuto; give sp_fulmine conosciuto; }
        if (p_sub == 2) give sp_protmale conosciuto;
      CL_CHIERICO:
        give sp_fiammasacra conosciuto; give sp_guida conosciuto; give sp_luce conosciuto;
        give sp_curaferite conosciuto; give sp_parola conosciuto; give sp_dardotrac conosciuto;
        give sp_benedizione conosciuto; give sp_scudofede conosciuto;
        if (p_level >= 3) { give sp_armaspirit conosciuto; give sp_blocca conosciuto;
                            give sp_aiuto conosciuto; give sp_ristorare conosciuto; }
        if (p_level >= 5) give sp_spiriti conosciuto;
        if (p_sub == 2) { give sp_manibruc conosciuto; if (p_level >= 3) give sp_raggiorov conosciuto; if (p_level >= 5) give sp_palla conosciuto; }
        if (p_sub == 4) give sp_armamagica conosciuto;
      CL_PALADINO:
        give sp_curaferite conosciuto; give sp_benedizione conosciuto; give sp_favore conosciuto;
        give sp_punizione conosciuto; give sp_scudofede conosciuto;
        if (p_level >= 3 && p_sub == 1) give sp_protmale conosciuto;
        if (p_sub == 2) give sp_dardotrac conosciuto;
        if (p_sub == 4) give sp_blocca conosciuto;
        if (p_level >= 5) {
            give sp_aiuto conosciuto; give sp_ristorare conosciuto; give sp_armamagica conosciuto;
            if (p_sub == 3 or 4) give sp_passo conosciuto;
        }
      CL_ARTEFICE:
        TrucchettiArtefice();
        give sp_curaferite conosciuto; give sp_falsavita conosciuto; give sp_unto conosciuto;
        give sp_assorbi conosciuto; give sp_catapulta conosciuto;
        IncantesimiArtefice();
        if (p_level >= 3) switch (p_sub) {
            1: give sp_scudo conosciuto; give sp_ondaton conosciuto;
            2: give sp_parola conosciuto; give sp_infermita conosciuto;
            3: give sp_dardoinc conosciuto; give sp_ondaton conosciuto;
            4: give sp_scudo conosciuto; give sp_eroismo conosciuto;
        }
        if (p_level >= 5) {
            give sp_aiuto conosciuto; give sp_ristorare conosciuto; give sp_armamagica conosciuto; give sp_sfocatura conosciuto;
            switch (p_sub) {
              1: give sp_raggiorov conosciuto; give sp_frantumare conosciuto;
              2: give sp_freccia conosciuto; give sp_sfera conosciuto;
              3: give sp_immagini conosciuto; give sp_frantumare conosciuto;
              4: give sp_marchiante conosciuto;
            }
        }
      CL_GUERRIERO:
        if (p_sub == 3) {
            give sp_dardofuoco conosciuto; give sp_raggiogelo conosciuto;
            give sp_scudo conosciuto; give sp_dardoinc conosciuto; give sp_ondaton conosciuto;
            if (p_level >= 4) give sp_manibruc conosciuto;
        }
      CL_LADRO:
        if (p_sub == 3) {
            give sp_manomagica conosciuto; give sp_raggiogelo conosciuto;
            give sp_sonno conosciuto; give sp_dardoinc conosciuto; give sp_unto conosciuto;
            if (p_level >= 4) give sp_armagica conosciuto;
        }
    }
    ImparaClassi();
    if (p_feat == FT_INIZ_CHIERICO || p_feat2 == FT_INIZ_CHIERICO) {
        give sp_fiammasacra conosciuto; give sp_guida conosciuto; give sp_curaferite conosciuto;
        if (feat_spell == 0) feat_spell = sp_curaferite;
    }
    if (p_feat == FT_INIZ_MAGO || p_feat2 == FT_INIZ_MAGO) {
        give sp_dardofuoco conosciuto; give sp_manomagica conosciuto; give sp_dardoinc conosciuto;
        if (feat_spell == 0) feat_spell = sp_dardoinc;
    }
];


! --------------------------------------------------------------------------
!  Agganci usati dal combattimento
! --------------------------------------------------------------------------
[ CritRange; if (p_class == CL_GUERRIERO && p_level >= 3 && p_sub == 1) return 19; return 20; ];

[ VantaggioIniziativa;
    if (p_class == CL_GUERRIERO && p_level >= 3 && p_sub == 1) rtrue;
    if (p_class == CL_LADRO && p_level >= 3 && p_sub == 2) rtrue;
    rfalse;
];

! Vantaggio dato dalla sottoclasse a un attacco contro tgt
[ AdvSottoclasse tgt;
    if (vow_tgt && vow_tgt == tgt) return 1;
    if (duplicity_t) return 1;
    if (p_class == CL_LADRO && p_sub == 2 && p_level >= 3 && combat_round <= 1) return 1;
    return 0;
];

! Arma naturale (nessuna arma impugnata): lame psichiche, guanti tonanti
[ ArmaNaturaleD;
    if (p_class == CL_LADRO && p_sub == 4 && p_level >= 3) return 6;
    if (Infiltrato()) return 6;
    if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) return 8;
    if (MonacoLibero()) return DadoMarziale();
    if (Artigli()) return 6;
    return 0;
];
[ TipoArmaNaturale;
    if (p_class == CL_LADRO && p_sub == 4 && p_level >= 3) return DT_PSICHICO;
    if (Infiltrato()) return DT_FULMINE;
    if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) return DT_TUONO;
    if (elementi_on && p_class == CL_MONACO) return elementi_on;
    if (p_class == CL_MONACO && p_level >= 6) return DT_FORZA;    ! Colpi potenziati
    if (Artigli()) return DT_TAGLIENTE;
    return DT_CONTUNDENTE;
];
[ NomeArmaNaturale;
    if (p_class == CL_LADRO && p_sub == 4 && p_level >= 3) { print " con una lama psichica"; rtrue; }
    if (Infiltrato()) { print " con il lanciatore di fulmini"; rtrue; }
    if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) { print " con i guanti tonanti"; rtrue; }
    if (Artigli()) { print " con gli artigli"; rtrue; }
    print " a mani nude";
];

! Un attacco ha mancato di "manca" punti: la sottoclasse può salvarlo. Ritorna il bonus aggiunto.
[ BonusMancato manca  b;
    if (p_class == CL_GUERRIERO && p_sub == 2 && sub_dice > 0 && manca <= 8) {
        print "^[Mancato di ", manca, ". Usi un dado di superiorità per un Attacco di precisione (+1d8)? (sì/no)] ";
        if (YesOrNo()) { sub_dice--; b = random(8); print "(Attacco di precisione: +", b, ")"; return b; }
    }
    if (p_class == CL_CHIERICO && p_sub == 4 && cd_left > 0 && manca <= 10) {
        print "^[Mancato di ", manca, ". Usi Incanalare divinità per un Colpo guidato (+10)? (sì/no)] ";
        if (YesOrNo()) { cd_left--; print "(Colpo guidato: +10)"; return 10; }
    }
    return 0;
];

Global t_manovra = 0; Global v_manovra = 0; Global v_psi = 0;
! Scelte della sottoclasse dopo un colpo, prima di mostrare i danni
[ PromptiDanniSub tgt crit base;
    t_manovra = 0; v_manovra = 0; v_psi = 0;
    ! Guerriero psionico: Colpo psionico
    if (p_class == CL_GUERRIERO && p_sub == 4 && sub_dice > 0 && t_psi == 0 && tgt.mhp > base) {
        print "[Usi un dado psionico per un Colpo psionico (+1d6 + Intelligenza danni da forza)? (sì/no)] ";
        if (YesOrNo()) { sub_dice--; t_psi = 1; v_psi = TiraDadi(1 + crit, 6, 0, 24); }
    }
    ! Maestro di battaglia: manovre
    if (p_class == CL_GUERRIERO && p_sub == 2 && sub_dice > 0 && tgt.mhp > base) {
        print "[Manovra con un dado di superiorità? 0) nessuna 1) Sgambetto (prono) 2) Minaccia (svantaggio) 3) Spinta (via di 4,5 m)] ";
        t_manovra = ReadNumber(0, 3);
        if (t_manovra) { sub_dice--; v_manovra = TiraDadi(1 + crit, 8, 0, 28); }
    }
];

! Danni extra della sottoclasse: li stampa come parte del calcolo e restituisce il totale
[ DanniExtraSub tgt crit w melee  n b;
    ! Armaiolo Infiltrato: il lanciatore di fulmini infligge 1d6 in più una volta per turno
    if (w == 0 && Infiltrato() && t_fulmine == 0) {
        t_fulmine = 1; b = TiraDadi(1 + crit, 6, 0, 62); print " + "; MostraDadi(1 + crit, 6, 62); print " fulmine"; n = n + b;
    }
    melee = melee;
    if (w == 0 && Artigli()) { n++; print " +1 (artigli)"; }
    if (p_cond & PC_INGRANDITO) { b = TiraDadi(1 + crit, 4, 0, 56); print " + "; MostraDadi(1 + crit, 4, 56); print " Ingrandire"; n = n + b; }
    ! Zelota: Furia divina
    if (p_class == CL_BARBARO && p_sub == 4 && (p_cond & PC_IRA) && t_fury == 0) {
        t_fury = 1; b = TiraDadi(1 + crit, 6, 0, 24); print " + "; MostraDadi(1 + crit, 6, 24);
        print " +", p_level / 2, " Furia divina"; n = n + b + p_level / 2;
    }
    ! Assassino: danni extra nel primo round
    if (p_class == CL_LADRO && p_sub == 2 && combat_round <= 1 && t_assassin == 0) {
        t_assassin = 1; n = n + p_level; print " +", p_level, " (Assassinare)";
    }
    if (v_psi) {
        b = AbilMod(INT); print " + "; MostraDadi(1 + crit, 6, 24); print " ", (PrintSigned) b, " Colpo psionico";
        b = v_psi + b; if (b < 1) b = 1; n = n + b;
    }
    if (v_manovra) { print " + "; MostraDadi(1 + crit, 8, 28); print " manovra"; n = n + v_manovra; }
    tgt = tgt;
    return n;
];

! Effetti dopo i danni (le manovre)
[ DopoColpoSub tgt;
    if (t_manovra == 0 || tgt.mhp <= 0) { t_manovra = 0; return; }
    switch (t_manovra) {
      1: if (~~MonsterSave(tgt, FOR, 8 + ProfBonus() + AbilMod(FOR), 0)) { tgt.mcond = tgt.mcond | MC_PRONO; print (The) tgt, " cade a terra prono!^"; }
      2: if (~~MonsterSave(tgt, SAG, 8 + ProfBonus() + AbilMod(FOR), 0)) { tgt.mcond = tgt.mcond | MC_PROSC; print (The) tgt, " è spaventato: svantaggio al suo prossimo attacco.^"; }
      3: if (~~MonsterSave(tgt, FOR, 8 + ProfBonus() + AbilMod(FOR), 0)) { tgt.mdist = 15; print (The) tgt, " viene spinto lontano.^"; }
    }
    t_manovra = 0;
];

! Gloria: Punizione ispiratrice dopo una Punizione divina
[ DopoPunizione  n;
    if (p_class == CL_PALADINO && p_sub == 2 && cd_left > 0) {
        print "^[Usi Incanalare divinità per la Punizione ispiratrice (PF temporanei)? (sì/no)] ";
        if (YesOrNo()) {
            cd_left--; n = TiraMostra(2, 8, p_level);
            if (n > p_temphp) p_temphp = n;
            print "La gloria del tuo giuramento ti riempie: ", n, " PF temporanei.^";
        }
    }
];

! Riduzioni dei danni subiti (dopo la resistenza, prima dei PF temporanei)
[ RiduzioneDanniSub n  r;
    if (n <= 0) return n;
    if (ward_hp > 0) {
        r = n; if (r > ward_hp) r = ward_hp;
        ward_hp = ward_hp - r; n = n - r;
        print "(Lo scudo arcano assorbe ", r, " danni; ne restano ", ward_hp, ") ";
        if (n <= 0) return 0;
    }
    if (dmg_attack && t_reaction && p_class == CL_LADRO && p_level >= 5) {
        print "^[Usi la reazione per la Schivata prodigiosa (danni dimezzati)? (sì/no)] ";
        if (YesOrNo()) { t_reaction = 0; n = n / 2; print "Ti scansi all'ultimo: "; }
    }
    if (dmg_attack && t_reaction && p_class == CL_GUERRIERO && p_sub == 4 && sub_dice > 0) {
        print "^[Usi la reazione e un dado psionico per il Campo protettivo (riduci di 1d6 + Intelligenza)? (sì/no)] ";
        if (YesOrNo()) {
            t_reaction = 0; sub_dice--; r = random(6) + AbilMod(INT); if (r < 1) r = 1;
            n = n - r; if (n < 0) n = 0; print "Un campo di forza attutisce il colpo (-", r, "): ";
        }
    }
    return DeviaAttacco(n);
];

! Chierico della Luce: Bagliore protettivo (prima del tiro d'attacco di un nemico)
[ BaglioreProtettivo m  n;
    if (p_class ~= CL_CHIERICO || p_sub ~= 2 || p_level < 3 || sub_uses == 0 || t_reaction == 0) rfalse;
    print "^[", (The) m, " sta per attaccarti. Usi la reazione per il Bagliore protettivo (svantaggio all'attacco)? (sì/no)] ";
    if (YesOrNo() == 0) rfalse;
    sub_uses--; t_reaction = 0;
    print "Un lampo di luce abbaglia ", (the) m, ". ";
    if (p_level >= 6) { n = Roll(2, 6) + AbilMod(SAG); if (n > p_temphp) p_temphp = n; print "(", n, " PF temporanei) "; }
    rtrue;
];

[ ResisteSottoclasse t;
    if (p_class == CL_BARBARO && p_sub == 2 && wild_aspect == 1 && (p_cond & PC_IRA) && t ~= DT_PSICHICO) rtrue;
    return ResisteClassi(t);
];

[ SaveBonusSottoclasse a  b;
    a = 0;
    if (p_class == CL_PALADINO && p_level >= 6) { b = AbilMod(CAR); if (b < 1) b = 1; return b; }
    return 0;
];

! Zelota (6°): Concentrazione fanatica
[ RitentaTiroSalvezza;
    if (p_class == CL_BARBARO && p_sub == 4 && p_level >= 6 && (p_cond & PC_IRA) && focus_used == 0) {
        focus_used = 1; print "^(Concentrazione fanatica: ritiri con +2)"; rtrue;
    }
    rfalse;
];

! Inizio del turno del PG
[ InizioTurnoSub  o best n;
    t_fury = 0; t_psi = 0; t_assassin = 0;
    ! Eroismo
    if (conc_spell == sp_eroismo) {
        n = AbilMod(SpellAbility()); if (n < 1) n = 1;
        if (n > p_temphp) { p_temphp = n; print "^Eroismo: ", n, " PF temporanei."; }
        n = 0;
    }
    if (duplicity_t) { duplicity_t--; if (duplicity_t == 0) print "^L'illusione di DUPLICITÀ svanisce."; }
    ! Spiriti guardiani
    if (conc_spell == sp_spiriti) {
        objectloop (o ofclass Mostro)
            if (o in location && o has ostile && o.mhp > 0 && o.mdist <= 15) {
                if (n == 0) print "^Gli spiriti guardiani turbinano attorno a te. ";
                n++;
                if (MonsterSave(o, SAG, SpellDC(), 0)) DamageMonster(o, TiraMostra(3, 8, 0) / 2, DT_RADIANTE, 0);
                else DamageMonster(o, TiraMostra(3, 8, 0), DT_RADIANTE, 0);
            }
    }
    ! Albero del mondo (6°): Rami dell'albero
    if (p_class == CL_BARBARO && p_sub == 3 && p_level >= 6 && (p_cond & PC_IRA) && t_reaction) {
        objectloop (o ofclass Mostro)
            if (o in location && o has ostile && o.mhp > 0 && o.mdist > 5 && (best == 0 || o.mdist > best.mdist)) best = o;
        if (best) {
            t_reaction = 0;
            print "^Rami spettrali afferrano ", (the) best, " ";
            if (MonsterSave(best, FOR, 8 + ProfBonus() + AbilMod(FOR), 0)) print "ma si libera.";
            else { best.mdist = 5; print "e lo trascinano davanti a te!"; }
        }
    }
];

! Fine del turno del PG: il Difensore d'acciaio attacca
[ FineTurnoSub  o r tot hit dmg;
    if (p_class ~= CL_ARTEFICE || p_sub ~= 4 || p_level < 3) return;
    o = FirstHostile();
    if (o == 0 || o.mhp <= 0) return;
    hit = ProfBonus() + AbilMod(INT);
    r = random(20); tot = r + hit;
    print "^Il Difensore d'acciaio carica ", (the) o, ": d20 (", r, ") ", (PrintSigned) hit, " = ", tot, " contro CA ", o.mac;
    if (r ~= 20 && (r == 1 || tot < o.mac)) { print ": mancato!^"; return; }
    print ": colpito! ";
    dmg = TiraMostra(1 + (r == 20), 8, ProfBonus());
    DamageMonster(o, dmg, DT_FORZA, r == 20);
    new_line;
];

! Ira: effetti della sottoclasse quando inizia
[ InizioIraSub  n;
    if (p_class == CL_BARBARO && p_sub == 3) {
        n = p_level; if (n > p_temphp) p_temphp = n;
        print "La linfa dell'Albero del mondo scorre in te: ", n, " PF temporanei.^";
    }
    if (p_class == CL_BARBARO && p_sub == 2) {
        if (wild_aspect == 1) print "Lo spirito dell'orso ti rende resistente a tutti i danni tranne quelli psichici.^";
        if (wild_aspect == 2) print "Lo spirito dell'aquila ti rende agile: DISIMPEGNATI e SCATTA sono azioni bonus.^";
    }
];
[ AquilaInIra; if (p_class == CL_BARBARO && p_sub == 2 && wild_aspect == 2 && (p_cond & PC_IRA)) rtrue; rfalse; ];

! Incantesimi: bonus ai danni durante il lancio (Evocatore 6°, Arma da fuoco arcana, Sapiente alchimista)
[ PreparaBonusIncantesimo sp;
    bonus_inc = 0; bonus_inc_once = 0;
    if (p_class == CL_MAGO && p_sub == 1 && p_level >= 6 &&
        (sp == sp_dardofuoco or sp_raggiogelo or sp_dardoinc or sp_manibruc or sp_ondaton or sp_raggiorov or sp_palla or sp_fulmine))
        bonus_inc = AbilMod(INT);
    if (p_class == CL_ARTEFICE && p_sub == 1 && p_level >= 5) { bonus_inc = random(8); bonus_inc_once = 1; }
    if (p_class == CL_ARTEFICE && p_sub == 2 && p_level >= 5 &&
        (sp == sp_dardofuoco or sp_manibruc or sp_raggiorov or sp_spruzzo or sp_infermita or sp_freccia or sp_sfera or sp_falo or sp_fiotto or sp_metallo)) bonus_inc = AbilMod(INT);
    BonusIncClassi(sp);
    if (bonus_inc < 0) bonus_inc = 0;
];

! Abiuratore: lo scudo arcano si forma o si ricarica lanciando un'abiurazione
[ AbiurazioneLanciata sp lvl;
    if (p_class ~= CL_MAGO || p_sub ~= 2 || p_level < 3) return;
    if (sp ~= sp_scudo or sp_armagica or sp_protmale) return;
    if (ward_made == 0) {
        ward_made = 1; ward_hp = 2 * p_level + AbilMod(INT);
        print "^Uno scudo arcano scintillante ti avvolge (", ward_hp, " PF).^";
    } else {
        ward_hp = ward_hp + 2 * lvl; if (p_level >= 6) ward_hp = ward_hp + lvl;
        if (ward_hp > 2 * p_level + AbilMod(INT)) ward_hp = 2 * p_level + AbilMod(INT);
        print "^Lo scudo arcano si ricarica (", ward_hp, " PF).^";
    }
];

! Divinatore (6°): Divinazione esperta
[ DopoIncantesimoSub sp lvl;
    AbiurazioneLanciata(sp, lvl); DopoIncantesimoClassi(sp);
    if (p_class == CL_MAGO && p_sub == 3 && p_level >= 6 && lvl >= 2 && expert_div == 0 && slot_cur-->1 < slot_max-->1) {
        expert_div = 1; slot_cur-->1 = slot_cur-->1 + 1;
        print "^(Divinazione esperta: recuperi uno slot di 1° livello.)^";
    }
    bonus_inc = 0; bonus_inc_once = 0;
];

! --------------------------------------------------------------------------
!  Comandi della sottoclasse
! --------------------------------------------------------------------------
[ PresagioSub;
    if (p_class ~= CL_MAGO || p_sub ~= 3 || p_level < 3) "Solo un divinatore conosce il presagio.";
    if (noun == 0 || noun > 2) {
        print "I tuoi presagi: ";
        if (portent1) print portent1; else print "usato";
        print " e ";
        if (portent2) print portent2; else print "usato";
        ". Scrivi PRESAGIO 1 o PRESAGIO 2 per usarne uno al posto del prossimo tiro di d20.";
    }
    if (noun == 1) { if (portent1 == 0) "Hai già usato quel presagio."; portent_next = portent1; portent1 = 0; }
    if (noun == 2) { if (portent2 == 0) "Hai già usato quel presagio."; portent_next = portent2; portent2 = 0; }
    "Il futuro è scritto: il tuo prossimo tiro di d20 sarà ", portent_next, ".";
];

[ VotoSub  tgt;
    if (p_class ~= CL_PALADINO || p_sub ~= 4 || p_level < 3) "Solo chi ha pronunciato il Giuramento di Vendetta può fare un voto di inimicizia.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    tgt = noun; if (tgt == 0 || ~~(tgt ofclass Mostro)) tgt = FirstHostile();
    if (tgt == 0) "Non c'è nessun nemico su cui giurare vendetta.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseBonusAction()) rtrue;
    cd_left--; vow_tgt = tgt;
    print "Punti l'arma verso ", (the) tgt, " e giuri: non avrà scampo. (Vantaggio a tutti i tuoi attacchi contro di lui.)^";
    AfterCombatCommand();
];

[ ColleraSub  o n;
    if (p_class ~= CL_PALADINO || p_sub ~= 3 || p_level < 3) "Solo chi ha pronunciato il Giuramento degli Antichi può invocare la collera della natura.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseAction()) rtrue;
    cd_left--;
    print "Rampicanti spettrali sbucano dal terreno attorno a te!^";
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0 && o.mdist <= 15) {
            n++;
            if (MonsterSave(o, FOR, SpellDC(), 0)) print (The) o, " si libera.^";
            else { o.mcond = o.mcond | MC_PROSC | MC_RALLENTATO; o.vex_t = 3; print (The) o, " resta intrappolato!^"; }
        }
    if (n == 0) print "Ma nessun nemico è abbastanza vicino.^";
    AfterCombatCommand();
];

[ SplendoreSub  o n d;
    if (p_class ~= CL_CHIERICO || p_sub ~= 2 || p_level < 3) "Solo un chierico della Luce può invocare lo splendore dell'alba.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseAction()) rtrue;
    cd_left--;
    print "Sollevi il simbolo sacro e una luce d'alba esplode attorno a te!^";
    objectloop (o ofclass Mostro)
        if (o in location && o has ostile && o.mhp > 0 && o.mdist <= 30) {
            n++; d = TiraMostra(2, 10, p_level);
            if (MonsterSave(o, COS, SpellDC(), 0)) d = d / 2;
            DamageMonster(o, d, DT_RADIANTE, 0); new_line;
        }
    if (n == 0) print "La luce si spegne senza trovare nemici.^";
    AfterCombatCommand();
];

[ DuplicitaSub;
    if (p_class ~= CL_CHIERICO || p_sub ~= 3 || p_level < 3) "Solo un chierico dell'Inganno può creare un duplicato illusorio.";
    if (cd_left == 0) "Hai esaurito gli usi di Incanalare divinità.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseBonusAction()) rtrue;
    cd_left--; duplicity_t = 10;
    print "Un tuo duplicato perfetto compare accanto ai nemici e li distrae: per 10 round i tuoi attacchi hanno vantaggio.^";
    if (p_level >= 6 && AnyEngagedActive()) {
        print "[Ti scambi di posto con il duplicato, lontano dai nemici? (sì/no)] ";
        if (YesOrNo()) { p_cond = p_cond | PC_DISIMPEGNO; MoveAway(30); }
    }
    AfterCombatCommand();
];

[ AssaltoSub  tgt w;
    if (p_class == CL_MONACO) return AssaltoMonaco();
    tgt = noun; if (tgt == 0 || ~~(tgt ofclass Mostro)) tgt = FirstHostile();
    if (p_class == CL_CHIERICO && p_sub == 4 && p_level >= 3) {
        if (sub_uses == 0) "Hai esaurito gli usi di Sacerdote di guerra: devi riposare.";
        if (tgt == 0) "Non c'è nessuno da attaccare.";
        if (~~EnsureCombat()) rtrue;
        if (~~UseBonusAction()) rtrue;
        sub_uses--;
        w = arma_impugnata;
        if (~~(w && (w.wprops & WP_DISTANZA))) { if (~~MoveToTarget(tgt)) rtrue; }
        print "(Sacerdote di guerra) ";
        PlayerWeaponAttack(tgt, w, 0);
        AfterCombatCommand(); rtrue;
    }
    if (p_class == CL_LADRO && p_sub == 4 && p_level >= 3) {
        if (arma_impugnata) "La seconda lama psichica si forma solo se combatti senza armi in mano: scrivi prima RINFODERA.";
        if (tgt == 0) "Non c'è nessuno da colpire.";
        if (~~EnsureCombat()) rtrue;
        if (t_attacked == 0) "Prima devi attaccare con la tua lama psichica in questo turno.";
        if (~~UseBonusAction()) rtrue;
        if (~~MoveToTarget(tgt)) rtrue;
        seconda_lama = 1;
        PlayerWeaponAttack(tgt, 0, 0);
        seconda_lama = 0;
        AfterCombatCommand(); rtrue;
    }
    "Non possiedi un attacco del genere.";
];

[ IllusioneSub  tgt n;
    if (p_class ~= CL_MAGO || p_sub ~= 4 || p_level < 3) "Solo un illusionista sa creare illusioni così rapide.";
    if (sub_uses == 0) "Hai esaurito le tue illusioni: devi riposare.";
    tgt = noun; if (tgt == 0 || ~~(tgt ofclass Mostro)) tgt = FirstHostile();
    if (tgt == 0) "Non c'è nessuno da ingannare.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseBonusAction()) rtrue;
    sub_uses--; tgt.vex_t = 2;
    print "Un'illusione improvvisa distrae ", (the) tgt, ": il tuo prossimo attacco contro di lui avrà vantaggio. ";
    if (p_level >= 6) {
        n = random(8) + AbilMod(INT); if (n < 1) n = 1;
        print "Una creatura fantasmatica lo artiglia! "; DamageMonster(tgt, n, DT_PSICHICO, 0);
    }
    new_line;
    AfterCombatCommand();
];

[ CampoSub  n;
    if (p_class ~= CL_ARTEFICE || p_sub ~= 3 || p_level < 3) "Solo un artefice armaiolo ha un campo difensivo.";
    if (arm_modello ~= 1) "Il campo difensivo è dell'armatura a modello Guardiano; la tua è a modello Infiltrato (MODELLO GUARDIANO dopo un riposo).";
    if (sub_uses == 0) "Hai esaurito gli usi del campo difensivo.";
    if (~~UseBonusAction()) rtrue;
    sub_uses--; n = p_level;
    if (n > p_temphp) p_temphp = n;
    print "L'armatura arcana ronza e ti avvolge in un campo di forza: ", n, " PF temporanei.^";
    AfterCombatCommand();
];

[ PregaSub  k n;
    if (p_class ~= CL_BARBARO || p_sub ~= 4 || p_level < 3) <<Pray>>;
    if (sub_dice == 0) "Hai esaurito i dadi del Guerriero degli dei.";
    if (p_hp >= p_maxhp) "Non sei ferito.";
    if (~~UseBonusAction()) rtrue;
    print "Quanti dadi spendi (1-", sub_dice, ")? ";
    k = ReadNumber(1, sub_dice);
    sub_dice = sub_dice - k; n = TiraMostra(k, 12, 0);
    HealPlayer(n);
    print "Gli dei rispondono alla tua furia: +", n, " PF (", (PrintHP) 0, ").^";
    AfterCombatCommand();
];

! Alchimista: elisir sperimentale
Object elisir_sperimentale "elisir sperimentale"
  with name 'elisir' 'sperimentale',
       effetto 0,
       description [;
           print "Una fiala dal colore cangiante. ";
           switch (self.effetto) {
             1: "Sa di erbe amare: un elisir di guarigione (2d4 + Intelligenza PF).";
             2: "Profuma di ferro: un elisir di resilienza (+1 alla CA fino al prossimo riposo).";
             3: "Frizza sulla lingua: un elisir di audacia (Benedizione fino alla fine del combattimento).";
           }
           rtrue;
       ],
       before [  n;
         Drink:
           if (in_combat) { if (~~UseBonusAction()) rtrue; }
           switch (self.effetto) {
             1: n = TiraMostra(2, 4, AbilMod(INT)); if (n < 1) n = 1; HealPlayer(n); print "Bevi l'elisir: +", n, " PF (", (PrintHP) 0, ").^";
             2: elisir_ca = 1; print "Bevi l'elisir: la pelle si indurisce come cuoio (+1 alla CA).^";
             3: p_cond = p_cond | PC_BENEDETTO; print "Bevi l'elisir: ti senti invincibile (Benedizione).^";
           }
           elisir_rimasti--;
           if (elisir_rimasti > 0) { self.effetto = random(3); print "(Ti resta un altro elisir.)^"; }
           else remove self;
           rtrue;
       ];

[ PreparaElisir;
    elisir_ca = 0;
    elisir_rimasti = 1; if (p_level >= 5) elisir_rimasti = 2;
    elisir_sperimentale.effetto = random(3);
    move elisir_sperimentale to player;
];

! --------------------------------------------------------------------------
!  Azioni bonus e scheda
! --------------------------------------------------------------------------
[ HaBonusSub;
    if (HaBonusClassi()) rtrue;
    if (p_class == CL_CHIERICO && p_sub == 4 && sub_uses > 0 && HostilesHere()) rtrue;
    if (p_class == CL_CHIERICO && p_sub == 3 && cd_left > 0 && duplicity_t == 0) rtrue;
    if (p_class == CL_PALADINO && p_sub == 4 && cd_left > 0 && vow_tgt == 0) rtrue;
    if (p_class == CL_MAGO && p_sub == 4 && sub_uses > 0) rtrue;
    if (p_class == CL_ARTEFICE && p_sub == 3 && arm_modello == 1 && sub_uses > 0) rtrue;
    if (p_class == CL_BARBARO && p_sub == 4 && sub_dice > 0 && p_hp < p_maxhp) rtrue;
    if (p_class == CL_LADRO && p_sub == 4 && t_attacked && arma_impugnata == 0) rtrue;
    if (AquilaInIra()) rtrue;
    if (elisir_sperimentale in player) rtrue;
    if ((infusioni & IN_SENTIERO) && t_mosso && AnyEngagedActive()) rtrue;
    rfalse;
];

[ OpzioniBonusSub now n;
    n = OpzioniBonusClassi(now, n);
    if (now && roboante_m && t_move >= 15 && AnyEngagedActive()) n = BonusItem("ARRETRA (chi ti insegue fa esplodere Lama roboante)", now, 1, n);
    if (infusioni & IN_OMUNCOLO) n = BonusItem("OMUNCOLO <nemico>", now, 1, n);
    if (infusioni & IN_SENTIERO) n = BonusItem("SENTIERO (torna indietro di 4,5 metri)", now, t_mosso, n);
    if (conc_spell == sp_ritirata) n = BonusItem("SCATTA (Ritirata rapida)", now, 1, n);
    if (conc_spell == sp_metallo) n = BonusItem("RISCALDA (il metallo)", now, metallo_ora == 0, n);
    if (p_level < 3) return n;
    switch (p_class) {
      CL_CHIERICO:
        if (p_sub == 4) n = BonusItem("ASSALTO (Sacerdote di guerra)", now, sub_uses > 0, n);
        if (p_sub == 3) n = BonusItem("DUPLICITÀ", now, cd_left > 0 && duplicity_t == 0, n);
      CL_PALADINO: if (p_sub == 4) n = BonusItem("VOTO <nemico>", now, cd_left > 0, n);
      CL_MAGO: if (p_sub == 4) n = BonusItem("ILLUSIONE <nemico>", now, sub_uses > 0, n);
      CL_ARTEFICE: if (p_sub == 3 && arm_modello == 1) n = BonusItem("CAMPO (difensivo)", now, sub_uses > 0, n);
                   if (conc_spell == sp_sfera) n = BonusItem("SFERA (infuocata)", now, 1, n);
      CL_BARBARO:
        if (p_sub == 4) n = BonusItem("PREGA (guarigione)", now, sub_dice > 0 && p_hp < p_maxhp, n);
        if (p_sub == 2 && wild_aspect == 2) {
            n = BonusItem("DISIMPEGNATI (in ira)", now, AquilaInIra(), n);
            n = BonusItem("SCATTA (in ira)", now, AquilaInIra(), n);
        }
      CL_LADRO: if (p_sub == 4) n = BonusItem("ASSALTO (seconda lama psichica)", now, t_attacked && arma_impugnata == 0, n);
    }
    if (elisir_sperimentale in player) n = BonusItem("BEVI ELISIR", now, 1, n);
    return n;
];

[ PrivilegiSottoclasse;
    if (p_level < 3 || p_sub == 0) return;
    print "^  "; NomeSottoclasse(p_class, p_sub); print ": ";
    switch (p_class) {
      CL_BARBARO: switch (p_sub) {
        1: print "Frenesia (2d6 al primo colpo irruento in ira)."; if (p_level >= 6) print " Ira irrefrenabile.";
        2: print "Ira della natura: "; if (wild_aspect == 1) print "orso."; else print "aquila.";
        3: print "Vitalità dell'albero (PF temporanei in ira)."; if (p_level >= 6) print " Rami dell'albero.";
        4: print "Furia divina. Guerriero degli dei: ", sub_dice, "d12 (PREGA)."; if (p_level >= 6) print " Concentrazione fanatica.";
      }
      CL_CHIERICO: switch (p_sub) {
        1: print "Discepolo della vita, PRESERVA VITA."; if (p_level >= 6) print " Guaritore benedetto.";
        2: print "SPLENDORE (Incanalare divinità). Bagliore protettivo: ", sub_uses, " usi.";
        3: print "Benedizione dell'ingannatore. DUPLICITÀ (Incanalare divinità)."; if (duplicity_t) print " Attiva.";
        4: print "Sacerdote di guerra: ", sub_uses, " usi (ASSALTO). Colpo guidato (Incanalare divinità).";
      }
      CL_GUERRIERO: switch (p_sub) {
        1: print "Critico migliorato (19-20). Atleta notevole.";
        2: print "Dadi di superiorità: ", sub_dice, "d8 (le manovre ti vengono proposte in combattimento).";
        3: print "Incantesimi con l'Intelligenza (INCANTESIMI).";
        4: print "Dadi psionici: ", sub_dice, "d6 (Colpo psionico, Campo protettivo).";
      }
      CL_LADRO: switch (p_sub) {
        1: print "Mani veloci, Lavoro al secondo piano.";
        2: print "Assassinare (vantaggio all'iniziativa e nel primo round, +", p_level, " danni).";
        3: print "Incantesimi con l'Intelligenza (INCANTESIMI).";
        4: print "Lame psichiche (1d6, senza armi: RINFODERA) e ASSALTO con la seconda lama (1d4).";
      }
      CL_MAGO: switch (p_sub) {
        1: print "Trucchetto potente."; if (p_level >= 6) print " Evocazione potenziata.";
        2: print "Scudo arcano: "; if (ward_made) print ward_hp, " PF."; else print "non ancora creato.";
        3: print "Presagi: "; if (portent1) print portent1; else print "-"; print ", "; if (portent2) print portent2; else print "-"; print " (PRESAGIO).";
        4: print "Illusioni migliorate: ", sub_uses, " usi (ILLUSIONE)."; if (p_level >= 6) print " Creature fantasmatiche.";
      }
      CL_PALADINO: switch (p_sub) {
        1: print "ARMA SACRA (Incanalare divinità).";
        2: print "Punizione ispiratrice (ti viene proposta dopo una Punizione divina).";
        3: print "COLLERA della natura (Incanalare divinità).";
        4: print "VOTO di inimicizia (Incanalare divinità)."; if (vow_tgt && vow_tgt.mhp > 0) print " Bersaglio: ", (the) vow_tgt, ".";
      }
      CL_ARTEFICE: switch (p_sub) {
        1: print "Cannone occulto ("; switch (cannon_type) { 1: print "Lanciafiamme"; 2: print "Balista"; 3: print "Protettore"; }
           print "): "; if (cannon_hp) print "attivo."; else if (cannon_free) print "creazione gratuita disponibile."; else print "richiede uno slot.";
           if (p_level >= 5) print " Arma da fuoco arcana.";
        2: print "Elisir sperimentali: "; if (elisir_sperimentale in player) print elisir_rimasti; else print "0"; print "."; if (p_level >= 5) print " Sapiente alchimista.";
        3: if (arm_modello == 2) print "Armatura arcana a modello Infiltrato: lanciatore di fulmini (1d6 fulmine a distanza, +1d6 una volta per turno; senza armi: RINFODERA), +1,5 metri di velocità, vantaggio alla Furtività.";
           else print "Armatura arcana a modello Guardiano: guanti tonanti (1d8 tuono, senza armi: RINFODERA). Campo difensivo: ", sub_uses, " usi (CAMPO).";
           print " Cambi modello dopo un riposo (MODELLO).";
        4: print "Pronto alla battaglia. Il Difensore d'acciaio attacca alla fine di ogni tuo turno.";
      }
      CL_RANGER, CL_WARLOCK, CL_MONACO: PrivilegiClassi();
    }
    if (p_class == CL_PALADINO && p_level >= 6) print "^  Aura di protezione: +", SaveBonusSottoclasse(SAG), " ai tiri salvezza.";
    if (AttacchiExtra()) print "^  Attacco extra: due attacchi con l'azione Attacco.";
    if (p_class == CL_LADRO && p_level >= 5) print "^  Schivata prodigiosa (reazione: dimezzi i danni di un attacco).";
];

! --------------------------------------------------------------------------
!  Incantesimi aggiunti (2° e 3° livello)
! --------------------------------------------------------------------------
Incantesimo sp_passo "Passo velato" Grimorio
  with name 'passo' 'velato',
       sp_lvl 2, sp_time TM_BONUS,
       sp_desc "2° livello, azione bonus. Ti teletrasporti a 9 metri di distanza, lontano dai nemici e senza subire attacchi di opportunità.",
       cast [;
           print "Una nebbia argentea ti avvolge e riappari lontano dai nemici.^";
           MoveAway(30);
       ];

Incantesimo sp_armamagica "Arma magica" Grimorio
  with name 'arma' 'magica',
       sp_lvl 2, sp_time TM_BONUS,
       sp_desc "2° livello, azione bonus. L'arma che impugni diventa magica: +1 ai tiri per colpire e ai danni fino al prossimo riposo.",
       cast [;
           if (arma_impugnata == 0) "Non impugni nessuna arma: la magia si disperde.";
           give arma_impugnata infusa;
           print_ret (The) arma_impugnata, " risplende di una luce azzurrina: ora è un'arma magica (+1).";
       ];

Incantesimo sp_palla "Palla di fuoco" Grimorio
  with name 'palla' 'di' 'fuoco',
       sp_lvl 3, sp_target TG_NEMICO,
       sp_desc "3° livello, azione. Un'esplosione di fiamme investe tutti i nemici: TS su Destrezza, 8d6 danni da fuoco (metà se riuscito); +1d6 per livello superiore.",
       cast [ tgt lvl  o n d;
           print "Un granello di fuoco sfreccia verso ", (the) tgt, " ed esplode in una vampata!^";
           t_attacked = 1;
           objectloop (o ofclass Mostro)
               if (o in location && o has ostile && o.mhp > 0) {
                   n++; give o ~ignaro; d = TiraMostra(5 + lvl, 6, bonus_inc);
                   if (MonsterSave(o, DES, SpellDC(), 0)) d = d / 2;
                   DamageMonster(o, d, DT_FUOCO, 0); new_line;
               }
       ];

Incantesimo sp_fulmine "Fulmine" Grimorio
  with name 'fulmine',
       sp_lvl 3, sp_target TG_NEMICO,
       sp_desc "3° livello, azione. Un fulmine in linea retta colpisce il bersaglio e i nemici dietro di lui: TS su Destrezza, 8d6 danni da fulmine (metà se riuscito).",
       cast [ tgt lvl  o d;
           print "Una saetta accecante attraversa la stanza!^";
           t_attacked = 1;
           objectloop (o ofclass Mostro)
               if (o in location && o has ostile && o.mhp > 0 && (o == tgt || o.mdist >= tgt.mdist)) {
                   give o ~ignaro; d = TiraMostra(5 + lvl, 6, bonus_inc);
                   if (MonsterSave(o, DES, SpellDC(), 0)) d = d / 2;
                   DamageMonster(o, d, DT_FULMINE, 0); new_line;
               }
       ];

Incantesimo sp_spiriti "Spiriti guardiani" Grimorio
  with name 'spiriti' 'guardiani',
       sp_lvl 3, sp_conc 1,
       sp_desc "3° livello, azione, concentrazione. Spiriti protettori ti circondano: all'inizio di ogni tuo turno i nemici entro 4,5 metri effettuano un TS su Saggezza o subiscono 3d8 danni radianti (metà se riescono).",
       cast [;
           "Spiriti luminosi si materializzano e iniziano a vorticare attorno a te.";
       ];

! Chierico della Guerra (6°): Benedizione del dio della guerra
[ BenedizioneGuerra sp;
    if (p_class ~= CL_CHIERICO || p_sub ~= 4 || p_level < 6 || cd_left == 0) rfalse;
    if (sp ~= sp_scudofede or sp_armaspirit) rfalse;
    print "[Spendi Incanalare divinità invece di uno slot (senza concentrazione)? (sì/no)] ";
    if (YesOrNo()) rtrue;
    rfalse;
];

! Rinfoderare l'arma: per combattere a mani nude, con le lame psichiche o i guanti tonanti
[ SheatheSub;
    if (arma_impugnata == 0) "Non impugni nessuna arma.";
    print "Rinfoderi ", (the) arma_impugnata;
    arma_impugnata = 0;
    if (ArmaNaturaleD()) { print ". Ora combatti"; NomeArmaNaturale(); ". (IMPUGNA <arma> per riprenderla.)"; }
    ". Ora combatti a mani nude. (IMPUGNA <arma> per riprenderla.)";
];

[ AiutoAvanzamento;
    switch (AVANZAMENTO) {
      0: print "sali di livello raggiungendo traguardi (combattimenti vinti, enigmi, trappole, incontri risolti
         con astuzia): 2° livello dopo ", TRAG_L2, " traguardi, 3° dopo ", TRAG_L3, " (scegli la sottoclasse), 4° dopo ", TRAG_L4,
         ", 5° dopo ", TRAG_L5, ", 6° dopo ", TRAG_L6, ".";
      1: print "in questa avventura sali di livello nei momenti chiave della storia.";
      2: print "in questa avventura l'eroe resta al suo livello.";
    }
];

! ==========================================================================
!  Artefice (Calderone di Tasha): modelli dell'Armaiolo, infusioni, reazioni
! ==========================================================================
[ Infiltrato; if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3 && arm_modello == 2) rtrue; rfalse; ];

[ NomeModello; if (arm_modello == 2) print "Infiltrato"; else print "Guardiano"; ];

[ CambiaModello k;
    if (p_class ~= CL_ARTEFICE || p_sub ~= 3 || p_level < 3) "Solo un artefice armaiolo può cambiare il modello dell'armatura arcana.";
    if (k == 0) {
        print "La tua armatura arcana è a modello "; NomeModello();
        ". Scrivi MODELLO GUARDIANO o MODELLO INFILTRATO per cambiarlo (dopo un riposo breve o lungo).";
    }
    if (arm_modello == k) { print "La tua armatura è già a modello "; NomeModello(); "."; }
    if (in_combat) "Non puoi rimodellare l'armatura durante un combattimento.";
    if (cambio_modello == 0) "Puoi rimodellare l'armatura solo dopo un riposo breve o lungo, con calma e con gli strumenti da fabbro.";
    arm_modello = k; cambio_modello = 0;
    print "Lavori l'armatura con gli strumenti da fabbro: ora è a modello "; NomeModello(); print ". ";
    if (k == 2) "Una gemma sul pugno sprigiona fulmini a distanza, i passi si fanno leggeri e silenziosi.";
    "I guanti tornano a vibrare di tuono e l'armatura può generare il campo difensivo.";
];
[ ModelloSub; CambiaModello(0); ];
[ ModelloGSub; CambiaModello(1); ];
[ ModelloISub; CambiaModello(2); ];

! --- Infusioni -------------------------------------------------------------
Constant NUM_INFUSIONI = 14;
[ InfusioniMax; if (p_level >= 6) return 3; if (p_level >= 2) return 2; return 0; ];
[ BitInfusione i; return PowerOfTwo(i - 1); ];

! L'oggetto adatto a un'infusione (0 se non ne porti): k 1 arma qualsiasi, 2 arma a distanza con munizioni, 3 arma da lancio, 4 scudo
[ OggettoInfusione k  o;
    o = arma_impugnata;
    if (o && o in player && OggettoAdatto(o, k)) return o;
    objectloop (o in player) if (OggettoAdatto(o, k)) return o;
    return 0;
];
[ OggettoAdatto o k;
    if (o == inf_arma or inf_dist or inf_lancio or inf_splend) rfalse;
    if (k == 4) return (o ofclass Scudo);
    if (~~(o ofclass Arma)) rfalse;
    if (k == 2) { if ((o.wprops & WP_DISTANZA) && (o.wprops & WP_LANCIO) == 0) rtrue; rfalse; }
    if (k == 3) { if (o.wprops & WP_LANCIO) rtrue; rfalse; }
    rtrue;
];

! Se più oggetti sono adatti all'infusione, il giocatore sceglie quale infondere
[ SceltaOggetto k  o n c;
    objectloop (o in player) if (OggettoAdatto(o, k)) n++;
    if (n <= 1) return OggettoInfusione(k);
    print "^Su quale oggetto?^";
    n = 0;
    objectloop (o in player) if (OggettoAdatto(o, k)) { n++; print n, ") ", (name) o; if (o == arma_impugnata) print " (impugnata)"; print "^"; }
    c = ReadNumber(1, n); n = 0;
    objectloop (o in player) if (OggettoAdatto(o, k)) { n++; if (n == c) return o; }
    return OggettoInfusione(k);
];

[ InfusioneDisponibile i;
    if (i < 1 || i > NUM_INFUSIONI) rfalse;
    if (i == 14) return CiSonoReplicabili();    ! si può scegliere più volte, ogni volta un oggetto diverso
    if (infusioni & BitInfusione(i)) rfalse;
    if (i >= 7 && i <= 10 && p_level < 6) rfalse;
    if (i == 12 && p_level < 6) rfalse;
    switch (i) {
      1, 9: if (OggettoInfusione(1) == 0) rfalse;
      5: if (OggettoInfusione(2) == 0) rfalse;
      6: if (OggettoInfusione(3) == 0) rfalse;
      8: if (OggettoInfusione(4) == 0) rfalse;
      11: if (HaArmatura() == 0) rfalse;
    }
    rtrue;
];

[ DescrInfusione i;
    switch (i) {
      1: print "Arma migliorata: +1 a colpire e ai danni con un'arma (", (name) OggettoInfusione(1), " o un'altra)";
      2: print "Difesa migliorata: +1 alla CA (sull'armatura, anche quella arcana, o sullo scudo)";
      3: print "Focus arcano migliorato: +1 ai tiri per colpire con gli incantesimi";
      4: print "Mente acuta: 4 cariche; con la reazione superi un tiro salvezza di concentrazione fallito";
      5: print "Colpo ripetuto: +1 a colpire e ai danni con ", (the) OggettoInfusione(2), ", che crea da sé i suoi proiettili";
      6: print "Ritorno dell'arma: +1 con ", (the) OggettoInfusione(3), ", che dopo il lancio ti torna in mano";
      7: print "Armatura resistente: resistenza a un tipo di danno a tua scelta";
      8: print "Scudo della repulsione: +1 alla CA con ", (the) OggettoInfusione(4), "; 4 cariche per respingere chi ti colpisce in mischia";
      9: print "Arma splendente: +1 con un'arma; 4 cariche per accecare chi ti colpisce";
      10: print "Anello ricarica incantesimi: una volta al giorno, con un'azione, recuperi uno slot speso (RICARICA)";
      11: print "Armatura della forza magica: 6 cariche; aggiungi l'Intelligenza a una prova o a un TS su Forza";
      12: print "Stivali del sentiero tortuoso: con l'azione bonus ti teletrasporti 4,5 metri indietro, dov'eri in questo turno (SENTIERO)";
      13: print "Servo omuncolo: con l'azione bonus attacca a distanza (1d4 + competenza danni da forza) e porta i tuoi incantesimi a contatto (OMUNCOLO)";
      14: print "Replicare un oggetto magico: crei un oggetto a scelta da un elenco (si può prendere più volte)";
    }
];

[ NomeInfusione i;
    switch (i) {
      1: print "Arma migliorata"; 2: print "Difesa migliorata"; 3: print "Focus arcano migliorato"; 4: print "Mente acuta";
      5: print "Colpo ripetuto"; 6: print "Ritorno dell'arma"; 7: print "Armatura resistente"; 8: print "Scudo della repulsione";
      9: print "Arma splendente"; 10: print "Anello ricarica incantesimi"; 11: print "Armatura della forza magica";
      12: print "Stivali del sentiero tortuoso"; 13: print "Servo omuncolo"; 14: print "Replicare un oggetto magico";
    }
];

[ StampaInfusioni  i n;
    for (i = 1 : i <= NUM_INFUSIONI : i++)
        if (infusioni & BitInfusione(i)) {
            if (n) print ", "; n++;
            NomeInfusione(i);
            switch (i) {
              1: if (inf_arma) print " (", (name) inf_arma, ")";
              5: if (inf_dist) print " (", (name) inf_dist, ")";
              6: if (inf_lancio) print " (", (name) inf_lancio, ")";
              9: if (inf_splend) print " (", (name) inf_splend, ", cariche ", car_splend, ")";
              4: print " (cariche ", car_mente, ")";
              7: print " (", (PrintDmgType) inf_resist, ")";
              8: print " (cariche ", car_repuls, ")";
              10: if (anello_usato) print " (usato)";
              11: print " (cariche ", car_forza, ")";
              14: StampaReplicati();
            }
        }
    if (n == 0) print "nessuna";
];

[ ApplicaInfusione i  o;
    switch (i) {
      1, 9: o = SceltaOggetto(1);
      5: o = SceltaOggetto(2);
      6: o = SceltaOggetto(3);
    }
    infusioni = infusioni | BitInfusione(i);
    print "Infondi: "; NomeInfusione(i);
    switch (i) {
      1: inf_arma = o; give o infusa; print " (", (name) o, ")";
      5: inf_dist = o; give o infusa; print " (", (name) o, ")";
      6: inf_lancio = o; give o infusa; print " (", (name) o, ")";
      9: inf_splend = o; give o infusa light; car_splend = 4; print " (", (name) o, ")";
      11: car_forza = 6;
      14: ReplicaOggetto();
      4: car_mente = 4;
      8: car_repuls = 4; print " (", (name) OggettoInfusione(4), ")";
      7:
        print ".^Contro quale tipo di danno?^1) Acido  2) Freddo  3) Fuoco  4) Forza  5) Fulmine^6) Necrotico  7) Veleno  8) Psichico  9) Radioso  10) Tuono^";
        switch (ReadNumber(1, 10)) {
          1: inf_resist = DT_ACIDO; 2: inf_resist = DT_FREDDO; 3: inf_resist = DT_FUOCO; 4: inf_resist = DT_FORZA;
          5: inf_resist = DT_FULMINE; 6: inf_resist = DT_NECROTICO; 7: inf_resist = DT_VELENO; 8: inf_resist = DT_PSICHICO;
          9: inf_resist = DT_RADIANTE; 10: inf_resist = DT_TUONO;
        }
        print "La tua armatura ti protegge dai danni ", (PrintDmgType) inf_resist;
    }
    print ".^";
];

[ RimuoviInfusioni;
    if (inf_arma) give inf_arma ~infusa;
    if (inf_dist) give inf_dist ~infusa;
    if (inf_lancio) give inf_lancio ~infusa;
    if (inf_splend) give inf_splend ~infusa ~light;
    RimuoviReplicati();
    infusioni = 0; inf_arma = 0; inf_dist = 0; inf_lancio = 0; inf_splend = 0; inf_resist = 0;
];

! Le voci disponibili sono numerate di seguito, senza buchi
[ ScegliUnaInfusione  i n c;
    print "^";
    for (i = 1 : i <= NUM_INFUSIONI : i++) if (InfusioneDisponibile(i)) { n++; print n, ") "; DescrInfusione(i); print "^"; }
    c = ReadNumber(1, n); n = 0;
    for (i = 1 : i <= NUM_INFUSIONI : i++) if (InfusioneDisponibile(i)) { n++; if (n == c) break; }
    ApplicaInfusione(i);
];

[ ScegliInfusioni  n k;
    RimuoviInfusioni();
    k = InfusioniMax();
    print "^INFUSIONI - scegline ", k, ":";
    for (n = 0 : n < k : n++) ScegliUnaInfusione();
];

[ NuovaInfusione;
    if (InfusioniMax() == 0) return;
    ScegliUnaInfusione();
];

[ InfondiSub;
    if (p_class ~= CL_ARTEFICE || p_level < 2) "Solo un artefice dal 2° livello sa infondere gli oggetti.";
    if (in_combat) "Non durante un combattimento.";
    if (infondi_ok == 0) { print "Puoi cambiare le infusioni solo alla fine di un riposo lungo. Ora hai: "; StampaInfusioni(); "."; }
    infondi_ok = 0;
    ScegliInfusioni();
];

[ InfusioniSub;
    if (p_class ~= CL_ARTEFICE || p_level < 2) "Non hai infusioni.";
    print "Infusioni attive (", InfusioniMax(), " al massimo): "; StampaInfusioni(); print ".";
    if (infondi_ok && in_combat == 0) print " Dopo il riposo lungo puoi cambiarle con INFONDI.";
    new_line;
];

! Anello ricarica incantesimi: recupera lo slot speso di livello più alto (fino al 3°)
[ RicaricaSub  l;
    if ((infusioni & IN_ANELLO) == 0) "Non hai un anello ricarica incantesimi.";
    if (anello_usato) "L'anello è spento: tornerà utilizzabile dopo un riposo lungo.";
    for (l = 3 : l >= 1 : l--) if (slot_cur-->l < slot_max-->l) break;
    if (l == 0) "Non hai slot incantesimo spesi da recuperare.";
    if (in_combat) { if (~~UseAction()) rtrue; }
    anello_usato = 1; slot_cur-->l = slot_cur-->l + 1;
    print "Giri l'anello sul dito: un filo di energia ti restituisce uno slot di ", l, "° livello.^";
    AfterCombatCommand();
];

! Sfera infuocata: azione bonus per scagliarla di nuovo
[ SferaSub  tgt;
    if (conc_spell ~= sp_sfera || sfera_on == 0) "Non hai nessuna sfera infuocata da guidare.";
    tgt = noun;
    if (tgt == 0 || (~~(tgt ofclass Mostro)) || tgt.mhp <= 0 || tgt notin location) tgt = FirstHostile();
    if (tgt == 0) "Non c'è nessun nemico da investire.";
    if (~~UseBonusAction()) rtrue;
    print "Spingi la sfera infuocata contro ", (the) tgt, ". ";
    SferaColpisce(tgt);
    AfterCombatCommand();
];

! --- Reazioni --------------------------------------------------------------
! Assorbire elementi: chiamata quando il PG sta per subire danni; true se li dimezza
[ AssorbireElementi t  l;
    if (t ~= DT_ACIDO or DT_FREDDO or DT_FUOCO or DT_FULMINE or DT_TUONO) rfalse;
    if (assorbi_res == t) rtrue;
    if (sp_assorbi hasnt conosciuto || p_hp == 0) rfalse;
    if (in_combat && t_reaction == 0) rfalse;
    if (~~SlotAvailable(1)) rfalse;
    print "^[Usi la reazione per lanciare Assorbire elementi (resistenza ai danni ", (PrintDmgType) t,
          " e +1d6 al tuo prossimo colpo in mischia)? (sì/no)] ";
    if (~~YesOrNo()) rfalse;
    l = LowestSlot(); SpendSlot(l); t_reaction = 0;
    ! fuori dal combattimento resta solo la resistenza a questi danni
    if (in_combat) { assorbi_t = t; assorbi_n = l; assorbi_res = t; }
    print "Catturi parte dell'energia con i tuoi strumenti. ";
    rtrue;
];

! Mente acuta: true se la concentrazione è salva
[ MenteAcuta;
    if ((infusioni & IN_MENTE) == 0 || car_mente == 0) rfalse;
    if (in_combat && t_reaction == 0) rfalse;
    print "[Usi la reazione e una carica di Mente acuta per restare concentrato? (sì/no)] ";
    if (~~YesOrNo()) rfalse;
    car_mente--; t_reaction = 0;
    print "Una scossa ti schiarisce la mente: resti concentrato. (Cariche rimaste: ", car_mente, ")^";
    rtrue;
];

! Dopo che un attacco ti ha colpito: Scudo della repulsione, Arma splendente
[ ReazioniInfusioni m ranged;
    if (deadflag || p_hp == 0 || m.mhp <= 0 || m notin location || t_reaction == 0) return;
    if (ranged == 0 && (infusioni & IN_REPULS) && car_repuls > 0 && ScudoImbracciato() && m.mdist <= 5) {
        print "[Usi la reazione e una carica dello scudo della repulsione per respingere ", (the) m, " di 4,5 metri? (sì/no)] ";
        if (YesOrNo()) {
            car_repuls--; t_reaction = 0; m.mdist = 20;
            print "Lo scudo sprigiona un'onda di forza: ", (the) m, " viene scagliat", (genderandnumber) m, " lontano! (Cariche rimaste: ", car_repuls, ")^";
            return;
        }
    }
    if ((infusioni & IN_SPLEND) && car_splend > 0 && inf_splend && inf_splend == arma_impugnata && inf_splend in player) {
        print "[Usi la reazione e una carica dell'arma splendente per accecare ", (the) m, "? (sì/no)] ";
        if (YesOrNo()) {
            car_splend--; t_reaction = 0;
            print (The) inf_splend, " esplode in un lampo di luce. ";
            if (MonsterSave(m, COS, SpellDC(), 0)) { print (The) m, " si copre gli occhi in tempo.^"; return; }
            Acceca(m, 2);
            print (The) m, " è accecat", (genderandnumber) m, ": svantaggio ai suoi attacchi, vantaggio ai tuoi. (Cariche rimaste: ", car_splend, ")^";
        }
    }
];

! --- Effetti a fine turno --------------------------------------------------
! Fine del turno di un mostro: acido residuo della Freccia acida, cecità dell'Arma splendente
[ FineTurnoArtefice o  n;
    if (o == acida_m && acida_n && o.mhp > 0) {
        print "^L'acido continua a corrodere ", (the) o, ": ";
        n = TiraMostra(acida_n, 4, 0);
        acida_m = 0; acida_n = 0;
        DamageMonster(o, n, DT_ACIDO, 0);
        new_line;
    }
    if ((o.mcond & MC_ACCECATO) && o.mhp > 0) {
        o.mcieco--;
        if (o.mcieco <= 0) { o.mcond = o.mcond & (~MC_ACCECATO); print "^(", (The) o, " torna a vederci.)^"; }
    }
    FineTurnoIncantesimi(o);
];

! Fine del tuo turno: la Sfera infuocata agisce da sola, Assorbire elementi e Raggio di infermità scadono
[ FineTurnoPGArtefice  o;
    if (sfera_on && t_bonus && conc_spell == sp_sfera) {
        o = FirstHostile();
        if (o) { t_bonus = 0; print "^La sfera infuocata rotola da sola contro ", (the) o, ". "; SferaColpisce(o); }
    }
    FineTurnoServitori();
    assorbi_n = 0;
    if (infermo_t) {
        infermo_t--;
        if (infermo_t == 0 && infermo_m) { infermo_m.mcond = infermo_m.mcond & (~MC_AVVELENATO); infermo_m = 0; }
    }
];

[ AzzeraArtefice;
    falo_m = 0; roboante_m = 0; pietre = 0; snare_m = 0; snare_in = 0; om_reazione = 0; t_mosso = 0;
    p_cond = p_cond & (~PC_SANTUARIO);
    scosso = 0; assorbi_n = 0; assorbi_res = 0; marchio_n = 0; sfera_on = 0;
    acida_m = 0; acida_n = 0; infermo_m = 0; infermo_t = 0;
];

! Danni con un tipo proprio dopo un colpo con un'arma: Assorbire elementi (solo in mischia), Punizione marchiante
[ DanniSeparatiSub tgt crit melee  b k;
    if (assorbi_n && melee && tgt.mhp > 0) {
        k = assorbi_n * (1 + crit); assorbi_n = 0;
        new_line; print "Assorbire elementi: l'energia catturata esplode nel colpo! ";
        b = TiraDadi(k, 6, 0, 56); MostraDadi(k, 6, 56);
        print " = ", b, " ", (PrintDmgType) assorbi_t, ". ";
        DamageMonster(tgt, b, assorbi_t, crit);
    }
    if (marchio_n && tgt.mhp > 0) {
        k = marchio_n * (1 + crit);
        new_line; print "Punizione marchiante: un marchio di luce si imprime ", (arta) tgt, "! ";
        b = TiraDadi(k, 6, 0, 56); MostraDadi(k, 6, 56);
        print " = ", b, " radianti. ";
        if (conc_spell == sp_marchiante) EndConcentration(1);
        marchio_n = 0;
        DamageMonster(tgt, b, DT_RADIANTE, crit);
    }
    if (lama_tipo) EffettoLama(tgt, crit);
];
