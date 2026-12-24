/* ES-001 · estados de la maqueta (solo revisión visual, sin runtime de app) */
(function () {
  var params = new URLSearchParams(location.search);
  var view = document.body.dataset.view;
  var state = params.get("estado") || (view === "prep" ? "preparado" : "reproduciendo");
  if (params.get("demo") === "1") document.body.classList.add("demo");

  function $(id) { return document.getElementById(id); }
  function pill(el, tone, label) {
    if (!el) return;
    el.className = "pill " + tone;
    el.innerHTML = '<i class="dot"></i><span>' + label + "</span>";
  }
  function chip(el, tone, label) {
    if (!el) return;
    el.className = "chip" + (tone ? " " + tone : "");
    el.textContent = label;
    el.hidden = !label;
  }
  function setDisabled(ids, disabled) {
    ids.forEach(function (id) { var e = $(id); if (e) e.disabled = disabled; });
  }
  function markDemo() {
    var links = document.querySelectorAll("[data-demo-state]");
    links.forEach(function (a) {
      var active = a.dataset.demoState === state;
      if (active) a.setAttribute("aria-current", "true"); else a.removeAttribute("aria-current");
    });
  }

  if (view === "prep") {
    var P = {
      "sin-archivos": {
        tone: "amber", label: "Esperando archivos",
        bg: { mode: "empty", name: "Arrastre el video de fondos", meta: "MP4 H.264 local · o pulse Elegir MP4", chip: "", chipTone: "", note: "Aún no hay archivo" },
        sub: { mode: "empty", name: "Arrastre el video de subtítulos", meta: "Un solo video para ambos laterales", chip: "", chipTone: "", note: "Aún no hay archivo" },
        rows: [
          { id: "center", cls: "out-row unassigned", meta: "Elija una pantalla para el centro", chip: "Sin asignar", chipTone: "" },
          { id: "side1", cls: "out-row side unassigned", meta: "Elija una pantalla lateral", chip: "Sin asignar", chipTone: "" },
          { id: "side2", cls: "out-row side unassigned", meta: "Opcional · misma señal que Lateral 1", chip: "Sin asignar", chipTone: "" }
        ],
        tiles: [
          { id: "center", flag: "SIN AVISO", state: "Sin archivo", cls: "", preview: "" },
          { id: "side1", flag: "SIN VIDEO", state: "Sin archivo", cls: "", preview: "" },
          { id: "side2", flag: "SIN VIDEO", state: "Sin archivo", cls: "", preview: "" }
        ],
        checks: ["off", "off", "off", "off"],
        alert: "",
        primary: true,
        summary: "0 videos · 0 salidas · 1 pista de audio",
        flow: false, flowScreens: false, flowRun: false
      },
      "archivos": {
        tone: "amber", label: "Videos cargados",
        bg: { mode: "loaded", name: "fondo-escena-01.mp4", meta: "MP4 · 1920×1080 · 00:04:30 · 30 fps", chip: "Listo", chipTone: "aqua", note: "Archivo local verificado" },
        sub: { mode: "loaded", name: "subtitulos-escena-01.mp4", meta: "MP4 · 1920×1080 · 00:04:30 · 30 fps", chip: "Listo", chipTone: "aqua", note: "Un reproductor para dos laterales" },
        rows: [
          { id: "center", cls: "out-row unassigned", meta: "Elija pantalla · principal reservada", chip: "Sin asignar", chipTone: "amber" },
          { id: "side1", cls: "out-row side unassigned", meta: "Elija pantalla lateral", chip: "Sin asignar", chipTone: "amber" },
          { id: "side2", cls: "out-row side unassigned", meta: "Opcional · misma señal que Lateral 1", chip: "Sin asignar", chipTone: "amber" }
        ],
        tiles: [
          { id: "center", flag: "SIN SALIDA", state: "Sin pantalla", cls: "", preview: "" },
          { id: "side1", flag: "SIN SALIDA", state: "Sin pantalla", cls: "", preview: "" },
          { id: "side2", flag: "SIN SALIDA", state: "Sin pantalla", cls: "", preview: "" }
        ],
        checks: ["done", "off", "done", "warn"],
        alert: "",
        primary: true,
        summary: "2 videos · 0 de 3 salidas · 1 pista de audio",
        flow: true, flowScreens: false, flowRun: false
      },
      "preparado": {
        tone: "aqua", label: "Montaje preparado",
        bg: { mode: "loaded", name: "fondo-escena-01.mp4", meta: "MP4 · 1920×1080 · 00:04:30 · 30 fps", chip: "Listo", chipTone: "aqua", note: "Archivo local verificado" },
        sub: { mode: "loaded", name: "subtitulos-escena-01.mp4", meta: "MP4 · 1920×1080 · 00:04:30 · 30 fps", chip: "Listo", chipTone: "aqua", note: "Un reproductor para dos laterales" },
        rows: [
          { id: "center", cls: "out-row", meta: "Pantalla 2 · 1920×1080", chip: "Asignada", chipTone: "aqua" },
          { id: "side1", cls: "out-row side", meta: "Pantalla 3 · 1920×1080", chip: "Asignada", chipTone: "aqua" },
          { id: "side2", cls: "out-row side", meta: "Pantalla 4 · 1920×1080 · misma señal que Lateral 1", chip: "Compartida", chipTone: "violet" }
        ],
        tiles: [
          { id: "center", flag: "EN NEGRO", state: "Lista · en negro", cls: "ready", preview: "ready" },
          { id: "side1", flag: "EN NEGRO", state: "Lista · en negro", cls: "ready", preview: "ready" },
          { id: "side2", flag: "EN NEGRO", state: "Lista · en negro", cls: "ready", preview: "ready" }
        ],
        checks: ["done", "done", "done", "warn"],
        alert: "",
        primary: false,
        summary: "2 videos · 3 salidas · 1 pista de audio",
        flow: true, flowScreens: true, flowRun: false
      },
      "error-archivo": {
        tone: "red", label: "Error de archivo",
        bg: { mode: "loaded", name: "fondo-escena-01.mp4", meta: "MP4 · 1920×1080 · 00:04:30 · 30 fps", chip: "Listo", chipTone: "aqua", note: "Archivo local verificado" },
        sub: { mode: "error", name: "subtitulos-escena-01.mp4", meta: "No se pudo abrir · formato o archivo no válido", chip: "Error", chipTone: "red", note: "Revise que sea un MP4 H.264 local" },
        rows: [
          { id: "center", cls: "out-row", meta: "Pantalla 2 · 1920×1080", chip: "Asignada", chipTone: "aqua" },
          { id: "side1", cls: "out-row side error", meta: "Pantalla 3 · 1920×1080", chip: "Detenida", chipTone: "red" },
          { id: "side2", cls: "out-row side error", meta: "Pantalla 4 · 1920×1080 · misma señal que Lateral 1", chip: "Detenida", chipTone: "red" }
        ],
        tiles: [
          { id: "center", flag: "EN NEGRO", state: "Lista · en negro", cls: "ready", preview: "ready" },
          { id: "side1", flag: "ERROR", state: "Error de archivo", cls: "error", preview: "error" },
          { id: "side2", flag: "ERROR", state: "Error de archivo", cls: "error", preview: "error" }
        ],
        checks: ["off", "done", "off", "warn"],
        alert: "No se pudo abrir el video de subtítulos. Compruebe que sea un MP4 H.264 local y vuelva a preparar las salidas.",
        primary: true,
        summary: "2 videos · 1 error de archivo · 1 pista de audio",
        flow: true, flowScreens: true, flowRun: false
      },
      "desconexion": {
        tone: "red", label: "Salida desconectada",
        bg: { mode: "loaded", name: "fondo-escena-01.mp4", meta: "MP4 · 1920×1080 · 00:04:30 · 30 fps", chip: "Listo", chipTone: "aqua", note: "Archivo local verificado" },
        sub: { mode: "loaded", name: "subtitulos-escena-01.mp4", meta: "MP4 · 1920×1080 · 00:04:30 · 30 fps", chip: "Listo", chipTone: "aqua", note: "Un reproductor para dos laterales" },
        rows: [
          { id: "center", cls: "out-row", meta: "Pantalla 2 · 1920×1080", chip: "Asignada", chipTone: "aqua" },
          { id: "side1", cls: "out-row side", meta: "Pantalla 3 · 1920×1080", chip: "Asignada", chipTone: "aqua" },
          { id: "side2", cls: "out-row side error", meta: "Pantalla 4 ya no está disponible", chip: "Desconectada", chipTone: "red" }
        ],
        tiles: [
          { id: "center", flag: "EN NEGRO", state: "Lista · en negro", cls: "ready", preview: "ready" },
          { id: "side1", flag: "EN NEGRO", state: "Lista · en negro", cls: "ready", preview: "ready" },
          { id: "side2", flag: "DESCONECTADA", state: "Error de salida", cls: "error", preview: "error" }
        ],
        checks: ["done", "off", "done", "warn"],
        alert: "Se desconectó una salida (Pantalla 4). Vuelva a identificar las pantallas, asigne de nuevo Lateral 2 y prepare las salidas. La pantalla principal sigue reservada para este panel.",
        primary: true,
        summary: "2 videos · 1 salida desconectada · 1 pista de audio",
        flow: true, flowScreens: false, flowRun: false
      }
    };
    var p = P[state] || P.preparado;
    pill($("prep-pill"), p.tone, p.label);
    [["bg", p.bg], ["sub", p.sub]].forEach(function (pair) {
      var key = pair[0], d = pair[1];
      var dz = $("dz-" + key);
      dz.className = "dropzone " + (key === "sub" ? "side " : "") + (d.mode === "empty" ? "empty" : d.mode === "error" ? "error" : "loaded");
      $("name-" + key).textContent = d.name;
      $("meta-" + key).textContent = d.meta;
      $("note-" + key).textContent = d.note;
      chip($("chip-" + key), d.chipTone, d.chip);
    });
    p.rows.forEach(function (r) {
      var row = $("row-" + r.id);
      row.className = r.cls;
      $("screen-" + r.id).textContent = r.meta;
      chip($("outchip-" + r.id), r.chipTone, r.chip);
    });
    p.tiles.forEach(function (t) {
      var tile = $("tile-" + t.id);
      tile.className = "out-tile" + (t.cls ? " " + t.cls : "");
      $("flag-" + t.id).textContent = t.flag;
      $("state-" + t.id).textContent = t.state;
      $("preview-" + t.id).className = "screen-preview" + (t.preview ? " " + t.preview : "");
    });
    ["files", "screens", "duration", "black"].forEach(function (k, i) {
      var li = $("chk-" + k);
      li.className = p.checks[i] === "off" ? "off" : p.checks[i] === "warn" ? "warn" : "";
    });
    $("prep-alert").className = "prep-alert" + (p.alert ? " show" : "");
    $("prep-alert-text").textContent = p.alert;
    $("btn-prepare").disabled = p.primary;
    $("prep-summary").textContent = p.summary;
    $("flow-files").className = p.flow ? "done" : "";
    $("flow-screens").className = p.flowScreens ? "done" : "";
    $("flow-run").className = p.flowRun ? "done" : "";
  }

  if (view === "op") {
    var O = {
      "sin-archivos": {
        body: "state-empty", pillTone: "muted", pillLabel: "Sin archivos",
        bandTone: "amber", bandTitle: "SIN MONTAJE", bandMsg: "Cargue el video de fondos y el de subtítulos en Preparación para habilitar el transporte.",
        bandAction: true, ready: false, playing: false, paused: false, black: false,
        hours: "00", main: "00:00", total: "/ 00:00:00", pct: 0, end: "00:00:00",
        playLabel: "Reproducir", blackLabel: "Negro",
        chipBg: ["Sin archivo", ""], chipSub: ["Sin archivo", ""],
        outs: [
          { id: "center", cls: "op-out off", chip: "Sin archivo", chipTone: "" },
          { id: "side1", cls: "op-out side off", chip: "Sin archivo", chipTone: "" },
          { id: "side2", cls: "op-out side off", chip: "Sin archivo", chipTone: "" }
        ]
      },
      "preparado": {
        body: "state-ready", pillTone: "aqua", pillLabel: "Preparado",
        bandTone: "aqua", bandTitle: "PREPARADO · AMBOS VIDEOS LISTOS", bandMsg: "Pulse Reproducir para iniciar ambos videos con un solo reloj. Las salidas siguen en negro hasta reproducir.",
        bandAction: false, ready: true, playing: false, paused: false, black: false,
        hours: "00", main: "00:00", total: "/ 00:04:30", pct: 0, end: "00:04:30",
        playLabel: "Reproducir", blackLabel: "Negro",
        chipBg: ["Fondos · listo", "aqua"], chipSub: ["Subtítulos ×2 · listo", "violet"],
        outs: [
          { id: "center", cls: "op-out", chip: "Preparada · en negro", chipTone: "amber" },
          { id: "side1", cls: "op-out side", chip: "Preparada · en negro", chipTone: "amber" },
          { id: "side2", cls: "op-out side", chip: "Preparada · en negro", chipTone: "amber" }
        ]
      },
      "reproduciendo": {
        body: "state-playing is-playing", pillTone: "aqua", pillLabel: "En vivo · reproduciendo",
        bandTone: "aqua", bandTitle: "REPRODUCIENDO · UN SOLO RELOJ", bandMsg: "Ambos videos avanzan juntos. Una pista de audio desde fondos; subtítulos sin sonido hacia ambos laterales.",
        bandAction: false, ready: true, playing: true, paused: false, black: false,
        hours: "00", main: "01:15", total: "/ 00:04:30", pct: 28, end: "00:04:30",
        playLabel: "Pausar", blackLabel: "Negro",
        chipBg: ["Fondos · en vivo", "aqua"], chipSub: ["Subtítulos ×2 · en vivo", "violet"],
        outs: [
          { id: "center", cls: "op-out", chip: "Reproduciendo", chipTone: "aqua" },
          { id: "side1", cls: "op-out side", chip: "Reproduciendo", chipTone: "aqua" },
          { id: "side2", cls: "op-out side", chip: "Reproduciendo", chipTone: "aqua" }
        ]
      },
      "pausado": {
        body: "state-paused", pillTone: "amber", pillLabel: "En pausa",
        bandTone: "amber", bandTitle: "EN PAUSA · SALTO SINCRONIZADO DISPONIBLE", bandMsg: "Ambos videos detenidos. ±1 min actualiza las dos ventanas sin reanudar la reproducción.",
        bandAction: false, ready: true, playing: false, paused: true, black: false,
        hours: "00", main: "01:15", total: "/ 00:04:30", pct: 28, end: "00:04:30",
        playLabel: "Reproducir", blackLabel: "Negro",
        chipBg: ["Fondos · en pausa", "amber"], chipSub: ["Subtítulos ×2 · en pausa", "violet"],
        outs: [
          { id: "center", cls: "op-out", chip: "En pausa", chipTone: "amber" },
          { id: "side1", cls: "op-out side", chip: "En pausa", chipTone: "amber" },
          { id: "side2", cls: "op-out side", chip: "En pausa", chipTone: "amber" }
        ]
      },
      "negro": {
        body: "state-negro is-playing is-negro", pillTone: "red", pillLabel: "Negro activo",
        bandTone: "amber", bandTitle: "NEGRO ACTIVO · LA REPRODUCCIÓN CONTINÚA", bandMsg: "Las salidas ocultan la imagen sin pausar ni silenciar. Pulse Quitar negro para volver a mostrarla.",
        bandAction: false, ready: true, playing: true, paused: false, black: true,
        hours: "00", main: "01:15", total: "/ 00:04:30", pct: 28, end: "00:04:30",
        playLabel: "Pausar", blackLabel: "Quitar negro",
        chipBg: ["Fondos · oculto", "amber"], chipSub: ["Subtítulos ×2 · oculto", "amber"],
        outs: [
          { id: "center", cls: "op-out", chip: "En negro · reproduciendo", chipTone: "amber" },
          { id: "side1", cls: "op-out side", chip: "En negro · reproduciendo", chipTone: "amber" },
          { id: "side2", cls: "op-out side", chip: "En negro · reproduciendo", chipTone: "amber" }
        ]
      },
      "error": {
        body: "state-error", pillTone: "red", pillLabel: "Salida desconectada",
        bandTone: "red", bandTitle: "SALIDA DESCONECTADA · MONTAJE DETENIDO", bandMsg: "Se desconectó Pantalla 4 (Lateral 2). Las salidas se cerraron. Revise el cable y vuelva a Preparación.",
        bandAction: true, ready: false, playing: false, paused: false, black: false,
        hours: "00", main: "00:00", total: "/ 00:00:00", pct: 0, end: "00:00:00",
        playLabel: "Reproducir", blackLabel: "Negro",
        chipBg: ["Fondos · cerrado", "red"], chipSub: ["Subtítulos ×2 · error", "red"],
        outs: [
          { id: "center", cls: "op-out off", chip: "Cerrada", chipTone: "" },
          { id: "side1", cls: "op-out side off", chip: "Cerrada", chipTone: "" },
          { id: "side2", cls: "op-out side error", chip: "Desconectada", chipTone: "red" }
        ]
      }
    };
    var PV = {
      "sin-archivos": {
        screen: "empty", tone: "muted",
        note: "Cargue los videos en Preparación para ver las vistas previas locales.",
        emptyTitle: "Sin archivo", emptyText: "Cargue un MP4 en Preparación",
        bgChip: ["Sin archivo", ""], subChip: ["Sin archivo", ""]
      },
      "preparado": {
        screen: "", tone: "muted", note: "",
        bgChip: ["Preparado", "aqua"], subChip: ["Preparado", "aqua"]
      },
      "reproduciendo": {
        screen: "", tone: "muted", note: "",
        bgChip: ["Reproduciendo", "aqua"], subChip: ["Reproduciendo", "aqua"]
      },
      "pausado": {
        screen: "", tone: "muted", note: "",
        bgChip: ["En pausa", "amber"], subChip: ["En pausa", "amber"]
      },
      "negro": {
        screen: "oculta", tone: "amber",
        note: "SALIDAS FÍSICAS EN NEGRO · ocultas en los proyectores. Las vistas previas locales siguen visibles para el operador.",
        bgChip: ["Solo vista previa", "amber"], subChip: ["Solo vista previa", "amber"]
      },
      "error": {
        screen: "error", tone: "red",
        note: "Salidas cerradas por desconexión · sin vista previa disponible.",
        emptyTitle: "Salidas cerradas", emptyText: "Revise la conexión y vuelva a Preparar",
        bgChip: ["Sin señal", "red"], subChip: ["Sin señal", "red"]
      }
    };
    var o = O[state] || O.reproduciendo;
    document.body.className = o.body + (params.get("demo") === "1" ? " demo" : "");
    pill($("op-pill"), o.pillTone, o.pillLabel);
    $("status-band").className = "status-band " + o.bandTone;
    $("band-title").textContent = o.bandTitle;
    $("band-msg").textContent = o.bandMsg;
    $("band-action").className = "btn band-action" + (o.bandAction ? " show" : "");
    $("band-action").href = state === "error" ? "preparacion.html?estado=desconexion" : "preparacion.html?estado=sin-archivos";
    $("tc-hours").textContent = o.hours;
    $("tc-main").textContent = o.main;
    $("tc-total").textContent = o.total;
    $("prog-fill").style.width = o.pct + "%";
    $("prog-thumb").style.left = o.pct + "%";
    $("prog").setAttribute("aria-valuenow", o.pct);
    $("prog-current").textContent = o.hours + ":" + o.main;
    $("prog-end").textContent = o.end;
    $("play-label").textContent = o.playLabel;
    $("black-label").textContent = o.blackLabel;
    $("btn-black").className = "tbtn black" + (o.black ? " active" : "");
    chip($("chip-bg"), o.chipBg[1], o.chipBg[0]);
    chip($("chip-sub"), o.chipSub[1], o.chipSub[0]);
    o.outs.forEach(function (x) {
      $("out-" + x.id).className = x.cls;
      chip($("out-chip-" + x.id), x.chipTone, x.chip);
    });
    setDisabled(["btn-restart", "btn-back", "btn-play", "btn-forward", "btn-black", "btn-stop"], !o.ready);
    $("prog").style.opacity = o.ready ? "1" : ".45";
    var pv = PV[state] || PV.reproduciendo;
    ["bg", "sub"].forEach(function (k) {
      $("pv-screen-" + k).className = "preview-screen pv-" + k + (pv.screen ? " " + pv.screen : "");
      if (pv.emptyTitle) {
        var box = $("pv-empty-" + k);
        box.querySelector("strong").textContent = pv.emptyTitle;
        box.querySelector("small").textContent = pv.emptyText;
      }
    });
    chip($("pv-chip-bg"), pv.bgChip[1], pv.bgChip[0]);
    chip($("pv-chip-sub"), pv.subChip[1], pv.subChip[0]);
    var note = $("preview-note");
    note.className = "preview-note" + (pv.note ? " show " + pv.tone : "");
    note.textContent = pv.note;
  }

  markDemo();
})();
