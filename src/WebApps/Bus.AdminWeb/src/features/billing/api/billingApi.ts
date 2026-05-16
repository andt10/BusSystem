import { http } from '../../../shared/api/http'
import { downloadBlob, fileNameFromContentDisposition } from '../../../shared/export/downloadBlob'

export type RouteTypeEnum = 0 | 1 | 2
export type VehicleTypeEnum = 0 | 1 | 2

export type BillingPeriodSummary = {
  id: string
  year: number
  month: number
  status: string
  totalCostVnd: number
  supplierId: string
}

export type BillingLineRow = {
  id: string
  routeId: string
  vehicleId: string
  tripDate: string
  routeType: string
  distanceKm: number
  lineCostVnd: number
}

export type BillingPeriodDetail = BillingPeriodSummary & { lines: BillingLineRow[] }

export async function listBillingPeriods(year?: number, month?: number) {
  const { data } = await http.get<BillingPeriodSummary[]>('/gw/billing/periods', {
    params: { year, month },
  })
  return data
}

export async function getBillingPeriod(periodId: string) {
  const { data } = await http.get<BillingPeriodDetail>(`/gw/billing/periods/${periodId}`)
  return data
}

export async function openBillingPeriod(body: { year: number; month: number; supplierId: string }) {
  return http.post<{ id: string }>('/gw/billing/periods', body)
}

export async function deleteBillingPeriod(periodId: string) {
  return http.delete(`/gw/billing/periods/${periodId}`)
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

export async function deleteBillingLine(periodId: string, lineId: string) {
  return http.delete(`/gw/billing/periods/${periodId}/lines/${lineId}`)
}

export async function calculateBillingPeriod(periodId: string) {
  const { data } = await http.post<{ totalCostVnd: number }>(`/gw/billing/periods/${periodId}/calculate`)
  return data
}

export async function approveBillingPeriod(periodId: string) {
  return http.post(`/gw/billing/periods/${periodId}/approve`)
}

export async function closeBillingPeriod(periodId: string) {
  return http.post(`/gw/billing/periods/${periodId}/close`)
}

export async function exportBillingPeriodPdf(periodId: string) {
  const response = await http.get(`/gw/billing/periods/${periodId}/export`, {
    params: { format: 'pdf' },
    responseType: 'blob',
  })
  const fileName =
    fileNameFromContentDisposition(response.headers['content-disposition']) ??
    `billing-period-${periodId}.pdf`
  downloadBlob(response.data as Blob, fileName)
}
