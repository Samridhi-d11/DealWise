# Draft delivery plan

DW-001 covers engineering rules and frontend checks. DW-002 finalized the local technology choices. DW-003, DW-004 and DW-005 completed local review with approval for the [backend foundation](decisions/0001-backend-architecture.md), [frontend foundation](decisions/0002-frontend-architecture.md), [repository structure](decisions/0003-repository-structure.md) and [local setup](development/local-setup.md). The database schema and shopping features require separate approval.

DW-006 introduces the [Git workflow](development/git-workflow.md), issue forms and pull request checklist. Phase 0.6 passed local review.

DW-007 · Phase 0.7 [database design](../database/README.md) passed ERD review. Provider configuration, entities, migrations and disposable database checks remain pending.

Phases 0.8–0.12 cover [configuration](development/configuration.md), safe error responses and logging, regression tests, local verification and [foundation acceptance](development/foundation.md). Phase 0 passed local acceptance.

Deliver one small, verified change per branch. Each row represents a milestone. Split each into schema, API contract, behaviour and UI tickets where appropriate. Record the evidence in the review.

| Phase | Scope | Exit check |
| --- | --- | --- |
| 0 | Repository rules, React, .NET health endpoint, database blueprint | Clean builds, tests, browser-to-API smoke check, disposable DDL check |
| 1 | Provider feasibility before paid commitments | Test one exact phone, shoe size and skincare pack against merchant pages. Record PIN, latency, cost, missing fields and variant errors. Never rank unknown totals. |
| 2 | Identity and addresses | Register, sign in, reset, edit profile, switch default PIN. Prove owner isolation. |
| 3 | Card catalog and My Cards | [3.1 Catalog evidence and schema review](../database/diagrams/my-cards.md). 3.4 [Dated benefits](../database/diagrams/card-benefits.md) cover Prime and fallback rates for two cards and passed local review. |
| 4 | Search and compare | Name and URL input, validated variants, delivery status, up to three direct merchants and handoff links. [DW-027](../database/diagrams/product-search.md) awaits review |
| 5 | Offers and payments | Coupons, bank promotions, vouchers and rewards. Test exclusions, caps, order of application and payable vs effective totals. [DW-028](../database/diagrams/offers.md) awaits review |
| 6 | Lists and budget | Quantities, thresholds and split orders. Verify against exhaustive results for small baskets. [DW-029](../database/diagrams/shopping-lists.md) awaits review |
| 7 | Wishlist and search history | Save, reopen and delete user-owned records. [DW-030](../database/diagrams/wishlist-history.md) awaits review |
| 8 | Reviews and alternatives | Merchant-specific counts, evidence-backed sentiment and comparable alternatives. [DW-031](../database/diagrams/ratings-alternatives.md) awaits review without sentiment, which needs an approved review source |
| 9 | Price history | Trailing 12 months, partial coverage, low, high, percent above low and rule-based suggestion only. [DW-032](../database/diagrams/price-history.md) awaits review |
| 10 | Release readiness | Accessibility, security, performance, deployment and tested recovery. [DW-033](development/release-readiness.md) awaits review without deployment |
| UI | Interface redesign | One menu on every signed-in page, a home dashboard and visual price breakdowns. DW-034 and login with signup in the same style, DW-035, await review |

## Phase 1.1 · Product discovery

The [seven-store probe](feasibility/serpapi-shopping.md) combines SerpApi discovery, Tavily Extract and Playwright for the fixed S25 variant. Record live observations separately from offline fixtures. General product matching and PIN delivery verification remain pending.

Create a read-only provider probe for Samsung Galaxy S25 Mint 12 GB / 256 GB in India. Start with one SerpApi Shopping request. Use Tavily only for missing merchant detail. Record anonymized fixtures. Reject Plus/Ultra, wrong storage, refurbished listings and aggregators. Require two distinct eligible offers before declaring a comparison winner. No checkout or personal data.

## Integration boundaries

React calls the .NET API. SerpApi discovers candidates. Merchant sources verify prices and delivery. Tavily helps extract accessible pages. Evaluate CouponAPI, Keepa and YouTube Data API separately for coverage. Gift voucher rates start with reviewed admin records. Gemini is optional for ambiguous matches, parsing terms, review summaries and explanations. Treat its output as untrusted. MySQL holds application state. No provider is assumed available until tested.
