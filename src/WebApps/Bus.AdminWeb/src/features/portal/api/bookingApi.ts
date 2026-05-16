import { http } from '../../../shared/api/http'

export type BookingStatus =
  | 'Pending'
  | 'Confirmed'
  | 'InProgress'
  | 'Completed'
  | 'Cancelled'

export type VehicleType = 0 | 1 | 2

export type BookingPassenger = {
  id: string
  fullName: string
  phone: string | null
}

export type BookingListItem = {
  id: string
  bookingRequestId: string
  userId: string
  routeId: string
  requestedVehicleType: VehicleType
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
  ratingStars: number | null
  ratingComment: string | null
  passengers: BookingPassenger[]
}

export type CreateBookingBody = {
  routeId: string
  requestedVehicleType: VehicleType
  travelDate: string
  passengerCount: number
  passengers: { fullName: string; phone?: string | null }[]
}

export async function listMyBookings() {
  const { data } = await http.get<BookingListItem[]>('/gw/bookings')
  return data
}

export async function getBooking(id: string) {
  const { data } = await http.get<BookingListItem>(`/gw/bookings/${id}`)
  return data
}

export async function createBooking(body: CreateBookingBody) {
  const { data } = await http.post<{ id: string }>('/gw/bookings', body)
  return data
}

export async function cancelBooking(id: string, reason?: string) {
  await http.patch(`/gw/bookings/${id}/cancel`, { reason: reason ?? null })
}

export async function rateBooking(id: string, stars: number, comment?: string) {
  await http.post(`/gw/bookings/${id}/rating`, { stars, comment: comment ?? null })
}
