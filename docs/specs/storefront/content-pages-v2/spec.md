# Content pages v2: the approved storefront content

Jira: SCRUM-TBD. Status: approved by the owner (2026-12-06, "I approve this content as owner"; PR #94). Source: `docs/content/pages.json` (readable copy `docs/content/pages.md`). Extends: [storefront-settings](../storefront-settings/spec.md) (pages, blocks, facts, the ST-17 publish rule) and builds on `site-chrome` (ContentPage layout).

## Problem & intent
The launch pages were short drafts. The owner approved ten complete pages written for parents in Pakistan: Delivery, Exchanges, Size guide, Our story, Made in Pakistan, Contact, the new Questions and answers and Caring for kids clothes, and the Privacy and Terms drafts. They must reach the storefront and the admin drafts without overwriting anything the owner already edited.

## Rules that stay
- Every business fact (delivery cities, times and charges, the exchange window and conditions, WhatsApp, email, hours) is a **fact block**, never a typed number. A fact block shows nothing until its setting is filled.
- Publishing a page stays blocked by the existing **ST-17** rule while a quoted fact is empty. That rule is not changed.
- Privacy and terms are **drafts** and need a legal review before publishing.
- Nothing is published by this work: publishing is the owner's act in the admin.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| CPV-1 | The storefront's built-in launch set (`launch-pages.ts`) holds the ten pages exactly as in `pages.json`, and the settings page list and footer names them by their approved titles. The API's seed produces the same content (the contract spec compares the two, status apart). | pages.json |
| CPV-2 | Every page meets the rules the admin enforces: a description of 155 characters or fewer, at most 60 blocks, the first heading at level 2, headings only at levels 2 and 3, only known facts, no skipped heading level. Titles are unique. | README.md of docs/content |
| CPV-3 | In the launch set privacy and terms are drafts and the other eight keep the published status of `pages.json`. In the database seed every page is a draft (publishing is the owner's act, and the seed holds placeholder facts). | owner |
| CPV-4 | The footer's Help column gains "Questions and answers" (faq) and "Caring for kids clothes" (care-guide), before Contact, in the launch set and in the migration. | owner |
| CPV-5 | A Storefront migration (`SeedContentPagesV2`) applies the content safely on a database the owner has already edited: a page is replaced only while it is still the original launch page (inserted by a migration, never updated, every block and item the same); faq and care-guide are added only when the address is free; the footer links are added only while the footer is still the original (three columns, fifteen links, none edited); anything the owner changed is left exactly as it is; the settings version is bumped so the admin shows a change to publish. | SeedSeasonNavigation pattern |
| CPV-6 | `/faq` and `/care-guide` render one `h1`, no skipped heading level and a breadcrumb whose last item is not a link, and set their own title, description, canonical path and BreadcrumbList through the SEO service, indexable. | SC-13 |

## Found while building (defect fixed)
The "first heading must be level 2" rule picked the first heading in the order the rows came back from the database. After a page is rewritten that order is not guaranteed, so a correct page could be refused at publish. The rule now uses the blocks' position on the page (`SortSeq`).

## Statuses and what the owner must fill before the pages can be published
Delivery rules (cities, times, charges), the exchange window and conditions, WhatsApp, email and hours (Storefront settings). Terms: legal business name, registered address, registration number; Privacy: the response time for data requests; both: a "last updated" date and a legal review.

## Not applied
- The migration does not publish anything and leaves every seeded page a draft, so the placeholder facts of the seed (hours, delivery, exchange) cannot go live by accident.
- The migration cannot restore the original wording on `Down` (the earlier seed still holds it); it removes the two new pages and their footer links.
- The hosted size-guide table is the one block of type table; its measurements are Romp's own (owner to check against the patterns, FR-08).
