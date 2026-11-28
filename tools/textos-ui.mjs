// Literales de texto de src\*.cs fuera de los comentarios.
//
//   node tools/textos-ui.mjs            los que pueden ser texto de la interfaz y no están en
//                                       TextosEs.cs / TextosEn.cs (debería dar cero)
//   node tools/textos-ui.mjs --todos    todos los literales (archivo, línea y texto), en JSON
//
// La interfaz va entera en TextosEs.cs y TextosEn.cs (nota «Idioma e intro» de AGENTS.md).
// Lo que no es interfaz (claves de recursos, formatos del portapapeles, nombres de archivo,
// formatos de fecha sin palabras, P/Invoke…) se exceptúa abajo, en NoUi, con su motivo.
import { readFileSync, readdirSync } from 'node:fs';
import { join, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';

const src = join(dirname(fileURLToPath(import.meta.url)), '..', 'src');
const Textos = new Set(['TextosEs.cs', 'TextosEn.cs']);

/** Literales de un archivo C#: { line, text } (los huecos de $"…{x}…" quedan como {…}). */
export function literals(code) {
  const out = [];
  let i = 0, line = 1;
  const n = code.length;
  const at = (k) => code[k] ?? '';
  function skipString(start) {
    // start apunta al primer carácter del prefijo ($, @, $@, @$, """ …)
    let k = start, interp = false, verbatim = false;
    while (at(k) === '$' || at(k) === '@') { if (at(k) === '$') interp = true; else verbatim = true; k++; }
    const startLine = line;
    let text = '';
    // Cadena cruda: """ … """ (con $ opcionales)
    if (code.startsWith('"""', k)) {
      let q = 0; while (at(k) === '"') { q++; k++; }
      const close = '"'.repeat(q);
      const end = code.indexOf(close, k);
      text = code.slice(k, end);
      for (const ch of text) if (ch === '\n') line++;
      out.push({ line: startLine, text });
      return end + q;
    }
    k++; // comilla de apertura
    while (k < n) {
      const c = at(k);
      if (c === '\n') line++;
      if (verbatim && c === '"' && at(k + 1) === '"') { text += '"'; k += 2; continue; }
      if (!verbatim && c === '\\') { text += c + at(k + 1); k += 2; continue; }
      if (c === '"') { k++; break; }
      if (interp && c === '{') {
        if (at(k + 1) === '{') { text += '{'; k += 2; continue; }
        // hueco: se recorre como código (puede tener cadenas adentro)
        let depth = 1; k++;
        while (k < n && depth > 0) {
          const d = at(k);
          if (d === '"' || ((d === '$' || d === '@') && (at(k + 1) === '"' || at(k + 2) === '"'))) { k = skipString(k); continue; }
          if (d === "'") { k = skipChar(k); continue; }
          if (d === '{') depth++;
          else if (d === '}') depth--;
          if (d === '\n') line++;
          k++;
        }
        text += '{…}';
        continue;
      }
      text += c; k++;
    }
    out.push({ line: startLine, text });
    return k;
  }
  function skipChar(k) {
    k++;
    if (at(k) === '\\') k += 2; else k++;
    while (k < n && at(k) !== "'") k++;
    return k + 1;
  }
  while (i < n) {
    const c = at(i);
    if (c === '\n') { line++; i++; continue; }
    if (c === '/' && at(i + 1) === '/') { while (i < n && at(i) !== '\n') i++; continue; }
    if (c === '/' && at(i + 1) === '*') { const e = code.indexOf('*/', i + 2); for (let k = i; k < e; k++) if (code[k] === '\n') line++; i = e + 2; continue; }
    if (c === "'") { i = skipChar(i); continue; }
    if (c === '"' || ((c === '$' || c === '@') && /^[$@]{0,2}"/.test(code.slice(i, i + 3)) && !/\w/.test(at(i - 1)))) { i = skipString(i); continue; }
    i++;
  }
  return out;
}

// Literales que no son interfaz. Cada patrón se prueba contra el texto completo del literal.
const NoUi = [
];

/** Si el literal tiene letras (puede ser texto para la persona). */
const hasLetters = (t) => /\p{L}/u.test(t.replace(/\{…\}/g, ''));

const files = readdirSync(src).filter((f) => f.endsWith('.cs'));
const all = [];
for (const f of files) for (const l of literals(readFileSync(join(src, f), 'utf8'))) all.push({ file: f, ...l });

if (process.argv.includes('--todos')) {
  process.stdout.write(JSON.stringify(all, null, 1));
} else {
  const suspects = all.filter((l) => !Textos.has(l.file) && hasLetters(l.text) && !NoUi.some((r) => r.test(l.text)));
  for (const l of suspects) console.log(`${l.file}:${l.line}\t${l.text}`);
  console.log(`\n${suspects.length} literales con letras fuera de TextosEs.cs/TextosEn.cs`);
  process.exitCode = suspects.length ? 1 : 0;
}
