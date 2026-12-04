# Pages

Blueprints for the storefront. Sections appear in the order listed.

## Naming: the western range

Romp sells western wear. Use the live catalogue words everywhere (menus, headings, filters, product names, admin): seasons **Winter** and **Summer**; audiences **Girls** and **Boys**; categories **T-shirts, Sweaters, Jackets, Trousers, Shorts, Dresses** (no Dresses for Boys); sizes **1Y to 8Y**. Product names are plain western garment names ("Graphic cotton T-shirt", "Hooded puffer jacket", "Wide-leg jeans", "Tiered cotton dress"). Search keeps local words working through synonyms (frock → dress). The menu itself is owner data from Storefront settings, so the design shows the launch menu, not a fixed list.

## Home (`/`)

1. Announcement bar and sticky `SiteHeader` with the western range: Winter, Summer, Girls, Boys, New in, Sale (search visible). Sale is the only nav item in the sale colour.
2. `Hero` (`rp-hero--compact`: 560 / 600 / 640px, so the next section peeks above the fold): `<h1>` "Dressed for the day", one marigold primary ("Shop new in") and one link ("Shop the sale"). From 64rem a **Shop the look** card (`rp-look`) sits bottom-right: thumbnail, the product in the picture, price, sizes in stock and a go button, so the photo leads straight to a product. *(Proposal: the owner picks the product with the hero image.)*
3. Trust strip (`rp-trust rp-trust--top`): cash on delivery, free delivery threshold, exchange within 7 days. One sideways-scrolling row below 64rem.
4. Shop by age (`rp-find` + `rp-ages--inline`): heading, a one-line size tip and the Size guide link on the left; the eight age circles (1Y to 8Y, `?age=4Y`) on the right, on one row from 64rem. *(Proposal: needs a spec.)*
5. Shop by category (`rp-cats rp-cats--tall`): T-shirts, Sweaters, Jackets, Trousers, Shorts, Dresses as 4:5 tiles with a piece count; six across from 40rem, a swipeable row on phones. *(Proposal: needs a spec.)*
6. Girls and Boys (`rp-split--short`, 3:2 tiles) with a row of category shortcuts under each (`rp-quick`; Boys has no Dresses). The section has a visually hidden `<h2>` so headings never skip a level.
7. New in: eight `ProductCard`s with sizes, and an All / Girls / Boys toggle (`rp-seg`, `aria-pressed` chips) that filters in place. "View all".
8. The sale edit: four discounted cards on the sunken band, using the `Offers` treatment. *(Proposal: shown only while a sale is live.)*
9. `EditorialBand` (dark), then `FabricBand`.
10. `SiteFooter` with the newsletter. The big wordmark is capped at 220px.

**Size help on WhatsApp** (`rp-wa`): a floating ink button, bottom-right on every storefront page, opening the shop's WhatsApp (the number in Storefront settings). Icon only on phones, "Size help" label from 40rem; it rides above the product page's buy bar. The preview shows it inline (`rp-wa-wrap--inline`) because a floating element can't be shown in a static card. *(Proposal.)*

Heading order: one `<h1>`, `<h2>` per section, `<h3>` per card and tile. Landmarks: `<header>`, `<nav aria-label="Primary">`, `<main>`, `<section aria-labelledby>`, `<footer>`.

## Listing (`/new-in`, `/girls`, `/boys`, `/collections/winter`, `/collections/summer`, `/girls/dresses`, `/sale`, `/search?q=`)

Breadcrumb, `<h1>` (`display-lg`), one-line lead, then the age row (`rp-agebar`): All plus 1Y to 8Y as toggle chips, because age is the first filter parents use. Then the sticky `FilterBar`, active-filter chips and the result count ("32 pieces in 4Y"). The grid is 4:5 cards (2 / 3 / 4 columns); every card shows its sizes, with sold-out sizes struck through. An editorial banner sits after the fourth card. "Show more" with a progress bar and "Showing 8 of 32". Filters (age included, `?age=4Y`) and sort are query parameters so pages are shareable and server-rendered, with a canonical tag (SEO-06).

On phones the filter bar shows only the applied filters; a floating "Filter and sort · 1" button (`rp-filterfab`) opens the filter sheet. The number counts the applied filters.

## Product (`/p/:slug`)

Breadcrumb, then `ProductDetail`: a two-column `Gallery` and a sticky buy panel on desktop; a swipe gallery and the sticky buy bar on phones. The buy panel, in order:

1. Eyebrow (department · category), `<h1>`, price. On sale: the sale price, the struck-through old price, "Save Rs. X" and the percentage tag, per `Offers`.
2. Colour swatches with the selected name in the label.
3. Sizes 1Y to 8Y, with the selected size in the label. A size with only a few left gets an amber dot (`rp-size--low`, also said in its label). A sold-out size is struck through and keeps a "notify me" link. Under the sizes, one stock line (`rp-stock`) and a size tip. *(Proposal: the low-stock threshold needs a spec.)*
4. Marigold "Add to bag · Rs. 3,490" (the one marigold action on the page) and the wishlist heart.
5. Delivery estimate (`rp-eta`): "Delivered in [2–4] working days, to [city]" with "change city". Values in brackets are placeholders until courier lead times are specified.
6. Perks (cash on delivery, exchange, WhatsApp help), then accordions (Details, Fabric and care, Delivery and exchange).

The phone buy bar (`rp-buybar`) shows the sale price and a marigold "Add to bag · 4Y". `Lightbox` opens on image tap, then `FabricBand` and the "Complete the look" rail. Add to bag opens the `CartDrawer`. Include `Product` JSON-LD (name, image, price, availability) and a unique title and meta description per CLAUDE.md.

## Utility pages (v10.5)

| Route | Card | Notes |
|---|---|---|
| `/checkout` payment step, `/checkout/pay`, `/checkout/payment-return` | `PaymentPages` | Four ways to pay: Cash on delivery, JazzCash, Easypaisa, card. Card details are typed on the provider's hosted page, never in our form (this corrects `CheckoutPage`). One calm page per payment state. |
| `/cod/confirm` | `CodConfirmPage` | Confirm or cancel a COD order from the email link; confirmed, cancelled, already handled, link not usable. |
| `/track-order`, `/track-parcel` | `TrackOrderPage` | Guest tracking by order number + mobile, or by waybill. |
| `/account/verify-email`, `/newsletter/subscribed`, `/newsletter/unsubscribed`, `/notify-me/requested`, `/account/preferences` | `AccountResultPages` | One pattern (`rp-state`): icon + words, `<h1>`, one sentence, one way forward. |

All of these are `noindex` and never cached.

## Bag and checkout (later)

The bag is the `CartDrawer`; the full cart is `CartPage` (`CartEmpty` when empty). Checkout is one page, guest by default: `CheckoutPage` (mobile number, address, delivery, payment: Cash on delivery, Card, review) then `OrderConfirmation`. **Open question:** does the bag icon open the drawer only, or also link to the cart page? The cart, checkout and accounts are not yet specified (cart is Sprint 11; FR-39 vs SEC-02 is undecided), so these are design proposals, not approved scope.

## Discounts

`Offers` defines the whole treatment: brick `−NN%` badge, bold sale price with the old price struck, "Save Rs. X", bag savings rows, free-delivery progress, sale banner, promo-code states. One `--sale` colour (proposed, aliases `danger-text`); marigold stays for the one main action. All figures are server-calculated (SEC-09), never colour alone, no fake countdowns.

## Other pages

`SearchPage`, `NotFoundPage` (404 and 410), `WishlistPage`, `CollectionsPage`, `AuthScreens` (sign in, sign up, forgot and reset password), `AccountPages`, `ReturnRequest`, `ContentPage` (delivery, exchanges, size guide, legal; content comes from settings), `ContactPage`, `StoryPage`, `CookieBanner`. Facts such as fees, windows and contact details are placeholders until the business supplies them.

## Admin (`src/web/projects/admin`)

Navigation (sidebar, same routes as today): Setup (Reference data, Styles, Catalog), Sourcing (Vendors, Purchase orders), Making (Production, Receiving and QC), Fulfilment (Labelling, Warehouse with the stock-alert badge). Screen types, all in `AdminShell`, `AdminList`, `AdminProductEditor`, `AdminDetail`, `AdminQuality`:

- **List** (products, vendors, purchase orders, batches, print jobs, stock): header, intro, toolbar, table, pager.
- **Editor** (product, vendor, PO draft): tabs, fieldsets, side checklist, one primary Save.
- **Detail** (purchase order, production run, count sheet): facts, line grid, status timeline, status-driven actions.
- **Quality and warehouse**: KPI tiles, status flags, blocking error banners.
