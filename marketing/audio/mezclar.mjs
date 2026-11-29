// Mezcla el audio del tráiler según audio/pista.json (voz del idioma + efectos + música):
//   node audio/mezclar.mjs es   → salida/audio-es.wav (48 kHz, −16 LUFS, la duración exacta del tráiler)
// Si ya existe salida/ficha-es/trailer.mp4, le cambia el audio sin volver a codificar el video
// (segundos, en lugar de los minutos de render.mjs). render.mjs video también usa salida/audio-<lang>.wav.
// Los audios están en audio/crudos, fuera de git (ver audio/README.md). Usa ffmpeg y ffprobe del PATH.
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import fs from 'node:fs';
import path from 'node:path';

const raiz = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const crudos = path.join(raiz, 'audio', 'crudos');
const [lang = 'es'] = process.argv.slice(2);
const pista = JSON.parse(fs.readFileSync(path.join(raiz, 'audio', 'pista.json'), 'utf8'));
const voz = pista.voz[lang];
if (!voz) throw new Error(`pista.json no tiene voz para «${lang}»`);
const dur = pista.duracion;

function archivo(rel) {
  const f = path.join(crudos, rel);
  if (!fs.existsSync(f)) throw new Error(`Falta ${f} (ver audio/README.md)`);
  return f;
}
// Pico del archivo en dB: los efectos vienen a niveles muy distintos (el teclado, a −24 dB), así que
// cada uno se lleva a 0 dB de pico y después se le aplica su «volumen» de pista.json.
function pico(f) {
  const r = spawnSync('ffmpeg', ['-v', 'info', '-i', f, '-af', 'volumedetect', '-f', 'null', '-'], { encoding: 'utf8' });
  return Number(/max_volume: (-?[\d.]+) dB/.exec(r.stderr)[1]);
}
function duracion(f) {
  const r = spawnSync('ffprobe', ['-v', 'error', '-show_entries', 'format=duration', '-of', 'csv=p=0', f], { encoding: 'utf8' });
  return Number(r.stdout.trim());
}

// Las voces no se pisan entre sí ni pasan del final.
voz.forEach((v, i) => {
  const fin = v.t + duracion(archivo(v.archivo));
  const sig = i + 1 < voz.length ? voz[i + 1].t : dur;
  if (fin > sig + 0.05) console.warn(`aviso: ${v.archivo} termina en ${fin.toFixed(2)} s y lo siguiente empieza en ${sig} s`);
});

const entradas = [], filtros = [];
const fmt = 'aformat=sample_fmts=fltp:sample_rates=48000:channel_layouts=stereo';
const ms = t => Math.round(t * 1000);
const entrada = rel => { entradas.push('-i', archivo(rel)); return entradas.length / 2 - 1; };

const m = pista.musica;
const im = entrada(m.archivo);
filtros.push(`[${im}:a]${fmt},atrim=0:${dur},volume=${m.volumen}dB,afade=t=in:d=${m.fundidoEntrada},` +
  `afade=t=out:st=${(dur - m.fundidoSalida).toFixed(2)}:d=${m.fundidoSalida}[m0]`);

pista.efectos.forEach((e, k) => {
  const i = entrada(e.archivo);
  // El efecto empieza donde empieza el sonido (se le quita el silencio del principio).
  filtros.push(`[${i}:a]${fmt},silenceremove=start_periods=1:start_threshold=-50dB,atrim=0:${e.dur},` +
    `afade=t=out:st=${Math.max(0, e.dur - 0.15).toFixed(2)}:d=0.15,volume=${(e.volumen - pico(archivo(e.archivo))).toFixed(1)}dB,adelay=${ms(e.t)}:all=1[e${k}]`);
});
voz.forEach((v, k) => {
  const i = entrada(v.archivo);
  filtros.push(`[${i}:a]${fmt},adelay=${ms(v.t)}:all=1[v${k}]`);
});

filtros.push(`${voz.map((_, k) => `[v${k}]`).join('')}amix=inputs=${voz.length}:normalize=0,asplit=2[voz][vozsc]`);
filtros.push(`${pista.efectos.map((_, k) => `[e${k}]`).join('')}amix=inputs=${pista.efectos.length}:normalize=0[fx]`);
// La música baja sola mientras habla la voz.
filtros.push(m.bajoVoz ? '[m0][vozsc]sidechaincompress=threshold=0.02:ratio=5:attack=30:release=350[mus]' : '[m0]anull[mus]');
if (!m.bajoVoz) filtros.push('[vozsc]anullsink');
filtros.push(`[voz][fx][mus]amix=inputs=3:normalize=0,apad=whole_dur=${dur},atrim=0:${dur}[out]`);

// Volumen final en dos pasos: la mezcla sin tocar se mide (loudness integrado) y después se le aplica una
// sola ganancia fija más un limitador. Un loudnorm de una pasada renivela con el tiempo: inflaba la música
// en los huecos entre frases y el «volumen» de pista.json casi no se notaba.
const wav = path.join(raiz, 'salida', `audio-${lang}.wav`);
const crudo = wav.replace(/\.wav$/, '.sin-nivelar.wav');
fs.mkdirSync(path.dirname(wav), { recursive: true });
let r = spawnSync('ffmpeg', ['-y', '-v', 'error', ...entradas, '-filter_complex', filtros.join(';'), '-map', '[out]',
  '-ar', '48000', '-c:a', 'pcm_f32le', crudo], { stdio: 'inherit' });
if (r.status) throw new Error('ffmpeg falló al mezclar');
r = spawnSync('ffmpeg', ['-v', 'info', '-i', crudo, '-af', 'ebur128=framelog=quiet', '-f', 'null', '-'], { encoding: 'utf8' });
const medido = Number(/I:\s+(-?[\d.]+) LUFS/.exec(r.stderr.slice(r.stderr.lastIndexOf('Summary')))[1]);
const ganancia = pista.loudness - medido;
r = spawnSync('ffmpeg', ['-y', '-v', 'error', '-i', crudo, '-af',
  `volume=${ganancia.toFixed(2)}dB,alimiter=limit=0.84:attack=2:release=50:level=disabled`,
  '-ar', '48000', '-c:a', 'pcm_s16le', wav], { stdio: 'inherit' });
if (r.status) throw new Error('ffmpeg falló al nivelar');
fs.rmSync(crudo);
console.log(`listo ${wav} (mezcla a ${medido} LUFS, +${ganancia.toFixed(1)} dB)`);

const video = path.join(raiz, 'salida', `ficha-${lang}`, 'trailer.mp4');
if (fs.existsSync(video)) {
  const tmp = video.replace(/\.mp4$/, '.tmp.mp4');
  r = spawnSync('ffmpeg', ['-y', '-v', 'error', '-i', video, '-i', wav, '-map', '0:v', '-map', '1:a', '-c:v', 'copy',
    '-c:a', 'aac', '-b:a', '192k', '-ar', '48000', '-t', String(dur), '-movflags', '+faststart', tmp], { stdio: 'inherit' });
  if (r.status) throw new Error('ffmpeg falló al poner el audio en el tráiler');
  fs.renameSync(tmp, video);
  console.log('audio nuevo en', video);
}
