# Design v10.5: Bag and checkout (step 6)

Jira: SCRUM-TBD. Status: approved by the owner's standing instruction (2026-12-05). Compared with the cards `CartPage`, `CartDrawer`, `CartEmpty`, `CheckoutPage`, `PaymentPages`, `CodConfirmPage`, `OrderConfirmation`. Builds on: `carts`, `checkout`, `payments`, `cod-confirm`, `order-placed`. **Payment, order and stock logic is untouched**: this step changes wording, markup and styles only.

## What already matched
Bag: breadcrumb, `display-lg` title with count, lines with stepper and Remove, promo field, estimated total, one marigold Checkout, an empty bag with one marigold "Start shopping" and a sign-in line. Checkout: one page, guest by default, numbered steps (Contact, Delivery address, Payment), option cards for the payment methods, one marigold Place order, server-recalculated summary with the note that the total is calculated again on placing. The payment states use the app's own words, as the card says.

## Changes
| ID | Given / When / Then | Source |
|---|---|---|
| C-1 | Checkout, Pay and Payment return show the slim header with the wordmark, "Secure checkout" and a "Back to bag" link; the title bar no longer carries its own Back to bag link. No other slim page changes. | CheckoutPage |
| C-2 | The bag ends its lines with a "Continue shopping" link to New in; the summary box has the card's ink border and raised surface, headed by an "Order summary" eyebrow (same eyebrow on checkout). | CartPage |
| C-3 | The Place order button names what happens next: "Place order · pay on delivery" for cash on delivery, "Place order · continue to payment" for JazzCash, Easypaisa and card. No amount is in the label (the total is the server's, calculated on placing). | PaymentPages |
| C-4 | When the bag has lines, a "You may also like" row of up to four cards sits below it, taken from the same recommendations the product page uses for the first piece in the bag (similar, then trending). A piece already in the bag is never offered, nor the same piece twice. When there is nothing to suggest, or the call fails, there is no row and no empty heading. (Owner decision 2026-12-06: build the bag recommendations.) | CartPage |
| C-5 | On a phone (under 64rem) a bar stays at the bottom of the bag with "Estimated total" and Checkout; it waits (disabled) when a line has a problem, like the summary box's button, which is hidden on a phone to leave one Checkout. | CartPage |
| C-6 | On a phone, checkout starts with a collapsed "Show order summary" bar with the total beside it; opened, it lists the pieces, any discount, delivery and the total. The summary box stays below the form (it carries Place order). From 64rem the bar is hidden. (Owner decision 2026-12-06: build the phone summary bar.) | CheckoutPage |

## Payment methods
The checkout lists exactly the methods the server returns (Cash on Delivery, Easypaisa, JazzCash, Card, all wired end to end through the payments module). The design card's inline card-number form is **not** built: card details are typed on the provider's hosted page (the card's own correction).

## Not built (Owner to confirm)
1. **Savings rows and the "You are saving" line** (owner decision 2026-12-06: they touch money, wait for the owner's OK) (subtotal at full price, sale and promo savings, free-delivery bar). The cart and checkout summaries carry the discount-code amount only; showing sale savings needs the full price on each line from the server. Not guessed.
4. **Payment state pages as `rp-state` tiles** (owner decision 2026-12-06: they touch payments, wait for the owner's OK) (icon, `display-md`, marigold actions). Those pages carry conditional sentences and focus handling next to payment logic; restyling them is left until the owner wants it. Their words already match the card.
5. **Bag drawer** (`CartDrawer`): the shop opens the bag page from the bag icon; the drawer was not built or compared in this step.
6. **Delivery method card** is absent: the shop has one delivery option, priced by city.
7. **Order confirmation** is left-aligned and carries the COD confirm step; the card centres a check mark and the heading and shows item pictures and savings rows. Item pictures are the `order-line-images` feature (step 9); savings rows are item 1.
8. **COD confirm and payment pages** keep their layout (a calm message with one way forward); the `rp-state` look is item 4.

## As built
- C-1 to C-3 as above. `rp-header--slim` gets an `rp-header__secure` row; route data `secure: true` on three routes.
- The Place order label is the pure function `placeOrderLabel`; the button text wraps on a narrow screen (a longer label first widened the page at 390 px).
- Verified: storefront unit 877 pass; axe clean and no sideways scroll on the bag and checkout at 320, 390, 768 and 1280 px; a cash on delivery order placed through the UI on the secure stack (button read "Place order · pay on delivery", order placed, confirmation page clean in axe). The cart, checkout, payments and order-lookup journeys could not run: all 10 stop at "No product found on /new-in" because the local database has no product in the New in window.
