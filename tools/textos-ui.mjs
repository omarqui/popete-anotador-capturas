// Literales de texto de src\*.cs fuera de los comentarios.
//
//   node tools/textos-ui.mjs            los que pueden ser texto de la interfaz y no están en
//                                       TextosEs.cs / TextosEn.cs (debería dar cero)
//   node tools/textos-ui.mjs --todos    todos los literales (archivo, línea y texto), en JSON
//   node tools/textos-ui.mjs --comparar <base.json>
//                                       los literales de la base que ya no están (ver abajo)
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

// Literales que no son interfaz. Cada regla: { re, file?, why }. `re` se prueba contra el texto
// completo del literal tal como está en el código fuente (un "\n" son dos caracteres); `file`,
// si está, limita la regla a esos archivos. Nunca se exceptúa por «tiene o no tiene tildes»:
// cada regla dice qué clase de literal es.
const NoUi = [
  // ---- Recursos y estilos de WPF
  { re: /^(Fondo|Superficie|Borde|BordeFuerte|Texto|TextoSecundario|Icono|Hover|Seleccion|Acento|TextoSobreAcento|Exito|Error|BarraTitulo|Lienzo|FranjaLugar|CerrarVentana|TextoSobreCerrar)$/,
    why: 'claves de pinceles en Application.Resources (nota 11 de AGENTS.md), nunca se muestran' },
  { re: /^Estilo[A-Z]\w*$/, why: 'claves de estilos (nota 11): EstiloPrimario, EstiloPlano…' },
  { re: /^(Segoe UI|Segoe UI Variable Display, Segoe UI|Segoe UI Variable Text, Segoe UI|Segoe Fluent Icons, Segoe MDL2 Assets)$/, why: 'nombres de tipografías' },
  { re: /^secciones$/, file: ['SettingsWindow.cs'], why: 'GroupName de los botones de opción del menú lateral' },
  { re: /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/, why: 'GUID de propiedades de tinta ISF' },
  { re: /^\s*</, file: ['Theme.cs'], why: 'XAML de los estilos implícitos (cadena cruda), sin texto para la persona' },
  { re: /^M[\d. LHVACZMa-z-]*$/, file: ['Ui.cs'], why: 'geometría (datos de Path) de los íconos, grilla 24x24' },
  { re: /^[ LHVACZM\d.a-z-]+$/, file: ['Ui.cs'], why: 'continuación de la geometría de un ícono partida en varias líneas' },
  // ---- Windows, P/Invoke, registro, procesos
  { re: /^\w+\.dll$/, why: 'nombres de bibliotecas de P/Invoke' },
  { re: /^(Get|Set)WindowLongPtrW$/, why: 'EntryPoint de P/Invoke' },
  { re: /^(\\+u[0-9A-F]{4})+$/, why: 'glifo de Segoe Fluent Icons escrito con su escape' },
  { re: /^(Shell_TrayWnd|Shell_SecondaryTrayWnd|TopLevelWindowForOverflowXamlIsland|NotifyIconOverflowWindow)$/, file: ['ForegroundTarget.cs'], why: 'clases de ventana de la barra de tareas' },
  { re: /^explorer\.exe$/, why: 'programa que se lanza (Mostrar en el Explorador)' },
  { re: /^\/select,\\"\{…\}\\"$/, file: ['EditorShell.Tabs.cs'], why: 'argumentos de explorer.exe' },
  { re: /^Software\\Microsoft\\Windows\\CurrentVersion\\(Run|Themes\\Personalize)$|^AppsUseLightTheme$/, why: 'rutas y valores del registro' },
  { re: /^(Popete|AnotadorCapturas|PopeteInicio)$/, file: ['StartupHelper.cs', 'AppInfo.cs'], why: 'clave de inicio, carpeta heredada y TaskId del manifiesto' },
  { re: /^(Local\\Popete_InstanciaUnica|Local\\AnotadorCapturas_InstanciaUnica|PopeteListener|POPETE_DATOS|--reinicio)$/, why: 'mutex, clase de ventana, variable de entorno y argumento de arranque' },
  { re: /^Popete: atajos de captura$/, file: ['KeyboardHook.cs'], why: 'nombre del hilo del gancho (depuración)' },
  { re: /^No se pudo instalar el hook de teclado para Win\+Shift\+S e Impr Pant$/, file: ['KeyboardHook.cs'], why: 'mensaje de errores.log, que sigue en español (restricción global)' },
  { re: /^Idioma no soportado: $/, file: ['Textos.cs'], why: 'mensaje de una excepción de programación, no se muestra' },
  // ---- URI y URL
  { re: /^(ms-screenclip:|ms-windows-store:\/\/pdp\/\?PFN=|mailto:|https:\/\/github\.com\/omarqui\/popete-anotador-capturas)$/, why: 'URI y URL que se abren' },
  { re: /^(\{…\}\/issues\/new\?template=\{…\}|&title=\{…\}&body=\{…\})$/, file: ['Suggestion.cs'], why: 'partes de la URL del issue nuevo' },
  { re: /^(---\\n|\\n\\n|\\r)$/, file: ['Suggestion.cs'], why: 'separadores del texto de la plantilla de GitHub' },
  { re: /^sugerencia\.md$/, file: ['Suggestion.cs'], why: 'nombre de la plantilla del repo' },
  // ---- Archivos, carpetas y formatos internos
  { re: /^(popete\.ico|errores\.log|ajustes\.json|ventana\.json|original\.png|trazos\.isf|textos\.json|anotada\.png|miniatura\.png|meta\.json|ideas\.txt|novedades(-en)?\.txt|Historial|Arrastre)$/, why: 'nombres de archivos y carpetas internos (datos en %LOCALAPPDATA%\\Popete)' },
  { re: /^\.(png|jpe?g|bmp|gif|tiff?|webp|ico|tmp)$/, why: 'extensiones de archivo' },
  { re: /^(yyyyMMdd-HHmmss-fff|HH:mm)$/, why: 'formatos de fecha sin palabras' },
  { re: /^\{…\}x\{…\}:$/, file: ['ClipboardHelper.cs'], why: 'prefijo (tamaño) de la huella de una imagen' },
  { re: /^(\\r\\n|\\n)$/, why: 'saltos de línea que se buscan o se parten' },
  { re: /^\\d\+\\\.\\d\+\\\.\\d\+$/, file: ['ReleaseNotes.cs'], why: 'expresión regular de la versión' },
  { re: /^ReleaseNotes$/, file: ['ReleaseNotes.cs'], why: 'campo del JSON del catálogo de la Store' },
  { re: /^(Novedades|What's new|What’s new)$/, file: ['ReleaseNotes.cs'], why: 'se comparan con la primera línea de las novedades de la Store para saber su idioma; no se muestran' },
  { re: /^\{…\} \{…\} · \{…\} · Windows \{…\}$/, file: ['SuggestionWindow.cs'], why: 'versión y sistema al pie del issue: solo nombres propios y datos' },
  { re: /^(\.NET|Windows) \{…\}$/, file: ['SettingsWindow.cs'], why: 'versión de .NET y de Windows en Acerca de: nombres propios y números' },
  { re: /^1\. \{…\}\\n2\. \{…\}$/, file: ['IntroWindow.Escenas.cs'], why: 'formato de la lista de ideas de la escena; el texto sale de T.Actual' },
  // ---- Formatos del portapapeles (ClipboardHelper.CopyFormats y lectura)
  { re: /^(PNG|Text|UnicodeText|OEMText|Rich Text Format|HTML Format|text\/html|Csv|XML Spreadsheet|Object Descriptor|Link Source|Link Source Descriptor|Embed Source|Link|Art::GVML ClipFormat|Office Drawing Shape Format|UniformResourceLocator|UniformResourceLocatorW|text\/x-moz-url|FileGroupDescriptor|FileGroupDescriptorW|FileDrop|Biff)$/,
    file: ['ClipboardHelper.cs', 'CaptureHost.cs'], why: 'nombres de formatos del portapapeles (nota 47)' },
  // ---- Idiomas: códigos y datos de las dos versiones
  { re: /^(es|en|es-)$/, why: 'códigos de idioma («es», «en», prefijo «es-» de la cultura de Windows)' },
  { re: /^(En la imagen, cada número marca un punto:|In the image, each number marks a point:)$/, file: ['Ideas.cs'], why: 'encabezados de fábrica de las ideas por idioma: viven en Ideas.cs (lógica sin WPF, con tests) y el ajuste los compara con lo guardado' },
  // ---- Teclas y datos propios
  { re: /^(Ctrl|Alt|Shift|Win|Enter|Esc|Tab|[A-Z]|Ctrl\+[A-Z,]|Ctrl\+Shift\+[A-Z])$/, why: 'nombres de teclas y atajos, iguales en los dos idiomas' },
  { re: /^(ModoDeTrabajo|Otras)$/, file: ['AppSettings.cs', 'EditorView.ToolOrder.cs'], why: 'claves guardadas en ajustes.json (JsonPropertyName y BarraHerramientas), no se muestran' },
  { re: /^(Popete|Microsoft Store)$/, why: 'nombres propios' },
  { re: /^(Omarqui Aybar|omarquiaybar@gmail\.com)$/, file: ['AppInfo.cs'], why: 'autor y contacto' },
];

/** Si el literal ({ file, text }) es de los que no son interfaz. */
const esNoUi = (l) => NoUi.some((r) => r.re.test(l.text) && (!r.file || r.file.includes(l.file)));

/** Si el literal tiene letras (puede ser texto para la persona). */
const hasLetters = (t) => /\p{L}/u.test(t.replace(/\{…\}/g, ''));

const files = readdirSync(src).filter((f) => f.endsWith('.cs'));
const all = [];
for (const f of files) for (const l of literals(readFileSync(join(src, f), 'utf8'))) all.push({ file: f, ...l });

const iComparar = process.argv.indexOf('--comparar');
if (process.argv.includes('--todos')) {
  process.stdout.write(JSON.stringify(all, null, 1));
} else if (iComparar >= 0) {
  // Cada literal con letras de la base (antes de la migración) debe seguir en su archivo o estar
  // entre los literales de TextosEs.cs. Lo que quede se revisa a mano (cadenas partidas en métodos,
  // literales que no son interfaz y se movieron). Los huecos van normalizados a {…} en los dos lados.
  const base = JSON.parse(readFileSync(process.argv[iComparar + 1], 'utf8').replace(/^﻿/, ''));
  const enEs = new Set(all.filter((l) => l.file === 'TextosEs.cs').map((l) => l.text));
  const enArchivo = new Set(all.map((l) => `${l.file}|${l.text}`));
  const perdidos = base.filter((b) => hasLetters(b.text) && !enEs.has(b.text) && !enArchivo.has(`${b.file}|${b.text}`));
  for (const b of perdidos) console.log(`${b.file}:${b.line}\t${JSON.stringify(b.text)}`);
  console.log(`\n${perdidos.length} literales de la base que ya no están en su archivo ni en TextosEs.cs`);
} else {
  const suspects = all.filter((l) => !Textos.has(l.file) && hasLetters(l.text) && !esNoUi(l));
  for (const l of suspects) console.log(`${l.file}:${l.line}\t${JSON.stringify(l.text)}`);
  console.log(`\n${suspects.length} literales con letras fuera de TextosEs.cs/TextosEn.cs`);
  process.exitCode = suspects.length ? 1 : 0;
}
