// Motor del montaje: arma las imágenes de la ficha y cada cuadro del tráiler a partir de las
// tomas reales (marketing\salida\tomas-<lang>). Lo maneja render.mjs con:
//   montar('foto', n) · montar('arte') · montar('miniatura') · montar('icono') · await cuadro(t)
const P = new URLSearchParams(location.search);
const LANG = P.get('lang') === 'en' ? 'en' : 'es';
const T = window.TEXTOS[LANG];
const TOMAS = `../salida/tomas-${LANG}/`;
const ICONO = '../../assets/popete.svg';
const escena = document.getElementById('escena');

// Lienzo lógico de 1920 de ancho; el alto sigue la proporción del viewport (la ficha: 1920×1080; la galería
// de Product Hunt: 1270×760 → 1920×1149) y el zoom lo lleva al tamaño real de la ventana.
const ANCHO = 1920, ALTO = Math.round(ANCHO * innerHeight / innerWidth);
if (innerWidth !== ANCHO || ALTO !== 1080) {
  document.documentElement.style.zoom = innerWidth / ANCHO;
  for (const e of [document.documentElement, document.body]) e.style.height = ALTO + 'px';
}

const resaltar = s => s.replace(/\*\*(.+?)\*\*/g, '<b>$1</b>');
const clamp = (v, a = 0, b = 1) => Math.min(b, Math.max(a, v));
const suave = x => { x = clamp(x); return x * x * (3 - 2 * x); };
function el(tag, cls, html) { const e = document.createElement(tag); if (cls) e.className = cls; if (html != null) e.innerHTML = html; return e; }

// Un marco con un recorte [x, y, ancho, alto] de una toma (img o video), escalado para caber en la caja dada.
function marco(media, recorte, caja, opciones = {}) {
  const [x, y, w, h] = recorte;
  const escala = Math.min(caja.w / w, caja.h / h, opciones.maxEscala ?? 1.08);
  const W = Math.round(w * escala), H = Math.round(h * escala);
  const m = el('div', 'marco');
  m.style.width = W + 'px'; m.style.height = H + 'px';
  m.style.left = Math.round(caja.x + (caja.w - W) / 2) + 'px';
  m.style.top = Math.round(caja.y + (opciones.arriba ? 0 : (caja.h - H) / 2)) + 'px';
  media.style.transform = `translate(${-x * escala}px, ${-y * escala}px) scale(${escala})`;
  m.appendChild(media);
  // Parches: tapan la marca de agua de Windows sobre fondo liso (coordenadas de la toma).
  for (const [px, py, pw, ph, color] of opciones.parches || []) {
    const p = el('div', 'parche');
    Object.assign(p.style, { left: (px - x) * escala + 'px', top: (py - y) * escala + 'px', width: pw * escala + 'px', height: ph * escala + 'px', background: color });
    m.appendChild(p);
  }
  return m;
}
function imagen(nombre) { const i = new Image(); i.src = TOMAS + nombre + '.png'; return i; }
function marcaChica() { return el('div', 'marca', `<img src="${ICONO}">${T.nombre}`); }

// ---------- Imágenes de la ficha ----------
const FOTOS = [
  { toma: 'factura', recorte: [225, 139, 1690, 750], burbuja: true },
  { toma: 'factura-idea1', recorte: [240, 139, 1440, 770] },
  { toma: 'tablero-idea', recorte: [440, 143, 1110, 790] },
  { toma: 'chat', recorte: [650, 240, 900, 680] },
  { toma: 'historial', recorte: [190, 101, 1540, 830] },
  { toma: 'paleta', recorte: [300, 143, 1250, 790] },
  { toma: 'pestanas', recorte: [0, 0, 1920, 920] },
  { toma: 'registro', recorte: [1080, 150, 820, 760] }
];
const CAJA_FOTO = { x: 110, y: 228, w: 1700, h: ALTO - 268 }; // 812 en la ficha

function montarFoto(n) {
  const f = FOTOS[n - 1], [titulo, sub] = T.fotos[n - 1];
  const g = el('div', 'grupo'); g.style.opacity = 1;
  g.appendChild(el('div', 'titulo foto', resaltar(titulo)));
  g.appendChild(el('div', 'sub', sub));
  if (f.burbuja) {
    const extra = Math.round((ALTO - 1080) / 2); // centrado si el lienzo es más alto que la ficha
    g.appendChild(marco(imagen(f.toma), f.recorte, { x: 70, y: 236 + extra, w: 1440, h: 800 }, { arriba: true }));
    g.appendChild(burbuja({ x: 1190, y: 520 + extra, w: 660 }));
  } else {
    g.appendChild(marco(imagen(f.toma), f.recorte, CAJA_FOTO, { arriba: true }));
  }
  escena.replaceChildren(g);
}

// El mensaje del chat (imagen + notas) recortado de la toma del chat, como tarjeta flotante.
function burbuja(caja) {
  const [x, y, w, h] = [890, 262, 640, 410];
  const e = caja.w / w;
  const b = el('div', 'burbuja');
  Object.assign(b.style, { left: caja.x + 'px', top: caja.y + 'px', width: caja.w + 'px', height: Math.round(h * e) + 'px' });
  const i = imagen('chat');
  i.style.transform = `translate(${-x * e}px, ${-y * e}px) scale(${e})`;
  b.appendChild(i);
  return b;
}

// Arte 16:9 sin texto (aparece arriba de la ficha después del tráiler) y miniatura del tráiler.
function montarArte(conTitulo) {
  document.body.classList.add('arte');
  const g = el('div', 'grupo'); g.style.opacity = 1;
  if (conTitulo) {
    g.appendChild(el('div', 'titulo foto', resaltar(T.fotos[0][0])));
    g.appendChild(el('div', 'sub', T.fotos[0][1]));
  }
  const y = conTitulo ? 236 : 210;
  g.appendChild(marco(imagen('factura'), [225, 139, 1690, 750], { x: 80, y, w: 1440, h: 800 }, { arriba: true }));
  g.appendChild(burbuja({ x: 1180, y: y + 290, w: 680 }));
  escena.replaceChildren(g);
}

// Solo el ícono sobre el fondo de la marca (miniatura de Product Hunt, 240×240).
function montarIcono() {
  const g = el('div', 'grupo'); g.style.opacity = 1;
  const i = new Image(); i.src = ICONO;
  const lado = Math.round(ANCHO * 0.68);
  Object.assign(i.style, { position: 'absolute', width: lado + 'px', height: lado + 'px',
    left: (ANCHO - lado) / 2 + 'px', top: (ALTO - lado) / 2 + 'px', filter: 'drop-shadow(0 60px 120px rgba(0,0,0,.5))' });
  g.appendChild(i);
  escena.replaceChildren(g);
}

// ---------- Tráiler ----------
const ESCENAS = [
  { tipo: 'gancho', ini: 0, fin: 3.8 },
  { tipo: 'titulo', ini: 3.8, fin: 5.4 },
  { tipo: 'clip', toma: 'factura', desde: 1.6, vel: 1.6, ini: 5.4, fin: 8.6, recorte: [225, 83, 1690, 845], texto: 'c1' },
  { tipo: 'clip', toma: 'factura', desde: 7.0, vel: 2.0, ini: 8.6, fin: 20.4, recorte: [225, 83, 1690, 845], texto: 'c2' },
  { tipo: 'clip', toma: 'chat', desde: 0.3, vel: 1.7, ini: 20.4, fin: 28.8, recorte: [300, 170, 1600, 880], texto: 'c3', parches: [[1546, 924, 310, 70, '#fbfbfa']] },
  { tipo: 'clip', toma: 'historial', desde: 0.2, vel: 1.4, ini: 28.8, fin: 33.4, recorte: [190, 101, 1540, 830], texto: 'c4' },
  { tipo: 'clip', toma: 'paleta', desde: 6.6, vel: 1.5, ini: 33.4, fin: 37.8, recorte: [300, 143, 1250, 790], texto: 'c5' },
  { tipo: 'fin', ini: 37.8, fin: 43.5 }
];
const DURACION = ESCENAS[ESCENAS.length - 1].fin;
const FUNDIDO = 0.35;
const CAJA_CLIP = { x: 110, y: 150, w: 1700, h: 900 };

function prepararVideo() {
  for (const s of ESCENAS) {
    const g = el('div', 'grupo');
    s.g = g;
    if (s.tipo === 'gancho') {
      s.t = el('div', 'gancho-t', resaltar(T.hook));
      s.caja = el('div', 'caja');
      g.append(s.t, s.caja);
    } else if (s.tipo === 'titulo') {
      s.t = el('div', 'gran', `<span>${resaltar(T.titulo)}</span>`);
      g.append(s.t);
    } else if (s.tipo === 'clip') {
      s.v = document.createElement('video');
      s.v.src = TOMAS + s.toma + '.mp4'; s.v.muted = true; s.v.preload = 'auto';
      s.t = el('div', 'titulo clip', resaltar(T[s.texto]));
      g.append(s.t, marco(s.v, s.recorte, CAJA_CLIP, { maxEscala: 1, parches: s.parches }), marcaChica());
      s.m = g.querySelector('.marco');
    } else if (s.tipo === 'fin') {
      s.f = el('div', 'fin', `<img src="${ICONO}"><div class="n">${T.nombre}</div><div class="l">${T.lema}</div>
        <div class="chips">${T.chips.map(c => `<span>${c}</span>`).join('')}</div><div class="tienda">${T.gratis}</div>`);
      g.append(s.f);
    }
    escena.appendChild(g);
  }
  // La primera búsqueda de cada video a veces presenta un cuadro viejo: se hace una antes de empezar.
  return Promise.all(ESCENAS.filter(s => s.v).map(s => new Promise(r => {
    if (s.v.readyState >= 2) r(); else s.v.addEventListener('loadeddata', r, { once: true });
  }).then(() => buscar(s.v, s.desde + 0.5)).then(() => buscar(s.v, s.desde))));
}

// Busca el instante t y espera a que el navegador presente ese cuadro: 'seeked' solo no
// alcanza, la captura salía con un cuadro viejo.
function buscar(v, t) {
  return new Promise(r => {
    if (Math.abs(v.currentTime - t) < 0.001 && v.readyState >= 2) return r();
    let listo = false;
    const fin = () => { if (!listo) { listo = true; r(); } };
    v.requestVideoFrameCallback(fin);
    setTimeout(fin, 1500);
    v.currentTime = t;
  });
}

async function cuadro(t) {
  const esperas = [];
  for (const s of ESCENAS) {
    const visible = t >= s.ini && t < s.fin;
    const local = t - s.ini, dur = s.fin - s.ini;
    s.g.style.opacity = visible ? Math.min(suave(local / FUNDIDO), suave((s.fin - t) / FUNDIDO)) : 0;
    s.g.style.display = visible ? '' : 'none';
    if (!visible) continue;
    if (s.tipo === 'gancho') {
      s.t.style.transform = `translateY(${(1 - suave(local / .6)) * 24}px)`;
      const txt = T.hookTexto, n = Math.floor(txt.length * clamp((local - .7) / 2.1));
      const borrar = clamp((local - 3.0) / .4);
      s.caja.innerHTML = `<span style="opacity:${1 - borrar}">${txt.slice(0, n)}</span><span class="cursor"></span>`;
      s.caja.style.transform = `translateY(${(1 - suave((local - .3) / .5)) * 30}px)`;
    } else if (s.tipo === 'titulo') {
      s.t.style.transform = `scale(${.92 + .08 * suave(local / .5)})`;
    } else if (s.tipo === 'clip') {
      s.t.style.transform = `translateY(${(1 - suave(local / .5)) * 18}px)`;
      s.m.style.transform = `scale(${1.0 + 0.015 * (local / dur)})`;
      esperas.push(buscar(s.v, s.desde + local * s.vel));
    } else if (s.tipo === 'fin') {
      const img = s.f.querySelector('img');
      img.style.transform = `scale(${.7 + .3 * suave(local / .6)}) rotate(${(1 - suave(local / .6)) * -8}deg)`;
      [...s.f.children].slice(1).forEach((c, k) => {
        const a = suave((local - .25 - k * .12) / .45);
        c.style.opacity = a; c.style.transform = `translateY(${(1 - a) * 20}px)`;
      });
    }
  }
  await Promise.all(esperas);
}

window.montar = async (modo, n) => {
  if (modo === 'foto') montarFoto(n);
  else if (modo === 'arte') montarArte(false);
  else if (modo === 'miniatura') montarArte(true);
  else if (modo === 'icono') montarIcono();
  else if (modo === 'video') await prepararVideo();
  await Promise.all([...document.images].map(i => i.complete ? 0 : new Promise(r => { i.onload = i.onerror = r; })));
  await document.fonts.ready;
};
window.cuadro = cuadro;
window.DURACION = DURACION;
