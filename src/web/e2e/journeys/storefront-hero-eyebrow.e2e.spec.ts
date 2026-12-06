import { Page, expect, test } from '@playwright/test';
import { uniqueSuffix } from '../support';

/**
 * Hero eyebrow (docs/specs/storefront/hero-eyebrow, HERO-1..5). Runs against the open Docker stack (admin :4201, API :8080, storefront :4000): the owner
 * edits the line above the home hero heading on the Settings screen and publishes; the home page shows it in the server HTML, and clearing it hides the line.
 */
const SHOP = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
const EYEBROW = '.rp-hero__copy .rp-eyebrow';

async function setEyebrow(page: Page, value: string): Promise<void> {
  await page.goto('/storefront/contact', { waitUntil: 'domcontentloaded' });
  await expect(page.getByRole('heading', { level: 1, name: 'Settings' })).toBeVisible();
  await page.getByLabel('Line above the heading').fill(value);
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

test.describe('hero eyebrow: admin to the home hero', () => {
  test('HERO-2 a line longer than 60 characters is refused beside the field', async ({ page }) => {
    await setEyebrow(page, 'x'.repeat(61));

    await expect(page.getByText(/Keep the hero line to 60 characters or fewer/)).toBeVisible();
  });

  test('HERO-3 the published line is in the home page server HTML, and clearing it hides the line', async ({ page, request }) => {
    const suffix = uniqueSuffix();

    await setEyebrow(page, `Eid collection ${suffix}`);
    await expect(page.getByText('Saved. It goes live when you publish.')).toBeVisible();
    await publishFromAdmin(page, `e2e eyebrow ${suffix}`);
    await expect.poll(async () => (await (await request.get(`${SHOP}/`)).text()).includes(`Eid collection ${suffix}`), { timeout: 60_000, intervals: [1_000] }).toBe(true);

    // Put it back to the words the hero always had, so other suites see the shop as seeded.
    await setEyebrow(page, 'Winter 2026 · Ages 1 to 8');
    await expect(page.getByText('Saved. It goes live when you publish.')).toBeVisible();
    await publishFromAdmin(page, `e2e eyebrow restore ${suffix}`);
    await expect.poll(async () => (await (await request.get(`${SHOP}/`)).text()).includes('Winter 2026 · Ages 1 to 8'), { timeout: 60_000, intervals: [1_000] }).toBe(true);
  });

  test('HERO-3 an empty line leaves the hero without an eyebrow', async ({ page, browser }) => {
    const suffix = uniqueSuffix();
    await setEyebrow(page, '');
    await expect(page.getByText('Saved. It goes live when you publish.')).toBeVisible();
    await publishFromAdmin(page, `e2e eyebrow empty ${suffix}`);

    const shop = await browser.newContext({ viewport: { width: 1280, height: 900 }, baseURL: SHOP });
    const home = await shop.newPage();
    await expect.poll(async () => {
      await home.goto('/');
      return home.locator(EYEBROW).count();
    }, { timeout: 60_000, intervals: [1_000] }).toBe(0);
    await shop.close();

    await setEyebrow(page, 'Winter 2026 · Ages 1 to 8');
    await publishFromAdmin(page, `e2e eyebrow restore ${suffix}`);
  });
});
