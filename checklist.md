# BusSystem — Checklist CRUD & Màn hình

Trạng thái: `[ ]` chưa xong · `[x]` hoàn thành (API + UI + SRS)

Tài liệu SRS: `docs/srs/<service>.md`

---

## LocationService — Địa điểm (`/locations`)

| Thực thể | API C | API R | API U | API D | Màn hình | SRS |
|----------|:-----:|:-----:|:-----:|:-----:|----------|-----|
| District (Quận/huyện) | [x] | [x] | [x] | [x] | LocationsPage → tab Quận/huyện | [x] |
| PickupPoint (Điểm đón) | [x] | [x] | [x] | [x] | LocationsPage → tab Điểm đón | [x] |
| Waypoint | [x] | [x] | [x] | [x] | LocationsPage → tab Waypoint | [x] |

---

## RouteService — Tuyến (`/routes`)

| Thực thể | API C | API R | API U | API D | Màn hình | SRS |
|----------|:-----:|:-----:|:-----:|:-----:|----------|-----|
| Route (Tuyến) | [x] | [x] | [x] | [x] | RoutesPage | [x] |

---

## BillingService — Thanh toán (`/billing`)

| Thực thể / Luồng | API C | API R | API U | API D | Màn hình | SRS |
|--------------------|:-----:|:-----:|:-----:|:-----:|----------|-----|
| BillingPeriod (Kỳ thanh toán) | [x] | [x] | [x] | [x] | BillingPage | [x] |
| BillingLine (Dòng chi phí) | [x] | [x] | — | [x] | BillingPage (chi tiết kỳ) | [x] |

*Cập nhật kỳ: approve / close / calculate qua POST workflow.*

---

## VehicleService — Nhà cung cấp (`/vehicles`)

| Thực thể | API C | API R | API U | API D | Màn hình | SRS |
|----------|:-----:|:-----:|:-----:|:-----:|----------|-----|
| Supplier (NCC) | [x] | [x] | [x] | [x] | VehiclesPage | [x] |
| PricingTier (Bảng giá) | [x] | [x] | [x] | [x] | VehiclesPage → expandable tiers | [x] |

---

## IdentityService — Người dùng (`/users`)

| Thực thể | API C | API R | API U | API D | Màn hình | SRS |
|----------|:-----:|:-----:|:-----:|:-----:|----------|-----|
| User (Tài khoản) | [x] | [x] | [x] | [x] | UsersPage (Admin) | [x] |
| Auth (Đăng nhập/đăng ký) | [x] | [x] | — | — | LoginPage, RegisterPage | [x] |

---

## NotificationService — Thông báo (`/notifications`)

| Thực thể | API C | API R | API U | API D | Màn hình | SRS |
|----------|:-----:|:-----:|:-----:|:-----:|----------|-----|
| NotificationLog (Lịch sử gửi) | [x] | [x] | [x] | [x] | NotificationsPage | [x] |

---

## SchedulingService — Lịch chạy (`/scheduling`)

| Thực thể | API C | API R | API U | API D | Màn hình | SRS |
|----------|:-----:|:-----:|:-----:|:-----:|----------|-----|
| TripSchedule (Lịch chuyến) | [x] | [x] | [x] | [x] | SchedulingPage | [x] |

---

## Màn hình tổng (Bus.AdminWeb)

| Route | Mô tả | Trạng thái |
|-------|--------|------------|
| `/login`, `/register` | Xác thực | [x] |
| `/` | Dashboard | [x] |
| `/locations` | CRUD địa điểm | [x] |
| `/routes` | CRUD tuyến | [x] |
| `/billing` | CRUD kỳ & dòng thanh toán | [x] |
| `/vehicles` | CRUD NCC & bảng giá | [x] |
| `/users` | Quản lý user (Admin) | [x] |
| `/notifications` | Lịch sử thông báo | [x] |
| `/scheduling` | Lịch chuyến | [x] |

---

## Ghi chú kiến trúc (chưa có service riêng)

- **BookingService**, **PricingService** (độc lập): chưa có project — một phần nằm ở Billing + Vehicle.
- **Province**: chưa model — có thể bổ sung sau District.
