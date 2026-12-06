# Shop the look (design v10.5, home hero)

Jira: SCRUM-TBD. Status: approved by the owner's standing instruction (2026-12-05: "add a featured-product setting (for Shop the look) with its own spec"; "build small read-only, paged, cached API endpoints"). Builds on: `storefront-settings`, `design-v10-home`.

## Problem & intent
`Pages.md` 2 puts a **Shop the look** card (`rp-look`) at the bottom right of the home hero from 64rem: thumbnail, the product in the picture, price, the sizes in stock and a go button. The design marks it *Proposal: the owner picks the product with the hero image.* So the product is a setting, never hard-coded. With nothing set, or when the chosen product cannot be bought, the card is not shown.

## Setting
The Settings screen has **Featured product (Shop the look)**: the product's address on the shop, for example `/girls/dresses/floral-summer-dress`. It is a draft until Publish like every other setting (ST-3) and is published as `featured.path` in the settings document.

## Endpoint
`GET /api/storefront/featured-look`: public, anonymous, read-only, `Cache-Control: public, max-age=60`. Not paged because it returns at most one item. It answers one listing tile (the same shape and prices as any card) or `204 No Content`.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| LOOK-1 | The Settings field accepts empty or an address of three lowercase parts (`/girls/dresses/floral-summer-dress`, up to 200 characters). Anything else is refused with the field named and an example; nothing is saved. | ST-4 |
| LOOK-2 | The value is a draft until Publish and appears in the published settings as `featured.path` only when set. | ST-3 |
| LOOK-3 | The endpoint answers the tile of the published product at that address when the product is listable and something of it can be bought; otherwise 204. A moved or archived product, a sold-out one, a draft one and an unknown address all give 204; nothing is invented. | (new) |
| LOOK-4 | The tile is built exactly like a listing tile (price from the buyable variants, sizes with sold-out flags, picture), in a constant number of queries. | LST-12 |
| LOOK-5 | The home hero shows the card from 64rem only when the endpoint gave a tile: eyebrow "In the picture", the product name as a link, the price, "2Y to 8Y in stock" from the sizes that can be bought, and a go button named "Shop the {name}". It is `aside` with a labelled heading, keyboard reachable, and never shown below 64rem. | Pages.md 2, `rp-look` |
| LOOK-6 | The card is in the server HTML (SEO-01); with no setting, or a 204 or a failed call, the hero is exactly as before. | SEO-01 |
| LOOK-7 | The endpoint takes no input from the visitor, so nothing is echoed. | LST-11 |

## Not decided here (Owner to confirm)
1. The hero picture itself is still the placeholder; the card links to a product, not to the picture's content.
2. "In stock" counts a size with any buyable colour. A low-stock size still counts (it can be bought).
