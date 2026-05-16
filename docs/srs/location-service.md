# SRS — LocationService

## 1. Mục đích
Quản lý dữ liệu địa điểm dùng chung: quận/huyện, điểm đón, waypoint (tọa độ trên lộ trình đón).

## 2. Phạm vi
- **District**: tên quận/huyện.
- **PickupPoint**: điểm đón thuộc một quận/huyện.
- **Waypoint**: điểm tọa độ (lat/lng, thứ tự) thuộc điểm đón.

## 3. API (`/api/locations`, gateway `/gw/locations`)

| Thực thể | POST | GET list | GET by id | PUT | DELETE |
|----------|------|----------|-----------|-----|--------|
| District | `/districts` | `/districts` | `/districts/{id}` | `/districts/{id}` | `/districts/{id}` |
| PickupPoint | `/pickup-points` | `/pickup-points?districtId=` | `/pickup-points/{id}` | `/pickup-points/{id}` | `/pickup-points/{id}` |
| Waypoint | `/waypoints` | `/waypoints?pickupPointId=` | `/waypoints/{id}` | `/waypoints/{id}` | `/waypoints/{id}` |

Xóa quận/huyện cascade xóa điểm đón và waypoint con.

## 4. Màn hình
**LocationsPage** (`/locations`): 3 tab với bảng CRUD đầy đủ (modal thêm/sửa, xác nhận xóa).

## 5. Ràng buộc
- Tên không rỗng, tối đa 200 ký tự.
- Waypoint: lat ∈ [-90,90], lng ∈ [-180,180], sequence ≥ 0.
- Cập nhật pickup phải tham chiếu district tồn tại.

## 6. Phi chức năng
- Cache Redis 30s cho danh sách quận/huyện.
- JWT bắt buộc qua API Gateway.
