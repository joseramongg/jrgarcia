\ nucleo.fs — la máquina de Kim Harris (láminas I4 e I5), construida en gforth
\ Fase 26 del curso. Se carga con:  include harris/maquina.fs

warnings off                     \ next se redefine a propósito (maquina.fs lo vuelve a activar)

\ ---------------------------------------------------------------- cabeceras
\ Cada palabra de la máquina tiene los cuatro campos de las láminas de Harris:
\   nf  nombre: un byte de longitud (con dos banderas) y las letras
\   lf  enlace: la dirección del nf de la palabra anterior (0 en la primera)
\   cf  código: el xt de gforth que hace de «código máquina» de la palabra
\   pf  parámetros: lo que necesite ese código (el hilo, el valor...)
\ Banderas del byte de longitud, como en fig-FORTH:
$40 constant inmediata-bit      \ la palabra se ejecuta aunque estemos compilando
$20 constant oculta-bit         \ «smudge»: la palabra todavía no se puede encontrar
$1F constant longitud-bits

variable ultima   0 ultima !    \ nf de la última palabra definida

: nombre ( nf -- dir len )  count longitud-bits and ;
: >lf ( nf -- lf )  nombre + aligned ;
: >cf ( nf -- cf )  >lf cell+ ;
: >pf ( nf -- pf )  >cf cell+ ;

: cabecera ( dir len -- )        \ crea nf y lf; deja HERE en el cf
  align here >r
  dup c,  here over allot swap move  align
  ultima @ ,  r> ultima ! ;

\ ---------------------------------------------------------------- registros
variable ip                      \ puntero de instrucción: la celda siguiente del hilo
variable w                       \ registro de palabra: el cf de la que se ejecuta
create rpila 64 cells allot      \ la pila de retorno de la máquina
variable rp   rpila rp !         \ su puntero

: rpush ( x -- )  rp @ !  cell rp +! ;
: rpop ( -- x )  cell negate rp +!  rp @ @ ;
: rprof ( -- n )  rp @ rpila - cell / ;    \ cuántas direcciones guarda

\ ---------------------------------------------------------------- traza
variable traza?   0 traza? !
variable pasos    0 pasos !

: cf>nf ( cf -- nf | 0 )         \ qué palabra tiene este cf
  ultima @ begin dup while
    2dup >cf = if nip exit then  >lf @
  repeat nip ;
: nombre-de ( cf -- dir len )  cf>nf ?dup if nombre else s" ?" then ;
: .paso ( -- )                   \ una línea por cada NEXT, sangrada según la pila de retorno
  cr rprof 2* spaces  w @ nombre-de dup >r type
  16 rprof 2* - r> - 1 max spaces  .s ;

\ ---------------------------------------------------------------- NEXT
\ Lámina I4 b:  (1) IP @ @  W !   (2) 2 IP +!   (3) W @  PC !
\ Aquí la celda mide 8 bytes, no 2, y «saltar a PC» es EXECUTE.
: next ( -- )
  ip @ @ w !
  cell ip +!
  1 pasos +!  traza? @ if .paso then
  w @ @ execute ;

\ ---------------------------------------------------------------- «código máquina»
\ Lo que el cf de cada clase de palabra hace al ejecutarla.
: docol ( -- )                   \ run: (lámina I4 c), el anidamiento
  ip @ rpush                     \ (1) guardar IP en la pila de retorno
  w @ cell+ ip ! ;               \ (3) IP apunta al pf de la palabra nueva
: (exit) ( -- )  rpop ip ! ;     \ ;S (lámina I4 d), el desanidamiento
: dovar ( -- dir )  w @ cell+ ;  \ variable: deja la dirección de su pf
: docon ( -- n )  w @ cell+ @ ;  \ constante: deja el valor guardado en su pf
: (lit) ( -- n )  ip @ @  cell ip +! ;          \ número dentro de un hilo
: (branch) ( -- )  ip @ @ ip ! ;                \ salto: la celda siguiente es el destino
: (0branch) ( f -- )  if cell ip +! else (branch) then ;

\ ---------------------------------------------------------------- primitivas
\ Una primitiva es una palabra cuyo cf es directamente su código: aquí, un xt de gforth.
: primitiva ( xt "nombre" -- )  parse-name cabecera , ;

' dup primitiva dup     ' drop primitiva drop   ' swap primitiva swap
' over primitiva over   ' rot primitiva rot
' + primitiva +         ' - primitiva -         ' * primitiva *
' / primitiva /         ' mod primitiva mod     ' negate primitiva negate
' 0= primitiva 0=       ' 0< primitiva 0<       ' = primitiva =
' < primitiva <
' @ primitiva @         ' ! primitiva !         ' , primitiva ,
' here primitiva here   ' allot primitiva allot ' cells primitiva cells
' . primitiva .         ' emit primitiva emit   ' cr primitiva cr
' space primitiva space
' (exit) primitiva exit
' (lit) primitiva (lit)
' (branch) primitiva branch
' (0branch) primitiva 0branch

\ ---------------------------------------------------------------- ejecutar
\ INTERPRET le pasa a EXECUTE el cf de la palabra (lámina I5 a). Aquí, un hilo de dos
\ celdas: la palabra que hay que ejecutar y ALTO, que para el bucle de NEXT.
variable corriendo
: (alto) ( -- )  0 corriendo ! ;
' (alto) primitiva alto
: cf' ( "nombre" -- cf )         \ cf de una palabra de la máquina (para usar desde gforth)
  parse-name 2>r  ultima @ begin dup while
    dup nombre 2r@ compare 0= if 2r> 2drop >cf exit then  >lf @
  repeat 2r> type true abort" ?" ;

create hilo-ejecuta  0 ,  cf' alto ,
: ejecuta ( cf -- )
  hilo-ejecuta !  hilo-ejecuta ip !
  -1 corriendo !  begin corriendo @ while next repeat ;

\ ---------------------------------------------------------------- definir a mano
\ Mientras no tengamos compilador (etapa 26.2), los hilos se escriben celda a celda.
: dos-puntos ( "nombre" -- )  parse-name cabecera  ['] docol , ;
: hilo, ( "nombre" -- )  cf' , ;             \ añade al hilo el cf de una palabra
cf' exit constant cf-exit
: fin, ( -- )  cf-exit , ;                   \ cierra el hilo con EXIT (;S)
