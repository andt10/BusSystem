# SRS — Vehicle Usage Log & Driver Assignment (Phase 6)

## 1. Mục đích

Ghi nhận lịch sử sử dụng xe sau khi booking hoàn thành, quản lý tài xế, phân công chuyến và hiển thị lịch phân công trên AdminWeb.

## 2. Thực thể (VehicleService)

| Entity | Mô tả |
|--------|--------|
| `VehicleUsageLog` | `VehicleId`, `BookingId`, `UsageDate`, `DistanceKm`, `DriverId?`, `Notes` |
| `Driver` | `FullName`, `LicenseNumber`, `Phone`, `DriverStatus` |
| `TripAssignment` | `BookingId`, `VehicleId`, `DriverId`, `TravelDate`, `ActualDepartureAt?` |

## 3. Sự kiện

- `BookingCompletedIntegrationEvent` (Contracts) — BookingService publish khi admin complete booking.
- `BookingCompletedConsumer` (VehicleService) — tạo `VehicleUsageLog` idempotent theo `BookingId`.

## 4. API VehicleService

| Method | Route | Mô tả |
|--------|-------|--------|
| GET | `/api/vehicles/fleet/{id}/usage-log` | Lịch sử sử dụng từng xe |
| GET | `/api/vehicles/fleet/usage-summary` | Tổng hợp km / số chuyến |
| GET | `/api/vehicles/usage` | Danh sách log (filter `vehicleId`, `fromDate`, `toDate`) |
| CRUD | `/api/vehicles/drivers` | Quản lý tài xế |
| GET | `/api/vehicles/drivers/available?date=` | Tài xế rảnh theo ngày |
| GET | `/api/vehicles/assignments?fromDate&toDate&driverId` | Lịch phân công |
| POST | `/internal/assignments` | Tạo assignment (API key, BookingService gọi) |

## 5. API BookingService

| Method | Route | Mô tả |
|--------|-------|--------|
| POST | `/api/bookings/admin/{id}/assign` | Phân công xe + tài xế, tạo `TripAssignment`, publish `BookingConfirmed` |
| POST | `/api/bookings/admin/{id}/complete` | Hoàn thành → publish `BookingCompleted` |

## 6. Màn hình AdminWeb

| Route | Chức năng |
|-------|-----------|
| `/vehicles/fleet/:id` | Tab **Lịch sử sử dụng** |
| `/vehicles/usage` | Bảng log + tổng hợp theo xe |
| `/vehicles/drivers` | CRUD tài xế |
| `/vehicles/assignments` | Calendar phân công theo tháng |
| `/bookings/admin` | Danh sách booking admin + modal phân công + nút hoàn thành |

## 7. Gateway

Tất cả route trên qua `/gw/vehicles/*` và `/gw/bookings/*` (Ocelot).

## 8. Seed

- Demo driver `44444444-4444-4444-4444-444444444401` khi DB trống.
