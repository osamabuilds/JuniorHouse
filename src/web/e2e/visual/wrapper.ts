import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { CARDS_DIR } from './routes';

const STORE_STYLES = join(process.cwd(), 'projects/storefront/src/styles');
const MANROPE = join(process.cwd(), 'node_modules/@fontsource-variable/manrope/files/manrope-latin-wght-normal.woff2');

/** The tokens file with `//` line comments removed (it is plain custom properties, so no SCSS compiler is needed). */
export function tokensCss(source: string): string {
  return source
    .split('\n')
    .map((line) => {
      const at = line.indexOf('//');
      return at >= 0 && !line.slice(0, at).includes('url(') ? line.slice(0, at) : line;
    })
    .join('\n');
}

/** A standalone page for one design card: tokens, bundle.css, local Manrope, the reveal override, then the card. */
export function wrapperHtml(cardHtml: string): string {
  const tokens = tokensCss(readFileSync(join(STORE_STYLES, '_tokens.scss'), 'utf8'));
  return [
    '<!doctype html><html lang="en"><head><meta charset="utf-8">',
    '<meta name="viewport" content="width=device-width, initial-scale=1">',
    `<style>@font-face{font-family:'Manrope Variable';font-weight:200 800;font-display:block;src:url(${pathToFileURL(MANROPE).href}) format('woff2')}</style>`,
    `<style>${tokens}</style>`,
    `<link rel="stylesheet" href="${pathToFileURL(join(CARDS_DIR, 'bundle.css')).href}">`,
    '<style>.rp-reveal{opacity:1!important;transform:none!important}body{margin:0}</style>',
    '</head><body>',
    cardHtml,
    '</body></html>',
  ].join('');
}
