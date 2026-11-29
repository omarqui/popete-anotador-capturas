# Popete 1.5.0: interfaz en inglés e intro del primer uso. Plan de implementación

> **Para agentes:** SUB-SKILL OBLIGATORIA: superpowers:subagent-driven-development (recomendada) o superpowers:executing-plans, tarea por tarea. Los pasos usan casillas (`- [ ]`).

**Objetivo:** que toda la interfaz de Popete salga en español o en inglés (de fábrica, el idioma de la interfaz de Windows), con un ajuste para elegirlo y una intro del primer uso que configura lo básico y enseña Win+Shift+S.

**Arquitectura:** una tabla de textos en C#. `ITextos` tiene un miembro por texto, y `TextosEs`/`TextosEn` la implementan, así que si a un idioma le falta un texto no compila. `T.Actual` es la tabla en uso: se fija en `Main` y cambia en caliente solo para ventanas nuevas, la bandeja y la intro. La lógica que decide cosas (idioma inicial, encabezado efectivo, novedades, intro) es pura y tiene tests. Las ventanas leen `T.Actual` al construirse.

**Stack:** .NET 10, WPF + WinForms (bandeja), xUnit. Solo Windows.

**Diseño:** `docs/superpowers/specs/2026-11-28-interfaz-en-ingles-design.md` y la maqueta `docs/superpowers/specs/2026-11-28-intro-maqueta.html`. Quien ejecute lee los dos, además de `AGENTS.md`.

## Restricciones globales

- El texto en español queda **exactamente** igual al de hoy. Se copia del literal original, sin corregir nada.
- Terminología en inglés, la de la ficha (`marketing/ficha.md`):
  - idea → **note** («One note per number», «3 notes»)
  - captura → **capture**
  - «En el lugar» → **In place**
  - «En pestañas» → **In tabs**
  - historial rápido → **Quick history**
  - recortar → **Crop**
  - resaltador → **Highlighter**
  - «Copiar y cerrar» → **Copy and close**
  - Tono claro y breve, sin tecnicismos. Los atajos de las herramientas (V, P, A, H, L, R, O, T, E, C) no cambian.
- De fábrica: español si la interfaz de Windows es `es-*`; inglés en cualquier otro caso.
- Comentarios, documentación, `errores.log` y nombres internos siguen en español.
- Notas de AGENTS.md que hay que respetar:
  - 1: sin `using` de WinForms ni de `System.Drawing`; sin `.resx`.
  - 11: los colores siempre por recurso.
  - 31: nada de `MessageBox`.
  - 49: el formato de lo que se copia.
  - 52: novedades.
  - 53: PerMonitorV2.
- Los `.ps1` van sin tildes (PowerShell 5.1).
- **Build y tests mientras Popete está abierto.** El `.exe` de `src\bin` queda bloqueado, así que siempre se usa la carpeta de artefactos:
  - `dotnet build src --artifacts-path C:\Users\omarqui\AppData\Local\Temp\claude\202ee6806221517e\875c6df0-66b0-4664-b996-208adf691754\scratchpad\art`
  - `dotnet test tests/Popete.Tests --artifacts-path <la misma>`
  - El build termina con «0 Warning(s)» y «0 Error(s)».
- Commits chicos en `main`, en español, terminados en `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Sin push ni tags.

## Convención de los textos (la usan todas las tareas)

- `src/Textos.cs` contiene `interface ITextos` y `static class T`. `src/TextosEs.cs` y `src/TextosEn.cs` contienen `sealed class TextosEs : ITextos` y `sealed class TextosEn : ITextos`.
- Los miembros llevan nombres en español, en PascalCase y con el prefijo del área:
  - `Comun*`: Cancelar, Cerrar, Abrir, Sí, No…
  - `Bandeja*`, `Ajustes*`, `Editor*`, `Barra*` (herramientas y barra de estado), `Lugar*` (captura en el lugar), `Ideas*`, `Rapido*` (historial rápido), `Historial*`, `Pestanas*`, `Buzon*`, `Novedades*`, `Dialogo*`, `Fecha*`, `Intro*`.
- Cada área va en un bloque con un comentario `// ---- Área` en el mismo orden en los tres archivos.
- Un texto fijo es una propiedad: `string ComunCerrar { get; }` → `public string ComunCerrar => "Cerrar";`.
- Un texto con valores o plural es un método: `string BarraIdeas(int n)` → `n == 1 ? "1 idea" : $"{n} ideas"` en español y `n == 1 ? "1 note" : $"{n} notes"` en inglés.
- En el lugar de uso: `T.Actual.ComunCerrar`. Nunca se guarda un texto en `const`, `static readonly`, un parámetro por defecto ni un campo que se llene una vez. Esos se leen al usarlos (`ConfirmDialog.Ask(..., string cancel = null)` → `cancel ??= T.Actual.ComunCancelar`).
- **No son UI** y quedan como literales: claves de recursos y de estilos, formatos del portapapeles, rutas y nombres de archivo internos, nombres de P/Invoke, mensajes de `errores.log`, formatos de fecha sin palabras (`HH:mm`) y los nombres «Popete», «Microsoft Store», «Windows», «GitHub».
- `Choice<T>` de `SettingsWindow` pasa a `Choice<TValor>`, porque dentro de un genérico `T` sería el parámetro de tipo.

## Foco de la revisión

1. **Textos congelados.** Un texto guardado en `const`, `static readonly`, un parámetro por defecto o una tabla estática (por ejemplo `AllTools` en `EditorView.ToolOrder.cs`) no cambia con el idioma. Esperado: una ventana abierta después de cambiar el idioma sale entera en el idioma nuevo. Lo cubre el script de la tarea 10 (no admite `const` de texto) y la prueba 33.
2. **Usuario actual que actualiza.** Un `ajustes.json` de la 1.4.x (sin `Idioma`, con `EncabezadoIdeas` en español, `IntroVista` ausente) tiene que dar todo en español, la intro una sola vez con «Español» elegido y sin la ventana de novedades. Lo cubren los tests de las tareas 1, 7 y 9 y la prueba 34.
3. **Lo que se copia mezclado.** Con la interfaz en inglés, el texto de las ideas lleva el encabezado en inglés aunque `ajustes.json` guarde el español de fábrica, y lo mismo al pegar desde Alt+`. Uno personalizado o vacío no se toca. Lo cubren los tests de la tarea 7.
4. **Reinicio y mutex.** «Reiniciar Popete» abre otra instancia que tiene que esperar el mutex y no salir enseguida (también desde `POPETE_DATOS` y en el MSIX). Lo cubren la tarea 2 y la prueba 33.
5. **Textos largos en inglés.** La barra en el lugar (~44 DIP de alto, nota 53), las pestañas, los botones segmentados y el pie de la intro no se cortan ni se desbordan. Se revisa con las capturas de la tarea 10.

---

### Tarea 1: Infraestructura de textos e idioma

**Archivos:**
- Crear:
  - `src/Textos.cs`
  - `src/TextosEs.cs`
  - `src/TextosEn.cs`
  - `src/Idiomas.cs`
  - `tests/Popete.Tests/IdiomasTests.cs`
- Modificar:
  - `src/AppSettings.cs` (enum `ModoIdioma`, `Idioma`)
  - `src/Program.cs` (`Main(string[] args)`, fijar `T`)
  - `tests/Popete.Tests/AppSettingsTests.cs`
- Commitear también `tools/textos-ui.mjs`, que ya existe y la tarea 10 termina de afinar.

**Interfaces:**
- Produce:
  - `enum ModoIdioma { Sistema, Espanol, Ingles }`
  - `AppSettings.Idioma` es `ModoIdioma?`, null solo si falta en el archivo, y se guarda como `"Idioma"`.
  - `static class Idiomas`:
    - `string Resolver(ModoIdioma modo, string culturaWindows)` devuelve `"es"` o `"en"`.
    - `ModoIdioma Inicial(bool habiaArchivo, ModoIdioma? guardado)`.
    - `string CulturaWindows()` usa `GetUserDefaultUILanguage` y `CultureInfo(lcid).Name`; si algo falla, devuelve `""`.
  - `static class T`:
    - `ITextos Actual` empieza en `new TextosEs()`, nunca null.
    - `string Lang` es `"es"` o `"en"`.
    - `CultureInfo Cultura` es `es` o `en`.
    - `void Fijar(string lang)` cambia `Actual`, `Lang` y `Cultura`, y dispara `event Action Changed` si cambió.
  - `ITextos` arranca con `string Lang { get; }` (`"es"` / `"en"`) y los `Comun*` básicos. Las tareas siguientes le agregan miembros.

- [ ] **Paso 1: tests que fallan** (`IdiomasTests.cs`)

```csharp
[Theory] [InlineData("es-ES")] [InlineData("es-MX")] [InlineData("es-419")] [InlineData("es")]
public void Como_Windows_en_espanol_es_es(string c) => Assert.Equal("es", Idiomas.Resolver(ModoIdioma.Sistema, c));
[Theory] [InlineData("en-US")] [InlineData("pt-BR")] [InlineData("fr-FR")] [InlineData("")] [InlineData(null)]
public void Como_Windows_en_otro_idioma_es_en(string c) => Assert.Equal("en", Idiomas.Resolver(ModoIdioma.Sistema, c));
[Fact] public void Forzados_ignoran_Windows() { Assert.Equal("es", Idiomas.Resolver(ModoIdioma.Espanol, "en-US")); Assert.Equal("en", Idiomas.Resolver(ModoIdioma.Ingles, "es-ES")); }
[Fact] public void Usuario_actual_sin_Idioma_queda_en_espanol() => Assert.Equal(ModoIdioma.Espanol, Idiomas.Inicial(true, null));
[Fact] public void Instalacion_nueva_sigue_a_Windows() => Assert.Equal(ModoIdioma.Sistema, Idiomas.Inicial(false, null));
[Theory] [InlineData(true)] [InlineData(false)]
public void Lo_guardado_se_respeta(bool habia) => Assert.Equal(ModoIdioma.Ingles, Idiomas.Inicial(habia, ModoIdioma.Ingles));
[Fact] public void T_arranca_en_espanol_y_cambia() { T.Fijar("en"); Assert.Equal("en", T.Actual.Lang); Assert.Equal("en", T.Cultura.Name); T.Fijar("es"); Assert.Equal("es", T.Actual.Lang); }
```

En `AppSettingsTests` se agregan:
- `Assert.Null(Read("{}").Idioma)`
- `Assert.Equal(ModoIdioma.Ingles, Read("{\"Idioma\":\"Ingles\"}").Idioma)`

- [ ] **Paso 2:** correr los tests y ver que fallan porque los tipos no existen.
- [ ] **Paso 3: implementar.**
  - En `Main`:
    1. Agregar el parámetro `string[] args`.
    2. Después de `AppInfo.MigrateLegacy()`, normalizar: `var s = AppSettings.Current; var antes = s.Idioma; s.Idioma = Idiomas.Inicial(AppSettings.HadFile, antes);`.
    3. Si `AppSettings.HadFile && antes == null`, guardar, envuelto en `try`.
    4. Después, `T.Fijar(Idiomas.Resolver(s.Idioma.Value, Idiomas.CulturaWindows()))`, antes de `Theme.Init()`.
  - La migración va en `Main` y no en `Load`, para que los tests de deserialización vean el null.
- [ ] **Paso 4:** correr los tests y que pasen. El build sin advertencias.
- [ ] **Paso 5: commit** «Idioma: tabla de textos (ITextos), T e Idiomas con tests».

### Tarea 2: Ajustes › General › Idioma, bandeja en caliente y «Reiniciar Popete»

**Archivos:**
- Modificar:
  - `src/SettingsWindow.cs` (fila Idioma; `Choice<TValor>`)
  - `src/Program.cs` (`Restart`, mutex)
  - `src/CaptureHost.cs` (textos del menú en su lugar con `T.Changed`)
  - `src/UpdateChecker.cs` (su ítem del menú también sigue a `T.Changed`)
  - `src/Textos*.cs`

**Interfaces:**
- Consume: `T`, `Idiomas`, `AppSettings.Idioma`.
- Produce:
  - `Program.Restart()`: llama a `EditorShell.CloseWindow()`, suelta el mutex, abre `Environment.ProcessPath` con `--reinicio` (`UseShellExecute = false`; el entorno se hereda, `POPETE_DATOS` incluido) y llama a `Application.Current.Shutdown()`.
  - `void CaptureHost.ApplyTrayTexts()` es privado y se suscribe a `T.Changed`.

- [ ] **Paso 1: fila «Idioma»** en General, después de «Tema».
  - Opciones: «Como Windows» (`Sistema`), «Español» y «English», con los nombres de los idiomas iguales en las dos tablas.
  - Al elegir:
    1. Guardar.
    2. `T.Fijar(Idiomas.Resolver(v, Idiomas.CulturaWindows()))`.
    3. Mostrar debajo, en la misma tarjeta, la nota y el botón **Reiniciar Popete**, leídos de `T.Actual` después de `Fijar` para que salgan en el idioma nuevo. Si se vuelve al idioma con el que arrancó la sesión, se ocultan.
  - Textos en español:
    - «Idioma»
    - «Se aplica a las ventanas que abras desde ahora. Reinicia Popete para verlo en todo.»
    - «Reiniciar Popete»
- [ ] **Paso 2: mutex.**
  - El mutex de `Main` pasa a un campo estático.
  - Si no es la primera instancia y `args` trae `--reinicio`, esperar `WaitOne(TimeSpan.FromSeconds(10))`. Atrapar `AbandonedMutexException`, que también da la propiedad. Si no se obtiene, salir.
  - `Restart` libera el mutex con `ReleaseMutex` en el mismo hilo y una sola vez: el `using` de `Main` no debe liberarlo de nuevo.
- [ ] **Paso 3: bandeja.**
  - Los ítems con texto (`Retomar`, `Ver historial…`, `Abrir imagen…`, pausa, inicio, `Ajustes…`, `Sugerencia…`, `Salir`) se guardan en campos, y `ApplyTrayTexts` les cambia el `Text` en su lugar.
  - `ApplyTrayTexts` respeta el estado: pausa y su `_tray.Text`.
  - `UpdateChecker` hace lo mismo con su ítem «Actualizar Popete». No se recrea el menú: `UpdateChecker` tiene una referencia a él.
- [ ] **Paso 4: verificar.** Build sin advertencias. Abrir Ajustes con la app compilada no es posible mientras corre la del usuario, así que se prueba en la tarea 10.
- [ ] **Paso 5: commit** «Ajustes › Idioma con Reiniciar Popete; la bandeja sigue al idioma».

### Tareas 3 a 6: migrar los textos, de los archivos con más a los con menos

Todas siguen el mismo procedimiento. Son en serie: cada una toca los tres archivos de textos y deja el build verde.

1. Por cada literal de UI del archivo (ver la convención): agregar el miembro a `ITextos`, el español **copiado tal cual** a `TextosEs` y la traducción a `TextosEn`, y reemplazar el literal por `T.Actual.Miembro`.
2. Lo que se arma por pedazos («Ayer » + hora, «N ideas», «Otro programa ya usa X…») pasa a un método con los valores como parámetros, para que el inglés pueda cambiar el orden.
3. Correr `node tools/textos-ui.mjs`. Para los archivos de la tarea, solo pueden quedar literales que no son UI.
4. Build sin advertencias y tests en verde.
5. Commit «Idioma: textos de <archivos>».

**Tarea 3:**
- `SettingsWindow.cs`
- `StartupHelper.cs`: `BlockedMessage` deja de ser `const` y pasa a `T.Actual.AjustesInicioBloqueado`.
- `AppInfo.cs`:
  - `Subtitle` y `FullName` pasan de `const` a propiedades que leen `T`.
  - `VersionText` («desarrollo…»).
- `ConfirmDialog.cs`: botones; `cancel` por defecto null.
- `Hotkey.cs`: nombres de teclas como «Espacio» → «Space»; los modificadores Ctrl/Alt/Shift/Win no cambian.
- En Actualizaciones: «Última revisión: hoy / d MMM a las HH:mm» pasa a un método `AjustesUltimaRevision(DateTime t)` que formatea con `T.Cultura`.
- El encabezado de las ideas se toca en la tarea 7, no aquí.

**Tarea 4:**
- `Ui.cs`
- `CaptureHost.cs`: globos y menú. «Retomar» con `dd/MM HH:mm` pasa a un método `BandejaFilaCaptura(DateTime, int ancho, int alto, bool abierta)`; en inglés, `MM/dd`.
- `UpdateChecker.cs`
- `WhatsNewWindow.cs`: solo los textos de la ventana y del globo; el texto de las novedades es de la tarea 8.
- `QuickHistoryWindow.cs`:
  - Fechas: `Spanish` → `T.Cultura`.
  - «dddd d 'de' MMMM, HH:mm», «Hace N min», «Hoy …», «Ayer …» y «Lunes …» pasan a métodos `Fecha*(DateTime)`. En inglés: «Saturday, November 28, 15:20», «3 min ago», «Today 10:42», «Yesterday 18:03», «Monday 09:12».
  - El nombre de la copia de arrastre: «Captura AAAA-MM-DD HHMMSS.png» pasa a «Capture …png» con `RapidoNombreArchivo(DateTime)`.
- `HistoryWindow.cs`

**Tarea 5:**
- `EditorView.Toolbar.cs`
- `EditorView.PlaceBar.cs`
- `EditorView.ToolOrder.cs`: `AllTools` se lee al usarlo. Si es una tabla estática con nombres y ayudas, pasa a propiedad calculada o a un método.
- `EditorView.ToolKeys.cs`
- `EditorView.Pointer.cs`
- Las teclas de la barra de estado («Ctrl+Z Deshacer», «Espacio Herramientas») traducen también el nombre de la tecla.

**Tarea 6:**
- `EditorShell.cs`, `EditorShell.Tabs.cs` y `EditorShell.TitleBar.cs`:
  - El tooltip con la fecha y `TabText`, con `T.Cultura` y métodos `Fecha*`: «Ayer 18:03» → «Yesterday 18:03»; «Lun 09:12» → «Mon 09:12».
  - El menú de pestaña.
- `EditorView.Recents.cs`
- `SuggestionWindow.cs`
- `Suggestion.cs`: el cuerpo del issue en el idioma de la interfaz. `Suggestion` recibe el texto que necesite por parámetro, sin leer `T`, para que su test siga sin WPF. Se adaptan `SuggestionTests` si cambia la firma.
- `EditorView.cs`, `EditorView.Ideas.cs`, `EditorView.IdeaCard.cs`, `EditorView.Numbers.cs`, `EditorView.Selection.cs`, `EditorView.Crop.cs`, `EditorView.Export.cs` («Guardar como»: nombre sugerido «Capture …png» en inglés, con el mismo método de la tarea 4), `EditorView.Drop.cs`, `EditorView.Handles.cs`, `EditorView.InPlace.cs` y `EditorView.Drawing.cs`.
- `InPlaceWindow.cs`, `ScreenSnip.cs`, `History.cs`, `ClipboardHelper.cs`, `KeyboardHook.cs`, `Monitors.cs`, `Program.cs` y lo que reste.
- Al terminar, `node tools/textos-ui.mjs` solo lista literales que no son UI (las excepciones se cierran en la tarea 10). Comprobar que `Theme.StylesXaml` no tiene textos.

### Tarea 7: Encabezado de las ideas por idioma

**Archivos:**
- Modificar:
  - `src/Ideas.cs`
  - `src/AppSettings.cs` (`EncabezadoIdeas` de fábrica `null`)
  - `src/EditorView.Ideas.cs` (`IdeasText`)
  - `src/SettingsWindow.cs` (`IdeasHeaderRow`)
  - `src/QuickHistoryWindow.cs`: al pegar, el texto de `ideas.txt`.
  - `tests/Popete.Tests/IdeasTests.cs`

**Interfaces:**
- Produce (`Ideas`, puro: el idioma llega por parámetro):
  - `const string DefaultHeaderEs = "En la imagen, cada número marca un punto:"` y `const string DefaultHeaderEn = "In the image, each number marks a point:"`.
  - `string DefaultHeader(string lang)` reemplaza a la constante `DefaultHeader`.
  - `string EffectiveHeader(string guardado, string lang)` devuelve el de fábrica de `lang` si `guardado` es null o es igual a cualquiera de los dos de fábrica; si no, `guardado`, también si es `""`.
  - `string HeaderToSave(string escrito, string lang)` devuelve null si `escrito` es igual al de fábrica de `lang`; si no, `escrito`.
  - `string LocalizeHeader(string copiado, string lang)`: si `copiado` empieza con uno de los dos de fábrica, lo reemplaza por el de `lang`; si no, lo deja igual. null → null.

- [ ] **Paso 1: tests que fallan.**
  - `EffectiveHeader(null, "en") == DefaultHeaderEn`
  - `EffectiveHeader(DefaultHeaderEs, "en") == DefaultHeaderEn`
  - `EffectiveHeader(DefaultHeaderEn, "es") == DefaultHeaderEs`
  - `EffectiveHeader("", "en") == ""`
  - `EffectiveHeader("Mira:", "en") == "Mira:"`
  - `HeaderToSave(DefaultHeaderEn, "en") == null`
  - `HeaderToSave(DefaultHeaderEs, "en") == DefaultHeaderEs`: se escribió a propósito en el otro idioma. Como `EffectiveHeader` lo trata como de fábrica, igual sigue al idioma, y el test lo documenta.
  - `LocalizeHeader(DefaultHeaderEs + "\r\n\r\n1. a", "en") == DefaultHeaderEn + "\r\n\r\n1. a"`
  - `LocalizeHeader("Mira:\r\n\r\n1. a", "en")` queda igual.
  - `LocalizeHeader("1. a", "en")` queda igual.
  - En `WithHeader_casos` se cambia `Ideas.DefaultHeader` por `Ideas.DefaultHeaderEs`.
- [ ] **Paso 2:** ver que fallan.
- [ ] **Paso 3: implementar.**
  - `IdeasText()` usa `Ideas.EffectiveHeader(AppSettings.Current.EncabezadoIdeas, T.Lang)`.
  - En Ajustes, el campo muestra el efectivo y guarda `HeaderToSave(box.Text, T.Lang)`, solo si cambió el efectivo.
  - El historial rápido, al pegar el texto de `ideas.txt`, pasa por `LocalizeHeader(texto, T.Lang)`. `ideas.txt` no cambia de formato.
- [ ] **Paso 4:** tests en verde y build sin advertencias.
- [ ] **Paso 5: commit** «Ideas: el encabezado de fábrica sigue al idioma (también al pegar con Alt+`)».

### Tarea 8: Novedades por idioma

**Archivos:**
- Crear: `novedades-en.txt` (por ahora, la traducción de la 1.4.2; la 1.5.0 se escribe en la tarea 11).
- Modificar:
  - `src/Popete.csproj`: `<EmbeddedResource Include="..\novedades-en.txt" LogicalName="novedades-en.txt" />`.
  - `src/ReleaseNotes.cs`
  - `src/WhatsNewWindow.cs`
  - `tests/Popete.Tests/ReleaseNotesTests.cs`
  - `tools/preparar-store.ps1`
  - `.claude/skills/publicar-store/SKILL.md`: la inglesa se pega a mano en la ficha EN.

**Interfaces:**
- Produce:
  - `string ReleaseNotes.LangOf(string notes)`: según la primera línea con texto, `"es"` si empieza con «Novedades» y `"en"` si empieza con «What's new» o «What’s new», sin distinguir mayúsculas; si no, null.
  - `string ReleaseNotes.Pick(string store, string embedded, string installed, string lang)`: las de la Store solo si coincide la versión **y** `LangOf(store) == lang`.

- [ ] **Paso 1: tests.**
  - Se adaptan los tres de `Pick` (con `"es"`).
  - Nuevos:
    - Las de la Store en inglés con la interfaz en español → las embebidas.
    - Las de la Store en inglés con la interfaz en inglés y la versión correcta → las de la Store.
    - `LangOf("What’s new in version 1.5.0:")` da `"en"`.
    - `LangOf("Mejoras")` da null.
- [ ] **Paso 2:** ver que fallan.
- [ ] **Paso 3: implementar.**
  - `Embedded(lang)` lee `novedades.txt` o `novedades-en.txt`.
  - El caché `_text` recuerda su idioma y se pide de nuevo si `T.Lang` cambió.
  - En `preparar-store.ps1`:
    - Una función valida cada archivo (la versión en la primera línea y ≤ 1500 caracteres).
    - `novedades-en.txt` tiene que empezar con «What's new in version X.Y.Z:».
    - En el portapapeles queda la española, como hoy, y el script imprime las dos.
- [ ] **Paso 4:** tests en verde y build sin advertencias.
- [ ] **Paso 5: commit** «Novedades en inglés (novedades-en.txt) y filtro de idioma de las de la Store».

### Tarea 9: Intro del primer uso

**Archivos:**
- Crear:
  - `src/Intro.cs` (decisión pura)
  - `src/IntroWindow.cs` (ventana, pasos y pie)
  - `src/IntroWindow.Escenas.cs` (las ilustraciones de la izquierda)
  - `tests/Popete.Tests/IntroTests.cs`
- Modificar:
  - `src/AppSettings.cs` (`bool IntroVista`)
  - `src/CaptureHost.cs` (`CreateTray`: decidir la intro antes de `WhatsNewWindow.OfferAfterUpdate`)
  - `src/SettingsWindow.cs` (Acerca de › «Ver la introducción»)
  - `src/Textos*.cs` (`Intro*`)
  - `marketing/tomas/ajustes-es.json` y `ajustes-en.json` (`"IntroVista": true`; en el inglés, `"Idioma": "Ingles"`)

**Interfaces:**
- Produce:
  - `static (bool Mostrar, string UltimaVersionVista) Intro.Decidir(bool introVista, string instalada, string ultimaVista)`: `Mostrar = !introVista`. Si se muestra y `instalada != null`, la versión vista pasa a `instalada`, así la intro reemplaza a las novedades de la 1.5.0; si no, queda `ultimaVista`.
  - `static void IntroWindow.Show(Window owner)`: una sola a la vez. Al cerrarse por cualquier camino, marca `IntroVista = true` y guarda.

- [ ] **Paso 1: tests** (`IntroTests`):
  - Instalación nueva (`false, null, null`) → se muestra.
  - Usuario actual sin `IntroVista` (`false, "1.5.0", "1.4.2"`) → se muestra con versión vista `"1.5.0"`.
  - Ya vista (`true, "1.5.0", "1.4.2"`) → no se muestra y la versión vista queda `"1.4.2"`.
  - Sin paquete (`false, null, "1.4.2"`) → se muestra y la versión vista queda `"1.4.2"`.
- [ ] **Paso 2:** ver que fallan e implementar `Intro.Decidir`. Tests en verde.
- [ ] **Paso 3: arranque.**
  - En `CreateTray`, antes de las novedades: `Intro.Decidir(...)`. Si se muestra, se guarda `UltimaVersionVista` y se abre `IntroWindow.Show(null)` con `Dispatcher.BeginInvoke` cuando la bandeja ya está.
  - Mientras la intro está abierta, ni el globo de «Activo» ni el de novedades.
  - No depende de `IsPackaged`.
- [ ] **Paso 4: `IntroWindow`, igual que la maqueta.**
  - **Ventana:**
    - 760×480, centrada, `ResizeMode.NoResize`, `ShowInTaskbar = false`, `Theme.Attach`.
    - Izquierda de 300 px:
      - Fondo `Lienzo`, borde derecho `Borde`.
      - Arriba, el logo: `AppInfo.LargeIcon(48)` a 24 DIP con «Popete» semibold 13.
      - La escena del paso.
    - Derecha, con relleno 26/32:
      - Barra de progreso de tres tramos de 3 px: `Acento` los hechos y `Borde` los que faltan.
      - Título en Segoe UI Variable Display 26 semibold.
      - Texto en `TextoSecundario`.
      - Tarjetas de ajuste como `AddRow`: `Superficie`, `Borde` y esquinas de 6.
      - Botones segmentados con `EstiloSegmento`.
    - Pie:
      - «Omitir» es un enlace en `Acento`; en el paso 3 dice «Cerrar».
      - «Atrás» es secundario y no está en el paso 1. «Siguiente» es `EstiloPrimario`; en el paso 3 dice «Probar ahora».
  - **Paso 1:**
    - Idioma: segmentado Español/English, que marca el `T.Lang` actual.
      - Tocarlo guarda `Espanol` o `Ingles`, llama a `T.Fijar` (la bandeja se actualiza sola por la tarea 2) y **rehace el contenido de la intro** en el idioma nuevo, en el mismo paso.
      - Si no se toca, el ajuste queda como estaba (`Sistema` en una instalación nueva).
      - Nota: «Elegido según tu Windows».
    - Tema: tres miniaturas de 64×42, «Como Windows» (mitad clara, mitad oscura), «Claro» y «Oscuro». La elegida lleva un contorno de 2 px de `Acento` y llama a `Theme.SetMode`.
      - Los colores de las miniaturas son fijos, porque muestran cada tema. Es la única excepción a la nota 11 y lleva un comentario.
  - **Paso 2:**
    - Dos tarjetas de modo con su dibujo, radio y descripción. La de `AppSettings.ModoTrabajo` sale marcada; elegir guarda.
    - Interruptor «Iniciar con Windows»:
      - Instalación nueva (`!AppSettings.HadFile`): encendido de fábrica.
      - Usuario actual: `StartupHelper.IsEnabled()`.
      - El valor se aplica con `StartupHelper.Set` al cerrarse la intro por cualquier camino. Decisión del usuario (2026-11-28): en una instalación nueva, aunque se omita en el paso 1 sin ver el interruptor, se enciende igual (es el valor de fábrica). En un usuario actual, solo se aplica si tocó el interruptor. Si `Set` devuelve otra cosa, el interruptor muestra el estado real y debajo sale `T.Actual.AjustesInicioBloqueado`.
  - **Paso 3:**
    - Tres filas numeradas con teclas (`Ui.Keycap`):
      - Win Shift S → «Pulsa … y elige una zona»
      - «Marca algo y escribe una idea»
      - Ctrl C → «Copia con … y pega en tu chat de IA»
      - Cada una con su nota pequeña.
    - «Probar ahora»:
      1. Cerrar la intro.
      2. Esperar a que se repinte la pantalla: un `DispatcherTimer` de ~250 ms después de `Closed`, para que `ScreenSnip` no fotografíe la intro.
      3. Abrir la captura: con `EnElLugar`, `ScreenSnip.Start()`; si no, `Process.Start(new ProcessStartInfo("ms-screenclip:") { UseShellExecute = true })` dentro de un `try`.
  - **Escenas:** las de la maqueta, con formas de WPF y medidas de la maqueta.
    - Paso 1: una captura con filas grises, un rectángulo rojo `#E5132A`, el círculo con el 1 y la tarjeta «Idea» con el texto de ejemplo.
    - Paso 2: las teclas Win + Shift + S y el texto debajo.
    - Paso 3: una captura con un rectángulo y el 1, una flecha amarilla `#F4C400` con el 2 y la burbuja del chat con las dos ideas.
    - Los textos de las escenas también van en `ITextos`.
  - **Teclado y animación:**
    - Esc y la ✕ hacen lo mismo que «Omitir».
    - Al cambiar de paso, si `SystemParameters.ClientAreaAnimation`, un solo fundido con desplazamiento de 8 px y 150 ms; si no, sin efecto.
  - Textos en español: los de la maqueta, palabra por palabra. Los ingleses siguen la terminología.
- [ ] **Paso 5:** en Ajustes › Acerca de, el botón «Ver la introducción» llama a `IntroWindow.Show(this)`.
- [ ] **Paso 6:** build sin advertencias y tests en verde.
- [ ] **Paso 7: commit** «Intro del primer uso (IntroWindow) y Ver la introducción en Acerca de».

### Tarea 10: Script de textos, español idéntico y pruebas de verdad

**Archivos:**
- Modificar: `tools/textos-ui.mjs` (lista `NoUi` final y modo `--comparar <base.json>`)

- [ ] **Paso 1: lista blanca.** Completar `NoUi` con patrones explícitos y comentados de lo que no es UI. Que nunca se exceptúe por «tiene o no tiene tildes». `node tools/textos-ui.mjs` sale con 0. Cada excepción que quede lleva su motivo.
- [ ] **Paso 2: comparar con la base.**
  - `node tools/textos-ui.mjs --comparar <scratchpad>\literales-base.json` lista cada literal de la base que ya no está en su archivo ni entre los literales de `TextosEs.cs`, con los huecos normalizados a `{…}`.
  - Revisar uno por uno los que se partieron en métodos y corregir cualquier diferencia de texto en español.
- [ ] **Paso 3: pruebas reales** (pruebas 33 y 34 del diseño). Antes, pedir permiso con `AskUserQuestion`: hay que cerrar el Popete del usuario, hacer `dotnet build src` normal (`Escena.ps1` usa `src\bin\Debug`) y tomar el ratón y el teclado.
  - Con `Entrada.ps1` y `Escena.ps1`:
    - Una carpeta `POPETE_DATOS` vacía da la intro en el idioma de Windows. Recorrer los 3 pasos en claro y oscuro, cambiar a English en el paso 1 y ver que la intro cambia al instante.
    - Una carpeta con un `ajustes.json` de la 1.4.x (sin `Idioma` ni `IntroVista`) da la intro en español una vez y nada al reiniciar.
    - En inglés: la bandeja, la captura en el lugar, las pestañas, Alt+`, todas las páginas de Ajustes, el buzón, las novedades y los diálogos de eliminar y limpiar. Ninguna palabra en español.
    - Cambiar a Español → la nota → Reiniciar → todo en español.
    - Copiar con ideas: el encabezado en el idioma de la interfaz.
  - Mirar cada captura y corregir lo que se corte o se desborde (Foco 5).
  - Terminar con `Restaurar-Popete`.
- [ ] **Paso 4: commit** de las correcciones, «Idioma: correcciones de la prueba en inglés».

### Tarea 11: Documentación y novedades

**Archivos:**
- Modificar:
  - `AGENTS.md`:
    - La tabla de arquitectura con `Textos.cs`, `TextosEs.cs`, `TextosEn.cs`, `Idiomas.cs`, `Intro.cs`, `IntroWindow.cs` e `IntroWindow.Escenas.cs`.
    - La nota 57 «Idioma e intro (1.5.0)».
    - Las pruebas 33 y 34.
    - El comando `node tools/textos-ui.mjs` en el bloque de comandos.
  - `novedades.txt` («Novedades de la versión 1.5.0:») y `novedades-en.txt` («What's new in version 1.5.0:»).

- [ ] **Paso 1:** escribir los cambios en AGENTS.md.
- [ ] **Paso 2:** escribir las dos novedades (≤ 1500 caracteres; la 1.5.0 arriba y las anteriores resumidas, como hoy) y **mostrárselas al usuario con `AskUserQuestion` antes de commitear**.
- [ ] **Paso 3: commit** «AGENTS y novedades de la 1.5.0».
- [ ] **Paso 4:** preguntar con `AskUserQuestion` si se sigue con a) publicar la 1.5.0 (skill `publicar-store`) y b) la ficha en inglés (skill `actualizar-ficha-store`).

---

## Estado al 2026-11-29

Hecho y en `main` (sin push ni tag): tareas 1 a 11, revisión final de toda la rama y su ronda de correcciones (MSIX con `en-US`, botones segmentados que aplican con `Checked`), novedades de la 1.5.0 en los dos idiomas, AGENTS (nota 57, pruebas 33 y 34) y los textos de `marketing/ficha.md`.

Probado en pantalla: la intro (los dos idiomas, claro y oscuro, usuario nuevo y de la 1.4.x, «Probar ahora»); en inglés, la bandeja, Ajustes entero, el buzón, las novedades, el editor de pestañas con su menú y el diálogo de eliminar; el cambio a Español con «Reiniciar Popete».

Pendiente (necesita el escritorio libre, sin otra sesión robando el foco):

1. ~~**Prueba 33 en inglés, lo que depende del foco**~~ **hecha el 2026-11-29** (SendInput con el escritorio libre, `POPETE_DATOS` aparte, `EncabezadoIdeas` en español de fábrica). Captura en el lugar con una idea («1 note», tarjeta «Note», «⋯»: «Open in a tab», «Save as…», «Remove all annotations», «Settings»), Ctrl+C → «In the image, each number marks a point:» + «1. hello note», Alt+` («Just now», «Sunday, November 29, 04:34», Supr → «Delete this capture?» con «Delete»/«Cancel») y una captura guardada en español pegada desde Alt+` con el encabezado en inglés. También lo nuevo: bandeja, cuenta regresiva, pestaña nueva, su menú y el aviso del portapapeles. Nada cortado ni desbordado. Era: captura en el lugar con una idea (barra, tarjeta de la idea, «⋯»), Ctrl+C → el texto copiado empieza con «In the image, each number marks a point:» aunque `ajustes.json` traiga el español de fábrica; Alt+` (fechas, eliminar con Supr) y pegar desde Alt+` una captura guardada en español (encabezado en inglés).
2. ~~**Ficha en inglés, imágenes**~~ **hechas el 2026-11-29:** tomas en inglés regrabadas con `Grabar.ps1 -Lang en` (coordenadas y tiempos de `ESCENAS` sin cambios: todo cayó en su lugar; el compilado de prueba con `POPETE_EXE`, porque el del usuario estaba bloqueado) y la demo de registro con el correo en `example.com`. Las ocho capturas, el arte 16:9 y la miniatura, revisadas una por una, están en `packaging/store/en/`. **Tráiler en inglés:** lo arma otra sesión, que le suma voz y música (`marketing/salida/ficha-en/trailer.mp4`, no se versiona). **Falta cargar todo en Partner Center** (imágenes, tráiler y textos de `ficha.md`): con el envío de la 1.5.0 (skill `publicar-store`), cuando el usuario lo decida. Era: **Ficha en inglés** con la skill `actualizar-ficha-store`: grabar las tomas en inglés (`marketing/tomas/ajustes-en.json` ya tiene `"Idioma": "Ingles"` e `"IntroVista": true`; revisar las coordenadas de `Grabar.ps1`, porque los textos en inglés y las funciones nuevas pueden mover botones), renderizar imágenes y tráiler en inglés y cargarlos en Partner Center junto con los textos de `ficha.md`. El español no cambia.
3. **MSIX:** relanzar el .exe del paquete desde «Reiniciar Popete» y que la intro salga en inglés con Windows en inglés.

**Lo que agregó «Capturar desde Popete» y la pestaña nueva (2026-11-29, notas 59 y 60), que también va en la 1.5.0** (decisión del usuario: todo junto, las novedades ya lo dicen):

- **«Probar ahora» de la intro** pasa por `NewCapture.Start` en los dos modos: ya no abre la Herramienta Recortes en «En pestañas». La prueba 34 de AGENTS lo dice así.
- **Textos nuevos, todos en `ITextos`** (español y la terminología de la nota 57 en inglés; `node tools/textos-ui.mjs` da 0):
  - bandeja: `BandejaNuevaCaptura`, `BandejaConRetraso`, `BandejaAbrirApp`, `RetrasoSegundos`, `CuentaEscCancela`;
  - Ajustes: `AjustesCapturasDeOtras` y su nota;
  - pestañas: `PestanasNuevaPestanaTip`, `PestanaNuevaTitulo`, `PestanaNuevaVentana`, `PestanasReabrirCerrada`;
  - lienzo: `NuevaArrastra`, `NuevaFiltroImagenes`, `NuevaTomarCaptura`, `NuevaAbrir`, `NuevaPegar`, `NuevaConRetraso`.
- **Textos que cambiaron en los dos idiomas** (a propósito: el español deja de ser «el de antes» en estos):
  - «Pausar/Reanudar detección» → «Pausar/Reanudar atajos» («Pause/Resume shortcuts»);
  - «(en pausa)» → «(atajos en pausa)»;
  - `BandejaActivo`, que ahora menciona el clic en el ícono;
  - `BandejaSnipFallo`, `AjustesModoFallo` y `AjustesModoNota`.
- **La prueba 33 de AGENTS suma** lo nuevo que hay que ver en inglés: bandeja, cuenta regresiva, Ajustes, «+», pestaña nueva y su menú.
- **Las tomas de la ficha** (`marketing/tomas/Grabar.ps1`) siguen andando: usan «En el lugar» y Win+Shift+S, y Esc sigue cerrando la captura en el lugar.

Cómo probar sin pisar otra sesión que usa el mismo escritorio: UI Automation (`System.Windows.Automation`, `InvokePattern`) para tocar botones y `PrintWindow` para fotografiar solo la ventana de Popete; los botones segmentados aplican con `TogglePattern` desde la ronda de correcciones. `POPETE_DATOS` con una carpeta aparte para no tocar los datos reales. Cuidado: cerrar la intro de una instalación nueva desde un proceso que no es Popete (un test) escribe ese ejecutable en `HKCU\...\Run`.
