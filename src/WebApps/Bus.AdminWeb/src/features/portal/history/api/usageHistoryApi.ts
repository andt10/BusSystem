import { http } from '../../../../shared/api/http'
import { downloadBlob, fileNameFromContentDisposition } from '../../../../shared/export/downloadBlob'
import type { BookingStatus } from '../../api/bookingApi'

export type UsageHistoryItem = {
  id: string
  tripDate: string
  routeName: string
  routeType: string
  status: BookingStatus
  requestedVehicleType: number
  assignedVehiclePlate: string | null
  driverName: string | null
  passengerCount: number
  priceVnd: number | null
  createdAt: string
  completedAt: string | null
}

export type UsageHistoryFilters = {
  year?: number
  month?: number
  status?: BookingStatus
}

export async function listUsageHistory(filters: UsageHistoryFilters = {}) {
  const { data } = await http.get<UsageHistoryItem[]>('/gw/bookings/usage-history', { params: filters })
  return data
}

export async function exportUsageHistory(format: 'xlsx' | 'pdf', filters: UsageHistoryFilters = {}) {
  const response = await http.get('/gw/bookings/usage-history/export', {
    params: { ...filters, format },
    responseType: 'blob',
  })
  const fallback = `usage-history.${format === 'pdf' ? 'pdf' : 'xlsx'}`
  const fileName = fileNameFromContentDisposition(response.headers['content-disposition']) ?? fallback
  downloadBlob(response.data as Blob, fileName)
}
