# DW-027 · Phase 4 · Search and comparison

Status: Awaiting User Review. Not applied to any persistent database. Live providers are untested
because no keys were available. Provider parsing is covered by synthetic fixtures.

```mermaid
erDiagram
    MERCHANTS ||--o{ MERCHANT_DOMAINS : "sells on"
    PRODUCTS ||--o{ PRODUCT_VARIANTS : has
    PRODUCT_VARIANTS ||--o{ MERCHANT_LISTINGS : "is sold as"
    MERCHANTS ||--o{ MERCHANT_LISTINGS : publishes
    MERCHANT_LISTINGS ||--o{ LISTING_PRICE_OBSERVATIONS : "was priced at"
    PRODUCTS {
        bigint id PK
        binary public_id UK
        varchar product_key UK
        varchar name
    }
    PRODUCT_VARIANTS {
        bigint id PK
        binary public_id UK
        bigint product_id FK
        varchar variant_key
        varchar label
    }
    MERCHANT_LISTINGS {
        bigint id PK
        bigint merchant_id FK
        bigint product_variant_id FK
        varchar external_id
        varchar product_url
    }
    LISTING_PRICE_OBSERVATIONS {
        bigint id PK
        bigint merchant_listing_id FK
        varchar provider
        decimal listed_price
        decimal delivery_charge "null when unknown"
        smallint availability
        datetime observed_at
    }
```

## Rules

- Identity comes from the model words, edition words such as Plus or Pro, and colour, RAM, storage, size,
  quantity and pack. Accessories, refurbished items and other editions are rejected.
- A word such as ANC, Gen 2, Fusion or Prime right after the model number names a sibling model, so "Airdopes 141"
  never matches "Airdopes 141 ANC". Elsewhere in a title, as in "with 32 dB ANC", it is only a feature.
- A requested attribute missing from a title makes the listing uncertain. It is shown but never compared.
- The variant is named only from what the priced listings state. A listing that doesn't state the named colour,
  size or storage is uncertain too, because it may be another variant.
- When matches disagree on something the search left open, the user picks a variant first.
- An offer is ranked only with a known price and delivery charge and when it is not sold out. One offer per
  store, three stores at most, and a winner only when two or more stores are ranked.
- Conflicting prices for one page become unknown. "Free delivery over ₹499" is unknown too.
- Links must be HTTPS product pages on an approved domain. Query strings are removed. The API never opens a
  pasted link. It only reads the product name from its address.
- Observations are append-only. A listing keeps its first matched variant so histories never mix.
- A search that finds a saved store page with the same attributes, and differs only in general words such as "shoes"
  or, for a numbered model, in words without a number, is the same product. Its prices
  join the saved variant.

## Differences from the logical dictionary

Categories, brands, images, typed attribute tables and data_providers are left out until a feature needs them.
`provider` is a short code on each observation. Delivery by PIN has no provider yet, so
`listing_availability` is not created and the page says the PIN is unchecked. Two searches that name different
sets of attributes can create two variants for the same item.

## Local review

1. Apply `AddProductListings` after approval and a backup. It adds five stores and nine store domains.
2. Grant the app account SELECT on merchant_domains, and SELECT, INSERT, UPDATE and DELETE on products,
   product_variants, merchant_listings and listing_price_observations.
3. Set the environment variable `Providers__Sample__Enabled` to true and start the API.
4. Open Compare prices from home. Search `aster n5 mint 12gb ram`. Expect a choice of 128 GB or 256 GB.
5. Pick 256 GB. Expect Flipkart ₹42,048, Amazon ₹42,999 and Croma ₹43,490, with Flipkart lowest. Reliance
   Digital, Vijay Sales and Tata CLiQ appear under Not compared with reasons.
6. Search `stride dash running shoes uk 9` and `dewleaf niacinamide serum 30ml`.
7. For live results disable the sample source, add a SerpApi key as described in
   [configuration](../../docs/development/configuration.md) and repeat with a real product.

Rollback to `AddCardBenefits` drops the five tables, their price history and the five added stores.
