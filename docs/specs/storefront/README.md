# Storefront

The public, server-rendered shop window (Sprint 9, "Sell: browse"): navigation, listing pages, search, the product page and the SEO baseline. It shows what Catalog published and what Warehouse has on the shelf; it changes neither. Nothing here needs a customer account (accounts start in S10, cart in S11).

**Status:** Specs approved (owner, 2026-10-16); plans approved (2026-10-25); S9a implemented 2026-10-25 · **Schema:** `STFR` (read model only) · **Code:** `src/api/src/Modules/Storefront/` and `src/web/projects/storefront/` · **Web:** `features/storefront/` · **Jira:** SCRUM-203 (sources SCRUM-21..27, 148, 150..153, 155, 157) · **Rules:** [constitution](../../CONSTITUTION.md), [CLAUDE.md](../../../CLAUDE.md) frontend and SEO sections · **Module plan:** [plan.md](plan.md) · **ADR:** [0018](../../adr/0018-storefront-module-read-model-and-edge.md)

## Features

| Feature | What it does | Requirements | Status |
|---|---|---|---|
| [design-foundation](design-foundation/spec.md) | Story 1 of the storefront design: tokens, self-hosted fonts, global styles, `rp-image` (4:5, blur-up, priority hero), icons, buttons and fields | NFR-01, NFR-17, NFR-19, SEO-07, SEO-10 | Implemented |
| [published-catalog](published-catalog/spec.md) | The storefront's own rebuildable read model of published products, prices, stock availability and images, kept current from Catalog and Warehouse; image derivatives by background job | NFR-01, NFR-02, FR-10 (display), SEO-07 | Implemented |
| [storefront-settings](storefront-settings/spec.md) | Admin-managed storefront configuration (SCRUM-206): navigation, ages, footer, contact, delivery and exchange facts, announcement and content pages; publish, preview, audit | FR-01, NAV-5, SEC-08, SEO-04 | Implemented (audit trail waits for Sprint 8) |
| [content-pages-v2](content-pages-v2/spec.md) | The ten approved content pages (docs/content/pages.json) in the launch set and a safe migration, plus two footer links | SC-13, ST-17 | Implemented |
| [site-chrome](site-chrome/spec.md) | Story 2 of the storefront design: data-driven sticky header, mega-menu, mobile menu, search overlay, footer and footer pages (cart, wishlist, newsletter deferred) | FR-01, FR-04 (UI), NFR-01, NFR-17, NFR-19, SEO-04 | Implemented (perf follow-up open) |
| [design-v10-foundation](design-v10-foundation/spec.md) | Design v10.5 step 1: merge the v10.5 styles into the storefront and add a visual check against the design cards (no behaviour change) | NFR-01, NFR-17, NFR-19, SEO-10 | Implemented |
| [design-v10-shell](design-v10-shell/spec.md) | Design v10.5 step 2: header grid (CR-1 superseded), Sale link, nav that never wraps, trust strip | NFR-01, NFR-17, NFR-19 | Implemented |
| [design-v10-card-listing](design-v10-card-listing/spec.md) | Design v10.5 step 3: age row on listings, keyboard-reachable card picture strip (card and listing otherwise already match) | NFR-01, NFR-17, NFR-19, SEO-07 | Partly implemented |
| [design-v10-product-page](design-v10-product-page/spec.md) | Design v10.5 step 4: floating WhatsApp size help (low-stock dot and delivery estimate wait for settings) | NFR-01, NFR-17, NFR-19 | Partly implemented |
| [design-v10-home](design-v10-home/spec.md) | Design v10.5 step 5: compact hero, trust strip, Shop by age, Shop by category, category shortcuts, New in toggle, sale edit, short audience tiles | NFR-01, NFR-17, NFR-19, SEO-01 | Partly implemented |
| [category-counts](category-counts/spec.md) | Public, paged, cached categories endpoint (counts and pictures) for the home page | NFR-01, SEO-01 | Implemented |
| [low-stock-threshold](low-stock-threshold/spec.md) | Low-stock threshold as an admin setting, published with the other settings | NFR-01 | Implemented |
| [shop-the-look](shop-the-look/spec.md) | Featured-product setting, a small public endpoint and the Shop the look card on the home hero | NFR-01, SEO-01 | Implemented |
| [design-v10-collections-search](design-v10-collections-search/spec.md) | Collections and Search pages brought in line with the v10.5 cards | NFR-01 | Implemented |
| [design-v10-account-and-pages](design-v10-account-and-pages/spec.md) | Sign-in, result, track, 404 and wishlist pages brought in line with the v10.5 cards (step 7) | NFR-01 | Implemented |
| [design-v10-bag-checkout](design-v10-bag-checkout/spec.md) | Bag and checkout: secure header, summary box, Place order wording (step 6) | NFR-01 | Implemented |
| [cookie-banner](cookie-banner/spec.md) | Cookie banner: Manage, Reject optional, Accept all; choice kept in a cookie and changeable from the footer | NFR-19 | Implemented |
| [design-v10-copy-seo](design-v10-copy-seo/spec.md) | Design v10.5 step 8: Copy.md titles and descriptions where the app owns them (API and content-page copy wait) | SEO-04, NFR-19 | Partly implemented |
| [chrome-redesign](chrome-redesign/spec.md) | Header and footer re-laid out to the 2026-10-24 design references (account, bag and newsletter stay deferred) | FR-01, NFR-17, NFR-19 | Implemented |
| [pages-redesign](pages-redesign/spec.md) | Discount treatment, card size line, 404/410 pages and help-page layout to the PR #52 design system (cart, accounts, wishlist stay out) | FR-01, FR-02, FR-03, NFR-17, NFR-19, SEC-09, SEO-04 | Implemented (Lighthouse CI pending) |
| [navigation](navigation/spec.md) | Audience and age-bracket mega-menu, breadcrumbs, minimal home page, brand configuration | FR-01, FEAT-CAT-01 | Implemented |
| [listings](listings/spec.md) | New Arrivals, Sale, Category and Collection views; size, colour, price (and age) filters; sorting; pagination; empty states | FR-02, FR-03, FR-05, FEAT-CAT-02..04, 07 | Implemented |
| [search](search/spec.md) | Keyword search, autosuggest, synonyms as data, zero-result log, safe input handling, exact SKU lookup | FR-04, FR-05, FR-06, FEAT-CAT-05, 06, NFR-02 | Implemented (SRC-10 rate limit deferred with seo) |
| [product-pages](product-pages/spec.md) | Gallery, price, SKU, variants and availability, sold-out state, size chart, composition and care | FR-07, FR-08, FR-09, FEAT-PDP-01..04 | Implemented (PDP-14 in seo) |
| [product-recommendations](product-recommendations/spec.md) | "You may also like" (blended similarity) and "Trending now" rows with quick add on the product page | owner request (backlog D-5) | after S9 | Implemented |
| [hydration-state](hydration-state/spec.md) | Server-rendered result pages are handed to the browser (whitelisted store slices, ADR 0028) so hydration does not flash a loading state | NFR-01, SEO-01 | after S9 | Implemented |
| [collections-page](collections-page/spec.md) | The `/collections` index (the nav and footer link to it today and get a 404) | FR-01, SEO-03, SEO-04 | after S9 | Implemented |
| [sold-items-in-listings](sold-items-in-listings/spec.md) | Sold-out products stay on every listing, marked sold out (replaces LST-15; ST-6) | FR-05, SEO-03, SEO-06 | after S9 | Implemented |
| [product-buy-bar](product-buy-bar/spec.md) | Sticky bottom buy bar on phones and the three perks under the buy button | FEAT-PDP-01..04, NFR-19 | after S9 | Implemented |
| [product-gallery-lightbox](product-gallery-lightbox/spec.md) | Live counter, pictures as buttons and a full-screen viewer with zoom on the product gallery | FR-07, SEO-07, NFR-19 | after S9 | Implemented |
| [listing-filter-bar](listing-filter-bar/spec.md) | Sticky filter bar with popovers, phone bottom-sheet drawer and colour swatches on listings and search; pagination kept | FR-02, FR-03, FR-05, SEO-06 | after S9 | Implemented |
| [product-card-quick-add](product-card-quick-add/spec.md) | Second picture, one tag and add-to-bag from the card (size bar and the + button) | FR-02, FR-10, FR-28, FR-29, SEC-09 | after S9 | Implemented |
| [mega-menu-tile](mega-menu-tile/spec.md) | One 5:4 image tile in the mega menu panel | FR-01, SEO-07 | after S9 | Implemented |
| [seo](seo/spec.md) | Server rendering, real status codes and redirects, meta templates, canonicals, Open Graph, structured data, sitemap, robots, edge cache headers, staging protection, Lighthouse budgets in CI | SEO-01, 03, 04, 05, 06, 08, 10, NFR-01 | Approved |

Order of work: published-catalog → navigation and listings → product-pages → search → seo (the SEO pieces are built into each page as it is written; `seo` owns the shared machinery and the CI gate, starts first as a thin layer and closes last). **Code starts after Sprint 8 is merged to `main`; S9 branches from `main`.**

## Sprint 9 split (owner, 2026-10-25)

- **S9a:** [published-catalog](published-catalog/tasks.md), [navigation](navigation/tasks.md), [listings](listings/tasks.md). Ends with real published products in menus and listings, replacing the mock catalogue.
- **S9b:** product-pages, search, seo (tasks written when S9a closes).

## Scope of Sprint 9

**In:** everything an anonymous visitor needs to find a product and read its page, with the SEO baseline and the performance budgets enforced in CI, deployed to staging next to the admin app ([ADR 0017](../../adr/0017-staging-topology-and-deploy-pipeline.md)).

**Out (later sprints or not built):** cart, add-to-cart and the live stock check at add (S11, FR-10 as a check); Notify Me (FR-11; the sold-out state is shown but has no form yet); wishlist (S10); accounts, Child Profiles and the age-personalised homepage (S10, FEAT-CAT-10 is P2); Fit Finder and Virtual Try-On (descoped); reviews and ratings (P2, so no `AggregateRating`); the Merchant Center feed (S18); blog and guide pages; editorial lookbook tiles (P2); **the cross-sell rail (FEAT-PDP-06) and the provenance badge (FEAT-PDP-08), which go to the backlog (Q-SF-6)**.

## Module decisions (owner, 2026-10-16)

| ID | Decision |
|---|---|
| P-1 | New backend module `Storefront`, read-model schema `STFR`. It consumes Catalog and Warehouse events and queries their `*.Contracts`; it never reads their tables. **The read model must be fully rebuildable from the Catalog and Warehouse contracts** (events can be lost or change shape). Events are full snapshots and the highest version wins. Availability on a product page may be a few seconds stale; the authoritative check is the cart's (S11). |
| P-2 | The Angular storefront renders per request (SSR, `RenderMode.Server`) and calls the API over the internal network. A short **edge cache of about 60 s** on anonymous HTML at Cloudflare is allowed, because seconds of stock and price staleness are acceptable (the cart re-checks). |
| P-3 | Search on PostgreSQL full-text plus trigram matching inside the read model. A **synonyms / spelling-variants table is data from day one** (Pakistani product terms and Roman Urdu variants such as frock, kurta, shalwar kameez). **Zero-result queries are logged** (query text only, no personal data). |
| P-4 | Public endpoints use an explicit anonymous policy with rate limiting and response caching. **Rate limiting uses the real client IP at Cloudflare and in the SSR layer** (forwarded headers trusted only from Cloudflare ranges). **No IP-based limits inside the API**, because every SSR-to-API call arrives from the SSR server's address. |
| P-5 | Image derivatives are generated by a **background job, never in a request**: WebP with a JPEG fallback, **content-hashed file names** for long-lived caching, widths in configuration. (This narrows CLAUDE.md's "WebP/AVIF" to WebP and JPEG for S9; AVIF can be added later by configuration.) |
| B-1 | **Brand configuration.** Brand name, tagline, logo and site name come from one configuration (meta titles, JSON-LD `Organization`, Open Graph `site_name`, header), because neither the brand name nor the domain is final. Renaming is a configuration change, never a code change. |
| D-1 | **Age in navigation (Q-SF-2).** The mega-menu shows audience, then age band, linking to the audience listing with age as a filter query parameter (consistent with Catalog D2). The filtered page's canonical is the audience page. No age-named indexable pages in S9. Age bands (proposed names: Toddler 1-3Y, Kids 4-8Y, Junior 9-12Y) are lookup data so names can change without breaking URLs. |
| D-2 | **Sold-out rule (Q-SF-3). Superseded by the owner on 2026-11-06: sold-out products now stay on every listing and in search, last and marked sold out ([sold-items-in-listings](sold-items-in-listings/spec.md)); the rest of this row still holds.** Listings and search exclude products with no in-stock variant. The product page stays live (200) with a Sold out state and `OutOfStock` structured data, and exact SKU lookup still reaches it. A product with some sizes sold out stays listed with those sizes greyed out. A category with nothing in stock shows the empty state with a link to New Arrivals. |
| D-3 | **Meta wording (Q-SF-4).** "Size Finder" is removed from every meta template and replaced with "size guide". BRD §14.3 is logged on the SCRUM-168 errata (item 7 already lists the wording). |
| D-4 | **Staging (Q-SF-5).** Sprint 9 acceptance is correct output on staging; Search Console submission is S19. Staging must sit behind Cloudflare Access or basic auth (`noindex` alone does not stop access to unreleased products). A test configuration renders robots, sitemap and canonicals for the production host so CI can assert them. |
| D-5 | **Backlog (Q-SF-6).** Cross-sell rail and provenance badge stay out of Sprint 9. |
| D-6 | **Home page (Q-SF-7).** Minimal: hero from New Arrivals, audience tiles, structured data and meta. Design direction: black and white base, premium, fashion-forward. The earlier marigold-gold mockup is not the reference. |
| D-7 | **Delivery (Q-SF-1).** Jira umbrella SCRUM-203. ~~Sprint 7 and Sprint 8 are merged first.~~ **Revised 2026-10-25:** Sprint 8 is parked (domain not decided), so S9 starts from `main` now and runs without login like S1-S7. Staff-permission policies on the synonym, miss-log and rebuild endpoints, the staging deploy, the Cloudflare Access check and Lighthouse against staging follow when S8 lands; CI runs Lighthouse against a local build until then. |

## Open questions still carrying their proposed default

The owner's answers covered the module-level questions. The per-feature questions below were not answered; each spec lists them, and the plans follow the **proposed default** until you say otherwise. Two of them could change behaviour in a visible way, so please look at these first:

- [x] **Q-SEO-2 (default confirmed 2026-10-25) Pagination canonical.** SEO-06 literally points paginated pages at page 1. Proposed default (a): filter and sort variants canonical to the base listing, each paginated page canonical to itself. The canonical rule is one function behind one setting, so switching to the literal reading is a one-line change.
- [x] **Q-LST-2 (default confirmed 2026-10-25) What "Sale" means.** Proposed default: every in-stock product with a variant whose compare-at price is above its price.

All others (Q-NAV-2..5, Q-LST-3..7, Q-SRC-1..4, Q-PDP-1..4, Q-SEO-3..7, Q-PCT-1..4) are in their specs with a proposal; Q-SF-2/3 above resolved several of them (marked in each spec).

Back to the [spec index](../README.md).
