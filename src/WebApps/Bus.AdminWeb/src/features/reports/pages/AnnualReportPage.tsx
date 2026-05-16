import { Card, DatePicker, Space, Table, Typography } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import {
  CartesianGrid,
  Legend,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { AnnualDualAxisChart } from '../components/AnnualDualAxisChart'
import { ExportButtons } from '../components/ExportButtons'
import * as reportApi from '../api/reportApi'
import type { AnnualSummary } from '../types/reportTypes'
import { formatVnd } from '../utils/timeRange'

export function AnnualReportPage() {
  const [year, setYear] = useState(dayjs().year())
  const [summary, setSummary] = useState<AnnualSummary | null>(null)
  const [loading, setLoading] = useState(true)

  const load = useCallback(async () => {
    setLoading(true)
    setSummary(await reportApi.fetchAnnualSummary(year))
    setLoading(false)
  }, [year])

  useEffect(() => {
    void load()
  }, [load])

  const comparisonLineData =
    summary?.currentYearMonths.map((m, i) => ({
      label: m.label,
      bookingsCurrent: m.bookings,
      bookingsPrevious: summary.previousYearMonths[i]?.bookings ?? 0,
      costCurrent: m.costVnd,
      costPrevious: summary.previousYearMonths[i]?.costVnd ?? 0,
    })) ?? []

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 12 }}>
        <Typography.Title level={3} style={{ marginTop: 0, marginBottom: 0 }}>
          Báo cáo năm — so sánh {year} vs {year - 1}
        </Typography.Title>
        <ExportButtons onExportPdf={() => reportApi.exportAnnualPdf(year)} pdfLabel="Xuất PDF" />
      </div>
      <DatePicker
        picker="year"
        value={dayjs(`${year}-01-01`)}
        onChange={(d) => d && setYear(d.year())}
        allowClear={false}
      />

      {summary && <AnnualDualAxisChart data={summary.currentYearMonths} />}

      <Card title="So sánh booking năm này / năm trước">
        <ResponsiveContainer width="100%" height={300}>
          <LineChart data={comparisonLineData}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="label" />
            <YAxis />
            <Tooltip />
            <Legend />
            <Line dataKey="bookingsCurrent" name={`Booking ${year}`} stroke="#1677ff" />
            <Line
              dataKey="bookingsPrevious"
              name={`Booking ${year - 1}`}
              stroke="#fa8c16"
              strokeDasharray="4 4"
            />
          </LineChart>
        </ResponsiveContainer>
      </Card>

      <Card title={`Chi tiết ${year}`}>
        <Table
          loading={loading}
          rowKey="month"
          dataSource={summary?.currentYearMonths ?? []}
          size="small"
          pagination={false}
          columns={[
            { title: 'Tháng', dataIndex: 'label' },
            { title: 'Booking', dataIndex: 'bookings' },
            {
              title: 'Chi phí',
              dataIndex: 'costVnd',
              render: (v: number) => formatVnd(v),
            },
            {
              title: `Booking ${year - 1}`,
              render: (_, __, index) => summary?.previousYearMonths[index]?.bookings ?? '—',
            },
            {
              title: `Chi phí ${year - 1}`,
              render: (_, __, index) => {
                const v = summary?.previousYearMonths[index]?.costVnd
                return v != null ? formatVnd(v) : '—'
              },
            },
          ]}
        />
      </Card>
    </Space>
  )
}
