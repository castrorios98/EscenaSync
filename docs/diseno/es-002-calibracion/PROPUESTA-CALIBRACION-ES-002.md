# Propuesta de escuadra de calibración — issue #2 (ES-002)

**Estado:** propuesta de diseño para aprobación de Andrés. **No implementada todavía.**  
**Identidad:** ES-001B (logo oficial de Prisma, paleta ámbar/aqua). Sin motor 3D, sin nuevo reproductor, sin cambios a `EscenaSync.cs` ni al motor WPF 0.2.  
**Maqueta:** `docs/diseno/es-002-calibracion/index.html` (captura ficticia, datos ficticios).

## Qué muestra la maqueta

Sobre una salida simulada (Centro / Lateral 1 / Lateral 2) se dibuja una **capa de guías de calibración** por encima del video:

- **Marco:** rectángulo de referencia cerca de los bordes de la salida.
- **Esquinas:** marcadores en las cuatro esquinas para ubicar la imagen.
- **Cruz central:** cruz en el centro de la salida.
- Las guías son una **capa SVG sobre el reproductor**; los píxeles del video nunca se sobrescriben ni se queman en el archivo.

## Controles de la maqueta

- **Selector de salida:** Centro · Lateral 1 · Lateral 2.
- **Ajuste de posición y escala:** X, Y y escala %, con **proporción preservada** (ancho × alto bloqueados); se muestran bandas negras cuando el aspecto no coincide, sin estirar ni recortar contenido.
- **Restablecer:** vuelve a posición y escala por defecto.
- **Finalizar:** oculta la capa de guías; la salida queda solo con video sobre fondo negro.

## Reglas de comportamiento

1. **Guías fuera del video en vivo:** la escuadra se activa solo en modo preparación / pausa confirmada. Al pasar a vivo (Reproducir) o al finalizar, la capa de guías desaparece. Con **Negro activo** las guías no se muestran y la salida permanece negra. La vista previa local del operador no confirma el fotograma físico del proyector.
2. **DPI real de la salida:** la posición y escala se expresan en unidades físicas de la pantalla asignada (DPI por monitor), no en DIP del panel.
3. **Splitter que duplica un lateral:** Lateral 1 y Lateral 2 son salidas lógicas independientes del prototipo, pero si ambos van a un distribuidor HDMI que duplica una sola señal, las dos pantallas muestran la misma imagen y comparten **una única calibración de software**. No se puede calibrar cada lateral por separado desde software cuando comparten señal física; cualquier ajuste se aplica al duplicado y debe verificarse físicamente en el proyector.

## Alcance y límites

- Es una maqueta de aprobación, no código de producción. No hay reproductor nuevo, ni motor 3D, ni cambio al ClockGroup, dos MediaPlayer ni una pista de audio del motor 0.2.
- No se valida todavía con proyectores físicos ni escala real del SO; eso queda para el ensayo con pÚblico/pantallas reales.
- Si se aprueba, el siguiente lote implementa la escuadra en WPF sobre la salida seleccionada, activa solo en preparación/pausa, fuera del video en vivo.
