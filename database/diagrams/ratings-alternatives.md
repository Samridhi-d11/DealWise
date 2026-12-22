# DW-031 · Phase 8 · Ratings and alternatives

Status: Awaiting User Review. Not applied to any persistent database.

```mermaid
erDiagram
    MERCHANT_LISTINGS ||--o| LISTING_RATINGS : "rated on"
    LISTING_RATINGS {
        bigint id PK
        bigint merchant_listing_id FK,UK
        varchar provider
        decimal rating_value "above 0, up to 5"
        int rating_count "above 0"
        datetime observed_at
    }
```

## Ratings

- Each rating belongs to one store page and is shown with that store's name. Stores are never averaged.
- A rating without its count is ignored. Fewer than 20 ratings are labelled "Too few to rely on".
- Only the latest value is kept. Google supplies it with the search result, so it costs no extra credit. Field
  names follow the [SerpApi organic results reference](https://serpapi.com/organic-results).
- A store page can combine ratings from several colours or sizes.

## Similar products

A product is suggested only when all of these hold:

- Its title and the chosen title name the same kind, such as phone, laptop, shoes or serum.
- Memory, storage, size, quantity and pack are identical. Colour can differ.
- Both are new, or both are refurbished or used. Accessories never qualify.
- Its full price is within 20% and was seen in the last 24 hours.

Up to three appear, cheapest first, with the price difference and shared specification. They come from prices
DealWise already saw, so early on there are few. Opening the section never calls a provider.

## Not included

Review sentiment is not built. It needs review text from a source that permits reuse, and none has been
approved. Showing sentiment without that evidence would be invented. The review_sources, product_reviews,
sentiment_analyses, sentiment_sources and product_recommendations tables stay deferred.

This change also stops invented sample prices from being used once a live provider is configured.

## Local review

1. Apply `AddListingRatings` after approval and a backup. Grant SELECT, INSERT, UPDATE and DELETE.
2. With the sample source on, search `orbit x2`, then `aster n5 mint 12gb ram 256gb`.
3. Expect 4.4 from 5,210 ratings on Flipkart, and Croma's 6 ratings marked as too few.
4. Expect Orbit X2 under Similar products at ₹39,089, ₹2,959 less.

Rollback to `AddWishlistAndHistory` drops the table. API: `GET /api/v1/products/{variantId}/alternatives`.
