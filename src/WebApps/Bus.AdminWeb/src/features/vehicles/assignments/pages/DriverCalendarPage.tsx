import { App, Calendar, Select, Space, Tag } from 'antd'
import type { Dayjs } from 'dayjs'
import dayjs from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import * as assignmentApi from '../api/assignmentApi'
import * as driverApi from '../../drivers/api/driverApi'
import type { TripAssignmentDto } from '../api/assignmentApi'
import type { DriverDto } from '../../drivers/api/driverApi'
import { apiErrorMessage } from '../../../../shared/api/http'

export function DriverCalendarPage() {
  const { message } = App.useApp()
  const [drivers, setDrivers] = useState<DriverDto[]>([])
  const [driverId, setDriverId] = useState<string | undefined>()
  const [assignments, setAssignments] = useState<TripAssignmentDto[]>([])
  const [month, setMonth] = useState(dayjs())

  const load = useCallback(async () => {
    try {
      const from = month.startOf('month').format('YYYY-MM-DD')
      const to = month.endOf('month').format('YYYY-MM-DD')
      const [d, a] = await Promise.all([
        driverApi.listDrivers(),
        assignmentApi.listAssignments(from, to, driverId),
      ])
      setDrivers(d)
      setAssignments(a)
    } catch (e) {
      message.error(apiErrorMessage(e))
    }
  }, [month, driverId, message])

  useEffect(() => {
    void load()
  }, [load])

  const byDate = assignments.reduce<Record<string, TripAssignmentDto[]>>((acc, item) => {
    const key = item.travelDate
    acc[key] = acc[key] ? [...acc[key], item] : [item]
    return acc
  }, {})

  return (
    <div>
      <Space style={{ marginBottom: 16 }}>
        <Select
          allowClear
          placeholder="Lọc tài xế"
          style={{ width: 240 }}
          value={driverId}
          onChange={setDriverId}
          options={drivers.map((d) => ({ value: d.id, label: d.fullName }))}
        />
      </Space>

      <Calendar
        value={month}
        onPanelChange={(v: Dayjs) => setMonth(v)}
        cellRender={(date) => {
          const key = date.format('YYYY-MM-DD')
          const items = byDate[key] ?? []
          if (items.length === 0) return null
          return (
            <ul style={{ listStyle: 'none', padding: 0, margin: 0 }}>
              {items.map((a) => (
                <li key={a.id}>
                  <Tag color="blue">{a.bookingId.slice(0, 6)}</Tag>
                </li>
              ))}
            </ul>
          )
        }}
      />
    </div>
  )
}
