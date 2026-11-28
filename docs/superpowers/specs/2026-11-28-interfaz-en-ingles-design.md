# Interfaz en inglés — diseño

**Fecha:** 2026-11-28 · **Versión prevista:** 1.5.0 · **Incluye:** interfaz en inglés e intro del primer uso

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

## Intro del primer uso (agregada el 2026-11-28)

### Por qué

Hoy el primer arranque solo muestra el globo «Activo» en la bandeja. Quien instala desde la Store no sabe que se usa con Win+Shift+S. Además, en el MSIX «Iniciar con Windows» viene apagado, así que pierde Popete al reiniciar la PC. La intro configura lo básico (incluido el idioma) y enseña el truco principal en menos de un minuto.

### Quién la ve

- **Instalaciones nuevas**: no había `ajustes.json`.
- **Usuarios actuales, una sola vez**, al primer arranque de la 1.5.0. Les aparece con «Español» ya elegido (por la regla de migración de «Elegir el idioma»): si solo tocan «Siguiente», nada cambia. Para ellos la intro **reemplaza la ventana de novedades de la 1.5.0**, que se marca como vista (`UltimaVersionVista`), para no mostrar dos ventanas seguidas (decisión del diseñador).
- Se guarda que ya se vio (por ejemplo, `AppSettings.IntroVista`, bool). La decisión «¿se muestra?» es lógica pura con tests: depende de si había archivo, del valor guardado y de la versión.
- Se vuelve a abrir desde **Ajustes › Acerca de › «Ver la introducción»**.

### Cómo es

La maqueta aprobada es `docs/superpowers/specs/2026-11-28-intro-maqueta.html`: abrirla en el navegador. Hay que construirla en WPF con los recursos del tema, como `SettingsWindow` (tarjetas `AddRow`, botones segmentados, interruptores).

- **Ventana**: `IntroWindow`, de unos 760×480 y centrada, con la barra del tema (`Theme`), sin barra de tareas propia y sin redimensionar. Se divide en dos:
  - **Izquierda (300 px)**: el lienzo de puntos de Popete (recurso `Lienzo`), con el logo y la palabra «Popete» arriba, y una ilustración por paso dibujada con las marcas de Popete (rectángulo rojo, círculo con número, tarjeta de idea, flecha amarilla, teclas). Son dibujos simples hechos con formas de WPF, no capturas.
  - **Derecha**: barra de progreso de tres tramos arriba, título (Segoe UI Variable Display, 26 px, semibold), un texto breve y los ajustes. Pie con «Omitir» (enlace, a la izquierda) y «Atrás» / «Siguiente» (a la derecha).
- **Paso 1 · «Te damos la bienvenida»**: qué es Popete en una frase, **Idioma** (botón segmentado Español / English, elegido según Windows, o Español para usuarios actuales) y **Tema** (tres miniaturas: Como Windows / Claro / Oscuro).
  - Cambiar el idioma **rehace la intro al momento en el idioma nuevo**: es la única ventana que cambia en caliente. También rehace el menú de la bandeja y fija `T.Actual`.
  - Cambiar el tema se ve al momento (el tema ya cambia en caliente).
- **Paso 2 · «Elige cómo capturar»**: dos tarjetas con un dibujo de cada modo («En el lugar», de fábrica, y «En pestañas») e **Iniciar con Windows** como interruptor, **encendido de fábrica**. Usa `StartupHelper.Set`; si el usuario lo bloqueó en Configuración, el interruptor muestra el estado real y un texto que lo explica.
- **Paso 3 · «Pruébalo ahora»**: los tres pasos con teclas (Win Shift S → marca y escribe una idea → Ctrl C y pega en tu chat de IA), «Atrás» y **«Probar ahora»** (principal). «Omitir» pasa a llamarse «Cerrar».
  - «Probar ahora» cierra la intro y empieza una captura: en «En el lugar», `ScreenSnip.Start()`; en «En pestañas», abre la Herramienta Recortes con `ms-screenclip:`, y la captura llega por el portapapeles y abre en pestaña, como siempre.
- **Omitir, ✕ o Esc**: guardan lo elegido hasta ese momento y marcan la intro como vista.
- Todos los textos van en `ITextos`, en los dos idiomas.
- Respeta `SystemParameters.ClientAreaAnimation`: si Windows apagó las animaciones, se pasa de paso sin efecto. Si hay animación, es una sola y corta al cambiar de paso.

## Pruebas

- Tests unitarios (sin WPF): `Idiomas.Resolver` (es-ES, es-MX, es-419 → es; en-US, pt-BR, fr-FR → en; ajustes forzados), `Idiomas.Inicial` (usuario existente sin «Idioma» → Español; instalación nueva → Como Windows; guardado → se respeta), el encabezado efectivo (null, el de fábrica de cada idioma, vacío, personalizado), el reemplazo del encabezado al pegar desde el historial rápido y el filtro de idioma de las novedades de la Store.
- La completitud de las traducciones la garantiza el compilador (`ITextos`).
- Tests de la intro: cuándo se muestra (instalación nueva → sí; usuario actual sin `IntroVista` → sí, una vez; ya vista → no).
- Prueba manual nueva en AGENTS (34): borrar `ajustes.json` (o usar `POPETE_DATOS` con una carpeta vacía) → sale la intro en el idioma de Windows. Cambiar el idioma en el paso 1 → la intro y la bandeja cambian al instante. El tema se ve al momento. «Iniciar con Windows» queda encendido. «Probar ahora» abre la selección. No vuelve a salir al reiniciar. Con un `ajustes.json` de la 1.4.x → sale una vez, en español, sin la ventana de novedades. Ajustes › Acerca de › «Ver la introducción» la abre.
- Prueba manual nueva en AGENTS (33): con Windows en inglés, o con el ajuste en English, recorrer bandeja, captura en el lugar, pestañas, historial rápido, Ajustes (todas las páginas), buzón, novedades, diálogos de eliminar/limpiar y el texto copiado con ideas. Ninguna palabra en español. Cambiar a Español → nota y Reiniciar → todo en español. Un `ajustes.json` viejo con el encabezado en español → en inglés sale el encabezado en inglés.
- Ayuda para la revisión: un script que liste los literales con tildes o palabras españolas que queden en `src/` fuera de `TextosEs.cs` y de los comentarios (como el de la investigación). Al terminar debería dar cero, salvo excepciones justificadas.

## Lo que queda al implementador

- Los nombres exactos de cada miembro de `ITextos` y cómo agruparlos.
- La redacción en inglés de cada texto, siguiendo la terminología de arriba y el tono de la ficha (claro, breve, sin tecnicismos).
- Cómo obtener el idioma de la interfaz de Windows (dentro de lo dicho arriba) y el mecanismo exacto del reinicio.
- El orden de los archivos al migrar (sugerencia: primero la infraestructura y Ajustes, después de mayor a menor cantidad de textos).
- Documentar en AGENTS: archivos nuevos en la tabla de arquitectura, una nota «Idioma (2026-11-28)» y la prueba 33.
