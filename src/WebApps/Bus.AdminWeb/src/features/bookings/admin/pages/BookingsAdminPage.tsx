import { App, Button, Select, Space, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { AssignBookingModal } from '../components/AssignBookingModal'
import * as api from '../api/bookingsAdminApi'
import type { BookingDto, BookingStatus } from '../api/bookingsAdminApi'
import { apiErrorMessage } from '../../../../shared/api/http'

const statusColors: Record<BookingStatus, string> = {
  0: 'gold',
  1: 'blue',
  2: 'cyan',
  3: 'green',
  4: 'default',
}

export function BookingsAdminPage() {
  const { message } = App.useApp()
  const [rows, setRows] = useState<BookingDto[]>([])
  const [status, setStatus] = useState<BookingStatus | undefined>()
  const [assignTarget, setAssignTarget] = useState<BookingDto | null>(null)

  const load = useCallback(async () => {
    setRows(await api.listAdminBookings({ status }))
  }, [status])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <div>
      <Space style={{ marginBottom: 16 }}>
        <Select
          allowClear
          placeholder="Trạng thái"
          style={{ width: 180 }}
          value={status}
          onChange={setStatus}
          options={Object.entries(api.bookingStatusLabels).map(([value, label]) => ({
            value: Number(value) as BookingStatus,
            label,
          }))}
        />
      </Space>

      <Table
        rowKey="id"
        dataSource={rows}
        columns={[
          { title: 'Ngày đi', dataIndex: 'travelDate' },
          { title: 'Route', dataIndex: 'routeId', render: (v: string) => v.slice(0, 8) },
          {
            title: 'Trạng thái',
            dataIndex: 'status',
            render: (s: BookingStatus) => (
              <Tag color={statusColors[s]}>{api.bookingStatusLabels[s]}</Tag>
            ),
          },
          { title: 'Khách', dataIndex: 'passengerCount' },
          {
            title: 'Xe / TX',
            render: (_, r) =>
              `${r.vehicleId ? r.vehicleId.slice(0, 6) : '—'} / ${r.driverId ? r.driverId.slice(0, 6) : '—'}`,
          },
          {
            title: '',
            width: 220,
            render: (_, row) => (
              <Space>
                <Button size="small" onClick={() => setAssignTarget(row)}>
                  Phân công
                </Button>
                <Button
                  size="small"
                  disabled={row.status === 3 || row.status === 4}
                  onClick={async () => {
                    try {
                      await api.completeBooking(row.id)
                      message.success('Đã hoàn thành')
                      await load()
                    } catch (e) {
                      message.error(apiErrorMessage(e))
                    }
                  }}
                >
                  Hoàn thành
                </Button>
              </Space>
            ),
          },
        ]}
      />

      <AssignBookingModal
        booking={assignTarget}
        open={assignTarget !== null}
        onClose={() => setAssignTarget(null)}
        onSuccess={() => void load()}
      />
    </div>
  )
}
