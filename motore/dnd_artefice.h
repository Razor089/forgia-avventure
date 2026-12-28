! ==========================================================================
!  dnd_artefice.h  -  Artefice (Calderone di Tasha): gli altri incantesimi della
!                     lista dal trucchetto al 2° livello, il Servo omuncolo, gli
!                     Stivali del sentiero tortuoso, l'Armatura della forza magica
!                     e gli oggetti di Replicare un oggetto magico.
!  Le variabili e i bit delle condizioni sono in dnd_core.h e dnd_combat.h.
! ==========================================================================

! --- Utilità ---------------------------------------------------------------
[ DistanzaTra a b  d; d = a.mdist - b.mdist; if (d < 0) d = -d; return d; ];
[ Bersagliabile o; if (o ofclass Mostro && o in location && o has ostile && o.mhp > 0) rtrue; rfalse; ];

! Piedi in metri, con il mezzo metro
[ Metri p; print p * 3 / 10; if (p % 10) print ",5"; ];

! Bonus ai danni dell'incantesimo in corso (Arma da fuoco arcana: un bersaglio solo)
[ BonusDanni  b; b = bonus_inc; if (bonus_inc_once) bonus_inc = 0; return b; ];

! Incantesimo con tiro salvezza che annulla i danni: true se il bersaglio lo fallisce ed è ancora vivo
[ DannoConTS tgt car n d t  k;
    t_attacked = 1; give tgt ~ignaro;
    if (MonsterSave(tgt, car, SpellDC(), 0)) { print (The) tgt, " resiste.^"; rfalse; }
    k = TiraMostra(n, d, BonusDanni());
    DamageMonster(tgt, k, t, 0); new_line;
    return (tgt.mhp > 0);
];

[ VedeAlBuio;
    if (p_species == SP_ELFO or SP_NANO or SP_DRAGONIDE or SP_ORCO) rtrue;
    if (scuro_on || fiamma_perm) rtrue;
    if (Supplica(SU_VISTA)) rtrue;    ! Vista del diavolo
    if (p_class == CL_RANGER && p_sub == 3 && p_level >= 3) rtrue;    ! Vista dell'ombra
    if (occhiali_notte in player && occhiali_notte has worn) rtrue;
    rfalse;
];
[ AggiornaLuce;
    if (light_spell || luci_danz || VedeAlBuio()) give player light; else give player ~light;
];

! Effetti che durano al massimo un'ora: finiscono con un riposo
[ FineEffettiOra;
    light_spell = 0; camuffato = 0; passo_on = 0; salto_on = 0; veleno_prot = 0; corda_in = 0; pietre = 0;
    if (p_class == CL_ARTEFICE or CL_RANGER or CL_WARLOCK && conc_spell) EndConcentration(1);
    AggiornaLuce(); FineEffettiMagici();
];

! Santuario finisce se attacchi o lanci un incantesimo contro un nemico; Invisibilità dopo un attacco o un incantesimo
[ FineSantuario;
    if (p_cond & PC_SANTUARIO) { p_cond = p_cond & (~PC_SANTUARIO); print "(Attaccando rinunci a Santuario.) "; }
];
[ FineInvisibilita;
    if (conc_spell == sp_invisibile) { print "(Torni visibile.) "; EndConcentration(1); }
];

! Prima dell'attacco di un mostro: true se non riesce a farlo
[ AttaccoImpedito m ranged;
    if (ranged == 0 && (p_cond & PC_LEVITA)) { print "si allunga verso l'alto, ma non arriva a toccarti.^"; rtrue; }
    if (p_cond & PC_SANTUARIO) {
        if (MonsterSave(m, SAG, SpellDC(), 0)) rfalse;
        print "esita e non riesce ad alzare la mano su di te (Santuario).^"; rtrue;
    }
    rfalse;
];

! Prima che un mostro si muova: true se resta dov'è (o muore)
[ MovimentoImpedito m  d;
    if (m.mcond & MC_SPAVENTATO) { print "trema di terrore e non osa avvicinarsi.^"; rtrue; }
    if (m.mcond & (MC_TRATTENUTO | MC_LEVITATO)) { print "si dibatte, ma non può muoversi.^"; rtrue; }
    if (roboante_m == m) {
        roboante_m = 0;
        print "si muove e l'energia che l'avvolgeva esplode con un rombo! ";
        d = 1; if (p_level >= 5) d = 2;
        DamageMonster(m, TiraMostra(d, 8, 0), DT_TUONO, 0);
        if (m.mhp <= 0) rtrue;
        print "Ma ";
    }
    if (snare_in && snare_in == location) {
        snare_in = 0;
        print "mette il piede nel trabocchetto! ";
        if (MonsterSave(m, DES, SpellDC(), 0)) print "Salta via appena in tempo e ";
        else {
            m.mcond = m.mcond | MC_TRATTENUTO; snare_m = m;
            print "Una corda invisibile l", (genderandnumber) m, " solleva da terra a testa in giù.^"; rtrue;
        }
    }
    rfalse;
];

! Inizio del turno di un mostro: l'acido della Miscela caustica. True se il turno finisce qui
[ InizioTurnoMostroArtefice m;
    if (m.mcond & MC_ACIDO) {
        print "l'acido corrode ancora! ";
        DamageMonster(m, TiraMostra(caustica_n, 4, 0), DT_ACIDO, 0);
        if (m.mhp <= 0) rtrue;
        if (m hasnt nonmorto && random(3) == 1) {
            m.mcond = m.mcond & (~MC_ACIDO);
            print "Si ripulisce dall'acido, perdendo il turno.^"; rtrue;
        }
        print "Poi ";
    }
    rfalse;
];

! Nella ragnatela: chi non ha nessuno da colpire usa l'azione per liberarsi
[ LottaRagnatela m;
    if ((m.mcond & MC_TRATTENUTO) == 0 || conc_spell ~= sp_ragnatela || m == snare_m) rfalse;
    if (m.mdist <= 5 || m.r_bonus) rfalse;
    print "strattona la ragnatela. ";
    if (MonsterSave(m, FOR, SpellDC(), 0)) { m.mcond = m.mcond & (~MC_TRATTENUTO); print "Si libera!^"; }
    else print "Resta impigliat", (genderandnumber) m, ".^";
    rtrue;
];

! Fine del turno di un mostro (chiamata da FineTurnoArtefice)
[ FineTurnoIncantesimi o;
    if (deadflag || o.mhp <= 0 || o notin location) return;
    if (o == falo_m && o.mdist == falo_d) {
        print "^", (The) o, " è ancora tra le fiamme del falò. ";
        DannoConTS(o, DES, CantripDice(), 8, DT_FUOCO);
        if (o.mhp <= 0) return;
    }
    if (o == snare_m && (o.mcond & MC_TRATTENUTO)) {
        new_line;
        if (MonsterSave(o, DES, SpellDC(), 0)) {
            o.mcond = o.mcond & (~MC_TRATTENUTO); snare_m = 0;
            print (The) o, " si libera dal trabocchetto.^";
        } else print (The) o, " resta appes", (genderandnumber) o, ".^";
    }
    if (o.mcond & MC_SPAVENTATO) {
        new_line;
        if (MonsterSave(o, SAG, 15, 0)) { o.mcond = o.mcond & (~MC_SPAVENTATO); print (The) o, " ritrova il coraggio.^"; }
        else print (The) o, " è ancora terrorizzat", (genderandnumber) o, ".^";
    }
];

! Fine della concentrazione (chiamata da EndConcentration)
[ FineConcArtefice sp  o b;
    switch (sp) {
      sp_falo:         falo_m = 0;
      sp_lucidanz:     luci_danz = 0; AggiornaLuce();
      sp_luminescenza: b = MC_LUMIN;
      sp_miscela:      b = MC_ACIDO;
      sp_ragnatela:    b = MC_TRATTENUTO;
      sp_levitazione:  b = MC_LEVITATO; p_cond = p_cond & (~PC_LEVITA);
      sp_ingrandire:   b = MC_RIDOTTO; p_cond = p_cond & (~PC_INGRANDITO);
      sp_invisibile:   p_cond = p_cond & (~PC_INVISIBILE);
      sp_alterare:     alterato = 0;
      sp_potenziare:   potenz_ab = 0;
      sp_metallo:      metallo_n = 0;
    }
    if (b == 0) return;
    objectloop (o ofclass Mostro) {
        if (b == MC_TRATTENUTO && o == snare_m) continue;
        o.mcond = o.mcond & (~b);
    }
];

! Prove del PG: quanti vantaggi danno gli incantesimi e gli oggetti dell'artefice
[ VantaggioProva s  a n;
    a = sk_abil-->s;
    if (ProvaMagica(s)) n++;
    if (potenz_ab && potenz_ab == a + 1) n++;
    if (a == FOR && (p_cond & PC_INGRANDITO)) n++;
    if (s == SK_INGANNO && (camuffato || alterato == 1)) n++;
    if (s == SK_FURTIVITA) {
        if (p_cond & PC_INVISIBILE) n++;
        if (mantello_elfico in player && mantello_elfico has worn) n++;
        if (stivali_elfici in player && stivali_elfici has worn) n++;
    }
    return n;
];
[ BonusOggetti s;
    if (s == SK_FURTIVITA && conc_spell == sp_traccia) return 10;    ! Passare senza tracce
    if (s == SK_RAPIDITA && guanti_ladreschi in player && guanti_ladreschi has worn) return 5;
    return 0;
];

! Serve un'armatura addosso (quella arcana dell'Armaiolo basta da sola)
[ HaArmatura  o;
    if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) rtrue;
    objectloop (o in player) if (o ofclass Armatura && o has worn) rtrue;
    rfalse;
];
! Armatura della forza magica: prima di una prova o di un TS su Forza
[ BonusForzaMagica  b;
    if (ripeti_tiro) return forza_tiro;
    forza_tiro = 0;
    if ((infusioni & IN_FORZA) == 0 || car_forza == 0) return 0;
    if (HaArmatura() == 0) return 0;
    b = AbilMod(INT); if (b < 1) return 0;
    print "[Spendi una carica dell'armatura della forza magica (+", b, " Intelligenza; cariche: ", car_forza, ")? (sì/no)] ";
    if (YesOrNo() == 0) return 0;
    car_forza--; forza_tiro = b;
    return b;
];

! ========================= TRUCCHETTI =============================
Incantesimo sp_falo "Creare falò" Grimorio
  with name 'creare' 'falo' 'falò',
       sp_target TG_NEMICO, sp_conc 1, sp_gittata 60,
       sp_desc "trucchetto, azione, concentrazione, gittata 18 metri. Un falò si accende sotto il bersaglio: TS su Destrezza o 1d8 danni da fuoco, e di nuovo alla fine di ogni suo turno finché resta lì.",
       cast [ tgt;
           print "Un falò divampa sotto ", (the) tgt, ". ";
           falo_m = tgt; falo_d = tgt.mdist;
           DannoConTS(tgt, DES, CantripDice(), 8, DT_FUOCO);
       ];

Incantesimo sp_fiotto "Fiotto acido" Grimorio
  with name 'fiotto' 'acido',
       sp_target TG_NEMICO, sp_gittata 60,
       sp_desc "trucchetto, azione, gittata 18 metri. Una bolla d'acido colpisce il bersaglio e un altro nemico entro 1,5 metri da lui: TS su Destrezza o 1d6 danni da acido.",
       cast [ tgt  o b;
           print "Una bolla d'acido scoppia addosso ", (arta) tgt, ". ";
           objectloop (o ofclass Mostro) if (b == 0 && o ~= tgt && Bersagliabile(o) && DistanzaTra(o, tgt) <= 5) b = o;
           DannoConTS(tgt, DES, CantripDice(), 6, DT_ACIDO);
           if (b) { print "Gli schizzi raggiungono ", (the) b, ". "; DannoConTS(b, DES, CantripDice(), 6, DT_ACIDO); }
       ];

Incantesimo sp_frusta "Frusta di spine" Grimorio
  with name 'frusta' 'spine',
       sp_target TG_NEMICO, sp_gittata 30,
       sp_desc "trucchetto, azione, gittata 9 metri. Attacco con incantesimo in mischia: 1d6 danni perforanti e il bersaglio viene trascinato di 3 metri verso di te.",
       cast [ tgt;
           print "Un rampicante irto di spine schiocca verso ", (the) tgt, ":";
           if (SpellAttack(tgt, CantripDice(), 6, DT_PERFORANTE, 0) && tgt.mhp > 0 && tgt.mdist > 5) {
               tgt.mdist = tgt.mdist - 10; if (tgt.mdist < 5) tgt.mdist = 5;
               print "La frusta trascina ", (the) tgt, " verso di te: ora è ", (MonsterRange) tgt, ".^";
           }
       ];

! Le due lame: un attacco con l'arma da mischia impugnata (o con i guanti tonanti del Guardiano)
[ ArmaPerLama  ok;
    if (arma_impugnata) ok = ((arma_impugnata.wprops & WP_DISTANZA) == 0);
    else ok = (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3 && arm_modello == 1);
    if (ok) rtrue;
    print "Ti serve un'arma da mischia in mano (IMPUGNA <arma>).^"; rfalse;
];
[ AttaccoLama tgt tipo; lama_tipo = tipo; new_line; PlayerWeaponAttack(tgt, arma_impugnata, 0); lama_tipo = 0; ];

Incantesimo sp_roboante "Lama roboante" Grimorio
  with name 'lama' 'roboante',
       sp_target TG_NEMICO, sp_contatto 2, prima [; return ArmaPerLama(); ],
       sp_desc "trucchetto, azione. Attacchi in mischia con l'arma che impugni; se colpisci, il bersaglio è avvolto da energia e, se si muove prima del tuo prossimo turno, subisce 1d8 danni da tuono. Dal 5° livello: +1d8 da tuono al colpo e 2d8 se si muove.",
       cast [ tgt; AttaccoLama(tgt, 1); ];

Incantesimo sp_verdefiamma "Lama verdefiamma" Grimorio
  with name 'lama' 'verdefiamma',
       sp_target TG_NEMICO, sp_contatto 2, prima [; return ArmaPerLama(); ],
       sp_desc "trucchetto, azione. Attacchi in mischia con l'arma che impugni; se colpisci, una fiamma verde balza su un altro nemico entro 1,5 metri dal bersaglio: danni da fuoco pari al modificatore da incantatore. Dal 5° livello: +1d8 da fuoco a entrambi.",
       cast [ tgt; AttaccoLama(tgt, 2); ];

! Dopo un colpo andato a segno con una delle due lame (chiamata da DanniSeparatiSub)
[ EffettoLama tgt crit  o b n;
    if (lama_tipo == 1) {
        if (tgt.mhp <= 0) return;
        if (p_level >= 5) { new_line; print "Lama roboante: "; DamageMonster(tgt, TiraMostra(1 + crit, 8, 0), DT_TUONO, crit); }
        if (tgt.mhp <= 0) return;
        roboante_m = tgt;
        new_line; print "(", (The) tgt, " è avvolt", (genderandnumber) tgt, " da energia tonante: se si muove, esplode.)";
        return;
    }
    objectloop (o ofclass Mostro) if (b == 0 && o ~= tgt && Bersagliabile(o) && DistanzaTra(o, tgt) <= 5) b = o;
    if (p_level >= 5 && tgt.mhp > 0) { new_line; print "Lama verdefiamma: "; DamageMonster(tgt, TiraMostra(1 + crit, 8, 0), DT_FUOCO, crit); }
    if (b == 0) return;
    n = AbilMod(SpellAbility()); if (n < 0) n = 0;
    new_line; print "La fiamma verde raggiunge ", (the) b, ". ";
    if (p_level >= 5) n = TiraMostra(1, 8, n);
    if (n > 0) DamageMonster(b, n, DT_FUOCO, 0);
];

Incantesimo sp_lenza "Lenza elettrizzante" Grimorio
  with name 'lenza' 'elettrizzante',
       sp_target TG_NEMICO, sp_gittata 15,
       sp_desc "trucchetto, azione, gittata 4,5 metri. TS su Forza o il bersaglio viene tirato di 3 metri verso di te; se ti arriva accanto subisce 1d8 danni da fulmine.",
       cast [ tgt;
           t_attacked = 1; give tgt ~ignaro;
           print "Una lenza di fulmini aggancia ", (the) tgt, ". ";
           if (MonsterSave(tgt, FOR, SpellDC(), 0)) { print (The) tgt, " si strappa via.^"; return; }
           tgt.mdist = tgt.mdist - 10; if (tgt.mdist < 5) tgt.mdist = 5;
           if (tgt.mdist <= 5) DamageMonster(tgt, TiraMostra(CantripDice(), 8, BonusDanni()), DT_FULMINE, 0);
           new_line;
       ];

Incantesimo sp_lucidanz "Luci danzanti" Grimorio
  with name 'luci' 'danzanti',
       sp_conc 1,
       sp_desc "trucchetto, azione, concentrazione. Quattro lumicini fluttuano attorno a te e rischiarano il buio.",
       cast [; luci_danz = 1; AggiornaLuce(); "Quattro fiammelle fredde si accendono e ti volteggiano attorno."; ];

Incantesimo sp_messaggio "Messaggio" Grimorio
  with name 'messaggio',
       sp_desc "trucchetto, azione. Sussurri un messaggio a una creatura lontana. (Solo descrittivo: l'eroe viaggia da solo.)",
       cast [; "Sussurri poche parole e indichi un punto lontano. Nessuno risponde."; ];

Incantesimo sp_morsa "Morsa del gelo" Grimorio
  with name 'morsa' 'gelo',
       sp_target TG_NEMICO, sp_gittata 60,
       sp_desc "trucchetto, azione, gittata 18 metri. TS su Costituzione o 1d6 danni da freddo e svantaggio al prossimo attacco del bersaglio.",
       cast [ tgt;
           print "Una brina tagliente ricopre ", (the) tgt, ". ";
           if (DannoConTS(tgt, COS, CantripDice(), 6, DT_FREDDO)) tgt.mcond = tgt.mcond | MC_PROSC;
       ];

Incantesimo sp_pietra "Pietra magica" Grimorio
  with name 'pietra' 'magica',
       sp_time TM_BONUS,
       sp_desc "trucchetto, azione bonus. Incanti tre sassolini: con l'azione Attacco li scagli (PIETRA CONTRO <nemico>) con un attacco con incantesimo a distanza, 1d6 + modificatore da incantatore danni contundenti. Durano fino alla fine del combattimento.",
       cast [; pietre = 3; "Tre sassolini si scaldano nel tuo palmo, carichi di magia. (PIETRA CONTRO <nemico>)"; ];

[ PietraSub  tgt i;
    if (pietre == 0) "Non hai sassolini incantati.";
    tgt = noun; if (tgt == 0 || ~~(tgt ofclass Mostro)) tgt = FirstHostile();
    if (tgt == 0) "Non c'è nessuno da colpire.";
    if (tgt has morto) "È già morto.";
    if (~~Provoke(tgt)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (~~UseAction()) rtrue;
    FineSantuario();
    for (i = AttacchiExtra() : i >= 0 && pietre > 0 : i--) {
        if (~~Bersagliabile(tgt)) tgt = FirstHostile();
        if (tgt == 0) break;
        pietre--;
        bonus_inc = AbilMod(SpellAbility()); bonus_inc_once = 0;
        print "Scagli un sassolino incantato contro ", (the) tgt, ":";
        SpellAttack(tgt, 1, 6, DT_CONTUNDENTE, 1);
        bonus_inc = 0;
        FineInvisibilita();
    }
    print "(Sassolini rimasti: ", pietre, ")^";
    AfterCombatCommand();
];

Incantesimo sp_prestidig "Prestidigitazione" Grimorio
  with name 'prestidigitazione',
       sp_desc "trucchetto, azione. Piccoli trucchi: accendi o spegni la fiaccola con uno schiocco di dita.",
       cast [;
           if (fiaccola in player) {
               if (fiaccola has light) { give fiaccola ~light ~on; "Schiocchi le dita e la fiaccola si spegne."; }
               give fiaccola light on; "Schiocchi le dita e la fiaccola si accende.";
           }
           "Una manciata di scintille colorate ti danza tra le dita.";
       ];

Incantesimo sp_resistenza "Resistenza" Grimorio
  with name 'resistenza',
       sp_conc 1,
       sp_desc "trucchetto, azione, concentrazione. Aggiungi 1d4 al tuo prossimo tiro salvezza, poi l'incantesimo finisce.",
       cast [; "Un velo protettivo ti avvolge: +1d4 al tuo prossimo tiro salvezza."; ];

Incantesimo sp_riparare "Riparare" Grimorio
  with name 'riparare',
       sp_desc "trucchetto, un minuto. Ripari uno strappo o una rottura in un oggetto. (Solo descrittivo.)",
       cast [; "Sistemi qualche cucitura e una fibbia incrinata: il tuo equipaggiamento è come nuovo."; ];

Incantesimo sp_rombo "Rombo di tuono" Grimorio
  with name 'rombo' 'tuono',
       sp_target TG_NEMICO, sp_gittata 5,
       sp_desc "trucchetto, azione. Uno schianto investe tutti i nemici in mischia con te: TS su Costituzione o 1d6 danni da tuono.",
       cast [ tgt  o;
           tgt = 0; print "Batti le mani e un rombo di tuono scuote l'aria!^";
           objectloop (o ofclass Mostro) if (Bersagliabile(o) && o.mdist <= 5) DannoConTS(o, COS, CantripDice(), 6, DT_TUONO);
       ];

Incantesimo sp_morenti "Salvare i morenti" Grimorio
  with name 'salvare' 'morenti',
       sp_desc "trucchetto, azione. Stabilizzi una creatura a 0 punti ferita. (Solo descrittivo: quando sei privo di sensi non puoi lanciarlo su di te.)",
       cast [; "Non c'è nessuno da strappare alla morte, qui."; ];

Incantesimo sp_turbine "Turbine di spade" Grimorio
  with name 'turbine' 'spade',
       sp_target TG_NEMICO, sp_gittata 5,
       sp_desc "trucchetto, azione. Lame spettrali vorticano attorno a te: ogni nemico in mischia con te effettua un TS su Destrezza o subisce 1d6 danni da forza.",
       cast [ tgt  o;
           tgt = 0; print "Un cerchio di lame spettrali ti turbina attorno!^";
           objectloop (o ofclass Mostro) if (Bersagliabile(o) && o.mdist <= 5) DannoConTS(o, DES, CantripDice(), 6, DT_FORZA);
       ];

! ========================= 1° LIVELLO =============================
Incantesimo sp_allarme "Allarme" Grimorio
  with name 'allarme',
       sp_lvl 1, sp_rituale 1,
       sp_desc "1° livello, un minuto, rituale. Proteggi un luogo con un allarme magico. (Solo descrittivo: i tuoi riposi non vengono mai interrotti.)",
       cast [; "Tracci una soglia invisibile: se qualcuno la varcasse, lo sapresti."; ];

Incantesimo sp_caduta "Caduta morbida" Grimorio
  with name 'caduta' 'morbida',
       sp_lvl 1, sp_time TM_REAZIONE,
       sp_desc "1° livello, reazione quando cadi in una fossa o in una botola. Scendi lentamente e non subisci danni.",
       cast [; rtrue; ];

! Trappole che fanno cadere: true se Caduta morbida evita i danni
[ CadutaMorbida t  l ok;
    if (sp_caduta hasnt conosciuto) rfalse;
    if (SlotAvailable(1) == 0) rfalse;
    if (WordInProperty('fossa', t, name)) ok = 1;
    if (WordInProperty('botola', t, name)) ok = 1;
    if (WordInProperty('buca', t, name)) ok = 1;
    if (ok == 0) rfalse;
    print "[Usi la reazione per lanciare Caduta morbida? (sì/no)] ";
    if (YesOrNo() == 0) rfalse;
    l = LowestSlot(); SpendSlot(l);
    print "Scendi lento come una piuma e ti posi sul fondo senza un graffio.^";
    rtrue;
];

Incantesimo sp_camuffare "Camuffare se stesso" Grimorio
  with name 'camuffare' 'se' 'stesso',
       sp_lvl 1,
       sp_desc "1° livello, azione. Cambi aspetto per un'ora (fino al prossimo riposo): vantaggio alle prove di Inganno.",
       cast [; camuffato = 1; "I tuoi lineamenti e i tuoi abiti cambiano: ora sembri un'altra persona."; ];

Incantesimo sp_identificare "Identificare" Grimorio
  with name 'identificare',
       sp_lvl 1, sp_rituale 1,
       prima [ o  ok;
           if (o && o ~= player) ok = 1;
           if (o ofclass Mostro) ok = 0;
           if (ok) rtrue;
           print "Su quale oggetto? (LANCIA IDENTIFICARE SU <oggetto>)^"; rfalse;
       ],
       sp_desc "1° livello, un minuto, rituale. Scopri se un oggetto è magico e che cosa fa (LANCIA IDENTIFICARE SU <oggetto>).",
       cast [ o;
           if (o ofclass Pozione) { print_ret (The) o, " è magica: fa recuperare ", o.heal_n, "d", o.heal_d, "+", o.heal_b, " punti ferita."; }
           if (o ofclass Arma && o has infusa) { print_ret (The) o, " è un'arma magica: +1 ai tiri per colpire e ai danni."; }
           if (EMagico(o)) { print (The) o, " emana un'aura magica.^"; <<Examine o>>; }
           print_ret (The) o, " non rivela nessuna magia.";
       ];

[ EMagico o;
    if (o ofclass Pozione or OggettoReplicato or AcquaSanta or Fulcro) rtrue;
    if (o == elisir_sperimentale || o has infusa || o ofclass Magico) rtrue;
    rfalse;
];

Incantesimo sp_individuazione "Individuazione del magico" Grimorio
  with name 'individuazione' 'magico',
       sp_lvl 1, sp_rituale 1,
       sp_desc "1° livello, azione, rituale. Percepisci la magia degli oggetti incantati che vedi e che porti.",
       cast [; IndividuaMagico(); ];

[ IndividuaMagico  o n;
    print "Un velo di luce ti cala sugli occhi. ";
    objectloop (o ofclass Object) {
        if (o notin location && o notin player) continue;
        if (EMagico(o) == 0) continue;
        if (n) print ", "; else print "Vedi brillare: ";
        print (the) o; n++;
    }
    if (n) ".";
    "Nessun oggetto qui attorno emana un'aura riconoscibile.";
];

Incantesimo sp_luminescenza "Luminescenza" Grimorio
  with name 'luminescenza',
       sp_lvl 1, sp_target TG_NEMICO, sp_conc 1, sp_area 1, sp_gittata 60,
       sp_desc "1° livello, azione, concentrazione, gittata 18 metri. Il bersaglio e i nemici vicini a lui effettuano un TS su Destrezza o si ricoprono di luce: i tuoi attacchi contro di loro hanno vantaggio.",
       cast [ tgt  o;
           print "Una luce azzurrina cala sui nemici.^"; t_attacked = 1;
           objectloop (o ofclass Mostro) if (Bersagliabile(o) && DistanzaTra(o, tgt) <= 10) {
               give o ~ignaro;
               if (MonsterSave(o, DES, SpellDC(), 0)) print (The) o, " schiva la luce.^";
               else { o.mcond = o.mcond | MC_LUMIN; print (The) o, " brilla come una lanterna!^"; }
           }
       ];

Incantesimo sp_miscela "Miscela caustica di Tasha" Grimorio
  with name 'miscela' 'caustica' 'tasha',
       sp_lvl 1, sp_target TG_NEMICO, sp_conc 1, sp_area 1, sp_gittata 30,
       sp_desc "1° livello, azione, concentrazione. Un getto d'acido in linea retta, lungo 9 metri, investe il bersaglio e chi gli sta dietro: TS su Destrezza o all'inizio di ogni loro turno subiscono 2d4 danni da acido (+2d4 per livello di slot superiore), finché non perdono un turno per ripulirsi.",
       cast [ tgt lvl  o d;
           print "Un getto d'acido schiumante ti sgorga dalle mani!^"; t_attacked = 1; caustica_n = 2 * lvl; d = tgt.mdist;
           objectloop (o ofclass Mostro) if (Bersagliabile(o) && o.mdist <= 30 && o.mdist >= d) {
               give o ~ignaro;
               if (MonsterSave(o, DES, SpellDC(), 0)) print (The) o, " si scansa.^";
               else { o.mcond = o.mcond | MC_ACIDO; print (The) o, " è ricopert", (genderandnumber) o, " d'acido!^"; }
           }
       ];

Incantesimo sp_passoveloce "Passo veloce" Grimorio
  with name 'passo' 'veloce',
       sp_lvl 1,
       sp_desc "1° livello, azione. La tua velocità aumenta di 3 metri per un'ora (fino al prossimo riposo).",
       cast [; if (passo_on == 0) { passo_on = 1; t_move = t_move + 10; } "Le gambe si fanno leggere: 3 metri di movimento in più a ogni turno."; ];

Incantesimo sp_purificare "Purificare cibo e bevande" Grimorio
  with name 'purificare' 'cibo' 'bevande',
       parse_name [ n w;    ! la "e" in mezzo al nome non separa due oggetti
           if (NextWord() ~= 'purificare') return 0;
           n = 1; w = NextWord();
           while (w == 'cibo' or 'bevande' or 'e//' or 'and' or comma_word) { n++; w = NextWord(); }
           return n;
       ],
       sp_lvl 1, sp_rituale 1,
       sp_desc "1° livello, azione, rituale. Togli veleni e malattie a cibo e bevande. (Solo descrittivo.)",
       cast [; "Le tue razioni tornano fresche come appena fatte."; ];

Incantesimo sp_ritirata "Ritirata rapida" Grimorio
  with name 'ritirata' 'rapida',
       sp_lvl 1, sp_time TM_BONUS, sp_conc 1,
       sp_desc "1° livello, azione bonus, concentrazione. Scatti subito, e nei turni seguenti SCATTA diventa un'azione bonus.",
       cast [; t_move = t_move + 30; "Il mondo rallenta attorno a te: hai 9 metri di movimento in più."; ];

Incantesimo sp_saltare "Saltare" Grimorio
  with name 'saltare',
       sp_lvl 1,
       sp_desc "1° livello, azione. I tuoi salti triplicano fino al prossimo riposo: vantaggio per scavalcare le trappole che hai individuato.",
       cast [; salto_on = 1; "I polpacci si caricano come molle."; ];

Incantesimo sp_santuario "Santuario" Grimorio
  with name 'santuario',
       sp_lvl 1, sp_time TM_BONUS,
       sp_desc "1° livello, azione bonus. Chi ti attacca deve superare un TS su Saggezza o perde l'attacco. Finisce se attacchi o lanci un incantesimo contro un nemico, e comunque a fine combattimento.",
       cast [; p_cond = p_cond | PC_SANTUARIO; "Una calma sacra ti avvolge: chi vorrà colpirti dovrà vincere la propria esitazione."; ];

Incantesimo sp_trabocchetto "Trabocchetto" Grimorio
  with name 'trabocchetto',
       sp_lvl 1,
       prima [; if (in_combat == 0) rtrue; print "Ci vuole un minuto per prepararlo: non durante un combattimento.^"; rfalse; ],
       sp_desc "1° livello, un minuto (fuori dal combattimento). Nascondi una trappola in questa stanza: il primo nemico che viene verso di te effettua un TS su Destrezza o resta appeso, trattenuto (non può muoversi, svantaggio ai suoi attacchi, vantaggio ai tuoi). Ripete il TS alla fine di ogni suo turno.",
       cast [; snare_in = location; "Disponi una corda in cerchio e la corda svanisce. Il trabocchetto è pronto."; ];

! ========================= 2° LIVELLO =============================
Incantesimo sp_alterare "Alterare se stesso" Grimorio
  with name 'alterare' 'se' 'stesso',
       sp_lvl 2, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Scegli: un altro aspetto (vantaggio a Inganno), artigli (senza armi in mano colpisci con 1d6 danni taglienti, +1 a colpire e ai danni) o branchie e dita palmate.",
       cast [;
           print "^1) Un altro aspetto  2) Artigli  3) Adattamento acquatico^";
           alterato = ReadNumber(1, 3);
           switch (alterato) {
             1: "Il tuo volto cambia come cera calda.";
             2: "Le dita si allungano in artigli affilati. (RINFODERA per combattere a mani nude.)";
           }
           "Ti spuntano branchie sul collo e membrane tra le dita.";
       ];
[ Artigli;
    if (alterato ~= 2) rfalse;
    if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) rfalse;
    rtrue;
];

Incantesimo sp_bocca "Bocca magica" Grimorio
  with name 'bocca' 'magica',
       sp_lvl 2, sp_rituale 1,
       sp_desc "2° livello, un minuto, rituale. Un oggetto ripeterà un messaggio quando accadrà ciò che hai stabilito. (Solo descrittivo.)",
       cast [; "Sul muro si disegna una bocca, ripete a bassa voce le tue parole e svanisce."; ];

Incantesimo sp_fiammaper "Fiamma perenne" Grimorio
  with name 'fiamma' 'perenne',
       sp_lvl 2,
       prima [;
           if (fiamma_perm) { print "Porti già una fiamma perenne.^"; rfalse; }
           if (p_gold >= 50) rtrue;
           print "Serve polvere di rubino per 50 monete d'oro.^"; rfalse;
       ],
       sp_desc "2° livello, azione. Una fiamma fredda che non si spegne mai rischiara il tuo cammino per sempre. Consuma polvere di rubino per 50 monete d'oro.",
       cast [; p_gold = p_gold - 50; fiamma_perm = 1; AggiornaLuce(); "Una fiamma fredda si accende su una fibbia della tua cintura: non si spegnerà più."; ];

Incantesimo sp_ingrandire "Ingrandire/Ridurre" Grimorio
  with name 'ingrandire' 'ridurre' 'ingrandire/ridurre',
       sp_lvl 2, sp_target TG_OPZ, sp_conc 1, sp_gittata 30,
       sp_desc "2° livello, azione, concentrazione. Da solo ingrandisce te: +1d4 ai danni con le armi e vantaggio a prove e TS su Forza. CONTRO un nemico lo riduce: TS su Costituzione o i suoi attacchi infliggono 1d4 danni in meno e ha svantaggio ai TS su Forza.",
       cast [ tgt;
           if (tgt == 0) { p_cond = p_cond | PC_INGRANDITO; "Cresci a vista d'occhio insieme a tutto ciò che porti!"; }
           t_attacked = 1; give tgt ~ignaro;
           if (MonsterSave(tgt, COS, SpellDC(), 0)) { EndConcentration(1); print (The) tgt, " resiste.^"; return; }
           tgt.mcond = tgt.mcond | MC_RIDOTTO; print (The) tgt, " rimpicciolisce!^";
       ];

Incantesimo sp_invisibile "Invisibilità" Grimorio
  with name 'invisibilita' 'invisibilità',
       sp_lvl 2, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Diventi invisibile finché non attacchi o lanci un incantesimo: i nemici hanno svantaggio contro di te e niente attacchi di opportunità, il tuo primo attacco ha vantaggio, e hai vantaggio alle prove di Furtività.",
       cast [; p_cond = p_cond | PC_INVISIBILE; "Guardi le tue mani svanire, poi tutto il resto."; ];

Incantesimo sp_levitazione "Levitazione" Grimorio
  with name 'levitazione',
       sp_lvl 2, sp_target TG_OPZ, sp_conc 1, sp_gittata 60,
       sp_desc "2° livello, azione, concentrazione. Da solo solleva te: i nemici in mischia non ti raggiungono, ma neanche tu raggiungi loro. CONTRO un nemico: TS su Costituzione o resta sospeso a mezz'aria, incapace di muoversi e di colpire in mischia.",
       cast [ tgt;
           if (tgt == 0) { p_cond = p_cond | PC_LEVITA; "I piedi si staccano da terra e sali a mezz'aria."; }
           t_attacked = 1; give tgt ~ignaro;
           if (MonsterSave(tgt, COS, SpellDC(), 0)) { EndConcentration(1); print (The) tgt, " resta con i piedi per terra.^"; return; }
           tgt.mcond = tgt.mcond | MC_LEVITATO; if (tgt.mdist < 20) tgt.mdist = 20;
           print (The) tgt, " si solleva da terra, scalciando nel vuoto!^";
       ];

Incantesimo sp_ragno "Movimenti del ragno" Grimorio
  with name 'movimenti' 'ragno',
       sp_lvl 2, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Cammini su pareti e soffitti: superi senza tiri le trappole che hai individuato.",
       cast [; "Mani e piedi aderiscono alla parete come quelli di un ragno."; ];

Incantesimo sp_pirotecnica "Pirotecnica" Grimorio
  with name 'pirotecnica',
       sp_lvl 2, sp_target TG_NEMICO, sp_gittata 60,
       prima [;
           if (fiaccola in player && fiaccola has light) rtrue;
           print "Ti serve una fiamma da far esplodere: accendi una fiaccola.^"; rfalse;
       ],
       sp_desc "2° livello, azione, gittata 18 metri. La fiamma della tua fiaccola accesa esplode in fuochi d'artificio tra i nemici: TS su Costituzione o il bersaglio e chi gli sta vicino restano accecati fino alla fine del tuo prossimo turno.",
       cast [ tgt  o;
           print "Una scintilla parte dalla fiaccola ed esplode in un tripudio di colori!^"; t_attacked = 1;
           objectloop (o ofclass Mostro) if (Bersagliabile(o) && DistanzaTra(o, tgt) <= 10) {
               give o ~ignaro;
               if (MonsterSave(o, COS, SpellDC(), 0)) print (The) o, " distoglie lo sguardo.^";
               else { Acceca(o, 2); print (The) o, " è accecat", (genderandnumber) o, "!^"; }
           }
       ];
[ Acceca o t; o.mcond = o.mcond | MC_ACCECATO; o.mcieco = t; ];

Incantesimo sp_potenziare "Potenziare caratteristica" Grimorio
  with name 'potenziare' 'caratteristica',
       sp_lvl 2, sp_conc 1,
       sp_desc "2° livello, azione, concentrazione. Scegli una caratteristica: vantaggio a tutte le sue prove (con Costituzione ottieni 2d6 punti ferita temporanei).",
       cast [  n;
           print "^1) Forza  2) Destrezza  3) Costituzione  4) Intelligenza  5) Saggezza  6) Carisma^";
           potenz_ab = ReadNumber(1, 6);
           if (potenz_ab == 3) {
               n = TiraMostra(2, 6, 0); if (n > p_temphp) p_temphp = n;
               "Ti senti robusto come un orso: ", p_temphp, " PF temporanei.";
           }
           n = potenz_ab - 1;
           "Vantaggio alle prove di ", (PrintAbilName) n, ".";
       ];

Incantesimo sp_protveleni "Protezione dai veleni" Grimorio
  with name 'protezione' 'dai' 'veleni',
       sp_lvl 2,
       sp_desc "2° livello, azione. Neutralizzi il veleno che hai in corpo; fino al prossimo riposo hai resistenza ai danni da veleno e vantaggio ai TS contro il veleno.",
       cast [; p_cond = p_cond & (~PC_AVVELENATO); poison_t = 0; veleno_prot = 1; "Un calore pulito ti scorre nel sangue: il veleno non ti fa più paura."; ];

Incantesimo sp_ragnatela "Ragnatela" Grimorio
  with name 'ragnatela',
       sp_lvl 2, sp_target TG_NEMICO, sp_conc 1, sp_area 1, sp_gittata 60,
       sp_desc "2° livello, azione, concentrazione, gittata 18 metri. Una massa di fili appiccicosi avvolge il bersaglio e chi gli sta vicino: TS su Destrezza o restano trattenuti (non possono muoversi, svantaggio ai loro attacchi e ai TS su Destrezza, vantaggio ai tuoi attacchi). Chi non ha nessuno da colpire spende il turno per liberarsi con la Forza.",
       cast [ tgt  o;
           print "Fili spessi e appiccicosi esplodono attorno ", (arta) tgt, "!^"; t_attacked = 1;
           objectloop (o ofclass Mostro) if (Bersagliabile(o) && DistanzaTra(o, tgt) <= 10) {
               give o ~ignaro;
               if (MonsterSave(o, DES, SpellDC(), 0)) print (The) o, " balza fuori dalla ragnatela.^";
               else { o.mcond = o.mcond | MC_TRATTENUTO; print (The) o, " resta impigliat", (genderandnumber) o, "!^"; }
           }
       ];

Incantesimo sp_metallo "Riscaldare il metallo" Grimorio
  with name 'riscaldare' 'metallo',
       sp_lvl 2, sp_target TG_NEMICO, sp_conc 1, sp_gittata 60,
       prima [ tgt;
           if (tgt has umanoide || tgt has inorganico) rtrue;
           print (The) tgt, " non porta addosso niente di metallo.^"; rfalse;
       ],
       sp_desc "2° livello, azione, concentrazione, gittata 18 metri. Il metallo che un umanoide porta addosso (o di cui è fatto un costrutto) diventa rovente: 2d8 danni da fuoco (+1d8 per livello di slot superiore) e TS su Costituzione o svantaggio al suo prossimo attacco. Nei turni seguenti lo riscaldi di nuovo con l'azione bonus (RISCALDA); se non la usi, succede da solo a fine turno.",
       cast [ tgt lvl; metallo_n = lvl; metallo_ora = 1; MetalloScotta(tgt, BonusDanni()); ];

[ MetalloScotta tgt b;
    t_attacked = 1; give tgt ~ignaro;
    print "Il metallo addosso ", (arta) tgt, " diventa rovente! ";
    DamageMonster(tgt, TiraMostra(metallo_n, 8, b), DT_FUOCO, 0);
    if (tgt.mhp > 0) {
        if (~~MonsterSave(tgt, COS, SpellDC(), 0)) { tgt.mcond = tgt.mcond | MC_PROSC; print (The) tgt, " urla e quasi molla la presa."; }
    }
    new_line;
];
[ BonusFuocoAlchimista  b;
    if (p_class == CL_ARTEFICE && p_sub == 2 && p_level >= 5) b = AbilMod(INT);
    if (b < 0) b = 0;
    return b;
];
[ RiscaldaSub;
    if (conc_spell ~= sp_metallo || conc_target == 0) "Non stai riscaldando il metallo di nessuno.";
    if (~~Bersagliabile(conc_target)) "Il bersaglio non è più qui.";
    if (metallo_ora) "L'hai appena riscaldato: potrai rifarlo dal prossimo turno.";
    if (~~UseBonusAction()) rtrue;
    MetalloScotta(conc_target, BonusFuocoAlchimista());
    AfterCombatCommand();
];

Incantesimo sp_scrivere "Scrivere nel cielo" Grimorio
  with name 'scrivere' 'nel' 'cielo',
       sp_lvl 2, sp_rituale 1,
       sp_desc "2° livello, azione, rituale. Scrivi fino a dieci parole con le nuvole. (Solo descrittivo.)",
       cast [; "Lassù, da qualche parte, le nuvole compongono le tue parole."; ];

Incantesimo sp_scurovisione "Scurovisione" Grimorio
  with name 'scurovisione',
       sp_lvl 2,
       sp_desc "2° livello, azione. Vedi al buio per 8 ore (fino al prossimo riposo lungo).",
       cast [; scuro_on = 1; AggiornaLuce(); "Le ombre si sciolgono in sfumature di grigio: ora vedi al buio."; ];

Incantesimo sp_serratura "Serratura arcana" Grimorio
  with name 'serratura' 'arcana',
       sp_lvl 2,
       sp_desc "2° livello, azione. Sigilli una porta che solo tu puoi attraversare. (Solo descrittivo: i nemici non ti inseguono da una stanza all'altra.)",
       cast [; "Un sigillo luminoso si chiude come una serratura: per te, però, resta sempre aperta."; ];

Incantesimo sp_truccocorda "Trucco della corda" Grimorio
  with name 'trucco' 'corda',
       sp_lvl 2,
       prima [; if (in_combat == 0) rtrue; print "Non c'è tempo di arrampicarsi su una corda adesso.^"; rfalse; ],
       sp_desc "2° livello, azione (fuori dal combattimento). Una corda sale verso un rifugio invisibile: in questa stanza puoi fare un riposo breve anche se ci sono nemici che non ti hanno visto.",
       cast [; corda_in = location; "Una corda si drizza da sola e sparisce in una fessura dell'aria. Lassù nessuno ti troverà. (RIPOSA)"; ];

Incantesimo sp_vedereinv "Vedere invisibilità" Grimorio
  with name 'vedere' 'invisibilita' 'invisibilità',
       parse_name [ n;
           if (NextWord() ~= 'vedere') return 0;
           n = 1; if (NextWord() == 'invisibilita' or 'invisibilità') n++;
           return n;
       ],
       sp_lvl 2,
       sp_desc "2° livello, azione. Vedi le creature e gli oggetti invisibili per un'ora. (Solo descrittivo: nelle avventure non ci sono nemici invisibili.)",
       cast [; "Ti guardi attorno con occhi nuovi, ma non c'è nulla di nascosto alla vista."; ];

! Gli incantesimi della lista, oltre a quelli già insegnati da LearnSpells
[ IncantesimiArtefice;
    give sp_allarme conosciuto; give sp_caduta conosciuto; give sp_camuffare conosciuto; give sp_identificare conosciuto;
    give sp_individuazione conosciuto; give sp_luminescenza conosciuto; give sp_miscela conosciuto; give sp_passoveloce conosciuto;
    give sp_purificare conosciuto; give sp_ritirata conosciuto; give sp_saltare conosciuto; give sp_santuario conosciuto;
    give sp_trabocchetto conosciuto;
    if (p_level < 5) return;
    give sp_alterare conosciuto; give sp_bocca conosciuto; give sp_fiammaper conosciuto; give sp_ingrandire conosciuto;
    give sp_invisibile conosciuto; give sp_levitazione conosciuto; give sp_ragno conosciuto; give sp_pirotecnica conosciuto;
    give sp_potenziare conosciuto; give sp_protveleni conosciuto; give sp_ragnatela conosciuto; give sp_metallo conosciuto;
    give sp_scrivere conosciuto; give sp_scurovisione conosciuto; give sp_serratura conosciuto; give sp_truccocorda conosciuto;
    give sp_vedereinv conosciuto;
];

! --- Scelta dei trucchetti (bit in trucchetti_art, nell'ordine dell'elenco) ---
Constant NUM_TRUCCHETTI = 23;
Array lista_trucchetti --> sp_dardofuoco sp_raggiogelo sp_spruzzo sp_stretta sp_guida sp_luce sp_manomagica
    sp_falo sp_fiotto sp_frusta sp_roboante sp_verdefiamma sp_lenza sp_lucidanz sp_messaggio sp_morsa
    sp_pietra sp_prestidig sp_resistenza sp_riparare sp_rombo sp_morenti sp_turbine;

! Senza scelta (creazione rapida): Dardo di fuoco e Mano magica
[ TrucchettiArtefice  b i o;
    b = trucchetti_art; if (b == 0) b = 1 | 64;
    for (i = 0 : i < NUM_TRUCCHETTI : i++) if (b & PowerOfTwo(i)) { o = lista_trucchetti-->i; give o conosciuto; }
];
[ ScegliTrucchettiArtefice  n c i o;
    print "^TRUCCHETTI DELL'ARTEFICE - scegline due:^";
    for (i = 0 : i < NUM_TRUCCHETTI : i++) { o = lista_trucchetti-->i; print i + 1, ") ", (name) o, ": ", (string) o.sp_desc; new_line; }
    trucchetti_art = 0;
    for (n = 0 : n < 2 : n++) {
        for (::) {
            c = ReadNumber(1, NUM_TRUCCHETTI);
            if ((trucchetti_art & PowerOfTwo(c - 1)) == 0) break;
            print "L'hai già scelto.";
        }
        trucchetti_art = trucchetti_art | PowerOfTwo(c - 1);
    }
];

! ==========================================================================
!  Servo omuncolo e Stivali del sentiero tortuoso
! ==========================================================================
[ OmuncoloAttacca o  r hit tot dmg;
    hit = ProfBonus() + AbilMod(INT);
    r = random(20); tot = r + hit;
    print "^Il tuo servo omuncolo scaglia un colpo di forza contro ", (the) o, ": d20 (", r, ") ", (PrintSigned) hit, " = ", tot, " contro CA ", o.mac;
    if (r ~= 20 && (r == 1 || tot < o.mac)) { print ": mancato!^"; return; }
    print ": colpito! ";
    give o ~ignaro;
    dmg = TiraMostra(1 + (r == 20), 4, ProfBonus());
    DamageMonster(o, dmg, DT_FORZA, r == 20);
    new_line;
];
[ OmuncoloSub  tgt;
    if ((infusioni & IN_OMUNCOLO) == 0) "Non hai un servo omuncolo.";
    tgt = noun; if (tgt == 0 || ~~(tgt ofclass Mostro)) tgt = FirstHostile();
    if (tgt == 0) "Il tuo servo omuncolo ti svolazza attorno, curioso. Non c'è nessuno da attaccare.";
    if (tgt has morto) "È già morto.";
    if (~~Provoke(tgt)) "Non hai motivo di farlo.";
    if (~~EnsureCombat()) rtrue;
    if (~~Bersagliabile(tgt)) { AfterCombatCommand(); rtrue; }
    if (~~UseBonusAction()) rtrue;
    OmuncoloAttacca(tgt);
    AfterCombatCommand();
];
! Incanalare magia: un incantesimo a contatto parte dall'omuncolo (la sua reazione). True se lo porta lui
[ OmuncoloIncanala tgt;
    if ((infusioni & IN_OMUNCOLO) == 0 || om_reazione || tgt.mdist <= 5) rfalse;
    print "[Fai portare l'incantesimo a contatto al tuo servo omuncolo? (sì/no)] ";
    if (YesOrNo() == 0) rfalse;
    om_reazione = 1; print "(L'omuncolo vola fino ", (arta) tgt, ".) ";
    rtrue;
];

[ SentieroSub;
    if ((infusioni & IN_SENTIERO) == 0) "Non hai gli stivali del sentiero tortuoso.";
    if (~~in_combat) "Puoi camminare: non c'è nessun nemico da cui sfuggire.";
    if (t_mosso == 0) "Gli stivali ti riportano solo dove sei già stato in questo turno: prima muoviti.";
    if (~~UseBonusAction()) rtrue;
    MoveAway(15); t_mosso = 0;
    print "Batti i tacchi e ti ritrovi 4,5 metri più indietro, dov'eri un attimo fa, senza che nessuno possa colpirti.^";
    AfterCombatCommand();
];

! Fine del tuo turno: se non hai usato l'azione bonus, il metallo scotta ancora o l'omuncolo attacca
[ FineTurnoServitori  o k;
    k = metallo_ora; metallo_ora = 0; om_reazione = 0;
    if (t_bonus == 0) return;
    if (k == 0 && conc_spell == sp_metallo && Bersagliabile(conc_target)) {
        t_bonus = 0; new_line; MetalloScotta(conc_target, BonusFuocoAlchimista()); return;
    }
    if (infusioni & IN_OMUNCOLO) { o = FirstHostile(); if (o) { t_bonus = 0; OmuncoloAttacca(o); } }
];

! ==========================================================================
!  Replicare un oggetto magico
! ==========================================================================
Class OggettoReplicato
  with repl_lv 2, repl_desc "", cariche 0, cariche_max 0,
       description [;
           print (The) self, ": ", (string) self.repl_desc;
           if (self.cariche_max) print " Cariche: ", self.cariche, "/", self.cariche_max, ".";
           if (self has worn) print " Addosso a te.";
           new_line; rtrue;
       ];

! Spende l'azione (in combattimento) e una carica: false se non si può
[ UsaCarica o;
    if (o.cariche == 0) { print (The) o, " non ha più cariche: si ricarica con un riposo lungo.^"; rfalse; }
    if (in_combat) { if (~~UseAction()) rfalse; }
    o.cariche--;
    rtrue;
];

OggettoReplicato bacchetta_segreti "bacchetta dei segreti"
  with name 'bacchetta' 'segreti', cariche_max 3,
       repl_desc "USALA per scoprire le trappole nella stanza (3 cariche).",
       usa [ t  nuova;
           if (~~UsaCarica(self)) rtrue;
           t = TrapHere();
           if (t) nuova = (t.trovata == 0);
           if (nuova) { t.trovata = 1; print "La bacchetta vibra e punta da sola. ", (string) t.testo_trovata; new_line; }
           else print "La bacchetta resta immobile: nient'altro di nascosto, qui.^";
           AfterCombatCommand(); rtrue;
       ],
  has  female;

OggettoReplicato bacchetta_magico "bacchetta di individuazione del magico"
  with name 'bacchetta' 'individuazione' 'magico', cariche_max 3,
       repl_desc "USALA per vedere quali oggetti attorno a te sono magici (3 cariche).",
       usa [; if (~~UsaCarica(self)) rtrue; IndividuaMagico(); AfterCombatCommand(); rtrue; ],
  has  female;

OggettoReplicato borsa_conservante "borsa conservante"
  with name 'borsa' 'conservante', capacity 100,
       repl_desc "dentro è molto più grande che fuori e pesa sempre poco.",
  has  female container open openable;

OggettoReplicato copricapo_acqua "copricapo del respirare sott'acqua"
  with name 'copricapo' 'respirare',
       repl_desc "ti avvolge la testa in una bolla d'aria. (Solo descrittivo.)",
  has  clothing;

OggettoReplicato corda_scalare "corda per scalare"
  with name 'corda' 'scalare',
       repl_desc "diciotto metri di corda di seta che si muove e si annoda da sola. (Solo descrittivo.)",
       usa [; "La corda si solleva come un serpente, aspetta un ordine e si riavvolge."; ],
  has  female;

Class FialaAcido
  with name 'fiala' 'fiale' 'acido',
       plural "fiale d'acido",
       frantumi "La fiala d'acido si rompe e corrode quel che tocca.",
       description "Una fiala d'acido. Lanciala contro un nemico (LANCIA FIALA CONTRO ...): TS su Destrezza o 2d6 danni da acido.",
       lancio_speciale [ tgt;
           remove self; t_attacked = 1;
           print "Scagli la fiala d'acido contro ", (the) tgt, ". ";
           if (MonsterSave(tgt, DES, 8 + AbilMod(DES) + ProfBonus(), 0)) { print "La schiva!^"; return; }
           DamageMonster(tgt, TiraMostra(2, 6, 0), DT_ACIDO, 0); new_line;
       ],
  has  female;
FialaAcido fiala_acido1 "fiala d'acido";
FialaAcido fiala_acido2 "fiala d'acido";

OggettoReplicato giara_alchemica "giara alchemica"
  with name 'giara' 'alchemica', cariche_max 1,
       repl_desc "USALA una volta al giorno: versa acido (due fiale da lanciare), vino, acqua o miele.",
       usa [ k;
           if (~~UsaCarica(self)) rtrue;
           print "Che cosa deve versare la giara?^1) Acido  2) Vino  3) Acqua  4) Miele^";
           k = ReadNumber(1, 4);
           switch (k) {
             1: move fiala_acido1 to player; move fiala_acido2 to player; print "Riempi due fiale d'acido.^";
             2: print "Un vino onesto, meglio di quello di molte taverne.^";
             3: print "Acqua fresca e pulita.^";
             4: print "Miele denso e dorato.^";
           }
           AfterCombatCommand(); rtrue;
       ],
  has  female;

OggettoReplicato occhiali_notte "occhiali della notte"
  with name 'occhiali' 'notte',
       repl_desc "finché li indossi vedi al buio.",
       after [; Wear, Disrobe, Drop, Insert: AggiornaLuce(); rfalse; ],
  has  clothing pluralname;

OggettoReplicato pietre_parlanti "pietre parlanti"
  with name 'pietre' 'parlanti',
       repl_desc "chi ne tiene una può parlare con chi ha l'altra. (Solo descrittivo.)",
  has  female pluralname;

OggettoReplicato anello_acqua "anello del camminare sull'acqua"
  with name 'anello' 'camminare', repl_lv 6,
       repl_desc "cammini sull'acqua come sul selciato. (Solo descrittivo.)",
  has  clothing;

OggettoReplicato flauto_incantatore "flauto incantatore"
  with name 'flauto' 'incantatore', repl_lv 6, cariche_max 3,
       repl_desc "USALO in combattimento: i nemici entro 9 metri effettuano un TS su Saggezza (CD 15) o restano spaventati (svantaggio ai loro attacchi e non osano avvicinarsi); ripetono il TS alla fine di ogni loro turno (3 cariche).",
       usa [ o;
           if (~~in_combat) "Il suono inquietante si spegne senza spaventare nessuno.";
           if (~~UsaCarica(self)) rtrue;
           print "Una melodia lugubre riempie l'aria.^";
           objectloop (o ofclass Mostro) if (Bersagliabile(o) && o.mdist <= 30) {
               if (MonsterSave(o, SAG, 15, 0)) print (The) o, " non si lascia impressionare.^";
               else { o.mcond = o.mcond | MC_SPAVENTATO; print (The) o, " sbianca di terrore!^"; }
           }
           AfterCombatCommand(); rtrue;
       ];

OggettoReplicato guanti_ladreschi "guanti ladreschi"
  with name 'guanti' 'ladreschi', repl_lv 6,
       repl_desc "+5 alle prove di Rapidità di Mano (anche per scassinare e disinnescare) finché li indossi.",
  has  clothing pluralname;

OggettoReplicato lanterna_rivelazione "lanterna della rivelazione"
  with name 'lanterna' 'rivelazione', repl_lv 6,
       repl_desc "fa luce e rende visibile ciò che è invisibile.",
  has  female light;

OggettoReplicato lenti_charme "lenti dello charme"
  with name 'lenti' 'charme', repl_lv 6, cariche_max 3,
       repl_desc "USALE davanti a una creatura guardinga: TS su Saggezza (CD 13) o ti considera un amico (3 cariche).",
       usa [ m;
           m = WaryHere();
           if (in_combat || m == 0) "Non c'è nessuno che tu possa affascinare.";
           if (~~UsaCarica(self)) rtrue;
           print "Fissi ", (the) m, " negli occhi. ";
           if (MonsterSave(m, SAG, 13, 0)) { print (The) m, " scuote la testa, infastidit", (genderandnumber) m, ".^"; rtrue; }
           print "Lo sguardo si addolcisce.^"; WaryPacified(m, 2); rtrue;
       ],
  has  clothing female pluralname;

OggettoReplicato mantello_manta "mantello della manta"
  with name 'mantello' 'manta', repl_lv 6,
       repl_desc "ti fa nuotare e respirare sott'acqua. (Solo descrittivo.)",
  has  clothing;

OggettoReplicato mantello_elfico "mantello elfico"
  with name 'mantello' 'elfico', repl_lv 6,
       repl_desc "vantaggio alle prove di Furtività finché lo indossi.",
  has  clothing;

OggettoReplicato stivali_elfici "stivali elfici"
  with name 'stivali' 'elfici', repl_lv 6,
       repl_desc "i tuoi passi non fanno rumore: vantaggio alle prove di Furtività finché li indossi.",
  has  clothing pluralname;

[ Replicabile o; if (o ofclass OggettoReplicato && parent(o) == 0 && p_level >= o.repl_lv) rtrue; rfalse; ];
[ CiSonoReplicabili  o; objectloop (o ofclass OggettoReplicato) if (Replicabile(o)) rtrue; rfalse; ];

[ ReplicaOggetto  o n c scelto;
    print ".^Quale oggetto vuoi replicare?^";
    objectloop (o ofclass OggettoReplicato) if (Replicabile(o)) { n++; print n, ") ", (name) o, ": ", (string) o.repl_desc; new_line; }
    c = ReadNumber(1, n); n = 0;
    objectloop (o ofclass OggettoReplicato) if (Replicabile(o)) { n++; if (n == c) scelto = o; }
    move scelto to player; scelto.cariche = scelto.cariche_max;
    if (scelto has clothing) give scelto worn;
    AggiornaLuce();
    print "Dalle tue mani esce: ", (name) scelto;
];
[ StampaReplicati  o n;
    print " (";
    objectloop (o ofclass OggettoReplicato) if (parent(o)) { if (n) print ", "; n++; print (name) o; }
    print ")";
];
! Quando cambi infusioni gli oggetti replicati svaniscono; quel che c'era nella borsa resta a te
[ RimuoviReplicati  o;
    while (child(borsa_conservante)) move child(borsa_conservante) to player;
    objectloop (o ofclass OggettoReplicato) if (parent(o)) { give o ~worn; remove o; }
    AggiornaLuce();
];
[ RicaricaReplicati  o;
    objectloop (o ofclass OggettoReplicato) if (parent(o) && o.cariche < o.cariche_max) {
        if (o == lenti_charme || o == giara_alchemica) o.cariche = o.cariche_max;
        else { o.cariche = o.cariche + random(3); if (o.cariche > o.cariche_max) o.cariche = o.cariche_max; }
    }
];
