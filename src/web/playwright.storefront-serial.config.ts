import { defineConfig } from '@playwright/test';
import base from './playwright.config';
import { SERIAL_SPECS } from './playwright.storefront.shared';

/** Storefront journeys that change shared settings or stock: one at a time, after the parallel group. */
export default defineConfig({
  ...base,
  testMatch: [...SERIAL_SPECS],
  fullyParallel: false,
  workers: 1,
  reporter: 'dot',
  outputDir: 'test-results/artifacts-serial',
});
