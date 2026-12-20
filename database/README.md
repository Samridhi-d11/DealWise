# Database ownership

DealWise targets MySQL 8.0. HeidiSQL is an optional client for inspecting the server. The current health check runs without MySQL. This phase creates no tables or connections.

## Planned locations

| Artifact | Location relative to repository root | When to add |
| --- | --- | --- |
| Entity mappings and context | `backend/src/DealWise.Infrastructure/Persistence/` | With an approved schema |
| EF Core migrations and snapshot | `backend/src/DealWise.Infrastructure/Persistence/Migrations/` | With each approved schema change |
| Entity relationship diagrams | `database/diagrams/` | With the first reviewed data model |
| Reviewed catalog inputs | `database/reference-data/` | With the first approved import |
| Database maintenance scripts | `database/scripts/` | For a documented operation with recovery steps |

DealWise uses EF Core Code First. Review the conceptual Mermaid diagram before implementing each module with C# entities and Fluent API mappings. Versioned migrations own the schema history. Review generated SQL and test upgrades and rollback on disposable MySQL before applying approved changes. Verify the schema and `__EFMigrationsHistory` in HeidiSQL.

For each reference dataset, record its source, retrieval date, effective dates where available, verification status and import instructions. Keep bank card product definitions separate from user selections. Exclude customer records, credentials, payment details and database exports.
