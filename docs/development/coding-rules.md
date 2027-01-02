# Coding rules for AI agents

Set by the project owner on 26 December 2026. They apply to writing, changing, reviewing and refactoring code.

**How they fit with the other guides.** The [agent agreement](../../AGENTS.md), the [engineering standards](standards.md) and the module guides come first where they differ. For example, the size limits in the standards are stricter than section 3 and stay in force. Apply the rules with judgement. Do not split cohesive code, add layers or add patterns only to satisfy a line below.

## 1. Core software engineering principles

- SOLID: Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion.
- OOP: encapsulation, abstraction, inheritance, polymorphism.
- DRY, KISS, YAGNI, Separation of Concerns and the Law of Demeter.
- Clean Code, high cohesion and loose coupling, composition over inheritance.
- Single source of truth. Fail fast. Defensive programming. Design by contract.
- Principle of least astonishment. Principle of least privilege.
- Boy Scout Rule: leave the code cleaner than you found it.
- Convention over configuration. Avoid premature optimization.

## 2. Naming conventions

- Use meaningful, descriptive and self-explanatory names. Follow the conventions of the language.
- C#: PascalCase for classes, methods and public properties, camelCase for local variables and parameters, `_camelCase` for private fields, an `I` prefix for interfaces and an `Async` suffix for asynchronous methods.
- React and TypeScript: PascalCase for components and types, camelCase for functions.
- Use `is`, `has`, `can` or `should` for boolean variables. Use verbs for functions and nouns for classes.
- Avoid ambiguous names such as `data`, `temp`, `obj`, `flag` and `val`, and unnecessary abbreviations.
- Include units where applicable, such as `timeoutSeconds`.
- Keep business terms, file names and folder names consistent.

## 3. Code length and complexity

| Component | Preferred limit | Review threshold |
| --- | --- | --- |
| Function | 5–25 lines | 40 lines |
| Class | 100–200 lines | 300 lines |
| File | 100–250 lines | 400 lines |
| Controller action | 5–15 lines | 25 lines |
| React component | 50–150 lines | 250 lines |
| Custom hook | 20–60 lines | 100 lines |
| Function parameters | 0–3 | 5 |
| Constructor dependencies | 2–5 | 7 |
| Nesting depth | 1–2 | 3 |
| Cyclomatic complexity | 1–5 | 10 |
| Cognitive complexity | Below 10 | 15 |
| Characters per line | 100–120 | 120 |
| Inheritance depth | 1–2 | 3 |

These are review thresholds, not strict limits. Do not split cohesive code just to satisfy line counts.

## 4. Function and method practices

- One function performs one logical operation at a single level of abstraction.
- Write small, focused and reusable functions. Avoid unnecessary parameters and wrapper functions.
- Avoid boolean flag arguments where they obscure behaviour.
- Prefer pure functions. Minimize side effects. Do not modify input parameters unexpectedly.
- Use guard clauses and early returns. Avoid deep nesting.
- Keep inputs and outputs predictable, with appropriate return types.
- Propagate cancellation tokens where applicable. Avoid unnecessary asynchronous operations.

## 5. Class and object design

- Maintain single responsibility. Avoid God classes and God services.
- Use appropriate access modifiers and encapsulate internal implementation.
- Prefer immutable objects where appropriate and readonly fields wherever possible.
- Use constructor-based dependency injection. Avoid circular dependencies.
- Avoid unnecessary interfaces, abstract classes and static classes. Avoid global mutable state.
- Keep related data and behaviour together. Protect objects from entering invalid states.
- Prefer composition over deep inheritance.

## 6. Architecture and folder structure

- Follow the existing project architecture, and Clean Architecture where appropriate.
- Keep layers clearly separated with a proper dependency direction. Keep controllers thin and business logic out of presentation.
- Organize by module and feature, with clear module boundaries. Justify every cross-module dependency.
- Separate domain entities, DTOs and persistence models.
- Avoid unnecessary architectural layers and microservices.
- Maintain scalability, extensibility and backward compatibility.
- Follow consistent folder and file structures.

## 7. Design patterns

Use a pattern only when it solves a genuine problem. Do not overengineer.

| Category | Patterns |
| --- | --- |
| Creational | Factory, Abstract Factory, Builder, Singleton |
| Structural | Adapter, Facade, Decorator, Proxy, Composite, Bridge, Flyweight |
| Behavioural | Strategy, Observer, State, Command, Mediator, Template Method, Chain of Responsibility, Iterator, Visitor, Memento, Interpreter |
| Architectural | Repository, Unit of Work, Specification, Dependency Injection, CQRS |
| Reliability | Circuit Breaker, Retry, Outbox, Bulkhead |

## 8. Code reusability

- Inspect existing implementations before writing new code. Reuse existing services, components, utilities and validators.
- Avoid copy-pasting. Centralize shared business logic, constants and configuration.
- Extract genuinely reusable functionality. Avoid premature abstractions.
- Avoid duplicate calculations, API calls and database queries.
- Avoid generic utility classes with unrelated responsibilities.

## 9. Clean code and formatting

- Write self-documenting code with consistent indentation and formatting. Prefer readability over cleverness.
- Follow `.editorconfig`, ESLint, Prettier and the configured analyzers. Resolve relevant compiler warnings.
- Remove unused imports and variables, dead or unreachable code and commented-out code.
- Avoid magic numbers and magic strings.
- Avoid unnecessary conditions, complex ternary expressions and deeply nested loops or conditions.
- Avoid excessive comments. Comments explain why, not what.
- Avoid temporary hacks and unnecessary workarounds.

## 10. Error and exception handling

- Fail fast. Never silently swallow exceptions or use empty catch blocks.
- Never introduce unapproved fallbacks, return fake success responses or hide actual errors using default values.
- Use centralized exception handling and meaningful exception types. Return appropriate messages and status codes.
- Preserve original exception details and stack traces. Avoid duplicate exception logging.
- Handle expected and unexpected failures appropriately. Handle external service failures explicitly.
- Do not expose internal errors to users.
- Retry only appropriate transient failures.
- Document any approved exceptions to these error-handling rules.

## 11. Type safety and null handling

- Use strongly typed models, nullable reference types in C# and TypeScript strict mode.
- Avoid `any`, unnecessary `dynamic`, unsafe casts and unnecessary null-forgiving operators.
- Validate nullable values, and validate data at system boundaries.
- Use enums or value objects for fixed domain values.
- Distinguish between null, empty, zero and invalid values. Do not use default values to conceal missing information.

## 12. Configuration and constants

- Never hardcode credentials, API keys, secrets, environment URLs, or tenant, organization or customer IDs.
- No unexplained magic numbers and no unnecessary hardcoded business rules.
- Use environment variables for environment-specific configuration, centralized constants and strongly typed configuration.
- Validate required configuration at startup.
- Use approved secret management. Keep environment configurations separate.

## 13. Database practices

- Avoid N+1 queries, unnecessary calls, unneeded columns and unjustified queries inside loops.
- Filter, sort and page in the database. Use projection. Avoid premature materialization.
- Use `AsNoTracking()` for appropriate read-only EF Core queries.
- Use appropriate indexes, foreign keys, constraints and data types.
- Use transactions for atomic operations and parameterized queries. Handle concurrency conflicts and maintain data integrity.
- Use proper migrations. Avoid unnecessary schema changes.
- Use decimal types for financial calculations. Store timestamps consistently in UTC.

## 14. API development

- Follow REST standards with appropriate HTTP methods, status codes and consistent naming.
- Keep request and response structures consistent. Use DTOs and validate request payloads.
- Implement pagination, filtering and sorting where required, and idempotency for critical operations.
- Maintain backward compatibility and API documentation.
- Handle external API timeouts and rate limits.
- Enforce server-side authorization. Avoid exposing sensitive information.
- Avoid unnecessary endpoints and requests.

## 15. Frontend development

- Build focused, reusable components. Separate UI from business logic. Use custom hooks where appropriate.
- Avoid unnecessary global state, `useEffect` calls, re-renders, prop drilling and redundant state.
- Avoid duplicate API requests and direct state mutation. Prevent duplicate submissions.
- Use stable keys for dynamic lists.
- Follow responsive design, accessibility standards and localization practices.
- Reuse existing UI components and the design system.
- Handle loading, error, empty and success states.
- Never rely solely on frontend authorization.

## 16. Performance and optimization

- Consider time and space complexity. Use appropriate algorithms and data structures.
- Avoid unnecessary nested loops, repeated calculations and object allocations. Do not block asynchronous operations.
- Use parallel processing where safe, with bounded concurrency.
- Use caching where justified, with proper invalidation. Use lazy loading where appropriate.
- Minimize network requests and database round trips. Batch suitable bulk operations. Optimize external API usage.
- Measure before introducing complex optimizations. Never compromise correctness for performance.

## 17. Security practices

- Follow OWASP guidelines. Validate and sanitize untrusted input as appropriate.
- Prevent SQL injection, XSS, CSRF where applicable, IDOR and mass assignment.
- Enforce authentication, authorization, role-based access and tenant or organization isolation.
- Follow the principle of least privilege.
- Protect sensitive information and encrypt it where required. Never log passwords, tokens or secrets.
- Use secure password hashing, HTTPS and rate limiting where necessary.
- Validate file uploads. Scan dependencies for vulnerabilities.
- Never bypass security checks to make functionality work.

## 18. Logging and observability

- Use structured logging through the existing framework, with appropriate levels and correlation IDs.
- Log meaningful business and technical events with sufficient context for troubleshooting.
- Avoid excessive or duplicate logs, logging inside loops and logging entire request or response payloads.
- Never log sensitive information.
- Separate application logs, activity logs and audit logs.
- Log exceptions once at the appropriate boundary.

| Logging level | Purpose |
| --- | --- |
| Trace | Detailed execution diagnostics |
| Debug | Developer troubleshooting |
| Information | Significant successful operations |
| Warning | Unexpected but recoverable situations |
| Error | Operation failures |
| Critical | Severe system failures |

## 19. Testing practices

- Follow FIRST (fast, independent, repeatable, self-validating, timely) and AAA (arrange, act, assert).
- Write unit tests, integration tests and end-to-end tests for critical flows.
- Cover positive and negative scenarios, edge cases, boundary conditions and invalid inputs.
- Test authentication, authorization, tenant isolation, concurrency, idempotency and external service failures.
- Mock external dependencies appropriately. Avoid testing unnecessary implementation details.
- Maintain meaningful test coverage.
- Never disable failing tests to make builds pass. Never modify valid tests to accommodate incorrect implementation.

## 20. Reliability and concurrency

- Maintain transactional consistency and consistency across related operations.
- Handle race conditions and concurrent updates. Implement idempotency and prevent duplicate operations.
- Define valid state transitions and prevent invalid ones.
- Implement appropriate timeouts. Use bounded retries with exponential backoff where appropriate, never infinite retries.
- Handle partial failures explicitly. Background jobs must support safe repeated execution.
- Never report success before an operation has actually succeeded.

## 21. Git and version control

- Follow the existing [branching strategy](git-workflow.md) and start from the required, updated base branch.
- Make focused changes with meaningful commit messages. Avoid unrelated changes. Review the complete diff.
- Never commit secrets or unnecessary generated files. Follow `.gitignore`.
- Never overwrite another developer's changes or discard existing uncommitted changes.
- Never force-push, merge or deploy without authorization.

## 22. Documentation

- Maintain relevant README files and keep documentation synchronized with the implementation.
- Document architecture decisions, complex business rules, API contracts, configuration requirements, assumptions, limitations and approved exceptions.
- Document non-obvious implementation decisions. Avoid outdated comments.

## 23. Mandatory AI agent behaviour

Before the change:

- Understand the requirement, the existing codebase and the complete business flow.
- Identify affected modules and dependencies. Search for existing reusable implementations.
- Identify the root cause rather than fixing symptoms. Consider all relevant use cases and edge cases.
- Prepare an implementation plan for significant changes.
- Ask for clarification when business requirements are ambiguous. Do not assume undocumented business rules.
- Do not make significant architectural decisions without approval.

During the change:

- Do not introduce unnecessary packages or dependencies.
- Do not change unrelated functionality, break existing functionality, or remove existing validations or security checks.
- Do not leave incomplete or placeholder implementations, or temporary fixes instead of permanent solutions.
- Do not overengineer the implementation.

After the change:

- Perform a self-review. Build affected projects, execute relevant tests, and run linting and static analysis.
- Verify backward compatibility. Review security and performance implications.
- Report actual verification results. Communicate pending work, risks, assumptions and limitations clearly.
- Never claim successful implementation or testing without verification.

## Overall objective

Every AI-generated implementation must be clean, readable, reusable, maintainable, modular, scalable, extensible, secure, reliable, optimized, testable and production-ready, while avoiding unnecessary complexity and technical debt.

Existing project standards and approved business requirements take precedence over generic coding preferences. Apply these principles intelligently rather than mechanically enforcing every rule regardless of context.
