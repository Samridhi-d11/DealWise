# DW-008 · Local configuration and secrets

The [local setup](local-setup.md) runs without keys, MySQL or SMTP. Use Development for the interactive app and Testing for integration tests. No deployment or cloud vault setup is required.

## Active settings

| Key | Default and override | Consumer |
| --- | --- | --- |
| `Api:Title` | DealWise API, required and nonblank | Swagger document title |
| `Api:SwaggerEnabled` | false in shared settings, true in Development | Swagger UI and JSON require both Development and this flag |
| `DEALWISE_API_ORIGIN` | http://localhost:5091 | Vite proxies /api/ and /swagger/ to the same loopback origin |

The API uses the default ASP.NET Core configuration builder. For these application keys later sources override earlier ones. Shared appsettings.json → environment JSON → Development User Secrets → process environment → command line. Use double underscores for nested environment keys. Bind module settings to typed options, reject unknown Api keys and validate required values at startup. Report the setting name without its value.

Keep shared defaults in the API project. Keep local non-sensitive differences in appsettings.Development.json. The http launch profile selects Development. Keep launch profiles free of credentials. The existing UserSecretsId is a project identifier safe to share.

## Try a safe override

Stop the local API first or use a separate terminal and port. From the repository root in a fresh PowerShell terminal run the following.

```powershell
$env:Api__SwaggerEnabled = 'false'
dotnet run --project backend/src/DealWise.Api --launch-profile http -- --urls http://localhost:5092
```

Expect [health](http://localhost:5092/api/v1/health) to return HTTP 200 and [Swagger JSON](http://localhost:5092/swagger/v1/swagger.json) to return HTTP 404. Stop with Ctrl+C and close that terminal to discard the override. Launch normally for the default Swagger UI.

For a different development port, copy [the frontend template](../../frontend/.env.example) to frontend/.env.local if absent. Set DEALWISE_API_ORIGIN to the matching loopback origin and restart Vite. Use HTTP or HTTPS on localhost, 127.0.0.1 or [::1]. Omit credentials, path, query and fragment. HTTPS requires a trusted local certificate. A missing setting uses the default. An explicit blank or malformed value fails validation. React uses relative URLs. Treat every frontend setting as public, including values under VITE_.

## Secrets and planned integrations

When a module is implemented, use **Manage User Secrets** on DealWise.Api in Visual Studio. Enter values privately in the local editor, save and restart the API. The user profile store is unencrypted and intended only for development. Do not copy its contents into the repository, commands, logs, screenshots, chat or support tickets. Do not dump configuration to diagnose a missing key. Check the active environment, project and key spelling instead.

## Local login and logout (DW-019)

With the local database configured, set Jwt:SigningKey in DealWise.Api User Secrets before starting the API. Use a randomly generated Base64 key of at least 32 bytes. To initialise a new key once from the repository root in PowerShell 7, pipe it straight to the secret store. Replacing an existing key invalidates current access tokens.

```powershell
@{ 'Jwt:SigningKey' = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48)) } |
    ConvertTo-Json -Compress | dotnet user-secrets set --project backend/src/DealWise.Api
```

Use /login or /signup in the Vite app. The protected /home route displays the current account and supports logout. The connection overview is at /system in development. Signup, login, refresh and logout use POST under /api/v1/auth with the X-DealWise header set to 1. GET /api/v1/auth/me requires a bearer token and an active session. Keep requests on the same origin via Vite. The browser holds access tokens in memory. Refresh cookies are HttpOnly and use SameSite Strict. Each refresh replaces the cookie and retains the original session deadline. Logout revokes that session. Five consecutive failed passwords lock the account for 15 minutes.

## Local MySQL (DW-018)

Development loads the password-free connection string from appsettings.Development.json. For a migrated local database, run `./scripts/setup-local-database.ps1` once in a private Windows terminal. Enter the local administrator password only at the MySQL prompt. The script creates a localhost-only application account and saves its generated password in API User Secrets. It stops if that account already exists. The app has table-level DML permissions and read-only migration history. Keep migrations separate.

Run `dotnet run --project backend/src/DealWise.Api --launch-profile http -- --check-database` to check migration history and read access without applying migrations. The DealWise HeidiSQL profile targets 127.0.0.1 port 3306, user dealwise_app and database filter dealwise_dev. Enter the generated password privately from Manage User Secrets.

After AddMyCards, expect ten application tables plus EF history. For existing installations,
the database administrator grants dealwise_app SELECT on banks, card_networks, card_products
and card_product_networks, plus SELECT, INSERT, UPDATE and DELETE on user_cards.
Keep catalog imports separate from the runtime identity. The setup script is for new accounts only.

### DW-023 · My Cards

After AddMyCards and the grants above, run `./scripts/import-cards.ps1` in a private
PowerShell 7 terminal. The local administrator enters the password at the MySQL
prompt. This imports reviewed reference values from `database/reference/initial-cards.sql`
in one transaction. Existing keys are preserved. Expected initial counts are five
issuers, ten products, three networks and five product-network pairs. Re-running
the import adds no duplicates. Refreshing the collector fixture alone does not
change the reviewed SQL. Review later source changes before updating reference data.

Sign in and open Profile → Manage cards or `/cards`. Search for Global,
choose Debit and select Visa. Save, reload, edit the nickname and confirm removal.
The eight products without confirmed network pairs accept an unknown network only.
No payment credentials or benefit calculations are required.

Authenticated `GET /api/v1/cards` returns products and the current user's selections.
POST to the same route or PUT to `/api/v1/cards/{publicId}` with issuerCode,
productCode, optional networkCode and optional nickname. DELETE uses the same
public ID route. Successful writes return 204. Invalid selections return 400,
missing or unowned records return 404 and duplicate selections return 409.

### DW-024 · My Memberships

After the approved AddMemberships migration, expect 13 application tables and EF
history. The migration includes seven merchants and eight plans. For an existing
local app account, grant SELECT on merchants and membership_plans and SELECT,
INSERT, UPDATE and DELETE on user_memberships. Use the development database
check above to confirm migration history and read access. No API keys are needed.

Open Profile → Manage memberships at `/memberships`. Choose a plan,
save a past expiry and check for Expired. Renew by changing the date to today
or clearing it. Reload to see Active. Cancel removal before confirming it.
Expiry is inclusive through the selected date in India, evaluated on each list
request. A blank expiry is a user declaration, not merchant verification.
DealWise never renews or cancels a subscription at the merchant.

Authenticated GET and POST use `/api/v1/memberships`. POST accepts merchantCode,
planCode and an optional expiresOn (YYYY-MM-DD). PUT and DELETE use
`/api/v1/memberships/{merchantCode}/{planCode}`. PUT requires expiresOn,
which can be null. Successful writes return 204. Invalid entries return 400,
absent selections return 404 and duplicates return 409.

Without Database:Password, persistence stays disabled. The health-only host still starts without a database. See the [account migration checks](../../database/diagrams/account-persistence-erd.md) for isolated testing.

| Future module | Public settings | Private backend settings |
| --- | --- | --- |
| MySQL | Database name dealwise_dev | Database:Password in API User Secrets |
| JWT | Issuer, audience, 15-minute access and 7-day sessions (30 days with Remember me) | Jwt:SigningKey |
| MailKit | Mailpit on localhost port 1025, inbox on 8025 | No local password. Use Email:Password only for authenticated mail |
| External providers | Providers:{name}:Enabled, timeout, model or limits | Providers:{name}:ApiKey |

### DW-027 · Product search providers

Search stays off until a source is enabled. Run `./scripts/set-provider-key.ps1 -Provider SerpApi`
in a private terminal. It saves the key in DealWise.Api User Secrets, turns the provider on and makes no search.
Use `-Provider Tavily` or `-Provider Gemini` for the optional ones.

| Setting | Use |
| --- | --- |
| `Providers:SerpApi:Enabled`, `Providers:SerpApi:ApiKey` | Finds store pages. One credit per new search, plus one Google Shopping lookup when a price or variant is unclear |
| `Providers:Tavily:Enabled`, `Providers:Tavily:ApiKey` | Optional. Reads up to five store pages per search when a price or variant is unclear. Without it, most Google Shopping prices stay unconfirmed |
| `Providers:Gemini:Enabled`, `Providers:Gemini:ApiKey`, `Providers:Gemini:Model` | Optional. Reads reviews and offers from store pages, which also needs Tavily, and suggests a spelling when a search finds nothing |
| `Providers:Keepa` | `Enabled`, `ApiKey`, `TimeoutSeconds`. Paid Keepa API: earlier Amazon prices for the history chart, saved as provider KEEPA |
| `PriceHistory:Sample` | Invented earlier prices, marked as sample on screen and stored as provider DEMO. Development only |
| `Providers:Sample:Enabled` | Invented products for local review. Development only and ignored when SerpApi is enabled |

Identical searches are served from memory for 15 minutes. When SerpApi fails, a search that found stores in the last
24 hours is shown again with its original time and a notice. These backups are lost when the API restarts. Each account can search 15 times a minute.
Only the typed product text is sent to a provider. Accounts, addresses and PIN codes never are.
**Check reviews and offers** runs only when the shopper presses it. It uses one SerpApi credit for the Amazon page,
one Tavily extraction for the other stores and one Gemini request for each of those pages, up to six stores in all.
The answer stays in memory for 24 hours, or 15 minutes when a store could not be read.
Each account can check five times a minute.
Up to four buyer reviews from the Amazon page are shown without names, with or without Amazon's summary. The default
model is `gemini-3.5-flash-lite`, because `gemini-3.8-flash` was often overloaded (503) or too slow on 27 December 2026.
Some store pages, such as Reliance Digital, load reviews and offers separately, so their text holds none.
Gemini receives public page text and the typed product name, never links, email addresses or long numbers. Google may
use free-tier requests to improve its products.

The API stops at startup when an enabled provider has no key.

A lost connection or a server fault is tried once more. A refused key, a used-up quota and a timeout are not,
because they would fail or cost again. After repeated faults within a minute the provider is paused for 30 seconds.

Use separate provider sections for SerpApi, Tavily, Gemini, YouTube, Keepa and any approved coupon service. Default each to disabled. Register outbound clients only for enabled integrations and validate their required credentials and positive bounded timeouts before use. Disabled providers must make no calls. Keep provider-specific settings alongside their modules.

Keep administrator credentials outside application configuration. Use separate identities for runtime CRUD, approved EF migrations and disposable integration tests. The API must never acquire schema administration privileges. Require a positive check of server, disposable database name and test identity before any future database tests. Fail closed if the test target cannot be verified.

## Regression checks and incident handling

The [test factory](../../backend/tests/DealWise.IntegrationTests/TestApiFactory.cs) defaults to Testing and replaces application configuration with tracked JSON and explicit in-memory test settings. Only Development contract tests include the Development JSON. Use disposable fixtures and fake mail and provider clients. Never use development credentials or live paid calls in automated tests.

Run the backend and frontend checks in the local guide. [Backend cases](../../backend/tests/DealWise.IntegrationTests/ConfigurationTests.cs) cover host isolation, option failures, Swagger gating and User Secrets registration. [Proxy cases](../../frontend/tests/apiOrigin.test.ts) cover defaults, valid local overrides and redacted failures.

Review staged paths and diffs before each commit. If a real credential is exposed, revoke or rotate it immediately, update its private source and check for unauthorized use. Remove exposed copies and coordinate any necessary history cleanup with the repository owner. Deleting the latest copy alone cannot invalidate a credential.

## Address management (DW-021)

The authenticated address list is available at /addresses via Profile. The API serves /api/v1/addresses and uses the existing account database. No new migration is needed. Run scripts/test-mysql.ps1 -Accounts to check ownership, duplicate writes and rollback on isolated MySQL.

PIN suggestions are disabled by default. For a development API process only, set the environment variable PostalCodes__Enabled to true before starting the API. Unset it afterwards. Only the six-digit PIN goes to api.postalpincode.in. Never include a saved address in a provider request. Successful suggestions are cached in memory for 24 hours. The provider times out after three seconds. State and district suggestions remain editable. City is entered manually. Disabled or unavailable lookup never blocks a valid manual entry.

The optional public lookup is limited to 30 requests per minute per IP. Per-account limits per minute are 60 reads, 10 adds, 20 edits, 10 deletes and 20 default selections. Concurrent ordinary edits use the last successful save. Address data stays in memory until leaving the page or ending the session.

## Gift card offers

Apply migration `AddVoucherConditions` (after approval), then import `database/reference/gift-cards.sql` after
`initial-cards.sql`. It adds Hubble and GyFTR discounts read on
23 December 2026, valid for one month. Only rates read on the seller's brand page are counted in savings estimates.
Then run `hubble-gift-cards.sql` and `gyftr-gift-cards.sql`, in that order, for both sellers' rates read on
28 December 2026.

After the card reward files, run `card-benefits-recheck.sql`. It records the 28 December 2026 recheck of card rates and bank
offers, and ends two Flipkart offers that apply only to EMI payments.
