# Plan: category counts

- Query `GetCategoryCountsQuery(Gender, Page, PageSize)` in `Application/Navigation`, handler reads the menu tree (names, paths, order) and one grouped count over `PublishedProduct` (`IsListable && IsAvailable`, grouped by gender and category), then one `ListingTiles.ImagesAsync` for the newest product of each category.
- Endpoint in `Infrastructure/Navigation/NavigationEndpoints.cs`, parsing with the same allow-list style as the listings.
- Schema: none. Read model only. NFR/SEC: public read, no input echoed (SEC-05/08 not applicable), cached 60 s.
- Security & coupling review: reads the Storefront read model only; no cross-module table access.
