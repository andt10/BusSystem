import { App, Button, Card, Form, Input, Typography } from 'antd'
import { Link } from 'react-router-dom'
import { useEffect, useState } from 'react'
import * as authApi from '../../auth/api/authApi'
import { apiErrorMessage } from '../../../shared/api/http'
import { useAuth } from '../../auth/hooks/AuthContext'

export function ProfilePage() {
  const { refreshUser } = useAuth()
  const { message } = App.useApp()
  const [form] = Form.useForm()
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    ;(async () => {
      try {
        const profile = await authApi.getProfile()
        form.setFieldsValue({
          email: profile.email,
          displayName: profile.displayName ?? '',
          phoneNumber: profile.phoneNumber ?? '',
        })
      } catch (e) {
        message.error(apiErrorMessage(e, 'Không tải được hồ sơ'))
      } finally {
        setLoading(false)
      }
    })()
  }, [form, message])

  return (
    <Card loading={loading} title="Hồ sơ cá nhân">
      <Form
        form={form}
        layout="vertical"
        onFinish={async (v: { displayName?: string; phoneNumber?: string }) => {
          try {
            await authApi.updateProfile({
              displayName: v.displayName?.trim() || null,
              phoneNumber: v.phoneNumber?.trim() || null,
            })
            await refreshUser()
            message.success('Đã cập nhật hồ sơ')
          } catch (e) {
            message.error(apiErrorMessage(e, 'Cập nhật thất bại'))
          }
        }}
      >
        <Form.Item name="email" label="Email">
          <Input disabled />
        </Form.Item>
        <Form.Item name="displayName" label="Tên hiển thị">
          <Input />
        </Form.Item>
        <Form.Item name="phoneNumber" label="Số điện thoại">
          <Input />
        </Form.Item>
        <Button type="primary" htmlType="submit">
          Lưu thay đổi
        </Button>
      </Form>
      <Typography.Paragraph style={{ marginTop: 24, marginBottom: 0 }}>
        <Link to="/profile/change-password">Đổi mật khẩu</Link>
      </Typography.Paragraph>
    </Card>
  )
}
