import AxeBuilder from '@axe-core/playwright';
import { expect, test } from '@playwright/test';

/** Delivery estimate on the product page (docs/specs/storefront/design-v10-product-page, ETA-1..8). Secure stack, see CLAUDE.md. */
const BASE = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
const PRODUCT = '/girls/dresses/floral-summer-dress';
test.use({ baseURL: BASE });

interface Rule { city: string; enabled: boolean; minDays: number }

test('ETA-6 ETA-8 the estimate is in the server HTML when the shop has delivery rules, and a city changes it', async ({ page, request }) => {
  const settings = (await (await request.get('/api/storefront/settings')).json()) as { delivery?: Rule[] };
  const rules = (settings.delivery ?? []).filter((r) => r.enabled && r.minDays > 0);
  test.skip(rules.length === 0, 'the shop has no delivery rules, so no estimate is shown (ETA-5)');
  const html = await (await request.get(PRODUCT)).text();
  expect(html).toContain('class="rp-eta"');
  await page.goto(PRODUCT, { waitUntil: 'networkidle' });
  const eta = page.locator('.rp-eta');
  await expect(eta).toContainText('Delivered in');
  await eta.getByLabel('Delivery city').selectOption(rules[0].city);
  await expect(eta).toContainText(`To ${rules[0].city}`);
  const results = await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']).analyze();
  expect(results.violations.map((v) => `${v.id}: ${v.nodes[0]?.target}`)).toEqual([]);
});
