#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."
unset COMPOSE_ENV_FILES 2>/dev/null || true
exec docker compose "$@"
