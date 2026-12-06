import { placeOrderLabel } from './checkout.model';

describe('placeOrderLabel', () => {
  it('C-3 names what happens next: cash on delivery pays at the door, a gateway goes on to payment', () => {
    expect(placeOrderLabel(null)).toBe('Place order');
    expect(placeOrderLabel({ code: 'COD', id: 1, name: 'Cash on Delivery', isOnline: false })).toBe('Place order · pay on delivery');
    expect(placeOrderLabel({ code: 'CARD', id: 2, name: 'Card', isOnline: true })).toBe('Place order · continue to payment');
  });
});
