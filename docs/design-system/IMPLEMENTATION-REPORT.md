# Design v10.5 implementation report

Written 2026-12-05 at the end of an autonomous run under the owner's standing approval. Jira key for every step is still `SCRUM-TBD` (the Atlassian connection could not see project SCRUM); branches are named `design-v10-<n>-<step>`. Rename or relink when a key exists.

## Steps and status

| # | Step | PR | Status |
|---|---|---|---|
| 0 | CLAUDE.md: admin follows the design system | #73 | Done, merged |
| 1 | Foundations: class and token parity tests, visual check | #74 | Done, merged. No CSS was ported: the live styles had already moved past the handoff file (see its spec) |
| 2 | Shell: header grid (CR-1 superseded), Sale link, nowrap nav, 64 to 84rem search icon, trust strip CSS | #75 | Done, merged. Footer left unchanged (conflicts with chrome-redesign CR-3) |
| 3 | Product card and listing | #76 | Partly done, merged: Shop by age row, keyboard-reachable card strip. CollectionsPage and SearchPage not compared |
| 4 | Product page | #77 | Partly done, merged: floating WhatsApp Size help. Low-stock dot and delivery estimate wait for settings |
| 5 | Home | #78 | Partly done, merged: compact hero, trust strip, Shop by age, short audience tiles, Gifts strip removed. Sections needing new data not built |
| 6 | Bag and checkout | this PR | Partly done: secure header, summary box, Continue shopping, Place order wording. Savings rows, bag recommendations, phone summary bar, payment-state tiles not built (see Owner to confirm) |
| 7 | Account and the rest | this PR | Partly done: result pages, 404, track pages, sign-in links, wishlist wording. Account orders, return request, contact form, cookie banner not built (see Owner to confirm) |
| 8 | Copy and SEO | #79 | Partly done, merged: only the three strings the app owns that differed from Copy.md |
| 9 | Emails and order-line-images | none | **Not done** |
| 10 | Admin | none | **Not done** |

Every merged PR had green CI (build and unit tests for storefront and admin) and no conflict. The CI does not run Playwright.

## Not done, and why
- **Step 6 (bag, checkout, payments).** It is the money and payment path. The built checkout could only be compared against the card with a populated bag, which the visual check does not yet set up, and the `PaymentPages` card describes a payment-options correction (Cash on delivery, JazzCash, Easypaisa, card on the hosted page) that changes behaviour. Not started, so nothing was guessed. Next: extend `e2e/visual` to add an item to the bag first, then restyle cart and checkout markup only, keeping the payment logic untouched.
- **Step 7 (account and the rest).** Not started (capacity of this run).
- **Step 9 (emails, order-line-images OLI-1..9).** Backend work in the Notifications module (`PlainMessageRenderer`, `TemplateMessageRenderer`) with HTML output encoding, signed links and per-line image URLs; not started. Needs dotnet tests in the Linux container (the local machine blocks the DLLs).
- **Step 10 (admin).** The whole admin redesign, the Help Centre (English and Roman Urdu) and the admin proposals (Today page, Go-to box, bell, Next-step boxes, menu editor layout) were not started.

## Deviations from the design, and why
- Header: v10.5 grid adopted (owner decision). Announcement bar, bag badge and upright editorial quote kept as built (owner decision).
- Footer keeps no giant wordmark (chrome-redesign CR-3, an explicit earlier owner decision).
- Shop by age links on listings use `aria-current`, not `aria-pressed` (they are links).
- Quick add keeps its built class names; the card's `rp-qadd` is not used.
- WhatsApp button rides above the buy bar with `body:has(.rp-buybar)` instead of the sibling selector (different components).
- Card strip and trust strip got `tabindex="0"` so the sideways-scrolling regions are keyboard reachable (axe).

## Owner to confirm (all steps)
1. Jira: create issues and rename branches; commits say `SCRUM-TBD:`.
2. Footer: keep CR-3 (no giant wordmark) or adopt the v10.5 footer.
3. Sale link in the header is recognised by its `/sale` target; a settings field would be explicit.
4. Settings to add so these approved proposals can be built (each stays hidden until set): low-stock threshold, delivery days, free-delivery amount, featured product for Shop the look. The WhatsApp number already exists.
5. Home sections needing API data: category tiles with counts, the sale edit, New in All/Girls/Boys toggle, category shortcuts.
6. Brand suffix: titles use "Romp" (the brand setting), the deck says "Romp Kids". Home title uses the tagline setting.
7. API-driven titles and descriptions (listings, product) and the content-page records (Size guide, Delivery, Exchanges, Our story, Contact) need the Copy.md wording entered or built into the API templates.
8. CollectionsPage and SearchPage were compared in A3 (#89); `rp-find` stays deferred. A3 deferrals: no All/Girls/Boys filter in search, numbered pagination kept instead of "Show more", no Season/Edit eyebrows, focus not moved after a new search.
9. The 66 classes in the parity test's `DEFERRED` table were assigned to steps by name; each step confirms or moves its entries.
10. `CLAUDE.md` says the `gh` CLI is not installed; it is installed and logged in on this machine.

## Failing local tests (not caused by these changes, not edited)
Playwright journeys run against the local Docker stack; CI does not run them.
- Search overlay `SC-9/SC-10`: 6 product suggestions where the test allows 4 (3 viewports).
- `storefront-card-quick-add` CRD-4, CRD-5/12, CRD-11, CRD-6 (looks for "1-2 Years", data says "1-2Y") and CRD-14 (axe `target-size` on the wishlist heart with the bar open: a real defect to fix).
- `listings.pages-redesign` PR-1 (asserts cards have no buttons; written before quick add) and PR-13, at 3 widths.
- `product-pages` PDP-2/3/15 and PDP-11, and `storefront-buy-bar` BUY-4 (size names "2-3 Years" vs data "2-3Y").
- `responsive-layout` admin journeys were not run to a conclusion in this session.

## Housekeeping
- Local Docker stack is running (storefront on http://localhost:4000), rebuilt with each step.
- Uncommitted files of the owner (`playwright.config.ts`, `app.config.ts`, index-file edits and the untracked spec folders) were never staged; on this machine they remain in the working tree. One index-file line each from steps 1 to 8 was staged through the git index without touching the owner's other edits, so those two index files may show as modified in `git status`.

## Update log

### 2026-12-05 (owner follow-up): e2e fix PR
Scope: fix the real defects and update the stale tests found by running the Playwright journeys locally (CI does not run them).

- **Real defect fixed:** the open quick-add bar's close button sat on top of the wishlist heart (axe `target-size`, CRD-14). The close button now sits bottom right, where the + toggle is.
- **Stale tests updated to the approved behaviour (spec ID in each test comment):** size names `1-2Y`/`2-3Y` (data, not "Years"); CRD-4 counts visible `+` buttons (strict-mode locator); PR-1/PR-9 (cards have a quick add since CRD-4/6, so the test asserts no visible "Add to bag" button on the card); PR-13 (`main .rp-eyebrow`, the header mega-menu has its own eyebrows); SC-9/SC-10 and SRC-9 (search spec: up to 8 suggestions; the demo product is among them, no longer always first).
- **Environment findings:** the storefront journeys need the secure stack and the admin ST journeys need the open stack (CLAUDE.md now says so); the `gh` note in CLAUDE.md is corrected.
- **Still failing, not hidden:**
  - `CRD-4` (resolved): the owner's older local database had no sold-out size. The journeys now take the first card with a sold-out size and the first size that can be added, and pass 8 of 8 on a fresh secure stack with the seeded demo data (a separate Docker project, `romp-e2e`; the owner's data was not touched).
  - `ST-8` (admin journey, open stack): an archived content page answers **404 in the shop but 410 from the API** (checked with curl: API 410, storefront proxy 410, shop 404). The spec (ST-8) says 410. Real defect in the storefront page route/SSR status; root cause not found yet.
- Results: storefront journeys 185 passed in the first full run; after the changes the previously failing groups pass except the two above (run per group, one worker).
- **ST-8 fixed (real defect):** the `:gender` route guard treated any address that was not a *published* page as an audience, so an archived page's address went to the listing and answered 404. The guard now asks the page API and sends a *gone* address to the page route, which answers 410. Unit tests `listings.guards.spec.ts` GD-1..4; verified on the open stack (archived page 410, unknown address 404, `/girls` 200). Cost: one extra cached API read per single-segment address that is not a published page (for example `/girls`).
- **CRD-4 root cause:** the warehouse has no variant with zero stock in this local database (192 empty bins, but every variant has stock somewhere), so the shop shows no sold-out size. `DemoStorefrontSeeder` is meant to create sold-out pieces (SLD-14) but runs only once, and this database was seeded before that. Fix without touching your data: reseed a fresh database (`docker compose down -v`), or tell me to create a sold-out variant through the warehouse API in the test setup. This PR is therefore left **open** (not merged) because one test fails for a data reason.
- **Final results of this PR:** secure stack, one worker: 216 passed, 1 failed (CRD-4); the admin `storefront-settings` journeys on the open stack: all passed including ST-8 and ST-1/ST-15. CRD-4 then passed on the fresh stack: 182 passed, 29 skipped (data conditions), 0 failed.

### 2026-12-06: step A (cards, product page, home) in parts
- **PR #81 merged:** CRD-14 heart overlap, ST-8 archived page 410, stale journeys updated. CRD-4 now passes (journeys are data-driven; verified on a fresh `romp-e2e` Docker project, the owner's data untouched).
- **PR #82 merged (A1, no new data):** floating phone "Filter and sort" button (FAB-1); amber low-stock dot and the `rp-stock` line (SZL, STK) from the existing availability class. Already built before: marigold Add to bag, sale price with "Save Rs. X", phone buy bar, notify me, size lines on cards.
- **A2a (PR #83, merged):** the delivery estimate (`rp-eta`) from the existing per-city delivery rules (ETA-1..8), so no new setting. The chosen city is not remembered between pages. The perks no longer repeat the delivery line.
- **A2b (PR #84, merged):** `GET /api/storefront/categories` (public, paged, cached; spec `category-counts`); home Shop by category, category shortcuts, New in All/Girls/Boys toggle and the sale edit (the last two reuse the existing listing endpoint). A category in both audiences is one tile linked to the audience with most pieces (owner to confirm).
- **CI finding (fixed in #84):** the API workflow had failed at the build step since November (analyzer CA2026 in 10 test files), so no API test ran in CI. Fixed with `JsonElement.Parse`; then three older failures surfaced and were fixed: the cycle-count bin-age test read only the first 100 bins of a shared database; the recommendation row test expected at most 4 cards although the row size default is 8 (SCRUM-218); and a real race in resend (DLG-8): a same-key request arriving just after the winner now replays instead of answering "already in progress". Also fixed: feature cards for the design-v10 specs and the visual specs moved under `e2e/journeys/` (StructureSyncTests). The architecture test still lists the owner's untracked spec folders (`merchant-feed`, `announcement-ticker`, `reporting/*`); they are not in git.
- **A2c (PR #85, merged):** free-delivery line in the home trust strip, from the delivery rules, only when every charged city has the same amount.
- **A2d (PR #86, merged):** low-stock threshold is now a setting (spec `low-stock-threshold`, LST-S1..S7): a field on the admin Settings screen, kept as a draft until Publish, carried in the published settings as `stock.lowThreshold`, and read by product pages, listings, search and recommendations. Empty uses the configured default (5). It changes wording only; nothing that can be bought, stock or price changes. Lookup row `STNG_KEY_LKP` 8 added by migration `AddLowStockThresholdSetting`. Verified: admin unit tests 1129, API unit/integration in Linux (Storefront settings, migration, new holder tests), open-stack journeys ST-1, ST-8, ST-15 and the new LST-S1..S3/S6 journey, product pages and listings journeys.
- **A2e (this PR):** Shop the look: a Featured product setting (a product address, draft until Publish, published as `featured.path`), `GET /api/storefront/featured-look` (public, cached 60 s, one tile or 204; spec `shop-the-look`, LOOK-1..7) and the `rp-look` card in the home hero from 64rem. The card is hidden when nothing is set, or the product is sold out, not listed or unknown. Lookup row `STNG_KEY_LKP` 9 by migration `AddFeaturedProductSetting`. The hero picture is still the placeholder (Owner to confirm). Verified: storefront unit 866, admin unit 1131, Storefront API tests 728 plus architecture and matrix in Linux, open-stack journeys (new shop-the-look, low-stock, home sections, ST-1/8/15).
- **A3 (PR #89, merged):** Collections and Search compared with their cards (spec `design-v10-collections-search`, CS-1..5): Copy.md wording, tile cap, popular-search chips and a New in row on an empty search. Not built (Owner to confirm): the All/Girls/Boys search filter (needs an API filter), "Show more" paging (numbered pagination kept), Season/Edit eyebrows (no collection kind in the data). Unit tests 867 pass. Journeys on the secure stack for the changed area (storefront search, listings, navigation): 65 passed, 1 failed, 6 not run (demo-data guards); the failure was the new CS-5 line in the "no data needed" SRC-2 test, which needed New in items the local database does not have (the demo product is older than the New in window). The test now checks the row only when New in has items; the row itself is covered by the unit test. The full-suite run is still to do at the end of the step. Search CS-5 on the live page therefore shows no New in row on this database: Owner to confirm with fresh stock.
- **B, step 7 (this PR, spec `design-v10-account-and-pages`, B-1..9):** new shared `rp-state` component and its CSS (ported from the handoff; it was never in the live styles) used by the newsletter and notify-me result pages; the 404 gets a search field and a marigold home button, and the 410 sentence reads as Copy.md says; Sign in and Create account link to each other under the heading; Track your order and Track your parcel get a breadcrumb and spaced fields; the auth photograph runs to the bottom of the window; the wishlist empty state uses Copy.md. Verified: storefront unit 874 pass; axe, one h1 and no sideways scroll clean on 12 routes at 390 and 1280; e2e for customers, order lookup, ship-track, chrome, ux, collections and product pages: 71 passed, 4 failed, 4 not run. The 4 failures (wishlist WSL-1, order-lookup OLK-1/4/5) stop at "No product found on /new-in": the local database has no product inside the New in window, so they cannot place an order or save a product; they were not edited. Not built (Owner to confirm), details in the spec: account overview, orders and order detail, child profiles, return request, contact form storage, cookie banner, Our story copy, the 404 link row and Help menu order (both settings-driven), 410 Similar pieces row, a lock icon for the unsubscribed state.
- **C, step 6 (this PR, spec `design-v10-bag-checkout`, C-1..3):** checkout and payment pages use a slim header with "Secure checkout" and Back to bag; the bag gets a Continue shopping link and the card's summary box; the Place order button says "Place order · pay on delivery" or "Place order · continue to payment". Payment, order and stock logic untouched. Verified: storefront unit 877 pass; axe and no sideways scroll on bag and checkout at 320/390/768/1280; one COD order placed through the UI. The cart, checkout, payments and order-lookup journeys (10) could not run: no product in the New in window locally. Not built (Owner to confirm): savings rows and the You are saving line (need the full price per line from the server), You may also like on the bag, the collapsed phone summary bar, payment states as rp-state tiles, the bag drawer comparison, item pictures and savings on the confirmation page.
- **Full suite after step B (all specs, no exclusions, secure stack, 3 workers):** 265 passed, 151 failed, 491 did not run, 30 skipped, out of 937. The failures are not from step B: the back-office areas (vendor 46, warehouse 18, production 15, labelling 11, quality 8, catalog 12) fail on the secure stack (the reference-data API refuses an unauthenticated call); the storefront-settings, admin responsive-layout and settings journeys (ST-*, LST-S2, LOOK-1, responsive-layout) need the open stack; and about 20 storefront journeys (cart, checkout, payments, order lookup, wishlist, quick add, HMS-6) stop at "No product found on /new-in" because the local database has no product in the New in window. The 491 not run are later steps of serial specs after an earlier step failed. A database with fresh stock and a run on each stack would be needed for a green full suite.
- **Playwright note:** 11 failures on the secure stack that are not code defects: ten admin `responsive-layout` journeys (they need the open stack) and CRD-4 on the owner's older local data.
