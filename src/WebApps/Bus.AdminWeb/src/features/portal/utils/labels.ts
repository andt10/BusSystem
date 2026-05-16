import type { BookingStatus, VehicleType } from '../api/bookingApi'

export const vehicleTypeOptions: { value: VehicleType; label: string }[] = [
  { value: 0, label: 'Xe buýt tiêu chuẩn' },
  { value: 1, label: 'Xe buýt mini' },
  { value: 2, label: 'Xe van' },
]

export function vehicleTypeLabel(v: VehicleType): string {
  return vehicleTypeOptions.find((o) => o.value === v)?.label ?? `Loại ${v}`
}

const statusMap: Record<BookingStatus, { label: string; color: string }> = {
  Pending: { label: 'Chờ xác nhận', color: 'gold' },
  Confirmed: { label: 'Đã xác nhận', color: 'blue' },
  InProgress: { label: 'Đang chạy', color: 'processing' },
  Completed: { label: 'Hoàn thành', color: 'green' },
  Cancelled: { label: 'Đã hủy', color: 'default' },
}

export function bookingStatusMeta(status: BookingStatus) {
  return statusMap[status] ?? { label: status, color: 'default' }
}
