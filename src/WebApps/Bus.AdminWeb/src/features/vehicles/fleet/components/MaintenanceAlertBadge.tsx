import { Badge, Tag, Tooltip } from 'antd'
import type { MaintenanceAlertLevel } from '../api/fleetApi'

type Props = {
  alert: MaintenanceAlertLevel
  nextDue: string | null
}

export function MaintenanceAlertBadge({ alert, nextDue }: Props) {
  if (alert === 0) return null

  const label =
    alert === 2
      ? 'Quá hạn bảo dưỡng'
      : 'Sắp đến hạn bảo dưỡng'

  const color = alert === 2 ? 'red' : 'orange'
  const tooltip = nextDue ? `Hạn tiếp theo: ${nextDue}` : 'Chưa có lịch sử bảo dưỡng'

  return (
    <Tooltip title={tooltip}>
      <Badge status={alert === 2 ? 'error' : 'warning'}>
        <Tag color={color}>{label}</Tag>
      </Badge>
    </Tooltip>
  )
}
