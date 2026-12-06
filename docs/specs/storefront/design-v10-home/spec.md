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

| HMS-3 | Shop by category (`rp-cats rp-cats--tall`) follows Shop by age and precedes the audiences: one tile per category with its total count ("8 pieces", "1 piece"), a real picture (placeholder only when none), linked to the audience with the most pieces. With no categories the section is left out. | Pages.md 5; category-counts |
| HMS-5 | Under each audience tile a row of category shortcuts (`rp-quick`, labelled "Girls categories") built from that audience's categories only. | Pages.md 6 |
| HMS-6 | New in has an All / Girls / Boys toggle (`rp-seg`, `aria-pressed`); All is the server-rendered list, an audience asks the existing listing endpoint (`scope=new-in&gender=…&pageSize=8`); View all follows. Hidden with fewer than two audiences. | Pages.md 7 |
| HMS-8 | The sale edit (`aria-labelledby="sale-h"`) shows up to four sale cards that can be bought now, only while a sale is live. | Pages.md 8 |
| FRD-1..3 | `commonFreeOver(rules)`: the one free-over amount shared by every enabled city that has a delivery charge; null when amounts differ or one is missing; free cities (charge 0) need none; disabled cities are ignored. | Delivery rules (S-3) |
| FRD-4 | When it is not null the trust strip adds "Free delivery over Rs. X" first. | Pages.md 3 |
| FRD-5 | Otherwise the strip keeps Cash on delivery and Exchange within 7 days. | (new) |

## Not built (Owner to confirm)
1. **Free delivery threshold** in the trust strip: built from the per-city delivery rules, shown only when every charged city has the same amount. With different amounts per city no single figure is honest, so the line stays out; the owner can set one amount for all cities in "Delivery and exchange" to show it.
2. **Shop the look** card on the hero: needs a setting for the featured product.
3. Hero eyebrow "Winter 2026" is the Copy.md text, hard-coded in the template; it should become a setting when the season changes.

4. A category in both audiences is one tile linked to the audience with the most pieces (no cross-audience category page exists); see `category-counts`.

## As built
`home-page.container.{ts,html,spec.ts}` (ages from `selectAges`; Gifts strip and bottom trust list removed), CSS `.rp-ages`, `.rp-age`, `.rp-find`, `.rp-hero--compact`, `.rp-split--short` and the strip focus ring in `_components.scss`; parity DEFERRED list. Unit suite 825 pass; axe on `/` passes at 390/768/1280; the visual check ran for home.
