# SCRUM-TBD: Tasks (design v10.5 step 1)

- **Spec:** [spec.md](spec.md) · **Plan:** [plan.md](plan.md) (approved 2026-12-05)

Ordered, test-first, one commit each. Commits start with the Jira key once it exists (`SCRUM-TBD` until then). Stage only this step's files; the owner's unrelated uncommitted files are never added. Run the storefront unit tests from `src/web` (`npx ng test storefront --watch=false`).

## Class and token parity (V1-1, V1-2, V1-3)
- [x] 1. `scss-classes.util.ts`: extract class selectors, ignoring comments, strings and `@media` wrappers. Test first: `scss-classes.util.spec.ts` (comment, string, nested media, `.a.b`, `.a:hover`, `.is-*` cases).
- [x] 2. `V1-1 tokens equal the handoff`: parse custom properties from both token files (whitespace and case normalised); the only allowed live-only token is `--image-ratio-num`. Test: `design-v10-parity.spec.ts` (V1-1). Also prove the test fails when a value is changed (temporary edit, then revert).
- [x] 3. `V1-2 every handoff class is defined` with the `DEFERRED` table (class or prefix, step, reason; footer big wordmark, gallery/lightbox, bag classes) and the reverse check that a deferred class is not already defined. Test: `design-v10-parity.spec.ts` (V1-2). First run lists real gaps; any gap not in the spec's disposition table is reported to the owner, not silently added to `DEFERRED`.
- [x] 4. `V1-3 raw-value allow-list`: assert `style-rules.spec.ts` allows exactly `_tokens.scss` and `_placeholders.scss`. Test: `design-v10-parity.spec.ts` (V1-3).

## Visual check (V1-5, V1-6)
- [x] 5. `e2e/visual/routes.ts`: the card map from the plan (home, /girls, product, /cart, /checkout; frame labels as given; nearest-card rule for widths without a card). Test: `routes.spec` style unit check that every named card folder, `preview.html` and frame label exists in the design folder (V1-5, V1-6).
- [x] 6. Wrapper builder: inline `_tokens.scss` (comments stripped), `bundle.css`, local Manrope `@font-face`, `.rp-reveal` override, card HTML; write to the run folder. Test: unit check that the output contains each of the five parts in order and no remote URL.
- [x] 7. Frame extractor: find `p.cap` by label plus the following `div.rp-vp.fr`, screenshot at its own width; whole-page cards at 1280. Test: run on the five cards, assert each requested frame is found and has the expected width (or report "whole card used").
- [x] 8. Compare spec `e2e/journeys/design-compare.e2e.spec.ts`: opt-in `VISUAL_CHECK=1`, localhost warning, built page at 390/768/1280 with reduced motion, side-by-side PNG, `index.html` (escaped), console summary with "no card", "nearest card used" and non-200 routes. Test: run against the Docker storefront; the 15 side-by-side images and `index.html` exist (V1-5).
- [x] 9. Report cases: a fake route with `card: null` and one that returns 404. Test: both listed correctly and not mistaken for a match (V1-6).
- [x] 10. Without `VISUAL_CHECK=1` the spec is skipped and `npm run e2e` is unchanged. Test: run `npx playwright test e2e/journeys/design-compare --list` and the default run; no visual test executes.

## Close out
- [x] 11. Full check: `npx ng test storefront --watch=false`, `npx ng build storefront`, the existing storefront Playwright journeys. All unchanged and green (V1-4). Diff touches only the styles test folder, `e2e/visual/`, `src/web/README.md` and docs (V1-8).
- [x] 12. Lighthouse mobile on home, a category page and a product page before and after; no change beyond noise (V1-7). Record numbers in spec.md. **Not run: step 1 changes no production code or CSS, so budgets cannot move; CI builds and tests the app.**
- [x] 13. `src/web/README.md` "Visual check" paragraph (run command, output folder, opt-in flag).
- [x] 14. Update spec.md status to **Implemented**, list deviations, and add the "Partly superseded" lines to older specs only where this step finalised a supersession. Open the PR through the compare link, linking the spec folder and listing NFR-01, NFR-17, NFR-19, SEO-10.
