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
| DW-004-AC01 | Overview, healthy API | Check again | Connected state, Swagger link and repeat health request | Phase 0.4 | [Test][connection] |
| DW-004-AC02 | Overview, previously connected | Simulate network failure and retry | Stale response disappears, retry restores connection | Phase 0.4 | [Test][connection] |
| DW-004-AC03 | Overview, malformed response | Open page | Invalid response reported | Phase 0.4 | [Test][connection] |
| DW-004-AC04 | Unknown route | Open missing URL | Link back to overview | Phase 0.4 | [Test][connection] |
| DW-016-AC01 | Signup, Empty signup | Submit invalid details | Field errors prevent navigation | Phase 2.2 | [Test][signup] |
| DW-016-AC02 | Signup, Personal details | Toggle password visibility by keyboard | Confirmation remains masked | Phase 2.2 | [Test][signup] |
| DW-016-AC03 | Signup, Completed address | Go back and continue | Both steps retain values | Phase 2.2 | [Test][signup] |
| DW-016-AC04 | Signup, Delivery address | Submit missing fields and invalid PIN | No request is sent | Phase 2.2 | [Test][signup] |
| DW-016-AC05 | Signup, Valid Office address | Submit twice | One request without confirmation, then success | Phase 2.2 | [Test][signup] |
| DW-016-AC06 | Signup, Duplicate email | Correct email and resubmit | Address retained and account created | Phase 2.2 | [Test][signup] |
| DW-016-AC07 | Signup, Network failure | Retry | Error clears on success | Phase 2.2 | [Test][signup] |

[signup]: ../../frontend/src/features/registration/pages/SignupPage.test.tsx
[connection]: ../../frontend/src/features/system/ConnectionPage.test.tsx

## Definition of done

Verify the approved scope, tests, build where available, validation, errors, security, accessibility, responsiveness, updated documentation and clean diffs. Report skipped checks with reasons. Confirm user acceptance and regression evidence separately from Git permissions. Provide a proposed commit message and wait before proceeding.
