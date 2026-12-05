# SCRUM-TBD: Design v10.5, step 5: Home

- **Status:** Implemented in part (2026-12-05, autonomous run under the owner's standing approval)
- **Jira:** SCRUM-TBD (branch `design-v10-5-home`)
- **Requirement IDs:** NFR-01, NFR-17, NFR-19, SEO-01. Cards: `HomePage`, `HomeResponsive`, `Hero`, `TrustLine`, `CategorySplit`; `Pages.md` Home.

## Problem & intent
Put the home page in the `Pages.md` order with the v10.5 look. Sections whose data does not exist yet are not built.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| HM-1 | One `<h1>`; the hero is compact (560 / 600 / 640px) with the marigold "Shop new in" and a "Shop the sale" link; eyebrow "Winter 2026 · Ages 1 to 8" | Pages.md item 2, Copy.md Home |
| HM-2 | The trust strip (`rp-trust rp-trust--top`) is directly after the hero; there is no second trust list further down | Pages.md item 3 |
| HM-2b | The strip scrolls sideways on phones, so it is a named list with `tabindex="0"` and a visible focus ring | NFR-19 (axe) |
| HM-3 | "Shop by age" (`rp-find`, `rp-ages--inline`) lists each enabled age from Storefront settings as a circle linking to `/new-in?age=<code>` with an accessible name | Pages.md item 4 (proposal, approved) |
| HM-4 | Order: hero, trust, Shop by age, Girls and Boys, New in, editorial band, fabric band, footer; the placeholder Gifts strip is gone (the design has none) | Pages.md |
| HM-5 | The Girls/Boys tiles use the short split (3:2 from 40rem) | Pages.md item 6 |

## Not built (Owner to confirm)
1. **Free delivery threshold** in the trust strip: no setting holds the amount (it only appears inside the announcement text), so the strip shows Cash on delivery and Exchange within 7 days. Add a setting to show "Free delivery over Rs. X".
2. **Shop by category** tiles with piece counts: the home API returns no category counts or pictures. Needs an API change.
3. **Shop the look** card on the hero: needs a setting for the featured product.
4. **Category shortcuts** (`rp-quick`) under Girls/Boys and the **New in All/Girls/Boys toggle** (`rp-seg`): not built; the New in section is unchanged.
5. **The sale edit** (four discounted cards, shown only while a sale is live): needs the home API to return sale items.
6. Hero eyebrow "Winter 2026" is the Copy.md text, hard-coded in the template; it should become a setting when the season changes.

## As built
`home-page.container.{ts,html,spec.ts}` (ages from `selectAges`; Gifts strip and bottom trust list removed), CSS `.rp-ages`, `.rp-age`, `.rp-find`, `.rp-hero--compact`, `.rp-split--short` and the strip focus ring in `_components.scss`; parity DEFERRED list. Unit suite 825 pass; axe on `/` passes at 390/768/1280; the visual check ran for home.
