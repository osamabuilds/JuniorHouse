/** Class selectors defined in an SCSS/CSS source. Comments and strings are ignored; `@media` wrappers are looked through. */
export function classesIn(source: string): Set<string> {
  const text = source
    .replace(/\/\*[\s\S]*?\*\//g, '')
    .replace(/(^|[^:"'(])\/\/[^\n]*/g, '$1')
    .replace(/"[^"\n]*"|'[^'\n]*'/g, '""');
  const found = new Set<string>();
  // Only text before a "{" is a selector; declarations (including url(...) values) sit inside braces.
  for (const prelude of text.matchAll(/([^{};]+)\{/g)) {
    if (prelude[1].trimStart().startsWith('@')) continue;
    for (const m of prelude[1].matchAll(/\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)/g)) found.add(m[1]);
  }
  return found;
}

/** Custom properties declared in a source, keyed by name, with whitespace collapsed and case folded. */
export function customProperties(source: string): Map<string, string> {
  const text = source.replace(/\/\*[\s\S]*?\*\//g, '').replace(/(^|[^:"'(])\/\/[^\n]*/g, '$1');
  const props = new Map<string, string>();
  for (const m of text.matchAll(/(--[a-z0-9-]+)\s*:\s*([^;{}]+);/gi)) {
    props.set(m[1].toLowerCase(), m[2].replace(/\s+/g, ' ').trim().toLowerCase());
  }
  return props;
}
