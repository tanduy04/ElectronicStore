#!/bin/sh
# One backup to /var/opt/mssql/backup/<DBNAME>_<UTC time>.bak. Each run writes a new file, so it never
# overwrites an earlier backup or the file a restore reads (that one lives in /var/opt/mssql/restore).
set -eu

DBNAME=${DBNAME:-ElectronicStore}
OUT_DIR="/var/opt/mssql/backup"

echo "Waiting for SQL Server to accept connections..."
until /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "$SA_PASSWORD" -Q "SELECT 1" >/dev/null 2>&1; do
  sleep 2
done

OUT="${OUT_DIR}/${DBNAME}_$(date -u +"%Y%m%d_%H%M%S").bak"
# Written under another name first: the uploader only picks up finished *.bak files.
TMP_OUT="${OUT}.tmp"

echo "Running BACKUP -> ${OUT}"
if /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "$SA_PASSWORD" -b \
  -Q "BACKUP DATABASE [${DBNAME}] TO DISK = N'${TMP_OUT}' WITH INIT, CHECKSUM"; then
  mv -f "$TMP_OUT" "$OUT"
  echo "Backup done: ${OUT}"
else
  rm -f "$TMP_OUT"
  echo "Backup failed" >&2
  exit 1
fi
