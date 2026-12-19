! ==========================================================================
!  forgia_classicag.h  -  Verbi delle avventure classiche di Forgia
!  (includere dopo "forgialinguag"; i comandi nuovi dell'autore li scrive il gioco)
! ==========================================================================

Verb meta 'aiuto' 'comandi' 'help' 'istruzioni'
    *                                           -> Aiuto;

! USA, ADOPERA: le cose fisse non si prendono prima di usarle
[ CL_NonPortabile; return noun has static or scenery or animate or door; ];
Verb 'usa' 'utilizza' 'adopera' 'applica'
    * noun=CL_NonPortabile                     -> Use
    * held                                      -> Use
    * held 'su'/'sul'/'sullo'/'sull^'/'sulla'/'sui'/'sugli'/'sulle'/'con'/'col'/'contro'/'per'/
      'in'/'nel'/'nello'/'nell^'/'nella'/'nei'/'negli'/'nelle'/'a//'/'al'/'allo'/'alla'/'all^' noun -> UseOn reverse;

! SEGUI LE IMPRONTE, SEGUI IL VECCHIO
Verb 'segui' 'insegui'
    * noun                                      -> Segui;

! BEVI DALLA BORRACCIA
Extend 'bevi'
    * 'da'/'dal'/'dallo'/'dall^'/'dalla'/'dai'/'dagli'/'dalle' noun -> Drink;

! DI' APRITI SESAMO, DIGITA 4721: le parole d'ordine (reazione «dire una parola»).
! A un personaggio (DI' SESAMO AL GUARDIANO) resta Answer.
Extend 'rispondi' first
    * FraseLibera                               -> Parola;
Verb 'digita' 'componi' 'pronuncia' 'sussurra' 'recita'
    * FraseLibera                               -> Parola
    * topic                                     -> Parola;
