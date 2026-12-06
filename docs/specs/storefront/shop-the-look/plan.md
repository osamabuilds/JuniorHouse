# Plan: Shop the look

- **Domain:** `SettingKey.FeaturedProduct = 9`; validator pattern for LOOK-1; lookup row via migration `AddFeaturedProductSetting`.
- **Published document:** `SiteDocumentBuilder` writes `featured: { path }` when set.
- **Query:** `GetFeaturedLookQuery` (Application/Listings): reads the published settings through the 60 s document cache, finds the product by `Path` among `IsListable && IsAvailable`, and builds its tile with `ListingTiles.ByIdsAsync`. Two or three queries, no loop.
- **Endpoint:** `GET /api/storefront/featured-look` in the navigation endpoints (public, 60 s cache header). Authorization matrix row `GET,/api/storefront/featured-look,anonymous`; public route count in `StorefrontAdminSecurityTests` goes 16 to 17.
- **Web:** `ListingsApi.featuredLook()`, a `rp-look` block in the home hero, placed by the existing hero markup; admin Settings field.
- **Security & coupling:** no input from the visitor, no write, no other module read. Money is read from the read model only (SEC-09); the card links to the product page, where price and stock are decided as ever.
