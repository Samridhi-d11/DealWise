# DW-031 · Phase 8 · Ratings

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

## Not included

Review sentiment is not built. It needs review text from a source that permits reuse, and none has been
approved. Showing sentiment without that evidence would be invented. The review_sources, product_reviews,
sentiment_analyses and sentiment_sources tables stay deferred. Similar products were removed at the product owner's request, so
product_recommendations is no longer planned.

This change also stops invented sample prices from being used once a live provider is configured.

## Local review

1. Apply `AddListingRatings` after approval and a backup. Grant SELECT, INSERT, UPDATE and DELETE.
2. With the sample source on, search `orbit x2`, then `aster n5 mint 12gb ram 256gb`.
3. Expect 4.4 from 5,210 ratings on Flipkart, and Croma's 6 ratings marked as too few.

Rollback to `AddWishlistAndHistory` drops the table.
