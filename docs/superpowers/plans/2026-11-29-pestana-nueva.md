# Pestaña nueva: plan de implementación

> **Para agentes:** SUB-SKILL REQUERIDA: superpowers:executing-plans (o superpowers:subagent-driven-development). Los pasos usan casillas (`- [ ]`).

**Objetivo:** el «+» y Ctrl+N abren una pestaña vacía con un lienzo desde el que se toma una captura, se abre un archivo, se pega del portapapeles o se suelta una imagen. Ctrl+V, Ctrl+O y arrastrar funcionan también desde una captura y abren la imagen al lado.

**Arquitectura:**
- `Tab` puede no tener `Session`: es la pestaña nueva, con una `NewTabView` en lugar de un `EditorView`.
- Un solo camino para las imágenes que llegan, `EditorShell.OpenIncoming`, que decide con `IncomingImages.Plan` (lógica pura, con tests) si cada imagen ocupa la pestaña de origen, va al lado o elige la que ya la tiene.
- La captura pedida desde el lienzo llega con `CaptureTarget.NewTab` y ocupa la pestaña.

**Stack:** .NET 10, WPF, xUnit.

**Diseño:** `docs/superpowers/specs/2026-11-29-pestana-nueva-design.md` (leerlo entero).

## Restricciones globales

- `dotnet build src --artifacts-path <scratch>` sin advertencias, `dotnet test tests/Popete.Tests --artifacts-path <scratch>` en verde y `node tools/textos-ui.mjs` → 0 en cada tarea. El `src\bin\Debug` está bloqueado por el Popete del usuario.
- Textos de UI nuevos en `ITextos` + `TextosEs` + `TextosEn` (`T.Actual.X`, nunca en `const` ni `static readonly`). Comentarios y documentación en español.
- WinForms y System.Drawing con el nombre completo. Colores por recurso. Nada de `MessageBox`. Hilo único.
- La pestaña nueva nunca entra al historial, a Alt+`, a los recientes, a `ventana.json` ni a la pila de Ctrl+Shift+T.
- Ctrl+V con el foco en un `TextBox` (idea, texto en edición) pega texto, como siempre.
- Commits chicos en `main` con `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Sin push.

## Puntos a vigilar en la revisión

1. **Ctrl+V en el campo de una idea o en un texto en edición** pega el texto, no abre una imagen. Prueba: tarea 3, prueba real.
2. **Captura que llega con la pestaña nueva abierta y Ctrl+C:** la ventana se cierra (la pestaña nueva no cuenta como `Engaged`). Prueba: tarea 2, prueba real.
3. **Imagen que ya está abierta en otra pestaña:** se elige esa y el lienzo sigue libre. Test: `Ya_abierta_se_elige_y_el_lienzo_sigue_libre` (tarea 1).
4. **Cerrar la ventana con la pestaña nueva elegida:** al reabrirla no aparece una pestaña rota ni vacía, y la elegida es la de origen. Prueba: tarea 2, prueba real.
5. **Abrir un archivo que no es una imagen válida, o un portapapeles con datos dañados:** aviso, sin excepción (nota 33). Prueba: tarea 3, `History.LoadImage` en `try` como `ImagesFrom`.

---

### Task 1: Regla de destino de las imágenes que llegan

**Archivos:**
- Crear: `src/IncomingImages.cs`
- Test: `tests/Popete.Tests/IncomingImagesTests.cs`

**Interfaces:**
- Produce:
  - `enum IncomingOrigin { None, NewTab, EmptyCapture, AnnotatedCapture }`;
  - `enum IncomingAction { FillOrigin, InsertAfter, SelectExisting }`;
  - `static IncomingAction[] IncomingImages.Plan(IncomingOrigin origin, bool[] alreadyOpen)`. `alreadyOpen[i]`: la imagen i ya está abierta en otra pestaña. La primera que no está abierta ocupa el origen si es `NewTab` o `EmptyCapture`; las demás van `InsertAfter`. Con `None`, `InsertAfter` significa «al final».

- [ ] **Paso 1: tests que fallan.**
  - `Lienzo_una_imagen_lo_ocupa`: `Plan(NewTab, [false])` → `[FillOrigin]`.
  - `Lienzo_varias_la_primera_lo_ocupa`: `Plan(NewTab, [false,false,false])` → `[FillOrigin, InsertAfter, InsertAfter]`.
  - `Captura_vacia_igual_que_el_lienzo`: `Plan(EmptyCapture, [false,false])` → `[FillOrigin, InsertAfter]`.
  - `Con_anotaciones_todas_al_lado`: `Plan(AnnotatedCapture, [false,false])` → `[InsertAfter, InsertAfter]`.
  - `Ya_abierta_se_elige_y_el_lienzo_sigue_libre`: `Plan(NewTab, [true,false])` → `[SelectExisting, FillOrigin]`.
  - `Sin_origen_todas_al_final`: `Plan(None, [false])` → `[InsertAfter]`.
- [ ] **Paso 2:** `dotnet test ... --filter IncomingImagesTests` → no compila.
- [ ] **Paso 3:** implementar `IncomingImages.Plan`.
- [ ] **Paso 4:** suite en verde.
- [ ] **Paso 5:** commit «IncomingImages: adónde va cada imagen que llega (con tests)».

### Task 2: La pestaña nueva en EditorShell

**Archivos:**
- Crear: `src/NewTabView.cs` (en esta tarea, el esqueleto: el lienzo con «Arrastra una imagen aquí»; los botones van en la tarea 4).
- Modificar: `src/EditorShell.cs`, `src/EditorShell.Tabs.cs` y los tres de textos.

**Interfaces:**
- Produce:
  - `Tab.IsNew` (`Session == null`) y `Tab.NewView` (`NewTabView`);
  - `EditorShell.OpenNewTab()`: si ya hay una, la elige; si no, la agrega al final, elegida y `Engaged`, con `ReturnTo` = la elegida antes;
  - `NewTabView(EditorShell shell)` (`UserControl`), con `void ShowMessage(string text)`.

- [ ] **Paso 1: guardas en `EditorShell` para `Session == null`.**
  - `SaveState` la saltea. `Activa`, si está elegida: el id de su `ReturnTo` o null.
  - `Find`, `Keeps` y `UpdateTitle` la ignoran. Con ella elegida, el título es `AppInfo.Name` + « — » + «Nueva»: `T.Actual.PestanaNuevaTitulo`.
  - `Select`: para una pestaña nueva, crea y monta la `NewTabView` en vez de un `EditorView`. Pasa el estilo de herramienta solo entre editores.
  - `Dismiss`: la pestaña nueva no cuenta como `Engaged` para decidir si se cierra la ventana.
  - `CloseTabByUser`, `CloseTabRemembered` y `CloseAll` no la apilan en `Reopenable`.
  - `CloseOthers` y la de la derecha funcionan con ella.
- [ ] **Paso 2: cabecera y menú** (`EditorShell.Tabs.cs`).
  - `BuildHeader`: si `IsNew`, un ícono (`Icons.Plus`, nuevo en `Ui.cs`: «M12 5 V19 M5 12 H19») en lugar de la miniatura, el texto `T.Actual.PestanaNuevaTitulo` y sin tooltip.
  - `RefreshHeaders` y `LoadThumb` la saltean.
  - `FillTabMenu`: con `IsNew`, solo «Cerrar» y «Reabrir pestaña cerrada».
- [ ] **Paso 3: el «+» y Ctrl+N** llaman a `OpenNewTab()`. Se quita el `ContextMenu` del «+». El tooltip pasa a `T.Actual.PestanasNuevaPestanaTip`: «Nueva pestaña (Ctrl+N)» / «New tab (Ctrl+N)». Se elimina `PestanasNuevaCapturaTip`.
- [ ] **Paso 4: `NewTabView` esqueleto.** Fondo `Lienzo`; zona centrada con borde punteado (`Borde`) y el texto `T.Actual.NuevaArrastra` («Arrastra una imagen aquí» / «Drop an image here»); `Focusable = true` y toma el foco al elegirse.
- [ ] **Paso 5:** build sin advertencias, tests y `textos-ui` en 0.
- [ ] **Paso 6: prueba real.**
  - «+» y Ctrl+N abren una sola pestaña nueva al final.
  - × y Ctrl+W la cierran y vuelven a la de origen; Ctrl+Shift+T no la reabre.
  - Con la pestaña nueva elegida, cerrar la ventana y «Abrir Popete»: vuelve sin la pestaña nueva y con la de origen elegida.
  - Pestaña nueva abierta + captura nueva por Win+Shift+S (modo pestañas) + Ctrl+C: se cierra la ventana.
- [ ] **Paso 7:** commit «Pestaña nueva: el + y Ctrl+N abren un lienzo vacío».

### Task 3: Abrir, pegar y soltar por un solo camino

**Archivos:** modificar `src/EditorShell.cs`, `src/CaptureHost.cs`, `src/EditorView.Drop.cs`, `src/NewTabView.cs`, `src/EditorView.cs` (aviso público) y los tres de textos.

**Interfaces:**
- Consume: `IncomingImages.Plan` (tarea 1), `Tab.IsNew` y `NewTabView.ShowMessage` (tarea 2).
- Produce:
  - `int EditorShell.OpenIncoming(IReadOnlyList<BitmapSource> images, Tab origin)`. Devuelve cuántas abrió. Para cada imagen: `Signature`, `FindBySignature ?? Create`, y aplica el plan:
    - `FillOrigin` en una pestaña nueva: agrega la pestaña en su índice, la elige y saca la nueva sin apilarla;
    - `FillOrigin` en una captura vacía: `Replace`;
    - `InsertAfter`: `AddTab` en origen + 1 + insertadas;
    - `SelectExisting`: `Select(byUser: true)`.

    Al final, `PruneHistory` y `SaveState`.
  - `public static List<BitmapSource> CaptureHost.ImagesFrom(IDataObject data)` (hoy privado).
  - `CaptureHost.OpenDropped(IDataObject data, EditorView target)` pasa por `EditorShell.OpenIncoming` cuando hay ventana (origen: la pestaña de `target`, o ninguna). `HistoryWindow` sigue llamándolo igual.
  - `EditorShell.PasteImage()` y `EditorShell.OpenImageFiles()` (Ctrl+V, Ctrl+O, los botones de la tarea 4).
  - `EditorView.ShowStatus(string text)`.

- [ ] **Paso 1: `OpenIncoming`** y `OpenDropped` encima de él. El origen sale de la pestaña elegida: `IsNew` → `NewTab`; `View.IsEmpty` → `EmptyCapture`; si no, `AnnotatedCapture`.
- [ ] **Paso 2: Ctrl+V** en `OnShellKeyDown`, salvo con `Keyboard.FocusedElement is TextBox`.
  - `ImagesFrom(Clipboard.GetDataObject())`, dentro de `try`: el portapapeles es de otros (nota 33).
  - Sin imágenes: `T.Actual.BandejaSinImagen` con `NewTabView.ShowMessage` o `EditorView.ShowStatus`.
  - Se marca manejado, así el `InkCanvas` no pega.
- [ ] **Paso 3: Ctrl+O.**
  - `Microsoft.Win32.OpenFileDialog` con dueña la ventana, `Multiselect`.
  - Filtro `T.Actual.NuevaFiltroImagenes` («Imágenes» / «Images») + las extensiones de `ImageExtensions` (hacerlo `public static`).
  - Carpeta inicial: la última de la sesión (estática) o Imágenes.
  - Cada archivo con `History.LoadImage` en `try`; si no abre ninguno: `T.Actual.EditorNoSePudoAbrirImagen`.
- [ ] **Paso 4: soltar sobre la pestaña nueva.** `NewTabView` acepta `CaptureHost.HasImages` y llama a `OpenDropped`. Mientras se arrastra encima, resalta la zona con `Acento`.
- [ ] **Paso 5:** build, tests y `textos-ui`.
- [ ] **Paso 6: prueba real.**
  - Con la pestaña nueva: Ctrl+O con dos PNG → el primero la ocupa y el segundo va a su derecha.
  - Ctrl+V con una imagen copiada → ocupa; sin imagen → aviso.
  - En una captura con un trazo, Ctrl+V → pestaña nueva pegada a su derecha.
  - En el campo de una idea, Ctrl+V pega texto.
  - Arrastrar un PNG desde el Explorador a la pestaña nueva → la ocupa.
- [ ] **Paso 7:** commit «Abrir (Ctrl+O), pegar (Ctrl+V) y soltar imágenes en la pestaña nueva o al lado».

### Task 4: Los botones del lienzo y la captura que lo ocupa

**Archivos:** modificar `src/NewTabView.cs`, `src/NewCapture.cs`, `src/EditorShell.cs` y los tres de textos.

**Interfaces:**
- Consume: `EditorShell.PasteImage()` y `EditorShell.OpenImageFiles()` (tarea 3).
- Produce:
  - `CaptureTarget.NewTab`: en `NewCapture.Done`, `EditorShell.FillNewTab(session)` (`OpenIncoming` con esa captura y `autoClose: true`), o `OpenEditor` en pestaña si la pestaña nueva ya no está.

- [ ] **Paso 1: botones** (`Ui.Btn` con íconos de trazo).
  - «Tomar captura» (`NuevaTomarCaptura`), con un «▾» que despliega `RetrasoSegundos(3/5/10)` (`CaptureHost.CaptureDelays`, `NewCapture.StartAfterMenu(n, CaptureTarget.NewTab)`); el clic, `NewCapture.Start(0, CaptureTarget.NewTab)`.
  - «Abrir…» con el atajo Ctrl+O (`NuevaAbrir`).
  - «Pegar del portapapeles» con el atajo Ctrl+V (`NuevaPegar`).
  - Un ícono nuevo `Icons.Capture` (recuadro con esquinas) en la grilla 24×24.
  - Debajo, la línea de avisos de `ShowMessage`.
- [ ] **Paso 2: `CaptureTarget.NewTab`.**
  - Al cancelar, el editor vuelve con la pestaña nueva elegida.
  - La captura ocupa la pestaña nueva, en su lugar, y lleva cierre automático.
- [ ] **Paso 3:** build, tests y `textos-ui`.
- [ ] **Paso 4: prueba real con capturas.**
  - El lienzo en tema claro y oscuro, en español e inglés.
  - «Tomar captura» → la ocupa; Esc → vuelve el lienzo.
  - «▾ › En 3 segundos» → la cuenta, y la captura ocupa el lienzo.
  - Los botones Abrir y Pegar.
- [ ] **Paso 5:** commit «Pestaña nueva: Tomar captura, Abrir y Pegar; la captura ocupa el lienzo».

### Task 5: Documentación, novedades y revisión

- [ ] **Paso 1: AGENTS.md.**
  - Filas `NewTabView` e `IncomingImages`, y cambios en `EditorShell`, `EditorShell.Tabs`, `CaptureHost`, `NewCapture` y `ForegroundTarget` (la fila de la revisión anterior que falta).
  - Nota 60 «Pestaña nueva».
  - Notas 41 y 59 y prueba 36 (el «+» ya no captura).
  - Pruebas 41 y siguientes.
  - Arreglar la prueba 18 («clic en la bandeja» → «Abrir Popete») y el backlog (pila de cerradas sin guardar, collage).
- [ ] **Paso 2: novedades de la 1.5.0** (decisión del usuario: todo junto en la 1.5.0), `novedades.txt` y `novedades-en.txt`, menos de 1500 caracteres. **Mostrárselas al usuario antes de commitear.**
- [ ] **Paso 3:** revisión final de la rama con un revisor nuevo; corregir lo importante.
- [ ] **Paso 4:** preguntar por la publicación (skill publicar-store) y el push (los commits de los issues llevan «Closes #1» y «Closes #2»).
