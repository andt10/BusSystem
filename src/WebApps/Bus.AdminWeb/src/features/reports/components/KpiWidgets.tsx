import { CarOutlined, CalendarOutlined, DollarOutlined, RiseOutlined } from '@ant-design/icons'
import { Card, Col, Row, Statistic } from 'antd'
import type { DashboardKpis } from '../types/reportTypes'
import { formatVnd } from '../utils/timeRange'

type Props = {
  data: DashboardKpis | null
  loading?: boolean
}

export function KpiWidgets({ data, loading }: Props) {
  return (
    <Row gutter={[16, 16]}>
      <Col xs={24} sm={12} lg={6}>
        <Card loading={loading}>
          <Statistic
            title="Booking tháng này"
            value={data?.bookingsThisMonth ?? 0}
            prefix={<CalendarOutlined />}
          />
        </Card>
      </Col>
      <Col xs={24} sm={12} lg={6}>
        <Card loading={loading}>
          <Statistic
            title="Booking hôm nay"
            value={data?.bookingsToday ?? 0}
            prefix={<RiseOutlined />}
            valueStyle={{ color: '#1677ff' }}
          />
        </Card>
      </Col>
      <Col xs={24} sm={12} lg={6}>
        <Card loading={loading}>
          <Statistic
            title="Xe đang hoạt động"
            value={data?.activeVehicles ?? 0}
            prefix={<CarOutlined />}
            valueStyle={{ color: '#52c41a' }}
          />
        </Card>
      </Col>
      <Col xs={24} sm={12} lg={6}>
        <Card loading={loading}>
          <Statistic
            title="Doanh thu tháng"
            value={data ? formatVnd(data.revenueThisMonthVnd) : '—'}
            prefix={<DollarOutlined />}
          />
        </Card>
      </Col>
    </Row>
  )
}
