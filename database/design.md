# DW-007 · Database decisions

Review the [ERD](diagrams/dealwise-erd.md), [logical dictionary](data-dictionary.md) and [migration and test plan](migration-plan.md) together. Points 1–8 record prior decisions. Points 9–40 record the approved design. No database changes are part of this deliverable.

## Accounts and shared conventions · 1–9, 29–32

One MySQL 8.0 database with InnoDB, utf8mb4 and one EF Core Code First history. Use Infrastructure for Identity, provider configuration and mappings. Keep basic profile data with ApplicationUser. Keep business entities independent of Identity. Use BIGINT internally, selective UUIDs externally and composite keys on pure mappings. No generic lookup table.

Use email and password with a user-only Identity store. Sign-in does not require email verification. Registration creates a customer and first default address atomically. Plan email only for account creation notices after commit and password resets. Both are separate from signup and will use MailKit with local Mailpit. Use time-limited recovery links and generic responses. Rate-limit attempts. Mobile is required contact data only. No SMS, OTP table or recovery by mobile.

Use 15-minute access JWTs in memory and rotating refresh tokens with a seven-day lifetime in secure HttpOnly cookies with CSRF protection. Store only refresh token hashes. Serialize refresh by session, revoke the family on reuse and revoke sessions on password reset, suspension or logout-all. Check current account status on protected operations. Audit sanitized outcomes. Keep secrets, raw tokens and full addresses out of logs.

Tracked writes use a scoped current actor and UTC TimeProvider in the existing interceptor. Protect original creation fields and stamp updates only on changes. System actors may be null. Actor IDs never confer ownership. Explicitly handle bulk operations. Use Identity concurrency stamps and an application-managed revision on concurrently edited catalog and list aggregates. Reject stale updates. Wrap multi-row changes in transactions and keep external calls outside them.

Four address lines with the first required. Allow Home, Office or Other with custom label. Require city, state and six digits starting 1–9. Suggest from the optional server-side PIN lookup with a 24-hour memory cache. Permit manual correction and distinguish provider failure and unknown PIN from invalid format. Several offices may share a PIN. Under a user-row lock, clear the old default before setting its replacement. A unique generated column returning user_id for defaults and NULL otherwise enforces at most one. Require an explicit replacement when deleting the default. Delete and promote atomically. Reject deletion of the final saved address. Compare the normalized lines, city, state and PIN per owner under the same lock. Ignore labels, optional district, case, commas and repeated whitespace. Redux holds temporary location changes. Discard stale responses and recompute costs on PIN switch. Send only the PIN for serviceability.

## My Cards, benefits and memberships · 10–12, 26, 38

[My Cards review](diagrams/my-cards.md) covers catalog identity and optional network selection.

A card product identifies an issuer, credit/debit type and variant. Separate materially different benefits by variant. Allow multiple supported networks and merchant partners. User selections carry only catalog references and an optional nickname. Never store card numbers, CVV, expiry or banking PINs. For duplicate prevention index owner, product and a generated network key mapping NULL to reserved zero. Validate supported network pairs. Missing network or membership evidence cannot unlock restricted discounts.

Use verified, dated benefit versions. Apply exclusions first, then choose the most specific applicable rate for a benefit family, using priority to break ties. Reject ambiguous overlapping versions. Do not add fallback and merchant rates together. For points use the applicable spend unit and documented redemption conversion. Show unvalued points separately. Label estimates assuming the full remaining monthly cap and consume each cap once across the proposed basket. Memberships require an active plan and valid user selection.

Admin imports use stable codes, versioned source files, effective dates, provenance and verification dates. Stage, validate duplicates and references, preview changes, approve and upsert transactionally. Repeating the same import must produce no changes. Disable withdrawn records. Never seed users or credentials. Domain allowlists are maintained independently of display names.

## Products and offers · 13–19, 33–34, 36–37

Resolve names and sanitized URLs to canonical products. Match typed category attributes such as size, storage, colour and pack quantity. Use verified identifiers before normalized variant keys. Preserve original merchant listing IDs and seller scope. Hold ambiguous listings for verification. Restrict redirects to approved destinations. Do not link a new product to an existing listing solely by title.

SerpApi discovery, Tavily enrichment, Keepa history and merchant integrations require feasibility checks. Store provider, source and actual observation time. Reuse fresh public delivery evidence only for the same listing, seller, PIN and provider. Bypass shared cache for personalized charges. Recheck expired evidence. A postal match cannot establish delivery. Keep unknown, unavailable and eligible distinct. Missing fees or an uncertain variant prevent a confirmed total. Display up to three distinct direct merchants and require two to declare a winner.

C# evaluates the effective window, eligibility, thresholds, exclusions, basket scope and verified stacking terms. OR within an eligible dimension, AND across dimensions. Reject unknown combinations from confirmed savings. Include card and voucher compatibility in typed rule parameters. Validate bounded tiers and caps. Round monetary amounts to paise per offer terms. Payable today includes delivery, immediate discounts, voucher purchase cost and any residual checkout payment. Never count voucher face value twice. Subtract only valued deferred benefits for estimated effective cost. Show suggested GyFTR or Hubble options separately until verified.

## User workflows · 20–23

History stores sanitized searches and optional matched variants. Snapshots retain policy version, evidence, ordered discounts, assumptions and delivery status even after cache expiry. Do not rewrite a past quote with new terms. Compare single-store and split orders with positive quantities. Enforce budget against total immediate spend. Allocate thresholds, voucher denominations and caps at the correct scope. Prefer lowest known effective cost, then lower immediate spend and fewer orders. Compute candidates in memory and persist only an explicitly saved winner with its input snapshot.

Separate retailer ratings and scales. Store permitted review excerpts and evidence links. Gemini may summarize supported sources including permitted YouTube material. Validate output and require matching evidence before showing conclusions. Alternatives must be distinct, comparable variants with reasons. On source removal invalidate derived summaries. Compute trailing 12-month low, high, coverage and percentage above a positive low from comparable observed prices. Keep price series distinct from personalized checkout estimates. Report insufficient coverage or zero denominator. No alerts, forecasting or model training.

## Lifecycle and access · 24–25, 31–35, 39–40

Enforce authenticated ownership through every parent chain. Hard-delete addresses, wallet selections, history and wishlist items on authorized removal. Confirm shopping list deletion. Cascade list to items and runs, run to plan, plan to orders, order to lines and discounts. Cascade comparison to results and results to discounts. During approved account erasure remove owned data through those chains, including Identity dependents. Revoke and purge tokens in successor-safe order. Detach permitted audit events from deleted identities. Resolve actor identifiers under the approved privacy policy. Preserve shared product data. Deactivation blocks access but retains records.

Restrict other parent deletions by default. Expire offers and version benefits. Archive listings and deactivate master records. No initial recycle bin. Future recoverable entities may implement ISoftDeletable with deleted_at and deleted_by, restricted restore and child visibility tests. Purge expired cache entries and obsolete snapshots before referenced observations. Retain enough comparable observations for trailing-year reports subject to source permissions. Approve exact retention periods, backup expiry and anonymization rules before storing real personal data. Keep local test data synthetic.

Start with indexed range queries on listing/time, user/time and expiry. Inspect query plans and row growth before adding summary tables or partitioning. Project only required fields and paginate histories. The [migration plan](migration-plan.md) covers backup, rollback and verification.
