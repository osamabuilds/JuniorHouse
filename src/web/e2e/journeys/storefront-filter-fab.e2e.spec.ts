import AxeBuilder from '@axe-core/playwright';
import { expect, test } from '@playwright/test';

/** Phone "Filter and sort" floating button (docs/specs/storefront/design-v10-card-listing, FAB-1). Secure stack, see CLAUDE.md. */
const BASE = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
test.use({ baseURL: BASE });

test.describe('phone', () => {
  test.use({ viewport: { width: 390, height: 844 } });

  test('FAB-1 the button floats at the bottom, is 44px high, opens the sheet, and the page passes axe', async ({ page }) => {
    await page.goto('/girls', { waitUntil: 'networkidle' });
    const fab = page.locator('.rp-filterfab > summary');
    await expect(fab).toBeVisible();
    const box = (await fab.boundingBox())!;
    expect(box.height).toBeGreaterThanOrEqual(44);
    expect(Math.abs(box.x + box.width / 2 - 195)).toBeLessThan(2);
    expect(box.y + box.height).toBeGreaterThan(844 - 40);
    await page.mouse.wheel(0, 1500);
    await expect(fab).toBeInViewport();
    const results = await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']).analyze();
    expect(results.violations.map((v) => `${v.id}: ${v.nodes[0]?.target}`)).toEqual([]);
    await fab.click();
    await expect(page.getByRole('button', { name: 'Close filters' })).toBeVisible();
  });
});

test.describe('desktop', () => {
  test.use({ viewport: { width: 1280, height: 900 } });
  test('FAB-1 from 64rem there is no floating button', async ({ page }) => {
    await page.goto('/girls', { waitUntil: 'networkidle' });
    await expect(page.locator('.rp-filterfab > summary')).toBeHidden();
  });
});
