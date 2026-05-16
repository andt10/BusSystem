import { App, Button, Form, Input, Modal, Select, Space, Table } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/usersApi'
import type { UserDto } from '../api/usersApi'
import { apiErrorMessage } from '../../../shared/api/http'
import { useAuth } from '../../auth/hooks/AuthContext'

const roleOptions = [
  { value: 'Admin', label: 'Admin' },
  { value: 'User', label: 'User' },
  { value: 'Driver', label: 'Driver' },
]

export function UsersPage() {
  const { message, modal } = App.useApp()
  const { user } = useAuth()
  const [users, setUsers] = useState<UserDto[]>([])
  const [editUser, setEditUser] = useState<UserDto | null>(null)

  const load = useCallback(async () => {
    setUsers(await api.listUsers())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  if (!user?.roles?.includes('Admin')) {
    return <p>Chỉ tài khoản Admin mới truy cập được trang này.</p>
  }

  return (
    <Space direction="vertical" style={{ width: '100%' }} size="middle">
      <Table
        rowKey="id"
        dataSource={users}
        columns={[
          { title: 'Email', dataIndex: 'email' },
          { title: 'Tên hiển thị', dataIndex: 'displayName' },
          { title: 'Vai trò', dataIndex: 'roles', render: (r: string[]) => r.join(', ') },
          {
            title: 'Thao tác',
            key: 'actions',
            width: 160,
            render: (_, record) => (
              <Space>
                <Button size="small" onClick={() => setEditUser(record)}>
                  Sửa
                </Button>
                <Button
                  size="small"
                  danger
                  onClick={() =>
                    modal.confirm({
                      title: 'Xóa user?',
                      onOk: async () => {
                        try {
                          await api.deleteUser(record.id)
                          message.success('Đã xóa')
                          await load()
                        } catch (e) {
                          message.error(apiErrorMessage(e))
                        }
                      },
                    })
                  }
                >
                  Xóa
                </Button>
              </Space>
            ),
          },
        ]}
      />

      <Modal title="Sửa user" open={editUser !== null} onCancel={() => setEditUser(null)} footer={null} destroyOnHidden>
        {editUser && (
          <Form
            layout="vertical"
            initialValues={{ displayName: editUser.displayName, role: editUser.roles[0] ?? 'User' }}
            onFinish={async (v) => {
              try {
                await api.updateUser(editUser.id, v)
                message.success('Đã cập nhật')
                setEditUser(null)
                await load()
              } catch (e) {
                message.error(apiErrorMessage(e))
              }
            }}
          >
            <Form.Item name="displayName" label="Tên hiển thị">
              <Input />
            </Form.Item>
            <Form.Item name="role" label="Vai trò" rules={[{ required: true }]}>
              <Select options={roleOptions} />
            </Form.Item>
            <Button type="primary" htmlType="submit">
              Lưu
            </Button>
          </Form>
        )}
      </Modal>
    </Space>
  )
}
