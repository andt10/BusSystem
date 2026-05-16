# SRS — SchedulingService

## 1. Mục đích
Lên lịch chuyến (trip schedule) và chạy job định kỳ (Hangfire) publish sự kiện stub.

## 2. Thực thể TripSchedule
RouteId, ScheduledAt, Notes, IsActive.

## 3. API (`/api/scheduling/trips`, gateway `/gw/scheduling`)

| Thao tác | Endpoint |
|----------|----------|
| CRUD | `GET/POST /trips`, `GET/PUT/DELETE /trips/{id}` |

## 4. Hangfire
- Dashboard `/hangfire` (dev).
- Job `stub-trip-schedule` mỗi 15 phút → `TripScheduledIntegrationEvent`.

## 5. Màn hình
**SchedulingPage** (`/scheduling`): CRUD lịch chuyến.

## 6. CSDL
`SchedulingDataDb` tách khỏi DB Hangfire; `EnsureCreated` khi khởi động.
