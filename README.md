# DealWise

DealWise is a shopping assistant in development for shoppers in India. It compares the same product variant across retailers and shows two figures side by side — **what you pay at checkout** and **what the purchase may cost after cashback and rewards**.

**Project status** — All the features listed below are built and merged. Nothing is deployed. See the [roadmap](docs/ROADMAP.md), [configuration and secrets](docs/development/configuration.md) and [release readiness](docs/development/release-readiness.md).

## The problem

A lower listing price can become a more expensive purchase once delivery fees, coupon restrictions and card benefits are taken into account. A shopper also needs to know whether the retailer delivers the exact size, colour or model to their PIN code. DealWise brings those details into one comparison.

## Features

**Shopping**

- **Product search and comparison** — Search by product name or store link and compare up to three stores for the same variant. A broad search asks which product or size you mean. Unconfirmed variants, stock and delivery charges are flagged. If stores can't be checked, results from the last 24 hours are shown with their time.
- **Best way to pay** — See what you pay today and the effective price at each store, using your cards and memberships, coupons, bank offers and gift cards. Offers are combined only when their terms allow it.
- **Reviews and store offers** — See what buyers liked and disliked, with quotes from the reviews, and the coupons and bank offers on each store page. Store ratings appear beside prices.
- **Price history** — See the lowest and highest prices seen in the last 12 months, a chart, how far today's price is above the lowest, and advice on whether to wait. Days without a price are stated.
- **Shopping lists** — Plan a whole list from one store or split between stores, within a budget. The budget is not confirmed while a delivery charge is unknown.
- **Wishlist** — Save products and see their latest price.
- **Search history** — Repeat, remove or clear your last 50 searches.

**Wallet**

- **Cards** — Save the credit and debit cards you own by name, with an optional nickname. Card numbers, CVVs and PINs are never asked for.
- **Memberships** — Record store memberships such as Amazon Prime with an expiry date, because some card rates need one.
- **Card benefits** — Compare what each saved card could earn at a store for a given amount, with links to the bank's terms.
- **Gift cards** — Find discounted store gift cards from Hubble and GyFTR by store and amount. Matching gift cards also appear beside a price comparison.

**Account**

- **Signup and login** — Create an account, log in, stay logged in with Remember me and log out.
- **Profile** — Edit your personal details and change your password.
- **Addresses** — Save delivery addresses and choose a default. An optional PIN code lookup fills in the city and state.
- **Home page** — Start a search, finish setting up, and open recent searches, lists and the wishlist.

Not built yet: resetting a forgotten password, and checking delivery to a PIN code.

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
