# Material de la ficha de la Store

Imágenes, arte y tráiler de la ficha de Popete («notas visuales para la IA»), en español e inglés. Todo sale de la app real: un guion maneja Popete sobre pantallas de demostración ficticias, graba la pantalla y después una página HTML monta las imágenes y el video. Los textos de la ficha están en `ficha.md`.

## Requisitos

- Windows con la pantalla en 1920×1080 al 100 %: las coordenadas del guion son fijas.
- Popete compilado (`dotnet build src`), Edge y ffmpeg en el PATH (`scoop install ffmpeg`).
- `npm install` en esta carpeta (solo `playwright-core`, que usa el Edge instalado).

## Pasos

```powershell
# 1. Tomas reales (toma el ratón y el teclado ~2,5 min por idioma: no tocar la PC)
powershell -NoProfile -ExecutionPolicy Bypass -File marketing\tomas\Grabar.ps1 -Lang es
powershell -NoProfile -ExecutionPolicy Bypass -File marketing\tomas\Grabar.ps1 -Lang en
# Al terminar, vuelve a abrir el Popete de siempre:
powershell -NoProfile -Command ". marketing\tomas\Escena.ps1; Restaurar-Popete"

# 2. Audio del tráiler (voz, efectos y música; los crudos van en el repo privado, ver audio\README.md)
cd marketing
node audio/mezclar.mjs es
node audio/mezclar.mjs en

# 3. Imágenes (8 capturas, arte 16:9 sin texto y miniatura del tráiler) y tráiler con el audio del paso 2 (~4,5 min)
node montaje/render.mjs es fotos
node montaje/render.mjs es video
node montaje/render.mjs en fotos
node montaje/render.mjs en video

# 4. Textos de ficha.md en JSON, para cargarlos en Partner Center
node montaje/ficha-json.mjs
```

Sale todo en `salida\ficha-<lang>\` (ignorada por git). Las imágenes finales se copian a `packaging\store\<lang>\`; el tráiler no se versiona. La carga en Partner Center (servidor local con `--carpeta`, `partner-center.js` y palabras clave a mano) está en la skill `.claude\skills\actualizar-ficha-store`.

Otras herramientas:

- `node montaje/vista-demo.mjs [es|en]`: las pantallas de demo a PNG, para revisarlas antes de grabar.
- `tomas\Pestanas.ps1 -Lang es`: repite solo la toma de pestañas (captura 7), con los datos que dejó `Grabar.ps1`.
- `node montaje/render.mjs es vista 7 12 18`: cuadros sueltos del tráiler en `salida\vista\`.
- `node montaje/render.mjs en producthunt`: la galería de Product Hunt (`producthunt-1..6.png`, 1270×760, y `producthunt-miniatura.png`, 240×240) en `salida\ficha-<lang>\`. Ver `lanzamiento\product-hunt.md`.
- `node montaje/sitio-recursos.mjs todo`: los recursos de la página web (`sitio\recursos\<lang>\`: tráiler, miniatura, imagen para compartir, capturas en WebP y el GIF del README, que también queda en `salida\popete-<lang>.gif`). Va después de `render.mjs <lang> fotos` y `video`, y hay que volver a correrlo cada vez que se regraban las tomas (en inglés, después de la 1.5.0). Ver `lanzamiento\README.md`.

## Cómo funciona

- `demo\`: pantallas ficticias (factura, tablero, registro y un chat de IA genérico, sin marcas reales) con `?lang=en`. El chat acepta el pegado real de Popete: la imagen como adjunto y el texto de las ideas en el cuadro.
- `tomas\Escena.ps1`: cierra el Popete del usuario y abre otro con `POPETE_DATOS` apuntando a `salida\datos-<lang>` (ajustes de `tomas\ajustes-<lang>.json`, historial vacío), así nunca aparece el historial real. Las demos se abren en Edge en modo quiosco con un perfil aparte.
- `tomas\Entrada.ps1`: ratón y teclado con `SendInput` (el hook de Win+Shift+S solo ignora las teclas que inyecta el propio Popete), capturas con `CopyFromScreen` y grabación con `ffmpeg -f gdigrab`.
- `tomas\Grabar.ps1`: el guion. Los textos de las ideas están en `tomas\guion-<lang>.json`.
- `partner-center.js`: ayudantes que se pegan en la página de la ficha de Partner Center (textos, capturas de a una, leyendas, arte 16:9 y tráiler), con las trampas de esa página documentadas arriba.
- `montaje\montaje.html` + `montaje.js`: las imágenes (`FOTOS`: toma y recorte) y el tráiler (`ESCENAS`: qué parte de cada grabación, a qué velocidad y con qué texto). `render.mjs` pasa las grabaciones a mp4 con todos los cuadros clave (para buscar exacto), dibuja cada cuadro con `cuadro(t)` y se lo da a ffmpeg (H.264 High, 30 fps, con el audio de `salida\audio-<lang>.wav`, o una pista muda si no está).
- `audio\pista.json` + `mezclar.mjs`: el audio del tráiler (ver `audio\README.md`). Si se cambian los tiempos de `ESCENAS`, también hay que mover la voz y los efectos de `pista.json`.

## Trampas

- La máquina de desarrollo muestra la marca de agua «Activate Windows» abajo a la derecha y, cuando Edge pierde el frente, la barra de tareas. Los recortes de `FOTOS` y `ESCENAS` las dejan afuera; en el chat se tapa con un parche del color del fondo (`parches`).
- Si se cambia el guion, cambian los tiempos de las grabaciones: revisar `ESCENAS` con `node montaje/render.mjs es vista 7 12 18` (cuadros sueltos en `salida\vista\`).
- `seeked` no alcanza para capturar un video en pausa: `buscar` espera a `requestVideoFrameCallback`.
