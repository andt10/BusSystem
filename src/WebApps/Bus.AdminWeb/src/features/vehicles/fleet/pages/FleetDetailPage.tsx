import { App, Descriptions, Space, Tabs, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import * as api from '../api/fleetApi'
import type { VehicleDto } from '../api/fleetApi'
import { MaintenanceAlertBadge } from '../components/MaintenanceAlertBadge'
import { MaintenanceTab } from '../components/MaintenanceTab'
import { UsageHistoryTab } from '../components/UsageHistoryTab'
import { apiErrorMessage } from '../../../../shared/api/http'

const statusColors: Record<api.VehicleStatus, string> = {
  0: 'green',
  1: 'gold',
  2: 'default',
}

export function FleetDetailPage() {
  const { id } = useParams<{ id: string }>()
  const { message } = App.useApp()
  const [vehicle, setVehicle] = useState<VehicleDto | null>(null)

  const load = useCallback(async () => {
    if (!id) return
    try {
      setVehicle(await api.getFleetVehicle(id))
    } catch (e) {
      message.error(apiErrorMessage(e))
    }
  }, [id, message])

  useEffect(() => {
    void load()
  }, [load])

  if (!id) return null
  if (!vehicle) return null

  return (
    <div>
      <Space style={{ marginBottom: 16 }}>
        <Link to="/vehicles">← Quay lại</Link>
        <h2 style={{ margin: 0 }}>{vehicle.plateNumber}</h2>
        <MaintenanceAlertBadge alert={vehicle.maintenanceAlert} nextDue={vehicle.nextMaintenanceDue} />
      </Space>

      <Tabs
        items={[
          {
            key: 'info',
            label: 'Thông tin',
            children: (
              <Descriptions bordered column={1} size="small">
                <Descriptions.Item label="Biển số">{vehicle.plateNumber}</Descriptions.Item>
                <Descriptions.Item label="Loại xe">{vehicle.categoryName}</Descriptions.Item>
                <Descriptions.Item label="NCC">{vehicle.supplierName}</Descriptions.Item>
                <Descriptions.Item label="Năm SX">{vehicle.yearOfManufacture}</Descriptions.Item>
                <Descriptions.Item label="Sức chứa">{vehicle.capacity}</Descriptions.Item>
                <Descriptions.Item label="Trạng thái">
                  <Tag color={statusColors[vehicle.status]}>
                    {api.vehicleStatusLabels[vehicle.status]}
                  </Tag>
                </Descriptions.Item>
                <Descriptions.Item label="Tiện ích">
                  {vehicle.featureNames.length > 0 ? vehicle.featureNames.join(', ') : '—'}
                </Descriptions.Item>
                <Descriptions.Item label="Bảo dưỡng gần nhất">
                  {vehicle.lastMaintenanceDate ?? '—'}
                </Descriptions.Item>
                <Descriptions.Item label="Hạn bảo dưỡng tiếp theo">
                  {vehicle.nextMaintenanceDue ?? '—'}
                </Descriptions.Item>
              </Descriptions>
            ),
          },
          {
            key: 'maintenance',
            label: 'Bảo dưỡng',
            children: <MaintenanceTab vehicleId={id} onChanged={() => void load()} />,
          },
          {
            key: 'usage',
            label: 'Lịch sử sử dụng',
            children: <UsageHistoryTab vehicleId={id} />,
          },
        ]}
      />
    </div>
  )
}
