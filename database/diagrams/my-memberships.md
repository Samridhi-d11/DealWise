# DW-024 · My Memberships

Phase 3.3 approved design. Three tables reuse the existing users table.
The public plan list is curated. The user's selection is self-reported.

```mermaid
erDiagram
    USERS ||--o{ USER_MEMBERSHIPS : owns
    MERCHANTS ||--o{ MEMBERSHIP_PLANS : offers
    MEMBERSHIP_PLANS ||--o{ USER_MEMBERSHIPS : identifies
    MERCHANTS {
        bigint id PK
        varchar code UK
        varchar name
        varchar website_url
        boolean is_active
    }
    MEMBERSHIP_PLANS {
        bigint id PK
        bigint merchant_id FK
        varchar code
        varchar name
        boolean is_active
    }
    USER_MEMBERSHIPS {
        bigint id PK
        bigint user_id FK
        bigint membership_plan_id FK
        date expires_on "optional, inclusive in India"
    }
```

Use the standard audit fields from the data dictionary on all three tables.
Merchant codes are stable. Unique (merchant_id, code) identifies each plan.
Unique (user_id, membership_plan_id) prevents duplicates. A plan is addressed
by merchant and plan codes. No internal IDs in URLs. Index the plan FK separately.
Deleting the owner cascades to selections. Removing a selection hard-deletes
only that row. Restrict deletion of referenced plans and merchants.

Omit unused logos, start dates and manual selection flags. Derive status from
the current Indian calendar date and optional expiry. Today is active, yesterday
is expired and missing expiry means active as declared by the user.
Disabled catalog entries cannot confer eligibility or be newly selected.
Retain expired selections for renewal or removal. Never infer a subscription
from a card. Keep membership credentials, payments and customer identifiers out.

## Acceptance and delivery

- Profile → My Memberships at `/memberships`. Use the My Cards layout and drawer,
  stacked on small screens. Filter by store or plan, add with optional expiry,
  edit expiry, renew or confirm removal. Show loading, empty, error and retry states.
- Authenticated `/api/v1/memberships` lists plans and owned selections. POST adds,
  PUT and DELETE identify a selection by merchant and plan codes scoped to the caller.
- A missing membership can be suggested only for a relevant merchant and verified
  benefit. Never subtract conditional savings from today's price. Product search
  integration depends on the later comparison and benefits modules.
- Extend the existing domain, application, infrastructure, API and React feature
  folders. Use existing dependencies. No external provider calls at runtime.
- Test UTC to India date boundaries, duplicates, owner isolation, disabled plans,
  invalid inputs, renewal, removal and retries. Verify SQL, fresh install, upgrade,
  rollback and reapplication on disposable MySQL. Rollback drops only these three
  tables and their contents. Preserve any required data first. Local application
  requires separate approval. Verify the resulting schema in HeidiSQL.

## Catalog references

These sources document program names only. Plan tiers, prices, eligibility and
benefits are outside this import.

- [Amazon Prime](https://www.aboutamazon.in/news/retail/new-amazon-prime-membership-plans-in-india)
- [Flipkart Plus](https://stories.flipkart.com/flipkart-plus-premium-loyalty-memberships) and [Black](https://stories.flipkart.com/flipkart-black-loyalty-program-2025)
- [Myntra Insider](https://www.myntra.com/story-at-home)
- [Nykaa Privé](https://www.nykaa.com/nykaa-prive/lp)
- [Tata NeuPass](https://www.tataneu.com/neupass)
- [BigBasket bbStar](https://www.bigbasket.com/bbstar/)
- [Swiggy One](https://www.swiggy.com/corporate/delivering-for-everyone/)
