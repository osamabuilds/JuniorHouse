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
| 6 | Bag and checkout | none | **Not done.** See below |
| 7 | Account and the rest | none | **Not done** |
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
8. CollectionsPage and SearchPage have not been compared with their cards; `rp-find` stays deferred.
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
