// Idioma de la demo: ?lang=en (por defecto, español).
const LANG = new URLSearchParams(location.search).get('lang') === 'en' ? 'en' : 'es';
document.documentElement.lang = LANG;

function aplicarTextos(textos) {
  const t = textos[LANG];
  document.querySelectorAll('[data-t]').forEach(el => {
    const v = t[el.dataset.t];
    if (v !== undefined) el.textContent = v;
  });
  if (LANG === 'en') numerosEnIngles();
  return t;
}

// En inglés, los importes y porcentajes con el formato de allá: «1.234,56 €» → «€1,234.56».
function numerosEnIngles() {
  const miles = s => s.replace(/\./g, ',');
  const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
  for (let n; (n = walker.nextNode());) {
    n.textContent = n.textContent
      .replace(/(\d{1,3}(?:\.\d{3})*),(\d{2}) €/g, (_, e, d) => `€${miles(e)}.${d}`)
      .replace(/(\d{1,3}(?:\.\d{3})+) €/g, (_, e) => `€${miles(e)}`)
      .replace(/(\d+),(\d+) (%|pts)/g, (_, e, d, u) => u === '%' ? `${e}.${d}%` : `${e}.${d} ${u}`)
      .replace(/^(\d{1,3})\.(\d{3})$/, '$1,$2');
  }
}
