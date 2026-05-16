# SRS — User Booking Portal (Phase 3.2)

## 1. Mục đích

Cổng đặt xe dành cho người dùng cuối (role **User**), tích hợp trong **Bus.AdminWeb** tại các route `/portal/*`, gọi **BookingService** qua API Gateway.

## 2. Route frontend

| Route | Màn hình |
|-------|----------|
| `/portal` | Tìm kiếm tuyến, loại xe, ngày đi |
| `/portal/book` | Wizard đặt xe (3 bước) |
| `/portal/my-bookings` | Danh sách booking của user |
| `/portal/bookings/:id` | Chi tiết, hủy, đánh giá |
| `/portal/history` | Lịch sử sử dụng xe (Phase 3.3) |

Layout: `features/portal/layout/PortalLayout.tsx` — menu portal, liên kết **Quản trị** cho Admin.

## 3. API BookingService (gateway `/gw/bookings`)

Yêu cầu JWT. UserId lấy từ token (không gửi trong body).

| Thao tác | Endpoint |
|----------|----------|
| Tạo booking | `POST /api/bookings` |
| Danh sách của tôi | `GET /api/bookings` |
| Chi tiết | `GET /api/bookings/{id}` |
| Hủy | `PATCH /api/bookings/{id}/cancel` |
| Đánh giá | `POST /api/bookings/{id}/rating` body: `{ stars: 1-5, comment? }` |

Body tạo booking:

```json
{
  "routeId": "guid",
  "requestedVehicleType": 0,
  "travelDate": "2026-05-20",
  "passengerCount": 4,
  "passengers": [{ "fullName": "...", "phone": "..." }]
}
```

`requestedVehicleType`: `0` StandardBus, `1` MiniBus, `2` Van (đồng bộ VehicleService).

Trạng thái: `Pending` → `Confirmed` → `InProgress` → `Completed` | `Cancelled`.

Đánh giá chỉ khi `Completed` và chưa có `ratingStars`.

## 4. Luồng người dùng

1. Đăng nhập → mặc định `/portal`.
2. Chọn tuyến (RouteService), loại xe, ngày → **Tìm** → wizard `/portal/book`.
3. Wizard: tuyến → loại xe & ngày & số người → xác nhận & liên hệ → `POST` booking.
4. **Booking của tôi**: bảng trạng thái, link chi tiết.
5. Chi tiết: hiển thị xe/tài xế (ID khi admin đã phân công), hủy nếu Pending/Confirmed, modal rating sau Completed.

## 5. Bảo mật

- Gateway + BookingService: Bearer JWT, user chỉ truy cập booking của mình.
- Admin endpoints: `/api/bookings/admin/*` (policy AdminOnly).

## 6. Phụ thuộc

- **RouteService** — danh sách tuyến trên portal home.
- **IdentityService** — đăng nhập JWT.
- **BookingService** `:5108`, Ocelot `/gw/bookings` + `/gw/bookings/{everything}`.
