import AxeBuilder from '@axe-core/playwright';
import { expect, test } from '@playwright/test';

/**
 * Cookie banner (docs/specs/storefront/cookie-banner, CKB-1..8). Runs against the storefront container. Every other journey starts with the
 * choice already made (e2e/consent.storage.json); these start with no cookie, like a first visit.
 */
const BASE = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
const AXE_TAGS = ['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa'];

test.use({ baseURL: BASE, storageState: { cookies: [], origins: [] } });

const banner = (page: import('@playwright/test').Page) => page.getByRole('region', { name: 'Cookie preferences' });

test('CKB-7 the server HTML has no banner; a first visit shows it after the page starts, and it passes axe at three widths', async ({ page, request }) => {
  const html = await (await request.get('/girls')).text();
  expect(html).not.toContain('Cookie preferences');

  for (const width of [390, 768, 1280]) {
    await page.setViewportSize({ width, height: 800 });
    await page.goto('/girls', { waitUntil: 'networkidle' });
    await expect(banner(page)).toBeVisible();
    const results = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
    expect(results.violations.map((v) => `${v.id}: ${v.nodes[0]?.target}`), `at ${width}`).toEqual([]);
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflow, `at ${width}`).toBeLessThanOrEqual(0);
  }
});

test('CKB-1 CKB-8 three equal buttons in one row; only Accept all is marigold', async ({ page }) => {
  await page.goto('/girls', { waitUntil: 'networkidle' });
  const buttons = banner(page).getByRole('button');
  await expect(buttons).toHaveText(['Manage', 'Reject optional', 'Accept all']);
  const heights = await buttons.evaluateAll((els) => els.map((e) => Math.round(e.getBoundingClientRect().height)));
  expect(new Set(heights).size).toBe(1);
  await expect(banner(page).locator('.rp-btn--action')).toHaveText('Accept all');
  const tall = await buttons.evaluateAll((els) => els.every((e) => e.getBoundingClientRect().height >= 44));
  expect(tall, 'every banner button is at least 44px high').toBe(true);
});

test('CKB-2 CKB-4 Reject optional stores essential for the whole site, the banner stays away after a reload, and focus lands on the main content', async ({ page, context }) => {
  await page.goto('/girls', { waitUntil: 'networkidle' });
  await banner(page).getByRole('button', { name: 'Reject optional' }).click();
  await expect(banner(page)).toHaveCount(0);
  await expect(page.locator('#main')).toBeFocused();

  const cookie = (await context.cookies()).find((c) => c.name === 'romp-consent')!;
  expect(cookie.value).toBe('v1.essential');
  expect(cookie.path).toBe('/');
  expect(cookie.sameSite).toBe('Lax');
  expect(cookie.expires).toBeGreaterThan(Date.now() / 1000 + 300 * 24 * 3600);

  await page.reload({ waitUntil: 'networkidle' });
  await expect(banner(page)).toHaveCount(0);
});

test('CKB-3 CKB-5 Manage shows the essential cookies and an optional switch; the footer reopens the choice and Save choices changes it', async ({ page, context }) => {
  await page.goto('/girls', { waitUntil: 'networkidle' });
  await banner(page).getByRole('button', { name: 'Manage' }).click();
  await expect(banner(page)).toContainText('romp-guest');
  const sw = banner(page).getByRole('switch', { name: 'Optional cookies' });
  await expect(sw).not.toBeChecked();
  const results = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
  expect(results.violations.map((v) => v.id)).toEqual([]);
  await banner(page).getByRole('button', { name: 'Accept all' }).click();
  expect((await context.cookies()).find((c) => c.name === 'romp-consent')!.value).toBe('v1.all');

  await page.getByRole('button', { name: 'Cookie settings' }).click();
  await expect(banner(page)).toBeVisible();
  await expect(banner(page).getByRole('switch', { name: 'Optional cookies' })).toBeChecked();
  await banner(page).getByRole('switch', { name: 'Optional cookies' }).uncheck();
  await banner(page).getByRole('button', { name: 'Save choices' }).click();
  expect((await context.cookies()).find((c) => c.name === 'romp-consent')!.value).toBe('v1.essential');
  await expect(banner(page)).toHaveCount(0);
});

test('CKB-6 nothing optional is requested before a choice: only the shop\'s own origin is called', async ({ page }) => {
  const outside: string[] = [];
  page.on('request', (r) => {
    const url = new URL(r.url());
    if (!['localhost', '127.0.0.1'].includes(url.hostname) && url.protocol.startsWith('http')) outside.push(url.hostname);
  });
  await page.goto('/girls', { waitUntil: 'networkidle' });
  await expect(banner(page)).toBeVisible();
  expect(outside).toEqual([]);
});
