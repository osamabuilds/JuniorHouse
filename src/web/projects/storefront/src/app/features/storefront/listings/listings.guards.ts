import { inject } from '@angular/core';
import { CanMatchFn } from '@angular/router';
import { Store } from '@ngrx/store';
import { filter, map, of, switchMap, take } from 'rxjs';
import { PageApi } from '../page/services/page-api.service';
import { siteSettingsFeature } from '../site-settings/store/site-settings.reducer';

/**
 * A single address segment is an audience listing unless it is a published content page (delivery, size-guide, ...): pages win, so the
 * two never clash (the reserved slugs in the admin app also keep them apart). Whether the audience exists is the API's answer, which
 * becomes a real 404 (LST-11).
 */
/** Single segments that are never an audience: they belong to features that are not listings. */
const RESERVED = new Set(['search', 'cart', 'checkout', 'account', 'wishlist']);

export const audienceCanMatch: CanMatchFn = (_route, segments) => {
  const store = inject(Store);
  const pages = inject(PageApi);
  const slug = segments[0]?.path ?? '';
  if (RESERVED.has(slug)) return false;
  if (!/^[a-z0-9]+(-[a-z0-9]+)*$/.test(slug)) return false;
  return store.select(siteSettingsFeature.selectStatus).pipe(
    filter((status) => status === 'loaded' || status === 'failed'),
    take(1),
    // The settings are read straight from the store after they have loaded.
    switchMap(() =>
      publishedPages(store).has(slug)
        ? of(false)
        : // An archived page is no longer in the settings, so ask the page API: a gone address belongs to the page route, which answers 410 (ST-8).
          pages.get(slug).pipe(map((result) => result.status !== 'gone')),
    ),
  );
};

function publishedPages(store: Store): Set<string> {
  let pages = new Set<string>();
  store.select(siteSettingsFeature.selectSettings).pipe(take(1)).subscribe((s) => (pages = new Set(s.pages.filter((p) => p.status === 'published').map((p) => p.slug))));
  return pages;
}
