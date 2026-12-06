# SCRUM-TBD: Design v10.5, step 1: Foundations (styles merge and visual check)

- **Status:** Implemented (2026-12-05)
- **Jira:** SCRUM-TBD (the Jira connection could not see project SCRUM on 2026-12-05; key to be filled in before the branch is renamed)
- **BRD sections:** §14 (SEO and performance), NFR-01, NFR-17, NFR-19
- **Requirement IDs:** NFR-01, NFR-17, NFR-19, SEO-10. Design source: `docs/design-system/` v10.5 (`README.md`, `Implementation.md`, `handoff/storefront/`).

## Problem & intent
The v10.5 design is finished and the storefront must move to it, one step at a time, without changing how the shop behaves. Step 1 gives every later step the same base: the v10.5 token and component styles in the storefront, and a repeatable way to compare each built route with its design card at 390, 768 and 1280 px. It ships no page and changes no behaviour.

## Requirements (quoted)
> **Implementation.md:** "Build exactly this. The previews in `components/*/preview.html` are the source of truth for markup, classes and behaviour; `components/bundle.css` for styling; `tokens.json` for values."

> **Implementation.md:** "Tokens live in one place: no raw colours, sizes or durations in component SCSS."

> **Brief, step 1:** "Port the storefront SCSS twin into the storefront styles (tokens first, then components), behind no behaviour change. Add a visual check: a Playwright script that screenshots each built route at 390/768/1280 next to the matching `preview.html` for review."

> **NFR-01 (CLAUDE.md):** SEO score 100, Accessibility ≥ 95, Performance ≥ 90 on mobile, LCP ≤ 2.5s, CLS ≤ 0.1, INP ≤ 200ms.

## What exists today (explored 2026-12-05)
- `src/styles/_tokens.scss` already equals `handoff/storefront/_tokens.scss` except one extra token, `--image-ratio-num`, which the code uses. Nothing to port for tokens.
- `src/styles/_components.scss` (620 lines) is **not** the handoff file (660 lines). It was ported at v7/v8 and then changed by approved work (chrome-redesign, pages-redesign, sold-items-in-listings, sign-in, offers, 404 page). Overwriting it with the handoff file would remove those changes. Step 1 is therefore a **merge**, hunk by hunk.
- `docs/design-system/tokens.json` says `"version": 7`: stale metadata on the design side, ignored (owner).
- `Implementation.md` still describes older choices in places (five nav items "New in, Girls, Boys, Baby, Gifts"; admin `ad-` classes and Instrument Serif / DM Sans fonts) that conflict with `README.md`/the brief (six items, Western ranges, Manrope, `adm-`). `README.md` and the brief are followed; (owner decision, see Decisions recorded).

## Scope
**In**
1. **Tokens.** No value changes. Keep `--image-ratio-num`; record it in `tokens.json` as a code-side addition.
2. **Components merge.** Compare `handoff/storefront/_components.scss` with the live file hunk by hunk and take each design hunk that is only visual (see the disposition table). Hunks that need markup changes wait for their step.
3. **Visual check.** A Playwright script under `src/web/e2e/` that, for the built routes (home, /girls, one product page, /cart, /checkout), screenshots the storefront at 390, 768 and 1280 px and the matching `components/<Name>/preview.html` at the same widths, and writes both into one side-by-side image per route/width for review. It is a review aid, not a pass/fail test, and runs on demand (not in CI).
4. **Guard tests.** The existing `tokens.spec.ts` and `style-rules.spec.ts` keep passing; the raw-value rule is updated only if a merged hunk needs it (none expected, since placeholders stay in `_placeholders.scss`).

**Out**
Any template, component, route, copy or API change; the admin; the proposals in the brief; fonts (Manrope stays).

## Hunk disposition (proposed)
| # | Handoff vs live | Proposed |
|---|---|---|
| H1 | `.rp-dark` and `.rp-btn--light`: handoff uses raw `#35281F`, `#231915`, `#9A8C7F`, `#1C1917` | Keep live (tokenised, same look) |
| H2 | Placeholder and macro-texture rules (`.rp-ph*`, `.rp-tex*`, garments) in handoff `_components`; live has them in `_placeholders.scss` | Keep live file split (owner, file organisation only); diff the rules for drift, no visual change |
| H3 | `.rp-ann` 11px/0.16em (handoff) vs 12px/0.08em (live) | Keep live (owner decision); deliberate difference from the design |
| H4 | `.rp-count` bag badge: handoff accent pill 16px; live ink pill 18px | Keep live (owner decision); deliberate difference from the design |
| H5 | Header grid at desktop: handoff `1fr auto 1fr` (menu/nav left, centred wordmark, tools right); live wordmark-left, nav-centre | Adopt the handoff grid (owner decision). Supersedes chrome-redesign CR-1. Phone layout unchanged (CR-2). Applied with the header markup in step 2; the CSS and its tests change together there so the page is never half-moved |
| H6 | Hero/tile/banner scrims and `.rp-pagedots` use raw `rgba`; live uses `color-mix` | Keep live (same look, tokenised) |
| H7 | `.rp-media` `overflow: hidden` vs live `overflow: clip` | Keep live |
| H8 | Live-only additions (`.sr-only`, sold-out dimming, `.rp-avail`, `.rp-off`, auth, notice, 404, prose, form grid, account link) | Keep live |
| H9 | `.rp-price--sale`, `.rp-tag--sale`: handoff falls back to `--danger-text` | Keep live (`--sale` token exists) |
| H10 | `.rp-edit blockquote` italic (handoff) vs upright (live) | Keep live (owner decision); deliberate difference from the design |
| H11 | Footer: handoff has lede plus giant wordmark and a light button; live has brand mark, hairline top border | Step 2 (shell) |
| H12 | Gallery, lightbox, sticky buy bar (`position: sticky` vs live `fixed` with safe-area padding) | Step 4 (product page) |
| H13 | Handoff-only: `.rp-saved`, `.rp-promo`, `.rp-promo-chip` | Step 6 (bag) |

Result: after these decisions the CSS taken from the handoff in step 1 is nothing at all except the H5 header grid, which waits for the step 2 markup. Step 1 therefore delivers V1-1 to V1-3 as tests that prove the live styles still contain every handoff class or a listed reason, plus the visual check script. Hunks marked "Step n" are not touched here; each later spec lists them under "Supersedes".

## Acceptance criteria
| ID | Given / When / Then | Source |
|---|---|---|
| V1-1 | Given the storefront build, then `_tokens.scss` values equal `handoff/storefront/_tokens.scss` (a unit test compares every custom property) | Implementation.md |
| V1-2 | Given the merged `_components.scss`, then every handoff class is defined, or is listed in this spec as deliberately deferred or kept from live | Implementation.md |
| V1-3 | Given the merged styles, then no raw colour, shadow or duration appears outside `_tokens.scss` and the allow-listed `_placeholders.scss` | Implementation.md, DSF-1 |
| V1-4 | Given every existing storefront unit test and Playwright journey, then all pass unchanged (no template or behaviour change) | brief |
| V1-5 | Given the visual-check script and a running storefront, when it runs, then it writes one side-by-side image per route and width (390, 768, 1280) with the design card on one side and the built page on the other | brief |
| V1-6 | Given a route with no matching card, then the script lists it as "no card" instead of failing | (new) |
| V1-7 | Given home, a category page and a product page, then Lighthouse mobile still meets the NFR-01 budgets | NFR-01 |
| V1-8 | Given this change's diff, then it touches only `src/web/projects/storefront/src/styles`, the visual-check script and docs; admin and unrelated files are untouched, with no formatting-only edits | brief |

## Non-functional constraints
NFR-01 (no CSS growth beyond the component budgets), NFR-17 mobile-first, NFR-19 WCAG 2.2 AA (contrast tests in `design-tokens-contrast.spec.ts` stay green).

## Out of scope
See Scope. Shell, product card, listing, product page, home, bag, account, copy, emails and admin are steps 2 to 10 and get their own specs.

## Supersedes
- **chrome-redesign CR-1** (desktop header: wordmark left, nav middle, search right) is replaced by the v10.5 header: menu/nav left, centred wordmark, tools right, on the `1fr auto 1fr` grid, with the nav never wrapping and search becoming the icon from 64 to 84rem. The markup change lands in step 2 (shell); this spec records the decision. **CR-2** (phone header) stays as built. `chrome-redesign` carries the one-line "Partly superseded" note.
- Everything else in `design-foundation` (DSF-1..16), `chrome-redesign` and `pages-redesign` stays in force.

## Deliberate differences from the design (owner decisions 2026-12-05)
Kept as already built and approved, not changed to the v10.5 values:
- Announcement bar: 12px / 0.08em letter-spacing (design: 11px / 0.16em).
- Bag badge: ink pill, 18px (design: accent pill, 16px).
- Editorial quote: upright (design: italic).
- Placeholders and macro textures stay in `_placeholders.scss` (organisation only; no visual change).

## Decisions recorded
- `tokens.json` `"version": 7` is stale metadata on the design side; ignored, no code impact.
- `README.md` and the brief win over `Implementation.md`, which predates v10 (five-item nav with Baby/Gifts, `ad-` prefix, Instrument Serif / DM Sans). The storefront uses the six-item Western nav from Storefront settings, the `adm-` prefix for admin and Manrope only. The stale parts of `Implementation.md` are not followed.
- Visual-check routes, first set: home, `/girls` (listing), one product page, `/cart`, `/checkout`.

## Open questions
- [x] Q-V1-1 tokens.json version: ignored (stale metadata).
- [x] Q-V1-2 Header: adopt the v10.5 header; CR-1 superseded; CR-2 unchanged.
- [x] Q-V1-3 Placeholders stay in `_placeholders.scss`.
- [x] Q-V1-4 Italic quote: keep live (upright).
- [x] Q-V1-5 Announcement bar and bag badge: keep live.
- [x] Q-V1-6 README.md and the brief win over Implementation.md.
- [x] Q-V1-7 Routes: home, /girls, a product page, /cart, /checkout.
- [ ] **Q-V1-8** (new) Jira key still `SCRUM-TBD`; the branch is `design-v10-foundation-wip` until a key exists. Blocks: the branch rename and commit messages only.

## As built (step 1)
- `src/styles/scss-classes.util.ts` (+ spec) and `src/styles/design-v10-parity.spec.ts`: V1-1 (tokens equal; only `--image-ratio-num` is live-only), V1-2 (every handoff class defined in live, or in the `DEFERRED` table) and V1-3 (raw-value allow-list unchanged).
- **V1-2 found 66 handoff classes the live styles do not define yet.** They belong to later steps (offers, age row, quick add, size availability, gallery grid, bag, account, cookie banner and so on). Each is listed in `DEFERRED` with the step that should add it; the assignment is a first guess by class name and each step confirms or moves its own entries. A second test fails when a deferred class becomes defined, so the list shrinks as the steps land. No CSS was added in step 1.
- `e2e/visual/` (`routes.ts`, `wrapper.ts`) and `e2e/journeys/` (`visual-map.e2e.spec.ts`, `design-compare.e2e.spec.ts`): the visual check, opt-in with `VISUAL_CHECK=1`. The map test (V1-5, V1-6) runs without a storefront.
- Deviation: the wrapper inlines the live `_tokens.scss` instead of the handoff copy (they are equal apart from `--image-ratio-num`).
