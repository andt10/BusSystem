import { Alert, Card, Space, Table, Typography } from 'antd'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import * as reportApi from '../api/reportApi'
import { ExportButtons } from '../components/ExportButtons'
import { TimeRangeFilter } from '../components/TimeRangeFilter'
import type { TimeRange, VehicleUsageRow } from '../types/reportTypes'
import { buildTimeRange } from '../utils/timeRange'

export function VehicleUsageReportPage() {
  const [range, setRange] = useState<TimeRange>(() =>
    buildTimeRange('quarter', dayjs().year(), undefined, Math.ceil((dayjs().month() + 1) / 3)),
  )
  const [rows, setRows] = useState<VehicleUsageRow[]>([])
  const [loading, setLoading] = useState(true)

  const load = useCallback(async () => {
    setLoading(true)
    setRows(await reportApi.fetchVehicleUsage(range))
    setLoading(false)
  }, [range])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 12 }}>
        <Typography.Title level={3} style={{ marginTop: 0, marginBottom: 0 }}>
          Báo cáo sử dụng xe
        </Typography.Title>
        <ExportButtons
          onExportExcel={() => reportApi.exportVehicleUsageExcel(range.from, range.to)}
        />
      </div>
      <TimeRangeFilter value={range} onChange={setRange} />
      <Alert type="info" showIcon message="Dữ liệu từ GET /gw/reports/vehicle-usage (fallback mock nếu API chưa có)." />

      <Card title="Số chuyến theo xe">
        <ResponsiveContainer width="100%" height={280}>
          <BarChart data={rows} layout="vertical" margin={{ left: 24 }}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis type="number" allowDecimals={false} />
            <YAxis type="category" dataKey="plateNumber" width={90} />
            <Tooltip />
            <Legend />
            <Bar dataKey="tripCount" name="Số chuyến" fill="#1677ff" />
          </BarChart>
        </ResponsiveContainer>
      </Card>

      <Card title="Chi tiết">
        <Table
          rowKey="vehicleId"
          loading={loading}
          dataSource={rows}
          size="small"
          columns={[
            { title: 'Biển số', dataIndex: 'plateNumber' },
            { title: 'Loại xe', dataIndex: 'categoryName' },
            { title: 'Số chuyến', dataIndex: 'tripCount', sorter: (a, b) => a.tripCount - b.tripCount },
            { title: 'Tổng km', dataIndex: 'totalKm' },
            {
              title: 'Công suất %',
              dataIndex: 'utilizationPercent',
              render: (v: number) => `${v}%`,
            },
          ]}
        />
      </Card>
    </Space>
  )
}
