---
title: Cash on delivery order confirm karna
stage: 4 · Sell
screen: Orders → order kholein (/orders)
who: Order desk
language: Roman Urdu
twin: ../../en/sell/confirm-a-cod-order.md
checked-against: docs/specs/orders/cod-confirmation (COD-1 se COD-19), CodPolicy defaults
---

# Cash on delivery order confirm karna

Har cash on delivery (COD) order ko pick karne se pehle customer se confirm karna zaroori hai. Is se woh parcel nahi jaate jo customer ne asal mein mangwaye hi nahi, warna humein do dafa courier ka kharcha aur wapas aane wala parcel bhugatna parta hai.

> Screen pe buttons aur status ke naam English mein hain. Is guide mein woh **bold** mein usi tarah likhe hain, taake aap screen pe aasani se pehchaan sakein.

## Ek nazar mein

| | |
|---|---|
| **Kaun** | Order desk |
| **Kahan** | Sell → Orders. **Call due now** filter lagayein. |
| **Kahan se aata hai** | Customer shop pe COD order karta hai. Order **Pending confirmation** mein aata hai. |
| **Kahan jaata hai** | Confirm hote hi order khud **Pick queue** mein chala jaata hai. |
| **Kitni jaldi** | Pehli call order ke **1 ghante** baad due hoti hai. |

## Call se pehle

Ho sakta hai customer khud hi confirm kar chuka ho:

- order page ya email mein **Confirm my order** button se;
- WhatsApp pe **Confirm order** button se (yeh message order ke 1 ghante baad sirf unhein jaata hai jinhon ne WhatsApp ki ijazat di ho).

Agar aisa hai to order pehle se **Confirmed** hai aur call list se nikal jaata hai. Confirmed order ko call karne ki zaroorat nahi.

## Tareeqa

1. **Sell → Orders** kholein aur **Call due now** filter chunein. Jis order ki call sab se pehle due hai, woh sab se upar hota hai.
2. Order kholein. **Confirm with the customer** card mein mobile number, ab tak ki calls aur agli call ka waqt likha hota hai.
3. Customer ke naam ke neeche flags dekhein:
   - **First order, high value**: is order ko pehle call karein.
   - **Refused before**: is number se pehle order mana ho chuke hain. Phir bhi call karein; hum kisi customer ko block nahi karte.
4. Number milayein. Apna taaruf karayein, phir items, sizes, delivery ka sheher aur cash mein dene wali raqam parh kar sunayein.
5. Jo hua, ek button se record karein:
   - **Customer confirmed**: customer ko order chahiye.
   - **No answer**: kisi ne phone nahi uthaya, phone band tha ya line busy thi.
   - **Customer refused**: customer kehta hai use order nahi chahiye.
6. Agar koi baat agle shakhs ke liye zaroori ho to chhota sa note likh dein ("shaam 6 baje ke baad call karein").

## Har jawab ka nateeja

| Aap record karein, ya customer khud kare | Aage kya hota hai |
|---|---|
| **Customer confirmed** | Order **Confirmed** ho kar pick queue mein chala jaata hai. |
| **No answer** (pehli dafa) | Agli call **2 ghante** baad due hoti hai. Order list mein rehta hai. |
| **No answer** (doosri dafa) | Ab mazeed call nahi. Customer ke paas page, email ya WhatsApp se confirm karne ke liye **24 ghante** hain. Agar confirm na kare to order khud cancel ho jaata hai, stock wapas sale pe aa jaata hai aur customer ko email chali jaati hai. |
| **Customer refused** | Order **Cancelled** ho jaata hai, stock wapas, aur yeh inkaar us mobile number ke khaate mein gina jaata hai. |
| Customer WhatsApp, page ya email pe **Confirm** dabaye | Order **Confirmed**. Call ki zaroorat nahi. |
| Customer WhatsApp pe **Cancel** dabaye | Order **Cancelled**. Yeh inkaar (refusal) mein *nahi* gina jaata. |

Upar diye gaye waqt abhi ki settings hain; administrator inhein badal sakta hai.

## Waqt ka khaka

```
11:42  Order hua ............... Pending confirmation, "Confirm my order" wali email
12:42  Pehli call due .......... WhatsApp message gaya (agar customer ne ijazat di ho)
12:45  Call 1: no answer ....... agli call 14:45 pe due
14:45  Call 2: no answer ....... mazeed call nahi; customer ke paas 24 ghante
Agle din 14:45 ................. jawab nahi aaya: order khud cancel (wajah: No answer)
```

## Agar aisa ho to

| Soorat-e-haal | Kya karein |
|---|---|
| Number ghalat hai ya band hai | **No answer** record karein aur note mein "number band hai" likhein. Phir 24 ghante wala qaida lagta hai. |
| Customer ko size ya pata badalna hai | *Malik ka faisla baqi hai.* Admin abhi order ke items ya pata nahi badal sakta. Tab tak inkaar record na karein: **Cancel order…** se wajah **Customer** chunein, aur customer se kahein ke sahi size ya pate ke saath naya order karein. |
| Customer kehta hai baad mein deliver karein | *Malik ka faisla baqi hai.* Note mein tareekh likhein aur **Customer confirmed** record karein. |
| Customer kehta hai woh confirm kar chuka hai | Page refresh karein. Agar **Confirmed** likha hai to shukriya ada karein; aur kuch nahi karna. |
| Customer badtameezi kare ya call band karne ko kahe | **Customer refused** sirf tab record karein jab woh saaf kahe ke order nahi chahiye. Warna **No answer** record karke note likh dein. |

## Kya karein, kya na karein

- **Karein:** cash mein dene wali raqam zaroor parh kar sunayein. Darwaze pe zyada tar inkaar paison ki wajah se hote hain.
- **Karein:** note saada alfaaz mein likhein; agla call karne wala inhein parhta hai.
- **Na karein:** woh order confirm na karein jis ke baare mein customer se baat na hui ho.
- **Na karein:** call na lagne pe **Customer refused** record na karein. Inkaar customer ke number ke khaate mein gina jaata hai.
- **Na karein:** customer ka pata ya number order page ke bahar kisi se share na karein.

## Mutaliqa

- Scenario: [Customer phone nahi uthata](../scenarios/customer-does-not-answer.md)
- Status guide: Order ke status (Pending confirmation, Confirmed, Cancelled)
- Flow ka agla qadam: Order pick karna (Fulfil)
