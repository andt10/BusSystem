import { http } from '../../../../shared/api/http'

export type TripAssignmentDto = {
  id: string
  bookingId: string
  vehicleId: string
  driverId: string
  travelDate: string
  actualDepartureAt: string | null
}

export async function listAssignments(fromDate: string, toDate: string, driverId?: string) {
  const { data } = await http.get<TripAssignmentDto[]>('/gw/vehicles/assignments', {
    params: { fromDate, toDate, driverId },
  })
  return data
}
