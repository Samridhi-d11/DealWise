# DW-026 · Phase 3.4 · Dated card benefits

Status: Accepted in local review on 22 December 2026. Applied to the local development database.

```mermaid
erDiagram
    BANKS ||--o{ REWARD_PROGRAMS : runs
    CARD_PRODUCTS ||--o{ CARD_BENEFITS : earns
    REWARD_PROGRAMS |o--o{ CARD_BENEFITS : "paid in points"
    MERCHANTS |o--o{ CARD_BENEFITS : "limited to"
    MEMBERSHIP_PLANS |o--o{ CARD_BENEFITS : requires
    REWARD_PROGRAMS {
        bigint id PK
        bigint bank_id FK
        varchar code
        decimal inr_per_point "null when unconfirmed"
        datetime verified_at
    }
    CARD_BENEFITS {
        bigint id PK
        bigint card_product_id FK
        bigint merchant_id FK "nullable"
        bigint membership_plan_id FK "nullable"
        bigint reward_program_id FK "nullable"
        varchar benefit_code
        smallint calculation
        decimal benefit_value
        decimal maximum_benefit
        datetime valid_from
        datetime valid_until "exclusive"
        datetime verified_at "null blocks use"
    }
```

## Rules

- Unique (card_product_id, benefit_code, valid_from) identifies one version of one rate. Unique
  (bank_id, code) identifies a reward program. All parent deletes are restricted.
- Rates on a card are alternatives. Store plus membership beats store, store beats membership,
  any of them beats a channel-only rate, and the fallback is last. Priority breaks ties. Rates never add up.
- Unverified, expired and future rates are ignored. Two live versions of one rate, or an unbroken tie,
  return Ambiguous with no amount.
- Percentages and points round down to paise. A cap applies in the benefit's own unit. Points without a
  verified conversion are shown as points only.
- An inactive or expired Prime membership falls back to the store rate. The Prime amount is offered as a
  separate suggestion and never included in the user's own estimate.
- Percentage caps, point units and windows are enforced by check constraints. Optional columns are
  coalesced because MySQL accepts a check that evaluates to NULL.

`card_benefit_rules` from the logical dictionary is left out until product categories exist. Until then
the page tells the user that issuer exclusions such as gold, fuel, rent and EMI may reduce an estimate.

## Evidence

[card-benefits.sql](../reference/card-benefits.sql) was reviewed on 22 December 2026. `valid_from` is the
first observation date because the issuer pages give no start date.

| Card | Rates used | Source |
| --- | --- | --- |
| ICICI Amazon Pay | 5% at Amazon with Prime, 3% without, 1% elsewhere, no cap | [Issuer FAQ](https://www.icici.bank.in/personal-banking/cards/credit-card/amazon-pay-credit-card/faq) |
| SBI Card Cashback | 5% online and 1% offline, each capped at ₹2,000 per statement | [Issuer FAQ](https://www.sbicard.com/en/faq/cashback-sbi-card-faq.page) |
| HDFC Millennia credit | Stored unverified. The page omits the earning cap | [Issuer page](https://www.hdfc.bank.in/credit-cards/millennia-credit-card) |

Axis Flipkart, Axis ACE and the five debit cards have no rates. Their pages did not show terms that could
be checked. ICICI also pays 2% at partner stores and on Amazon digital purchases. Neither is modelled yet.

## Local review

1. Stop the API, apply `AddCardBenefits` after approval and a backup, then run
   `./scripts/import-cards.ps1 -Catalog card-benefits`. Expect nine rates, five of them verified.
2. For an existing app account grant SELECT on reward_programs and card_benefits.
3. Save the ICICI Amazon Pay card without Prime. Open My profile, Check benefits, Amazon, ₹10,000.
   Expect ₹300 and a suggestion of ₹500 with Prime.
4. Add Amazon Prime and check again. Expect ₹500. Set its expiry to yesterday. Expect ₹300.
5. Check the same card at Flipkart. Expect ₹100 with or without Prime.
6. Check the SBI Cashback card at ₹50,000. Expect ₹2,000 and the limit notice.

Rollback to `AddMemberships` drops both tables and their contents. No user data is stored in them.
API: `GET /api/v1/benefits?merchant=AMAZON&amount=10000` and `GET /api/v1/merchants`, both authenticated.
