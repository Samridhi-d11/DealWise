# DW-028 · Phase 5 · Offers and payments

Status: Awaiting User Review. Not applied to any persistent database. No real offers are included, because
none have been verified. [sample-offers.sql](../reference/sample-offers.sql) holds invented rows for review.

```mermaid
erDiagram
    BANKS |o--o{ VOUCHER_OFFERS : "card needed"
    MERCHANTS ||--o{ OFFERS : runs
    BANKS |o--o{ OFFERS : funds
    CARD_PRODUCTS |o--o{ OFFERS : "limited to"
    MEMBERSHIP_PLANS |o--o{ OFFERS : requires
    OFFERS ||--o{ OFFER_PRODUCTS : "includes or excludes"
    PRODUCTS ||--o{ OFFER_PRODUCTS : scopes
    OFFERS ||--o{ OFFER_STACKING_RULES : "combines with"
    MERCHANTS ||--o{ VOUCHER_OFFERS : "accepts vouchers"
    OFFERS {
        bigint id PK
        varchar code
        smallint kind "coupon, bank discount, bank cashback"
        decimal discount_value
        decimal minimum_order
        decimal maximum_discount
        datetime valid_from
        datetime verified_at "null blocks use"
    }
    OFFER_PRODUCTS {
        bigint offer_id PK,FK
        bigint product_id PK,FK
        boolean is_excluded
    }
    VOUCHER_OFFERS {
        bigint id PK
        varchar code
        decimal discount_percent
        decimal denomination
        decimal maximum_face_value
        boolean allows_coupons
        bigint bank_id FK
        decimal monthly_limit
    }
```

## Order of application

1. One coupon, on eligible products that reach its minimum.
2. One bank offer. Its base is the eligible amount less the coupon, so the discount is never overstated.
3. Delivery. It is never discounted and never earns rewards.
4. Gift vouchers in whole denominations, up to the seller's limit. The buyer pays the discounted voucher
   price today and any remainder at checkout. A voucher with `bank_id` counts only when a card from that bank
   is saved, and its `monthly_limit` is assumed to be unused (migration `AddVoucherConditions`).
5. The card reward on goods paid by card at the store. Voucher purchases earn nothing in this estimate.

Pay today includes delivery, coupons, instant bank discounts and the voucher price. Bank cashback and card
rewards arrive later and only lower the effective cost. The lowest effective cost wins, then the lower
payment today, then the simpler checkout.

- Offers combine only when `offer_stacking_rules` lists the pair. Unknown combinations are alternatives.
- A bank offer needs the full order on the card, so it never combines with a voucher.
- Expired, unverified or members-only offers without the plan are ignored. Codes and windows are versioned.
- Deleting an offer removes its product and stacking rows. All other parent deletes are restricted.
- Savings use prices seen in the last 24 hours with a known delivery charge.

The logical dictionary lists one table per restriction. Offers here have one store and at most one bank, card
and plan, so those are columns. Category scopes and tiers wait for a verified offer that needs them.

## Adding a real offer

Copy the published terms into a reviewed import modelled on the sample file. Record the source, both dates
and every exclusion. Leave `verified_at` empty until the terms have been read in full. Never use a
`SAMPLE_` code for a real offer.

## Category limits and current offers (DW-036)

`offers.eligible_kinds` (migration `AddOfferCategories`) limits an offer to named product kinds. A product
whose kind cannot be read from its title gets no category offer.

[online-rewards.sql](../reference/online-rewards.sql) adds Flipkart SBI and SimplyCLICK, online rates for
six cards and the SBI offer at Flipkart and ICICI and SBI offers at Reliance Digital, read on 22 December
2026. The offers end on 31 December 2026. EMI-only offers and pages without a readable cap were left out.
Apply `AddOfferCategories` after approval and a backup, then run
`./scripts/import-cards.ps1 -Catalog online-rewards`.

## Local review

1. Apply `AddOffers` after approval and a backup. Run `./scripts/import-cards.ps1 -Catalog sample-offers`.
   Grant SELECT on offers, offer_products, offer_stacking_rules and voucher_offers.
2. With the sample source on and no saved cards, search `aster n5 mint 12gb ram 256gb`. Expect Flipkart
   ₹42,048, Amazon ₹42,499 with coupon SAMPLE500 and Croma ₹42,690 with vouchers.
3. Save ICICI Amazon Pay and Amazon Prime. Expect Amazon first. Pay today ₹40,999, effective ₹38,949.05.
4. Remove Prime. The reward falls to 3% and the effective cost rises to ₹39,769.03.

Rollback to `AddProductListings` drops the four tables. API: `GET /api/v1/savings/{variantId}`.
