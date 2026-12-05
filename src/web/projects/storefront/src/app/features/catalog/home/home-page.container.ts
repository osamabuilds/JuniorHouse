import { ChangeDetectionStrategy, Component, effect, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Store } from '@ngrx/store';
import { NavigationActions, selectHome } from '../../storefront/navigation';
import { ProductTileComponent } from '../../storefront/listings/components/product-tile/product-tile.component';
import { GarmentComponent } from '../../../shared/garment/garment.component';
import { SeoService } from '../../../shared/seo/seo.service';
import { selectAges, selectBrand } from '../../storefront/site-settings';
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
  imports: [RouterLink, GarmentComponent, IconComponent, ProductTileComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './home-page.container.html',
})
export class HomePageContainer {
  private readonly store = inject(Store);
  protected readonly home = this.store.selectSignal(selectHome);
  private readonly seo = inject(SeoService);
  private readonly brand = this.store.selectSignal(selectBrand);
  protected readonly ages = this.store.selectSignal(selectAges);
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
