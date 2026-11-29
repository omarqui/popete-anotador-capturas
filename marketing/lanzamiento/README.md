# Kit de lanzamiento

Todo lo necesario para dar a conocer Popete en español y en inglés, en un solo lanzamiento coordinado después de la 1.5.0 (interfaz en inglés). Diseño: `docs/superpowers/specs/2026-11-28-lanzamiento-y-calificacion-design.md`.

| Archivo | Qué es |
|---|---|
| `enlaces.md` | Un enlace a la Store con `cid` por canal, y dónde se ven los resultados en Partner Center |
| `posts-en.md` | Posts para r/ChatGPT, r/ClaudeAI, r/Windows11, r/productivity, Show HN, X y LinkedIn, con respuestas a preguntas previsibles |
| `posts-es.md` | Posts para LinkedIn, X y comunidades de programadores de habla hispana |
| `product-hunt.md` | Ficha, primer comentario, galería y preparación de Product Hunt |
| `../../sitio/` | La página web (español en `index.html`, inglés en `en/`), publicada por `.github/workflows/sitio.yml` |
| `../../README.md`, `../../README.es.md` | README del repo con el GIF (`docs/popete.gif`, `docs/popete-es.gif`) |

Las imágenes salen del montaje de `marketing/` (ver `../README.md`): `render.mjs <lang> producthunt` arma la galería de Product Hunt, y `sitio-recursos.mjs` los recursos de la página y los GIF de los README.

## El día del lanzamiento, en orden

Nada de esto lo hace un agente sin preguntar: activar Pages, hacer push y publicar son decisiones del usuario.

**Ojo con el push de `main`:** este kit ya está commiteado en `main`, que comparte la 1.5.0. Un `git push origin main` antes del paso 4 publica el README en inglés con el enlace a una página que todavía da 404, el GIF con la interfaz en español y una ejecución fallida de `sitio.yml` (Pages sin activar). El tag de la 1.5.0 (`git push origin vX.Y.Z`) sí se puede subir: no cambia la rama `main` en GitHub. Si hay que subir `main` antes, activar Pages primero (paso 4) y aceptar el material provisorio.

1. **La 1.5.0 publicada en la Store**, con la interfaz en inglés (skill `publicar-store`). Sin ella, lo que se muestra en inglés no coincide con la app.
2. **Material en inglés regrabado.** Regrabar las tomas en inglés con la interfaz en inglés (skill `actualizar-ficha-store`; `marketing\tomas\Grabar.ps1 -Lang en`) y, en `marketing/`:
   ```powershell
   node montaje/render.mjs en fotos
   node montaje/render.mjs en video
   node montaje/render.mjs en producthunt
   node montaje/sitio-recursos.mjs todo
   ```
   Revisar que el GIF siga mostrando el rectángulo, el número 1 y la nota: si cambió el guion, ajustar los tiempos de `GIF` en `sitio-recursos.mjs`. Copiar las imágenes nuevas de la ficha a `packaging\store\en\` y actualizar la ficha EN de Partner Center. Commitear `sitio/recursos/`, `docs/popete*.gif` y `packaging/store/`.
3. **Revisar la página localmente:** abrir `sitio/index.html` y `sitio/en/index.html` en el navegador, en ancho de escritorio y de móvil (390 px). El tráiler se reproduce, las imágenes cargan y el botón de la Store lleva `cid=web-es` o `cid=web-en`.
4. **Activar Pages y hacer push (con confirmación del usuario).** Una sola vez, en el repo:
   ```powershell
   gh api -X POST repos/omarqui/popete-anotador-capturas/pages -f build_type=workflow
   git push origin main
   ```
   El push dispara `sitio.yml` (también se puede lanzar a mano desde Actions › Página web › Run workflow).
5. **Comprobar** que https://omarqui.github.io/popete-anotador-capturas/ y `/en/` cargan, y la vista previa del enlace: pegarlo en un mensaje de LinkedIn, X o Slack (sin enviarlo) y ver que sale la imagen. Si no sale, revisar con el inspector de publicaciones de LinkedIn y comprobar que `recursos/<lang>/og.png` responde.
6. **Product Hunt** el día elegido (martes a jueves, 00:01 hora del Pacífico): `product-hunt.md`. Ese día, contestar comentarios y nada más.
7. **Posts escalonados, un lugar por día**, nunca todos el mismo día (sitios como Reddit desconfían de lo que aparece a la vez en todos lados, y así hay tiempo de contestar):
   - día 2: Show HN;
   - día 3: r/ClaudeAI y el hilo de X;
   - día 4: LinkedIn (inglés);
   - día 5: r/ChatGPT;
   - fin de semana: r/Windows11;
   - semana siguiente: r/productivity, LinkedIn en español y las comunidades en español.

   Si un post funciona bien, no repetirlo en otro sitio el mismo día. Los `cid` de cada uno están en `enlaces.md`.
8. **A la semana:** Partner Center › Analytics › Acquisitions, por Campaign ID (`enlaces.md`). Anotar qué canales trajeron instalaciones y apostar por esos en el próximo anuncio (por ejemplo, el de la versión con «Capturar desde Popete» y el pedido de calificación).

## Notas

- La página no tiene cookies, analíticas ni scripts de terceros: se mide solo con los `cid`.
- Sin logos ni capturas de otras marcas (ChatGPT, Claude…) en la página, la galería o los posts: los nombres van solo como texto.
- Las imágenes y el GIF en inglés que hay hoy en el repo muestran la interfaz en español: son provisorios hasta el paso 2.
