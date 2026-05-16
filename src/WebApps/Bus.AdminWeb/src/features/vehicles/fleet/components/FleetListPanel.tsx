import { Space, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import * as api from '../api/fleetApi'
import type { VehicleDto } from '../api/fleetApi'
import { MaintenanceAlertBadge } from './MaintenanceAlertBadge'

const statusColors: Record<api.VehicleStatus, string> = {
  0: 'green',
  1: 'gold',
  2: 'default',
}

export function FleetListPanel() {
  const [fleet, setFleet] = useState<VehicleDto[]>([])

  const load = useCallback(async () => {
    setFleet(await api.listFleet())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <Table
      rowKey="id"
      dataSource={fleet}
      columns={[
        {
          title: 'Biển số',
          dataIndex: 'plateNumber',
          render: (plate: string, row: VehicleDto) => (
            <Space>
              <Link to={`/vehicles/fleet/${row.id}`}>{plate}</Link>
              <MaintenanceAlertBadge alert={row.maintenanceAlert} nextDue={row.nextMaintenanceDue} />
            </Space>
          ),
        },
        { title: 'Loại xe', dataIndex: 'categoryName' },
        { title: 'NCC', dataIndex: 'supplierName' },
        { title: 'Năm SX', dataIndex: 'yearOfManufacture' },
        {
          title: 'Trạng thái',
          dataIndex: 'status',
          render: (s: api.VehicleStatus) => (
            <Tag color={statusColors[s]}>{api.vehicleStatusLabels[s]}</Tag>
          ),
        },
        { title: 'Hạn BD', dataIndex: 'nextMaintenanceDue' },
      ]}
    />
  )
}
