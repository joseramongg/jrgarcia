\ pilas.fs — pilas de tareas en consola
8 constant max-tareas
variable ultimo  0 ultimo !
variable actual

: nombre, ( dir len -- )  dup c,  here swap dup allot move  align ;
: trabajador ( "nombre" -- )
  >in @  create  >in !
  here  ultimo @ ,  ultimo !
  0 ,  max-tareas cells allot
  parse-name nombre,
  does> ( -- )  actual ! ;

: n-tareas ( -- dir )  actual @ cell+ ;
: tarea ( i -- dir )  2 + cells actual @ + ;
: nombre ( -- dir len )  actual @  max-tareas 2 + cells +  count ;
: llena? ( -- f )  n-tareas @ max-tareas = ;
: asigna ( horas -- )
  llena? if drop ." pila llena" exit then
  n-tareas @ tarea !  1 n-tareas +! ;
: hecha ( -- horas )
  n-tareas @ 0= if ." sin tareas " 0 exit then
  -1 n-tareas +!  n-tareas @ tarea @ ;
: carga ( -- horas )  0  n-tareas @ 0 ?do  i tarea @ +  loop ;
: pasa-a ( "nombre" -- )  hecha  ' execute  asigna ;
: .tareas ( -- )  n-tareas @ 0 ?do  i tarea @ 3 .r  loop ;
: .fila ( -- )
  cr nombre tuck type  10 swap - spaces
  carga 3 .r ."  h |" .tareas
  carga 40 > if ."   ¡sobrecargado!" then ;
: cada ( xt -- )  \ ejecuta xt con cada trabajador como actual
  actual @ >r  ultimo @
  begin ?dup while  dup actual !  over execute  @  repeat
  drop  r> actual ! ;
: .pilas ( -- )  ['] .fila cada ;

\ guardar el estado como código Forth
: .alta ( -- )  cr ." trabajador " nombre type ;
: .asignas ( -- )
  cr nombre type space  n-tareas @ 0 ?do  i tarea @ .  ." asigna "  loop ;
: .estado ( -- )  ['] .alta cada  ['] .asignas cada ;
: guarda ( "fichero" -- )
  parse-name w/o create-file throw
  ['] .estado over outfile-execute
  close-file throw ;
