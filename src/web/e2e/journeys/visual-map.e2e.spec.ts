import { expect, test } from '@playwright/test';
import { ROUTES, mapProblems } from '../visual/routes';
import { tokensCss, wrapperHtml } from '../visual/wrapper';

/** Design v10.5 step 1 (V1-5, V1-6): needs no browser page and no running storefront. */
test.describe('visual check map', () => {
  test('V1-5 every card file and frame label in the route map exists in the design folder', () => {
    expect(mapProblems(ROUTES)).toEqual([]);
  });

  test('V1-6 a card that does not exist is reported as a problem, not ignored', () => {
    const problems = mapProblems([{ name: 'x', path: '/x', shots: [{ width: 390, card: 'NoSuchCard' }] }]);
    expect(problems).toHaveLength(1);
  });

  test('wrapper puts tokens, bundle.css, Manrope and the reveal override before the card, with no remote URL', () => {
    const html = wrapperHtml('<main id="card"></main>');
    const order = ['Manrope Variable', '--ink', 'bundle.css', '.rp-reveal', 'id="card"'].map((s) => html.indexOf(s));
    expect(order.every((i) => i >= 0)).toBe(true);
    expect([...order].sort((a, b) => a - b)).toEqual(order);
    expect(html).not.toMatch(/https?:/);
  });

  test('tokensCss strips line comments but keeps declarations', () => {
    expect(tokensCss(':root { --a: 1px; // note\n}')).toBe(':root { --a: 1px; \n}');
  });
});
