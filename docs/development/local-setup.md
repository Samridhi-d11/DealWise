# Local setup

Use two terminals opened at the repository root. The first restore and installation require package registry access.

| Tool | Supported version | Verify |
| --- | --- | --- |
| .NET SDK | Stable 10.0.301 or later 10.0 SDK selected by [global.json](../../global.json) | `dotnet --version` |
| Node.js | 24.12.0 through 24.x, baseline in [.nvmrc](../../.nvmrc) | `node --version` |
| npm | 11.x | `npm --version` |

The frontend declares these ranges in [package.json](../../frontend/package.json). npm may only warn on a mismatch. Check versions before installation. If your Node version manager supports .nvmrc, select the version from the repository root.

No database or API credentials are required for the current checks. See [local configuration and secrets](configuration.md) for environment overrides, test isolation and handling sensitive settings.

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

Keep the backend running in a separate terminal. Open [DealWise](http://localhost:5173/) and select **Check again**. The page shows the API response, round-trip time and most recent success. **Swagger UI** opens the interactive API documentation. If the API is offline, start it and select **Retry connection**.

The development proxy targets `http://localhost:5091`. To change the port, copy `frontend/.env.example` to `frontend/.env.local`, update `DEALWISE_API_ORIGIN` and restart Vite. Keep provider credentials on the backend. In PowerShell, use `npm.cmd` if script execution is restricted.

## Troubleshooting and shutdown

- If the SDK cannot resolve, check `dotnet --list-sdks` against the version policy above.
- If a build reports a locked executable, stop the running API before rebuilding. Stop Vite before repeating `npm ci`, which replaces installed packages.
- Vite requires port 5173. If it is occupied, check for an existing DealWise session. Restart Vite after changing the proxy configuration or switching branches if the proxy returns HTML or 404. If the connection fails, check the health URL directly and compare the API listening address with the proxy target.
- To test recovery, stop the API with Ctrl+C, select **Check again**, restart the API and select **Retry connection**. Expect **Connected**.
- Stop both servers with Ctrl+C in their respective terminals when finished.
