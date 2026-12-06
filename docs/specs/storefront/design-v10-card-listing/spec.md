# SCRUM-TBD: Design v10.5, step 3: Product card and listing

- **Status:** Implemented in part (2026-12-05, autonomous run under the owner's standing approval; restyling only, no API, database or business-rule change)
- **Jira:** SCRUM-TBD (branch `design-v10-3-card-listing`)
- **Requirement IDs:** NFR-01, NFR-17, NFR-19, SEO-07. Cards: `ProductCard`, `ListingPage`, `FilterBar`, `QuickAdd`, `CollectionsPage`, `SearchPage`.

## Problem & intent
Bring the card and listing to the v10.5 cards. The card (size line, struck-through sold-out sizes, sale treatment, quick add, second image, sold-out label) was built earlier under `product-card-quick-add`, `sold-items-in-listings` and `pages-redesign` and already matches the card's behaviour. The gaps found are below.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| AGE-1 | A listing that has ages shows a "Shop by age" `nav` with a visible "Age" label and links: All first, then each age | ListingPage card |
| AGE-2 | Each age link is the same listing with `?age=`; the current one has `aria-current="true"` and the ink fill; All is current when no age is chosen | ListingPage card (filter already supported `age`) |
| AGE-3 | A listing without ages shows no age row | (new) |
| CRD-A11Y | On touch, the two-picture strip is a named group (`role="group"`, `aria-label="Product pictures"`) and keyboard reachable (`tabindex="0"`); where it does not scroll it is not a tab stop. axe `scrollable-region-focusable` has no hits on home at 390 | NFR-19, found in step 2 |
| FAB-1 | Below 64rem the phone disclosure is the floating "Filter and sort" button (`rp-filterfab`, `rp-btn`, 44px high, centred at the bottom), with the number of applied filters after a dot (`Filter and sort · 1`); it still opens the same sheet and works without scripting. From 64rem it is hidden. | `Pages.md`, `ListingPage` README |
| VIS | Visual check at 390/768/1280 for `/girls` against `ListingPage` and `PagesPhone` | brief |

## Deliberate differences from the design
- The age links use `aria-current` where the card uses `aria-pressed` (they are links, not toggle buttons); the same fill is applied.
- Quick add keeps its built class names (`rp-qa__plus`, `rp-qa__host`) instead of the card's `rp-qadd`; no visual difference, and renaming would break approved tests. The matching `DEFERRED` entries stay in the parity list.
- The floating button is the `<details>` summary itself, positioned fixed (the design's sticky wrapper cannot float out of the sticky filter bar). The sheet, its Close button and focus return are unchanged.

## Not done in this step (Owner to confirm)
1. `CollectionsPage` and `SearchPage` were not compared or restyled (`rp-find` on the search page stays deferred).
2. 11 Playwright journeys fail on the local stack and are **not caused by this step**: `storefront-card-quick-add` CRD-4, CRD-5/12, CRD-11, CRD-6 (the test looks for a size named "1-2 Years"; the local sample data says "1-2Y"), CRD-14 (axe `target-size` on the wishlist heart while the bar is open: a real defect); `listings.pages-redesign` PR-1 (asserts cards have no buttons, written before quick add existed) and PR-13 (help page text), each at 390/768/1280. These tests predate the data and the quick-add feature; they were not edited or skipped. The wishlist heart target size is a real accessibility issue to fix.

## As built
`listing-page.container.{ts,html}` (`ageRow`, `nav.rp-agebar`), `product-tile.component.{ts,html}` (`scrollable`), CSS `.rp-agebar*` in `_components.scss`, parity DEFERRED list. Tests: `listing-page.container.spec.ts` AGE-1..3, `product-tile.component.spec.ts` CRD-A11Y. Storefront unit suite: 816 pass.
