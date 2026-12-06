import AxeBuilder from '@axe-core/playwright';
import { expect, test } from '@playwright/test';

/** Home sections that need the categories endpoint (docs/specs/storefront/category-counts CAT-*, design-v10-home HMS-*). Secure stack, see CLAUDE.md. */
const BASE = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
const AXE_TAGS = ['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa'];
test.use({ baseURL: BASE });

interface Categories { items: { genderCode: string; categoryCode: string; count: number; path: string }[]; page: number; pageSize: number; totalCount: number }

test.describe('the categories endpoint', () => {
  test('CAT-1 CAT-4 CAT-6 it is paged, cached and lists only categories with pieces', async ({ request }) => {
    const response = await request.get('/api/storefront/categories?pageSize=500');
    expect(response.status()).toBe(200);
    expect(response.headers()['cache-control']).toContain('max-age=60');
    const page = (await response.json()) as Categories;
    expect(page.pageSize).toBe(100);
    for (const item of page.items) {
      expect(item.count).toBeGreaterThan(0);
      expect(item.path).toBe(`/${item.genderCode}/${item.categoryCode}`);
    }
    const second = (await (await request.get('/api/storefront/categories?pageSize=1&page=2')).json()) as Categories;
    expect(second.items.length).toBeLessThanOrEqual(1);
    expect(second.totalCount).toBe(page.totalCount);
  });

  test('CAT-3 CAT-4 a bad number or audience is a 400, an unknown audience is an empty list', async ({ request }) => {
    expect((await request.get('/api/storefront/categories?page=abc')).status()).toBe(400);
    expect((await request.get('/api/storefront/categories?pageSize=0')).status()).toBe(400);
    expect((await request.get('/api/storefront/categories?gender=GIRLS%20x')).status()).toBe(400);
    const none = (await (await request.get('/api/storefront/categories?gender=nobody')).json()) as Categories;
    expect(none.items).toEqual([]);
  });
});

test.describe('the home page', () => {
  test.use({ viewport: { width: 1280, height: 900 } });

  test('HMS-3 HMS-5 Shop by category and the shortcuts are in the server HTML and match the endpoint', async ({ request }) => {
    const cats = (await (await request.get('/api/storefront/categories')).json()) as Categories;
    test.skip(cats.items.length === 0, 'no listable category in this shop');
    const html = await (await request.get('/')).text();
    expect(html).toContain('class="rp-cats rp-cats--tall"');
    for (const item of cats.items) expect(html).toContain(`href="${item.path}"`);
    expect(html).toContain('class="rp-quick"');
  });

  test('FRD-4 FRD-5 the trust strip shows free delivery only when every charged city shares one amount', async ({ request }) => {
    const settings = (await (await request.get('/api/storefront/settings')).json()) as { delivery?: { enabled: boolean; charge: number; freeOver?: number }[] };
    const charged = (settings.delivery ?? []).filter((r) => r.enabled && r.charge > 0);
    const amounts = new Set(charged.map((r) => r.freeOver));
    const expected = charged.length > 0 && amounts.size === 1 && [...amounts][0] != null;
    const html = await (await request.get('/')).text();
    expect(html.includes('Free delivery over Rs.')).toBe(expected);
  });

  test('HMS-6 the New in toggle switches the list in place and View all follows it; axe stays clean', async ({ page }) => {
    await page.goto('/', { waitUntil: 'networkidle' });
    const group = page.getByRole('group', { name: 'Show new in for' });
    test.skip((await group.count()) === 0, 'fewer than two audiences');
    const girls = group.getByRole('button', { name: 'Girls' });
    await girls.click();
    await expect(girls).toHaveAttribute('aria-pressed', 'true');
    await expect(group.getByRole('button', { name: 'All' })).toHaveAttribute('aria-pressed', 'false');
    await expect(page.locator('section[aria-labelledby="new-h"] a.rp-link')).toHaveAttribute('href', '/girls/new-in');
    await expect(page.locator('section[aria-labelledby="new-h"] rp-product-tile').first()).toBeVisible();
    const results = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
    expect(results.violations.map((v) => `${v.id}: ${v.nodes[0]?.target}`)).toEqual([]);
  });

  test('HMS-8 the sale edit shows only while a sale is live, with at most four cards', async ({ page, request }) => {
    const sale = (await (await request.get('/api/storefront/listings?scope=sale&pageSize=4&stock=in')).json()) as { tiles: unknown[] };
    await page.goto('/', { waitUntil: 'networkidle' });
    const section = page.locator('section[aria-labelledby="sale-h"]');
    if (sale.tiles.length === 0) await expect(section).toHaveCount(0);
    else await expect(section.locator('rp-product-tile')).toHaveCount(sale.tiles.length);
  });
});

test.describe('the home page on a phone', () => {
  test.use({ viewport: { width: 390, height: 844 } });
  test('HMS-3 no horizontal scroll and axe clean with the new sections', async ({ page }) => {
    await page.goto('/', { waitUntil: 'networkidle' });
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflow).toBeLessThanOrEqual(0);
    const results = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
    expect(results.violations.map((v) => `${v.id}: ${v.nodes[0]?.target}`)).toEqual([]);
  });
});
