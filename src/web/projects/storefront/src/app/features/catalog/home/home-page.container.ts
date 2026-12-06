import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Store } from '@ngrx/store';
import { NavigationActions, selectCategories, selectHome, toCategoryTiles } from '../../storefront/navigation';
import { ListingTile } from '../../storefront/listings/models/listing.model';
import { ListingsApi } from '../../storefront/listings/services/listings-api.service';
import { ListingPictureComponent } from '../../storefront/listings/components/listing-picture/listing-picture.component';
import { ProductTileComponent } from '../../storefront/listings/components/product-tile/product-tile.component';
import { GarmentComponent } from '../../../shared/garment/garment.component';
import { SeoService } from '../../../shared/seo/seo.service';
import { selectAges, selectBrand, selectFacts, selectHeroEyebrow } from '../../storefront/site-settings';
import { stockedSizes } from '../../storefront/listings/utils/stocked-sizes.util';
import { commonFreeOver } from '../../storefront/product-pages/utils/free-delivery.util';
import { IconComponent } from '../../../shared/ui/icon/icon.component';

/** Meta description from the v10.5 copy deck (Copy.md, Home), 148 characters. */
const HOME_DESCRIPTION =
  'Western clothes for kids aged 1 to 8: T-shirts, sweaters, jackets, jeans, shorts and dresses. Cash on delivery across Pakistan, easy 7-day exchange.';

/**
 * Home (design system HomePage). The audience tiles and New in come from the API (NAV-10); the hero, story band and fabric
 * blocks are still placeholder imagery and copy.
 */
@Component({
  selector: 'app-home-page',
  imports: [DecimalPipe, RouterLink, GarmentComponent, IconComponent, ProductTileComponent, ListingPictureComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './home-page.container.html',
})
export class HomePageContainer {
  private readonly store = inject(Store);
  protected readonly home = this.store.selectSignal(selectHome);
  private readonly seo = inject(SeoService);
  private readonly brand = this.store.selectSignal(selectBrand);
  protected readonly ages = this.store.selectSignal(selectAges);
  /** The small line above the hero heading, from the settings (hero-eyebrow); null hides it. */
  protected readonly eyebrow = this.store.selectSignal(selectHeroEyebrow);
  /** One free-delivery amount true for every city, from the delivery rules; null hides the trust line. */
  private readonly facts = this.store.selectSignal(selectFacts);
  protected readonly freeOver = computed(() => commonFreeOver(this.facts().deliveryRules));
  private readonly listings = inject(ListingsApi);

  /** Shop by category: one tile per category, from the API (docs/specs/storefront/category-counts). Empty leaves the section out. */
  private readonly categories = this.store.selectSignal(selectCategories);
  protected readonly categoryTiles = computed(() => toCategoryTiles(this.categories()));
  protected shortcuts(audienceCode: string) {
    return this.categories().filter((c) => c.genderCode === audienceCode.toLowerCase());
  }
  protected pieces(count: number): string {
    return `${count} ${count === 1 ? 'piece' : 'pieces'}`;
  }

  /** The sale edit: the first four sale cards that can be bought now; none means no section (an empty list while no sale is live). */
  protected readonly sale = signal<readonly ListingTile[]>([]);

  /** Shop the look: the product the owner picked, or null (the card is then left out). */
  protected readonly look = signal<ListingTile | null>(null);
  protected readonly lookSizes = computed(() => stockedSizes(this.look()));

  /** New in: "all" is the server-rendered list; choosing an audience asks the listing endpoint for that audience's eight. */
  protected readonly newInFor = signal<string>('all');
  private readonly audienceTiles = signal<readonly ListingTile[]>([]);
  protected readonly newInTiles = computed(() => (this.newInFor() === 'all' ? (this.home()?.newArrivals ?? []).slice(0, 8) : this.audienceTiles()));
  protected readonly newInAll = computed(() => (this.newInFor() === 'all' ? '/new-in' : `${this.home()?.audiences.find((a) => a.code === this.newInFor())?.path ?? ''}/new-in`));
  protected chooseNewIn(code: string): void {
    this.newInFor.set(code);
    if (code === 'all') return;
    this.listings.tiles({ kind: 'new-in', gender: code.toLowerCase() }, 8).subscribe((tiles) => {
      if (this.newInFor() === code) this.audienceTiles.set(tiles);
    });
  }

  /** "4y" becomes "4": the circle shows the number and the label says year or years. */
  protected years(code: string): string {
    return String(parseInt(code, 10));
  }
  protected readonly fabrics = [
    { name: 'Washed linen', note: '100% linen, softens with every wash', tex: 'linen' },
    { name: 'Cotton rib', note: 'Stretchy and gentle on skin', tex: 'rib' },
    { name: 'Cotton twill', note: 'Sturdy enough for playground days', tex: 'twill' },
  ] as const;

  constructor() {
    this.store.dispatch(NavigationActions.loadHome());
    this.store.dispatch(NavigationActions.loadCategories());
    this.listings.tiles({ kind: 'sale' }, 4).subscribe((tiles) => this.sale.set(tiles));
    this.listings.featuredLook().subscribe((tile) => this.look.set(tile));
    // Home meta and the site-wide structured data come from the brand setting, so a renamed brand changes them all (NAV-10, NAV-11).
    effect(() => {
      const brand = this.brand();
      this.seo.set({
        title: brand.tagline || 'Home',
        description: HOME_DESCRIPTION,
        path: '/',
        siteName: brand.name,
        crumbs: [],
        structured: this.seo.siteData(brand.name),
      });
    });
  }
}
