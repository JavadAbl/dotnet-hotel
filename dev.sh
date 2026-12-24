#!/usr/bin/env bash

set -Eeuo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$repo_root"

docker compose -f compose.dev.yml up -d

backend_pid=""
frontend_pid=""

stop_apps() {
    for pid in "$backend_pid" "$frontend_pid"; do
        if [[ -n "$pid" ]] && kill -0 "$pid" 2>/dev/null; then
            kill "$pid" 2>/dev/null || true
        fi
    done
}

trap stop_apps EXIT INT TERM

ASPNETCORE_ENVIRONMENT=Development \
ASPNETCORE_URLS=http://localhost:3000 \
dotnet run --project src/Server/DotnetHotel.Api &
backend_pid=$!

(
    cd "$repo_root/src/Web"
    npm run dev
) &
frontend_pid=$!

wait -n "$backend_pid" "$frontend_pid"
