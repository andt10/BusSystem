import { App, DatePicker, Select, Space, Table } from 'antd'
import type { Dayjs } from 'dayjs'
import { useCallback, useEffect, useState } from 'react'
import * as usageApi from '../../fleet/api/usageApi'
import * as fleetApi from '../../fleet/api/fleetApi'
import type { VehicleUsageLogDto } from '../../fleet/api/usageApi'
import type { VehicleDto } from '../../fleet/api/fleetApi'
import { apiErrorMessage } from '../../../../shared/api/http'

export function VehicleUsagePage() {
  const { message } = App.useApp()
  const [vehicles, setVehicles] = useState<VehicleDto[]>([])
  const [rows, setRows] = useState<VehicleUsageLogDto[]>([])
  const [summary, setSummary] = useState<usageApi.VehicleUsageSummaryDto[]>([])
  const [vehicleId, setVehicleId] = useState<string | undefined>()
  const [range, setRange] = useState<[Dayjs | null, Dayjs | null] | null>(null)

  const load = useCallback(async () => {
    try {
      const [v, s] = await Promise.all([fleetApi.listFleet(), usageApi.getUsageSummary()])
      setVehicles(v)
      setSummary(s)
      setRows(
        await usageApi.listAllUsageLogs({
          vehicleId,
          fromDate: range?.[0]?.format('YYYY-MM-DD'),
          toDate: range?.[1]?.format('YYYY-MM-DD'),
        }),
      )
    } catch (e) {
      message.error(apiErrorMessage(e))
    }
  }, [vehicleId, range, message])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <div>
      <Space wrap style={{ marginBottom: 16 }}>
        <Select
          allowClear
          placeholder="Lọc theo xe"
          style={{ width: 220 }}
          value={vehicleId}
          onChange={setVehicleId}
          options={vehicles.map((v) => ({ value: v.id, label: v.plateNumber }))}
        />
        <DatePicker.RangePicker value={range} onChange={setRange} />
      </Space>

      <Table
        size="small"
        style={{ marginBottom: 24 }}
        rowKey="vehicleId"
        title={() => 'Tổng hợp theo xe'}
        dataSource={summary}
        pagination={false}
        columns={[
          { title: 'Biển số', dataIndex: 'plateNumber' },
          { title: 'Số chuyến', dataIndex: 'tripCount' },
          { title: 'Tổng km', dataIndex: 'totalDistanceKm' },
        ]}
      />

      <Table
        rowKey="id"
        dataSource={rows}
        columns={[
          { title: 'Ngày', dataIndex: 'usageDate' },
          {
            title: 'Xe',
            dataIndex: 'vehicleId',
            render: (id: string) => vehicles.find((v) => v.id === id)?.plateNumber ?? id.slice(0, 8),
          },
          { title: 'Booking', dataIndex: 'bookingId', render: (v: string) => v.slice(0, 8) },
          { title: 'Km', dataIndex: 'distanceKm' },
          { title: 'Ghi chú', dataIndex: 'notes', ellipsis: true },
        ]}
      />
    </div>
  )
}
