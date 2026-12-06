# Category counts and shortcuts (design v10.5, home)

Jira: SCRUM-TBD. Status: approved by the owner's standing instruction (2026-12-05: "build small read-only, paged, cached API endpoints"). Supersedes: nothing.

## Problem & intent
The v10.5 home page shows **Shop by category** (tiles with a piece count and a picture) and, under the Girls and Boys tiles, **category shortcuts** (`rp-quick`). Neither list is available from the API: the menu has category links but no counts or pictures. This adds one small read-only endpoint that serves both.

Reused, not new: the **New in All/Girls/Boys** toggle and the **sale edit** use the existing `GET /api/storefront/listings?scope=new-in&gender=girls&pageSize=8` and `scope=sale&pageSize=4`, which are already paged and cached for 60 seconds (LST-*). No new endpoint is needed for them.

## Endpoint
`GET /api/storefront/categories?gender=girls&page=1&pageSize=25`

- Public, anonymous, read-only, `Cache-Control: public, max-age=60`.
- `gender` is optional (an audience code in lower case, as in the URL). With it, only that audience's categories; without it, every audience's.
- Paged like every list: page size defaults to 25, clamped to 1..100; a bad number is a 400; the order is stable (audience order, then category order from the lookups).

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| CAT-1 | Each item is a category that has at least one listable, in-stock product: audience code and name, category code and name, the listing path (`/girls/dresses`), the count of such products, and the main picture of its newest such product (or none). | Pages.md 5, 6 |
| CAT-2 | A category with no listable product is not returned. A count never includes a product that is not listable or has nothing in stock. | LST rules |
| CAT-3 | With `gender` the list holds only that audience's categories (Boys has no Dresses when no boy's dress is listable). A malformed `gender` is a 400; a well-formed one that matches no audience is an empty list. | (new) |
| CAT-4 | The list is paged and ordered the same on every page; `pageSize` above 100 is clamped to 100, below 1 to 1; `page` or `pageSize` that is not a number is a 400. | CONVENTIONS 4 |
| CAT-5 | Two queries however many categories there are (one grouped count, one picture lookup); no query per category. | CONVENTIONS 4 |
| CAT-6 | Nothing the visitor typed is echoed; the response sets the 60-second public cache header. | LST-11 |

## Not decided here (Owner to confirm)
1. A category that exists under both audiences (T-shirts) has two tiles' worth of counts. The home "Shop by category" row links each category to the audience with the most pieces in it, because there is no cross-audience category page. A cross-audience page would need its own spec.
