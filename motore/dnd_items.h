! ==========================================================================
!  dnd_items.h  -  Armi, armature, scudo, oggetti consumabili
! ==========================================================================

Constant WP_ACCURATA = 1; Constant WP_LEGGERA = 2;  Constant WP_PESANTE = 4;
Constant WP_DUEMANI = 8;  Constant WP_VERSATILE = 16; Constant WP_LANCIO = 32;
Constant WP_DISTANZA = 64; Constant WP_GUERRA = 128; Constant WP_PORTATA = 256;

Constant MA_DOPPIO = 1; Constant MA_STRISCIO = 2; Constant MA_GRAFFIO = 3;
Constant MA_LENTEZZA = 4; Constant MA_PROSC = 5; Constant MA_ROVESC = 6;
Constant MA_SPINTA = 7; Constant MA_VESSAZIONE = 8;

Attribute padroneggiata;
Attribute infusa;

Global arma_impugnata = 0;

[ PrintMasteryName m;
    switch (m) {
      MA_DOPPIO: print "Doppio fendente"; MA_STRISCIO: print "Colpo di striscio";
      MA_GRAFFIO: print "Graffio"; MA_LENTEZZA: print "Lentezza";
      MA_PROSC: print "Prosciugamento"; MA_ROVESC: print "Rovesciamento";
      MA_SPINTA: print "Spinta"; MA_VESSAZIONE: print "Vessazione";
    }
];

[ MasterySlots;
    switch (p_class) {
      CL_GUERRIERO: return 3;
      CL_BARBARO, CL_LADRO, CL_PALADINO, CL_RANGER: return 2;
    }
    return 0;
];

[ CountMastered  o n;
    objectloop (o ofclass Arma) if (o has padroneggiata) n++;
    return n;
];

Class Arma
  with dmg_n 1, dmg_d 6, dmg_t DT_TAGLIENTE, wprops 0, mastery 0, vers_d 0,
       gittata 0,
       description [;
           print (The) self, ": ", self.dmg_n, "d", self.dmg_d, " danni ", (PrintDmgType) self.dmg_t;
           if (self.wprops & WP_VERSATILE) print " (", self.dmg_n, "d", self.vers_d, " a due mani)";
           print ". Proprietà:";
           if (self.wprops & WP_GUERRA) print " da guerra"; else print " semplice";
           if (self.wprops & WP_ACCURATA) print ", accurata";
           if (self.wprops & WP_LEGGERA) print ", leggera";
           if (self.wprops & WP_PESANTE) print ", pesante";
           if (self.wprops & WP_DUEMANI) print ", a due mani";
           if (self.wprops & WP_VERSATILE) print ", versatile";
           if (self.wprops & WP_LANCIO) print ", da lancio";
           if (self.wprops & WP_DISTANZA) print ", a distanza (munizioni)";
           print ". Padronanza: ", (PrintMasteryName) self.mastery;
           if (self has padroneggiata) print " (la padroneggi)";
           if (self has infusa) print ". È infusa: +1 ai tiri per colpire e per i danni";
           if (self == arma_impugnata) print ". La stai impugnando";
           ".";
       ],
       before [;
         Drop: if (self == arma_impugnata) arma_impugnata = 0;
       ];

[ IsProficientWeapon w;
    if (w == 0) rtrue;
    switch (p_class) {
      CL_BARBARO, CL_GUERRIERO, CL_PALADINO, CL_RANGER: rtrue;
      CL_MONACO: if (ArmaMonaco(w)) rtrue;
      CL_WARLOCK: if (ArmaPatto(w)) rtrue;
      CL_LADRO: if ((w.wprops & WP_GUERRA) == 0) rtrue;
                if (w.wprops & (WP_ACCURATA | WP_LEGGERA)) rtrue; rfalse;
      CL_CHIERICO: if (p_order == 1) rtrue;
      CL_ARTEFICE: if (p_sub == 4 && p_level >= 3) rtrue;    ! Fabbro da battaglia: armi da guerra
    }
    if ((w.wprops & WP_GUERRA) == 0) rtrue;
    rfalse;
];

Class Armatura
  with ca_base 11, ca_dexmax (-1), ca_tipo 1,   ! dexmax -1 = illimitato; 0 = nessuno. tipo 1 leggera 2 media 3 pesante
       description [;
           print "Un'armatura ";
           switch (self.ca_tipo) { 1: print "leggera"; 2: print "media"; 3: print "pesante"; }
           print ": CA ", self.ca_base;
           if (self.ca_dexmax == -1) print " + mod. Destrezza";
           if (self.ca_dexmax > 0) print " + mod. Destrezza (max ", self.ca_dexmax, ")";
           if (self has worn) print ". La indossi";
           ".";
       ],
       before [ o pesante;
         Wear: if (in_combat) "Non puoi indossare un'armatura nel mezzo di un combattimento!";
               objectloop (o ofclass Armatura)
                   if (o ~= self && o in player && o has worn)
                       "Hai già addosso ", (the) o, ": prima devi toglierl", (genderandnumber) o, ".";
               if (self.ca_tipo == 3) {
                   pesante = 0;
                   if (p_class == CL_GUERRIERO or CL_PALADINO || p_order == 1) pesante = 1;
                   if (p_class == CL_ARTEFICE && p_sub == 3 && p_level >= 3) pesante = 1;   ! Armaiolo
                   if (pesante == 0) "Non hai competenza nelle armature pesanti.";
               }
               if (self.ca_tipo >= 2 && p_class == CL_MAGO or CL_LADRO or CL_WARLOCK)
                   "Non hai competenza in questo tipo di armatura.";
               if (p_class == CL_MONACO)
                   "Un monaco non ha competenza nelle armature: indossandola perderesti le Arti marziali.";
               if (p_class == CL_MAGO && self.ca_tipo >= 1)
                   "Un mago non ha competenza nelle armature: ti impaccerebbe nei gesti degli incantesimi.";
       ],
  has  clothing;

! --- Oggetti ricorrenti ---------------------------------------------------
! Scudo: +2 alla CA quando è imbracciato (uno solo alla volta)
Class Scudo
  with description [; print "Uno scudo di legno rinforzato con il ferro: +2 alla CA";
           if (self has worn) print ". Lo imbracci";
           "."; ],
       before [ o;
         Wield: <<Wear self>>;   ! IMBRACCIA LO SCUDO
         Wear: if (in_combat) "Non c'è tempo per imbracciare lo scudo adesso.";
               if (p_class == CL_MAGO or CL_LADRO or CL_WARLOCK or CL_MONACO) "Non hai competenza negli scudi.";
               o = ScudoImbracciato();
               if (o && o ~= self) "Imbracci già ", (the) o, ".";
               if (arma_impugnata && arma_impugnata.wprops & WP_DUEMANI)
                   "Stai impugnando un'arma a due mani.";
       ],
  has  clothing;

[ ScudoImbracciato  o;
    objectloop (o in player) if (o ofclass Scudo && o has worn) return o;
    return 0;
];

Scudo scudo_obj "scudo"
  with name 'scudo';

Class Pozione
  with heal_n 2, heal_d 4, heal_b 2,
       ! due pozioni con la stessa cura sono identiche per il parser: BEVI LA POZIONE ne sceglie una
       ! invece di chiedere «la pozione di guarigione o la pozione di guarigione?»
       parse_name [;
         if (parser_action == ##TheSame) {
           if (parser_one.heal_n == parser_two.heal_n && parser_one.heal_d == parser_two.heal_d
               && parser_one.heal_b == parser_two.heal_b) return -1;
           return -2;
         }
         return -1;
       ],
       frantumi "La pozione va in frantumi e il liquido si sparge per terra.",
       before [;
         Drink, Use, Eat, Rub:
           if (in_combat) { if (~~UseBonusAction()) rtrue; }
           remove self;
           if (action == ##Drink) print "Bevi "; else print "Usi ";
           print (the) self, " (azione bonus). ";
           HealPlayer(TiraMostra(self.heal_n, self.heal_d, self.heal_b));
           if (action == ##Drink) print "Il liquido ti scalda le vene: ora hai "; else print "Ti senti subito meglio: ora hai ";
           print (PrintHP) 0;
           print ".^";
           AfterCombatCommand();    ! se l'azione è già stata usata, il turno finisce qui
           rtrue;
       ];

