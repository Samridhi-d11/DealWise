-- DW-026. Reviewed card earning rates. Run in batch mode without --force after initial-cards.sql.
-- valid_from is the first day the issuer page was observed, not the issuer's launch date.
-- Rows without verified_at are kept for review and never used in an estimate.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddCardBenefits');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
INSERT INTO reward_programs (bank_id, code, name, inr_per_point, source_url, verified_at, created_at) VALUES
    ((SELECT id FROM banks WHERE code = 'HDFC'), 'CASHPOINTS', 'CashPoints', 1,
     'https://www.hdfc.bank.in/credit-cards/millennia-credit-card', '2026-12-22 00:00:00', UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO card_benefits (card_product_id, merchant_id, membership_plan_id, reward_program_id, benefit_code,
    calculation, benefit_value, maximum_benefit, cap_period, spend_channel, priority, valid_from, source_url,
    verified_at, created_at)
SELECT p.id, m.id, l.id, r.id, x.benefit_code, 1, x.rate, x.cap, x.cap_period, x.channel, 0,
    '2026-12-22 00:00:00', x.source_url, x.verified_at, UTC_TIMESTAMP(6)
FROM (
    -- issuer, card, store, plan, program, code, rate, cap, cap period (2 = statement), channel (1 online, 2 offline)
    SELECT 'ICICI' AS bank, 'AMAZON_PAY' AS card, 'AMAZON' AS store, 'PRIME' AS plan, NULL AS program,
        'AMAZON_PRIME' AS benefit_code, 5 AS rate, NULL AS cap, NULL AS cap_period, 0 AS channel,
        'https://www.icici.bank.in/personal-banking/cards/credit-card/amazon-pay-credit-card/faq' AS source_url,
        '2026-12-22 00:00:00' AS verified_at
    UNION ALL SELECT 'ICICI', 'AMAZON_PAY', 'AMAZON', NULL, NULL, 'AMAZON_STANDARD', 3, NULL, NULL, 0,
        'https://www.icici.bank.in/personal-banking/cards/credit-card/amazon-pay-credit-card/faq', '2026-12-22 00:00:00'
    UNION ALL SELECT 'ICICI', 'AMAZON_PAY', NULL, NULL, NULL, 'OTHER_SPEND', 1, NULL, NULL, 0,
        'https://www.icici.bank.in/personal-banking/cards/credit-card/amazon-pay-credit-card/faq', '2026-12-22 00:00:00'
    UNION ALL SELECT 'SBI_CARD', 'CASHBACK', NULL, NULL, NULL, 'ONLINE_SPEND', 5, 2000, 2, 1,
        'https://www.sbicard.com/en/faq/cashback-sbi-card-faq.page', '2026-12-22 00:00:00'
    UNION ALL SELECT 'SBI_CARD', 'CASHBACK', NULL, NULL, NULL, 'OFFLINE_SPEND', 1, 2000, 2, 2,
        'https://www.sbicard.com/en/faq/cashback-sbi-card-faq.page', '2026-12-22 00:00:00'
    -- The issuer page does not state the earning cap, so these stay unverified.
    UNION ALL SELECT 'HDFC', 'MILLENNIA_CREDIT', 'AMAZON', NULL, 'CASHPOINTS', 'PARTNER_AMAZON', 5, NULL, NULL, 0,
        'https://www.hdfc.bank.in/credit-cards/millennia-credit-card', NULL
    UNION ALL SELECT 'HDFC', 'MILLENNIA_CREDIT', 'FLIPKART', NULL, 'CASHPOINTS', 'PARTNER_FLIPKART', 5, NULL, NULL, 0,
        'https://www.hdfc.bank.in/credit-cards/millennia-credit-card', NULL
    UNION ALL SELECT 'HDFC', 'MILLENNIA_CREDIT', 'MYNTRA', NULL, 'CASHPOINTS', 'PARTNER_MYNTRA', 5, NULL, NULL, 0,
        'https://www.hdfc.bank.in/credit-cards/millennia-credit-card', NULL
    UNION ALL SELECT 'HDFC', 'MILLENNIA_CREDIT', NULL, NULL, 'CASHPOINTS', 'OTHER_SPEND', 1, NULL, NULL, 0,
        'https://www.hdfc.bank.in/credit-cards/millennia-credit-card', NULL
) x
JOIN banks b ON b.code = x.bank
JOIN card_products p ON p.bank_id = b.id AND p.code = x.card
LEFT JOIN merchants m ON m.code = x.store
LEFT JOIN membership_plans l ON l.merchant_id = m.id AND l.code = x.plan
LEFT JOIN reward_programs r ON r.bank_id = b.id AND r.code = x.program
-- A missing store or plan must not silently widen a restricted rate.
WHERE (x.store IS NULL OR m.id IS NOT NULL) AND (x.plan IS NULL OR l.id IS NOT NULL)
    AND (x.program IS NULL OR r.id IS NOT NULL)
ON DUPLICATE KEY UPDATE card_benefits.id = card_benefits.id;
COMMIT;
SELECT COUNT(*) AS card_benefits FROM card_benefits;
