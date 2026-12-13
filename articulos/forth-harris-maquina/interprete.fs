\ interprete.fs — intérprete de texto y compilador de la máquina de Harris
\ (láminas I1-I3 y C). Necesita nucleo.fs.

\ ---------------------------------------------------------------- buscar
: oculta? ( nf -- f )  c@ oculta-bit and 0<> ;
: inmediata? ( nf -- f )  c@ inmediata-bit and 0<> ;

: busca ( dir len -- nf | 0 )    \ -FIND: recorre la cadena de enlaces desde la última
  ultima @ begin dup while
    >r  2dup r@ nombre compare 0=  r@ oculta? 0= and
    if 2drop r> exit then
    r> >lf @
  repeat nip nip ;

\ ---------------------------------------------------------------- números
: numero? ( dir len -- n true | false )
  dup 0= if 2drop false exit then
  over c@ [char] - = >r                 \ ¿empieza por signo menos?
  r@ if 1 /string then
  dup 0= if 2drop r> drop false exit then
  0 0 2swap >number nip                 ( ud resto )
  if 2drop r> drop false exit then
  drop r> if negate then true ;

\ ---------------------------------------------------------------- el intérprete
variable vestado   0 vestado !          \ STATE: 0 interpreta, -1 compila
cf' (lit) constant cf-lit
cf' branch constant cf-branch
cf' 0branch constant cf-0branch

: palabra ( -- dir len )                \ la palabra siguiente del texto de entrada
  begin parse-name dup 0= while
    2drop refill 0= abort" se acabó el texto"
  repeat ;

: interpreta-palabra ( dir len -- )     \ INTERPRET, para una palabra
  2dup busca ?dup if
    nip nip
    dup inmediata? vestado @ 0= or
    if >cf ejecuta else >cf , then exit
  then
  2dup numero? if
    nip nip  vestado @ if cf-lit , , then exit
  then
  0 vestado !  cr type ."  ?" abort ;

: vm{ ( -- )                            \ todo lo que siga, hasta }vm, es para la máquina
  begin palabra 2dup s" }vm" compare while
    interpreta-palabra
  repeat 2drop ;

\ ---------------------------------------------------------------- compilar
: inmediata ( -- )  ultima @ dup c@ inmediata-bit or swap c! ;
: cambia-oculta ( -- )  ultima @ dup c@ oculta-bit xor swap c! ;   \ SMUDGE

\ Estas palabras se escriben en gforth, pero se añaden al diccionario de la máquina
\ con PRIMITIVA: la máquina las ejecuta como cualquier otra.
: (dos-puntos) ( "nombre" -- )
  parse-name cabecera  ['] docol ,  cambia-oculta  -1 vestado ! ;
: (punto-y-coma) ( -- )  cf-exit ,  cambia-oculta  0 vestado ! ;
: (constante) ( n "nombre" -- )  parse-name cabecera  ['] docon , , ;
: (variable) ( "nombre" -- )  parse-name cabecera  ['] dovar , 0 , ;
: (if) ( -- dir )  cf-0branch ,  here  0 , ;
: (then) ( dir -- )  here swap ! ;
: (else) ( dir1 -- dir2 )  cf-branch ,  here  0 ,  swap (then) ;

' (dos-puntos) primitiva :
' (punto-y-coma) primitiva ;      inmediata
' (constante) primitiva constant
' (variable) primitiva variable
' inmediata primitiva immediate
' (if) primitiva if               inmediata
' (else) primitiva else           inmediata
' (then) primitiva then           inmediata

\ ---------------------------------------------------------------- mirar dentro
: .hilo ( "nombre" -- )                 \ como SEE: lista el hilo de una palabra de dos puntos
  cf' cell+ begin                       \ los saltos se ven como «+n» o «-n» celdas
    dup @ cf-exit <> while
    dup @ dup nombre-de type space
    dup cf-lit = if drop cell+ dup @ . else
    dup cf-branch = swap cf-0branch = or if
      cell+ dup @ over - cell / dup 0> if ." +" then . then then
    cell+
  repeat drop ." exit" ;
