# Pestaña nueva: abrir, capturar, pegar o arrastrar — diseño

**Fecha:** 2026-11-29 · **Versión:** la 1.5.0, junto con «Capturar desde Popete» (la 1.5.0 todavía no se publicó; decisión del usuario). Sigue a `docs/superpowers/specs/2026-11-28-capturar-desde-popete-design.md` y cambia lo que hacen el «+» y Ctrl+N en el editor.

## Por qué

Popete ya anota capturas que toma él mismo. El usuario quiere anotar también imágenes que no son capturas, desde cualquier lado: un archivo, el portapapeles o arrastrándolas. Para eso, «Nuevo» en el editor abre una pestaña vacía, como «nueva pestaña» en un navegador, desde la que se elige de dónde viene la imagen. Hoy arrastrar solo funciona sobre una pestaña abierta (`EditorView.Drop.cs`) o sobre la ventana de historial. No hay «Abrir archivo» en ninguna parte. Ctrl+V en el editor no hace nada con imágenes. El portapapeles solo se abre desde la bandeja («Abrir imagen del portapapeles»).

## Objetivos

1. **El «+» y Ctrl+N abren una pestaña nueva**, en vez de empezar una captura al instante. La pestaña tiene un lienzo vacío con:
   - «Tomar captura» (con «▾» para el retraso de 3, 5 o 10 s);
   - «Abrir…» (Ctrl+O);
   - «Pegar del portapapeles» (Ctrl+V);
   - «Arrastra una imagen aquí».
2. **Lo que llega ocupa esa pestaña**, en su mismo lugar de la tira: la captura, el archivo, el pegado o el arrastre.
3. **Ctrl+V, Ctrl+O y arrastrar funcionan también en una pestaña con captura** (decisión del usuario): la imagen se abre en una pestaña nueva al lado, o reemplaza la elegida si no tiene anotaciones, igual que soltar hoy (`EditorShell.Replace`).

## Decisiones del usuario

- **Qué es «Nuevo»:** solo el «+» y Ctrl+N del editor. El clic en el ícono de la bandeja, «Nueva captura» y «Nueva captura con retraso» de su menú, y los atajos (Win+Shift+S, Impr Pant) siguen capturando al instante, como hoy.
- **Fuera del lienzo:** Ctrl+V (con una imagen en el portapapeles), Ctrl+O y arrastrar abren la imagen en una pestaña nueva, en cualquier pestaña.
- **Enfoque:** una pestaña de verdad (A), no un panel encima del editor.

## No objetivos

- Pegar una imagen dentro de una captura, como elemento que se mueve (collage): al backlog.
- Ctrl+V o Ctrl+O en la captura en el lugar (ahí no hacen nada, como hoy).
- Que Win+Shift+S o Impr Pant llenen la pestaña nueva: van según el modo de trabajo, como siempre.
- Guardar la pestaña nueva entre reinicios.

## Antiobjetivos

- **Ctrl+V tiene que seguir pegando texto** en el campo de una idea (nota 48: Ctrl+V escribe) y en un texto en edición (`_editing`). El atajo de pegar imagen no corre si el foco está en un `TextBox`.
- **La pestaña nueva no es una captura:** nunca entra al historial, a Alt+`, a los recientes, a `ventana.json` ni a la pila de Ctrl+Shift+T.
- **Abrir, pegar o arrastrar no pisa nada:** una pestaña con anotaciones nunca se reemplaza.

## Enfoques considerados

- **A. Pestaña de verdad de un tipo nuevo (elegido).** Es una pestaña sin captura, con su propia vista (el lienzo) en lugar de un `EditorView`. Se elige, se cierra y se mueve como las demás, y Ctrl+Tab la incluye. Cuesta más: `EditorShell` da por hecho en muchos lugares que toda pestaña tiene una `Session`.
- **B. Panel encima del editor.** Toca menos la lógica de pestañas, pero no es una pestaña: no se puede dejar abierta mientras se mira otra captura, y Ctrl+Tab y Ctrl+W no la tratan como tal. Descartado.
- **Captura vacía en el historial para que sea una pestaña normal.** Descartado: ensucia el historial y Alt+` con capturas en blanco.

## Diseño

### La pestaña nueva

- Es una `Tab` sin `Session` y con una vista propia (por ejemplo, `NewTabView`, un `UserControl`) en `_content`, en lugar de un `EditorView`.
- Puede haber **una sola**. Si ya hay una, el «+» y Ctrl+N la eligen en lugar de abrir otra.
- **Dónde va:** al final de la tira, a la izquierda del «+», como en un navegador. Queda elegida y `Engaged`.
- **Cabecera:** un ícono en lugar de la miniatura, «Nueva» / «New» en lugar de la hora, la × y sin tooltip de fecha y tamaño. Su menú contextual tiene solo «Cerrar» (y «Reabrir pestaña cerrada»).
- **Cerrar** (×, Ctrl+W, clic central) la saca sin dejar rastro: no entra en la pila de Ctrl+Shift+T. Si era la última, se cierra la ventana, como con cualquier pestaña. Ctrl+W en ella es un cierre simple: no hay salida rápida, porque no es una captura nueva.
- **No se guarda:** `SaveState` la saltea. Si está elegida al cerrar la ventana, `Activa` guarda la pestaña a la que volvería (su `ReturnTo`) o ninguna.
- `Keeps`, `IsOpen`, `Find`, el título de la ventana y la pila de cerradas la ignoran.
- **Al cerrarla se vuelve a la pestaña desde donde se abrió** (`ReturnTo`), como con las demás.
- **No retiene la ventana en la salida rápida** (decisión del diseñador). `Dismiss` cierra la ventana si no queda ninguna otra pestaña `Engaged`, y la pestaña nueva vacía no cuenta, aunque esté elegida. Así, una captura que llega con una pestaña nueva abierta se copia y se cierra con Ctrl+C sin dejar la ventana tapando el programa donde se va a pegar (nota 41). Al cerrarse la ventana, la pestaña nueva desaparece sin rastro, porque no se guarda.

### El lienzo

```
┌ 10:42 ┐┌ ⊕ Nueva  × ┐ +
│                                              │
│            Arrastra una imagen aquí          │
│                                              │
│   [Tomar captura ▾]   [Abrir…   Ctrl+O]      │
│        [Pegar del portapapeles   Ctrl+V]     │
│                                              │
└──────────────────────────────────────────────┘
```

- **Estilo:** fondo del editor (`Lienzo`), una tarjeta o zona centrada con borde punteado para soltar, botones con el estilo de la app (`Ui.Btn`, íconos de trazo) y colores por recurso. Respeta tema claro y oscuro.
- **Tomar captura:** `NewCapture.Start` con destino pestaña. El resultado **ocupa la pestaña nueva** desde la que se pidió, no una pestaña aparte. Al cancelar, vuelve el editor con la pestaña nueva elegida, como estaba.
  - «▾» despliega «En 3/5/10 segundos». Es el mismo retraso de la bandeja (`StartAfterMenu`, `CaptureHost.CaptureDelays`).
  - El clic derecho del «+» de la barra de título, que hoy da esos retrasos, se quita: ahora están en el lienzo.
- **Abrir… (Ctrl+O):** el diálogo de abrir de Windows (`Microsoft.Win32.OpenFileDialog`).
  - Filtro de imágenes con las extensiones de `CaptureHost.ImageExtensions`; selección múltiple.
  - Carpeta inicial: Imágenes la primera vez y después la última usada en la sesión.
  - El diálogo tiene de dueña a la ventana del editor y es modal.
- **Pegar (Ctrl+V):** lee el portapapeles como lo que se suelta (`CaptureHost.ImagesFrom` sobre el `IDataObject` del portapapeles). Toma el formato `"PNG"`, el bitmap o archivos de imagen copiados en el Explorador (`FileDrop`).
  - Sin imagen, un aviso: «No hay ninguna imagen en el portapapeles» (`T.Actual.BandejaSinImagen` ya existe). En el lienzo va debajo de los botones; en una pestaña con captura, en su barra de estado.
  - El botón está siempre encendido.
- **Arrastrar:** el lienzo acepta lo mismo que el editor hoy (`CaptureHost.HasImages`).

### Adónde va la imagen (en todos los caminos)

- Para cada imagen: `ClipboardHelper.Signature`, y luego `History.FindBySignature(sig) ?? History.Create(img, sig)`. Una imagen ya conocida reabre su captura con sus anotaciones, como `CaptureHost.OpenDropped`. Pasar por `History.Create` registra la huella, así el portapapeles (con el ajuste encendido) no la vuelve a abrir.
- **Destino:**
  - Desde el lienzo, la primera imagen ocupa la pestaña nueva y las demás van en pestañas nuevas a su derecha.
  - Desde una pestaña con captura sin anotaciones (`EditorView.IsEmpty`), la primera la reemplaza (`Replace`, como hoy).
  - Desde una con anotaciones, todas van a pestañas nuevas al lado.
  - Si la imagen ya está abierta en otra pestaña, se elige esa en lugar de duplicarla, y la pestaña nueva queda vacía.
  - **«Al lado» es pegada a la derecha de la pestaña de origen** (decisión del diseñador), en el orden en que llegan, como un navegador abre los enlaces. Vale también para soltar sobre una pestaña con anotaciones, que hoy agrega al final de la tira. `EditorShell.Open` (o el camino común) recibe la posición.
- Lo más simple es un solo camino que usen el arrastre, Abrir y Pegar, extendiendo `CaptureHost.OpenDropped(IDataObject, target)` para que el destino pueda ser también la pestaña nueva.
- `PruneHistory` al final, como hoy.
- Las imágenes abiertas, pegadas o arrastradas **no** llevan cierre automático (`autoClose` en false), igual que lo soltado hoy: el usuario las trajo a propósito. La captura tomada desde el lienzo sí lo lleva, como cualquier captura nueva en pestaña.

### Teclado

- En `EditorShell.OnShellKeyDown`:
  - **Ctrl+N** abre o elige la pestaña nueva.
  - **Ctrl+O** abre el diálogo.
  - **Ctrl+V** pega, salvo que el foco esté en un `TextBox`: la idea o un texto en edición pegan su texto. Si no hay imagen y la pestaña es una captura, el `InkCanvas` no debe pegar nada raro.
- En la pestaña nueva siguen funcionando Ctrl+W, Ctrl+Tab, Ctrl+1…9 y Ctrl+Shift+T. Las teclas de herramientas no aplican, porque no hay editor.
- El tooltip del «+» pasa a «Nueva pestaña (Ctrl+N)».

### Textos

Todos los nuevos van en `ITextos`, en español e inglés:
- «Nueva» / «New» (cabecera);
- «Arrastra una imagen aquí» / «Drop an image here»;
- «Tomar captura» / «Take a capture»;
- «Abrir…» / «Open…»;
- «Pegar del portapapeles» / «Paste from clipboard»;
- el filtro del diálogo («Imágenes» / «Images»);
- el tooltip del «+».

Las novedades de la 1.5.0 se escriben al final, con esto incluido.

## Pruebas

- **Tests unitarios** si la regla de destino (lienzo, captura vacía, captura con anotaciones, ya abierta; una o varias imágenes) se separa en lógica pura. A criterio del implementador.
- **Prueba real con SendInput:**
  - «+» y Ctrl+N abren una sola pestaña nueva;
  - «Tomar captura» la ocupa, y Esc vuelve a ella;
  - Ctrl+O con dos archivos: el primero ocupa la pestaña y el segundo va al lado;
  - Ctrl+V con una imagen copiada, y sin imagen (aviso);
  - Ctrl+V en una captura con anotaciones: pestaña nueva al lado;
  - arrastrar un archivo desde el Explorador;
  - Ctrl+V en el campo de una idea pega texto;
  - cerrar la pestaña nueva no entra en Ctrl+Shift+T;
  - reiniciar no la restaura;
  - tema claro y oscuro.

## Lo que queda al implementador

- Nombres de clases y la forma de distinguir la pestaña nueva en `Tab`.
- El aspecto exacto del lienzo y los íconos (hay `Icons.Folder` y `Icons.Copy`; uno de cámara o de recuadro se puede dibujar en la grilla 24×24).
- Si la regla de destino va en una clase pura con tests.
- Documentar en AGENTS: tabla, una nota «Pestaña nueva», actualizar las notas 41 y 59 y la prueba 36 (que hoy dice que el «+» captura), y pruebas nuevas.
