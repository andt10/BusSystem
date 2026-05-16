import { App, Button, Form, Input, Modal, Select, Space, Table } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../api/driverApi'
import type { DriverDto, DriverStatus } from '../api/driverApi'
import { apiErrorMessage } from '../../../../shared/api/http'

export function DriversPage() {
  const { message, modal } = App.useApp()
  const [drivers, setDrivers] = useState<DriverDto[]>([])
  const [modalOpen, setModalOpen] = useState(false)
  const [editing, setEditing] = useState<DriverDto | null>(null)

  const load = useCallback(async () => {
    setDrivers(await api.listDrivers())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <div>
      <Space style={{ marginBottom: 16 }}>
        <Button type="primary" onClick={() => { setEditing(null); setModalOpen(true) }}>
          Thêm tài xế
        </Button>
      </Space>

      <Table
        rowKey="id"
        dataSource={drivers}
        columns={[
          { title: 'Họ tên', dataIndex: 'fullName' },
          { title: 'Bằng lái', dataIndex: 'licenseNumber' },
          { title: 'SĐT', dataIndex: 'phone' },
          {
            title: 'Trạng thái',
            dataIndex: 'status',
            render: (s: DriverStatus) => api.driverStatusLabels[s],
          },
          {
            title: '',
            width: 160,
            render: (_, row) => (
              <Space>
                <Button size="small" onClick={() => { setEditing(row); setModalOpen(true) }}>
                  Sửa
                </Button>
                <Button
                  size="small"
                  danger
                  onClick={() =>
                    modal.confirm({
                      title: 'Xóa tài xế?',
                      onOk: async () => {
                        await api.deleteDriver(row.id)
                        message.success('Đã xóa')
                        await load()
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

      <Modal
        title={editing ? 'Sửa tài xế' : 'Thêm tài xế'}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        footer={null}
        destroyOnHidden
      >
        <Form
          layout="vertical"
          initialValues={editing ?? { status: 0 }}
          onFinish={async (v) => {
            try {
              if (editing) {
                await api.updateDriver(editing.id, v)
                message.success('Đã cập nhật')
              } else {
                await api.createDriver(v)
                message.success('Đã tạo')
              }
              setModalOpen(false)
              await load()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="fullName" label="Họ tên" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="licenseNumber" label="Bằng lái" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="phone" label="SĐT" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          {editing && (
            <Form.Item name="status" label="Trạng thái" rules={[{ required: true }]}>
              <Select
                options={Object.entries(api.driverStatusLabels).map(([value, label]) => ({
                  value: Number(value),
                  label,
                }))}
              />
            </Form.Item>
          )}
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>
    </div>
  )
}
