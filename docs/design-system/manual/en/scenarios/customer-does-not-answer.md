---
title: "Scenario: the customer does not answer"
stages: 4 · Sell → (5 · Send, or cancelled)
who: Customer, order desk, the system
language: en
twin: ../../ur/scenarios/customer-does-not-answer.md
checked-against: docs/specs/orders/cod-confirmation (COD-1, COD-2, COD-9, COD-12 to COD-17), CodPolicy defaults, Notifications OrderWording
---

# Scenario: the customer does not answer

**In one line:** a cash on delivery order is placed, nobody answers our two calls, and the order either gets confirmed by the customer later or cancels itself after 24 hours. Nobody has to remember to cancel it.

## The people

| Who | Part |
|---|---|
| **Sana** (customer, Karachi) | Places a COD order for 4 items, Rs. 11,214. Said yes to WhatsApp messages at checkout. |
| **Bilal** (order desk) | Makes the confirmation calls. |
| **The system** | Sends the email and WhatsApp message, schedules calls, and cancels the order when time runs out. |

## What happens, step by step

| When | What happens | Who | Screen | Order status |
|---|---|---|---|---|
| 11:42 | Sana places the order. She sees "Your order is pending confirmation" and a **Confirm my order** button; the same button is in her email. | Sana | Shop: order placed | Pending confirmation |
| 12:42 | One hour has passed with no confirmation. The first call is due, so the order shows in **Call due now**. Sana gets a WhatsApp message with **Confirm order** and **Cancel order** buttons. | System | Orders | Pending confirmation |
| 12:45 | Bilal calls. Nobody answers. He presses **No answer**. | Bilal | Order RM-10482 | Pending confirmation |
| 14:45 | The second call is due. Bilal calls again; no answer. He presses **No answer**. That was the last call: the order leaves the call list. | Bilal | Order RM-10482 | Pending confirmation |
| Until 14:45 next day | Sana can still confirm with the button in the email, on the page or on WhatsApp. | Sana | Email, page, WhatsApp | Pending confirmation |

### Ending A: Sana confirms later

| When | What happens | Status |
|---|---|---|
| Next day 10:05 | Sana taps **Confirm order** on WhatsApp. The order is confirmed once, and the history says "Confirmed on WhatsApp". | Confirmed |
| 10:05 | The order joins the **Pick queue**. Fulfilment carries on as normal. | Confirmed → Picking |

### Ending B: Sana never replies

| When | What happens | Status |
|---|---|---|
| Next day 14:45 | 24 hours after the last call, the system cancels the order with the reason **No answer**. | Cancelled |
| 14:45 | The 4 items go back on sale. Any discount code use is given back. | Cancelled |
| 14:45 | Sana gets an email: "Your order was cancelled because we could not reach you to confirm it." | Cancelled |

## What the customer sees

| Moment | Message |
|---|---|
| Order placed | Email "Please confirm your Romp order RM-10482" with **Confirm my order** |
| 1 hour later | WhatsApp: order summary with **Confirm order** / **Cancel order** |
| Ending A | Nothing extra until the parcel ships ("Your Romp order is on its way") |
| Ending B | Email "Your Romp order RM-10482 was cancelled" with the reason in plain words |

See the email designs in the design system (`EmailOrders`).

## Things to know

- Nobody has to cancel by hand. The system does it, records it, and tells the customer.
- A no-answer cancellation is not a refusal. Only **Customer refused** counts against a mobile number.
- If WhatsApp is down, nothing breaks: the email button and the calls work as usual.
- A confirm button pressed after the order was cancelled shows a polite "already handled" page and changes nothing.
- The times (1 hour, 2 hours, 2 calls, 24 hours) are settings and can change.

## Related

- Step guide: [Confirm a cash on delivery order](../sell/confirm-a-cod-order.md)
- Other scenarios: The customer refuses at the door · The courier cannot deliver · The shelf is short when picking
