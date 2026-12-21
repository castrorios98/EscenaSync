# Comparativa y plan de prueba de EscenaSync

**Uso:** un fondo al centro y el mismo video de subtítulos a los dos lados. Ambos deben seguir un único transporte (reproducir, pausar y saltar a otro minuto). Es una comparación documental: no se instalaron ni se midieron estos productos.

| Referencia | Qué aprovecha EscenaSync | Qué no da por hecho |
|---|---|---|
| [TouchDesigner](https://learn.derivative.ca/courses/100-fundamentals/lessons/105-comps-interfaces-organization-outputs/topic/outputting-content-to-displays/) | Asignar las salidas a pantallas concretas. | No hace falta exponer nodos, mapeo avanzado ni diseñar una red para cada montaje. |
| [OBS Studio](https://obsproject.com/kb/power-of-projectors) | Proyectar a pantalla completa y distinguir el panel de control de la salida. | La documentación de [fuentes multimedia](https://obsproject.com/kb/Media-Sources) no establece que dos videos compartan una barra de tiempo. Si OBS ya está instalado, sirve como referencia; no añadir transmisión ni grabación como dependencia. |
| [MultiPlay](https://da-share.com/help/multiplay3/Window-CueList.html) | Un botón GO, controles legibles y [salida seleccionable por video](https://da-share.com/help/multiplay3/Cue-Video.html). | El inicio por señales no prueba búsqueda solidaria ni deriva nula. |
| [Deckboy](https://github.com/Utopian-Academy/Deckboy/blob/main/MANUAL.md) | Referencia de código abierto para previsualizar y asignar salidas en Windows. | No se verificó un salto de dos videos vinculados; sus opciones de producción exceden el alcance del primer montaje. |
| [mpv](https://mpv.io/manual/stable/) | Alternativa si el motor de Windows falla en fluidez o compatibilidad. | Abrir dos instancias no sincroniza por sí solo. Habría que implementar transporte común, medir deriva y verificar decodificación en esa GPU. |
| [QLab](https://qlab.app/docs/v5/video/video-output/) | Referencia de teatro para separar un destino lógico y sus pantallas físicas. | Funciona en Mac; no es sustituto directo de la app Windows solicitada. |

## Mantenerla liviana

- Primera versión: WPF y reproducción multimedia de Windows, dos reproductores y una sola decodificación para el contenido lateral. Los dos laterales comparten la misma imagen; cada pantalla aún consume recursos de salida.
- Evitar recodificar mientras se proyecta. Usar MP4 H.264 locales en SSD, mismo FPS de exportación y duración aproximada. Empezar con 1080p a 30 fps; probar 60 fps o 4K por separado, nunca darlos por admitidos.
- No usar servidor web, cuenta, navegador embebido, IA, grabación, transmisión ni servicios en segundo plano para este flujo.

## Equipos de prueba, sin mínimos inventados

| Equipo | Primera prueba | Qué demuestra |
|---|---|---|
| Equipo de proyección: Intel Core i7 y RTX de 8 GB, referidos de memoria | Dos MP4 H.264 a 1080p/30 con los tres proyectores reales | Si funciona con el cableado y la carga del evento. Confirmar modelos, RAM, puertos y frecuencia de salida al probar. |
| PC de referencia: Ryzen 5 5600, 16 GB de RAM y Radeon RX 550 de 4 GB | Los mismos dos MP4 1080p/30, primero en ventanas y luego con salidas reales | Si alcanza con una GPU más modesta que la RTX descrita, sin inferir cuál CPU es más rápido. |
| Equipo sin GPU dedicada, si el equipo dispone de uno | Dos MP4 1080p/30; probar el perfil de respaldo si no pasa | Si se puede recomendar un equipo con gráfica integrada. No declarar compatibilidad general con todos los iGPU. |

**Perfil de respaldo:** preparar copias MP4 H.264 a 720p/30 antes del evento; no convertir mientras se proyecta. Si solo hace falta bajar resolución en un video, probar primero con fondos a 720p y subtítulos a 1080p para conservar su legibilidad. Conservar inicio, duración y fps de la exportación de referencia. Repetir el ensayo, medir y aceptar solo las combinaciones que sostengan la sincronía y se lean bien desde las últimas filas.

Separar capacidad de reproducción de capacidad de conexión: la memoria de la tarjeta no acredita cuántos proyectores puede direccionar. Si ambos laterales son idénticos, un distribuidor HDMI puede duplicar esa salida; quedan dos señales distintas de escenario más la pantalla de control. No hay cifras de rendimiento ni requisito mínimo verificados todavía.

## Banco de prueba para la PC del operador

1. Medir la máquina real, la GPU, la resolución efectiva, el número de salidas y si ambas laterales son señal duplicada. Los datos del equipo disponible no sustituyen a la prueba del recinto.
2. Casos: arranque en frío, 10 minutos con ambos MP4 al mismo tiempo, salto de −60 s y +60 s, pausa/reanudación, ensayo completo y reabrir montaje. Comparar versiones con los mismos videos, pantalla, cableado y procesos abiertos. No cerrar otros programas sin autorización.
3. Registrar tiempo de configuración por una persona distinta a quien programó, tiempo hasta que ambos están listos, memoria privada, CPU, GPU Video Decode y GPU 3D en reposo y bajo carga. Distinguir picos de uso sostenido. Si se puede, grabar ambas pantallas para medir desalineación y tirones; el tiempo del reloj de WPF no prueba cuándo el proyector mostró el cuadro.
4. Metas iniciales de aceptación (no resultados): configuración sin ayuda < 5 minutos; 2 × 1080p30 sin tirón visible; sin deriva visible; no más de un cuadro de diferencia estable tras un salto. No fijar un tope de RAM o CPU como promesa hasta medir la línea base. Si el usuario opera OBS en la misma PC, probar esa carga como un escenario aparte.
5. Si falla, separar problema de salida/cableado, códec/decodificación y deriva antes de cambiar de motor. Solo comparar mpv si el caso actual lo amerita. Para una función inmediata que no permite ensayar EscenaSync, conservar el montaje ya probado por el equipo.
