# Posts en inglés

Un bloque por comunidad. Los publica el usuario desde sus cuentas, en días distintos (orden en `README.md`). Cada uno lleva su enlace con `cid` (`enlaces.md`). Las notas van en español; los textos, en inglés y listos para pegar.

**Qué adjuntar:**

- **GIF:** `marketing/salida/popete-en.gif`, el mismo que `docs/popete.gif` y que `sitio/recursos/en/popete.gif`. Muestra rectángulo, número 1 y nota.
- **Imágenes:** `packaging/store/en/captura-N.png`.

Antes del lanzamiento se regeneran con la interfaz en inglés de la 1.5.0.

**Reglas de autopromoción:** cambian seguido. Leer las reglas de cada subreddit el mismo día antes de publicar, elegir la etiqueta (flair) que pidan y no publicar el mismo texto en dos sitios. Lo que vale en todos: cuenta propia con historial, decir que uno es el autor, quedarse a contestar y no pedir votos.

---

## Respuestas a preguntas previsibles

Sirven para todos los posts y para Product Hunt. Hay que adaptarlas al tono del hilo, sin pegarlas tal cual.

**Why not just use Snipping Tool / ShareX / Greenshot?**
> They're great for screenshots, and I still use them. The difference is the notes: in Popete each mark gets a number and a text note that *isn't* drawn on the image. When you copy, you get the clean marked-up image plus a numbered list of notes as text, so the AI reads your words as text instead of trying to OCR them. And the capture opens right where it was on screen, at 1:1, so there's no editor window to switch to.

**Does it send my data anywhere? Is there AI inside?**
> No. There's no AI in Popete and no account. Captures and notes are saved locally (in the app's own folder), and you decide where to paste them. The only network call is the Microsoft Store update check. The code is public on GitHub if you want to check.

**Mac / Linux?**
> Windows only for now (10 and 11). It's a WPF/.NET app and the in-place capture hooks into Win+Shift+S, so a port isn't a small job. If there's enough interest I'll look into it.

**Does Ctrl+V paste both the image and the notes?**
> Depends on the app. Popete puts both on the clipboard in one copy; some chats take the image, some take the text, some both. If a chat only takes the image, "Copy text" gives you the list of notes separately. In Claude Code, Ctrl+V pastes the notes and Alt+V attaches the image.

**Is it free? What's the catch?**
> Free, no ads, no account, no paid tier. It's a side project I built for myself.

---

## r/ChatGPT

- **Cuándo:** martes a jueves, entre las 8 y las 11 de la mañana, hora del Este de EE. UU.
- **Reglas:** suele pedir que lo propio vaya con la etiqueta de herramienta o recurso, o en el hilo semanal de autopromoción, si lo hay. Mirarlo antes.
- **Adjuntar:** el GIF.
- **Enlace:** https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-chatgpt

**Title:** I got tired of describing my screen to ChatGPT, so I made a tool to point at it instead

**Body:**

> Half my prompts used to start with something like "top right, in the table, the third row, the one that says something about a service… no, the one below". By the time I'd described the screen, I could've fixed the thing myself.
>
> So I built Popete, a small free Windows app. You press Win+Shift+S, draw a box or an arrow on the capture right where it is, and type a note. Each mark gets a number. When you copy, you get the marked-up image plus a numbered list of your notes as text. Depending on the chat, Ctrl+V takes the image, the text or both; if it only takes the image, "Copy text" gives you the notes.
>
> Before: three paragraphs of "next to the blue button". After: a box with a 1 on it and "why is this charge here?".
>
> The GIF shows the whole flow. It's free, no account, and the captures stay on your PC (there's no AI inside; you paste wherever you want).
>
> Microsoft Store: https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-chatgpt
>
> I'm the dev, happy to hear what's missing.

---

## r/ClaudeAI

- **Cuándo:** martes a jueves, por la mañana, hora del Este de EE. UU. Otro día que r/ChatGPT.
- **Reglas:** acepta proyectos propios si se dice que uno es el autor y si el post aporta algo a quien usa Claude. Mirar si pide una etiqueta como «Built with Claude» o «Showcase» y usarla si corresponde.
- **Adjuntar:** el GIF y, en un comentario, `captura-4.png` (imagen y notas pegadas en un chat).
- **Enlace:** https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-claudeai
- **Enfoque:** Claude Code y los fallos de interfaz, que es de donde salió la idea.

**Title:** Reporting UI bugs to Claude Code was mostly me describing the screen, so I built a way to point at it

**Body:**

> When I work on front-end stuff with Claude Code, the slow part isn't the fix, it's explaining *where* the problem is. "The label under the second field, the one that overlaps the button when the window is narrow…" and then a follow-up because it picked the wrong field.
>
> Snipping Tool gave me the image, but not a way to number things and send my notes along with it. So I made Popete (free, Windows):
>
> 1. Win+Shift+S and the capture stays right where it was on screen.
> 2. Draw a box or an arrow and type a note; each mark gets a number.
> 3. Copy: you get the marked-up image plus "1. …, 2. …" as text.
>
> In Claude Code, Ctrl+V pastes the numbered notes and Alt+V attaches the image, so Claude gets both: the picture with numbers and what you mean by each one.
>
> Captures stay on your PC; there's no account and nothing is uploaded.
>
> Microsoft Store: https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-claudeai
> Code: https://github.com/omarqui/popete-anotador-capturas
>
> I'm the author. If you work like this too, I'd like to know what would make it fit your workflow better.

---

## r/Windows11

- **Cuándo:** fin de semana (sábado o domingo por la mañana, hora del Este). Ahí se lee más lo que no es noticia.
- **Reglas:** suele aceptar apps propias con la etiqueta de app o software, sin enlaces de afiliados. Mirar las reglas del día.
- **Adjuntar:** `captura-2.png` (captura en el lugar) o el GIF.
- **Enlace:** https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-windows11
- **Enfoque:** que se siente parte de Windows 11 (Win+Shift+S, estilo Fluent, claro y oscuro, MSIX en la Store).

**Title:** I made a free app that lets you mark up a Win+Shift+S capture right where it is, with numbered notes

**Body:**

> I use Win+Shift+S all day, but when I wanted to point something out to someone (or to an AI), I always ended up opening an editor and then writing a paragraph explaining what my arrows meant.
>
> Popete hooks into Win+Shift+S: you select an area as usual and the capture stays exactly where it was, at 1:1, with a small toolbar. You draw on it, type a note per mark (each mark gets a number), and click outside to copy the image together with the list of notes.
>
> It follows the Windows 11 look (light and dark theme), and Alt+` brings up a quick history of your recent captures to paste one again. If you prefer, you can switch it to open captures in a tabbed editor instead.
>
> Free on the Microsoft Store, no account, captures stay on your PC: https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-windows11
>
> I'm the developer; feedback welcome, especially on multi-monitor setups with different scaling.

---

## r/productivity

- **Cuándo:** lunes o martes por la mañana, hora del Este.
- **Reglas:** es la más estricta con la autopromoción. Muchas veces solo deja publicar en el hilo semanal de herramientas o con una proporción baja de posts propios. Si no hay hilo, contar la historia y el método; el enlace va en un comentario solo si alguien lo pide.
- **Adjuntar:** `captura-3.png` (una idea por número).
- **Enlace:** https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-productivity
- **Enfoque:** el hábito («señala, no describas»), no la app.

**Title:** "Point, don't describe": the small habit that cut my back-and-forth with AI and coworkers

**Body:**

> I noticed a lot of my messages (to coworkers, to support, to AI chats) were me describing a screen in words: "the second chart, the bar that dips in September". And a lot of the replies were "which one?".
>
> What fixed it: a screenshot with numbered marks, and a short note per number sent as text next to it. "1. Why does this dip? 2. Can we compare these two months?" The other side answers point by point, and nobody has to guess.
>
> I liked it enough that I built a small free Windows app for it, Popete, which keeps the notes paired with the numbers and copies image + notes in one go. But the habit works with any screenshot tool and a numbered list.
>
> (I'm the author; link in the comments if anyone wants it.)

**Comentario con el enlace, solo si lo piden:** Here it is: https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-productivity. Free, no account, captures stay on your PC.

---

## Show HN

- **Cuándo:** martes a jueves, entre las 8 y las 10 de la mañana, hora del Pacífico. No el mismo día que Product Hunt ni que Reddit.
- **Reglas:** el enlace principal es el repo (HN prefiere algo que se pueda probar o mirar). El texto es sobrio, sin adjetivos de venta y sin pedir votos, y el autor responde en los comentarios.
- **Enlace principal (URL del post):** https://github.com/omarqui/popete-anotador-capturas
- **Enlace de la Store (en el texto):** https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=hn
- **Adjuntar:** nada (HN no admite imágenes). El README abre con el GIF.

**Title** (máximo 80 caracteres): Show HN: Popete – Mark up a screen capture in place, paste it with notes to AI

**Text:**

> I built Popete because most of my time reporting UI bugs to coding agents went into describing where things were on screen. It's a Windows tray app: Win+Shift+S, mark up the capture where it sits, type a note per mark, and copy the image plus a numbered list of the notes.
>
> Some implementation notes, in case they're interesting:
>
> - Win+Shift+S belongs to Windows, so RegisterHotKey fails. Popete installs a WH_KEYBOARD_LL hook on its own thread (never the UI thread, since every keystroke on the system waits on it), swallows the S, and injects a filler key so releasing Win doesn't open Start. With an elevated window in front the hook can't see the keys, so it falls back to Snipping Tool plus a clipboard listener.
> - The selection snapshots all monitors first, then shows one overlay window per monitor. The editor opens in a transparent, topmost window at exactly the captured pixels (the process is PerMonitorV2, so coordinates are physical pixels).
> - Notes aren't drawn into the image. They're stored as a property on each ink stroke (WPF InkCanvas, ISF) and the numbers are assigned in creation order. Copying puts a PNG and the text of the notes in one clipboard object, so it's up to the target app which one it takes.
> - Captures it copies are fingerprinted (size + SHA-256 of the pixels) before touching the clipboard, so its own clipboard listener doesn't reopen them. Apps like RDP and clipboard managers re-publish images constantly.
>
> It's WPF on .NET 10, distributed as an MSIX through the Microsoft Store (free, no account): https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=hn. Captures stay local; the only network call is the Store update check. Windows only.
>
> Happy to answer questions about the hook or the in-place editor.

---

## X (hilo)

- **Cuándo:** martes o miércoles, entre las 9 y las 11 de la mañana, hora del Este. Fijar el primer post en el perfil esa semana.
- **Adjuntar:** el GIF en el post 1 y `captura-4.png` en el post 3.
- **Enlace:** https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=x (en el último post: X muestra menos los posts con enlace).

**1/4** (con el GIF)
> I used to spend more time describing my screen to AI than fixing the bug.
>
> "Top right, the table, third row… no, the one below."
>
> So I built a way to point at it instead.

**2/4**
> Popete (free, Windows):
>
> Win+Shift+S → the capture stays right where it was
> Draw a box or an arrow → type a note, it gets a number
> Copy → image + numbered notes, ready to paste into your AI chat

**3/4** (con `captura-4.png`)
> The notes aren't drawn on the image. They travel with it as text, so the AI reads "1. why is this charge here?" instead of guessing from pixels.
>
> No account, no AI inside, captures stay on your PC.

**4/4**
> It's on the Microsoft Store: https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=x
>
> Code on GitHub: https://github.com/omarqui/popete-anotador-capturas

---

## LinkedIn

- **Cuándo:** martes a jueves, entre las 8 y las 10 de la mañana, en la zona horaria de la mayoría de los contactos.
- **Adjuntar:** el GIF (LinkedIn lo reproduce) o `captura-1.png`.
- **Enlace:** https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=linkedin (en el post o en el primer comentario; los posts con enlace llegan a menos gente, así que mejor en el comentario).

**Post:**

> Working with AI coding agents, I noticed something odd: fixing a UI bug took less time than explaining where it was.
>
> "The label under the second field, the one that overlaps the button when the window is narrow." Then a follow-up, because the agent picked the wrong field.
>
> So I built Popete, a small free Windows app that lets you point instead of describe. You capture with Win+Shift+S, mark the problem right where it is on screen, and write a short note for each mark. Each mark gets a number, and when you copy, you get the image plus "1. …, 2. …" as text on the clipboard, for ChatGPT, Claude or Copilot (some chats take only the image on paste; then the notes go in with "Copy text").
>
> Before: three paragraphs of directions. After: a box with a 1 on it and one sentence.
>
> It's free, has no account, and the captures never leave your PC. Link in the first comment.
>
> If you also explain screens to AI (or to your team) all day, I'd love to hear how you do it today.

**Primer comentario:** Microsoft Store: https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=linkedin · Website: https://omarqui.github.io/popete-anotador-capturas/en/

---

## Lista de control (revisada en cada post)

| Post | Abre con el problema, en primera persona | Antes y después | ≤ 3 funciones | Gratis y local | Sin hashtags ni emojis | `cid` |
|---|---|---|---|---|---|---|
| r/ChatGPT | sí | sí | 3 | sí | sí | `reddit-chatgpt` |
| r/ClaudeAI | sí | sí (describir → señalar) | 3 pasos | sí | sí | `reddit-claudeai` |
| r/Windows11 | sí | sí (editor + párrafo → en el lugar) | 3 (en el lugar, notas, Alt+`) | sí | sí | `reddit-windows11` |
| r/productivity | sí | sí | 1 (el hábito) | sí, en el comentario | sí | `reddit-productivity` |
| Show HN | sí | sí | técnicas, no de venta | sí | sí | `hn` (repo como URL) |
| X | sí | sí | 3 pasos | sí | sí | `x` |
| LinkedIn | sí | sí | 3 pasos | sí | sí | `linkedin` |
