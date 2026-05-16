import { App, Button, Card, Form, Input, Typography } from 'antd'
import { Link, useSearchParams } from 'react-router-dom'
import * as authApi from '../api/authApi'
import { apiErrorMessage } from '../../../shared/api/http'

export function ResetPasswordPage() {
  const { message } = App.useApp()
  const [params] = useSearchParams()
  const email = params.get('email') ?? ''
  const token = params.get('token') ?? ''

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
      <Card style={{ width: 440, boxShadow: '0 8px 24px rgba(0,0,0,0.08)' }} title="Đặt lại mật khẩu">
        {!email || !token ? (
          <Typography.Text type="danger">
            Liên kết không hợp lệ. Vui lòng yêu cầu đặt lại mật khẩu mới.
          </Typography.Text>
        ) : (
          <Form
            layout="vertical"
            onFinish={async (v: { newPassword: string; confirm: string }) => {
              if (v.newPassword !== v.confirm) {
                message.error('Mật khẩu xác nhận không khớp')
                return
              }
              try {
                await authApi.resetPassword({ email, token, newPassword: v.newPassword })
                message.success('Đã đặt lại mật khẩu. Bạn có thể đăng nhập.')
              } catch (e) {
                message.error(apiErrorMessage(e, 'Đặt lại mật khẩu thất bại'))
              }
            }}
          >
            <Form.Item
              name="newPassword"
              label="Mật khẩu mới"
              rules={[{ required: true, min: 8 }]}
            >
              <Input.Password autoComplete="new-password" />
            </Form.Item>
            <Form.Item
              name="confirm"
              label="Xác nhận mật khẩu"
              rules={[{ required: true, min: 8 }]}
            >
              <Input.Password autoComplete="new-password" />
            </Form.Item>
            <Button type="primary" htmlType="submit" block>
              Lưu mật khẩu
            </Button>
          </Form>
        )}
        <Typography.Paragraph style={{ marginTop: 16, marginBottom: 0 }}>
          <Link to="/login">Đăng nhập</Link>
        </Typography.Paragraph>
      </Card>
    </div>
  )
}
