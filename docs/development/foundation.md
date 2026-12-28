# Phase 0 · Local acceptance

Implementation complete through 0.12. User review approved. The demo exercises React, the development proxy and the ASP.NET Core health endpoint. The application has no persistent database or external provider dependency.

| Phase | Review evidence |
| --- | --- |
| 0.1 Engineering | [Standards](standards.md), lint, formatting and test tooling |
| 0.2 Stack | [Local prerequisites](local-setup.md) and technology choices in the README |
| 0.3 Backend | [Project boundaries](../decisions/0001-backend-architecture.md) and xUnit checks |
| 0.4 Frontend | [Frontend architecture](../decisions/0002-frontend-architecture.md) and accepted connection cases |
| 0.5 Repository | [Repository map](../decisions/0003-repository-structure.md) and lockfiles |
| 0.6 Workflow | [Git workflow](git-workflow.md) and descriptive branch names |
| 0.7 Data | [Approved design](../../database/README.md) and separate migration plan |
| 0.8 Configuration | [Local settings](configuration.md), typed validation and isolated test host |
| 0.9 Errors | [Request diagnostics](../../backend/src/DealWise.Api/Errors/RequestDiagnosticsMiddleware.cs) and Problem Details |
| 0.10 Regression | [Test strategy](testing.md), configuration, error contracts and log assertions |
| 0.11 Setup | Locked restore, clean frontend install, non-incremental API build and disposable engine check |
| 0.12 Review | Live connection, refresh, Swagger and manual acceptance below |

## Repeatable checks

Run in PowerShell 7 from the repository root. Stop Vite before a clean install and stop any Debug API before rebuilding. The [verification script](../../scripts/verify-foundation.ps1) exits on failure. Use the first command for a clean checkout, then run the second with the servers active.

```powershell
./scripts/verify-foundation.ps1 -CleanInstall -CheckMySql
# Start the API in Release and Vite in separate terminals before the live check.
# dotnet run --project backend/src/DealWise.Api -c Release --launch-profile http
# cd frontend
# npm.cmd run dev
./scripts/verify-foundation.ps1 -CheckLive
```

The default run uses installed npm dependencies and checks both builds, tests and Git whitespace. CleanInstall replaces node_modules. CheckLive assumes default ports and Development Swagger. CheckMySql requires Windows MySQL 8.0 binaries. The [engine probe](../../scripts/test-mysql.ps1) uses a fresh directory under .local and a random local shared-memory name. It initializes a temporary passwordless instance with networking and MySQL X disabled. Use only on a trusted development machine. It verifies the data directory before SQL, exercises synthetic DDL and rollback, shuts down and removes its temporary files. No personal data, installed service login or application migrations are involved.

## Error contract and test coverage

Use the server-generated X-Correlation-ID response header to match traceId in Problem Details and the structured request log. Log the route template, method, status and duration. Omit request bodies, raw URL values, query strings and exception messages. Keep validation messages safe for display. Test-only routes simulate 400 validation errors, 502 upstream failures, 504 timeouts and generic 500 failures. Client disconnects are handled separately. When adding HTTP clients, distinguish provider timeouts from caller cancellation at the client boundary.

The verification baseline has 4 architecture tests, 18 backend integration cases and 17 frontend cases. Use the [migration checks](../../database/migration-plan.md) when implementing persistence. Provider feasibility, authenticated pages and business workflows belong to later phases.

## Local review

1. Open the [connection page](http://localhost:5173/system). Expect API connected and a healthy JSON response.
2. Select **Check again**. Confirm the last success time refreshes.
3. Open [Swagger](http://localhost:5173/swagger/index.html) and execute GET /api/v1/health. Expect 200 and a correlation header.
4. For manual recovery testing, stop the API, select **Check again**, restart the API and select **Retry connection**. The automated UI suite covers failure and recovery with controlled responses.

The live browser check confirmed the connected state and a refreshed success time. Phase 0 passed user review.
