! ==========================================================================
!  dnd_classi.h  -  Ranger, warlock e monaco (livelli 1-6), con le quattro
!                   sottoclassi di ciascuno e i loro incantesimi
!
!  Come in dnd_sottoclassi.h le meccaniche seguono le regole 2024, riscritte
!  con parole nostre e adattate a un eroe in solitaria. Le variabili globali
!  sono in dnd_core.h; gli altri file chiamano le routine «…Classi».
! ==========================================================================

! --------------------------------------------------------------------------
!  Nomi e descrizioni
! --------------------------------------------------------------------------
[ NomeSottoclasseN c s;
    switch (c) {
      CL_RANGER: switch (s) { 1: print "Cacciatore"; 2: print "Signore delle bestie";
                              3: print "Cacciatore delle tenebre"; 4: print "Viandante fatato"; }
      CL_WARLOCK: switch (s) { 1: print "Patrono Immondo"; 2: print "Patrono Signore fatato";
                               3: print "Patrono Celestiale"; 4: print "Patrono Grande antico"; }
      CL_MONACO: switch (s) { 1: print "Guerriero della Mano aperta"; 2: print "Guerriero dell'Ombra";
                              3: print "Guerriero degli Elementi"; 4: print "Guerriero della Misericordia"; }
    }
];

[ DescrSottoclasseN c s;
    switch (c) {
      CL_RANGER: switch (s) {
        1: print "Preda del cacciatore: 1d8 danni extra a chi è già ferito, oppure un attacco in più contro un secondo nemico (PREDA per cambiare); conosci le difese di chi porta il tuo marchio.";
        2: print "Una bestia primordiale combatte con te (BESTIA <nemico>): 1d8 + 2 + Saggezza danni, e con la prima carica butta a terra il nemico.";
        3: print "Saggezza all'iniziativa, scurovisione e Colpo terribile (2d6 danni psichici extra). Incantesimi: Camuffare se stesso, Trucco della corda.";
        4: print "1d4 danni psichici extra una volta per turno e la Saggezza in tutte le prove di Carisma. Incantesimi: Charme su persone, Passo velato.";
      }
      CL_WARLOCK: switch (s) {
        1: print "PF temporanei ogni volta che abbatti un nemico. Incantesimi: Mani brucianti, Raggio rovente, Palla di fuoco.";
        2: print "Passo velato gratuito più volte al giorno, che ti rinvigorisce o ferisce chi lasci indietro. Incantesimi: Luminescenza, Sonno.";
        3: print "RISANA: una riserva di d6 per curarti come azione bonus. Incantesimi: Cura ferite, Dardo tracciante, Aiuto, Fiamma sacra.";
        4: print "I tuoi incantesimi possono infliggere danni psichici, a cui quasi nessuno resiste. Incantesimi: Sussurri dissonanti, Risata incontenibile.";
      }
      CL_MONACO: switch (s) {
        1: print "Con la RAFFICA disorienti, atterri o spingi via chi colpisci.";
        2: print "OMBRA: ti avvolgi in un'oscurità magica in cui solo tu ci vedi.";
        3: print "ELEMENTI: i tuoi colpi infliggono danni da acido, freddo, fulmine, fuoco o tuono, arrivano a 4,5 metri e spingono via i nemici.";
        4: print "RISANA le tue ferite e infliggi danni necrotici con la Mano del dolore.";
      }
    }
];

! Scelte legate alla sottoclasse, subito dopo averla presa
[ SceltaSottoclasseN;
    if (p_class == CL_RANGER && p_sub == 1) {
        print "Preda del cacciatore (potrai cambiarla dopo un riposo con PREDA):^1) Sterminatore di colossi - una volta per turno 1d8 danni extra a chi è già ferito^2) Devastatore dell'orda - una volta per turno un attacco in più contro un altro nemico vicino al primo^";
        preda_tipo = ReadNumber(1, 2);
    }
    if (p_class == CL_RANGER && p_sub == 4) Competente(SK_PERSUASIONE, SK_INGANNO, SK_INTRATTENERE);
    if (p_class == CL_RANGER && p_sub == 3) AggiornaLuce();
    if (p_class == CL_MONACO && p_sub == 4) { Competente(SK_MEDICINA, -1, -1); Competente(SK_INTUIZIONE, -1, -1); }
];

! Dà la competenza nella prima abilità che il PG non ha ancora
[ Competente a b c;
    if (skprof-->a) { if (b == -1) return; a = b; if (skprof-->a) { a = c; if (a == -1 || skprof-->a) return; } }
    skprof-->a = 1;
    print "Ottieni competenza in ", (PrintSkillName) a, ".^";
];

! Maestria automatica nella prima di queste abilità in cui il PG è competente
[ MaestriaRanger  i s;
    for (i = 0 : i < 5 : i++) {
        switch (i) { 0: s = SK_PERCEZIONE; 1: s = SK_FURTIVITA; 2: s = SK_SOPRAVVIVENZA; 3: s = SK_ATLETICA; 4: s = SK_INDAGARE; }
        if (skprof-->s == 1) { skprof-->s = 2; print (PrintSkillName) s; return; }
    }
    for (s = 0 : s < NUM_SKILLS : s++) if (skprof-->s == 1) { skprof-->s = 2; print (PrintSkillName) s; return; }
];

! --------------------------------------------------------------------------
!  Livelli
! --------------------------------------------------------------------------
[ LivelloClassi l;
    if (p_class == CL_MONACO && l >= 2) { ki_left = p_level; metab_ok = 1; }
    if (p_class == CL_WARLOCK && p_sub == 3 && l > 3) sub_dice++;
    switch (p_class) {
      CL_RANGER: switch (l) {
        2: print "Esploratore esperto: ottieni Maestria in "; MaestriaRanger();
           print ". Impari Passo veloce.^Scegli uno stile di combattimento:^1) Tiro (+2 ai tiri per colpire a distanza)^2) Difesa (+1 CA con armatura)^3) Duellare (+2 danni con arma a una mano)^";
           switch (ReadNumber(1, 3)) { 1: p_style = ST_TIRO; 2: p_style = ST_DIFESA; 3: p_style = ST_DUELLARE; }
        3: print "Impari Bacche benefiche";
           if (p_sub == 3) print " e Camuffare se stesso"; if (p_sub == 4) print " e Charme su persone";
           print ".^";
        4: print "Impari Saltare.^";
        5: marca_free++;
           print "Ottieni Attacco extra e un terzo Marchio del cacciatore gratuito. Impari Aiuto, Arma magica, Ristorare inferiore, Passare senza tracce e Crescita di spine";
           if (p_sub == 3) print ", oltre a Trucco della corda"; if (p_sub == 4) print ", oltre a Passo velato";
           print ".^";
        6: print "Girovago: la tua velocità aumenta di 3 metri.^";
      }
      CL_WARLOCK: switch (l) {
        2: scaltr_ok = 1; ScegliSuppliche(3);
           print "Ottieni Scaltrezza magica (SCALTREZZA: fuori dal combattimento recuperi metà degli slot, una volta per riposo lungo). Impari Protezione dal bene e dal male e Charme su persone.^";
        3: print "I tuoi slot salgono al 2° livello. Impari Frantumare, Immagine speculare, Invisibilità, Blocca persone, Oscurità e Passo velato, oltre agli incantesimi del patrono.^"; CambiaSupplica();
        4: CambiaSupplica();
        5: print "I tuoi slot salgono al 3° livello e Deflagrazione occulta lancia due raggi. Impari Tocco del vampiro";
           if (p_sub == 1) print " e Palla di fuoco"; print ".^";
           ScegliSuppliche(5);
        6: switch (p_sub) {
             1: sub_uses = CarMod1(); print "Fortuna dell'oscuro: quando fallisci una prova o un tiro salvezza puoi aggiungere 1d10 (", sub_uses, " usi per riposo lungo).^";
             2: print "Fuga nebbiosa: quando ti feriscono puoi lanciare Passo velato come reazione, e chi ti stava addosso rischia 2d10 danni psichici.^";
             3: print "Anima radiosa: hai resistenza ai danni radianti e aggiungi il Carisma ai danni radianti e da fuoco dei tuoi incantesimi.^";
             4: legame_ok = 1; print "Guerriero chiaroveggente: LEGAME <nemico> lega la sua mente alla tua. Se fallisce un TS su Saggezza ha svantaggio contro di te e tu vantaggio contro di lui.^";
           }
           CambiaSupplica();
      }
      CL_MONACO: switch (l) {
        2: print "Ottieni 2 punti concentrazione (tornano a ogni riposo): RAFFICA (due colpi senz'armi come azione bonus), DIFESA (Disimpegno e Schivata) e VENTO (Disimpegno e Scatto). DISIMPEGNATI e SCATTA da soli sono azioni bonus gratuite. La tua velocità aumenta di 3 metri. Metabolismo straordinario: una volta per riposo lungo, all'iniziativa, recuperi i punti e un po' di PF.^";
        3: print "Deviare attacchi: con la reazione riduci di 1d10 + Destrezza + livello i danni di un colpo e, se li annulli, puoi rispedirlo al mittente.^";
        4: print "Caduta lenta: riduci di ", 5 * p_level, " i danni delle cadute.^";
        5: print "Ottieni Attacco extra e Colpo stordente; il dado delle Arti marziali sale a d8.^";
        6: print "Colpi potenziati: i tuoi colpi senz'armi possono infliggere danni da forza. La tua velocità aumenta ancora.^";
           switch (p_sub) {
             1: sub_uses = WisMod1(); print "Integrità del corpo: RISANA ti cura come azione bonus (", sub_uses, " usi per riposo lungo).^";
             2: print "Passo d'ombra: BALZO <nemico> ti porta accanto a lui attraverso le ombre, e il tuo prossimo attacco ha vantaggio.^";
             3: print "Esplosione elementale: ESPLOSIONE <nemico> (2 punti) investe un'intera area con 3d8 danni.^";
             4: print "Tocco del medico: la Mano del dolore avvelena e RISANA elimina il veleno.^";
           }
      }
    }
];

[ CarMod1  m; m = AbilMod(CAR); if (m < 1) m = 1; return m; ];

! Usi della sottoclasse dopo un riposo lungo (e quando la si sceglie)
[ RisorseClassi;
    switch (p_class) {
      CL_RANGER: if (p_sub == 3) sub_uses = WisMod1();
      CL_WARLOCK:
        if (p_sub == 1 && p_level >= 6) sub_uses = CarMod1();
        if (p_sub == 2) sub_uses = CarMod1();
        if (p_sub == 3) sub_dice = 1 + p_level;
      CL_MONACO: if (p_sub == 1 && p_level >= 6) sub_uses = WisMod1();
    }
];
[ RiposoLungoClassi;
    ki_left = 0; if (p_class == CL_MONACO && p_level >= 2) ki_left = p_level;
    metab_ok = 1; scaltr_ok = 1; legame_ok = 1; preda_ok = 1;
    marca_free = 2; if (p_level >= 5) marca_free = 3;
    remove bacche_benefiche;
];
[ RiposoBreveClassi  i n;
    preda_ok = 1; legame_ok = 1;
    if (p_class == CL_MONACO && ki_left < p_level && p_level >= 2) { ki_left = p_level; print "Recuperi i punti concentrazione. "; }
    if (p_class == CL_WARLOCK) {
        for (i = 1 : i <= 3 : i++) if (slot_cur-->i < slot_max-->i) { slot_cur-->i = slot_max-->i; n = 1; }
        if (n) print "Il tuo patrono ti restituisce gli slot incantesimo. ";
    }
];

[ SlotClassi l;
    switch (p_class) {
      CL_RANGER:
        switch (l) {
          1, 2: slot_max-->1 = 2;
          3, 4: slot_max-->1 = 3;
          default: slot_max-->1 = 4; slot_max-->2 = 2;
        }
      CL_WARLOCK:
        switch (l) {
          1: slot_max-->1 = 1;
          2: slot_max-->1 = 2;
          3, 4: slot_max-->2 = 2;
          default: slot_max-->3 = 2;
        }
    }
];

[ ImparaClassi;
    if (p_class == CL_RANGER) {
        give sp_marchio conosciuto; give sp_curaferite conosciuto; give sp_intrappolante conosciuto;
        if (p_level >= 2) give sp_passoveloce conosciuto;
        if (p_level >= 3) {
            give sp_bacche conosciuto;
            if (p_sub == 3) give sp_camuffare conosciuto;
            if (p_sub == 4) give sp_charme conosciuto;
        }
        if (p_level >= 4) give sp_saltare conosciuto;
        if (p_level >= 5) {
            give sp_aiuto conosciuto; give sp_armamagica conosciuto; give sp_ristorare conosciuto;
            give sp_traccia conosciuto; give sp_spine conosciuto;
            if (p_sub == 3) give sp_truccocorda conosciuto;
            if (p_sub == 4) give sp_passo conosciuto;
        }
    }
    if (p_class == CL_WARLOCK) {
        give sp_deflagra conosciuto; give sp_toccogelido conosciuto; give sp_manomagica conosciuto;
        give sp_sortilegio conosciuto; give sp_intimorire conosciuto;
        if (p_level >= 2) { give sp_protmale conosciuto; give sp_charme conosciuto; }
        if (p_level >= 3) {
            give sp_frantumare conosciuto; give sp_immagini conosciuto; give sp_invisibile conosciuto;
            give sp_blocca conosciuto; give sp_oscurita conosciuto; give sp_passo conosciuto;
            switch (p_sub) {
              1: give sp_manibruc conosciuto; give sp_raggiorov conosciuto;
              2: give sp_luminescenza conosciuto; give sp_sonno conosciuto;
              3: give sp_fiammasacra conosciuto; give sp_luce conosciuto; give sp_curaferite conosciuto;
                 give sp_dardotrac conosciuto; give sp_aiuto conosciuto; give sp_ristorare conosciuto;
              4: give sp_sussurri conosciuto; give sp_risata conosciuto;
            }
        }
        if (p_level >= 5) { give sp_vampiro conosciuto; if (p_sub == 1) give sp_palla conosciuto; }
        if (suppliche & SU_OMBRE) give sp_armagica conosciuto;
        if (suppliche & SU_VIGORE) give sp_falsavita conosciuto;
        if (suppliche & SU_MASCHERA) give sp_camuffare conosciuto;
        if (suppliche & SU_BALZO) give sp_saltare conosciuto;
    }
];

[ EquipaggiaClassi;
    switch (p_class) {
      CL_RANGER:
        move cuoio_borchiato to player; give cuoio_borchiato worn; move spada_corta to player; move scimitarra to player;
        move arco_lungo to player; give spada_corta padroneggiata; give arco_lungo padroneggiata; p_gold = 7;
        return spada_corta;
      CL_WARLOCK:
        move cuoio to player; give cuoio worn; move bastone to player; move pugnale to player; move amuleto_patrono to player; p_gold = 15;
        if (suppliche & SU_LAMA) return lama_patto;
        return pugnale;
      CL_MONACO:
        move bastone to player; move pugnale to player; p_gold = 11;
        return bastone;
    }
    return 0;
];

! --------------------------------------------------------------------------
!  Warlock: suppliche occulte
! --------------------------------------------------------------------------
Constant SU_OMBRE = 1;   Constant SU_MENTE = 2;    Constant SU_LAMA = 4;     Constant SU_AGONIA = 8;
Constant SU_RESPINGE = 16; Constant SU_VIGORE = 32; Constant SU_VISTA = 64;  Constant SU_MASCHERA = 128;
Constant SU_BALZO = 256; Constant SU_ASSETATA = 512; Constant SU_PUNIZIONE = 1024;
Constant NUM_SUPPLICHE = 11;

[ Supplica b; if (p_class ~= CL_WARLOCK) rfalse; if (suppliche & b) rtrue; rfalse; ];

[ NomeSupplica i;
    switch (i) {
      1: print "Armatura delle ombre"; 2: print "Mente occulta"; 3: print "Patto della lama"; 4: print "Deflagrazione agonizzante";
      5: print "Deflagrazione respingente"; 6: print "Vigore immondo"; 7: print "Vista del diavolo"; 8: print "Maschera dei molti volti";
      9: print "Balzo ultraterreno"; 10: print "Lama assetata"; 11: print "Punizione occulta";
    }
];
[ DescrSupplica i;
    switch (i) {
      1: print "lanci Armatura magica su di te senza spendere slot";
      2: print "vantaggio ai TS su Costituzione per mantenere la concentrazione";
      3: print "evochi una lama del patto; con le armi da mischia sei competente e usi il Carisma";
      4: print "aggiungi il Carisma ai danni di Deflagrazione occulta";
      5: print "ogni raggio di Deflagrazione occulta spinge via il bersaglio di 3 metri";
      6: print "lanci Falsa vita senza spendere slot, sempre con il massimo dei PF temporanei";
      7: print "vedi al buio, anche nell'oscurità magica (dentro la tua Oscurità attacchi con vantaggio)";
      8: print "lanci Camuffare se stesso senza spendere slot";
      9: print "lanci Saltare senza spendere slot";
      10: print "due attacchi con l'azione Attacco, con l'arma del patto";
      11: print "una volta per turno spendi uno slot per danni da forza extra con l'arma del patto, e butti a terra il nemico";
    }
];
[ BitSupplica i; return PowerOfTwo(i - 1); ];
[ SupplicaDisponibile i;
    if (suppliche & BitSupplica(i)) rfalse;
    if (i >= 4 && p_level < 2) rfalse;
    if (i >= 10) { if (p_level < 5) rfalse; if ((suppliche & SU_LAMA) == 0) rfalse; }
    rtrue;
];
[ ContaSuppliche  i n; for (i = 1 : i <= NUM_SUPPLICHE : i++) if (suppliche & BitSupplica(i)) n++; return n; ];

[ PrendiSupplica i;
    suppliche = suppliche | BitSupplica(i);
    print "Nuova supplica: "; NomeSupplica(i); print ".^";
    if (i == 3) { move lama_patto to player; print "Una lama nera prende forma nella tua mano: è la tua lama del patto.^"; }
    if (i == 7) AggiornaLuce();
    ImparaClassi();
];

[ ScegliUnaSupplica  i n c;
    for (i = 1 : i <= NUM_SUPPLICHE : i++) if (SupplicaDisponibile(i)) {
        n++; print n, ") "; NomeSupplica(i); print ": "; DescrSupplica(i); new_line;
    }
    c = ReadNumber(1, n); n = 0;
    for (i = 1 : i <= NUM_SUPPLICHE : i++) if (SupplicaDisponibile(i)) { n++; if (n == c) break; }
    PrendiSupplica(i);
];
[ ScegliSuppliche quante;
    while (ContaSuppliche() < quante) {
        print "^SUPPLICHE OCCULTE - scegline una (ne avrai ", quante, "):^";
        ScegliUnaSupplica();
    }
];
! Salendo di livello si può sostituire una supplica (non quella da cui dipendono le altre)
[ CambiaSupplica  i n c;
    print "[Vuoi sostituire una delle tue suppliche occulte? (sì/no)] ";
    if (YesOrNo() == 0) return;
    print "Quale abbandoni?^";
    for (i = 1 : i <= NUM_SUPPLICHE : i++) if (suppliche & BitSupplica(i)) { n++; print n, ") "; NomeSupplica(i); new_line; }
    c = ReadNumber(1, n); n = 0;
    for (i = 1 : i <= NUM_SUPPLICHE : i++) if (suppliche & BitSupplica(i)) { n++; if (n == c) break; }
    if (i == 3 && (suppliche & (SU_ASSETATA | SU_PUNIZIONE))) { print "Le altre suppliche della lama dipendono da questa: non puoi abbandonarla.^"; return; }
    suppliche = suppliche - BitSupplica(i);
    switch (i) {
      1: give sp_armagica ~conosciuto; 6: give sp_falsavita ~conosciuto;
      8: give sp_camuffare ~conosciuto; 9: give sp_saltare ~conosciuto;
      3: if (arma_impugnata == lama_patto) arma_impugnata = 0; remove lama_patto;
    }
    print "Scegli la nuova supplica:^";
    ScegliUnaSupplica();
    AggiornaLuce();
];

[ StampaSuppliche  i n;
    for (i = 1 : i <= NUM_SUPPLICHE : i++) if (suppliche & BitSupplica(i)) { if (n) print ", "; NomeSupplica(i); n++; }
];
[ SupplicheSub  i;
    if (p_class ~= CL_WARLOCK) "Solo un warlock conosce le suppliche occulte.";
    print "Le tue suppliche occulte:^";
    for (i = 1 : i <= NUM_SUPPLICHE : i++) if (suppliche & BitSupplica(i)) { print "  "; NomeSupplica(i); print " - "; DescrSupplica(i); new_line; }
];

Arma lama_patto "lama del patto"
  with name 'lama' 'patto' 'nera',
       description [; self.Arma::description(); "Finché segui il Patto della lama, con ogni arma da mischia sei competente e usi il Carisma; se il nemico resiste al danno dell'arma, il colpo diventa radiante, psichico o necrotico."; ],
       dmg_n 1, dmg_d 8, dmg_t DT_TAGLIENTE, wprops WP_VERSATILE | WP_GUERRA, vers_d 10, mastery MA_PROSC
  has  female;

Object amuleto_patrono "amuleto del patrono"
  with name 'amuleto' 'patrono' 'focus',
       description "Un amuleto freddo al tatto, inciso con il segno del tuo patrono: è il focus dei tuoi incantesimi.";

Arma arco_lungo "arco lungo"
  with name 'arco' 'lungo',
       dmg_n 1, dmg_d 8, dmg_t DT_PERFORANTE, wprops WP_DISTANZA | WP_DUEMANI | WP_GUERRA | WP_PESANTE, mastery MA_LENTEZZA;

Armatura cuoio_borchiato "armatura di cuoio borchiato"
  with name 'armatura' 'cuoio' 'borchiato', ca_base 12, ca_dexmax (-1), ca_tipo 1
  has  female;

! L'arma del patto: qualunque arma da mischia che il warlock impugna
[ ArmaPatto w;
    if (w == 0) rfalse;
    if (Supplica(SU_LAMA) == 0) rfalse;
    if (w.wprops & WP_DISTANZA) rfalse;
    rtrue;
];
[ ResisteA tgt t  b; b = PowerOfTwo(t); if (tgt.mimm & b) rtrue; if (tgt.mres & b) rtrue; rfalse; ];
! Il tipo di danno di un colpo con l'arma: la lama del patto aggira le resistenze
[ TipoDannoArma w tgt;
    if (ArmaPatto(w) == 0) return w.dmg_t;
    if (ResisteA(tgt, w.dmg_t) == 0) return w.dmg_t;
    if (ResisteA(tgt, DT_RADIANTE) == 0) return DT_RADIANTE;
    if (ResisteA(tgt, DT_PSICHICO) == 0) return DT_PSICHICO;
    if (ResisteA(tgt, DT_NECROTICO) == 0) return DT_NECROTICO;
    return w.dmg_t;
];

[ ScaltrezzaSub  l n;
    if (p_class ~= CL_WARLOCK || p_level < 2) "Solo un warlock dal 2° livello conosce questo rito.";
    if (in_combat) "Il rito richiede un minuto di calma: non durante un combattimento.";
    if (scaltr_ok == 0) "Hai già usato Scaltrezza magica: potrai rifarlo dopo un riposo lungo.";
    for (l = 3 : l >= 1 : l--) if (slot_cur-->l < slot_max-->l) break;
    if (l == 0) "Non hai slot incantesimo da recuperare.";
    n = (slot_max-->l + 1) / 2;
    scaltr_ok = 0; slot_cur-->l = slot_cur-->l + n;
    if (slot_cur-->l > slot_max-->l) slot_cur-->l = slot_max-->l;
    print "Per un minuto sussurri le parole che il tuo patrono ti ha insegnato, e il potere ritorna. Slot: "; PrintSlots(); ".";
];

! Mente chiaroveggente (Grande antico, 6°)
[ LegameSub  tgt l;
    if (p_class ~= CL_WARLOCK || p_sub ~= 4 || p_level < 6) "Solo un warlock di 6° livello legato al Grande antico sa stringere un legame di menti.";
    tgt = noun; if (tgt == 0 || ~~(tgt ofclass Mostro)) tgt = FirstHostile();
    if (tgt == 0) "Non c'è nessuna mente ostile, qui.";
    if (legame_ok == 0 && SlotAvailable(1) == 0) "Hai già usato il legame: torna con un riposo, oppure spendendo uno slot incantesimo.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseBonusAction()) rtrue;
    if (legame_ok) legame_ok = 0; else { l = LowestSlot(); SpendSlot(l); print "(Spendi uno slot.) "; }
    print "Allunghi il pensiero verso ", (the) tgt, ". ";
    if (MonsterSave(tgt, SAG, SpellDC(), 0)) print "La sua mente ti respinge.^";
    else { legame_m = tgt; print "Ora ne anticipi ogni mossa: i suoi attacchi avranno svantaggio, i tuoi vantaggio.^"; }
    AfterCombatCommand();
];

! --------------------------------------------------------------------------
!  Monaco
! --------------------------------------------------------------------------
! Arti marziali e Difesa senza armatura valgono solo senza armatura e senza scudo
[ MonacoLibero  o;
    if (p_class ~= CL_MONACO) rfalse;
    if (ScudoImbracciato()) rfalse;
    objectloop (o in player) if (o ofclass Armatura && o has worn) rfalse;
    rtrue;
];
! Armi da monaco: semplici da mischia, o da guerra e leggere
[ ArmaMonaco w;
    if (w == 0) rtrue;
    if (w.wprops & WP_DISTANZA) rfalse;
    if ((w.wprops & WP_GUERRA) == 0) rtrue;
    if (w.wprops & WP_LEGGERA) rtrue;
    rfalse;
];
[ DadoMarziale; if (p_level >= 5) return 8; return 6; ];
[ CdMonaco; return 8 + ProfBonus() + AbilMod(SAG); ];
[ SpendiKi n;
    if (ki_left < n) {
        print "Non hai abbastanza punti concentrazione (ne hai ", ki_left, "): tornano con un riposo breve o lungo.^"; rfalse;
    }
    rtrue;
];

! Con la Sintonia elementale i colpi senz'armi arrivano a 4,5 metri
[ PortataElementi w tgt; if (w == 0 && elementi_on && tgt.mdist <= 15) rtrue; rfalse; ];

! Un colpo senz'armi contro tgt (o contro un altro nemico, se è già caduto). Restituisce il bersaglio, 0 se non c'è o non si raggiunge
[ ColpoMonaco tgt;
    if (deadflag || p_hp == 0) return 0;
    if (tgt == 0 || tgt.mhp <= 0 || tgt notin location) tgt = FirstHostile();
    if (tgt == 0) return 0;
    if (PortataElementi(0, tgt) == 0) { if (~~MoveToTarget(tgt)) return 0; }
    PlayerWeaponAttack(tgt, 0, 0);
    return tgt;
];

[ BersaglioMonaco  tgt;
    tgt = noun; if (tgt == 0 || ~~(tgt ofclass Mostro)) tgt = ultimo_bersaglio;
    if (tgt == 0 || tgt notin location || tgt.mhp <= 0 || tgt has morto) tgt = FirstHostile();
    return tgt;
];
! Il bersaglio si può raggiungere con il movimento che resta?
[ Raggiungibile tgt;
    if (tgt.mdist <= 5 || PortataElementi(0, tgt)) rtrue;
    if (tgt.mdist - 5 <= t_move) rtrue;
    rfalse;
];

[ AssaltoMonaco  tgt;
    if (MonacoLibero() == 0) "Il colpo bonus delle Arti marziali funziona solo senza armatura e senza scudo.";
    tgt = BersaglioMonaco();
    if (tgt == 0) "Non c'è nessuno da colpire.";
    if (~~Provoke(tgt)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (Raggiungibile(tgt) == 0) { print (The) tgt, " è troppo lontan", (genderandnumber) tgt, " per raggiungerl", (genderandnumber) tgt, " con un colpo.^"; rtrue; }
    if (~~UseBonusAction()) rtrue;
    print "(Arti marziali) ";
    ColpoMonaco(tgt);
    AfterCombatCommand(); rtrue;
];

[ RafficaSub  tgt i;
    if (p_class ~= CL_MONACO || p_level < 2) "Solo un monaco dal 2° livello conosce la Raffica di colpi.";
    if (MonacoLibero() == 0) "Le Arti marziali funzionano solo senza armatura e senza scudo.";
    tgt = BersaglioMonaco();
    if (tgt == 0) "Non c'è nessuno da colpire.";
    if (~~Provoke(tgt)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (~~SpendiKi(1)) rtrue;
    if (Raggiungibile(tgt) == 0) { print (The) tgt, " è troppo lontan", (genderandnumber) tgt, ": prima avvicinati (SCATTA o VENTO).^"; rtrue; }
    if (~~UseBonusAction()) rtrue;
    ki_left--; raffica_on = 1;
    print "Raffica di colpi! (Punti concentrazione rimasti: ", ki_left, ")^";
    if (p_sub == 4 && p_level >= 3 && p_hp < p_maxhp) {
        print "[Sostituisci uno dei due colpi con la Mano guaritrice? (sì/no)] ";
        if (YesOrNo()) { i = 1; ManoGuaritrice(); }
    }
    for (: i < 2 : i++) { tgt = ColpoMonaco(tgt); if (tgt == 0) break; }
    raffica_on = 0;
    AfterCombatCommand();
];

[ DifesaPazienteSub;
    if (p_class ~= CL_MONACO || p_level < 2) "Solo un monaco dal 2° livello conosce la Difesa paziente. (Per la normale Schivata scrivi SCHIVATI.)";
    if (~~in_combat) "Non sei in combattimento.";
    if (~~SpendiKi(1)) rtrue;
    if (~~UseBonusAction()) rtrue;
    ki_left--;
    p_cond = p_cond | PC_DISIMPEGNO | PC_SCHIVATA;
    print "Difesa paziente: ti disimpegni e ti concentri sulla difesa. Fino al tuo prossimo turno gli attacchi contro di te hanno svantaggio. (Punti concentrazione rimasti: ", ki_left, ")^";
    AfterCombatCommand();
];

[ VentoSub;
    if (p_class ~= CL_MONACO || p_level < 2) "Solo un monaco dal 2° livello conosce il Passo del vento.";
    if (~~in_combat) "Non sei in combattimento: puoi muoverti liberamente.";
    if (~~SpendiKi(1)) rtrue;
    if (~~UseBonusAction()) rtrue;
    ki_left--;
    p_cond = p_cond | PC_DISIMPEGNO; t_move = t_move + 30 + VelocitaClassi();
    print "Passo del vento: corri senza che nessuno riesca a sfiorarti. Hai altri ", (Metri) 30 + VelocitaClassi(), " metri di movimento e puoi allontanarti senza attacchi di opportunità. (Punti concentrazione rimasti: ", ki_left, ")^";
    AfterCombatCommand();
];

! Ombra
[ OmbraSub;
    if (p_class ~= CL_MONACO || p_sub ~= 2 || p_level < 3) "Solo un Guerriero dell'Ombra sa evocare le tenebre.";
    if (conc_spell == sp_oscurita) "Le ombre ti avvolgono già.";
    if (~~in_combat) "Non c'è nessuno da ingannare con le ombre.";
    if (~~SpendiKi(1)) rtrue;
    if (~~UseAction()) rtrue;
    ki_left--;
    StartConcentration(sp_oscurita, 0);
    print "Le ombre si addensano attorno a te: i nemici non ti vedono, ma tu vedi loro. (Svantaggio ai loro attacchi, vantaggio ai tuoi. Punti concentrazione rimasti: ", ki_left, ")^";
    AfterCombatCommand();
];
[ BalzoSub  tgt o;
    if (p_class ~= CL_MONACO || p_sub ~= 2 || p_level < 6) "Solo un Guerriero dell'Ombra di 6° livello sa muoversi da un'ombra all'altra.";
    tgt = BersaglioMonaco();
    if (in_combat == 0 || tgt == 0) "Non c'è nessun nemico da sorprendere.";
    if (~~UseBonusAction()) rtrue;
    objectloop (o ofclass Mostro) if (o ~= tgt && Bersagliabile(o) && o.mdist <= 5 && tgt.mdist > 5) o.mdist = tgt.mdist;
    tgt.mdist = 5; p_cond = p_cond | PC_MIRA;
    print "Entri in un'ombra ed esci da un'altra, accanto ", (arta) tgt, ": il tuo prossimo attacco ha vantaggio.^";
    AfterCombatCommand();
];

! Elementi
[ TipoElemento k; switch (k) { 1: return DT_ACIDO; 2: return DT_FREDDO; 3: return DT_FULMINE; 4: return DT_FUOCO; } return DT_TUONO; ];
[ ElementiSub;
    if (p_class ~= CL_MONACO || p_sub ~= 3 || p_level < 3) "Solo un Guerriero degli Elementi può entrare in sintonia con gli elementi.";
    if (~~in_combat) "Aspetta il momento della battaglia: l'energia non dura a lungo.";
    if (~~CanAct()) rtrue;
    if (elementi_on == 0) { if (~~SpendiKi(1)) rtrue; ki_left--; }
    print "Quale elemento?^1) Acido  2) Freddo  3) Fulmine  4) Fuoco  5) Tuono^";
    elementi_on = TipoElemento(ReadNumber(1, 5));
    "L'energia elementale ti percorre le braccia: i tuoi colpi senz'armi infliggono danni ", (PrintDmgType) elementi_on, " e arrivano a 4,5 metri. (ELEMENTI per cambiare tipo. Punti concentrazione rimasti: ", ki_left, ")";
];
[ EsplosioneSub  tgt o t n;
    if (p_class ~= CL_MONACO || p_sub ~= 3 || p_level < 6) "Solo un Guerriero degli Elementi di 6° livello può scatenare un'esplosione elementale.";
    tgt = BersaglioMonaco();
    if (tgt == 0) "Non c'è nessun nemico da investire.";
    if (~~EnsureCombat()) rtrue;
    if (~~SpendiKi(2)) rtrue;
    if (~~UseAction()) rtrue;
    ki_left = ki_left - 2;
    print "Quale elemento?^1) Acido  2) Freddo  3) Fulmine  4) Fuoco  5) Tuono^";
    t = TipoElemento(ReadNumber(1, 5)); t_attacked = 1;
    print "Una sfera di energia esplode attorno ", (arta) tgt, "!^";
    objectloop (o ofclass Mostro) if (Bersagliabile(o) && DistanzaTra(o, tgt) <= 20) {
        give o ~ignaro; n = TiraMostra(3, DadoMarziale(), 0);
        if (MonsterSave(o, DES, CdMonaco(), 0)) n = n / 2;
        DamageMonster(o, n, t, 0); new_line;
    }
    AfterCombatCommand();
];

! RISANA: Integrità del corpo, Mano guaritrice (monaco), Luce curatrice (warlock Celestiale)
[ ManoGuaritrice  n;
    n = TiraMostra(1, DadoMarziale(), AbilMod(SAG)); if (n < 1) n = 1;
    HealPlayer(n);
    print "Le tue mani si scaldano e le ferite si chiudono: +", n, " PF (", (PrintHP) 0, ").";
    if (p_level >= 6 && (p_cond & PC_AVVELENATO)) { p_cond = p_cond & (~PC_AVVELENATO); print " Anche il veleno svanisce."; }
    new_line;
];
[ RisanaSub  n k;
    if (p_hp >= p_maxhp) { if (~~(p_class == CL_MONACO && p_sub == 4 && p_level >= 6 && (p_cond & PC_AVVELENATO))) "Non sei ferito."; }
    if (p_class == CL_MONACO && p_sub == 1 && p_level >= 6) {
        if (sub_uses == 0) "Hai esaurito gli usi di Integrità del corpo.";
        if (~~UseBonusAction()) rtrue;
        sub_uses--; n = TiraMostra(1, DadoMarziale(), AbilMod(SAG)); if (n < 1) n = 1;
        HealPlayer(n);
        print "Respiri a fondo e il corpo si rimette in sesto: +", n, " PF (", (PrintHP) 0, "). Usi rimasti: ", sub_uses, ".^";
        AfterCombatCommand(); rtrue;
    }
    if (p_class == CL_MONACO && p_sub == 4 && p_level >= 3) {
        if (~~SpendiKi(1)) rtrue;
        if (~~UseAction()) rtrue;
        ki_left--; ManoGuaritrice();
        AfterCombatCommand(); rtrue;
    }
    if (p_class == CL_WARLOCK && p_sub == 3 && p_level >= 3) {
        if (sub_dice == 0) "La riserva della Luce curatrice è esaurita.";
        if (~~CanAct()) rtrue;
        if (in_combat && t_bonus == 0) "Hai già usato l'azione bonus in questo turno.";
        k = CarMod1(); if (k > sub_dice) k = sub_dice;
        if (k > 1) { print "Quanti dadi spendi (1-", k, ", riserva ", sub_dice, "d6)? "; k = ReadNumber(1, k); }
        if (~~UseBonusAction()) rtrue;
        sub_dice = sub_dice - k; n = TiraMostra(k, 6, 0);
        HealPlayer(n);
        print "Una luce dorata ti avvolge: +", n, " PF (", (PrintHP) 0, "). Riserva: ", sub_dice, "d6.^";
        AfterCombatCommand(); rtrue;
    }
    "Non possiedi un potere del genere.";
];

! All'inizio di un combattimento: Metabolismo straordinario
[ InizioCombattimentoClassi  n;
    bestia_carica = 1;
    if (p_class ~= CL_MONACO || p_level < 2 || metab_ok == 0) return;
    if (ki_left * 2 > p_level && p_hp * 2 > p_maxhp) return;
    print "[Usi Metabolismo straordinario per recuperare tutti i punti concentrazione e 1d", DadoMarziale(), "+", p_level, " PF? (sì/no)] ";
    if (YesOrNo() == 0) return;
    metab_ok = 0; ki_left = p_level;
    n = TiraMostra(1, DadoMarziale(), p_level); HealPlayer(n);
    print "Un respiro, e sei di nuovo pronto: ", ki_left, " punti concentrazione, ", (PrintHP) 0, ".^";
];

! Danni di una caduta: Caduta lenta
[ ECaduta t;
    if (WordInProperty('fossa', t, name)) rtrue;
    if (WordInProperty('botola', t, name)) rtrue;
    if (WordInProperty('buca', t, name)) rtrue;
    rfalse;
];
[ CadutaLenta t n;
    if (p_class ~= CL_MONACO || p_level < 4) return n;
    if (ECaduta(t) == 0) return n;
    n = n - 5 * p_level; if (n < 0) n = 0;
    print "(Caduta lenta: ", 5 * p_level, " danni in meno) ";
    if (n == 0) print "Atterri in piedi, illeso.^";
    return n;
];

! --------------------------------------------------------------------------
!  Ranger
! --------------------------------------------------------------------------
[ PredaSub;
    if (p_class ~= CL_RANGER || p_sub ~= 1 || p_level < 3) "Solo un ranger Cacciatore sceglie la sua preda.";
    print "Preda del cacciatore: "; NomePreda();
    if (preda_ok == 0 || in_combat) ". Potrai cambiarla dopo un riposo breve o lungo.";
    print ". Vuoi passare all'altra tecnica? (sì/no) ";
    if (YesOrNo() == 0) "Resti com'eri.";
    preda_ok = 0; preda_tipo = 3 - preda_tipo;
    print "Ora usi: "; NomePreda(); ".";
];
[ NomePreda; if (preda_tipo == 2) print "Devastatore dell'orda"; else print "Sterminatore di colossi"; ];

! Dopo l'azione di Attacco: Devastatore dell'orda, un colpo a un altro nemico vicino al primo
[ AttaccoOrda primo w ranged  o altro;
    if (p_class ~= CL_RANGER || p_sub ~= 1 || preda_tipo ~= 2 || p_level < 3 || t_orda) return;
    if (deadflag || p_hp == 0 || in_combat == 0) return;
    objectloop (o ofclass Mostro)
        if (altro == 0 && o ~= primo && Bersagliabile(o) && DistanzaTra(o, primo) <= 5 && (ranged || o.mdist <= 5)) altro = o;
    if (altro == 0) return;
    t_orda = 1;
    print "^(Devastatore dell'orda) ";
    PlayerWeaponAttack(altro, w, 0);
];

! La bestia primordiale
[ BestiaSub  tgt;
    if (p_class ~= CL_RANGER || p_sub ~= 2 || p_level < 3) "Solo un Signore delle bestie ha un compagno primordiale.";
    tgt = BersaglioMonaco();
    if (tgt == 0) "La bestia fiuta l'aria e ti guarda: qui non c'è nessuno da attaccare.";
    if (~~Provoke(tgt)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseBonusAction()) rtrue;
    BestiaAttacca(tgt);
    AfterCombatCommand();
];
[ BestiaAttacca tgt  r tot hit n c;
    hit = SpellAttackBonus(); r = random(20); tot = r + hit;
    print "La tua bestia primordiale si avventa contro ", (the) tgt, ": d20 (", r, ") ", (PrintSigned) hit, " = ", tot, " contro CA ", tgt.mac;
    if (r ~= 20 && (r == 1 || tot < tgt.mac)) { print ": mancato!^"; return; }
    print ": colpito! ";
    c = (r == 20);
    n = TiraMostra(1 + c, 8, 2 + AbilMod(SAG));
    if (bestia_carica) { print "(carica) "; n = n + TiraMostra(1 + c, 6, 0); }
    DamageMonster(tgt, n, DT_CONTUNDENTE, c);
    if (bestia_carica && tgt.mhp > 0) { tgt.mcond = tgt.mcond | MC_PRONO; print (The) tgt, " finisce a terra! "; }
    bestia_carica = 0;
    new_line;
];
[ FineTurnoClassi  o;
    if (p_class == CL_RANGER && p_sub == 2 && p_level >= 3 && t_bonus && p_hp > 0 && deadflag == 0) {
        o = FirstHostile();
        if (o) { t_bonus = 0; new_line; BestiaAttacca(o); }
    }
];

! Sapienza del cacciatore: le difese del nemico marchiato
[ DifeseMostro m  t n b;
    for (t = 1 : t <= 13 : t++) {
        b = PowerOfTwo(t);
        if (m.mimm & b) { if (n) print ", "; print "immune ai danni ", (PrintDmgType) t; n++; }
        if (m.mres & b) { if (n) print ", "; print "resistente ai danni ", (PrintDmgType) t; n++; }
        if (m.mvul & b) { if (n) print ", "; print "vulnerabile ai danni ", (PrintDmgType) t; n++; }
    }
    if (n == 0) print "nessuna difesa particolare";
];

Object bacche_benefiche "bacche benefiche"
  with name 'bacche' 'bacca' 'benefiche' 'benefica', quanti 0,
       description [; "Bacche rosse e lucide: ne restano ", self.quanti, ". Ognuna fa recuperare 1 PF. In combattimento mangiarne una è un'azione bonus (MANGIA BACCHE); con calma ne mangi quante te ne servono."; ],
       usa [; <<Eat self>>; ],
       before [ n;
         Eat:
           if (p_hp >= p_maxhp) "Non sei ferito: meglio conservarle.";
           n = 1;
           if (in_combat) { if (~~UseBonusAction()) rtrue; }
           else { n = p_maxhp - p_hp; if (n > self.quanti) n = self.quanti; }
           self.quanti = self.quanti - n; HealPlayer(n);
           if (n == 1) print "Mangi una bacca: +1 PF ("; else print "Mangi ", n, " bacche: +", n, " PF (";
           print (PrintHP) 0, ").^";
           if (self.quanti == 0) remove self;
           AfterCombatCommand(); rtrue;
       ],
  has  female pluralname;

! --------------------------------------------------------------------------
!  Agganci comuni
! --------------------------------------------------------------------------
! Lanci che non spendono slot: 0 no, 4 uso gratuito, 5 effetto già attivo da rinnovare, 6 a volontà
[ GratisClassi sp;
    if (sp == sp_marchio or sp_sortilegio) {
        if (conc_spell == sp && marca_m == 0) return 5;
        if (sp == sp_marchio && p_class == CL_RANGER && marca_free > 0) return 4;
        return 0;
    }
    if (sp == sp_vampiro && conc_spell == sp) return 5;
    if (p_class ~= CL_WARLOCK) return 0;
    if (sp == sp_passo && p_sub == 2 && p_level >= 3 && sub_uses > 0) return 4;
    if (sp == sp_armagica && Supplica(SU_OMBRE)) return 6;
    if (sp == sp_falsavita && Supplica(SU_VIGORE)) return 6;
    if (sp == sp_camuffare && Supplica(SU_MASCHERA)) return 6;
    if (sp == sp_saltare && Supplica(SU_BALZO)) return 6;
    return 0;
];
[ PagaGratis sp codice;
    if (codice == 6) { print "(Supplica occulta) "; return; }
    if (codice == 5) return;
    if (sp == sp_marchio) { marca_free--; print "(Nemico prescelto: lancio gratuito, ne restano ", marca_free, ") "; }
    if (sp == sp_passo) { sub_uses--; print "(Movimenti del folletto: usi rimasti ", sub_uses, ") "; }
];

! Incantesimi che durano ore: la concentrazione non finisce con il combattimento
[ DuraOltre sp; if (sp == sp_marchio or sp_sortilegio or sp_traccia) rtrue; rfalse; ];

[ VedeOscurita;
    if (p_class == CL_MONACO && p_sub == 2) rtrue;
    return Supplica(SU_VISTA);
];

! Vantaggio del PG contro tgt, con le armi e con gli incantesimi
[ AdvClassi tgt  n;
    if (tgt.mcond & MC_STORDITO) n++;
    if (legame_m && legame_m == tgt) n++;
    if (conc_spell == sp_oscurita) { if (VedeOscurita()) n++; }
    return n;
];
! Svantaggio di un mostro che attacca il PG
[ AdvMostroClassi m  n;
    if (legame_m && legame_m == m) n--;
    if (conc_spell == sp_oscurita) { if (VedeOscurita()) n--; }
    return n;
];

[ VelocitaClassi  v;
    if (p_class == CL_MONACO && p_level >= 2) { if (MonacoLibero()) { v = 10; if (p_level >= 6) v = 15; } }
    if (p_class == CL_RANGER && p_level >= 6) v = 10;
    if (p_class == CL_RANGER && p_sub == 3 && p_level >= 3 && combat_round == 1) v = v + 10;    ! Balzo silente
    return v;
];

[ InizioTurnoClassi;
    t_stordente = 0; t_dolore = 0; t_spinta = 0; t_punocc = 0; t_colosso = 0; t_orda = 0; t_terribile = 0; t_fatato = 0;
];

[ AzzeraClassi;
    marca_m = 0; legame_m = 0; elementi_on = 0; raffica_on = 0; intr_m = 0; risata_m = 0;
];

[ MorteClassi m  n;
    if (marca_m == m) {
        marca_m = 0;
        if (conc_spell == sp_marchio or sp_sortilegio) print "(Con un'azione bonus puoi spostare ", (name) conc_spell, " su un altro nemico, senza spendere slot.)^";
    }
    if (legame_m == m) legame_m = 0;
    if (p_class == CL_WARLOCK && p_sub == 1 && p_level >= 3) {
        n = CarMod1() + p_level;
        if (AbilMod(CAR) < 1) n = p_level + AbilMod(CAR);
        if (n < 1) n = 1;
        if (n > p_temphp) { p_temphp = n; print "(Benedizione dell'oscuro: ", n, " PF temporanei.)^"; }
    }
];

[ FineConcClassi sp;
    if (sp == sp_marchio or sp_sortilegio) marca_m = 0;
    if (sp == sp_intrappolante && intr_m) { intr_m.mcond = intr_m.mcond & (~MC_TRATTENUTO); intr_m = 0; }
    if (sp == sp_risata) risata_m = 0;
];

! Un colpo a segno contro il nemico marchiato o maledetto
[ DannoMarca tgt crit  n t;
    if (marca_m == 0 || marca_m ~= tgt || tgt.mhp <= 0) return;
    if (conc_spell == sp_sortilegio) t = DT_NECROTICO; else t = DT_FORZA;
    if (conc_spell == sp_sortilegio) t = TipoIncClassi(tgt, t);
    new_line; print (name) conc_spell, ": ";
    n = TiraMostra(1 + crit, 6, 0);
    DamageMonster(tgt, n, t, crit);
];

! Danni extra che si sommano a quelli dell'arma
[ DanniExtraClassi tgt crit w  b;
    if (w && p_class == CL_RANGER && p_sub == 1 && preda_tipo ~= 2 && p_level >= 3 && t_colosso == 0 && tgt.mhp < tgt.mmaxhp) {
        t_colosso = 1; b = TiraDadi(1 + crit, 8, 0, 24); print " + "; MostraDadi(1 + crit, 8, 24); print " Sterminatore di colossi";
    }
    return b;
];

! Dopo i danni di un attacco: danni con un tipo proprio, scelte e condizioni
[ DopoColpoClassi tgt crit w  k n s;
    DannoMarca(tgt, crit);
    if (p_class == CL_RANGER && w && tgt.mhp > 0) {
        if (p_sub == 4 && p_level >= 3 && t_fatato == 0) {
            t_fatato = 1; new_line; print "Colpi terribili: "; n = TiraMostra(1 + crit, 4, 0);
            DamageMonster(tgt, n, DT_PSICHICO, crit);
        }
        if (tgt.mhp > 0 && p_sub == 3 && p_level >= 3 && t_terribile == 0 && sub_uses > 0) {
            print "^[Usi Colpo terribile (+2d6 danni psichici; usi rimasti: ", sub_uses, ")? (sì/no)] ";
            if (YesOrNo()) { t_terribile = 1; sub_uses--; n = TiraMostra(2 + 2 * crit, 6, 0); DamageMonster(tgt, n, DT_PSICHICO, crit); }
        }
        if (tgt.mhp > 0 && conc_spell == 0 && t_bonus && sp_intrappolante has conosciuto && SlotAvailable(1) && (tgt.mcond & MC_TRATTENUTO) == 0) {
            print "^[Usi l'azione bonus e uno slot per Colpo intrappolante (rampicanti che trattengono il nemico)? (sì/no)] ";
            if (YesOrNo()) {
                t_bonus = 0; s = LowestSlot(); SpendSlot(s);
                if (MonsterSave(tgt, FOR, SpellDC(), 0)) print "I rampicanti avvizziscono. ";
                else {
                    StartConcentration(sp_intrappolante, tgt); intr_m = tgt; intr_n = s;
                    tgt.mcond = tgt.mcond | MC_TRATTENUTO;
                    print "Rampicanti spinosi si avvinghiano ", (arta) tgt, "! ";
                }
            }
        }
    }
    if (tgt.mhp > 0 && ArmaPatto(w) && Supplica(SU_PUNIZIONE) && t_punocc == 0 && SlotAvailable(1)) {
        s = LowestSlot(); k = 1 + s;
        print "^[Punizione occulta: spendi uno slot di ", s, "° livello per ", k, "d8 danni da forza e buttare a terra ", (the) tgt, "? (sì/no)] ";
        if (YesOrNo()) {
            t_punocc = 1; SpendSlot(s); n = TiraMostra(k * (1 + crit), 8, 0);
            DamageMonster(tgt, n, DT_FORZA, crit);
            if (tgt.mhp > 0) { tgt.mcond = tgt.mcond | MC_PRONO; print (The) tgt, " cade a terra! "; }
        }
    }
];

! Le tecniche del monaco, dopo che il colpo è stato descritto
[ TecnicheMonaco tgt w crit  n k;
    if (p_class ~= CL_MONACO || tgt.mhp <= 0 || tgt notin location) return;
    if (w == 0 && raffica_on && p_sub == 1 && p_level >= 3) {
        print "[Mano aperta: 0) niente 1) Disorientamento (niente attacchi di opportunità) 2) Rovesciamento (TS Destrezza o a terra) 3) Spinta (TS Forza o via di 4,5 m)] ";
        k = ReadNumber(0, 3);
        switch (k) {
          1: scosso = tgt; print (The) tgt, " perde il ritmo: puoi allontanarti senza che ti colpisca.^";
          2: if (MonsterSave(tgt, DES, CdMonaco(), 0)) new_line;
             else { tgt.mcond = tgt.mcond | MC_PRONO; print (The) tgt, " finisce a terra!^"; }
          3: if (MonsterSave(tgt, FOR, CdMonaco(), 0)) new_line;
             else { tgt.mdist = tgt.mdist + 15; print (The) tgt, " vola all'indietro!^"; }
        }
    }
    if (w == 0 && elementi_on && t_spinta == 0) {
        t_spinta = 1;
        print "[Energia elementale: 0) niente 1) lo respingi di 3 m 2) lo attiri di 3 m (TS Forza)] ";
        k = ReadNumber(0, 2);
        if (k) {
            if (MonsterSave(tgt, FOR, CdMonaco(), 0)) print (The) tgt, " tiene la posizione.^";
            else {
                if (k == 1) { tgt.mdist = tgt.mdist + 10; print (The) tgt, " è scagliat", (genderandnumber) tgt, " indietro.^"; }
                else { tgt.mdist = tgt.mdist - 10; if (tgt.mdist < 5) tgt.mdist = 5; print (The) tgt, " è trascinat", (genderandnumber) tgt, " verso di te.^"; }
            }
        }
    }
    if (w == 0 && p_sub == 4 && p_level >= 3 && t_dolore == 0 && ki_left > 0) {
        print "[Mano del dolore: spendi 1 punto concentrazione (ne hai ", ki_left, ") per 1d", DadoMarziale(), " ", (PrintSigned) AbilMod(SAG), " danni necrotici? (sì/no)] ";
        if (YesOrNo()) {
            t_dolore = 1; ki_left--; n = TiraMostra(1 + crit, DadoMarziale(), AbilMod(SAG)); if (n < 1) n = 1;
            DamageMonster(tgt, n, DT_NECROTICO, crit);
            if (tgt.mhp > 0 && p_level >= 6 && (tgt.mimm & PowerOfTwo(DT_VELENO)) == 0) {
                if (infermo_m && infermo_m ~= tgt) infermo_m.mcond = infermo_m.mcond & (~MC_AVVELENATO);
                tgt.mcond = tgt.mcond | MC_AVVELENATO; infermo_m = tgt; infermo_t = 2;
                print (The) tgt, " è avvelenat", (genderandnumber) tgt, ". ";
            }
            new_line;
            if (tgt.mhp <= 0) return;
        }
    }
    if (p_level >= 5 && ArmaMonaco(w) && t_stordente == 0 && ki_left > 0 && (tgt.mcond & MC_STORDITO) == 0) {
        print "[Colpo stordente: spendi 1 punto concentrazione (ne hai ", ki_left, ")? (sì/no)] ";
        if (YesOrNo()) {
            t_stordente = 1; ki_left--;
            if (MonsterSave(tgt, COS, CdMonaco(), 0)) {
                tgt.mcond = tgt.mcond | MC_RALLENTATO; tgt.vex_t = 1;
                print (The) tgt, " barcolla: è rallentat", (genderandnumber) tgt, " e il tuo prossimo attacco ha vantaggio.^";
            } else { tgt.mcond = tgt.mcond | MC_STORDITO; print (The) tgt, " è stordit", (genderandnumber) tgt, " fino al tuo prossimo turno!^"; }
        }
    }
];

! Quando il PG viene ferito da un attacco: Deviare attacchi
[ DeviaAttacco n  r;
    if (p_class ~= CL_MONACO || p_level < 3 || dmg_attack == 0 || t_reaction == 0 || n <= 0) return n;
    if (dmg_tipo ~= DT_TAGLIENTE or DT_PERFORANTE or DT_CONTUNDENTE) return n;
    print "^[Il colpo ti farebbe ", n, " danni. Usi la reazione per Deviare l'attacco (-1d10 ", (PrintSigned) (AbilMod(DES) + p_level), ")? (sì/no)] ";
    if (YesOrNo() == 0) return n;
    t_reaction = 0;
    r = TiraMostra(1, 10, AbilMod(DES) + p_level);
    n = n - r;
    if (n > 0) { print "Attutisci il colpo. "; return n; }
    print "Devii il colpo a mani nude! ";
    if (ki_left > 0 && dmg_da && dmg_da.mhp > 0 && dmg_da.mdist <= 60) {
        print "^[Spendi 1 punto concentrazione (ne hai ", ki_left, ") per rispedirlo ", (arta) dmg_da, "? (sì/no)] ";
        if (YesOrNo()) {
            ki_left--;
            if (MonsterSave(dmg_da, DES, CdMonaco(), 0)) print (The) dmg_da, " si scansa. ";
            else DamageMonster(dmg_da, TiraMostra(2, DadoMarziale(), AbilMod(DES)), dmg_tipo, 0);
        }
    }
    return 0;
];

! Dopo che un attacco ha ferito il PG: Intimorire infernale, Fuga nebbiosa
[ ReazioniClassi m  s n;
    if (deadflag || p_hp == 0 || in_combat == 0 || t_reaction == 0 || dmg_subito == 0) return;
    if (sp_intimorire has conosciuto && SlotAvailable(1) && m.mhp > 0 && m in location && m.mdist <= 60) {
        s = LowestSlot();
        print "[Usi la reazione e uno slot di ", s, "° livello per Intimorire infernale (", 1 + s, "d10 danni da fuoco)? (sì/no)] ";
        if (YesOrNo()) {
            t_reaction = 0; SpendSlot(s);
            print "Fiamme verdi avvolgono ", (the) m, ". ";
            PreparaBonusIncantesimo(sp_intimorire);
            n = TiraMostra(1 + s, 10, BonusDanni());
            bonus_inc = 0; bonus_inc_once = 0;
            if (MonsterSave(m, DES, SpellDC(), 0)) n = n / 2;
            DamageMonster(m, n, TipoIncClassi(m, DT_FUOCO), 0); new_line;
            return;
        }
    }
    if (p_class == CL_WARLOCK && p_sub == 2 && p_level >= 6 && AnyEngagedActive()) {
        if (sub_uses == 0 && SlotAvailable(2) == 0) return;
        print "[Usi la reazione per la Fuga nebbiosa (Passo velato e 2d10 danni psichici a chi ti sta addosso)? (sì/no)] ";
        if (YesOrNo() == 0) return;
        t_reaction = 0;
        if (sub_uses) sub_uses--; else { for (s = 2 : s <= 3 : s++) if (slot_cur-->s > 0) { SpendSlot(s); break; } }
        MovimentoTerribile();
        print "Svanisci in una nebbia argentea e riappari lontano.^";
        MoveAway(30);
    }
];
[ MovimentoTerribile  o n;
    objectloop (o ofclass Mostro) if (Bersagliabile(o) && o.mdist <= 5) {
        n = TiraMostra(2, 10, 0);
        if (MonsterSave(o, SAG, SpellDC(), 0)) { print (The) o, " resiste al terrore.^"; continue; }
        DamageMonster(o, n, DT_PSICHICO, 0); new_line;
    }
];

! Fortuna dell'oscuro (Immondo, 6°): +1d10 a una prova o a un tiro salvezza fallito
[ FortunaOscuro tot dc  b;
    if (p_class ~= CL_WARLOCK || p_sub ~= 1 || p_level < 6 || sub_uses == 0 || tot + 10 < dc) rfalse;
    print "^[Fortuna dell'oscuro: aggiungi 1d10 (usi rimasti: ", sub_uses, ")? (sì/no)] ";
    if (YesOrNo() == 0) rfalse;
    sub_uses--; b = random(10);
    print "Il tuo patrono sussurra: +", b, " = ", tot + b, ". ";
    return (tot + b >= dc);
];

[ ResisteClassi t; if (t == DT_RADIANTE && p_class == CL_WARLOCK && p_sub == 3 && p_level >= 6) rtrue; rfalse; ];

! Grande antico: danni psichici al posto di un tipo a cui il bersaglio resiste
[ TipoIncClassi tgt t;
    if (p_class ~= CL_WARLOCK || p_sub ~= 4 || p_level < 3) return t;
    if (ResisteA(tgt, t) && ResisteA(tgt, DT_PSICHICO) == 0) return DT_PSICHICO;
    return t;
];

[ BonusIncClassi sp;
    if (p_class ~= CL_WARLOCK) return;
    if (sp == sp_deflagra && Supplica(SU_AGONIA)) bonus_inc = AbilMod(CAR);
    if (p_sub == 3 && p_level >= 6 && (sp == sp_fiammasacra or sp_dardotrac or sp_intimorire)) { bonus_inc = AbilMod(CAR); bonus_inc_once = 1; }
];

! Movimenti del folletto: l'effetto in più di Passo velato
[ DopoIncantesimoClassi sp  n;
    if (sp ~= sp_passo || p_class ~= CL_WARLOCK || p_sub ~= 2 || p_level < 3) return;
    n = TiraMostra(1, 10, 0);
    if (n > p_temphp) p_temphp = n;
    print "Movimento rinvigorente: ", p_temphp, " PF temporanei.^";
];

! Il mostro è trattenuto dai rampicanti, ride o cammina tra le spine
[ InizioTurnoMostroClassi m;
    if (m.mcond & MC_STORDITO) { print "è stordit", (genderandnumber) m, " e non riesce ad agire.^"; rtrue; }
    if (m == risata_m && conc_spell == sp_risata) {
        print "si contorce dalle risate, incapace di agire. ";
        if (MonsterSave(m, SAG, SpellDC(), 0)) { EndConcentration(1); print "Riprende il controllo.^"; } else new_line;
        rtrue;
    }
    if (m == intr_m && conc_spell == sp_intrappolante) {
        print "le spine affondano! ";
        DamageMonster(m, TiraMostra(intr_n, 6, 0), DT_PERFORANTE, 0);
        if (m.mhp <= 0) rtrue;
        if (m.mdist > 5 && m.r_bonus == 0 && MonsterDisabled(m) == 0) {
            print "Cerca di strapparsi i rampicanti di dosso. ";
            if (MonsterSave(m, FOR, SpellDC(), 0)) { EndConcentration(1); print "Ci riesce!^"; } else print "Resta intrappolat", (genderandnumber) m, ".^";
            rtrue;
        }
        print "Poi ";
    }
    rfalse;
];
[ InSpine m  d;
    if (conc_spell ~= sp_spine) rfalse;
    d = m.mdist - spine_c; if (d < 0) d = -d;
    if (d <= 20) rtrue;
    rfalse;
];
[ SpineMovimento m  k;
    if (InSpine(m) == 0) rfalse;
    k = MonsterSpeed(m); if (k > m.mdist - 5) k = m.mdist - 5;
    k = k / 5; if (k < 1) k = 1;
    print "avanza tra le spine! ";
    DamageMonster(m, TiraMostra(2 * k, 4, 0), DT_PERFORANTE, 0);
    if (m.mhp <= 0) rtrue;
    print "Poi ";
    rfalse;
];

! --- Azioni bonus e scheda ----------------------------------------------
[ HaBonusClassi;
    if (BonusMagici()) rtrue;
    if (HostilesHere() == 0) rfalse;
    if (p_class == CL_MONACO) {
        if (p_level >= 2) rtrue;
        if (AnyEngagedActive()) { if (MonacoLibero()) rtrue; }
    }
    if (p_class == CL_RANGER && marca_m == 0 && sp_marchio has conosciuto) { if (GratisClassi(sp_marchio) || SlotAvailable(1)) rtrue; }
    if (p_class == CL_RANGER && p_sub == 2 && p_level >= 3) rtrue;
    if (p_class == CL_WARLOCK) {
        if (marca_m == 0) { if (GratisClassi(sp_sortilegio) || SlotAvailable(1)) rtrue; }
        if (p_sub == 3 && p_level >= 3 && sub_dice > 0 && p_hp < p_maxhp) rtrue;
        if (p_sub == 2 && p_level >= 3 && sub_uses > 0 && AnyEngagedActive()) rtrue;
        if (p_sub == 4 && p_level >= 6 && legame_ok && legame_m == 0) rtrue;
    }
    if (bacche_benefiche in player && p_hp < p_maxhp) rtrue;
    rfalse;
];
[ OpzioniBonusClassi now n;
    if (now) { if (BonusMagici()) n = BonusItem("USA <oggetto magico>", now, 1, n); }
    if (p_class == CL_MONACO) {
        n = BonusItem("ASSALTO (colpo senz'armi)", now, MonacoLibero(), n);
        if (p_level >= 2) {
            n = BonusItem("RAFFICA (1 punto: due colpi)", now, ki_left > 0 && MonacoLibero(), n);
            n = BonusItem("DISIMPEGNATI", now, 1, n);
            n = BonusItem("SCATTA", now, 1, n);
            n = BonusItem("DIFESA (1 punto: Disimpegno e Schivata)", now, ki_left > 0, n);
            n = BonusItem("VENTO (1 punto: Disimpegno e Scatto)", now, ki_left > 0, n);
        }
        if (p_level >= 6 && p_sub == 1) n = BonusItem("RISANA (Integrità del corpo)", now, sub_uses > 0 && p_hp < p_maxhp, n);
        if (p_level >= 6 && p_sub == 2) n = BonusItem("BALZO <nemico> (Passo d'ombra)", now, 1, n);
    }
    if (p_class == CL_RANGER && p_level >= 3 && p_sub == 2) n = BonusItem("BESTIA <nemico> (se non usi l'azione bonus attacca da sola)", now, 1, n);
    if (p_class == CL_WARLOCK) {
        if (p_level >= 3 && p_sub == 3) n = BonusItem("RISANA (Luce curatrice)", now, sub_dice > 0 && p_hp < p_maxhp, n);
        if (p_level >= 6 && p_sub == 4) n = BonusItem("LEGAME <nemico>", now, legame_ok || SlotAvailable(1), n);
    }
    if (bacche_benefiche in player) n = BonusItem("MANGIA BACCHE", now, p_hp < p_maxhp, n);
    return n;
];

! LANCIA … come azione bonus: c'è uno slot (o un lancio gratuito) e l'effetto non è già attivo
[ BonusPronto sp;
    if ((sp == sp_marchio or sp_sortilegio) && conc_spell == sp && marca_m) rfalse;
    if (GratisClassi(sp)) rtrue;
    return SlotAvailable(sp.sp_lvl);
];

[ SchedaClassi;
    switch (p_class) {
      CL_RANGER:
        print "  Nemico prescelto: ", marca_free, " Marchi del cacciatore gratuiti.";
        if (p_level >= 2) print " Esploratore esperto."; if (p_level >= 6) print " Girovago (+3 metri).";
      CL_WARLOCK:
        print "  Suppliche occulte: "; StampaSuppliche(); print " (SUPPLICHE).";
        if (p_level >= 2) { print " Scaltrezza magica: "; if (scaltr_ok) print "disponibile (SCALTREZZA)."; else print "usata."; }
      CL_MONACO:
        print "  Arti marziali (1d", DadoMarziale(), ", ASSALTO come azione bonus). Difesa senza armatura.";
        if (p_level >= 2) {
            print " Punti concentrazione: ", ki_left, "/", p_level, " (RAFFICA, DIFESA, VENTO). Metabolismo straordinario: ";
            if (metab_ok) print "pronto."; else print "usato.";
        }
        if (p_level >= 3) print " Deviare attacchi."; if (p_level >= 4) print " Caduta lenta.";
        if (p_level >= 5) print " Colpo stordente."; if (p_level >= 6) print " Colpi potenziati.";
    }
];
[ PrivilegiClassi;
    switch (p_class) {
      CL_RANGER: switch (p_sub) {
        1: print "Preda del cacciatore: "; NomePreda(); print " (PREDA per cambiarla dopo un riposo). Sapienza del cacciatore.";
        2: print "Compagno primordiale (BESTIA <nemico>).";
        3: print "Imboscata terrificante. Colpo terribile: ", sub_uses, " usi. Vista dell'ombra.";
        4: print "Colpi terribili (1d4 psichici). Fascino ultraterreno (Saggezza nelle prove di Carisma).";
      }
      CL_WARLOCK: switch (p_sub) {
        1: print "Benedizione dell'oscuro."; if (p_level >= 6) print " Fortuna dell'oscuro: ", sub_uses, " usi.";
        2: print "Movimenti del folletto: ", sub_uses, " Passi velati gratuiti."; if (p_level >= 6) print " Fuga nebbiosa.";
        3: print "Luce curatrice: ", sub_dice, "d6 (RISANA)."; if (p_level >= 6) print " Anima radiosa.";
        4: print "Incantesimi psichici."; if (p_level >= 6) { print " Guerriero chiaroveggente (LEGAME): "; if (legame_ok) print "pronto."; else print "usato."; }
      }
      CL_MONACO: switch (p_sub) {
        1: print "Tecnica della Mano aperta (con RAFFICA)."; if (p_level >= 6) print " Integrità del corpo: ", sub_uses, " usi (RISANA).";
        2: print "Arti dell'ombra (OMBRA)."; if (p_level >= 6) print " Passo d'ombra (BALZO).";
        3: print "Sintonia elementale (ELEMENTI)."; if (p_level >= 6) print " ESPLOSIONE elementale.";
        4: print "Mano guaritrice (RISANA), Mano del dolore."; if (p_level >= 6) print " Tocco del medico.";
      }
    }
];

! ==========================================================================
!  Incantesimi
! ==========================================================================
Incantesimo sp_deflagra "Deflagrazione occulta" Grimorio
  with name 'deflagrazione' 'occulta',
       sp_target TG_NEMICO,
       sp_desc "trucchetto, azione. Un raggio crepitante: attacco con incantesimo a distanza, 1d10 danni da forza. Dal 5° livello i raggi sono due, ognuno con il suo tiro.",
       cast [ tgt  i k;
           k = CantripDice();
           for (i = 0 : i < k : i++) {
               if (deadflag) return;
               if (tgt.mhp <= 0 || tgt notin location) { tgt = FirstHostile(); if (tgt == 0) return; }
               if (i) new_line;
               print "Un raggio di energia crepitante parte verso ", (the) tgt, ":";
               if (SpellAttack(tgt, 1, 10, DT_FORZA, 1) && tgt.mhp > 0 && tgt in location) {
                   if (Supplica(SU_RESPINGE)) { tgt.mdist = tgt.mdist + 10; print "(", (The) tgt, " è respint", (genderandnumber) tgt, " di 3 metri.)^"; }
               }
           }
       ];

Incantesimo sp_toccogelido "Tocco gelido" Grimorio
  with name 'tocco' 'gelido',
       sp_target TG_NEMICO, sp_contatto 1,
       sp_desc "trucchetto, azione, a contatto. Attacco con incantesimo in mischia: 1d10 danni necrotici.",
       cast [ tgt;
           print "Il gelo della tomba ti riempie la mano mentre tocchi ", (the) tgt, ":";
           SpellAttack(tgt, CantripDice(), 10, DT_NECROTICO, 0);
       ];

Incantesimo sp_marchio "Marchio del cacciatore" Grimorio
  with name 'marchio' 'cacciatore',
       sp_lvl 1, sp_time TM_BONUS, sp_target TG_NEMICO, sp_conc 1, sp_area 1, sp_gittata 90,
       sp_desc "1° livello, azione bonus, concentrazione, gittata 27 metri. Marchi un nemico: ogni tuo attacco che lo colpisce infligge 1d6 danni da forza extra. Quando muore puoi spostare il marchio con un'azione bonus, senza spendere slot. Dura fino al prossimo riposo.",
       prima [ tgt; if (marca_m && marca_m == tgt) { print (The) tgt, " porta già il tuo marchio.^"; rfalse; } rtrue; ],
       cast [ tgt;
           marca_m = tgt;
           print "Fissi ", (the) tgt, " come una preda: da ora è marchiat", (genderandnumber) tgt, ".";
           if (p_class == CL_RANGER && p_sub == 1 && p_level >= 3) { print " (Sapienza del cacciatore: "; DifeseMostro(tgt); print ".)"; }
           new_line;
       ];

Incantesimo sp_sortilegio "Sortilegio" Grimorio
  with name 'sortilegio',
       sp_lvl 1, sp_time TM_BONUS, sp_target TG_NEMICO, sp_conc 1, sp_area 1, sp_gittata 90,
       sp_desc "1° livello, azione bonus, concentrazione, gittata 27 metri. Maledici un nemico: ogni tuo attacco che lo colpisce, anche con un incantesimo, infligge 1d6 danni necrotici extra. Quando muore puoi maledirne un altro con un'azione bonus, senza spendere slot. Dura fino al prossimo riposo.",
       prima [ tgt; if (marca_m && marca_m == tgt) { print (The) tgt, " è già sotto il tuo sortilegio.^"; rfalse; } rtrue; ],
       cast [ tgt; marca_m = tgt; print "Pronunci una maledizione e un'ombra avvolge ", (the) tgt, ".^"; ];

Incantesimo sp_intimorire "Intimorire infernale" Grimorio
  with name 'intimorire' 'infernale',
       sp_lvl 1, sp_time TM_REAZIONE,
       sp_desc "1° livello, reazione quando una creatura ti ferisce. Fiamme verdi la avvolgono: TS su Destrezza, 2d10 danni da fuoco (metà se riuscito); +1d10 per livello di slot superiore.",
       cast [; rtrue; ];

Incantesimo sp_intrappolante "Colpo intrappolante" Grimorio
  with name 'colpo' 'intrappolante',
       sp_lvl 1, sp_time TM_SPECIALE, sp_conc 1,
       sp_desc "1° livello, azione bonus dopo aver colpito con un'arma, concentrazione. TS su Forza o il bersaglio resta trattenuto dai rampicanti: subisce 1d6 danni perforanti all'inizio di ogni suo turno (+1d6 per livello di slot superiore), svantaggio ai suoi attacchi e vantaggio ai tuoi. Te lo propone il gioco, se non ti stai già concentrando su altro.",
       cast [; rtrue; ];

Incantesimo sp_bacche "Bacche benefiche" Grimorio
  with name 'bacche' 'benefiche',
       sp_lvl 1,
       sp_desc "1° livello, azione. Fai apparire dieci bacche magiche: ognuna fa recuperare 1 PF (MANGIA BACCHE). Durano fino al prossimo riposo lungo.",
       cast [; bacche_benefiche.quanti = 10; move bacche_benefiche to player; "Nel palmo della mano ti spuntano dieci bacche rosse. (MANGIA BACCHE)"; ];

Incantesimo sp_charme "Charme su persone" Grimorio
  with name 'charme' 'persone',
       sp_lvl 1,
       sp_desc "1° livello, azione, fuori dal combattimento. Un umanoide guardingo effettua un TS su Saggezza: se lo fallisce ti considera un amico.",
       prima [ tgt m;
           tgt = tgt; m = WaryHere();
           if (in_combat || m == 0) { print "Serve qualcuno che non abbia ancora deciso se combatterti.^"; rfalse; }
           if (m hasnt umanoide) { print (The) m, " non è un umanoide: l'incantesimo non avrebbe effetto.^"; rfalse; }
           rtrue;
       ],
       cast [ tgt m;
           tgt = tgt; m = WaryHere();
           print "Sorridi ", (arta) m, " e la magia fa il resto. ";
           if (MonsterSave(m, SAG, SpellDC(), 0)) { print (The) m, " scuote la testa, diffident", (genderandnumber) m, ".^"; return; }
           print "Il suo sguardo si addolcisce.^"; WaryPacified(m, 2);
       ];

Incantesimo sp_sussurri "Sussurri dissonanti" Grimorio
  with name 'sussurri' 'dissonanti',
       sp_lvl 1, sp_target TG_NEMICO, sp_gittata 60,
       sp_desc "1° livello, azione, gittata 18 metri. Una melodia che solo il bersaglio sente: TS su Saggezza, 3d6 danni psichici (metà se riuscito; +1d6 per livello di slot superiore). Se lo fallisce, fugge lontano da te.",
       cast [ tgt lvl  n;
           t_attacked = 1; give tgt ~ignaro;
           print "Sussurri parole che nessuno dovrebbe udire. ";
           n = TiraMostra(2 + lvl, 6, BonusDanni());
           if (MonsterSave(tgt, SAG, SpellDC(), 0)) { DamageMonster(tgt, n / 2, DT_PSICHICO, 0); new_line; return; }
           DamageMonster(tgt, n, DT_PSICHICO, 0);
           if (tgt.mhp > 0) { tgt.mdist = tgt.mdist + MonsterSpeed(tgt); print (The) tgt, " indietreggia terrorizzat", (genderandnumber) tgt, "."; }
           new_line;
       ];

Incantesimo sp_risata "Risata incontenibile di Tasha" Grimorio
  with name 'risata' 'incontenibile' 'tasha',
       sp_lvl 1, sp_target TG_NEMICO, sp_conc 1, sp_gittata 30,
       sp_desc "1° livello, azione, concentrazione, gittata 9 metri. TS su Saggezza o il bersaglio cade a terra ridendo e non può agire; ripete il TS alla fine di ogni suo turno e quando viene ferito (con vantaggio).",
       cast [ tgt;
           t_attacked = 1; give tgt ~ignaro;
           if (MonsterSave(tgt, SAG, SpellDC(), 0)) { EndConcentration(1); print (The) tgt, " non trova niente da ridere.^"; return; }
           tgt.mcond = tgt.mcond | MC_PRONO; risata_m = tgt;
           print (The) tgt, " scoppia a ridere e crolla a terra, incapace di fermarsi!^";
       ];
[ DannoRisata m;
    if (m ~= risata_m || conc_spell ~= sp_risata || m.mhp <= 0) return;
    if (MonsterSave(m, SAG, SpellDC(), 1)) { EndConcentration(1); print "Il dolore ", (itorthem) m, " fa smettere di ridere. "; }
];

Incantesimo sp_oscurita "Oscurità" Grimorio
  with name 'oscurita' 'oscurità',
       sp_lvl 2, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Una sfera di oscurità magica ti avvolge. Se ci vedi dentro (Vista del diavolo) hai vantaggio agli attacchi e i nemici hanno svantaggio contro di te; altrimenti nessuno vede l'altro e i due effetti si annullano.",
       cast [;
           print "Un'oscurità densa come inchiostro si allarga attorno a te. ";
           if (VedeOscurita()) "I nemici brancolano; tu vedi benissimo.";
           "Nemmeno tu vedi al suo interno: colpirsi diventa questione di fortuna per tutti.";
       ];

Incantesimo sp_traccia "Passare senza tracce" Grimorio
  with name 'passare' 'senza' 'tracce',
       sp_lvl 2, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Un velo di silenzio ti segue: +10 alle prove di Furtività fino al prossimo riposo o finché resti concentrato.",
       cast [; "I tuoi passi non fanno più rumore e le ombre ti seguono come un mantello."; ];

Incantesimo sp_spine "Crescita di spine" Grimorio
  with name 'crescita' 'spine',
       sp_lvl 2, sp_target TG_NEMICO, sp_conc 1, sp_area 1, sp_gittata 150,
       sp_desc "2° livello, azione, concentrazione. Il terreno entro 6 metri dal bersaglio si copre di spine: chi si muove lì in mezzo va a metà velocità e subisce 2d4 danni perforanti ogni 1,5 metri. Usala contro i nemici ancora lontani.",
       cast [ tgt;
           spine_c = tgt.mdist;
           print "Spuntoni affilati bucano il terreno attorno ", (arta) tgt, ": chi vorrà raggiungerti dovrà attraversarli.^";
       ];

Incantesimo sp_vampiro "Tocco del vampiro" Grimorio
  with name 'tocco' 'vampiro',
       sp_lvl 3, sp_target TG_NEMICO, sp_conc 1, sp_area 1, sp_contatto 1,
       sp_desc "3° livello, azione, concentrazione, a contatto. Attacco con incantesimo in mischia: 3d6 danni necrotici e recuperi metà dei danni inflitti. Finché resti concentrato puoi ripeterlo con l'azione, senza spendere altri slot.",
       cast [ tgt lvl  p;
           p = tgt.mhp; lvl = lvl;
           print "La tua mano, avvolta d'ombra, cerca il cuore ", (artdi) tgt, ":";
           if (SpellAttack(tgt, 3, 6, DT_NECROTICO, 0)) {
               p = (p - tgt.mhp) / 2;
               if (p > 0) { HealPlayer(p); print "La sua vita scorre in te: +", p, " PF (", (PrintHP) 0, ").^"; }
           }
       ];

! ==========================================================================
!  Voci di INFO
! ==========================================================================
VoceInfo "Nemico prescelto" Enciclopedia with name 'nemico' 'prescelto', icat IC_PRIV, icl CL_RANGER, ilv 1,
  testo "conosci sempre Marchio del cacciatore e lo lanci due volte per riposo lungo senza spendere slot (tre dal 5° livello). LANCIA MARCHIO DEL CACCIATORE è un'azione bonus: 1d6 danni da forza in più a ogni colpo sul nemico marchiato.";
VoceInfo "Esploratore esperto" Enciclopedia with name 'esploratore' 'esperto', icat IC_PRIV, icl CL_RANGER, ilv 2,
  testo "dal 2° livello ottieni Maestria in un'abilità in cui sei già competente, e scegli uno stile di combattimento.";
VoceInfo "Girovago" Enciclopedia with name 'girovago', icat IC_PRIV, icl CL_RANGER, ilv 6,
  testo "dal 6° livello la tua velocità aumenta di 3 metri.";
VoceInfo "Magia del patto" Enciclopedia with name 'magia' 'patto', icat IC_PRIV, icl CL_WARLOCK, ilv 1,
  testo "il warlock ha pochi slot, ma sono sempre del livello più alto che conosce e tornano anche con un riposo breve (RIPOSA). Usa Deflagrazione occulta come attacco di ogni turno e gli slot per i momenti che contano.";
VoceInfo "Suppliche occulte" Enciclopedia with name 'suppliche' 'supplica' 'occulte', icat IC_PRIV, icl CL_WARLOCK, ilv 1,
  testo "i doni del patrono: una al 1° livello, tre dal 2°, cinque dal 5°. SUPPLICHE elenca le tue e cosa fanno. Salendo di livello puoi sostituirne una.";
VoceInfo "Scaltrezza magica" Enciclopedia with name 'scaltrezza' 'magica', icat IC_PRIV, icl CL_WARLOCK, ilv 2,
  testo "SCALTREZZA: fuori dal combattimento, con un rito di un minuto, recuperi metà degli slot (arrotondata per eccesso). Una volta per riposo lungo.";
VoceInfo "Arti marziali" Enciclopedia with name 'arti' 'marziali', icat IC_PRIV, icl CL_MONACO, ilv 1,
  testo "senza armatura e senza scudo i colpi senz'armi e le armi da monaco (semplici da mischia, o da guerra leggere) usano la Destrezza e fanno almeno 1d6 danni (1d8 dal 5° livello). ASSALTO: un colpo senz'armi come azione bonus. RINFODERA per combattere a mani nude.";
VoceInfo "Difesa senza armatura (monaco)" Enciclopedia with name 'difesa' 'senza' 'armatura' 'monaco', icat IC_PRIV, icl CL_MONACO, ilv 1,
  testo "senza armatura e senza scudo la tua CA è 10 + Destrezza + Saggezza.";
VoceInfo "Punti concentrazione" Enciclopedia with name 'punti' 'concentrazione', icat IC_PRIV, icl CL_MONACO, ilv 2,
  testo "uno per livello, tornano con ogni riposo. RAFFICA: due colpi senz'armi. DIFESA: ti disimpegni e schivi. VENTO: ti disimpegni e scatti. Costano 1 punto e l'azione bonus; DISIMPEGNATI e SCATTA da soli sono azioni bonus gratuite.";
VoceInfo "Metabolismo straordinario" Enciclopedia with name 'metabolismo' 'straordinario', icat IC_PRIV, icl CL_MONACO, ilv 2,
  testo "una volta per riposo lungo, quando inizia un combattimento, recuperi tutti i punti concentrazione e un tiro del dado delle Arti marziali + livello punti ferita. Il gioco te lo propone quando ti serve.";
VoceInfo "Deviare attacchi" Enciclopedia with name 'deviare' 'attacchi' 'attacco', icat IC_PRIV, icl CL_MONACO, ilv 3,
  testo "con la reazione riduci i danni taglienti, perforanti o contundenti di un colpo di 1d10 + Destrezza + livello. Se li azzeri puoi spendere 1 punto concentrazione per rispedire il colpo a chi l'ha tirato (TS su Destrezza, due dadi delle Arti marziali + Destrezza).";
VoceInfo "Caduta lenta" Enciclopedia with name 'caduta' 'lenta', icat IC_PRIV, icl CL_MONACO, ilv 4,
  testo "dal 4° livello riduci i danni delle cadute di cinque volte il tuo livello.";
VoceInfo "Colpo stordente" Enciclopedia with name 'colpo' 'stordente', icat IC_PRIV, icl CL_MONACO, ilv 5,
  testo "una volta per turno, quando colpisci con un'arma da monaco o senz'armi, spendi 1 punto concentrazione: TS su Costituzione o il nemico è stordito fino al tuo prossimo turno. Se lo supera è comunque rallentato e il tuo prossimo attacco ha vantaggio.";
VoceInfo "Colpi potenziati" Enciclopedia with name 'colpi' 'potenziati', icat IC_PRIV, icl CL_MONACO, ilv 6,
  testo "dal 6° livello i tuoi colpi senz'armi infliggono danni da forza, a cui quasi nessuno resiste.";
VoceInfo "Cacciatore" Enciclopedia with name 'cacciatore' 'preda', icat IC_SUB, icl CL_RANGER, isub 1, ilv 3,
  testo "Preda del cacciatore (PREDA per cambiarla dopo un riposo): Sterminatore di colossi, 1d8 danni extra una volta per turno a chi è già ferito, oppure Devastatore dell'orda, un attacco in più contro un secondo nemico entro 1,5 metri dal primo. Sapienza del cacciatore: marchiando un nemico scopri resistenze, immunità e vulnerabilità.";
VoceInfo "Signore delle bestie" Enciclopedia with name 'signore' 'bestie' 'bestia' 'compagno', icat IC_SUB, icl CL_RANGER, isub 2, ilv 3,
  testo "una bestia primordiale combatte al tuo fianco: BESTIA <nemico> (azione bonus) la fa attaccare, 1d8 + 2 + Saggezza danni; se non usi l'azione bonus attacca da sola a fine turno. Il primo colpo a segno di ogni combattimento è una carica: 1d6 danni in più e il nemico finisce a terra.";
VoceInfo "Cacciatore delle tenebre" Enciclopedia with name 'cacciatore' 'tenebre', icat IC_SUB, icl CL_RANGER, isub 3, ilv 3,
  testo "aggiungi la Saggezza all'iniziativa, nel primo turno ti muovi di 3 metri in più e vedi al buio. Colpo terribile: 2d6 danni psichici extra, una volta per turno, tante volte quant'è la tua Saggezza per riposo lungo. Impari Camuffare se stesso e, al 5° livello, Trucco della corda.";
VoceInfo "Viandante fatato" Enciclopedia with name 'viandante' 'fatato', icat IC_SUB, icl CL_RANGER, isub 4, ilv 3,
  testo "Colpi terribili: 1d4 danni psichici extra una volta per turno. Fascino ultraterreno: aggiungi la Saggezza alle prove di Carisma e ottieni una competenza. Impari Charme su persone e, al 5° livello, Passo velato.";
VoceInfo "Patrono Immondo" Enciclopedia with name 'patrono' 'immondo', icat IC_SUB, icl CL_WARLOCK, isub 1, ilv 3,
  testo "Benedizione dell'oscuro: quando abbatti un nemico ottieni PF temporanei pari a Carisma + livello. Impari Mani brucianti, Raggio rovente e, al 5° livello, Palla di fuoco. Al 6° Fortuna dell'oscuro: +1d10 a una prova o a un tiro salvezza fallito.";
VoceInfo "Patrono Signore fatato" Enciclopedia with name 'patrono' 'signore' 'fatato', icat IC_SUB, icl CL_WARLOCK, isub 2, ilv 3,
  testo "Movimenti del folletto: lanci Passo velato senza slot tante volte quant'è il tuo Carisma per riposo lungo, e ogni volta ottieni 1d10 PF temporanei. Impari Luminescenza e Sonno. Al 6° livello Fuga nebbiosa: Passo velato come reazione quando ti feriscono, con 2d10 danni psichici a chi hai addosso.";
VoceInfo "Patrono Celestiale" Enciclopedia with name 'patrono' 'celestiale' 'risana', icat IC_SUB, icl CL_WARLOCK, isub 3, ilv 3,
  testo "Luce curatrice: una riserva di d6 (1 + livello) da spendere con RISANA, azione bonus. Impari Fiamma sacra, Luce, Cura ferite, Dardo tracciante, Aiuto e Ristorare inferiore. Al 6° livello Anima radiosa: resisti ai danni radianti e aggiungi il Carisma ai tuoi danni radianti e da fuoco.";
VoceInfo "Patrono Grande antico" Enciclopedia with name 'patrono' 'grande' 'antico' 'legame', icat IC_SUB, icl CL_WARLOCK, isub 4, ilv 3,
  testo "Incantesimi psichici: se il nemico resiste al danno del tuo incantesimo, quel danno diventa psichico. Impari Sussurri dissonanti e Risata incontenibile di Tasha. Al 6° livello LEGAME <nemico>: TS su Saggezza o ha svantaggio contro di te e tu vantaggio contro di lui.";
VoceInfo "Guerriero della Mano aperta" Enciclopedia with name 'guerriero' 'mano' 'aperta', icat IC_SUB, icl CL_MONACO, isub 1, ilv 3,
  testo "ogni colpo della RAFFICA può disorientare (niente attacchi di opportunità), rovesciare (TS su Destrezza) o spingere via di 4,5 metri (TS su Forza). Al 6° livello Integrità del corpo: RISANA ti cura come azione bonus.";
VoceInfo "Guerriero dell'Ombra" Enciclopedia with name 'guerriero' 'ombra' 'balzo', icat IC_SUB, icl CL_MONACO, isub 2, ilv 3,
  testo "OMBRA (1 punto concentrazione): oscurità magica in cui solo tu vedi, quindi vantaggio per te e svantaggio per loro. Al 6° livello BALZO <nemico>: azione bonus, riappari accanto a lui e il prossimo attacco ha vantaggio.";
VoceInfo "Guerriero degli Elementi" Enciclopedia with name 'guerriero' 'elementi' 'esplosione', icat IC_SUB, icl CL_MONACO, isub 3, ilv 3,
  testo "ELEMENTI (1 punto concentrazione, per tutto il combattimento): i colpi senz'armi infliggono danni del tipo scelto, arrivano a 4,5 metri e una volta per turno spostano il nemico di 3 metri. Al 6° livello ESPLOSIONE <nemico> (2 punti): 3d8 danni a tutti quelli entro 6 metri da lui.";
VoceInfo "Guerriero della Misericordia" Enciclopedia with name 'guerriero' 'misericordia' 'mano' 'dolore' 'risana', icat IC_SUB, icl CL_MONACO, isub 4, ilv 3,
  testo "Mano guaritrice: RISANA (azione, 1 punto concentrazione), o al posto di un colpo della RAFFICA. Mano del dolore: 1 punto per aggiungere danni necrotici a un colpo senz'armi, una volta per turno. Al 6° livello la prima guarisce anche dal veleno e la seconda avvelena.";
VoceInfo "Stordito" Enciclopedia with name 'stordito' 'stordita', icat IC_COND,
  testo "non può agire né reagire, fallisce i tiri salvezza su Forza e Destrezza e chi lo attacca ha vantaggio.";
