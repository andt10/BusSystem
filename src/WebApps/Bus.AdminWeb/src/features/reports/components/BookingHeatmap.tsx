import { Card, Tooltip, Typography } from 'antd'
import { Fragment } from 'react'
import type { BookingHeatmapCell } from '../types/reportTypes'

const DAY_LABELS = ['CN', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7']

type Props = {
  data: BookingHeatmapCell[]
  title?: string
}

function colorForCount(count: number, max: number): string {
  if (max <= 0) return '#f5f5f5'
  const t = count / max
  if (t < 0.2) return '#e6f4ff'
  if (t < 0.4) return '#91caff'
  if (t < 0.6) return '#4096ff'
  if (t < 0.8) return '#0958d9'
  return '#002c8c'
}

export function BookingHeatmap({ data, title = 'Mật độ đặt xe (ngày × giờ)' }: Props) {
  const hours = [...new Set(data.map((c) => c.hour))].sort((a, b) => a - b)
  const max = Math.max(...data.map((c) => c.count), 1)

  const getCount = (day: number, hour: number) =>
    data.find((c) => c.dayOfWeek === day && c.hour === hour)?.count ?? 0

  return (
    <Card title={title}>
      <div style={{ overflowX: 'auto' }}>
        <div
          style={{
            display: 'grid',
            gridTemplateColumns: `48px repeat(${hours.length}, minmax(36px, 1fr))`,
            gap: 4,
            minWidth: 520,
          }}
        >
          <div />
          {hours.map((h) => (
            <Typography.Text
              key={`h-${h}`}
              type="secondary"
              style={{ fontSize: 11, textAlign: 'center' }}
            >
              {h}h
            </Typography.Text>
          ))}
          {DAY_LABELS.map((dayLabel, day) => (
            <Fragment key={day}>
              <Typography.Text style={{ fontSize: 12, alignSelf: 'center' }}>
                {dayLabel}
              </Typography.Text>
              {hours.map((hour) => {
                const count = getCount(day, hour)
                return (
                  <Tooltip key={`${day}-${hour}`} title={`${dayLabel} ${hour}:00 — ${count} booking`}>
                    <div
                      style={{
                        height: 28,
                        borderRadius: 4,
                        background: colorForCount(count, max),
                        border: '1px solid rgba(0,0,0,0.04)',
                      }}
                    />
                  </Tooltip>
                )
              })}
            </Fragment>
          ))}
        </div>
      </div>
      <Typography.Paragraph type="secondary" style={{ marginTop: 12, marginBottom: 0, fontSize: 12 }}>
        Đậm hơn = nhiều booking hơn trong khung giờ đó.
      </Typography.Paragraph>
    </Card>
  )
}
