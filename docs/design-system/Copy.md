# Storefront copy deck

The words on every storefront page: the `<title>` and meta description (SEO-04), the `<h1>`, the lead line under it, and the small words that guide a shopper (buttons, empty states, errors). It replaces the thin placeholders in the route data today ("How delivery works.", "Secure checkout.") with descriptions written for parents searching for western kidswear in Pakistan.

These are **proposals for the owner to approve**. When approved, they go into the route data and page settings in the same PR as any spec change. Figures in braces (`{n}`, `{q}`) are filled in by the server.

> **Full page and listing copy (v10.6):** see [`docs/content/`](../content/README.md). Where a title or description there differs from the table above, `docs/content/` is newer and wins.

## Rules

- **Title:** `<what the page is> | Romp Kids`, at most **60** characters, unique per page. Lead with the words a parent types ("girls' dresses", "winter clothes for kids"), then the age range where it fits.
- **Meta description:** at most **155** characters. Say what is on the page, the age or size range, and one reason to buy here (cash on delivery across Pakistan, 7-day exchange). One description per page; no keyword lists.
- **`<h1>`:** short and plain; the same idea as the title without the brand. Exactly one per page.
- **Lead line:** one sentence under the `<h1>` that helps the shopper choose; never repeat the title.
- **Western range words** from `Pages.md`: T-shirts, Sweaters, Jackets, Trousers, Shorts, Dresses; Winter, Summer; Girls, Boys; sizes 1Y to 8Y.
- **Robots:** cart, checkout, account, order and search result pages are `noindex` (search keeps `follow`); everything a shopper might search for is indexable, with a canonical tag (SEO-05, SEO-06).
- **Numbers are true:** prices, counts and delivery times come from the server; placeholders like `[2–4] working days` stay in brackets until the delivery settings are filled in.

## Every page

The number in small type is the character count.

| Page | URL | `<title>` (≤ 60) | Meta description (≤ 155) | `<h1>` | Lead line | Robots |
|---|---|---|---|---|---|---|
| Home | `/` | Romp Kids \| Western wear for children in Pakistan <sub>(49)</sub> | Western clothes for kids aged 1 to 8: T-shirts, sweaters, jackets, jeans, shorts and dresses. Cash on delivery across Pakistan, easy 7-day exchange. <sub>(148)</sub> | Dressed for the day | Winter 2026 · Ages 1 to 8 | index |
| Girls | `/girls` | Girls' clothes, ages 1 to 8 \| Romp Kids <sub>(39)</sub> | Shop girls' western wear for ages 1 to 8: dresses, T-shirts, sweaters, jackets, jeans and shorts. Cash on delivery across Pakistan. <sub>(131)</sub> | Girls | Dresses, T-shirts, jeans and jackets for ages 1 to 8. | index |
| Boys | `/boys` | Boys' clothes, ages 1 to 8 \| Romp Kids <sub>(38)</sub> | Shop boys' western wear for ages 1 to 8: T-shirts, sweaters, jackets, trousers and shorts. Cash on delivery across Pakistan. <sub>(124)</sub> | Boys | T-shirts, sweaters, jackets and trousers for ages 1 to 8. | index |
| Category | `/girls/dresses` | Girls' dresses, ages 1 to 8 \| Romp Kids <sub>(39)</sub> | Shop {n} girls' dresses at Romp Kids in sizes 1Y to 8Y. Cash on delivery across Pakistan, and a 7-day exchange if the size is wrong. <sub>(132)</sub> | Girls' dresses | {n} pieces in sizes 1Y to 8Y. | index |
| Winter | `/collections/winter` | Winter clothes for kids, ages 1 to 8 \| Romp Kids <sub>(48)</sub> | Warm western wear for children: puffer jackets, sweaters, jeans and trousers in sizes 1Y to 8Y. Cash on delivery across Pakistan. <sub>(129)</sub> | Winter | Warm layers for cold mornings and playground days. | index |
| Summer | `/collections/summer` | Summer clothes for kids, ages 1 to 8 \| Romp Kids <sub>(48)</sub> | Light cotton T-shirts, shorts and dresses for hot days, in sizes 1Y to 8Y. Cash on delivery across Pakistan and a 7-day exchange. <sub>(129)</sub> | Summer | Light cotton for long, hot days. | index |
| New in | `/new-in` | New in: kids western wear \| Romp Kids <sub>(37)</sub> | The newest T-shirts, sweaters, jackets, jeans and dresses for ages 1 to 8, added every week. Cash on delivery across Pakistan. <sub>(126)</sub> | New in | The latest pieces, newest first. | index |
| Sale | `/sale` | Kids clothes on sale \| Romp Kids <sub>(32)</sub> | Western wear for ages 1 to 8 at reduced prices while sizes last. Cash on delivery across Pakistan and a 7-day exchange. <sub>(119)</sub> | Sale | Reduced while sizes last. Prices shown already include the discount. | index |
| Collections | `/collections` | Collections: Winter, Summer and more \| Romp Kids <sub>(48)</sub> | Browse Romp Kids collections by season and edit, each with the pieces in it. Western wear for ages 1 to 8, delivered across Pakistan. <sub>(133)</sub> | Collections | Western wear by season, plus edits of pieces that belong together. | index |
| Product | `/girls/dresses/tiered-cotton-dress` | Tiered cotton dress for girls, Oat \| Romp Kids <sub>(46)</sub> | Tiered cotton dress in soft combed cotton, sizes 1Y to 8Y. Rs. 3,490. Cash on delivery across Pakistan, exchange within 7 days. <sub>(127)</sub> | Tiered cotton dress | (no lead: the buy panel follows) | index |
| Search | `/search?q=` | Search results for “{q}” \| Romp Kids <sub>(36)</sub> | Results for “{q}” at Romp Kids: western wear for ages 1 to 8. <sub>(61)</sub> | Results for “{q}” | {n} pieces | noindex, follow |
| Size guide | `/size-guide` | Kids size guide, 1Y to 8Y \| Romp Kids <sub>(37)</sub> | How to measure your child and choose the right size, with height and chest measurements for every size from 1Y to 8Y. <sub>(117)</sub> | Size guide | Measure once, choose with confidence. Between sizes? Go up one. | index |
| Delivery | `/delivery` | Delivery across Pakistan \| Romp Kids <sub>(36)</sub> | Where we deliver, how long it takes and what it costs, with free delivery over Rs. 8,000 and cash on delivery to every city we serve. <sub>(133)</sub> | Delivery | Where we deliver, how long it takes and what it costs. | index |
| Exchanges | `/exchanges` | Easy exchanges within 7 days \| Romp Kids <sub>(40)</sub> | Wrong size? Exchange it within 7 days. How to ask, what we accept and how quickly the new size reaches you. <sub>(107)</sub> | Exchanges | Children grow quickly and sizes can surprise. Here is how exchanges work. | index |
| Our story | `/our-story` | Our story \| Romp Kids <sub>(21)</sub> | Why we make western wear for children in Pakistan, and how we think about comfort, quality and fit. <sub>(99)</sub> | Our story | — | index |
| Made in Pakistan | `/made-in-pakistan` | Made in Pakistan \| Romp Kids <sub>(28)</sub> | How our children's clothes are made in Pakistan, the people who make them and the safety checks every batch passes. <sub>(115)</sub> | Made in Pakistan | — | index |
| Contact | `/contact` | Contact us \| Romp Kids <sub>(22)</sub> | Talk to us about an order, a size or anything else, on WhatsApp or by email. We reply during working hours. <sub>(107)</sub> | Contact us | The quickest way is WhatsApp. | index |
| Track order | `/track-order` | Track your order \| Romp Kids <sub>(28)</sub> | Check where your Romp Kids order is with your order number and mobile number. <sub>(77)</sub> | Track your order | Enter your order number and the mobile number you ordered with. | index |
| Bag | `/cart` | Your bag \| Romp Kids <sub>(20)</sub> | The items in your bag. <sub>(22)</sub> | Your bag | {n} items | noindex |
| Checkout | `/checkout` | Checkout \| Romp Kids <sub>(20)</sub> | Secure checkout. <sub>(16)</sub> | Checkout | — | noindex |
| Order placed | `/order-placed/{no}` | Order placed \| Romp Kids <sub>(24)</sub> | Your order has been placed. <sub>(27)</sub> | Thank you, your order is placed | Cash on delivery: confirm it now and it goes straight to packing. | noindex |
| Confirm COD | `/cod/confirm` | Confirm your order \| Romp Kids <sub>(30)</sub> | Confirm your cash on delivery order. <sub>(36)</sub> | Confirm your order | One tap and we start packing. | noindex |
| Sign in | `/account/sign-in` | Sign in \| Romp Kids <sub>(19)</sub> | Sign in to your Romp Kids account. <sub>(34)</sub> | Sign in | — | noindex |
| Not found | `(404)` | Page not found \| Romp Kids <sub>(26)</sub> | This page is not available. <sub>(27)</sub> | We could not find that page | It may have moved, or the address may be mistyped. | noindex |
| Removed product | `(410)` | No longer available \| Romp Kids <sub>(31)</sub> | This piece has left the collection. <sub>(35)</sub> | This piece has left the collection | Here are a few pieces you might like instead. | noindex |


## Small words (microcopy)

| Where | Text |
|---|---|
| Add to bag, no size chosen | **Choose a size first.** (The sizes scroll into view.) |
| Add to bag, done | **Added to your bag.** View bag · Keep shopping |
| Size sold out | **7Y is sold out.** Notify me when it is back |
| Notify me, done | **We will email you once when 7Y is back.** |
| Only a few left | **Only a few left in 5Y.** |
| Promo code, not valid | **This code is not valid.** Check the spelling, or it may have ended. |
| Promo code, applied | **SAMPLE10 applied: you save Rs. 1,246.** |
| Free delivery, not yet | **Add Rs. 1,540 more for free delivery.** |
| Free delivery, reached | **Free delivery unlocked.** |
| Checkout, mobile number help | We send order updates here. Pakistani mobile, for example 0300 1234567. |
| Checkout, mobile number error | **Enter a mobile number like 0300 1234567.** |
| Checkout, city error | **Choose your city from the list.** |
| Checkout, place order (COD) | **Place order · pay Rs. 11,214 on delivery** |
| Checkout, place order (online) | **Pay Rs. 11,214** |
| Order placed, COD | **Thank you, your order is placed.** Confirm it now and it goes straight to packing. [Confirm my order] |
| COD confirm, done | **Your order is confirmed.** We will message you when it is on its way. |
| COD confirm, already handled | **This order has already been confirmed or cancelled.** Nothing has changed. |
| Wishlist, empty | **Nothing saved yet.** Tap the heart on any piece to keep it here. |
| Bag, empty | **Your bag is empty.** New in · Girls · Boys |
| Search, no results | **No results for “{q}”.** Check the spelling, or try a broader word such as “jacket”. |
| Listing, filter gives nothing | **Nothing matches these filters.** Remove one to see more. [Clear filters] |
| Sign in, wrong details | **That email and password do not match.** Try again or set a new password. |
| Something went wrong | **Something went wrong on our side.** Please try again; your bag is safe. |
| Offline | **You seem to be offline.** We will try again when you are back. |

## Voice

Warm, plain and short, like a helpful shop assistant: "Choose a size first", not "Error: size required". Say what happened and what to do next. Use "you" and "we". No exclamation marks except in a genuine welcome. Prices always as **Rs. 3,490**.
