# DealWise · Conceptual ER diagram

DW-007 · Design approved. Each view shows incoming foreign keys to one module. Repeated names refer to the same entity across views. Read the label as the child column. A circle at the parent end means the link is optional. See the [dictionary](../data-dictionary.md) for uniqueness, including one-to-one constraints, and the [design decisions](../design.md) for lifecycle rules.

Start with one purchase. A user selects a PIN, a search identifies a variant, several merchants list it and each price observation belongs to one listing. A comparison evaluates dated observations. A saved order can refer back to those same observations.

```mermaid
erDiagram
    USERS ||--o{ USER_ADDRESSES : owns
    USERS ||--o{ COMPARISONS : requests
    PRODUCT_VARIANTS ||--o{ COMPARISONS : matches
    PRODUCT_VARIANTS |o--o{ MERCHANT_LISTINGS : identifies
    MERCHANTS ||--o{ MERCHANT_LISTINGS : publishes
    MERCHANT_LISTINGS ||--o{ LISTING_PRICE_OBSERVATIONS : prices
    MERCHANT_LISTINGS ||--o{ LISTING_AVAILABILITY : serves
    LISTING_PRICE_OBSERVATIONS ||--o{ COMPARISON_RESULTS : supports
    COMPARISONS ||--o{ COMPARISON_RESULTS : ranks
    COMPARISON_RESULTS ||--o{ COMPARISON_DISCOUNTS : explains
    USERS ||--o{ SHOPPING_LISTS : owns
    SHOPPING_LISTS ||--o{ SHOPPING_LIST_ITEMS : contains
    PRODUCT_VARIANTS ||--o{ SHOPPING_LIST_ITEMS : selects
```

Postal offices provide suggestions by PIN. Saved addresses retain the confirmed text. A temporary PIN creates no address. Audit actor IDs have no physical FK.

## 1. Accounts and addresses

```mermaid
erDiagram
    USERS ||--o{ REFRESH_TOKENS : user_id
    REFRESH_TOKENS |o--o| REFRESH_TOKENS : replaced_by_token_id
    USERS |o--o{ AUTHENTICATION_EVENTS : user_id
    USERS ||--o{ USER_ADDRESSES : user_id
    POSTAL_OFFICES {
        bigint id PK
        string postal_code
        string office_name
    }
```

## 2. My Cards and merchant catalog

See [DW-022 My Cards review](my-cards.md) for the proposed keys, source tracking and optional network constraint.
See [DW-024 My Memberships](my-memberships.md) for merchant and plan keys, expiry and ownership.
See [DW-026 Card benefits](card-benefits.md) for rate selection, caps and evidence.

```mermaid
erDiagram
    MERCHANTS ||--o{ MERCHANT_DOMAINS : merchant_id
    BANKS ||--o{ CARD_PRODUCTS : bank_id
    CARD_PRODUCTS ||--o{ CARD_PARTNERS : card_product_id
    MERCHANTS ||--o{ CARD_PARTNERS : merchant_id
    CARD_PRODUCTS ||--o{ CARD_PRODUCT_NETWORKS : card_product_id
    CARD_NETWORKS ||--o{ CARD_PRODUCT_NETWORKS : card_network_id
    USERS ||--o{ USER_CARDS : user_id
    CARD_PRODUCTS ||--o{ USER_CARDS : card_product_id
    CARD_PRODUCT_NETWORKS |o--o{ USER_CARDS : supported_pair
    MERCHANTS ||--o{ MEMBERSHIP_PLANS : merchant_id
    USERS ||--o{ USER_MEMBERSHIPS : user_id
    MEMBERSHIP_PLANS ||--o{ USER_MEMBERSHIPS : membership_plan_id
    BANKS ||--o{ REWARD_PROGRAMS : bank_id
    CARD_PRODUCTS ||--o{ CARD_BENEFITS : card_product_id
    MERCHANTS |o--o{ CARD_BENEFITS : merchant_id
    MEMBERSHIP_PLANS |o--o{ CARD_BENEFITS : membership_plan_id
    REWARD_PROGRAMS |o--o{ CARD_BENEFITS : reward_program_id
    CARD_BENEFITS ||--o{ CARD_BENEFIT_RULES : card_benefit_id
```

## 3. Product identity and pricing

```mermaid
erDiagram
    CATEGORIES |o--o{ CATEGORIES : parent_id
    CATEGORIES ||--o{ PRODUCTS : category_id
    BRANDS ||--o{ PRODUCTS : brand_id
    PRODUCTS ||--o{ PRODUCT_VARIANTS : product_id
    PRODUCT_VARIANTS ||--o{ PRODUCT_IMAGES : product_variant_id
    CATEGORIES ||--o{ ATTRIBUTE_DEFINITIONS : category_id
    PRODUCT_VARIANTS ||--o{ VARIANT_ATTRIBUTES : product_variant_id
    ATTRIBUTE_DEFINITIONS ||--o{ VARIANT_ATTRIBUTES : attribute_definition_id
    PRODUCT_VARIANTS ||--o{ PRODUCT_IDENTIFIERS : product_variant_id
    MERCHANTS ||--o{ MERCHANT_LISTINGS : merchant_id
    PRODUCT_VARIANTS |o--o{ MERCHANT_LISTINGS : product_variant_id
    MERCHANT_LISTINGS ||--o{ LISTING_PRICE_OBSERVATIONS : merchant_listing_id
    DATA_PROVIDERS ||--o{ LISTING_PRICE_OBSERVATIONS : provider_id
    MERCHANT_LISTINGS ||--o{ LISTING_AVAILABILITY : merchant_listing_id
    DATA_PROVIDERS ||--o{ LISTING_AVAILABILITY : provider_id
```

See [DW-027 Product search](product-search.md) for the tables implemented so far.

## 4. Promotions and vouchers

```mermaid
erDiagram
    OFFERS ||--o{ COUPONS : offer_id
    OFFERS ||--o{ OFFER_MERCHANTS : offer_id
    MERCHANTS ||--o{ OFFER_MERCHANTS : merchant_id
    OFFERS ||--o{ OFFER_BANKS : offer_id
    BANKS ||--o{ OFFER_BANKS : bank_id
    OFFERS ||--o{ OFFER_CARDS : offer_id
    CARD_PRODUCTS ||--o{ OFFER_CARDS : card_product_id
    OFFERS ||--o{ OFFER_CATEGORIES : offer_id
    CATEGORIES ||--o{ OFFER_CATEGORIES : category_id
    OFFERS ||--o{ OFFER_PRODUCT_VARIANTS : offer_id
    PRODUCT_VARIANTS ||--o{ OFFER_PRODUCT_VARIANTS : product_variant_id
    OFFERS ||--o{ OFFER_MEMBERSHIPS : offer_id
    MEMBERSHIP_PLANS ||--o{ OFFER_MEMBERSHIPS : membership_plan_id
    OFFERS ||--o{ OFFER_RULES : offer_id
    OFFERS ||--o{ OFFER_TIERS : offer_id
    OFFERS ||--o{ OFFER_STACKING_RULES : offer_id
    OFFERS ||--o{ OFFER_STACKING_RULES : other_offer_id
    GIFT_CARD_PROVIDERS ||--o{ GIFT_CARD_OFFERS : gift_card_provider_id
    MERCHANTS ||--o{ GIFT_CARD_OFFERS : merchant_id
    GIFT_CARD_OFFERS ||--o{ GIFT_CARD_DENOMINATIONS : gift_card_offer_id
```

See [DW-028 Offers and savings](offers.md), [DW-029 Lists and budget](shopping-lists.md),
[DW-030 Wishlist and history](wishlist-history.md), [DW-031 Ratings](ratings-alternatives.md)
and [DW-032 Price history](price-history.md) for the tables implemented so far.

## 5. Search, savings and comparison

```mermaid
erDiagram
    USERS ||--o{ SEARCH_HISTORY : user_id
    PRODUCT_VARIANTS |o--o{ SEARCH_HISTORY : product_variant_id
    USERS ||--o{ COMPARISONS : user_id
    PRODUCT_VARIANTS ||--o{ COMPARISONS : product_variant_id
    COMPARISONS ||--o{ COMPARISON_RESULTS : comparison_id
    LISTING_PRICE_OBSERVATIONS ||--o{ COMPARISON_RESULTS : price_observation_id
    COMPARISON_RESULTS ||--o{ COMPARISON_DISCOUNTS : comparison_result_id
    OFFERS |o--o{ COMPARISON_DISCOUNTS : offer_id
    CARD_BENEFITS |o--o{ COMPARISON_DISCOUNTS : card_benefit_id
    GIFT_CARD_OFFERS |o--o{ COMPARISON_DISCOUNTS : gift_card_offer_id
    USERS ||--o{ WISHLIST_ITEMS : user_id
    PRODUCT_VARIANTS ||--o{ WISHLIST_ITEMS : product_variant_id
```

## 6. Shopping lists and saved plans

```mermaid
erDiagram
    USERS ||--o{ SHOPPING_LISTS : user_id
    SHOPPING_LISTS ||--o{ SHOPPING_LIST_ITEMS : shopping_list_id
    PRODUCT_VARIANTS ||--o{ SHOPPING_LIST_ITEMS : product_variant_id
    SHOPPING_LISTS ||--o{ OPTIMIZATION_RUNS : shopping_list_id
    OPTIMIZATION_RUNS ||--o| OPTIMIZATION_PLANS : optimization_run_id
    OPTIMIZATION_PLANS ||--o{ OPTIMIZATION_ORDERS : optimization_plan_id
    MERCHANTS ||--o{ OPTIMIZATION_ORDERS : merchant_id
    OPTIMIZATION_ORDERS ||--o{ OPTIMIZATION_ORDER_ITEMS : optimization_order_id
    LISTING_PRICE_OBSERVATIONS ||--o{ OPTIMIZATION_ORDER_ITEMS : price_observation_id
    OPTIMIZATION_ORDERS ||--o{ OPTIMIZATION_DISCOUNTS : optimization_order_id
    OFFERS |o--o{ OPTIMIZATION_DISCOUNTS : offer_id
    CARD_BENEFITS |o--o{ OPTIMIZATION_DISCOUNTS : card_benefit_id
    GIFT_CARD_OFFERS |o--o{ OPTIMIZATION_DISCOUNTS : gift_card_offer_id
```

## 7. Reviews and alternatives

```mermaid
erDiagram
    MERCHANT_LISTINGS ||--o{ LISTING_RATINGS : merchant_listing_id
    DATA_PROVIDERS ||--o{ LISTING_RATINGS : provider_id
    PRODUCT_VARIANTS ||--o{ REVIEW_SOURCES : product_variant_id
    MERCHANT_LISTINGS |o--o{ REVIEW_SOURCES : merchant_listing_id
    DATA_PROVIDERS ||--o{ REVIEW_SOURCES : provider_id
    REVIEW_SOURCES ||--o{ PRODUCT_REVIEWS : review_source_id
    PRODUCT_VARIANTS ||--o{ SENTIMENT_ANALYSES : product_variant_id
    SENTIMENT_ANALYSES ||--o{ SENTIMENT_SOURCES : sentiment_analysis_id
    REVIEW_SOURCES ||--o{ SENTIMENT_SOURCES : review_source_id
    PRODUCT_VARIANTS ||--o{ PRODUCT_RECOMMENDATIONS : product_variant_id
    PRODUCT_VARIANTS ||--o{ PRODUCT_RECOMMENDATIONS : alternative_id
```
