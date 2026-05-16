import { Card } from 'antd'
import {
  Bar,
  CartesianGrid,
  ComposedChart,
  Legend,
  Line,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import type { AnnualMonthPoint } from '../types/reportTypes'
import { formatVnd } from '../utils/timeRange'

type Props = {
  data: AnnualMonthPoint[]
  title?: string
}

export function AnnualDualAxisChart({
  data,
  title = 'Booking vs chi phí theo tháng',
}: Props) {
  return (
    <Card title={title}>
      <ResponsiveContainer width="100%" height={360}>
        <ComposedChart data={data} margin={{ top: 8, right: 24, left: 8, bottom: 0 }}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey="label" />
          <YAxis yAxisId="left" allowDecimals={false} />
          <YAxis
            yAxisId="right"
            orientation="right"
            tickFormatter={(v) => `${Math.round(Number(v) / 1_000_000)}M`}
          />
          <Tooltip
            formatter={(value, name) =>
              (name === 'costVnd'
                ? formatVnd(Number(value ?? 0))
                : String(value ?? '')) as string
            }
          />
          <Legend />
          <Bar yAxisId="left" dataKey="bookings" name="Booking" fill="#1677ff" radius={[4, 4, 0, 0]} />
          <Line
            yAxisId="right"
            type="monotone"
            dataKey="costVnd"
            name="Chi phí"
            stroke="#fa8c16"
            strokeWidth={2}
            dot={false}
          />
        </ComposedChart>
      </ResponsiveContainer>
    </Card>
  )
}
