# DW-022 · Phase 3.1 · My Cards

Approved for disposable testing. The existing users table owns saved selections. Five
tables cover issuer identity, products, networks, valid combinations and user selections.
The diagram shows business keys and references. Audit and display fields follow the
[data dictionary](../data-dictionary.md).

```mermaid
erDiagram
    BANKS ||--o{ CARD_PRODUCTS : issues
    CARD_PRODUCTS ||--o{ CARD_PRODUCT_NETWORKS : supports
    CARD_NETWORKS ||--o{ CARD_PRODUCT_NETWORKS : identifies
    USERS ||--o{ USER_CARDS : saves
    CARD_PRODUCTS ||--o{ USER_CARDS : selects
    CARD_PRODUCT_NETWORKS |o--o{ USER_CARDS : "if network known"
    BANKS {
        bigint id PK
        varchar code UK
        varchar name
    }
    CARD_PRODUCTS {
        bigint id PK
        bigint bank_id FK
        varchar code
        varchar name
        varchar card_type
        varchar source_url
        datetime observed_utc
    }
    CARD_NETWORKS {
        bigint id PK
        varchar code UK
        varchar name
    }
    CARD_PRODUCT_NETWORKS {
        bigint card_product_id PK,FK
        bigint card_network_id PK,FK
    }
    USER_CARDS {
        bigint id PK
        bigint user_id FK
        bigint card_product_id FK
        bigint card_network_id FK "nullable"
        bigint network_key "generated"
    }
```

## Decision rules

- BANKS identifies issuers. SBI Card and State Bank of India use separate codes.
  Amazon and Flipkart are partners. Merchant links remain in the wider ERD for later work.
- Unique (bank_id, code) identifies one issued variant. Credit and debit have
  distinct codes even when their display names match. Network options share a product
  unless the issuer defines distinct variants. Membership status never creates a product.
- Keep the latest reviewed issuer URL and UTC observation on the product. Network pairs
  must be supported by that observation. A failed refresh cannot remove mappings.
  Review evidence changes before importing. Never treat a page title as proof of a rate.
- USER_CARDS always references a product. When a network is known, the composite
  foreign key (card_product_id, card_network_id) must match a supported pair.
  NULL means unknown. Never infer it from available options. Suppress restricted benefits.
- Unique (user_id, card_product_id, network_key) uses COALESCE(card_network_id, 0)
  with positive network IDs. This prevents duplicate unknown selections too.
  Authorize by owner. Hard-delete selections on removal or approved owner erasure.
  Restrict deletion of referenced catalog rows. Retire products instead.
  Never store payment credentials.

## Live collection and local review

The [snapshot](../../backend/tests/DealWise.UnitTests/Cards/catalog.json) records each
issuer URL, matched title fragment, UTC observation and supported networks.
The [PowerShell 7 collector](../../scripts/collect-card-catalog.ps1) uses ten curated
targets. Codes, short names and types are curated. It checks issuer titles, including
the SBI Card FAQ, and extracts only explicitly recognized network lists.
An empty list means insufficient evidence. This sample does not establish current
issuance, reward amounts, account eligibility or coverage of all Indian cards.

From the repository root, preview live results with `./scripts/collect-card-catalog.ps1`.
Only `-Refresh` replaces the local fixture after all pages pass. Review the diff.
Run `dotnet test backend/tests/DealWise.UnitTests --no-restore` offline.
Expect ten distinct products split evenly by type. Check HDFC Millennia and Axis
Flipkart resolve separately by type. SBI Global lists three networks and Axis
Flipkart Debit lists two in this observation.

## Approval boundary

Migration `20261222061748_AddMyCards` adds the five tables without importing catalog data.
Codes allow 64 characters, names 160, URLs 2048 and optional nicknames 80.
Deleting an owner cascades only to their saved selections within this module.
Run `./scripts/test-mysql.ps1 -Accounts` on Windows with disposable MySQL.
Rollback to `RemoveUnusedIdentityTables` drops all five tables and their contents.
Preserve any required card data before rollback. Existing users and addresses must survive.
Persistent application and HeidiSQL verification require separate approval.
