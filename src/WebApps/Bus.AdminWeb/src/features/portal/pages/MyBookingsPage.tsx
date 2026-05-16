import { App, Button, Space, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import * as bookingApi from '../api/bookingApi'
import type { BookingListItem } from '../api/bookingApi'
import { bookingStatusMeta, vehicleTypeLabel } from '../utils/labels'
import { apiErrorMessage } from '../../../shared/api/http'

export function MyBookingsPage() {
  const { message } = App.useApp()
  const [items, setItems] = useState<BookingListItem[]>([])
  const [loading, setLoading] = useState(true)

  const load = useCallback(async () => {
    setLoading(true)
    try {
      setItems(await bookingApi.listMyBookings())
    } catch (e) {
      message.error(apiErrorMessage(e, 'Không tải được danh sách'))
    } finally {
      setLoading(false)
    }
  }, [message])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Space direction="vertical" size="middle" style={{ width: '100%' }}>
      <Button onClick={() => void load()}>Làm mới</Button>
      <Table<BookingListItem>
        rowKey="id"
        loading={loading}
        dataSource={items}
        pagination={{ pageSize: 10 }}
        columns={[
          {
            title: 'Ngày đi',
            dataIndex: 'travelDate',
            width: 120,
            render: (d: string) => d,
          },
          {
            title: 'Loại xe',
            dataIndex: 'requestedVehicleType',
            width: 140,
            render: (v: BookingListItem['requestedVehicleType']) => vehicleTypeLabel(v),
          },
          {
            title: 'Số người',
            dataIndex: 'passengerCount',
            width: 90,
          },
          {
            title: 'Trạng thái',
            dataIndex: 'status',
            width: 130,
            render: (s: BookingListItem['status']) => {
              const m = bookingStatusMeta(s)
              return <Tag color={m.color}>{m.label}</Tag>
            },
          },
          {
            title: 'Tạo lúc',
            dataIndex: 'createdAt',
            width: 180,
            render: (v: string) => new Date(v).toLocaleString('vi-VN'),
          },
          {
            title: '',
            key: 'actions',
            width: 100,
            render: (_, row) => <Link to={`/portal/bookings/${row.id}`}>Chi tiết</Link>,
          },
        ]}
      />
    </Space>
  )
}
