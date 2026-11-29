# Product Hunt

Material para lanzar Popete en Product Hunt. Los textos van en inglés (Product Hunt es en inglés); las notas, en español. Lo publica el usuario desde su cuenta de maker.

## Ficha

**Name:** Popete

**Tagline** (máximo 60 caracteres; este tiene 57):

> Point instead of describe: visual notes for your AI chats

Alternativa (57): «Mark up your screen and paste it with notes into AI chats».

**Description** (máximo 260 caracteres; esta tiene 255):

> Popete is a free Windows app for showing an AI what you mean. Press Win+Shift+S, mark the capture right where it is, write a note for each number, and copy the image plus the notes as text for ChatGPT, Claude or any AI chat. Your captures stay on your PC.

**Topics:** Productivity · Artificial Intelligence · Windows

**Pricing:** Free

**Links:**

- Website (el principal): https://omarqui.github.io/popete-anotador-capturas/en/
- Microsoft Store (en «Download» o en el primer comentario): https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=producthunt
- GitHub: https://github.com/omarqui/popete-anotador-capturas

Nota: Product Hunt muestra el enlace principal como botón «Visit». Conviene que sea la página web (tiene el tráiler y el botón de la Store con `cid=web-en`). El enlace con `cid=producthunt` va en el primer comentario, para medir aparte a quien instala directo desde ahí.

## Galería

Se genera con `node montaje/render.mjs en producthunt` (en `marketing/`), en `marketing/salida/ficha-en/`. Subir en este orden:

1. **Thumbnail** (240×240): `producthunt-miniatura.png`.
2. `producthunt-1.png`: visual notes for AI (la factura marcada y el chat con las notas).
3. El tráiler como video: Product Hunt pide un enlace de YouTube o Loom, no un archivo. Si no se sube a YouTube, se salta y la página web lo muestra.
4. `producthunt-2.png`: capture and mark it right where it is.
5. `producthunt-3.png`: one note for each number.
6. `producthunt-4.png`: image and notes in a single copy.
7. `producthunt-5.png`: Quick history with Alt+`.
8. `producthunt-6.png`: every tool without leaving the mouse.

Antes del lanzamiento, regenerarla con las tomas en inglés de la 1.5.0 (hoy la interfaz de Popete sale en español en las imágenes en inglés). Sin logos de otras marcas: las tomas usan un chat de IA genérico.

## Primer comentario del maker

Se publica apenas sale el lanzamiento. Cuenta la historia; no repite la descripción.

> Hi Product Hunt! I'm Omarqui, and I made Popete.
>
> I work a lot with AI coding agents, and when something looked wrong in a UI, I kept writing things like "top right, in the table, the third row… no, the one below". It took longer to describe the screen than to fix the bug. Snipping Tool would give me the image, but not a way to number things and send my notes along with it.
>
> So Popete lets you point instead of describe:
>
> 1. Press Win+Shift+S. The capture stays right where it was on screen, ready to mark up.
> 2. Draw a box or an arrow and type a note. The mark gets a number.
> 3. Copy. You get the marked-up image plus a numbered list of your notes as text, for ChatGPT, Claude, Copilot or whatever you use. Depending on the app, Ctrl+V takes the image, the text or both.
>
> It's free, has no account, and your captures never leave your PC (there's no AI inside; you choose where to paste). It's Windows-only for now, built with WPF and .NET.
>
> Get it on the Microsoft Store: https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=producthunt
>
> I'd love to hear what you'd point at first, and what's missing. Every suggestion goes straight to the GitHub issues.

## Preparación

- **Día y hora:** martes, miércoles o jueves, a las **00:01 hora del Pacífico** (el día de Product Hunt arranca ahí; en República Dominicana son las 4:01 o las 3:01 según el horario de verano de EE. UU.). Programarlo con «Schedule» unos días antes.
- **Antes:** la 1.5.0 publicada, la galería en inglés regenerada, la página web activa (ver `README.md` de esta carpeta) y la ficha de Product Hunt revisada en la vista previa.
- **Avisar a conocidos, sin pedir votos:** las reglas de Product Hunt prohíben pedir votos, y los votos de cuentas nuevas que llegan por un mismo enlace se descartan. Escribirles a quienes ya usan Popete o trabajan con IA para que lo prueben y dejen un comentario con su opinión, si quieren.
- **Las primeras 12 horas:** contestar cada comentario, con algo concreto (gracias por qué, qué se va a hacer, cuándo). Las preguntas previsibles y sus respuestas están en `posts-en.md` (por qué no Snipping Tool o ShareX, si envía datos, Mac o Linux).
- **No** publicar el mismo día en Hacker News ni en Reddit: se reparten en días distintos (ver `README.md`).
- **Después:** a la semana, mirar las adquisiciones con `cid=producthunt` y `cid=web-en` en Partner Center (`enlaces.md`).
