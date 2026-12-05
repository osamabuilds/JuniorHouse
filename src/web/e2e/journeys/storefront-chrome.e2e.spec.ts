import AxeBuilder from '@axe-core/playwright';
import { expect, test } from '@playwright/test';

/**
 * SCRUM-205 site chrome (header, mega-menu, mobile menu, search overlay, footer). Runs against the storefront
 * container (`docker compose up -d --no-deps storefront`). Until Story 3 adds the home page, the chrome is exercised on
 * the development-only /_foundations page.
 */
const BASE = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
const PAGE = '/_foundations';
const AXE_TAGS = ['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa'];
const summary = (r: { violations: { id: string; nodes: { target: unknown }[] }[] }) =>
  r.violations.map((v) => `${v.id}: ${v.nodes.map((n) => JSON.stringify(n.target)).join(', ')}`);

const VIEWPORTS = [
  { name: 'phone', width: 390, height: 844, desktop: false },
  { name: 'tablet', width: 768, height: 1024, desktop: false },
  { name: 'desktop', width: 1280, height: 900, desktop: true },
];

test.describe('chrome in the server HTML (no scripting)', () => {
  test.use({ baseURL: BASE });

  test('SC-1 SC-2 SC-3a the server returns the landmarks, the entries and the panel links, built from the lookup menu', async ({ request }) => {
    const menu = (await (await request.get('/api/storefront/menu')).json()) as ApiMenu;
    const html = await (await request.get(PAGE)).text();
    expect(html.match(/<header\b/g)?.length).toBe(1);
    expect(html.match(/<main\b/g)?.length).toBe(1);
    expect(html.match(/<footer\b/g)?.length).toBe(1);
    expect(html).toContain('aria-label="Primary"');
    // Audience entries come from the lookups (owner decision 2026-10-25), and every link of every panel is there although the panels are closed.
    for (const audience of menu.audiences) {
      expect(html).toContain(`>${audience.name}</`);
      for (const entry of audience.entries) expect(html).toContain(`href="${entry.path}"`);
    }
  });

  test('SC-10 the header search is a plain GET form to /search', async ({ request }) => {
    const html = await (await request.get(PAGE)).text();
    expect(html).toMatch(/<form[^>]*class="rp-search"[^>]*action="\/search"[^>]*method="get"|<form[^>]*action="\/search"[^>]*method="get"[^>]*class="rp-search"/);
  });

  test('SC-11 the footer links to the help and brand pages, shows WhatsApp and a newsletter form that posts without JavaScript', async ({ request }) => {
    const html = await (await request.get(PAGE)).text();
    for (const href of ['/delivery', '/exchanges', '/size-guide', '/contact', '/our-story', '/made-in-pakistan']) expect(html).toContain(`href="${href}"`);
    expect(html).toContain('href="https://wa.me/923315613217"');
    const footer = html.slice(html.indexOf('<footer'), html.indexOf('</footer>'));
    expect(footer).toMatch(/<form[^>]*method="post"[^>]*action="\/newsletter\/subscribe"|<form[^>]*action="\/newsletter\/subscribe"[^>]*method="post"/);
    expect(footer).toMatch(/type="email"/);
  });
});

for (const vp of VIEWPORTS) {
  test.describe(`chrome at ${vp.name} (${vp.width}px)`, () => {
    test.use({ baseURL: BASE, viewport: { width: vp.width, height: vp.height } });

    test('CR-2 header layout (CR-1 superseded by design-v10-foundation: desktop is nav, centred wordmark, search and tools on one row); below 64rem it is menu button, search icon, then the centred wordmark', async ({ page }) => {
      await page.goto(PAGE);
      const box = async (sel: string) => page.locator(`header ${sel}`).first().boundingBox();
      const wordmark = await box('a[aria-label], .rp-wordmark, a:has(.rp-wordmark)');
      if (vp.desktop) {
        const nav = await box('nav');
        // From 64rem to 84rem the field is the search icon (design-v10-shell SH-3), which sits with the nav on the left.
        const fieldShown = await page.locator('header .rp-search').isVisible();
        const field = fieldShown ? await box('.rp-search') : null;
        const search = field ?? (await box('.rp-search-btn'));
        expect(wordmark && nav && search).toBeTruthy();
        // One row: their vertical centres sit within a few pixels of each other, left to right.
        const mid = (b: { y: number; height: number }) => b.y + b.height / 2;
        expect(Math.abs(mid(wordmark!) - mid(nav!))).toBeLessThan(12);
        expect(Math.abs(mid(search!) - mid(nav!))).toBeLessThan(12);
        expect(nav!.x).toBeLessThan(wordmark!.x);
        if (field) expect(wordmark!.x).toBeLessThan(search!.x);
        else expect(search!.x).toBeLessThan(nav!.x);
      } else {
        const menu = await page.locator('header button[aria-label*="enu" i]').first().boundingBox();
        const searchIcon = await page.locator('header button[aria-label*="earch" i]').first().boundingBox();
        expect(menu && wordmark && searchIcon).toBeTruthy();
        expect(menu!.x).toBeLessThan(wordmark!.x);
        expect(menu!.x).toBeLessThan(searchIcon!.x);
        expect(searchIcon!.x).toBeLessThan(wordmark!.x);
      }
    });

    test('SC-16 SC-19 CR-6 no horizontal scroll, no axe violations, every chrome control is at least 44px', async ({ page }) => {
      await page.goto(PAGE);
      const results = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
      expect(summary(results)).toEqual([]);
      const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
      expect(overflow).toBeLessThanOrEqual(0);
      const small = await page.$$eval('header :is(button, input, a), footer :is(button, input, a)', (els) =>
        els
          .filter((e) => (e as HTMLElement).offsetParent !== null)
          .filter((e) => e.getBoundingClientRect().height < 44)
          .map((e) => e.outerHTML.slice(0, 90)),
      );
      expect(small).toEqual([]);
    });

    if (vp.desktop) {
      test('SC-3a SC-6 a click opens the first audience panel, Escape closes it and returns focus; hover does not open it', async ({ page, request }) => {
        const audience = await firstAudience(request);
        test.skip(!audience, 'no audience in the lookup menu yet');
        await page.goto(PAGE);
        const button = page.getByRole('button', { name: audience!.name, exact: true });
        await button.hover();
        await expect(button).toHaveAttribute('aria-expanded', 'false');
        await button.click();
        await expect(button).toHaveAttribute('aria-expanded', 'true');
        const first = audience!.entries.find((e) => e.kind === 'category') ?? audience!.entries[0];
        await expect(page.getByRole('link', { name: first.label, exact: true }).first()).toBeVisible();
        const open = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
        expect(summary(open)).toEqual([]);
        await page.keyboard.press('Escape');
        await expect(button).toHaveAttribute('aria-expanded', 'false');
        await expect(button).toBeFocused();
      });

      test('SC-5 the panel offers an age link per age with the age code', async ({ page, request }) => {
        const audience = await firstAudience(request);
        const ages = audience?.entries.filter((e) => e.kind === 'age') ?? [];
        test.skip(ages.length === 0, 'no age links in this shop');
        await page.goto(PAGE);
        await page.getByRole('button', { name: audience!.name, exact: true }).click();
        for (const age of ages) await expect(page.locator(`header a[href="${age.path}"]`)).toHaveCount(1);
      });
    } else {
      test('SC-7 SC-8 the menu button opens a dialog with nested accordions; Escape closes it and returns focus', async ({ page, request }) => {
        const audience = await firstAudience(request);
        test.skip(!audience, 'no audience in the lookup menu yet');
        await page.goto(PAGE);
        const opener = page.getByRole('button', { name: 'Open menu' });
        await opener.click();
        const dialog = page.getByRole('dialog', { name: 'Menu' });
        await expect(dialog).toBeVisible();
        await dialog.getByText(audience!.name, { exact: true }).first().click();
        const category = audience!.entries.find((e) => e.kind === 'category');
        if (category) {
          await dialog.getByText('Categories', { exact: true }).first().click();
          await expect(dialog.getByRole('link', { name: category.label, exact: true })).toBeVisible();
        }
        const open = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
        expect(summary(open)).toEqual([]);
        await page.keyboard.press('Escape');
        await expect(dialog).toBeHidden();
        await expect(opener).toBeFocused();
      });
    }

    test('SC-9 SC-10 the search overlay shows suggestions after typing and Enter goes to /search?q=', async ({ page }) => {
      await page.goto(PAGE);
      await page.getByRole('button', { name: 'Search' }).or(page.getByRole('searchbox', { name: 'Search' }).first()).first().click();
      const dialog = page.getByRole('dialog', { name: 'Search' });
      await expect(dialog).toBeVisible();
      const open = await new AxeBuilder({ page }).withTags(AXE_TAGS).analyze();
      expect(summary(open)).toEqual([]);
      const field = dialog.getByRole('searchbox', { name: 'Search' });
      await field.fill('shirt');
      await expect(dialog.getByRole('heading', { name: 'Suggestions' })).toBeVisible();
      // SRC (search spec, behaviour 1): up to 8 suggestions. The earlier limit of 4 predates the real autosuggest.
      expect(await dialog.locator('.rp-suggestions li').count()).toBeLessThanOrEqual(8);
      await field.press('Enter');
      await expect(page).toHaveURL(/\/search\?q=shirt/);
    });

    test('SC-9 markup typed into search is shown as text', async ({ page }) => {
      await page.goto(PAGE);
      await page.getByRole('button', { name: 'Search' }).or(page.getByRole('searchbox', { name: 'Search' }).first()).first().click();
      const dialog = page.getByRole('dialog', { name: 'Search' });
      await dialog.getByRole('searchbox', { name: 'Search' }).fill('<img src=x onerror=alert(1)>');
      await expect(dialog.getByText('Nothing for')).toBeVisible();
      expect(await dialog.locator('img[src="x"]').count()).toBe(0);
    });
  });
}

test.describe('chrome accessibility details', () => {
  test.use({ baseURL: BASE, viewport: { width: 1280, height: 900 } });

  test('SC-1 the skip link is the first tab stop and moves focus to main', async ({ page }) => {
    await page.goto(PAGE);
    await page.keyboard.press('Tab');
    const skip = page.getByRole('link', { name: 'Skip to content' });
    await expect(skip).toBeFocused();
    await page.keyboard.press('Enter');
    await expect(page.locator('main')).toBeFocused();
  });

  test('SC-18 reduced motion removes the dialog animation', async ({ page }) => {
    await page.emulateMedia({ reducedMotion: 'reduce' });
    await page.setViewportSize({ width: 390, height: 844 });
    await page.goto(PAGE);
    await page.getByRole('button', { name: 'Open menu' }).click();
    const name = await page.locator('dialog[open].rp-sheet').evaluate((e) => getComputedStyle(e).animationName);
    expect(name).toBe('none');
  });
});

interface ApiMenu { audiences: { name: string; entries: { kind: string; label: string; path: string }[] }[] }

/** The first audience of the lookup-built menu, or null when the shop has no listable product yet. */
async function firstAudience(request: import('@playwright/test').APIRequestContext): Promise<ApiMenu['audiences'][number] | null> {
  const menu = (await (await request.get(`${BASE}/api/storefront/menu`)).json()) as ApiMenu;
  return menu.audiences[0] ?? null;
}
