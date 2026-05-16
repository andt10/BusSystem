# SRS — RouteService

## 1. Mục đích
Quản lý tuyến vận chuyển (Daily / OT / ShuttleBus) phục vụ đặt xe và tính cước.

## 2. Thực thể Route
- `Name`, `RouteType`, `DistanceKm`, `CreatedAt`.

## 3. API (`/api/routes`, gateway `/gw/routes`)

| Thao tác | Endpoint |
|----------|----------|
| Tạo | `POST /api/routes` |
| Danh sách phân trang | `GET /api/routes?page&pageSize` |
| Chi tiết | `GET /api/routes/{id}` |
| Cập nhật | `PUT /api/routes/{id}` |
| Xóa | `DELETE /api/routes/{id}` |

Tạo tuyến publish `RouteCreatedIntegrationEvent` (Notification gửi email).

## 4. Màn hình
**RoutesPage** (`/routes`): bảng phân trang, modal tạo/sửa, xóa có xác nhận.

## 5. Ràng buộc
- `DistanceKm` ≥ 0.
- JWT qua gateway.
