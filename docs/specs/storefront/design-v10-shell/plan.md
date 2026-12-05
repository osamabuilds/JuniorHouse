# SCRUM-TBD: Technical plan (design v10.5 step 2)

- **Spec:** [spec.md](spec.md) · **Module:** Storefront (web, CSS and one template attribute). No API, data, events or endpoints.
- **Frontend:** replace the CR-1 CSS overrides with the handoff `1fr auto 1fr` grid; add the handoff rules for the Sale colour, no-wrap nav, the 64 to 84rem search icon and the top trust strip; add `is-sale` to the nav link. SSR and SEO unchanged (same markup order, one `<nav aria-label="Primary">`).
- **Risks:** footer card conflicts with CR-3 (not built, in spec). Alternative considered: moving the wordmark in the template, rejected because the template order already suits the grid.

## Security & coupling review
| Area | How this feature meets it |
|---|---|
| Authorization, validation, output encoding, outbound calls, limits, concurrency, idempotency, audit, data protection, secrets, error responses | n/a: styling only, no endpoint or data |
| New dependencies | None |
| Coupling | Storefront web only; no cross-module use |
| Abuse cases | (1) A menu label with markup: Angular escapes it, unchanged. (2) A very long label: `white-space: nowrap` could overflow, covered by the 64 to 84rem rule and checked at 1280 in the visual check. (3) A menu with a seventh item: layout is designed for six; the settings editor limit is unchanged. |
