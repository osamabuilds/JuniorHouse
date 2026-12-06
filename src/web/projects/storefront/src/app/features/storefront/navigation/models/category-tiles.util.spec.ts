import { describe, expect, it } from 'vitest';
import { CategoryCount } from './category.model';
import { toCategoryTiles } from './category-tiles.util';

const c = (gender: string, code: string, count: number): CategoryCount => ({
  genderCode: gender, genderName: gender, categoryCode: code, categoryName: code.toUpperCase(), path: `/${gender}/${code}`, count, image: null,
});

describe('toCategoryTiles (category-counts, owner question 1)', () => {
  it('CATV-1 a category in two audiences is one tile with the total count, linked to the audience with more pieces', () => {
    const tiles = toCategoryTiles([c('girls', 'tops', 3), c('boys', 'tops', 5), c('girls', 'dresses', 2)]);
    expect(tiles.map((t) => [t.code, t.count, t.path])).toEqual([['tops', 8, '/boys/tops'], ['dresses', 2, '/girls/dresses']]);
  });

  it('CATV-2 a tie goes to the earlier audience, and nothing in gives nothing out', () => {
    expect(toCategoryTiles([c('girls', 'tops', 2), c('boys', 'tops', 2)])[0].path).toBe('/girls/tops');
    expect(toCategoryTiles([])).toEqual([]);
  });
});
