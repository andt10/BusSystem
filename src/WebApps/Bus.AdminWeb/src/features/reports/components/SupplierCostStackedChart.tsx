import { Card } from 'antd'
import { useMemo } from 'react'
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
import type { SupplierMonthCost } from '../types/reportTypes'
import { formatVnd, monthLabel } from '../utils/timeRange'

const COLORS = ['#1677ff', '#52c41a', '#fa8c16', '#722ed1', '#eb2f96']

type Props = {
  data: SupplierMonthCost[]
  title?: string
}

export function SupplierCostStackedChart({
  data,
  title = 'Chi phí theo NCC (cột chồng)',
}: Props) {
  const { chartData, suppliers } = useMemo(() => {
    const supplierSet = [...new Set(data.map((d) => d.supplierName))]
    const months = [...new Set(data.map((d) => d.month))].sort((a, b) => a - b)
    const chartData = months.map((month) => {
      const row: Record<string, string | number> = {
        month,
        label: monthLabel(month),
      }
      for (const s of supplierSet) {
        row[s] = data.find((d) => d.month === month && d.supplierName === s)?.costVnd ?? 0
      }
      return row
    })
    return { chartData, suppliers: supplierSet }
  }, [data])

  return (
    <Card title={title}>
      <ResponsiveContainer width="100%" height={320}>
        <BarChart data={chartData} margin={{ top: 8, right: 16, left: 8, bottom: 0 }}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey="label" />
          <YAxis tickFormatter={(v) => `${Math.round(Number(v) / 1_000_000)}M`} />
          <Tooltip formatter={(v) => formatVnd(Number(v ?? 0)) as string} />
          <Legend />
          {suppliers.map((name, i) => (
            <Bar
              key={name}
              dataKey={name}
              stackId="cost"
              fill={COLORS[i % COLORS.length]}
              radius={i === suppliers.length - 1 ? [4, 4, 0, 0] : undefined}
            />
          ))}
        </BarChart>
      </ResponsiveContainer>
    </Card>
  )
}
