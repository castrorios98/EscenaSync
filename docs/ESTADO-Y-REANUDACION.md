# EscenaSync: cierre del 20 de diciembre de 2026

**Punto de partida:** prototipo 0.2 en la rama `dot/prototipo-windows`. La versión que probó Andrés corresponde al [cambio 5107384](https://github.com/castrorios98/EscenaSync/commit/510738464f18f64a64fa6aeec3093faf7aae2b2e). Rama principal sin cambios; no se publicó una versión de producción.

## Requisitos acordados

- App liviana para Windows, sin internet ni software de proyección como dependencia. Dos MP4: fondo al centro y el mismo video de subtítulos en ambos laterales.
- Un solo control para reproducir, pausar y mover ambos videos. Retroceder un minuto mueve los dos por igual. Configuración guiada: identificar las pantallas, asignarlas, ensayar y guardar el montaje. Meta: configurarlo sin tutorial en menos de cinco minutos; aún no medida.
- Mantener una sola reproducción del video lateral aunque se muestre en dos salidas; reservar una pantalla para el operador. El prototipo permite ensayo en dos ventanas y salida en negro sin pausar ni silenciar.

## Qué está comprobado

Andrés confirmó en su Windows que el salto sincronizado funciona en pausa con la 0.2. La 0.1 pausaba ambos videos, pero al saltar no actualizaba el cuadro en las ventanas. La 0.2 habilita esa actualización en ambos reproductores y conserva el reloj común. La comprobación del usuario no valida aún proyectores físicos, un ensayo completo, carga de la PC ni precisión sostenida al cuadro.

## Por dónde retomar

1. [Rediseño visual pendiente, issue #1](https://github.com/castrorios98/EscenaSync/issues/1). Andrés considera que el panel aún se ve feo y simplón. Mostrar primero una propuesta de consola de escenario con identidad propia, separando configuración y operación. Frontend Design figura como instalado en Claude Code en la revisión anterior; considerarlo solo como guía de diseño, no como dependencia de EscenaSync ni como autorización para delegar.
2. Tras cualquier cambio visual, repetir con los videos de ejemplo: pausar en 01:15, pulsar −1 min y ver 00:15 en ambos videos sin reanudar. Confirmar que el panel y el audio siguen respondiendo como antes.
3. Ensayar con los dos videos reales y las pantallas del recinto. Seguir la [comparativa y el plan de rendimiento](COMPARATIVA-Y-PRUEBAS.md): 2 × 1080p/30 primero, contrastar con un equipo inferior a la referencia i7/RTX de 8 GB, y probar 720p para fondos si hace falta sin perder legibilidad de subtítulos. No declarar todavía un mínimo de hardware ni usar el prototipo por primera vez durante una función.

Continuar cuando Andrés lo indique. Este cierre es solo documentación.
