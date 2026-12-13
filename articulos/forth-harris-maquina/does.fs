\ does.fs — <BUILDS ... DOES> como en fig-FORTH (láminas D3-D4 y la «chapuza» de la
\ última hoja de notas). Necesita nucleo.fs e interprete.fs.

\ La palabra miembro (p. ej. X en 3 VARIABLE X) queda así:
\   nf | lf | cf = dodoes | pf: [dirección del código de DOES>] [datos...]
\ Esa primera celda del pf es la «flecha verde» de las notas de clase.

: dodoes ( -- dir )
  w @ cell+ cell+                 \ deja la dirección de los datos (después de la flecha)
  ip @ rpush                      \ anida, como run:
  w @ cell+ @ ip ! ;              \ y sigue por el código que hay detrás de DOES>

: (builds) ( "nombre" -- )        \ <BUILDS: cabecera, cf = dodoes y la celda de la flecha
  parse-name cabecera  ['] dodoes ,  0 , ;

: (does) ( -- )                   \ lo compila DOES>; se ejecuta al crear cada miembro
  ip @  ultima @ >pf !            \ la flecha verde: apunta al código que sigue
  (exit) ;                        \ y termina aquí la palabra definidora

' (builds) primitiva <builds
' (does) primitiva (does>)
cf' (does>) constant cf-does
: compila-does ( -- )  cf-does , ;
' compila-does primitiva does>         inmediata
