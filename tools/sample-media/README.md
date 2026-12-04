# Sample media for local testing

Test pictures so the shop, the collections page, the mega menu and the order emails can be checked with real-looking photos on a **local** stack. **Testing only: never publish these on the live shop.** They show other brands' clothes on real children, so using them as Romp products would mislead shoppers and could imply the families endorse Romp.

## What is here

```
photos/
  winter/
    girls/  jackets (2) · sweaters (1) · trousers (1) · dresses (2, party)
    boys/   jackets (1) · sweaters (1) · trousers (2)
  summer/
    girls/  dresses (2) · t-shirts (1)
    boys/   t-shirts (3, one flat lay) · shorts (1)
  manifest.tsv      folder, file, Pexels photo id, alt text
illustrations/      6 drawn garments (one per category), if you prefer pictures without children
Add-SampleMedia.ps1 puts the photos on matching products through the admin API
```

All photos are 800 × 1000 (4:5) JPEGs, cropped from [Pexels](https://www.pexels.com) photos under the [Pexels licence](https://www.pexels.com/license/) (free to use, no attribution required; not allowed: selling unaltered copies, or showing identifiable people in a bad light or as endorsing a product). The Pexels id of each photo is in `manifest.tsv`, so the source is always traceable (`https://www.pexels.com/photo/<id>/`). Girls' shorts are deliberately left out.

## Put them on your local products

1. Start the stack as usual and make sure the API runs in **Development** on `http://localhost:5051` (Development signs every request in as a dev staff user; the script refuses any other host).
2. Have some products in the admin (Catalog → Products) with the right audience (Girls/Boys), category and, ideally, collection (Winter/Summer).
3. See what would happen, then run it:

```powershell
powershell -ExecutionPolicy Bypass -File tools\sample-media\Add-SampleMedia.ps1 -DryRun
powershell -ExecutionPolicy Bypass -File tools\sample-media\Add-SampleMedia.ps1
```

For each folder the script picks products of that audience and category, **preferring products in the same collection**, and gives each one photo with its alt text. Products that already have a picture are left alone (add `-Force` to add anyway). Nothing is published or deleted. Pictures are processed in the background, so refresh the shop a few seconds later; only published products show on the shop, and the collections page and mega menu use the newest picture in each collection.

You can also upload by hand: admin → Catalog → Products → open a product → Photos → upload, and copy the alt text from `manifest.tsv`.

Checked so far: read through for Windows PowerShell 5.1 pitfalls, not yet run against a real API. If it fails, the message says which request and why.

## AI-generated models (for launch pictures)

AI pictures are fine for mood and testing. For product pages they must show **the real garment** (same cut, colour and print), or shoppers are misled. The usual way is to photograph each garment flat or on a hanger, then use an AI "virtual try-on" or "on-model" tool that dresses a generated child in that exact photo. Label AI images internally, keep the original garment photo, and never use a real child's face without the parents' written consent.

House style for every prompt: *studio photo, soft daylight from the left, plain warm off-white background (#F5F5F5), full body, child standing naturally, eye level, 4:5 portrait, no logos, no text, sharp fabric detail, natural skin, no makeup, age-appropriate pose.*

| Category | Prompt (add the house style) |
|---|---|
| T-shirts | South Asian boy, about 5 years old, wearing a white cotton crew-neck graphic T-shirt and navy shorts, white sneakers, hands relaxed |
| Sweaters | South Asian girl, about 6 years old, wearing a sage green cable-knit sweater and dark jeans, smiling softly |
| Jackets | South Asian boy, about 7 years old, wearing a navy hooded puffer jacket, zipped, with grey joggers and boots |
| Trousers | South Asian girl, about 4 years old, wearing wide-leg indigo jeans and a cream long-sleeve T-shirt, one hand in pocket |
| Shorts | South Asian boy, about 3 years old, wearing clay-coloured denim shorts and a striped T-shirt, sandals |
| Dresses | South Asian girl, about 5 years old, wearing an oat-coloured tiered cotton dress with flutter sleeves, twirling slightly |

Make the second picture of each product a back view and the third a fabric close-up (no child), matching the gallery order in the design system (`Gallery`).
