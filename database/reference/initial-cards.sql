-- DW-023. Initial reference data only. Run in batch mode without --force.
-- Fail before writing if the target or applied migration differs.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20261222061748_AddMyCards');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
INSERT INTO banks (code, name, is_active, created_at) VALUES
    ('ICICI', 'ICICI Bank', 1, UTC_TIMESTAMP(6)),
    ('AXIS', 'Axis Bank', 1, UTC_TIMESTAMP(6)),
    ('SBI_CARD', 'SBI Card', 1, UTC_TIMESTAMP(6)),
    ('HDFC', 'HDFC Bank', 1, UTC_TIMESTAMP(6)),
    ('SBI', 'State Bank of India', 1, UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO card_networks (code, name, is_active, created_at) VALUES
    ('VISA', 'Visa', 1, UTC_TIMESTAMP(6)),
    ('MASTERCARD', 'Mastercard', 1, UTC_TIMESTAMP(6)),
    ('RUPAY', 'RuPay', 1, UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO card_products (bank_id, code, name, card_type, source_url, observed_utc, is_active, created_at)
VALUES
    ((SELECT id FROM banks WHERE code = 'ICICI'), 'AMAZON_PAY', 'Amazon Pay', 1,
     'https://www.icici.bank.in/personal-banking/cards/credit-card/amazon-pay-credit-card', '2026-12-22 05:58:16.846357', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'AXIS'), 'FLIPKART_CREDIT', 'Flipkart', 1,
     'https://www.axis.bank.in/cards/credit-card/flipkart-axisbank-credit-card', '2026-12-22 05:58:17.268771', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'SBI_CARD'), 'CASHBACK', 'Cashback', 1,
     'https://www.sbicard.com/en/faq/cashback-sbi-card-faq.page', '2026-12-22 05:58:17.792945', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'HDFC'), 'MILLENNIA_CREDIT', 'Millennia', 1,
     'https://www.hdfc.bank.in/credit-cards/millennia-credit-card', '2026-12-22 05:58:18.606346', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'AXIS'), 'ACE', 'ACE', 1,
     'https://www.axis.bank.in/cards/credit-card/axis-bank-ace-credit-card', '2026-12-22 05:58:18.992835', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'HDFC'), 'MILLENNIA_DEBIT', 'Millennia', 2,
     'https://www.hdfc.bank.in/debit-cards/millennia-debit-card', '2026-12-22 05:58:19.351217', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'SBI'), 'GLOBAL_INTERNATIONAL', 'Global International', 2,
     'https://sbi.bank.in/en/web/personal-banking/cards/debit-card/sbi-global-international-debit-car/', '2026-12-22 05:58:19.804004', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'AXIS'), 'FLIPKART_DEBIT', 'Flipkart', 2,
     'https://www.axis.bank.in/cards/debit-card/flipkart-debit-card', '2026-12-22 05:58:20.109344', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'HDFC'), 'EASYSHOP_PLATINUM', 'Easyshop Platinum', 2,
     'https://www.hdfc.bank.in/debit-cards/easyshop-platinum-debit-card', '2026-12-22 05:58:20.508924', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'ICICI'), 'PLATINUM_CHIP', 'Platinum', 2,
     'https://www.icici.bank.in/personal-banking/cards/debit-card/platinum-chip-card', '2026-12-22 05:58:20.974989', 1, UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO card_product_networks (card_product_id, card_network_id)
SELECT p.id, n.id
FROM card_products p
JOIN banks b ON b.id = p.bank_id
CROSS JOIN card_networks n
WHERE (b.code = 'SBI' AND p.code = 'GLOBAL_INTERNATIONAL' AND n.code IN ('VISA', 'MASTERCARD', 'RUPAY'))
   OR (b.code = 'AXIS' AND p.code = 'FLIPKART_DEBIT' AND n.code IN ('VISA', 'MASTERCARD'))
ON DUPLICATE KEY UPDATE card_product_id = card_product_networks.card_product_id;
COMMIT;
SELECT COUNT(*) AS catalog_products FROM card_products;
