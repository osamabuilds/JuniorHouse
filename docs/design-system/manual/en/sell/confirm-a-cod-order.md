---
title: Confirm a cash on delivery order
stage: 4 · Sell
screen: Orders → one order (/orders)
who: Order desk
language: en
twin: ../../ur/sell/confirm-a-cod-order.md
checked-against: docs/specs/orders/cod-confirmation (COD-1 to COD-19), CodPolicy defaults
---

# Confirm a cash on delivery order

Every cash on delivery (COD) order must be confirmed with the customer before anything is picked. This stops parcels going out to people who never meant to order, which costs us two courier fees and a returned parcel.

## At a glance

| | |
|---|---|
| **Who** | Order desk |
| **Where** | Sell → Orders. Use the **Call due now** filter. |
| **Comes from** | A customer places a COD order on the shop. It arrives as **Pending confirmation**. |
| **Goes to** | When confirmed, the order joins the **Pick queue** by itself. |
| **How fast** | The first call is due **1 hour** after the order is placed. |

## Before you call

The customer may already have confirmed without you:

- on the order page or in the email, with the **Confirm my order** button;
- on WhatsApp, with the **Confirm order** reply button (sent 1 hour after the order, only to customers who said yes to WhatsApp).

If they did, the order is already **Confirmed** and leaves the call list. You never need to call a confirmed order.

## Steps

1. Open **Sell → Orders** and choose the **Call due now** filter. Orders are listed with the oldest due call first.
2. Open the order. The **Confirm with the customer** card shows the mobile number, how many calls were made and when the next one is due.
3. Look for flags under the customer's name:
   - **First order, high value**: call this one first.
   - **Refused before**: this mobile number has refused orders in the past. Still call; we never block a customer.
4. Call the number. Say who you are, read back the items, the sizes, the delivery city and the amount to pay in cash.
5. Record what happened with one button:
   - **Customer confirmed**: the customer wants the order.
   - **No answer**: nobody picked up, the phone was off, or the line was busy.
   - **Customer refused**: the customer says they do not want it.
6. Add a short note if something matters for the next person ("asked to call after 6 pm").

## What each answer does

| You record, or the customer does | What happens next |
|---|---|
| **Customer confirmed** | The order becomes **Confirmed** and goes to the pick queue. |
| **No answer** (1st time) | The next call is due **2 hours** later. The order stays in the list. |
| **No answer** (2nd time) | No more calls. The customer has **24 hours** to confirm on the page, the email or WhatsApp. If they do not, the order cancels itself, the stock goes back on sale and the customer gets an email. |
| **Customer refused** | The order is **Cancelled**, the stock goes back, and the refusal is counted against that mobile number. |
| Customer taps **Confirm** on WhatsApp, the page or the email | The order is **Confirmed**. No call needed. |
| Customer taps **Cancel** on WhatsApp | The order is **Cancelled**. This is *not* counted as a refusal. |

The times above are the current settings and can be changed by an administrator.

## The timeline

```
11:42  Order placed ............ Pending confirmation, email with "Confirm my order"
12:42  First call due .......... WhatsApp message sent (if the customer opted in)
12:45  Call 1: no answer ....... next call due 14:45
14:45  Call 2: no answer ....... no more calls; 24 hours for the customer to confirm
14:45 next day ................. no reply: the order cancels itself (reason: No answer)
```

## If this happens

| Situation | What to do |
|---|---|
| The number is wrong or not in service | Record **No answer** and write "number not in service" in the note. The 24-hour rule then applies. |
| The customer wants a different size or address | *Owner to decide.* The admin cannot change an order's items or address yet. Until then, do not record a refusal: use **Cancel order…** with the reason **Customer**, and ask them to place a new order with the right size or address. |
| The customer asks us to deliver later | *Owner to decide.* Note the date in the order note and record **Customer confirmed**. |
| The customer says they already confirmed | Refresh the page. If it says **Confirmed**, thank them; nothing else to do. |
| The customer is rude or asks to stop calling | Record **Customer refused** only if they say they do not want the order. Otherwise record **No answer** and note it. |

## Do and don't

- **Do** read the amount to pay in cash out loud. Most refusals at the door are about money.
- **Do** write notes in plain words; the next caller reads them.
- **Don't** confirm an order you could not speak about with the customer.
- **Don't** record **Customer refused** for a missed call. Refusals count against the customer's number.
- **Don't** share the customer's address or number outside the order page.

## Related

- Scenario: [The customer does not answer](../scenarios/customer-does-not-answer.md)
- Status guide: Order statuses (Pending confirmation, Confirmed, Cancelled)
- Next step in the flow: Pick an order (Fulfil)
