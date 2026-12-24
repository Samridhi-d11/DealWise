# DW-003 · Backend architecture

Phase 0.3 establishes the local backend structure. The schema, authentication, retailer integrations and production UI are separate tasks.

## Decision

Keep a modular monolith with a single startup project. Four assemblies enforce dependency direction while vertical slices group files by operation. This costs more initial structure than one project but protects pricing rules from HTTP and database dependencies. Separate services avoid a distributed runtime during local development.

| Project | Responsibility | Allowed project references |
| --- | --- | --- |
| DealWise.Domain | Entities, value objects and business policies | None |
| DealWise.Application | Feature workflows, DTOs, validators and interfaces | Domain |
| DealWise.Infrastructure | EF Core, external clients and technical implementations | Application, Domain |
| DealWise.Api | Controllers, HTTP policies, Swagger and composition | Application, Infrastructure |
| DealWise.UnitTests | Project boundaries and future isolated rules | Application, Domain |
| DealWise.IntegrationTests | Test host and infrastructure wiring | API and its dependencies |

## Implementation conventions

- Group use cases under Application/Features/<Module>/<Operation>. Inject concrete feature services directly. Use ExecuteAsync with cancellation, explicit mapping and focused request/response records. Share contracts only when their semantics match. Keep controllers thin. Avoid generic CRUD services, pass-through layers and mediator dependencies.
- Persist domain entities via separate Fluent API configurations in Infrastructure. Prefer focused write repositories and projected read services. Do not expose IQueryable across the boundary. Save through IUnitOfWork once per logical change. Its scoped implementation is the same DealWiseDbContext instance as the repositories use.
- Use long identifiers for ordinary entities, selective auditing and optional activation/deletion policies. Plan BIGINT generation during schema design. The interceptor stamps UTC creation and update times for tracked writes. Actor fields await authenticated identity. Bulk SQL bypasses it. No provider, database, schema or migrations are configured. AddPersistence is opt-in and is exercised only for dependency lifetimes.
- Register dependencies per assembly and split by module as needed. Use scoped services, transient validators and only thread-safe singleton dependencies. Validate scopes and registrations at startup. Invoke validators asynchronously in future use cases. Register typed clients as integrations arrive.
- Use typed successful responses. Handle validation failures centrally with HTTP 400 and field errors. Use safe validation messages without input values. Unexpected errors return generic HTTP 500 Problem Details. Match the trace ID to structured ILogger events. Add specific failure mappings when their business contracts exist.
- Validate typed options on startup. Use local .NET User Secrets for future development credentials. Never include secrets in tracked settings. Swagger UI and its OpenAPI JSON are available only in Development.

## Verification

Use the commands in the root README. The health endpoint proves only process liveness. Integration tests cover the HTTP contract, exception handling, Swagger visibility and DbContext lifetime without database operations. The architecture tests read project references from the source checkout. Schema and auditing tests against disposable MySQL belong to the database task.
