# Sourced by the test scripts. Starts a throwaway MySQL 8.0 server on the loopback address.
# Never connects to an installed service. The caller sets `root` and `port` first and gets `client` and `name`.
name="dwcheck_$(openssl rand -hex 16)"
work="$root/.local/$name"
socket="$work.sock"
log="$work.log"
init="$work.init.sql"
admin="$(openssl rand -hex 32)"
server=''
mkdir -p "$root/.local"
mkdir "$work"
client=(--no-defaults --protocol=SOCKET "--socket=$socket" --user=root --connect-timeout=2)
export MYSQL_PWD="$admin"

stop_mysql() {
    if [[ -n "$server" ]] && kill -0 "$server" 2>/dev/null; then
        mysqladmin "${client[@]}" shutdown >/dev/null 2>&1 || kill "$server"
        wait "$server" 2>/dev/null || true
    fi
    [[ "$name" =~ ^dwcheck_[a-f0-9]{32}$ ]] && rm -rf -- "$work" "$socket" "$socket.lock" "$log" "$init"
}
trap stop_mysql EXIT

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
