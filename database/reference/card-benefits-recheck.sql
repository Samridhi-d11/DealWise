-- Card earning rates and bank offers checked again on 28 December 2026 against each source_url.
-- Run in batch mode without --force after card-benefits.sql, online-rewards.sql and popular-rewards.sql. Safe to run again.
-- Every verified rate, cap and minimum was unchanged. Rates the issuer still leaves unclear stay unverified.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddOfferCategories');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

START TRANSACTION;
UPDATE card_benefits SET verified_at = '2026-12-28', updated_at = UTC_TIMESTAMP(6)
WHERE verified_at IN ('2026-12-22', '2026-12-23') AND valid_from IN ('2026-12-22', '2026-12-23');

UPDATE offers SET verified_at = '2026-12-28', updated_at = UTC_TIMESTAMP(6)
WHERE code IN ('RD_ICICI_7_5', 'RD_SBI_7_5') AND verified_at < '2026-12-28';

-- SBI Card's terms say "Offer is applicable only on EMI transactions". DealWise compares full payments,
-- so these two must not count as a discount.
UPDATE offers SET valid_until = '2026-12-28', updated_at = UTC_TIMESTAMP(6)
WHERE code IN ('FK_SBI_10_FLIPKARTSBI', 'FK_SBI_10_SIMPLYCLICK') AND valid_until > '2026-12-28';
COMMIT;
SELECT COUNT(*) AS rechecked_rates FROM card_benefits WHERE verified_at = '2026-12-28';
