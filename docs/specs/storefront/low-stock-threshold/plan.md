# Plan: low-stock threshold setting

- **Domain:** `SettingKey.LowStockThreshold = 8` (a `SettingItem`, value is digits). Validator rule in `SettingsValidator.ValidateItems`: empty, or an integer 0..100.
- **Schema:** no table change. One lookup row in `STFR.STNG_KEY_LKP` (`LOW_STOCK_THRESHOLD`) added by a data-only migration (lookups are seeded through migrations).
- **Published document:** `SiteDocumentBuilder` adds `stock: { lowThreshold }` when the item has a value.
- **Reading it:** `IPublishedLowStock` (Application, singleton holder in Infrastructure) keeps the current value. `ReadModelSettings.LowStockThreshold` and `ListingSettings.LowStockThreshold` return the held value, else `StorefrontOptions.LowStockThreshold`. It is loaded at start-up from the published settings query and refreshed by the existing `SettingsPublishedCacheInvalidator` after a publish.
- **Admin UI:** one number field on the existing Settings (contact) form, saved with `SaveContactSettingsCommand` like the other items.
- **Security & coupling:** no new endpoint; the save already needs the staff role (SEC-08). Nothing in another module is read. No money, stock, order or payment path changes.
- **Tests:** domain validator, document builder, holder fallback and refresh, admin form (unit); journey via the Settings screen.
