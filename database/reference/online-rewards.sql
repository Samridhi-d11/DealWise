-- DW-036. More cards, online earning rates and current store offers, read on 22 December 2026.
-- Run in batch mode without --force after initial-cards.sql, card-benefits.sql and AddOfferCategories.
-- Offers and rates end or change often. Recheck each source_url before extending a date.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddOfferCategories');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
INSERT INTO card_products (bank_id, code, name, card_type, source_url, observed_utc, is_active, created_at) VALUES
    ((SELECT id FROM banks WHERE code = 'SBI_CARD'), 'FLIPKART_SBI', 'Flipkart SBI', 1,
     'https://www.sbicard.com/en/personal/credit-cards/flipkart-sbi-card.html', '2026-12-22 00:00:00', 1, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'SBI_CARD'), 'SIMPLYCLICK', 'SimplyCLICK', 1,
     'https://www.sbicard.com/en/personal/credit-cards/shopping/simplyclick-sbi-card.page', '2026-12-22 00:00:00', 1, UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

-- No rupee value is published for these points, so they are shown as points only.
INSERT INTO reward_programs (bank_id, code, name, inr_per_point, source_url, verified_at, created_at) VALUES
    ((SELECT id FROM banks WHERE code = 'SBI_CARD'), 'SBI_CARD_POINTS', 'SBI Card Reward Points', NULL,
     'https://www.sbicard.com/sbi-card-en/assets/docs/pdf/SimplyClick-TnC.pdf', NULL, UTC_TIMESTAMP(6)),
    ((SELECT id FROM banks WHERE code = 'ICICI'), 'ICICI_DEBIT_POINTS', 'ICICI Reward Points', NULL,
     'https://www.icici.bank.in/personal-banking/cards/debit-card/platinum-chip-card', NULL, UTC_TIMESTAMP(6))
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO card_benefits (card_product_id, merchant_id, reward_program_id, benefit_code, calculation, benefit_value,
    spend_unit, minimum_spend, maximum_benefit, cap_period, spend_channel, priority, valid_from, source_url,
    verified_at, created_at)
SELECT p.id, m.id, r.id, x.benefit_code, x.calculation, x.rate, x.spend_unit, x.minimum, x.cap, x.cap_period,
    x.channel, 0, '2026-12-22 00:00:00', x.source_url, '2026-12-22 00:00:00', UTC_TIMESTAMP(6)
FROM (
    -- cap period: 3 = calendar month, 4 = quarter. channel: 0 any, 1 online, 2 offline
    SELECT 'AXIS' AS bank, 'FLIPKART_CREDIT' AS card, 'FLIPKART' AS store, NULL AS program,
        'PARTNER_FLIPKART' AS benefit_code, 1 AS calculation, 5 AS rate, NULL AS spend_unit, NULL AS minimum,
        4000 AS cap, 4 AS cap_period, 0 AS channel,
        'https://www.axis.bank.in/docs/default-source/default-document-library/terms-and-conditions-flipkart-axis-bank-credit-card.pdf' AS source_url
    UNION ALL SELECT 'AXIS', 'FLIPKART_CREDIT', 'MYNTRA', NULL, 'PARTNER_MYNTRA', 1, 7.5, NULL, NULL, 4000, 4, 0,
        'https://www.axis.bank.in/docs/default-source/default-document-library/terms-and-conditions-flipkart-axis-bank-credit-card.pdf'
    UNION ALL SELECT 'AXIS', 'ACE', NULL, NULL, 'OTHER_SPEND', 1, 1.5, NULL, NULL, NULL, NULL, 0,
        'https://www.axis.bank.in/docs/default-source/default-document-library/axis-bank-ace-credit-card-tncs.pdf'
    UNION ALL SELECT 'HDFC', 'MILLENNIA_DEBIT', NULL, NULL, 'ONLINE_SPEND', 1, 2.5, NULL, 400.01, 400, 3, 1,
        'https://www.hdfc.bank.in/debit-cards/millennia-debit-card'
    UNION ALL SELECT 'HDFC', 'MILLENNIA_DEBIT', NULL, NULL, 'OFFLINE_SPEND', 1, 1, NULL, 400.01, 400, 3, 2,
        'https://www.hdfc.bank.in/debit-cards/millennia-debit-card'
    UNION ALL SELECT 'SBI_CARD', 'FLIPKART_SBI', 'FLIPKART', NULL, 'PARTNER_FLIPKART', 1, 5, NULL, 100, 4000, 4, 0,
        'https://www.sbicard.com/sbi-card-en/assets/docs/pdf/personal/cards/Flipkart-SBI-CreditCard-TandC-Booklet.pdf'
    UNION ALL SELECT 'SBI_CARD', 'FLIPKART_SBI', 'MYNTRA', NULL, 'PARTNER_MYNTRA', 1, 7.5, NULL, 100, 4000, 4, 0,
        'https://www.sbicard.com/sbi-card-en/assets/docs/pdf/personal/cards/Flipkart-SBI-CreditCard-TandC-Booklet.pdf'
    UNION ALL SELECT 'SBI_CARD', 'FLIPKART_SBI', NULL, NULL, 'OTHER_SPEND', 1, 1, NULL, 100, NULL, NULL, 0,
        'https://www.sbicard.com/sbi-card-en/assets/docs/pdf/personal/cards/Flipkart-SBI-CreditCard-TandC-Booklet.pdf'
    UNION ALL SELECT 'SBI_CARD', 'SIMPLYCLICK', NULL, 'SBI_CARD_POINTS', 'ONLINE_SPEND', 2, 5, 100, NULL, 10000, 3, 1,
        'https://www.sbicard.com/sbi-card-en/assets/docs/pdf/SimplyClick-TnC.pdf'
    UNION ALL SELECT 'ICICI', 'PLATINUM_CHIP', NULL, 'ICICI_DEBIT_POINTS', 'OTHER_SPEND', 2, 1, 200, NULL, NULL, NULL, 0,
        'https://www.icici.bank.in/personal-banking/cards/debit-card/platinum-chip-card'
) x
JOIN banks b ON b.code = x.bank
JOIN card_products p ON p.bank_id = b.id AND p.code = x.card
LEFT JOIN merchants m ON m.code = x.store
LEFT JOIN reward_programs r ON r.bank_id = b.id AND r.code = x.program
WHERE (x.store IS NULL OR m.id IS NOT NULL) AND (x.program IS NULL OR r.id IS NOT NULL)
ON DUPLICATE KEY UPDATE card_benefits.id = card_benefits.id;

-- Both pages say "selected products", so the store still decides at checkout.
-- valid_until is exclusive: midnight in India after the last published day.
INSERT INTO offers (merchant_id, code, title, kind, bank_id, card_type, card_product_id, eligible_kinds, calculation,
    discount_value, minimum_order, maximum_discount, valid_from, valid_until, source_url, verified_at, created_at)
SELECT m.id, x.code, x.title, 2, b.id, 1, p.id, x.kinds, 1, x.rate, x.minimum, x.cap,
    x.valid_from, '2026-12-31 18:30:00', x.source_url, '2026-12-22 00:00:00', UTC_TIMESTAMP(6)
FROM (
    -- SBI excludes the Cashback card, so eligible SBI cards are listed one by one. Mobiles are capped at ₹1,000.
    SELECT 'FLIPKART' AS store, 'SBI_CARD' AS bank, 'FLIPKART_SBI' AS card, 'FK_SBI_10_FLIPKARTSBI' AS code,
        '10% off up to ₹1,000 with SBI credit cards on selected electronics' AS title,
        'Phone,Tablet,Laptop,Television,Headphones,Watch' AS kinds, 10 AS rate, 4990 AS minimum, 1000 AS cap,
        '2026-11-27 18:30:00' AS valid_from, 'https://www.sbicard.com/en/personal/offer/flipkart-nov26.page' AS source_url
    UNION ALL SELECT 'FLIPKART', 'SBI_CARD', 'SIMPLYCLICK', 'FK_SBI_10_SIMPLYCLICK',
        '10% off up to ₹1,000 with SBI credit cards on selected electronics',
        'Phone,Tablet,Laptop,Television,Headphones,Watch', 10, 4990, 1000, '2026-11-27 18:30:00',
        'https://www.sbicard.com/en/personal/offer/flipkart-nov26.page'
    -- The page shows both ₹4,000 and ₹1,500 as the cap. The lower one is used.
    UNION ALL SELECT 'RELIANCE_DIGITAL', 'ICICI', NULL, 'RD_ICICI_7_5',
        '7.5% off up to ₹1,500 with ICICI credit cards on selected products',
        'Phone,Tablet,Laptop,Television,Headphones,Watch', 7.5, 5000, 1500, '2026-10-20 18:30:00',
        'https://www.reliancedigital.in/page/multibank-offer-tc-2602'
    UNION ALL SELECT 'RELIANCE_DIGITAL', 'SBI_CARD', NULL, 'RD_SBI_7_5',
        '7.5% off up to ₹1,500 with SBI credit cards on selected products',
        'Phone,Tablet,Laptop,Television,Headphones,Watch', 7.5, 5000, 1500, '2026-10-20 18:30:00',
        'https://www.reliancedigital.in/page/multibank-offer-tc-2602'
) x
JOIN merchants m ON m.code = x.store
JOIN banks b ON b.code = x.bank
LEFT JOIN card_products p ON p.bank_id = b.id AND p.code = x.card
WHERE x.card IS NULL OR p.id IS NOT NULL
ON DUPLICATE KEY UPDATE offers.id = offers.id;
COMMIT;
SELECT COUNT(*) AS card_benefits FROM card_benefits;
