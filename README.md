# DealWise

DealWise is a shopping assistant in development for shoppers in India. It compares the same product variant across retailers and shows two figures side by side — **what you pay at checkout** and **what the purchase may cost after cashback and rewards**.

**Project status** — Accounts, addresses, cards, memberships and card benefits are accepted. Search, savings, lists, wishlist, history, ratings and price history are built and await review. Nothing is deployed. See the [roadmap](docs/ROADMAP.md), [configuration and secrets](docs/development/configuration.md) and [release readiness](docs/development/release-readiness.md).

## The problem

A lower listing price can become a more expensive purchase once delivery fees, coupon restrictions and card benefits are taken into account. A shopper also needs to know whether the retailer delivers the exact size, colour or model to their PIN code. DealWise brings those details into one comparison.

## Features

- **Product search and comparison** — Search by name or product link and compare up to three retailers for the same variant. Flag unconfirmed availability and missing charges.
- **Personalized savings** — Evaluate eligible coupons, card benefits, memberships and gift cards. Show which offers can be combined and how each affects the total.
- **Shopping lists** — Compare a single-store basket with split orders while respecting the amount the shopper can pay today.
- **Purchase timing** — Show the lowest and highest observed prices over the past 12 months, the percentage above the low and any gaps in historical coverage.
- **Product research** — Compare retailer ratings and review summaries. Save products to a wishlist or revisit earlier searches.

## Architecture

The React client calls a single ASP.NET Core API. The backend retrieves merchant data, validates product matches and calculates eligible discounts. MySQL stores application records and dated price observations.

| Layer | Technology | Responsibility |
| --- | --- | --- |
| Web client | React, TypeScript, Vite | Search, comparisons and account management |
| Backend | C#, ASP.NET Core 10 | API endpoints, offer eligibility and price calculations |
| Storage | MySQL 8.0 | Profiles, product variants, merchant listings and price history |
| Quality checks | ESLint, Prettier, Vitest, React Testing Library | Static analysis, formatting and interaction tests |

Live search uses SerpApi. Tavily, Gemini and Keepa are optional and add page prices, review summaries and price history. All are off by default, as the [configuration guide](docs/development/configuration.md) explains.

## Repository structure

The [repository map](docs/decisions/0003-repository-structure.md) explains where each feature, test and configuration file belongs.

| Directory | Scope |
| --- | --- |
| [frontend/](frontend/) | React client, shared API layer and test tooling |
| [frontend/tests/](frontend/tests/) | Test setup and keyboard interaction smoke test |
| [backend/](backend/) | .NET solution, four application projects and two xUnit projects |
| [database/](database/README.md) | Data ownership, reference data and schema diagrams |
| [docs/](docs/) | Roadmap, engineering standards and acceptance criteria |

## Getting started

Follow the [local setup guide](docs/development/local-setup.md) to set up the database, run tests and start both projects in two terminals. Running the app needs a local MySQL database. Provider keys are optional and turn on live search.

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

The [connection tests](frontend/src/features/system/ConnectionPage.test.tsx) cover the first application workflow using controlled API responses. The [frontend decision](docs/decisions/0002-frontend-architecture.md) describes module boundaries and planned extensions.

See the [engineering standards](docs/development/standards.md) for naming and code organization, and the [testing guide](docs/development/testing.md) for acceptance criteria and regression checks.

## Project progress

See the [contribution guide](CONTRIBUTING.md) for task planning, local checks and pull requests.

Follow the [development history](https://github.com/Samridhi-d11/DealWise/commits/dev/) or [compare dev with main](https://github.com/Samridhi-d11/DealWise/compare/main...dev).
