# SRS — PricingService

## 1. Mục đích

Tách logic định giá khỏi BillingService và VehicleService: quản lý giá nhiên liệu, quy tắc tính giá, báo giá ước tính và cung cấp snapshot giá cho Billing.

## 2. Thực thể

- **FuelPrice**: ngày, giá/lít, loại nhiên liệu, nguồn, thời điểm ghi nhận (lịch sử append-only).
- **PricingRule**: tên, NCC (tùy chọn), loại tuyến (tùy chọn), loại xe, khoảng km, đơn giá/km, hệ số nhiên liệu, hiệu lực.

## 3. API (`/api/pricing`, port **5110**)

| Thao tác | Endpoint | Ghi chú |
|----------|----------|---------|
| Báo giá | `POST /quote` | Body: supplierId?, routeType, vehicleType, distanceKm, asOf? |
| Danh sách giá NL | `GET /fuel-prices` | |
| Giá NL mới nhất | `GET /fuel-prices/latest?asOf=` | Billing dùng khi mở kỳ |
| Thêm giá NL | `POST /fuel-prices` | |
| Xóa giá NL | `DELETE /fuel-prices/{id}` | |
| Danh sách quy tắc | `GET /rules` | |
| Tạo quy tắc | `POST /rules` | |
| Sửa quy tắc | `PUT /rules/{id}` | |
| Xóa quy tắc | `DELETE /rules/{id}` | |

### Internal (Billing)

| Endpoint | Ghi chú |
|----------|---------|
| `GET /internal/suppliers/{id}/pricing-snapshot?vehicleType&asOf` | Header `X-Internal-Key` — trả `SupplierPricingSnapshotDto` |

## 4. Công thức

`Chi phí ước tính (VND) = round(distanceKm × ratePerKmVnd × fuelAdjustmentCoefficient)`

## 5. Màn hình AdminWeb

- **PricingRulesPage** (`/pricing/rules`) — CRUD quy tắc giá.
- **FuelPricesPage** (`/pricing/fuel`) — lịch sử và nhập giá nhiên liệu.

## 6. Tích hợp

- **BillingService** gọi PricingService (snapshot + fuel latest) thay vì VehicleService / stub.
- **Ocelot**: `/gw/pricing/{*}` → `:5110`.
- VehicleService vẫn quản lý NCC và tier trên UI `/vehicles`; dữ liệu demo NCC được seed song song trong PricingDb.
