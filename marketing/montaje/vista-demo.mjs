// Renderiza las pantallas de demostración (marketing/demo) a salida/vista/<pagina>-<lang>.png, para
// revisarlas antes de grabar las tomas:  node montaje/vista-demo.mjs [es|en]
import { chromium } from 'playwright-core';
import { pathToFileURL, fileURLToPath } from 'node:url';
import fs from 'node:fs';
import path from 'node:path';

const raiz = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const lang = process.argv[2] === 'en' ? 'en' : 'es';
const salida = path.join(raiz, 'salida', 'vista');
fs.mkdirSync(salida, { recursive: true });
const browser = await chromium.launch({ channel: 'msedge' });
const page = await browser.newPage({ viewport: { width: 1920, height: 1080 } });
for (const n of ['factura', 'tablero', 'registro', 'chat']) {
  await page.goto(pathToFileURL(path.join(raiz, 'demo', n + '.html')).href + '?lang=' + lang);
  await page.screenshot({ path: path.join(salida, `${n}-${lang}.png`) });
  console.log(path.join(salida, `${n}-${lang}.png`));
}
await browser.close();
