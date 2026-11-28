// Pasa marketing/ficha.md a salida/subir/ficha-<lang>.json (los textos que se cargan en Partner Center).
import fs from 'node:fs';
const md = fs.readFileSync(new URL('../ficha.md', import.meta.url), 'utf8').replace(/\r\n/g, '\n');
fs.mkdirSync(new URL('../salida/subir/', import.meta.url), { recursive: true });
for (const [lang, titulo] of [['es', '## Español'], ['en', '## English']]) {
  const parte = md.split(titulo)[1].split('\n---\n')[0].split('\n## ')[0];
  const campo = etiqueta => parte.split(`**${etiqueta}:**`)[1];
  const lista = s => s.trim().split('\n\n')[0].split('\n').map(l => l.replace(/^\d+\.\s*/, '').trim()).filter(Boolean);
  const nombre = campo(lang === 'es' ? 'Nombre' : 'Name').split('\n')[0].trim();
  const corta = campo(lang === 'es' ? 'Descripción corta' : 'Short description').trim().split('\n\n')[0].trim();
  const desc = campo(lang === 'es' ? 'Descripción' : 'Description').split('```')[1].trim();
  const carac = lista(campo(lang === 'es' ? 'Características' : 'Features'));
  const claves = campo(lang === 'es' ? 'Palabras clave' : 'Keywords').split('\n')[0].split('·').map(s => s.trim());
  const leyendas = lista(parte.split(lang === 'es' ? '(en orden):' : '(in order):')[1]);
  const json = { nombre, corta, desc, carac, claves, leyendas };
  fs.writeFileSync(new URL(`../salida/subir/ficha-${lang}.json`, import.meta.url), JSON.stringify(json, null, 2));
  console.log(lang, nombre, '| corta', corta.length, '| desc', desc.length, '| carac', carac.length, '| claves', claves.length, '| leyendas', leyendas.length);
}
