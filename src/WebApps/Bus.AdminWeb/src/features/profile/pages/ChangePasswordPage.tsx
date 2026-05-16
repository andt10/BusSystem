import { App, Button, Card, Form, Input } from 'antd'
import { useNavigate } from 'react-router-dom'
import * as authApi from '../../auth/api/authApi'
import { apiErrorMessage } from '../../../shared/api/http'

export function ChangePasswordPage() {
  const navigate = useNavigate()
  const { message } = App.useApp()

  return (
    <Card title="Đổi mật khẩu">
      <Form
        layout="vertical"
        onFinish={async (v: { currentPassword: string; newPassword: string; confirm: string }) => {
          if (v.newPassword !== v.confirm) {
            message.error('Mật khẩu xác nhận không khớp')
            return
          }
          try {
            await authApi.changePassword({
              currentPassword: v.currentPassword,
              newPassword: v.newPassword,
            })
            message.success('Đã đổi mật khẩu')
            navigate('/profile')
          } catch (e) {
            message.error(apiErrorMessage(e, 'Đổi mật khẩu thất bại'))
          }
        }}
      >
        <Form.Item
          name="currentPassword"
          label="Mật khẩu hiện tại"
          rules={[{ required: true }]}
        >
          <Input.Password autoComplete="current-password" />
        </Form.Item>
        <Form.Item
          name="newPassword"
          label="Mật khẩu mới"
          rules={[{ required: true, min: 8 }]}
        >
          <Input.Password autoComplete="new-password" />
        </Form.Item>
        <Form.Item
          name="confirm"
          label="Xác nhận mật khẩu mới"
          rules={[{ required: true, min: 8 }]}
        >
          <Input.Password autoComplete="new-password" />
        </Form.Item>
        <Button type="primary" htmlType="submit">
          Đổi mật khẩu
        </Button>
      </Form>
    </Card>
  )
}
