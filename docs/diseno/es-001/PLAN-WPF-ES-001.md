# ES-001 · Plan concreto para pasar la propuesta aprobada a WPF

Este plan solo se ejecuta **después de que Andrés compruebe** los ajustes ES-001B (vistas previas y logo oficial). Ahora no se ha modificado código funcional ni compilado. Objetivo: nueva apariencia sin reescribir el motor de reproducción y sin añadir dependencias, XAML compilado, WebView2 ni runtime web.

## Ajustes ES-001B obligatorios antes de implementar

### Vistas previas sin decodificar de nuevo

En `Prepare()` ya se crean dos `DrawingImage` (`mainImage` y `sideImage`) a partir de `bgDrawing` y `subDrawing`, que pertenecen a los dos `MediaPlayer` y al `ClockGroup` existentes. Las vistas previas del panel deben ser dos `Image` cuyo `Source` sea exactamente esas dos `DrawingImage`, guardadas en campos de la clase (`bgPreviewImage`, `sidePreviewImage`). No se crearán `MediaPlayer`, `MediaTimeline`, `ClockGroup`, `VideoDrawing` ni capturas de escritorio adicionales.

- Vista «Fondos (centro)»: `Image.Source = mainImage`.
- Vista «Subtítulos (laterales 1 y 2)»: `Image.Source = sideImage`, la misma señal que comparten Lateral 1 y Lateral 2.
- `Stretch = Uniform` para conservar relación de aspecto; las etiquetas, avisos y estados se dibujan fuera de la imagen para no tapar el contenido.
- Las vistas previas muestran lo que el reproductor local tiene cargado; no son prueba de que un proyector muestre ese fotograma. Se actualizan al reproducir, pausar, arrastrar la barra y saltar ±1 min porque comparten el mismo `MediaPlayer` con `ScrubbingEnabled`.
- `SetBlack`/`ApplyBlack` solo deben afectar a las ventanas `Output`. Las vistas previas del operador no se tapan con negro. Cuando `isBlack` sea verdadero, la vista mostrará un aviso persistente «Salidas físicas en negro» y una marca «Salida oculta» en cada vista.
- Si compartir una misma `DrawingImage` entre una ventana `Output` y un `Image` del panel diera problemas en Windows, se probará primero con `VisualBrush`/`DrawingBrush` del mismo `VideoDrawing`; nunca se creará otro reproductor ni otra decodificación. Se medirá el coste de render adicional y no se prometerá ahorro.
- En estados sin archivo, error o salidas cerradas, las vistas previas se ocultan o muestran «Sin señal» según evidencia real; no se deja una imagen vieja como si estuviera activa.

### Logo oficial en WPF

El archivo fuente es `assets/brand/prisma-logo.svg` de `dot/prototipo-windows` (blob `5d9f713d52129418917a99a69286888791471e0d`). WPF no renderiza SVG de forma nativa y no se instalará un runtime SVG externo. Al implementar se generará un recurso local derivado fiel del SVG oficial (por ejemplo PNG con transparencia a 1×/1,5×/2×, o recursos vectoriales WPF equivalentes) y se verificará visualmente que conserva geometría, facetas, colores, proporciones y transparencia. No se redibujará a mano ni se recoloreará. El nombre visible será Prisma Escena Sync; no se usará «Cristal Vivo».

### Estado real, no chips ficticios

`Negro` y la reproducción/pausa son banderas ortogonales: se representan como `running`, `paused`, `isBlack` y estado de error independientes, no como un único enum excluyente que oculte el estado real. Los chips de salida se derivarán de evidencia del motor: `Ready`, `MediaOpened`/`MediaFailed`, `outputs.Count`, cierre de ventana `Output`, cambio de topología y `subtitlesDuration`, además de esas banderas. El contador no prueba que un proyector haya presentado el fotograma.

## 1. Invariantes que no se tocan

Se conservan tal cual, con sus nombres y cuerpos:

- Un `ClockGroup` raíz con dos `MediaTimeline` y un `ClockController` (`Begin`, `Pause`, `Resume`, `SeekAlignedToLastTick`, `Remove`).
- Dos `MediaPlayer`: `bg` para fondos y `sub` para subtítulos. **No** se crea un tercer reproductor; el `DrawingImage` lateral se reutiliza para Lateral 1 y Lateral 2.
- `ScrubbingEnabled = true` en ambos reproductores.
- `Jump()` sigue haciendo un solo `SeekAlignedToLastTick` sobre la raíz. No se cambia por dos saltos ni por `Position` independiente.
- `SetBlack`/`ApplyBlack`/`Negro` siguen separados de pausa y de `IsMuted`. El audio sigue en una sola pista: `sub` siempre silenciado y `bg` según «Silenciar fondo».
- `Output` (ventana de salida, `SetWindowPos`, `Place`, capa negra) no se rediseña.
- `Prepare`, `Reset`, `Save`, `Restore`, `Identify`, `LoadScreens`, `DisplayChanged`, `Tick`, `SelectionChanged` y el manejo de `Esc` conservan su lógica.

Comprobación de partida ya hecha en esta entrega: `EscenaSync.cs` conserva SHA-256 `f22d6ce81499d0cbe104a93ac52f8b96c90edc1c63c6832e230222b1a402eada` y `git diff` no muestra cambios en ese archivo.

## 2. Estructura de archivos propuesta (sin dependencias)

`Abrir EscenaSync.cmd` compila hoy un solo `.cs` con `csc.exe` de .NET Framework. Para no introducir BAML/XAML ni SDK, la interfaz se construye en C# con estilos y plantillas de control:

1. `EscenaSync.cs` — motor existente. Se convierte la clase en `sealed partial class Panel` sin cambiar cuerpos de métodos del motor. Se añaden solo llamadas de presentación en los puntos de cambio de estado acordados (ver sección 4).
2. `EscenaSync.Theme.cs` — nuevo: colores, fuentes, geometrías de iconos y plantillas `ControlTemplate` para botones, `Slider`, `ComboBox`, `CheckBox`, tarjetas y foco. Pinceles congelados (`Freeze()`).
3. `EscenaSync.UI.cs` — nuevo: construcción visual de las vistas Preparación y Operación, conmutación de modo y `UpdateVisualState()`.
4. `Abrir EscenaSync.cmd` — añade los dos `.cs` nuevos a la misma línea de `csc.exe` y las mismas referencias. Sin paquetes, sin descargas.

Los campos existentes (`TextBox background/subtitles`, `ComboBox center/side1/side2`, `CheckBox mute`, `Slider seek`, `TextBlock status/position`, botones `play/pause/black/back/forward/restart`) se mantienen. La vista nueva los envuelve y estiliza; no se reemplaza su lógica de eventos. Los campos de archivo siguen siendo los dueños de la ruta y del arrastre; la tarjeta visual muestra el nombre y el estado leyendo `TextChanged`. Las listas de pantalla pueden conservar su `ComboBox` con plantilla propia o usar tarjetas que solo cambian `SelectedIndex`; se elige la primera opción para reducir riesgo.

## 3. Mapeo visual → WPF

| Maqueta | Implementación WPF | Cambio de motor |
|---|---|---|
| Cabecera con modos | Dos `ToggleButton`/`Button` que cambian `Visibility` de `PreparationView` y `OperationView` | Ninguno |
| Tarjetas, chips y tipografía | `Border`, `TextBlock`, `StackPanel`/`Grid`, estilos en `EscenaSync.Theme.cs`; fuentes Bahnschrift/Segoe UI/Cascadia Mono con respaldo | Ninguno |
| Zonas de archivo | `Border` con `AllowDrop` o reutilización del `TextBox` con `PreviewDragOver`/`PreviewDrop` existentes; botón «Cambiar» abre el mismo `OpenFileDialog` | Ninguno |
| Audio de una pista | Interruptor enlazado al mismo `mute` (`IsChecked`) | Ninguno |
| Pantallas y salidas | Filas con el `ComboBox` estilizado por pantalla y «Identificar pantallas» llamando a `Identify()` | Ninguno |
| Estado de salidas | Tres paneles que leen `Ready`, `outputs.Count`, `isBlack`, `subtitlesDuration` y `Current` en `UpdateVisualState()` | Solo lectura |
| Contador | Dos `TextBlock`/`Run` (horas atenuadas y MM:SS) actualizados desde `UpdatePosition()` con el mismo `Stamp()` | Solo formato |
| Barra de avance | `Slider` existente con plantilla de pista, relleno y pulgar; conserva `DragStarted`, `DragCompleted` y `ValueChanged` | Ninguno |
| Reproducir/Pausar | Dos botones visuales o un botón con dos estados que llaman a `Play()` / `Pause()` existentes | Ninguno |
| ±1 min, Inicio | Botones que llaman a `Jump(Current ± 60)` y `Jump(0)` existentes | Ninguno |
| Negro | Botón que llama a `ToggleBlack()`; el texto cambia con `isBlack` como hoy | Ninguno |
| Detener salidas | Botón que llama a `Reset("Salidas cerradas.")`; `Esc` sigue igual | Ninguno |
| Vistas previas de Operación | Dos `Image` con `Source` = las dos `DrawingImage` existentes (`mainImage`/`sideImage`); etiquetas «Fondos (centro)» y «Subtítulos (laterales 1 y 2)»; aviso ámbar de salidas ocultas si `isBlack` | Solo presentación; sin reproductores ni reloj nuevos |
| Logo oficial | Recurso local derivado fiel del SVG oficial blob `5d9f713…`; sin runtime SVG externo | Ninguno |
| Escuadra de calibración | Botón deshabilitado con `ToolTip` «Issue #2 · lote aparte» | Ninguno; se implementa en lote aparte |
| Alerta de error/desconexión | Franja persistente con icono y texto; se deriva del estado de presentación (sección 4) | Solo presentación |

La barra de avance, el contador y las tarjetas no crean temporizadores nuevos: se actualizan dentro del `ticker` existente de 100 ms. No se usan `DropShadowEffect`, `BlurEffect`, animaciones continuas ni imágenes de fondo.

## 4. Estados de presentación sin tocar la reproducción

Se define en `EscenaSync.UI.cs` un modelo de presentación con banderas ortogonales: `Ready`, `Running` (reproduciendo o pausado), `Paused`, `Black`, `Preparing`, `Error` y `Disconnected`; Negro no sustituye el estado de reproducción.

- Se calcula con los campos existentes (`clock`, `Ready`, `running`, `isBlack`, `outputs`, `status`) dentro de `UpdateVisualState()`. Los estados de salida se basan en evidencia real (ventanas abiertas/cerradas, eventos de medios, topología), no en textos o chips inventados.
- Para distinguir error de desconexión sin analizar textos, se añade un campo de presentación y un auxiliar `Fail(string mensaje, Output salida = null)` que marca el estado y llama al `Reset(...)` existente. Solo se usa en los puntos que hoy ya cancelan por error: `MediaFailed`, duración inválida, archivo sin video, tiempo de espera agotado, cambio de topología en `Tick` y fallo al abrir salida. No cambia relojes, reproductores ni secuencia de limpieza.
- `UpdateVisualState()` se invoca al final de `Prepare`, `Reset`, `Play`, `Pause`, `ToggleBlack`, `Jump`, `UpdatePosition`, `MediaOpened` y `Tick`. Es una función de solo lectura que actualiza textos, chips, alertas, habilitado de controles y visibilidad de vistas.
- Al aprobar el diseño se confirma esta transición de modo: «Preparar salidas» mantiene su comportamiento y, cuando ambos videos quedan listos, lleva a Operación; «Detener salidas» cierra salidas y vuelve a Preparación. Si Andrés prefiere no cambiar de pantalla automáticamente, se deja el selector de modo siempre visible y la transición es manual.

## 5. Rendimiento en equipos inferiores al i7/RTX 8 GB

- Mismo coste de decodificación: dos `MediaPlayer`, una decodificación lateral compartida y ninguna capa web.
- Interfaz con controles WPF estándar y plantillas ligeras; sin efectos gráficos, sin animaciones, sin imágenes raster de fondo.
- Iconos como `StreamGeometry`/`Path` reutilizables; pinceles y plantillas congelados.
- Una sola actualización visual por tick; no se reconstruye el árbol de controles al cambiar de estado, solo propiedades.
- Al validar, medir memoria privada, CPU y GPU en reposo y con dos MP4 1080p/30, comparando la 0.2 base y la versión rediseñada con el mismo equipo y archivos de prueba ficticios. No cerrar programas ajenos.

## 6. Verificación al implementar (no antes de aprobar)

1. Compilar con `Abrir EscenaSync.cmd` sin dependencias nuevas y abrir el panel. Verificar que el recurso derivado del logo conserva el SVG oficial sin reinterpretación.
2. Revisar visualmente Preparación y Operación a 100 % y 150 % (mínimo 1280×720 DIP útiles), con foco de teclado visible, textos legibles y las dos vistas previas visibles con relación de aspecto correcta.
3. **Prueba funcional obligatoria:** con dos clips ficticios de prueba con contador visible, pausar, situar el tiempo en 01:15, pulsar −1 min y comprobar 00:15 en fondo y en ambos laterales sin reanudar. Repetir con +1 min, Inicio y arrastre de barra en pausa. Comprobar que ambas vistas previas también muestran el fotograma actualizado al saltar en pausa.
4. Comprobar que Negro oculta las salidas sin pausar ni silenciar; que las vistas previas locales siguen visibles con el aviso claro de salidas en negro; que pausar y Negro son independientes (probar ambas combinaciones); que el audio solo sale de fondos; que no existe un tercer reproductor ni decodificación adicional.
5. Probar sin archivos, archivo inválido, desconexión de salida durante ensayo, «Probar en ventanas», guardar/recuperar montaje y cierre con Escape.
6. Comparar líneas de base de memoria/CPU/GPU. Documentar resultados antes de dar por cerrado el lote.

## 7. Lote separado: escuadra de calibración (issue #2)

No entra en esta implementación. El acceso queda deshabilitado y rotulado. Cuando se apruebe su propio diseño, se añadirá como patrón vectorial superpuesto en la salida seleccionada, activable solo en preparación/pausa, con ocultación total antes de reproducir y sin tocar reloj, tiempo ni estado de pausa. Mantener Negro y la asignación de pantallas como controles independientes.
