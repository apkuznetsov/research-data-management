# Research Data Management

🌐 [English](README.md) | **Русский**

[![CI](https://github.com/apkuznetsov/research-data-management/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/apkuznetsov/research-data-management/actions/workflows/ci.yml)
![license](https://img.shields.io/badge/license-Apache--2.0-blue)
![Java](https://img.shields.io/badge/Java-17-orange)
![.NET](https://img.shields.io/badge/dotnet-10-512BD4)
![Spring Boot](https://img.shields.io/badge/Spring%20Boot-2.7.18-6DB33F)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14.2-336791)
![Protobuf](https://img.shields.io/badge/Protocol%20Buffers-3.25.5-E06C00)
![Docker](https://img.shields.io/badge/Docker-compose-2496ED)

В репозитории — **два независимых дипломных проекта**: их объединяет
предметная область (управление исследовательскими данными), но не код и
не базы данных:

| Проект | Что это | Код |
|---|---|---|
| **DDSS** («распределённая система хранения данных», магистерская диссертация) | три Spring Boot-сервиса — Каталог, Хранилище, Устройство: регистрация, поиск и хранение protobuf-данных датчиков в распределённых хранилищах | `ddss-common`, `ddss-catalog`, `ddss-storage`, `ddss-device`, `ddss-deployment` |
| **RDMS / «СУДИП»** (бакалаврская работа) | веб-приложение ASP.NET Core (.NET 10 + Identity) для исследовательских проектов: эксперименты, датчики, сеансы измерений и обработки | `rdms-web-ui` |

Стек зафиксирован решением о консервативных обновлениях (Spring Boot 2.7.18,
.NET 10, libman как инструмент ассетов); переход дальше этих версий — отдельное решение.

## Зачем

Измерительные приборы генерируют потоки разнородных показаний датчиков.
**DDSS** отвечает на вопрос *«где и как хранить эти байты?»* — каталог схем
данных (protobuf), распределённые хранилища с проверкой свободного места и
симулятор устройства. **RDMS** отвечает на вопрос *«как управлять исследовательской
работой, связанной с этими данными?»* — пользователи, эксперименты, датчики,
сеансы измерений и метаданные обработанных данных в одном веб-интерфейсе.
Проекты написаны для двух разных защит и лежат в одном репозитории из-за общей темы;
относитесь к ним как к отдельным продуктам.

Материалы диплома: `about-rdms/thesis-bachelor.pdf`; диаграммы — в
`rdms-web-ui/docs/`.

## Быстрый старт

Требования: JDK 17 + Maven ≥ 3.9, .NET SDK 10, Docker и curl.

```bash
# DDSS — сборка (агрегатор в корне: common + catalog + storage + device)
mvn -B package
mvn -B -pl ddss-catalog,ddss-storage -am test      # интеграционные тесты (Testcontainers)

# DDSS — запуск Каталога (http://localhost:8080) и Хранилища (http://localhost:8081)
cd ddss-deployment/ddss-catalog && ./1-up.sh && cd ../ddss-storage && ./1-up.sh && cd ../..
# при первом запуске vars-*.env создаются из *.example с демо-паролем `dev-demo-2026`

# RDMS — запуск (http://localhost:5000, ожидает PostgreSQL webappdb на 5432)
cp rdms-web-ui/WebApp/appsettings.Development.json.example \
   rdms-web-ui/WebApp/appsettings.Development.json   # укажите свои учётные данные БД
cd rdms-web-ui
dotnet tool install -g Microsoft.Web.LibraryManager.Cli && dotnet tool install -g dotnet-ef --version "10.0.*"
libman restore
export RDMS_SEED_PASSWORD=<пароль-демо-администратора>
cd WebApp && ASPNETCORE_URLS=http://localhost:5000 dotnet run   # миграции + сид при старте
```

Windows: `1-up-with-docker.bat` / `2-down-with-docker.bat` (Docker) и
`1-up-with-java.bat` (готовые jar из `target/`). Остановка и удаление томов
DDSS — `./2-down.sh` в каталоге каждого стека.

## Пример запуска (проверено на чистом клоне)

Сквозной DDSS-цикл: регистрируем устройство в обоих сервисах, регистрируем
хранилище в каталоге под адресом `host.docker.internal` (сам каталог работает в
контейнере), затем загружаем данные и получаем их обратно (`\u0014` = 20 °C):

```bash
P=dev-demo-2026
curl -s -o /dev/null -w '%{http_code}\n' -X POST localhost:8080/cat/register \
  -H 'Content-Type: application/json' -d "{\"username\":\"sensor1\",\"password\":\"$P\",\"about\":\"test device\",\"ipAddress\":\"127.0.0.1\",\"port\":2048,\"storage\":false}"        # → 201
curl -s -o /dev/null -w '%{http_code}\n' -X POST localhost:8081/storage/register \
  -H 'Content-Type: application/json' -d "{\"username\":\"sensor1\",\"password\":\"$P\",\"about\":\"test device\",\"ipAddress\":\"127.0.0.1\",\"port\":2048,\"storage\":false}"        # → 201
curl -s -u admin:$P -X POST localhost:8080/cat/register \
  -H 'Content-Type: application/json' -d "{\"username\":\"storage-host\",\"password\":\"$P\",\"about\":\"host storage\",\"ipAddress\":\"host.docker.internal\",\"port\":8081,\"storage\":true}"
curl -s -u sensor1:$P -X POST localhost:8080/cat/record/create \
  -H 'Content-Type: application/json' -d '{"about":"test record","protoScheme":"message SensorData { int32 data = 1; }"}'   # → {"id":1,…} (id=1 на свежих томах)
curl -s -u sensor1:$P localhost:8080/cat/storage/available/1     # → {"id":…,"ipAddress":"host.docker.internal","port":8081}
curl -s -u sensor1:$P -X POST localhost:8081/storage/upload/1 \
  -H 'Content-Type: application/json' -d '{"bytes":"\u0014"}'    # → 201
curl -s -u sensor1:$P localhost:8081/storage/download/all/1      # → [{"bytes":"\u0014"}]
```

Сквозной RDMS-цикл: весь сайт — под аутентификацией (cookie Identity):

```bash
BASE=http://127.0.0.1:5000; CJ=/tmp/rdms-cj; rm -f $CJ
curl -s -o /dev/null -w 'anonymous: %{http_code} -> %{redirect_url}\n' $BASE/Experiments   # → 302 на /Account/Login
T=$(curl -s -c $CJ $BASE/Account/Login | grep -o 'name="__RequestVerificationToken"[^>]*value="[^"]*"' | sed 's/.*value="//;s/"$//')
curl -s -b $CJ -c $CJ -o /dev/null -w 'login: %{http_code}\n' -X POST $BASE/Account/Login \
  --data-urlencode 'Email=admin@example.com' --data-urlencode "Password=$RDMS_SEED_PASSWORD" \
  --data-urlencode "__RequestVerificationToken=$T"                                          # → 302
curl -s -b $CJ -o /dev/null -w 'experiments: %{http_code}\n' $BASE/Experiments              # → 200
```

Эндпоинты измерения/скачивания запускают внешние исполняемые файлы
`SensorListener` / `SensorOutputParser`, которые в репозитории **отсутствуют**;
интеграция выключена по умолчанию (`SensorsIntegration:Enabled=false` →
HTTP 503 с текстом, отсылающим к этому README).

## Структура проекта

```
.
├── ddss-common/       общие wire-DTO + генерация protobuf (ddss.common.proto)
├── ddss-catalog/      Spring Boot-сервис: пользователи, схемы, каталог хранилищ
├── ddss-storage/      Spring Boot-сервис: депозиты (protobuf-байты)
├── ddss-device/       консольный симулятор (интерактивное меню, работающее с обоими сервисами)
├── ddss-deployment/   Dockerfile каждого сервиса (multi-stage) + compose + скрипты up/down
├── rdms-web-ui/       веб-приложение RDMS (WebApp/ MVC + WebAppDb/ EF Core + docs/)
├── about-rdms/        PDF бакалаврской работы и материалы к ней
└── pom.xml            POM-агрегатор (требует Maven ≥ 3.9, JDK ≥ 17)
```

```mermaid
flowchart LR
  subgraph DDSS
    D[ddss-device<br/>консольный симулятор]
    C[ddss-catalog :8080] --> CDB[(ddss_catalog<br/>PostgreSQL)]
    S[ddss-storage :8081] --> SDB[(ddss_storage<br/>PostgreSQL)]
    D -->|регистрация / записи / поиск хранилища| C
    C -->|проверка свободного места, admin| S
    D -->|загрузка / выгрузка protobuf-байтов| S
  end
  subgraph RDMS
    W[rdms-web-ui :5000<br/>ASP.NET Core + Identity] --> WDB[(webappdb<br/>PostgreSQL)]
    W -.->|SensorsIntegration, по умолчанию выключено| X[SensorListener /<br/>SensorOutputParser<br/>внешние, вне репозитория]
  end
```

```mermaid
sequenceDiagram
  participant Dev as Устройство (ddss-device / curl)
  participant Cat as Каталог :8080
  participant Sto as Хранилище :8081
  Dev->>Cat: POST /cat/register
  Dev->>Sto: POST /storage/register   (в каждом сервисе своя аутентификация)
  Dev->>Cat: POST /cat/record/create  (protobuf-схема)
  Dev->>Cat: GET /cat/storage/available/{id}
  Cat->>Sto: GET /storage/admin/available-megabytes (basic admin)
  Cat-->>Dev: host:port хранилища со свободным местом
  Dev->>Sto: POST /storage/upload/{id}  {"bytes":"<protobuf>"}
  Dev->>Sto: GET /storage/download/all/{id}
```

Домен RDMS (по моделям `WebAppDb`; пользователи — через Identity):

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

### Маршруты → требуемый доступ

| Сервис | Маршрут | Доступ (по коду) |
|---|---|---|
| Каталог | `POST /cat/register` | публичный |
| Каталог | `GET/POST /cat/record/*`, `DELETE /cat/record/{id}` | HTTP Basic; свои записи пользователя (удаление проверяет владельца) |
| Каталог | `GET /cat/storage/available/{id}`, `/cat/storage/record/{id}` | HTTP Basic |
| Хранилище | `POST /storage/register` | публичный |
| Хранилище | `GET /storage/admin/available-megabytes` | путь публичный; обработчик требует учётные данные администратора |
| Хранилище | `POST /storage/upload/{id}`, `GET /storage/download/**` | HTTP Basic |
| RDMS | `/Account/Login`, `/Account/Register` (GET/POST), `/Home/Error` | анонимно |
| RDMS | `/Account/Logout` (только POST) | cookie-аутентификация |
| RDMS | `/Experiments/*`, `/Tests/*`, `/Sensors/*`, `/Processings/*` | аутентификация; страницы экспериментов/измерений дополнительно требуют связь «пользователь ↔ эксперимент» (иначе 404) |

В конфигурационных файлах в git — только плейсхолдеры `CHANGE_ME` и
демонстрационные значения (`dev-demo-2026` подставляет `1-up.sh`); пароли
RDMS хранятся только в виде хешей ASP.NET Core Identity (PBKDF2).

CI: [`.github/workflows/ci.yml`](.github/workflows/ci.yml)
Лицензия: [Apache-2.0](LICENSE).
