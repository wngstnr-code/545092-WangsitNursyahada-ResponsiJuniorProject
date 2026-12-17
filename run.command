#!/bin/bash
cd "$(dirname "$0")" || exit 1
export PATH="/Applications/Postgres.app/Contents/Versions/latest/bin:$HOME/.homebrew/bin:/opt/homebrew/bin:/usr/local/bin:$HOME/.dotnet:/usr/local/share/dotnet:$PATH"

PSQL=""
for c in "$(command -v psql)" /Library/PostgreSQL/*/bin/psql /opt/homebrew/opt/postgresql@*/bin/psql "$HOME"/.homebrew/opt/postgresql@*/bin/psql; do
  if [ -n "$c" ] && [ -x "$c" ]; then PSQL="$c"; fi
done
{
  echo "=== $(date)"
  echo "psql   : ${PSQL:-TIDAK DITEMUKAN}"
  echo "dotnet : $(command -v dotnet || echo TIDAK DITEMUKAN) $(dotnet --version 2>/dev/null)"
} | tee run.log

if [ -z "$PSQL" ]; then echo "psql tidak ditemukan. Pastikan PostgreSQL terinstall."; read -r -p "Tekan Enter untuk menutup..."; exit 1; fi

read -r -p "Username PostgreSQL [postgres]: " DBUSER
DBUSER=${DBUSER:-postgres}
read -r -s -p "Password PostgreSQL (kosongkan bila tidak ada): " DBPASS
echo
export PGUSER="$DBUSER" PGPASSWORD="$DBPASS"

if ! "$PSQL" -h localhost -d postgres -tAc "SELECT 1" >/dev/null 2>>run.log; then
  echo "Gagal login ke PostgreSQL di localhost (cek server sudah jalan & user/password)." | tee -a run.log
  read -r -p "Tekan Enter untuk menutup..."; exit 1
fi

if ! "$PSQL" -h localhost -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname='responsi_junpro'" | grep -q 1; then
  "$PSQL" -h localhost -d postgres -c "CREATE DATABASE responsi_junpro" 2>&1 | tee -a run.log
fi
"$PSQL" -h localhost -d responsi_junpro -v ON_ERROR_STOP=1 -q -f database.sql 2>&1 | grep -v NOTICE | tee -a run.log
echo "Database siap." | tee -a run.log

export RESPONSI_DB="Host=localhost;Port=5432;Database=responsi_junpro;Username=$DBUSER;Password=$DBPASS"
echo "=== dotnet build" >> run.log
dotnet build 2>&1 | tee -a run.log | tail -5
echo "=== dotnet run" >> run.log
dotnet run --no-build 2>&1 | tee -a run.log
