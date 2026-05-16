# SRS — VehicleService (NCC)

## 1. Mục đích
Quản lý nhà cung cấp vận tải và bảng giá theo loại xe; cung cấp snapshot giá nội bộ cho Billing.

## 2. Thực thể
- **Supplier**: Name, ContractNo, FuelAdjustmentCoefficient.
- **PricingTier**: VehicleType, RatePerKmVnd, EffectiveFrom/To.

## 3. API công khai (`/api/vehicles/suppliers`, gateway `/gw/vehicles`)

CRUD supplier và CRUD tier (POST tier theo supplier, PUT/DELETE tier theo id).

## 4. API nội bộ
`GET /internal/suppliers/{id}/pricing-snapshot` (API key) — Billing gọi trực tiếp.

## 5. Màn hình
**VehiclesPage** (`/vehicles`): quản lý NCC, expandable bảng giá, thêm/xóa tier.

## 6. Seed
Demo supplier `11111111-1111-1111-1111-111111111111` khi DB trống.
