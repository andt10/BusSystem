import { App, Button, Card, Form, Input, Typography } from 'antd'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../hooks/AuthContext'
import { apiErrorMessage } from '../../../shared/api/http'

export function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const { message } = App.useApp()

  return (
    <div
      style={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        background: 'linear-gradient(135deg, #f0f5ff 0%, #fff 50%, #f6ffed 100%)',
      }}
    >
      <Card style={{ width: 400, boxShadow: '0 8px 24px rgba(0,0,0,0.08)' }} title="Đăng nhập Bus Admin">
        <Form
          layout="vertical"
          onFinish={async (v: { email: string; password: string }) => {
            try {
              await login(v.email, v.password)
              message.success('Đăng nhập thành công')
              navigate('/')
            } catch (e) {
              message.error(apiErrorMessage(e, 'Đăng nhập thất bại'))
            }
          }}
        >
          <Form.Item name="email" label="Email" rules={[{ required: true, type: 'email' }]}>
            <Input autoComplete="email" />
          </Form.Item>
          <Form.Item name="password" label="Mật khẩu" rules={[{ required: true }]}>
            <Input.Password autoComplete="current-password" />
          </Form.Item>
          <Button type="primary" htmlType="submit" block>
            Đăng nhập
          </Button>
        </Form>
        <Typography.Paragraph style={{ marginTop: 8, marginBottom: 0 }}>
          <Link to="/forgot-password">Quên mật khẩu?</Link>
        </Typography.Paragraph>
        <Typography.Paragraph style={{ marginTop: 16, marginBottom: 0 }}>
          Chưa có tài khoản? <Link to="/register/user">Đăng ký người dùng</Link>
          {' · '}
          <Link to="/register">Đăng ký nhân viên</Link>
        </Typography.Paragraph>
      </Card>
    </div>
  )
}
