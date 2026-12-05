import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideStore } from '@ngrx/store';
import { of } from 'rxjs';
import { provideNavigation } from '../../storefront/navigation';
import { NavigationApi } from '../../storefront/navigation/services/navigation-api.service';
import { provideSiteSettings } from '../../storefront/site-settings';
import { Home } from '../../storefront/navigation/models/home.model';
import { HomePageContainer } from './home-page.container';

function render(audiences: Home['audiences']): HTMLElement {
  const home: Home = { newArrivals: [], isFallback: false, audiences };
  TestBed.configureTestingModule({
    providers: [provideRouter([]), provideStore({}), provideSiteSettings(), provideNavigation(), { provide: NavigationApi, useValue: { getHome: () => of(home), getMenu: () => of({ audiences: [], collections: [] }) } }],
  });
  const fixture = TestBed.createComponent(HomePageContainer);
  fixture.detectChanges();
  TestBed.flushEffects?.();
  fixture.detectChanges();
  return fixture.nativeElement as HTMLElement;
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
