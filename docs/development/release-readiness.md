# DW-033 · Phase 10 · Release readiness

Status: Awaiting User Review. Deployment is out of scope for now. Everything here ran on a local copy with
synthetic data.

## Security

- Every endpoint needs a signed-in user except health, register, login, refresh, logout and PIN lookup.
  `SecurityTests` fails if a new endpoint is public or has no request limit without being listed.
- Sign-in, registration and password changes share 30 requests a minute per address, next to the existing account
  lockout. Refresh allows 120. Other limits are per account in `RequestLimits.cs`.
- Responses carry nosniff, frame, referrer and content security headers. Bodies over 64 KB return 413.
- `npm audit` and `dotnet list package --vulnerable --include-transitive` reported nothing on 22 December 2026.

## Accessibility

- Automated WCAG 2.1 A and AA checks with axe passed on every page at 1200 and 360 pixels, with no sideways scroll.
- "Skip to content" comes first on member pages, and focus moves to the new page heading after a link is followed.
- The price chart has a table with the same values. A screen reader pass by a person is still needed.

## Performance

Measured on one development machine with 302,000 price rows, 2,000 of them from the same day.

| Request | Typical time |
| --- | --- |
| Price history, wishlist, cards, benefits | Under 10 ms |
| Savings, basket plan | 15 to 20 ms |
| Similar products | About 120 ms |

An index on `observed_at` did not help similar products, so none was added. Pages load on demand. The first
load is about 148 KB of script after compression, plus the page itself.

## Backup and recovery

Stop the API, then run `./scripts/backup-local-database.ps1 -Folder <folder outside the repository>`. It backs up
`dealwise_dev`, restores the file into a scratch database, compares a checksum for every table and removes the
scratch copy. It passed here on 30 tables. The file holds personal data, so store it privately and delete old copies.

To recover, create an empty database, load the file with the MySQL client `source` command, then run the API with
`--check-database` before using it. Never load a backup over a database that still holds wanted data.

## Updating an existing local database

1. Back up as above, then apply the pending migrations with an administrator account.
2. Run `./scripts/import-cards.ps1` with `-Catalog app-grants`, `card-benefits` and, for review, `sample-offers`.
   Then `online-rewards`, `card-catalog` and `popular-rewards` for the wider card list (names only for cards without a verified rate).
3. Start the API with `--check-database`. Expect all 29 tables to be readable.
4. For review without keys, set `Providers__Sample__Enabled` to `true` before starting the API in Development.

## Before any deployment

- Choose hosting, HTTPS, a managed secret store and a production database account. The current database setup only
  accepts the local development server.
- Serve the web app with its own content security policy. Behind a proxy, configure trusted forwarded headers,
  or every visitor will share one sign-in limit.
- Move rate limits and the search cache to shared storage if more than one API instance runs.
- Decide on a password reset. It needs an email service, so it is not built.
- Check SerpApi and Tavily with real keys, and confirm their terms allow storing prices for 12 months.
- Add verified real offers. Only invented samples exist.
