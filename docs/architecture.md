# BusSystem — Tài liệu kiến trúc hệ thống

Tài liệu tổng hợp thiết kế hiện tại của **BusSystem** (đặt xe / quản lý tuyến / thanh toán NCC). Chi tiết chức năng từng service: [`docs/srs/`](srs/). Trạng thái triển khai CRUD/UI: [`checklist.md`](../checklist.md) (thư mục gốc repo).

---

## 1. Mục tiêu & phạm vi

Hệ thống hỗ trợ vận hành xe buýt theo loại tuyến **Daily**, **OT**, **ShuttleBus**: quản lý địa điểm, tuyến, nhà cung cấp (NCC), kỳ thanh toán tháng, lịch chuyến, xác thực người dùng và thông báo email.

| Khía cạnh | Mô tả |
|-----------|--------|
| Kiến trúc | Microservices, **database per service** |
| Backend | .NET 8, Clean Architecture, CQRS (MediatR), DDD nhẹ |
| Tích hợp | HTTP (gateway + API nội bộ), RabbitMQ (MassTransit) |
| Frontend admin | React + TypeScript + Vite + Ant Design (`Bus.AdminWeb`) |
| Cổng API | Ocelot (`Bus.ApiGateway`) |

---

## 2. Sơ đồ tổng thể

```mermaid
flowchart TB
  subgraph clients [Clients]
    AdminWeb[Bus.AdminWeb :5173]
  end

  subgraph gateway [API Gateway]
    GW[Bus.ApiGateway :5000<br/>JWT + Rate limit + CORS]
  end

  subgraph services [Microservices]
    ID[IdentityService :5107]
    RT[RouteService :5101]
    LC[LocationService :5102]
    VH[VehicleService :5103]
    BL[BillingService :5104]
    SC[SchedulingService :5105]
    NT[NotificationService :5106]
  end

  subgraph infra [Infrastructure]
    SQL[(SQL Server / LocalDB)]
    RMQ[RabbitMQ :5672]
    Redis[(Redis :6379)]
  end

  AdminWeb -->|Bearer JWT /gw/*| GW
  GW --> ID
  GW --> RT
  GW --> LC
  GW --> VH
  GW --> BL
  GW --> SC
  GW --> NT

  BL -->|HTTP internal pricing| VH
  RT -->|publish| RMQ
  BL -->|publish| RMQ
  SC -->|publish| RMQ
  RMQ -->|consume| NT
  LC --> Redis
  RT & BL & SC & NT --> SQL
  LC & VH & BL & ID --> SQL
```

---

## 3. Cấu trúc solution

```
BusSystem/
├── docker-compose.yml          # SQL Server, RabbitMQ, Redis (dev)
├── checklist.md                # Trạng thái CRUD / màn hình
├── docs/
│   ├── architecture.md         # Tài liệu này
│   └── srs/                    # SRS từng service
└── src/
    ├── ApiGateway/
    │   └── Bus.ApiGateway/     # Ocelot, JWT validation, rate limiting
    ├── BuildingBlocks/
    │   ├── Bus.BuildingBlocks.AspNetCore   # Middleware, UseBusDefaults
    │   ├── Bus.BuildingBlocks.Common       # BaseEntity, Paging
    │   ├── Bus.BuildingBlocks.Contracts    # Events, enums, DTO nội bộ
    │   └── Bus.BuildingBlocks.EventBus     # MassTransit + RabbitMQ
    ├── Services/
    │   ├── IdentityService/
    │   ├── RouteService/
    │   ├── LocationService/
    │   ├── VehicleService/     # NCC + PricingTier (thay Provider/Pricing tách)
    │   ├── BillingService/     # Kỳ thanh toán (một phần Pricing)
    │   ├── SchedulingService/
    │   └── NotificationService/
    └── WebApps/
        └── Bus.AdminWeb/       # SPA admin, feature folders
```

### 3.1. Layer trong mỗi service

| Project | Trách nhiệm |
|---------|-------------|
| `{Service}.API` | Controllers, DI, middleware, `Program.cs` |
| `{Service}.Application` | Commands, Queries, handlers (MediatR), validators, DTOs |
| `{Service}.Domain` | Entities, enums, value objects, domain events, `IUnitOfWork` |
| `{Service}.Infrastructure` | EF Core DbContext, repositories, consumers, HTTP clients |
| `{Service}.Tests` | (khi có) unit/integration tests |

**Quy ước đặt tên CQRS:** `CreateRouteCommand`, `GetRouteByIdQuery`, `RouteCreatedIntegrationEvent`.

**Nguyên tắc:** Không truy cập DB của service khác; chỉ giao tiếp qua **API công khai**, **API nội bộ** (API key) hoặc **message bus**.

---

## 4. Ranh giới service (hiện tại)

| Service | Port | Database | Trách nhiệm chính |
|---------|------|----------|-------------------|
| **IdentityService** | 5107 | `IdentityDb` | Đăng ký/đăng nhập JWT, roles Admin / User / Driver, quản trị user |
| **RouteService** | 5101 | `RouteDb` | CRUD tuyến (`Name`, `RouteType`, `DistanceKm`) |
| **LocationService** | 5102 | `LocationDb` | Quận/huyện, điểm đón, waypoint; cache Redis danh sách quận |
| **VehicleService** | 5103 | `VehicleDb` | NCC (Supplier), bảng giá (PricingTier); snapshot giá nội bộ |
| **BillingService** | 5104 | `BillingDb` | Kỳ thanh toán, dòng chi phí, workflow Draft→Calculated→Approved→Closed |
| **SchedulingService** | 5105 | `SchedulingDb` | Lịch chuyến (TripSchedule), Hangfire job định kỳ |
| **NotificationService** | 5106 | `NotificationDb` | Email (MailKit), log thông báo, consumer sự kiện |

### 4.1. Service chưa có project (roadmap)

Theo thiết kế mục tiêu (`.cursor/rules/ride-booking-microservices-architecture.mdc`):

| Service kế hoạch | Trạng thái | Ghi chú |
|------------------|------------|---------|
| **BookingService** | Chưa có | Daily / OT / Shuttle, lịch sử đặt |
| **PricingService** | Chưa tách | Logic một phần nằm ở **Billing** + **Vehicle** |
| **Province** (Location) | Chưa model | Có thể bổ sung trên District |

**Ánh xạ tên thiết kế → triển khai:**

| Thiết kế gốc | Triển khai hiện tại |
|--------------|---------------------|
| Provider | VehicleService (Supplier) |
| Pricing (giá xăng, tổng tháng) | BillingService + VehicleService |

---

## 5. API Gateway (Ocelot)

- **URL:** `http://localhost:5000`
- **Cấu hình:** `src/ApiGateway/Bus.ApiGateway/ocelot.json`
- **Upstream (client):** `/gw/{service}/...` → **Downstream:** `/api/{service}/...` trên từng microservice
- **JWT:** Gateway validate Bearer; các route (trừ identity public) yêu cầu `AuthenticationProviderKey: Bearer`
- **Rate limit:** 300 request/phút/IP (global fixed window)
- **CORS:** `http://localhost:5173`, `http://127.0.0.1:5173`
- **Health:** `GET /health` (anonymous)

| Upstream (gateway) | Downstream service | Port |
|------------------|-------------------|------|
| `/gw/identity/{*}` | IdentityService | 5107 |
| `/gw/routes`, `/gw/routes/{*}` | RouteService | 5101 |
| `/gw/locations/{*}` | LocationService | 5102 |
| `/gw/vehicles/{*}` | VehicleService | 5103 |
| `/gw/billing/{*}` | BillingService | 5104 |
| `/gw/scheduling/{*}` | SchedulingService | 5105 |
| `/gw/notifications/{*}` | NotificationService | 5106 |

Identity (`register`, `login`) đi qua gateway **không** bắt buộc JWT trên route template hiện tại; các API còn lại qua `/gw/*` (trừ identity public) cần token.

---

## 6. Giao tiếp giữa các service

### 6.1. Đồng bộ (HTTP)

```mermaid
sequenceDiagram
  participant BL as BillingService
  participant VH as VehicleService

  BL->>VH: GET /internal/suppliers/{id}/pricing-snapshot
  Note over VH: API key (ServiceAuth / InternalKey)
  VH-->>BL: SupplierPricingSnapshotDto
```

- Contract: `Bus.BuildingBlocks.Contracts.Internal.SupplierPricingSnapshotDto`
- Billing cấu hình `VehicleService:BaseUrl`, `VehicleService:InternalKey`

### 6.2. Bất đồng bộ (RabbitMQ + MassTransit)

Đăng ký qua `AddBusMassTransit` (`Bus.BuildingBlocks.EventBus`), endpoint prefix theo từng host consumer.

| Sự kiện | Publisher | Consumer / tác dụng |
|---------|-----------|---------------------|
| `RouteCreatedIntegrationEvent` | RouteService | NotificationService → email xác nhận tuyến |
| `BillingGeneratedIntegrationEvent` | BillingService (sau calculate) | NotificationService → báo cáo chi phí |
| `CostCalculatedIntegrationEvent` | BillingService | (stub / mở rộng) |
| `TripScheduledIntegrationEvent` | SchedulingService (Hangfire 15 phút) | (stub / mở rộng) |
| `NotificationSentIntegrationEvent` | — | Contract dự phòng |

Contract định nghĩa tại: `src/BuildingBlocks/Bus.BuildingBlocks.Contracts/Events/`.

### 6.3. Luồng nghiệp vụ tham chiếu

**Tạo tuyến + thông báo:**

```mermaid
sequenceDiagram
  participant UI as AdminWeb
  participant GW as ApiGateway
  participant RT as RouteService
  participant RMQ as RabbitMQ
  participant NT as NotificationService

  UI->>GW: POST /gw/routes
  GW->>RT: POST /api/routes
  RT->>RT: Persist RouteDb
  RT->>RMQ: RouteCreatedIntegrationEvent
  RMQ->>NT: consume
  NT->>NT: SMTP email + NotificationLog
```

**Tính kỳ thanh toán tháng:**

```mermaid
sequenceDiagram
  participant UI as AdminWeb
  participant BL as BillingService
  participant VH as VehicleService
  participant RMQ as RabbitMQ
  participant NT as NotificationService

  UI->>BL: POST .../periods/{id}/calculate
  BL->>VH: pricing-snapshot (internal)
  BL->>BL: Tổng hợp lines → Calculated
  BL->>RMQ: BillingGeneratedIntegrationEvent
  RMQ->>NT: email báo cáo
```

**Luồng mục tiêu (chưa đủ service):** Đặt xe: User → Booking → Route (validate) → Pricing (quote) → Notification.

---

## 7. Building Blocks dùng chung

| Package | Nội dung |
|---------|----------|
| **Common** | `BaseEntity`, `AuditableEntity`, `PagedResult<T>` |
| **Contracts** | `RouteType`, `VehicleType`, integration events, DTO nội bộ |
| **EventBus** | `AddBusMassTransit` — RabbitMQ host, kebab-case endpoint prefix |
| **AspNetCore** | `UseBusDefaults()`: `CorrelationIdMiddleware`, `ExceptionHandlingMiddleware` (không lộ stack trace production) |

---

## 8. Cơ sở dữ liệu & cache

Mỗi service một connection string riêng (mặc định dev: **LocalDB**).

| Service | Connection name | Database |
|---------|-----------------|----------|
| Identity | `IdentityDb` | IdentityDb |
| Route | `RouteDb` | RouteDb |
| Location | `LocationDb` | LocationDb |
| Vehicle | `VehicleDb` | VehicleDb |
| Billing | `BillingDb` | BillingDb |
| Scheduling | `SchedulingDb` | SchedulingDb (+ DB Hangfire riêng) |
| Notification | — | `NotificationDb` (`EnsureCreated` khi khởi động dev) |

**Redis:** LocationService — cache danh sách quận/huyện ~30s (`localhost:6379`).

**Docker Compose** (`docker-compose.yml`): SQL Server 2022 (`:1433`), RabbitMQ management (`:5672`, `:15672`), Redis (`:6379`). Ứng dụng .NET chạy local; có thể trỏ connection string sang container SQL khi triển khai.

---

## 9. Bảo mật (OWASP API)

| Biện pháp | Triển khai |
|-----------|-----------|
| AuthN | JWT Bearer (Identity phát token; Gateway + services validate) |
| AuthZ | Role-based (Admin / User / Driver); UsersPage chỉ Admin |
| Input validation | Fluent Validation / model validation trên commands |
| Rate limiting | Gateway: 429 khi vượt ngưỡng |
| Lỗi API | `ExceptionHandlingMiddleware` — production không trả chi tiết exception |
| API nội bộ | Vehicle `/internal/*` — API key, không expose qua Ocelot công khai |
| CORS | Chỉ origin dev SPA |
| Logging | Correlation ID trên request |

Mật khẩu: ASP.NET Core Identity (IdentityService).

---

## 10. Frontend — Bus.AdminWeb

- **Stack:** React 18+, TypeScript, Vite, Ant Design (locale `vi_VN`)
- **Cấu trúc:** Theo **feature** — mỗi folder gồm `pages/`, `api/`, hooks/components liên quan
- **HTTP:** `src/shared/api/http.ts` — `baseURL` = `VITE_API_BASE` hoặc `http://localhost:5000` (gateway)
- **Auth:** Token `localStorage`; interceptor gắn `Authorization: Bearer`; 401 → redirect `/login`

| Route | Feature | Service API (qua gateway) |
|-------|---------|---------------------------|
| `/login`, `/register` | auth | `/gw/identity/...` |
| `/` | dashboard | — |
| `/locations` | locations | `/gw/locations/...` |
| `/routes` | routes | `/gw/routes/...` |
| `/billing` | billing | `/gw/billing/...` |
| `/vehicles` | vehicles | `/gw/vehicles/...` |
| `/users` | users (Admin) | `/gw/identity/users/...` |
| `/notifications` | notifications | `/gw/notifications/...` |
| `/scheduling` | scheduling | `/gw/scheduling/...` |

---

## 11. Công nghệ & vận hành dev

| Thành phần | Công nghệ |
|------------|-----------|
| Runtime | .NET 8 |
| ORM | Entity Framework Core |
| CQRS | MediatR |
| Message bus | MassTransit + RabbitMQ |
| Gateway | Ocelot |
| Job | Hangfire (SchedulingService — dashboard `/hangfire` dev) |
| Email | MailKit / SMTP (NotificationService) |
| SPA | Vite dev server `:5173` |

**Khởi chạy gợi ý:**

1. `docker compose up -d` (SQL, RabbitMQ, Redis)
2. Chạy các `*.API` projects (hoặc multi-startup trong IDE)
3. Chạy `Bus.ApiGateway` (`:5000`)
4. `npm run dev` trong `src/WebApps/Bus.AdminWeb`

---

## 12. Tài liệu SRS theo service

| Service | File SRS |
|---------|----------|
| Location | [srs/location-service.md](srs/location-service.md) |
| Route | [srs/route-service.md](srs/route-service.md) |
| Billing | [srs/billing-service.md](srs/billing-service.md) |
| Vehicle (NCC) | [srs/vehicle-service.md](srs/vehicle-service.md) |
| Identity | [srs/identity-service.md](srs/identity-service.md) |
| Notification | [srs/notification-service.md](srs/notification-service.md) |
| Scheduling | [srs/scheduling-service.md](srs/scheduling-service.md) |

---

## 13. Mở rộng tương lai (tùy chọn)

- **BookingService**, **PricingService** tách biệt
- **Saga** đặt xe → thanh toán → email
- **Event sourcing** lịch sử giá nhiên liệu
- **Multi-tenant**
- Container hóa toàn bộ services (hiện compose chỉ hạ tầng)

---

## 14. Lịch sử tài liệu

| Ngày | Mô tả |
|------|--------|
| 2026-05-16 | Tổng hợp kiến trúc từ codebase, SRS, checklist và quy tắc workspace |
