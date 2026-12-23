-- DW-038. Earning rates for more common cards, read on issuer pages on 23 December 2026.
-- Run in batch mode without --force after card-catalog.sql. Rates change often: recheck each source_url.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddOfferCategories');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
INSERT INTO card_products (bank_id, code, name, card_type, source_url, observed_utc, is_active, created_at) VALUES
    ((SELECT id FROM banks WHERE code = 'AXIS'), 'CASHBACK_CREDIT', 'Cashback', 1,
     'https://www.axis.bank.in/cards/credit-card/cashback-credit-card', '2026-12-23 00:00:00', 1, UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO reward_programs (bank_id, code, name, inr_per_point, source_url, verified_at, created_at) VALUES
    ((SELECT id FROM banks WHERE code = 'HDFC'), 'NEUCOINS', 'Tata NeuCoins', 1,
     'https://www.hdfc.bank.in/credit-cards/tata-neu-infinity-hdfc-bank-credit-card', '2026-12-23 00:00:00',
     UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO card_benefits (card_product_id, merchant_id, reward_program_id, benefit_code, calculation, benefit_value,
    minimum_spend, maximum_benefit, cap_period, spend_channel, priority, valid_from, source_url, verified_at,
    created_at)
SELECT p.id, m.id, r.id, x.benefit_code, 1, x.rate, x.minimum, x.cap, x.cap_period, x.channel, 0,
    '2026-12-23 00:00:00', x.source_url, '2026-12-23 00:00:00', UTC_TIMESTAMP(6)
FROM (
    -- cap period: 3 = calendar month. channel: 0 any, 1 online, 2 offline
    SELECT 'HDFC' AS bank, 'SWIGGY_CREDIT' AS card, NULL AS store, NULL AS program, 'ONLINE_SPEND' AS benefit_code,
        5 AS rate, 100 AS minimum, 1500 AS cap, 3 AS cap_period, 1 AS channel,
        'https://www.hdfc.bank.in/credit-cards/swiggy-hdfc-bank-credit-card' AS source_url
    UNION ALL SELECT 'HDFC', 'SWIGGY_CREDIT', NULL, NULL, 'OFFLINE_SPEND', 1, 100, 500, 3, 2,
        'https://www.hdfc.bank.in/credit-cards/swiggy-hdfc-bank-credit-card'
    UNION ALL SELECT 'HDFC', 'SWIGGY_ORNGE_CREDIT', NULL, NULL, 'ONLINE_SPEND', 5, NULL, 1500, 3, 1,
        'https://www.hdfc.bank.in/content/dam/hdfcbankpws/in/en/pdfs/Combined_TnCs_Ornge_and_BLCK.pdf'
    UNION ALL SELECT 'HDFC', 'SWIGGY_ORNGE_CREDIT', NULL, NULL, 'OFFLINE_SPEND', 1, NULL, 1000, 3, 2,
        'https://www.hdfc.bank.in/content/dam/hdfcbankpws/in/en/pdfs/Combined_TnCs_Ornge_and_BLCK.pdf'
    UNION ALL SELECT 'HDFC', 'SWIGGY_BLCK_CREDIT', NULL, NULL, 'ONLINE_SPEND', 5, NULL, 1500, 3, 1,
        'https://www.hdfc.bank.in/content/dam/hdfcbankpws/in/en/pdfs/Combined_TnCs_Ornge_and_BLCK.pdf'
    UNION ALL SELECT 'HDFC', 'SWIGGY_BLCK_CREDIT', NULL, NULL, 'OFFLINE_SPEND', 1, NULL, 1000, 3, 2,
        'https://www.hdfc.bank.in/content/dam/hdfcbankpws/in/en/pdfs/Combined_TnCs_Ornge_and_BLCK.pdf'
    -- The extra NeuPass bonus needs the Tata Neu app, so only the card's own 5% is counted.
    UNION ALL SELECT 'HDFC', 'TATA_NEU_INFINITY_CREDIT', 'CROMA', 'NEUCOINS', 'PARTNER_CROMA', 5, NULL, NULL, NULL, 0,
        'https://www.hdfc.bank.in/credit-cards/tata-neu-infinity-hdfc-bank-credit-card/value-chart'
    UNION ALL SELECT 'HDFC', 'TATA_NEU_INFINITY_CREDIT', 'TATA_CLIQ', 'NEUCOINS', 'PARTNER_TATA_CLIQ', 5, NULL, NULL,
        NULL, 0, 'https://www.hdfc.bank.in/credit-cards/tata-neu-infinity-hdfc-bank-credit-card/value-chart'
    UNION ALL SELECT 'HDFC', 'TATA_NEU_INFINITY_CREDIT', NULL, 'NEUCOINS', 'OTHER_SPEND', 1.5, NULL, NULL, NULL, 0,
        'https://www.hdfc.bank.in/credit-cards/tata-neu-infinity-hdfc-bank-credit-card/value-chart'
    -- Online spend earns more above ₹5,000 a month. Only the first tier is counted, so this never overstates.
    UNION ALL SELECT 'AXIS', 'CASHBACK_CREDIT', NULL, NULL, 'ONLINE_SPEND', 2, NULL, 4000, 3, 1,
        'https://www.axis.bank.in/docs/default-source/default-document-library/axis-bank-cashback-credit-card-tnc.pdf'
    UNION ALL SELECT 'AXIS', 'CASHBACK_CREDIT', NULL, NULL, 'OFFLINE_SPEND', 0.75, NULL, NULL, NULL, 2,
        'https://www.axis.bank.in/docs/default-source/default-document-library/axis-bank-cashback-credit-card-tnc.pdf'
) x
JOIN banks b ON b.code = x.bank
JOIN card_products p ON p.bank_id = b.id AND p.code = x.card
LEFT JOIN merchants m ON m.code = x.store
LEFT JOIN reward_programs r ON r.bank_id = b.id AND r.code = x.program
WHERE (x.store IS NULL OR m.id IS NOT NULL) AND (x.program IS NULL OR r.id IS NOT NULL)
ON DUPLICATE KEY UPDATE card_benefits.id = card_benefits.id;
COMMIT;
SELECT COUNT(*) AS card_benefits FROM card_benefits;
