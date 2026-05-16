import { Tag } from 'antd'
import type { VehicleStatus } from '../../api/fleetApi'

const labels: Record<VehicleStatus, { text: string; color: string }> = {
  0: { text: 'Active', color: 'success' },
  1: { text: 'Maintenance', color: 'warning' },
  2: { text: 'Retired', color: 'error' },
}

export function VehicleStatusBadge({ status }: { status: VehicleStatus }) {
  const cfg = labels[status]
  return <Tag color={cfg.color}>{cfg.text}</Tag>
}
