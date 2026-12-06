import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { DeliveryRule } from '../../../../../shared/models/site-settings.model';
import { DeliveryEtaComponent } from './delivery-eta.component';

const rules: DeliveryRule[] = [
  { city: 'Karachi', minDays: 2, maxDays: 4, charge: 250, freeOver: 8000, courier: 'TCS', enabled: true },
  { city: 'Lahore', minDays: 3, maxDays: 5, charge: 300, courier: 'TCS', enabled: true },
];

function render(r: DeliveryRule[]) {
  const f = TestBed.createComponent(DeliveryEtaComponent);
  f.componentRef.setInput('rules', r);
  f.detectChanges();
  return { f, el: f.nativeElement as HTMLElement };
}

describe('DeliveryEtaComponent (design-v10-product-page, ETA-5..7)', () => {
  it('ETA-5 no usable rule renders nothing', () => {
    expect(render([]).el.querySelector('.rp-eta')).toBeNull();
  });

  it('ETA-6 the range shows first, with a labelled city picker that lists only the shop\'s cities', () => {
    const { el } = render(rules);
    expect(el.querySelector('.rp-eta b')!.textContent).toBe('Delivered in 2-5 days');
    const select = el.querySelector('select')!;
    expect(el.querySelector('label')!.textContent).toContain('Delivery city');
    expect([...select.options].map((o) => o.value)).toEqual(['', 'Karachi', 'Lahore']);
  });

  it('ETA-7 choosing a city shows that city\'s days and charge; choosing "Choose city" goes back to the range', () => {
    const { f, el } = render(rules);
    const select = el.querySelector('select')!;
    select.value = 'Karachi';
    select.dispatchEvent(new Event('change'));
    f.detectChanges();
    expect(el.querySelector('.rp-eta b')!.textContent).toBe('Delivered in 2-4 days');
    expect(el.querySelector('.rp-eta span')!.textContent).toContain('To Karachi · Rs. 250 delivery, free over Rs. 8,000');
    select.value = '';
    select.dispatchEvent(new Event('change'));
    f.detectChanges();
    expect(el.querySelector('.rp-eta b')!.textContent).toBe('Delivered in 2-5 days');
  });
});
