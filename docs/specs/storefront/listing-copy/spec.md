# Listing copy: titles, descriptions, headings and lead lines

Jira: SCRUM-TBD. Status: approved by the owner (2026-12-06, "I approve this content as owner"; PR #94). Source: `docs/content/listings.md`. Builds on: `listings`, `collections-page`, `seo` (titles end "| Romp Kids", the owner's earlier decision).

## Problem & intent
Listing pages were titled from the API's page name ("Dresses", "Winter Jackets") with a generic description ("Shop dresses at Romp: 12 pieces."). The owner approved a title, a meta description, a heading and one helpful lead line for every listing page, written for parents in Pakistan: say who the page is for, what to look for, the age range, and cash on delivery, then show the products straight away.

## Where the copy lives
In one file in code, `listings/utils/listing-copy.ts`, generated from `listings.md` and covered by a test that compares it with the document word for word. A page with no entry keeps the generic wording the shop built before. No schema change is needed, and the same function can later read the copy from the settings.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| LC-1 | Every row of `listings.md` (Girls, Boys, the 11 audience categories, Winter, Summer, New in, Sale, Collections: 18 rows) has its exact `<title>`, meta description, `<h1>` and lead line in the page's server HTML. The Collections index uses the same data. | listings.md |
| LC-2 | The page title ends "| Romp Kids" (the SEO service does not add a second suffix), has 60 characters or fewer, and the description has 155 or fewer; the `<h1>` is the approved heading and the lead line sits under it. | owner |
| LC-3 | Titles and descriptions are unique across all listing pages, and page two onwards of a listing keeps its own title ("..., page 2 \| Romp Kids"). | SEO-04 |
| LC-4 | Season-and-category pages (`/collections/winter/jackets` and the other eleven) follow the pattern at the end of `listings.md`: title "Winter jackets for kids, 1 to 8 years \| Romp Kids" (dropping "for kids" if it would pass 60), description "Kids' winter jackets for ages 1 to 8, for girls and boys: ...", heading "Winter jackets", and the matching girls row's lead. | listings.md |
| LC-5 | A page that is not in the table (for example `/girls/new-in`, `/boys/dresses`, a category the shop adds later) keeps the generic wording and has no lead line: no copy is invented. | owner |

## Mapping and judgement calls (listed for the owner)
- **Slugs:** every URL in the table matches the live category and collection slugs (t-shirts, sweaters, jackets, trousers, shorts, dresses; winter, summer). No mapping was needed.
- **Season-and-category descriptors:** `listings.md` gives one worked example (jackets). For the other five categories the descriptor is made of the table's own words (for example sweaters: "sweatshirts, hoodies and cotton knits"). Owner to confirm.
- **Season dresses lead:** the girls' dresses lead names Eid, birthdays and weddings, which `listings.md` keeps to that page only, so the season dresses pages use the same lead without the occasions.
- **Size of the heading:** the page heading changes from the API's name to the approved heading (for example "Girls' dresses and frocks"); the breadcrumb keeps the API's names.

## Not applied
Gender New in and Sale pages (`/girls/new-in`, `/boys/sale`...) are not in the table and keep the generic wording.
