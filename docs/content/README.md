# Storefront content

All the words the shop needs beyond the product data, written to help parents and to rank well in Pakistan. Proposals for the owner to approve; nothing here changes the site until it is entered in the admin app or applied in code.

| File | What it holds | Where it goes |
|---|---|---|
| [`pages.json`](pages.json) | 10 content pages in the page-block format the admin and the storefront use (`ContentPage`) | Storefront settings → Pages (or the launch seed, through a spec) |
| [`pages.md`](pages.md) | The same pages, readable | For review |
| [`listings.md`](listings.md) | `<title>`, meta description, `<h1>` and lead line for every category and collection page | Listing route data / API templates |
| [`products.md`](products.md) | How to name and describe products, with six examples | Catalog → Products |

Page-level wording for the rest of the shop (bag, checkout, errors, empty states) is in [`../design-system/Copy.md`](../design-system/Copy.md).

## Pages

| Page | Address | Status | Notes |
|---|---|---|---|
| Delivery across Pakistan | `/delivery` | publish | Rewritten: cash on delivery and how confirmation works, paying online, tracking, missed deliveries |
| Exchanges and returns | `/exchanges` | publish | Rewritten: steps, sold-out sizes, faulty items |
| Kids size guide, 1Y to 8Y | `/size-guide` | publish | Rewritten: how to measure, typical height, chest and waist per size, body size vs garment size, tips per garment |
| Our story | `/our-story` | publish | Rewritten for the western range |
| Made in Pakistan | `/made-in-pakistan` | publish | Rewritten around the real process: maker → QC → labels → warehouse → packed by hand |
| Contact us | `/contact` | publish | What to include so we can answer quickly |
| Questions and answers | `/faq` | **new** | 13 real questions; add it to the footer's Help column |
| Caring for kids clothes | `/care-guide` | **new** | Washing advice by fabric; link it from the size guide or footer |
| Privacy | `/privacy` | draft | **Legal review required** before publishing |
| Terms of sale | `/terms` | draft | **Legal review required** before publishing |

Every page fits the admin's rules: a search description of 155 characters or fewer, at most 60 blocks, the first heading at level 2, headings only at levels 2 and 3, and only known facts.

**Facts, never typed numbers.** Delivery cities, times and charges (`delivery.rules`), the exchange window and conditions (`exchange.window`, `exchange.conditions`) and contact details (`contact.whatsapp`, `contact.email`, `contact.hours`) are fact blocks that show what is saved in Storefront settings. A page that quotes an empty fact cannot be published, so fill those settings first. This keeps the pages true when a fee or a number changes.

## What the research found, and how the copy uses it

1. **Parents search by age, garment and occasion.** Every listing states the age range (1 to 8, 1Y to 8Y). The girls' dresses page names Eid, birthdays and weddings, the main occasions parents shop for.
2. **Local words matter.** "Frock" is the everyday word for a girl's dress in Pakistan, so the girls' dresses page uses "dresses and frocks" (and search already maps frock → dress). Western-wear terms shoppers use (hoodies, sweatshirts, joggers, graphic tees, polos, puffer and quilted jackets, denim) appear in the matching category only, never as a keyword list.
3. **Category pages need a short, useful intro, not a wall of text.** Google's advice (John Mueller, Search Central) is some content that explains the page, without keyword stuffing; long SEO blocks at the bottom do not help. Each listing therefore gets one helpful lead line, and the products follow straight away.
4. **Trust is part of ranking.** Clear payment, delivery and exchange policies and a page that says who is behind the shop are signals Google's quality guidelines look for (E-E-A-T), and they are what Pakistani shoppers check before ordering. Delivery, Exchanges, FAQ, Our story, Made in Pakistan and Contact cover them, and every policy is linked from the footer.
5. **Cash on delivery is the main reason to trust a new shop.** It is explained plainly, including why we ask parents to confirm: so the parcel only travels when they want it.
6. **FAQ rich results are gone.** Google limited FAQ rich results in 2023 and later stopped showing them, so the FAQ page is written for parents (and for AI search answers), not for FAQ markup. Do not add FAQPage schema to product or category pages.
7. **Seller and policy disclosure.** Pakistan's e-commerce rules and courts expect the refund and return policy to be visible before purchase, and the seller's details to be shown. The Terms page has placeholders for the legal name, address and registration number. Pakistan has no data-protection law in force yet (the Personal Data Protection Bill is still pending); PECA 2016 applies. The Privacy page is written to the stricter, expected standard (see, correct, delete on request), and both pages need a lawyer's review.

## For the owner to fill or confirm
- Storefront settings: delivery rules (cities, times, charges), exchange window and conditions, WhatsApp, email and hours.
- Terms: legal business name, registered address, NTN or registration number; Privacy: response time for data requests; both: "last updated" date, then legal review.
- Size guide: the body-measurement table (height, chest, waist for 1Y to 8Y) is Romp's own, built from the range of Pakistani and international charts, not copied from one brand. Product pages show garment measurements, which come from your own pieces (FR-08). Check the table against your patterns and adjust if your fit differs.
- Products: the six example descriptions show the style; change every detail to match the real piece.

## Sources
- Google Search Central: [Creating helpful, reliable, people-first content](https://developers.google.com/search/docs/fundamentals/creating-helpful-content); [Ecommerce best practices](https://developers.google.com/search/docs/specialty/ecommerce); [Changes to HowTo and FAQ rich results (2023)](https://developers.google.com/search/blog/2023/08/howto-faq-changes)
- Category page content: [Search Engine Roundtable on Google and category-page blurbs](https://seroundtable.com/google-seo-content-ecommerce-category-page-36018.html); [Search Engine Journal: don't blindly stuff text into category pages](https://www.searchenginejournal.com/google-dont-blindly-stuff-text-into-ecommerce-category-pages/299003/)
- Pakistani kidswear market and terms: [ProPakistani: kids fashion retail brands (2026)](https://propakistani.pk/2026/03/01/top-kids-fashion-retail-brands-in-pakistan-that-are-revolutionizing-the-market/); [Laam: Pakistani kids clothing brands](https://local.laam.pk/blogs/fashion-world/top-pakistani-kids-clothing-brands); [Reality: frock designs for girls](https://realityofficial.com/blogs/news/latest-trends-in-frock-design-for-girls-a-complete-guide); [AK Galleria: kids' winter style in Pakistan](https://akgalleria.com/blogs/news/kids-winter-style-in-pakistan-warm-clothing-made-for-play); [Zubaidas winter collection](https://zubaidas.com/collections/winter-collection)
- Typical sizes: [Little Master: kids size chart for Pakistan](https://littlemasterclothing.pk/blog/kids-clothing-size-guide-pakistan); [Shopmodest kids size guide](https://www.shopmodest.pk/pages/size-chart); [Outfitters (garment charts per product)](https://outfitters.com.pk/pages/shopping-guide); [BCF children's 2–7 measurements](https://www.bcf.com.au/size-charts/sizechart-licensed-kids.html); [Target kids sizes](https://www.target.com.au/size-chart/kidsboys1to6); [Reima size chart](https://www.evo.com/pages/kids-reima-clothing-size-chart)
- Law and policy: [Pakistan data privacy laws (2026)](https://www.recordinglaw.com/world-laws/world-data-privacy-laws/pakistan-data-privacy-laws/); [Data protection law in Pakistan: 2026 guide](https://pakcec.com/data-protection-law-pakistan/); [Pakistan's e-Commerce Policy 2.0 (2025–30)](https://dig.watch/resource/pakistans-e-commerce-policy-2-0-2025-30); [Dawn: refund/return policy must be displayed](https://dawn.com/news/1851007)

Keyword volumes: no public source gives reliable Pakistani search volumes for these terms. Before launch, check the main phrases ("girls frocks", "kids winter jackets", "boys hoodies", "kids clothes online Pakistan") in Google Trends and Keyword Planner set to Pakistan, and adjust titles where one wording is clearly searched more.
