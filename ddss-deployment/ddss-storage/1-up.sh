#!/bin/sh
# Build and start the DDSS ddss-storage stack (application + PostgreSQL) via Docker Compose.
set -eu
cd "$(dirname "$0")"

# Create working env files from examples if missing. Demo policy (see README):
# committed files carry CHANGE_ME; local stacks get the dev demo password on first run.
for f in vars-postgres.env vars-spring.env; do
    if [ ! -f "$f" ]; then
        awk '{ gsub(/CHANGE_ME/, "dev-demo-2026"); print }' "$f.example" > "$f"
        echo "created $f from $f.example with the dev demo password"
    fi
done

docker compose up --build -d
docker compose ps
echo "ddss-storage listens on http://localhost:8081 — logs: docker compose logs -f app"
