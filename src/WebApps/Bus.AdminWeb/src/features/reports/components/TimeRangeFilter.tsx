import { DatePicker, Segmented, Select, Space, Typography } from 'antd'
import dayjs from 'dayjs'
import type { TimeRange, TimeRangePreset } from '../types/reportTypes'
import { buildTimeRange } from '../utils/timeRange'

type Props = {
  value: TimeRange
  onChange: (range: TimeRange) => void
}

export function TimeRangeFilter({ value, onChange }: Props) {
  const setPreset = (preset: TimeRangePreset) => {
    onChange(buildTimeRange(preset, value.year, value.month, value.quarter))
  }

  return (
    <Space wrap align="center">
      <Typography.Text type="secondary">Khoảng thời gian:</Typography.Text>
      <Segmented
        value={value.preset}
        options={[
          { label: 'Tháng', value: 'month' },
          { label: 'Quý', value: 'quarter' },
          { label: 'Năm', value: 'year' },
        ]}
        onChange={(v) => setPreset(v as TimeRangePreset)}
      />
      <DatePicker
        picker="year"
        value={dayjs(`${value.year}-01-01`)}
        onChange={(d) => {
          if (!d) return
          onChange(buildTimeRange(value.preset, d.year(), value.month, value.quarter))
        }}
        allowClear={false}
      />
      {value.preset === 'month' && (
        <Select
          style={{ width: 100 }}
          value={value.month ?? dayjs().month() + 1}
          options={Array.from({ length: 12 }, (_, i) => ({
            value: i + 1,
            label: `Tháng ${i + 1}`,
          }))}
          onChange={(month) => onChange(buildTimeRange('month', value.year, month))}
        />
      )}
      {value.preset === 'quarter' && (
        <Select
          style={{ width: 120 }}
          value={value.quarter ?? 1}
          options={[
            { value: 1, label: 'Quý 1' },
            { value: 2, label: 'Quý 2' },
            { value: 3, label: 'Quý 3' },
            { value: 4, label: 'Quý 4' },
          ]}
          onChange={(quarter) => onChange(buildTimeRange('quarter', value.year, undefined, quarter))}
        />
      )}
      <Typography.Text type="secondary">
        {value.from} → {value.to}
      </Typography.Text>
    </Space>
  )
}
