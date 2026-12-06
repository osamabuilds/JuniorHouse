# Design v10.5: Account and the rest (step 7)

Jira: SCRUM-TBD. Status: approved by the owner's standing instruction (2026-12-05). Compared with the cards `AuthScreens`, `AccountResultPages`, `TrackOrderPage`, `WishlistPage`, `ContentPage`, `NotFoundPage` and with `Copy.md`. Builds on: `customer-sign-in`, `order-lookup`, `wishlist`, `newsletter`, `notify-me`, `site-chrome`.

## What already matched
Sign-in, create account, forgot and reset password and verify email (slim header, split photo, marigold single action, show/hide password, labelled fields, `autocomplete`, errors that never say which field was wrong); the wishlist (breadcrumb, count, signed-out notice, card grid, notify-me for sold-out); content pages (breadcrumb, "Help" eyebrow, side menu, prose, fact rows, tables); the 404 and 410 layout and their real status codes.

## Changes
| ID | Given / When / Then | Source |
|---|---|---|
| B-1 | The newsletter and notify-me result pages use the `rp-state` pattern: a tinted icon tile, the one `<h1>`, one sentence and one way forward. | AccountResultPages |
| B-2 | A success is announced politely (`role="status"`); an invalid or failed result is an alert. | AccountResultPages |
| B-3 | The 404 has a search field (a plain GET form to `/search`, labelled) and its home button is the single marigold action. No other not-found kind has the search. | NotFoundPage |
| B-4 | A removed product reads "Here are a few pieces you might like instead." | Copy.md |
| B-5 | Sign-in offers "New here? Create an account" as a link under the heading; the second button at the bottom is gone. | AuthScreens |
| B-6 | Create account offers "Already have one? Sign in" the same way. | AuthScreens |
| B-7 | Track your order and Track your parcel show a Home / page breadcrumb (and the same crumbs in the structured data); the form is one 28rem column whose fields never touch the next label or the button. | TrackOrderPage |
| B-8 | The auth photograph runs to the bottom of the window and its line reads "Western wear for children, made with care in Pakistan." | AuthScreens |
| B-9 | The wishlist's empty state reads "Nothing saved yet. Tap the heart on any piece to keep it here." with the New in link; the signed-out notice has the heart icon. | Copy.md, WishlistPage |

## Not built (Owner to confirm)
1. **Account overview, Orders list, Order detail with timeline, Child profiles.** No customer-facing orders or child-profile API exists; building them is a new feature that touches orders and customer data (SEC-05, NFR-27, NFR-29). Child profiles are parked by the owner.
2. **Return or exchange request** (`ReturnRequest`). No customer return endpoint exists; it changes orders, stock and refunds.
3. **Contact form** (`ContactPage`). Storing a customer's message needs a new table, spam protection and a retention rule (SEC-25). The contact facts still show on the content pages from settings.
4. **Cookie banner** (`CookieBanner`). The card says whether a banner is needed is a legal decision, and nothing optional is loaded today.
5. **Our story** is a content page. Its words are the owner's: the card's sentences are layout placeholders and a founder story is "[to be supplied]".
6. **Account menu items** other than Addresses and Email preferences (Overview, Orders, Child profiles) wait on item 1.
7. **The 404 link row** shows the top-level menu from Storefront settings (Winter, Summer, Girls, Boys, New in, Sale), not the card's four.
8. **The Help menu order** is the settings order, not the card's fixed order.
9. **The 410 "Similar pieces" row** is not built (it needs the recommendations API for a removed product).
10. **Unsubscribed icon.** The card draws a lock; the icon set has none, so the neutral tile shows a check.
