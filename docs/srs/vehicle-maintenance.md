# SRS — VehicleService — Lịch sử bảo dưỡng (Phase 1.2)

## 1. Mục đích
Ghi nhận lịch sử bảo dưỡng theo từng xe trong đội xe; hỗ trợ cảnh báo sắp đến hạn bảo dưỡng định kỳ trên AdminWeb.

## 2. Thực thể

### MaintenanceRecord
| Thuộc tính | Kiểu | Mô tả |
|------------|------|--------|
| VehicleId | Guid | FK → FleetVehicles |
| ServiceDate | DateOnly | Ngày thực hiện |
| Type | MaintenanceType | Periodic, OilChange, Tire, Brake, Repair, Inspection, Other |
| CostVnd | decimal | Chi phí (VND) |
| Notes | string? | Ghi chú (tối đa 2000 ký tự) |

### Quy tắc cảnh báo (application)
- Chu kỳ mặc định: **90 ngày** kể từ lần bảo dưỡng gần nhất.
- **DueSoon**: còn ≤ 14 ngày đến hạn.
- **Overdue**: đã quá hạn.
- Không có lịch sử → coi là **DueSoon** (cần lên lịch).

## 3. API (`/api/vehicles/fleet/{vehicleId}/maintenance`, gateway `/gw/vehicles/...`)

| Method | Path | Mô tả |
|--------|------|--------|
| GET | `.../maintenance` | Danh sách theo xe (404 nếu xe không tồn tại) |
| GET | `.../maintenance/{recordId}` | Chi tiết |
| POST | `.../maintenance` | Tạo |
| PUT | `.../maintenance/{recordId}` | Cập nhật |
| DELETE | `.../maintenance/{recordId}` | Xóa |

Body POST/PUT: `{ serviceDate, type, costVnd, notes? }`.

`VehicleDto` (GET fleet) bổ sung: `lastMaintenanceDate`, `nextMaintenanceDue`, `maintenanceAlert` (0=None, 1=DueSoon, 2=Overdue).

## 4. Màn hình AdminWeb

| Route | Mô tả |
|-------|--------|
| `/vehicles` → tab **Đội xe** | Danh sách xe, badge cảnh báo bảo dưỡng |
| `/vehicles/fleet/:id` | Chi tiết xe; tab **Bảo dưỡng** — CRUD lịch sử |

Feature folder: `src/WebApps/Bus.AdminWeb/src/features/vehicles/fleet/`.

## 5. Migration & seed
- Bảng `MaintenanceRecords` (migration `AddMaintenanceRecords`).
- Seed demo: xe `22222222-...` có một bản ghi bảo dưỡng ~80 ngày trước (hiển thị DueSoon trên UI).

## 6. Phụ thuộc
- Phase 1.1: entity `Vehicle` (FleetVehicles), API `/api/vehicles/fleet`.
