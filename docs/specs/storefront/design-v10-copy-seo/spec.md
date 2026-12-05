# SCRUM-TBD: Design v10.5, step 8: Copy and SEO

- **Status:** Implemented in part (2026-12-05, autonomous run under the owner's standing approval of the Copy.md wording)
- **Jira:** SCRUM-TBD (branch `design-v10-8-copy-seo`)
- **Requirement IDs:** SEO-04, NFR-19. Source: `docs/design-system/Copy.md`.

## Problem & intent
Apply the approved copy deck to titles, descriptions, headings and leads. Comparing the deck with the app showed most static pages already carry the deck's words (Bag, Checkout, Order placed description, Track order); the rest of the titles come from the API (listings, product) or from page content in the database (help, story, contact), which this step does not change.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| CPY-1 | The home meta description is the Copy.md text (148 characters, within 155) | Copy.md Home |
| CPY-2 | The cash on delivery confirm page description is "Confirm your cash on delivery order." | Copy.md Confirm COD |
| CPY-3 | The order placed page title is "Order placed" | Copy.md Order placed |

## Not done (Owner to confirm)
1. **Brand suffix.** Titles end `| <brand name>` from Storefront settings, which is "Romp". The deck writes "Romp Kids". Change the brand setting if "Romp Kids" is wanted (it also changes the header wordmark, so it was not changed here).
2. **Home title** is built from the tagline setting ("Children's clothing"); the deck's "Western wear for children in Pakistan" should be entered as the tagline.
3. **Listing, collection, category and product titles and descriptions** come from the API templates (BRD 14.3). Matching the deck's wording ("Girls' dresses, ages 1 to 8", "Shop {n} girls' dresses...") is an API change with tests in the Storefront module; not done here.
4. **Page headings and lead lines** (h1 and lead on Girls, Boys, Sale, New in and the rest) are set by the listing API and the page content in the database; unchanged. Content pages (Size guide, Delivery, Exchanges, Our story, Made in Pakistan, Contact) have their title and description in the page records edited in the admin; the deck text should be entered there.
5. Microcopy table (Add to bag messages and so on): not compared line by line in this run.

## As built
`home-page.container.ts` (description constant), `cod-confirm-page.container.ts`, `order-placed-page.container.ts`. Test: `home-page.container.spec.ts` CPY-1. Unit suite 826 pass.
