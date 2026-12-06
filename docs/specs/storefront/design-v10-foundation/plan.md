# SCRUM-TBD: Design v10.5 step 1: technical plan

- **Spec:** [spec.md](spec.md)
- **Module(s):** Storefront (web only). No API, database or event changes.

## Domain model
None. No business rules, data or behaviour change (spec V1-4).

## Application layer
None. No commands, queries or store changes.

## API endpoints
None.

## Events
None.

## Data
None. No schema change. No new tables, so the database naming rules do not apply.

## NFR / security design
- **NFR-01:** no CSS is added to the production bundle in this step (the spec's disposition table takes no hunk), so budgets cannot move. V1-7 is a measurement: Lighthouse mobile on home, a category page and a product page before and after; any difference above noise fails the PR.
- **NFR-19 / WCAG 2.2 AA:** unchanged. `design-tokens-contrast.spec.ts` keeps running.
- **Tooling stays out of production:** the visual-check script lives under `src/web/e2e/` and is never imported by the app. Its output goes to `src/web/test-results/visual/`, which is already git-ignored (no screenshots are committed).

## Frontend
Everything is test and tooling code. Nothing ships to users.

### A. Class-coverage and token-parity tests (V1-1, V1-2, V1-3)
File: `src/web/projects/storefront/src/styles/design-v10-parity.spec.ts` (same place and style as `tokens.spec.ts` and `style-rules.spec.ts`: Node `fs`, `process.cwd()` is `src/web`).

| Test | What it does |
|---|---|
| `V1-1 tokens equal the handoff` | Parses every `--name: value;` in `docs/design-system/handoff/storefront/_tokens.scss` and in the live `_tokens.scss` (both `:root` and scoped blocks, whitespace and case normalised). Fails on any handoff token missing or different in the live file. Allow-list of live-only tokens: only `--image-ratio-num` (checked 2026-12-05; the other tokens the old foundation spec says were added by hand are now in the v10.5 handoff). |
| `V1-2 every handoff class is defined` | Extracts every class selector (`.rp-*`, `.sr-only`, `.is-*`) from the handoff `_components.scss`, and from the live `_components.scss` plus `_placeholders.scss` and `_dialogs.scss`. Fails on a handoff class missing from live, unless it is in the `DEFERRED` table in the spec file (class, step, reason). Initial `DEFERRED` entries come from the spec: footer (`rp-footer__big`), gallery/lightbox (`rp-gallery*`, `rp-lb*`), and bag (`rp-saved`, `rp-promo*`, `rp-promo-chip`), each tagged with the step that adds it. A second assertion fails if a `DEFERRED` class has since been defined (so entries are removed as steps land). |
| `V1-3 no raw values` | The existing `style-rules.spec.ts` already enforces this (DSF-1). This test only asserts that file's allow-list is still exactly `_tokens.scss` and `_placeholders.scss` (a merged hunk cannot quietly widen it). |

Class extraction is a small pure helper in the same folder (`scss-classes.util.ts`) so step 2 onward can reuse it. It strips comments and strings, and ignores `@media` wrappers (the handoff file is already the media-query twin).

### B. Visual-check script (V1-5, V1-6)
- **File:** `src/web/e2e/journeys/design-compare.e2e.spec.ts`, tagged `@visual` and skipped unless `VISUAL_CHECK=1` is set, so it never runs in CI or in the normal `npm run e2e`. Run: `$env:VISUAL_CHECK='1'; npx playwright test e2e/visual`.
- **Route map:** `src/web/e2e/visual/routes.ts`, one array (shape below):

  Card map (owner facts, 2026-12-05). A "frame" is `<p class="cap">LABEL</p>` immediately followed by `<div class="rp-vp fr" style="width:NNNpx;…">`. Full-page cards have no frames: the whole card is one 1280 px page.

  | name | built route | design cards per width |
  |---|---|---|
  | home | `/` | 390: `HomeResponsive` frame "Phone 390"; 768: `HomeResponsive` frame "Tablet 768"; 1280: `HomePage` (whole card) |
  | listing | `/girls` | 390: `PagesPhone` frame "Listing, phone 390"; 768: nearest (`PagesPhone` 390, noted); 1280: `ListingPage` (whole card) |
  | product | first product link found on `/girls` (override with `VISUAL_PRODUCT_PATH`) | 390: `PagesPhone` frame "Product page, phone 390"; 768: nearest (390, noted); 1280: `ProductPage` (whole card) |
  | cart | `/cart` | 390: `CartPage` frame "Phone 390"; 768: nearest (390 or 1100, noted); 1280: `CartPage` frame "Desktop 1100" (nearest, noted) |
  | checkout | `/checkout` | 390: `CheckoutPage` frame "Phone 390"; 768: nearest, noted; 1280: `CheckoutPage` frame "Desktop 1100" (nearest, noted); `PaymentPages` added as an extra comparison for the payment step |

  The map is data in `routes.ts` (`{ name, path, shots: [{ width, card, frameLabel? }] }`). A width with no entry uses the nearest card width and the report says "nearest card used"; a route with `card: null` is reported as "no card" and skipped (V1-6). Adding a route later is one line.
- **Built side:** the storefront at `STOREFRONT_BASE_URL` (default `http://localhost:4000`), full-page screenshot at 390, 768 and 1280 px wide, animations disabled and `prefers-reduced-motion: reduce` so reveal and crossfades do not make the shot flaky.
- **Design side:** the cards are HTML fragments without a `<head>`. The script builds a wrapper page at run time in the output folder, with, in order: (1) the tokens, by inlining `src/web/projects/storefront/src/styles/_tokens.scss` with `//` comments stripped (the handoff copy is equal apart from `--image-ratio-num`, so either works; the live one is used because the app uses it); (2) `docs/design-system/components/bundle.css`; (3) Manrope from the local `@fontsource-variable/manrope` package, via `file://` `@font-face`; (4) `.rp-reveal { opacity: 1 !important; transform: none !important }`, because scroll-reveal sections would otherwise render blank; (5) the card HTML. It opens the page by `file://`.
  - **Frames:** `.rp-vp` is the container (`container-name: rp`), so layout follows the frame width. The script finds each `p.cap` plus the `div.rp-vp.fr` that follows it, matches by label text, and screenshots that `div` at its own width. Whole-page cards are rendered in a 1280 px viewport and screenshotted in full.
- **Output:** per route and width, one PNG with the design on the left and the built page on the right (composed in a Playwright page with two `<img>` elements, no new dependency), plus `index.html` listing all of them in a table. Folder: `src/web/test-results/visual/<run-timestamp>/`.
- **Report:** at the end, a console summary: routes compared, routes with "no card", and routes that returned a status other than 200 (so a 404 page is never mistaken for a match).
- **No pass/fail on pixels.** It is a review aid (spec). The only failures are: storefront not reachable, a card file missing, or the page returning an error status.
- **Config:** reuses `src/web/playwright.config.ts` (the uncommitted `expect.timeout` edit there is the owner's and is not part of this PR). Viewport is set per test with `test.use`, as the existing storefront journeys do.

### C. Docs
- `docs/design-system/README` is not edited (design side). A short "Visual check" paragraph is added to `src/web/README.md` with the run command and the output folder.

### What is deliberately not done
- No SCSS change (spec: H1 to H13 take no hunk in this step).
- No header grid change (H5 goes with step 2's markup).
- No new npm package. If the wrapper page needs one that is not present (for example if `bundle.css` turns out not to carry the tokens), the plan stops and asks.

## Risks & alternatives considered
- **Frame detection** is now defined by the owner's facts (label plus `.rp-vp.fr`). If a card deviates, the report says "whole card used" for that shot. Alternative: screenshot the whole card and let the reviewer crop.
- **Pixel diffing** (for example `pixelmatch`): rejected for now. Placeholders versus real photos always differ, so a pixel score would be noise, and it would need a new package.
- **Running the compare in CI**: rejected; it needs the Docker stack, and the output is for human review.
- **Generating class lists from `bundle.css` instead of the SCSS twin**: rejected; the SCSS twin is what is merged, and the brief names it.
- No ADR needed: no architectural choice beyond test tooling.

## Security & coupling review (required; a plan without it is not approved)
| Area | How this feature meets it |
|---|---|
| Authorization (policy per endpoint, ownership SEC-05, roles SEC-08) | n/a: no endpoints. The script only requests public storefront pages. |
| Input validation (type, range, length, charset; DTO ≠ entity) | n/a: no user input. Environment variables (`STOREFRONT_BASE_URL`, `VISUAL_PRODUCT_PATH`) are read once; the product path must start with `/` and the base URL must be `http` or `https`. |
| Output encoding (ZPL, PDF, SQL, HTML, file paths) | The report `index.html` is written from route names and file names defined in the repo (not from page content), HTML-escaped anyway. Output paths are built with `path.join` under the fixed output folder. |
| Outbound calls (config-only, allow-listed, timeouts) | Only to the configured storefront base URL and local `file://` cards. No CDN, no font host. Playwright default timeouts apply. |
| Resource limits (sizes, counts, page size, queue length, rate limits) | 5 routes x 3 widths x 2 shots = 30 screenshots per run, serial; output is git-ignored and can be deleted. |
| Concurrency (constraints, conditional updates, concurrency tokens) | n/a: read-only. Tests run serially (`fullyParallel: false`). |
| Idempotency (inbox, retried commands) | n/a. Each run writes a new timestamped folder and never overwrites. |
| Audit (who, when, why; append-only; log-injection safe) | n/a: no business data. The report records the run time and base URL. |
| Data protection (money as decimal, no personal data in events/logs/errors, child data) | The script visits only public pages and never signs in, so no customer or child data can appear in screenshots. `/checkout` is requested with an empty bag, so it shows no personal data. Screenshots stay local and are not committed. |
| Secrets and dangerous configuration | None used. The script refuses to run unless `VISUAL_CHECK=1`, and warns if the base URL is not `localhost`, so it is never pointed at production by accident. |
| Error responses (problem details only) | n/a. A non-200 route is reported, not hidden. |
| New dependencies (name, version, licence) | None. Uses `@playwright/test` and `@fontsource-variable/manrope`, both already declared. No SCSS compiler is needed. |
| Coupling (contracts used, mapper for consumed events, ports and fakes, no cross-module internals) | Reads only files under `docs/design-system/` and `src/web/projects/storefront/src/styles/`. Imports nothing from the application code, and nothing imports it. |
| Abuse cases considered (at least three: what would a hostile or careless user do?) | (1) Someone points `STOREFRONT_BASE_URL` at production: blocked by the localhost warning and the opt-in flag. (2) A card file contains script: cards are repo files opened by `file://` in a throwaway browser context with no cookies or storage. (3) Screenshots with real data get committed: the folder is git-ignored and the script signs in nowhere. |
