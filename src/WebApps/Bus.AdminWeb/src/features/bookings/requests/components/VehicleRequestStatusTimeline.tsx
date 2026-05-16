import { Steps, Typography } from 'antd'
import dayjs from 'dayjs'
import type { VehicleRequestTimelineStep } from '../api/vehicleRequestApi'

type Props = {
  timeline: VehicleRequestTimelineStep[]
}

export function VehicleRequestStatusTimeline({ timeline }: Props) {
  const current = timeline.findIndex((s) => s.isCurrent)
  const activeStep = current >= 0 ? current : timeline.filter((s) => s.isCompleted).length

  return (
    <div>
      <Steps
        direction="vertical"
        size="small"
        current={activeStep}
        items={timeline.map((step) => ({
          title: step.label,
          status: step.isCurrent ? 'process' : step.isCompleted ? 'finish' : 'wait',
          description: step.occurredAt ? (
            <Typography.Text type="secondary">
              {dayjs(step.occurredAt).format('DD/MM/YYYY HH:mm')}
            </Typography.Text>
          ) : undefined,
        }))}
      />
    </div>
  )
}
