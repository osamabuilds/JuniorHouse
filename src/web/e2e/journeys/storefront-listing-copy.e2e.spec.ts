import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { expect, test } from '@playwright/test';

/**
 * Listing copy (docs/specs/storefront/listing-copy, LC-1 to LC-5): every listing page in docs/content/listings.md answers with its approved title,
 * meta description, h1 and lead line in the server HTML, and the titles are unique across the pages. Read-only. Runs against the storefront container.
 */
const BASE = process.env['STOREFRONT_BASE_URL'] ?? 'http://localhost:4000';
test.use({ baseURL: BASE });

interface Row { path: string; title: string; description: string; heading: string; lead: string }

function rows(): Row[] {
  const md = readFileSync(join(process.cwd(), '../../docs/content/listings.md'), 'utf8').replace(/\r\n/g, '\n');
  const out: Row[] = [];
  for (const line of md.split('\n')) {
    if (!line.startsWith('| `/')) continue;
    const c = line.split(/(?<!\)\|/).slice(1, -1).map((x) => x.replace(/\\|/g, '|').replace(/<sub>\d+<\/sub>/g, '').trim());
    out.push({ path: c[0].replace(/`/g, ''), title: c[1], description: c[2], heading: c[3], lead: c[4] });
  }
  return out;
}

const decode = (s: string) => s.replace(/&#39;|&#x27;/g, "'").replace(/&quot;/g, '"').replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&');
const ALL = rows();
const titles = new Map<string, string>();

test('LC-1 the document has the eighteen rows', () => {
  expect(ALL).toHaveLength(18);
});

for (const row of ALL) {
  test(`LC-2 ${row.path} server-renders its approved title, description, h1 and lead line`, async ({ request }) => {
    const res = await request.get(row.path);
    expect(res.status()).toBe(200);
    const html = await res.text();

    const title = decode(/<title>([^<]*)<\/title>/.exec(html)![1]);
    expect(title).toBe(row.title);
    expect(title.length).toBeLessThanOrEqual(60);
    expect(decode(/<meta name="description" content="([^"]*)"/.exec(html)![1])).toBe(row.description);
    expect(html.match(/<h1\b/g)).toHaveLength(1);
    expect(decode(/<h1[^>]*>([^<]*)<\/h1>/.exec(html)![1]).trim()).toBe(row.heading);
    expect(decode(html)).toContain(row.lead);

    // LC-3: no two listing pages share a title.
    expect(titles.get(row.title), `${row.path} repeats the title of ${titles.get(row.title)}`).toBeUndefined();
    titles.set(row.title, row.path);
  });
}

for (const season of ['winter', 'summer']) {
  for (const category of ['t-shirts', 'sweaters', 'jackets', 'trousers', 'shorts', 'dresses']) {
    test(`LC-4 /collections/${season}/${category} follows the season pattern`, async ({ request }) => {
      const res = await request.get(`/collections/${season}/${category}`);
      expect(res.status()).toBe(200);
      const html = await res.text();
      const title = decode(/<title>([^<]*)<\/title>/.exec(html)![1]);
      const word = category === 't-shirts' ? 'T-shirts' : category;

      expect(title.startsWith(`${season[0].toUpperCase()}${season.slice(1)} ${word}`)).toBe(true);
      expect(title.endsWith(' | Romp Kids')).toBe(true);
      expect(title.length).toBeLessThanOrEqual(60);
      expect(decode(/<h1[^>]*>([^<]*)<\/h1>/.exec(html)![1]).trim()).toBe(`${season[0].toUpperCase()}${season.slice(1)} ${word}`);
      expect(decode(/<meta name="description" content="([^"]*)"/.exec(html)![1]).length).toBeLessThanOrEqual(155);
    });
  }
}
