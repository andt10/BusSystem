import { App, Button, Form, Input, InputNumber, Modal, Space, Table } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import * as api from '../../api/fleetApi'
import type { VehicleCategoryDto } from '../../api/fleetApi'
import { apiErrorMessage } from '../../../../shared/api/http'

export function VehicleCategoriesPage() {
  const { message, modal } = App.useApp()
  const [items, setItems] = useState<VehicleCategoryDto[]>([])
  const [modalOpen, setModalOpen] = useState(false)
  const [editing, setEditing] = useState<VehicleCategoryDto | null>(null)

  const load = useCallback(async () => {
    setItems(await api.listCategories())
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  return (
    <div>
      <Space direction="vertical" style={{ width: '100%' }} size="middle">
        <Button type="primary" onClick={() => { setEditing(null); setModalOpen(true) }}>
          Thêm loại xe
        </Button>
        <Table
          rowKey="id"
          dataSource={items}
          columns={[
            { title: 'Mã', dataIndex: 'code', width: 120 },
            { title: 'Tên', dataIndex: 'name' },
            { title: 'Sức chứa mặc định', dataIndex: 'defaultCapacity', width: 160 },
            { title: 'Mô tả', dataIndex: 'description' },
            {
              title: 'Thao tác',
              width: 160,
              render: (_, record) => (
                <Space>
                  <Button size="small" onClick={() => { setEditing(record); setModalOpen(true) }}>
                    Sửa
                  </Button>
                  <Button
                    size="small"
                    danger
                    onClick={() =>
                      modal.confirm({
                        title: 'Xóa loại xe?',
                        onOk: async () => {
                          try {
                            await api.deleteCategory(record.id)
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
      </Space>

      <Modal
        title={editing ? 'Sửa loại xe' : 'Thêm loại xe'}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        footer={null}
        destroyOnHidden
      >
        <Form
          layout="vertical"
          key={editing?.id ?? 'new'}
          initialValues={
            editing ?? { defaultCapacity: 16 }
          }
          onFinish={async (v) => {
            try {
              const body = {
                code: v.code as string,
                name: v.name as string,
                defaultCapacity: v.defaultCapacity as number,
                description: (v.description as string) || null,
              }
              if (editing) {
                await api.updateCategory(editing.id, body)
                message.success('Đã cập nhật')
              } else {
                await api.createCategory(body)
                message.success('Đã tạo')
              }
              setModalOpen(false)
              await load()
            } catch (e) {
              message.error(apiErrorMessage(e))
            }
          }}
        >
          <Form.Item name="code" label="Mã" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="name" label="Tên" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="defaultCapacity" label="Sức chứa mặc định" rules={[{ required: true }]}>
            <InputNumber min={1} style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item name="description" label="Mô tả">
            <Input.TextArea rows={2} />
          </Form.Item>
          <Button type="primary" htmlType="submit">
            Lưu
          </Button>
        </Form>
      </Modal>
    </div>
  )
}

