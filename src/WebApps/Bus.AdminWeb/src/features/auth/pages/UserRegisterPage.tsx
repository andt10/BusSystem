import { App, Button, Card, Form, Input, Typography } from 'antd'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../hooks/AuthContext'
import { apiErrorMessage } from '../../../shared/api/http'

export function UserRegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const { message } = App.useApp()

  return (
    <div
      style={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        background: 'linear-gradient(135deg, #fff7e6 0%, #fff 50%, #e6f7ff 100%)',
      }}
    >
      <Card style={{ width: 440, boxShadow: '0 8px 24px rgba(0,0,0,0.08)' }} title="Đăng ký tài khoản người dùng">
        <Form
          layout="vertical"
          onFinish={async (v: { email: string; password: string; displayName?: string }) => {
            try {
              await register({
                email: v.email,
                password: v.password,
                displayName: v.displayName || null,
                role: 'User',
              })
              message.success('Đăng ký thành công')
              navigate('/')
            } catch (e) {
              message.error(apiErrorMessage(e, 'Đăng ký thất bại'))
            }
          }}
        >
          <Form.Item name="email" label="Email" rules={[{ required: true, type: 'email' }]}>
            <Input autoComplete="email" />
          </Form.Item>
          <Form.Item name="password" label="Mật khẩu" rules={[{ required: true, min: 8 }]}>
            <Input.Password autoComplete="new-password" />
          </Form.Item>
          <Form.Item name="displayName" label="Họ tên">
            <Input />
          </Form.Item>
          <Button type="primary" htmlType="submit" block>
            Đăng ký
          </Button>
        </Form>
        <Typography.Paragraph style={{ marginTop: 16, marginBottom: 0 }}>
          Đã có tài khoản? <Link to="/login">Đăng nhập</Link>
        </Typography.Paragraph>
        <Typography.Paragraph type="secondary" style={{ marginTop: 8, marginBottom: 0 }}>
          Quản trị viên? <Link to="/register">Đăng ký nhân viên / tài xế</Link>
        </Typography.Paragraph>
      </Card>
    </div>
  )
}
