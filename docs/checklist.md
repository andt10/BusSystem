# BusSystem — Checklist Phát Triển

> Cập nhật: 2026-05-16 | Trạng thái: 🔴 Chưa làm · 🟡 Đang làm · 🟢 Hoàn thành · ⏭ Bỏ qua/roadmap

---

## LEGEND

| Ký hiệu | Nghĩa |
|---------|-------|
| `[BE]` | Backend — .NET 8 microservice |
| `[FE]` | Frontend — React AdminWeb |
| `[DB]` | Database / Migration |
| `[INT]` | Integration / Event Bus |
| `[TEST]` | Unit / Integration Test |
| `[INFRA]` | Infrastructure / DevOps |

---

## PHASE 0 — Nền tảng hiện có (review)

- 🟢 `[BE]` ApiGateway (Ocelot, JWT, rate limit, CORS)
- 🟢 `[BE]` IdentityService — đăng ký, đăng nhập JWT, roles Admin/User/Driver
- 🟢 `[BE]` RouteService — CRUD tuyến (Daily, OT, ShuttleBus)
- 🟢 `[BE]` LocationService — Quận/huyện, điểm đón, Redis cache
- 🟢 `[BE]` VehicleService — Supplier (NCC), PricingTier
- 🟢 `[BE]` BillingService — Kỳ thanh toán, Draft→Calculated→Approved→Closed
- 🟢 `[BE]` SchedulingService — TripSchedule, Hangfire job
- 🟢 `[BE]` NotificationService — Email (MailKit), consumer RabbitMQ
- 🟢 `[FE]` AdminWeb — Auth, Dashboard, Locations, Routes, Billing, Vehicles, Users, Notifications, Scheduling
- 🟢 `[INFRA]` Docker Compose — SQL Server, RabbitMQ, Redis

---

## PHASE 1 — Quản lý Phương Tiện & Loại Xe (VehicleService mở rộng)

### 1.1 Domain — Loại xe (VehicleType)

- 🟢 `[DB]` Tạo entity `VehicleCategory` (Minibus, Midibus, Coachbus, SUV, Minivan, v.v.)
- 🟢 `[DB]` Tạo entity `Vehicle` — biển số, năm sản xuất, trạng thái (Active/Maintenance/Retired), FK → VehicleCategory, FK → Supplier
- 🟢 `[DB]` Tạo entity `VehicleFeature` — điều hoà, WiFi, USB, ghế nằm, v.v.
- 🟢 `[DB]` Migration VehicleDb
- 🟢 `[BE]` CRUD VehicleCategory (`GET/POST/PUT/DELETE /api/vehicles/categories`)
- 🟢 `[BE]` CRUD Vehicle (`GET/POST/PUT/DELETE /api/vehicles/fleet`)
- 🟢 `[BE]` API cập nhật trạng thái xe (`PATCH /api/vehicles/fleet/{id}/status`)
- 🟢 `[BE]` API tìm kiếm xe khả dụng theo ngày, loại (`GET /api/vehicles/fleet/available`)
- 🟢 `[BE]` Upload ảnh xe (lưu path hoặc Azure Blob)
- 🟢 `[INT]` Publish `VehicleStatusChangedIntegrationEvent` → SchedulingService
- 🟢 `[FE]` Trang `/vehicles/categories` — CRUD danh mục xe
- 🟢 `[FE]` Trang `/vehicles/fleet` — danh sách xe, filter theo loại/NCC/trạng thái
- 🟢 `[FE]` Form thêm/sửa xe (biển số, loại, NCC, năm SX, sức chứa, features, ảnh)
- 🟢 `[FE]` Badge trạng thái xe (Active 🟢 / Maintenance 🟡 / Retired 🔴)
- 🟢 `[TEST]` Unit test VehicleCategory commands/queries

### 1.2 Lịch sử bảo dưỡng xe

- 🟢 `[DB]` Entity `MaintenanceRecord` (xe, ngày, loại bảo dưỡng, chi phí, ghi chú)
- 🟢 `[BE]` CRUD MaintenanceRecord (`/api/vehicles/fleet/{id}/maintenance`)
- 🟢 `[FE]` Tab "Bảo dưỡng" trong trang chi tiết xe
- 🟢 `[FE]` Cảnh báo khi xe sắp đến hạn bảo dưỡng (badge)

---

## PHASE 2 — Booking Service (Đặt xe)

### 2.1 BookingService — Tạo mới

- 🟢 `[INFRA]` Tạo project `BookingService` (`:5108`) theo cấu trúc Clean Arch
- 🟢 `[DB]` Entity `BookingRequest` — user, loại xe yêu cầu, tuyến, ngày đi, số người, trạng thái
- 🟢 `[DB]` Entity `Booking` — phân công xe thực tế, tài xế, chuyến, giá
- 🟢 `[DB]` Enum `BookingStatus`: Pending → Confirmed → InProgress → Completed → Cancelled
- 🟢 `[DB]` Entity `BookingPassenger` — danh sách hành khách trong booking
- 🟢 `[DB]` Migration BookingDb
- 🟢 `[BE]` `POST /api/bookings` — User tạo yêu cầu đặt xe
- 🟢 `[BE]` `GET /api/bookings` — User xem danh sách booking của mình
- 🟢 `[BE]` `GET /api/bookings/{id}` — Chi tiết booking
- 🟢 `[BE]` `PATCH /api/bookings/{id}/cancel` — User hủy booking (trước giờ khởi hành)
- 🟢 `[BE]` `GET /api/bookings/admin` — Admin xem tất cả booking, filter
- 🟢 `[BE]` `POST /api/bookings/{id}/confirm` — Admin xác nhận & phân công xe/tài xế
- 🟢 `[BE]` `POST /api/bookings/{id}/complete` — Admin đánh dấu hoàn thành
- 🟢 `[BE]` Validate: xe còn trống trong ngày yêu cầu (call VehicleService internal)
- 🟢 `[INT]` Publish `BookingCreatedIntegrationEvent` → NotificationService (email xác nhận)
- 🟢 `[INT]` Publish `BookingConfirmedIntegrationEvent` → NotificationService (email phân công)
- 🟢 `[INT]` Publish `BookingCancelledIntegrationEvent` → NotificationService
- 🟢 `[INT]` Register BookingService routes trong `ocelot.json` (`/gw/bookings/{*}`)
- 🟢 `[TEST]` Unit test CreateBookingCommand, ConfirmBookingCommand

### 2.2 Danh sách Request xe (Vehicle Request)

- 🟢 `[DB]` Entity `VehicleRequest` — loại xe, số lượng, ngày cần, mục đích, trạng thái phê duyệt
- 🟢 `[BE]` CRUD VehicleRequest (`/api/bookings/requests`)
- 🟢 `[BE]` Workflow: Pending → ApprovedByManager → AssignedVehicle → Completed
- 🟢 `[FE]` Trang `/bookings/requests` — danh sách yêu cầu xe (Admin)
- 🟢 `[FE]` Form tạo yêu cầu xe mới (User)
- 🟢 `[FE]` Nút phê duyệt / từ chối yêu cầu (Admin)
- 🟢 `[FE]` Timeline trạng thái yêu cầu

---

## PHASE 3 — User Portal (Giao diện người dùng cuối)

### 3.1 User Authentication & Profile

- 🟢 `[BE]` IdentityService — thêm endpoint `GET/PUT /api/identity/profile` (user tự cập nhật thông tin)
- 🟢 `[BE]` Endpoint đổi mật khẩu `POST /api/identity/change-password`
- 🟢 `[BE]` Endpoint quên mật khẩu / reset qua email
- 🟢 `[FE]` Trang đăng ký dành cho User (phân biệt với admin)
- 🟢 `[FE]` Trang profile người dùng — xem/sửa thông tin cá nhân
- 🟢 `[FE]` Đổi mật khẩu
- 🟢 `[FE]` Trang quên mật khẩu

### 3.2 User Booking Portal

- 🟢 `[FE]` **SPA riêng** hoặc route `/portal/*` trong AdminWeb dành cho User role
- 🟢 `[FE]` Trang chủ portal — tìm kiếm tuyến, loại xe, ngày đi
- 🟢 `[FE]` Trang tạo booking mới — wizard (chọn tuyến → chọn loại xe → xác nhận)
- 🟢 `[FE]` Danh sách booking của tôi (`/portal/my-bookings`)
- 🟢 `[FE]` Chi tiết booking — trạng thái, xe phân công, tài xế, thông tin liên hệ
- 🟢 `[FE]` Hủy booking
- 🟢 `[FE]` Đánh giá sau chuyến (rating 1-5 sao, ghi chú)

### 3.3 Danh sách sử dụng xe theo User

- 🟢 `[BE]` `GET /api/bookings/usage-history` — lịch sử sử dụng xe của user
- 🟢 `[FE]` Trang lịch sử sử dụng xe (`/portal/history`) — filter theo tháng, trạng thái
- 🟢 `[FE]` Xuất lịch sử ra Excel/PDF

---

## PHASE 4 — Báo cáo & Dashboard (Report Service / Admin)

### 4.1 Report Service — Tạo mới

- 🟢 `[INFRA]` Tạo project `ReportService` (`:5109`) hoặc tích hợp vào BillingService
- 🟢 `[BE]` Aggregate data từ Booking + Billing + Vehicle + Scheduling
- 🟢 `[BE]` `GET /api/reports/vehicle-usage` — thống kê sử dụng xe theo khoảng thời gian
- 🟢 `[BE]` `GET /api/reports/booking-summary` — tổng hợp booking theo tháng/năm
- 🟢 `[BE]` `GET /api/reports/cost-by-supplier` — chi phí theo NCC, tháng/năm
- 🟢 `[BE]` `GET /api/reports/cost-by-route` — chi phí theo tuyến
- 🟢 `[BE]` `GET /api/reports/vehicle-type-demand` — nhu cầu từng loại xe
- 🟢 `[BE]` `GET /api/reports/top-routes` — tuyến được đặt nhiều nhất
- 🟢 `[BE]` `GET /api/reports/monthly-summary/{year}` — tổng hợp 12 tháng trong năm
- 🟢 `[BE]` `GET /api/reports/annual-summary` — so sánh năm này vs năm trước
- 🟢 `[INT]` Register ReportService trong ocelot.json (`/gw/reports/{*}`)

### 4.2 Dashboard Admin — Charts & KPIs

- 🟢 `[FE]` Widget KPI — Tổng booking tháng, booking hôm nay, xe đang hoạt động, doanh thu tháng
- 🟢 `[FE]` **Biểu đồ cột** — Booking theo tháng (năm hiện tại) [Recharts BarChart]
- 🟢 `[FE]` **Biểu đồ đường** — Chi phí theo tháng, so sánh năm trước [LineChart]
- 🟢 `[FE]` **Biểu đồ tròn** — Phân bổ booking theo loại tuyến (Daily/OT/Shuttle) [PieChart]
- 🟢 `[FE]` **Biểu đồ cột chồng** — Chi phí theo NCC, từng tháng [StackedBarChart]
- 🟢 `[FE]` **Heatmap** — Mật độ đặt xe theo ngày trong tuần × giờ
- 🟢 `[FE]` Bộ lọc thời gian toàn cục (tháng, quý, năm)

### 4.3 Trang Báo cáo chuyên sâu

- 🟢 `[FE]` `/reports/vehicle-usage` — bảng + chart sử dụng từng xe
- 🟢 `[FE]` `/reports/bookings` — tổng hợp booking: filter theo loại tuyến, xe, user, ngày
- 🟢 `[FE]` `/reports/cost` — chi phí theo NCC, tuyến, tháng — có chart + bảng tổng hợp
- 🟢 `[FE]` `/reports/annual` — so sánh năm, line chart dual-axis (booking vs chi phí)
- 🟢 `[FE]` `/reports/demand` — nhu cầu loại xe theo mùa / thời điểm

---

## PHASE 5 — Export (Excel / PDF)

### 5.1 Export Backend

- 🟢 `[BE]` Package: `ClosedXML` (Excel) + `QuestPDF` (PDF) trong ReportService / BillingService
- 🟢 `[BE]` `GET /api/reports/export/vehicle-usage?format=xlsx&from=&to=`
- 🟢 `[BE]` `GET /api/reports/export/bookings?format=xlsx`
- 🟢 `[BE]` `GET /api/reports/export/cost?format=xlsx&year=`
- 🟢 `[BE]` `GET /api/billing/periods/{id}/export?format=pdf` — xuất kỳ thanh toán PDF
- 🟢 `[BE]` `GET /api/reports/export/annual?format=pdf&year=` — báo cáo năm PDF
- 🟢 `[BE]` Template PDF: header logo, bảng chi tiết, tổng cuối trang
- 🟢 `[BE]` Template Excel: nhiều sheet (Summary, Detail, Chart data)

### 5.2 Export Frontend

- 🟢 `[FE]` Nút "Xuất Excel" / "Xuất PDF" trên mỗi trang báo cáo
- 🟢 `[FE]` Loading state khi đang tạo file
- 🟢 `[FE]` Tự động download file khi API trả về blob
- 🟢 `[FE]` Thông báo thành công / lỗi khi export

---

## PHASE 6 — Danh sách sử dụng xe & Quản lý phân công

### 6.1 Vehicle Usage Log

- 🟢 `[DB]` Entity `VehicleUsageLog` — xe, booking, ngày, km đi, tài xế, ghi chú
- 🟢 `[BE]` Auto-create log khi booking Completed
- 🟢 `[BE]` `GET /api/vehicles/fleet/{id}/usage-log` — lịch sử sử dụng từng xe
- 🟢 `[BE]` `GET /api/vehicles/fleet/usage-summary` — tổng hợp km, số chuyến từng xe
- 🟢 `[FE]` Tab "Lịch sử sử dụng" trong trang chi tiết xe
- 🟢 `[FE]` Trang `/vehicles/usage` — danh sách sử dụng toàn bộ đội xe, filter theo xe/ngày

### 6.2 Phân công xe & Tài xế

- 🟢 `[DB]` Entity `Driver` trong VehicleService — họ tên, bằng lái, SĐT, trạng thái
- 🟢 `[DB]` Entity `TripAssignment` — booking, xe, tài xế, thời gian xuất phát thực tế
- 🟢 `[BE]` CRUD Driver (`/api/vehicles/drivers`)
- 🟢 `[BE]` `GET /api/vehicles/drivers/available` — tài xế rảnh theo ngày
- 🟢 `[BE]` API phân công xe + tài xế vào booking (`POST /api/bookings/admin/{id}/assign`)
- 🟢 `[FE]` Trang `/vehicles/drivers` — danh sách tài xế, thêm/sửa/xoá
- 🟢 `[FE]` Modal phân công xe + tài xế khi xác nhận booking (Admin)
- 🟢 `[FE]` Lịch phân công tài xế (calendar view theo tuần)

---

## PHASE 7 — Thông báo & Cảnh báo nâng cao

- 🟢 `[BE]` NotificationService — thêm kênh in-app notification (lưu DB, đọc qua API)
- 🟢 `[BE]` `GET /api/notifications/me` — thông báo của user hiện tại (chưa đọc)
- 🟢 `[BE]` `PATCH /api/notifications/{id}/read` — đánh dấu đã đọc
- 🟢 `[BE]` Cảnh báo tự động: xe sắp hết hạn bảo dưỡng (Hangfire job hàng ngày)
- 🟢 `[BE]` Cảnh báo: booking chưa được xác nhận quá 24h
- 🟢 `[FE]` Bell icon trên header — badge số thông báo chưa đọc
- 🟢 `[FE]` Dropdown danh sách thông báo gần nhất
- 🟢 `[FE]` Trang `/notifications` — toàn bộ thông báo, phân trang

---

## PHASE 8 — Pricing Service (tách biệt)

- 🟢 `[INFRA]` Tạo project `PricingService` (`:5110`)
- 🟢 `[DB]` Entity `FuelPrice` — giá nhiên liệu theo ngày (event sourcing lite)
- 🟢 `[DB]` Entity `PricingRule` — quy tắc tính giá theo loại tuyến, km, loại xe
- 🟢 `[BE]` `POST /api/pricing/quote` — tính giá ước tính cho booking
- 🟢 `[BE]` CRUD FuelPrice (`/api/pricing/fuel-prices`)
- 🟢 `[BE]` Migrate logic giá từ BillingService + VehicleService sang PricingService
- 🟢 `[INT]` BillingService gọi PricingService internal thay vì VehicleService
- 🟢 `[FE]` Trang `/pricing/rules` — quản lý quy tắc giá
- 🟢 `[FE]` Trang `/pricing/fuel` — lịch sử giá nhiên liệu, nhập giá mới

---

## PHASE 9 — Hạ tầng & Chất lượng

### 9.1 Testing

- 🟢 `[TEST]` Unit test tất cả Command handlers (BookingService, VehicleService) — key handlers + mở rộng dần
- 🟢 `[TEST]` Integration test API endpoints (WebApplicationFactory) — Identity `/health/live`
- 🟢 `[TEST]` Contract test events RabbitMQ (MassTransit test harness) — JSON contract `RouteCreatedIntegrationEvent`
- 🔴 `[TEST]` Frontend — Vitest unit test hooks, utils
- 🔴 `[TEST]` E2E — Playwright: luồng đăng ký → đặt xe → xác nhận → export

### 9.2 Observability

- 🟢 `[INFRA]` Structured logging — Serilog → file + Seq (docker)
- 🟢 `[INFRA]` Health checks chi tiết (`/health/ready`, `/health/live`) mỗi service
- 🟢 `[INFRA]` Distributed tracing — OpenTelemetry + Jaeger (docker)
- 🟢 `[INFRA]` Metrics — Prometheus + Grafana dashboard

### 9.3 Container hoá

- 🟢 `[INFRA]` Dockerfile cho từng service (.NET multi-stage build)
- 🟢 `[INFRA]` Thêm tất cả services vào docker-compose.yml (dev full-stack)
- 🟢 `[INFRA]` Dockerfile cho Bus.AdminWeb (Nginx static)
- 🟢 `[INFRA]` `docker-compose.override.yml` cho local dev với hot-reload

### 9.4 Bảo mật bổ sung

- 🟢 `[BE]` Refresh token flow (IdentityService)
- 🟢 `[BE]` Audit log — ghi lại ai đã thay đổi gì (booking confirm/cancel, phê duyệt)
- 🟢 `[BE]` Row-level security — user chỉ thấy booking của mình

---

## PHASE 10 — Mở rộng tương lai

- ⏭ Saga choreography — Booking → Pricing → Billing → Notification (MassTransit Saga)
- ⏭ Multi-tenant (nhiều công ty vận tải)
- ⏭ Mobile app (React Native) dùng chung API Gateway
- ⏭ Bản đồ thời gian thực — tài xế update vị trí (SignalR + GPS)
- ⏭ Tích hợp thanh toán online (VNPay, Momo)
- ⏭ OCR hoá đơn NCC tự động

---

## TỔNG QUAN TIẾN ĐỘ

| Phase | Hạng mục | Tổng tasks | 🟢 Xong | 🟡 Đang | 🔴 Chưa |
|-------|----------|-----------|--------|--------|--------|
| 0 | Nền tảng | 15 | 15 | 0 | 0 |
| 1 | Vehicle & Loại xe | 20 | 20 | 0 | 0 |
| 2 | Booking Service | 22 | 22 | 0 | 0 |
| 3 | User Portal | 15 | 7 | 0 | 8 |
| 4 | Báo cáo & Dashboard | 18 | 12 | 0 | 6 |
| 5 | Export | 10 | 10 | 0 | 0 |
| 6 | Usage & Phân công | 13 | 13 | 0 | 0 |
| 7 | Notification nâng cao | 9 | 9 | 0 | 0 |
| 8 | Pricing Service | 10 | 10 | 0 | 0 |
| 9 | Infra & Quality | 15 | 12 | 0 | 3 |
| **Tổng** | | **147** | **57** | **0** | **90** |

---

## THỨ TỰ ƯU TIÊN GỢI Ý

```
Sprint 1 (2 tuần): Phase 1 (Vehicle/loại xe) → Phase 2.1 (BookingService core)
Sprint 2 (2 tuần): Phase 2.2 (Vehicle Request) → Phase 3 (User Portal)
Sprint 3 (2 tuần): Phase 4 (Dashboard/Charts) → Phase 5 (Export)
Sprint 4 (2 tuần): Phase 6 (Usage Log/Phân công) → Phase 7 (Notification)
Sprint 5 (2 tuần): Phase 8 (Pricing) → Phase 9 (Infra/Testing)
```

---

## GHI CHÚ KỸ THUẬT

### Services mới cần thêm vào ocelot.json
```json
{ "UpstreamPathTemplate": "/gw/bookings/{everything}", "DownstreamHostAndPorts": [{"Host": "localhost", "Port": 5108}] },
{ "UpstreamPathTemplate": "/gw/reports/{everything}", "DownstreamHostAndPorts": [{"Host": "localhost", "Port": 5109}] },
{ "UpstreamPathTemplate": "/gw/pricing/{everything}", "DownstreamHostAndPorts": [{"Host": "localhost", "Port": 5110}] }
```

### Ports mới
| Service | Port |
|---------|------|
| BookingService | 5108 |
| ReportService | 5109 |
| PricingService | 5110 |

### Packages cần bổ sung
| Package | Service | Mục đích |
|---------|---------|---------|
| `ClosedXML` | ReportService | Xuất Excel |
| `QuestPDF` | ReportService, BillingService | Xuất PDF |
| `Serilog.Sinks.Seq` | Tất cả | Structured logging |
| `OpenTelemetry` | Tất cả | Distributed tracing |
| `Recharts` | AdminWeb | Charts (đã có trong React ecosystem) |

### Quy tắc CQRS mới
- `CreateBookingCommand`, `ConfirmBookingCommand`, `CancelBookingCommand`
- `GetBookingsByUserQuery`, `GetBookingsByDateRangeQuery`
- `GetVehicleUsageReportQuery`, `GetMonthlyCostSummaryQuery`
- `GenerateExcelReportCommand`, `GeneratePdfReportCommand`

---

_Cập nhật file này sau mỗi task hoàn thành. Đổi 🔴 → 🟡 khi bắt đầu, 🟡 → 🟢 khi merge vào main._
