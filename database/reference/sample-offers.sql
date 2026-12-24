-- DW-028. Invented offers for local review with Providers:Sample. Never real promotions.
-- Codes start with SAMPLE_ and are ignored whenever a live source is active. Safe to run twice.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddOffers');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
INSERT INTO offers (merchant_id, code, title, kind, coupon_code, bank_id, card_type, calculation, discount_value,
    minimum_order, maximum_discount, valid_from, source_url, verified_at, created_at) VALUES
    ((SELECT id FROM merchants WHERE code = 'AMAZON'), 'SAMPLE_AMAZON_COUPON', 'Sample coupon, ₹500 off', 1, 'SAMPLE500',
     NULL, NULL, 2, 500, 20000, NULL, '2026-01-01', 'https://example.invalid/sample', '2026-01-01', UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'AMAZON'), 'SAMPLE_AMAZON_ICICI', 'Sample ICICI credit card offer, 10% off up to ₹1,500', 2, NULL,
     (SELECT id FROM banks WHERE code = 'ICICI'), 1, 1, 10, 5000, 1500, '2026-01-01', 'https://example.invalid/sample', '2026-01-01', UTC_TIMESTAMP(6)),
    ((SELECT id FROM merchants WHERE code = 'FLIPKART'), 'SAMPLE_FLIPKART_SBI', 'Sample SBI Card cashback, 5% up to ₹750', 3, NULL,
     (SELECT id FROM banks WHERE code = 'SBI_CARD'), 1, 1, 5, 1000, 750, '2026-01-01', 'https://example.invalid/sample', '2026-01-01', UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE offers.id = offers.id;

INSERT INTO offer_stacking_rules (offer_id, other_offer_id)
SELECT a.id, b.id FROM offers a JOIN offers b
WHERE a.code = 'SAMPLE_AMAZON_COUPON' AND b.code = 'SAMPLE_AMAZON_ICICI'
ON DUPLICATE KEY UPDATE offer_stacking_rules.offer_id = offer_stacking_rules.offer_id;

INSERT INTO voucher_offers (merchant_id, code, seller, discount_percent, denomination, maximum_face_value,
    allows_coupons, valid_from, source_url, verified_at, created_at) VALUES
    ((SELECT id FROM merchants WHERE code = 'CROMA'), 'SAMPLE_CROMA_VOUCHER', 'Sample voucher shop', 4, 1000, 20000, 0,
     '2026-01-01', 'https://example.invalid/sample', '2026-01-01', UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE voucher_offers.id = voucher_offers.id;
COMMIT;
SELECT COUNT(*) AS sample_offers FROM offers WHERE code LIKE 'SAMPLE\_%';
