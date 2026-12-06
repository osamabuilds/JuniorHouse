# Low-stock threshold setting (design v10.5)

Jira: SCRUM-TBD. Status: approved by the owner's standing instruction (2026-12-05: "add a low-stock threshold setting ... with its own spec"). Builds on: `storefront-settings`, `published-catalog`.

## Problem & intent
The v10.5 design shows a marigold dot on a size chip and an "Only N left" line when stock is low. Today the cut-off is `Storefront:LowStockThreshold` in server configuration (default 5), so the owner cannot change it. Make it a setting, edited on the admin Settings screen and published with the other settings.

This only changes how stock is **worded**. A low-stock size is still purchasable, no stock count changes, and no order, price or payment is touched (`Availability.IsPurchasable` is true for both in-stock and low-stock).

## Behaviour
| ID | Given / When / Then | Source |
|---|---|---|
| LST-S1 | The Settings screen has a "Low-stock threshold" field (whole number of units, 0 to 100). Empty means "use the shop default" (the configured value, 5 unless the server says otherwise). | owner answer 2026-12-05 |
| LST-S2 | Saving a value that is not a whole number from 0 to 100 is refused with the field named and what to enter; nothing is saved. | ST-4 |
| LST-S3 | The value is part of the draft and goes live only on Publish, like every other setting (ST-3). | storefront-settings |
| LST-S4 | After a publish, product pages, listings, search and recommendations classify a size as low stock when its available units are at or below the published value. With 0, no size is low stock. | published-catalog |
| LST-S5 | With nothing published, or a published document without the value, the configured default is used, so a shop that never sets it behaves as before. | (new) |
| LST-S6 | The published settings document carries the value as `stock.lowThreshold` (a number) only when one is set. | ST-13 |
| LST-S7 | A change reaches the running API without a restart (the publish refreshes it); a restart reloads it from the published document. | (new) |

## Not decided here (Owner to confirm)
1. Other API instances learn of a new value when they next load the published document (its 60-second cache), not at the same instant. With one API host this is immediate.
2. The stored per-product flags are not recomputed on a change: low stock never changes whether a product is listable or purchasable, so nothing stored depends on the value.
