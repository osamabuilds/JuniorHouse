The header is sticky, minimal and quiet: a thin announcement bar, then one row.

- **Announcement**: `ink` ground, one line of `eyebrow` text, not sticky.
- **Bar**: `surface`, 1px `line` bottom border, 56px high (72px from 64rem). Desktop: six links on the left, the western range as the owner publishes it (Winter, Summer, Girls, Boys, New in, Sale), centred wordmark, on the right a prominent search field, wishlist and bag. From 64rem to 84rem the nav gap tightens and the search field becomes the search icon, so the six links never wrap. Phone: menu and search icons left, centred wordmark, bag right.
- **Wordmark**: lowercase "romp" in Instrument Serif (34px phone, 40px desktop) with a small clay full stop. A placeholder until a real logo exists. `aria-label="Romp, home"`.
- **Nav**: `nav` style; a 1px clay underline slides in on hover, for `aria-current="page"` and for an open menu. Winter, Summer, Girls and Boys are buttons that open the mega-menu; New in and Sale are links, and Sale uses the sale colour. Up to six items (the menu comes from Storefront settings; see `AdminStorefrontMenu`).
- **Bag count**: 16px clay dot with espresso text.
- Mobile menu: a full-height left drawer (`rp-drawer`), links in `display-sm`, accordion sub-lists (Winter and Summer open their categories; Girls and Boys open categories and the age list), search field at the top.
