/**
 * The approved copy of every listing page (docs/content/listings.md, applied by docs/specs/storefront/listing-copy): the <title>, the meta
 * description, the <h1> and the one lead line under it. It lives in one place so it can later move to the settings without a schema change: a
 * page that has no entry here keeps the generic wording the shop built before (the API's page title and a count). Titles already end with the
 * site name ("| Romp Kids", owner decision), so the SEO service must not add another.
 */
export interface ListingCopy {
  readonly title: string;
  readonly description: string;
  readonly heading: string;
  readonly lead: string;
}

const SITE = ' | Romp Kids';

/** The 18 pages written out one by one in docs/content/listings.md. Generated from it; edit the markdown first. */
const ROWS: Readonly<Record<string, ListingCopy>> = {
  '/girls': {
    title: 'Girls\' clothes, ages 1 to 8 | Romp Kids',
    description: 'Shop girls\' western wear for ages 1 to 8: dresses and frocks, T-shirts, sweaters, jackets, jeans and shorts. Cash on delivery across Pakistan.',
    heading: 'Girls',
    lead: 'Dresses and frocks, T-shirts, sweaters, jackets, jeans and shorts for ages 1 to 8.',
  },
  '/boys': {
    title: 'Boys\' clothes, ages 1 to 8 | Romp Kids',
    description: 'Shop boys\' western wear for ages 1 to 8: T-shirts and polos, hoodies and sweaters, jackets, jeans, joggers and shorts. Cash on delivery across Pakistan.',
    heading: 'Boys',
    lead: 'T-shirts, hoodies, jackets, jeans and shorts for ages 1 to 8, made for play.',
  },
  '/girls/dresses': {
    title: 'Girls\' dresses and frocks, 1 to 8 years | Romp Kids',
    description: 'Girls\' dresses and frocks for ages 1 to 8: cotton day dresses, tiered and denim styles, and party dresses for Eid and birthdays. Cash on delivery.',
    heading: 'Girls\' dresses and frocks',
    lead: 'Soft cotton day dresses and party frocks for Eid, birthdays and weddings, sizes 1Y to 8Y.',
  },
  '/girls/t-shirts': {
    title: 'Girls\' T-shirts and tops, 1 to 8 years | Romp Kids',
    description: 'Girls\' T-shirts and tops for ages 1 to 8: soft cotton tees, graphic prints, stripes and long sleeves. Easy exchange if the size is wrong.',
    heading: 'Girls\' T-shirts',
    lead: 'Soft cotton tees in prints, stripes and plain colours, short and long sleeve.',
  },
  '/girls/sweaters': {
    title: 'Girls\' sweaters and hoodies, 1 to 8 years | Romp Kids',
    description: 'Warm girls\' sweaters, cardigans, sweatshirts and hoodies for ages 1 to 8, in cotton knits and soft fleece. Cash on delivery across Pakistan.',
    heading: 'Girls\' sweaters and hoodies',
    lead: 'Knits, sweatshirts and hoodies to layer through Pakistani winters.',
  },
  '/girls/jackets': {
    title: 'Girls\' jackets and puffers, 1 to 8 years | Romp Kids',
    description: 'Girls\' winter jackets for ages 1 to 8: hooded puffers, quilted jackets and denim jackets. Warm, light and easy to zip. Cash on delivery.',
    heading: 'Girls\' jackets',
    lead: 'Hooded puffers, quilted and denim jackets that keep out the cold without the bulk.',
  },
  '/girls/trousers': {
    title: 'Girls\' jeans and trousers, 1 to 8 years | Romp Kids',
    description: 'Girls\' jeans, wide-leg trousers and joggers for ages 1 to 8, with soft waists made for play. Cash on delivery and easy exchanges.',
    heading: 'Girls\' jeans and trousers',
    lead: 'Jeans, wide-leg trousers and joggers with comfortable, easy waists.',
  },
  '/girls/shorts': {
    title: 'Girls\' shorts, 1 to 8 years | Romp Kids',
    description: 'Girls\' shorts for ages 1 to 8: denim and cotton shorts with comfortable elasticated waists for hot days. Cash on delivery across Pakistan.',
    heading: 'Girls\' shorts',
    lead: 'Denim and cotton shorts with soft waists, made for summer play.',
  },
  '/boys/t-shirts': {
    title: 'Boys\' T-shirts and polos, 1 to 8 years | Romp Kids',
    description: 'Boys\' T-shirts and polo shirts for ages 1 to 8: graphic tees, stripes and plain cotton. Soft, breathable and easy to wash. Cash on delivery.',
    heading: 'Boys\' T-shirts and polos',
    lead: 'Graphic tees, stripes, plain cotton and polo shirts for every day.',
  },
  '/boys/sweaters': {
    title: 'Boys\' sweaters and hoodies, 1 to 8 years | Romp Kids',
    description: 'Boys\' hoodies, sweatshirts and knitted sweaters for ages 1 to 8, in cotton and warm fleece for winter. Cash on delivery across Pakistan.',
    heading: 'Boys\' sweaters and hoodies',
    lead: 'Hoodies, sweatshirts and knits to layer when the weather turns.',
  },
  '/boys/jackets': {
    title: 'Boys\' jackets and puffers, 1 to 8 years | Romp Kids',
    description: 'Boys\' winter jackets for ages 1 to 8: hooded puffers, quilted jackets and bombers. Warm, light and made for play. Cash on delivery.',
    heading: 'Boys\' jackets',
    lead: 'Hooded puffers, quilted jackets and bombers, warm without the weight.',
  },
  '/boys/trousers': {
    title: 'Boys\' jeans, joggers and trousers, 1 to 8 years | Romp Kids',
    description: 'Boys\' jeans, joggers, cargo and chino trousers for ages 1 to 8, with easy waists and room to move. Cash on delivery and easy exchanges.',
    heading: 'Boys\' jeans and trousers',
    lead: 'Jeans, joggers, cargos and chinos built for knees that never stop.',
  },
  '/boys/shorts': {
    title: 'Boys\' shorts, 1 to 8 years | Romp Kids',
    description: 'Boys\' shorts for ages 1 to 8: denim, cargo and jogger shorts with comfortable waists for hot Pakistani summers. Cash on delivery.',
    heading: 'Boys\' shorts',
    lead: 'Denim, cargo and jogger shorts for long, hot days.',
  },
  '/collections/winter': {
    title: 'Winter clothes for kids, ages 1 to 8 | Romp Kids',
    description: 'Warm winter wear for children aged 1 to 8: puffer jackets, hoodies, sweaters, jeans and joggers for girls and boys. Cash on delivery across Pakistan.',
    heading: 'Winter',
    lead: 'Puffers, hoodies, knits and jeans for cold mornings and playground days.',
  },
  '/collections/summer': {
    title: 'Summer clothes for kids, ages 1 to 8 | Romp Kids',
    description: 'Light summer clothes for children aged 1 to 8: cotton T-shirts, shorts and dresses for girls and boys, cool enough for Pakistani heat.',
    heading: 'Summer',
    lead: 'Breathable cotton T-shirts, shorts and dresses for long, hot days.',
  },
  '/new-in': {
    title: 'New in: kids western wear | Romp Kids',
    description: 'The newest western wear for kids aged 1 to 8: T-shirts, sweaters, jackets, jeans, shorts and dresses. Cash on delivery.',
    heading: 'New in',
    lead: 'The latest pieces for girls and boys, newest first.',
  },
  '/sale': {
    title: 'Kids clothes sale, ages 1 to 8 | Romp Kids',
    description: 'Kids western wear on sale for ages 1 to 8, while sizes last. Prices shown already include the discount. Cash on delivery across Pakistan.',
    heading: 'Sale',
    lead: 'Reduced while sizes last. The price shown already includes the discount.',
  },
  '/collections': {
    title: 'Collections: Winter, Summer and more | Romp Kids',
    description: 'Shop Romp Kids collections by season and edit: winter layers, summer cotton and more western wear for ages 1 to 8, delivered across Pakistan.',
    heading: 'Collections',
    lead: 'Western wear by season, plus edits of pieces that belong together.',
  },
};

/**
 * The season-and-category pattern at the end of listings.md (for example /collections/winter/jackets): a season word with the category words of the
 * table above. The descriptors are the table's own words; the lead is the matching girls row's lead (the dresses lead keeps its words without the
 * occasions, which belong to the girls' dresses page only).
 */
const CATEGORIES: Readonly<Record<string, { readonly noun: string; readonly descriptor: string; readonly lead: string }>> = {
  't-shirts': { noun: 'T-shirts', descriptor: 'soft cotton tees, graphic prints, stripes and polos', lead: 'Soft cotton tees in prints, stripes and plain colours, short and long sleeve.' },
  sweaters: { noun: 'sweaters', descriptor: 'sweatshirts, hoodies and cotton knits', lead: 'Knits, sweatshirts and hoodies to layer through Pakistani winters.' },
  jackets: { noun: 'jackets', descriptor: 'hooded puffers, quilted and denim jackets', lead: 'Hooded puffers, quilted and denim jackets that keep out the cold without the bulk.' },
  trousers: { noun: 'trousers', descriptor: 'jeans, joggers and easy-waist trousers', lead: 'Jeans, wide-leg trousers and joggers with comfortable, easy waists.' },
  shorts: { noun: 'shorts', descriptor: 'denim, cargo and jogger shorts', lead: 'Denim and cotton shorts with soft waists, made for summer play.' },
  dresses: { noun: 'dresses', descriptor: 'cotton day dresses, tiered and denim styles', lead: 'Soft cotton day dresses and party frocks, sizes 1Y to 8Y.' },
};

const SEASONS: Readonly<Record<string, string>> = { winter: 'Winter', summer: 'Summer' };

function seasonCategory(season: string, category: string): ListingCopy | null {
  const s = SEASONS[season];
  const c = CATEGORIES[category];
  if (!s || !c) return null;
  const heading = `${s} ${c.noun}`;
  const long = `${heading} for kids, 1 to 8 years${SITE}`;
  return {
    // "Drop 'for kids' if needed" to stay at 60 characters or fewer.
    title: long.length <= 60 ? long : `${heading}, 1 to 8 years${SITE}`,
    description: `Kids' ${s.toLowerCase()} ${c.noun} for ages 1 to 8, for girls and boys: ${c.descriptor}. Cash on delivery across Pakistan.`,
    heading,
    lead: c.lead,
  };
}

/** The Collections index page's copy (it has its own container, so it reads the same data). */
export const COLLECTIONS_COPY: ListingCopy = ROWS['/collections'];

/** The approved copy of a listing page by its path (no query string), or null when the page keeps the generic wording. */
export function listingCopyFor(path: string): ListingCopy | null {
  let clean = path.split('?')[0];
  while (clean.length > 1 && clean.endsWith('/')) clean = clean.slice(0, -1);
  const row = ROWS[clean];
  if (row) return row;
  const parts = clean.split('/').filter(Boolean);
  return parts.length === 3 && parts[0] === 'collections' ? seasonCategory(parts[1], parts[2]) : null;
}

/** Page two onwards keeps its own title: "...ages 1 to 8, page 2 | Romp Kids". */
export function pagedTitle(title: string, page: number): string {
  return page > 1 && title.endsWith(SITE) ? `${title.slice(0, -SITE.length)}, page ${page}${SITE}` : title;
}

/** Every path that has approved copy, the 18 written rows and the twelve season pages. For the tests. */
export function allListingPaths(): readonly string[] {
  const seasons = Object.keys(SEASONS).flatMap((s) => Object.keys(CATEGORIES).map((c) => `/collections/${s}/${c}`));
  return [...Object.keys(ROWS), ...seasons];
}
