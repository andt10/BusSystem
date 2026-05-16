# SRS — VehicleService (Fleet & Categories)

## 1. Mục đích
Quản lý danh mục loại xe, đội xe thực tế (biển số, NCC, tiện ích), trạng thái vận hành và ảnh xe; phát sự kiện khi trạng thái xe thay đổi.

## 2. Phạm vi
- **VehicleCategory**: mã, tên, sức chứa mặc định (Minibus, Coachbus, SUV, …).
- **VehicleFeature**: danh mục tiện ích (AC, WiFi, USB, ghế nằm).
- **Vehicle (fleet)**: biển số, năm SX, sức chứa, loại xe, NCC, trạng thái, ảnh, gán nhiều feature.

## 3. API (`/api/vehicles`, gateway `/gw/vehicles`)

| Thực thể | POST | GET list | GET by id | PUT | DELETE | Khác |
|----------|------|----------|-----------|-----|--------|------|
| Category | `/categories` | `/categories` | `/categories/{id}` | `/categories/{id}` | `/categories/{id}` | |
| Fleet | `/fleet` | `/fleet?categoryId&supplierId&status` | `/fleet/{id}` | `/fleet/{id}` | `/fleet/{id}` | `PATCH /fleet/{id}/status`, `GET /fleet/available?date&categoryId`, `POST /fleet/{id}/image`, `GET /fleet/features` |

Xe khả dụng: `Status = Active`, lọc theo `categoryId` (ngày dùng cho tích hợp lịch sau).

## 4. Màn hình
- **VehicleCategoriesPage** (`/vehicles/categories`): CRUD loại xe.
- **VehicleFleetPage** (`/vehicles/fleet`): bảng xe, filter loại/NCC/trạng thái, form thêm/sửa, upload ảnh, badge/đổi trạng thái.
- **VehiclesPage** (`/vehicles`): NCC & bảng giá (giữ nguyên).

## 5. Ràng buộc
- Mã loại xe và biển số unique.
- Không xóa loại xe đang có xe gán.
- Ảnh: jpg/png/webp, tối đa 5 MB, lưu local `uploads/vehicles/{id}.ext`.
- Feature ids phải tồn tại trong catalog.

## 6. Tích hợp
- `VehicleStatusChangedIntegrationEvent` (MassTransit/RabbitMQ) khi PATCH status; SchedulingService consumer ghi log.

## 7. Phi chức năng
- JWT qua API Gateway; Ocelot hỗ trợ PATCH cho fleet.
- Unit test handlers VehicleCategory (xUnit + Moq).
