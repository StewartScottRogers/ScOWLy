#!/usr/bin/env sh
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
# Starts a throwaway PostgreSQL for the recipes that need one (ADR-0006): sh start_postgresql.sh <new folder> <port>
# It needs initdb, pg_ctl and psql from PostgreSQL 11 or later, and openssl, on PATH. The server listens on this computer
# only, asks for a password, and encrypts with a certificate that it made itself: the recipe's cases need all three.
# Stop it with: pg_ctl -D <new folder>/data stop
set -e
[ $# = 2 ] || { echo "usage: sh start_postgresql.sh <new folder> <port>" >&2; exit 2; }
[ ! -e "$1" ] || { echo "$1 exists already: name a new folder" >&2; exit 2; }
: "${PGPASSWORD:?set PGPASSWORD to the password that the administrator, postgres, gets}"
mkdir -p "$1"
folder=$(cd "$1" && pwd)
printf '%s\n' "$PGPASSWORD" > "$folder/password.txt"
initdb -D "$folder/data" -U postgres --pwfile="$folder/password.txt" -A scram-sha-256 -E UTF8 --no-locale > "$folder/initdb.log"
rm "$folder/password.txt"
# The double slash keeps Git Bash on Windows from taking the name for a path.
case "$(uname -s)" in MINGW*|MSYS*) name=//CN=localhost ;; *) name=/CN=localhost ;; esac
(cd "$folder/data" && openssl req -x509 -newkey rsa:2048 -nodes -days 30 -subj "$name" -keyout server.key -out server.crt 2> /dev/null && chmod 600 server.key)
{
  echo "port = $2"
  echo "listen_addresses = 'localhost'"
  echo "unix_socket_directories = ''"
  echo "ssl = on"
} >> "$folder/data/postgresql.conf"
# No pipe or terminal stays open in the server, or a step of a workflow would wait for it.
pg_ctl -D "$folder/data" -l "$folder/server.log" -w start < /dev/null > "$folder/start.log" 2>&1 || { cat "$folder/start.log" "$folder/server.log" >&2; exit 1; }
psql -At "postgresql://postgres@127.0.0.1:$2/postgres" -c "SELECT version()"
