# Infrastructure & Quality (Phase 9)

## Observability

- **Serilog** — console, rolling file (`logs/{service}-.log`), **Seq** (`http://localhost:5341`).
- **Health** — `/health/live` (process), `/health/ready` (SQL/Redis/RabbitMQ when configured), legacy `/health`.
- **Tracing** — OpenTelemetry OTLP → **Jaeger** (`http://localhost:16686`, gRPC `4317`).
- **Metrics** — OTLP + optional Prometheus scrape (`Observability:EnablePrometheusMetrics`); Grafana on port `3000` in compose.

Shared extension: `Bus.BuildingBlocks.Observability` — `AddBusObservability` / `UseBusObservability` on each API host.

## Containerization

- `docker/Dockerfile.dotnet-api` — multi-stage build (SDK publish → aspnet runtime).
- `docker-compose.yml` — SQL Server, RabbitMQ, Redis, Seq, Jaeger, Prometheus, Grafana, all core APIs, AdminWeb (Nginx).
- `docker-compose.override.yml` — dev environment flags.

## Security (Phase 9.4)

- **Refresh tokens** — IdentityService: `POST /api/identity/refresh`, `POST /api/identity/logout`; rotation + SHA-256 storage in `RefreshTokens`.
- **Audit log** — BookingService `AuditLogs` table; confirm/cancel write via `IAuditLogger`.
- **Row-level security** — EF global query filters on `Bookings` / `VehicleRequests` by `UserId`; admins bypass; admin list uses `IgnoreQueryFilters()`.

## Tests

| Project | Scope |
|---------|--------|
| `BookingService.Tests` | `CreateBookingCommandHandler` |
| `VehicleService.Application.Tests` | `CreateSupplierCommand` |
| `IdentityService.Application.Tests` | `LoginUserCommandHandler` |
| `IdentityService.API.IntegrationTests` | `/health`, `/health/live` |
| `Bus.BuildingBlocks.EventBus.Tests` | `RouteCreatedIntegrationEvent` JSON contract |

Not in scope for this phase: Playwright E2E, Vitest FE suite, full MassTransit test harness (roadmap-friendly follow-up).

## Run locally

```bash
docker compose up -d sqlserver rabbitmq redis seq jaeger
dotnet build BusSystem.slnx
dotnet test
```
