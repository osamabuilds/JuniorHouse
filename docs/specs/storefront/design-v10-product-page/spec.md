# SCRUM-TBD: Design v10.5, step 4: Product page (and WhatsApp size help)

- **Status:** Implemented in part (2026-12-05, autonomous run under the owner's standing approval)
- **Jira:** SCRUM-TBD (branch `design-v10-4-product-page`)
- **Requirement IDs:** NFR-01, NFR-17, NFR-19. Cards: `ProductPage`, `ProductDetail`, `Gallery`, `Lightbox`, `SizeSelector`, `Pages.md` (Size help on WhatsApp).

## Problem & intent
The product page, gallery, lightbox, sticky buy bar and size selector were built earlier (`product-pages`, `product-gallery-lightbox`, `product-buy-bar`) and were not changed. This step adds the approved proposal that needs no new data: the floating WhatsApp "Size help" button.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| WA-1 | On every storefront page except the slim sign-in header, a floating "Size help" link opens `https://wa.me/<number>` using the WhatsApp number in Storefront settings; bottom right, icon only below 40rem, with the label from 40rem | Pages.md (proposal, approved 2026-12-05) |
| WA-2 | With no valid number configured nothing renders (the feature stays hidden) | owner rule: settings, never hard-coded |
| WA-3 | The link's accessible name is "Size help on WhatsApp"; it opens in a new tab with `rel="noopener noreferrer"` | NFR-19, security |
| WA-4 | On a page with the sticky buy bar the button rides 72px above it | Pages.md |
| SZL-1 | A size with only a few left (availability LowStock) carries `rp-size--low` (amber dot) and is worded "Few left"; the dot is never the only signal. | SizeSelector README |
| SZL-2 | Sold-out and unavailable sizes never get the dot. | (new) |
| STK-1 | When the chosen size has a few left, the note under the sizes is an `rp-stock` line ("Size 3-4Y: only a few left."), with no stock count (PCT-3). | ProductDetail |
| STK-2 | Any other state keeps the plain note. | (new) |
| ETA-1 | No enabled delivery rule with usable days: no estimate box. | (new) |
| ETA-2 | Before a city is chosen: "Delivered in {min}-{max} days" across all enabled cities, and "Choose your city for the charge". | Pages.md |
| ETA-3 | With a city: that city's days, "To {city} · Rs. {charge} delivery" and ", free over Rs. {amount}" only when the rule has one; charge 0 reads "Free delivery". | Delivery rules (S-3) |
| ETA-4 | An unknown or disabled city falls back to the range. | (new) |
| ETA-5..7 | The box is `rp-eta` with a labelled native city picker that lists only the shop's cities; choosing a city updates it; "Choose city" goes back. | Pages.md |
| ETA-8 | The delivery line moves from the perks to this box (the perks keep exchange and WhatsApp); the box is in the server HTML. | ProductPage preview |

## Not built (Owner to confirm)
These approved proposals need a new Storefront-settings value (a settings field, an API change and a migration), which this autonomous run did not add. Each must be a setting and stays hidden until it has a value:
1. **Low-stock threshold setting**: the dot and line are built from the existing availability class (threshold in configuration, 5). Making the threshold an admin setting is the next PR. Suggested: a number of units, per shop.
2. **Delivery estimate** (`rp-eta`): built from the existing per-city delivery rules (min and max days, charge, free-over amount), so no new setting. The wording says "days", not "working days", because the rules do not say which. The chosen city is not remembered between pages (a stored choice needs a privacy note).
3. Gallery grid at 64rem (`rp-gallery__grid`, `rp-gallery__swipe`) and `rp-quick`: the built gallery and the card's version differ; not compared in this step.
Also open: PDP e2e tests PDP-2/3/15, PDP-11 and BUY-4 fail locally because they look for sizes named "2-3 Years" while the local data says "2-3Y" (stale tests/data, unchanged by this step; not edited).

## As built
`layout/whatsapp-help` component and spec, `app.html` / `app.ts`, CSS `.rp-wa*` in `_components.scss`, parity DEFERRED list (`rp-wa-wrap--inline` is preview-only and not built). The `.rp-buybar ~ .rp-wa-wrap` sibling rule became `body:has(.rp-buybar) .rp-wa-wrap` because the bar and the button live in different components. Unit suite: 819 pass.
