# Tasks: low-stock threshold setting

- [x] 1. `SettingKey.LowStockThreshold`, validator rule, lookup seed migration. Test: validator tests LST-S2.
- [x] 2. `SiteDocumentBuilder` writes `stock.lowThreshold`. Test: builder test LST-S6.
- [x] 3. `PublishedLowStock` holder; `ReadModelSettings` and `ListingSettings` use it; load at start-up, refresh on publish. Test: holder tests LST-S4, S5, S7.
- [x] 4. Admin Settings form field. Test: component spec LST-S1, S2.
- [x] 5. Docs: spec index rows, implementation report. Verify: storefront journey for a size at the threshold.
