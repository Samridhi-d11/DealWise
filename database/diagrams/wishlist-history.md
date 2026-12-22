# DW-030 · Phase 7 · Wishlist and search history

Status: Awaiting User Review. Not applied to any persistent database.

```mermaid
erDiagram
    USERS ||--o{ WISHLIST_ITEMS : saves
    PRODUCT_VARIANTS ||--o{ WISHLIST_ITEMS : "saved as"
    USERS ||--o{ SEARCH_HISTORY : searched
    WISHLIST_ITEMS {
        bigint id PK
        bigint user_id FK
        bigint product_variant_id FK
    }
    SEARCH_HISTORY {
        bigint id PK
        binary public_id UK
        bigint user_id FK
        varchar query
        datetime searched_at
    }
```

- A wishlist holds up to 100 exact variants. Saving twice changes nothing. There are no price alerts.
- The wishlist shows the lowest full price seen in the last 24 hours, or says there is none.
- History keeps the 50 most recent different searches. Repeating one moves it to the top.
- Only searches that matched a product are kept. A pasted link is stored as the product name, because links
  carry tracking data. Text with an email address or ten or more digits in a row is never stored.
- Failing to save history never fails a search.
- Every query is scoped to the owner. Deletes are permanent, and deleting a user removes both.

## Local review

1. Apply `AddWishlistAndHistory` after approval and a backup. Grant SELECT, INSERT, UPDATE and DELETE on both.
2. Search `aster n5 mint 12gb ram 256gb`, save it, then open `/wishlist`. Expect ₹42,048 at Flipkart.
3. Open the link. Expect the same variant with "In wishlist".
4. Open `/history`. Remove one search, then clear the rest and confirm.

Rollback to `AddShoppingLists` drops both tables and their data. Back up first.
API: `/api/v1/wishlist/{variantId}` and `/api/v1/history/{id}`.
