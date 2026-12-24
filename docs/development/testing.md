# Local acceptance and regression testing

## Before review

Follow the [foundation verification guide](foundation.md) for the cross-project checks. Use xUnit for domain and architecture tests, TestApiFactory for HTTP behaviour, Vitest and Testing Library for React workflows, and a real browser for the local connection check. Use synthetic fixtures and test both failure and recovery. The MySQL engine check is separate from future EF migration tests.

1. Agree on acceptance examples before coding. Cover a successful workflow, invalid and boundary inputs, loading, empty and failed requests, retries and access restrictions when relevant.
2. Add behaviour tests during implementation. Exercise real controls using accessible roles, labels and user events. Stub the network boundary with sanitized data. Test API authorization and financial rules separately. No paid or production calls.
3. Run the slice locally. Check desktop, mobile, keyboard navigation and relevant integrations. Report URL, steps, sample input, expected outcome, actual result and limitations. Stop for the user's review.

## After the user approves a page

- Record each accepted workflow in the register below. Use one stable ID per behaviour, for example DW-012-AC01. Record page, preconditions, actions, visible outcome, approval reference and test path. Never mark an unreviewed screen approved.
- Add or confirm executable tests named with that ID under frontend/src/features/<feature>/ beside the component as *.test.tsx. Include expected text, state, navigation and outgoing request as relevant. Cover existing behaviour across changes. Use browser-level tests for critical cross-page journeys once the browser suite is approved.
- Verify a new assertion detects the intended regression, then rerun the clean suite. For bug fixes, reproduce the failure first. Avoid implementation-specific snapshots. Visual acceptance remains manual unless a separate visual suite is approved.
- Run npm run check from frontend on every relevant change. npm run test:watch gives immediate local feedback. For cross-layer changes also run the backend build, tests and integration checks once available.
- A failed acceptance case blocks completion. Report the ID, expected versus observed behaviour and reproduction steps. Do not skip tests, relax assertions or refresh baselines to conceal a failure. Intentional behaviour changes require approval, updated criteria, new evidence and renewed local review.

## Accepted page register

The Phase 0.4 local review approved the connection overview. The tooling smoke test remains separate.

| Case ID | Page and preconditions | Action | Expected result | Approval reference | Test file |
| --- | --- | --- | --- | --- | --- |
| DW-004-AC01 | /system, healthy API | Check again | Connected state, Swagger link and repeat health request | Phase 0.4 | [Test][connection] |
| DW-004-AC02 | /system, previously connected | Simulate network failure and retry | Stale response disappears, retry restores connection | Phase 0.4 | [Test][connection] |
| DW-004-AC03 | /system, malformed response | Open page | Invalid response reported | Phase 0.4 | [Test][connection] |
| DW-004-AC04 | Unknown route | Open missing URL | Link back to /system in development | Phase 0.4 | [Test][connection] |
| DW-016-AC01 | Signup, Empty signup | Submit invalid details | Field errors prevent navigation | Phase 2.2 | [Test][signup] |
| DW-016-AC02 | Signup, Personal details | Toggle password visibility by keyboard | Confirmation remains masked | Phase 2.2 | [Test][signup] |
| DW-016-AC03 | Signup, Completed address | Go back and continue | Both steps retain values | Phase 2.2 | [Test][signup] |
| DW-016-AC04 | Signup, Delivery address | Submit missing fields and invalid PIN | No request is sent | Phase 2.2 | [Test][signup] |
| DW-016-AC05 | Signup, Valid Office address | Submit twice | One signup request without confirmation, then logged in to home | Phase 2.2 | [Test][signup] |
| DW-016-AC06 | Signup, Duplicate email | Correct email and resubmit | Address retained, account created and logged in | Phase 2.2 | [Test][signup] |
| DW-016-AC07 | Signup, Network failure | Retry | Error clears, then logged in to home | Phase 2.2 | [Test][signup] |
| DW-019-AC01 | Signed out | Open /home | One refresh check and redirect to login | Phase 2.3 | [Test][sessions] |
| DW-019-AC02 | Login form | Submit invalid details and toggle visibility | Inline errors and reversible masking | Phase 2.3 | [Test][sessions] |
| DW-019-AC03 | Invalid credentials | Retry with Remember me | Correct request and signed-in welcome | Phase 2.3 | [Test][sessions] |
| DW-019-AC04 | Active session | Reopen the site | Refresh and load profile before showing home | Phase 2.3 | [Test][sessions] |
| DW-019-AC05 | Signed in | Log out | Clear profile and return to login | Phase 2.3 | [Test][sessions] |
| DW-019-AC06 | Logout offline | Retry logout | Keep profile until confirmed | Phase 2.3 | [Test][sessions] |
| DW-019-AC07 | Expired access | Request profile | Renew and retry once | Phase 2.3 | [Test][sessions] |
| DW-019-AC08 | Expired session | Fail renewal | Return to login without looping | Phase 2.3 | [Test][sessions] |
| DW-019-AC09 | Login and signup | Follow links | Navigate in both directions | Phase 2.3 | [Test][sessions] |
| DW-019-AC10 | Two tabs | Log out elsewhere | Clear the other tab | Phase 2.3 | [Test][sessions] |
| DW-020-AC01 | Signed out | Open profile | Redirect to login | Phase 2.4 | [Test][profile] |
| DW-020-AC02 | Personal information | Change name and cancel | Read-only email and original values | Phase 2.4 | [Test][profile] |
| DW-020-AC03 | Invalid details | Submit blank name and invalid mobile | Field errors prevent saving | Phase 2.4 | [Test][profile] |
| DW-020-AC04 | Profile update | Retry after failure | Only changed fields sent and welcome updated | Phase 2.4 | [Test][profile] |
| DW-020-AC05 | Change password | Reuse password and mismatch confirmation | Prevent submission and discard on cancel | Phase 2.4 | [Test][profile] |
| DW-020-AC06 | Wrong current password | Correct and retry | Only required fields sent and session cleared with login notice | Phase 2.4 | [Test][profile] |
| DW-021-AC01 | Signed out | Open addresses | Login shown without loading private data | Phase 2.5 | [Test][addresses] |
| DW-021-AC02 | Profile | Follow Manage addresses | Address list opens | Phase 2.5 | [Test][addresses] |
| DW-021-AC03 | Two saved addresses | Load the list | Default appears first with badge | Phase 2.5 | [Test][addresses] |
| DW-021-AC04 | Saved list | Open Add | Blank fields and Home selected | Phase 2.5 | [Test][address-forms] |
| DW-021-AC05 | New address | Select Other | Custom label appears | Phase 2.5 | [Test][address-forms] |
| DW-021-AC06 | Custom draft | Switch to Home | Label hidden | Phase 2.5 | [Test][address-forms] |
| DW-021-AC07 | Empty form | Submit invalid PIN | Validation blocks save and lookup | Phase 2.5 | [Test][address-forms] |
| DW-021-AC08 | New Office | Save | One new card and refreshed list | Phase 2.5 | [Test][address-forms] |
| DW-021-AC09 | Duplicate edit | Save | Conflict shown and input retained | Phase 2.5 | [Test][address-forms] |
| DW-021-AC10 | Pending creation | Double click Save | Only one write sent | Phase 2.5 | [Test][address-forms] |
| DW-021-AC11 | Existing address | Edit | Prefilled fields without PIN lookup | Phase 2.5 | [Test][address-forms] |
| DW-021-AC12 | Unchanged edit | Check Update | Button disabled | Phase 2.5 | [Test][address-forms] |
| DW-021-AC13 | Edited details | Cancel and discard | Original remains | Phase 2.5 | [Test][address-forms] |
| DW-021-AC14 | Dirty drawer | Close and keep editing | Draft retained | Phase 2.5 | [Test][address-forms] |
| DW-021-AC15 | Second address | Set as default | Refreshed list shows new default first | Phase 2.5 | [Test][addresses] |
| DW-021-AC16 | Ordinary address | Click Delete | Confirmation before request | Phase 2.5 | [Test][addresses] |
| DW-021-AC17 | Delete confirmation | Cancel | Address retained | Phase 2.5 | [Test][addresses] |
| DW-021-AC18 | Ordinary address | Confirm delete | Only selected card removed | Phase 2.5 | [Test][addresses] |
| DW-021-AC19 | Default address | Select replacement and delete | Replacement required and submitted | Phase 2.5 | [Test][addresses] |
| DW-021-AC20 | Only address | Check Delete | Disabled with explanation | Phase 2.5 | [Test][addresses] |
| DW-021-AC21 | Valid PIN | Wait for lookup | State and district suggested | Phase 2.5 | [Test][address-forms] |
| DW-021-AC22 | Lookup fails | Type state manually and retry | Manual correction preserved | Phase 2.5 | [Test][address-forms] |
| DW-021-AC23 | Two overlapping lookups | Resolve older result last | Latest PIN wins | Phase 2.5 | [Test][address-forms] |
| DW-021-AC24 | List network failure | Retry | Addresses loaded | Phase 2.5 | [Test][addresses] |
| DW-021-AC25 | Expired session | Receive unauthorized response | Return to login | Phase 2.5 | [Test][addresses] |
| DW-021-AC26 | Cached addresses | Sign out | Cache and cards cleared | Phase 2.5 | [Test][addresses] |
| DW-021-AC27 | Different session after refresh | Retry expired mutation | No write replay | Phase 2.5 | [Test][addresses] |
| DW-021-AC28 | Clean drawer | Escape | Focus returns to opener | Phase 2.5 | [Test][address-forms] |
| DW-021-AC29 | Rejected duplicate | Correct and save | Error clears and update succeeds | Phase 2.5 | [Test][address-forms] |
| DW-021-AC30 | Address list | Follow Back to profile | Profile opens | Phase 2.5 | [Test][addresses] |

[addresses]: ../../frontend/src/features/addresses/pages/AddressesPage.test.tsx
[address-forms]: ../../frontend/src/features/addresses/pages/AddressForms.test.tsx
[profile]: ../../frontend/src/features/profile/pages/ProfilePage.test.tsx
[sessions]: ../../frontend/src/features/authentication/SessionRoutes.test.tsx
[signup]: ../../frontend/src/features/registration/pages/SignupPage.test.tsx
[connection]: ../../frontend/src/features/system/ConnectionPage.test.tsx

### My Cards

| Case ID | Page and preconditions | Action | Expected result | Approval reference | Test file |
| --- | --- | --- | --- | --- | --- |
| DW-023-AC01 | My Cards · Signed out | Open /cards | Login opens without requesting private cards | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC02 | My Cards · Two saved cards | Manage cards from profile and return | Both network states display and the profile link works | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC03 | My Cards · Catalog offline | Retry after failure | Add disabled until successful empty list | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC04 | My Cards · Drawer open | Filter by type, search issuer and press Escape | Only matching options appear and drawer closes | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC05 | My Cards · No saved cards | Save debit card with network and nickname | POST sends only references and trimmed nickname, list reloads | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC06 | My Cards · Saved Visa card | Edit to a card without a confirmed network and clear nickname | PUT clears stale network and nickname | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC07 | My Cards · Drawer open | Enter digits, then submit a duplicate | Validation prevents numeric nickname and conflict preserves form | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC08 | My Cards · One saved card | Cancel removal then confirm | Only confirmed DELETE targets the saved ID | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |
| DW-023-AC09 | My Cards · Pending save | Attempt another submit | Save button stays disabled until completion | Phase 3.2 user acceptance | [My Cards tests][cards-tests] |

[cards-tests]: ../../frontend/src/features/cards/pages/MyCardsPage.test.tsx

Run `./scripts/test-mysql.ps1 -Accounts` for the authenticated API, ownership isolation,
duplicate protection, network validation and repeatable catalog import.
On Linux or macOS run `./scripts/test-mysql.sh` after `dotnet restore`. It needs MySQL 8.0
binaries on PATH, starts a throwaway loopback server on a random port and removes it afterwards.

### Browser tests

On Linux or macOS build the backend, run `npm ci` and `npx playwright install chromium` in frontend, then
`./scripts/test-e2e.sh`. It covers signup, login, exact-variant search, membership savings, store reviews and a list
plan with invented products. Ports 3306, 5091 and 5173 must be free, so stop an installed MySQL server first. Every
paid provider is switched off for the run. Set `E2E_BROWSER` to use an installed Chrome or Chromium.

The [Checks workflow](../../.github/workflows/checks.yml) runs the frontend, backend, MySQL and browser tests on each
pull request without secrets.

### Ten-product trial

With live providers on and the API running, `./scripts/run-product-trial.ps1 -Report <folder>` searches ten real
products and saves two CSV files with matches, prices, ratings, links and times. It asks before spending up to 20
SerpApi credits and 10 Tavily requests. Compare each price with the store page by hand.

### My Memberships

| Case ID | Page and preconditions | Action | Expected result | Approval reference | Test file |
| --- | --- | --- | --- | --- | --- |
| DW-024-AC01 | My Memberships · Signed out | Open memberships | Login without private request | Phase 3.3 user acceptance | [Membership tests][membership-tests] |
| DW-024-AC02 | My Memberships · Multiple saved plans | Follow profile link and return | Active and expired plans displayed | Phase 3.3 user acceptance | [Membership tests][membership-tests] |
| DW-024-AC03 | My Memberships · Offline | Retry | Empty list restored | Phase 3.3 user acceptance | [Membership tests][membership-tests] |
| DW-024-AC04 | My Memberships · Add drawer | Search store then plan | Stale selection cleared, Escape closes | Phase 3.3 user acceptance | [Membership tests][membership-tests] |
| DW-024-AC05 | My Memberships · No expiry | Save plan | POST null expiry, hide saved plan from picker | Phase 3.3 user acceptance | [Membership tests][membership-tests] |
| DW-024-AC06 | My Memberships · Active plan | Edit expiry and renew | PUT calendar date then null, expired then active | Phase 3.3 user acceptance | [Membership tests][membership-tests] |
| DW-024-AC07 | My Memberships · Duplicate | Submit already saved plan | Conflict keeps selection | Phase 3.3 user acceptance | [Membership tests][membership-tests] |
| DW-024-AC08 | My Memberships · Retired plan | Cancel then confirm removal | No editing, DELETE only on confirmation | Phase 3.3 user acceptance | [Membership tests][membership-tests] |

[membership-tests]: ../../frontend/src/features/memberships/pages/MembershipsPage.test.tsx

### Card benefits

| Case ID | Page and preconditions | Action | Expected result | Approval reference | Test file |
| --- | --- | --- | --- | --- | --- |
| DW-026-AC01 | Card benefits · ICICI Amazon Pay saved, no Prime | Check Amazon for INR 10,000 | INR 300, and INR 500 suggested with Prime | Phase 3.4 user acceptance, 22 Dec 2026 | [API checks][benefit-checks] |
| DW-026-AC02 | Card benefits · Active Prime membership | Check Amazon for INR 10,000 | INR 500 and no suggestion | Phase 3.4 user acceptance, 22 Dec 2026 | [API checks][benefit-checks] |
| DW-026-AC03 | Card benefits · Expired Prime membership | Check Amazon for INR 10,000 | INR 300 | Phase 3.4 user acceptance, 22 Dec 2026 | [API checks][benefit-checks] |
| DW-026-AC04 | Card benefits · ICICI Amazon Pay saved | Check Flipkart for INR 10,000 | INR 100 | Phase 3.4 user acceptance, 22 Dec 2026 | [API checks][benefit-checks] |
| DW-026-AC05 | Card benefits · SBI Cashback saved | Check Amazon for INR 50,000 | INR 2,000, marked as capped | Phase 3.4 user acceptance, 22 Dec 2026 | [API checks][benefit-checks] |
| DW-026-AC06 | Card benefits · Signed out, or amount zero | Request an estimate | Request rejected | Phase 3.4 user acceptance, 22 Dec 2026 | [API checks][benefit-checks] |

[benefit-checks]: ../../backend/tests/DealWise.IntegrationTests/Accounts/BenefitChecks.cs

## Definition of done

Verify the approved scope, tests, build where available, validation, errors, security, accessibility, responsiveness, updated documentation and clean diffs. Report skipped checks with reasons. Confirm user acceptance and regression evidence separately from Git permissions. Provide a proposed commit message and wait before proceeding.
