import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { COLLECTIONS_COPY, allListingPaths, listingCopyFor, pagedTitle } from './listing-copy';

/** The rows of docs/content/listings.md, read the way a person would: path, title, description, heading, lead (the small character counts dropped). */
function approvedRows(): Record<string, { title: string; description: string; heading: string; lead: string }> {
  const md = readFileSync(join(process.cwd(), '../../docs/content/listings.md'), 'utf8').replace(/\r\n/g, '\n');
  const rows: Record<string, { title: string; description: string; heading: string; lead: string }> = {};
  for (const line of md.split('\n')) {
    if (!line.startsWith('| `/')) continue;
    const cells = line.split(/(?<!\\)\|/).slice(1, -1).map((c) => c.replace(/\\\|/g, '|').replace(/<sub>\d+<\/sub>/g, '').trim());
    rows[cells[0].replace(/`/g, '')] = { title: cells[1], description: cells[2], heading: cells[3], lead: cells[4] };
  }
  return rows;
}

/**
 * docs/specs/storefront/listing-copy (LC-1..5): the approved <title>, description, <h1> and lead line of every listing page, in one place in code,
 * equal to docs/content/listings.md word for word, within the title (60) and description (155) limits, and unique per page.
 */
describe('listing copy (listing-copy)', () => {
  const rows = approvedRows();

  it('LC-1 has all eighteen rows of listings.md, and the copy equals the document word for word', () => {
    expect(Object.keys(rows)).toHaveLength(18);
    for (const [path, row] of Object.entries(rows)) expect(listingCopyFor(path), path).toEqual(row);
  });

  it('LC-1 covers the girls, the boys, the eleven audience categories, winter, summer, new in, sale and collections', () => {
    const paths = Object.keys(rows);
    expect(paths).toEqual(expect.arrayContaining(['/girls', '/boys', '/collections/winter', '/collections/summer', '/new-in', '/sale', '/collections']));
    expect(paths.filter((p) => /^\/(girls|boys)\/[a-z-]+$/.test(p))).toHaveLength(11);
    expect(COLLECTIONS_COPY).toBe(listingCopyFor('/collections'));
  });

  it('LC-2 every title ends "| Romp Kids" and has 60 characters or fewer; every description has 155 or fewer', () => {
    for (const path of allListingPaths()) {
      const c = listingCopyFor(path)!;
      expect(c.title.endsWith(' | Romp Kids'), path).toBe(true);
      expect(c.title.length, `${path} title`).toBeLessThanOrEqual(60);
      expect(c.description.length, `${path} description`).toBeLessThanOrEqual(155);
      expect(c.heading.length, path).toBeGreaterThan(0);
      expect(c.lead.length, path).toBeGreaterThan(0);
    }
  });

  it('LC-3 titles and descriptions are unique across all listing pages', () => {
    const copy = allListingPaths().map((p) => listingCopyFor(p)!);
    expect(new Set(copy.map((c) => c.title)).size).toBe(copy.length);
    expect(new Set(copy.map((c) => c.description)).size).toBe(copy.length);
  });

  it('LC-4 the season and category pages follow the pattern, for both seasons and all six categories', () => {
    expect(listingCopyFor('/collections/winter/jackets')).toEqual({
      title: 'Winter jackets for kids, 1 to 8 years | Romp Kids',
      description: "Kids' winter jackets for ages 1 to 8, for girls and boys: hooded puffers, quilted and denim jackets. Cash on delivery across Pakistan.",
      heading: 'Winter jackets',
      lead: 'Hooded puffers, quilted and denim jackets that keep out the cold without the bulk.',
    });
    expect(allListingPaths().filter((p) => /^\/collections\/(winter|summer)\/[a-z-]+$/.test(p))).toHaveLength(12);
    expect(listingCopyFor('/collections/summer/t-shirts')!.heading).toBe('Summer T-shirts');
  });

  it('LC-4 the dresses lead keeps its words without the occasions, which belong to the girls\' dresses page only', () => {
    expect(listingCopyFor('/collections/winter/dresses')!.lead).not.toMatch(/Eid|birthdays|weddings/);
    expect(listingCopyFor('/girls/dresses')!.lead).toMatch(/Eid, birthdays and weddings/);
  });

  it('LC-5 a page that is not in the document keeps the generic wording (null), and a trailing slash or query string does not matter', () => {
    expect(listingCopyFor('/girls/new-in')).toBeNull();
    expect(listingCopyFor('/boys/dresses')).toBeNull();
    expect(listingCopyFor('/collections/autumn')).toBeNull();
    expect(listingCopyFor('/collections/winter/hats')).toBeNull();
    expect(listingCopyFor('/girls/?page=2')).toBe(listingCopyFor('/girls'));
  });

  it('LC-3 a later page of a listing keeps its own title', () => {
    expect(pagedTitle("Girls' clothes, ages 1 to 8 | Romp Kids", 1)).toBe("Girls' clothes, ages 1 to 8 | Romp Kids");
    expect(pagedTitle("Girls' clothes, ages 1 to 8 | Romp Kids", 3)).toBe("Girls' clothes, ages 1 to 8, page 3 | Romp Kids");
  });
});
