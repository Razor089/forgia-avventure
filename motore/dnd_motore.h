! ==========================================================================
!  dnd_motore.h  -  Motore di regole D&D 2024 per Inform 6.12 + Forgia Lingua (Glulx)
!  Da includere dopo "parser" e "verblib" (compilando con +language_name=forgialingua).
!  Il gioco deve:
!    - dichiarare "Replace DrawStatusLine;" prima di Include "parser"
!    - definire Initialise (chiamando CharacterCreation())
!    - includere "forgialinguag" e poi "dnd_grammar.h" alla fine
!  Può definire Epilogo() per il testo della vittoria.
! ==========================================================================
Include "dnd_core.h";
Include "dnd_items.h";
Include "dnd_combat.h";
Include "dnd_spells.h";
Include "dnd_actions.h";
Include "dnd_char.h";
Include "dnd_sottoclassi.h";
Include "dnd_info.h";
Include "dnd_mondo.h";
Include "dnd_avanzati.h";
Include "dnd_artefice.h";
Include "dnd_classi.h";
Include "dnd_magici.h";
Include "dnd_dialoghi.h";
Include "dnd_parser.h";
Include "dnd_scena.h";
Include "dnd_main.h";
