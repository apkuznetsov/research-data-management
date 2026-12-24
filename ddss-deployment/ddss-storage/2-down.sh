#!/bin/sh
# Stop the stack and remove its volumes (fresh DB on the next up).
set -eu
cd "$(dirname "$0")"
docker compose down -v
