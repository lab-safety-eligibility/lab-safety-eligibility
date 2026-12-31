# Deployment and recovery evidence

## Final release

- Release tag: `v1.6`
- Source revision: `63ebaf9df804aad07899ec13b50dddb0f94d827b`
- Image: `ghcr.io/lab-safety-eligibility/lab-safety-eligibility:v1.6`
- Image digest: `sha256:e1e67f9c66cda8df151a23b62e90ae165e1342ce81d616ce5ea902182655afbc`
- Release: https://github.com/lab-safety-eligibility/lab-safety-eligibility/releases/tag/v1.6
- Public host: https://labeligibility.hakandavdav.dev/
- Health: https://labeligibility.hakandavdav.dev/health

## Runtime checks

The deployment stack runs `web`, `db`, and `cloudflared`. The web container reports healthy and the image is `v1.6`.

- `/`, `/Eligibility`, `/TrainingRecords`, `/Audit`, `/Account/Login`, `/swagger/index.html`, and `/health` return 200.
- Signed-in profile, exceptions, reports, notifications, management, import, and audit export return 200.
- Unauthenticated `/Audit/Export` returns 302.
- The eligibility form and API return real results.
- The v1.6 load check measured p95 91.8 ms for 200 requests at 50 concurrent.

## Independent setup attempt

A fresh clone of `main` was created outside the working tree and built with:

```bash
dotnet restore LabSafety.sln
dotnet build LabSafety.sln -c Release --no-restore
dotnet test LabSafety.sln -c Release --no-build
```

Result: restore, build, and all 44 tests passed. The setup guide is `docs/setup.md`.

## Rollback rehearsal

The stack was moved from `TAG=v1.6` to `TAG=v1.5`, recreated, and checked at `/health` (200). It was then moved back to `TAG=v1.6`, recreated, and checked again (200). The current image is `v1.6`.

## Data compatibility

The v1.3 migration added `NotificationReads`. The v1.5 and v1.6 images use the same schema. A rollback to v1.5 is compatible; a rollback before v1.3 would need a database restore from a matching dump. The backup/restore rehearsal matched 4 persons, 8 records, 1 exception, and 0 notification reads.

## Commands

```bash
cd /root/engineering/docker
TAG=v1.6 ./compose.sh up -d
curl -fsS https://labeligibility.hakandavdav.dev/health
```
