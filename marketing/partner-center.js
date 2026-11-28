// Ayudantes para cargar la ficha en Partner Center desde Claude in Chrome (skill actualizar-ficha-store).
// Se pega entero en javascript_tool, en la página «Store listing» del idioma (queda en window.PC
// hasta que la página navega), y después se llama, por ejemplo:  await PC.textos('es')
//
// Necesita el servidor local con la carpeta de salida:
//   node tools/servir-paquete.mjs artifacts/msix/<paquete>.msix --carpeta marketing/salida
// que sirve /archivos/ficha-<lang>/... (imágenes, tráiler) y /archivos/subir/ficha-<lang>.json
// (textos, de `node marketing/montaje/ficha-json.mjs`).
//
// Trampas que esto ya resuelve (2026-11-28):
// - Los campos son Angular: el valor se pone con el setter nativo y eventos input/change/blur.
// - Cada imagen tiene su <input type=file>; si se elige por índice, al cambiar la grilla las subidas
//   caen en otra captura, en Xbox o en «Poster art» (error de tamaño). Se usa el último input del
//   panel Desktop solo si su tarjeta no tiene imagen, y se espera a que suba el contador «Desktop (N)».
// - javascript_tool corta a los 45 s: lo largo (capturas) corre en segundo plano; mirar PC.log.
// - La miniatura del tráiler no toma el archivo si se pone junto con el video: se reintenta, y
//   exige título («Thumbnail caption is required»).
(() => {
  const BASE = 'http://127.0.0.1:8765';
  const wait = ms => new Promise(r => setTimeout(r, ms));
  const json = async lang => (await fetch(`${BASE}/archivos/subir/ficha-${lang}.json`)).json();
  const set = (el, v) => {
    const proto = el.tagName === 'TEXTAREA' ? HTMLTextAreaElement.prototype : HTMLInputElement.prototype;
    Object.getOwnPropertyDescriptor(proto, 'value').set.call(el, v);
    for (const t of ['input', 'change', 'blur']) el.dispatchEvent(new Event(t, { bubbles: true }));
  };
  const put = async (input, url, name, type) => {
    const blob = await (await fetch(url)).blob();
    const dt = new DataTransfer();
    dt.items.add(new File([blob], name, { type, lastModified: Date.now() }));
    input.files = dt.files;
    input.dispatchEvent(new Event('change', { bubbles: true }));
    return blob.size;
  };
  const tarjeta = (el, niveles = 3) => { let p = el; for (let d = 0; d < niveles && p; d++) p = p.parentElement; return p; };
  const desktop = () => document.querySelector('[role=tabpanel][aria-labelledby=tab-0]');
  const cuenta = () => +(/\((\d+)\)/.exec(document.getElementById('tab-0')?.textContent || '') || [0, 0])[1];
  const ok = () => [...document.querySelectorAll('button')].find(b => b.textContent.trim() === 'OK' && b.offsetParent);
  const leyenda = async (enlace, texto) => {
    enlace.click(); await wait(1200);
    set(document.getElementById('captionTextArea'), texto); await wait(300);
    ok().click(); await wait(1200);
  };
  const enlaceLeyenda = raiz => [...raiz.querySelectorAll('*')].find(e => e.children.length === 0 && e.textContent.trim() === 'Add image caption');

  window.PC = {
    log: [],

    /** Descripción, novedades (texto dado, o novedades.txt del servidor), descripción corta y características. */
    async textos(lang, novedades) {
      const f = await json(lang);
      const notas = novedades ?? await (await fetch(`${BASE}/novedades.txt`)).text();
      set(document.getElementById('description-required'), f.desc);
      set(document.getElementById('releaseNotes'), notas);
      set(document.getElementById('shortDescription'), f.corta);
      const mas = () => [...document.querySelectorAll('*')].find(e => e.children.length === 0 && e.textContent.trim() === 'Add more' && e.offsetParent);
      while (document.querySelectorAll('input[id^=feature-]').length < f.carac.length) { mas().click(); await wait(250); }
      const feats = [...document.querySelectorAll('input[id^=feature-]')];
      feats.forEach((e, k) => set(e, f.carac[k] ?? ''));
      return `${f.nombre}: desc ${f.desc.length}, corta ${f.corta.length}, ${f.carac.length} características (${feats.length} campos; los vacíos sobran: bórralos con Delete)`;
    },

    /** Sube las capturas desde..hasta al panel Desktop, de a una. Corre en segundo plano: mirar PC.log. */
    capturas(lang, desde = 1, hasta = 8) {
      this.log = [`inicio: Desktop (${cuenta()})`];
      (async () => {
        for (let n = desde; n <= hasta; n++) {
          const antes = cuenta();
          let input = null;
          for (let k = 0; k < 40 && !input; k++) {
            const ins = [...desktop().querySelectorAll('input[type=file]')];
            const ultimo = ins[ins.length - 1];
            if (ultimo && !tarjeta(ultimo).querySelector('img')) input = ultimo; else await wait(500);
          }
          if (!input) { this.log.push(`${n}: no apareció la tarjeta +`); return; }
          await put(input, `${BASE}/archivos/ficha-${lang}/captura-${n}.png`, `popete-${lang}-${n}.png`, 'image/png');
          for (let k = 0; k < 80 && cuenta() === antes; k++) await wait(500);
          await wait(2000);
          this.log.push(`${n}: Desktop (${cuenta()})`);
        }
        this.log.push('listo');
      })();
      return 'subiendo en segundo plano: mirar PC.log';
    },

    /** Leyenda de cada captura (en orden) y reintento de las que quedaron sin poner. */
    async leyendas(lang) {
      const f = await json(lang);
      for (let vuelta = 0; vuelta < 2; vuelta++) {
        const imgs = [...desktop().querySelectorAll('img')].filter(i => i.alt === 'listing-screenshot-image');
        for (let k = 0; k < imgs.length && k < f.leyendas.length; k++) {
          let p = imgs[k]; while (p && !enlaceLeyenda(p) && !/:/.test(p.innerText || '')) p = p.parentElement;
          const e = p && enlaceLeyenda(p);
          if (e) await leyenda(e, f.leyendas[k]);
        }
      }
      return desktop().innerText.split('\n').filter(s => s.trim()).slice(0, f.leyendas.length).map(s => s.slice(0, 50)).join('\n');
    },

    /** Arte 16:9 («Super hero art», sin texto): hace falta para que el tráiler salga arriba. */
    async arte(lang) {
      const input = [...document.querySelectorAll('input[type=file]')].find(i => {
        for (let d = 1; d <= 6; d++) { const t = (tarjeta(i, d)?.innerText || '').trim(); if (t.replace(/\s+/g, '').length > 8) return /^16:9 Super hero art/.test(t); }
        return false;
      });
      await put(input, `${BASE}/archivos/ficha-${lang}/arte-16x9.png`, `popete-arte-16x9-${lang}.png`, 'image/png');
      await wait(6000);
      return `arte cargado: ${!!tarjeta(input, 6).querySelector('img')}`;
    },

    /** Con el panel «Upload trailer» abierto (botón Upload de Trailers): video, miniatura y su título. */
    async trailer(lang, titulo) {
      await put(document.getElementById('video-upload-input'), `${BASE}/archivos/ficha-${lang}/trailer.mp4`, `popete-trailer-${lang}.mp4`, 'video/mp4');
      await wait(12000);
      const miniatura = () => [...document.querySelectorAll('input[type=file]')].map(i => [i, tarjeta(i, 4)]).find(([, p]) => /Thumbnail/.test(p?.innerText || ''));
      for (let intento = 0; intento < 3; intento++) {
        const [input, p] = miniatura();
        if (p.querySelector('img')) break;
        await put(input, `${BASE}/archivos/ficha-${lang}/miniatura.png`, `popete-miniatura-${lang}.png`, 'image/png');
        await wait(5000);
      }
      const [, p] = miniatura();
      const e = enlaceLeyenda(p);
      if (e) await leyenda(e, titulo);
      return `miniatura: ${!!p.querySelector('img')}; después cerrar el panel (×) y elegir el tráiler en «Choose a trailer to play at the top»`;
    },

    /** Lo que quedó en la página, para comprobar antes y después de Save. */
    estado() {
      const v = id => document.getElementById(id)?.value ?? '';
      return JSON.stringify({
        nombre: document.getElementById('reservedTitleSelect')?.value,
        desc: v('description-required').slice(0, 40), novedades: v('releaseNotes').slice(0, 32), corta: v('shortDescription').slice(0, 40),
        caracteristicas: document.querySelectorAll('input[id^=feature-]').length,
        capturas: document.getElementById('tab-0')?.textContent.trim(), xbox: document.getElementById('tab-1')?.textContent.trim(),
        claves: document.querySelector('#search-terms he-select')?.value
      }, null, 1);
    }
  };
  return 'PC listo: textos, capturas, leyendas, arte, trailer, estado';
})();
