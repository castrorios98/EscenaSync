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

- [ES-001: propuesta visual del panel](docs/ENCARGO-ES-001-20261224.md). Entregado al propietario; ejecución y resultados pendientes de confirmación.
- [Entrega ES-001 para aprobación visual](docs/ENTREGA-ES-001-20261224.md) · [maqueta local](docs/diseno/es-001/index.html) · [plan WPF](docs/diseno/es-001/PLAN-WPF-ES-001.md). Solo diseño y documentación; motor sin cambios; rama `freebuff/es-001-diseno-panel`.
- [Entrega ES-001B: vistas previas en Operación y logo oficial](docs/ENTREGA-ES-001B-20261224.md). Ajustes aprobados sobre la maqueta; rama `freebuff/es-001b-ajustes-visuales`; sin implementar WPF ni tocar el motor.
