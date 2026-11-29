// series.js — categorías de la web (artículos y foro): nombre, icono, descripción y foro.
// El orden de esta lista es el orden en que aparecen en las páginas.
// Para añadir una categoría: una entrada aquí y sus colores .serie-<id> en series.css.
(function () {
  const svg = (d) => '<svg class="jr-ico" aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">' + d + '</svg>';
  window.JR_ICONOS = {
    r:     svg('<path d="M3 21h18"/><rect x="5" y="11" width="3" height="7" rx="0.5"/><rect x="10.5" y="5" width="3" height="13" rx="0.5"/><rect x="16" y="8" width="3" height="10" rx="0.5"/>'),
    sql:   svg('<ellipse cx="12" cy="5" rx="7.5" ry="2.8"/><path d="M4.5 5v14c0 1.5 3.4 2.8 7.5 2.8s7.5-1.3 7.5-2.8V5"/><path d="M4.5 12c0 1.5 3.4 2.8 7.5 2.8s7.5-1.3 7.5-2.8"/>'),
    forth: svg('<rect x="5" y="15" width="14" height="5" rx="1.2"/><rect x="5" y="9" width="14" height="5" rx="1.2"/><rect x="7" y="3" width="10" height="5" rx="1.2"/>'),
    spice: svg('<path d="M2 12h3.5l1.8-4.5 3 9 3-9 3 9 1.8-4.5H22"/>'),
    tec:   svg('<rect x="3" y="7" width="18" height="13" rx="2"/><path d="M9 7V5.5A1.5 1.5 0 0 1 10.5 4h3A1.5 1.5 0 0 1 15 5.5V7"/><path d="M3 13h18"/><path d="M11 13v2h2v-2"/>'),
    general: svg('<path d="M21 12a8 8 0 0 1-11.6 7.1L4 20l1-4.6A8 8 0 1 1 21 12z"/>')
  };
  window.JR_SERIES = [
    { id: 'r', nombre: 'Ciencia de datos con R', corto: 'R',
      desc: 'De cero a avanzado: primero el lenguaje, después los paquetes para analizar datos y, al final, proyectos completos.',
      foro: 'foro/r.html', foroTxt: 'Foro de R', carpetaForo: 'r', ghSlug: 'ciencia-de-datos-con-r',
      foroDesc: 'Análisis y visualización de datos con R: dudas, trucos y ejemplos.' },
    { id: 'sql', nombre: 'SQL con DuckDB', corto: 'SQL',
      desc: 'Consultas SQL de cero a avanzado sobre la base de datos de una cadena de panaderías.',
      foro: 'foro/sql.html', foroTxt: 'Foro de SQL', carpetaForo: 'sql', ghSlug: 'sql-con-duckdb',
      foroDesc: 'Consultas SQL de cero a avanzado: dudas, trucos y retos.' },
    { id: 'forth', nombre: 'Programación en Forth', corto: 'Forth',
      desc: 'De la pila a los registros de un microcontrolador, construyendo una calculadora de electrónica.',
      foro: 'foro/forth.html', foroTxt: 'Foro de Forth', carpetaForo: 'forth', ghSlug: 'programación-en-forth',
      foroDesc: 'Lenguaje, pilas y sistemas mínimos.' },
    { id: 'spice', nombre: 'Electrónica con SPICE', corto: 'SPICE',
      desc: 'Electrónica desde cero simulando cada circuito con ngspice antes de montarlo.',
      foro: 'foro/spice.html', foroTxt: 'Foro de SPICE', carpetaForo: 'spice', ghSlug: 'electrónica-con-spice',
      foroDesc: 'Simular circuitos con ngspice antes de montarlos: dudas y retos.' },
    { id: 'tec', nombre: 'Tecnología y gestión', corto: 'Tecnología', niveles: false,
      desc: 'Software de gestión y normativa para empresas.',
      foro: 'foro/velneo.html', foroTxt: 'Foro de Velneo', carpetaForo: 'velneo', ghSlug: 'programación-en-velneo',
      foroNombre: 'Programación en Velneo',
      foroDesc: 'Desarrollo de aplicaciones de gestión con Velneo.' }
  ];
})();
