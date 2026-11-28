# Capturar desde Popete — diseño

**Fecha:** 2026-11-28 · **Versión prevista:** la siguiente a la 1.5.0 (idiomas e intro), para no pisar los mismos archivos. **Incluye:** issues #1 y #2.

## Por qué

Desde la 1.3 Popete tiene su propia selección (`ScreenSnip`) y el atajo Win+Shift+S con un gancho de teclado (nota 53). Aun así, sigue dependiendo del portapapeles: en el modo «En pestañas», con Impr Pant y con cualquier otra herramienta, la captura la hace Windows (o un tercero), y Popete la toma del portapapeles. El usuario quiere dejar de depender de eso: que capturar sea siempre cosa de Popete, también con el ratón, como el botón «Nuevo» de la Herramienta Recortes. De paso se resuelven los dos issues abiertos, que son del editor de pestañas.

## Objetivos

1. **Popete captura siempre él mismo.** Win+Shift+S e **Impr Pant** abren la selección de Popete en los dos modos de trabajo. El resultado se abre según el modo: «En el lugar» (como hoy) o «En pestañas» (una pestaña nueva en el editor).
2. **El observador del portapapeles queda detrás de un ajuste apagado** para todos, también para quienes ya usan Popete (lo decidió el usuario).
3. **«Nueva captura» con el ratón:** en el menú de la bandeja, en un botón «+» junto a las pestañas, con Ctrl+N en el editor y con un clic en el ícono de la bandeja. Con retraso de 3, 5 o 10 s.
4. **Issue #2:** Esc nunca cierra una pestaña.
5. **Issue #1:** Ctrl+Shift+T reabre las pestañas cerradas, en orden inverso, durante la sesión.

## No objetivos

- Modos nuevos de selección (ventana, pantalla completa, forma libre): siguen en el backlog.
- Capturar con una ventana de administrador al frente: el gancho no ve las teclas y se abre Recortes. Para eso queda el ajuste del portapapeles o «Abrir imagen del portapapeles».
- Persistir entre reinicios la lista de pestañas cerradas.

## Antiobjetivos

- Que Win+Shift+S o Impr Pant queden «muertos»: si el gancho no se pudo instalar o está en pausa, tienen que seguir haciendo lo de Windows.
- Que la cuenta regresiva o la ventana del editor salgan en la captura.
- Que una pestaña se pierda sin querer.

## Enfoque

Hay una sola forma sensata, apoyada en lo que ya existe, y el usuario la aprobó: **un solo punto de entrada para capturar** sobre `ScreenSnip`, con el **gancho siempre instalado** (salvo en pausa) y el **portapapeles detrás de un ajuste**. Descartados:
- un segundo gancho solo para Impr Pant, porque duplicaría el que ya corre en su propio hilo;
- seguir usando Recortes en el modo de pestañas, porque depende justo del portapapeles que se quiere dejar.

## Diseño

### Punto de entrada único

- `Captura.Iniciar(int retrasoSegundos = 0)` (nombre a criterio del implementador) es lo que llaman el gancho, la bandeja, el «+», Ctrl+N y el clic en el ícono.
- Si hay una captura en el lugar abierta, se copia y cierra primero (como hoy, `InPlaceWindow.FinishCurrent`). Si la ventana del editor está visible, **se oculta antes de la foto** y no se vuelve a mostrar hasta que hay resultado o se cancela. En «En pestañas», la ventana reaparece con la pestaña nueva. Si se cancela, vuelve como estaba.
- `ScreenSnip` hoy siempre termina en `InPlaceWindow.Open`. Pasa a recibir el destino según `AppSettings.ModoTrabajo`:
  - **«En el lugar»:** como hoy.
  - **«En pestañas»:** `History.Create` y `CaptureHost.OpenEditor(sesión, autoClose: true)`. Es lo mismo que pasaba cuando la captura llegaba por el portapapeles, así que el cierre automático (nota 41) se mantiene.
- Si ya hay una selección activa, un nuevo `Iniciar` no hace nada.
- **Desde el editor, siempre en pestaña (decisión del diseñador):** el «+» y Ctrl+N abren el resultado en una pestaña sea cual sea el modo, porque se usan desde el editor de pestañas. `Iniciar` recibe el destino (`Segun modo` / `Pestaña`).
- **Editor a la vista y «En el lugar» (decisión del diseñador):** si la captura se lanza desde el atajo o la bandeja con la ventana del editor visible, la ventana se oculta antes de la foto y **vuelve recién cuando se cierra la captura en el lugar** (copiada, descartada o mudada a pestaña), nunca junto a la `InPlaceWindow`: si no, cambiaría el fondo transparente alrededor de la franja y le quitaría el foco, que la cierra. `ScreenSnip` toma como `_previous` la ventana que estaba al frente antes de ocultar el editor, nunca el editor oculto.

### Gancho de teclado

- `CaptureHost.UpdateSnipHook`: el gancho se instala **en los dos modos**, salvo con la pausa.
- `SnipKeys` suma **Impr Pant** (`VK_SNAPSHOT`, 0x2C) sin modificadores, o solo con Shift: `Trigger`, se traga abajo, repetida y arriba, como la S. Alt+Impr Pant (ventana activa) y Ctrl+Impr Pant pasan a Windows. Con tests, como los de Win+Shift+S.
- Si el gancho falla (`SnipHookFailed`), el aviso que ya existe en Ajustes cubre los dos atajos.
- **«Pausar detección» pasa a «Pausar atajos»** (bandeja y su estado en el tooltip): con la pausa, Win+Shift+S e Impr Pant vuelven a ser de Windows. Si el ajuste del portapapeles está encendido, la pausa también lo detiene (como hoy).

### Observador del portapapeles (ajuste)

- Ajustes › General (o «Copiar y guardar», a criterio): **«Abrir también las capturas de otras herramientas»**, con un texto como «Recortes, Impr Pant con otras apps, ShareX… y capturas hechas con una ventana de administrador al frente». Va en `AppSettings` (por ejemplo, `CapturasDeOtras`, bool), **apagado de fábrica para todos**. No hay migración: el valor nuevo vale `false` aunque ya hubiera `ajustes.json`.
- Apagado: no se llama a `AddClipboardFormatListener` (o se quita con `RemoveClipboardFormatListener`). Encendido: el comportamiento de hoy, sin cambios (deduplicación por huella, filtro de copias de la nota 47, capturas chicas de la nota 50). Cambia en caliente con `AppSettings.Changed`.
- `History.Known`, `ClipboardHelper.TryGetImage(onlyScreenshots)` y el registro de huellas **se quedan**. Las huellas siguen haciendo falta al copiar desde el editor, por si el ajuste está encendido, y la bandeja usa «Abrir imagen del portapapeles». Lo que deja de correr con el ajuste apagado es solo el camino automático.
- «Abrir imagen del portapapeles» sigue en la bandeja.

### Nueva captura con el ratón

- **Bandeja:** primera opción, **«Nueva captura»** (en negrita, porque es la acción por defecto), con un submenú «Con retraso» › 3 s, 5 s, 10 s. Después, **«Abrir Popete»**, que hace lo que hoy hace el clic: `EditorShell.Reopen` o el historial.
- **Clic izquierdo en el ícono:** inicia una captura. No hay doble clic (un doble clic dispara antes un clic simple). Abrir el editor queda en el menú.
- **Editor de pestañas:** botón **«+»** en la barra de título, inmediatamente a la derecha de la última pestaña (como «nueva pestaña» en un navegador), con la misma altura que las cabeceras y el estilo de los botones de la barra (`EstiloBotonVentana`). Tooltip: «Nueva captura (Ctrl+N)». Clic derecho o una flechita: menú con los retrasos. El espacio libre para arrastrar la ventana (`DragSpace`) sigue a su derecha.
- **Ctrl+N** en el editor (en `EditorShell`, junto a Ctrl+W, Ctrl+Tab). En la captura en el lugar no hace falta.
- **Retraso:** una ventanita sin foco, `Topmost` y sin barra de tareas, abajo a la derecha del área de trabajo del monitor del ratón, con el número que baja (3, 2, 1) y «Esc para cancelar». Se cierra **antes** de la foto de `ScreenSnip`, con un frame de margen para que no salga en la captura. Sirve para capturar menús o tooltips que se cierran al tocar algo.
- **Esc durante la cuenta (decisión del diseñador):** como la ventanita no tiene foco, Esc se atrapa con el gancho. `SnipKeys` suma un estado «contando», como el `Selecting` de hoy: Esc cancela la cuenta y **se traga**, así el menú que se quiere capturar no se cierra. Con «Pausar atajos» (sin gancho), el gancho se instala solo mientras dura la cuenta y se quita al terminar.

### Issue #2 · Esc no cierra la pestaña

- En `EditorView` (`Key.Escape`), en una pestaña: cancela el recorte, quita la selección y cierra la tarjeta de idea (ya lo hace `IdeaKeys`). Si no queda nada que cancelar, **no hace nada**.
- La captura en el lugar sigue igual: Esc cierra sin copiar.
- Cerrar sigue siendo Ctrl+W, la ×, el clic central, el menú y «Copiar y cerrar». El cierre automático (nota 41) no cambia.
- **Descartar una captura recién tomada (lo decidió el usuario):** si la pestaña es una captura nueva abierta con `autoClose` y **sin tocar** (`MarkTouched` no corrió), Ctrl+W y la × de esa pestaña hacen la **salida rápida** (`Dismiss`): cierran la pestaña y la ventana si ninguna otra está `Engaged`, y vuelve el programa de antes. Si ya se tocó, cierran solo la pestaña, como hoy. Esc sigue sin cerrar nunca. Actualizar la nota 41.
- Actualizar en AGENTS las notas y pruebas que dicen «Esc cierra» (notas 41, 48; pruebas 4, 13, 18, 21…).

### Issue #1 · Reabrir pestañas cerradas

- `EditorShell` guarda una pila de ids de capturas cerradas en la sesión. **Qué entra (decisión del diseñador):** solo los cierres explícitos de pestañas: la ×, Ctrl+W, el clic central, el menú («Cerrar», «Cerrar las demás», «Cerrar las de la derecha», «Cerrar todas», en el orden en que se cierran) y la salida rápida (`Dismiss`). **No entran** cerrar la ventana entera (su × o `CloseWindow`), porque esas pestañas ya vuelven solas por `ShellState`; ni `Replace` (soltar una imagen sobre una pestaña vacía), ni las eliminadas del historial. Una captura en el lugar mudada a pestaña entra cuando se cierra esa pestaña. Lo más simple es apilar en los llamadores, no dentro de `CloseTab`.
- **Ctrl+Shift+T** saca la última y la abre con `Open`. Si la captura ya no está en el historial, la salta y prueba la anterior. Si la pila está vacía, no hace nada.
- En el menú de una pestaña: **«Reabrir pestaña cerrada (Ctrl+Shift+T)»**, apagado si la pila está vacía. Si la ventana está cerrada, la pila se conserva mientras Popete siga abierto.

### Textos

Todos los textos nuevos van en los dos idiomas (`ITextos` de la 1.5.0).

## Pruebas

- Tests unitarios: `SnipKeys` con Impr Pant (sola, con Shift → `Trigger`; con Alt, Ctrl o Win → `Pass`; tragar la repetición y la subida) y con el estado «contando» (Esc → cancela y se traga), y la pila de pestañas cerradas si se separa en lógica pura (orden, qué cierres entran, saltear las que ya no existen).
- Pruebas manuales nuevas en AGENTS (y revisar las que hablan de Esc y de la detección por portapapeles):
  - **«En pestañas»:** Win+Shift+S e Impr Pant abren la selección de Popete y el resultado en una pestaña, sin pasar por Recortes.
  - **Pausa y fallo del gancho:** con «Pausar atajos», los dos atajos son de Windows. Con el gancho fallado, también.
  - **Ajuste del portapapeles apagado:** copiar una imagen o usar Recortes no abre nada. Encendido, abre como hoy.
  - **Nueva captura:** desde la bandeja (clic y menú), el «+» y Ctrl+N; con retraso de 3 s, abrir un menú y capturarlo; la cuenta regresiva no sale en la imagen; Esc la cancela.
  - **Ventana del editor:** se oculta durante la selección y vuelve al cancelar.
  - **Esc en una pestaña** no la cierra. En el lugar, sí cierra la captura.
  - **Ctrl+Shift+T** reabre en orden inverso; desde el menú de la pestaña, también.

## Lo que queda al implementador

- Nombres de clases y ajustes, y en qué página de Ajustes va el del portapapeles.
- El aspecto exacto del «+» y de la cuenta regresiva, dentro del estilo de la barra de título y de Windows 11.
- Cómo esconder y restaurar la ventana del editor sin perder el foco ni el lugar.
- Documentar en AGENTS: la tabla de arquitectura, una nota «Capturar desde Popete», las pruebas nuevas y el backlog.
