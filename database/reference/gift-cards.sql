-- Gift card sellers' discounts, read on 23 December 2026. Run in batch mode without --force after initial-cards.sql and AddVoucherConditions.
-- Rows with verified_at were read on the seller's brand page. Rows without it come from a page headline only:
-- the app lists them as "check on the site" and never counts them in an estimate.
-- Rates change often. Recheck each source_url before extending valid_until.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddVoucherConditions');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
INSERT INTO voucher_offers (merchant_id, code, seller, discount_percent, denomination, maximum_face_value,
    allows_coupons, valid_from, valid_until, source_url, verified_at, created_at) VALUES
    ((SELECT id FROM merchants WHERE code = 'MYNTRA'), 'HUBBLE_MYNTRA', 'Hubble', 2, 10, 10000, 0,
     '2026-12-23', '2027-01-23', 'https://www.myhubble.money/gift-cards/myntra', '2026-12-23', UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'NYKAA'), 'HUBBLE_NYKAA', 'Hubble', 5, 250, 10000, 0,
     '2026-12-23', '2027-01-23', 'https://www.myhubble.money/gift-cards/nykaa', '2026-12-23', UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'SWIGGY'), 'HUBBLE_SWIGGY', 'Hubble', 3, 100, 10000, 0,
     '2026-12-23', '2027-01-23', 'https://www.myhubble.money/gift-cards/swiggy', '2026-12-23', UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'CROMA'), 'HUBBLE_CROMA', 'Hubble', 2, 500, 5000, 0,
     '2026-12-23', '2027-01-23', 'https://www.myhubble.money/buy/croma-gift-card', NULL, UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'CROMA'), 'GYFTR_CROMA', 'GyFTR', 3, 500, 5000, 0,
     '2026-12-23', '2027-01-23', 'https://www.gyftr.com/croma', NULL, UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'FLIPKART'), 'GYFTR_FLIPKART', 'GyFTR', 5, 100, 10000, 0,
     '2026-12-23', '2027-01-23', 'https://www.gyftr.com/instantvouchers/flipkart-gift-vouchers', NULL, UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'AMAZON'), 'GYFTR_AMAZON', 'GyFTR', 0.5, 100, 10000, 0,
     '2026-12-23', '2027-01-23', 'https://www.gyftr.com/amazon', NULL, UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE voucher_offers.id = voucher_offers.id;

-- GyFTR shows this rate only for HDFC cards or PayZapp, up to a monthly limit. Not read directly, so not verified.
UPDATE voucher_offers SET bank_id = (SELECT id FROM banks WHERE code = 'HDFC'), monthly_limit = 10000
WHERE code = 'GYFTR_FLIPKART';
COMMIT;
SELECT COUNT(*) AS gift_card_offers FROM voucher_offers WHERE code LIKE 'HUBBLE\_%' OR code LIKE 'GYFTR\_%';
