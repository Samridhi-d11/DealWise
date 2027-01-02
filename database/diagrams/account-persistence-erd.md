# DW-015 · Phase 2.1 account persistence

The first three steps of the [migration plan](../migration-plan.md) implement the [approved account fields](../data-dictionary.md#1-accounts-and-addresses). The product catalog is still pending. No account endpoints or signup pages ship in this slice.

```mermaid
erDiagram
    USERS ||--o{ REFRESH_TOKENS : user_id
    REFRESH_TOKENS |o--o| REFRESH_TOKENS : replaced_by_token_id
    USERS |o--o{ AUTHENTICATION_EVENTS : user_id
    USERS ||--o{ USER_ADDRESSES : user_id
    USERS {
        bigint id PK
        string normalized_email UK
        string normalized_user_name UK
        string phone_number
        string full_name
        boolean email_confirmed
        datetime created_at
    }
    REFRESH_TOKENS {
        bigint id PK
        bigint user_id FK
        binary token_hash UK
        binary session_id
        binary token_family_id
        bigint replaced_by_token_id FK, UK
        datetime expires_at
    }
    USER_ADDRESSES {
        bigint id PK
        bigint user_id FK
        binary public_id UK
        string postal_code
        boolean is_default
        bigint default_owner_id UK
    }
    POSTAL_OFFICES {
        bigint id PK
        string postal_code
        string source
        string external_office_id
    }
```

Only selected columns are shown. The generated default_owner_id is the owner for a default address and NULL otherwise. Its unique index allows many ordinary addresses. The application will choose a default during signup. The first of four address lines is required. The optional PIN lookup uses a provider and memory cache. Phase 2.5 leaves the existing postal office table untouched. Confirmed address text survives provider changes. Hard deletion of a default requires an explicit replacement in the same transaction. The last address cannot be deleted.

Identity uses the users table for email and password accounts. Refresh sessions and addresses restrict deletion until explicitly removed. An authentication event can survive with a NULL actor. Audit identifiers carry no ownership rights. Refresh token digests must be 32 bytes. Never store raw refresh tokens. Session rotation and password flows require later application logic.

## Local verification

Use PowerShell 7 on Windows with MySQL Server 8.0 binaries installed. From the repository root run

```powershell
Push-Location backend
dotnet tool restore
dotnet restore DealWise.slnx --locked-mode
dotnet build DealWise.slnx --no-restore -warnaserror
dotnet test DealWise.slnx --no-build
dotnet tool run dotnet-ef migrations has-pending-model-changes --project src/DealWise.Infrastructure --no-build
Pop-Location
./scripts/test-mysql.ps1 -Accounts
```

The regular suite skips the disposable test until the script supplies a unique isolated instance. The harness uses local shared memory with networking disabled, creates a temporary schema and database-scoped migration identity, and checks the data directory, server version, user, database and isolation before EF runs. No installed MySQL service or application connection string is needed. The bootstrap account exists only on the short-lived test instance. The harness shuts down the server and removes its own fixture directory.

Application table counts follow 0 → 9 → 11 → 5 → 11 → 9 → 0 → 5 on disposable MySQL. The third migration requires all six unused Identity tables to be empty. Rollback recreates empty tables. Never run the test rollback sequence on persistent data.

The design-time factory uses an intentionally unreachable host for offline scaffolding. Persistence is opt-in. This phase does not enable application database access, provision persistent credentials, seed users or run migrations on startup. Follow the backup, SQL review, approval and HeidiSQL checks in the migration plan before any persistent application.
