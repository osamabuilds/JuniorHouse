import { describe, expect, it } from 'vitest';
import { DeliveryRule } from '../../../../shared/models/site-settings.model';
import { deliveryEstimate } from './delivery-estimate.util';

const rule = (o: Partial<DeliveryRule> = {}): DeliveryRule => ({ city: 'Karachi', minDays: 2, maxDays: 4, charge: 250, courier: 'TCS', enabled: true, ...o });

describe('deliveryEstimate (design-v10-product-page, ETA-1..4)', () => {
  it('ETA-1 with no rules there is no estimate, so the box is not shown', () => {
    expect(deliveryEstimate([], null)).toBeNull();
    expect(deliveryEstimate([rule({ enabled: false })], null)).toBeNull();
    expect(deliveryEstimate([rule({ minDays: 0 })], null)).toBeNull();
  });

  it('ETA-2 before a city is chosen the headline is the range across every enabled city and asks for the city', () => {
    const e = deliveryEstimate([rule(), rule({ city: 'Lahore', minDays: 1, maxDays: 3 }), rule({ city: 'Quetta', minDays: 4, maxDays: 6, enabled: false })], null)!;
    expect(e.headline).toBe('Delivered in 1-4 days');
    expect(e.detail).toBe('Choose your city for the charge');
    expect(e.cities).toEqual(['Karachi', 'Lahore']);
  });

  it('ETA-3 a chosen city shows its own days, its charge and the free-delivery amount only when the rule has one', () => {
    const rules = [rule({ freeOver: 8000 }), rule({ city: 'Lahore', minDays: 3, maxDays: 3, charge: 0 })];
    expect(deliveryEstimate(rules, 'Karachi')!).toMatchObject({ headline: 'Delivered in 2-4 days', detail: 'To Karachi · Rs. 250 delivery, free over Rs. 8,000' });
    expect(deliveryEstimate(rules, 'Lahore')!).toMatchObject({ headline: 'Delivered in 3 days', detail: 'To Lahore · Free delivery' });
  });

  it('ETA-4 an unknown or disabled city falls back to the range, never to another city\'s figures', () => {
    expect(deliveryEstimate([rule()], 'Nowhere')!.detail).toBe('Choose your city for the charge');
  });
});
