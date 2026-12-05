# SCRUM-TBD: Technical plan (design v10.5 step 5)

- **Spec:** [spec.md](spec.md) · **Module:** Storefront web only. No API, data or events.
- **Frontend:** template reorder and two new sections in `HomePageContainer`; ages come from the existing `selectAges` selector; links are server-rendered `<a href>` (SEO-01).
- **Risks:** removing the Gifts strip removes visible copy (links to /new-in only; placeholder). Alternative: keep it below the fabric band; rejected because the design order has none.

## Security & coupling review
| Area | How this feature meets it |
|---|---|
| Authorization, concurrency, idempotency, audit, errors, secrets, outbound calls | n/a: public static page |
| Input validation | Age codes come from settings and are passed as a query value through the router (encoded); the listing page re-validates `?age=` (existing) |
| Output encoding | Angular escapes all text |
| Resource limits | At most the configured ages (8) |
| Data protection | None |
| New dependencies | None |
| Coupling | Uses the site-settings selector only |
| Abuse cases | (1) Setting with a non-numeric age code: `years()` would show NaN; codes are lookup codes validated server-side. (2) 100 ages in settings: grid wraps. (3) Keyboard users and the sideways strip: focusable list. |
