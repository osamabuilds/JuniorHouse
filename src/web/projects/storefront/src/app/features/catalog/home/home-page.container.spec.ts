import { vi } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideStore } from '@ngrx/store';
import { of } from 'rxjs';
import { provideNavigation } from '../../storefront/navigation';
import { NavigationApi } from '../../storefront/navigation/services/navigation-api.service';
import { SiteSettingsActions, provideSiteSettings } from '../../storefront/site-settings';
import { launchSettings } from '../../../shared/data/launch-settings';
import { Store } from '@ngrx/store';
import { CategoryCount } from '../../storefront/navigation/models/category.model';
import { Home } from '../../storefront/navigation/models/home.model';
import { ListingTile } from '../../storefront/listings/models/listing.model';
import { ListingsApi } from '../../storefront/listings/services/listings-api.service';
import { HomePageContainer } from './home-page.container';

interface Opts {
  readonly audiences?: Home['audiences'];
  readonly newArrivals?: Home['newArrivals'];
  readonly categories?: readonly CategoryCount[];
  readonly sale?: readonly ListingTile[];
  readonly tilesFor?: Record<string, readonly ListingTile[]>;
  readonly look?: ListingTile | null;
}

const tile = (path: string, name = path): ListingTile =>
  ({ productId: 1, path, name, price: 1000, compareAtPrice: null, savingPercent: 0, savingAmount: 0, colourCount: 1, hasSoldOutSizes: false, sizes: [], image: null, isNew: false, isLowStock: false, isSoldOut: false }) as unknown as ListingTile;
const cat = (gender: string, code: string, count: number): CategoryCount => ({
  genderCode: gender, genderName: gender[0].toUpperCase() + gender.slice(1), categoryCode: code, categoryName: code[0].toUpperCase() + code.slice(1), path: `/${gender}/${code}`, count, image: null,
});

function mount(o: Opts = {}) {
  const home: Home = { newArrivals: o.newArrivals ?? [], isFallback: false, audiences: o.audiences ?? [] };
  const tiles = vi.fn((scope: { kind: string; gender?: string }) => of(scope.kind === 'sale' ? (o.sale ?? []) : (o.tilesFor?.[scope.gender ?? ''] ?? [])));
  TestBed.configureTestingModule({
    providers: [
      provideRouter([]),
      provideStore({}),
      provideSiteSettings(),
      provideNavigation(),
      { provide: NavigationApi, useValue: { getHome: () => of(home), getMenu: () => of({ audiences: [], collections: [] }), getCategories: () => of({ items: o.categories ?? [] }) } },
      { provide: ListingsApi, useValue: { tiles, featuredLook: () => of(o.look ?? null) } },
    ],
  });
  const fixture = TestBed.createComponent(HomePageContainer);
  fixture.detectChanges();
  TestBed.flushEffects?.();
  fixture.detectChanges();
  return { fixture, el: fixture.nativeElement as HTMLElement, tiles };
}

function render(audiences: Home['audiences']): HTMLElement {
  return mount({ audiences }).el;
}

describe('HomePageContainer', () => {
  it('audience split: one audience gets the single-tile layout so the row is not half empty', () => {
    const el = render([{ code: 'GIRLS', name: 'Girls', path: '/girls' }]);
    const list = el.querySelector('ul.rp-split')!;
    expect(list.querySelectorAll('li').length).toBe(1);
    expect(list.classList.contains('rp-split--single')).toBe(true);
  });

  it('audience split: two audiences use the normal two-column layout', () => {
    const el = render([
      { code: 'GIRLS', name: 'Girls', path: '/girls' },
      { code: 'BOYS', name: 'Boys', path: '/boys' },
    ]);
    const list = el.querySelector('ul.rp-split')!;
    expect(list.querySelectorAll('li').length).toBe(2);
    expect(list.classList.contains('rp-split--single')).toBe(false);
  });
});

describe('HomePageContainer design v10.5 (step 5, HM-1..6)', () => {
  const el = () => render([{ code: 'GIRLS', name: 'Girls', path: '/girls' }, { code: 'BOYS', name: 'Boys', path: '/boys' }]);

  it('HM-1 has one h1 and the compact hero with a marigold "Shop new in" and a "Shop the sale" link', () => {
    const page = el();
    expect(page.querySelectorAll('h1').length).toBe(1);
    expect(page.querySelector('section.rp-hero')!.classList.contains('rp-hero--compact')).toBe(true);
    expect(page.querySelector('.rp-hero__ctas a.rp-btn--action')!.textContent).toContain('Shop new in');
    expect(page.querySelector('.rp-hero__ctas a[href="/sale"]')!.textContent).toContain('Shop the sale');
  });

  it('HM-2 the trust strip comes directly after the hero and there is no second trust list', () => {
    const page = el();
    const hero = page.querySelector('section.rp-hero')!;
    expect(hero.nextElementSibling!.querySelector('ul.rp-trust.rp-trust--top')).not.toBeNull();
    expect(page.querySelectorAll('ul.rp-trust').length).toBe(1);
  });

  it('HM-2b the strip scrolls sideways on phones, so it is a named, keyboard-reachable list (axe scrollable-region-focusable)', () => {
    const ul = el().querySelector('ul.rp-trust--top')!;
    expect(ul.getAttribute('tabindex')).toBe('0');
    expect(ul.getAttribute('aria-label')).toBe('Delivery and exchange');
  });

  it('HM-3 Shop by age lists each enabled age as a link to New in with ?age=', () => {
    const links = [...el().querySelectorAll<HTMLAnchorElement>('section[aria-labelledby="age-h"] a.rp-age')];
    expect(links.length).toBeGreaterThan(0);
    expect(links[0].getAttribute('href')).toMatch(/^\/new-in\?age=/);
  });

  it('HM-4 the order is hero, trust, shop by age, audiences, new in, story, fabric (no gifts strip)', () => {
    const ids = [...el().querySelectorAll('section')].map((s) => s.getAttribute('aria-labelledby') ?? s.getAttribute('aria-label') ?? (s.classList.contains('rp-hero') ? 'hero' : ''));
    expect(ids.indexOf('age-h')).toBeGreaterThan(ids.indexOf('hero'));
    expect(ids.indexOf('Shop by audience')).toBeGreaterThan(ids.indexOf('age-h'));
    expect(ids.indexOf('story-h')).toBeGreaterThan(ids.indexOf('Shop by audience'));
    expect(ids.indexOf('fab-h')).toBeGreaterThan(ids.indexOf('story-h'));
    expect(ids).not.toContain('gift-h');
  });

  it('CPY-1 the meta description is the Copy.md Home text and fits 155 characters', () => {
    el();
    const d = document.head.querySelector<HTMLMetaElement>('meta[name="description"]')!.content;
    expect(d).toBe('Western clothes for kids aged 1 to 8: T-shirts, sweaters, jackets, jeans, shorts and dresses. Cash on delivery across Pakistan, easy 7-day exchange.');
    expect(d.length).toBeLessThanOrEqual(155);
  });

  it('HM-5 audience tiles use the short 3:2 split', () => {
    expect(el().querySelector('ul.rp-split')!.classList.contains('rp-split--short')).toBe(true);
  });
});

describe('HomePageContainer sections that need the API (design-v10-home, HMS)', () => {
  const both = [{ code: 'GIRLS', name: 'Girls', path: '/girls' }, { code: 'BOYS', name: 'Boys', path: '/boys' }];

  it('HMS-3 Shop by category comes after Shop by age and before the audiences: one tile per category with its total, linked to the audience with most pieces', () => {
    const { el } = mount({ audiences: both, categories: [cat('girls', 'tops', 3), cat('boys', 'tops', 5), cat('girls', 'dresses', 1)] });
    const section = el.querySelector('section[aria-labelledby="cat-h"]')!;
    expect(section.previousElementSibling!.getAttribute('aria-labelledby')).toBe('age-h');
    expect(section.nextElementSibling!.getAttribute('aria-label')).toBe('Shop by audience');
    const links = [...section.querySelectorAll<HTMLAnchorElement>('ul.rp-cats.rp-cats--tall a.rp-cat')];
    expect(links.map((a) => [a.getAttribute('href'), a.textContent!.replace(/\s+/g, ' ').trim()])).toEqual([
      ['/boys/tops', 'Tops, 8 pieces'],
      ['/girls/dresses', 'Dresses, 1 piece'],
    ]);
  });

  it('HMS-4 with no categories (none listable, or the request failed) the section is left out', () => {
    expect(mount({ audiences: both }).el.querySelector('section[aria-labelledby="cat-h"]')).toBeNull();
  });

  it('HMS-5 each audience tile has a row of category shortcuts, built from that audience only', () => {
    const { el } = mount({ audiences: both, categories: [cat('girls', 'dresses', 2), cat('girls', 'tops', 1), cat('boys', 'tops', 4)] });
    const girls = el.querySelector('ul.rp-quick[aria-label="Girls categories"]')!;
    expect([...girls.querySelectorAll('a')].map((a) => [a.getAttribute('href'), a.textContent!.trim()])).toEqual([['/girls/dresses', 'Dresses'], ['/girls/tops', 'Tops']]);
    const boys = el.querySelector('ul.rp-quick[aria-label="Boys categories"]')!;
    expect([...boys.querySelectorAll('a')].map((a) => a.textContent!.trim())).toEqual(['Tops']);
  });

  it('HMS-6 New in has an All / Girls / Boys toggle of pressed buttons; choosing an audience shows its eight, and View all follows it', () => {
    const { fixture, el, tiles } = mount({ audiences: both, newArrivals: [tile('/girls/a', 'Alpha'), tile('/boys/b', 'Bravo')], tilesFor: { girls: [tile('/girls/g', 'Gamma')] } });
    const group = el.querySelector('.rp-seg')!;
    expect(group.getAttribute('aria-label')).toBe('Show new in for');
    const buttons = [...group.querySelectorAll('button')];
    expect(buttons.map((b) => [b.textContent!.trim(), b.getAttribute('aria-pressed')])).toEqual([['All', 'true'], ['Girls', 'false'], ['Boys', 'false']]);
    expect(el.querySelectorAll('section[aria-labelledby="new-h"] rp-product-tile').length).toBe(2);
    buttons[1].click();
    fixture.detectChanges();
    expect(tiles).toHaveBeenCalledWith({ kind: 'new-in', gender: 'girls' }, 8);
    expect(buttons[1].getAttribute('aria-pressed')).toBe('true');
    expect(buttons[0].getAttribute('aria-pressed')).toBe('false');
    expect([...el.querySelectorAll('section[aria-labelledby="new-h"] h3')].map((h) => h.textContent!.trim())).toEqual(['Gamma']);
    expect(el.querySelector('section[aria-labelledby="new-h"] .rp-head a.rp-link')!.getAttribute('href')).toBe('/girls/new-in');
    buttons[0].click();
    fixture.detectChanges();
    expect(el.querySelectorAll('section[aria-labelledby="new-h"] rp-product-tile').length).toBe(2);
  });

  it('HMS-7 with one audience there is no toggle', () => {
    const { el } = mount({ audiences: [both[0]], newArrivals: [tile('/girls/a')] });
    expect(el.querySelector('.rp-seg')).toBeNull();
  });

  it('HMS-8 the sale edit shows four discounted cards only while a sale is live', () => {
    const live = mount({ audiences: both, sale: [tile('/girls/s1', 'S1'), tile('/girls/s2', 'S2')] }).el;
    const section = live.querySelector('section[aria-labelledby="sale-h"]')!;
    expect(section.querySelectorAll('rp-product-tile').length).toBe(2);
    expect(section.querySelector('a[href="/sale"]')).not.toBeNull();
  });

  it('HMS-9 no sale, no sale section', () => {
    TestBed.resetTestingModule();
    expect(mount({ audiences: both }).el.querySelector('section[aria-labelledby="sale-h"]')).toBeNull();
  });
});

describe('HomePageContainer hero eyebrow (hero-eyebrow, HERO-3)', () => {
  const eyebrow = (settings: typeof launchSettings) => {
    const { fixture, el } = mount({ audiences: [{ code: 'GIRLS', name: 'Girls', path: '/girls' }] });
    TestBed.inject(Store).dispatch(SiteSettingsActions.loadSuccess({ settings, source: 'api' }));
    fixture.detectChanges();
    return el.querySelector('.rp-hero__copy .rp-eyebrow');
  };

  it('HERO-3 shows the line from the settings above the heading', () => {
    expect(eyebrow({ ...launchSettings, hero: { eyebrow: 'Eid collection' } })!.textContent).toBe('Eid collection');
  });

  it('HERO-3 with the line empty the hero has no eyebrow at all', () => {
    expect(eyebrow({ ...launchSettings, hero: { eyebrow: '  ' } })).toBeNull();
  });

  it('HERO-3 with no hero setting at all the hero has no eyebrow either', () => {
    expect(eyebrow({ ...launchSettings, hero: undefined })).toBeNull();
  });

  it('HERO-4 the built-in launch set keeps the words the hero always had', () => {
    expect(launchSettings.hero?.eyebrow).toBe('Winter 2026 · Ages 1 to 8');
  });
});

describe('HomePageContainer trust strip free delivery (design-v10-home, FRD-4..5)', () => {
  const rule = (city: string, freeOver?: number) => ({ city, minDays: 2, maxDays: 4, charge: 250, freeOver, courier: 'TCS', enabled: true });
  const strip = (delivery: ReturnType<typeof rule>[]) => {
    const { fixture, el } = mount({ audiences: [{ code: 'GIRLS', name: 'Girls', path: '/girls' }] });
    TestBed.inject(Store).dispatch(SiteSettingsActions.loadSuccess({ settings: { ...launchSettings, delivery }, source: 'api' }));
    fixture.detectChanges();
    return [...el.querySelectorAll('ul.rp-trust--top li')].map((li) => li.textContent!.replace(/\s+/g, ' ').trim());
  };

  it('FRD-4 when every city shares one free-over amount the strip adds "Free delivery over Rs. X"', () => {
    const items = strip([rule('Karachi', 8000), rule('Lahore', 8000)]);
    expect(items).toHaveLength(3);
    expect(items[0]).toContain('Free delivery over Rs. 8,000');
  });

  it('FRD-5 with different or missing amounts the strip stays at Cash on delivery and Exchange', () => {
    expect(strip([rule('Karachi', 8000), rule('Lahore', 5000)])).toHaveLength(2);
  });
});

describe('HomePageContainer Shop the look (docs/specs/storefront/shop-the-look, LOOK-5, LOOK-6)', () => {
  const look = { ...tile('/girls/dresses/floral-summer-dress', 'Floral Summer Dress'), price: 6990, sizes: [{ code: '2y', name: '2Y', soldOut: true }, { code: '4y', name: '4Y', soldOut: false }, { code: '8y', name: '8Y', soldOut: false }] } as ListingTile;

  it('LOOK-5 the hero has a labelled aside with the product link, its price, the sizes in stock and a named go button', () => {
    const { el } = mount({ look });
    const card = el.querySelector('.rp-hero aside.rp-look')!;

    expect(card.getAttribute('aria-labelledby')).toBe('look-h');
    expect(card.querySelector('#look-h')!.textContent).toBe('In the picture');
    expect(card.querySelector('a.rp-look__name')!.getAttribute('href')).toBe('/girls/dresses/floral-summer-dress');
    expect(card.querySelector('.rp-price')!.textContent).toContain('6,990');
    expect(card.querySelector('.rp-look__meta')!.textContent).toContain('4Y to 8Y in stock');
    const go = card.querySelector('a.rp-look__go')!;
    expect(go.getAttribute('aria-label')).toBe('Shop the floral summer dress');
    expect(go.getAttribute('href')).toBe('/girls/dresses/floral-summer-dress');
  });

  it('LOOK-6 with nothing featured the hero is just as before: no card', () => {
    const { el } = mount({});

    expect(el.querySelector('.rp-look')).toBeNull();
    expect(el.querySelectorAll('h1')).toHaveLength(1);
  });
});
