# SCRUM-TBD: Technical plan (design v10.5 step 4)

- **Spec:** [spec.md](spec.md) · **Module:** Storefront web only; the number comes from the existing brand setting. No API or data change.
- **Frontend:** standalone OnPush `rp-whatsapp-help` in the app shell, rendered server-side; CSS from the handoff.
- **Risks:** a fixed button could cover content or the buy bar; handled with the 72px rule and 52px/48px size. Alternative: inline in the footer only (rejected: the card says every page).

## Security & coupling review
| Area | How this feature meets it |
|---|---|
| Authorization, concurrency, idempotency, audit, errors | n/a: public link |
| Input validation | `whatsappLink` accepts 8 to 15 digits only; anything else renders nothing |
| Output encoding | The href is built from digits only |
| Outbound calls | A plain link to wa.me, opened with `noopener noreferrer` in a new tab; no script, no tracking |
| Resource limits | None |
| Data protection | No personal data is sent; the visitor chooses to message |
| Secrets | None; the number is public by design |
| New dependencies | None |
| Coupling | Reads the brand selector only |
| Abuse cases | (1) Malicious number in settings: rejected by the digit check. (2) Button hiding the Add to bag button on a phone: lifted above the buy bar. (3) Tab-napping: it is a plain link at the end of the DOM. |
