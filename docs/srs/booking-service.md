# SRS — BookingService

## 1. Mục đích

Microservice đặt xe doanh nghiệp: quản lý booking chuyến, lịch sử sử dụng, và **yêu cầu xe** (vehicle request) với quy trình phê duyệt.

Port: **5108** | Gateway: `/gw/bookings/*`

## 2. Thực thể chính

### Booking (đặt chuyến)

- **BookingRequest** — yêu cầu ban đầu (user, route, loại xe, ngày đi, số khách).
- **Booking** — trạng thái vận hành: Pending → Confirmed → InProgress → Completed / Cancelled; gán xe, tài xế, giá, đánh giá sau chuyến.
- **BookingPassenger** — hành khách theo booking.

### Vehicle Request (yêu cầu xe)

- **VehicleRequest**: `RequestedByUserId`, `VehicleType`, `Quantity`, `DateNeeded`, `Purpose`, `Status`, `RejectionReason`, `AssignedVehicleId`, timestamps workflow.
- **VehicleRequestStatus**: `Pending` → `ApprovedByManager` → `AssignedVehicle` → `Completed` (hoặc `Rejected`).

## 3. API Booking (`/api/bookings`)

| Thao tác | Endpoint | Ghi chú |
|----------|----------|---------|
| Tạo booking | `POST /` | JWT, user từ token |
| Danh sách của tôi | `GET /` | |
| Chi tiết | `GET /{id}` | Row-level: owner hoặc Admin |
| Hủy | `PATCH /{id}/cancel` | |
| Lịch sử / export | `GET /usage-history`, `GET /usage-history/export` | |
| Đánh giá | `POST /{id}/rating` | Sau Completed |
| Admin list | `GET /admin` | Role Admin |
| Xác nhận | `POST /admin/{id}/confirm` | |
| Hoàn thành | `POST /admin/{id}/complete` | |

## 4. API Vehicle Request (`/api/bookings/requests`)

| Thao tác | Endpoint | Ghi chú |
|----------|----------|---------|
| Danh sách | `GET /requests?status&page&pageSize` | User: của mình; Admin: tất cả |
| Chi tiết + timeline | `GET /requests/{id}` | Response gồm `timeline[]` |
| Tạo | `POST /requests` | User (JWT `sub`) |
| Sửa | `PUT /requests/{id}` | Chỉ khi `Pending`, owner hoặc Admin |
| Xóa | `DELETE /requests/{id}` | Chỉ `Pending` |
| Duyệt | `POST /requests/{id}/approve` | Admin |
| Từ chối | `POST /requests/{id}/reject` | Admin, body `{ reason? }` |
| Phân xe | `POST /requests/{id}/assign-vehicle` | Admin, `{ vehicleId }` |
| Hoàn thành | `POST /requests/{id}/complete` | Admin |

### Workflow Vehicle Request

```text
Pending → ApprovedByManager → AssignedVehicle → Completed
         ↘ Rejected (từ Pending hoặc ApprovedByManager)
```

## 5. Màn hình AdminWeb

| Route | Feature folder | Mô tả |
|-------|----------------|-------|
| `/bookings/requests` | `features/bookings/requests/` | Bảng yêu cầu, filter trạng thái, modal tạo, drawer chi tiết với timeline, duyệt/từ chối/phân xe/hoàn thành (Admin) |

## 6. Bảo mật (OWASP)

- Mọi endpoint yêu cầu JWT (gateway + service).
- Phân quyền theo role `Admin` cho approve/reject/assign/complete.
- User chỉ đọc/sửa/xóa request của mình; EF query filter bổ sung trên `VehicleRequest` và `Booking`.
- Validation FluentValidation; lỗi nghiệp vụ trả 400, không lộ stack trace production.

## 7. Tích hợp

- **MassTransit**: `BookingCreatedIntegrationEvent`, `BookingConfirmedIntegrationEvent`, `BookingCancelledIntegrationEvent`.
- **VehicleService**: kiểm tra xe trống khi confirm booking (`IVehicleAvailabilityClient`).
- **NotificationService**: consumer email (RabbitMQ).

## 8. Database

- SQL Server `BookingDb`, migration `InitialBookingDb` (bookings + vehicle requests + audit).
