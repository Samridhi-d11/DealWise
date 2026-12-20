# MySQL engineering rules

Apply to database work across the repo. Discuss the ERD, ownership, constraints, deletion policy, migration approach and rollback plan before schema implementation. No schema or migrations are authorized by this file.

- MySQL 8.0, InnoDB, utf8mb4, snake_case tables and columns. HeidiSQL is for inspection and approved administration. Choose one version-controlled schema source before creating tables.
- Normalize transactional records. Define primary keys, foreign keys, nullability, uniqueness and named constraints explicitly. Use indexes justified by access patterns. Document each cascade. Use UTC timestamps, audit fields where needed and DECIMAL with explicit precision for money.
- Use parameterized queries, least-privilege credentials and atomic transactions for related writes. No passwords, payment credentials or real customer data in fixtures. Keep reference data separate from user selections.
- Review SQL and generated migrations. Validate forward changes and recovery on disposable data first. Obtain explicit approval before applying changes to persistent databases. No manual drift, destructive operations or committed dumps.
