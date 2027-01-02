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

## Review topics and offers on store pages

`GET /api/v1/products/{variantId}/insights` reads the store pages when the shopper asks.

- It reads up to six stores: those the last search showed, then those saved for the variant. A shown page whose variant
  isn't confirmed is read too and labelled. Shown pages are kept in memory for 24 hours.
- Amazon topics, counts and offers come from SerpApi. Other pages are read by Tavily and then by Gemini.
- Gemini only points at text. C# drops every topic or offer whose quote is not on the page, and every amount or
  coupon code that is not inside its quote. The summary is written by C# from
  the proven topics only, never by the AI, and is labelled.
- Offers found this way are unchecked, so they never change a price, a saving or a plan. Only imported offers with
  verified terms do.
- Nothing is saved to the database. The review_sources, product_reviews, sentiment_analyses and sentiment_sources
  tables stay deferred. Check each provider's and store's terms before storing or publishing review text.
- Similar products were removed at the product owner's request, so product_recommendations is not planned.

This change also stops invented sample prices from being used once a live provider is configured.

## Local review

1. Apply `AddListingRatings` after approval and a backup. Grant SELECT, INSERT, UPDATE and DELETE.
2. With the sample source on, search `orbit x2`, then `aster n5 mint 12gb ram 256gb`.
3. Expect 4.4 from 5,210 ratings on Flipkart, and Croma's 6 ratings marked as too few.

Rollback to `AddWishlistAndHistory` drops the table.
