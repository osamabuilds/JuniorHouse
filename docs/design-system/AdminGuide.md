# Admin guide: words, labels and flows

The admin is used all day by people who are not developers: the order desk, pickers and packers, the warehouse lead, the buyer, accounts. Every screen must answer four questions without training:

1. **Where am I?** Breadcrumb and a page title that names the thing ("Order RM-10482", not "Order detail").
2. **What is this page for?** One plain sentence under the title.
3. **What do I do next?** One primary (marigold) button, named with a verb and its object. When a step finishes, a *Next step* box (`adm-nextstep`) says what happened and links to the next screen.
4. **What does this status mean?** The word on the badge says it; a legend or the badge's `title` explains it in one line (`AdminStatuses`).

Start new staff on `AdminFlowMap`: six stages, every screen in its place, and what hands work from one stage to the next. Each screen card opens its **step guide**, and real cases are told end to end as **scenarios**, in English and Roman Urdu: see [`manual/`](manual/README.md) and the `AdminHelpStep` / `AdminHelpScenario` designs. Every screen has a **Help** button that opens its guide beside the work.

## Writing rules

| Rule | Do | Don't |
|---|---|---|
| Titles name the thing | Order RM-10482 · Returned parcel for order RM-10455 | Order detail · Case view |
| One sentence says what the page is for | "Cash couriers collect for delivered parcels, against what they have paid us." | "Manage COD remittances." |
| Buttons are verb + object | Record a courier statement · Complete the case · Record −1 | Submit · OK · Save |
| The primary button says what will happen | "Next: price and dates", "Print label and packing slip" | "Continue" |
| Danger is named and confirmed | "Cancel order…" opens a dialog: "Yes, cancel the order" / "No, keep it" | A red "Delete" with no dialog |
| Statuses are plain words, in order | Pending confirmation → Confirmed → Picked → Packed → Dispatched → Delivered | PNDC, CNFD, status codes, internal names |
| Numbers carry their unit and meaning | "Short by Rs. 500", "3 of 4 items in the box", "90 more than the plan" | "-500", "3/4", "+90" |
| Explain derived numbers once | "Available = on the shelf minus what is set aside" | Unexplained columns |
| Options explain their consequence | "Restock: back to sellable stock" | "Restock" alone |
| Errors say what happened and what to do | "Not in this order. Hooded puffer jacket · 5Y belongs to RM-10490. Put it in the returns tray." | "Invalid scan" |
| Empty states say why and what next | "No parcels to check. Statements that match fully need nothing." | "No data" |
| Same word for the same thing everywhere | Western range words from `Pages.md`; sizes 1Y–8Y; "cash on delivery" or "COD" (after first use) | Frock/dress, unit/piece/qty mixed on one screen |
| Write for people, never codes | "Primary courier", "Warehouse lead" | "PRIMARY", "ROLE_WH_LEAD" |
| Personal data is masked by default | Mobile shown on the order where it is needed; addresses only to roles allowed to see them | Full child or customer records in lists (SEC-25) |

Labels sit above fields; hints sit under them and say what the value is used for or what changes it ("If you change it, the old address redirects here (301)"). Required is the default; mark the rare optional field "(optional)". Never use placeholder text as a label.

## Patterns that carry the flow

| Pattern | Use it when | Card |
|---|---|---|
| Stepper (`adm-steps`) | A record moves through fixed stages (order, PO, return case, guided form) | `AdminOrder`, `AdminReturns`, `AdminPurchaseOrderNew` |
| One task card | The page exists for one job right now (confirm a COD order) | `AdminOrder` |
| Next step box (`adm-nextstep`) | Something just finished and work continues elsewhere | `AdminCod` |
| Choice with consequence (`adm-radio`) | Each option changes stock or money | `AdminReturns` |
| Legend (`adm-legend`) | A list shows many statuses | `AdminShipments` |
| "Needs attention" filter chip | Most rows are fine and a few need someone | `AdminShipments` |
| Station (chromeless, scanner first) | Hands are busy: pick, pack, putaway, label printing | `AdminStation`, `AdminPackStation` |
| Draft, then publish | Changes reach shoppers (products, storefront settings) | `AdminProductEditor`, `AdminStorefrontMenu` |
| Can / cannot list (`adm-yn`) | Explaining a role | `AdminStaff` |

## Every screen

Title, the one sentence under it, the primary action and the card it is built from. The sentences come from the current app and keep its tone; edit them here first, then in the template.

### Today
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Today | Your queue for the day: what needs you, by role, with counts. New staff see the flow map. | (opens the first item) | `AdminDashboard`, `AdminFlowMap` |

### Sell
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Orders | Every order, newest first. Cash on delivery orders waiting for a confirmation call are marked; "Call due now" shows the ones to ring next. | — | `AdminList` |
| Order RM-… | One order. For COD, confirm it with the customer before it can be picked; then follow it to delivery. | Customer confirmed | `AdminOrder` |
| Discount codes | Codes shoppers type in their bag. A code is never deleted: switch it off, and orders that used it keep their history. | Add a code | `AdminList` + side form |
| Delivery fees | What delivery costs. Each city can have its own fee; a city with none uses the default. Placed orders keep their fee. | Save fees | `AdminList` (inline edit) |
| Notify-me demand | Sizes customers asked to hear about when back in stock, most wanted first. Use it to decide what to reorder. Counts only; never email addresses. | — | `AdminList` |

### Fulfil
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Pick queue | Confirmed orders with stock set aside, oldest first. Open one to pick it. | Open next order | `AdminList` |
| Pick order RM-… | Scan each shelf and each item as you go. | Complete the pick | `AdminStation` |
| Pack queue | Picked orders, oldest first. Open one to scan every item again, choose packaging, weigh and print. | Open next order | `AdminList` |
| Pack order RM-… | Scan each item into the box; the label unlocks when everything is in. | Print label and packing slip | `AdminPackStation` |
| Pick exceptions | A picker found less on the shelf than the system says. The line waits for restock and the customer has been told. | Stock is back / Drop the line | `AdminList` |

### Ship
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Shipments | Every parcel handed to a courier, and where it is now. | — | `AdminShipments` |
| Booking queue | Parcels no courier would take yet. Keep them in the pending-booking area: never ship without a label. They retry by themselves. | Try again now / Enter a waybill | `AdminList` |
| Manifests | Parcels handed to each courier today. Count what the courier collects against the sheet. | Make today's manifests | `AdminList`, `AdminDetail` |
| COD reconciliation | Cash couriers collect for delivered parcels, against what they have paid us. Record each statement, then clear what did not match. | Record a courier statement | `AdminCod` |
| Returned parcels | A parcel that comes back is received, inspected item by item, and only then does stock or money move. | Open next case | `AdminList`, `AdminReturns` |

### Warehouse
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Putaway | Stock QC accepted cannot sell until it is on a shelf. Scan the tag, then the bin. | Put this away | `AdminStation` |
| Stock | What is on the shelves and in which bin. Quantities cannot be typed over; correct them with an adjustment. | New adjustment | `AdminStock` |
| Stock alerts | Variants at or below their threshold, and stock-outs. Alerts close by themselves when stock recovers. | — | `AdminList` |
| Bins | Shelf locations: zone, aisle and shelf, as printed on the shelf. A bin holding stock cannot be switched off. | Add a bin | `AdminList` |
| Adjustments | When shelf and books disagree, record why and by how much. Adjustments are never edited or removed. | New adjustment | `AdminList`, `AdminStock` |
| Cycle counts | Check a few bins at a time without seeing what the system expects; differences become adjustments. | Start a count | `AdminList`, `AdminStation` |

### Make
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Vendors | The factories and suppliers you buy from: contacts, what they make, how you pay them. | Add vendor | `AdminList` |
| Purchase orders | Your order to a vendor to make one style. After sending, record what the vendor says; change terms only by amendment. | New purchase order | `AdminList`, `AdminDetail`, `AdminPurchaseOrderNew` |
| Production | Once a vendor confirms a PO: sample, cutting, expected finish, deliveries. Open a run to record what the vendor tells you. | Record a milestone | `AdminList`, `AdminDetail` |
| Receiving & QC | Inspect goods against the tech pack and record the two child-safety checks. Only accepted units go on to labelling and putaway. | Record the outcome | `AdminQuality` |
| Labelling | Accepted stock waiting for tags. Each item already has its SKU and barcode; queue the tags and they print in the background. | Print tags | `AdminList`, `AdminStation` |

### Catalog
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Products | What shoppers see: a style with name, photos, prices, size chart, fabric and care. Draft until nothing is missing. | Create a product | `AdminList` |
| Product | Edit one product; the checklist says what is missing before it can be published. | Publish | `AdminProductEditor` |
| Styles | One design you make, such as a dress: its colours, sizes and how many you plan of each. POs are raised against a style. | Add style | `AdminList` |
| Size charts | Which size a parent should buy: measurements for 1Y–8Y, one chart per category and audience. | Save chart | `AdminSizeCharts` |
| Reference data | Lists other screens choose from (sizes, colours, cities, reasons). Retire a value instead of deleting it. | Add value | `AdminList` |

### Storefront
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Storefront settings · Menu | The shop's header menu: Winter, Summer, Girls, Boys, New in, Sale and what sits under each. Draft until you publish. | Publish | `AdminStorefrontMenu` |
| Storefront settings · Brand, announcement, footer, ages, pages, delivery and exchange | The words and links shoppers see everywhere. Pages quote these values, so enter them once. | Publish | `AdminStorefrontMenu` (tabs), `AdminProductEditor` (page editor) |
| Search | Words shoppers use that should find your products (frock → dress). | Add a synonym | `AdminList` + side form |

### Admin
| Screen | What it is for | Primary action | Card |
|---|---|---|---|
| Staff | People who can sign in. Give only the roles they need; deactivate them on the day they leave. | Add staff member | `AdminStaff` |
| Roles | What each role can and cannot do, in plain sentences. | Edit role | `AdminStaff` |
| Audit trail | Who changed what and when. Read only. | — | `AdminList` |
| Notification log | Every message sent to a customer by email and WhatsApp. If one failed, resend it. | Resend | `AdminList` |
| Security (user menu) | Your two-step sign-in and where you are signed in. | Sign out everywhere | `AdminShell` |

Status wording and meanings: `AdminStatuses`. They come from the lookup tables (`NAME`, `DSCR`), so a label is changed in one place.
