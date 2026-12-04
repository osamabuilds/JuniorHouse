# Customer emails (handoff)

Ten production-ready email templates, one per message the shop sends today (Notifications `PlainMessageRenderer`, `OrderWording`; Customers `EmailCustomerMailer`, `EmailRestockMailer`). Previews: `EmailOrders`, `EmailOrderChanges`, `EmailDelivery`, `EmailAccount` in the design system. Copy here is a proposal: it keeps every fact the code states and makes it clearer.

| File | Sent when (code) | Subject | Preview text |
|---|---|---|---|
| `order-placed-cod.html` | `OrderConfirmation`, COD | Please confirm your Romp order {{order_no}} | Tap once to confirm. You pay in cash when it arrives. |
| `order-placed-paid.html` | `OrderConfirmation`, paid online | Your Romp order {{order_no}} | Payment received. We are preparing your parcel. |
| `confirm-reminder.html` | `CodConfirmationRequest` | Please confirm your Romp order {{order_no}} | Your order is waiting. One tap to confirm. |
| `order-cancelled.html` | `OrderCancelled` (+ reason from `OrderWording.Reason`) | Your Romp order {{order_no}} was cancelled | {{reason sentence}}. Nothing was charged. |
| `order-shipped.html` | `OrderShipped` | Your Romp order {{order_no}} is on its way | Delivery in about [2–4] working days. Keep Rs. {{cash}} ready. |
| `delivery-failed.html` | `DeliveryAttemptFailed` | We could not deliver your Romp order {{order_no}} | The courier will try again. Please keep your phone on. |
| `order-delayed.html` | `OrderDelayed` | Part of your Romp order {{order_no}} is delayed | One item is waiting for stock, so your parcel will ship a little later. |
| `verify-email.html` | Account: confirm email | Confirm your email address | One tap so we can reach you about your orders. |
| `reset-password.html` | Account: reset password | Set a new password | This link works once and expires in 60 minutes. |
| `back-in-stock.html` | Notify me: restock | {{product}} is back in stock | The size you asked about is back. Stock is limited. |

## Build rules

- **Layout:** one 600px column, tables for layout, every style inline (the only `<style>` block is the phone media query, which clients that drop it simply ignore). Tested shape: Gmail, Apple Mail, Outlook. Text stays readable with images off.
- **Brand:** the wordmark is live text ("romp" + marigold full stop) so it shows with images blocked; swap for the hosted logo image (`brand/`) with the same alt text if preferred.
- **Colour:** ink on white, sale red only for discounted prices, marigold only for the one main button. No dark-mode overrides (`color-scheme: light`).
- **Plain-text twin:** always send it (the code already does). It carries the same sentences and the full links.
- **Links:** `{{confirm_url}}`, `{{cancel_url}}`, `{{track_url}}`, `{{order_url}}`, `{{reorder_url}}`, `{{verify_url}}`, `{{reset_url}}`, `{{product_url}}`, `{{unsubscribe_url}}`. Confirm and cancel links are the signed, single-order links from COD-12; a used or late link shows the "already handled" page (COD-19).
- **Data in the samples** (Sana, RM-10482, amounts, items) is example content: the templates take the order's real lines, totals and address. Item thumbnails need an image URL per line (not in `OrderNotificationView` yet: owner/dev decision; the grey box is the fallback).
- **Never include** card data, passwords or a child's details (SEC-25). Addresses appear only in order emails to the person who placed the order.
- **Placeholders in brackets** (`[2–4] working days`, `[Courier name]`) come from the delivery settings and the shipment.
