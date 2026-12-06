import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { SizeOption } from '../../models/product-page.model';
import { AvailabilityNoteComponent } from './availability-note.component';

function render(size: SizeOption | null): HTMLElement {
  const f = TestBed.createComponent(AvailabilityNoteComponent);
  f.componentRef.setInput('size', size);
  f.componentRef.setInput('isAvailable', true);
  f.detectChanges();
  return f.nativeElement as HTMLElement;
}
const low: SizeOption = { code: '3-4y', name: '3-4Y', availability: 'LowStock', selectable: true, variantId: 9 };

describe('AvailabilityNoteComponent low stock (design-v10-product-page, rp-stock)', () => {
  it('STK-1 a size with a few left is said in words in an rp-stock line, with no stock count', () => {
    const el = render(low);
    const line = el.querySelector('.rp-stock')!;
    expect(line.textContent!.trim()).toBe('Size 3-4Y: only a few left.');
    expect(el.textContent).not.toMatch(/\d+ left/);
  });

  it('STK-2 any other state keeps the plain note, without the stock line', () => {
    expect(render({ ...low, availability: 'InStock' }).querySelector('.rp-stock')).toBeNull();
    expect(render(null).querySelector('.rp-stock')).toBeNull();
  });
});
