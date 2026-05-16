import { http } from '../../../shared/api/http'

export type DistrictDto = { id: string; name: string }
export type PickupPointDto = { id: string; districtId: string; name: string }
export type WaypointDto = {
  id: string
  pickupPointId: string
  latitude: number
  longitude: number
  sequence: number
}

export async function listDistricts() {
  const { data } = await http.get<DistrictDto[]>('/gw/locations/districts')
  return data
}

export async function getDistrict(id: string) {
  const { data } = await http.get<DistrictDto>(`/gw/locations/districts/${id}`)
  return data
}

export async function createDistrict(name: string) {
  return http.post<{ id: string }>('/gw/locations/districts', { name })
}

export async function updateDistrict(id: string, name: string) {
  return http.put(`/gw/locations/districts/${id}`, { name })
}

export async function deleteDistrict(id: string) {
  return http.delete(`/gw/locations/districts/${id}`)
}

export async function listPickupPoints(districtId?: string) {
  const { data } = await http.get<PickupPointDto[]>('/gw/locations/pickup-points', {
    params: districtId ? { districtId } : {},
  })
  return data
}

export async function getPickupPoint(id: string) {
  const { data } = await http.get<PickupPointDto>(`/gw/locations/pickup-points/${id}`)
  return data
}

export async function createPickupPoint(districtId: string, name: string) {
  return http.post<{ id: string }>('/gw/locations/pickup-points', { districtId, name })
}

export async function updatePickupPoint(id: string, districtId: string, name: string) {
  return http.put(`/gw/locations/pickup-points/${id}`, { districtId, name })
}

export async function deletePickupPoint(id: string) {
  return http.delete(`/gw/locations/pickup-points/${id}`)
}

export async function listWaypoints(pickupPointId: string) {
  const { data } = await http.get<WaypointDto[]>('/gw/locations/waypoints', {
    params: { pickupPointId },
  })
  return data
}

export async function getWaypoint(id: string) {
  const { data } = await http.get<WaypointDto>(`/gw/locations/waypoints/${id}`)
  return data
}

export async function createWaypoint(body: {
  pickupPointId: string
  latitude: number
  longitude: number
  sequence: number
}) {
  return http.post<{ id: string }>('/gw/locations/waypoints', body)
}

export async function updateWaypoint(
  id: string,
  body: { latitude: number; longitude: number; sequence: number },
) {
  return http.put(`/gw/locations/waypoints/${id}`, body)
}

export async function deleteWaypoint(id: string) {
  return http.delete(`/gw/locations/waypoints/${id}`)
}
