! ==========================================================================
!  forgia_classicag.h  -  Verbi delle avventure classiche di Forgia
!  (includere dopo "forgialinguag"; i comandi nuovi dell'autore li scrive il gioco)
! ==========================================================================

Verb meta 'aiuto' 'comandi' 'help' 'istruzioni'
    *                                           -> Aiuto;

! BEVI DALLA BORRACCIA
Extend 'bevi'
    * 'da'/'dal'/'dallo'/'dall^'/'dalla'/'dai'/'dagli'/'dalle' noun -> Drink;
