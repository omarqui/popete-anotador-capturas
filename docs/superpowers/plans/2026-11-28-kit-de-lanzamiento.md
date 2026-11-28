# Kit de lanzamiento — plan de implementación

> **Para agentes:** sub-skill obligatoria: superpowers:subagent-driven-development (recomendada) o superpowers:executing-plans, tarea por tarea. Los pasos usan casillas (`- [ ]`).

**Objetivo:** dejar listo el kit de lanzamiento de Popete en español y en inglés (enlaces con campaña, posts, página web en GitHub Pages, Product Hunt y README con GIF), para publicarlo todo junto después de la 1.5.0.

**Arquitectura:** contenido en `marketing/lanzamiento/` (Markdown), página estática hecha a mano en `sitio/` y publicada por un workflow de GitHub Actions, y recursos visuales (galería de Product Hunt, GIF, recursos de la página) generados con el montaje de `marketing/` a partir de las tomas reales. No toca `src/`. El pedido de calificación (código) queda fuera de este plan.

**Tecnología:** HTML y CSS sin dependencias, Node y `playwright-core` con el Edge instalado, ffmpeg, GitHub Actions (`actions/upload-pages-artifact`, `actions/deploy-pages`).

**Diseño:** `docs/superpowers/specs/2026-11-28-lanzamiento-y-calificacion-design.md`

## Restricciones globales

- Enlace de la Store: `https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=<canal>`, con los canales `web-es`, `web-en`, `readme`, `producthunt`, `hn`, `reddit-chatgpt`, `reddit-claudeai`, `reddit-windows11`, `reddit-productivity`, `x`, `linkedin` y `github-release`.
- La página es `https://omarqui.github.io/popete-anotador-capturas/` (español) y `.../en/` (inglés). El repo: `https://github.com/omarqui/popete-anotador-capturas`.
- Sin logos ni capturas de ChatGPT, Claude u otras marcas en imágenes, la página o Product Hunt. Los nombres solo como texto.
- La página va sin cookies, sin analíticas y sin scripts ni fuentes de terceros.
- La historia (del usuario): perdía tiempo explicándole a la IA en texto qué parte de la pantalla estaba mal, y Recortes no le dejaba anotar, numerar y mandar notas junto con la imagen. Popete es «señalar en vez de describir».
- La terminología en inglés es la de `marketing/ficha.md`: notes, capture, In place, Quick history.
- Nada se publica, ni se activa en GitHub, ni se hace push sin confirmación del usuario (AskUserQuestion).
- Los commits van en `main`, que comparte con la sesión de la 1.5.0. Solo se agregan los archivos de cada tarea, nunca `git add -A`.

## Puntos de revisión

- **Página en un móvil de 390 px:** sin desplazamiento horizontal, el video entra y el botón de la Store se ve sin hacer scroll. Lo verifica la tarea 3 con una captura a 390×844.
- **Página con `prefers-reduced-motion`:** el video no arranca solo (sin `autoplay`; se reproduce al tocarlo). Lo verifica la tarea 3 con `grep`.
- **Enlace compartido en X, LinkedIn o Slack:** la vista previa tiene que mostrar la miniatura. Las etiquetas `og:image` apuntan a una URL absoluta de la página. Lo verifica la tarea 3.
- **GIF del README:** debe pesar menos de 5 MB, o GitHub no lo muestra bien. Lo verifica la tarea 5 con `stat`.
- **Post que suena a anuncio:** cada post abre con el problema, en primera persona, y no con la lista de funciones. Lo revisa la tarea 6 con una lista de control.

---

### Tarea 1: Enlaces con campaña

**Archivos:**
- Crear: `marketing/lanzamiento/enlaces.md`

**Interfaces:**
- Produce: la tabla canal → URL que usan las tareas 3, 5, 6 y 7.

- [ ] **Paso 1:** Escribir `enlaces.md`. Una tabla con canal, dónde se usa y URL (los 12 canales de las restricciones). Además, una sección «Ver los resultados»: Partner Center › Analytics › Acquisitions, filtrar o ver por «Campaign ID». Un `cid` nuevo aparece un día después de la primera instalación.
- [ ] **Paso 2:** Verificar: `grep -c "apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=" marketing/lanzamiento/enlaces.md` devuelve 12.
- [ ] **Paso 3:** Commit: `git add marketing/lanzamiento/enlaces.md && git commit -m "Lanzamiento: enlaces con campaña por canal"`

### Tarea 2: Recursos de la página y GIF

**Archivos:**
- Crear: `marketing/montaje/sitio-recursos.mjs`
- Crear (salida, versionada): `sitio/recursos/{es,en}/` y `sitio/recursos/popete.svg`

**Interfaces:**
- Consume: `marketing/salida/ficha-<lang>/{trailer.mp4,miniatura.png,captura-1..8.png}` y `marketing/salida/tomas-<lang>/factura.mkv`.
- Produce, por idioma, en `sitio/recursos/<lang>/`: `trailer.mp4`, `miniatura.png` (1920×1080), `og.png` (1200×630, recorte de la miniatura), `captura-1..8.webp` (calidad 85, ancho 1600) y `popete.gif`. `popete.gif` también va a `marketing/salida/` para el README.

- [ ] **Paso 1:** Implementar `node montaje/sitio-recursos.mjs [es|en|todo]`. Copia el tráiler y la miniatura y genera con ffmpeg `og.png`, las `webp` y el GIF. El GIF sale de `factura.mkv`, desde el segundo en que se dibuja el rectángulo hasta que se cierra la tarjeta de la idea 1 (unos 6–8 s; tomar los tiempos de `ESCENAS` en `montaje.js`), recortado a `[225,83,1690,845]`, a 960 px de ancho, 12 fps y con paleta (`palettegen`/`paletteuse`). Si pasa de 5 MB, baja a 10 fps y 800 px. Además copia `assets/popete.svg` a `sitio/recursos/`.
- [ ] **Paso 2:** Correr `node marketing/montaje/sitio-recursos.mjs todo`. Esperado: los archivos de arriba existen. `ffprobe` da 1200×630 para `og.png`, y `stat -c %s sitio/recursos/*/popete.gif` está por debajo de 5 000 000.
- [ ] **Paso 3:** Agregar a `marketing/README.md` una línea sobre el script y que hay que volver a correrlo después de regrabar las tomas en inglés.
- [ ] **Paso 4:** Commit con el script, `sitio/recursos/` y `marketing/README.md`.

### Tarea 3: Página web

**Archivos:**
- Crear: `sitio/index.html` (español), `sitio/en/index.html` (inglés), `sitio/estilos.css`, `sitio/.nojekyll`

**Interfaces:**
- Consume: los recursos de la tarea 2 (rutas relativas: `recursos/es/...` desde `index.html`, `../recursos/en/...` desde `en/index.html`) y los enlaces `web-es` y `web-en` de la tarea 1.

- [ ] **Paso 1:** Escribir la página con lo que dice el diseño (sección 4).
  - **Arriba:** ícono, nombre, frase, botón de la Store (con su `cid`) y el tráiler (`<video controls preload="metadata" poster="recursos/<lang>/miniatura.png">`, sin `autoplay`).
  - **Después:** los 3 pasos; 3 o 4 casos de uso con sus capturas; funciones; privacidad (enlace a `PRIVACIDAD.md` en GitHub); el repo y las sugerencias.
  - **Encabezado:** el selector de idioma (`<a hreflang>`).
  - **`<head>`:** `lang`, `<link rel="alternate" hreflang>`, `description`, `og:title`, `og:description`, `og:image` con URL absoluta (`https://omarqui.github.io/popete-anotador-capturas/recursos/<lang>/og.png`), `twitter:card=summary_large_image` y el favicon (`recursos/popete.svg`).
  - **Diseño:** el de la ficha y el tráiler (fondo `#0d1020`, amarillo `#ffd600` para los acentos, Segoe UI Variable y `system-ui` de respaldo, capturas enmarcadas). CSS propio, foco visible y `prefers-reduced-motion` respetado.
- [ ] **Paso 2:** Verificar sin publicar, con `playwright-core` y `file://`. Capturas a 1440×900 y a 390×844 de las dos páginas en `marketing/salida/vista/`; mirarlas con Read. Esperado: a 390 px, `document.documentElement.scrollWidth <= 390`, y el botón de la Store se ve sin hacer scroll.
- [ ] **Paso 3:** Verificar a mano:
  - `grep -L "cid=web-es" sitio/index.html` y `grep -L "cid=web-en" sitio/en/index.html` no imprimen nada;
  - `grep -n "autoplay" sitio -r` no encuentra nada;
  - `grep -nE "src=\"https?://|href=\"https?://[^\"]*\.(css|js)" sitio -r` no encuentra scripts ni hojas de terceros.
- [ ] **Paso 4:** Commit de `sitio/` (sin los recursos, ya commiteados).

### Tarea 4: Workflow de publicación

**Archivos:**
- Crear: `.github/workflows/sitio.yml`

- [ ] **Paso 1:** Escribir el workflow.
  - `on: push` a `main` con `paths: ['sitio/**', '.github/workflows/sitio.yml']`, más `workflow_dispatch`.
  - `permissions: contents: read, pages: write, id-token: write`.
  - `concurrency: group: pages, cancel-in-progress: false`.
  - Un job `deploy` con `environment: github-pages` y los pasos `actions/checkout@v4`, `actions/configure-pages@v5`, `actions/upload-pages-artifact@v3` (`path: sitio`) y `actions/deploy-pages@v4`.
  - Un comentario arriba en español: qué hace y que Pages se activa una sola vez en el repo con «build type: GitHub Actions».
- [ ] **Paso 2:** Verificar que el YAML es válido: `node -e "require('fs').readFileSync('.github/workflows/sitio.yml','utf8')"` más una revisión a mano de la indentación. Sin push no se puede probar.
- [ ] **Paso 3:** Commit.

### Tarea 5: Product Hunt

**Archivos:**
- Modificar: `marketing/montaje/montaje.js` (fotos de Product Hunt) y `marketing/montaje/render.mjs` (modo `producthunt`)
- Crear: `marketing/lanzamiento/product-hunt.md`

**Interfaces:**
- Produce: `marketing/salida/ficha-<lang>/producthunt-1..6.png` (1270×760) y `producthunt-miniatura.png` (240×240).

- [ ] **Paso 1:** Agregar a `render.mjs` el modo `producthunt`, con un viewport de 1270×760: 6 imágenes con las mismas tomas y recortes que `FOTOS` (sin la 7 ni la 8) y los títulos de `T.fotos`, y una miniatura de 240×240 con solo el ícono sobre el fondo de la marca. `montaje.js` adapta la caja (`CAJA_FOTO`) al viewport: leer `innerWidth` e `innerHeight` en vez de 1920×1080 fijos.
- [ ] **Paso 2:** Correr `node marketing/montaje/render.mjs en producthunt` y `... es producthunt`. Verificar con `ffprobe` que miden 1270×760 y 240×240, y mirar dos con Read.
- [ ] **Paso 3:** Escribir `product-hunt.md` en inglés, con notas en español:
  - nombre, tagline de hasta 60 caracteres (contarlos), descripción de hasta 260, etiquetas («Productivity», «Artificial Intelligence», «Windows») y enlaces (Store con `cid=producthunt`, página y repo);
  - el primer comentario del creador, con la historia;
  - una lista de preparación: martes a jueves a las 00:01 PT, avisar a conocidos para que comenten (no votos pedidos), contestar cada comentario las primeras 12 h;
  - qué galería subir y en qué orden.
- [ ] **Paso 4:** Commit.

### Tarea 6: Posts para comunidades

**Archivos:**
- Crear: `marketing/lanzamiento/posts-en.md` y `marketing/lanzamiento/posts-es.md`

- [ ] **Paso 1:** Escribir `posts-en.md`. Un bloque por comunidad: r/ChatGPT, r/ClaudeAI, r/Windows11, r/productivity, Show HN, X (hilo de 3–4 posts) y LinkedIn. Cada bloque lleva:
  - título;
  - cuerpo;
  - qué adjuntar (el GIF de la tarea 2 o una imagen de `packaging/store/en`);
  - el enlace con su `cid`;
  - una nota sobre las reglas de autopromoción del lugar;
  - día y hora sugeridos;
  - respuestas a «why not Snipping Tool/ShareX?», «does it send my data?» y «Mac/Linux?».
  En Show HN, el enlace principal es el repo y el tono es sobrio y técnico (cómo funciona el gancho de teclado y la captura en el lugar, WPF y .NET 10).
- [ ] **Paso 2:** Escribir `posts-es.md` con LinkedIn, X y comunidades de programadores de habla hispana (por ejemplo r/programacion, r/devsarg, grupos de Telegram y Discord; dejar que el usuario elija), con la misma estructura.
- [ ] **Paso 3:** Revisar cada post con esta lista:
  - abre con el problema, en primera persona;
  - muestra el antes y el después;
  - no tiene más de 3 funciones;
  - dice que es gratis y que las capturas no salen del equipo;
  - no lleva hashtags de relleno ni emojis en serie;
  - el enlace tiene el `cid` correcto.
- [ ] **Paso 4:** Commit.

### Tarea 7: README con GIF

**Archivos:**
- Modificar: `README.md` (pasa a inglés)
- Crear: `README.es.md` (el actual en español, con la misma cabecera nueva)
- Crear: `docs/popete.gif` (copia del `popete.gif` en inglés de la tarea 2)

- [ ] **Paso 1:** Mover el contenido actual de `README.md` a `README.es.md` y anteponerle la cabecera nueva en español: GIF, frase, «Descárgalo gratis en la Microsoft Store» (con `cid=readme`), la página y un enlace «English».
- [ ] **Paso 2:** Escribir el `README.md` en inglés:
  - la cabecera: GIF (`docs/popete.gif`), «Popete · visual notes for AI», el botón de la Store (`cid=readme`), la página y «Español»;
  - qué es, en 3 pasos;
  - funciones;
  - privacidad;
  - «Development», con la sección de desarrollo actual traducida (requisitos, ejecutar, publicar, MSIX y el enlace a `marketing/README.md`).
- [ ] **Paso 3:** Verificar que los enlaces relativos existen: `docs/popete.gif`, `PRIVACIDAD.md`, `marketing/README.md` y `README.es.md`. Para cada ruta, `test -e` desde la raíz.
- [ ] **Paso 4:** Commit.

### Tarea 8: Lista de lanzamiento

**Archivos:**
- Crear: `marketing/lanzamiento/README.md`
- Modificar: `AGENTS.md` (una línea en los comandos y una nota 57 «Kit de lanzamiento»)

- [ ] **Paso 1:** Escribir `marketing/lanzamiento/README.md` con la lista para el día del lanzamiento, en orden:
  1. la 1.5.0 publicada;
  2. regrabar las tomas en inglés (skill `actualizar-ficha-store`) y volver a correr `render.mjs en fotos/video/producthunt` y `sitio-recursos.mjs todo`;
  3. revisar la página localmente;
  4. con confirmación, activar Pages (`gh api -X POST repos/omarqui/popete-anotador-capturas/pages -f build_type=workflow`) y hacer push;
  5. comprobar la URL y la vista previa del enlace;
  6. el día de Product Hunt;
  7. los posts escalonados (HN y Reddit en días distintos, nunca todo el mismo día);
  8. a la semana, mirar las adquisiciones por `cid` en Partner Center.
- [ ] **Paso 2:** Agregar la nota 57 a `AGENTS.md`: qué hay en `marketing/lanzamiento/` y `sitio/`, que se publica con `sitio.yml` y que los recursos en inglés se regeneran después de regrabar las tomas.
- [ ] **Paso 3:** Commit.
