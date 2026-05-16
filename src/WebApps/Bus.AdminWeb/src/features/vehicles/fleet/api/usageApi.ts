import { http } from '../../../../shared/api/http'

export type VehicleUsageLogDto = {
  id: string
  vehicleId: string
  bookingId: string
  usageDate: string
  distanceKm: number
  driverId: string | null
  notes: string | null
  createdAt: string
}

export type VehicleUsageSummaryDto = {
  vehicleId: string
  plateNumber: string
  tripCount: number
  totalDistanceKm: number
}

export async function listVehicleUsageLog(vehicleId: string) {
  const { data } = await http.get<VehicleUsageLogDto[]>(`/gw/vehicles/fleet/${vehicleId}/usage-log`)
  return data
}

export async function listAllUsageLogs(params?: {
  vehicleId?: string
  fromDate?: string
  toDate?: string
}) {
  const { data } = await http.get<VehicleUsageLogDto[]>('/gw/vehicles/usage', { params })
  return data
}

export async function getUsageSummary() {
  const { data } = await http.get<VehicleUsageSummaryDto[]>('/gw/vehicles/fleet/usage-summary')
  return data
}
