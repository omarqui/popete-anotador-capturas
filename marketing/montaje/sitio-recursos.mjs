// Recursos de la página web (sitio/) a partir de la ficha y las tomas:
//   node montaje/sitio-recursos.mjs es|en|todo
// Por idioma, en sitio/recursos/<lang>/: trailer.mp4, miniatura.png (1920×1080), og.png (1200×630, para
// la vista previa al compartir), toma-1..8.webp (las tomas de las 8 capturas de la ficha, con su recorte
// pero sin titular ni fondo: la página pone sus propios títulos) y popete.gif (el GIF del README, que
// también queda en salida/popete-<lang>.gif y en docs/ para los README). Además copia el ícono a sitio/recursos/popete.svg.
// Antes: node montaje/render.mjs <lang> fotos y video. Después de regrabar las tomas, volver a correrlo.
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import fs from 'node:fs';
import path from 'node:path';

const raiz = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const repo = path.resolve(raiz, '..');
const recursos = path.join(repo, 'sitio', 'recursos');
const arg = process.argv[2] ?? 'todo';
const idiomas = arg === 'todo' ? ['es', 'en'] : [arg];
if (!idiomas.every(l => l === 'es' || l === 'en')) throw new Error('Uso: node montaje/sitio-recursos.mjs es|en|todo');

// El GIF: de factura.mkv, desde que se dibuja el rectángulo hasta que se cierra la tarjeta de la idea 1,
// con el mismo recorte que el tráiler (ESCENAS en montaje.js). Si cambia el guion, revisar estos tiempos.
const GIF = { desde: 9.3, dura: 7.5, recorte: [225, 83, 1690, 845] };
// Mismas tomas y recortes que FOTOS en montaje.js (si cambian allí, cambiarlos aquí).
const TOMAS = [
  ['factura', [225, 139, 1690, 750]],
  ['factura-idea1', [240, 139, 1440, 770]],
  ['tablero-idea', [440, 143, 1110, 790]],
  ['chat', [650, 240, 900, 680]],
  ['historial', [190, 101, 1540, 830]],
  ['paleta', [300, 143, 1250, 790]],
  ['pestanas', [0, 0, 1920, 920]],
  ['registro', [1080, 150, 820, 760]]
];
const MAX_GIF = 5_000_000; // GitHub no muestra bien un GIF más pesado en el README.

function ffmpeg(...args) {
  const r = spawnSync('ffmpeg', ['-y', '-v', 'error', ...args], { stdio: 'inherit' });
  if (r.error || r.status !== 0) throw new Error('ffmpeg falló: ' + (r.error?.message ?? args.join(' ')));
}

function gif(entrada, salida, fps, ancho) {
  const [x, y, w, h] = GIF.recorte;
  const filtro = `fps=${fps},crop=${w}:${h}:${x}:${y},scale=${ancho}:-1:flags=lanczos,split[a][b];` +
    `[a]palettegen=max_colors=128:stats_mode=diff[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle`;
  ffmpeg('-ss', String(GIF.desde), '-t', String(GIF.dura), '-i', entrada, '-filter_complex', filtro, '-loop', '0', salida);
  return fs.statSync(salida).size;
}

fs.mkdirSync(recursos, { recursive: true });
fs.copyFileSync(path.join(repo, 'assets', 'popete.svg'), path.join(recursos, 'popete.svg'));

for (const lang of idiomas) {
  const ficha = path.join(raiz, 'salida', `ficha-${lang}`);
  const tomas = path.join(raiz, 'salida', `tomas-${lang}`);
  const dest = path.join(recursos, lang);
  fs.mkdirSync(dest, { recursive: true });

  for (const f of ['trailer.mp4', 'miniatura.png']) {
    const origen = path.join(ficha, f);
    if (!fs.existsSync(origen)) throw new Error(`Falta ${origen}: correr antes render.mjs ${lang} fotos y video`);
    fs.copyFileSync(origen, path.join(dest, f));
  }

  // 1920×1080 → 1200×675 y se corta a 630 de alto (casi todo lo que sobra es el fondo de abajo).
  ffmpeg('-i', path.join(ficha, 'miniatura.png'), '-vf', 'scale=1200:675:flags=lanczos,crop=1200:630:0:15',
    path.join(dest, 'og.png'));

  TOMAS.forEach(([toma, [x, y, w, h]], i) => {
    ffmpeg('-i', path.join(tomas, `${toma}.png`), '-vf', `crop=${w}:${h}:${x}:${y},scale='min(1600,iw)':-2:flags=lanczos`,
      '-c:v', 'libwebp', '-quality', '85', path.join(dest, `toma-${i + 1}.webp`));
  });
  for (const viejo of fs.readdirSync(dest).filter(f => /^captura-\d\.webp$/.test(f))) fs.rmSync(path.join(dest, viejo));

  const salidaGif = path.join(dest, 'popete.gif');
  let peso = gif(path.join(tomas, 'factura.mkv'), salidaGif, 12, 960);
  if (peso > MAX_GIF) peso = gif(path.join(tomas, 'factura.mkv'), salidaGif, 10, 800);
  if (peso > MAX_GIF) throw new Error(`popete.gif pesa ${peso} bytes (máximo ${MAX_GIF})`);
  fs.copyFileSync(salidaGif, path.join(raiz, 'salida', `popete-${lang}.gif`));
  // El del README: docs/popete.gif (inglés, README.md) y docs/popete-es.gif (README.es.md).
  fs.copyFileSync(salidaGif, path.join(repo, 'docs', lang === 'en' ? 'popete.gif' : 'popete-es.gif'));
  console.log(`${lang}: listo (GIF de ${(peso / 1e6).toFixed(2)} MB)`);
}
