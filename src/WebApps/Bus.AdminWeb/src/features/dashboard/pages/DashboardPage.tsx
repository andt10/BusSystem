import { Card, Space, Typography } from 'antd'
import { Link } from 'react-router-dom'
import { useAuth } from '../../auth/hooks/AuthContext'

export function DashboardPage() {
  const { user } = useAuth()

  return (
    <Space direction="vertical" size="large" style={{ width: '100%' }}>
      <Typography.Title level={3} style={{ marginTop: 0 }}>
        Xin chào{user?.displayName ? `, ${user.displayName}` : ''}
      </Typography.Title>
      <Typography.Paragraph type="secondary">
        Vai trò: {user?.roles?.join(', ') ?? '—'}
      </Typography.Paragraph>
      <Card title="Bắt đầu">
        <ul style={{ margin: 0, paddingLeft: 20 }}>
          <li>
            <Link to="/locations">Địa điểm</Link> — quận/huyện, điểm đón, waypoint (LocationService)
          </li>
          <li>
            <Link to="/routes">Tuyến</Link> — danh sách phân trang, tạo tuyến (RouteService)
          </li>
          <li>
            <Link to="/billing">Thanh toán</Link> — mở kỳ, thêm dòng, tính tổng (BillingService)
          </li>
        </ul>
      </Card>
      <Typography.Paragraph type="secondary" style={{ marginBottom: 0 }}>
        API qua gateway <Typography.Text code>http://localhost:5000</Typography.Text> (cấu hình{' '}
        <Typography.Text code>VITE_API_BASE</Typography.Text>).
      </Typography.Paragraph>
    </Space>
  )
}
