/**
 * Which storefront journeys run in parallel and which run one at a time.
 *
 * The serial group changes shared storefront settings or shared stock (a bag reserves stock on the demo product), so it runs
 * alone and after the rest. Everything else in e2e/storefront and the storefront-* journeys only reads.
 * A new storefront spec that writes shared state must be added to SERIAL_SPECS.
 */
export const SERIAL_SPECS: readonly string[] = [
  '**/storefront/storefront-settings.e2e.spec.ts',
  '**/storefront/storefront-settings.a11y.e2e.spec.ts',
  '**/journeys/storefront-low-stock-threshold.e2e.spec.ts',
  '**/journeys/storefront-shop-the-look.e2e.spec.ts',
  '**/journeys/storefront-pages.e2e.spec.ts',
  // These two put items in a bag, which reserves stock on the shared demo product.
  '**/journeys/storefront-card-quick-add.e2e.spec.ts',
  '**/journeys/storefront-buy-bar.e2e.spec.ts',
];

export const STOREFRONT_SPECS: readonly string[] = ['**/storefront/**/*.e2e.spec.ts', '**/journeys/storefront-*.e2e.spec.ts'];
