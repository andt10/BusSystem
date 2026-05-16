import { Card } from 'antd'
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
import type { MonthlyCostPoint } from '../types/reportTypes'
import { formatVnd } from '../utils/timeRange'

type Props = {
  data: MonthlyCostPoint[]
  title?: string
}

export function CostComparisonChart({
  data,
  title = 'Chi phí theo tháng (so với năm trước)',
}: Props) {
  return (
    <Card title={title}>
      <ResponsiveContainer width="100%" height={320}>
        <LineChart data={data} margin={{ top: 8, right: 16, left: 8, bottom: 0 }}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey="label" />
          <YAxis tickFormatter={(v) => `${Math.round(Number(v) / 1_000_000)}M`} />
          <Tooltip formatter={(v) => formatVnd(Number(v ?? 0)) as string} />
          <Legend />
          <Line
            type="monotone"
            dataKey="costVnd"
            name="Năm hiện tại"
            stroke="#1677ff"
            strokeWidth={2}
            dot={false}
          />
          <Line
            type="monotone"
            dataKey="previousYearCostVnd"
            name="Năm trước"
            stroke="#fa8c16"
            strokeWidth={2}
            strokeDasharray="5 5"
            dot={false}
          />
        </LineChart>
      </ResponsiveContainer>
    </Card>
  )
}
