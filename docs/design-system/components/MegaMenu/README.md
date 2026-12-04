The mega-menu opens under the header from Girls or Boys (hover or focus-in on desktop, click and Enter anywhere). **Age filters live here**: the first column is Shop by age (1Y to 8Y), each linking to the category filtered by age (`/girls?age=4Y`).

- Panel: `surface-raised`, 1px `line` bottom border, `shadow-float`. Three columns (Shop by age, Clothing, The edit) plus one image tile (5:4) with an `eyebrow` and a `display-xs` line.
- Links are `display-xs` serif with a 4px nudge and `accent-deep` on hover; 38px rows. Column titles are `eyebrow`.
- Behaviour: opens in `dur-base`, closes on Esc, on leaving the panel, or on route change; focus moves to the first link, Tab stays inside until closed, the trigger keeps `aria-expanded`. Under 64rem it is replaced by the mobile menu drawer.
