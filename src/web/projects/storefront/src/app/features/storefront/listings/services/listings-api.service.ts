import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, forkJoin, map, of, switchMap } from 'rxjs';
import { EmptyState, ListingOptions, ListingPage, ListingResult, ListingTile } from '../models/listing.model';
import { EMPTY_FILTER, ListingFilter, ListingScope, toApiQuery } from '../models/listing-query';

const BASE = '/api/storefront/listings';

function params(scope: ListingScope, filter: ListingFilter): HttpParams {
  let p = new HttpParams();
  for (const [k, v] of Object.entries(toApiQuery(scope, filter))) {
    for (const value of typeof v === 'string' ? [v] : v) p = p.append(k, value);
  }
  return p;
}

/** HTTP only. A 404 (unknown scope, or a page after the last) is a result, not an exception (LST-11, 14). */
@Injectable({ providedIn: 'root' })
export class ListingsApi {
  private readonly http = inject(HttpClient);

  /** How many pieces a filter would show: one cheap call for the phone sheet's "Show N pieces" button (FLT-13). Null when it cannot be known. */
  count(scope: ListingScope, filter: ListingFilter): Observable<number | null> {
    return this.http.get<ListingPage>(BASE, { params: params(scope, { ...filter, page: 1 }).set('pageSize', '1') }).pipe(
      map((page) => page.total),
      catchError(() => of(null)),
    );
  }

  /** Just the first tiles of a scope that can be bought now (the home page's New in toggle and sale edit). A failure is no tiles. */
  tiles(scope: ListingScope, count: number): Observable<readonly ListingTile[]> {
    const filter: ListingFilter = { ...EMPTY_FILTER, inStockOnly: true, page: 1 };
    return this.http.get<ListingPage>(BASE, { params: params(scope, filter).set('pageSize', String(count)) }).pipe(
      map((page) => page.tiles),
      catchError(() => of([] as readonly ListingTile[])),
    );
  }

  /** The product the owner picked for Shop the look, or null when none is set, it cannot be bought now, or the call failed (LOOK-3, LOOK-6). */
  featuredLook(): Observable<ListingTile | null> {
    return this.http.get<ListingTile | null>('/api/storefront/featured-look').pipe(
      map((tile) => tile ?? null),
      catchError(() => of(null)),
    );
  }

  get(scope: ListingScope, filter: ListingFilter): Observable<ListingResult> {
    return this.http.get<ListingPage>(BASE, { params: params(scope, filter) }).pipe(
      switchMap((page) =>
        forkJoin({
          options: this.http.get<ListingOptions>(`${BASE}/options`, { params: params(scope, filter) }),
          empty: page.total === 0 ? this.http.get<EmptyState>(`${BASE}/empty`, { params: params(scope, filter) }) : of(null),
        }).pipe(map(({ options, empty }): ListingResult => ({ status: 'ok', page, options, empty }))),
      ),
      catchError((e: unknown): Observable<ListingResult> => of({ status: e instanceof HttpErrorResponse && e.status === 404 ? 'notFound' : 'error' })),
    );
  }
}
