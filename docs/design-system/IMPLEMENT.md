# Prompt: implement the Romp design system (v10.5)

Copy everything below the line into Claude Code, in the JuniorHouse repository, after PR #55 (the design work) is merged into `main`.

---

You are implementing the new Romp design in this repository. The design is finished and lives in `docs/design-system/` (v10.5). Your job is to build it into the Angular storefront (`src/web/projects/storefront`) and, if the owner has approved it, the admin (`src/web/projects/admin`), without changing how the shop behaves except where a spec says so.

## Read first, in this order
1. `CLAUDE.md` (workflow, SEO, accessibility, database and code rules: all of it applies).
2. `docs/design-system/README.md`, then `Implementation.md`, `Pages.md`, `Copy.md`.
3. For the admin: `Admin.md`, `AdminGuide.md`, `manual/README.md`.
4. For each screen you build: its card in `docs/design-system/components/<Name>/` (`README.md` + `preview.html`). The preview is the visual truth; open it in a browser at 390, 768 and 1280 px.
5. Styles to port: `docs/design-system/handoff/storefront/_components.scss` and `handoff/admin/_adm.scss` (media-query twins of `components/bundle.css`), tokens in `tokens.json` and `src/web/projects/storefront/src/styles/_tokens.scss`.
6. Emails: `docs/design-system/handoff/email/` and its README.

## Before writing code, ask the owner to confirm (do not assume)
- **Admin scope.** `CLAUDE.md` says the admin keeps its current look. Ask whether to change that rule so the admin redesign can be built. Until it changes, build the storefront only.
- **Proposals.** These are designed but need a spec and approval before they are built: Shop by age, Shop by category, the sale edit and Shop the look on home; low-stock threshold; delivery estimate; the WhatsApp size-help button; the admin Today page, Go-to box and bell; Next-step boxes; the Help Centre; the menu editor layout. Build each only after its spec is approved.
- **Order line pictures in emails.** `docs/specs/orders/order-line-images/spec.md` is approved by the owner: start that feature at the plan step.

## How to work (from CLAUDE.md; not optional)
- One Jira issue per branch (`SCRUM-xxx-short-slug`), commits start with `SCRUM-xxx: `. Ask the owner for the keys.
- For every behaviour change: spec → ⏸ approval → plan (+ ADR if needed) → ⏸ approval → tasks → test-first code → update the spec "as built". Pure restyling of an existing screen with no behaviour change still gets a short spec in `docs/specs/storefront/<feature>/` that lists the design card it implements and its acceptance criteria (visual match at 390/768/1280, accessibility, SEO).
- Use the design system's tokens, `rp-` / `adm-` class names and component structure. Do not invent colours, type, spacing or components; if a screen needs something the design system lacks, stop and ask.
- Words come from `Copy.md`, the cards, `AdminGuide.md` and the existing app. Do not rewrite copy that is not in the design; never invent requirements.
- Keep every SEO rule (server-rendered content, one `<h1>`, titles and descriptions from `Copy.md` within 60/155 characters, canonical, JSON-LD, real status codes, `noindex` where marked) and WCAG 2.2 AA. Lighthouse budgets must still pass on home, category and product pages.
- Prices, totals and stock stay server-calculated. Do not move business rules into the front end.
- Western range names everywhere: Winter, Summer, Girls, Boys, New in, Sale; T-shirts, Sweaters, Jackets, Trousers, Shorts, Dresses; sizes 1Y to 8Y. The menu itself is data from Storefront settings.

## Build order (one PR per step; each PR links the cards it implements)
1. **Foundations.** Port the storefront SCSS twin into the storefront styles (tokens first, then components), behind no behaviour change. Add a visual check: a Playwright script that screenshots each built route at 390/768/1280 next to the matching `preview.html` for review.
2. **Shell.** `SiteHeader` (six-item nav that never wraps; search becomes the icon from 64 to 84rem), `MegaMenu` (Category and Season columns, ages 1Y–8Y for Girls/Boys), `SiteFooter`, announcement bar, trust strip.
3. **Product card and listing.** `ProductCard` (size line, sold-out sizes struck through, sale treatment from `Offers`, `QuickAdd`), `ListingPage` (age row, filter bar, phone "Filter and sort" button), `CollectionsPage`, `SearchPage`.
4. **Product page.** `ProductPage`, `ProductDetail`, `Gallery`, `Lightbox`, `SizeSelector` (1Y–8Y; low-stock dot only after its spec), sticky buy bar.
5. **Home.** `HomePage` in the order in `Pages.md` (proposal sections only after approval).
6. **Bag and checkout.** `CartDrawer`, `CartPage`, `CartEmpty`, `CheckoutPage` with the payment correction in `PaymentPages` (Cash on delivery, JazzCash, Easypaisa, card on the hosted page), every payment state, `CodConfirmPage`, `OrderConfirmation`.
7. **Account and the rest.** `AuthScreens`, `AccountPages`, `AccountResultPages`, `TrackOrderPage`, `WishlistPage`, `ReturnRequest`, `ContentPage`, `ContactPage`, `StoryPage`, `NotFoundPage` (404/410), `CookieBanner`.
8. **Copy and SEO.** Apply `Copy.md` (titles, descriptions, `<h1>`, lead lines, microcopy) once the owner approves the wording.
9. **Emails.** Replace the plain renderers with the templates in `handoff/email/` (inline styles, plain-text twin kept), then build `order-line-images` (OLI-1..9).
10. **Admin** (only if approved): `AdminShell` with the Ship group, `AdminFoundations`, `AdminSignIn`, then screens by pattern following the screen map in `Admin.md` (`AdminList`, `AdminDetail`, `AdminOrder`, `AdminShipments`, `AdminCod`, `AdminReturns`, `AdminStock`, `AdminPurchaseOrderNew`, `AdminStaff`, `AdminProductEditor`, `AdminSizeCharts`, `AdminStorefrontMenu`, `AdminQuality`, `AdminStation`, `AdminPackStation`), `AdminPrintDocs` with `@page` print styles, `AdminStatuses` wording from the lookup tables, then the Help Centre from `manual/` (English and Roman Urdu) if approved.

## Checking each PR
- `dotnet build`/`dotnet test` from `src/api` when the API changes; `npx ng build storefront`, `npx ng test storefront --watch=false` (and admin) from `src/web`.
- Screenshot every changed route at 390, 768 and 1280 and compare with the card; list any difference in the PR and why.
- axe: no violations; keyboard: every control reachable with visible focus.
- Local pictures for testing: `tools/sample-media/` (run `Add-SampleMedia.ps1` against the local Development API). They are test photos only; never ship them.
- The developer machine is Windows with PowerShell 5.1 (`;` not `&&`); integration tests that load locally built DLLs run in CI.

When something in the design conflicts with a spec, an ADR or the code's behaviour, stop and ask; do not pick a side.
