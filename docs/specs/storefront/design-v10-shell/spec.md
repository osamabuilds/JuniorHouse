# SCRUM-TBD: Design v10.5, step 2: Shell (header, mega-menu, footer, trust strip)

- **Status:** Implemented (2026-12-05, autonomous run under the owner's standing approval; pure restyling, no behaviour, API, database or business-rule change)
- **Jira:** SCRUM-TBD (branch `design-v10-2-shell`)
- **Requirement IDs:** NFR-01, NFR-17, NFR-19. Cards: `SiteHeader`, `MegaMenu`, `SiteFooter`, `TrustLine`; `Pages.md` items 1 to 3.

## Problem & intent
Move the storefront chrome to the v10.5 cards. Most of the shell was already built and approved (six-item nav from Storefront settings, mega-menu with ages and tile, mobile drawer, search overlay). This step closes the differences left by step 1's hunk table.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| SH-1 | At 64rem or more the header is one row: menu/nav on the left, the wordmark centred, tools (account, wishlist, bag, search) on the right (`1fr auto 1fr`) | SiteHeader card; owner decision 2026-12-05 (supersedes chrome-redesign CR-1) |
| SH-2 | Below 64rem the header is unchanged: menu and search icons left, centred wordmark, bag right | chrome-redesign CR-2 |
| SH-3 | The six nav items never wrap; from 64rem to 84rem the nav gap tightens and the search field becomes the search icon | SiteHeader card |
| SH-4 | The Sale link (the item whose target is `/sale`) uses the sale colour; no other item does | Pages.md item 1 |
| SH-5 | `rp-trust rp-trust--top` is available (sideways-scrolling row below 64rem, three columns from 64rem). It is placed on the home page in step 5 | Pages.md item 3 |
| SH-6 | Every existing header, mega-menu, footer and navigation test still passes; the CR-1 journey assertion is updated to the new order | brief |
| SH-7 | axe reports no violations and every control is keyboard reachable with a visible focus ring on the changed routes | NFR-19 |

## Supersedes
- chrome-redesign **CR-1** (done in step 1's spec; the CSS lands here). CR-2 and CR-3 stay in force.

## Deliberate differences from the design
- Announcement bar and bag badge keep the live, approved look (owner decision).
- **Footer.** The card shows a giant footer wordmark and a 30px lede. chrome-redesign CR-3 (owner approved) says the footer has no decorative wordmark, so the footer is unchanged. `rp-footer__big` stays in the parity `DEFERRED` list with that reason.

## Owner to confirm
1. Footer: keep CR-3 (no giant wordmark, as built) or adopt the v10.5 footer (lede plus oversized wordmark)? Recommended: keep as built until you say otherwise, because CR-3 is an explicit earlier decision.
2. The Sale link is detected by its `/sale` target. If the menu editor should mark it explicitly, that needs a settings field (a behaviour change, not done).

## As built
CSS in `src/styles/_components.scss` (header grid, `.is-sale`, nowrap, 64 to 84rem search icon, trust strip); `site-header.component.html` adds `[class.is-sale]`; `design-v10-parity.spec.ts` DEFERRED list updated; `e2e/journeys/storefront-chrome.e2e.spec.ts` CR-1 assertion now expects nav, then wordmark, then search.

## Verification notes (2026-12-05, local docker stack)
- Unit suite 112 files / 811 tests pass. Chrome journeys SC-16/SC-19 and CR-2 pass at 390, 768 and 1280.
- Two Playwright tests fail and are **not caused by this step** (the diff touches no search overlay or product tile code): `SC-9 SC-10` (the search overlay lists 6 product suggestions where the test allows 4) and `NFR-19 home page axe at 390` (`scrollable-region-focusable` on the product tile swipe region, `rp-swipe`). The axe one is a real accessibility defect in the product card and is fixed in step 3; the suggestion count is listed under Owner to confirm in the final report. Neither is run in CI (CI builds and runs unit tests only).
