import { Card } from 'antd'
import { Cell, Legend, Pie, PieChart, ResponsiveContainer, Tooltip } from 'recharts'
import type { RouteTypeShare } from '../types/reportTypes'

const COLORS = ['#1677ff', '#52c41a', '#fa8c16', '#eb2f96']

type Props = {
  data: RouteTypeShare[]
  title?: string
}

export function RouteTypePieChart({ data, title = 'Phân bổ booking theo loại tuyến' }: Props) {
  return (
    <Card title={title}>
      <ResponsiveContainer width="100%" height={300}>
        <PieChart>
          <Pie
            data={data}
            dataKey="count"
            nameKey="routeType"
            cx="50%"
            cy="50%"
            outerRadius={100}
            label={({ name, percent }) =>
              `${name ?? ''} ${((percent ?? 0) * 100).toFixed(0)}%`
            }
          >
            {data.map((_, i) => (
              <Cell key={i} fill={COLORS[i % COLORS.length]} />
            ))}
          </Pie>
          <Tooltip />
          <Legend />
        </PieChart>
      </ResponsiveContainer>
    </Card>
  )
}
