# ES-001 · Maqueta visual del panel de Prisma Escena Sync

Propuesta de diseño para revisión de Andrés, actualizada con los ajustes aprobados ES-001B: dos vistas previas en Operación en vivo y el isotipo oficial de Prisma. Es una maqueta local en HTML/CSS/SVG liviana, sin frameworks, sin fuentes externas ni servicios. **No es el runtime del programa** ni se integró en WPF en esta entrega. `EscenaSync.cs` y el motor de reproducción no se modificaron.

## Ajustes ES-001B

- **Logo oficial:** `assets/prisma-logo.svg` es una copia exacta del archivo de `dot/prototipo-windows` (`assets/brand/prisma-logo.svg`, blob `5d9f713d52129418917a99a69286888791471e0d`). No se editó el SVG: se muestra con `<img>` para conservar geometría, facetas, colores, proporciones y transparencia. El nombre visible sigue siendo Prisma / EscenaSync.
- **Vistas previas en Operación:** dos tarjetas etiquetadas **Fondos (centro)** y **Subtítulos (laterales 1 y 2)**. Son la vista local del contenido del reproductor; no confirman lo que muestran los proyectores. En la maqueta los fotogramas son ficticios y están rotulados como tales.
- **Negro activo:** las vistas previas siguen visibles para el operador, con aviso ámbar «SALIDAS FÍSICAS EN NEGRO», etiqueta «SALIDA OCULTA» en cada vista y chip «Solo vista previa». Las salidas inferiores indican «En negro · reproduciendo».
- **Sin decodificadores nuevos:** en WPF las dos vistas previas reutilizarán los dos reproductores, los dos dibujos y el reloj existentes; no se añade un tercer reproductor ni una segunda decodificación. Ver `PLAN-WPF-ES-001.md`.
- **Estados derivados de evidencia real:** en la propuesta los chips son representación visual; en WPF se calcularán con el estado real de los reproductores, las ventanas de salida, la topología y las banderas independientes de reproducción y Negro. El contador del reloj no demuestra un fotograma presentado en el proyector.

## Cómo abrirla

- Abra `index.html` con doble clic (funciona con `file://`, sin servidor ni internet).
- `preparacion.html` y `operacion.html` muestran las dos vistas a tamaño de escritorio (1440×900 DIP).
- Añada `?demo=1` a la URL (o use los enlaces de la lámina índice) para ver la barra de revisión con todos los estados. Sin `demo=1` la vista queda limpia para captura.
- Las capturas PNG están en `capturas/`. Los datos (archivos, pantallas, tiempos) son ficticios.

## Identidad visual

- **Marca propia:** isotipo oficial de Prisma (`assets/prisma-logo.svg`, blob `5d9f713…`) y wordmark «PRISMA / EscenaSync». No se usa «Cristal Vivo».
- **Paleta:** tinta azul-negro `#0A0E13`, superficies `#121A23`/`#17212C`, texto marfil `#F4F1E8`, aqua de señal `#61E0C7`, ámbar de aviso `#F2B65E`, rojo de error/negro `#FF6F62`, violeta para subtítulos `#B3A6FF`.
- **Tipografía:** Bahnschrift para títulos y marca (presente en Windows 10/11), Segoe UI para texto, Cascadia Mono/Consolas para contador y metadatos. Sin fuentes descargadas.
- **Jerarquía:** dos modos visibles en la cabecera; en Preparación, pasos 01 Videos, 02 Pantallas y pie Prueba/Guardar/Preparar; en Operación, una sola zona de transporte con el contador como foco principal.
- **Sin peso visual añadido:** sin animaciones continuas, sin desenfoques, sin imágenes de fondo pesadas. Los iconos son SVG en línea.

## Vista de Preparación

| Zona | Contenido | Equivale en la 0.2 |
|---|---|---|
| Cabecera | Selector de modo Preparación / Operación en vivo, estado del montaje | Título y badge |
| 01 Videos | Zona de arrastre o selector para fondos y subtítulos; nombre, formato, duración y estado | Campos de archivo y botones «Elegir MP4» |
| Audio de una sola pista | Aviso de que solo fondos lleva audio; interruptor «Silenciar fondo» | Casilla «Silenciar audio del fondo» |
| 02 Pantallas y salidas | Centro, Lateral 1 y Lateral 2; pantalla principal reservada; «Identificar pantallas» | Tres listas y botón «Identificar pantallas» |
| Estado de cada salida | Tres miniaturas en negro con estado de cada salida y alerta de error | No existía como vista previa |
| Antes de operar | Lista de comprobación local, sin bloquear el flujo | Texto de estado |
| Pie de acciones | «Probar en ventanas», «Guardar montaje», «Preparar salidas» | Mismos tres botones |
| Acceso futuro | «Escuadra de calibración (Issue #2 · lote aparte)» deshabilitado | No existe aún |

**Flujo demostrado** (enlaces de `index.html`): sin archivos → videos cargados → pantallas asignadas → montaje preparado. El objetivo de configurar en menos de cinco minutos sigue siendo un criterio de aceptación; esta maqueta no lo ha cronometrado con un operador.

## Vista de Operación en vivo

| Control | Comportamiento previsto | Equivale en la 0.2 |
|---|---|---|
| Vistas previas | Fondos (centro) y Subtítulos (laterales 1 y 2); contenido local del reproductor, no confirmación de proyectores | No existían en la 0.2 |
| Contador «Tiempo común» | Muestra el tiempo del reloj compartido en HH:MM:SS con las horas atenuadas para leer 01:15 de un vistazo | Texto `position` |
| Barra de avance | Arrastrar mueve ambos videos; el valor se actualiza al soltar | `Slider seek` |
| Reproducir / Pausar | Un botón grande alterna ambos videos | Botones separados Reproducir ambos / Pausar |
| −1 min / +1 min | Salto sincronizado de 60 s; en pausa actualiza ambas ventanas | `Jump(Current −/+ 60)` con `SeekAlignedToLastTick` |
| Inicio | Vuelve al segundo 0 | Botón Inicio |
| Negro | Oculta la imagen sin pausar ni silenciar; cambia a «Quitar negro» | `ToggleBlack` / `SetBlack` |
| Detener salidas | Cierra las salidas y el montaje; también responde a Escape | Botón Cerrar salidas / `Reset` |
| Teclas visibles | Se muestra solo `Esc` porque es el atajo existente | `PreviewKeyDown` |

La app no tiene tercer reproductor: Centro muestra fondos y Lateral 1/Lateral 2 muestran el mismo video de subtítulos. El sonido viene solo de fondos. Negro y pausa siguen siendo controles distintos.

## Estados representados

- **Sin archivos:** sin montaje; controles deshabilitados; acceso a Preparación.
- **Preparados:** ambos videos listos, tiempo 00:00, salidas en negro.
- **Reproduciendo:** tiempo 01:15, salidas activas.
- **Pausados:** tiempo 01:15, aviso de salto sincronizado disponible.
- **Negro activo:** salidas físicas ocultas mientras la reproducción continúa; las vistas previas locales siguen visibles con aviso claro (estado extra). Negro y pausa son banderas independientes y pueden combinarse.
- **Error / desconexión:** alerta persistente, salidas cerradas, controles bloqueados y retorno a Preparación.
- En Preparación también se muestran **error de archivo**, **salida desconectada** y **sin archivos**.

## Accesibilidad y contraste

- Contraste alto: texto marfil sobre tinta; aqua solo sobre superficies oscuras; el botón primario usa texto oscuro sobre aqua.
- El estado nunca se comunica solo por color: cada chip lleva texto y cada alerta usa icono, título y mensaje.
- Objetivos táctiles/mouse: controles de vivo de 56–76 px de alto; botones de preparación de 38–44 px como mínimo en modo compacto.
- Foco visible con contorno blanco y halo aqua; estructura semántica (`main`, `section`, `nav`, `role="alert"`, `aria-live`, `aria-current`).
- Se respeta `prefers-reduced-motion`; la maqueta no usa animaciones esenciales.

## Escalado 100 % / 150 %

El diseño se define en DIP, igual que WPF:

- **100 % (1440×900):** vista de escritorio de referencia. Capturas `capturas/preparacion-100.png` y `capturas/operacion-100.png`.
- **150 % (1920×1080 físicos → 1280×720 DIP):** se compactan cabecera, márgenes, tipografía de apoyo y relleno de tarjetas. Operación mantiene las dos vistas previas, el contador y todos los controles visibles sin desplazamiento; Preparación muestra las tres salidas, la escuadra deshabilitada y las acciones del pie en una sola pantalla. Capturas `capturas/preparacion-150.png` y `capturas/operacion-150.png`.
- El manifiesto actual ya declara `PerMonitorV2`; el plan WPF conserva esa configuración y evita tamaños fijos en píxeles físicos.

En WPF conviene fijar una ventana inicial de 1360×860 DIP (mínimo 1180×700 DIP) y aplicar la variante compacta por debajo de 1320 DIP de ancho o 780 DIP de alto. El operador puede maximizar en su monitor principal sin que el panel tape las salidas.

## Límites de esta entrega

- Solo propuesta visual y documentación; **sin implementación WPF**, sin compilación y sin tocar el motor.
- La escuadra de calibración pertenece al issue #2 y se representa como acceso deshabilitado. No se simula que funcione.
- Los estados «limpiar selección» y transiciones de WPF se describen en `PLAN-WPF-ES-001.md`; no son comportamiento ya implementado.
- Las vistas previas de la maqueta son ilustraciones ficticias, no video real ni una medición de rendimiento. El coste de render adicional en WPF deberá medirse con hardware real.
- La siguiente prueba real, después de implementar y aprobar el diseño, debe repetir el salto 01:15→00:15 con ambos videos pausados y confirmar que no se reanuda la reproducción.
