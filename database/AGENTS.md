# MySQL engineering rules

Apply to database work across the repo. Discuss the ERD, ownership, constraints, deletion policy, migration approach and rollback plan before schema implementation. No schema or migrations are authorized by this file.

- MySQL 8.0, InnoDB, utf8mb4, snake_case tables and columns. Use HeidiSQL for inspection and verification. Never create or alter application tables by hand.
- Start with an approved conceptual Mermaid ERD under database/diagrams/. Review each module's tables, relationships, keys and constraints before coding. Update the ERD with each schema change.
- Use EF Core Code First. Write C# entities and Fluent API configurations, then generate a descriptive migration under backend/src/DealWise.Infrastructure/Persistence/Migrations/. Never use EnsureCreated() or migrate on application startup.
- Keep migrations as the sole schema history. Review generated SQL, test creation from scratch, upgrade from the previous version and rollback on disposable MySQL, then obtain explicit approval to apply to a persistent database. Verify the resulting schema and __EFMigrationsHistory in HeidiSQL.
- Commit the ERD, entity and mapping changes, migration, generated designer and model snapshot together. Never edit or delete shared or applied migrations. Correct them with a new migration.
- Normalize transactional records. Define primary keys, foreign keys, nullability, uniqueness and named constraints explicitly. Use indexes justified by access patterns. Document each cascade. Use UTC timestamps, audit fields where needed and DECIMAL with explicit precision for money.
- Use parameterized queries, least-privilege credentials and atomic transactions for related writes. No passwords, payment credentials or real customer data in fixtures. Keep reference data separate from user selections.
- Review SQL and generated migrations. Validate forward changes and recovery on disposable data first. Obtain explicit approval before applying changes to persistent databases. No manual drift, destructive operations or committed dumps.
