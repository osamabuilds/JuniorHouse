import { ListingImage } from '../../listings/models/listing.model';

/** One category of one audience (GET /api/storefront/categories, CAT-1): its listing path, how many pieces can be bought now, and a picture. */
export interface CategoryCount {
  readonly genderCode: string;
  readonly genderName: string;
  readonly categoryCode: string;
  readonly categoryName: string;
  readonly path: string;
  readonly count: number;
  readonly image: ListingImage | null;
}

export interface CategoriesPage {
  readonly items: readonly CategoryCount[];
  readonly page: number;
  readonly pageSize: number;
  readonly totalCount: number;
  readonly totalPages: number;
}
