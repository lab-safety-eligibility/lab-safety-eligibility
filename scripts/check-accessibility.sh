#!/usr/bin/env bash
set -euo pipefail

base="${1:-http://127.0.0.1:8080}"
checks=0

check() {
    local path="$1"
    local marker="$2"

    if curl -fsS "$base$path" | grep -Fq "$marker"; then
        printf 'ok   %s  %s\n' "$path" "$marker"
        checks=$((checks + 1))
    else
        printf 'missing %s  %s\n' "$path" "$marker" >&2
        exit 1
    fi
}

check / '<html lang="en">'
check / 'Skip to content'
check / 'name="viewport"'
check / 'aria-label="Toggle navigation"'
check /TrainingRecords '<label class="form-label" for="personId">'
check /TrainingRecords 'aria-current="page"'
check /Audit '<th scope="col">When</th>'
check / '<th scope="col">When</th>'

printf '%d accessibility markers passed\n' "$checks"
