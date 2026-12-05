# SCRUM-TBD: Technical plan (design v10.5 step 3)

- **Spec:** [spec.md](spec.md) · **Module:** Storefront web only. No API, data or events.
- **Frontend:** `ageRow` computed in the listing container, built from the existing `options.ages` and `toCanonicalQuery` (so URLs keep one canonical spelling, SEO-06); links are real `<a href>` and server-rendered. `scrollable` computed on the tile.
- **Risks:** age links change the URL, so canonical rules apply (same helper as the filter). Alternative: radios inside the filter bar (exists); the card wants a visible row.

## Security & coupling review
| Area | How this feature meets it |
|---|---|
| Authorization, outbound calls, concurrency, idempotency, audit, secrets, errors | n/a: public read-only listing UI |
| Input validation / output encoding | Age values come from the server's `options.ages` and go through `toCanonicalQuery`; Angular escapes labels |
| Resource limits | No new requests; one extra row of at most the configured ages |
| Data protection | No personal data |
| New dependencies | None |
| Coupling | Inside the storefront listings feature only |
| Abuse cases | (1) `?age=` junk value: `parseFilter` drops it and the page redirects to the clean spelling (existing behaviour). (2) Hundreds of ages: capped by server options. (3) Keyboard trap in the strip: it is a plain scroll container, Tab leaves it. |
