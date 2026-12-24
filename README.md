# EscenaSync

Prototipo de Windows para teatro y presentaciones: el video de fondos va al centro y el de subtítulos a uno o dos laterales. El operador controla ambos con una sola línea de tiempo.

**Prototipo 0.2:** panel separado en Videos, Pantallas y Reproducción. La 0.1 pausaba ambos videos, pero su cuadro visible no cambiaba al retroceder en pausa. La 0.2 habilita la actualización de fotogramas en ambos reproductores durante el salto sin pulsar Reproducir de nuevo; Andrés confirmó en Windows que el salto en pausa ahora funciona. Esto no valida aún los proyectores ni un ensayo completo. Funciona con archivos locales y no requiere TouchDesigner ni una cuenta.

## Ensayo rápido

1. Extraiga el ZIP y abra **Abrir EscenaSync.cmd**. Este archivo intenta compilar con .NET Framework/WPF de Windows, sin instalar dependencias ni pedir permisos de administrador. Si compila, deja **bin/EscenaSync.exe** para abrirlo directamente después.
2. Arrastre dos MP4 (recomendado: H.264, 1080p y misma duración, con el mismo punto de inicio). Deje el audio solo en fondos, o silencie el fondo si la consola de sonido reproduce aparte.
3. Con un solo monitor use **Ensayo en ventanas**. Con proyectores use **Identificar pantallas**, asigne el centro y los laterales, y pulse **Preparar salidas**. Si los dos laterales reciben la misma señal por un distribuidor HDMI, seleccione solo Lateral 1.
4. Espere «Ambos videos listos» y pulse **Reproducir ambos**. La barra y los botones ±1 min mueven los dos; **Negro** oculta la imagen sin pausar ni silenciar. **Escape** en el panel, o **Cerrar salidas**, detiene todo.
5. **Guardar montaje** conserva rutas y selección para la próxima sesión en esta PC. Si volvió a conectar cables, compruebe físicamente las salidas antes de reproducir.

En vivo use **Extender** en Windows. La pantalla primaria se reserva para el operador: tres proyectores conectados por separado requieren cuatro pantallas lógicas contando ese monitor; con un distribuidor para ambos laterales requieren tres. Para usar dos videos en una misma pantalla, el prototipo solo ofrece ventanas de ensayo, no mezcla ni mapeo.

**Salida limpia:** centro y laterales, también en ventanas de ensayo, deben mostrar solo video sobre negro, sin barra blanca de título, borde, botones ni controles de Windows. Los controles quedan en el panel del operador; no recortar ni deformar el video. [Requisito y verificación pendiente](docs/ENCARGO-ES-002-20261224.md#salidas-de-video-sin-marco-de-windows-aclaración-de-andrés-24-dic-1157-cr).

## Comprobación antes de usar en escena

- Probar con dos clips con el mismo contador visible. Pausar en 01:15 y pulsar −1 min: ambos deben mostrar 00:15. Reanudar, adelantar y repetir. Si los clips tienen desfase de origen, alinéelos antes de exportar: aún no hay ajuste fino en la app.
- Grabar las pantallas juntas al menos al comienzo y al final del ensayo completo, incluyendo después de cada salto. Criterio inicial: diferencia estable no mayor a un cuadro del video de menor FPS una vez estabilizado el salto y sin deriva visible. No se promete sincronía al cuadro garantizada en cualquier combinación de hardware; Windows, el códec y los proyectores añaden latencia.
- Abrir un archivo inválido o desconectar un proyector durante ensayo. Verificar que se cancelan las salidas y que no aparece un video en el destino incorrecto.
- Guardar, cerrar, abrir y comprobar que recuerda ambos archivos y salidas. Hacer que otra persona configure el montaje sin ayuda; objetivo inicial: menos de cinco minutos.

## Estado

Código fuente del prototipo. El usuario confirmó el salto en pausa en Windows. Queda validar la operación en pantallas con escalas distintas, los dos MP4 reales y la fluidez durante un ensayo completo. No usar por primera vez en una función. Sin telemetría, servicio remoto ni automatizaciones de pago.

La reproducción usa un [reloj de WPF](https://learn.microsoft.com/dotnet/api/System.Windows.Media.MediaPlayer.Clock) compartido. No se publican aquí videos ni subtítulos de la iglesia.

Vea también [la comparación de programas y el plan de rendimiento](docs/COMPARATIVA-Y-PRUEBAS.md) y [la revisión del prototipo, calibración y ensayo seguro](docs/ENSAYO-SEGURO-Y-CALIBRACION-20261224.md).

## Encargo preparado — 24 dic 2026

- [ES-001: propuesta visual del panel](docs/ENCARGO-ES-001-20261224.md). Maqueta entregada y revisada; histórico.

- [Revisión ES-001](docs/REVISION-ES-001-20261224.md): candidata visual 361b6c4 contrastada; ES-001B aprobada; implementada en rama de ensayo ES-002.

- [ES-002: implementación WPF autorizada](docs/ENCARGO-ES-002-20261224.md); [entrega publicada](https://github.com/castrorios98/Prisma-Escena-Sync/blob/39fff57052a5f3e6b7ca3c6c0750b8d028c5ade2/docs/ENTREGA-ES-002-20261224.md) en rama independiente; previews y salto en pausa verificados en capturas de ensayo. Pendientes ensayo de 40+ min, latencia de cuadro, salidas físicas, audio y DPI reales.

- [ES-003: entrega publicada](https://github.com/castrorios98/Prisma-Escena-Sync/blob/e442ab523d8e1d9b352e33d521a4cc333834733d/docs/ENTREGA-ES-003-20261224.md), candidata sin fusión: estados corregidos, 8/8 saltos estables en clips sintéticos cortos, configuración de ensayo aislada y arnés de 45 min preparado (solo probado 25 s). Freebuff cerrado por hoy; pendientes ensayo largo, salida de ensayo sin marco, audio, GPU, DPI, proyectores y regresiones. [Cierre y revisión](https://github.com/castrorios98/Prisma-Escena-Sync/blob/c7be4035a9961945d5e953bafd9598eb1e6189b4/docs/ENCARGO-ES-002-20261224.md#cierre-es-003--freebuff--24-dic-2026-1228-cr).

- [ES-004: entrega de Kilo revisada](https://github.com/castrorios98/Prisma-Escena-Sync/blob/df51c96910a6f239d2e25d7ed1261784e8f0320d/docs/ENCARGO-ES-004-20261224.md): rama kilo/es-004-salidas-limpias @ e84f386, sin fusión. Ventanas sin marco, 5/5 saltos breves, maqueta #2 pendiente de aprobación. Ensayo largo aún no listo: resolver ffprobe, final natural e identidad de binario/evidencia; regresiones y validación física pendientes. [Informe](https://github.com/castrorios98/Prisma-Escena-Sync/blob/e84f386e5f0b2b70da2837b7e073d6477aa7a893/docs/ENTREGA-ES-004-20261224.md).

### Duración de las presentaciones

Requisito del propietario: reproducir dos videos de **40 minutos o más** de principio a fin sin perder sincronía, sin límite artificial de duración. Clips breves solo para regresiones; realizar ensayo prolongado antes de uso en vivo. Véase [criterio de ES-002](docs/ENCARGO-ES-002-20261224.md#requisito-adicional-confirmado-por-andrés-24-dic-1040-cr). Pendiente de validación física.
