#!/bin/sh
# Runs backup-db.sh every BACKUP_INTERVAL_SECONDS, timed from the start of each run so it does not drift.
set -u

INTERVAL=${BACKUP_INTERVAL_SECONDS:-3600}

while true; do
  start_ts=$(date +%s)
  /bin/sh /scripts/backup-db.sh || echo "Backup run failed; trying again next interval" >&2

  sleep_time=$((start_ts + INTERVAL - $(date +%s)))
  if [ "$sleep_time" -gt 0 ]; then
    echo "Sleeping ${sleep_time}s until next scheduled backup"
    sleep "$sleep_time"
  fi
done
