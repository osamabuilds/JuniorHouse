The header is sticky, minimal and quiet: a thin announcement bar, then one row.

- **Announcement**: `ink` ground, one line of `eyebrow` text, not sticky.
- **Bar**: `surface`, 1px `line` bottom border, 56px high (72px from 64rem). Desktop: five links on the left (New in, Girls, Boys, Collections, Sale), centred wordmark, on the right a prominent search field, wishlist and bag. Phone: menu and search icons left, centred wordmark, bag right.
- **Wordmark**: lowercase "romp" in Instrument Serif (34px phone, 40px desktop) with a small clay full stop. A placeholder until a real logo exists. `aria-label="Romp, home"`.
- **Nav**: `nav` style; a 1px clay underline slides in on hover, for `aria-current="page"` and for an open menu. Girls and Boys are buttons that open the mega-menu; New in, Collections and Sale are links, and Sale uses the sale colour. Exactly five items.
- **Bag count**: 16px clay dot with espresso text.
- Mobile menu: a full-height left drawer (`rp-drawer`), links in `display-sm`, accordion sub-lists (Girls and Boys open the age list), search field at the top.
