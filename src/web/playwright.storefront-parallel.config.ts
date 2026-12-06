import { defineConfig } from '@playwright/test';
import base from './playwright.config';
import { SERIAL_SPECS, STOREFRONT_SPECS } from './playwright.storefront.shared';

/** Storefront journeys that only read: run with 4 workers. The serial group runs after this one. */
export default defineConfig({
  ...base,
  testMatch: [...STOREFRONT_SPECS],
  testIgnore: [...SERIAL_SPECS],
  fullyParallel: true,
  workers: 4,
  reporter: 'dot',
  // Playwright empties its output folder at the start of a run, so keep it apart from the logs in test-results/.
  outputDir: 'test-results/artifacts-parallel',
});
