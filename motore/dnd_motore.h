! ==========================================================================
!  dnd_motore.h  -  Motore di regole D&D 2024 per Inform 6 + INFIT (Glulx)
!  Da includere dopo "Parser", "VerbLib" e "Replace". Il gioco deve:
!    - dichiarare "Replace DrawStatusLine;" e "Replace LanguageToInformese;" prima di Include "Parser"
!    - definire Initialise (chiamando CharacterCreation())
!    - includere "ItalianG" e poi "dnd_grammar.h" alla fine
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
Include "dnd_dialoghi.h";
Include "dnd_parser.h";
Include "dnd_scena.h";
Include "dnd_main.h";
