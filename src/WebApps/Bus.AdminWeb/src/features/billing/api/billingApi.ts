import { http } from '../../../shared/api/http'

export type RouteTypeEnum = 0 | 1 | 2
export type VehicleTypeEnum = 0 | 1 | 2

export async function openBillingPeriod(body: { year: number; month: number; supplierId: string }) {
  return http.post<{ id: string }>('/gw/billing/periods', body)
}

export async function addBillingLine(
  periodId: string,
  body: {
    routeId: string
    vehicleId: string
    tripDate: string
    routeType: RouteTypeEnum
    distanceKm: number
    vehicleType: VehicleTypeEnum
  },
) {
  return http.post<{ lineId: string }>(`/gw/billing/periods/${periodId}/lines`, body)
}

export async function calculateBillingPeriod(periodId: string) {
  const { data } = await http.post<{ totalCostVnd: number }>(`/gw/billing/periods/${periodId}/calculate`)
  return data
}
