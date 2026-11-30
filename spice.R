# spice.R — ejecutar circuitos SPICE con ngspice desde R, RStudio y Quarto
# jrgarcia.es · Licencia CC BY-NC-SA 4.0
#
# Uso, una vez por sesión o al principio de tu documento Quarto:
#   source("https://jrgarcia.es/spice.R")
# y después, en cualquier bloque de R:
#   spice("
#   divisor de tension
#   v1 1 0 dc 9
#   r1 1 2 10k
#   r2 2 0 4.7k
#   .control
#   op
#   print v(2)
#   .endc
#   .end
#   ")
#
# Necesita ngspice instalado (https://ngspice.sourceforge.io). En Windows se usa ngspice_con.exe,
# la versión de consola; si no está en el PATH, indica la ruta con
#   Sys.setenv(NGSPICE = "C:/Spice64/bin/ngspice_con.exe")

spice <- function(circuito, mostrar = TRUE) {
  prog <- Sys.getenv("NGSPICE")
  if (prog == "") {
    prog <- if (.Platform$OS.type == "windows") Sys.which("ngspice_con") else Sys.which("ngspice")
  }
  if (prog == "" || (!file.exists(prog) && Sys.which(prog) == "")) {
    stop("No encuentro ngspice. Instálalo (https://ngspice.sourceforge.io) o indica su ruta con ",
         "Sys.setenv(NGSPICE = \"/ruta/a/ngspice\").", call. = FALSE)
  }
  cir <- tempfile(fileext = ".cir")
  on.exit(unlink(cir))
  writeLines(trimws(circuito, which = "left"), cir)
  salida <- suppressWarnings(system2(prog, c("-b", shQuote(cir)), stdout = TRUE, stderr = TRUE))
  titulo <- trimws(readLines(cir, n = 1))
  # tabla «Initial Transient Solution» que ngspice escribe antes de cada transitorio
  ini <- grep("Initial Transient Solution", salida)
  for (k in rev(ini)) {
    fin <- k
    while (fin < length(salida) && grepl("^\\s*$|^Node\\s|^-{3,}|^\\S+\\s+-?[0-9.]+(e[-+][0-9]+)?\\s*$", salida[fin + 1])) fin <- fin + 1
    salida <- salida[-(k:fin)]
  }
  ruido <- paste0("^\\s*$|^Note:|^Circuit:|^Doing analysis|^Using SPARSE|^No\\. of Data Rows|",
                  "^-{20,}$|ngspice-[0-9.]+ done|^Warning: .*compatibility|",
                  "\\d{2}:\\d{2}:\\d{2}\\s+\\d{4}\\s*$|^\\s*(Reference value|Initial Transient)|",
                  "Operating point simulation skipped|now using transient initial conditions|^Reset re-loads circuit")
  salida <- salida[!grepl(ruido, salida) & trimws(salida) != titulo]
  salida <- sub("\\s+$", "", gsub("\t", "    ", salida))
  if (mostrar) cat(salida, sep = "\n")
  invisible(salida)
}
