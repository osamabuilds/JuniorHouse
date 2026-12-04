# Admin manual (Help Centre)

The manual explains the admin to the people who use it, in **English** and **Roman Urdu**. It is shown inside the admin (Help pages, and a **Help** button on every screen that opens the guide for that screen beside it), so help is where the work is. Designs: `AdminHelpStep`, `AdminHelpScenario`; the entry point is `AdminFlowMap` (each screen card opens its guide).

## Two kinds of page

| Kind | Answers | Template |
|---|---|---|
| **Step guide**, one per screen | How do I do this job? What does each button do? What if something goes wrong? | [`en/sell/confirm-a-cod-order.md`](en/sell/confirm-a-cod-order.md) |
| **Scenario**, one per real-life case | What happens, across screens and people, when this case occurs? | [`en/scenarios/customer-does-not-answer.md`](en/scenarios/customer-does-not-answer.md) |

Every page has a twin in the other language (`en/…` and `ur/…`, same path). Change both in the same pull request.

### Step guide sections (always in this order)
1. **Title**: the job, as a verb ("Confirm a cash on delivery order"), plus one paragraph on why it matters.
2. **At a glance**: who, where, comes from, goes to, how fast.
3. **Before you start**: anything that may already have happened.
4. **Steps**: numbered, one action each, using the exact button and filter names in **bold**.
5. **What each answer does**: a table from action to consequence.
6. **Timeline** (if time matters).
7. **If this happens**: real problems and what to do. Unknown answers are marked *Owner to decide*, never guessed.
8. **Do and don't**.
9. **Related**: scenarios, statuses, the next step in the flow.

### Scenario sections
1. **In one line**. 2. **The people**. 3. **Step by step** table: when, what happens, who, screen, status. 4. **Endings** (A, B…). 5. **What the customer sees**. 6. **Things to know**. 7. **Related**.

## Rules

- **Check against the code and the spec**, and say which (`checked-against:` in the header). When the app changes, the guide changes in the same PR.
- **Use the screen's words.** Button, filter and status names are copied exactly and set in bold, in English in both languages, so staff can match them on screen.
- **One action per step.** If a step has "and", it is probably two steps.
- **Plain words, short sentences.** Explain each term the first time (cash on delivery (COD)).
- **No personal data** in examples beyond made-up names (Sana, Bilal) and made-up numbers.
- **Settings, not promises.** Write "the first call is due 1 hour after the order (a setting)", not "always 1 hour".

## Roman Urdu style

- Everyday spoken Urdu in Latin letters, the way staff text each other: "Order kholein", "Agli call 2 ghante baad due hoti hai".
- Keep these in English: screen names (Orders, Pick queue), buttons (**Customer confirmed**), statuses (**Pending confirmation**), and common work words (order, call, stock, parcel, courier, size, email, WhatsApp).
- Polite imperative with *-ein* ("call karein", "note likhein").
- Spell consistently: *ghanta / ghante*, *zaroori*, *inkaar*, *wajah*, *qadam*. Add new spellings to the list below.

| English | Roman Urdu |
|---|---|
| step | qadam |
| reason | wajah |
| refusal | inkaar |
| situation | soorat-e-haal |
| what to do | kya karein |
| related | mutaliqa |
| ending (of a scenario) | anjaam |
| owner to decide | malik ka faisla baqi hai |

## What to write next

Daily work first: Pick an order · Pack an order · Book and track a shipment · Record a courier statement · Receive a returned parcel. Scenarios: The customer refuses at the door · The courier cannot deliver · The shelf is short when picking · Wrong item scanned at packing · The courier pays short · A QC carton fails · A new season, from purchase order to published product.
