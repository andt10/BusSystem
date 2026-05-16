import { http } from '../../../../shared/api/http'

export type BookingStatus = 0 | 1 | 2 | 3 | 4

export type BookingPassengerDto = {
  id: string
  fullName: string
  phone: string | null
}

export type BookingDto = {
  id: string
  bookingRequestId: string
  userId: string
  routeId: string
  requestedVehicleType: number
  travelDate: string
  passengerCount: number
  status: BookingStatus
  vehicleId: string | null
  driverId: string | null
  tripId: string | null
  priceVnd: number | null
  createdAt: string
  confirmedAt: string | null
  completedAt: string | null
  cancelledAt: string | null
  cancellationReason: string | null
  passengers: BookingPassengerDto[]
}

export const bookingStatusLabels: Record<BookingStatus, string> = {
  0: 'Chờ xác nhận',
  1: 'Đã xác nhận',
  2: 'Đang chạy',
  3: 'Hoàn thành',
  4: 'Đã hủy',
}

export async function listAdminBookings(params?: {
  status?: BookingStatus
  fromDate?: string
  toDate?: string
}) {
  const { data } = await http.get<BookingDto[]>('/gw/bookings/admin', { params })
  return data
}

export async function assignBooking(
  id: string,
  body: {
    vehicleId: string
    driverId: string
    tripId?: string | null
    priceVnd: number
    actualDepartureAt?: string | null
  },
) {
  return http.post(`/gw/bookings/admin/${id}/assign`, body)
}

export async function completeBooking(id: string) {
  return http.post(`/gw/bookings/admin/${id}/complete`)
}
