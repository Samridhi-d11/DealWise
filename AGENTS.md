# DealWise engineering agreement

Read this before editing. Read README.md, docs/ROADMAP.md and relevant module documentation. Check git status and the current branch. Preserve user changes. Treat prototype/ and root tests/ as historical references only.

## Work in reviewable steps
- Pick one roadmap task. State its goal, affected files, acceptance cases and exclusions. Ask when a business decision changes behaviour.
- Work on a topic branch based on the agreed starting point. Do not change main, rewrite history, backdate commits or push without explicit permission.
- Implement one complete behaviour at a time. Include tests and documentation with each change. Stage explicit paths, inspect the staged diff and check for secrets. Use conventional messages such as feat(wallet): validate card ownership.
- Keep unrelated refactors, generated output and formatting churn out of the change. Commit lockfiles. Report checks run, limitations and next task. Never claim an unexecuted check passed.

## Architecture
- React with strict TypeScript in frontend/src. Group code by feature under features/<name> as features arrive. Keep reusable UI in shared only after genuine reuse. Separate API calls, view state and rendering. Handle loading, empty, error and success. Use native controls, labels, keyboard navigation and mobile layouts.
- ASP.NET Core 10 modular monolith in backend/src. Organize by capability, with thin HTTP endpoints, explicit DTOs, validated inputs, injected services and independent domain rules. Extract separate projects when real dependencies require them. Avoid generic repositories over EF Core, speculative abstractions and catch-all utilities.
- Keep provider calls behind typed clients. Use async I/O, cancellation, bounded timeouts and explicit failure states. No credentials in React, Git, tests or logs. Validate merchant URLs before server-side fetches. Authorize every user-owned resource by authenticated owner.
- MySQL 8.0, InnoDB, utf8mb4, UTC timestamps, parameterized queries, decimal money in C# and DECIMAL in SQL. Name keys and constraints clearly. Review generated migrations and test on disposable data first. No destructive schema changes without explicit approval.
- Keep code small and readable. Prefer descriptive names, nullable annotations and explicit types at boundaries. Comments explain decisions. Avoid any, disabled checks, silent errors and unnecessary packages.

## Product rules
- Store card product references only. Never collect PAN, CVV or PIN credentials. Postal PIN codes are address fields. Assume full remaining monthly benefits and label estimates.
- Exact variant and merchant identity matter. Keep uncertain availability separate. Never invent missing prices, delivery costs or savings. Store source and observation time. Separate payable today from estimated effective cost. Check caps, stacking and minimum spend.
- External APIs supply observations. Pretrained Gemini can interpret text with evidence. C# owns eligibility, arithmetic, ranking and historical advice. No alerts, price forecasts or model training.
- Do not present mock data as live. Never run paid tests or send personal information to providers without authorization.

## Before handoff
Run affected checks in README.md, git diff --check and git diff --cached --check. Add regression coverage for defects. Test invalid inputs and boundary values alongside happy paths. Update docs when behaviour, configuration or contracts change. Explain skipped checks.
