import { http } from '../../../shared/api/http'
import { downloadBlob, fileNameFromContentDisposition } from '../../../shared/export/downloadBlob'
import type {
  AnnualSummary,
  BookingHeatmapCell,
  BookingSummaryRow,
  CostByRouteRow,
  CostBySupplierRow,
  DashboardKpis,
  MonthlyBookingPoint,
  MonthlyCostPoint,
  RouteTypeShare,
  SupplierMonthCost,
  TimeRange,
  TopRouteRow,
  VehicleTypeDemandRow,
  VehicleUsageRow,
} from '../types/reportTypes'
import * as mock from './mockReportData'

type ReportQuery = { from?: string; to?: string; year?: number }

async function withMockFallback<T>(request: () => Promise<T>, fallback: () => T): Promise<T> {
  try {
    return await request()
  } catch {
    return fallback()
  }
}

function rangeParams(range: TimeRange): ReportQuery {
  return { from: range.from, to: range.to, year: range.year }
}

export async function fetchDashboardKpis(range: TimeRange): Promise<DashboardKpis> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<DashboardKpis>('/gw/reports/dashboard-kpis', {
        params: rangeParams(range),
      })
      return data
    },
    () => mock.mockDashboardKpis(range),
  )
}

export async function fetchMonthlyBookings(year: number): Promise<MonthlyBookingPoint[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<MonthlyBookingPoint[]>(`/gw/reports/monthly-summary/${year}`)
      return data
    },
    () => mock.mockMonthlyBookings(year),
  )
}

export async function fetchMonthlyCosts(year: number): Promise<MonthlyCostPoint[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<MonthlyCostPoint[]>('/gw/reports/cost-trend', {
        params: { year },
      })
      return data
    },
    () => mock.mockMonthlyCosts(year),
  )
}

export async function fetchRouteTypeShares(range: TimeRange): Promise<RouteTypeShare[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<RouteTypeShare[]>('/gw/reports/booking-summary', {
        params: { ...rangeParams(range), groupBy: 'routeType' },
      })
      return data
    },
    () => mock.mockRouteTypeShares(),
  )
}

export async function fetchSupplierMonthlyCosts(year: number): Promise<SupplierMonthCost[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<SupplierMonthCost[]>('/gw/reports/cost-by-supplier', {
        params: { year },
      })
      return data
    },
    () => mock.mockSupplierMonthlyCosts(year),
  )
}

export async function fetchBookingHeatmap(range: TimeRange): Promise<BookingHeatmapCell[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<BookingHeatmapCell[]>('/gw/reports/booking-heatmap', {
        params: rangeParams(range),
      })
      return data
    },
    () => mock.mockBookingHeatmap(),
  )
}

export async function fetchVehicleUsage(range: TimeRange): Promise<VehicleUsageRow[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<VehicleUsageRow[]>('/gw/reports/vehicle-usage', {
        params: rangeParams(range),
      })
      return data
    },
    () => mock.mockVehicleUsage(range),
  )
}

export async function fetchBookingSummary(range: TimeRange): Promise<BookingSummaryRow[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<BookingSummaryRow[]>('/gw/reports/booking-summary', {
        params: rangeParams(range),
      })
      return data
    },
    () => mock.mockBookingSummary(range),
  )
}

export async function fetchCostBySupplier(year: number): Promise<CostBySupplierRow[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<CostBySupplierRow[]>('/gw/reports/cost-by-supplier', {
        params: { year },
      })
      return data
    },
    () => mock.mockCostBySupplier(year),
  )
}

export async function fetchCostByRoute(year: number): Promise<CostByRouteRow[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<CostByRouteRow[]>('/gw/reports/cost-by-route', {
        params: { year },
      })
      return data
    },
    () => mock.mockCostByRoute(year),
  )
}

export async function fetchAnnualSummary(year: number): Promise<AnnualSummary> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<AnnualSummary>('/gw/reports/annual-summary', {
        params: { year },
      })
      return data
    },
    () => mock.mockAnnualSummary(year),
  )
}

export async function fetchVehicleTypeDemand(year: number): Promise<VehicleTypeDemandRow[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<VehicleTypeDemandRow[]>('/gw/reports/vehicle-type-demand', {
        params: { year },
      })
      return data
    },
    () => mock.mockVehicleTypeDemand(year),
  )
}

export async function fetchTopRoutes(year: number): Promise<TopRouteRow[]> {
  return withMockFallback(
    async () => {
      const { data } = await http.get<TopRouteRow[]>('/gw/reports/top-routes', { params: { year } })
      return data
    },
    () => mock.mockTopRoutes(year),
  )
}

async function downloadExport(
  path: string,
  params: Record<string, string | number | undefined>,
  fallbackName: string,
) {
  const response = await http.get(path, { params, responseType: 'blob' })
  const fileName =
    fileNameFromContentDisposition(response.headers['content-disposition']) ?? fallbackName
  downloadBlob(response.data as Blob, fileName)
}

export function exportVehicleUsageExcel(from: string, to: string) {
  return downloadExport('/gw/reports/export/vehicle-usage', { format: 'xlsx', from, to }, 'vehicle-usage.xlsx')
}

export function exportBookingsExcel(year: number) {
  return downloadExport('/gw/reports/export/bookings', { format: 'xlsx', year }, `bookings-${year}.xlsx`)
}

export function exportCostExcel(year: number) {
  return downloadExport('/gw/reports/export/cost', { format: 'xlsx', year }, `cost-${year}.xlsx`)
}

export function exportAnnualPdf(year: number) {
  return downloadExport('/gw/reports/export/annual', { format: 'pdf', year }, `annual-${year}.pdf`)
}
