import { ChangeDetectionStrategy, Component, RESPONSE_INIT, computed, effect, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NotFoundComponent } from '../../../../../shared/ui/not-found/not-found.component';
import { Store } from '@ngrx/store';
import { map } from 'rxjs';
import { SeoService } from '../../../../../shared/seo/seo.service';
import { BreadcrumbsComponent, Crumb } from '../../../navigation/components/breadcrumbs/breadcrumbs.component';
import { selectBrand, selectTopLinks } from '../../../site-settings';
import { ListingResult } from '../../models/listing.model';
import { listingCopyFor, pagedTitle } from '../../utils/listing-copy';
import { ListingFilter, ListingScope, ListingScopeKind, listingKey, parseFilter, scopePath, toCanonicalQuery, toQueryString } from '../../models/listing-query';
import { ActiveFiltersComponent, FilterChip } from '../../components/active-filters/active-filters.component';
import { EmptyStateComponent } from '../../components/empty-state/empty-state.component';
import { FilterBarComponent } from '../../components/filter-bar/filter-bar.component';
import { PaginationComponent } from '../../components/pagination/pagination.component';
import { ProductTileComponent } from '../../components/product-tile/product-tile.component';
import { ListingsApi } from '../../services/listings-api.service';
import { ListingsActions } from '../../store/listings.actions';
import { selectListingKey, selectListingResult } from '../../store/listings.selectors';


/** One listing: New in, Sale, an audience, a category or a collection (FR-02, FR-03, FR-05). Server-rendered, with real 404 and 301 statuses. */
@Component({
  selector: 'rp-listing-page',
  imports: [RouterLink, NotFoundComponent, BreadcrumbsComponent, ProductTileComponent, FilterBarComponent, ActiveFiltersComponent, PaginationComponent, EmptyStateComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './listing-page.container.html',
  styleUrl: './listing-page.container.scss',
})
export class ListingPageContainer {
  private readonly store = inject(Store);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly seo = inject(SeoService);
  private readonly api = inject(ListingsApi);
  private readonly responseInit = inject(RESPONSE_INIT, { optional: true });

  private readonly params = toSignal(this.route.paramMap, { requireSync: true });
  private readonly queryMap = toSignal(this.route.queryParamMap, { requireSync: true });
  private readonly data = toSignal(this.route.data.pipe(map((d) => d as { kind?: ListingScopeKind })), { requireSync: true });

  protected readonly brand = this.store.selectSignal(selectBrand);
  protected readonly links = this.store.selectSignal(selectTopLinks);
  private readonly key = this.store.selectSignal(selectListingKey);
  private readonly stored = this.store.selectSignal(selectListingResult);

  protected readonly scope = computed((): ListingScope => {
    const p = this.params();
    return {
      kind: this.data().kind ?? 'audience',
      ...(p.get('gender') ? { gender: p.get('gender')! } : {}),
      ...(p.get('category') ? { category: p.get('category')! } : {}),
      ...(p.get('code') ? { collection: p.get('code')! } : {}),
    };
  });

  /** The query as the visitor wrote it, with the legacy no-script price boxes folded into one price range. */
  private readonly raw = computed(() => {
    const q = this.queryMap();
    const out: Record<string, string[]> = {};
    for (const k of q.keys) out[k] = q.getAll(k);
    const lo = out['priceMin']?.[0];
    const hi = out['priceMax']?.[0];
    if (!out['price'] && (lo !== undefined || hi !== undefined)) out['price'] = [`${lo ?? ''}-${hi ?? ''}`];
    return out;
  });

  protected readonly filter = computed(() => parseFilter(this.raw()));
  protected readonly path = computed(() => scopePath(this.scope()));
  /** The approved title, description, heading and lead line of this page (listing-copy), or null to keep the generic wording. */
  protected readonly copy = computed(() => listingCopyFor(this.path()));
  private readonly currentKey = computed(() => listingKey(this.scope(), this.filter()));

  /** The result for the request now on screen, or null while it loads. */
  protected readonly result = computed((): ListingResult | null => (this.key() === this.currentKey() ? this.stored() : null));

  /**
   * What to draw: the result for this request, or, while a new filter or page of the same listing loads, the last one (dimmed and marked busy),
   * so the grid never flashes blank (FLT-5). A different listing never shows another listing's page.
   */
  protected readonly shown = computed((): ListingResult | null => {
    const now = this.result();
    if (now) return now;
    const sameListing = (this.key() ?? '').split('|').slice(0, 4).join('|') === this.currentKey().split('|').slice(0, 4).join('|');
    return sameListing ? this.stored() : null;
  });
  protected readonly loading = computed(() => this.result() === null && this.shown() !== null);

  /** A quick add was refused for a size this page still showed as available: load the listing again from the server (CRD-9). */
  protected reload(): void {
    this.store.dispatch(ListingsActions.load({ key: this.currentKey(), scope: this.scope(), filter: this.filter() }));
  }

  /** The phone sheet's live count for a filter that is not applied yet (FLT-13). */
  protected readonly countFor = (filter: ListingFilter) => this.api.count(this.scope(), filter);

  /** "Showing 1-24 of 48" under the grid (Q-FLT-1). */
  protected readonly range = computed(() => {
    const r = this.shown();
    if (r?.status !== 'ok' || r.page.tiles.length === 0) return null;
    const from = (r.page.page - 1) * r.page.pageSize + 1;
    return { from, to: from + r.page.tiles.length - 1, total: r.page.total };
  });

  protected readonly page = computed(() => {
    const r = this.result();
    return r?.status === 'ok' ? r.page : null;
  });

  /** "Shop by age": All, then one link per age, each the same listing with ?age= (design v10.5 ListingPage; reuses the age filter). */
  protected readonly ageRow = computed(() => {
    const r = this.shown();
    if (r?.status !== 'ok' || r.options.ages.length === 0) return [];
    const f = this.filter();
    const entry = (label: string, age: string | null) => ({ label, active: f.age === age, query: toCanonicalQuery({ ...f, age, page: 1 }) });
    return [entry('All', null), ...r.options.ages.map((a) => entry(a.label, a.value))];
  });

  protected readonly crumbs = computed((): readonly Crumb[] => this.page()?.breadcrumbs ?? []);


  /** One chip per active filter, each a link to the same listing without it (LST-3, 6). */
  protected readonly chips = computed((): readonly FilterChip[] => {
    const f = this.filter();
    const r = this.result();
    const options = r?.status === 'ok' ? r.options : null;
    const label = (list: readonly { value: string; label: string }[] | undefined, v: string) => list?.find((o) => o.value === v)?.label ?? v;
    const chips: FilterChip[] = [];
    for (const s of f.sizes) chips.push({ label: `Size: ${label(options?.sizes, s)}`, without: { ...f, sizes: f.sizes.filter((x) => x !== s), page: 1 } });
    for (const c of f.colours) chips.push({ label: `Colour: ${label(options?.colours, c)}`, without: { ...f, colours: f.colours.filter((x) => x !== c), page: 1 } });
    if (f.age) chips.push({ label: `Age: ${label(options?.ages, f.age)}`, without: { ...f, age: null, page: 1 } });
    if (f.priceMin !== null || f.priceMax !== null) {
      chips.push({ label: `Price: ${f.priceMin ?? 0} to ${f.priceMax ?? 'any'}`, without: { ...f, priceMin: null, priceMax: null, page: 1 } });
    }
    if (f.inStockOnly) chips.push({ label: 'In stock only', without: { ...f, inStockOnly: false, page: 1 } });
    return chips;
  });

  protected readonly clearAll = computed((): ListingFilter => ({ ...this.filter(), sizes: [], colours: [], age: null, priceMin: null, priceMax: null, inStockOnly: false, page: 1 }));


  constructor() {
    effect(() => {
      // Redirect to the one canonical spelling of the query: unknown keys and odd ordering never make a second URL (SEO-06).
      const canonical = toQueryString(this.filter());
      const asked = Object.entries(this.raw()).flatMap(([k, v]) => v.map((x) => `${k}=${x}`)).join('&');
      if (canonical !== asked) {
        this.redirect(canonical ? `${this.path()}?${canonical}` : this.path());
        return;
      }
      this.store.dispatch(ListingsActions.load({ key: this.currentKey(), scope: this.scope(), filter: this.filter() }));
    });

    effect(() => {
      const r = this.result();
      if (!r) return;
      const siteName = this.brand().name;
      if (this.responseInit) this.responseInit.status = r.status === 'ok' ? 200 : r.status === 'notFound' ? 404 : 503;
      if (r.status !== 'ok') {
        this.seo.set({ title: r.status === 'notFound' ? 'Page not found' : 'Something went wrong', description: 'This page is not available.', path: this.path(), siteName, crumbs: [], noindex: true, error: true });
        return;
      }
      const page = r.page;
      // Paginated pages are self-canonical (Q-SEO-2); filter and sort variants point at the base listing (SEO-06). Empty results are not indexed (LST-5).
      const path = page.page > 1 ? `${this.path()}?page=${page.page}` : this.path();
      const saving = page.maxSavingPercent > 0 ? ` Up to ${page.maxSavingPercent}% off.` : '';
      const copy = this.copy();
      this.seo.set({
        title: copy ? pagedTitle(copy.title, page.page) : page.page > 1 ? `${page.title}, page ${page.page}` : page.title,
        description: copy ? copy.description : `Shop ${page.title.toLowerCase()} at ${siteName}: ${page.total} ${page.total === 1 ? 'piece' : 'pieces'}.${saving}`,
        fullTitle: copy !== null,
        path,
        siteName,
        crumbs: page.breadcrumbs.map((c, i, all) => ({ name: c.label, path: c.path ?? (i === all.length - 1 ? this.path() : '/') })),
        noindex: page.total === 0,
      });
    });
  }

  /** The filter panel posts as GET without scripting; with scripting the router does the same navigation without a reload. */
  protected apply(filter: ListingFilter): void {
    void this.router.navigate([this.path()], { queryParams: toCanonicalQuery(filter) });
  }

  private redirect(url: string): void {
    if (this.responseInit) {
      this.responseInit.status = 301;
      const headers = new Headers(this.responseInit.headers);
      headers.set('Location', url);
      this.responseInit.headers = headers;
    } else {
      void this.router.navigateByUrl(url, { replaceUrl: true });
    }
  }
}
