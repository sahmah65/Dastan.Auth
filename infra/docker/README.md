# Isolated development dependencies

This Compose project is development-only, not a production deployment. Phase 1 does not need it. Each dependency uses its own image/container; Compose supplies project-scoped network and PostgreSQL named volume. PostgreSQL starts by default; Redis is opt-in with the `cache` profile. RabbitMQ and Keycloak are intentionally deferred. Use a current Docker Engine/Compose with Linux containers; Docker Desktop on Windows is one option.

From the repository root in PowerShell:

```powershell
Copy-Item infra/docker/.env.example infra/docker/.env
notepad infra/docker/.env
```

Fill in independent strong random passwords (for example, 32 random bytes encoded as hex from a password manager). PostgreSQL password is required for Compose; Redis password is required when enabling Redis. Never commit `.env` or share its content. Docker administrator privileges allow inspection of container environment/arguments; this is not a production secret store. Do not print expanded Compose config to shared logs.

```powershell
Set-Location infra/docker
docker compose config --quiet
docker compose up -d --wait
docker compose ps
# Optional cache (when needed):
docker compose --profile cache up -d --wait
```

| Service | Host endpoint | Container endpoint | Data |
|---|---|---|---|
| PostgreSQL 17 | 127.0.0.1:15432 | postgres:5432 | Named volume |
| Redis 8 | 127.0.0.1:16379 | redis:6379 | Ephemeral cache; no persisted data expected |

Ports can be changed in `.env` if occupied. Bind loopback only. Keep Docker Engine current; older versions have had loopback-publishing exposure issues. Host-side application should use the host port; a container on the Compose network should use service name and internal port. Database name `dastan_auth`, bootstrap user `dastan_dev` (development owner, not a production runtime identity). Real runtime/migration roles, TLS, backup, ACLs and secrets will be designed before production. No real customer data. Changing PostgreSQL initialization password in `.env` does not rotate a password in an existing volume; use explicit rotation or intentionally reset disposable data. Redis development password is passed as an argument and visible to privileged inspection; do not use production credentials. Review Redis licensing (and alternatives) before distribution. Image major tags are convenient floating development choices; pin reviewed patch/digest for reproducible CI and release environments.

```powershell
# Stop, preserving the database volume:
docker compose --profile cache down
# DESTRUCTIVE: only for intentionally resetting disposable local data:
# docker compose --profile cache down --volumes
```

For a second independent environment use `docker compose -p dastan-auth-dev2` with different host ports. Project names isolate Compose resources, not occupied host ports. Testcontainers integration tests must not use this long-lived developer database.

References: [Compose networking](https://docs.docker.com/compose/how-tos/networking/), [Compose profiles](https://docs.docker.com/compose/how-tos/profiles/), [PostgreSQL image](https://hub.docker.com/_/postgres), [Redis image](https://hub.docker.com/_/redis).
