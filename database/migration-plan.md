# DW-007 · Migration and acceptance plan

DW-015 · [Phase 2.1 account persistence](diagrams/account-persistence-erd.md) implements steps 1 and 2 for disposable testing. DW-017 limits step 3 to email and password accounts. Stop application writes, verify all six tables are empty and test the backup before applying it. The approved account-first order supersedes the paused discovery proposal. Future catalog work must extend the same snapshot. All remaining steps are proposals following [foreign key dependencies](diagrams/dealwise-erd.md).

| Step | Migration | Table changes |
| --- | --- | --- |
| 1 | InitialIdentity | users, roles, user_roles, user_claims, role_claims, user_logins, user_tokens, refresh_tokens, authentication_events |
| 2 | AddAddresses | user_addresses, postal_offices |
| 3 | RemoveUnusedIdentityTables | Remove empty roles, user_roles, role_claims, user_claims, user_logins and user_tokens. Rollback restores empty definitions. |
| 4 | AddMyCards | banks, card_networks, card_products, card_product_networks, user_cards |
| 5 | AddMemberships | merchants, membership_plans, user_memberships |
| 5a | AddMerchantLinks | merchant_domains, card_partners (deferred) |
| 6 | AddCardBenefits | reward_programs, card_benefits (card_benefit_rules deferred to categories) |
| 6a | AddProductListings | merchant_domains, products, product_variants, merchant_listings, listing_price_observations. Replaces the parts of 7 and 8 that search needs |
| 7 | AddProductCatalog | categories, brands, products, product_variants, product_images, attribute_definitions, variant_attributes, product_identifiers |
| 8 | AddListingsAndObservations | data_providers, merchant_listings, listing_price_observations, listing_availability |
| 8a | AddOffers | offers, offer_products, offer_stacking_rules, voucher_offers. Replaces the parts of 9 and 10 in use |
| 8b | AddShoppingLists | shopping_lists, shopping_list_items. Replaces the list part of 12 |
| 8c | AddWishlistAndHistory | wishlist_items, search_history. Replaces those parts of 11 and 12 |
| 8d | AddListingRatings | listing_ratings. Replaces that part of 14 |
| 9 | AddPromotions | offers, coupons, offer_merchants, offer_banks, offer_cards, offer_categories, offer_product_variants, offer_memberships, offer_rules, offer_tiers, offer_stacking_rules |
| 10 | AddVouchers | gift_card_providers, gift_card_offers, gift_card_denominations |
| 11 | AddComparisons | search_history, comparisons, comparison_results, comparison_discounts |
| 12 | AddWishlistAndLists | wishlist_items, shopping_lists, shopping_list_items |
| 13 | AddSavedPlans | optimization_runs, optimization_plans, optimization_orders, optimization_order_items, optimization_discounts |
| 14 | AddProductResearch | listing_ratings, review_sources, product_reviews, sentiment_analyses, sentiment_sources, product_recommendations |

## Before the first migration

1. Approve the ERD, physical mappings and first slice. Verify a MySQL 8.0 provider and EF tooling compatible with the installed EF Core 10 packages. Confirm support for Identity indexes, generated columns, enforced checks, UTC precision and UUID byte order. Agree on package changes first.
2. Use one Identity-aware DealWiseDbContext and separate Fluent configurations in Infrastructure. Test both sync and async audit hooks with a controlled clock and actor. Use scoped credentials outside Git. Confirm the server and isolated disposable database name before tests.
3. Generate the named migration and snapshot under Infrastructure/Persistence/Migrations. Inspect both directions and generated SQL, including indexes, engine, character set, foreign keys, cascade paths and potential data loss. No startup migration, manual DDL or EnsureCreated.
4. Exercise empty creation and upgrade from the preceding version with synthetic fixtures. Verify schema, constraints and __EFMigrationsHistory. Compare row counts and invariants. Roll back to the previous migration on disposable data, inspect losses, then reapply. Do not assume transactional rollback of MySQL DDL.
5. Before persistent changes, require separate approval and a tested, access-controlled backup. Restore to an isolated target, verify schema history, sample relationships and counts. On failure stop writes, inspect partial changes and choose reviewed forward repair or verified restore. Reconcile any subsequent writes before resuming. Keep backups outside Git.
6. Commit reviewed entities, mappings, migration, designer, snapshot, tests and updated diagram together. Preserve shared migration history.

## Acceptance scenarios for future integration tests

| Case | Exercise | Expected outcome |
| --- | --- | --- |
| DW-007-01 | Register twice with equivalent email casing and fail address creation | Unique login enforced. Failed registration leaves no partial account |
| DW-007-02 | Rotate, replay and revoke refresh tokens | Replay revokes family. No raw tokens in storage or logs |
| DW-007-03 | Switch defaults concurrently, remove last address, access another owner's address | At most one default, prompt for PIN when empty, cross-user operations rejected |
| DW-007-04 | Check several offices at one PIN and switch location mid-search | Multiple suggestions, stale result discarded, no default mutation |
| DW-007-05 | Replay import, add unsupported card network, overlap benefit windows | No duplicates, invalid pairs and ambiguous rates rejected |
| DW-007-06 | Search exact device alongside wrong storage, duplicate seller and missing fee | Exact distinct verified merchants only. No invented fees |
| DW-007-07 | Combine incompatible offers, voucher residual and shared monthly cap | Exclusions enforced, immediate and deferred savings counted once |
| DW-007-08 | Compare small baskets against exhaustive enumeration | Feasible winner respects immediate budget and every quantity |
| DW-007-09 | Delete a list with a saved plan | Owned graph removed, shared product and price records intact |
| DW-007-10 | Supply stale reviews, missing prices, partial history and zero low | Suppress unsupported advice and disclose coverage |
| DW-007-11 | Modify an audited row under a different actor and attempt stale edit | Creation metadata preserved, update actor recorded, stale write rejected |
| DW-007-12 | Round-trip UUIDs and exercise upgrade, rollback and restore | Stable IDs, correct constraints, expected schema history and verified recovery |

These cases are specifications. No database test results are claimed.
