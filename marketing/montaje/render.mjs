// Genera el material de la ficha a partir de las tomas (marketing\tomas\Grabar.ps1):
//   node montaje/render.mjs es fotos      → salida/ficha-es/captura-1..8.png, arte-16x9.png, miniatura.png
//   node montaje/render.mjs es video      → salida/ficha-es/trailer.mp4 (1920×1080, 30 fps, H.264 High + AAC de salida/audio-es.wav, o mudo si no está)
//   node montaje/render.mjs es vista 5 12 → salida/vista/cuadro-es-5.png… (cuadros sueltos del tráiler)
//   node montaje/render.mjs es producthunt → salida/ficha-es/producthunt-1..6.png (1270×760) y producthunt-miniatura.png (240×240)
// Usa el Edge instalado (playwright-core) y ffmpeg del PATH.
import { chromium } from 'playwright-core';
import { spawn, spawnSync } from 'node:child_process';
import { pathToFileURL, fileURLToPath } from 'node:url';
import fs from 'node:fs';
import path from 'node:path';

const raiz = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const [lang = 'es', modo = 'fotos', ...resto] = process.argv.slice(2);
const tomas = path.join(raiz, 'salida', `tomas-${lang}`);
const destino = path.join(raiz, 'salida', `ficha-${lang}`);
fs.mkdirSync(destino, { recursive: true });
const FPS = 30;

// Las grabaciones (mkv, yuv444) pasan a mp4 con todos los cuadros clave: así el navegador busca exacto.
function prepararTomas() {
  for (const f of fs.readdirSync(tomas).filter(f => f.endsWith('.mkv'))) {
    const mp4 = path.join(tomas, f.replace('.mkv', '.mp4'));
    if (fs.existsSync(mp4) && fs.statSync(mp4).mtimeMs > fs.statSync(path.join(tomas, f)).mtimeMs) continue;
    console.log('preparando', f);
    const r = spawnSync('ffmpeg', ['-y', '-v', 'error', '-i', path.join(tomas, f), '-an', '-c:v', 'libx264', '-preset', 'fast',
      '-crf', '12', '-g', '1', '-pix_fmt', 'yuv420p', mp4], { stdio: 'inherit' });
    if (r.status) throw new Error('ffmpeg falló con ' + f);
  }
}

const browser = await chromium.launch({ channel: 'msedge', args: ['--autoplay-policy=no-user-gesture-required'] });
const page = await browser.newPage({ viewport: modo === 'producthunt' ? { width: 1270, height: 760 } : { width: 1920, height: 1080 } });
page.on('pageerror', e => console.error('error en la página:', e.message));
const url = pathToFileURL(path.join(raiz, 'montaje', 'montaje.html')).href + `?lang=${lang}`;

async function abrir(m, n) {
  await page.goto(url);
  await page.evaluate(([m, n]) => window.montar(m, n), [m, n]);
}

if (modo === 'fotos') {
  for (let n = 1; n <= 8; n++) {
    await abrir('foto', n);
    await page.screenshot({ path: path.join(destino, `captura-${n}.png`) });
    console.log('captura', n);
  }
  await abrir('arte'); await page.screenshot({ path: path.join(destino, 'arte-16x9.png') });
  await abrir('miniatura'); await page.screenshot({ path: path.join(destino, 'miniatura.png') });
} else if (modo === 'producthunt') {
  // La galería de Product Hunt: las 6 primeras imágenes de la ficha (sin pestañas ni privacidad) a 1270×760.
  for (let n = 1; n <= 6; n++) {
    await abrir('foto', n);
    await page.screenshot({ path: path.join(destino, `producthunt-${n}.png`) });
    console.log('producthunt', n);
  }
  await page.setViewportSize({ width: 240, height: 240 });
  await abrir('icono');
  await page.screenshot({ path: path.join(destino, 'producthunt-miniatura.png') });
} else if (modo === 'vista') {
  prepararTomas();
  await abrir('video');
  for (const t of resto.map(Number)) {
    await page.evaluate(t => window.cuadro(t), t);
    await page.screenshot({ path: path.join(raiz, 'salida', 'vista', `cuadro-${lang}-${t}.png`) });
  }
} else if (modo === 'video') {
  prepararTomas();
  await abrir('video');
  const dur = await page.evaluate(() => window.DURACION);
  const salida = path.join(destino, 'trailer.mp4');
  // El audio sale de audio/mezclar.mjs (salida/audio-<lang>.wav); sin él, una pista muda.
  const audio = path.join(raiz, 'salida', `audio-${lang}.wav`);
  const entradaAudio = fs.existsSync(audio) ? ['-i', audio] : ['-f', 'lavfi', '-i', 'anullsrc=r=48000:cl=stereo'];
  console.log(fs.existsSync(audio) ? `audio: ${audio}` : 'sin salida/audio-' + lang + '.wav: pista muda (node audio/mezclar.mjs ' + lang + ')');
  const ff = spawn('ffmpeg', ['-y', '-v', 'error',
    '-f', 'image2pipe', '-framerate', String(FPS), '-c:v', 'png', '-i', '-',
    ...entradaAudio,
    '-map', '0:v', '-map', '1:a', '-af', 'apad', '-t', String(dur),
    '-c:v', 'libx264', '-profile:v', 'high', '-preset', 'slow', '-crf', '16', '-pix_fmt', 'yuv420p', '-r', String(FPS),
    '-c:a', 'aac', '-b:a', '192k', '-ar', '48000', '-movflags', '+faststart', salida], { stdio: ['pipe', 'inherit', 'inherit'] });
  const total = Math.round(dur * FPS);
  for (let k = 0; k < total; k++) {
    await page.evaluate(t => window.cuadro(t), k / FPS);
    const png = await page.screenshot({ type: 'png' });
    if (!ff.stdin.write(png)) await new Promise(r => ff.stdin.once('drain', r));
    if (k % 90 === 0) console.log(`cuadro ${k}/${total}`);
  }
  ff.stdin.end();
  await new Promise(r => ff.on('close', r));
  console.log('listo', salida);
}
await browser.close();
