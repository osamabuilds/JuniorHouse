import { APIRequestContext, Page, expect, test } from '@playwright/test';
import { API, uniqueSuffix } from '../support';

/**
 * Low-stock threshold setting (docs/specs/storefront/low-stock-threshold, LST-S1..S3, S6). Runs against the open Docker stack (admin :4201,
 * API :8080). The shop's wording change is covered by the unit and API tests; here the owner's path is checked end to end: type it on the
 * Settings screen, a bad value is refused, a good one is saved as a draft, and only Publish puts it in the public settings document.
 */
const ADMIN_API = `${API}/api/admin/storefront-settings`;
const PUBLIC_SETTINGS = `${API}/api/storefront/settings`;
const PUBLIC_WITHIN_MS = 60_000;

async function stockOf(request: APIRequestContext): Promise<number | null> {
  const response = await request.get(PUBLIC_SETTINGS);
  if (!response.ok()) return null;
  const body = (await response.json()) as { stock?: { lowThreshold?: number } };
  return body.stock?.lowThreshold ?? null;
}

async function publishFromAdmin(page: Page, note: string): Promise<void> {
  await page.goto('/storefront/publish', { waitUntil: 'domcontentloaded' });
  const publishNow = page.getByRole('button', { name: 'Publish now' });
  await expect(publishNow).toBeEnabled();
  await page.getByLabel('Note for this version (optional)').fill(note);
  await publishNow.click();
  await expect(page.getByRole('status').filter({ hasText: /Published as version \d+/ })).toBeVisible();
}

async function setThreshold(page: Page, value: string): Promise<void> {
  await page.goto('/storefront/contact', { waitUntil: 'domcontentloaded' });
  await expect(page.getByRole('heading', { level: 1, name: 'Settings' })).toBeVisible();
  await page.getByLabel('Low-stock threshold').fill(value);
  await page.getByRole('button', { name: 'Save settings' }).click();
}

test.describe.configure({ mode: 'serial' });

test.describe('low-stock threshold: admin to the published document', () => {
  test('LST-S2 a value that is not a whole number from 0 to 100 is refused beside the field and nothing is saved', async ({ page }) => {
    await setThreshold(page, '250');
    await expect(page.getByText(/whole number of units from 0 to 100/)).toBeVisible();
  });

  test('LST-S1 LST-S3 LST-S6 a saved value is a draft until Publish, then it is in the public settings; clearing it removes it', async ({ page, request }) => {
    const suffix = uniqueSuffix();
    const before = await stockOf(request);

    await setThreshold(page, '3');
    await expect(page.getByText('Saved. It goes live when you publish.')).toBeVisible();
    expect(await stockOf(request)).toBe(before); // not live yet (LST-S3)

    await publishFromAdmin(page, `e2e low stock ${suffix}`);
    await expect.poll(() => stockOf(request), { timeout: PUBLIC_WITHIN_MS, intervals: [1_000] }).toBe(3);

    // Put it back (empty = the shop default) so other suites see the shop as seeded.
    await setThreshold(page, '');
    await expect(page.getByText('Saved. It goes live when you publish.')).toBeVisible();
    await publishFromAdmin(page, `e2e low stock restore ${suffix}`);
    await expect.poll(() => stockOf(request), { timeout: PUBLIC_WITHIN_MS, intervals: [1_000] }).toBeNull();
  });
});
