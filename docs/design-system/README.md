Romp is a premium **western wear** kidswear boutique for ages 1 to 8 (sizes 1Y to 8Y), made in Pakistan. The range is T-shirts, Sweaters, Jackets, Trousers, Shorts and Dresses, sold by season (Winter, Summer) and by Girls and Boys. The design is a **quiet gallery frame**: the interface never competes with the clothes. Product photography is the hero; fabric, fit and quality should be felt through the images. Quiet luxury: neither dull and flat, nor colourful. Build mobile-first: most visitors arrive on a phone.

This pass covers the storefront; the admin redesign is a proposal in `Admin.md` (see its open questions). Read `Implementation.md` before writing code.

## Content fundamentals

- Voice: calm, specific, understated. Short sentences, concrete nouns, no hype ("amazing", "must-have"). Say what the garment is made of and how it feels.
- Casing: sentence case in source; eyebrows, nav, buttons and tags are uppercase through their styles, so never type them in capitals. Italics are for one phrase in a headline ("Dressed for *the day*"), never body copy.
- No emoji, no exclamation marks. Prices read `Rs. 4,990`. Ages read `2–10Y` in tags and "2 to 10 years" in prose, with an en dash.
- Provenance is quiet pride: "Made in Pakistan", never a flag. Errors say what to do next.

## Visual foundations

**Colour.** Black and white, in layers: `surface` and `surface-raised` white, `surface-sunken` light grey (#F5F5F5) for bands, near-black `surface-dark` (#111111) for the dark moments (the editorial band; the footer is light, owner decision Q-CR-3). Text is `ink` (#111111) with `ink-muted` (#5F5F5F). **Marigold `action` (#D9A62E, `action-deep` #B07C1A, text on it `on-action`) is reserved for the one main call to action on a screen.** Discounts use the brick `sale` colour (#A8321F), never colour alone. `accent` and `accent-deep` are now neutral (#111111, #333333). No gradients except the photography scrim and placeholder light; product colour is shown only by the photo and round swatch dots. One theme only (no dark mode); dark sections use the `rp-dark` scope. (Updated 2026-11-05 to match `tokens.json` and the live storefront; see the 2026-10-24 black and white decision.)

**Type.** One typeface, **Manrope** (PR #44 redesign, supersedes Instrument Serif + DM Sans on the storefront). Headlines are weight 600, large and tight (-0.02em), fluid with `clamp()`: `display-xl` 52 to 112px, `display-lg` 40 to 72, `display-md` 30 to 48, `display-sm` 24 to 30, `display-xs` 20 (product names). Body, `eyebrow`, `nav`, `button` and `price` use the same family at regular and medium weights. **Colour:** black and white, plus marigold (`--action`) reserved for the one main call to action per screen. One `<h1>` per page.

**Shape and line.** Barely rounded: `radius-sm` is 2px; circles only for colour dots, the heart and the bag count. Structure is a 1px hairline (`line` for dividers, `line-strong` for controls, `ink` for ghost buttons). No shadows, except `shadow-float` under the mega-menu, drawers and quick view.

**Layout.** Tight grid so images dominate: 2 columns on phones with an 8px gap, 3 then 4 columns with a 16px gap; page margin 16 / 32 / 56px, max width 1600px. Sections are separated by tonal layers (off-white, sand, espresso) and 64px (phone) / 112px (desktop) of space. Every product image is **4:5** with one consistent crop.

**Imagery.** Full-bleed, soft natural light, warm and unretouched. Each product has at least a front and a second view (back or fabric close-up), plus macro fabric shots. Nothing is laid on top of an image except the hero text (on the scrim), a tiny `New` / `Low stock` tag and the heart. Until photography exists the generated placeholders (tonal grounds, flat garment silhouettes, CSS macro textures) hold the slots with identical aspect ratios.

**Motion.** 200 to 400ms ease-out: scroll fade-in, second-image crossfade, 3% tile zoom, drawer slides, route cross-fade. Nothing bounces. Reduced motion removes it all.

**States.** Hover changes colour, underline or the second image, never the layout. Focus is a 2px charcoal outline with 3px offset (cream inside dark sections). Selected is an ink fill. Disabled is transparent with `ink-muted` text and a reason nearby.

**Accessibility (WCAG 2.2 AA).** Text pairs 4.5:1, control borders 3:1; every target at least 44px (2.5.8); focus never hidden behind the sticky header or buy bar (2.4.11, use `scroll-padding`); swipe and pinch always have button and key equivalents (2.5.7); semantic landmarks, `aria-pressed`/`aria-current`/`aria-expanded`, focus trapped in dialogs, decorative shapes `aria-hidden`, `prefers-reduced-motion` respected.

## Iconography

Thin outline icons on a 24px grid, 1.25px stroke, round caps and joins, `currentColor` (search, heart, bag, menu, close, arrow, check, alert, truck, swap, chat, cash, pin). Drawn to match Lucide; use Lucide for anything new and flag it as a stand-in. The wordmark is lowercase "romp" in Instrument Serif with a clay full stop; a placeholder until a real logo exists.

## Pieces

`SiteHeader`, `MegaMenu`, `SearchOverlay`, `FilterBar`, `Hero`, `CategorySplit`, `ProductCard`, `Skeleton`, `ProductRail`, `GiftsStrip`, `EditorialBand`, `FabricBand`, `TrustLine`, `SiteFooter`, `Gallery`, `Lightbox`, `SizeSelector`, `CartDrawer`, `QuickView`, `ProductDetail`, plus `Button`, `Field` and `Motion`. Pages: `HomePage`, `HomeResponsive`, `ListingPage`, `ProductPage`, `PagesPhone`, `SearchPage`, `NotFoundPage`, `WishlistPage`, `CollectionsPage`, `CartPage`, `CartEmpty`, `CheckoutPage`, `OrderConfirmation`, `AuthScreens`, `AccountPages`, `ReturnRequest`, `ContentPage`, `ContactPage`, `StoryPage`, `CookieBanner`, `PaymentPages`, `CodConfirmPage`, `TrackOrderPage`, `AccountResultPages`. Admin screens (proposal; read `AdminGuide.md` first): `AdminFlowMap`, `AdminStatuses`, `AdminHelpStep`, `AdminHelpScenario` (Help Centre, English and Roman Urdu; content in `manual/`), `AdminShell`, `AdminDashboard`, `AdminList`, `AdminDetail`, `AdminOrder`, `AdminShipments`, `AdminCod`, `AdminReturns`, `AdminStock`, `AdminPurchaseOrderNew`, `AdminStaff`, `AdminSignIn`, `AdminPrintDocs`, `AdminProductEditor`, `AdminStation`, `AdminPackStation`, `AdminQuality`, `AdminStorefrontMenu`, `AdminSizeCharts`, `AdminFoundations`. Customer emails: `EmailOrders`, `EmailOrderChanges`, `EmailDelivery`, `EmailAccount` (HTML in `handoff/email/`). Words on every storefront page: `Copy.md`. Brand: `Logo` (files in `brand/`). Quick add and sizes on the picture: `QuickAdd`. Discounts: `Offers` (the one place the sale treatment is defined). Class names begin `rp-`; `components/bundle.css` is the single stylesheet. Drop-in SCSS for the repo is in `handoff/storefront/`.

## Admin (back office)

**Redesign proposed (v9), design only.** See [`Admin.md`](Admin.md): findings from the current app, the menu grouped by workflow, principles, accessibility, how to move the templates over, and the open questions (including that `CLAUDE.md` still lists the admin as out of scope). Cards: `AdminShell`, `AdminDashboard`, `AdminList`, `AdminDetail`, `AdminOrder`, `AdminShipments`, `AdminCod`, `AdminReturns`, `AdminStock`, `AdminPurchaseOrderNew`, `AdminStaff`, `AdminSignIn`, `AdminPrintDocs`, `AdminProductEditor`, `AdminStation`, `AdminQuality`, `AdminFoundations`. Class names begin `adm-`; drop-in SCSS in `handoff/admin/_adm.scss`. The earlier v8 skin (`.ad`, `handoff/admin/_admin.scss`) is superseded.
