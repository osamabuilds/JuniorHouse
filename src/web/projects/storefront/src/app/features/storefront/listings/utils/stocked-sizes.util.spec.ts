import { stockedSizes } from './stocked-sizes.util';

const size = (name: string, soldOut = false) => ({ code: name, name, soldOut });

describe('stockedSizes (LOOK-5)', () => {
  it('names the first and last size that can be bought', () => {
    expect(stockedSizes({ sizes: [size('2Y'), size('4Y'), size('8Y')] })).toBe('2Y to 8Y');
  });

  it('leaves sold-out sizes out, even at the ends', () => {
    expect(stockedSizes({ sizes: [size('2Y', true), size('4Y'), size('6Y'), size('8Y', true)] })).toBe('4Y to 6Y');
  });

  it('is the one size when only one is left, and null when none is or there is no tile', () => {
    expect(stockedSizes({ sizes: [size('2Y', true), size('4Y')] })).toBe('4Y');
    expect(stockedSizes({ sizes: [size('2Y', true)] })).toBeNull();
    expect(stockedSizes(null)).toBeNull();
  });
});
