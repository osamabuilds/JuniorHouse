import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { ListingsApi } from './listings-api.service';

function setup() {
  TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
  return { http: TestBed.inject(HttpTestingController) };
}

describe('tiles for the home sections (design-v10-home, New in toggle and sale edit)', () => {
  it('HMS-1 asks the existing listing endpoint for one short page of what can be bought now, and returns just the tiles', () => {
    const { http } = setup();
    let tiles: readonly unknown[] = [];
    TestBed.inject(ListingsApi).tiles({ kind: 'new-in', gender: 'girls' }, 8).subscribe((t) => (tiles = t));
    const req = http.expectOne((r) => r.url === '/api/storefront/listings');
    expect(req.request.params.get('scope')).toBe('new-in');
    expect(req.request.params.get('gender')).toBe('girls');
    expect(req.request.params.get('pageSize')).toBe('8');
    expect(req.request.params.get('stock')).toBe('in');
    req.flush({ tiles: [{ path: '/girls/a' }], total: 1 });
    expect(tiles).toEqual([{ path: '/girls/a' }]);
  });

  it('HMS-2 a failed request is no tiles, never an error', () => {
    const { http } = setup();
    let tiles: readonly unknown[] | null = null;
    TestBed.inject(ListingsApi).tiles({ kind: 'sale' }, 4).subscribe((t) => (tiles = t));
    http.expectOne((r) => r.url === '/api/storefront/listings').flush('x', { status: 500, statusText: 'Server Error' });
    expect(tiles).toEqual([]);
  });
});
