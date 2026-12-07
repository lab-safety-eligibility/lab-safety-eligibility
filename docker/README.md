# Docker configuration

## Local development

The root `docker-compose.yml` builds the web application from source and starts PostgreSQL.

```bash
./docker/compose.sh up -d --build
./docker/compose.sh ps
./docker/compose.sh logs -f web
./docker/compose.sh down
```

The wrapper clears any inherited `COMPOSE_ENV_FILES` value and runs `docker compose` from the
repository root.

## Deployment

The VPS deployment stack lives outside this repository in `/root/engineering/docker`. It pulls the
published image from GHCR and adds the Cloudflare Tunnel container.

Configuration files:

- `stack.env` — image tags, ports, and resource limits
- `secrets.env` — database password and Cloudflare tunnel token
- `compose.sh` — wrapper for the deployment stack

`secrets.env` must have mode 600 and must never be committed.
