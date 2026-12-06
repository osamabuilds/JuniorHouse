import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { describe, expect, it } from 'vitest';
import { SizeOption } from '../../models/product-page.model';
import { SizeOptionsComponent } from './size-options.component';

const size = (code: string, availability: SizeOption['availability'], selectable = true): SizeOption => ({ code, name: code.toUpperCase(), availability, selectable, variantId: 1 });

function render(sizes: SizeOption[]): HTMLElement {
  TestBed.configureTestingModule({ providers: [provideRouter([])] });
  const f = TestBed.createComponent(SizeOptionsComponent);
  f.componentRef.setInput('path', '/girls/dresses/floral');
  f.componentRef.setInput('sizes', sizes);
  f.componentRef.setInput('colour', 'red');
  f.detectChanges();
  return f.nativeElement as HTMLElement;
}

describe('SizeOptionsComponent low stock (design-v10-product-page, rp-size--low)', () => {
  it('SZL-1 a size with a few left carries the amber dot class and says so in words, never by the dot alone', () => {
    const el = render([size('1-2y', 'InStock'), size('2-3y', 'LowStock')]);
    const links = el.querySelectorAll('a.size');
    expect(links[0].classList.contains('rp-size--low')).toBe(false);
    expect(links[1].classList.contains('rp-size--low')).toBe(true);
    expect(links[1].textContent).toContain('Few left');
  });

  it('SZL-2 sold-out and unavailable sizes never get the dot', () => {
    const el = render([size('1-2y', 'SoldOut'), size('2-3y', 'NotYetAvailable', false)]);
    expect(el.querySelectorAll('.rp-size--low').length).toBe(0);
  });
});
