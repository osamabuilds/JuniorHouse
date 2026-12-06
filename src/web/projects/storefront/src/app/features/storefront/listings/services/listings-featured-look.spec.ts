import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ListingTile } from '../models/listing.model';
import { ListingsApi } from './listings-api.service';

function ask(respond: (req: import('@angular/common/http/testing').TestRequest) => void): ListingTile | null | undefined {
  TestBed.resetTestingModule();
  TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
  let out: ListingTile | null | undefined;
  TestBed.inject(ListingsApi).featuredLook().subscribe((t) => (out = t));
  const http = TestBed.inject(HttpTestingController);
  respond(http.expectOne('/api/storefront/featured-look'));
  http.verify();
  return out;
}

describe('ListingsApi.featuredLook (LOOK-3, LOOK-6)', () => {
  it('gives the tile the server answered', () => {
    const tile = { path: '/girls/dresses/a', name: 'A' } as ListingTile;
    expect(ask((r) => r.flush(tile))).toEqual(tile);
  });

  it('is null for 204 No Content and for a failed call, never an error', () => {
    expect(ask((r) => r.flush(null, { status: 204, statusText: 'No Content' }))).toBeNull();
    expect(ask((r) => r.flush('', { status: 500, statusText: 'x' }))).toBeNull();
  });
});
