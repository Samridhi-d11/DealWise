# Local setup

Use two terminals opened at the repository root. The first restore and installation require package registry access.

| Tool | Supported version | Verify |
| --- | --- | --- |
| .NET SDK | Stable 10.0.301 or later 10.0 SDK selected by [global.json](../../global.json) | `dotnet --version` |
| Node.js | 24.12.0 through 24.x, baseline in [.nvmrc](../../.nvmrc) | `node --version` |
| npm | 11.x | `npm --version` |

The frontend declares these ranges in [package.json](../../frontend/package.json). npm may only warn on a mismatch. Check versions before installation. If your Node version manager supports .nvmrc, select the version from the repository root.

The automated checks need no database or API credentials. Running the app and signing in needs a local MySQL 8.0 server and two private settings, described below. See [local configuration and secrets](configuration.md) for environment overrides, test isolation and handling sensitive settings.

## Before the first run

Do these once on each computer.

1. Create the `dealwise_dev` database and apply the migrations with an administrator account, then run `./scripts/setup-local-database.ps1`. It creates the application account and saves its password in User Secrets. See [local MySQL](configuration.md#local-mysql-dw-018).
2. Save a `Jwt:SigningKey` in User Secrets as shown under [local login](configuration.md#local-login-and-logout-dw-019). The API will not start with a database password and no signing key.
3. Load the reference data listed under [updating an existing local database](release-readiness.md#updating-an-existing-local-database).
4. Optional: add search keys with `./scripts/set-provider-key.ps1`, and set `PostalCodes:Enabled` to `true` in User Secrets for PIN suggestions.

## Everyday start

Once set up, two commands start the app. Keep both terminals open and go to [DealWise](http://localhost:5173/).

```sh
cd backend/src/DealWise.Api
dotnet run
```

```sh
cd frontend
npm run dev
```

Run one copy at a time. A second API cannot use port 5091, and Vite refuses to start while another copy of this project is running.

## Terminal 1 · Backend

Use the .NET 10 SDK. From the repository root run the following commands.

```sh
dotnet restore backend/DealWise.slnx --locked-mode
dotnet build backend/DealWise.slnx --no-restore
dotnet test backend/DealWise.slnx --no-build
dotnet run --project backend/src/DealWise.Api --launch-profile http --no-build
```

Open [Swagger UI](http://localhost:5091/swagger/index.html) and execute [GET /api/v1/health](http://localhost:5091/api/v1/health). Expect HTTP 200 and `{"status":"ok"}`. This checks API liveness only. Leave the server running while you start the frontend. In Visual Studio, open `backend/DealWise.slnx` and select DealWise.Api as the startup project. See the [architecture decision](../decisions/0001-backend-architecture.md) for project boundaries and pending work.

## Terminal 2 · Frontend

Use Node.js 24 and npm 11. From the repository root run the following commands.

```sh
cd frontend
npm ci
npm run check
npm run build
npm run dev
```

Keep the backend running in a separate terminal. [DealWise](http://localhost:5173/) opens the login page. To check the connection, open [the system page](http://localhost:5173/system) and select **Check again**. The page shows the API response, round-trip time and most recent success. **Swagger UI** opens the interactive API documentation. If the API is offline, start it and select **Retry connection**.

The development proxy targets `http://localhost:5091`. To change the port, copy `frontend/.env.example` to `frontend/.env.local`, update `DEALWISE_API_ORIGIN` and restart Vite. Keep provider credentials on the backend. In PowerShell, use `npm.cmd` if script execution is restricted.

## Troubleshooting and shutdown

- If the SDK cannot resolve, check `dotnet --list-sdks` against the version policy above.
- If a build reports a locked executable, stop the running API before rebuilding. Stop Vite before repeating `npm ci`, which replaces installed packages.
- Vite requires port 5173. If it is occupied, check for an existing DealWise session. Restart Vite after changing the proxy configuration or switching branches if the proxy returns HTML or 404. If the connection fails, check the health URL directly and compare the API listening address with the proxy target.
- To test recovery on the system page, stop the API with Ctrl+C, select **Check again**, restart the API and select **Retry connection**. Expect **Connected**.
- Stop both servers with Ctrl+C in their respective terminals when finished.
