import { Card, Select, Space, Table, Typography } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { BookingByMonthChart } from '../components/BookingByMonthChart'
import { RouteTypePieChart } from '../components/RouteTypePieChart'
import { ExportButtons } from '../components/ExportButtons'
import { TimeRangeFilter } from '../components/TimeRangeFilter'
import * as reportApi from '../api/reportApi'
import type { BookingSummaryRow, MonthlyBookingPoint, RouteTypeShare, TimeRange } from '../types/reportTypes'
import { buildTimeRange, formatVnd } from '../utils/timeRange'

const routeTypeFilterOptions = [
  { value: '', label: 'Tất cả loại tuyến' },
  { value: 'Daily', label: 'Daily' },
  { value: 'OT', label: 'OT' },
  { value: 'ShuttleBus', label: 'ShuttleBus' },
]

export function BookingsReportPage() {
  const [range, setRange] = useState<TimeRange>(() => buildTimeRange('month', dayjs().year(), dayjs().month() + 1))
  const [routeFilter, setRouteFilter] = useState('')
  const [vehicleFilter, setVehicleFilter] = useState('')
  const [rows, setRows] = useState<BookingSummaryRow[]>([])
  const [monthly, setMonthly] = useState<MonthlyBookingPoint[]>([])
  const [shares, setShares] = useState<RouteTypeShare[]>([])
  const [loading, setLoading] = useState(true)

  const load = useCallback(async () => {
    setLoading(true)
    const [bookings, mb, rs] = await Promise.all([
      reportApi.fetchBookingSummary(range),
      reportApi.fetchMonthlyBookings(range.year),
      reportApi.fetchRouteTypeShares(range),
    ])
    setRows(bookings)
    setMonthly(mb)
    setShares(rs)
    setLoading(false)
  }, [range])

  useEffect(() => {
    void load()
  }, [load])

  const vehicleOptions = useMemo(() => {
    const types = [...new Set(rows.map((r) => r.vehicleType))]
    return [{ value: '', label: 'Tất cả loại xe' }, ...types.map((t) => ({ value: t, label: t }))]
  }, [rows])

  const filtered = useMemo(
    () =>
      rows.filter(
        (r) =>
          (!routeFilter || r.routeType === routeFilter) &&
          (!vehicleFilter || r.vehicleType === vehicleFilter),
      ),
    [rows, routeFilter, vehicleFilter],
  )

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 12 }}>
        <Typography.Title level={3} style={{ marginTop: 0, marginBottom: 0 }}>
          Báo cáo booking
        </Typography.Title>
        <ExportButtons onExportExcel={() => reportApi.exportBookingsExcel(range.year)} />
      </div>
      <TimeRangeFilter value={range} onChange={setRange} />
      <Space wrap>
        <Select
          style={{ width: 180 }}
          value={routeFilter}
          options={routeTypeFilterOptions}
          onChange={setRouteFilter}
        />
        <Select
          style={{ width: 180 }}
          value={vehicleFilter}
          options={vehicleOptions}
          onChange={setVehicleFilter}
        />
      </Space>

      <BookingByMonthChart data={monthly} title="Xu hướng booking theo tháng" />
      <RouteTypePieChart data={shares} />

      <Card title={`Danh sách (${filtered.length})`}>
        <Table
          rowKey="id"
          loading={loading}
          dataSource={filtered}
          size="small"
          scroll={{ x: 900 }}
          columns={[
            { title: 'Mã', dataIndex: 'id', width: 120 },
            { title: 'Tuyến', dataIndex: 'routeName' },
            { title: 'Loại tuyến', dataIndex: 'routeType' },
            { title: 'User', dataIndex: 'userName' },
            { title: 'Loại xe', dataIndex: 'vehicleType' },
            { title: 'Ngày', dataIndex: 'tripDate' },
            { title: 'Trạng thái', dataIndex: 'status' },
            {
              title: 'Chi phí',
              dataIndex: 'costVnd',
              render: (v: number) => formatVnd(v),
            },
          ]}
        />
      </Card>
    </Space>
  )
}
