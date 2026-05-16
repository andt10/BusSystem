import {
  CarOutlined,
  HistoryOutlined,
  HomeOutlined,
  LogoutOutlined,
  UnorderedListOutlined,
  UserOutlined,
} from '@ant-design/icons'
import { Button, Dropdown, Layout, Menu, theme, Typography } from 'antd'
import { Outlet, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../../auth/hooks/AuthContext'

const { Header, Sider, Content } = Layout

const portalMenu = [
  { key: '/portal', icon: <HomeOutlined />, label: 'Tìm chuyến' },
  { key: '/portal/book', icon: <CarOutlined />, label: 'Đặt xe' },
  { key: '/portal/my-bookings', icon: <UnorderedListOutlined />, label: 'Booking của tôi' },
  { key: '/portal/history', icon: <HistoryOutlined />, label: 'Lịch sử sử dụng' },
] as const

export function PortalLayout() {
  const navigate = useNavigate()
  const location = useLocation()
  const { user, logout } = useAuth()
  const { token } = theme.useToken()

  const selected =
    portalMenu.find((m) => location.pathname === m.key || location.pathname.startsWith(`${m.key}/`))
      ?.key ??
    (location.pathname.startsWith('/portal/bookings') ? '/portal/my-bookings' : '/portal')

  const isAdmin = user?.roles?.includes('Admin')

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Sider breakpoint="lg" collapsedWidth="0" theme="light" width={220}>
        <PortalBrand />
        <Menu
          mode="inline"
          selectedKeys={[selected]}
          items={[...portalMenu]}
          onClick={({ key }) => navigate(key)}
        />
      </Sider>
      <Layout>
        <Header
          style={{
            padding: `0 ${token.paddingLG}px`,
            background: token.colorBgContainer,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'space-between',
          }}
        >
          <Typography.Title level={4} style={{ margin: 0 }}>
            Cổng người dùng
          </Typography.Title>
          <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
            <Typography.Text type="secondary">{user?.email}</Typography.Text>
            {isAdmin && (
              <Button type="link" onClick={() => navigate('/')}>
                Quản trị
              </Button>
            )}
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
          </div>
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

function PortalBrand() {
  return (
    <div
      style={{
        height: 64,
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        fontWeight: 600,
        borderBottom: '1px solid #f0f0f0',
      }}
    >
      Bus Portal
    </div>
  )
}
