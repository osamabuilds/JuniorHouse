import { CategoryCount } from './category.model';

/** One tile of "Shop by category": a category across audiences, linked to the audience that has the most pieces of it. */
export interface CategoryTile {
  readonly code: string;
  readonly name: string;
  readonly path: string;
  readonly count: number;
  readonly image: CategoryCount['image'];
}

/**
 * Joins the same category of every audience into one tile (docs/specs/storefront/category-counts, owner question 1): the count is the total, the
 * link and picture are those of the audience with the most pieces (ties go to the earlier audience). Tile order is the order the categories first appear. Pure.
 */
export function toCategoryTiles(items: readonly CategoryCount[]): readonly CategoryTile[] {
  const byCode = new Map<string, CategoryCount[]>();
  for (const item of items) {
    byCode.set(item.categoryCode, [...(byCode.get(item.categoryCode) ?? []), item]);
  }

  return [...byCode.values()].map((group) => {
    const lead = group.reduce((best, c) => (c.count > best.count ? c : best), group[0]);
    return { code: lead.categoryCode, name: lead.categoryName, path: lead.path, count: group.reduce((n, c) => n + c.count, 0), image: lead.image };
  });
}
