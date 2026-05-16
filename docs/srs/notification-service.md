# SRS — NotificationService

## 1. Mục đích
Gửi email (MailKit/SMTP) theo sự kiện tích hợp, lưu lịch sử email (`NotificationLog`), và **thông báo in-app** cho người dùng đăng nhập (badge, dropdown, trang danh sách).

## 2. Thực thể

### NotificationLog (email)
| Trường | Mô tả |
|--------|--------|
| Type, Recipient, Subject, Status, SentAt | Lịch sử gửi email |

### InAppNotification
| Trường | Mô tả |
|--------|--------|
| UserId | Người nhận (JWT `sub` / `NameIdentifier`) |
| Title, Body | Nội dung hiển thị |
| Category | `Maintenance`, `Booking`, … |
| ReferenceKey | Khóa dedup (vd. `maintenance:{vehicleId}`) |
| IsRead, CreatedAt | Trạng thái đọc |

CSDL: `NotificationDb` — bảng `NotificationLogs`, `InAppNotifications` (`EnsureCreated` dev).

## 3. API

Gateway: `/gw/notifications/*` (JWT bắt buộc qua Ocelot).

### In-app (user hiện tại)
| Method | Path | Mô tả |
|--------|------|--------|
| GET | `/api/notifications/me` | Phân trang; query `unreadOnly`, `page`, `pageSize` |
| GET | `/api/notifications/me/unread-count` | Số chưa đọc (badge) |
| PATCH | `/api/notifications/{id}/read` | Đánh dấu đã đọc (chỉ notification của user) |

### Email logs (admin)
| Method | Path | Mô tả |
|--------|------|--------|
| GET/POST/PUT/DELETE | `/api/notifications/logs` | CRUD lịch sử email |

## 4. Hangfire (cảnh báo tự động)

| Job | Lịch | Nguồn dữ liệu |
|-----|------|----------------|
| `maintenance-due-alerts` | Hàng ngày 06:00 UTC | HTTP `Alerts:Maintenance:VehicleServiceUrl` → `/internal/alerts/maintenance-due` (VehicleService); fallback `DemoItems` (Development) |
| `pending-booking-alerts` | Mỗi 6 giờ | HTTP `Alerts:Booking:BookingServiceUrl` → `/internal/alerts/pending-bookings`; fallback `DemoItems` (Development) |

Người nhận: GUID trong `Alerts:AdminUserIds` (cấu hình sau khi có user Admin trong Identity).

Header nội bộ: `X-Internal-Key` = `ServiceAuth:InternalKey`.

Dashboard dev: `/hangfire`.

## 5. Sự kiện RabbitMQ (email)
- `RouteCreatedIntegrationEvent` → email xác nhận tuyến.
- `BillingGeneratedIntegrationEvent` → báo cáo chi phí.

## 6. Màn hình AdminWeb

| Thành phần | Route / vị trí |
|------------|----------------|
| **NotificationBell** | Header — badge + dropdown 8 mục gần nhất |
| **NotificationsPage** | `/notifications` — tab In-app (phân trang, đánh dấu đọc) + tab Lịch sử email |

## 7. Cấu hình mẫu (`appsettings`)

```json
"Alerts": {
  "AdminUserIds": ["<admin-user-guid>"],
  "Maintenance": {
    "VehicleServiceUrl": "http://localhost:5103/internal/alerts/maintenance-due"
  },
  "Booking": {
    "BookingServiceUrl": "http://localhost:5108/internal/alerts/pending-bookings"
  }
}
```

Port service: **5106**.
