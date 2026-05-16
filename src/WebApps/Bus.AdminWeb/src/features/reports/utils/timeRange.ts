import dayjs from 'dayjs'
import type { TimeRange, TimeRangePreset } from '../types/reportTypes'

const MONTH_LABELS = [
  'T1',
  'T2',
  'T3',
  'T4',
  'T5',
  'T6',
  'T7',
  'T8',
  'T9',
  'T10',
  'T11',
  'T12',
]

export function monthLabel(month: number): string {
  return MONTH_LABELS[month - 1] ?? `T${month}`
}

export function buildTimeRange(
  preset: TimeRangePreset,
  year: number,
  month = dayjs().month() + 1,
  quarter = Math.ceil((dayjs().month() + 1) / 3),
): TimeRange {
  if (preset === 'month') {
    const start = dayjs(`${year}-${month}-01`)
    return {
      preset,
      year,
      month,
      from: start.startOf('month').format('YYYY-MM-DD'),
      to: start.endOf('month').format('YYYY-MM-DD'),
    }
  }
  if (preset === 'quarter') {
    const startMonth = (quarter - 1) * 3 + 1
    const start = dayjs(`${year}-${startMonth}-01`)
    return {
      preset,
      year,
      quarter,
      from: start.startOf('month').format('YYYY-MM-DD'),
      to: start.add(2, 'month').endOf('month').format('YYYY-MM-DD'),
    }
  }
  return {
    preset,
    year,
    from: dayjs(`${year}-01-01`).format('YYYY-MM-DD'),
    to: dayjs(`${year}-12-31`).format('YYYY-MM-DD'),
  }
}

export function formatVnd(value: number): string {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value)
}
