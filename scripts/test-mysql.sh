#!/usr/bin/env bash
# Linux and macOS counterpart of `test-mysql.ps1 -Accounts`.
# Starts a throwaway MySQL 8.0 server on a random loopback port. Never connects to an installed service.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
for tool in mysqld mysql mysqladmin openssl dotnet; do
    command -v "$tool" >/dev/null || { echo "Missing executable $tool" >&2; exit 1; }
done

port="$(shuf -i 20000-32000 -n 1)"
password="$(openssl rand -hex 32)"
source "$root/scripts/disposable-mysql.sh"

mysql "${client[@]}" <<SQL
CREATE DATABASE $name CHARACTER SET utf8mb4;
CREATE USER 'dw_migration_test'@'localhost' IDENTIFIED BY '$password';
GRANT ALL ON $name.* TO 'dw_migration_test'@'localhost';
SQL

DEALWISE_TEST_INSTANCE="$name" DEALWISE_TEST_PASSWORD="$password" DEALWISE_TEST_PORT="$port" \
    dotnet test "$root/backend/tests/DealWise.IntegrationTests" --no-restore \
    --filter "${1:-FullyQualifiedName~AccountMigrationTests}"
