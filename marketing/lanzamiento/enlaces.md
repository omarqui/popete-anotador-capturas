# Enlaces con campaña

Cada lugar donde se comparte Popete lleva su propio enlace a la Store, con un `cid` (campaign ID) distinto. Así Partner Center dice de dónde llegó cada instalación. No cambian nada para quien hace clic: abren la misma página de la Store.

Formato: la dirección de la Store (`https://apps.microsoft.com/detail/9N90ZWQLXHZ0`) más `?cid=<canal>`.

| Canal | Dónde se usa | Enlace |
|---|---|---|
| `web-es` | Página web en español (`sitio/index.html`) | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=web-es |
| `web-en` | Página web en inglés (`sitio/en/index.html`) | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=web-en |
| `readme` | `README.md` y `README.es.md` del repo | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=readme |
| `producthunt` | Ficha y primer comentario de Product Hunt | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=producthunt |
| `hn` | Show HN (en el texto; el enlace principal es el repo) | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=hn |
| `reddit-chatgpt` | Post en r/ChatGPT | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-chatgpt |
| `reddit-claudeai` | Post en r/ClaudeAI | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-claudeai |
| `reddit-windows11` | Post en r/Windows11 | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-windows11 |
| `reddit-productivity` | Post en r/productivity | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=reddit-productivity |
| `x` | Hilos en X (español e inglés) | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=x |
| `linkedin` | Posts en LinkedIn (español e inglés) | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=linkedin |
| `github-release` | Notas de los Releases del repo | https://apps.microsoft.com/detail/9N90ZWQLXHZ0?cid=github-release |

Las comunidades en español que no tienen canal propio (r/programacion, r/devsarg, Telegram, Discord) pueden usar uno nuevo con el mismo formato, por ejemplo `cid=reddit-programacion` o `cid=telegram`. Basta con anotarlo en esta tabla para no repetirlo.

## Ver los resultados

1. Partner Center › el producto (Store ID `9N90ZWQLXHZ0`) › **Analytics** › **Acquisitions**.
2. En el embudo y en las tablas, ver o filtrar por **Campaign ID**: cada `cid` aparece como una fila con sus visitas a la página y sus adquisiciones.
3. Un `cid` nuevo aparece recién un día después de la primera instalación que llega por él (los datos de Analytics se actualizan una vez por día). Los clics que no terminan en instalación cuentan como visitas a la página.

Conviene mirarlo a la semana del lanzamiento y comparar canales por adquisiciones, no por visitas.
