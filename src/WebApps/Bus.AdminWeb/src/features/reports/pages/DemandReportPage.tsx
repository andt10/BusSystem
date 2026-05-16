import { Card, DatePicker, Select, Space, Table, Typography } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useMemo, useState } from 'react'
import {
  Bar,
  BarChart,
  CartesianGrid,
  Legend,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import * as reportApi from '../api/reportApi'
import type { VehicleTypeDemandRow } from '../types/reportTypes'
import { monthLabel } from '../utils/timeRange'

export function DemandReportPage() {
  const [year, setYear] = useState(dayjs().year())
  const [season, setSeason] = useState<string>('')
  const [rows, setRows] = useState<VehicleTypeDemandRow[]>([])
  const [loading, setLoading] = useState(true)

  const load = useCallback(async () => {
    setLoading(true)
    setRows(await reportApi.fetchVehicleTypeDemand(year))
    setLoading(false)
  }, [year])

  useEffect(() => {
    void load()
  }, [load])

  const filtered = useMemo(
    () => rows.filter((r) => !season || r.season === season),
    [rows, season],
  )

  const chartData = useMemo(() => {
    const types = [...new Set(filtered.map((r) => r.vehicleType))]
    const months = [...new Set(filtered.map((r) => r.month))].sort((a, b) => a - b)
    return months.map((month) => {
      const point: Record<string, string | number> = { label: monthLabel(month), month }
      for (const t of types) {
        point[t] = filtered.find((r) => r.month === month && r.vehicleType === t)?.requestCount ?? 0
      }
      return point
    })
  }, [filtered])

  const types = [...new Set(filtered.map((r) => r.vehicleType))]
  const colors = ['#1677ff', '#52c41a', '#fa8c16', '#722ed1', '#eb2f96']

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <Typography.Title level={3} style={{ marginTop: 0 }}>
        Nhu cầu loại xe
      </Typography.Title>
      <Space wrap>
        <DatePicker
          picker="year"
          value={dayjs(`${year}-01-01`)}
          onChange={(d) => d && setYear(d.year())}
          allowClear={false}
        />
        <Select
          style={{ width: 140 }}
          value={season}
          onChange={setSeason}
          options={[
            { value: '', label: 'Cả năm' },
            { value: 'Q1', label: 'Q1' },
            { value: 'Q2', label: 'Q2' },
            { value: 'Q3', label: 'Q3' },
            { value: 'Q4', label: 'Q4' },
          ]}
        />
      </Space>

      <Card title="Yêu cầu theo loại xe (theo tháng)">
        <ResponsiveContainer width="100%" height={340}>
          <BarChart data={chartData}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="label" />
            <YAxis allowDecimals={false} />
            <Tooltip />
            <Legend />
            {types.map((t, i) => (
              <Bar key={t} dataKey={t} fill={colors[i % colors.length]} />
            ))}
          </BarChart>
        </ResponsiveContainer>
      </Card>

      <Card title="Chi tiết">
        <Table
          loading={loading}
          rowKey={(r) => `${r.vehicleType}-${r.month}`}
          dataSource={filtered}
          size="small"
          columns={[
            { title: 'Loại xe', dataIndex: 'vehicleType' },
            { title: 'Tháng', dataIndex: 'month', render: (m: number) => monthLabel(m) },
            { title: 'Mùa', dataIndex: 'season' },
            { title: 'Yêu cầu', dataIndex: 'requestCount' },
            { title: 'Đáp ứng', dataIndex: 'fulfilledCount' },
            {
              title: 'Tỷ lệ',
              render: (_, r) =>
                r.requestCount > 0
                  ? `${Math.round((r.fulfilledCount / r.requestCount) * 100)}%`
                  : '—',
            },
          ]}
        />
      </Card>
    </Space>
  )
}
