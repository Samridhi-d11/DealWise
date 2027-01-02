# Engineering and review standards

Read the [agent agreement](../../AGENTS.md) and the relevant [frontend](../../frontend/AGENTS.md), [backend](../../backend/AGENTS.md) or [database](../../database/AGENTS.md) guidance. The owner's [coding rules](coding-rules.md) add detail on every topic below. These are review standards, not authorization to build future modules.

## Task record

Use DW-### identifiers. Record the goal, assumptions, scope, exclusions, affected files, external costs, API and database effects, acceptance examples, checks, approval and evidence. Track discussion → awaiting approval → approved → implementation → testing → local user review → changes requested or accepted → regression verified → committed → pushed. Only mark milestones actually reached. Record significant technical decisions in docs/decisions with context, alternatives, consequences and approval status.

## Design

Apply single responsibility, open/closed extension, substitutability, small interfaces and dependency inversion to actual problems. Keep related code together and distinct concerns apart. Validate at boundaries and use guard clauses. Prefer straightforward composition and reuse over duplication, inheritance chains or abstractions for hypothetical requirements. Avoid catch-all helpers, silent failures, dead code, commented-out implementations and unexplained constants. Explain why a decision exists. Remove unused imports and avoid new warnings.

## Naming

| Area | Convention |
| --- | --- |
| C# | PascalCase types, methods and properties, I-prefixed interfaces, Async suffix for async methods, camelCase parameters and _camelCase private fields |
| React | PascalCase components and files, useCamelCase hooks, camelCase functions and variables, kebab-case feature folders |
| Cross-cutting | is/has/can for predicates, UPPER_SNAKE_CASE environment keys, explicit units on amounts and durations |
| Git | Follow the [Git workflow](git-workflow.md) for task IDs, branch names, Conventional Commits and pull requests |

## Size review thresholds

Prefer 5–20 lines per method. Review beyond 30 lines, four parameters, three nesting levels or complexity ten. Review React logic separately from declarative markup. Keep components around 40–100 lines and pages around 60–120. Split on independent responsibilities. Never compress code or fragment a cohesive function to satisfy a count.

| File | Review above |
| --- | ---: |
| Frontend page | 200 |
| Component, type definitions or API client | 150 |
| Hook or validation | 120 |
| Utility | 100 |
| Controller, domain entity or middleware | 150 |
| Service or external provider | 200 |
| DTO | 80 |
| Interface | 60 |
| Validator | 120 |
| Test | 300 |

ESLint checks TypeScript size and complexity. TSX functions get 100 lines including markup. Review non-render logic at 30 lines. Blank lines and comments are excluded. C# thresholds are manual review items. Generated migrations, lockfiles and generated clients are exempt. Explain exceptions and obtain review before changing rules. Never bypass a check just to make it pass.
