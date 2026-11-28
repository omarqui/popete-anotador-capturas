# Interfaz en inglés — diseño

**Fecha:** 2026-11-28 · **Versión prevista:** 1.5.0

## Por qué

Desde la 1.4.2, Popete tiene una ficha en inglés en la Store («Popete · visual notes for AI»), pero la app está solo en español. Quien llega por esa ficha la instala, la encuentra en español y la desinstala o deja una mala reseña: justo lo que hunde una app en el ranking. El objetivo es ganar usuarios: que Popete hable inglés con quien tiene Windows en inglés, sin cambiar nada para quien lo usa en español.

## Objetivos

- Toda la interfaz visible en dos idiomas: español e inglés. Incluye ventanas, menús, la bandeja, tooltips, la barra de estado, diálogos, globos, el buzón, las novedades y los textos que viajan al portapapeles (el encabezado de las ideas).
- De fábrica, el idioma de Windows: **español si la interfaz de Windows está en español (cualquier variante `es-*`), inglés en cualquier otro caso.**
- Un ajuste en **Ajustes › General › Idioma**: «Como Windows» (de fábrica), «Español», «English».
- Las fechas que muestra la interfaz («Sábado 28 de noviembre, 15:20», «Ayer 18:03», «Lun 09:12») salen en el idioma elegido.

## No objetivos

- Otros idiomas. El diseño los deja posibles (otra clase de textos), pero no se hacen.
- Cambio de idioma en caliente (ver «Cambiar el idioma»).
- Traducir comentarios, documentación (README, AGENTS, specs), `errores.log` ni los nombres internos. Siguen en español, como pide la convención del proyecto.
- Traducir el `DisplayName` del manifiesto (recursos localizados del MSIX). El nombre en inglés ya lo da la ficha de la Store.

## Antiobjetivos (aunque funcione, sería un fracaso)

- Que quede **cualquier texto en español visible en modo inglés**, o en inglés en modo español.
- Romper los ajustes de quien ya usa Popete. En particular, un usuario en español no debe ver nada distinto después de actualizar.
- Mezclar idiomas en lo que se copia: por ejemplo, la lista de ideas con el encabezado en un idioma y la interfaz en otro sin que el usuario lo haya elegido.

## Enfoque (elegido: A)

| | Enfoque | A favor | En contra |
|---|---|---|---|
| **A** | **Tabla de textos en C#:** interfaz `ITextos` con una propiedad o método por texto, y una clase por idioma (`TextosEs`, `TextosEn`) | Si a un idioma le falta un texto, no compila; los plurales y los textos con valores van en código; sin herramientas nuevas; encaja con una UI armada en código | Un tercer idioma es otra clase en C#; quien traduce toca código |
| B | Recursos `.resx` y ensamblados satélite | Formato estándar para traductores | El proyecto apaga a propósito la inclusión de `.resx` (nota 1 de AGENTS); una clave mal escrita falla en ejecución; incómodo sin generador |
| C | Un JSON por idioma, cargado al arrancar | Traducción sin recompilar, abierta a la comunidad | Errores recién en ejecución; plurales y valores frágiles |

El usuario eligió **A**.

## Diseño

### Textos

- `src/Textos.cs`: `interface ITextos` con un miembro por texto, agrupados por área con comentarios (bandeja, editor, barra, ideas, historial rápido, Ajustes, diálogos…). Los textos con valores o plurales son métodos (`string Ideas(int n)` → «1 idea» / «3 ideas», «1 note» / «3 notes»).
- `src/TextosEs.cs` y `src/TextosEn.cs` lo implementan. El texto español es **exactamente** el de hoy: en español, la app no cambia.
- `static class T` (en `Textos.cs`): `public static ITextos Actual` (atajo: `T.X`). Se fija una vez en `Main`, justo después de `AppInfo.MigrateLegacy()` y antes de crear cualquier ventana, a partir del ajuste.
- Cada literal de UI de `src/` pasa a `T.Algo`. Lo que no es UI queda igual: claves de recursos, nombres de formato del portapapeles, rutas, nombres de archivo, mensajes de `errores.log`.

### Terminología en inglés

Tiene que coincidir con la ficha en inglés (`marketing/ficha.md`): idea → **note** («One note per number», «3 notes»), captura → **capture**, «En el lugar» → **In place**, «En pestañas» → **In tabs**, historial rápido → **Quick history**, recortar → **Crop**, resaltador → **Highlighter**, «Copiar y cerrar» → **Copy and close**. Los atajos de las herramientas (V, P, A, H, L, R, O, T, E, C) **no cambian** de un idioma a otro: son de la tecla, no del nombre.

### Elegir el idioma

- `AppSettings.Idioma` (enum `ModoIdioma { Sistema, Espanol, Ingles }`; de fábrica `Sistema`; en el archivo, `"Idioma"`).
- **Quien ya usaba Popete se queda en español** (lo decidió el usuario): si al cargar había `ajustes.json` (`AppSettings.HadFile`) y no trae `"Idioma"`, se toma `Espanol` y se guarda así. Las instalaciones nuevas, sin `ajustes.json`, arrancan en `Sistema`. Lógica pura con test (por ejemplo, `Idiomas.Inicial(bool habiaArchivo, ModoIdioma? guardado)`).
- Lógica pura y con tests (`Idiomas.Resolver(ModoIdioma, string culturaWindows)` → `es` | `en`): con `Sistema`, `es` si la cultura de la UI de Windows empieza con `es`, si no `en`. La cultura sale de `CultureInfo.InstalledUICulture`, o de `GetUserDefaultUILanguage`: lo elige el implementador, pero tiene que ser el idioma de la **interfaz** de Windows, no el formato regional.
- `T.Cultura` (`CultureInfo` «es» o «en») reemplaza a los `Spanish` fijos de `EditorShell.Tabs.cs` y `QuickHistoryWindow.cs`. Las cadenas de formato de fecha («dddd d 'de' MMMM, HH:mm») pasan a `ITextos`, porque el orden cambia por idioma («Saturday, November 28, 15:20»). «Ayer» y «Hoy» también.

### Cambiar el idioma

- Ajustes › General › «Idioma» (botones segmentados, como el tema). Al cambiarlo se guarda y aparece una nota en la tarjeta: «Se aplica a las ventanas que abras desde ahora. Reinicia Popete para verlo en todo.» con un botón **Reiniciar Popete**. La nota y el botón salen en el idioma **nuevo**.
- `T.Actual` cambia en el momento (las ventanas nuevas salen en el idioma nuevo); las abiertas no se rehacen.
- **Reiniciar Popete:** guarda lo que haga falta (`EditorShell.CloseWindow`, como antes de actualizar), lanza otra instancia del mismo ejecutable y sale. Ojo con el mutex de instancia única: la nueva tiene que esperar a que la vieja lo suelte (reintentos durante unos segundos), o la vieja suelta el mutex antes de lanzarla. En el MSIX, relanzar el `.exe` del paquete funciona igual (`Environment.ProcessPath`); comprobarlo.
- El menú de la bandeja (WinForms) se rehace en `Theme.Changed` desde hoy: que se rehaga también al cambiar el idioma.

### Encabezado de las ideas (viaja a la IA)

- `Ideas.DefaultHeaderEs` = «En la imagen, cada número marca un punto:» y `Ideas.DefaultHeaderEn` = «In the image, each number marks a point:».
- El encabezado efectivo es el de fábrica **del idioma de la interfaz** si `AppSettings.EncabezadoIdeas` es `null` **o** es igual a cualquiera de los dos de fábrica. Así, quien nunca lo tocó (y ya lo tiene guardado en español en `ajustes.json`, porque `Save` escribe todo) lo ve seguir al idioma. Si lo cambió por otro texto, o lo dejó vacío («solo la lista»), se respeta tal cual.
- En Ajustes › Ideas, el campo muestra el encabezado efectivo. Guardar un valor igual al de fábrica del idioma actual lo guarda como `null`.
- Lógica pura con tests en `Ideas` (por ejemplo `Ideas.EffectiveHeader(string guardado, string lang)`). Hay que adaptar los tests existentes que usan `Ideas.DefaultHeader`.
- **Historial rápido (decisión del diseñador):** `ideas.txt` guarda el encabezado de su último guardado, y Alt+` lo pega tal cual. Al pegar, si el texto empieza con uno de los dos encabezados de fábrica, se reemplaza por el efectivo del idioma actual (función pura con test en `Ideas`). Uno personalizado no se toca. `ideas.txt` no cambia de formato.

### Novedades

- `novedades.txt` (español) y **`novedades-en.txt`** (inglés), las dos embebidas. La primera línea de la inglesa es «What's new in version X.Y.Z:»; `ReleaseNotes.VersionOf` ya encuentra la versión con `\d+\.\d+\.\d+` en cualquier texto.
- `WhatsNewWindow` usa la embebida del idioma. **Las de la Store (decisión del diseñador)** llegan en el idioma de la Store o de Windows, no necesariamente en el de Popete, y `FromCatalogJson` toma el primer `ReleaseNotes` del JSON, que puede ser de otro idioma. Por eso `ReleaseNotes.Pick` las usa solo si coincide la versión **y** el idioma: la primera línea empieza con «Novedades» (es) o con «What's new» (en). Si no, la embebida del idioma. Con tests.
- `tools/preparar-store.ps1` valida las dos (versión en la primera línea, ≤ 1500 caracteres) y deja en el portapapeles la española, como hoy. La inglesa se pega a mano en la ficha EN; la skill `publicar-store` lo dice.

### Otros puntos que tocan idioma

- `AppInfo.Subtitle` («notas visuales para la IA» / «visual notes for AI»): lo usan el tooltip de la bandeja y los globos. Pasa a `T`.
- `Hotkey.Text`: los nombres de los modificadores son iguales en los dos idiomas (Ctrl, Alt, Shift); revisar si hay algo más.
- Buzón (`Suggestion`, `SuggestionWindow`): la interfaz se traduce. El cuerpo del issue (encabezados y pie con la versión) sale en el idioma de la interfaz, y la plantilla del repo sigue igual.
- `ConfirmDialog`: los botones («Eliminar», «Cancelar»…) los pasa cada llamada; se traducen en el lugar de la llamada.
- Teclas en la barra de estado («Ctrl+Z Deshacer», «Espacio Herramientas»): el nombre de la tecla también se traduce donde corresponda («Espacio» → «Space», «Supr» → «Del»).
- La plantilla `Theme.StylesXaml` no tiene textos (comprobarlo).
- Nombres de archivo que ve el usuario (decisión del diseñador): la copia de arrastre del historial rápido y el nombre sugerido en «Guardar como» («Captura AAAA-MM-DD HHMMSS.png») salen en el idioma de la interfaz («Capture …png»). Las carpetas internas (`Historial`, `Arrastre`) no cambian.

### Ficha y material de la Store (después del código)

- Ficha EN (`marketing/ficha.md` y Partner Center): quitar «Popete's interface is in Spanish.» y la característica «Interface in Spanish»; agregar que la app está en inglés y en español.
- `marketing/tomas/ajustes-en.json` con `"Idioma": "Ingles"`. Volver a grabar las tomas en inglés y re-renderizar las imágenes y el tráiler en inglés, porque hoy muestran la interfaz en español. El español no cambia.

## Pruebas

- Tests unitarios (sin WPF): `Idiomas.Resolver` (es-ES, es-MX, es-419 → es; en-US, pt-BR, fr-FR → en; ajustes forzados), `Idiomas.Inicial` (usuario existente sin «Idioma» → Español; instalación nueva → Como Windows; guardado → se respeta), el encabezado efectivo (null, el de fábrica de cada idioma, vacío, personalizado), el reemplazo del encabezado al pegar desde el historial rápido y el filtro de idioma de las novedades de la Store.
- La completitud de las traducciones la garantiza el compilador (`ITextos`).
- Prueba manual nueva en AGENTS (33): con Windows en inglés, o con el ajuste en English, recorrer bandeja, captura en el lugar, pestañas, historial rápido, Ajustes (todas las páginas), buzón, novedades, diálogos de eliminar/limpiar y el texto copiado con ideas. Ninguna palabra en español. Cambiar a Español → nota y Reiniciar → todo en español. Un `ajustes.json` viejo con el encabezado en español → en inglés sale el encabezado en inglés.
- Ayuda para la revisión: un script que liste los literales con tildes o palabras españolas que queden en `src/` fuera de `TextosEs.cs` y de los comentarios (como el de la investigación). Al terminar debería dar cero, salvo excepciones justificadas.

## Lo que queda al implementador

- Los nombres exactos de cada miembro de `ITextos` y cómo agruparlos.
- La redacción en inglés de cada texto, siguiendo la terminología de arriba y el tono de la ficha (claro, breve, sin tecnicismos).
- Cómo obtener el idioma de la interfaz de Windows (dentro de lo dicho arriba) y el mecanismo exacto del reinicio.
- El orden de los archivos al migrar (sugerencia: primero la infraestructura y Ajustes, después de mayor a menor cantidad de textos).
- Documentar en AGENTS: archivos nuevos en la tabla de arquitectura, una nota «Idioma (2026-11-28)» y la prueba 33.
