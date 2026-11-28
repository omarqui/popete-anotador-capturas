# Capturar desde Popete: plan de implementación

> **Para agentes:** SUB-SKILL REQUERIDA: superpowers:executing-plans (o superpowers:subagent-driven-development). Los pasos usan casillas (`- [ ]`).

**Objetivo:** que capturar sea siempre cosa de Popete (Win+Shift+S, Impr Pant, la bandeja, el «+» y Ctrl+N, con o sin retraso), con el portapapeles detrás de un ajuste apagado, y resolver los issues #1 (Ctrl+Shift+T) y #2 (Esc no cierra la pestaña).

**Arquitectura:** un punto de entrada único, `NewCapture.Start`, envuelve a `ScreenSnip` (que deja de abrir siempre `InPlaceWindow` y recibe un callback con el resultado). `NewCapture` oculta y restaura la ventana del editor (un estado nuevo de `EditorShell`), maneja la cuenta regresiva (`CountdownWindow`) y decide el destino (en el lugar o en pestaña). El gancho de teclado queda instalado en los dos modos. `SnipKeys` suma Impr Pant, el estado «contando» y una bandera para dejar solo Esc. La pila de pestañas cerradas es lógica pura (`ClosedTabs`, con tests).

**Stack:** .NET 10, WPF + WinForms (solo `NotifyIcon`), xUnit.

**Diseño:** `docs/superpowers/specs/2026-11-28-capturar-desde-popete-design.md` (leerlo entero; este plan no repite el porqué).

## Restricciones globales

- `dotnet build src` sin advertencias y `dotnet test tests/Popete.Tests` en verde después de cada tarea. Si Popete está abierto, el .exe queda bloqueado: compilar con `-o` a una carpeta temporal y, antes de las pruebas reales, volver a compilar en `src\bin\Debug` (lo usa `marketing\tomas\Escena.ps1`).
- Todo texto de UI nuevo o cambiado va en `ITextos` (`src/Textos.cs`) y en `TextosEs.cs` y `TextosEn.cs`. En el lugar de uso siempre `T.Actual.X`, nunca guardado en `const`, `static readonly` ni campos.
- Comentarios y documentación en español. Un archivo por tipo.
- WinForms y System.Drawing siempre con el nombre completo, nunca con `using`. No importar `System.Windows.Shapes`.
- Colores de UI siempre por recurso (`SetResourceReference`, `{DynamicResource}`). Nada de `MessageBox`: se usa `ConfirmDialog`.
- Hilo único: todo en el dispatcher de WPF. La callback del gancho solo decide y publica (nota 53).
- Commits chicos en `main`, con el pie `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Sin push, tags ni publicación.

## Puntos a vigilar en la revisión

1. **Editor oculto con una pestaña nueva sin tocar:** mientras la ventana está oculta por una captura, el cierre automático (4 s) no la cierra. Al cancelar, vuelve con la pestaña intacta. Prueba: tarea 2, paso de prueba real.
2. **«Pausar atajos» con una cuenta regresiva:** el gancho temporal deja pasar Win+Shift+S e Impr Pant a Windows. Solo Esc cancela. Test: `Sin_atajos_solo_Esc_durante_la_cuenta` (tarea 1).
3. **Un atajo durante la cuenta:** la tecla ya se tragó, así que no puede quedar sin efecto. Corta la cuenta y empieza la selección ya. Durante la selección no hace nada. Prueba: tarea 5.
4. **Menús en la foto:** el menú de la bandeja y el del «+» (con fundido) no deben salir en la captura. Se espera `MenuFadeMs` = 250 ms después de que se cierran. Prueba: tareas 6 y 7, con capturas.
5. **Ctrl+Shift+T con una captura borrada o ya abierta:** se saltea en silencio, sin diálogo, y prueba la anterior. Test: `Saltea_las_que_no_se_pueden_abrir` (tarea 9).

---

### Tarea 1: `SnipKeys` con Impr Pant, «contando» y solo Esc

**Archivos:**
- Modificar: `src/SnipKeys.cs`
- Test: `tests/Popete.Tests/SnipKeysTests.cs`

**Interfaces:**
- Produce: `SnipKeys.Counting { get; set; }` (bool; Esc → `Cancel` igual que con `Selecting`) y `SnipKeys.Shortcuts { get; set; } = true` (con false, la S y Impr Pant pasan siempre y solo queda Esc).

- [ ] **Paso 1: tests que fallan** (constante `PrtSc = 0x2C`)
  - `Impr_Pant_sola_dispara_y_se_traga`: `Down(PrtSc)` → `Trigger`; `Down(PrtSc)` (repetida) → `Swallow`; `Up(PrtSc)` → `Swallow`.
  - `Shift_Impr_Pant_dispara`: `Down(LShift)`, `Down(PrtSc)` → `Trigger`.
  - `Alt_Ctrl_o_Win_con_Impr_Pant_pasan`: con `LAlt`, `LCtrl` o `LWin` apretada, `Down(PrtSc)` → `Pass` y `Up(PrtSc)` → `Pass`.
  - `Impr_Pant_que_subio_sin_verse_no_queda_tragada`: como `Una_S_que_subio_sin_que_el_hook_lo_viera_no_queda_tragada`, con `isDown` que deja de ver PrtSc. El segundo `Down(PrtSc)` es `Trigger`, no `Swallow`.
  - `Con_Popete_ocupado_Impr_Pant_le_llega_a_Windows`: `ready` false → `Pass`.
  - `Esc_cancela_durante_la_cuenta`: `Counting = true` → `Down(Esc)` = `Cancel`, `Up(Esc)` = `Swallow`. Con `Counting = false`, `Down(Esc)` = `Pass`.
  - `Sin_atajos_solo_Esc_durante_la_cuenta`: `Shortcuts = false, Counting = true`. Win+Shift+S → `Pass` en la S. `Down(PrtSc)` → `Pass`. `Down(Esc)` → `Cancel`.
- [ ] **Paso 2:** `dotnet test tests/Popete.Tests --filter SnipKeysTests` → fallan (no compilan).
- [ ] **Paso 3:** implementar en `SnipKeys.OnKey`.
  - Impr Pant (`VK_SNAPSHOT = 0x2C`) dispara sin modificadores o solo con Shift, nunca con Ctrl, Alt ni Win.
  - Generalizar el `_sSwallowed` de la S a un manejo común de la «tecla disparadora» (S o Impr Pant), con su repetición, su subida, la comprobación `_isDown` y el `RemoveWhere` de modificadores viejos.
  - Esc cancela con `Selecting || Counting`. Con `!Shortcuts`, ninguna de las dos teclas dispara.
  - Actualizar el comentario de cabecera.
- [ ] **Paso 4:** `dotnet test tests/Popete.Tests` → todo en verde.
- [ ] **Paso 5:** commit «SnipKeys: Impr Pant, estado contando y solo Esc (con tests)».

### Tarea 2: punto de entrada único, destino y editor oculto

**Archivos:**
- Crear: `src/NewCapture.cs`
- Modificar: `src/ScreenSnip.cs`, `src/InPlaceWindow.cs`, `src/EditorShell.cs`, `src/EditorView.AutoClose.cs`, `src/KeyboardHook.cs`, `src/CaptureHost.cs`

**Interfaces:**
- Produce:
  - `enum CaptureTarget { ByMode, Tab }`.
  - `static class NewCapture`:
    - `void Start(int delaySeconds = 0, CaptureTarget target = CaptureTarget.ByMode)`;
    - `void CancelFromKeyboard()` (Esc del gancho: cancela la cuenta o la selección, lo que haya);
    - `bool Busy` (cuenta o selección en curso);
    - `event Action<bool> CountingChanged`.
  - `ScreenSnip.Start(IntPtr previous, Action<BitmapSource, MonitorInfo, Int32Rect> done, Action cancelled)`. `done` corre antes de cerrar las ventanas de la selección, como hoy. `Cancel()` llama a `cancelled`.
  - `InPlaceWindow.Open(Session, MonitorInfo, Int32Rect, IntPtr previous, Action closed)`. `closed` corre en `Closed`, también al mudarse a pestaña.
  - `EditorShell`:
    - `static bool HideForCapture(out bool wasForeground)`: oculta la ventana si está visible y no minimizada, y devuelve si la ocultó;
    - `static void RestoreAfterCapture(bool activate)`: la muestra si sigue oculta por una captura;
    - `static bool HiddenForCapture`.

- [ ] **Paso 1: `EditorShell` oculto por captura.**
  - Campo `_hiddenForCapture`. `HideForCapture` pone `DWMWA_TRANSITIONS_FORCEDISABLED` (3) antes de `Hide()`, para que el fundido de Windows no salga en la foto.
  - `Open`, `Adopt` y `Reopen` hacen `Show()` cuando la ventana no está visible (no solo cuando `created`) y borran la marca.
  - `RestoreAfterCapture(activate)`: `Show()`, y `BringToFront()` solo si `activate`. Si no, `ShowActivated = false` durante ese `Show`: no debe tapar el programa donde se va a pegar.
- [ ] **Paso 2: cierre automático en pausa.** En el `Tick` de `EnableAutoClose`, si `!_owner.Window.IsVisible`, volver a arrancar el temporizador y salir. Una pestaña sin tocar no se cierra mientras la ventana está oculta.
- [ ] **Paso 3: `ScreenSnip` con destino.**
  - `Start` recibe `previous`, `done` y `cancelled`, y ya no hace `FinishCurrent` (lo hace `NewCapture`).
  - `Done` corta la imagen y llama a `done`; ya no crea la sesión ni abre `InPlaceWindow`.
  - Cabecera: «la selección propia de Popete (los dos modos)».
- [ ] **Paso 4: `NewCapture.Start` sin retraso** (el retraso, en la tarea 5).
  - Sale si `Busy` o `ComponentDispatcher.IsThreadModal`.
  - `InPlaceWindow.FinishCurrent()`.
  - `previous = GetForegroundWindow()`. Si es la ventana del editor, `IntPtr.Zero`: nunca el editor oculto.
  - `EditorShell.HideForCapture(out wasForeground)`, `DwmFlush()` y `ScreenSnip.Start(previous, Done, Cancelled)`.
  - `Done`:
    - `History.Create(img, ClipboardHelper.Signature(img))` y `CaptureHost.PruneHistory()`;
    - con destino `Tab`, o con `ModoTrabajo.Pestanas`: `CaptureHost.OpenEditor(session, autoClose: true)`, que muestra la ventana;
    - si no: `InPlaceWindow.Open(..., closed: () => EditorShell.RestoreAfterCapture(activate: false))`.
  - `Cancelled`: `EditorShell.RestoreAfterCapture(activate: wasForeground)`.
- [ ] **Paso 5: gancho y Esc.**
  - `KeyboardHook` suma el setter `Counting`.
  - `CaptureHost` crea el gancho con `NewCapture.Start` y `NewCapture.CancelFromKeyboard` (antes, `ScreenSnip.Start` y `ScreenSnip.Cancel`).
  - Hoy `SelectingChanged` y su manejador quedan igual; `CountingChanged` se conecta en la tarea 5.
- [ ] **Paso 6:** `dotnet build src` sin advertencias y `dotnet test tests/Popete.Tests`.
- [ ] **Paso 7: prueba real** (en el modo «En el lugar», como hoy). Con la ventana del editor abierta y una pestaña nueva sin tocar, Win+Shift+S:
  - el editor desaparece;
  - la foto no lo muestra;
  - Esc → vuelve, con la pestaña;
  - 6 s de selección no la cierran.

  Win+Shift+S de nuevo y elegir un recuadro: captura en el lugar. Clic afuera: el editor vuelve sin tapar el programa del clic.
- [ ] **Paso 8:** commit «Captura: punto de entrada único (NewCapture), destino de ScreenSnip y editor oculto durante la selección».

### Tarea 3: gancho en los dos modos y «Pausar atajos»

**Archivos:** modificar `src/CaptureHost.cs`, `src/KeyboardHook.cs` (comentarios y nombre del hilo), `src/AppSettings.cs` (comentario de `ModoTrabajo`), `src/Textos.cs`, `src/TextosEs.cs`, `src/TextosEn.cs`.

**Interfaces:**
- `UpdateSnipHook`:
  - el gancho se quiere con `!_paused || NewCapture.Counting` (el segundo término llega en la tarea 5; acá solo `!_paused`), sin mirar `ModoTrabajo`;
  - al instalar, `hook.Shortcuts = !_paused`.

- [ ] **Paso 1:** quitar la condición de `ModoTrabajo` en `UpdateSnipHook` y renombrar los comentarios («Win+Shift+S e Impr Pant»).
- [ ] **Paso 2: textos** (es y en):
  - `BandejaPausar`: «Pausar atajos» / «Pause shortcuts».
  - `BandejaReanudar`: «Reanudar atajos» / «Resume shortcuts».
  - `BandejaEnPausa`: « (atajos en pausa)» / « (shortcuts paused)».
  - `BandejaSnipFallo` y `AjustesModoFallo`: «No se pudo tomar Win+Shift+S ni Impr Pant: siguen siendo de Windows. Para abrir esas capturas en Popete, enciende Ajustes › General › Abrir también las capturas de otras herramientas.» y su versión en inglés.
  - `AjustesModoNota`: «Win+Shift+S e Impr Pant abren la selección de Popete. En el lugar: la captura se anota donde estaba, sobre la pantalla. En pestañas: se abre en el editor.» y su versión en inglés.
- [ ] **Paso 3:** build y tests.
- [ ] **Paso 4: prueba real, antes de seguir** (riesgo señalado en la revisión):
  - con «En pestañas», Impr Pant y Win+Shift+S abren la selección de Popete, **no** Recortes (ni con el ajuste de Windows «Usar Impr Pant para abrir la herramienta Recortes»), y el resultado se abre en una pestaña;
  - Alt+Impr Pant y Win+Impr Pant siguen siendo de Windows;
  - con «Pausar atajos», los dos son de Windows.

  Si tragar `VK_SNAPSHOT` no alcanza para que Windows no abra Recortes, parar y preguntar al usuario.
- [ ] **Paso 5:** commit «Gancho en los dos modos: Impr Pant y Win+Shift+S siempre de Popete; Pausar atajos».

### Tarea 4: ajuste «Abrir también las capturas de otras herramientas»

**Archivos:** modificar `src/AppSettings.cs`, `src/CaptureHost.cs`, `src/SettingsWindow.cs`, los tres de textos y `tests/Popete.Tests/AppSettingsTests.cs`.

**Interfaces:**
- Produce `AppSettings.CapturasDeOtras` (bool, `false` de fábrica).
- `CaptureHost.UpdateClipboardListener()`: corre en `Start` y en `AppSettings.Changed`. Llama a `AddClipboardFormatListener` o `RemoveClipboardFormatListener` según el ajuste y lleva la cuenta en `_listening`.

- [ ] **Paso 1: tests que fallan.**
  - `Sin_CapturasDeOtras_en_el_archivo_es_false`: `Read("{}")` y `Read("{\"ModoDeTrabajo\":\"Pestanas\"}")` → `false`.
  - `CapturasDeOtras_guardado_se_lee`: `{"CapturasDeOtras":true}` → `true`.
- [ ] **Paso 2:** implementar el ajuste.
  - El listener se registra solo con el ajuste encendido y se quita al apagarlo.
  - `WndProc` sigue ignorando `WM_CLIPBOARDUPDATE` en pausa.
  - `Dispose` quita el listener solo si está.
- [ ] **Paso 3: Ajustes › General**, debajo de «Modo de trabajo».
  - `Choice(t.AjustesCapturasDeOtras, Sí/No, s.CapturasDeOtras, ..., t.AjustesCapturasDeOtrasNota)`.
  - Texto: «Abrir también las capturas de otras herramientas» / «Also open captures from other tools».
  - Nota: «Recortes, Impr Pant con otras apps, ShareX… y las capturas hechas con una ventana de administrador al frente: Popete las toma del portapapeles.» y su versión en inglés.
- [ ] **Paso 4:** build y tests.
- [ ] **Paso 5: prueba real.**
  - Apagado: copiar una imagen o capturar con Recortes (pausa + Win+Shift+S) no abre nada.
  - Encendido en caliente: abre como antes.
  - «Abrir imagen del portapapeles» funciona en los dos casos.
- [ ] **Paso 6:** commit «Ajuste Abrir también las capturas de otras herramientas (apagado de fábrica)».

### Tarea 5: cuenta regresiva

**Archivos:** crear `src/CountdownWindow.cs`; modificar `src/NewCapture.cs`, `src/CaptureHost.cs`, `src/KeyboardHook.cs` y los tres de textos.

**Interfaces:**
- `sealed class CountdownWindow : Window`: `CountdownWindow(int seconds, Action finished)`, `void Cancel()` (cierra sin llamar a `finished`).
- `NewCapture.Counting` (bool) y `CountingChanged`.

- [ ] **Paso 1: `CountdownWindow`.**
  - Sin marco y `Topmost`, `ShowInTaskbar = false`, `ShowActivated = false`, con `WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW` en `SourceInitialized` y `DWMWA_TRANSITIONS_FORCEDISABLED`.
  - Abajo a la derecha del `Work` del monitor del ratón (`Monitors.At` + `Monitors.Cursor`), con 24 DIP de margen.
  - Fondo `Superficie` y borde `Borde`, por recurso, con esquinas redondeadas.
  - El número grande que baja (3, 2, 1) con `DispatcherTimer` de 1 s y debajo `T.Actual.CuentaEscCancela` («Esc para cancelar» / «Esc to cancel»).
  - Al llegar a 0: `Close()`, después `DwmFlush()` dos veces, y recién entonces `finished`.
- [ ] **Paso 2: `NewCapture.Start(delay > 0)`.**
  - `FinishCurrent` y ocultar el editor **al empezar la cuenta**, para que se pueda ir a abrir el menú.
  - `Counting = true` (dispara `CountingChanged`) y abrir la cuenta.
  - Al terminar: `Counting = false`, `previous = GetForegroundWindow()` (la del menú que se quiere capturar) y `ScreenSnip.Start`.
  - `CancelFromKeyboard` con la cuenta abierta: la cierra, `Counting = false` y restaura el editor como en `Cancelled`.
  - `Start` durante la cuenta (un atajo, que ya se tragó): corta la cuenta y empieza la selección ya. Durante la selección no hace nada.
- [ ] **Paso 3: gancho con la cuenta.**
  - `CaptureHost` se suscribe a `NewCapture.CountingChanged`: pasa `Counting` al gancho y llama a `UpdateSnipHook`, que lo quiere con `!_paused || NewCapture.Counting` y `Shortcuts = !_paused`.
  - En pausa, el gancho se instala para la cuenta y se quita al terminar.
- [ ] **Paso 4:** build y tests.
- [ ] **Paso 5: prueba real** con un `NewCapture.Start(3)` provisorio (desde la bandeja, en la tarea 6).
  - La ventanita aparece sin robar el foco.
  - Abrir el menú Inicio o un menú contextual: sigue abierto y sale en la selección, y la ventanita **no** sale en la foto.
  - Esc cancela sin cerrar el menú.
  - Win+Shift+S durante la cuenta empieza ya.
  - En pausa, Esc cancela e Impr Pant es de Windows.
- [ ] **Paso 6:** commit «Cuenta regresiva para capturar con retraso (Esc la cancela desde el gancho)».

### Tarea 6: bandeja

**Archivos:** modificar `src/CaptureHost.cs` y los tres de textos.

**Interfaces:**
- `NewCapture.StartAfterMenu(int delaySeconds = 0)`: espera `MenuFadeMs = 250` con un `DispatcherTimer` de una vez y llama a `Start`. Lo usan la bandeja y el menú del «+».

- [ ] **Paso 1: menú de la bandeja.**
  - Arriba de todo:
    - «Nueva captura» (`BandejaNuevaCaptura`, en negrita: `Font = new System.Drawing.Font(menu.Font, System.Drawing.FontStyle.Bold)`) → `StartAfterMenu()`;
    - «Nueva captura con retraso» (`BandejaConRetraso`) con un submenú de 3, 5 y 10 s (`RetrasoSegundos(n)`: «En 3 segundos» / «In 3 seconds») → `StartAfterMenu(n)`;
    - «Abrir Popete» (`BandejaAbrirPopete`), que hace lo del clic de hoy (`EditorShell.Reopen`, si no la última captura, si no el historial; sacarlo a un método `OpenPopete`);
    - un separador. Después, lo de siempre.
  - El submenú toma los colores del tema en `ApplyTrayTheme`.
  - Los textos se rehacen en `ApplyTrayTexts`.
  - `UpdateChecker` sigue insertando en 0: «Actualizar Popete» queda arriba de «Nueva captura» cuando hay una versión, y está bien así.
- [ ] **Paso 2: clic izquierdo en el ícono** → `StartAfterMenu()` (el desplegable de íconos ocultos también tiene que irse).
- [ ] **Paso 3:** build y tests.
- [ ] **Paso 4: prueba real con capturas.**
  - Clic en el ícono → selección, sin el menú ni el desplegable en la foto.
  - «Nueva captura» desde el menú → el menú no sale en la foto.
  - «Con retraso › 3 s» → cuenta.
  - «Abrir Popete» abre el editor.
  - Tema claro y oscuro, español e inglés.
- [ ] **Paso 5:** commit «Bandeja: clic = nueva captura, Nueva captura con retraso y Abrir Popete».

### Tarea 7: «+» y Ctrl+N en el editor

**Archivos:** modificar `src/EditorShell.Tabs.cs`, `src/EditorShell.TitleBar.cs` (si el botón sale de `CaptionButton`), `src/EditorShell.cs` y los tres de textos.

- [ ] **Paso 1: botón «+».**
  - Va en una fila horizontal con `_stripScroll`, inmediatamente a su derecha.
  - Glifo `` (Add, Segoe Fluent Icons) y `EstiloBotonVentana`; alto `TabHeight`, ancho 36 y `VerticalAlignment.Bottom`, como las cabeceras.
  - Lleva `IsHitTestVisibleInChrome`.
  - Tooltip `PestanasNuevaCapturaTip`: «Nueva captura (Ctrl+N)\nClic derecho: con retraso» / «New capture (Ctrl+N)\nRight-click: with delay».
  - Clic → `NewCapture.Start(0, CaptureTarget.Tab)`.
  - Clic derecho → `ContextMenu` con «Nueva captura» y los tres retrasos, con `NewCapture.StartAfterMenu(n)` y destino `Tab`. `StartAfterMenu` suma el parámetro `target`.
  - `LayoutTabs` resta el ancho del «+» además de `DragSpace`. El espacio libre para arrastrar queda a la derecha del «+».
- [ ] **Paso 2:** Ctrl+N en `OnShellKeyDown` → `NewCapture.Start(0, CaptureTarget.Tab)`, antes del `if (_selected == null) return;`.
- [ ] **Paso 3:** build y tests.
- [ ] **Paso 4: prueba real con capturas.**
  - El «+» se ve bien en tema claro y oscuro, con 1 y con 15 pestañas, y maximizada.
  - Clic → el editor se va, la foto no lo muestra, el resultado abre en una pestaña nueva (también con el modo «En el lugar»), con la ventana al frente y activa (si no, el cierre automático se la lleva).
  - Ctrl+N igual. Esc durante la selección → vuelve el editor activo.
  - El menú del clic derecho no sale en la foto.
- [ ] **Paso 5:** commit «Editor: botón + junto a las pestañas y Ctrl+N para una nueva captura».

### Tarea 8: issue #2, Esc no cierra la pestaña

**Archivos:** modificar `src/EditorView.cs`, `src/EditorView.AutoClose.cs`, `src/EditorShell.cs` y `src/EditorShell.Tabs.cs`.

**Interfaces:**
- Produce `EditorView.IsFreshCapture` (bool): `_autoCloseTimer != null && !_touched`.
- Produce `EditorShell.CloseTabByUser(Tab tab)`: con `tab.View?.IsFreshCapture == true`, `Dismiss(tab.View)`; si no, `CloseTab(tab)`.

- [ ] **Paso 1:** en `EditorView.OnKeyDown`, `Key.Escape`: después de cancelar el recorte o quitar la selección, `else if (_owner.InPlace) Dismiss();`. En una pestaña, nada más.
- [ ] **Paso 2:** la × de la pestaña y Ctrl+W llaman a `CloseTabByUser`. El clic central y el menú siguen con `CloseTab`.
- [ ] **Paso 3:** actualizar los comentarios de `EditorShell` (cabecera y `Dismiss`), `EditorView.Dismiss`, `IEditorHost.Dismiss` y `EditorView.cs:6`: Esc solo sale de la captura en el lugar.
- [ ] **Paso 4:** build y tests.
- [ ] **Paso 5: prueba real.**
  - Esc en una pestaña sin selección: no pasa nada.
  - Captura nueva sin tocar + Ctrl+W: se cierra la ventana y vuelve el programa de antes.
  - Captura tocada + Ctrl+W: solo la pestaña.
  - En el lugar, Esc cierra sin copiar.
- [ ] **Paso 6:** commit «Esc no cierra la pestaña; Ctrl+W y la × descartan una captura nueva sin tocar», con «Closes #2» en el cuerpo.

### Tarea 9: issue #1, reabrir pestañas cerradas

**Archivos:** crear `src/ClosedTabs.cs` y `tests/Popete.Tests/ClosedTabsTests.cs`; modificar `src/EditorShell.cs`, `src/EditorShell.Tabs.cs` y los tres de textos.

**Interfaces:**
- `sealed class ClosedTabs`:
  - `void Push(string id)`;
  - `bool Any`;
  - `string Pop(Func<string, bool> usable)`: saca de arriba hasta encontrar una usable, descarta las que no lo son y devuelve null si se vacía.
- `EditorShell`:
  - `static readonly ClosedTabs Closed`, estática para que sobreviva al cierre de la ventana;
  - `void ReopenClosed()`: `usable = id` está en `History.List()` (con su `original.png`) y no está abierta; luego `Open(session)`.

- [ ] **Paso 1: tests que fallan.**
  - `Reabre_en_orden_inverso`: `Push("a")` y `Push("b")` → `Pop` da «b» y después «a», y `Any` queda en false.
  - `Saltea_las_que_no_se_pueden_abrir`: `Push("a")`, `Push("borrada")` y `Push("abierta")`, con `usable` false para «borrada» y «abierta» → «a». Las salteadas no vuelven.
  - `Vacia_da_null`: `Pop` → null.
- [ ] **Paso 2:** implementar `ClosedTabs`. Tests en verde.
- [ ] **Paso 3: apilar en los llamadores.**
  - Entran:
    - `CloseTabByUser` (la × y Ctrl+W);
    - el clic central;
    - el menú «Cerrar»;
    - `CloseOthers`, cada una en el orden en que se cierra;
    - `CloseAll`, todas en el orden de la tira, antes de `Close()`;
    - `Dismiss`.
  - No entran: `Replace`, `DeleteTab` (ni lo que pase por `CloseTab` desde ahí), la × de la ventana ni `CloseWindow`.
- [ ] **Paso 4: atajo y menú.**
  - Ctrl+Shift+T en `OnShellKeyDown` → `ReopenClosed()`.
  - En `FillTabMenu`, después de «Cerrar todas»: «Reabrir pestaña cerrada» (`PestanasReabrirCerrada`: «Reabrir pestaña cerrada» / «Reopen closed tab»), con `InputGestureText = "Ctrl+Shift+T"` y apagado sin `Closed.Any`.
- [ ] **Paso 5:** build y tests.
- [ ] **Paso 6: prueba real.**
  - Cerrar A, B y C → Ctrl+Shift+T tres veces reabre C, B y A.
  - Desde el menú, igual.
  - Una borrada del historial se saltea.
  - «Cerrar todas», abrir otra captura y Ctrl+Shift+T reabre las de antes.
- [ ] **Paso 7:** commit «Ctrl+Shift+T y el menú de la pestaña reabren las pestañas cerradas», con «Closes #1» en el cuerpo.

### Tarea 10: barrido, documentación y novedades

**Archivos:** `AGENTS.md`, `novedades.txt`, `novedades-en.txt`, comentarios en `src/`.

- [ ] **Paso 1: barrido.**
  - Correr `grep -rn "Esc\|portapapeles\|Recortes\|Win+Shift+S" src/*.cs` y corregir los comentarios y textos que quedaron falsos.
  - Revisar en especial: `CaptureHost` (cabecera), `ScreenSnip`, `KeyboardHook`, `ModoTrabajo`, `EditorShell` y la intro (`IntroModo*`).
- [ ] **Paso 2: AGENTS.md.**
  - Tabla de arquitectura: filas nuevas de `NewCapture`, `CountdownWindow` y `ClosedTabs`, y cambios en `CaptureHost`, `ScreenSnip`, `SnipKeys`, `KeyboardHook`, `InPlaceWindow`, `EditorShell`, `EditorShell.Tabs`, `AppSettings` y `SettingsWindow`.
  - Nota 57 «Capturar desde Popete»: el porqué, el ajuste apagado para todos, el editor oculto, la cuenta con el gancho y la pila de cerradas.
  - Revisar las notas 4, 41, 47, 48, 50 y 53, y las pruebas 2, 4, 5, 8, 13, 18, 20, 21, 22, 25 y 26 (Esc y portapapeles).
  - Pruebas nuevas 33–38: las del diseño.
  - Estado actual y backlog.
- [ ] **Paso 3: novedades.** Escribir `novedades.txt` y `novedades-en.txt` de la versión siguiente: primera línea con la versión y menos de 1500 caracteres. **Mostrárselas al usuario antes de commitear.**
- [ ] **Paso 4:** commit «AGENTS y novedades: Capturar desde Popete».

### Tarea 11: pruebas de verdad y revisión final

- [ ] **Paso 1:** avisar con AskUserQuestion antes de tomar el ratón y el teclado. `Cerrar-Popete` cierra la instancia del usuario. Se usa `POPETE_DATOS` propio.
- [ ] **Paso 2:** automatizar con `marketing/tomas/Entrada.ps1` y `Escena.ps1` las pruebas nuevas 33–38. Revisar las capturas:
  - ni la cuenta, ni el editor, ni un menú en la imagen;
  - el «+» en tema claro y oscuro.
- [ ] **Paso 3:** revisión de toda la rama con un revisor nuevo (superpowers:requesting-code-review) y corrección de lo que encuentre.
- [ ] **Paso 4:** preguntar al usuario si publicar (skill publicar-store) y si hacer push para cerrar los issues: los commits de las tareas 8 y 9 llevan «Closes #2» y «Closes #1».
