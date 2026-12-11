---
tags: [global, docker]
---

# Docker

Decision rule for when a project needs a `Dockerfile` and when it needs a `docker-compose.yml`. Nothing else — how a project's infrastructure dependencies (database, cache, auth provider, etc.) are run is out of scope here.

## Dockerfile

- Every runnable service the project owns (a backend, a frontend) gets its own `Dockerfile`.

## docker-compose.yml

The root Compose file is the supported local development environment for FixLog. Run `docker compose up --build -d` to start the API and its PostgreSQL database. The API waits for the database health check and applies its embedded DbUp scripts on startup. Keep local database data in the named volume across container restarts. The native Flutter client runs separately.
