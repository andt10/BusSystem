import {
  AccountBookOutlined,
  BarChartOutlined,
  BellOutlined,
  CalendarOutlined,
  CarOutlined,
  FormOutlined,
  DollarOutlined,
  EnvironmentOutlined,
  LogoutOutlined,
  NodeIndexOutlined,
  PieChartOutlined,
  TeamOutlined,
  UserOutlined,
} from '@ant-design/icons'
import { Button, Dropdown, Layout, Menu, theme, Typography } from 'antd'
import { Outlet, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../features/auth/hooks/AuthContext'

const { Header, Sider, Content } = Layout

const topLevelKeys = [
  '/',
  '/locations',
  '/routes',
  '/billing',
  '/vehicles',
  '/users',
  '/notifications',
  '/scheduling',
  '/bookings/requests',
  '/bookings/admin',
] as const

const reportPaths = [
  '/reports/vehicle-usage',
  '/reports/bookings',
  '/reports/cost',
  '/reports/annual',
  '/reports/demand',
] as const

const pricingPaths = ['/pricing/rules', '/pricing/fuel'] as const

const vehiclePaths = [
  '/vehicles/categories',
  '/vehicles/fleet',
  '/vehicles/drivers',
  '/vehicles/usage',
  '/vehicles/assignments',
  '/vehicles',
] as const

function resolveSelectedKey(pathname: string): string {
  const report = reportPaths.find((p) => pathname.startsWith(p))
  if (report) return report
  const pricing = pricingPaths.find((p) => pathname.startsWith(p))
  if (pricing) return pricing
  const vehicle = vehiclePaths.find((p) => pathname.startsWith(p))
  if (vehicle) return vehicle
  const top = topLevelKeys.find((k) => (k === '/' ? pathname === '/' : pathname.startsWith(k)))
  return top ?? '/'
}

export function AppLayout() {
  const navigate = useNavigate()
  const location = useLocation()
  const { user, logout } = useAuth()
  const { token } = theme.useToken()

  const selected = resolveSelectedKey(location.pathname)
  const reportsOpen = reportPaths.some((p) => location.pathname.startsWith(p))
  const pricingOpen = pricingPaths.some((p) => location.pathname.startsWith(p))

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Sider breakpoint="lg" collapsedWidth="0" theme="dark" width={220}>
        <div
          style={{
            height: 64,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            color: '#fff',
            fontWeight: 600,
            fontSize: 16,
          }}
        >
          Bus Admin
        </div>
        <Menu
          theme="dark"
          mode="inline"
          selectedKeys={[selected]}
          defaultOpenKeys={[
            ...(location.pathname.startsWith('/vehicles') ? ['/vehicles'] : []),
            ...(reportsOpen ? ['reports'] : []),
            ...(pricingOpen ? ['pricing'] : []),
          ]}
          items={[
            { key: '/', icon: <PieChartOutlined />, label: 'Tổng quan' },
            { key: '/locations', icon: <EnvironmentOutlined />, label: 'Địa điểm' },
            { key: '/routes', icon: <NodeIndexOutlined />, label: 'Tuyến' },
            { key: '/billing', icon: <AccountBookOutlined />, label: 'Thanh toán' },
            {
              key: '/vehicles',
              icon: <CarOutlined />,
              label: 'Xe & NCC',
              children: [
                { key: '/vehicles', label: 'Nhà cung cấp' },
                { key: '/vehicles/categories', label: 'Loại xe' },
                { key: '/vehicles/fleet', label: 'Đội xe' },
                { key: '/vehicles/drivers', label: 'Tài xế' },
                { key: '/vehicles/usage', label: 'Sử dụng xe' },
                { key: '/vehicles/assignments', label: 'Lịch phân công' },
              ],
            },
            { key: '/bookings/admin', icon: <FormOutlined />, label: 'Booking (Admin)' },
            { key: '/users', icon: <TeamOutlined />, label: 'Người dùng' },
            { key: '/notifications', icon: <BellOutlined />, label: 'Thông báo' },
            { key: '/scheduling', icon: <CalendarOutlined />, label: 'Lịch chạy' },
            { key: '/bookings/requests', icon: <FormOutlined />, label: 'Yêu cầu xe' },
            {
              key: 'pricing',
              icon: <DollarOutlined />,
              label: 'Giá',
              children: [
                { key: '/pricing/rules', label: 'Quy tắc giá' },
                { key: '/pricing/fuel', label: 'Giá nhiên liệu' },
              ],
            },
            {
              key: 'reports',
              icon: <BarChartOutlined />,
              label: 'Báo cáo',
              children: [
                { key: '/reports/vehicle-usage', label: 'Sử dụng xe' },
                { key: '/reports/bookings', label: 'Booking' },
                { key: '/reports/cost', label: 'Chi phí' },
                { key: '/reports/annual', label: 'Năm' },
                { key: '/reports/demand', label: 'Nhu cầu xe' },
              ],
            },
          ]}
          onClick={({ key }) => {
            if (key !== 'reports' && key !== 'pricing' && key !== '/vehicles') navigate(key)
          }}
        />
      </Sider>
      <Layout>
        <Header
          style={{
            padding: `0 ${token.paddingLG}px`,
            background: token.colorBgContainer,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'flex-end',
            gap: 12,
          }}
        >
          <Typography.Text type="secondary">{user?.email}</Typography.Text>
          <Dropdown
            menu={{
              items: [
                {
                  key: 'logout',
                  icon: <LogoutOutlined />,
                  label: 'Đăng xuất',
                  onClick: () => {
                    logout()
                    navigate('/login')
                  },
                },
              ],
            }}
          >
            <Button type="text" icon={<UserOutlined />}>
              Tài khoản
            </Button>
          </Dropdown>
        </Header>
        <Content style={{ margin: 24 }}>
          <div
            style={{
              padding: token.paddingLG,
              minHeight: 360,
              background: token.colorBgContainer,
              borderRadius: token.borderRadiusLG,
            }}
          >
            <Outlet />
          </div>
        </Content>
      </Layout>
    </Layout>
  )
}
