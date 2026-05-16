import { http } from '../../../shared/api/http'

export type TripScheduleDto = {
  id: string
  routeId: string
  scheduledAt: string
  notes: string | null
  isActive: boolean
}

export async function listTripSchedules() {
  const { data } = await http.get<TripScheduleDto[]>('/gw/scheduling/trips')
  return data
}

export async function createTripSchedule(body: {
  routeId: string
  scheduledAt: string
  notes: string | null
  isActive: boolean
}) {
  return http.post<{ id: string }>('/gw/scheduling/trips', body)
}

export async function updateTripSchedule(
  id: string,
  body: { routeId: string; scheduledAt: string; notes: string | null; isActive: boolean },
) {
  return http.put(`/gw/scheduling/trips/${id}`, body)
}

export async function deleteTripSchedule(id: string) {
  return http.delete(`/gw/scheduling/trips/${id}`)
}
