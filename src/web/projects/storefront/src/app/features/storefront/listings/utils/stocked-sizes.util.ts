import { ListingTile } from '../models/listing.model';

/** "2Y to 8Y" from the sizes of a tile that can still be bought, in the order the server sent them; one size is just its name; none is null. */
export function stockedSizes(tile: Pick<ListingTile, 'sizes'> | null): string | null {
  const open = (tile?.sizes ?? []).filter((s) => !s.soldOut);
  if (open.length === 0) return null;
  return open.length === 1 ? open[0].name : `${open[0].name} to ${open[open.length - 1].name}`;
}
