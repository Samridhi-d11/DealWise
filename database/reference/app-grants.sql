-- DW-033. Table access for an application account that already exists. Safe to run again after each migration.
-- Keep the tables in step with scripts/setup-local-database.ps1, which covers new accounts.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306;
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

GRANT SELECT ON dealwise_dev.banks TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.card_networks TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.card_products TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.card_product_networks TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.merchants TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.membership_plans TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.reward_programs TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.card_benefits TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.merchant_domains TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.offers TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.offer_products TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.offer_stacking_rules TO 'dealwise_app'@'localhost';
GRANT SELECT ON dealwise_dev.voucher_offers TO 'dealwise_app'@'localhost';

GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.users TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.user_addresses TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.refresh_tokens TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.authentication_events TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.postal_offices TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.user_cards TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.user_memberships TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.products TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.product_variants TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.merchant_listings TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.listing_price_observations TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.shopping_lists TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.shopping_list_items TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.wishlist_items TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.search_history TO 'dealwise_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.listing_ratings TO 'dealwise_app'@'localhost';
