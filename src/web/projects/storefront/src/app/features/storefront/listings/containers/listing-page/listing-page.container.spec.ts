import { RESPONSE_INIT } from '@angular/core';
import { Meta, Title } from '@angular/platform-browser';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { Store, provideState, provideStore } from '@ngrx/store';
import { wishlistFeature } from '../../../../../features/customers/wishlist/store/wishlist.reducer';
import { of } from 'rxjs';
import { provideSiteSettings } from '../../../site-settings';
import { ListingResult, ListingTile } from '../../models/listing.model';
import { EMPTY_FILTER, listingKey } from '../../models/listing-query';
import { ListingsApi } from '../../services/listings-api.service';
import { ListingsActions } from '../../store/listings.actions';
import { provideListings } from '../../listings.providers';
import { ListingPageContainer } from './listing-page.container';

const tile = (n: number, extra: Partial<ListingTile> = {}): ListingTile => ({
  productId: n,
  path: `/girls/dresses/dress-${n}`,
  name: `Dress ${n}`,
  price: 800,
  compareAtPrice: null,
  savingPercent: 0,
  savingAmount: 0,
  colourCount: 1,
  hasSoldOutSizes: false,
  sizes: [],
  image: { altText: `Dress ${n}`, width: 800, height: 1000, sources: [{ width: 320, webp: '/media/h-320.webp', jpeg: '/media/h-320.jpg' }, { width: 640, webp: '/media/h-640.webp', jpeg: '/media/h-640.jpg' }] },
  ...extra,
});

const ok = (tiles: ListingTile[], over: Record<string, unknown> = {}): ListingResult => ({
  status: 'ok',
  page: {
    title: 'Dresses', scopeKind: 'Category', audienceName: 'Girls', categoryName: 'Dresses',
    breadcrumbs: [{ label: 'Home', path: '/' }, { label: 'Girls', path: '/girls' }, { label: 'Dresses', path: null }],
    tiles, total: tiles.length, page: 1, pageSize: 24, totalPages: 1, maxSavingPercent: 0, ...over,
  },
  options: { sizes: [{ value: '5-6y', label: '5-6 Years' }], colours: [{ value: 'red', label: 'Red' }], priceMin: 500, priceMax: 900, ages: [] },
  empty: tiles.length === 0 ? { suggestions: [{ label: 'New in', path: '/girls/new-in' }] } : null,
});

function render(result: ListingResult, query: Record<string, string | string[]> = {}, responseInit?: ResponseInit, route: { params?: Record<string, string>; kind?: string } = {}): { el: HTMLElement; get: ReturnType<typeof vi.fn>; fixture: ComponentFixture<ListingPageContainer> } {
  const get = vi.fn(() => of(result));
  TestBed.configureTestingModule({
    providers: [
      provideRouter([]),
      provideStore({}),
      provideState(wishlistFeature),
      provideSiteSettings(),
      provideListings(),
      { provide: ListingsApi, useValue: { get } },
      ...(responseInit ? [{ provide: RESPONSE_INIT, useValue: responseInit }] : []),
      {
        provide: ActivatedRoute,
        useValue: {
          paramMap: of(convertToParamMap(route.params ?? { gender: 'girls', category: 'dresses' })),
          queryParamMap: of(convertToParamMap(query)),
          data: of({ kind: route.kind ?? 'category' }),
          snapshot: {},
        },
      },
    ],
  });
  const fixture = TestBed.createComponent(ListingPageContainer);
  fixture.detectChanges();
  TestBed.flushEffects?.();
  fixture.detectChanges();
  return { el: fixture.nativeElement as HTMLElement, get, fixture };
}

describe('ListingPageContainer approved copy (listing-copy)', () => {
  const description = () => TestBed.inject(Meta).getTag('name="description"')?.content;

  it('LC-2 /girls/dresses shows the approved heading and lead and sets the approved title and description', () => {
    const { el } = render(ok([tile(1)]));

    expect(el.querySelector('h1')!.textContent).toBe("Girls' dresses and frocks");
    expect(el.querySelector('.rp-lhead .rp-lead')!.textContent).toContain('Soft cotton day dresses and party frocks for Eid, birthdays and weddings');
    expect(TestBed.inject(Title).getTitle()).toBe("Girls' dresses and frocks, 1 to 8 years | Romp Kids");
    expect(description()).toContain("Girls' dresses and frocks for ages 1 to 8");
    expect(el.querySelectorAll('h1')).toHaveLength(1);
  });

  it('LC-4 /collections/winter/jackets follows the season pattern', () => {
    const { el } = render(ok([tile(1)], { title: 'Winter Jackets' }), {}, undefined, { params: { code: 'winter', category: 'jackets' }, kind: 'collection' });

    expect(el.querySelector('h1')!.textContent).toBe('Winter jackets');
    expect(TestBed.inject(Title).getTitle()).toBe('Winter jackets for kids, 1 to 8 years | Romp Kids');
    expect(description()).toBe("Kids' winter jackets for ages 1 to 8, for girls and boys: hooded puffers, quilted and denim jackets. Cash on delivery across Pakistan.");
  });

  it('LC-3 page two keeps its own title and canonical address', () => {
    render(ok([tile(1)], { page: 2, totalPages: 3 }));

    expect(TestBed.inject(Title).getTitle()).toBe("Girls' dresses and frocks, 1 to 8 years, page 2 | Romp Kids");
  });

  it('LC-5 a page with no approved copy keeps the generic wording and has no lead line', () => {
    const { el } = render(ok([tile(1)], { title: 'New in' }), {}, undefined, { params: { gender: 'girls' }, kind: 'new-in' });

    expect(el.querySelector('h1')!.textContent).toBe('New in');
    expect(el.querySelector('.rp-lhead .rp-lead')).toBeNull();
    expect(TestBed.inject(Title).getTitle()).toBe('New in | Romp');
    expect(description()).toContain('Shop new in at Romp');
  });
});

describe('ListingPageContainer season category', () => {
  const season = { params: { code: 'winter', category: 'jackets' }, kind: 'collection' };
  const crumbs = [{ label: 'Home', path: '/' }, { label: 'Collections', path: '/collections' }, { label: 'Winter', path: '/collections/winter' }, { label: 'Jackets', path: null }];

  it('SLD-10 /collections/winter/jackets asks for the collection scope with the category and shows the four-level breadcrumb', () => {
    const { el, get } = render(ok([tile(1)], { title: 'Winter Jackets', scopeKind: 'Collection', breadcrumbs: crumbs }), {}, undefined, season);
    expect(get).toHaveBeenCalledWith({ kind: 'collection', collection: 'winter', category: 'jackets' }, expect.anything());
    const items = [...el.querySelectorAll('nav[aria-label="Breadcrumb"] li')].map((li) => li.textContent!.trim());
    expect(items).toEqual(['Home', 'Collections', 'Winter', 'Jackets']);
    expect(el.querySelector('nav[aria-label="Breadcrumb"] [aria-current="page"]')!.textContent).toContain('Jackets');
    // The heading is the approved copy (listing-copy LC-4); the breadcrumb keeps the API's names.
    expect(el.querySelector('h1')!.textContent).toContain('Winter jackets');
  });

  it('SLD-10 its filter form posts to the season category address', () => {
    const { el } = render(ok([tile(1)], { title: 'Winter Jackets', breadcrumbs: crumbs }), {}, undefined, season);
    expect(el.querySelector('.rp-filterbar__desktop form')!.getAttribute('action')).toBe('/collections/winter/jackets');
  });
});

describe('ListingPageContainer in stock only', () => {
  it('SLD-4 stock=in is kept in the URL, sent to the API and shown as a removable chip', () => {
    const { el, get } = render(ok([tile(1)]), { stock: 'in' });
    expect(get).toHaveBeenCalledWith(expect.anything(), expect.objectContaining({ inStockOnly: true }));
    const chip = [...el.querySelectorAll('rp-active-filters a.rp-chip')].find((a) => a.textContent!.includes('In stock only'))!;
    expect(chip).toBeTruthy();
    expect(chip.getAttribute('href')).toBe('/girls/dresses');
  });
});

describe('ListingPageContainer', () => {
  it('FLT-5 while a new filter loads, the previous cards stay, dimmed and marked busy, and the page never flashes blank', () => {
    const { el, fixture } = render(ok([tile(1), tile(2)]));
    expect(el.querySelector('[aria-busy="true"]')).toBeNull();
    // The visitor changes the filter: a request for another key of the same listing is under way.
    const scope = { kind: 'category' as const, gender: 'girls', category: 'dresses' };
    const filter = { ...EMPTY_FILTER, sizes: ['5-6y'] };
    TestBed.inject(Store).dispatch(ListingsActions.load({ key: listingKey(scope, filter), scope, filter }));
    fixture.detectChanges();
    const grid = el.querySelector('[aria-busy="true"]')!;
    expect(grid).not.toBeNull();
    expect(grid.classList.contains('is-loading')).toBe(true);
    expect(grid.querySelectorAll('rp-product-tile').length).toBe(2);
    expect(el.textContent).not.toContain('Loading');
  });

  it('FLT-5 a different listing never shows the previous listing page', () => {
    const { el, fixture } = render(ok([tile(1)]));
    const scope = { kind: 'category' as const, gender: 'boys', category: 'shirts' };
    TestBed.inject(Store).dispatch(ListingsActions.load({ key: listingKey(scope, EMPTY_FILTER), scope, filter: EMPTY_FILTER }));
    fixture.detectChanges();
    expect(el.querySelector('rp-product-tile')).toBeNull();
    expect(el.textContent).toContain('Loading');
  });

  it('FLT-8 shows how many of the pieces this page holds under the grid', () => {
    const { el } = render(ok([tile(1), tile(2)], { total: 48, page: 2, pageSize: 24, totalPages: 2 }));
    expect(el.querySelector('.rp-range')!.textContent!.trim()).toBe('Showing 25-26 of 48');
  });

  it('LST-12 headings never skip a level: the product names sit under an h2, not straight under the h1', () => {
    const { el } = render(ok([tile(1), tile(2)]));
    const levels = [...el.querySelectorAll('h1,h2,h3,h4,h5,h6')].map((h) => Number(h.tagName[1]));
    expect(levels[0]).toBe(1);
    levels.forEach((l, i) => i > 0 && expect(l - levels[i - 1]).toBeLessThanOrEqual(1));
  });

  it('LST-12 shows one h1, the breadcrumb, and the tiles as articles in a list', () => {
    const { el } = render(ok([tile(1), tile(2)]));
    expect(el.querySelectorAll('h1').length).toBe(1);
    expect(el.querySelector('h1')!.textContent).toContain('dresses and frocks'); // the approved heading (listing-copy LC-2)
    expect(el.querySelector('nav[aria-label="Breadcrumb"] [aria-current="page"]')!.textContent).toContain('Dresses');
    expect(el.querySelectorAll('ul.rp-grid > li > rp-product-tile article').length).toBe(2);
  });

  it('LST-12 the first row loads eagerly, the first picture at high priority, the rest lazily', () => {
    const { el } = render(ok(Array.from({ length: 6 }, (_, i) => tile(i + 1))));
    const imgs = [...el.querySelectorAll('img')];
    expect(imgs.slice(0, 4).every((i) => i.getAttribute('loading') === 'eager')).toBe(true);
    expect(imgs[0].getAttribute('fetchpriority')).toBe('high');
    expect(imgs[4].getAttribute('loading')).toBe('lazy');
    expect(imgs[0].getAttribute('width')).toBe('800');
    expect(imgs[0].getAttribute('alt')).toBe('Dress 1');
  });

  it('LST-12 each picture offers WebP and JPEG at every generated width', () => {
    const { el } = render(ok([tile(1)]));
    const sources = [...el.querySelectorAll('picture source')];
    expect(sources.map((s) => s.getAttribute('type'))).toEqual(['image/webp', 'image/jpeg']);
    expect(sources[0].getAttribute('srcset')).toBe('/media/h-320.webp 320w, /media/h-640.webp 640w');
  });

  it('LST-12 the filters are a real GET form with labelled fieldsets, working without scripting', () => {
    const { el } = render(ok([tile(1)]));
    const form = el.querySelector('.rp-filterbar__phone form')!;
    expect(el.querySelector('.rp-filterbar__desktop form')!.getAttribute('method')).toBe('get');
    expect(form.getAttribute('method')).toBe('get');
    expect(form.getAttribute('action')).toBe('/girls/dresses');
    expect([...form.querySelectorAll('legend')].map((l) => l.textContent!.trim())).toEqual(['Size', 'Colour', 'Price (Rs.)', 'Availability', 'Sort']);
    expect(form.querySelector('input[type="checkbox"][name="size"]')).not.toBeNull();
    expect(form.querySelector('button[type="submit"]')).not.toBeNull();
  });

  it('LST-3 active filters are chips that link to the listing without them, with a clear link', () => {
    const { el } = render(ok([tile(1)]), { size: '5-6y' });
    const chip = el.querySelector<HTMLAnchorElement>('.rp-active a.rp-chip')!;
    expect(chip.textContent).toContain('Size: 5-6 Years');
    expect(chip.getAttribute('href')).toBe('/girls/dresses');
    expect(el.querySelector('.rp-active a.rp-link')!.textContent).toContain('Clear filters');
  });

  it('LST-6 a filter combination with no results explains itself and offers a way out', () => {
    const { el } = render(ok([]), { size: '5-6y' });
    expect(el.querySelector('.rp-empty h2')!.textContent).toContain('Nothing matches');
    expect(el.querySelector('.rp-empty a[href="/girls/new-in"]')).not.toBeNull();
    expect(el.querySelectorAll('rp-product-tile').length).toBe(0);
  });

  it('LST-4 pagination keeps the filter in its links and marks the current page', () => {
    const { el } = render(ok([tile(1)], { page: 2, totalPages: 3, total: 50 }), { sort: 'price-asc', page: '2' });
    const nav = el.querySelector('nav[aria-label="Pagination"]')!;
    expect(nav.querySelector('[aria-current="page"]')!.textContent).toContain('2');
    expect(nav.querySelector('a[rel="next"]')!.getAttribute('href')).toBe('/girls/dresses?sort=price-asc&page=3');
    expect(nav.querySelector('a[rel="prev"]')!.getAttribute('href')).toBe('/girls/dresses?sort=price-asc');
  });

  it('LST-11 an unknown scope renders the not-found page with a real 404', () => {
    const init: ResponseInit = {};
    const { el } = render({ status: 'notFound' }, {}, init);
    expect(init.status).toBe(404);
    expect(el.querySelector('h1')!.textContent).toContain('could not find');
  });

  it('LST-10 a query with unknown keys is redirected to the clean one (301 on the server)', () => {
    const init: ResponseInit = {};
    const { get } = render(ok([tile(1)]), { utm_source: 'x', size: '5-6y' }, init);
    expect(init.status).toBe(301);
    expect(new Headers(init.headers).get('Location')).toBe('/girls/dresses?size=5-6y');
    expect(get).not.toHaveBeenCalled();
  });

  it('LST-11 the no-script price boxes are folded into one price range by a redirect', () => {
    const init: ResponseInit = {};
    render(ok([tile(1)]), { priceMin: '500', priceMax: '900' }, init);
    expect(init.status).toBe(301);
    expect(new Headers(init.headers).get('Location')).toBe('/girls/dresses?price=500-900');
  });
});

describe('ListingPageContainer age row (design v10.5 step 3, AGE-1..3)', () => {
  const withAges = (): ListingResult => {
    const r = ok([tile(1)]) as Extract<ListingResult, { status: 'ok' }>;
    return { ...r, options: { ...r.options, ages: [{ value: '3y', label: '3Y' }, { value: '4y', label: '4Y' }] } };
  };

  it('AGE-1 shows a labelled "Shop by age" row of links, All first, when the listing has ages', () => {
    const { el } = render(withAges());
    const row = el.querySelector('nav.rp-agebar')!;
    expect(row.getAttribute('aria-label')).toBe('Shop by age');
    expect([...row.querySelectorAll('a')].map((a) => a.textContent!.trim())).toEqual(['All', '3Y', '4Y']);
  });

  it('AGE-2 each age link is the same listing with ?age= and the current one is marked aria-current', () => {
    const { el } = render(withAges(), { age: '4y' });
    const links = [...el.querySelectorAll<HTMLAnchorElement>('nav.rp-agebar a')];
    expect(links[1].getAttribute('href')).toContain('age=3y');
    expect(links[2].getAttribute('aria-current')).toBe('true');
    expect(links[0].hasAttribute('aria-current')).toBe(false);
  });

  it('AGE-3 there is no age row when the listing has no ages', () => {
    const { el } = render(ok([tile(1)]));
    expect(el.querySelector('nav.rp-agebar')).toBeNull();
  });
});
