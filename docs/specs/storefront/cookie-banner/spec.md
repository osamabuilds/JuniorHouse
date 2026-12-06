# Cookie banner

Jira: SCRUM-TBD. Status: approved by the owner (2026-12-06: "if we are using cookie then we must have cookie banner implementation"). Design: `docs/design-system/components/CookieBanner`. Builds on: `site-chrome`.

## Problem & intent
The shop sets cookies, so a visitor must be told and given a choice. Until now the banner was designed but not built, on the reasoning that every cookie is essential. The owner wants it built. Essential cookies keep working without consent; nothing optional loads before a choice.

## Cookies the shop sets today
| Name | Purpose | Kind |
|---|---|---|
| `romp-guest` | keeps a guest's bag | essential |
| `rc-access`, `rc-refresh` (`__Secure-` prefix over HTTPS) | keep a customer signed in | essential |
| `romp-consent` | remembers this choice | essential |
No analytics, advertising or other optional cookie is set or loaded today. The saved wishlist of a signed-out visitor lives in the browser's storage on the visitor's own request, not in a cookie.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| CKB-1 | A first visit (no `romp-consent` cookie) shows a banner, a labelled region (not a dialog) at the bottom of the page: "We use cookies", one sentence, a link to the privacy page, and the buttons **Manage**, **Reject optional** and **Accept all**. The three buttons are the same size; only Accept all is marigold. | CookieBanner |
| CKB-2 | **Accept all** stores `all`, **Reject optional** stores `essential`; the banner goes and focus moves to the main content. | CookieBanner |
| CKB-3 | **Manage** opens, in the banner, the list of essential cookies (always on) and one switch for optional cookies (off until chosen), with **Save choices**. | (new) |
| CKB-4 | The choice is kept in the `romp-consent` cookie (`v1.all` or `v1.essential`) for 12 months, path `/`, `SameSite=Lax`, `Secure` over HTTPS. A value that is not recognised counts as no choice. | (new) |
| CKB-5 | A "Cookie settings" button in the footer reopens the banner with Manage open, so the choice can be changed at any time. | CookieBanner |
| CKB-6 | Optional scripts ask `optionalAllowed()`; it is true only after Accept all or a saved optional switch, and nothing optional loads before a choice. (No optional script exists today.) | CookieBanner |
| CKB-7 | The banner is not in the server HTML (it depends on the visitor's cookie), never traps focus, every control is a native button or checkbox with a label, and it passes axe at 390, 768 and 1280 px. | NFR-19 |
| CKB-8 | Reject optional is as easy to reach as Accept all (one press, same row). | consent rules |

## Not decided here (Owner to confirm)
1. **Wording.** The sentence and the Manage text are the card's placeholders; whether the shop needs a banner and its exact text are a legal decision for the owner.
2. **Lifetime.** 12 months before the visitor is asked again is a constant, not a setting.
3. **Cookie policy page.** "Read more" links to the Privacy page; a separate cookie policy is the owner's call.
4. **Optional categories.** One switch for all optional cookies; split it when a real analytics or marketing tool is added.
