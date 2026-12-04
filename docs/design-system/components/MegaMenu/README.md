The mega-menu opens under the header from Winter, Summer, Girls or Boys (hover or focus-in on desktop, click and Enter anywhere). Its content follows the western range: categories are **T-shirts, Sweaters, Jackets, Trousers, Shorts, Dresses** (Boys has no Dresses).

- Girls and Boys: Shop by age (1Y to 8Y, grouped in pairs, linking to `/girls?age=4Y`), Category, Season (Winter, Summer, New in, Sale), plus one image tile.
- Winter and Summer: Category (linking to `/collections/winter/jackets` and so on), plus the image tile. No age column.
- Panel: `surface-raised`, 1px `line` bottom border, `shadow-float`. Columns plus one image tile (5:4) with an `eyebrow` and a `display-xs` line.
- Links are `display-xs` with a 4px nudge on hover; 38px rows. Column titles are `eyebrow`.
- Behaviour: opens in `dur-base`, closes on Esc, on leaving the panel, or on route change; focus moves to the first link, Tab stays inside until closed, the trigger keeps `aria-expanded`. Under 64rem it is replaced by the mobile menu drawer.
