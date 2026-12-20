# Logical data dictionary

DW-007 · 68 proposed tables across seven [relationship views](diagrams/dealwise-erd.md). This is the full product model. Create only approved slices in [migration order](migration-plan.md). Physical provider mappings and SQL still require review.

## Reading the model

- Default PK is generated signed BIGINT `id`. Pair PK means the two listed foreign keys together replace id. Identity framework keys take precedence, including integer claim IDs. Foreign keys use the type of their target. The diagram resolves ambiguous names. A question mark means nullable.
- `public_id` is a required unique UUID v4 in BINARY(16). Use one tested byte order. Expose IDs as strings. Codes are stable, names editable. Index every foreign key unless already covered by a leftmost index prefix.
- `audit` expands to created_at, created_by?, updated_at?, updated_by?. Actor IDs are nullable BIGINT. `window` means valid_from inclusive and valid_until? exclusive. `evidence` means source_url and verified_at? with an unknown date preventing verified use.
- Store UTC instants as DATETIME(6), delivery dates as DATE, flags as BOOLEAN, counts as INT, money as DECIMAL(18,2) INR, rates and conversion factors as DECIMAL(18,6). Require nonnegative prices and charges. A percentage of 5 means 5%. Bound percentages to 0–100. Unknown money stays NULL.
- Use SMALLINT with explicit, immutable enum codes for fixed states, types and methods. Validate allowed values and emit stable strings. Use dedicated reference records for configurable values. JSON is limited to versioned rule parameters, optional extra specifications, lists of feedback points and sanitized snapshots. Validate against the corresponding schema and reject executable expressions.
- Postal codes use CHAR(6), ISO currency codes CHAR(3), phones VARCHAR(20), email and normalized login fields VARCHAR(256), full name VARCHAR(150), labels VARCHAR(50), address lines VARCHAR(200), geographical fields VARCHAR(100), ordinary names VARCHAR(200), stable codes VARCHAR(64), URLs up to 2048 characters, longer explanations TEXT. Confirm provider identifier lengths and collations against real samples.
- Identity fields include user_name, normalized_user_name, email, normalized_email, email_confirmed, phone_number_confirmed, password_hash, security_stamp, concurrency_stamp, two_factor_enabled, lockout_enabled, lockout_end? and access_failed_count. Use Identity-managed storage and nullability with application validation for password registration. Require unique normalized username and email. Contact phone is unverified and never identifies the login.
- Name keys and indexes consistently as pk_table, fk_child_parent_role, uq_table_purpose, ix_table_purpose and ck_table_rule. Shorten long names deterministically during provider review. Check date ordering, quantity, bounds and mutually exclusive sources at both validation and persistence boundaries where supported.

## 1. Accounts and addresses

| Entity table | Fields in addition to default key | Constraints and access paths |
| --- | --- | --- |
| `users` | full_name, phone_number, is_active, last_login_at?, created_at, updated_at?, Identity fields | Unique normalized email and username. Required contact phone. Email is the login. |
| `roles` | name, normalized_name, description?, concurrency_stamp? | Unique normalized_name |
| `user_roles` | user_id, role_id | Pair PK |
| `user_claims` | user_id, claim_type?, claim_value? | Identity key |
| `role_claims` | role_id, claim_type?, claim_value? | Identity key |
| `user_logins` | user_id, login_provider, provider_key, provider_display_name? | PK login_provider + provider_key |
| `user_tokens` | user_id, login_provider, name, value? | PK user_id + login_provider + name |
| `refresh_tokens` | user_id, replaced_by_token_id?, token_hash, session_id, token_family_id, created_at, expires_at, revoked_at?, revocation_reason? | Unique token_hash and successor. Index user and session, expiry |
| `authentication_events` | user_id?, event_type, is_successful, failure_reason_code?, occurred_at, correlation_id | Index user and time. No sensitive payload |
| `user_addresses` | user_id, public_id, address_type, custom_label?, address_line_1, address_line_2?, address_line_3?, address_line_4?, city, district?, state, postal_code, is_default, audit | Unique generated default owner. Index user |
| `postal_offices` | external_office_id?, postal_code, office_name, office_type?, locality?, city?, district?, state, is_active, source, imported_at | Index postal_code. Unique known external ID per source |

## 2. Wallet and merchant catalog

| Entity table | Fields in addition to default key | Constraints and access paths |
| --- | --- | --- |
| `merchants` | code, name, website_url, logo_url?, is_active, audit | Unique code |
| `merchant_domains` | merchant_id, hostname | Unique normalized hostname |
| `banks` | code, name, logo_url?, is_active, audit | Unique code |
| `card_networks` | code, name, is_active, audit | Unique code |
| `card_products` | bank_id, code, name, card_type, image_url?, is_active, audit | Unique bank and code per issued variant |
| `card_partners` | card_product_id, merchant_id | Pair PK for co-brands |
| `card_product_networks` | card_product_id, card_network_id | Pair PK |
| `user_cards` | user_id, card_product_id, card_network_id?, public_id, nickname?, is_active, audit | Composite FK to supported network pair when supplied. Deduplicate by user, product and network including unknown |
| `membership_plans` | merchant_id, code, name, is_active, audit | Unique merchant and code |
| `user_memberships` | user_id, membership_plan_id, starts_at?, expires_at?, is_active, audit | Unique user and plan |
| `reward_programs` | bank_id, code, name, inr_per_point?, window, evidence, audit | Unique bank, code and valid_from |
| `card_benefits` | card_product_id, merchant_id?, membership_plan_id?, reward_program_id?, benefit_code, benefit_type, calculation_type, benefit_value, spend_unit?, minimum_spend?, maximum_benefit?, cap_period?, spend_channel, priority, window, evidence, audit | Unique product, benefit_code and valid_from |
| `card_benefit_rules` | card_benefit_id, rule_type, parameters, is_exclusion | Index benefit |

## 3. Product identity and pricing

| Entity table | Fields in addition to default key | Constraints and access paths |
| --- | --- | --- |
| `categories` | parent_id?, code, name, is_active, audit | Unique code. Prevent cycles |
| `brands` | code, name, is_active, audit | Unique code |
| `products` | category_id, brand_id, public_id, name, model_code?, is_active, audit | Index brand and model |
| `product_variants` | product_id, public_id, variant_key, extra_specs?, is_active, audit | Unique product and normalized variant_key |
| `product_images` | product_variant_id, url, display_order | Unique variant and position |
| `attribute_definitions` | category_id, code, name, data_type, unit?, required_for_match | Unique category and code |
| `variant_attributes` | product_variant_id, attribute_definition_id, text_value?, number_value?, bool_value?, date_value? | Pair PK. Exactly one typed value |
| `product_identifiers` | product_variant_id, scheme, issuer, identifier | Unique scheme, issuer and verified identifier |
| `data_providers` | code, name, is_active | Unique code. No credentials |
| `merchant_listings` | merchant_id, product_variant_id?, external_product_id, seller_key, seller_name?, product_url, listing_title, match_status, product_condition, last_checked_at, is_active, audit | Unique merchant, external variant listing ID and seller key. Confirmed match requires variant |
| `listing_price_observations` | merchant_listing_id, provider_id, listed_price, mrp?, currency, observed_at, collected_at | Unique listing, provider and observed_at. Index listing and observed_at |
| `listing_availability` | merchant_listing_id, provider_id, postal_code, availability_status, delivery_status, delivery_charge?, estimated_delivery_from?, estimated_delivery_to?, checked_at, expires_at | Unique listing, PIN and provider for public checks. Index expiry |

## 4. Promotions and vouchers

| Entity table | Fields in addition to default key | Constraints and access paths |
| --- | --- | --- |
| `offers` | code, title, offer_type, calculation_type, discount_value?, minimum_order_value?, maximum_discount?, application_level, timing, terms, verification_status, is_active, window, evidence, audit | Unique code and valid_from |
| `coupons` | offer_id, code, redemption_terms?, audit | Unique offer and code |
| `offer_merchants` | offer_id, merchant_id | Pair PK |
| `offer_banks` | offer_id, bank_id | Pair PK |
| `offer_cards` | offer_id, card_product_id | Pair PK |
| `offer_categories` | offer_id, category_id | Pair PK |
| `offer_product_variants` | offer_id, product_variant_id | Pair PK |
| `offer_memberships` | offer_id, membership_plan_id | Pair PK |
| `offer_rules` | offer_id, rule_type, parameters, is_exclusion | Index offer |
| `offer_tiers` | offer_id, minimum_spend, upper_bound?, rate_or_amount, calculation_type | Unique offer and minimum. No overlapping tiers |
| `offer_stacking_rules` | offer_id, other_offer_id, stacking_rule_type, parameters? | Pair PK. Canonical order for symmetric pairing |
| `gift_card_providers` | code, name, website_url, is_active, audit | Unique code |
| `gift_card_offers` | gift_card_provider_id, merchant_id, calculation_type, discount_value, terms, window, evidence, audit | Index merchant, provider and validity |
| `gift_card_denominations` | gift_card_offer_id, face_value | Unique offer and face value |

## 5. Search, savings and comparison

| Entity table | Fields in addition to default key | Constraints and access paths |
| --- | --- | --- |
| `search_history` | user_id, product_variant_id?, search_type, sanitized_query, postal_code?, searched_at | Index user and time |
| `comparisons` | user_id, product_variant_id, public_id, postal_code, calculated_at, expires_at, policy_version | Index user and time |
| `comparison_results` | comparison_id, price_observation_id, original_price, delivery_status, delivery_charge?, instant_discount, payable_amount?, cashback_amount?, effective_amount?, rank?, checked_at, assumptions | Unique comparison and non-null rank. Listing comes from price observation |
| `comparison_discounts` | comparison_result_id, offer_id?, card_benefit_id?, gift_card_offer_id?, amount, timing, application_order, evidence_snapshot | Exactly one source. Unique result and order |
| `wishlist_items` | user_id, product_variant_id, added_at | Unique user and variant |

## 6. Shopping lists and saved plans

| Entity table | Fields in addition to default key | Constraints and access paths |
| --- | --- | --- |
| `shopping_lists` | user_id, public_id, name, budget_amount?, audit | Index user |
| `shopping_list_items` | shopping_list_id, product_variant_id, quantity, audit | Unique list and variant. Positive quantity |
| `optimization_runs` | shopping_list_id, postal_code, budget_amount?, calculated_at, expires_at, policy_version, input_snapshot | Index list and time |
| `optimization_plans` | optimization_run_id, strategy, payable_amount, effective_amount?, assumptions | One saved winner per run initially |
| `optimization_orders` | optimization_plan_id, merchant_id, delivery_charge, payable_amount, effective_amount? | Index plan. One basket per checkout |
| `optimization_order_items` | optimization_order_id, price_observation_id, quantity, unit_price | Index order. Positive quantity |
| `optimization_discounts` | optimization_order_id, offer_id?, card_benefit_id?, gift_card_offer_id?, amount, timing, application_order, evidence_snapshot | Exactly one source. Unique order and sequence |

## 7. Reviews and alternatives

| Entity table | Fields in addition to default key | Constraints and access paths |
| --- | --- | --- |
| `listing_ratings` | merchant_listing_id, provider_id, rating, rating_scale, review_count?, observed_at | Unique listing, provider and time |
| `review_sources` | product_variant_id, merchant_listing_id?, provider_id, source_type, source_url, retrieved_at, expires_at | Index variant and time |
| `product_reviews` | review_source_id, external_review_id, permitted_excerpt?, published_at? | Unique source and external ID |
| `sentiment_analyses` | product_variant_id, status, sentiment_label?, summary?, positive_points?, negative_points?, model_name, analyzed_at, expires_at | Index variant and time |
| `sentiment_sources` | sentiment_analysis_id, review_source_id | Pair PK |
| `product_recommendations` | product_variant_id, alternative_id, reason, generated_at, expires_at | Unique directional pair. Reject self-reference |
