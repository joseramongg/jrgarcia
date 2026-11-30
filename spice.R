# spice.R — ejecutar circuitos SPICE con ngspice desde R, RStudio y Quarto, y dibujar sus ondas
# jrgarcia.es · Licencia CC BY-NC-SA 4.0
#
# Uso, una vez por sesión o al principio de tu documento Quarto:
#   source("https://jrgarcia.es/spice.R")
#
# Resultados en texto:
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
# Gráfico: con plot = c(…) se dibujan esos vectores del ÚLTIMO análisis del circuito (tran, ac o
# dc), igual que haría la orden plot de ngspice, pero en el panel Plots de RStudio:
#   spice("
#   carga de un condensador
#   v1 1 0 pulse(0 5 0 1u 1u 5m 10m)
#   r1 1 2 1k
#   c1 2 0 1u
#   .control
#   tran 10u 20m
#   .endc
#   .end
#   ", plot = c("v(1)", "v(2)"))
#
# Para experimentar con los datos: d <- attr(spice(…, plot = "v(2)"), "datos")
# (un data.frame: la primera columna es el tiempo, la frecuencia o el barrido).
# Opciones del gráfico: titulo = "…", ylab = "…", logx = TRUE/FALSE, logy = TRUE/FALSE.
#
# Si el circuito solo calcula un punto (op) o quieres ver otra cosa, analisis = "…" añade un
# análisis solo para el gráfico, sin tocar el circuito:
#   spice(led, plot = "-i(v1)*1000", analisis = "dc v1 0 9 0.05", ylab = "Corriente (mA)")
#
# Necesita ngspice instalado (https://ngspice.sourceforge.io). En Windows se usa ngspice_con.exe,
# la versión de consola; si no está en el PATH, indica la ruta con
#   Sys.setenv(NGSPICE = "C:/Spice64/bin/ngspice_con.exe")

spice <- function(circuito, plot = NULL, analisis = NULL, mostrar = TRUE, titulo = NULL, ylab = NULL,
                  logx = NULL, logy = FALSE) {
  prog <- Sys.getenv("NGSPICE")
  if (prog == "") {
    prog <- if (.Platform$OS.type == "windows") Sys.which("ngspice_con") else Sys.which("ngspice")
  }
  if (prog == "" || (!file.exists(prog) && Sys.which(prog) == "")) {
    stop("No encuentro ngspice. Instálalo (https://ngspice.sourceforge.io) o indica su ruta con ",
         "Sys.setenv(NGSPICE = \"/ruta/a/ngspice\").", call. = FALSE)
  }
  lineas <- strsplit(trimws(circuito, which = "left"), "\n")[[1]]
  datos_txt <- NULL
  if (length(plot)) {
    datos_txt <- tempfile(fileext = ".txt")
    exportar <- c(analisis, "set wr_singlescale", "set wr_vecnames",
                  paste("wrdata", normalizePath(datos_txt, winslash = "/", mustWork = FALSE), paste(gsub("\\s+", "", plot), collapse = " ")))
    fin_control <- tail(grep("^\\s*\\.endc\\s*$", lineas, ignore.case = TRUE), 1)
    if (length(fin_control)) {
      lineas <- append(lineas, exportar, after = fin_control - 1)
    } else {   # análisis con .tran/.ac/.dc fuera de .control: se ejecutan con run
      fin <- tail(grep("^\\s*\\.end\\s*$", lineas, ignore.case = TRUE), 1)
      if (!length(fin)) fin <- length(lineas) + 1
      lineas <- append(lineas, c(".control", "run", exportar, ".endc"), after = fin - 1)
    }
  }
  cir <- tempfile(fileext = ".cir")
  on.exit(unlink(c(cir, datos_txt)))
  writeLines(lineas, cir)
  salida <- suppressWarnings(system2(prog, c("-b", shQuote(cir)), stdout = TRUE, stderr = TRUE))
  nombre <- trimws(lineas[1])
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
  salida <- salida[!grepl(ruido, salida) & trimws(salida) != nombre]
  salida <- sub("\\s+$", "", gsub("\t", "    ", salida))
  if (mostrar && length(salida)) cat(salida, sep = "\n")
  if (length(plot)) {
    if (!file.exists(datos_txt) || file.size(datos_txt) == 0) {
      warning("ngspice no generó datos para el gráfico: ¿el circuito tiene un análisis tran, ac o dc?",
              call. = FALSE)
    } else {
      d <- utils::read.table(datos_txt, header = TRUE, check.names = FALSE)
      d <- .spice_complejos(d)
      attr(salida, "datos") <- d
      .spice_grafico(d, titulo = if (is.null(titulo)) nombre else titulo, ylab = ylab, logx = logx, logy = logy)
    }
  }
  invisible(salida)
}

# En .ac, wrdata escribe los vectores complejos en dos columnas (real e imaginaria) con el mismo
# nombre: se sustituyen por su módulo.
.spice_complejos <- function(d) {
  n <- names(d); out <- d[1]; i <- 2
  while (i <= length(n)) {
    if (i < length(n) && n[i] == n[i + 1]) {
      out[[paste0("|", n[i], "|")]] <- Mod(complex(real = d[[i]], imaginary = d[[i + 1]])); i <- i + 2
    } else {
      out[[n[i]]] <- d[[i]]; i <- i + 1
    }
  }
  out
}

.spice_grafico <- function(d, titulo, ylab = NULL, logx = NULL, logy = FALSE) {
  escala <- names(d)[1]; x <- d[[1]]; y <- as.matrix(d[-1])
  xlab <- switch(escala, time = "Tiempo (s)", frequency = "Frecuencia (Hz)",
                 `v-sweep` = "Tensión de la fuente (V)", `i-sweep` = "Corriente de la fuente (A)",
                 `res-sweep` = "Resistencia (Ω)", `temp-sweep` = "Temperatura (°C)", escala)
  if (escala == "time") {   # tiempo en ms o µs si es más cómodo
    if (max(x) < 1e-3) { x <- x * 1e6; xlab <- "Tiempo (µs)" } else if (max(x) < 1) { x <- x * 1e3; xlab <- "Tiempo (ms)" }
  }
  if (is.null(logx)) logx <- escala == "frequency"
  vec <- colnames(y)
  if (is.null(ylab)) ylab <- if (all(grepl("^(vdb|db)\\(", vec))) "Ganancia (dB)" else
    if (all(grepl("^vp\\(|^ph\\(", vec))) "Fase (rad)" else
    if (all(grepl("^\\|?(v|vm)\\(", vec))) "Tensión (V)" else
    if (all(grepl("^\\|?i\\(|#branch", vec))) "Corriente (A)" else "Valor"
  colores <- c("#1f6fb2", "#be185d", "#0e7c32", "#b45309", "#6d28d9", "#0f766e")
  varias <- ncol(y) > 1
  op <- graphics::par(mar = c(4.2, 4.5, if (varias) 3.8 else 2.6, 1), las = 1); on.exit(graphics::par(op))
  graphics::matplot(x, y, type = "l", lty = 1, lwd = 2, col = colores, log = paste0(if (logx) "x" else "", if (logy) "y" else ""),
                    xlab = xlab, ylab = ylab, main = "", xaxt = if (logx) "n" else "s")
  graphics::title(main = titulo, font.main = 1, cex.main = 1.05, line = if (varias) 2.3 else 1)
  if (logx) {   # décadas con prefijos: 10, 100, 1k, 10k…
    dec <- 10^(floor(log10(min(x[x > 0]))):ceiling(log10(max(x))))
    pref <- function(v) ifelse(v >= 1e6, paste0(v / 1e6, "M"), ifelse(v >= 1e3, paste0(v / 1e3, "k"), format(v, scientific = FALSE, drop0trailing = TRUE)))
    graphics::axis(1, at = dec, labels = pref(dec))
  }
  graphics::grid(col = "grey85", lty = 1)
  graphics::matlines(x, y, lty = 1, lwd = 2, col = colores)
  if (varias) {   # leyenda en horizontal, entre el título y el gráfico, para no tapar las curvas
    u <- graphics::par("usr"); xc <- mean(u[1:2]); if (logx) xc <- 10^xc
    yc <- u[4]; if (logy) yc <- 10^yc
    graphics::legend(xc, yc, legend = vec, col = colores[seq_len(ncol(y))], lwd = 2, horiz = TRUE,
                     xjust = 0.5, yjust = 0, bty = "n", xpd = NA, cex = 0.9, seg.len = 1.5)
  }
}
