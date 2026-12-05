import { TestBed } from '@angular/core/testing';
import { Route, UrlSegment } from '@angular/router';
import { Store, provideStore } from '@ngrx/store';
import { firstValueFrom, isObservable, of } from 'rxjs';
import { launchSettings } from '../../../shared/data/launch-settings';
import { SiteSettingsActions, provideSiteSettings } from '../site-settings';
import { PageApi, PageResult } from '../page/services/page-api.service';
import { audienceCanMatch } from './listings.guards';

function setup(pageResult: PageResult) {
  const get = vi.fn(() => of(pageResult));
  TestBed.configureTestingModule({ providers: [provideStore({}), provideSiteSettings(), { provide: PageApi, useValue: { get } }] });
  const settings = { ...launchSettings, pages: [{ slug: 'delivery', title: 'Delivery', status: 'published' as const }] };
  TestBed.inject(Store).dispatch(SiteSettingsActions.loadSuccess({ settings, source: 'api' }));
  const run = async (slug: string): Promise<boolean> => {
    const out = TestBed.runInInjectionContext(() => audienceCanMatch({} as Route, [new UrlSegment(slug, {})], {} as never));
    return isObservable(out) ? firstValueFrom(out) as Promise<boolean> : (out as boolean);
  };
  return { run, get };
}

describe('audienceCanMatch (design v10.5 follow-up, ST-8)', () => {
  it('GD-1 a published content page is not an audience', async () => {
    const { run } = setup({ status: 'notFound' });
    expect(await run('delivery')).toBe(false);
  });

  it('GD-2 an address the page API reports as gone (an archived page) goes to the page route, which answers 410 (ST-8)', async () => {
    const { run } = setup({ status: 'gone' });
    expect(await run('old-page')).toBe(false);
  });

  it('GD-3 an address that is neither a page nor gone is still tried as an audience, so unknown ones stay a real 404 (LST-14)', async () => {
    const { run } = setup({ status: 'notFound' });
    expect(await run('girls')).toBe(true);
  });

  it('GD-4 reserved and malformed segments never ask the API', async () => {
    const { run, get } = setup({ status: 'notFound' });
    expect(await run('cart')).toBe(false);
    expect(await run('Bad_Slug')).toBe(false);
    expect(get).not.toHaveBeenCalled();
  });
});
