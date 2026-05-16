import { App, Table } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/usageApi'
import type { VehicleUsageLogDto } from '../api/usageApi'
import { apiErrorMessage } from '../../../../shared/api/http'

type Props = {
  vehicleId: string
}

export function UsageHistoryTab({ vehicleId }: Props) {
  const { message } = App.useApp()
  const [rows, setRows] = useState<VehicleUsageLogDto[]>([])

  const load = useCallback(async () => {
    try {
      setRows(await api.listVehicleUsageLog(vehicleId))
    } catch (e) {
      message.error(apiErrorMessage(e))
    }
  }, [vehicleId, message])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Table
      rowKey="id"
      dataSource={rows}
      pagination={{ pageSize: 10 }}
      columns={[
        { title: 'Ngày', dataIndex: 'usageDate' },
        { title: 'Booking', dataIndex: 'bookingId', render: (v: string) => v.slice(0, 8) },
        { title: 'Km', dataIndex: 'distanceKm' },
        { title: 'Tài xế', dataIndex: 'driverId', render: (v: string | null) => (v ? v.slice(0, 8) : '—') },
        { title: 'Ghi chú', dataIndex: 'notes', ellipsis: true },
      ]}
    />
  )
}
