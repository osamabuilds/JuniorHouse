import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

/** Design v10.5 step 1: which design card each built route is compared with (docs/specs/storefront/design-v10-foundation/plan.md). */
export const DESIGN_DIR = join(process.cwd(), '../../docs/design-system');
export const CARDS_DIR = join(DESIGN_DIR, 'components');

export type Width = 390 | 768 | 1280;
export const WIDTHS: Width[] = [390, 768, 1280];

export interface Shot {
  /** Width of the built page. */
  width: Width;
  /** Folder name under docs/design-system/components. */
  card: string;
  /** Text of the `p.cap` label that precedes the frame; omitted for whole-page cards (rendered at 1280). */
  frameLabel?: string;
  /** True when the card has no frame for this width and the nearest one is used. */
  nearest?: boolean;
}

export interface VisualRoute {
  name: string;
  /** Path on the storefront; `{product}` is replaced by the first product link found on /girls. */
  path: string;
  /** Empty when no card exists (reported as "no card"). */
  shots: Shot[];
}

export const ROUTES: VisualRoute[] = [
  {
    name: 'home',
    path: '/',
    shots: [
      { width: 390, card: 'HomeResponsive', frameLabel: 'Phone 390' },
      { width: 768, card: 'HomeResponsive', frameLabel: 'Tablet 768' },
      { width: 1280, card: 'HomePage' },
    ],
  },
  {
    name: 'listing',
    path: '/girls',
    shots: [
      { width: 390, card: 'PagesPhone', frameLabel: 'Listing, phone 390' },
      { width: 768, card: 'PagesPhone', frameLabel: 'Listing, phone 390', nearest: true },
      { width: 1280, card: 'ListingPage' },
    ],
  },
  {
    name: 'product',
    path: '{product}',
    shots: [
      { width: 390, card: 'PagesPhone', frameLabel: 'Product page, phone 390' },
      { width: 768, card: 'PagesPhone', frameLabel: 'Product page, phone 390', nearest: true },
      { width: 1280, card: 'ProductPage' },
    ],
  },
  {
    name: 'cart',
    path: '/cart',
    shots: [
      { width: 390, card: 'CartPage', frameLabel: 'Phone 390' },
      { width: 768, card: 'CartPage', frameLabel: 'Desktop 1100', nearest: true },
      { width: 1280, card: 'CartPage', frameLabel: 'Desktop 1100', nearest: true },
    ],
  },
  {
    name: 'checkout',
    path: '/checkout',
    shots: [
      { width: 390, card: 'CheckoutPage', frameLabel: 'Phone 390' },
      { width: 768, card: 'CheckoutPage', frameLabel: 'Desktop 1100', nearest: true },
      { width: 1280, card: 'CheckoutPage', frameLabel: 'Desktop 1100', nearest: true },
    ],
  },
];

export const cardFile = (card: string): string => join(CARDS_DIR, card, 'preview.html');

/** Problems with a route map: a missing card file or a frame label that is not in the card. Empty when the map is sound. */
export function mapProblems(routes: VisualRoute[]): string[] {
  const problems: string[] = [];
  for (const route of routes) {
    for (const shot of route.shots) {
      const file = cardFile(shot.card);
      if (!existsSync(file)) {
        problems.push(`${route.name} ${shot.width}: missing ${file}`);
        continue;
      }
      if (shot.frameLabel && !readFileSync(file, 'utf8').includes(`<p class="cap">${shot.frameLabel}</p>`)) {
        problems.push(`${route.name} ${shot.width}: no frame "${shot.frameLabel}" in ${shot.card}`);
      }
    }
  }
  return problems;
}
