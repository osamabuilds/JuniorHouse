# Design v10.5: customer emails

Jira: SCRUM-TBD. Status: approved by the owner's standing instruction (2026-12-05). Design: `docs/design-system/handoff/email/` and the cards `EmailOrders`, `EmailOrderChanges`, `EmailDelivery`, `EmailAccount`. Builds on: `order-confirmation`, `delivery`, and the Customers account and restock mailers.

## What stays
Every sentence the code already states, the plain-text twin of every message, the WhatsApp templates (approved by the provider with fixed placeholders), links that point only at the public site address, and the rule that every value is HTML-encoded (CHN-9, OCF-7). Prices stay as the order's server-calculated figures; no price-drop or "you saved" row is added, because that is not in the order data (money wording waits for the owner).

## Changes
| ID | Given / When / Then | Source |
|---|---|---|
| EML-1 | Every HTML email is one 600px column on a light grey page, tables for layout, every style inline; the only `<style>` block is the phone media query. The wordmark is live text ("romp" with a marigold full stop), so it shows with images blocked. | handoff/email README |
| EML-2 | A hidden preview line (the pre-header) carries one useful sentence; the footer says why the message was sent. | handoff/email README |
| EML-3 | The order emails read: an eyebrow with the order number, a heading, the sentences, the items as a table (picture when the line has one, name, "Colour · Size · Qty n", line total) and the total. The cash on delivery request has one marigold **Confirm my order** button; shipped and delivery-failed notices have one **Track your parcel** button. Only the main action is marigold. | EmailOrders, EmailOrderChanges, EmailDelivery |
| EML-4 | The account emails (confirm your email, set a new password) and the back-in-stock email use the same shell, with the heading, the sentence, the one button and the small print; the restock email names the product, colour and size. | EmailAccount |
| EML-5 | A button or link appears only for an absolute http or https address; anything else is left out rather than sent broken. | (new) |
| EML-6 | An order template stored in the database may still be plain paragraphs: the renderer wraps its body in the shell and gives its bare tags the brand styles, so an edited template looks right. Seeded versions (confirmation v4, cancellation v3, COD request v3) carry the new content. | (new) |
| EML-7 | Order pictures follow `order-line-images` (OLI-1 to OLI-9). | order-line-images |

## Not built (Owner to confirm)
1. **Delivery address, courier name, delivery estimate and the order-progress strip** in the order emails: the notification view carries none of them today, and adding them changes what Orders shares with Notifications. Left out.
2. **A "cancel" link next to "confirm"** in the COD request: the confirm page already offers both buttons.
3. **Sale prices** (struck full price and red sale price) and "You are saved": see the savings rows decision in step 6.
4. **The footer line** ("Cash on delivery across Pakistan · Exchange within 7 days") is not added: those facts are settings and the email renderer has no settings reader yet.
5. **Hosted logo image:** the wordmark stays text.
