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
import { monthLabel } from '../utils/timeRange'

function seed(n: number): number {
  const x = Math.sin(n * 12.9898) * 43758.5453
  return x - Math.floor(x)
}

export function mockDashboardKpis(range: TimeRange): DashboardKpis {
  const s = range.year * 100 + (range.month ?? range.quarter ?? 1)
  return {
    bookingsThisMonth: Math.round(180 + seed(s) * 120),
    bookingsToday: Math.round(8 + seed(s + 1) * 14),
    activeVehicles: Math.round(42 + seed(s + 2) * 18),
    revenueThisMonthVnd: Math.round((850_000_000 + seed(s + 3) * 420_000_000) / 1_000_000) * 1_000_000,
  }
}

export function mockMonthlyBookings(year: number): MonthlyBookingPoint[] {
  return Array.from({ length: 12 }, (_, i) => {
    const month = i + 1
    return {
      month,
      label: monthLabel(month),
      count: Math.round(120 + seed(year * 12 + month) * 180),
    }
  })
}

export function mockMonthlyCosts(year: number): MonthlyCostPoint[] {
  return Array.from({ length: 12 }, (_, i) => {
    const month = i + 1
    const base = 600_000_000 + seed(year * 12 + month) * 400_000_000
    return {
      month,
      label: monthLabel(month),
      costVnd: Math.round(base),
      previousYearCostVnd: Math.round(base * (0.85 + seed(year + month) * 0.2)),
    }
  })
}

export function mockRouteTypeShares(): RouteTypeShare[] {
  return [
    { routeType: 'Daily', count: 420 },
    { routeType: 'OT', count: 185 },
    { routeType: 'ShuttleBus', count: 95 },
  ]
}

export function mockSupplierMonthlyCosts(year: number): SupplierMonthCost[] {
  const suppliers = ['NCC An Phát', 'NCC Minh Đức', 'NCC Saigon Bus']
  const rows: SupplierMonthCost[] = []
  for (const supplierName of suppliers) {
    for (let month = 1; month <= 12; month++) {
      rows.push({
        supplierName,
        month,
        costVnd: Math.round(80_000_000 + seed(year + month + supplierName.length) * 120_000_000),
      })
    }
  }
  return rows
}

export function mockBookingHeatmap(): BookingHeatmapCell[] {
  const cells: BookingHeatmapCell[] = []
  for (let dayOfWeek = 0; dayOfWeek < 7; dayOfWeek++) {
    for (let hour = 6; hour <= 20; hour++) {
      const peak = dayOfWeek >= 1 && dayOfWeek <= 5 && hour >= 7 && hour <= 9 ? 1.4 : 1
      const evening = hour >= 17 && hour <= 19 ? 1.25 : 1
      cells.push({
        dayOfWeek,
        hour,
        count: Math.round((3 + seed(dayOfWeek * 24 + hour) * 12) * peak * evening),
      })
    }
  }
  return cells
}

export function mockVehicleUsage(range: TimeRange): VehicleUsageRow[] {
  const plates = ['51A-12345', '51B-67890', '51C-11223', '51D-44556', '51E-77889', '51F-99001']
  return plates.map((plateNumber, i) => ({
    vehicleId: `00000000-0000-0000-0000-${String(i + 1).padStart(12, '0')}`,
    plateNumber,
    categoryName: i % 2 === 0 ? 'Midibus' : 'Coachbus',
    tripCount: Math.round(18 + seed(range.year + i) * 40),
    totalKm: Math.round(1200 + seed(range.year + i + 10) * 2800),
    utilizationPercent: Math.round(55 + seed(range.year + i + 20) * 40),
  }))
}

export function mockBookingSummary(range: TimeRange): BookingSummaryRow[] {
  const types = ['Daily', 'OT', 'ShuttleBus']
  const statuses = ['Confirmed', 'Completed', 'InProgress', 'Pending']
  return Array.from({ length: 24 }, (_, i) => ({
    id: `bk-${range.year}-${i + 1}`,
    routeName: `Tuyến ${(i % 8) + 1}`,
    routeType: types[i % types.length]!,
    userName: `User ${(i % 6) + 1}`,
    vehicleType: i % 3 === 0 ? 'Midibus' : 'Minibus',
    tripDate: range.from,
    status: statuses[i % statuses.length]!,
    costVnd: Math.round(2_500_000 + seed(i + range.year) * 8_000_000),
  }))
}

export function mockCostBySupplier(year: number): CostBySupplierRow[] {
  return ['NCC An Phát', 'NCC Minh Đức', 'NCC Saigon Bus'].map((supplierName, si) => {
    const byMonth = Array.from({ length: 12 }, (_, i) => {
      const month = i + 1
      const costVnd = Math.round(70_000_000 + seed(year + month + si) * 150_000_000)
      return { month, costVnd }
    })
    return {
      supplierName,
      totalVnd: byMonth.reduce((s, m) => s + m.costVnd, 0),
      byMonth,
    }
  })
}

export function mockCostByRoute(year: number): CostByRouteRow[] {
  return Array.from({ length: 10 }, (_, i) => ({
    routeName: `Tuyến ${i + 1}`,
    routeType: ['Daily', 'OT', 'ShuttleBus'][i % 3]!,
    totalVnd: Math.round(120_000_000 + seed(year + i) * 280_000_000),
    tripCount: Math.round(15 + seed(year + i + 5) * 45),
  }))
}

export function mockAnnualSummary(year: number): AnnualSummary {
  const buildMonths = (y: number) =>
    Array.from({ length: 12 }, (_, i) => {
      const month = i + 1
      return {
        month,
        label: monthLabel(month),
        bookings: Math.round(100 + seed(y * 12 + month) * 160),
        costVnd: Math.round(500_000_000 + seed(y * 12 + month + 50) * 500_000_000),
      }
    })
  return {
    year,
    previousYear: year - 1,
    currentYearMonths: buildMonths(year),
    previousYearMonths: buildMonths(year - 1),
  }
}

export function mockVehicleTypeDemand(year: number): VehicleTypeDemandRow[] {
  const types = ['Minibus', 'Midibus', 'Coachbus', 'SUV', 'Minivan']
  const seasons = ['Q1', 'Q2', 'Q3', 'Q4']
  const rows: VehicleTypeDemandRow[] = []
  for (const vehicleType of types) {
    for (let month = 1; month <= 12; month++) {
      const season = seasons[Math.floor((month - 1) / 3)]!
      const requestCount = Math.round(8 + seed(year + month + vehicleType.length) * 35)
      rows.push({
        vehicleType,
        month,
        season,
        requestCount,
        fulfilledCount: Math.round(requestCount * (0.75 + seed(month) * 0.2)),
      })
    }
  }
  return rows
}

export function mockTopRoutes(year: number): TopRouteRow[] {
  return Array.from({ length: 8 }, (_, i) => ({
    routeName: `Tuyến ${i + 1}`,
    routeType: ['Daily', 'OT', 'ShuttleBus'][i % 3]!,
    bookingCount: Math.round(40 - i * 3 + seed(year + i) * 20),
  }))
}
