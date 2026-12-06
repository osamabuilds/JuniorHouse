import { describe, expect, it } from 'vitest';
import { DeliveryRule } from '../../../../shared/models/site-settings.model';
import { commonFreeOver } from './free-delivery.util';

const rule = (o: Partial<DeliveryRule> = {}): DeliveryRule => ({ city: 'Karachi', minDays: 2, maxDays: 4, charge: 250, freeOver: 8000, courier: 'TCS', enabled: true, ...o });

describe('commonFreeOver (design-v10-home, FRD-1..3)', () => {
  it('FRD-1 every enabled city with a charge shares one amount: that amount', () => {
    expect(commonFreeOver([rule(), rule({ city: 'Lahore' })])).toBe(8000);
  });

  it('FRD-2 cities with different amounts, or one without any, give nothing (a single figure would be wrong for some city)', () => {
    expect(commonFreeOver([rule(), rule({ city: 'Lahore', freeOver: 5000 })])).toBeNull();
    expect(commonFreeOver([rule(), rule({ city: 'Lahore', freeOver: undefined })])).toBeNull();
  });

  it('FRD-3 disabled cities are ignored; no usable city gives nothing; a free city (charge 0) does not need an amount', () => {
    expect(commonFreeOver([rule(), rule({ city: 'Quetta', freeOver: 1, enabled: false })])).toBe(8000);
    expect(commonFreeOver([rule(), rule({ city: 'Lahore', charge: 0, freeOver: undefined })])).toBe(8000);
    expect(commonFreeOver([])).toBeNull();
    expect(commonFreeOver([rule({ charge: 0, freeOver: undefined })])).toBeNull();
  });
});
