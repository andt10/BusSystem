# SRS — IdentityService

## 1. Mục đích
Xác thực JWT và quản lý tài khoản (Admin / User / Driver).

## 2. API công khai
- `POST /api/identity/register` — đăng ký (self-service: role `User` hoặc `Driver`)
- `POST /api/identity/login`
- `GET /api/identity/me` — thông tin user đang đăng nhập
- `GET /api/identity/profile` — xem hồ sơ (alias `me`, cùng DTO)
- `PUT /api/identity/profile` — cập nhật `displayName`, `phoneNumber`
- `POST /api/identity/change-password` — đổi mật khẩu (yêu cầu JWT)
- `POST /api/identity/forgot-password` — gửi email đặt lại mật khẩu (luôn trả `202` nếu hợp lệ, không lộ email tồn tại)
- `POST /api/identity/reset-password` — đặt mật khẩu mới bằng token từ email

### DTO hồ sơ (`CurrentUserDto`)
| Trường | Kiểu | Ghi chú |
|--------|------|---------|
| `id` | `guid` | |
| `email` | `string` | |
| `displayName` | `string?` | |
| `phoneNumber` | `string?` | |
| `roles` | `string[]` | |

### Quên / đặt lại mật khẩu
1. Client gọi `forgot-password` với `email`.
2. IdentityService publish `PasswordResetRequestedIntegrationEvent` (RabbitMQ).
3. NotificationService gửi email tới địa chỉ user với `resetUrl` trỏ tới `{FrontendBaseUrl}/reset-password?email=&token=`.
4. Token được mã hóa Base64Url trước khi đưa vào URL.
5. Client gọi `reset-password` với `email`, `token`, `newPassword`.

Cấu hình: `App:FrontendBaseUrl` (mặc định `http://localhost:5173`), `RabbitMq:*`.

## 3. API quản trị (Admin)
`/api/identity/users` — GET list, GET by id, PUT (displayName + role), DELETE.

## 4. Màn hình (AdminWeb)
| Route | Mô tả |
|-------|--------|
| `/login` | Đăng nhập |
| `/register` | Đăng ký nhân viên / tài xế (User, Driver) |
| `/register/user` | Đăng ký người dùng cuối (role `User` cố định) |
| `/forgot-password` | Yêu cầu email đặt lại mật khẩu |
| `/reset-password` | Form đặt mật khẩu mới (query `email`, `token`) |
| `/profile` | Xem/sửa hồ sơ |
| `/profile/change-password` | Đổi mật khẩu khi đã đăng nhập |
| `/users` | Quản lý user (Admin) |

## 5. Bảo mật
- Mật khẩu qua ASP.NET Identity (độ dài tối thiểu 8, chữ hoa/thường/số).
- JWT Bearer; gateway chuyển tiếp token (`/gw/identity/*`).
- Forgot-password không tiết lộ email có tồn tại hay không.
- Không trả chi tiết stack trace ra client.
