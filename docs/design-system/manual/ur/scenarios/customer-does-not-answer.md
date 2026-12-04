---
title: "Scenario: customer phone nahi uthata"
stages: 4 · Sell → (5 · Send, ya cancel)
who: Customer, order desk, system
language: Roman Urdu
twin: ../../en/scenarios/customer-does-not-answer.md
checked-against: docs/specs/orders/cod-confirmation (COD-1, COD-2, COD-9, COD-12 se COD-17), CodPolicy defaults, Notifications OrderWording
---

# Scenario: customer phone nahi uthata

**Ek line mein:** cash on delivery order aata hai, hamari dono calls ka koi jawab nahi milta, aur phir ya to customer baad mein khud confirm kar deta hai, ya 24 ghante baad order khud cancel ho jaata hai. Kisi ko yaad rakh kar cancel nahi karna parta.

## Kirdaar

| Kaun | Kaam |
|---|---|
| **Sana** (customer, Karachi) | 4 items ka COD order karti hai, Rs. 11,214. Checkout pe WhatsApp messages ki ijazat deti hai. |
| **Bilal** (order desk) | Confirmation calls karta hai. |
| **System** | Email aur WhatsApp message bhejta hai, calls ka waqt tay karta hai, aur waqt khatam hone pe order cancel karta hai. |

## Kya hota hai, qadam ba qadam

| Kab | Kya hota hai | Kaun | Screen | Order status |
|---|---|---|---|---|
| 11:42 | Sana order karti hai. Use "Your order is pending confirmation" aur **Confirm my order** button nazar aata hai; yahi button us ki email mein bhi hai. | Sana | Shop: order placed | Pending confirmation |
| 12:42 | Ek ghanta guzar gaya, confirm nahi hua. Pehli call due hai, is liye order **Call due now** mein aa jaata hai. Sana ko WhatsApp pe **Confirm order** aur **Cancel order** buttons wala message jaata hai. | System | Orders | Pending confirmation |
| 12:45 | Bilal call karta hai. Koi jawab nahi. Woh **No answer** dabata hai. | Bilal | Order RM-10482 | Pending confirmation |
| 14:45 | Doosri call due hai. Bilal phir call karta hai; jawab nahi. Woh **No answer** dabata hai. Yeh aakhri call thi: order call list se nikal jaata hai. | Bilal | Order RM-10482 | Pending confirmation |
| Agle din 14:45 tak | Sana ab bhi email, page ya WhatsApp ke button se confirm kar sakti hai. | Sana | Email, page, WhatsApp | Pending confirmation |

### Anjaam A: Sana baad mein confirm karti hai

| Kab | Kya hota hai | Status |
|---|---|---|
| Agle din 10:05 | Sana WhatsApp pe **Confirm order** dabati hai. Order ek hi dafa confirm hota hai aur history mein "Confirmed on WhatsApp" likha jaata hai. | Confirmed |
| 10:05 | Order **Pick queue** mein chala jaata hai. Aage ka kaam mamool ke mutabiq hota hai. | Confirmed → Picking |

### Anjaam B: Sana jawab hi nahi deti

| Kab | Kya hota hai | Status |
|---|---|---|
| Agle din 14:45 | Aakhri call ke 24 ghante baad system order ko wajah **No answer** ke saath cancel kar deta hai. | Cancelled |
| 14:45 | 4 items wapas sale pe aa jaate hain. Discount code istemal hua tha to woh bhi wapas. | Cancelled |
| 14:45 | Sana ko email jaati hai: "Your order was cancelled because we could not reach you to confirm it." | Cancelled |

## Customer ko kya nazar aata hai

| Lamha | Message |
|---|---|
| Order hua | Email "Please confirm your Romp order RM-10482", **Confirm my order** button ke saath |
| 1 ghante baad | WhatsApp: order ki tafseel, **Confirm order** / **Cancel order** buttons |
| Anjaam A | Parcel rawana hone tak kuch aur nahi ("Your Romp order is on its way") |
| Anjaam B | Email "Your Romp order RM-10482 was cancelled", wajah saaf alfaaz mein |

Emails ka design, design system mein `EmailOrders` mein dekhein.

## Yaad rakhne wali baatein

- Haath se cancel karne ki zaroorat nahi. System khud karta hai, record karta hai aur customer ko batata hai.
- Jawab na milne pe cancel hona inkaar (refusal) nahi hai. Sirf **Customer refused** mobile number ke khaate mein gina jaata hai.
- Agar WhatsApp band ho to kuch nahi bigarta: email ka button aur calls mamool ke mutabiq chalte hain.
- Cancel hone ke baad koi confirm button dabaye to ek narm sa "already handled" page aata hai aur kuch nahi badalta.
- Waqt (1 ghanta, 2 ghante, 2 calls, 24 ghante) settings hain aur badle ja sakte hain.

## Mutaliqa

- Step guide: [Cash on delivery order confirm karna](../sell/confirm-a-cod-order.md)
- Doosre scenarios: Customer darwaze pe mana kar deta hai · Courier deliver nahi kar pata · Pick karte waqt shelf pe maal kam hai
