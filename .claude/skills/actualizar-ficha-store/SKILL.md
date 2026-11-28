---
name: actualizar-ficha-store
description: Rehacer o actualizar la ficha de Popete en la Microsoft Store (capturas con titular, arte 16:9, tráiler, textos y palabras clave, en español e inglés) a partir de la app real, y cargarla en Partner Center con Claude in Chrome. Úsala cuando el usuario pida mejorar el perfil o la ficha de la Store, nuevas capturas o un video/tráiler, o cambiar el nombre o el concepto en la Store.
---

# Actualizar la ficha de la Store

La primera vez se hizo el 2026-11-28 (versión 1.4.2, nuevo concepto «notas visuales para la IA», nota 56 de AGENTS). El material sale de la **app real**, porque la Store exige que las capturas muestren la app: un guion maneja Popete sobre pantallas de demostración ficticias, graba la pantalla y una página HTML arma las imágenes y el video. Todo está en `marketing\` (ver `marketing\README.md`); los textos, en `marketing\ficha.md`.

Para subir una versión nueva del paquete, la skill es `publicar-store`. Esta la complementa: si cambia el nombre, las dos van juntas en el mismo envío.

## 1. Decidir con el usuario (AskUserQuestion)

Público y concepto, nombre, idiomas, estilo de las capturas, si se ven marcas de otros chats de IA (de fábrica no: solo en la descripción, nunca en las imágenes ni en las palabras clave) y música del tráiler (de fábrica sin música: la Store lo reproduce sin sonido). Mostrale los textos y el guion de escenas **antes** de grabar o renderizar.

## 2. Nombre (si cambia)

Partner Center › **Manage app names**: «Check availability» no reserva nada. Reservar sí (pedí confirmación) y va **antes** del paquete, porque el `DisplayName` del manifiesto tiene que ser un nombre reservado. En el código: `AppInfo.Subtitle` y `packaging\AppxManifest.xml`. El nombre de otro idioma (por ejemplo, el inglés) solo se usa en la ficha.

## 3. Tomas (toman el ratón y el teclado)

Requisitos: pantalla 1920×1080 al 100 % (las coordenadas son fijas), `dotnet build src`, ffmpeg (`scoop install ffmpeg`), `npm install` en `marketing\`. Avisale al usuario que no toque la PC.

```powershell
node marketing/montaje/vista-demo.mjs es    # revisar las pantallas de demo antes de grabar
powershell -NoProfile -ExecutionPolicy Bypass -File marketing\tomas\Grabar.ps1 -Lang es   # ~2,5 min
powershell -NoProfile -ExecutionPolicy Bypass -File marketing\tomas\Grabar.ps1 -Lang en
powershell -NoProfile -Command ". marketing\tomas\Escena.ps1; Restaurar-Popete"           # el Popete del usuario
```

- `Grabar.ps1` cierra el Popete del usuario y abre otro con `POPETE_DATOS` (historial vacío): el real nunca aparece. Lo vuelve a abrir `Restaurar-Popete`. Mientras esté abierto, `dotnet build`/`dotnet test` fallan porque el `.exe` está bloqueado.
- Revisá las capturas (`marketing\salida\tomas-<lang>\*.png`) con Read. Para repetir solo las pestañas: `tomas\Pestanas.ps1`.
- El hook de Win+Shift+S acepta las teclas simuladas, porque solo ignora las que inyecta el propio Popete.
- Si cambia la interfaz o el guion, cambian las coordenadas (`Grabar.ps1`) y los tiempos de las grabaciones (`ESCENAS` en `montaje\montaje.js`). Antes del video completo, revisalos con `node montaje/render.mjs es vista 7 12 18`.

## 4. Imágenes y tráiler

```powershell
cd marketing
node montaje/render.mjs es fotos ; node montaje/render.mjs es video   # el video tarda ~4,5 min
node montaje/render.mjs en fotos ; node montaje/render.mjs en video
node montaje/ficha-json.mjs          # ficha.md → salida/subir/ficha-<lang>.json
```

Revisá cada imagen y una hoja de cuadros del video (`ffmpeg -i trailer.mp4 -vf "fps=1,scale=320:-1,tile=8x6" -frames:v 1 hoja.png`). Copiá las imágenes a `packaging\store\<lang>\` y commiteá; el tráiler no se versiona.

Tené en cuenta que la máquina de desarrollo muestra «Activate Windows» abajo a la derecha y, a veces, la barra de tareas: los recortes de `FOTOS`/`ESCENAS` las dejan afuera.

## 5. Partner Center (Claude in Chrome)

Elegí el Chrome correcto: el que abre el overview sin pedir login. Si aparece otra cuenta de Microsoft, es el equivocado. No aceptes términos ni inicies sesión por el usuario.

1. Servidor local en segundo plano: `node tools/servir-paquete.mjs artifacts/msix/<paquete>.msix --carpeta marketing/salida`. Probá desde la página que `fetch('http://127.0.0.1:8765/info')` responda (el Chrome tiene que ser el de esta máquina).
2. Si hay paquete nuevo: **Start update** y **Packages**, como en la skill `publicar-store`.
3. **Store listings** › **Manage additional languages** para agregar un idioma que el paquete no declara (por ejemplo, «English» a secas) › **Update** › **Save**.
4. En la ficha de cada idioma:
   - **Product name:** el desplegable (clic en el campo y elegí la opción).
   - Pegá `marketing\partner-center.js` entero en `javascript_tool`; deja `window.PC`. Después:
     - `await PC.textos('es')` (en inglés, pasale el «What's new» como segundo argumento; la primera línea tiene que decir la versión).
     - Borrá las capturas viejas con su papelera (se borran sin preguntar; confirmalo con una captura de pantalla).
     - `PC.capturas('es')` y mirá `PC.log` hasta «listo»: corre en segundo plano porque `javascript_tool` corta a los 45 s.
     - `await PC.leyendas('es')`.
     - `await PC.arte('es')`.
     - Clic en **Upload** de «Trailers and additional assets» y `await PC.trailer('es', 'Popete · …')`. Cerrá el panel (×) y elegí el tráiler en «Choose a trailer to play at the top».
     - `PC.estado()` para comprobar.
   - **Palabras clave**, a mano: el campo es un `he-select`. No se pueden quitar las existentes (la × las manda al final) ni cambiarlas por código. Se agregan escribiendo + Enter. Lo que coincide con una sugerencia de su IA (por ejemplo, «screenshot») no entra con Enter: elegí la sugerencia de la lista o escribila completa. Máximo 7 y 21 palabras.
   - **Save** al pie: vuelve al overview. Reabrí la ficha y `PC.estado()` para confirmar que se guardó.
5. En el overview, Packages tiene que decir **Validated** y Store listings **Updated**. **Submit for certification** solo con confirmación (AskUserQuestion: versión, commit, qué cambia). Cancelá la encuesta. Después, el tag y el push, también con confirmación (paso 7 de `publicar-store`). Actualizá `ficha.md` si lo cargado difiere (por ejemplo, las palabras clave).
