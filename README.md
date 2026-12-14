# Industrial.Monitoring

A real-time web dashboard for monitoring industrial machines. Simulated machines publish RPM, temperature and pressure readings over MQTT; an ASP.NET Core backend stores them, raises alarms when thresholds are exceeded, and pushes live updates to an Angular dashboard through SignalR.

The data is simulated, but the architecture mirrors how a real machine park would be connected: devices talk MQTT to a broker, a backend consumes the stream, and the browser gets live updates without polling.

![Dashboard](docs/dashboard.png)

## Features

- Live machine cards with RPM, temperature and pressure, colored by status (ok, warning, critical)
- Real-time temperature chart per machine (Apache ECharts)
- Alarm table with the latest alarms, loaded from the database on startup and extended live
- Alarm evaluation with warning and critical thresholds, raised only when the level escalates (one fault produces one alarm per sensor, not one per second)
- Measurement history stored in PostgreSQL
- Whole stack runs in Linux containers with a single command

## Tech stack

| Area | Technology |
|---|---|
| Frontend | Angular, Angular Material, Apache ECharts |
| Real-time push | SignalR (WebSockets) |
| Backend | ASP.NET Core (C#, .NET 11), Entity Framework Core |
| Messaging | MQTT (Eclipse Mosquitto, MQTTnet) |
| Database | PostgreSQL |
| Packaging | Docker, Docker Compose, nginx |

## Architecture

```mermaid
flowchart LR
    SIM["MachineSimulator<br/>(hosted service)"] -- "MQTT publish" --> MQ[("Mosquitto<br/>MQTT broker")]
    MQ -- "MQTT subscribe" --> ING["TelemetryIngestService"]
    ING --> ALM["AlarmEvaluator"]
    ING -- "EF Core" --> PG[("PostgreSQL")]
    ING -- "SignalR events" --> HUB["MonitoringHub"]
    HUB --> WEB["Angular dashboard<br/>(served by nginx)"]
    WEB -- "GET /api/alarms" --> API["REST endpoint"]
    API --> PG
```

1. `MachineSimulator` publishes a JSON reading for each machine every second to the topic `machines/{id}/telemetry`.
2. `TelemetryIngestService` subscribes to `machines/+/telemetry`, evaluates alarms, saves the reading (and any new alarms) to PostgreSQL, then pushes it to all connected browsers.
3. The Angular app keeps the latest reading and the last 120 readings per machine in signals, and redraws the cards and the chart whenever new data arrives.
4. On page load the app fetches the latest alarms over REST, then continues with live SignalR events.

In Docker, nginx serves the Angular build and proxies `/api` and `/hubs` (including the WebSocket upgrade) to the API container.

### MQTT message

Topic: `machines/{id}/telemetry`

```json
{
  "machineId": "1",
  "name": "Machine 1",
  "rpm": 1008,
  "temperature": 55.2,
  "pressure": 5.1,
  "timestamp": "2026-11-27T20:58:26Z"
}
```

### Alarm thresholds

| Sensor | Warning | Critical |
|---|---|---|
| Temperature | 85 °C | 95 °C |
| Pressure | 8.0 bar | 9.5 bar |
| RPM | 3300 | 3700 |

The simulator adds noise to the normal values and occasionally injects a 30-second fault (higher temperature and pressure) so that alarms are triggered.

### API

| Interface | Description |
|---|---|
| `GET /api/alarms` | Latest 50 alarms, newest first |
| SignalR hub `/hubs/monitoring` | Server-to-client events: `telemetry` (a reading) and `alarm` (a new alarm) |

## Getting started

### Run everything with Docker

Requirements: Docker with Docker Compose.

```bash
docker compose up --build -d
```

Then open [http://localhost:4200](http://localhost:4200).

| Service | Port on your machine |
|---|---|
| Dashboard (nginx) | 4200 |
| MQTT broker | 1883 |
| PostgreSQL | 5434 (chosen to avoid clashing with a local PostgreSQL on 5432) |

The API container is not published directly; it is reachable through nginx, for example `http://localhost:4200/api/alarms`.

Stop everything with `docker compose down`. Add `-v` to also delete the database volume.

### Run for development

Requirements: .NET 11 SDK, Node.js (LTS), Docker.

1. Start only the infrastructure:

   ```bash
   docker compose up -d postgres mqtt
   ```

2. Start the API (it listens on `http://localhost:5295`):

   ```bash
   dotnet run --project src/Industrial.Monitoring.Api --launch-profile http
   ```

3. Start the Angular dev server. It proxies `/api` and `/hubs` to the API (see `proxy.conf.json`):

   ```bash
   cd src/industrial-monitoring-web
   npm install
   npm start
   ```

4. Open [http://localhost:4200](http://localhost:4200).

> Do not run the API in Docker and locally at the same time. Both instances would publish simulated data and ingest it, which duplicates readings and alarms.

### Configuration

Settings live in `src/Industrial.Monitoring.Api/appsettings.json` and can be overridden with environment variables (a double underscore replaces the colon), as `docker-compose.yml` does.

| Key | Default | Description |
|---|---|---|
| `ConnectionStrings:Postgres` | local PostgreSQL on port 5434 | Database connection string |
| `Mqtt:Host` | `localhost` | MQTT broker host |
| `Mqtt:Port` | `1883` | MQTT broker port |

## Project structure

```
.
├── docker-compose.yml
├── deploy/
│   └── mosquitto.conf                  # MQTT broker configuration
└── src/
    ├── Industrial.Monitoring.Api/      # ASP.NET Core backend
    │   ├── Data/                       # EF Core DbContext
    │   ├── Hubs/                       # SignalR hub
    │   ├── Models/                     # Telemetry message, Reading, Alarm, machine catalog
    │   ├── Services/                   # Simulator, MQTT ingest, alarm evaluation
    │   └── Program.cs
    └── industrial-monitoring-web/      # Angular frontend
        ├── nginx.conf                  # Reverse proxy used in Docker
        └── src/app/
            ├── core/                   # Models and MonitoringService (SignalR + REST)
            └── temperature-chart/      # ECharts component
```

## Known limitations

This is a learning and portfolio project. Things I would change before using it in production:

- The database schema is created with `EnsureCreated`; EF Core migrations should replace it.
- The MQTT broker allows anonymous connections and uses no TLS; it needs authentication, ACLs and encryption.
- The MQTT clients do not reconnect automatically after a broker outage.
- Readings are stored forever; a retention or downsampling policy is needed for long-running systems.
- There are no automated tests yet.

## Roadmap

- Unit tests for the alarm evaluation logic (xUnit)
- EF Core migrations
- MQTT reconnect and graceful degradation
- Operator acknowledgement of alarms
- Charts for pressure and RPM, and a longer history view backed by the database
