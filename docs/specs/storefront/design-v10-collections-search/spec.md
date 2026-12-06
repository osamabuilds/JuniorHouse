# Design v10.5: Collections and Search pages

Jira: SCRUM-TBD. Status: approved by the owner's standing instruction (2026-12-05). Compared with `docs/design-system/components/CollectionsPage` and `SearchPage`, and with `Copy.md`. Builds on: `collections-page`, `search`.

## What already matched
Breadcrumb, one `h1`, a two-up `rp-tile` grid with image, scrim and one link per tile; search field as a plain GET form; the filter bar with "Best match" first; sale badges on cards; the empty state is a real 200 page; the query is shown as text only; results are `noindex`.

## Changes
| ID | Given / When / Then | Source |
|---|---|---|
| CS-1 | The Collections lead reads "Western wear by season, plus edits of pieces that belong together." The title is "Collections: Winter, Summer and more" and the description is the Copy.md text. | Copy.md |
| CS-2 | A collection tile's eyebrow is "Collection" and its right-hand link reads "[N] pieces" with an arrow; the whole tile is still one link. | CollectionsPage |
| CS-3 | The empty search heading is "No results for “{q}”" and its sentence is "Check the spelling, or try a broader word such as “jacket”." | Copy.md |
| CS-4 | The empty search also shows the popular searches from the settings as chips (each searches again), under an "Popular searches" subheading, then the onward links under "Or browse". | SearchPage |
| CS-5 | The empty search ends with a "New in" row of four cards, asked for only when the result is empty and no filter is applied. | SearchPage |

## Not built (Owner to confirm)
1. **All / Girls / Boys in the search filter bar.** Search has no audience filter in the API; adding one is a new, spec'd filter. Not built.
2. **"Show more" paging.** The design pages by keyset with a button; the shop keeps numbered, crawlable pagination that works without scripting (SEO-06). Kept.
3. **"Season" and "Edit" eyebrows.** Collections have no kind in the data, so every tile says "Collection".
4. **Focus to the results heading after a new search.** Not changed; the page reloads as a normal navigation.
