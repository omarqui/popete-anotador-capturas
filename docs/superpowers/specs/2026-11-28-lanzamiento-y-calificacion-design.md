# Lanzamiento y calificación — diseño

**Fecha:** 2026-11-28 · **Depende de:** la 1.5.0 (interfaz en inglés), porque el lanzamiento en inglés no sale hasta que la app hable inglés.

## Por qué

El objetivo es que Popete llegue a más gente a la que le sirva. La Store ordena mucho por cantidad y calidad de reseñas, y Popete casi no tiene: un pedido de calificación bien puesto mejora el ranking. Además, los usuarios no llegan solos: hay que ir a las comunidades donde están (IA, programadores, Windows, productividad) con una historia clara y un lugar al que mandarlos (página web y Store), y medir qué canal funciona.

**La historia** (del usuario): perdía tiempo explicándole a la IA en texto qué parte de la pantalla estaba mal (bugs de interfaz trabajando con agentes como Claude Code), y la Herramienta Recortes no le dejaba anotar, numerar y mandar las notas junto con la imagen. Popete nació para señalar en vez de describir.

## Objetivos

1. **Pedir calificación** dentro de la app, de forma neutral y una sola vez.
2. **Enlaces con campaña** (`cid`) por canal, para ver en Partner Center de dónde llegan las instalaciones.
3. **Kit de lanzamiento**, en español y en inglés:
   - posts para comunidades;
   - página web en GitHub Pages;
   - material de Product Hunt;
   - README del repo con un GIF.
4. **Lanzamiento coordinado**, todo junto, cuando la 1.5.0 esté publicada y el material en inglés regrabado con la interfaz en inglés (lo decidió el usuario).

## No objetivos

- Videos cortos verticales (el usuario no los eligió).
- Publicar por el usuario: los posts los publica él desde sus cuentas.
- Dominio propio para la página: se usa la dirección de GitHub Pages.
- Analíticas en la página o en la app: se mide con los `cid` de Partner Center.

## Antiobjetivos

- Pedir reseñas solo a los contentos («¿te gusta?» y mandar a la Store solo a quien dice que sí) o premiar las reseñas: lo prohíben las políticas de las tiendas.
- Interrumpir el trabajo: nada de diálogos encima justo cuando el usuario va a pegar.
- Posts que suenen a anuncio o a texto generado: tienen que contar la historia y mostrar el antes y el después.
- Usar logos o capturas de ChatGPT, Claude u otras marcas en la página o en Product Hunt (mismo criterio que la ficha, nota 56).

## Enfoque

- **Calificación:** globo en la bandeja después de una buena racha, más un botón fijo (elegido por el usuario). Descartados: el diálogo de la Store directo, que interrumpe, y solo un botón, que casi nadie toca.
- **Página web:** estática y hecha a mano en `sitio/`, publicada con GitHub Actions (elegido por el usuario). Descartados: una rama `gh-pages`, que queda desconectada del material y se desactualiza, y un generador de sitios, demasiado para una o dos páginas.
- **Resto del kit:** archivos en `marketing/lanzamiento/`. Las imágenes que muestran la app salen del mismo montaje de `marketing/` y se regeneran después de la 1.5.0.

## Diseño

### 1. Pedir calificación (código; va en la cola después de la 1.5.0)

- Se cuentan las **copias exitosas**: `ClipboardHelper.SetPng` con éxito desde el editor, la captura en el lugar o el historial rápido. Se guarda en `AppSettings`, junto con la fecha de la primera ejecución con esta función (por ejemplo `CopiasHechas`, `PrimerUso`, `CalificacionPedida`).
- **Cuándo:** solo en el MSIX (sin paquete no hay Store), con `CopiasHechas >= 10`, al menos 3 días desde `PrimerUso` y si nunca se pidió. Unos segundos **después** de una copia (por ejemplo 20 s, cuando ya pegó), un globo en la bandeja: «¿Te está sirviendo Popete? Calíficalo en la Microsoft Store» / «Is Popete helping you? Rate it on the Microsoft Store».
- Al tocar el globo, `StoreContext.RequestRateAndReviewAppAsync()` (con la ventana inicializada para WinRT, como hace `UpdateChecker`). Si falla, abre la página de la Store. `CalificacionPedida` se marca al **mostrar** el globo: se pide una sola vez, se toque o no.
- **Botón fijo:** «Calificar Popete» en Ajustes › Acerca de y en el menú de la bandeja (solo en el MSIX). Hace lo mismo que el globo.
- La decisión de cuándo pedirlo es lógica pura con tests (contador, días, ya pedida, con o sin paquete).
- Textos en `ITextos`, en los dos idiomas.

### 2. Enlaces con campaña

`marketing/lanzamiento/enlaces.md`: un enlace por canal con el formato `https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=<canal>`. Canales: `web-es`, `web-en`, `readme`, `producthunt`, `hn`, `reddit-chatgpt`, `reddit-claudeai`, `reddit-windows11`, `reddit-productivity`, `x`, `linkedin`, `github-release`. Explica dónde se ven los resultados en Partner Center (Analytics › Acquisitions, por campaña). Cada post y cada botón de la página usa el suyo.

### 3. Posts para comunidades

- `marketing/lanzamiento/posts-es.md` y `posts-en.md`, con un bloque por comunidad: título, cuerpo, qué imagen o GIF adjuntar y su enlace con campaña.
- Comunidades en inglés: Reddit (r/ChatGPT, r/ClaudeAI, r/Windows11, r/productivity, cada uno con su enfoque y respetando sus reglas sobre autopromoción), Hacker News («Show HN», en el tono sobrio de HN y con el repo público como enlace principal), X y LinkedIn. En español: LinkedIn, X y comunidades de programadores de habla hispana.
- Todos en primera persona, como creador, con la historia de arriba: el problema, el antes y el después, cómo funciona en 3 pasos, que es gratis y que las capturas no salen del equipo. Cada uno lleva una nota con la mejor hora o día para publicar y qué contestar a preguntas previsibles («¿por qué no Recortes o ShareX?», «¿envía datos?», «¿Mac o Linux?»).

### 4. Página web (`sitio/`)

- `sitio/index.html` (español) y `sitio/en/index.html` (inglés), más `sitio/recursos/` con el tráiler mp4, la miniatura, las capturas y el ícono. HTML y CSS a mano, sin dependencias ni scripts de terceros, sin cookies ni analíticas.
- **Contenido:**
  - arriba, el nombre, la frase («Notas visuales para la IA» / «Visual notes for AI»), el botón de la Store con su `cid` y el tráiler;
  - los 3 pasos;
  - para qué sirve, con 3 o 4 casos: reportar un bug a una IA de código, preguntar por una factura o un documento, pedir cambios de diseño, armar instrucciones;
  - funciones;
  - privacidad (enlace a `PRIVACIDAD.md`) y enlaces al repo y al buzón de sugerencias;
  - selector de idioma.
- **Diseño:** el lenguaje visual de la ficha y del tráiler (fondo azul oscuro, amarillo de Popete en los acentos, capturas reales enmarcadas), adaptable a móvil, accesible y con `prefers-reduced-motion`. Etiquetas de Open Graph y Twitter con la miniatura, para que el enlace se vea bien al compartirlo.
- **Publicación:** `.github/workflows/sitio.yml` publica `sitio/` en GitHub Pages en cada push a `main` que lo toque (acciones oficiales `actions/upload-pages-artifact` y `actions/deploy-pages`). **Activar Pages en el repo** (`gh api`, «build type: GitHub Actions») es un ajuste del repo: solo con la confirmación del usuario.
- **Recursos:** un script (`marketing/montaje/sitio-recursos.mjs`, o un modo de `render.mjs`) copia o genera en `sitio/recursos/` el tráiler, la miniatura y las capturas de cada idioma desde `marketing/salida/` y `packaging/store/`. El tráiler en inglés se regenera después de la 1.5.0.

### 5. Product Hunt

`marketing/lanzamiento/product-hunt.md`, con:
- nombre, tagline (hasta 60 caracteres), descripción (hasta 260), etiquetas y enlaces (Store con `cid=producthunt`, página web, repo);
- el primer comentario del creador, con la historia;
- una lista de preparación: día y hora (martes a jueves, 00:01 hora del Pacífico) y cómo responder comentarios.

La galería (5 o 6 imágenes de 1270×760) y la miniatura (240×240) salen de un modo nuevo del montaje (`render.mjs <lang> producthunt`), con las mismas tomas.

### 6. README con GIF

El README pasa a abrir con el GIF (6–8 s, del momento marcar → idea → pegar, generado con ffmpeg desde las tomas y de menos de 5 MB), la frase y los botones (Store con `cid=readme` y la página web). Después, la sección para usuarios y, más abajo, la de desarrollo que existe hoy. En inglés, porque GitHub es internacional, con un enlace a la versión en español (`README.es.md`).

## Orden y lanzamiento

1. **Ahora:** escribir `enlaces.md`, los posts, `product-hunt.md`, la página, el workflow y los scripts de recursos, con el material actual. Las imágenes en inglés se dejan con un aviso de que se regeneran.
2. **Después de la 1.5.0 publicada:** regrabar las tomas en inglés con la interfaz en inglés (skill `actualizar-ficha-store`), regenerar la ficha EN, la galería de Product Hunt, el GIF y los recursos de la página, y revisar todo.
3. **El pedido de calificación** se implementa en la versión siguiente a la 1.5.0, junto con «Capturar desde Popete», o antes si se prefiere.
4. **Lanzamiento:** con confirmación del usuario, activar Pages y hacer push. Él publica los posts, que llevan un orden sugerido en los archivos (Product Hunt el día elegido; HN y Reddit escalonados).

## Lo que queda al implementador

- La redacción final de cada post, de la página y de Product Hunt, siguiendo la historia y el tono de arriba.
- El diseño visual de la página, dentro de lo dicho.
- Los nombres exactos de los ajustes y de los scripts.
