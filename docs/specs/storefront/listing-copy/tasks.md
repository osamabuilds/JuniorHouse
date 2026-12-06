# Listing copy: tasks

1. [x] `listing-copy.ts` generated from listings.md (18 rows) with the season-and-category pattern. Test: `listing-copy.spec.ts` (LC-1 equality with the document, LC-2 limits, LC-3 uniqueness, LC-4 pattern, LC-5 fallback).
2. [x] SEO service: `fullTitle` so the approved title is not suffixed twice. Test: the listing container spec (LC-2).
3. [x] Listing page: approved heading, lead, title and description, paged titles, generic fallback. Test: `listing-page.container.spec.ts` (LC-2..LC-5).
4. [x] Collections index reads the same data. Test: `collections-page.container.spec.ts` (LC-1).
5. [x] Server HTML of every listed URL. Test: `e2e/journeys/storefront-listing-copy.e2e.spec.ts` (LC-1..LC-4; not run in the build phase, owner decision).
6. [x] Existing tests updated to the approved headings (LST-12, SLD-10), citing LC-2 and LC-4.
