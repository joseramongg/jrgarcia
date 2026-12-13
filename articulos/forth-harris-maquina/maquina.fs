\ maquina.fs — la máquina de Kim Harris completa (fase 26 del curso)
\ Desde la carpeta del curso:   include harris/maquina.fs
\ Para escribir en el lenguaje de la máquina:   vm{ : 2* dup + ;  7 2* . }vm

warnings off                      \ next, : , ; ... se redefinen a propósito
include nucleo.fs
include interprete.fs
include does.fs
warnings on
