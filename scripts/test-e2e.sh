#!/usr/bin/env bash
# Runs the browser tests against a real API, a throwaway MySQL server and invented sample products.
# Build the backend and run `npm ci` first. Extra arguments go to Playwright.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
for tool in mysqld mysql mysqladmin openssl dotnet npx curl; do
    command -v "$tool" >/dev/null || { echo "Missing executable $tool" >&2; exit 1; }
done
# The API only accepts dealwise_dev on 3306, so an installed MySQL server must not be there.
for used in 3306 5091 5173; do
    if (exec 3<>"/dev/tcp/127.0.0.1/$used") 2>/dev/null; then
        echo "Port $used is in use. Stop that program first. Nothing was changed." >&2; exit 1
    fi
done

port=3306
password="$(openssl rand -hex 32)"
source "$root/scripts/disposable-mysql.sh"
api=''
finish() {
    if [[ -n "$api" ]]; then kill "$api" 2>/dev/null || true; wait "$api" 2>/dev/null || true; fi
    stop_mysql
}
trap finish EXIT

mysql "${client[@]}" <<SQL
CREATE DATABASE dealwise_dev CHARACTER SET utf8mb4;
CREATE USER 'dealwise_app'@'localhost' IDENTIFIED BY '$password';
SQL
cd "$root/backend"
dotnet tool restore >/dev/null
dotnet tool run dotnet-ef migrations script --project src/DealWise.Infrastructure --no-build --output "$work.schema.sql" >/dev/null
mysql "${client[@]}" --default-character-set=utf8mb4 dealwise_dev < "$work.schema.sql" >/dev/null
rm -f "$work.schema.sql"
for file in initial-cards card-benefits sample-offers app-grants; do
    mysql "${client[@]}" --default-character-set=utf8mb4 dealwise_dev < "$root/database/reference/$file.sql" >/dev/null
done

# Real providers stay off even when this computer's User Secrets hold their keys.
export ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5091
export Database__Password="$password" Jwt__SigningKey="$(openssl rand -base64 48 | tr -d '\n')"
export Providers__SerpApi__Enabled=false Providers__Tavily__Enabled=false Providers__Gemini__Enabled=false
export Providers__Keepa__Enabled=false Providers__Sample__Enabled=true PostalCodes__Enabled=false
cd "$root/backend/src/DealWise.Api"
dotnet bin/Debug/net10.0/DealWise.Api.dll > "$root/.local/e2e-api.log" 2>&1 &
api=$!
for _ in $(seq 60); do
    if curl --silent --fail --noproxy '*' http://localhost:5091/api/v1/health >/dev/null; then break; fi
    kill -0 "$api" 2>/dev/null || { cat "$root/.local/e2e-api.log" >&2; exit 1; }
    sleep 0.5
done

cd "$root/frontend"
npx playwright test "$@"
