# DW-029 · Phase 6 · Lists and budget

Status: Awaiting User Review. Not applied to any persistent database.

```mermaid
erDiagram
    USERS ||--o{ SHOPPING_LISTS : owns
    SHOPPING_LISTS ||--o{ SHOPPING_LIST_ITEMS : contains
    PRODUCT_VARIANTS ||--o{ SHOPPING_LIST_ITEMS : "listed as"
    SHOPPING_LISTS {
        bigint id PK
        binary public_id UK
        bigint user_id FK
        varchar name
        decimal budget_amount "optional"
    }
    SHOPPING_LIST_ITEMS {
        bigint id PK
        bigint shopping_list_id FK
        bigint product_variant_id FK
        int quantity "1 to 10"
    }
```

A user keeps up to 20 lists of 20 products. A variant appears once per list. Deleting a list removes its items
and leaves products and prices alone. Every query is scoped to the owner, so another user's list returns 404.

## How a plan is chosen

- Prices come from observations in the last 24 hours. Products without one are named and left out. A price without its
  delivery charge is used only for a product that has no complete price.
- The whole quantity of a product goes to one store. Each store is one checkout, priced by the DW-028 rules.
- The budget covers what is paid today. Plans within budget win, then the lowest effective cost, then the
  lowest payment, then fewer orders. If nothing fits, the lowest payment is shown with the shortfall.
  When a delivery charge is missing, a plan whose known costs fit is shown as unconfirmed, never as within budget.
- Orders on one card share its statement or monthly reward limit. Transaction limits apply per order.
- Up to 20,000 store combinations are all tried. Larger or slower baskets start from the best single store and
  the cheapest listing of each product, then move one product at a time. The page says the result is approximate.
- Delivery is added per product, because stores do not publish one combined charge. The estimate can be high.

Plans are calculated on request and never stored, so optimization_runs and its related tables stay deferred.
`BasketOptimizerTests` compares 300 random small baskets with a separate exhaustive search.

## Local review

1. Apply `AddShoppingLists` after approval and a backup. Grant SELECT, INSERT, UPDATE and DELETE on both tables.
2. With the sample source on, create a list at `/lists` with a ₹60,000 budget.
3. Search `aster n5 mint 12gb ram 256gb` and add it. Expect a plan within budget.
4. Add `lumo z1 mint 12gb ram 256gb`. Expect the over-budget notice with the lowest payment.
5. Change a quantity, remove a product, then delete the list. Each change recalculates the plan.

Rollback to `AddOffers` drops both tables and their data. Back up first.
API: `/api/v1/lists`, `/api/v1/lists/{id}/items/{variantId}` and `GET /api/v1/lists/{id}/plan`.
