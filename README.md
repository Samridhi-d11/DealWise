# DealWise

DealWise is a shopping assistant in development for shoppers in India. It will compare the same product variant across retailers and show two figures side by side — **what you pay at checkout** and **what the purchase may cost after cashback and rewards**.

**Project status · Phase 0.3** — The backend foundation includes a local health endpoint, Swagger UI and automated tests. The frontend has quality checks and a React test environment. Shopping features and the database schema are pending.

## The problem

A lower listing price can become a more expensive purchase once delivery fees, coupon restrictions and card benefits are taken into account. A shopper also needs to know whether the retailer delivers the exact size, colour or model to their PIN code. DealWise aims to bring those details into one comparison.

## Planned features

- **Product search and comparison** — Search by name or product link and compare up to three retailers for the same variant. Flag unconfirmed availability and missing charges.
- **Personalized savings** — Evaluate eligible coupons, card benefits, memberships and gift cards. Show which offers can be combined and how each affects the total.
- **Shopping lists** — Compare a single-store basket with split orders while respecting the amount the shopper can pay today.
- **Purchase timing** — Show the lowest and highest observed prices over the past 12 months, the percentage above the low and any gaps in historical coverage.
- **Product research** — Compare retailer ratings, review summaries and similar products. Save products to a wishlist or revisit earlier searches.

## Proposed architecture

The React client will call a single ASP.NET Core API. The backend will retrieve merchant data, validate product matches and calculate eligible discounts. MySQL will store application records and dated price observations.

| Layer | Technology | Responsibility |
| --- | --- | --- |
| Web client | React, TypeScript, Vite | Search, comparisons and account management |
| Backend | C#, ASP.NET Core 10 | API endpoints, offer eligibility and price calculations |
| Storage | MySQL 8.0 | Profiles, product variants, merchant listings and price history |
| Quality checks | ESLint, Prettier, Vitest, React Testing Library | Static analysis, formatting and interaction tests |

External data providers are still under evaluation. The [draft roadmap](docs/ROADMAP.md) describes the planned feasibility checks.

## Repository structure

| Directory | Scope |
| --- | --- |
| [frontend/](frontend/) | React dependencies, TypeScript configuration and test tooling |
| [frontend/tests/](frontend/tests/) | Test setup and keyboard interaction smoke test |
| [backend/](backend/) | .NET solution, four application projects and two xUnit projects |
| [database/](database/) | Database design conventions |
| [docs/](docs/) | Roadmap, engineering standards and acceptance criteria |

## Getting started

No database or API credentials are required for the current checks.

### Backend

Use the .NET 10 SDK. From the repository root run the following commands.

```sh
dotnet restore backend/DealWise.slnx --locked-mode
dotnet build backend/DealWise.slnx --no-restore
dotnet test backend/DealWise.slnx --no-build
dotnet run --project backend/src/DealWise.Api --launch-profile http --no-build
```

Open [Swagger UI](http://localhost:5091/swagger/index.html) and execute [GET /api/v1/health](http://localhost:5091/api/v1/health). Expect HTTP 200 and `{"status":"ok"}`. This checks API liveness only. Stop the server with Ctrl+C. In Visual Studio, open `backend/DealWise.slnx` and select DealWise.Api as the startup project. See the [architecture decision](docs/decisions/0001-backend-architecture.md) for project boundaries and pending work.

### Frontend checks

Use Node.js 24 and npm 11. From the repository root run the following commands.

```sh
cd frontend
npm ci
npm run check
```

In PowerShell, use `npm.cmd` if script execution is restricted.

## Development and testing

Run these commands from `frontend/`.

| Command | Purpose |
| --- | --- |
| `npm run check` | Check formatting, lint, type-check and run tests in sequence |
| `npm run format` | Apply Prettier formatting |
| `npm run lint` | Run ESLint with zero warnings allowed |
| `npm run typecheck` | Check strict TypeScript types without generating output |
| `npm test` | Run the test suite once |
| `npm run test:watch` | Rerun affected tests during development |

The [smoke test](frontend/tests/tooling.test.tsx) verifies that pressing Enter on a focused button changes its accessible state. It covers the test environment only. Each approved page will have regression tests for its accepted workflows.

See the [engineering standards](docs/development/standards.md) for naming and code organization, and the [testing guide](docs/development/testing.md) for acceptance criteria and regression checks.

## Project progress

Follow the [development history](https://github.com/Samridhi-d11/DealWise/commits/dev/) or [compare dev with main](https://github.com/Samridhi-d11/DealWise/compare/main...dev).
