#!/usr/bin/env bash
# Linux and macOS counterpart of `test-mysql.ps1 -Accounts`.
# Starts a throwaway MySQL 8.0 server on a random loopback port. Never connects to an installed service.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
for tool in mysqld mysql mysqladmin openssl dotnet; do
    command -v "$tool" >/dev/null || { echo "Missing executable $tool" >&2; exit 1; }
done

name="dwcheck_$(openssl rand -hex 16)"
work="$root/.local/$name"
socket="$work.sock"
log="$work.log"
init="$work.init.sql"
port="$(shuf -i 20000-32000 -n 1)"
admin="$(openssl rand -hex 32)"
password="$(openssl rand -hex 32)"
server=''
mkdir -p "$root/.local"
mkdir "$work"
client=(--no-defaults --protocol=SOCKET "--socket=$socket" --user=root --connect-timeout=2)
export MYSQL_PWD="$admin"

cleanup() {
    if [[ -n "$server" ]] && kill -0 "$server" 2>/dev/null; then
        mysqladmin "${client[@]}" shutdown >/dev/null 2>&1 || kill "$server"
        wait "$server" 2>/dev/null || true
    fi
    [[ "$name" =~ ^dwcheck_[a-f0-9]{32}$ ]] && rm -rf -- "$work" "$socket" "$socket.lock" "$log" "$init"
}
trap cleanup EXIT

options=(--no-defaults "--datadir=$work" "--log-error=$log")
if [[ "$(id -u)" == 0 ]]; then options+=(--user=root); fi
mysqld "${options[@]}" --initialize-insecure || { cat "$log" >&2; exit 1; }
# The init file sets the administrator password before the server accepts connections.
(umask 077 && echo "ALTER USER 'root'@'localhost' IDENTIFIED BY '$admin';" > "$init")
mysqld "${options[@]}" --bind-address=127.0.0.1 "--port=$port" --mysqlx=OFF "--socket=$socket" \
    "--init-file=$init" "--pid-file=$work/server.pid" &
server=$!

for _ in $(seq 60); do
    if mysqladmin "${client[@]}" ping >/dev/null 2>&1; then break; fi
    kill -0 "$server" 2>/dev/null || { cat "$log" >&2; exit 1; }
    sleep 0.5
done
actual="$(mysql "${client[@]}" --raw -N -B -e 'SELECT @@datadir')"
[[ "${actual%/}" == "$work" ]] || { echo 'Unexpected MySQL data directory. No DDL executed.' >&2; exit 1; }

mysql "${client[@]}" <<SQL
CREATE DATABASE $name CHARACTER SET utf8mb4;
CREATE USER 'dw_migration_test'@'localhost' IDENTIFIED BY '$password';
GRANT ALL ON $name.* TO 'dw_migration_test'@'localhost';
SQL

DEALWISE_TEST_INSTANCE="$name" DEALWISE_TEST_PASSWORD="$password" DEALWISE_TEST_PORT="$port" \
    dotnet test "$root/backend/tests/DealWise.IntegrationTests" --no-restore \
    --filter "${1:-FullyQualifiedName~AccountMigrationTests}"
