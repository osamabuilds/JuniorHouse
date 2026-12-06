import { launchPages } from './launch-pages';
import { launchSettings } from './launch-settings';

/** The facts a page may quote: the admin's known list (SettingsFacts.Keys). */
const KNOWN_FACTS = ['contact.whatsapp', 'contact.email', 'contact.hours', 'exchange.window', 'exchange.conditions', 'delivery.rules'];

/**
 * docs/specs/storefront/content-pages-v2 (CPV-2): every approved page meets the rules the admin enforces when a page is saved, so none can be
 * rejected at publish for its wording: a description of 155 characters or fewer, at most 60 blocks, the first heading at level 2, headings only at
 * levels 2 and 3, and only known facts. The same rules are checked on the seeded rows in the API tests.
 */
describe('launch pages (content-pages-v2)', () => {
  const pages = Object.entries(launchPages);

  it('CPV-1 has the ten approved pages, including faq and care-guide, each under its own address', () => {
    expect(pages.map(([key]) => key)).toEqual(['delivery', 'exchanges', 'size-guide', 'our-story', 'made-in-pakistan', 'contact', 'faq', 'care-guide', 'privacy', 'terms']);
    for (const [key, page] of pages) expect(page.slug).toBe(key);
  });

  it('CPV-3 privacy and terms are drafts; the rest keep the published status of the approved content', () => {
    for (const [key, page] of pages) expect(page.status, key).toBe(key === 'privacy' || key === 'terms' ? 'draft' : 'published');
  });

  it.each(pages)('CPV-2 %s meets the page rules', (key, page) => {
    expect(page.description.length, 'description').toBeGreaterThan(0);
    expect(page.description.length, 'description').toBeLessThanOrEqual(155);
    expect(page.blocks.length, 'blocks').toBeLessThanOrEqual(60);

    const headings = page.blocks.filter((b) => b.type === 'heading');
    expect(headings[0]?.level, 'first heading').toBe(2);
    for (const h of headings) expect([2, 3], `${key} heading level`).toContain(h.level);

    for (const b of page.blocks) if (b.type === 'fact') expect(KNOWN_FACTS, `${key} fact`).toContain(b.key);
    for (const b of page.blocks) if (b.type === 'paragraph' || b.type === 'callout') expect(b.text.length, 'paragraph').toBeLessThanOrEqual(5000);
  });

  it('CPV-2 no heading skips a level and every table row has a cell for every column', () => {
    for (const [key, page] of pages) {
      let level = 1;
      for (const b of page.blocks) {
        if (b.type !== 'heading') continue;
        expect(b.level - level, `${key} skips a level`).toBeLessThanOrEqual(1);
        level = b.level;
      }
      for (const b of page.blocks) if (b.type === 'table') for (const row of b.rows) expect(row.length, key).toBe(b.headers.length);
    }
  });

  it('CPV-1 titles are unique, so no two pages share a menu entry or a browser tab title', () => {
    const titles = pages.map(([, p]) => p.title);
    expect(new Set(titles).size).toBe(titles.length);
  });

  it('CPV-4 the footer Help column carries the two new links, before Contact', () => {
    const help = launchSettings.footer.find((c) => c.title === 'Help')!;
    const labels = help.links.map((l) => l.label);
    expect(labels.slice(0, 6)).toEqual(['Delivery', 'Exchanges', 'Size guide', 'Questions and answers', 'Caring for kids clothes', 'Contact']);
    expect(help.links.filter((l) => l.target.kind === 'page').map((l) => (l.target as { slug: string }).slug)).toEqual(expect.arrayContaining(['faq', 'care-guide']));
  });

  it('CPV-1 the page list of the settings names every page by its approved title', () => {
    expect(launchSettings.pages.map((p) => `${p.slug}|${p.title}`)).toEqual(pages.map(([key, p]) => `${key}|${p.title}`));
  });
});
