Listing pages (category, collection, sale, new in, search).

- Header block: breadcrumb, `<h1>` in `display-lg`, a one-line `rp-lead`, then the age row (`rp-agebar`, All plus 1Y to 8Y, `aria-pressed` chips). Then the sticky `FilterBar`, the active-filter chips and the result count.
- Grid: 2 / 3 / 4 columns of 4:5 cards with the tight 8/16px gap. Every card shows its sizes (`rp-avail`, sold out struck through) and sale cards use the `Offers` treatment. An editorial banner (`rp-banner`, full row) comes after the fourth card. Show 12 at a time, then "Show more" with a progress bar and "Showing 12 of 48".
- Phones: the filter bar keeps only the applied filters; the floating `rp-filterfab` button ("Filter and sort · 1") opens the filter sheet. It is hidden from 64rem.
- Zero results: `display-sm` message, applied filters as removable chips, links to New in and Sale.
