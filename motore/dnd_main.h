! ==========================================================================
!  dnd_main.h  -  Punti d'ingresso della libreria Inform e comandi generici
!                 del motore D&D (va incluso dopo dnd_mondo.h)
! ==========================================================================

[ DrawStatusLine width;
    AggiornaMagici();
    if (gg_statuswin == 0) return;
    if (location == nothing || parent(player) == nothing) return;
    StatusLineHeight(gg_statuswin_size);
    MoveCursor(1, 1);
    width = ScreenWidth();
    spaces width;
    MoveCursor(1, 2);
    print (name) location;
    if (width > 70 && p_class) {
        MoveCursor(1, width - 42);
        print "PF ", p_hp, "/", p_maxhp;
        if (p_temphp) print "+", p_temphp;
        print "  CA ", PlayerAC(), "  Liv ", p_level;
        if (in_combat) print "  [COMBATTIMENTO]";
        else if (sneaking) print "  [FURTIVO]";
    }
    MainWindow();
];

! L'arrivo in una stanza: livello, testo del primo ingresso, indizi, trappole, saluti e grida.
[ ArrivoInStanza;
    last_room = location; turns_in_room = 0;
    if (location ofclass Stanza && location.livello_su == 1) { location.livello_su = 0; SaliDiLivello(); }
    if (location provides arrival) location.arrival(); else ArrivalStealth();
    TrapArrival();
    if (deadflag) return;
    WaryGreeting();
    GridaMostri();
];

! Il primo sguardo della partita, o la stanza che si vede accendendo la fiaccola:
! l'arrivo avviene subito, non dopo il comando successivo.
Global inizio_partita = 1;
[ LookRoutine;
    if (parent(player) ~= location) return;
    if (inizio_partita) { inizio_partita = 0; ArrivoInStanza(); return; }
    if (last_room == thedark && location ~= thedark) ArrivoInStanza();
];

[ TimePasses;
    if (deadflag) return;
    if (location ~= last_room) {
        ArrivoInStanza();
        if (deadflag) return;
    } else {
        turns_in_room++;
        if (location provides room_turn) location.room_turn();
        if (deadflag) return;
        WaryTick();
        if ((~~in_combat) && DormantHere() && turns_in_room >= 3) WakeDormant(0);
    }
    if (deadflag) return;
    if ((~~in_combat) && ActiveHostilesHere()) StartCombat();
];

[ GamePreRoutine  o t;
    ! ESCI DALLA CELLA: "cella" è la porta, e uscire da una porta vuol dire attraversarla
    ! (anche ENTRA NELLA PORTA, ATTRAVERSA LA PORTA: si va nella sua direzione, con i messaggi del motore)
    if ((action == ##Exit or ##Enter || (action == ##Go && noun notin Compass)) && noun && noun has door)
        objectloop (o in Compass) if (location provides (o.door_dir) && location.(o.door_dir) == noun) <<Go o>>;
    if (in_combat) {
        switch (action) {
          ##Wait, ##Sleep: PassSub(); rtrue;
          ##Go:
            if (noun == 0) rfalse;
            o = location.(noun.door_dir);
            if (o == 0) rfalse;
            ! uscita bloccata (una frase o una routine che non porta altrove) o porta chiusa: niente fuga
            if (metaclass(o) == String) rfalse;
            if (metaclass(o) == Routine) { o = RunRoutines(location, noun.door_dir); if (o == 0) rfalse; if (o == 1) rtrue; }
            if (o has door && o hasnt open) rfalse;
            if (OpportunityAttacks()) rtrue;
            if (deadflag) rtrue;
            print "Ti sottrai al combattimento e fuggi!^";
            AbortCombat();
            rfalse;
        }
    }
    if (action == ##Open && noun has door && noun has locked) return LockedDoor(noun, 0);
    if ((action == ##Attack || action == ##BreakObj) && noun && noun hasnt animate
        && noun provides cd_rompere && noun.cd_rompere > 0) return RompiOggetto(noun);
    if (action == ##Go && in_combat == 0 && noun ofclass CompassDirection) {
        t = TrapHere();
        if (t && t.trap_dir == noun.door_dir) { if (~~PassTrap(t)) rtrue; if (deadflag) rtrue; }
        o = location.(noun.door_dir);
        if (o ofclass Routine) o = 0;
        if (o && o has door && o hasnt open) {
            if (o has locked) { if (LockedDoor(o, 1)) rtrue; }
            else { give o open; print "(Prima apri ", (the) o, ")^"; }
        }
    }
    if (action == ##ThrowAt && second ofclass Mostro) {
        if ((noun ofclass Arma && (noun.wprops & WP_LANCIO)) || noun provides lancio_speciale)
            return ThrowAttack(noun, second);
    }
    rfalse;
];

[ AbortCombat  o;
    in_combat = 0;
    p_cond = p_cond & (~PC_SCHIVATA) & (~PC_IRRUENTO) & (~PC_DISIMPEGNO) & (~PC_SCUDO) & (~PC_MIRA) & (~PC_NASCOSTO) & (~PC_IRA);
    if (conc_spell) { if (DuraOltre(conc_spell) == 0) EndConcentration(1); }
    spirit_weapon = 0; cannon_hp = 0; unto_fine = 0; immagini = 0; AzzeraArtefice(); AzzeraClassi();
    objectloop (o ofclass Mostro) { o.mdist = 30; o.mcond = 0; o.vex_t = 0; o.trac_t = 0; }
    last_room = 0;
];

[ DeathMessage;
    if (deadflag == 3) print "Hai vinto";
];

[ AfterLife;
    if (deadflag == 1) {
        print "^Il tuo eroe è caduto.^";
        print "Scrivi ANNULLA per tornare indietro di una mossa, oppure scegli qui sotto.^";
    }
];

! Porta chiusa a chiave: usa da solo l'unica chiave, chiede quale se ne hai
! più d'una, oppure spiega le alternative. moving: per il comando di movimento
[ LockedDoor door moving  k cnt last;
    objectloop (k in player) if (k ofclass Chiave) { cnt++; last = k; }
    ! Se tra le chiavi c'è quella giusta, la usa da sola
    if (door provides with_key && door.with_key && door.with_key in player) { cnt = 1; last = door.with_key; }
    ! Altrimenti nessuna chiave entra, anche quando la porta non ha proprio una chiave (si scassina o si sfonda)
    else if (cnt > 0) {
        print (The) door, " è chiusa a chiave e nessuna delle tue chiavi entra nella serratura.";
        if (strumenti_scasso in player) print " Puoi provare a SCASSINARLA con gli strumenti da scasso";
        else if (door provides with_key && door.with_key) print " Cerca la chiave giusta";
        else " Puoi tentare di SFONDARLA.";
        " o tenta di SFONDARLA.";
    }
    if (cnt == 1) {
        print "(con ", (the) last, ")^";
        <Unlock door last>;
        if (door has open && moving) rfalse;
        rtrue;
    }
    print (The) door, " è chiusa a chiave e non hai la chiave.";
    if (strumenti_scasso in player) print " Puoi provare a SCASSINARLA con gli strumenti da scasso";
    else if (door provides with_key && door.with_key) print " Puoi cercare la chiave";
    else " Puoi tentare di SFONDARLA.";
    " o tentare di SFONDARLA.";
];

[ UseSub  o;
    if (noun ofclass Pozione) <<Drink noun>>;
    if (noun provides lancio_speciale) "Contro chi? (LANCIA ", (the) noun, " CONTRO ...)";
    if (noun ofclass Chiave || noun == strumenti_scasso) {
        objectloop (o ofclass Object) if (o has lockable && o has locked && TestScope(o)) <<UseOn noun o>>;
        "Qui non c'è niente da aprire.";
    }
    if (noun provides usa) return noun.usa();
    ! USA L'OCCHIO davanti a Dodici: la battuta del dialogo che lo richiede
    objectloop (o ofclass Mostro) if (o in location && DialogoConOggetto(o, noun)) rtrue;
    "Non sai bene come usare ", (the) noun, ".";
];

[ UseOnSub;
    if (second has lockable) {
        if (noun ofclass Chiave || noun == strumenti_scasso) <<Unlock second noun>>;
    }
    if (second ofclass Mostro && (noun provides lancio_speciale || (noun ofclass Arma && noun.wprops & WP_LANCIO)))
        <<ThrowAt noun second>>;
    if (noun ofclass Pozione) <<Drink noun>>;
    if (noun ofclass Magico) return UsaMagico(noun, second);
    "Non succede niente.";
];

[ StairsDownSub;
    if (location.d_to) <<Go d_obj>>;
    "Qui non ci sono scale che scendono.";
];

[ StairsUpSub;
    if (location.u_to) <<Go u_obj>>;
    "Qui non ci sono scale da salire.";
];

[ TalkToSub  m o;
    ! conversazioni a scelta multipla (dnd_dialoghi.h): con chi è indicato
    ! o, se non si dice con chi, con il primo personaggio presente che ha qualcosa da dire
    m = noun;
    if (m == 0 || m == player) {
        m = 0;
        objectloop (o ofclass Mostro) if (o in location && HaDialogo(o)) { m = o; break; }
    }
    if (m && HaDialogo(m)) {
        if (in_combat) "Non è il momento di chiacchierare: sei nel mezzo di un combattimento!";
        AvviaDialogo(m); rtrue;
    }
    if (SocialTalk(noun)) rtrue;
    if (noun == 0) "Qui non c'è nessuno con cui parlare.";
    print_ret (The) noun, " non ha niente da dirti.";
];

[ BribeSub; if ((noun == 0 || noun has guardingo) && BribeWary()) rtrue;
    if (noun && noun ~= player && noun has animate) print_ret (The) noun, " non vuole il tuo denaro.";
    "Nessuno qui accetta il tuo denaro."; ];

[ PickLockSub;
    if (strumenti_scasso notin player) "Ti servono degli strumenti da scasso.";
    <<Unlock noun strumenti_scasso>>;
];

[ BreakObjSub;
    if (noun provides spezza) return noun.spezza();
    <<Attack noun>>;
];

[ HelpSub;
    print "^COME SI GIOCA^
    Scrivi comandi in italiano: GUARDA, ESAMINA <cosa>, PRENDI, INVENTARIO, NORD/SUD/EST/OVEST (N/S/E/O),
    SU/GIÙ, APRI, LEGGI, PREMI... Si può scrivere con naturalezza: VOGLIO PRENDERE LA CHIAVE, LA PRENDO, PRENDILA,
    APRI LA PORTA E POI ENTRA. Il gioco segue le regole di D&D 2024: i dadi vengono tirati e mostrati.^^
    PERSONAGGIO: SCHEDA (caratteristiche, privilegi, risorse), INCANTESIMI, CONDIZIONI.^
    OGGETTI MAGICI: ESAMINA <oggetto> ne mostra la scheda, SINTONIZZATI CON <oggetto> (al massimo tre), SINTONIA.^
    RIPOSO: RIPOSA (riposo breve: spendi Dadi vita, max 2) e RIPOSO LUNGO (solo in un luogo sicuro, una volta).^^
    COMBATTIMENTO (a turni, in ordine di iniziativa). Nel tuo turno hai un'AZIONE, un'AZIONE BONUS,
    una REAZIONE e 9 metri di movimento. Le distanze sono indicate per ogni nemico.^
      Azioni: ATTACCA <nemico> [CON <arma>], LANCIA <oggetto> CONTRO <nemico> (armi da lancio, acqua santa, fuoco dell'alchimista),
      LANCIA <incantesimo> [CONTRO <nemico>], USA <oggetto magico> [CONTRO <nemico>], SCHIVATI, DISIMPEGNATI, SCATTA, NASCONDITI,
      SPINGI <nemico> (lo butti a terra), USA/BEVI <oggetto>.^
      Movimento: attaccando in mischia ti avvicini da solo; ARRETRA per allontanarti (attacchi di opportunità
      se non ti sei disimpegnato); fuggire da un'uscita interrompe il combattimento.^
      PASSA (o P, o ASPETTA) termina il turno. IMPUGNA <arma> cambia arma (gratis).^
      Più nemici con lo stesso nome sono numerati: ATTACCA SCHELETRO 2 (o IL SECONDO SCHELETRO).
      ATTACCA da solo, o un nome senza numero, continua sull'ultimo nemico che hai attaccato.^^
    AZIONI BONUS (una per turno, prima o dopo l'azione). Per tutti: BEVI una pozione.
    Per classe: IRA (barbaro); RECUPERA ENERGIE (guerriero); NASCONDITI, DISIMPEGNATI, SCATTA con l'Azione
    scaltra e MIRA (ladro, dal 2° e 3° livello); IMPONI LE MANI e Punizione divina dopo un colpo (paladino);
    SPARA con il cannone (artefice artigliere, 3° livello); ASSALTO, RAFFICA, DIFESA, VENTO, DISIMPEGNATI, SCATTA (monaco); BESTIA (ranger Signore delle bestie);
    RISANA (warlock Celestiale); SCATTA con l'Impeto di adrenalina (orco). Incantesimi
    bonus: Parola guaritrice, Scudo della fede, Favore divino, Arma spirituale, Ristorare inferiore,
    Marchio del cacciatore (ranger), Sortilegio (warlock).^
    Scrivi BONUS per vedere quelle del tuo personaggio.^";
    print "^Le tue: "; PrintBonusOptions(0); print ".^";
    print "^
    PRIVILEGI: IRA, IRRUENTO (barbaro); RECUPERA ENERGIE, AZIONE IMPETUOSA (guerriero);
    MIRA e Azione scaltra automatica su NASCONDITI/DISIMPEGNATI/SCATTA (ladro); IMPONI LE MANI,
    ARMA SACRA, SENSO DIVINO (paladino; la Punizione divina ti viene proposta quando colpisci);
    SCINTILLA DIVINA [CONTRO <nemico>], SCACCIA NON MORTI, PRESERVA VITA (chierico);
    CREA CANNONE, SPARA [CONTRO <nemico>] (artefice); SOFFIA [CONTRO <nemico>] (dragonide);
    Sottoclassi (dal 3° livello): PREGA (zelota); SPLENDORE, DUPLICITÀ, ASSALTO (chierico della Luce, dell'Inganno,
    della Guerra); ASSALTO, RINFODERA (lama dell'anima); PRESAGIO [1/2] (divinatore); ILLUSIONE <nemico> (illusionista);
    COLLERA, VOTO <nemico> (paladino degli Antichi, di Vendetta); CAMPO, MODELLO, RINFODERA (artefice armaiolo);^    INFUSIONI, INFONDI, RICARICA, OMUNCOLO <nemico>, SENTIERO (artefice); SFERA, RISCALDA, PIETRA CONTRO <nemico> (incantesimi dell'artefice già attivi).
    PREDA, BESTIA <nemico> (ranger); SUPPLICHE, SCALTREZZA, RISANA, LEGAME <nemico> (warlock); RAFFICA, DIFESA, VENTO, RISANA,
    OMBRA, BALZO <nemico>, ELEMENTI, ESPLOSIONE <nemico> (monaco); MANGIA BACCHE.^
    Manovre, Colpo psionico, Colpo guidato e simili ti vengono proposti durante l'attacco.^
    PADRONEGGIA <arma> (dopo un riposo lungo). Scudo è una reazione: ti viene proposto quando vieni colpito.^
    SLOT <n> fa usare al prossimo incantesimo uno slot di livello n (fino al 3°).^^
    ESPLORAZIONE: NASCONDITI fuori dal combattimento ti fa muovere FURTIVAMENTE (SCOPERTO per smettere);
    INTIMIDISCI, PERSUADI, INGANNA, PAGA <creatura>; SCASSINA <porta>; SFONDA <porta>; DISINNESCA (trappole);
    APRI <porta> (usa da sola la chiave giusta); SALI/SCENDI LE SCALE; SPEZZA <oggetto>;
    ROMPI o FORZA <forziere, mobile...>: una prova di Forza (Atletica), un solo tentativo, con vantaggio se hai un piede di porco;
    il contenuto cade a terra, ma ciò che è fragile può andare in pezzi; PERQUISISCI <nemico sconfitto> per prendere quello che aveva addosso.^^
    AVANZAMENTO: "; AiutoAvanzamento(); print "^
    INFO <argomento> spiega una caratteristica, un'abilità, un privilegio, un incantesimo, una condizione o una regola
    (INFO da solo per l'elenco).^
    SALVA e CARICA funzionano in ogni momento. ANNULLA torna indietro di una mossa.^";
];
