import { DownloadOutlined, ReloadOutlined } from '@ant-design/icons'
import { App, Button, Card, DatePicker, Select, Space, Table, Tag, Typography } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useCallback, useEffect, useMemo, useState } from 'react'
import type { BookingStatus } from '../../api/bookingApi'
import * as api from '../api/usageHistoryApi'
import type { UsageHistoryItem } from '../api/usageHistoryApi'
import { apiErrorMessage } from '../../../../shared/api/http'

const statusOptions: { value: BookingStatus; label: string }[] = [
  { value: 'Pending', label: 'Chờ xử lý' },
  { value: 'Confirmed', label: 'Đã xác nhận' },
  { value: 'InProgress', label: 'Đang chạy' },
  { value: 'Completed', label: 'Hoàn thành' },
  { value: 'Cancelled', label: 'Đã hủy' },
]

const statusColor: Record<BookingStatus, string> = {
  Pending: 'gold',
  Confirmed: 'blue',
  InProgress: 'processing',
  Completed: 'green',
  Cancelled: 'default',
}

const vehicleTypeLabel: Record<number, string> = {
  0: 'StandardBus',
  1: 'MiniBus',
  2: 'Van',
}

export function UsageHistoryPage() {
  const { message } = App.useApp()
  const [month, setMonth] = useState<Dayjs>(dayjs())
  const [status, setStatus] = useState<BookingStatus | undefined>()
  const [rows, setRows] = useState<UsageHistoryItem[]>([])
  const [loading, setLoading] = useState(false)
  const [exporting, setExporting] = useState<'xlsx' | 'pdf' | null>(null)

  const filters = useMemo(
    () => ({
      year: month.year(),
      month: month.month() + 1,
      status,
    }),
    [month, status],
  )

  const load = useCallback(async () => {
    setLoading(true)
    try {
      setRows(await api.listUsageHistory(filters))
    } catch (err) {
      message.error(apiErrorMessage(err, 'Không tải được lịch sử'))
    } finally {
      setLoading(false)
    }
  }, [filters, message])

  useEffect(() => {
    void load()
  }, [load])

  const handleExport = async (format: 'xlsx' | 'pdf') => {
    setExporting(format)
    try {
      await api.exportUsageHistory(format, filters)
      message.success(format === 'pdf' ? 'Đã xuất PDF' : 'Đã xuất Excel')
    } catch (err) {
      message.error(apiErrorMessage(err, 'Xuất file thất bại'))
    } finally {
      setExporting(null)
    }
  }

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="large">
      <div>
        <Typography.Title level={3} style={{ marginBottom: 4 }}>
          Lịch sử sử dụng xe
        </Typography.Title>
        <Typography.Text type="secondary">
          Các chuyến đã đặt theo tài khoản của bạn. Dữ liệu demo có sẵn cho user{' '}
          <Typography.Text code>11111111-1111-1111-1111-111111111101</Typography.Text>.
        </Typography.Text>
      </div>

      <Card>
        <Space wrap style={{ marginBottom: 16 }}>
          <DatePicker
            picker="month"
            value={month}
            onChange={(v) => v && setMonth(v)}
            allowClear={false}
          />
          <Select
            allowClear
            placeholder="Trạng thái"
            style={{ minWidth: 160 }}
            options={statusOptions}
            value={status}
            onChange={(v) => setStatus(v)}
          />
          <Button icon={<ReloadOutlined />} onClick={() => void load()} loading={loading}>
            Làm mới
          </Button>
          <Button
            icon={<DownloadOutlined />}
            loading={exporting === 'xlsx'}
            onClick={() => void handleExport('xlsx')}
          >
            Xuất Excel
          </Button>
          <Button
            icon={<DownloadOutlined />}
            loading={exporting === 'pdf'}
            onClick={() => void handleExport('pdf')}
          >
            Xuất PDF
          </Button>
        </Space>

        <Table<UsageHistoryItem>
          rowKey="id"
          loading={loading}
          dataSource={rows}
          pagination={{ pageSize: 10, showSizeChanger: true }}
          locale={{ emptyText: 'Chưa có chuyến trong kỳ đã chọn' }}
          columns={[
            {
              title: 'Ngày đi',
              dataIndex: 'tripDate',
              render: (v: string) => dayjs(v).format('DD/MM/YYYY'),
            },
            { title: 'Tuyến', dataIndex: 'routeName' },
            { title: 'Loại tuyến', dataIndex: 'routeType', width: 110 },
            {
              title: 'Trạng thái',
              dataIndex: 'status',
              width: 130,
              render: (s: BookingStatus) => (
                <Tag color={statusColor[s]}>{statusOptions.find((o) => o.value === s)?.label ?? s}</Tag>
              ),
            },
            {
              title: 'Loại xe',
              dataIndex: 'requestedVehicleType',
              width: 110,
              render: (v: number) => vehicleTypeLabel[v] ?? String(v),
            },
            { title: 'Biển số', dataIndex: 'assignedVehiclePlate', width: 100 },
            { title: 'Tài xế', dataIndex: 'driverName' },
            { title: 'Số khách', dataIndex: 'passengerCount', width: 90 },
            {
              title: 'Giá (VND)',
              dataIndex: 'priceVnd',
              align: 'right',
              render: (v: number | null) => (v != null ? v.toLocaleString('vi-VN') : '—'),
            },
          ]}
        />
      </Card>
    </Space>
  )
}
