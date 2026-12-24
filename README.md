# Research Data Management

🌐 **English** | [Русский](README-ru.md)

[![CI](https://github.com/apkuznetsov/research-data-management/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/apkuznetsov/research-data-management/actions/workflows/ci.yml)
![license](https://img.shields.io/badge/license-Apache--2.0-blue)
![Java](https://img.shields.io/badge/Java-17-orange)
![.NET](https://img.shields.io/badge/dotnet-10-512BD4)
![Spring Boot](https://img.shields.io/badge/Spring%20Boot-2.7.18-6DB33F)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14.2-336791)
![Protobuf](https://img.shields.io/badge/Protocol%20Buffers-3.25.5-E06C00)
![Docker](https://img.shields.io/badge/Docker-compose-2496ED)

This repository hosts **two independent thesis projects** that share a single
domain (research data management) but no shared code or databases:

| Project | What it is | Code |
|---|---|---|
| **DDSS** (“distributed data storage system”, master's thesis) | three Spring Boot services — Catalog, Storage, Device — for registering, locating and storing protobuf-encoded sensor data across distributed storage services | `ddss-common`, `ddss-catalog`, `ddss-storage`, `ddss-device`, `ddss-deployment` |
| **RDMS / “СУДИП”** (bachelor's thesis) | ASP.NET Core (.NET 10 + Identity) web app for research projects: experiments, sensors, measurement runs, and processing sessions | `rdms-web-ui` |

The stack is pinned by a conservative-updates decision (Spring Boot 2.7.18,
.NET 10, libman as the asset tool); moving beyond these pins is a separate decision.

## Why

Research instruments generate streams of heterogeneous sensor readings.
**DDSS** answers *“where and how do I store the bytes?”* — a catalog of data
schemas (protobuf), distributed storage services with free-space checks, and a device
simulator. **RDMS** answers *“how do I manage the research around them?”* —
users, experiments, sensors, measurement sessions, and processed-data
metadata in one web UI. They were written for two thesis defenses and are kept
together for the shared storyline; treat them as separate products.

Thesis materials: `about-rdms/thesis-bachelor.pdf`; design diagrams (in Russian) in
`rdms-web-ui/docs/`.

## Quick start

Prerequisites: JDK 17 + Maven ≥ 3.9, .NET SDK 10, Docker, and curl.

```bash
# DDSS — build (aggregator at repo root: common + catalog + storage + device)
mvn -B package
mvn -B -pl ddss-catalog,ddss-storage -am test      # integration tests (Testcontainers)

# DDSS — run Catalog (http://localhost:8080) and Storage (http://localhost:8081)
cd ddss-deployment/ddss-catalog && ./1-up.sh && cd ../ddss-storage && ./1-up.sh && cd ../..
# first run creates vars-*.env from *.example with the demo password `dev-demo-2026`

# RDMS — run (http://localhost:5000, expects PostgreSQL webappdb on 5432)
cp rdms-web-ui/WebApp/appsettings.Development.json.example \
   rdms-web-ui/WebApp/appsettings.Development.json   # set your DB credentials
cd rdms-web-ui
dotnet tool install -g Microsoft.Web.LibraryManager.Cli && dotnet tool install -g dotnet-ef --version "10.0.*"
libman restore
export RDMS_SEED_PASSWORD=<demo-admin-password>
cd WebApp && ASPNETCORE_URLS=http://localhost:5000 dotnet run   # migrates + seeds on start
```

Windows: `1-up-with-docker.bat` / `2-down-with-docker.bat` (Docker) and
`1-up-with-java.bat` (pre-built jars from `target/`). To stop the stacks and
remove their volumes, run `./2-down.sh` in each stack directory.

## Worked example (verified against a fresh clone)

DDSS end-to-end smoke test — register a device in both services, register a
storage in the catalog (`host.docker.internal`, since the catalog runs in a
container), then upload and retrieve data (`\u0014` = 20 °C):

```bash
P=dev-demo-2026
curl -s -o /dev/null -w '%{http_code}\n' -X POST localhost:8080/cat/register \
  -H 'Content-Type: application/json' -d "{\"username\":\"sensor1\",\"password\":\"$P\",\"about\":\"test device\",\"ipAddress\":\"127.0.0.1\",\"port\":2048,\"storage\":false}"        # → 201
curl -s -o /dev/null -w '%{http_code}\n' -X POST localhost:8081/storage/register \
  -H 'Content-Type: application/json' -d "{\"username\":\"sensor1\",\"password\":\"$P\",\"about\":\"test device\",\"ipAddress\":\"127.0.0.1\",\"port\":2048,\"storage\":false}"        # → 201
curl -s -u admin:$P -X POST localhost:8080/cat/register \
  -H 'Content-Type: application/json' -d "{\"username\":\"storage-host\",\"password\":\"$P\",\"about\":\"host storage\",\"ipAddress\":\"host.docker.internal\",\"port\":8081,\"storage\":true}"
curl -s -u sensor1:$P -X POST localhost:8080/cat/record/create \
  -H 'Content-Type: application/json' -d '{"about":"test record","protoScheme":"message SensorData { int32 data = 1; }"}'   # → {"id":1,…} (id=1 on fresh volumes)
curl -s -u sensor1:$P localhost:8080/cat/storage/available/1     # → {"id":…,"ipAddress":"host.docker.internal","port":8081}
curl -s -u sensor1:$P -X POST localhost:8081/storage/upload/1 \
  -H 'Content-Type: application/json' -d '{"bytes":"\u0014"}'    # → 201
curl -s -u sensor1:$P localhost:8081/storage/download/all/1      # → [{"bytes":"\u0014"}]
```

RDMS smoke test — the entire site sits behind authentication (Identity cookie):

```bash
BASE=http://127.0.0.1:5000; CJ=/tmp/rdms-cj; rm -f $CJ
curl -s -o /dev/null -w 'anonymous: %{http_code} -> %{redirect_url}\n' $BASE/Experiments   # → 302 to /Account/Login
T=$(curl -s -c $CJ $BASE/Account/Login | grep -o 'name="__RequestVerificationToken"[^>]*value="[^"]*"' | sed 's/.*value="//;s/"$//')
curl -s -b $CJ -c $CJ -o /dev/null -w 'login: %{http_code}\n' -X POST $BASE/Account/Login \
  --data-urlencode 'Email=admin@example.com' --data-urlencode "Password=$RDMS_SEED_PASSWORD" \
  --data-urlencode "__RequestVerificationToken=$T"                                          # → 302
curl -s -b $CJ -o /dev/null -w 'experiments: %{http_code}\n' $BASE/Experiments              # → 200
```

Measurement/download endpoints shell out to external `SensorListener` /
`SensorOutputParser` binaries that are **not** in this repository; the
integration is off by default (`SensorsIntegration:Enabled=false` → HTTP 503
with a message pointing to this README).

## Project structure

```
.
├── ddss-common/       shared wire DTOs + protobuf codegen (ddss.common.proto)
├── ddss-catalog/      Spring Boot service: users, schemas, storage directory
├── ddss-storage/      Spring Boot service: deposits (protobuf byte payloads)
├── ddss-device/       console simulator (interactive menu driving both services)
├── ddss-deployment/   per-service Dockerfile (multi-stage) + compose + up/down scripts
├── rdms-web-ui/       RDMS web app (WebApp/ MVC + WebAppDb/ EF Core + docs/)
├── about-rdms/        bachelor's thesis PDF and its materials
└── pom.xml            reactor aggregator (enforces Maven ≥ 3.9, JDK ≥ 17)
```

```mermaid
flowchart LR
  subgraph DDSS
    D[ddss-device<br/>console simulator]
    C[ddss-catalog :8080] --> CDB[(ddss_catalog<br/>PostgreSQL)]
    S[ddss-storage :8081] --> SDB[(ddss_storage<br/>PostgreSQL)]
    D -->|register / records / find storage| C
    C -->|free-space check, admin creds| S
    D -->|upload / download protobuf bytes| S
  end
  subgraph RDMS
    W[rdms-web-ui :5000<br/>ASP.NET Core + Identity] --> WDB[(webappdb<br/>PostgreSQL)]
    W -.->|SensorsIntegration, off by default| X[SensorListener /<br/>SensorOutputParser<br/>external, not in repo]
  end
```

```mermaid
sequenceDiagram
  participant Dev as Device (ddss-device / curl)
  participant Cat as Catalog :8080
  participant Sto as Storage :8081
  Dev->>Cat: POST /cat/register
  Dev->>Sto: POST /storage/register   (separate auth in each service)
  Dev->>Cat: POST /cat/record/create  (protobuf schema)
  Dev->>Cat: GET /cat/storage/available/{id}
  Cat->>Sto: GET /storage/admin/available-megabytes (basic admin)
  Cat-->>Dev: host:port of a storage with free space
  Dev->>Sto: POST /storage/upload/{id}  {"bytes":"<protobuf>"}
  Dev->>Sto: GET /storage/download/all/{id}
```

RDMS domain (from `WebAppDb` models — Identity-managed users):

```mermaid
erDiagram
  USERS ||--o{ USER_EXPERIMENTS : owns
  USER_EXPERIMENTS }o--|| EXPERIMENTS : links
  EXPERIMENTS ||--o{ EXPERIMENT_SENSORS : uses
  EXPERIMENT_SENSORS }o--|| SENSORS : ""
  SENSORS }o--|| DATATYPES : "json schema"
  SENSORS }o--|| COMMUNICATION_PROTOCOLS : ""
  EXPERIMENTS ||--o{ TESTS : "measurement runs"
  TESTS ||--o{ TEST_STORAGE_FILES : ""
  TEST_STORAGE_FILES }o--|| STORAGE_FILES : ""
  PROCESSINGS ||--o{ PROCESSED_DATA : produces
  PROCESSINGS }o--o{ SENSORS : via PROCESSING_SENSORS
  PROCESSINGS }o--o{ TESTS : via PROCESSING_TESTS
```

### Routes → required access

| Service | Route | Access (from code) |
|---|---|---|
| Catalog | `POST /cat/register` | public |
| Catalog | `GET/POST /cat/record/*`, `DELETE /cat/record/{id}` | HTTP Basic; user's own records (deletion checks ownership) |
| Catalog | `GET /cat/storage/available/{id}`, `/cat/storage/record/{id}` | HTTP Basic |
| Storage | `POST /storage/register` | public |
| Storage | `GET /storage/admin/available-megabytes` | route is public; the handler enforces admin credentials |
| Storage | `POST /storage/upload/{id}`, `GET /storage/download/**` | HTTP Basic |
| RDMS | `/Account/Login`, `/Account/Register` (GET/POST), `/Home/Error` | anonymous |
| RDMS | `/Account/Logout` (POST only) | authenticated cookie |
| RDMS | `/Experiments/*`, `/Tests/*`, `/Sensors/*`, `/Processings/*` | authenticated; experiment/test pages additionally require a user↔experiment association (404 otherwise) |

Committed configuration files contain only `CHANGE_ME` placeholders and demo
values (`dev-demo-2026` is filled in by `1-up.sh`); RDMS passwords are stored
only as ASP.NET Core Identity (PBKDF2) hashes.

CI workflow: [`.github/workflows/ci.yml`](.github/workflows/ci.yml)
License: [Apache-2.0](LICENSE).
