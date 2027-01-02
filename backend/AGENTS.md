# ASP.NET Core and C#

Follow the root agreement, ../docs/decisions/0001-backend-architecture.md and ../database/AGENTS.md for persistence. New features and schema work require separate approval.

- Keep one deployable modular monolith. Organize src by capability and tests by behaviour. Introduce separate assemblies only for approved dependencies. Endpoints handle HTTP, use cases coordinate work, domain types own invariants, and infrastructure implements persistence and external calls.
- Apply OOP through encapsulated state, meaningful value objects and focused abstractions. Prefer composition and dependency injection. Use inheritance for true substitutability and polymorphism for interchangeable behaviour. Avoid static mutable state, speculative factories, trivial interface wrappers and generic EF repositories.
- Enable nullable reference types. Prefer immutable contracts, one primary public type per file, explicit validated request and response DTOs and typed options. Use decimal money with explicit rounding. Inject time for expiry and historical tests.
- Use lowercase plural REST resources, consistent versioning, appropriate status codes, pagination and documented OpenAPI contracts. Authorize by the authenticated user. Never trust client-supplied ownership. Return safe Problem Details through centralized exception handling.
- Use asynchronous I/O and propagate CancellationToken. Avoid blocking waits. Use typed provider clients, bounded timeouts and limited retries for safe transient failures. Validate merchant URLs, hosts and redirects before fetching. Cache only eligible responses with freshness metadata. Isolate partial provider failures.
- Use structured logs for correlation ID, provider, duration, error category and quota where available. Redact sensitive inputs and never return internal stack traces.
- Test domain policies with xUnit, API contracts with integration tests, provider mapping with sanitized fixtures and data behaviour against disposable MySQL. Build and test the affected solution when available. Report analyzer findings and new warnings.
