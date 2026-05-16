import { App, Button, Card, Form, Input, Typography } from 'antd'
import { Link } from 'react-router-dom'
import * as authApi from '../api/authApi'
import { apiErrorMessage } from '../../../shared/api/http'

export function ForgotPasswordPage() {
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
      <Card style={{ width: 440, boxShadow: '0 8px 24px rgba(0,0,0,0.08)' }} title="Quên mật khẩu">
        <Typography.Paragraph type="secondary">
          Nhập email đã đăng ký. Nếu tài khoản tồn tại, chúng tôi sẽ gửi liên kết đặt lại mật khẩu.
        </Typography.Paragraph>
        <Form
          layout="vertical"
          onFinish={async (v: { email: string }) => {
            try {
              await authApi.forgotPassword({ email: v.email })
              message.success('Nếu email hợp lệ, bạn sẽ nhận hướng dẫn đặt lại mật khẩu.')
            } catch (e) {
              message.error(apiErrorMessage(e, 'Gửi yêu cầu thất bại'))
            }
          }}
        >
          <Form.Item name="email" label="Email" rules={[{ required: true, type: 'email' }]}>
            <Input autoComplete="email" />
          </Form.Item>
          <Button type="primary" htmlType="submit" block>
            Gửi liên kết
          </Button>
        </Form>
        <Typography.Paragraph style={{ marginTop: 16, marginBottom: 0 }}>
          <Link to="/login">Quay lại đăng nhập</Link>
        </Typography.Paragraph>
      </Card>
    </div>
  )
}
