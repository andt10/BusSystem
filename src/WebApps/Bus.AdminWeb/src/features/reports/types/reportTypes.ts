export type TimeRangePreset = 'month' | 'quarter' | 'year'

export type TimeRange = {
  preset: TimeRangePreset
  year: number
  month?: number
  quarter?: number
  from: string
  to: string
}

export type DashboardKpis = {
  bookingsThisMonth: number
  bookingsToday: number
  activeVehicles: number
  revenueThisMonthVnd: number
}

export type MonthlyBookingPoint = {
  month: number
  label: string
  count: number
}

export type MonthlyCostPoint = {
  month: number
  label: string
  costVnd: number
  previousYearCostVnd: number
}

export type RouteTypeShare = {
  routeType: string
  count: number
}

export type SupplierMonthCost = {
  supplierName: string
  month: number
  costVnd: number
}

export type BookingHeatmapCell = {
  dayOfWeek: number
  hour: number
  count: number
}

export type VehicleUsageRow = {
  vehicleId: string
  plateNumber: string
  categoryName: string
  tripCount: number
  totalKm: number
  utilizationPercent: number
}

export type BookingSummaryRow = {
  id: string
  routeName: string
  routeType: string
  userName: string
  vehicleType: string
  tripDate: string
  status: string
  costVnd: number
}

export type CostBySupplierRow = {
  supplierName: string
  totalVnd: number
  byMonth: { month: number; costVnd: number }[]
}

export type CostByRouteRow = {
  routeName: string
  routeType: string
  totalVnd: number
  tripCount: number
}

export type AnnualMonthPoint = {
  month: number
  label: string
  bookings: number
  costVnd: number
}

export type AnnualSummary = {
  year: number
  previousYear: number
  currentYearMonths: AnnualMonthPoint[]
  previousYearMonths: AnnualMonthPoint[]
}

export type VehicleTypeDemandRow = {
  vehicleType: string
  month: number
  season: string
  requestCount: number
  fulfilledCount: number
}

export type TopRouteRow = {
  routeName: string
  routeType: string
  bookingCount: number
}
