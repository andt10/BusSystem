# SRS — ReportService

## 1. Mục đích
Tổng hợp dữ liệu từ Billing, Scheduling, Route, Vehicle (HTTP nội bộ) và cung cấp API báo cáo + xuất file cho AdminWeb.

## 2. Cổng & hạ tầng
- Port: `5109`
- Gateway: `/gw/reports/{*}` → `ReportService`
- Packages: `ClosedXML` (Excel), `QuestPDF` (PDF, Community license)

## 3. API báo cáo (`/api/reports`)

| Endpoint | Mô tả |
|----------|--------|
| `GET /vehicle-usage?from&to` | Sử dụng xe theo khoảng ngày (từ billing lines) |
| `GET /booking-summary?year&month` | Tổng hợp chuyến / lịch chạy |
| `GET /cost-by-supplier?year&month` | Chi phí theo NCC |
| `GET /cost-by-route?year&month` | Chi phí theo tuyến |
| `GET /vehicle-type-demand?year&month` | Nhu cầu theo loại tuyến |
| `GET /top-routes?year&month&limit` | Tuyến nhiều chuyến nhất |
| `GET /monthly-summary/{year}` | 12 tháng trong năm |
| `GET /annual-summary?year` | So sánh năm hiện tại vs năm trước |

## 4. Export (`/api/reports/export`)

| Endpoint | Format | Nội dung file |
|----------|--------|----------------|
| `GET /vehicle-usage?format=xlsx&from&to` | xlsx | 3 sheet: Summary, Detail, Chart data |
| `GET /bookings?format=xlsx&year` | xlsx | Tổng hợp theo loại tuyến |
| `GET /cost?format=xlsx&year` | xlsx | Chi phí theo NCC |
| `GET /annual?format=pdf&year` | pdf | Header BusSystem, bảng so sánh 2 năm, footer trang |

Response: `Content-Disposition` attachment; client tải blob.

## 5. Màn hình AdminWeb
- `/reports/vehicle-usage`, `/reports/bookings`, `/reports/cost`, `/reports/annual`, `/reports/demand`
- Nút **Xuất Excel** / **Xuất PDF** (`ExportButtons`), loading + thông báo thành công/lỗi
- `shared/export/downloadBlob.ts` — tải file từ gateway

## 6. Cấu hình
`appsettings.json` → `ReportService:BillingBaseUrl`, `RouteBaseUrl`, `SchedulingBaseUrl`, `VehicleBaseUrl`.
