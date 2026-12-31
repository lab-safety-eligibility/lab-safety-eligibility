# Backup and restore rehearsal

Date: 31 December 2026

## Backup

```bash
docker exec labsafety-db pg_dump -U postgres -d labsafety -Fc -f /tmp/labsafety-backup.dump
```

The rehearsal produced a 16.7 KB custom-format dump.

## Restore check

```bash
docker exec labsafety-db dropdb -U postgres --if-exists labsafety_restore_check
docker exec labsafety-db createdb -U postgres labsafety_restore_check
docker exec labsafety-db pg_restore -U postgres -d labsafety_restore_check /tmp/labsafety-backup.dump
```

Source and restored counts matched:

- 4 persons
- 8 training records
- 1 audit entry

The scratch database was dropped after the check.

## Rollback

1. Point the stack at the previous image tag and recreate the web container:

   ```bash
   cd /root/engineering/docker
   TAG=v1.1 ./compose.sh up -d
   ```

2. If the data also needs rollback, restore the last dump into the live database:

   ```bash
   docker exec labsafety-db pg_restore -U postgres -d labsafety --clean --if-exists /tmp/labsafety-backup.dump
   ```

3. Verify the health endpoint and the main pages:

   ```bash
   curl -fsS https://labeligibility.hakandavdav.dev/health
   ```

The application applies migrations at startup, so a rollback to an older image requires a database that is compatible with that image. Take a fresh dump before any destructive restore.
