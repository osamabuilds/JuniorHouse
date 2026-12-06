# Hero eyebrow: the line above the home hero heading is a setting

Jira: SCRUM-TBD. Status: approved by the owner (2026-12-06: "Make the eyebrow a setting"). Builds on: `storefront-settings` (settings keys, the publish snapshot) and `design-v10-home` (the hero). Same pattern as `low-stock-threshold` and `shop-the-look`.

## Problem & intent
The home hero carried "Winter 2026 · Ages 1 to 8" in its template, so the season line could only change with a code release. The owner wants to change it in the admin app. If the line is empty it is hidden: nothing is invented.

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| HERO-1 | Settings has a "Line above the heading" field (up to 60 characters) in a "Home hero" section, with a hint; leaving it empty hides the line. | owner |
| HERO-2 | A value longer than 60 characters is refused beside the field ("Keep the hero line to 60 characters or fewer, or leave it empty to hide it."). A saved value goes in the published settings document as `hero.eyebrow`; an empty value leaves the `hero` section out. | ST-17 pattern |
| HERO-3 | The home hero shows the published line above the heading, in the server HTML; with no value (empty, blank or no `hero` section) the hero has no eyebrow element. | owner |
| HERO-4 | A Storefront migration adds the setting key and starts it with the words the hero always had ("Winter 2026 · Ages 1 to 8"), only when no value exists, and moves the draft version on so the admin shows a change to publish. Nothing is published by it. The built-in launch set carries the same words, so an offline or first-run shop looks the same. | owner |
| HERO-5 | The text is stored and shown as plain text (encoded on render). | SEC |

## Not applied (Owner to confirm)
The hero **picture** is still a placeholder: it needs a photograph from the owner (a decision outside the code). "Dressed for the day" and the two buttons stay in the template.
