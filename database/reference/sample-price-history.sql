-- DW-032. Invented past prices for local review with Providers:Sample. Never real price history.
-- Search the sample phone once first. The rows use the SAMPLE provider and are ignored by a live source.
-- Safe to run twice. It only adds rows when the listing has none older than two days.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddProductListings');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
SET @listing = (SELECT l.id FROM merchant_listings l JOIN merchants m ON m.id = l.merchant_id
    WHERE m.code = 'FLIPKART' AND l.product_url LIKE '%/sample/%' AND l.title = 'Aster N5 5G (Mint, 256 GB) (12 GB RAM)');
SET @empty = NOT EXISTS (SELECT 1 FROM listing_price_observations
    WHERE merchant_listing_id = @listing AND observed_at < UTC_TIMESTAMP(6) - INTERVAL 2 DAY);
-- One price every four days for eleven months, with a gap in the middle to show partial coverage.
INSERT INTO listing_price_observations (merchant_listing_id, provider, listed_price, delivery_charge, availability, observed_at)
WITH RECURSIVE days AS (SELECT 4 AS n UNION ALL SELECT n + 4 FROM days WHERE n < 330)
SELECT @listing, 'SAMPLE', ROUND(43500 + 2500 * SIN(n / 30) + 5 * n, 0), 49, 1, UTC_TIMESTAMP(6) - INTERVAL n DAY
FROM days WHERE n NOT BETWEEN 130 AND 185 AND @listing IS NOT NULL AND @empty;
COMMIT;
SELECT COUNT(*) AS sample_prices FROM listing_price_observations WHERE merchant_listing_id = @listing;
