import { Alert, Col, Row, Space, Typography } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '../../auth/hooks/AuthContext'
import * as reportApi from '../../reports/api/reportApi'
import { BookingByMonthChart } from '../../reports/components/BookingByMonthChart'
import { BookingHeatmap } from '../../reports/components/BookingHeatmap'
import { CostComparisonChart } from '../../reports/components/CostComparisonChart'
import { KpiWidgets } from '../../reports/components/KpiWidgets'
import { RouteTypePieChart } from '../../reports/components/RouteTypePieChart'
import { SupplierCostStackedChart } from '../../reports/components/SupplierCostStackedChart'
import { TimeRangeFilter } from '../../reports/components/TimeRangeFilter'
import type {
  BookingHeatmapCell,
  DashboardKpis,
  MonthlyBookingPoint,
  MonthlyCostPoint,
  RouteTypeShare,
  SupplierMonthCost,
  TimeRange,
} from '../../reports/types/reportTypes'
import { buildTimeRange } from '../../reports/utils/timeRange'

export function DashboardPage() {
  const { user } = useAuth()
  const [range, setRange] = useState<TimeRange>(() =>
    buildTimeRange('year', dayjs().year()),
  )
  const [loading, setLoading] = useState(true)
  const [kpis, setKpis] = useState<DashboardKpis | null>(null)
  const [monthlyBookings, setMonthlyBookings] = useState<MonthlyBookingPoint[]>([])
  const [monthlyCosts, setMonthlyCosts] = useState<MonthlyCostPoint[]>([])
  const [routeShares, setRouteShares] = useState<RouteTypeShare[]>([])
  const [supplierCosts, setSupplierCosts] = useState<SupplierMonthCost[]>([])
  const [heatmap, setHeatmap] = useState<BookingHeatmapCell[]>([])

  const load = useCallback(async () => {
    setLoading(true)
    try {
      const [k, mb, mc, rs, sc, hm] = await Promise.all([
        reportApi.fetchDashboardKpis(range),
        reportApi.fetchMonthlyBookings(range.year),
        reportApi.fetchMonthlyCosts(range.year),
        reportApi.fetchRouteTypeShares(range),
        reportApi.fetchSupplierMonthlyCosts(range.year),
        reportApi.fetchBookingHeatmap(range),
      ])
      setKpis(k)
      setMonthlyBookings(mb)
      setMonthlyCosts(mc)
      setRouteShares(rs)
      setSupplierCosts(sc)
      setHeatmap(hm)
    } finally {
      setLoading(false)
    }
  }, [range])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <Typography.Title level={3} style={{ marginTop: 0 }}>
        Tổng quan{user?.displayName ? ` — ${user.displayName}` : ''}
      </Typography.Title>

      <TimeRangeFilter value={range} onChange={setRange} />

      <Alert
        type="info"
        showIcon
        message="Gọi ReportService qua /gw/reports; tự fallback dữ liệu mẫu khi API chưa triển khai."
      />

      <KpiWidgets data={kpis} loading={loading} />

      <Row gutter={[16, 16]}>
        <Col xs={24} xl={14}>
          <BookingByMonthChart data={monthlyBookings} />
        </Col>
        <Col xs={24} xl={10}>
          <RouteTypePieChart data={routeShares} />
        </Col>
      </Row>

      <Row gutter={[16, 16]}>
        <Col xs={24} lg={12}>
          <CostComparisonChart data={monthlyCosts} />
        </Col>
        <Col xs={24} lg={12}>
          <SupplierCostStackedChart data={supplierCosts} />
        </Col>
      </Row>

      <BookingHeatmap data={heatmap} />

      <Typography.Paragraph type="secondary" style={{ marginBottom: 0 }}>
        Báo cáo chi tiết:{' '}
        <Link to="/reports/vehicle-usage">Sử dụng xe</Link>
        {' · '}
        <Link to="/reports/bookings">Booking</Link>
        {' · '}
        <Link to="/reports/cost">Chi phí</Link>
        {' · '}
        <Link to="/reports/annual">Năm</Link>
        {' · '}
        <Link to="/reports/demand">Nhu cầu loại xe</Link>
      </Typography.Paragraph>
    </Space>
  )
}
