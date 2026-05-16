# SRS — BillingService

## 1. Mục đích
Quản lý kỳ thanh toán tháng theo nhà cung cấp: thu thập dòng chuyến, tính tổng, duyệt và đóng kỳ.

## 2. Thực thể
- **BillingPeriod**: Year, Month, SupplierId, Status (Draft → Calculated → Approved → Closed), TotalCostVnd, snapshot giá nhiên liệu.
- **BillingLine**: RouteId, VehicleId, TripDate, RouteType, DistanceKm, chi phí dòng.

## 3. API (`/api/billing/periods`)

| Thao tác | Endpoint | Ghi chú |
|----------|----------|---------|
| Danh sách | `GET /periods?year&month` | |
| Chi tiết + lines | `GET /periods/{id}` | |
| Mở kỳ | `POST /periods` | Draft |
| Xóa kỳ | `DELETE /periods/{id}` | Chỉ Draft |
| Thêm dòng | `POST /periods/{id}/lines` | Chỉ Draft |
| Xóa dòng | `DELETE /periods/{id}/lines/{lineId}` | Chỉ Draft |
| Tính tổng | `POST /periods/{id}/calculate` | → Calculated |
| Duyệt | `POST /periods/{id}/approve` | Calculated → Approved |
| Đóng | `POST /periods/{id}/close` | Approved → Closed |
| Xuất PDF | `GET /periods/{id}/export?format=pdf` | QuestPDF: header, bảng dòng, tổng cuối |

## 4. Export
- Package: `QuestPDF` (Application layer).
- PDF gồm: kỳ (tháng/năm), trạng thái, supplier, bảng chi tiết `BillingLine`, tổng `TotalCostVnd`.
- AdminWeb: nút **Xuất PDF** trên `BillingPage` (blob download qua gateway).

## 5. Màn hình
**BillingPage** (`/billing`): bảng kỳ, workflow mở kỳ / thêm dòng / tính / duyệt / đóng / xóa.

## 6. Tích hợp
- Giá NCC và giá nhiên liệu từ **PricingService** (`/internal/suppliers/.../pricing-snapshot`, `GET /api/pricing/fuel-prices/latest`).
- Sau tính tổng có thể phát `BillingGeneratedIntegrationEvent`.
