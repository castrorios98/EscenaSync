# EscenaSync

Prototipo de Windows para teatro y presentaciones: el video de fondos va al centro y el de subtítulos a uno o dos laterales. El operador controla ambos con una sola línea de tiempo.

**Interfaz ES-002 sobre motor 0.2:** dos modos WPF nativos, **Preparación** y **Operación en vivo**, con la identidad visual aprobada (ES-001B), logo oficial de Prisma y vistas previas reales de Fondos y Subtítulos en Operación. El motor 0.2 se preserva: un solo `ClockGroup`, dos `MediaPlayer` con `ScrubbingEnabled`, salto con `SeekAlignedToLastTick` en la raíz, audio solo del fondo, Negro independiente de pausa y audio, pausa, Escape, guardar/recuperar y asignación de pantallas. La 0.2 ya actualizaba ambos reproductores al saltar en pausa sin pulsar Reproducir de nuevo; eso se mantiene y se prueba también en las vistas previas. No requiere TouchDesigner, cuenta ni instalar dependencias. Funciona con archivos locales MP4.

## Ensayo rápido

1. Abra **Abrir EscenaSync.cmd**. Compila con .NET Framework/WPF de Windows los archivos `EscenaSync.cs`, `EscenaSync.Theme.cs`, `EscenaSync.UI.cs` y el logo incrustado, sin instalar dependencias ni pedir permisos de administrador. Si compila, abre **`bin/EscenaSync.exe`**; también puede abrirlo directamente después. Ejecutable local de ensayo: `Prisma-Escena-Sync\bin\EscenaSync.exe`; vía de apertura: `Prisma-Escena-Sync\Abrir EscenaSync.cmd`.
2. En **Preparación**, use **Elegir video de fondos** y **Elegir video de subtítulos** (o **Cambiar**) con dos MP4 locales (recomendado: H.264, 1080p y misma duración, con el mismo punto de inicio). Deje el audio solo en fondos, o active **Silenciar fondo** si la consola de sonido reproduce aparte.
3. Con un solo monitor use **Probar en ventanas**. Con proyectores use **Identificar pantallas**, asigne el centro y los laterales, y pulse **Preparar salidas**. Si los dos laterales reciben la misma señal por un distribuidor HDMI, seleccione solo Lateral 1. La pantalla principal queda reservada para el panel.
4. En **Operación en vivo**, espere a que el estado indique preparado y pulse **Reproducir**. Las salidas permanecen en negro hasta reproducir; **Reproducir/Reanudar revela las salidas** y desactiva Negro. La barra y los botones **−1 min** / **+1 min** mueven los dos videos; **Inicio** vuelve a 00:00. **Negro** oculta la imagen sin pausar ni silenciar y no oculta las vistas previas locales. Si un clip de subtítulos termina antes que el fondo, los laterales quedan en negro y la vista previa lateral muestra «Subtítulos finalizados». **Escape** en el panel, o **Detener salidas**, cierra todo y vuelve a Preparación.
5. **Guardar montaje** conserva rutas, silencio y selección de pantallas para la próxima sesión en esta PC (`%LOCALAPPDATA%\EscenaSync\montaje.xml`). Al abrir se recupera automáticamente; si volvió a conectar cables, compruebe físicamente las salidas antes de reproducir.
6. La vista previa local sirve al operador y **no confirma el fotograma físico** de los proyectores. La barra y los estados se derivan del motor; la escuadra de calibración (issue #2) sigue deshabilitada en lote aparte.

En vivo use **Extender** en Windows. La pantalla primaria se reserva para el operador: tres proyectores conectados por separado requieren cuatro pantallas lógicas contando ese monitor; con un distribuidor para ambos laterales requieren tres. Para usar dos videos en una misma pantalla, el prototipo solo ofrece ventanas de ensayo, no mezcla ni mapeo.

## Comprobación antes de usar en escena

- Probar con dos clips con el mismo contador visible. Pausar en 01:15 y pulsar −1 min: ambos deben mostrar 00:15 en las vistas previas y en las salidas de ensayo. Reanudar, adelantar y repetir. Si los clips tienen desfase de origen, alinéelos antes de exportar: aún no hay ajuste fino en la app.
- Repetir con Negro activo en pausa: las vistas previas deben seguir actualizándose y las salidas deben permanecer negras hasta pulsar Reproducir. Comprobar que un clip lateral más corto termina en negro sin apagar el centro y que retroceder antes de su final restaura la imagen.
- Grabar las pantallas juntas al menos al comienzo y al final del ensayo completo, incluyendo después de cada salto. Criterio inicial: diferencia estable no mayor a un cuadro del video de menor FPS una vez estabilizado el salto y sin deriva visible. No se promete sincronía al cuadro garantizada en cualquier combinación de hardware; Windows, el códec y los proyectores añaden latencia. En pausa, tras un salto grande, el cuadro nuevo puede tardar unos segundos en estabilizarse.
- Abrir un archivo inválido o desconectar un proyector durante el ensayo. Verificar que se detienen las salidas, que la vista previa se vacía y que no aparece un video en el destino incorrecto.
- Guardar, cerrar, abrir y comprobar que recuerda ambos archivos y salidas. Hacer que otra persona configure el montaje sin ayuda; objetivo inicial: menos de cinco minutos.

## Estado

Código fuente del prototipo. ES-003 (rama `freebuff/es-003-estabilidad-ensayo`, sin fusionar) corrige los estados de las vistas previas en pausa, añade configuración aislada por `ESCENASYNC_CONFIG` y deja medición de saltos y script de ensayo de 45 min. ES-002 implementa las vistas aprobadas ES-001B en WPF nativo sobre el motor 0.2, en la rama `freebuff/es-002-panel-wpf`, sin fusionar. El usuario confirmó en Windows el salto en pausa de la 0.2. Se probó con clips ficticios locales en ventanas de ensayo; **quedan pendientes** los proyectores físicos, las salidas múltiples, la escala real del SO a 150 % (el modo compacto se validó a 1280×720 DIP), el audio audible con instrumentación y la fluidez durante un ensayo completo con los dos MP4 reales. No usar por primera vez en una función. Sin telemetría, servicio remoto ni automatizaciones de pago.

La reproducción usa un [reloj de WPF](https://learn.microsoft.com/dotnet/api/System.Windows.Media.MediaPlayer.Clock) compartido. No se publican aquí videos ni subtítulos de la iglesia.

Vea también [la comparación de programas y el plan de rendimiento](docs/COMPARATIVA-Y-PRUEBAS.md) y [la revisión del prototipo, calibración y ensayo seguro](docs/ENSAYO-SEGURO-Y-CALIBRACION-20261224.md).

## Entregas — 24 dic 2026

- [ES-003: estados en pausa, medición de saltos y ensayo reproducible](docs/ENTREGA-ES-003-20261224.md) · [scripts](docs/ES-003/) · [datos crudos](docs/datos-ES-003/) · [captura en pausa](docs/capturas-ES-003/pausa-75s-ambas-en-pausa.png). Rama `freebuff/es-003-estabilidad-ensayo`; sin fusionar; ensayo de 45 min pendiente.
- [ES-004: salidas limpias y cierre de regresiones](docs/ENTREGA-ES-004-20261224.md) · [evidencia corta](docs/evidencia-ES-004/) · [calibración #2 (propuesta)](docs/diseno/es-002-calibracion/). Rama `kilo/es-004-salidas-limpias`, creada desde `freebuff/es-003-estabilidad-ensayo` (`e442ab523d8e1d9b352e33d521a4cc333834733d`). Quita la barra blanca/bordes/título de las ventanas de ensayo (`WindowStyle.None`), verifica regresiones cortas con arnés y endurece el script de 45 min sin ejecutarlo. Sin fusionar; ensayo de 45 min pendiente de autorización separada.

- [ES-002: implementación de la interfaz WPF aprobada](docs/ENTREGA-ES-002-20261224.md) · [capturas reales de la app](docs/capturas-ES-002/) · [datos de rendimiento](docs/rendimiento-ES-002/). Prepara y opera en vivo sobre el motor 0.2; rama `freebuff/es-002-panel-wpf`; sin fusionar.
- [ES-001B: vistas previas en Operación y logo oficial](docs/ENTREGA-ES-001B-20261224.md). Ajustes visuales aprobados; rama `freebuff/es-001b-ajustes-visuales`; sin implementar WPF ni tocar el motor.
- [Entrega ES-001 para aprobación visual](docs/ENTREGA-ES-001-20261224.md) · [maqueta local](docs/diseno/es-001/index.html) · [plan WPF](docs/diseno/es-001/PLAN-WPF-ES-001.md). Solo diseño y documentación; motor sin cambios; rama `freebuff/es-001-diseno-panel`.
- [ES-001: propuesta visual del panel](docs/ENCARGO-ES-001-20261224.md). Entregado al propietario; ejecución y resultados pendientes de confirmación.
