import AxeBuilder from '@axe-core/playwright';
import { Page, expect, test } from '@playwright/test';
import { API, uniqueSuffix } from '../support';

/**
 * Shop the look (docs/specs/storefront/shop-the-look, LOOK-1..6). Runs against the open Docker stack (admin :4201, API :8080, storefront :4000):
 * the owner types a product address on the Settings screen, publishes, and the home hero shows the card from 64rem; clearing it hides the card.
 */
const SHOP = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
const WITHIN_MS = 60_000;
const AXE_TAGS = ['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa'];

async function setFeatured(page: Page, value: string): Promise<void> {
  await page.goto('/storefront/contact', { waitUntil: 'domcontentloaded' });
  await expect(page.getByRole('heading', { level: 1, name: 'Settings' })).toBeVisible();
  await page.getByLabel('Featured product').fill(value);
  await page.getByRole('button', { name: 'Save settings' }).click();
}

async function publishFromAdmin(page: Page, note: string): Promise<void> {
  await page.goto('/storefront/publish', { waitUntil: 'domcontentloaded' });
  const publishNow = page.getByRole('button', { name: 'Publish now' });
  await expect(publishNow).toBeEnabled();
  await page.getByLabel('Note for this version (optional)').fill(note);
  await publishNow.click();
  await expect(page.getByRole('status').filter({ hasText: /Published as version \d+/ })).toBeVisible();
}

test.describe.configure({ mode: 'serial' });

test.describe('shop the look: admin to the home hero', () => {
  let path = '';

  test.beforeAll(async ({ playwright }) => {
    const request = await playwright.request.newContext();
    const listing = await (await request.get(`${API}/api/storefront/listings?scope=new-in&inStockOnly=true&pageSize=1`)).json();
    path = (listing.tiles as { path: string }[])[0]?.path ?? '';
    await request.dispose();
  });

  test('LOOK-1 an address that is not a product address is refused beside the field', async ({ page }) => {
    await setFeatured(page, 'floral dress');
    await expect(page.getByText(/Enter the product address in lower case/)).toBeVisible();
  });

  test('LOOK-3 LOOK-5 LOOK-6 a published product shows as the card on a desktop, is hidden on a phone, and clearing the setting removes it', async ({ page, browser, request }) => {
    test.skip(path === '', 'the shop has no product that can be bought');
    const suffix = uniqueSuffix();

    await setFeatured(page, path);
    await expect(page.getByText('Saved. It goes live when you publish.')).toBeVisible();
    await publishFromAdmin(page, `e2e look ${suffix}`);
    await expect.poll(async () => (await request.get(`${API}/api/storefront/featured-look`)).status(), { timeout: WITHIN_MS, intervals: [1_000] }).toBe(200);

    const desktop = await browser.newContext({ viewport: { width: 1280, height: 900 }, baseURL: SHOP });
    const home = await desktop.newPage();
    await home.goto('/');
    const card = home.locator('.rp-hero aside.rp-look');
    await expect(card).toBeVisible();
    await expect(card.locator('a.rp-look__name')).toHaveAttribute('href', path);
    await expect(card.locator('a.rp-look__go')).toHaveAttribute('aria-label', /^Shop the /);
    const results = await new AxeBuilder({ page: home }).withTags(AXE_TAGS).analyze();
    expect(results.violations.map((v) => v.id)).toEqual([]);
    const html = await (await request.get(`${SHOP}/`)).text();
    expect(html).toContain('class="rp-look"'); // in the server HTML (LOOK-6)
    await desktop.close();

    const phone = await browser.newContext({ viewport: { width: 390, height: 844 }, baseURL: SHOP });
    const small = await phone.newPage();
    await small.goto('/');
    await expect(small.locator('.rp-look')).toBeHidden();
    await phone.close();

    // Put it back so other suites see the shop as seeded.
    await setFeatured(page, '');
    await expect(page.getByText('Saved. It goes live when you publish.')).toBeVisible();
    await publishFromAdmin(page, `e2e look restore ${suffix}`);
    await expect.poll(async () => (await request.get(`${API}/api/storefront/featured-look`)).status(), { timeout: WITHIN_MS, intervals: [1_000] }).toBe(204);
  });
});
