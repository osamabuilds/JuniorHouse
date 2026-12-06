import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { expect, test, type Page } from '@playwright/test';
import { ROUTES, WIDTHS, cardFile } from '../visual/routes';
import { wrapperHtml } from '../visual/wrapper';

/**
 * Design v10.5 step 1: review aid, not a test of pixels. For each route and width it writes one image with the design
 * card on the left and the built page on the right, plus index.html. Opt in with VISUAL_CHECK=1; never runs in CI.
 *   $env:VISUAL_CHECK='1'; npx playwright test e2e/journeys/design-compare
 */
const BASE = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
const OUT = join(process.cwd(), 'test-results/visual', new Date().toISOString().replace(/[:.]/g, '-'));
const escapeHtml = (s: string) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');

test.skip(process.env['VISUAL_CHECK'] !== '1', 'Set VISUAL_CHECK=1 to run the design comparison.');
test.describe.configure({ mode: 'serial' });

const report: string[] = [];
const rows: { route: string; width: number; file: string; note: string }[] = [];

async function designShot(page: Page, card: string, frameLabel: string | undefined, file: string): Promise<string> {
  const wrapper = join(OUT, `card-${card}.html`);
  writeFileSync(wrapper, wrapperHtml(readFileSync(cardFile(card), 'utf8')));
  await page.setViewportSize({ width: frameLabel ? 1400 : 1280, height: 900 });
  await page.goto(pathToFileURL(wrapper).href);
  await page.evaluate(() => document.fonts.ready);
  if (frameLabel) {
    const frame = page.locator('p.cap', { hasText: frameLabel }).first().locator('xpath=following-sibling::div[contains(@class,"rp-vp")][1]');
    if (await frame.count()) {
      await frame.screenshot({ path: file, animations: 'disabled' });
      return '';
    }
    await page.screenshot({ path: file, fullPage: true, animations: 'disabled' });
    return 'whole card used (frame not found)';
  }
  await page.screenshot({ path: file, fullPage: true, animations: 'disabled' });
  return '';
}

test.beforeAll(() => {
  if (!/^https?:/.test(BASE)) throw new Error('STOREFRONT_BASE_URL must be http or https');
  if (!/localhost|127[.]0[.]0[.]1/.test(BASE)) console.warn(`WARNING: ${BASE} is not local. This check is meant for a local storefront.`);
  mkdirSync(OUT, { recursive: true });
});

test('compare built pages with the design cards', async ({ browser, request }) => {
  test.setTimeout(10 * 60_000);
  let product = process.env['VISUAL_PRODUCT_PATH'] ?? '';
  if (!product) {
    const html = await (await request.get(`${BASE}/girls`)).text();
    product = /href="(\/[a-z0-9-]+\/[a-z0-9-]+\/[a-z0-9-]+)"/.exec(html)?.[1] ?? '';
  }

  for (const route of ROUTES) {
    const path = route.path === '{product}' ? product : route.path;
    if (!path) {
      report.push(`${route.name}: no product link found on /girls; set VISUAL_PRODUCT_PATH`);
      continue;
    }
    if (route.shots.length === 0) {
      report.push(`${route.name}: no card`);
      continue;
    }
    for (const width of WIDTHS) {
      const shot = route.shots.find((s) => s.width === width);
      if (!shot) {
        report.push(`${route.name} ${width}: no card`);
        continue;
      }
      const context = await browser.newContext({ viewport: { width, height: 900 }, reducedMotion: 'reduce' });
      const page = await context.newPage();
      const response = await page.goto(`${BASE}${path}`, { waitUntil: 'networkidle' });
      const status = response?.status() ?? 0;
      const builtFile = join(OUT, `${route.name}-${width}-built.png`);
      await page.screenshot({ path: builtFile, fullPage: true, animations: 'disabled' });

      const designFile = join(OUT, `${route.name}-${width}-design.png`);
      let note = await designShot(page, shot.card, shot.frameLabel, designFile);
      if (shot.nearest) note = `nearest card used (${shot.card}${shot.frameLabel ? `, ${shot.frameLabel}` : ''}). ${note}`.trim();
      if (status !== 200) note = `built page returned ${status}. ${note}`.trim();

      const sideFile = join(OUT, `${route.name}-${width}.png`);
      const image = (f: string) => `data:image/png;base64,${readFileSync(f).toString('base64')}`;
      await page.setContent(
        `<body style="margin:0;display:flex;gap:16px;align-items:flex-start;background:#ccc"><img src="${image(designFile)}"><img src="${image(builtFile)}"></body>`,
      );
      await page.screenshot({ path: sideFile, fullPage: true });
      await context.close();
      rows.push({ route: route.name, width, file: `${route.name}-${width}.png`, note });
      report.push(`${route.name} ${width}: ${status}${note ? ` (${note})` : ''}`);
      expect.soft(status, `${route.name} ${width} returned an error status`).toBeLessThan(400);
    }
  }

  const table = rows
    .map((r) => `<tr><td>${escapeHtml(r.route)}</td><td>${r.width}</td><td>${escapeHtml(r.note)}</td><td><a href="${escapeHtml(r.file)}">design | built</a></td></tr>`)
    .join('');
  writeFileSync(
    join(OUT, 'index.html'),
    `<!doctype html><meta charset="utf-8"><title>Design comparison</title><h1>Design comparison</h1><p>${escapeHtml(BASE)}, ${new Date().toISOString()}</p><table border="1" cellpadding="6"><tr><th>Route</th><th>Width</th><th>Note</th><th>Image</th></tr>${table}</table>`,
  );
  console.log(`\nVisual check written to ${OUT}\n${report.join('\n')}`);
});
